using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>
    /// Abstract base class for every fighter. Shared state and rules live here (encapsulated behind
    /// read-only properties); each subclass supplies its own special ability (polymorphism).
    /// </summary>
    public abstract class Character
    {
        /// <summary>After a special ability is used it cannot be used again for this many turns, keeps its fair.</summary>
        public const int SpecialCooldownTurns = 3;

        private const double DefendMultiplier = 0.5;

        private int _health;

        protected Character(int id, string name, int health, int attack, int defence)
        {
            if (id < 0)
                throw new ArgumentException("ID cannot be negative.", nameof(id));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            if (health <= 0)
                throw new ArgumentException("Health must be greater than zero.", nameof(health));
            if (attack < 0)
                throw new ArgumentException("Attack cannot be negative.", nameof(attack));
            if (defence < 0)
                throw new ArgumentException("Defence cannot be negative.", nameof(defence));

            Id = id;
            Name = name.Trim();
            MaxHealth = health;
            _health = health;
            Attack = attack;
            Defence = defence;
        }

        public int Id { get; }
        public string Name { get; }
        public int MaxHealth { get; }
        public int Attack { get; }
        public int Defence { get; }
        public int Health { get { return _health; } }
        public bool IsAlive { get { return _health > 0; } }
        public bool IsDefending { get; private set; }
        public int SpecialCooldownRemaining { get; private set; }
        public bool CanUseSpecial { get { return SpecialCooldownRemaining == 0; } }

        /// <summary>The type name shown to the user and stored in JSON (e.g. "Trooper").</summary>
        public abstract string CharacterType { get; }
        public abstract string SpecialAbilityName { get; }

        /// <summary>Normal attack: damage = Attack - target's Defence (minimum 1). Returns damage dealt.</summary>
        public int AttackTarget(Character target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            return target.TakeDamage(CalculateDamage(Attack, target));
        }

        /// <summary>Brace for impact: the next incoming attack deals half damage (rounded up).</summary>
        public void Defend()
        {
            IsDefending = true;
        }

        /// <summary>Applies damage (halved if defending, then defence wears off). Returns damage taken.</summary>
        public int TakeDamage(int damage)
        {
            if (damage < 0) damage = 0;

            if (IsDefending)
            {
                damage = (int)Math.Ceiling(damage * DefendMultiplier);
                IsDefending = false;
            }

            _health = Math.Max(0, _health - damage);
            return damage;
        }

        /// <summary>Restores health up to MaxHealth. Throws MaxHealthException if already full.</summary>
        public int RestoreHealth(int amount)
        {
            if (_health >= MaxHealth)
                throw new MaxHealthException(Name);

            int before = _health;
            _health = Math.Min(MaxHealth, _health + Math.Max(0, amount));
            return _health - before;
        }

        /// <summary>
        /// Template method: checks the cooldown, runs the subclass ability, then starts the cooldown.
        /// If the ability throws (e.g. MaxHealthException) the cooldown is NOT started.
        /// </summary>
        public string UseSpecialAbility(Character target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (SpecialCooldownRemaining > 0)
                throw new SpecialAbilityCooldown(SpecialAbilityName, SpecialCooldownRemaining);

            string result = PerformSpecial(target);
            SpecialCooldownRemaining = SpecialCooldownTurns;
            return result;
        }

        /// <summary>Called by the Duel at the end of every round.</summary>
        public void TickCooldown()
        {
            if (SpecialCooldownRemaining > 0)
                SpecialCooldownRemaining--;
        }

        protected abstract string PerformSpecial(Character target);

        protected static int CalculateDamage(int power, Character target)
        {
            return Math.Max(1, power - target.Defence);
        }

        public string GetInfo()
        {
            string special = CanUseSpecial
                ? "ready"
                : "cooldown: " + SpecialCooldownRemaining + " turn(s)";

            return "ID:       " + Id + Environment.NewLine +
                   "Name:     " + Name + Environment.NewLine +
                   "Type:     " + CharacterType + Environment.NewLine +
                   "Health:   " + Health + "/" + MaxHealth + Environment.NewLine +
                   "Attack:   " + Attack + Environment.NewLine +
                   "Defence:  " + Defence + Environment.NewLine +
                   "Special:  " + SpecialAbilityName + " (" + special + ")";
        }

        public override string ToString()
        {
            return Name + " (" + CharacterType + ") HP " + Health + "/" + MaxHealth;
        }
    }
}