using System;
using System.Collections.Generic;
using System.IO;

namespace CET2007_Assignment1_Abel
{
    /// <summary>
    /// The console application: main menu, roster management, search, sort and the interactive duel.
    /// Program.cs only creates this class and calls Run().
    /// </summary>
    public class Game
    {
        private readonly SaveDataManager _saveData = new SaveDataManager();
        private readonly DuelLogObserver _logObserver = new DuelLogObserver();
        private readonly Random _rng = new Random();
        private List<Character> _roster = new List<Character>();

        // =====================================================================
        //  Entry point and main menu
        // =====================================================================

        public void Run()
        {
            try
            {
                Console.WriteLine("Welcome to the Console Duel System");
                LoadRoster();
                MainLoop();
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine();
                Console.WriteLine("Input closed - exiting.");
            }
        }

        private void MainLoop()
        {
            bool running = true;
            while (running)
            {
                ShowMenu();
                int choice = ReadInt("Select an option: ", 1, 9);

                try
                {
                    switch (choice)
                    {
                        case 1: ListCharacters(); break;
                        case 2: ViewCharacterDetails(); break;
                        case 3: SearchCharacters(); break;
                        case 4: SortCharacters(); break;
                        case 5: StartDuel(); break;
                        case 6: AddCharacter(); break;
                        case 7: ViewDuelHistory(); break;
                        case 8: SaveRoster(); break;
                        case 9: running = false; break;
                        default: Console.WriteLine("That feature has not been built yet."); break;
                    }
                }
                catch (InvalidDataException ex)
                {
                    Console.WriteLine();
                    Console.WriteLine("Data file problem: " + ex.Message);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Console.WriteLine();
                    Console.WriteLine("File error: " + ex.Message);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine();
                    Console.WriteLine("Invalid data: " + ex.Message);
                }

                if (running) WaitForEnter();
            }

            TrySaveRoster();
            Console.WriteLine("Goodbye!");
        }

        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== MAIN MENU ===");
            Console.WriteLine("  1) List all characters");
            Console.WriteLine("  2) View character details");
            Console.WriteLine("  3) Search characters");
            Console.WriteLine("  4) Sort characters");
            Console.WriteLine("  5) Start a duel");
            Console.WriteLine("  6) Add a new character");
            Console.WriteLine("  7) View duel history");
            Console.WriteLine("  8) Save characters");
            Console.WriteLine("  9) Exit");
        }

        // =====================================================================
        //  Loading and saving
        // =====================================================================

        private void LoadRoster()
        {
            try
            {
                _roster = _saveData.LoadCharacters();
                Console.WriteLine("Loaded " + _roster.Count + " character(s) from characters.json.");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No character file found - creating the default roster.");
                _roster = CharacterFactory.CreateDefaultRoster();
                TrySaveRoster();
            }
            catch (InvalidDataException ex)
            {
                Console.WriteLine("The character file is damaged: " + ex.Message);
                Console.WriteLine("Using the default roster instead (the damaged file is replaced on the next save).");
                _roster = CharacterFactory.CreateDefaultRoster();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine("Could not read the character file: " + ex.Message);
                Console.WriteLine("Using the default roster instead.");
                _roster = CharacterFactory.CreateDefaultRoster();
            }
        }

        private void SaveRoster()
        {
            _saveData.SaveCharacters(_roster);
            Console.WriteLine("Characters saved to " + _saveData.CharactersPath);
        }

        private void TrySaveRoster()
        {
            try
            {
                SaveRoster();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine("Could not save characters: " + ex.Message);
            }
        }

        // =====================================================================
        //  Menu actions and display helpers
        // =====================================================================

        private void ListCharacters()
        {
            Console.WriteLine();
            Console.WriteLine("=== ALL CHARACTERS ===");
            PrintCharacterTable(_roster);
        }

        private static void PrintCharacterTable(List<Character> characters)
        {
            Console.WriteLine(string.Format("{0,-5}{1,-16}{2,-14}{3,10}{4,6}{5,6}",
                "ID", "Name", "Type", "HP", "ATK", "DEF"));
            Console.WriteLine(new string('-', 57));

            if (characters.Count == 0)
            {
                Console.WriteLine("(no characters)");
                return;
            }

            foreach (Character c in characters)
            {
                Console.WriteLine(string.Format("{0,-5}{1,-16}{2,-14}{3,10}{4,6}{5,6}",
                    c.Id, c.Name, c.CharacterType, c.Health + "/" + c.MaxHealth, c.Attack, c.Defence));
            }
        }

