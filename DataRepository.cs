using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace CET2007_Assignment1_Abel
{
    /// <summary>
    /// Handles saving and loading character and duel records as JSON, safely handling
    /// missing files, empty files, malformed JSON, and invalid character entries.
    /// </summary>
    public class DataRepository
    {
        public string CharactersFilePath { get; }
        public string DuelsFilePath { get; }

        public DataRepository()
            : this(
                  Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "characters.json"),
                  Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "duels.json"))
        {
        }

        public DataRepository(string charactersFilePath, string duelsFilePath)
        {
            if (string.IsNullOrWhiteSpace(charactersFilePath))
                throw new ArgumentException("Characters file path cannot be empty.", nameof(charactersFilePath));
            if (string.IsNullOrWhiteSpace(duelsFilePath))
                throw new ArgumentException("Duels file path cannot be empty.", nameof(duelsFilePath));

            CharactersFilePath = charactersFilePath;
            DuelsFilePath = duelsFilePath;
        }

        public void SaveCharacters(IEnumerable<Character> characters)
        {
            if (characters == null)
                throw new ArgumentNullException(nameof(characters));

            var records = new List<CharacterDataSave>();
            foreach (Character c in characters)
            {
                records.Add(CharacterDataSave.FromCharacter(c));
            }

            WriteJsonFile(CharactersFilePath, records);
        }

        /// <summary>
        /// Loads characters from JSON. If the file does not exist, creates and returns the default roster.
        /// If the file is malformed or contains invalid records, throws InvalidDataException.
        /// </summary>
        public List<Character> LoadCharacters(out bool loadedFromExistingFile)
        {
            loadedFromExistingFile = false;

            if (!File.Exists(CharactersFilePath))
            {
                List<Character> defaults = CharacterFactory.CreateDefaultRoster();
                SaveCharacters(defaults);
                return defaults;
            }

            List<CharacterDataSave> records = ReadJsonFile<List<CharacterDataSave>>(CharactersFilePath);
            if (records == null)
                throw new InvalidDataException("Characters JSON file was empty or null.");

            var characters = new List<Character>();
            foreach (CharacterDataSave record in records)
            {
                try
                {
                    characters.Add(CharacterFactory.FromSaveData(record));
                }
                catch (Exception ex)
                {
                    throw new InvalidDataException("Invalid character record in JSON: " + ex.Message, ex);
                }
            }

            loadedFromExistingFile = true;
            return characters;
        }

        public void SaveDuel(Duel duel)
        {
            if (duel == null)
                throw new ArgumentNullException(nameof(duel));

            List<DuelSaveData> history = LoadDuelsSafe();
            history.Add(DuelSaveData.FromDuel(duel));
            WriteJsonFile(DuelsFilePath, history);
        }

        public List<DuelSaveData> LoadDuelsSafe()
        {
            if (!File.Exists(DuelsFilePath))
                return new List<DuelSaveData>();

            try
            {
                List<DuelSaveData> history = ReadJsonFile<List<DuelSaveData>>(DuelsFilePath);
                return history ?? new List<DuelSaveData>();
            }
            catch (Exception ex)
            {
                Logger.Instance.Log("Warning: Failed to read duels JSON (" + ex.Message + "). Starting fresh history.");
                return new List<DuelSaveData>();
            }
        }

        private static void WriteJsonFile<T>(string filePath, T data)
        {
            string fullPath = Path.GetFullPath(filePath);
            string directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var serializer = new DataContractJsonSerializer(typeof(T));
            using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                serializer.WriteObject(stream, data);
            }
        }

        private static T ReadJsonFile<T>(string filePath)
        {
            string fullPath = Path.GetFullPath(filePath);
            string content = File.ReadAllText(fullPath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(content))
                throw new InvalidDataException("JSON file '" + filePath + "' is empty.");

            try
            {
                var serializer = new DataContractJsonSerializer(typeof(T));
                byte[] bytes = Encoding.UTF8.GetBytes(content);
                using (var stream = new MemoryStream(bytes))
                {
                    return (T)serializer.ReadObject(stream);
                }
            }
            catch (SerializationException ex)
            {
                throw new InvalidDataException("Malformed JSON in '" + filePath + "': " + ex.Message, ex);
            }
        }
    }
}