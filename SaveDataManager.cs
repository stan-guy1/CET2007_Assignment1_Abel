using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class SaveDataManager
{
    /// <summary>
    /// Reads and writes the JSON files. Error contract (what callers should catch):
    ///   FileNotFoundException      - characters.json does not exist
    ///   InvalidDataException       - file exists but is malformed / contains invalid characters
    ///   IOException / UnauthorizedAccessException - disk or permission problems
    /// </summary>
    public class SaveDataManager
    {
        private static readonly JsonSerializerOptions Options =
            new JsonSerializerOptions { WriteIndented = true };

        private readonly string _charactersPath;
        private readonly string _duelsPath;

        public SaveDataManager()
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"))
        {
        }

        public SaveDataManager(string dataDirectory)
        {
            if (string.IsNullOrWhiteSpace(dataDirectory))
                throw new ArgumentException("Data directory cannot be empty.", nameof(dataDirectory));

            _charactersPath = Path.Combine(dataDirectory, "characters.json");
            _duelsPath = Path.Combine(dataDirectory, "duels.json");
        }

        public string CharactersPath { get { return _charactersPath; } }
        public string DuelsPath { get { return _duelsPath; } }

        // ---------- Characters ----------

        public void SaveCharacters(IEnumerable<Character> characters)
        {
            if (characters == null) throw new ArgumentNullException(nameof(characters));

            List<CharacterSaveData> records = new List<CharacterSaveData>();
            foreach (Character c in characters)
                records.Add(CharacterSaveData.FromCharacter(c));

            WriteJson(_charactersPath, records);
        }

        public List<Character> LoadCharacters()
        {
            if (!File.Exists(_charactersPath))
                throw new FileNotFoundException("Character file not found.", _charactersPath);

            List<CharacterSaveData> records = ReadJson<CharacterSaveData>(_charactersPath);
            if (records.Count == 0)
                throw new InvalidDataException("characters.json contains no characters.");

            List<Character> characters = new List<Character>();
            HashSet<int> seenIds = new HashSet<int>();

            foreach (CharacterSaveData record in records)
            {
                Character character;
                try
                {
                    character = CharacterFactory.FromSaveData(record);
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidDataException("Invalid character record: " + ex.Message, ex);
                }

                if (!seenIds.Add(character.Id))
                    throw new InvalidDataException("Duplicate character ID " + character.Id + " in characters.json.");

                characters.Add(character);
            }

            return characters;
        }

        // ---------- Duel history ----------

        /// <summary>
        /// Adds one result to duels.json. If the existing history file is damaged it is copied to
        /// duels.json.corrupt and a new history is started. Returns a warning message, or null.
        /// </summary>
        public string AppendDuelResult(DuelSaveData record)
        {
            if (record == null) throw new ArgumentNullException(nameof(record));

            string warning = null;
            List<DuelSaveData> history;

            try
            {
                history = LoadDuelHistory();
            }
            catch (InvalidDataException)
            {
                File.Copy(_duelsPath, _duelsPath + ".corrupt", true);
                history = new List<DuelSaveData>();
                warning = "The duel history file was damaged; a backup was saved as duels.json.corrupt and a new history was started.";
            }

            history.Add(record);
            WriteJson(_duelsPath, history);
            return warning;
        }

        /// <summary>A missing history file is not an error - it simply means no duels yet.</summary>
        public List<DuelSaveData> LoadDuelHistory()
        {
            if (!File.Exists(_duelsPath))
                return new List<DuelSaveData>();

            return ReadJson<DuelSaveData>(_duelsPath);
        }


        // ---------- Duel history ----------

        /// <summary>
        /// Adds one result to duels.json. If the existing history file is damaged it is copied to
        /// duels.json.corrupt and a new history is started. Returns a warning message, or null.
        /// </summary>
        public string AppendDuelResult(DuelSaveData record)
        {
            if (record == null) throw new ArgumentNullException(nameof(record));

            string warning = null;
            List<DuelSaveData> history;

            try
            {
                history = LoadDuelHistory();
            }
            catch (InvalidDataException)
            {
                File.Copy(_duelsPath, _duelsPath + ".corrupt", true);
                history = new List<DuelSaveData>();
                warning = "The duel history file was damaged; a backup was saved as duels.json.corrupt and a new history was started.";
            }

            history.Add(record);
            WriteJson(_duelsPath, history);
            return warning;
        }

        /// <summary>A missing history file is not an error - it simply means no duels yet.</summary>
        public List<DuelSaveData> LoadDuelHistory()
        {
            if (!File.Exists(_duelsPath))
                return new List<DuelSaveData>();

            return ReadJson<DuelSaveData>(_duelsPath);
        }

        // ---------- Shared JSON helpers ----------

        private static void WriteJson<T>(string path, List<T> items)
        {
            string directory = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(path, JsonSerializer.Serialize(items, Options));
        }

        private static List<T> ReadJson<T>(string path)
        {
            string json = File.ReadAllText(path);

            List<T> items;
            try
            {
                items = JsonSerializer.Deserialize<List<T>>(json, Options);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(Path.GetFileName(path) + " is not valid JSON: " + ex.Message, ex);
            }

            if (items == null)
                throw new InvalidDataException(Path.GetFileName(path) + " contains no data.");

            return items;
        }
    }