        private void SortCharacters()
        {
            Console.WriteLine();
            Console.WriteLine("=== SORT ===");
            Console.WriteLine("  Sort by: 1) ID  2) Name  3) Health  4) Attack  5) Defence");
            int field = ReadInt("Field: ", 1, 5);
            Console.WriteLine("  Order: 1) Ascending  2) Descending");
            int order = ReadInt("Order: ", 1, 2);
            Console.WriteLine("  Algorithm: 1) Bubble sort  2) Insertion sort");
            int algorithm = ReadInt("Algorithm: ", 1, 2);

            Comparison<Character> comparison;
            switch (field)
            {
                case 1: comparison = CompareById; break;
                case 2: comparison = CompareByName; break;
                case 3: comparison = CompareByHealth; break;
                case 4: comparison = CompareByAttack; break;
                default: comparison = CompareByDefence; break;
            }

            if (order == 2)
            {
                Comparison<Character> ascending = comparison;
                comparison = (a, b) => ascending(b, a);
            }

            // Sort a copy so the roster keeps its original order.
            List<Character> sorted = new List<Character>(_roster);
            string algorithmName;
            if (algorithm == 1)
            {
                BubbleSort(sorted, comparison);
                algorithmName = "Bubble Sort";
            }
            else
            {
                InsertionSort(sorted, comparison);
                algorithmName = "Insertion Sort";
            }

            Console.WriteLine();
            Console.WriteLine("Sorted with " + algorithmName + ":");
            PrintCharacterTable(sorted);
        }

        private void ViewCharacterDetails()
        {
            int id = ReadInt("Enter character ID: ", 0, int.MaxValue);
            Character found = FindByIdBinary(id);

            Console.WriteLine();
            if (found == null)
                Console.WriteLine("No character with ID " + id + ".");
            else
                Console.WriteLine(found.GetInfo());
        }

        private void SearchCharacters()
        {
            Console.WriteLine();
            Console.WriteLine("=== SEARCH ===");
            Console.WriteLine("  1) By ID   (binary search)");
            Console.WriteLine("  2) By name (linear search, partial match)");
            Console.WriteLine("  3) By type (linear search)");
            int mode = ReadInt("Search by: ", 1, 3);

            List<Character> results = new List<Character>();
            switch (mode)
            {
                case 1:
                    int id = ReadInt("Enter ID: ", 0, int.MaxValue);
                    Character found = FindByIdBinary(id);
                    if (found != null) results.Add(found);
                    break;
                case 2:
                    string text = ReadNonEmpty("Enter name (or part of it): ");
                    results = LinearSearchByName(_roster, text);
                    break;
                default:
                    string type = ChooseCharacterType();
                    results = LinearSearchByType(_roster, type);
                    break;
            }

            Console.WriteLine();
            Console.WriteLine(results.Count + " result(s):");
            PrintCharacterTable(results);
        }

        private static string ChooseCharacterType()
        {
            Console.WriteLine("  1) Trooper  2) BountyHunter  3) ForceWielder");
            int choice = ReadInt("Type: ", 1, 3);
            return CharacterFactory.TypeNames[choice - 1];
        }

        private void AddCharacter()
        {
            Console.WriteLine();
            Console.WriteLine("=== ADD CHARACTER ===");
            string name = ReadNonEmpty("Name: ");
            string type = ChooseCharacterType();
            int health = ReadInt("Health (1-500): ", 1, 500);
            int attack = ReadInt("Attack (1-100): ", 1, 100);
            int defence = ReadInt("Defence (0-100): ", 0, 100);

            Character created = CharacterFactory.Create(type, NextId(), name, health, attack, defence);
            _roster.Add(created);
            Console.WriteLine("Added " + created + " with ID " + created.Id + ".");
            SaveRoster();
        }

        private int NextId()
        {
            int max = 0;
            foreach (Character c in _roster)
                if (c.Id > max) max = c.Id;
            return max + 1;
        }

        private void ViewDuelHistory()
        {
            Console.WriteLine();
            Console.WriteLine("=== DUEL HISTORY ===");

            List<DuelSaveData> history = _saveData.LoadDuelHistory();
            Console.WriteLine(string.Format("{0,-18}{1,-16}{2,-16}{3,-12}{4,6}",
                "Date", "Player", "Enemy", "Outcome", "Rounds"));
            Console.WriteLine(new string('-', 68));

            if (history.Count == 0)
            {
                Console.WriteLine("(no duels recorded yet)");
                return;
            }

            foreach (DuelSaveData d in history)
            {
                Console.WriteLine(string.Format("{0,-18}{1,-16}{2,-16}{3,-12}{4,6}",
                    d.Date.ToString("yyyy-MM-dd HH:mm"), d.PlayerName, d.EnemyName, d.Outcome, d.Rounds));
            }
        }

