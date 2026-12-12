using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using System;
using Framework.Games;

namespace FrameworkTest {
    [TestClass]
    public class OmahaHighLowTest {
        [TestMethod]
        public void TestCalculateEquity() {
            var testData = new[] {
                new {
                    Board = "KcQcTh4d",
                    HoleCards = new string[] { "AcAsJcTs", "KdKh7d2s" },
                    Equities = new HighLowEquity[] {
                        new(new Rational(4, 5), new Rational(4, 5), Rational.Zero, new Rational(4, 5), Rational.Zero, Rational.Zero, Rational.Zero, new Rational(4, 5), Rational.Zero),
                        new(new Rational(1, 5), new Rational(1, 5), Rational.Zero, new Rational(1, 5), Rational.Zero, Rational.Zero, Rational.Zero, new Rational(1, 5), Rational.Zero),
                    }
                },
                new {
                    Board = "2c4d7h9s",
                    HoleCards = new string[] { "Ah5sKcKd", "Ad5c6hQs" },
                    Equities = new HighLowEquity[] {
                        new(new Rational(5, 8), new Rational(4, 5), new Rational(9, 20), new Rational(4, 5), Rational.Zero, Rational.Zero, new Rational(9, 10), Rational.Zero, Rational.One),
                        new(new Rational(3, 8), new Rational(1, 5), new Rational(11, 20), new Rational(1, 5), Rational.Zero, new Rational(1, 10), new Rational(9, 10), Rational.Zero, Rational.One),
                    }
                },
            };

            foreach (var data in testData)
                TestCalculateEquity(data.Board, data.HoleCards, data.Equities);

            // Partial low qualification case (820 runouts on AcTs9h)
            HighLowEquity[] partialLow = OmahaHighLow.CalculateEquity("AcTs9h", new[] { "KcQdJh8s", "AsAh2h3d" });
            Assert.AreEqual(new Rational(647, 1640), partialLow[0].Equity);
            Assert.AreEqual(new Rational(92, 205), partialLow[0].HighEquity);
            Assert.AreEqual(Rational.Zero, partialLow[0].LowEquity);
            Assert.AreEqual(new Rational(279, 820), partialLow[0].Scoop);
            Assert.AreEqual(new Rational(89, 820), partialLow[0].Chop);
            Assert.AreEqual(new Rational(113, 205), partialLow[0].Lose);

            Assert.AreEqual(new Rational(993, 1640), partialLow[1].Equity);
            Assert.AreEqual(new Rational(113, 205), partialLow[1].HighEquity);
            Assert.AreEqual(partialLow[1].LowScoop, partialLow[1].LowEquity);
            Assert.AreEqual(Rational.Zero, partialLow[1].LowTie);
            Assert.AreEqual(new Rational(113, 205), partialLow[1].Scoop);
            Assert.AreEqual(new Rational(89, 820), partialLow[1].Chop);
            Assert.AreEqual(new Rational(279, 820), partialLow[1].Lose);
        }

        private static void TestCalculateEquity(string board, string[] holeCards, HighLowEquity[] equities) {
            HighLowEquity[] results = OmahaHighLow.CalculateEquity(board, holeCards);
            Assert.AreEqual(holeCards.Length, results.Length);

            for (int i = 0; i < holeCards.Length; i++) {
                Assert.AreEqual(equities[i], results[i]);
                Assert.AreEqual(Rational.One - equities[i].Scoop - equities[i].Chop, results[i].Lose);
            }
        }
    }
}