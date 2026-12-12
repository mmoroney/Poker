using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using System;
using Framework.Games;
using System.Collections.Generic;

namespace FrameworkTest {
    [TestClass]
    public class HoldemTest {
        [TestMethod]
        public void TestCalculateEquity() {
            var testData = new[] {
                new {
                    Board = "QcTc3h",
                    HoleCards = new string[] { "AcKc", "QhQd" },
                    Equities = new HighEquity[] {
                        new(new Rational(67, 198), new Rational(67, 198), Rational.Zero),
                        new(new Rational(131, 198), new Rational(131, 198), Rational.Zero),
                    }
                },
                new {
                    Board = "QcTc3h5d2c",
                    HoleCards = new string[] { "AcKc", "QhQd" },
                    Equities = new HighEquity[] {
                        new(Rational.One, Rational.One, Rational.Zero),
                        new(Rational.Zero, Rational.Zero, Rational.Zero),
                    }
                },
                new {
                    Board = "AsAcAhAdKs",
                    HoleCards = new string[] { "TsTh", "KcKd", "2h2s" },
                    Equities = new HighEquity[] {
                        new(new Rational(1, 3), Rational.Zero, Rational.One),
                        new(new Rational(1, 3), Rational.Zero, Rational.One),
                        new(new Rational(1, 3), Rational.Zero, Rational.One),
                    }
                },
            };

            foreach (var data in testData)
                TestCalculateEquity(data.Board, data.HoleCards, data.Equities);
        }

        private static void TestCalculateEquity(string board, string[] holeCards, HighEquity[] equities) {
            HighEquity[] results = Holdem.CalculateEquity(board, holeCards);
            Assert.AreEqual(holeCards.Length, results.Length);

            for (int i = 0; i < holeCards.Length; i++) {
                Assert.AreEqual(equities[i], results[i]);
                Assert.AreEqual(Rational.One - equities[i].Win - equities[i].Chop, results[i].Lose);
            }
        }
    }
}