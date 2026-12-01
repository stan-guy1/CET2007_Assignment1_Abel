using System;
using System.Collections.Generic;

namespace CET2007_Assignment1_Abel
{
    /// <summary>
    /// Factory pattern: the only place that knows which concrete Character class matches each type
    /// name. Used for the menu, JSON loading, battle copies and random enemies.
    /// </summary>
    public static class CharacterFactory
    {
        public static readonly string[] TypeNames = { "Trooper", "BountyHunter", "ForceWielder" };

        private static readonly string[][] EnemyNames =
        {
            new[] { "Iron Guard", "Black Sentinel", "Rogue Champion" },
            new[] { "Shadow Marksman", "Bandit Sniper", "Dune Stalker" },
            new[] { "Dark Adept", "Hex Mystic", "Ash Sorcerer" }
        };

        public static Character Create(string type, int id, string name, int health, int attack, int defence)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Character type is required.", nameof(type));

            switch (type.Trim().ToLowerInvariant())
            {
                case "trooper":
                case "troops":
                    return new Troops(id, name, health, attack, defence);
                case "bountyhunter":
                case "bounty hunter":
                    return new BountyHunter(id, name, health, attack, defence);
                case "forcewielder":
                case "force wielder":
                    return new ForceWielder(id, name, health, attack, defence);
                default:
                    throw new ArgumentException("Unknown character type '" + type + "'.", nameof(type));
            }
        }

        /// <summary>Builds a Character from a JSON record. Invalid records throw ArgumentException.</summary>
        public static Character FromSaveData(CharacterDataSave data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            return Create(data.Type, data.Id, data.Name, data.Health, data.Attack, data.Defence);
        }

        /// <summary>Fresh full-health, cooldown-free copy so a duel never changes the saved roster.</summary>
        public static Character CreateCopy(Character original)
        {
            if (original == null)
                throw new ArgumentNullException(nameof(original));

            return Create(original.CharacterType, original.Id, original.Name,
                          original.MaxHealth, original.Attack, original.Defence);
        }

        public static Character CreateRandomEnemy(Random rng)
        {
            if (rng == null)
                throw new ArgumentNullException(nameof(rng));

            int typeIndex = rng.Next(TypeNames.Length);
            string[] names = EnemyNames[typeIndex];

            return Create(TypeNames[typeIndex], 0, names[rng.Next(names.Length)],
                          rng.Next(60, 101),   // health
                          rng.Next(12, 21),    // attack
                          rng.Next(3, 11));    // defence
        }

        public static List<Character> CreateDefaultRoster()
        {
            return new List<Character>
            {
                Create("Trooper", 1, "Sergeant Vale", 120, 18, 12),
                Create("Trooper", 2, "Corporal Dray", 110, 16, 14),
                Create("BountyHunter", 3, "Kessa", 85, 22, 6),
                Create("BountyHunter", 4, "Brann", 80, 24, 5),
                Create("ForceWielder", 5, "Aryn", 75, 20, 4),
                Create("ForceWielder", 6, "Selene", 80, 17, 5)
            };
        }
    }
}