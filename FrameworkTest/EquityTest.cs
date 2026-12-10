using System;
using System.Linq;
using Framework;
using Framework.Games;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FrameworkTest {
    [TestClass]
    public class EquityTest {
        [TestMethod]
        public void CalculateEquity_EmptyHoleCards_ThrowsArgumentException() {
            Assert.ThrowsException<ArgumentException>(() => Holdem.CalculateEquity("QcTc3h5d2c", Array.Empty<string>()));
            Assert.ThrowsException<ArgumentException>(() => OmahaHigh.CalculateEquity("QcTc3h5d2c", Array.Empty<string>()));
            Assert.ThrowsException<ArgumentException>(() => OmahaHighLow.CalculateEquity("QcTc3h5d2c", Array.Empty<string>()));
        }

        [TestMethod]
        public void CalculateEquity_InsufficientDeckForBoard_ThrowsArgumentException() {
            // 12 4-card Omaha hands consume 48 cards, leaving only 4 cards for a 5-card preflop board.
            string[] twelveOmahaHands = Enumerable.Range(0, 12)
                .Select(h => string.Concat(Enumerable.Range(0, 4).Select(c => new Card(h * 4 + c).ToString())))
                .ToArray();

            Assert.ThrowsException<ArgumentException>(() => OmahaHigh.CalculateEquity(string.Empty, twelveOmahaHands));
            Assert.ThrowsException<ArgumentException>(() => OmahaHighLow.CalculateEquity(string.Empty, twelveOmahaHands));

            // 8 6-card Omaha hands consume 48 cards, leaving only 4 cards for a 5-card preflop board.
            string[] eightSixCardHands = Enumerable.Range(0, 8)
                .Select(h => string.Concat(Enumerable.Range(0, 6).Select(c => new Card(h * 6 + c).ToString())))
                .ToArray();

            Assert.ThrowsException<ArgumentException>(() => EquityApi.CalculateOmahaHighLow(string.Empty, eightSixCardHands, 6));
        }
    }
}
