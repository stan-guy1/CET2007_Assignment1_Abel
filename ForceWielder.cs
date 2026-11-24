using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Support fighter (the brief's "Mage"). Special: Force Heal - restores health.</summary>
    public class ForceWielder : Character
    {
        private const int HealAmount = 30;

        public ForceWielder(int id, string name, int health, int attack, int defence)
            : base(id, name, health, attack, defence) { }

        public override string CharacterType { get { return "ForceWielder"; } }
        public override string SpecialAbilityName { get { return "Force Heal"; } }

        protected override string PerformSpecial(Character target)
        {
            // Throws FullHealthException when already at full health (cooldown is then not started).
            int restored = RestoreHealth(HealAmount);
            return Name + " uses Force Heal and restores " + restored + " health!";
        }
    }
}
