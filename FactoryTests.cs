using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    [TestClass]
    public class FactoryTests
    {
        [TestMethod]
        public void Create_ReturnsCorrectSubclassForEachType()
        {
            Assert.IsInstanceOfType(CharacterFactory.Create("Trooper", 1, "A", 10, 1, 1), typeof(Troops));
            Assert.IsInstanceOfType(CharacterFactory.Create("BountyHunter", 2, "B", 10, 1, 1), typeof(BountyHunter));
            Assert.IsInstanceOfType(CharacterFactory.Create("ForceWielder", 3, "C", 10, 1, 1), typeof(ForceWielder));
        }

        [TestMethod]
        public void Create_IsCaseInsensitiveAndIgnoresSpaces()
        {
            Assert.IsInstanceOfType(CharacterFactory.Create("  forcewielder ", 1, "A", 10, 1, 1), typeof(ForceWielder));
        }

        [TestMethod]
        public void Create_UnknownOrMissingType_ThrowsArgumentException()
        {
            Expect.Throws<ArgumentException>(() => CharacterFactory.Create("Dragon", 1, "X", 10, 1, 1));
            Expect.Throws<ArgumentException>(() => CharacterFactory.Create(null, 1, "X", 10, 1, 1));
        }

        [TestMethod]
        public void CreateCopy_GivesFullHealthAndNoCooldown()
        {
            Character original = CharacterFactory.Create("Trooper", 1, "Hero", 100, 20, 10);
            original.TakeDamage(70);
            original.UseSpecialAbility(CharacterFactory.Create("Trooper", 2, "Dummy", 500, 1, 1));

            Character copy = CharacterFactory.CreateCopy(original);

            Assert.AreEqual(100, copy.Health);
            Assert.IsTrue(copy.CanUseSpecial);
            Assert.AreEqual(original.Name, copy.Name);
            Assert.AreEqual(original.CharacterType, copy.CharacterType);
        }

        [TestMethod]
        public void CreateDefaultRoster_HasSixCharactersWithUniqueIds()
        {
            List<Character> roster = CharacterFactory.CreateDefaultRoster();

            Assert.AreEqual(6, roster.Count);
            Assert.AreEqual(6, new HashSet<int>(roster.ConvertAll(c => c.Id)).Count);
        }

        [TestMethod]
        public void CreateRandomEnemy_StaysWithinExpectedStatRanges()
        {
            var rng = new Random(42);
            for (int i = 0; i < 50; i++)
            {
                Character enemy = CharacterFactory.CreateRandomEnemy(rng);

                Assert.IsTrue(enemy.MaxHealth >= 60 && enemy.MaxHealth <= 100);
                Assert.IsTrue(enemy.Attack >= 12 && enemy.Attack <= 20);
                Assert.IsTrue(enemy.Defence >= 3 && enemy.Defence <= 10);
                CollectionAssert.Contains(CharacterFactory.TypeNames, enemy.CharacterType);
            }
        }
    }
}
