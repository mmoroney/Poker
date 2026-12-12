using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using System;
using Framework.Games;

namespace FrameworkTest
{
    [TestClass]
    public class OmahaHighTest {
        [TestMethod]
        public void TestCalculateEquity() {
            var testData = new[] {
                new {
                    Board = "KcQcTh4d",
                    HoleCards = new string[] { "AcAsJcTs", "KdKh7d2s" },
                    Equities = new HighEquity[] {
                        new(new Rational(32, 40), new Rational(32, 40), Rational.Zero),
                        new(new Rational(8, 40), new Rational(8, 40), Rational.Zero),
                    }
                },
                new {
                    Board = "AcTs9h",
                    HoleCards = new string[] { "KcQdJh8s", "AsAh2h3d" },
                    Equities = new HighEquity[] {
                        new(new Rational(92, 205), new Rational(92, 205), Rational.Zero),
                        new(new Rational(113, 205), new Rational(113, 205), Rational.Zero),
                    }
                },
            };

            foreach (var data in testData)
                TestCalculateEquity(data.Board, data.HoleCards, data.Equities);
        }

        private static void TestCalculateEquity(string board, string[] holeCards, HighEquity[] equities) {
            HighEquity[] results = OmahaHigh.CalculateEquity(board, holeCards);
            Assert.AreEqual(holeCards.Length, results.Length);

            for (int i = 0; i < holeCards.Length; i++) {
                Assert.AreEqual(equities[i], results[i]);
                Assert.AreEqual(Rational.One - equities[i].Win - equities[i].Chop, results[i].Lose);
            }
        }
    }
}