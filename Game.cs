using System;
using System.Collections.Generic;
using System.IO;

namespace CET2007_Assignment1_Abel
namespace CET2007_Victor_Prevot_Assignment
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