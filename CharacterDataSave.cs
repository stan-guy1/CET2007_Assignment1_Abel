using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>
    /// Plain data object written to / read from characters.json. Keeping JSON concerns out of the
    /// Character classes lets the factory validate every record on load.
    /// Health is the character's starting (maximum) health.
    /// </summary>
    public class CharacterDataSave
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
        public int Health { get; set; }
        public int Attack { get; set; }
        public int Defence { get; set; }

        public static CharacterDataSave FromCharacter(Character c)
        {
            return new CharacterDataSave
            {
                Id = c.Id,
                Name = c.Name,
                Type = c.CharacterType,
                Health = c.MaxHealth,
                Attack = c.Attack,
                Defence = c.Defence
            };
        }
    }
}
