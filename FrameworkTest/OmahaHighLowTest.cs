using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using Framework.Games;

namespace FrameworkTest {
    [TestClass]
    public class OmahaHighLowTest {
        [DataTestMethod]
        [DataRow(
            "KcQcTh4d",
            new[] { "AcAsJcTs", "KdKh7d2s" },
            new[] { "4/5", "1/5" },
            new[] { "4/5", "1/5" },
            new[] { "0", "0" },
            new[] { "4/5", "1/5" },
            new[] { "0", "0" },
            new[] { "0", "0" },
            new[] { "0", "0" },
            new[] { "4/5", "1/5" },
            new[] { "0", "0" })]
        [DataRow(
            "2c4d7h9s",
            new[] { "Ah5sKcKd", "Ad5c6hQs" },
            new[] { "5/8", "3/8" },
            new[] { "4/5", "1/5" },
            new[] { "9/20", "11/20" },
            new[] { "4/5", "1/5" },
            new[] { "0", "0" },
            new[] { "0", "1/10" },
            new[] { "9/10", "9/10" },
            new[] { "0", "0" },
            new[] { "1", "1" })]
        public void TestCalculateEquity(
            string board,
            string[] holeCards,
            string[] equities,
            string[] highEquities,
            string[] lowEquities,
            string[] highScoops,
            string[] highTies,
            string[] lowScoops,
            string[] lowTies,
            string[] scoops,
            string[] chops) {
            HighLowEquity[] results = OmahaHighLow.CalculateEquity(board, holeCards);
            Assert.AreEqual(holeCards.Length, results.Length);

            for (int i = 0; i < holeCards.Length; i++) {
                HighLowEquity expected = new(
                    Utilities.ParseRational(equities[i]),
                    Utilities.ParseRational(highEquities[i]),
                    Utilities.ParseRational(lowEquities[i]),
                    Utilities.ParseRational(highScoops[i]),
                    Utilities.ParseRational(highTies[i]),
                    Utilities.ParseRational(lowScoops[i]),
                    Utilities.ParseRational(lowTies[i]),
                    Utilities.ParseRational(scoops[i]),
                    Utilities.ParseRational(chops[i]));

                Assert.AreEqual(expected, results[i]);
                Assert.AreEqual(Rational.One - expected.Scoop - expected.Chop, results[i].Lose);
            }
        }

        [TestMethod]
        public void TestCalculateEquity_PartialLowQualification() {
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
    }
}