        // =====================================================================
        //  The duel
        // =====================================================================

        private void StartDuel()
        {
            if (_roster.Count == 0)
            {
                Console.WriteLine("There are no characters to fight with - add one first.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("=== CHOOSE YOUR FIGHTER ===");
            PrintCharacterTable(_roster);
            int id = ReadInt("Enter the ID of the character to fight with: ", 0, int.MaxValue);

            Character selected = FindByIdBinary(id);
            if (selected == null)
            {
                Console.WriteLine("No character with ID " + id + ".");
                return;
            }

            Character player = CharacterFactory.CreateCopy(selected);
            Character enemy = CharacterFactory.CreateRandomEnemy(_rng);

            Duel duel = new Duel(player, enemy);
            duel.Attach(_logObserver);
            Logger.Instance.ClearError();
            duel.Start();

            Console.WriteLine();
            Console.WriteLine("=== DUEL ===");
            Console.WriteLine(player.Name + " the " + player.CharacterType + " faces " +
                              enemy.Name + " the " + enemy.CharacterType + "!");

            while (!duel.IsOver)
            {
                ShowDuelStatus(duel);
                Console.WriteLine("  1) Attack");
                Console.WriteLine("  2) Defend");
                Console.WriteLine("  3) " + player.SpecialAbilityName + " (" +
                                  (player.CanUseSpecial ? "ready" : "cooldown: " + player.SpecialCooldownRemaining) + ")");
                Console.WriteLine("  4) View character info");
                Console.WriteLine("  5) Quit duel");

                int choice = ReadInt("Action: ", 1, 5);

                switch (choice)
                {
                    case 1:
                        PrintMessages(duel.PerformPlayerAction(DuelAction.Attack));
                        break;
                    case 2:
                        PrintMessages(duel.PerformPlayerAction(DuelAction.Defend));
                        break;
                    case 3:
                        try
                        {
                            PrintMessages(duel.PerformPlayerAction(DuelAction.SpecialAbility));
                        }
                        catch (SpecialAbilityOnCooldownException ex)
                        {
                            Console.WriteLine("  " + ex.Message + " Choose another action.");
                        }
                        catch (FullHealthException ex)
                        {
                            Console.WriteLine("  " + ex.Message + " Choose another action.");
                        }
                        break;
                    case 4:
                        Console.WriteLine();
                        Console.WriteLine("Your character:");
                        Console.WriteLine(player.GetInfo());
                        Console.WriteLine();
                        Console.WriteLine("Enemy:");
                        Console.WriteLine(enemy.GetInfo());
                        break;
                    case 5:
                        if (ReadYesNo("Really quit this duel?"))
                        {
                            duel.Quit();
                            Console.WriteLine("  " + player.Name + " fled the duel.");
                        }
                        break;
                }
            }

            SaveDuelResult(duel);
        }

        private void SaveDuelResult(Duel duel)
        {
            try
            {
                string warning = _saveData.AppendDuelResult(DuelSaveData.FromDuel(duel));
                if (warning != null) Console.WriteLine(warning);
                Console.WriteLine();
                Console.WriteLine("Duel result saved to " + _saveData.DuelsPath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine("Could not save the duel result: " + ex.Message);
            }

            if (Logger.Instance.LastError != null)
                Console.WriteLine("Warning: the duel log could not be fully written (" + Logger.Instance.LastError + ").");
            else
                Console.WriteLine("Duel log written to " + Logger.Instance.FilePath);
        }

        private static void ShowDuelStatus(Duel duel)
        {
            Console.WriteLine();
            Console.WriteLine("--- Round " + (duel.Round + 1) + " ---");
            PrintCombatant("YOU  ", duel.Player);
            PrintCombatant("ENEMY", duel.Enemy);
        }

        private static void PrintCombatant(string label, Character c)
        {
            string state = c.IsDefending ? " (defending)" : "";
            Console.WriteLine(label + " " + c.Name.PadRight(16) + c.CharacterType.PadRight(14) +
                              "HP " + c.Health.ToString().PadLeft(3) + "/" + c.MaxHealth.ToString().PadRight(3) +
                              " " + HealthBar(c) + state);
        }

        private static string HealthBar(Character c)
        {
            const int width = 20;
            int filled = (int)Math.Round((double)c.Health / c.MaxHealth * width);
            return "[" + new string('#', filled) + new string('-', width - filled) + "]";
        }

        private static void PrintMessages(List<string> messages)
        {
            foreach (string message in messages)
                Console.WriteLine("  " + message);
        }

        // =====================================================================
        //  Search algorithms (manual implementations)
        // =====================================================================

        /// <summary>Binary search needs sorted data, so sort a copy by ID first, then search it. O(log n).</summary>
        private Character FindByIdBinary(int id)
        {
            List<Character> sortedById = new List<Character>(_roster);
            InsertionSort(sortedById, CompareById);

            int index = BinarySearchById(sortedById, id);
            return index < 0 ? null : sortedById[index];
        }

        /// <summary>
        /// Binary search by ID. The list MUST already be sorted by ID (ascending).
        /// Returns the index of the match, or -1 if not found. O(log n).
        /// </summary>
        public static int BinarySearchById(List<Character> sortedById, int id)
        {
            int low = 0;
            int high = sortedById.Count - 1;

            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                int midId = sortedById[mid].Id;

                if (midId == id) return mid;
                if (midId < id) low = mid + 1;
                else high = mid - 1;
            }
            return -1;
        }

        public static List<Character> LinearSearchByName(List<Character> characters, string text)
        {
            List<Character> matches = new List<Character>();
            foreach (Character c in characters)
                if (c.Name.IndexOf(text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                    matches.Add(c);
            return matches;
        }

        public static List<Character> LinearSearchByType(List<Character> characters, string type)
        {
            List<Character> matches = new List<Character>();
            foreach (Character c in characters)
                if (string.Equals(c.CharacterType, type, StringComparison.OrdinalIgnoreCase))
                    matches.Add(c);
            return matches;
        }

        // =====================================================================
        //  Sorting algorithms (manual implementations) and comparers
        // =====================================================================

        /// <summary>Bubble sort with early exit. Stable, O(n^2).</summary>
        public static void BubbleSort(List<Character> list, Comparison<Character> comparison)
        {
            int n = list.Count;
            for (int pass = 0; pass < n - 1; pass++)
            {
                bool swapped = false;
                for (int i = 0; i < n - 1 - pass; i++)
                {
                    if (comparison(list[i], list[i + 1]) > 0)
                    {
                        Character temp = list[i];
                        list[i] = list[i + 1];
                        list[i + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        /// <summary>Insertion sort. Stable, O(n^2) worst case.</summary>
        public static void InsertionSort(List<Character> list, Comparison<Character> comparison)
        {
            for (int i = 1; i < list.Count; i++)
            {
                Character key = list[i];
                int j = i - 1;
                while (j >= 0 && comparison(list[j], key) > 0)
                {
                    list[j + 1] = list[j];
                    j--;
                }
                list[j + 1] = key;
            }
        }

        public static int CompareById(Character a, Character b) { return a.Id.CompareTo(b.Id); }
        public static int CompareByName(Character a, Character b) { return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase); }
        public static int CompareByHealth(Character a, Character b) { return a.Health.CompareTo(b.Health); }
        public static int CompareByAttack(Character a, Character b) { return a.Attack.CompareTo(b.Attack); }
        public static int CompareByDefence(Character a, Character b) { return a.Defence.CompareTo(b.Defence); }

        // =====================================================================
        //  Validated console input
        // =====================================================================

        private static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();
            if (line == null)
                throw new EndOfStreamException("Input stream was closed.");
            return line;
        }

        /// <summary>Keeps asking until the user enters a whole number between min and max.</summary>
        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                string input = ReadLine(prompt).Trim();
                int value;

                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine("  Invalid input - please enter a whole number.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine("  Please enter a number between " + min + " and " + max + ".");
                    continue;
                }

                return value;
            }
        }

        private static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                string input = ReadLine(prompt).Trim();
                if (input.Length > 0) return input;
                Console.WriteLine("  This field cannot be empty.");
            }
        }

        private static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                string input = ReadLine(prompt + " (y/n): ").Trim().ToLowerInvariant();
                if (input == "y" || input == "yes") return true;
                if (input == "n" || input == "no") return false;
                Console.WriteLine("  Please answer y or n.");
            }
        }

        private static void WaitForEnter()
        {
            ReadLine(Environment.NewLine + "Press Enter to continue...");
        }
    }
}
