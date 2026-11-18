using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Thrown when a heal is attempted on a character who is already at full health.</summary>
    public class FullHealthException : Exception
    {
        public string CharacterName { get; }

        public FullHealthException(string characterName)
            : base(characterName + " is already at full health.")
        {
            CharacterName = characterName;
        }
    }
}
