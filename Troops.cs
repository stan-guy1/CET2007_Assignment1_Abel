using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Heavy fighter (the brief's "Knight"). Special: Shield Bash - extra damage.</summary>
    public class Trooper : Character
    {
        private const int ShieldBashBonus = 10;

        public Trooper(int id, string name, int health, int attack, int defence)
            : base(id, name, health, attack, defence) { }

        public override string CharacterType { get { return "Trooper"; } }
        public override string SpecialAbilityName { get { return "Shield Bash"; } }

        protected override string PerformSpecial(Character target)
        {
            int damage = target.TakeDamage(CalculateDamage(Attack + ShieldBashBonus, target));
            return Name + " uses Shield Bash on " + target.Name + " for " + damage + " damage!";
        }
    }
}
