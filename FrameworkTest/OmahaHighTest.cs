using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using Framework.Games;

namespace FrameworkTest
{
    [TestClass]
    public class OmahaHighTest {
        [DataTestMethod]
        [DataRow("KcQcTh4d", new[] { "AcAsJcTs", "KdKh7d2s" }, new[] { "32/40", "8/40" }, new[] { "32/40", "8/40" }, new[] { "0", "0" })]
        [DataRow("AcTs9h", new[] { "KcQdJh8s", "AsAh2h3d" }, new[] { "92/205", "113/205" }, new[] { "92/205", "113/205" }, new[] { "0", "0" })]
        public void TestCalculateEquity(string board, string[] holeCards, string[] equities, string[] wins, string[] chops) {
            HighEquity[] results = OmahaHigh.CalculateEquity(board, holeCards);
            Assert.AreEqual(holeCards.Length, results.Length);

            for (int i = 0; i < holeCards.Length; i++) {
                HighEquity expected = new(
                    Utilities.ParseRational(equities[i]),
                    Utilities.ParseRational(wins[i]),
                    Utilities.ParseRational(chops[i]));

                Assert.AreEqual(expected, results[i]);
                Assert.AreEqual(Rational.One - expected.Win - expected.Chop, results[i].Lose);
            }
        }
    }
}