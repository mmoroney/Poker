using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Framework;

namespace FrameworkTest {
    public static class Utilities {
        private static readonly Random random = new();
        public static readonly Rank[] allRanks = new Rank[] {
            Rank.TWO,
            Rank.THREE,
            Rank.FOUR,
            Rank.FIVE,
            Rank.SIX,
            Rank.SEVEN,
            Rank.EIGHT,
            Rank.NINE,
            Rank.TEN,
            Rank.JACK,
            Rank.QUEEN,
            Rank.KING,
            Rank.ACE
            };
        public static readonly Suit[] allSuits = new Suit[] {
            Suit.CLUBS,
            Suit.DIAMONDS,
            Suit.HEARTS,
            Suit.SPADES
        };

        private static readonly Rank[] straightRanks = allRanks.Where(r => r.Value >= Rank.FIVE.Value).ToArray();
        private static readonly Rank[] lowRanks = allRanks.Where(r => r.IsLowRank()).ToArray();

        public static ushort MakeOnePair() {
            Rank[] ranks = ChooseRandom(allRanks, 4);
            Card[] cards = new Card[5];

            Suit[] suits = ChooseRandom(allSuits, 2);
            for (int i = 0; i < 2; i++) {
                cards[i] = new Card(ranks[0], suits[i]);
            }

            for (int i = 2; i < cards.Length; i++) {
                cards[i] = new Card(ranks[i - 1], ChooseRandom(allSuits));
            }

            return LookupTable.Lookup(cards);
        }

        public static ushort MakeTwoPair() {
            Rank[] ranks = ChooseRandom(allRanks, 3);
            Card[] cards = new Card[5];

            Suit[] suits = ChooseRandom(allSuits, 2).Concat(ChooseRandom(allSuits, 2)).ToArray();
            for (int i = 0; i < 2; i++) {
                cards[i] = new Card(ranks[0], suits[i]);
            }

            for (int i = 2; i < 4; i++) {
                cards[i] = new Card(ranks[1], suits[i]);
            }

            cards[4] = new Card(ranks[2], ChooseRandom(allSuits));

            return LookupTable.Lookup(cards);
        }

        public static ushort MakeThreeOfAKind() {
            Rank[] ranks = ChooseRandom(allRanks, 3);
            Card[] cards = new Card[5];

            Suit[] suits = ChooseRandom(allSuits, 3);
            for (int i = 0; i < 3; i++) {
                cards[i] = new Card(ranks[0], suits[i]);
            }

            cards[3] = new Card(ranks[1], ChooseRandom(allSuits));
            cards[4] = new Card(ranks[2], ChooseRandom(allSuits));

            return LookupTable.Lookup(cards);
        }

        public static ushort MakeFullHouse() {
            Rank[] ranks = ChooseRandom(allRanks, 2);
            Card[] cards = new Card[5];

            Suit[] suits = ChooseRandom(allSuits, 3).Concat(ChooseRandom(allSuits, 2)).ToArray();
            for (int i = 0; i < 3; i++) {
                cards[i] = new Card(ranks[0], suits[i]);
            }

            for (int i = 3; i < cards.Length; i++) {
                cards[i] = new Card(ranks[1], suits[i]);
            }

            return LookupTable.Lookup(cards);
        }

        public static ushort MakeFourOfAKind() {
            Rank[] ranks = ChooseRandom(allRanks, 2);
            Card[] cards = new Card[5];
            for (int i = 0; i < 4; i++) {
                cards[i] = new Card(ranks[0], allSuits[i]);
            }

            cards[4] = new Card(ranks[1], ChooseRandom(allSuits));
            return LookupTable.Lookup(cards);
        }

        public static ushort MakeStraightFlush() {
            Suit suit = ChooseRandom(allSuits);
            Rank rank = ChooseRandom(straightRanks);

            Card[] cards = new Card[5];
            for (int i = 0; i < cards.Length; i++) {
                int value = rank.Value - i;
                if (value < 0) {
                    value = 12;
                }
                cards[i] = new Card(new Rank(value), suit);
            }

            return LookupTable.Lookup(cards);
        }

        public static byte MakeLowHand() {
            Rank[] ranks = ChooseRandom(lowRanks, 5);
            Card[] cards = new Card[5];

            for (int i = 0; i < cards.Length; i++) {
                cards[i] = new Card(ranks[i], ChooseRandom(allSuits));
            }

            byte? lowHand = Framework.Encoder.EncodeLow(cards);

            return lowHand ?? throw new InvalidOperationException();
        }

        public static Card[] ParseCards(string cards) {
            Card[] result = new Card[cards.Length / 2];
            for (int i = 0; i < result.Length; i++) {
                result[i] = Card.Parse(cards.Substring(i * 2, 2));
            }
            return result;
        }

        public static Rational ParseRational(string value) {
            int slash = value.IndexOf('/');
            if (slash < 0) {
                return new Rational(long.Parse(value));
            }
            return new Rational(long.Parse(value.AsSpan(0, slash)), long.Parse(value.AsSpan(slash + 1)));
        }

        public static T ChooseRandom<T>(T[] values) {
            ArgumentNullException.ThrowIfNull(values);
            if (values.Length == 0) {
                throw new ArgumentException("Values cannot be empty.", nameof(values));
            }
            return values[random.Next(values.Length)];
        }

        public static T[] ChooseRandom<T>(T[] values, int count) {
            ArgumentNullException.ThrowIfNull(values);
            if (count < 0 || count > values.Length) {
                throw new ArgumentOutOfRangeException(nameof(count), "Count must be between 0 and values.Length.");
            }

            T[] result = new T[count];
            int resultIndex = 0;

            for (int i = 0; i < values.Length && resultIndex < count; i++) {
                int remaining = values.Length - i;
                int needed = count - resultIndex;
                if (random.Next(remaining) < needed) {
                    result[resultIndex++] = values[i];
                }
            }

            return result;
        }
    }
}
