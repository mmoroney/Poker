using System;
using Framework;
using Framework.Games;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FrameworkTest {
    [TestClass]
    public class CoreTypesValidationTest {
        [TestMethod]
        public void Card_InvalidValuesAndStrings_Throw() {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Card((byte)52));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Card(52));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Card(-1));
            Assert.ThrowsException<ArgumentNullException>(() => Card.Parse(null!));
            Assert.ThrowsException<ArgumentException>(() => Card.Parse("A"));
            Assert.ThrowsException<ArgumentException>(() => Card.Parse("Asd"));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Card.Parse("Xs"));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Card.Parse("Ax"));
        }

        [TestMethod]
        public void RankSuitAndHandType_InvalidByteOrInt_ThrowArgumentOutOfRange() {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Rank((byte)13));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Rank(13));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Rank(-1));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Rank { Value = 13 });

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Suit((byte)4));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Suit(4));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Suit(-1));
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
