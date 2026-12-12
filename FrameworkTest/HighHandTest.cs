using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using System;

namespace FrameworkTest
{
    [TestClass]
    public class HighHandTest
    {
        [TestMethod]
        public void TestHighHandComparison()
        {
            HandType[] types = new HandType[]
            {
                HandType.OnePair,
                HandType.TwoPair,
                HandType.ThreeOfAKind,
                HandType.FullHouse,
                HandType.FourOfAKind,
                HandType.StraightFlush
            };

            for (int n = 0; n < 100; n++)
            {
                for (int i = 0; i < types.Length; i++)
                {
                    for (int j = i + 1; j < types.Length; j++)
                    {
                        ushort hand1 = MakeHighHand(types[i]);
                        Assert.AreEqual(types[i], Decoder.Decode(hand1).HandType);

                        ushort hand2 = MakeHighHand(types[j]);
                        Assert.AreEqual(types[j], Decoder.Decode(hand2).HandType);

                        Assert.IsTrue(hand2 > hand1);
                    }
                }
            }
        }

        private static ushort MakeHighHand(HandType type)
        {
            if (type == HandType.OnePair) return Utilities.MakeOnePair();
            if (type == HandType.TwoPair) return Utilities.MakeTwoPair();
            if (type == HandType.ThreeOfAKind) return Utilities.MakeThreeOfAKind();
            if (type == HandType.FullHouse) return Utilities.MakeFullHouse();
            if (type == HandType.FourOfAKind) return Utilities.MakeFourOfAKind();
            if (type == HandType.StraightFlush) return Utilities.MakeStraightFlush();

            throw new ArgumentException("Unsupported type", nameof(type));
        }


        [DataTestMethod]
        [DataRow("AcKcQcJcTc", "Straight Flush")]
        [DataRow("AcAdAhAsKc", "Four of a Kind")]
        [DataRow("AcAdAhKcKd", "Full House")]
        [DataRow("AcKcQcJc9c", "Flush")]
        [DataRow("AcKdQhJsTc", "Straight")]
        [DataRow("Ac2d3h4s5c", "Straight")]
        [DataRow("AcAdAhKcQd", "Three of a Kind")]
        [DataRow("AcAdKhKcQd", "Two Pair")]
        [DataRow("AcAdKhQcJd", "One Pair")]
        [DataRow("AcKhQcJd9d", "High Card")]
        public void TestHands(string handCards, string expectedHandType)
        {
            ushort hand = LookupTable.Lookup(Utilities.ParseCards(handCards));
            Assert.AreEqual(expectedHandType, Decoder.Decode(hand).HandType.ToString());
        }

        [DataTestMethod]
        [DataRow("AcKcQcJcTc", "KdQdJdTd9d")]
        [DataRow("AcAdAhAsKc", "QcQdQhQsJc")]
        [DataRow("AcAdAhKsKc", "QcQdQhJsJc")]
        [DataRow("AcKdQhJs9c", "AcKdQhJs8c")]
        [DataRow("AcAdAhKsQc", "JcJdJhTs9c")]
        [DataRow("AcAdKhKsQc", "JcJdThTs9c")]
        [DataRow("AcAdKhQsJc", "JcJdTh9s8c")]
        [DataRow("AcAdKhJs9c", "8c7d6h5s3c")]
        public void TestHandComparison(string strongerHand, string weakerHand)
        {
            ushort hand1Value = LookupTable.Lookup(Utilities.ParseCards(strongerHand));
            ushort hand2Value = LookupTable.Lookup(Utilities.ParseCards(weakerHand));

            Assert.IsTrue(hand1Value > hand2Value);
        }
    }
}