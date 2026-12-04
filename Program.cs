using System;

using System.Collections.Generic;

using System.IO;



namespace CET2007_Assignment1_Abel

{

    internal class Program

    {

        static void Main(string[] args)

        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            RunApplication();

        }



        private static void RunApplication()

        {

            var engine = new GameEngine();

            string initStatus;

            engine.InitializeCharacters(out initStatus);



            Console.WriteLine("==================================================");

            Console.WriteLine(" GAME CHARACTER & BATTLE MANAGEMENT SYSTEM");

            Console.WriteLine("==================================================");

            Console.WriteLine(initStatus);

            Console.WriteLine("Log file: " + Logger.Instance.FilePath);



            bool running = true;

            while (running)

            {

                PrintMainMenu();

                int choice = ReadIntInRange("Select an option (1-7): ", 1, 7);



                try

                {

                    switch (choice)

                    {

                        case 1:

                            ViewAllCharacters(engine.Characters);

                            break;

                        case 2:

                            AddCharacterFlow(engine);

                            break;

                        case 3:

                            SearchCharacterFlow(engine);

                            break;

                        case 4:

                            SortCharactersFlow(engine);

                            break;

                        case 5:

                            StartBattleFlow(engine);

                            break;

                        case 6:

                            ViewDuelHistoryFlow(engine);

                            break;

                        case 7:

                            SaveBeforeExit(engine);

                            running = false;

                            break;

                    }

                }

                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)

                {

                    Console.ForegroundColor = ConsoleColor.Red;

                    Console.WriteLine("File error: " + ex.Message);

                    Console.ResetColor();

                }

                catch (ArgumentException ex)

                {

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("Validation error: " + ex.Message);

                    Console.ResetColor();

                }

            }



