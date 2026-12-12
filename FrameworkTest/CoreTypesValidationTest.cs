using System;
using Framework;
using Framework.Games;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FrameworkTest {
    [TestClass]
    public class CoreTypesValidationTest {
        [DataTestMethod]
        [DataRow(-1)]
        [DataRow(52)]
        public void Card_InvalidInt_ThrowsArgumentOutOfRange(int value) {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Card(value));
        }

        [TestMethod]
        public void Card_InvalidByteAndNullParse_Throw() {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Card((byte)52));
            Assert.ThrowsException<ArgumentNullException>(() => Card.Parse(null!));
        }

        [DataTestMethod]
        [DataRow("A")]
        [DataRow("Asd")]
        public void Card_ParseWrongLength_ThrowsArgumentException(string input) {
            Assert.ThrowsException<ArgumentException>(() => Card.Parse(input));
        }

        [DataTestMethod]
        [DataRow("Xs")]
        [DataRow("Ax")]
        public void Card_ParseInvalidRankOrSuit_ThrowsArgumentOutOfRange(string input) {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Card.Parse(input));
        }

        [DataTestMethod]
        [DataRow(-1)]
        [DataRow(13)]
        public void Rank_InvalidInt_ThrowsArgumentOutOfRange(int value) {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Rank(value));
        }

        [DataTestMethod]
        [DataRow(-1)]
        [DataRow(4)]
        public void Suit_InvalidInt_ThrowsArgumentOutOfRange(int value) {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Suit(value));
        }

        [TestMethod]
        public void RankSuitAndHandType_InvalidByteOrInit_ThrowArgumentOutOfRange() {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Rank((byte)13));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Rank { Value = 13 });

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Suit((byte)4));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Suit { Value = 4 });

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HandType((byte)9));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HandType { Value = 9 });
        }

        [TestMethod]
        public void EncoderAndLookupTable_NullOrWrongLength_Throw() {
            Card[] fourCards = new[] { new Card(0), new Card(1), new Card(2), new Card(3) };
            Card[] sixCards = new[] { new Card(0), new Card(1), new Card(2), new Card(3), new Card(4), new Card(5) };

            Assert.ThrowsException<ArgumentNullException>(() => Encoder.Encode(null!));
            Assert.ThrowsException<ArgumentException>(() => Encoder.Encode(fourCards));
            Assert.ThrowsException<ArgumentException>(() => Encoder.Encode(sixCards));

            Assert.ThrowsException<ArgumentNullException>(() => Encoder.EncodeLow(null!));
            Assert.ThrowsException<ArgumentException>(() => Encoder.EncodeLow(fourCards));
            Assert.ThrowsException<ArgumentException>(() => Encoder.EncodeLow(sixCards));

            Assert.ThrowsException<ArgumentNullException>(() => LookupTable.Lookup(null!));
            Assert.ThrowsException<ArgumentException>(() => LookupTable.Lookup(fourCards));
        }

        [TestMethod]
        public void DeckAndGameApis_NullOrInvalidHoleCount_Throw() {
            Assert.ThrowsException<ArgumentNullException>(() => Deck.Build(null!, Array.Empty<Card>()));
            Assert.ThrowsException<ArgumentNullException>(() => Deck.Build(Array.Empty<Card[]>(), null!));
            Assert.ThrowsException<ArgumentNullException>(() => Deck.Build(new Card[][] { null! }, Array.Empty<Card>()));

            Assert.ThrowsException<ArgumentNullException>(() => Holdem.CalculateEquity(null!, new[] { "AsKs", "QdQc" }));
            Assert.ThrowsException<ArgumentNullException>(() => Holdem.CalculateEquity("2c3d4h", null!));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => EquityApi.CalculateOmahaHighLow("2c3d4h", new[] { "As", "Kd" }, 1));
        }
    }
}
