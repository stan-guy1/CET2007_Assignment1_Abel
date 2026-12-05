using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CET2007_Assignment1_Abel
{
    [TestClass]
    public class CharacterTests
    {
        // Defence 5: a Trooper with attack 20 (for example) deals 20 - 5 = 15 on a normal attack.
        private static Character Dummy(int hp = 100)
        {
            return new BountyHunter(99, "Dummy", hp, 10, 5);
        }

        [TestMethod]
        public void Trooper_ShieldBash_DealsMoreDamageThanNormalAttack()
        {
            var trooper = new Troops(1, "Trooper", 100, 20, 10);
            Character normalTarget = Dummy();
            Character bashTarget = Dummy();

            int normal = trooper.AttackTarget(normalTarget);
            trooper.UseSpecialAbility(bashTarget);
            int bash = bashTarget.MaxHealth - bashTarget.Health;

            Assert.AreEqual(15, normal);  // 20 - 5
            Assert.AreEqual(25, bash);    // (20 + 10) - 5
            Assert.IsTrue(bash > normal);
        }

        [TestMethod]
        public void BountyHunter_PowerShot_DoublesAttackPower()
        {
            var hunter = new BountyHunter(1, "Hunter", 100, 20, 5);
            Character target = Dummy();

            hunter.UseSpecialAbility(target);

            Assert.AreEqual(65, target.Health); // 100 - (40 - 5)
        }

        [TestMethod]
        public void ForceWielder_Heal_RestoresHealthButNeverAboveMax()
        {
            var wounded = new ForceWielder(1, "Wounded", 100, 10, 5);
            var scratched = new ForceWielder(2, "Scratched", 100, 10, 5);
            wounded.TakeDamage(60);    // 40 HP
            scratched.TakeDamage(10);  // 90 HP

            wounded.UseSpecialAbility(Dummy());
            scratched.UseSpecialAbility(Dummy());

            Assert.AreEqual(70, wounded.Health);
            Assert.AreEqual(100, scratched.Health); // capped at MaxHealth
        }

        [TestMethod]
        public void ForceWielder_HealAtFullHealth_ThrowsAndDoesNotStartCooldown()
        {
            var healer = new ForceWielder(1, "Healer", 100, 10, 5);

            Expect.Throws<MaxHealthException>(() => healer.UseSpecialAbility(Dummy()));
            Assert.IsTrue(healer.CanUseSpecial);
        }

        [TestMethod]
        public void SpecialAbility_Cooldown_ThrowsUntilEnoughTurnsPass()
        {
            var troops = new Troops(1, "Trooper", 100, 20, 10);
            Character target = Dummy(1000);

            troops.UseSpecialAbility(target);
            var ex = Expect.Throws<SpecialAbilityCooldown>(() => troops.UseSpecialAbility(target));
            Assert.AreEqual(Character.SpecialCooldownTurns, ex.TurnsRemaining);

            for (int i = 0; i < Character.SpecialCooldownTurns; i++)
                troops.TickCooldown();

            Assert.IsTrue(troops.CanUseSpecial);
            troops.UseSpecialAbility(target); // works again
        }

        [TestMethod]
        public void Defend_HalvesOnlyTheNextAttack()
        {
            var attacker = new Troops(1, "Attacker", 100, 20, 10);
            var defender = new BountyHunter(2, "Defender", 100, 10, 5);

            defender.Defend();
            attacker.AttackTarget(defender);   // raw 15 -> ceil(7.5) = 8
            Assert.AreEqual(92, defender.Health);

            attacker.AttackTarget(defender);   // defence has worn off: full 15
            Assert.AreEqual(77, defender.Health);
        }

        [TestMethod]
        public void Constructor_RejectsInvalidValues()
        {
            Expect.Throws<ArgumentException>(() => new Troops(1, "   ", 100, 10, 5));  // blank name
            Expect.Throws<ArgumentException>(() => new Troops(1, "T", 0, 10, 5));      // no health
            Expect.Throws<ArgumentException>(() => new Troops(1, "T", 100, -1, 5));    // negative attack
        }
    }
}
