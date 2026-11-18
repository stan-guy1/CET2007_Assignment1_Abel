using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Ranged fighter (the brief's "Archer"). Special: Power Shot - double attack power.</summary>
    public class BountyHunter : Character
    {
        private const int PowerShotMultiplier = 2;

        public BountyHunter(int id, string name, int health, int attack, int defence)
            : base(id, name, health, attack, defence) { }

        public override string CharacterType { get { return "BountyHunter"; } }
        public override string SpecialAbilityName { get { return "Power Shot"; } }

        protected override string PerformSpecial(Character target)
        {
            int damage = target.TakeDamage(CalculateDamage(Attack * PowerShotMultiplier, target));
            return Name + " fires a Power Shot at " + target.Name + " for " + damage + " damage!";
        }
    }
}
