using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    [TestClass]
    public class DuelTests
    {
        private sealed class FakeObserver : Iobserver
        {
            public List<string> Messages { get; } = new List<string>();
            public void Update(string message) { Messages.Add(message); }
        }

        [TestMethod]
        public void Attack_DamagesEnemyThenEnemyRetaliates()
        {
            var player = new Troops(1, "Hero", 100, 20, 10);
            var enemy = new BountyHunter(0, "Foe", 100, 10, 5);
            var duel = new Duel(player, enemy);

            duel.PerformPlayerAction(DuelAction.Attack);

            Assert.AreEqual(85, enemy.Health);   // 20 - 5 = 15
            Assert.AreEqual(99, player.Health);  // max(1, 10 - 10) = 1
            Assert.AreEqual(1, duel.Round);
            Assert.AreEqual(DuelOutcome.InProgress, duel.Outcome);
        }

        [TestMethod]
        public void Defend_ReducesTheEnemysNextAttack()
        {
            var player = new Troops(1, "Hero", 100, 20, 10);
            var enemy = new BountyHunter(0, "Foe", 100, 30, 5);   // raw damage 30 - 10 = 20
            var duel = new Duel(player, enemy);

            duel.PerformPlayerAction(DuelAction.Defend);

            Assert.AreEqual(90, player.Health);  // halved to 10
        }

        [TestMethod]
        public void KillingTheEnemy_EndsDuelWithoutACounterAttack()
        {
            var player = new Troops(1, "Hero", 100, 20, 10);
            var enemy = new BountyHunter(0, "Foe", 10, 10, 5);
            var duel = new Duel(player, enemy);

            duel.PerformPlayerAction(DuelAction.Attack);

            Assert.AreEqual(DuelOutcome.PlayerWon, duel.Outcome);
            Assert.IsTrue(duel.IsOver);
            Assert.AreEqual(100, player.Health);  // a dead enemy does not hit back
        }

        [TestMethod]
        public void PlayerDefeated_EnemyWins()
        {
            var player = new ForceWielder(1, "Weak", 1, 5, 0);
            var enemy = new Troops(0, "Brute", 100, 10, 5);
            var duel = new Duel(player, enemy);

            duel.PerformPlayerAction(DuelAction.Attack);

            Assert.AreEqual(DuelOutcome.EnemyWon, duel.Outcome);
        }
    }
}
