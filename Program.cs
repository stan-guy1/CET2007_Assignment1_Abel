using System;                     
using System.Collections.Generic; 
using System.IO;                

namespace CET2007_Assignment1_Abel
{
    internal class Program
    {
        // Entry point of the application
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Allow special characters to display correctly
            RunApplication();                                   // Start the main program loop
        }

        // Sets up the game engine and runs the main menu loop until the user exits
        private static void RunApplication()
        {
            var engine = new GameEngine();                // Create the engine that manages characters and duels
            string initStatus;                            // Holds the result message from loading characters
            engine.InitializeCharacters(out initStatus);  // Load characters from file (or defaults)

            // Display the title banner
            Console.WriteLine("==================================================");
            Console.WriteLine(" GAME CHARACTER & BATTLE MANAGEMENT SYSTEM");
            Console.WriteLine("==================================================");
            Console.WriteLine(initStatus);                                // Show whether characters loaded successfully
            Console.WriteLine("Log file: " + Logger.Instance.FilePath);   // Show where the log file is stored

            bool running = true; // Controls the main menu loop

            while (running)
            {
                PrintMainMenu();                                              // Show menu options
                int choice = ReadIntInRange("Select an option (1-7): ", 1, 7); // Get a valid menu choice

                try
                {
                    switch (choice)
                    {
                        case 1:
                            ViewAllCharacters(engine.Characters); // List every character
                            break;
                        case 2:
                            AddCharacterFlow(engine);             // Create a new character
                            break;
                        case 3:
                            SearchCharacterFlow(engine);          // Search by ID or name
                            break;
                        case 4:
                            SortCharactersFlow(engine);           // Sort using bubble or selection sort
                            break;
                        case 5:
                            StartBattleFlow(engine);              // Begin a duel
                            break;
                        case 6:
                            ViewDuelHistoryFlow(engine);          // Show past battle results
                            break;
                        case 7:
                            SaveBeforeExit(engine);               // Save characters to file
                            running = false;                      // End the loop
                            break;
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
                {
                    // Handles file reading/writing problems
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("File error: " + ex.Message);
                    Console.ResetColor();
                }
                catch (ArgumentException ex)
                {
                    // Handles invalid input values (e.g. unknown character type)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Validation error: " + ex.Message);
                    Console.ResetColor();
                }
            }

            Console.WriteLine("Goodbye!"); // Shown once the user exits
        }

        // Prints the list of main menu options
        private static void PrintMainMenu()
        {
            Console.WriteLine();
            Console.WriteLine("--- Main Menu ---");
            Console.WriteLine("1. View all characters");
            Console.WriteLine("2. Add a new character");
            Console.WriteLine("3. Search characters (by ID or Name)");
            Console.WriteLine("4. Sort characters (Bubble Sort / Selection Sort)");
            Console.WriteLine("5. Start a battle");
            Console.WriteLine("6. View saved battle history");
            Console.WriteLine("7. Save and exit");
        }

        // Displays characters in a formatted table
        private static void ViewAllCharacters(IReadOnlyList<Character> characters)
        {
            Console.WriteLine();
            if (characters.Count == 0) // Nothing to show
            {
                Console.WriteLine("No characters available.");
                return;
            }

            // Table header
            Console.WriteLine("ID | Name | Type | HP | ATK | DEF | Special");
            Console.WriteLine("----+----------------------+--------------+------+-----+-----+-------------");

            foreach (Character c in characters) // Print one row per character
            {
                Console.WriteLine("{0,-3} | {1,-20} | {2,-12} | {3,-4} | {4,-3} | {5,-3} | {6}",
                    c.Id, Truncate(c.Name, 20), c.CharacterType, c.MaxHealth, c.Attack, c.Defence, c.SpecialAbilityName);
            }
        }

        // Asks the user for character details and adds the new character
        private static void AddCharacterFlow(GameEngine engine)
        {
            Console.WriteLine();
            Console.WriteLine("Available types: " + string.Join(", ", CharacterFactory.TypeNames)); // Show valid types

            string type = ReadNonEmptyString("Enter character type: ");        // e.g. Warrior, Mage
            string name = ReadNonEmptyString("Enter character name: ");        // Character's display name
            int health = ReadIntInRange("Enter max health (1-999): ", 1, 999); // Health must be at least 1
            int attack = ReadIntInRange("Enter attack (0-500): ", 0, 500);     // Attack stat
            int defence = ReadIntInRange("Enter defence (0-500): ", 0, 500);   // Defence stat

            Character created = engine.AddCharacter(type, name, health, attack, defence); // Factory creates and saves it
            Console.WriteLine("Added and saved character:");
            Console.WriteLine(created.GetInfo()); // Show the new character's details
        }

        // Lets the user search by ID (linear or binary) or by name
        private static void SearchCharacterFlow(GameEngine engine)
        {
            Console.WriteLine();
            Console.WriteLine("1. Search by ID (Linear Search)");
            Console.WriteLine("2. Search by ID (Binary Search on ID-sorted list)");
            Console.WriteLine("3. Search by Name");
            int mode = ReadIntInRange("Choose search mode (1-3): ", 1, 3);

            if (mode == 1 || mode == 2) // ID search
            {
                int id = ReadIntInRange("Enter character ID: ", 0, int.MaxValue);
                Character found = mode == 1 ? engine.SearchByIdLinear(id) : engine.SearchByIdBinary(id); // Pick algorithm

                if (found == null)
                    Console.WriteLine("No character found with ID " + id + ".");
                else
                    Console.WriteLine(Environment.NewLine + found.GetInfo());
            }
            else // Name search (partial matches allowed)
            {
                string query = ReadNonEmptyString("Enter name or part of name: ");
                List<Character> matches = engine.SearchByName(query);

                if (matches.Count == 0)
                {
                    Console.WriteLine("No characters matching '" + query + "'.");
                }
                else
                {
                    Console.WriteLine("Found " + matches.Count + " match(es):");
                    foreach (Character c in matches)
                        Console.WriteLine(" - " + c.GetInfo().Replace(Environment.NewLine, " | ")); // Show each match on one line
                }
            }
        }

        // Lets the user choose a sort algorithm, field and order, then shows the result
        private static void SortCharactersFlow(GameEngine engine)
        {
            Console.WriteLine();
            Console.WriteLine("Sort algorithm: 1 = Bubble Sort, 2 = Selection Sort");
            int algoChoice = ReadIntInRange("Choose algorithm (1-2): ", 1, 2);
            string algo = algoChoice == 2 ? "selection" : "bubble"; // Convert choice to algorithm name

            Console.WriteLine("Sort by: 1 = ID, 2 = Name, 3 = Health, 4 = Attack, 5 = Defence");
            int fieldChoice = ReadIntInRange("Choose field (1-5): ", 1, 5);
            SortField field = (SortField)(fieldChoice - 1); // Menu is 1-based, enum is 0-based

            Console.WriteLine("Order: 1 = Ascending, 2 = Descending");
            bool descending = ReadIntInRange("Choose order (1-2): ", 1, 2) == 2; // True if user picked descending

            List<Character> sorted = engine.SortCharacters(algo, field, descending); // Returns a sorted copy
            Console.WriteLine("Sorted by " + field + " (" + (descending ? "Descending" : "Ascending") + ") using " + algo + " sort:");
            ViewAllCharacters(sorted);
        }

        // Runs a turn-based battle between the chosen character and an enemy
        private static void StartBattleFlow(GameEngine engine)
        {
            if (engine.Characters.Count == 0) // Can't battle without characters
            {
                Console.WriteLine("No characters available to battle.");
                return;
            }

            ViewAllCharacters(engine.Characters); // Show options to pick from
            int id = ReadIntInRange("Enter the ID of your fighter: ", 0, int.MaxValue);
            Character selected = engine.SearchByIdLinear(id); // Find the chosen fighter

            if (selected == null) // Invalid ID entered
            {
                Console.WriteLine("Character ID " + id + " was not found.");
                return;
            }

            Logger.Instance.ClearError();             // Reset any previous logging error
            Duel duel = engine.CreateDuel(selected);  // Set up the duel with an enemy opponent
            Console.WriteLine();
            Console.WriteLine("=== BATTLE START: " + duel.Player + " VS " + duel.Enemy + " ===");

            while (!duel.IsOver) // Keep taking turns until someone wins or the player quits
            {
                // Show the current state of both fighters
                Console.WriteLine();
                Console.WriteLine("Your Fighter: " + duel.Player + " | Cooldown: " + duel.Player.SpecialCooldownRemaining + " | Defending: " + duel.Player.IsDefending);
                Console.WriteLine("Enemy: " + duel.Enemy + " | ATK: " + duel.Enemy.Attack + " | DEF: " + duel.Enemy.Defence);
                Console.WriteLine("Actions: 1 = Attack | 2 = Defend | 3 = Special (" + duel.Player.SpecialAbilityName + ") | 4 = View Info | 5 = Quit Battle");

                int actionChoice = ReadIntInRange("Choose action (1-5): ", 1, 5);

                if (actionChoice == 4) // View info doesn't use up a turn
                {
                    Console.WriteLine(Environment.NewLine + "[Player Info]" + Environment.NewLine + duel.Player.GetInfo());
                    Console.WriteLine(Environment.NewLine + "[Enemy Info]" + Environment.NewLine + duel.Enemy.GetInfo());
                    continue;
                }

                if (actionChoice == 5) // Player runs away
                {
                    duel.Quit();
                    Console.WriteLine(duel.Player.Name + " fled the battle.");
                    break;
                }

                // Convert menu choice (1-3) into a DuelAction
                DuelAction action = actionChoice == 1
                    ? DuelAction.Attack
                    : actionChoice == 2
                        ? DuelAction.Defend
                        : DuelAction.SpecialAbility;

                try
                {
                    List<string> roundMessages = duel.PerformPlayerAction(action); // Play out the round
                    foreach (string msg in roundMessages)
                        Console.WriteLine(msg); // Show what happened this round
                }
                catch (SpecialAbilityCooldown ex) // Special ability not ready yet
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(ex.Message + " Choose another action.");
                    Console.ResetColor();
                }
                catch (MaxHealthException ex) // e.g. trying to heal when already at full health
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(ex.Message + " Choose another action.");
                    Console.ResetColor();
                }
            }

            engine.RecordCompletedDuel(duel); // Save the result to battle history
            Console.WriteLine("=== BATTLE FINISHED (" + duel.Outcome + ") ===");

            if (!string.IsNullOrEmpty(Logger.Instance.LastError)) // Warn if logging failed during the battle
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Log warning: " + Logger.Instance.LastError);
                Console.ResetColor();
            }
        }

        // Shows all previously saved battles in a table
        private static void ViewDuelHistoryFlow(GameEngine engine)
        {
            List<DuelSaveData> history = engine.GetDuelHistory(); // Load saved duel records
            Console.WriteLine();

            if (history.Count == 0) // No battles yet
            {
                Console.WriteLine("No completed battles recorded yet.");
                return;
            }

            // Table header
            Console.WriteLine("Date | Player | Enemy | Outcome | Rounds");
            Console.WriteLine("--------------------+------------------+------------------+------------+-------");

            foreach (DuelSaveData d in history) // One row per battle
            {
                Console.WriteLine("{0:yyyy-MM-dd HH:mm} | {1,-16} | {2,-16} | {3,-10} | {4}",
                    d.Date, Truncate(d.PlayerName, 16), Truncate(d.EnemyName, 16), d.Outcome, d.Rounds);
            }
        }

        // Saves characters before the program closes
        private static void SaveBeforeExit(GameEngine engine)
        {
            try
            {
                engine.SaveCharacters(); // Write characters to file
                Console.WriteLine("Characters saved successfully.");
            }
            catch (Exception ex) // Don't crash on exit if saving fails
            {
                Console.WriteLine("Could not save characters on exit: " + ex.Message);
            }
        }

        // Keeps asking until the user enters a whole number between min and max
        private static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max) // Valid number in range
                    return value;

                Console.WriteLine("Invalid input. Please enter a whole number between " + min + " and " + max + ".");
            }
        }

        // Keeps asking until the user enters non-empty text
        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) // Reject blank input
                    return input.Trim();               // Remove leading/trailing spaces

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        // Shortens long text and adds "..." so it fits in table columns
        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
                return value ?? ""; // Return as-is (or empty string if null)

            return value.Substring(0, maxLength - 3) + "..."; // Cut and add ellipsis
        }
    }
}