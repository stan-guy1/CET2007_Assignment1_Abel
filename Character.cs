using System;                     // Core types (Math, ArgumentException, etc.)
using System.Collections.Generic; // Generic collections
using System.Linq;                // LINQ query methods
using System.Text;                // Text helpers
using System.Threading.Tasks;     // Async task types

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
        private const double DefendMultiplier = 0.5; // Defending halves incoming damage
        private int _health;                         // Current health, only changed inside this class

        // Constructor: validates all values before creating the character
        protected Character(int id, string name, int health, int attack, int defence)
        {
            if (id < 0)
                throw new ArgumentException("ID cannot be negative.", nameof(id));                // ID must be 0 or above
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));               // Name is required
            if (health <= 0)
                throw new ArgumentException("Health must be greater than zero.", nameof(health)); // Must start alive
            if (attack < 0)
                throw new ArgumentException("Attack cannot be negative.", nameof(attack));        // No negative attack
            if (defence < 0)
                throw new ArgumentException("Defence cannot be negative.", nameof(defence));      // No negative defence

            Id = id;
            Name = name.Trim();   // Remove extra spaces around the name
            MaxHealth = health;   // Starting health is also the maximum
            _health = health;     // Character starts at full health
            Attack = attack;
            Defence = defence;
        }

        public int Id { get; }                                                         // Unique character ID
        public string Name { get; }                                                    // Character's name
        public int MaxHealth { get; }                                                  // Highest health possible
        public int Attack { get; }                                                     // Attack power
        public int Defence { get; }                                                    // Reduces incoming damage
        public int Health { get { return _health; } }                                  // Read-only current health
        public bool IsAlive { get { return _health > 0; } }                            // True while health is above 0
        public bool IsDefending { get; private set; }                                  // True if next hit is halved
        public int SpecialCooldownRemaining { get; private set; }                      // Turns until special is ready
        public bool CanUseSpecial { get { return SpecialCooldownRemaining == 0; } }    // True when special is ready

        /// <summary>The type name shown to the user and stored in JSON (e.g. "Trooper").</summary>
        public abstract string CharacterType { get; }
        public abstract string SpecialAbilityName { get; } // Each subclass names its own special ability

        /// <summary>Normal attack: damage = Attack - target's Defence (minimum 1). Returns damage dealt.</summary>
        public int AttackTarget(Character target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target)); // Must have a target
            return target.TakeDamage(CalculateDamage(Attack, target));           // Work out and apply damage
        }

        /// <summary>Brace for impact: the next incoming attack deals half damage (rounded up).</summary>
        public void Defend()
        {
            IsDefending = true; // Next hit will be reduced
        }

        /// <summary>Applies damage (halved if defending, then defence wears off). Returns damage taken.</summary>
        public int TakeDamage(int damage)
        {
            if (damage < 0) damage = 0; // Damage can't heal the character

            if (IsDefending)
            {
                damage = (int)Math.Ceiling(damage * DefendMultiplier); // Halve damage, rounding up
                IsDefending = false;                                   // Defence only lasts one hit
            }

            _health = Math.Max(0, _health - damage); // Health can't go below 0
            return damage;                           // Return actual damage taken
        }

        /// <summary>Restores health up to MaxHealth. Throws MaxHealthException if already full.</summary>
        public int RestoreHealth(int amount)
        {
            if (_health >= MaxHealth)
                throw new MaxHealthException(Name); // Can't heal at full health

            int before = _health;                                            // Remember health before healing
            _health = Math.Min(MaxHealth, _health + Math.Max(0, amount));    // Heal without going over max
            return _health - before;                                         // Return amount actually healed
        }

        /// <summary>
        /// Template method: checks the cooldown, runs the subclass ability, then starts the cooldown.
        /// If the ability throws (e.g. MaxHealthException) the cooldown is NOT started.
        /// </summary>
        public string UseSpecialAbility(Character target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target)); // Must have a target
            if (SpecialCooldownRemaining > 0)
                throw new SpecialAbilityCooldown(SpecialAbilityName, SpecialCooldownRemaining); // Still on cooldown

            string result = PerformSpecial(target);          // Run the subclass's special ability
            SpecialCooldownRemaining = SpecialCooldownTurns; // Start the cooldown
            return result;                                   // Message describing what happened
        }

        /// <summary>Called by the Duel at the end of every round.</summary>
        public void TickCooldown()
        {
            if (SpecialCooldownRemaining > 0)
                SpecialCooldownRemaining--; // Count down one turn
        }

        protected abstract string PerformSpecial(Character target); // Each subclass defines its own special

        // Shared damage formula: power minus target's defence, always at least 1
        protected static int CalculateDamage(int power, Character target)
        {
            return Math.Max(1, power - target.Defence);
        }

        // Returns a multi-line summary of the character's stats
        public string GetInfo()
        {
            string special = CanUseSpecial
                ? "ready"
                : "cooldown: " + SpecialCooldownRemaining + " turn(s)"; // Show special status

            return "ID:       " + Id + Environment.NewLine +
                   "Name:     " + Name + Environment.NewLine +
                   "Type:     " + CharacterType + Environment.NewLine +
                   "Health:   " + Health + "/" + MaxHealth + Environment.NewLine +
                   "Attack:   " + Attack + Environment.NewLine +
                   "Defence:  " + Defence + Environment.NewLine +
                   "Special:  " + SpecialAbilityName + " (" + special + ")";
        }

        // Short one-line description, used in battle messages
        public override string ToString()
        {
            return Name + " (" + CharacterType + ") HP " + Health + "/" + MaxHealth;
        }
    }
}