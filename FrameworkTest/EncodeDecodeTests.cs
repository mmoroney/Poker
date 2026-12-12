using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using System.Linq;

namespace FrameworkTest
{
    [TestClass]
    public class EncodeDecodeTests
    {
        [DataTestMethod]
        [DataRow("AcKcQcJcTc", "Straight Flush", "AKQJT")]
        [DataRow("AcAdAhAsKc", "Four of a Kind", "AAAAK")]
        [DataRow("AcAdAhKcKd", "Full House", "AAAKK")]
        [DataRow("AcKcQcJc9c", "Flush", "AKQJ9")]
        [DataRow("AcKdQhJsTc", "Straight", "AKQJT")]
        [DataRow("Ac2d3h4s5c", "Straight", "5432A")]
        [DataRow("AcAdAhKcQd", "Three of a Kind", "AAAKQ")]
        [DataRow("AcAdKhKcQd", "Two Pair", "AAKKQ")]
        [DataRow("AcAdKhQcJd", "One Pair", "AAKQJ")]
        [DataRow("AcKhQcJd9d", "High Card", "AKQJ9")]
        public void EncodeThenDecode_ProducesExpectedHandTypeAndRanks(string hand, string expectedHandType, string expectedRanks)
        {
            Card[] cards = Utilities.ParseCards(hand);

            ushort encoded = Encoder.Encode(cards);
            DecodedHand decoded = Decoder.Decode(encoded);

            Assert.AreEqual(expectedHandType, decoded.HandType.ToString());
            Assert.AreEqual(expectedRanks, string.Concat(decoded.EncodedRanks.Select(r => r.ToString())));
        }
    }
}
