using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FrameworkTest {
    [TestClass]
    public class UtilitiesTest {
        [TestMethod]
        public void ChooseRandom_Subset_SelectsAllElementsAndPreservesDistinctness() {
            int[] values = new[] { 0, 1, 2 };
            HashSet<int> seen = new();

            for (int i = 0; i < 200; i++) {
                int[] picked = Utilities.ChooseRandom(values, 1);
                Assert.AreEqual(1, picked.Length);
                seen.Add(picked[0]);
            }

            CollectionAssert.AreEquivalent(values, new List<int>(seen));

            int[] twoPicked = Utilities.ChooseRandom(values, 2);
            Assert.AreEqual(2, twoPicked.Length);
            Assert.AreNotEqual(twoPicked[0], twoPicked[1]);
            Assert.AreEqual(0, Utilities.ChooseRandom(values, 0).Length);
        }

        [TestMethod]
        public void ChooseRandom_InvalidArguments_Throw() {
            Assert.ThrowsException<ArgumentNullException>(() => Utilities.ChooseRandom<int>(null!));
            Assert.ThrowsException<ArgumentException>(() => Utilities.ChooseRandom(Array.Empty<int>()));
            Assert.ThrowsException<ArgumentNullException>(() => Utilities.ChooseRandom<int>(null!, 1));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Utilities.ChooseRandom(new[] { 1, 2 }, -1));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Utilities.ChooseRandom(new[] { 1, 2 }, 3));
        }
    }
}
