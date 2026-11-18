using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Thrown when a special ability is used while it is still on cooldown.</summary>
    public class SpecialAbilityOnCooldownException : Exception
    {
        public string AbilityName { get; }
        public int TurnsRemaining { get; }

        public SpecialAbilityOnCooldownException(string abilityName, int turnsRemaining)
            : base(abilityName + " is on cooldown for " + turnsRemaining + " more turn(s).")
        {
            AbilityName = abilityName;
            TurnsRemaining = turnsRemaining;
        }
    }
}
