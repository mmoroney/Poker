using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using Framework.Games;

namespace FrameworkTest {
    [TestClass]
    public class HoldemTest {
        [DataTestMethod]
        [DataRow("QcTc3h", new[] { "AcKc", "QhQd" }, new[] { "67/198", "131/198" }, new[] { "67/198", "131/198" }, new[] { "0", "0" })]
        [DataRow("QcTc3h5d2c", new[] { "AcKc", "QhQd" }, new[] { "1", "0" }, new[] { "1", "0" }, new[] { "0", "0" })]
        [DataRow("AsAcAhAdKs", new[] { "TsTh", "KcKd", "2h2s" }, new[] { "1/3", "1/3", "1/3" }, new[] { "0", "0", "0" }, new[] { "1", "1", "1" })]
        public void TestCalculateEquity(string board, string[] holeCards, string[] equities, string[] wins, string[] chops) {
            HighEquity[] results = Holdem.CalculateEquity(board, holeCards);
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