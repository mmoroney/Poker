using Microsoft.VisualStudio.TestTools.UnitTesting;
using Framework;
using System.Linq;

namespace FrameworkTest
{
    [TestClass]
    public class EncodeDecodeTests
    {
        [DataTestMethod]
        // Straight Flushes (royal, wheel, six-high)
        [DataRow("AcKcQcJcTc", "Straight Flush", "AKQJT")]
        [DataRow("Ac2c3c4c5c", "Straight Flush", "5432A")]
        [DataRow("6s5s4s3s2s", "Straight Flush", "65432")]
        // Four of a Kind (kicker below and above quads)
        [DataRow("AcAdAhAsKc", "Four of a Kind", "AAAAK")]
        [DataRow("2c2d2h2sAc", "Four of a Kind", "2222A")]
        // Full House (trips above and below pair)
        [DataRow("AcAdAhKcKd", "Full House", "AAAKK")]
        [DataRow("2c2d2hAcAd", "Full House", "222AA")]
        // Flush (high, low, and near-wheel Ace-6-5-4-3 flush)
        [DataRow("AcKcQcJc9c", "Flush", "AKQJ9")]
        [DataRow("Ac7c5c3c2c", "Flush", "A7532")]
        [DataRow("Ac6c5c4c3c", "Flush", "A6543")]
        // Straight (broadway, wheel, six-high)
        [DataRow("AcKdQhJsTc", "Straight", "AKQJT")]
        [DataRow("Ac2d3h4s5c", "Straight", "5432A")]
        [DataRow("6c5d4h3s2c", "Straight", "65432")]
        // Three of a Kind (trips above and below kickers)
        [DataRow("AcAdAhKcQd", "Three of a Kind", "AAAKQ")]
        [DataRow("2c2d2hAcKd", "Three of a Kind", "222AK")]
        // Two Pair (kicker below, between, and above pairs)
        [DataRow("AcAdKhKcQd", "Two Pair", "AAKKQ")]
        [DataRow("AcAdKc2h2d", "Two Pair", "AA22K")]
        [DataRow("3c3d2h2sAc", "Two Pair", "3322A")]
        // One Pair (kickers below, straddling, above, and adjacent to pair)
        [DataRow("AcAdKhQcJd", "One Pair", "AAKQJ")]
        [DataRow("7c7dAhKc2d", "One Pair", "77AK2")]
        [DataRow("2c2dAhKcQd", "One Pair", "22AKQ")]
        [DataRow("5c5d8h7s6c", "One Pair", "55876")]
        // High Card (high, lowest, unsorted, and near-straights)
        [DataRow("AcKhQcJd9d", "High Card", "AKQJ9")]
        [DataRow("7c5d4h3s2c", "High Card", "75432")]
        [DataRow("2c9dAc5hKd", "High Card", "AK952")]
        [DataRow("Ac6d5h4s3c", "High Card", "A6543")]
        [DataRow("Kc6d5h4s3c", "High Card", "K6543")]
        public void EncodeThenDecode_ProducesExpectedHandTypeAndRanks(string hand, string expectedHandType, string expectedRanks)
        {
            Card[] cards = Utilities.ParseCards(hand);

            ushort encoded = Encoder.Encode(cards);
            Assert.AreEqual(encoded, LookupTable.Lookup(cards));

            DecodedHand decoded = Decoder.Decode(encoded);
            Assert.AreEqual(expectedHandType, decoded.HandType.ToString());
            Assert.AreEqual(expectedRanks, string.Concat(decoded.EncodedRanks.Select(r => r.ToString())));
        }

        [DataTestMethod]
        [DataRow("Ac2d3h4s5c", (byte)0, "A2345")]
        [DataRow("Ac2c3c4c5c", (byte)0, "A2345")]
        [DataRow("8c3dAh5s2c", (byte)22, "A2358")]
        [DataRow("8c7d6h5s4c", (byte)55, "45678")]
        public void EncodeLowThenDecodeLow_ProducesExpectedCodeAndRanks(string hand, byte expectedCode, string expectedRanks)
        {
            Card[] cards = Utilities.ParseCards(hand);

            byte? encoded = Encoder.EncodeLow(cards);
            Assert.IsNotNull(encoded);
            Assert.AreEqual(expectedCode, encoded.Value);

            Rank[] decoded = Decoder.DecodeLow(encoded.Value);
            Assert.AreEqual(expectedRanks, string.Concat(decoded.Select(r => r.ToString())));
        }

        [DataTestMethod]
        [DataRow("Ac2d3h4s9c")]
        [DataRow("Ac2d3h4sKc")]
        [DataRow("AcAd2h3s4c")]
        [DataRow("2c2d3h4s5c")]
        public void EncodeLow_NonQualifyingHands_ReturnsNull(string hand)
        {
            Card[] cards = Utilities.ParseCards(hand);
            Assert.IsNull(Encoder.EncodeLow(cards));
        }
    }
}