            Console.WriteLine("Goodbye!");

        }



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



        private static void ViewAllCharacters(IReadOnlyList<Character> characters)

        {

            Console.WriteLine();

            if (characters.Count == 0)

            {

                Console.WriteLine("No characters available.");

                return;

            }



            Console.WriteLine("ID | Name | Type | HP | ATK | DEF | Special");

            Console.WriteLine("----+----------------------+--------------+------+-----+-----+-------------");

            foreach (Character c in characters)

            {

                Console.WriteLine("{0,-3} | {1,-20} | {2,-12} | {3,-4} | {4,-3} | {5,-3} | {6}",

                c.Id, Truncate(c.Name, 20), c.CharacterType, c.MaxHealth, c.Attack, c.Defence, c.SpecialAbilityName);

            }

        }



        private static void AddCharacterFlow(GameEngine engine)

        {

            Console.WriteLine();

            Console.WriteLine("Available types: " + string.Join(", ", CharacterFactory.TypeNames));

            string type = ReadNonEmptyString("Enter character type: ");

            string name = ReadNonEmptyString("Enter character name: ");

            int health = ReadIntInRange("Enter max health (1-999): ", 1, 999);

            int attack = ReadIntInRange("Enter attack (0-500): ", 0, 500);

            int defence = ReadIntInRange("Enter defence (0-500): ", 0, 500);



            Character created = engine.AddCharacter(type, name, health, attack, defence);

            Console.WriteLine("Added and saved character:");

            Console.WriteLine(created.GetInfo());

        }



        private static void SearchCharacterFlow(GameEngine engine)

        {

            Console.WriteLine();

            Console.WriteLine("1. Search by ID (Linear Search)");

            Console.WriteLine("2. Search by ID (Binary Search on ID-sorted list)");

            Console.WriteLine("3. Search by Name");

            int mode = ReadIntInRange("Choose search mode (1-3): ", 1, 3);



            if (mode == 1 || mode == 2)

            {

                int id = ReadIntInRange("Enter character ID: ", 0, int.MaxValue);

                Character found = mode == 1 ? engine.SearchByIdLinear(id) : engine.SearchByIdBinary(id);

                if (found == null)

                    Console.WriteLine("No character found with ID " + id + ".");

                else

                    Console.WriteLine(Environment.NewLine + found.GetInfo());

            }

            else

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

                        Console.WriteLine(" - " + c.GetInfo().Replace(Environment.NewLine, " | "));

                }

            }

        }



        private static void SortCharactersFlow(GameEngine engine)

        {

            Console.WriteLine();

            Console.WriteLine("Sort algorithm: 1 = Bubble Sort, 2 = Selection Sort");

            int algoChoice = ReadIntInRange("Choose algorithm (1-2): ", 1, 2);

            string algo = algoChoice == 2 ? "selection" : "bubble";



            Console.WriteLine("Sort by: 1 = ID, 2 = Name, 3 = Health, 4 = Attack, 5 = Defence");

            int fieldChoice = ReadIntInRange("Choose field (1-5): ", 1, 5);

            SortField field = (SortField)(fieldChoice - 1);



            Console.WriteLine("Order: 1 = Ascending, 2 = Descending");

            bool descending = ReadIntInRange("Choose order (1-2): ", 1, 2) == 2;



            List<Character> sorted = engine.SortCharacters(algo, field, descending);

            Console.WriteLine("Sorted by " + field + " (" + (descending ? "Descending" : "Ascending") + ") using " + algo + " sort:");

            ViewAllCharacters(sorted);

        }



        private static void StartBattleFlow(GameEngine engine)

        {

            if (engine.Characters.Count == 0)

            {

                Console.WriteLine("No characters available to battle.");

                return;

            }



            ViewAllCharacters(engine.Characters);

            int id = ReadIntInRange("Enter the ID of your fighter: ", 0, int.MaxValue);

            Character selected = engine.SearchByIdLinear(id);



            if (selected == null)

            {

                Console.WriteLine("Character ID " + id + " was not found.");

                return;

            }



            Logger.Instance.ClearError();

            Duel duel = engine.CreateDuel(selected);

            Console.WriteLine();

            Console.WriteLine("=== BATTLE START: " + duel.Player + " VS " + duel.Enemy + " ===");



            while (!duel.IsOver)

            {

                Console.WriteLine();

                Console.WriteLine("Your Fighter: " + duel.Player + " | Cooldown: " + duel.Player.SpecialCooldownRemaining + " | Defending: " + duel.Player.IsDefending);

                Console.WriteLine("Enemy: " + duel.Enemy + " | ATK: " + duel.Enemy.Attack + " | DEF: " + duel.Enemy.Defence);

                Console.WriteLine("Actions: 1 = Attack | 2 = Defend | 3 = Special (" + duel.Player.SpecialAbilityName + ") | 4 = View Info | 5 = Quit Battle");



                int actionChoice = ReadIntInRange("Choose action (1-5): ", 1, 5);



                if (actionChoice == 4)

                {

                    Console.WriteLine(Environment.NewLine + "[Player Info]" + Environment.NewLine + duel.Player.GetInfo());

                    Console.WriteLine(Environment.NewLine + "[Enemy Info]" + Environment.NewLine + duel.Enemy.GetInfo());

                    continue;

                }



                if (actionChoice == 5)

                {

                    duel.Quit();

                    Console.WriteLine(duel.Player.Name + " fled the battle.");

                    break;

                }



                DuelAction action = actionChoice == 1

                ? DuelAction.Attack

                : actionChoice == 2

                ? DuelAction.Defend

                : DuelAction.SpecialAbility;



                try

                {

                    List<string> roundMessages = duel.PerformPlayerAction(action);

                    foreach (string msg in roundMessages)

                        Console.WriteLine(msg);

                }

                catch (SpecialAbilityCooldown ex)

                {

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine(ex.Message + " Choose another action.");

                    Console.ResetColor();

                }

                catch (MaxHealthException ex)

                {

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine(ex.Message + " Choose another action.");

                    Console.ResetColor();

                }

            }



            engine.RecordCompletedDuel(duel);

            Console.WriteLine("=== BATTLE FINISHED (" + duel.Outcome + ") ===");



            if (!string.IsNullOrEmpty(Logger.Instance.LastError))

            {

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("Log warning: " + Logger.Instance.LastError);

                Console.ResetColor();

            }

        }



        private static void ViewDuelHistoryFlow(GameEngine engine)

        {

            List<DuelSaveData> history = engine.GetDuelHistory();

            Console.WriteLine();

            if (history.Count == 0)

            {

                Console.WriteLine("No completed battles recorded yet.");

                return;

            }



            Console.WriteLine("Date | Player | Enemy | Outcome | Rounds");

            Console.WriteLine("--------------------+------------------+------------------+------------+-------");

            foreach (DuelSaveData d in history)

            {

                Console.WriteLine("{0:yyyy-MM-dd HH:mm} | {1,-16} | {2,-16} | {3,-10} | {4}",

                d.Date, Truncate(d.PlayerName, 16), Truncate(d.EnemyName, 16), d.Outcome, d.Rounds);

            }

        }



        private static void SaveBeforeExit(GameEngine engine)

        {

            try

            {

                engine.SaveCharacters();

                Console.WriteLine("Characters saved successfully.");

            }

            catch (Exception ex)

            {

                Console.WriteLine("Could not save characters on exit: " + ex.Message);

            }

        }



        private static int ReadIntInRange(string prompt, int min, int max)

        {

            while (true)

            {

                Console.Write(prompt);

                string input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)

                    return value;



                Console.WriteLine("Invalid input. Please enter a whole number between " + min + " and " + max + ".");

            }

        }



        private static string ReadNonEmptyString(string prompt)

        {

            while (true)

            {

                Console.Write(prompt);

                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))

                    return input.Trim();



                Console.WriteLine("Input cannot be empty. Please try again.");

            }

        }



        private static string Truncate(string value, int maxLength)

        {

            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)

                return value ?? "";

            return value.Substring(0, maxLength - 3) + "...";

        }

    }

}

