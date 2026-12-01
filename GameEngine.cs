using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CET2007_Assignment1_Abel
{
    /// <summary>
    /// Encapsulates character collection management, searching, sorting, persistence,
    /// and battle orchestration away from Program.cs.
    /// </summary>
    public class GameEngine
    {
        private readonly DataRepository _repository;
        private readonly Random _rng;
        private readonly List<Character> _characters;

        public GameEngine(DataRepository repository = null, int? seed = null)
        {
            _repository = repository ?? new DataRepository();
            _rng = seed.HasValue ? new Random(seed.Value) : new Random();
            _characters = new List<Character>();
        }

        public IReadOnlyList<Character> Characters { get { return _characters.AsReadOnly(); } }

        public string InitializeCharacters(out string statusMessage)
        {
            _characters.Clear();
            try
            {
                bool existed;
                List<Character> loaded = _repository.LoadCharacters(out existed);
                _characters.AddRange(loaded);
                statusMessage = existed
                    ? "Loaded " + _characters.Count + " character(s) from " + _repository.CharactersFilePath
                    : "Created default roster (" + _characters.Count + " characters) at " + _repository.CharactersFilePath;
                return statusMessage;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
            {
                List<Character> fallback = CharacterFactory.CreateDefaultRoster();
                _characters.AddRange(fallback);
                statusMessage = "Warning (" + ex.Message + "). Loaded fallback default roster in memory.";
                return statusMessage;
            }
        }

        public int GetNextId()
        {
            return _characters.Count == 0 ? 1 : _characters.Max(c => c.Id) + 1;
        }

        public Character AddCharacter(string type, string name, int health, int attack, int defence)
        {
            int id = GetNextId();
            Character created = CharacterFactory.Create(type, id, name, health, attack, defence);
            _characters.Add(created);
            SaveCharacters();
            return created;
        }

        public void SaveCharacters()
        {
            _repository.SaveCharacters(_characters);
        }

        public Character SearchByIdLinear(int id)
        {
            return CharacterAlgorithms.LinearSearchById(_characters, id);
        }

        public Character SearchByIdBinary(int id)
        {
            List<Character> sortedById = CharacterAlgorithms.BubbleSort(_characters, SortField.Id, descending: false);
            return CharacterAlgorithms.BinarySearchByIdSorted(sortedById, id);
        }

        public List<Character> SearchByName(string nameQuery)
        {
            return CharacterAlgorithms.LinearSearchByName(_characters, nameQuery);
        }

        public List<Character> SortCharacters(string algorithm, SortField field, bool descending)
        {
            if (string.Equals(algorithm, "selection", StringComparison.OrdinalIgnoreCase))
                return CharacterAlgorithms.SelectionSort(_characters, field, descending);

            return CharacterAlgorithms.BubbleSort(_characters, field, descending);
        }

        public Duel CreateDuel(Character playerTemplate)
        {
            if (playerTemplate == null)
                throw new ArgumentNullException(nameof(playerTemplate));

            Character playerCopy = CharacterFactory.CreateCopy(playerTemplate);
            Character enemy = CharacterFactory.CreateRandomEnemy(_rng);
            var duel = new Duel(playerCopy, enemy);
            duel.Attach(new DuelLogObserver());
            duel.Start();
            return duel;
        }

        public void RecordCompletedDuel(Duel duel)
        {
            if (duel == null)
                throw new ArgumentNullException(nameof(duel));

            if (duel.Outcome != DuelOutcome.InProgress)
            {
                _repository.SaveDuel(duel);
            }
        }

        public List<DuelSaveData> GetDuelHistory()
        {
            return _repository.LoadDuelsSafe();
        }
    }
}