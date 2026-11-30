using System;
using System.Collections.Generic;
using System.Linq;

namespace CET2007_Assignment1_Abel
{
    [TestClass]
    public class SortSearchTests
    {
        // Every sort test runs against BOTH hand-written algorithms.
        private static readonly Action<List<Character>, Comparison<Character>>[] SortAlgorithms =
        {
            Game.BubbleSort,
            Game.InsertionSort
        };

        private static List<Character> Sample()
        {
            return new List<Character>
            {
                new Trooper(3, "Cara", 100, 10, 5),
                new BountyHunter(1, "Alan", 60, 10, 5),
                new ForceWielder(4, "Bea", 80, 10, 5),
                new Trooper(2, "Dan", 120, 10, 5)
            };
        }

        [TestMethod]
        public void Sort_ByHealthAscending()
        {
            foreach (var sort in SortAlgorithms)
            {
                List<Character> list = Sample();

                sort(list, Game.CompareByHealth);

                CollectionAssert.AreEqual(new[] { 60, 80, 100, 120 }, list.Select(c => c.Health).ToArray());
            }
        }

        [TestMethod]
        public void Sort_ByNameDescending()
        {
            foreach (var sort in SortAlgorithms)
            {
                List<Character> list = Sample();

                sort(list, (a, b) => Game.CompareByName(b, a));

                CollectionAssert.AreEqual(new[] { "Dan", "Cara", "Bea", "Alan" }, list.Select(c => c.Name).ToArray());
            }
        }

        [TestMethod]
        public void Sort_EmptyAndSingleItemLists_AreUnchanged()
        {
            foreach (var sort in SortAlgorithms)
            {
                var empty = new List<Character>();
                var single = new List<Character> { new Trooper(1, "Solo", 10, 1, 1) };

                sort(empty, Game.CompareById);
                sort(single, Game.CompareById);

                Assert.AreEqual(0, empty.Count);
                Assert.AreEqual(1, single.Count);
            }
        }

        [TestMethod]
        public void BinarySearchById_FindsExistingIdAndReturnsMinusOneWhenMissing()
        {
            List<Character> list = Sample();
            Game.InsertionSort(list, Game.CompareById);   // binary search needs sorted data: IDs 1,2,3,4

            Assert.AreEqual(2, Game.BinarySearchById(list, 3));
            Assert.AreEqual(0, Game.BinarySearchById(list, 1));
            Assert.AreEqual(-1, Game.BinarySearchById(list, 42));
        }

        [TestMethod]
        public void LinearSearchByName_IsCaseInsensitiveAndPartial()
        {
            List<Character> matches = Game.LinearSearchByName(Sample(), "AN"); // Alan, Dan

            Assert.AreEqual(2, matches.Count);
            Assert.IsTrue(matches.Any(c => c.Name == "Alan"));
            Assert.IsTrue(matches.Any(c => c.Name == "Dan"));
        }

        [TestMethod]
        public void LinearSearchByType_ReturnsOnlyThatType()
        {
            List<Character> troopers = Game.LinearSearchByType(Sample(), "trooper");

            Assert.AreEqual(2, troopers.Count);
            foreach (Character c in troopers)
                Assert.AreEqual("Trooper", c.CharacterType);
        }
    }
}
