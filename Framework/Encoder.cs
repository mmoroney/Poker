using Combinatorics;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework {
    public static class Encoder {
        private static readonly sbyte[] LowCodeByMask = BuildLowCodeTable();

        private static sbyte[] BuildLowCodeTable() {
            sbyte[] table = new sbyte[256];
            Array.Fill(table, (sbyte)-1);

            byte[] ranks = new byte[5];
            for (byte r0 = 0; r0 < 4; r0++) {
                ranks[0] = r0;
                for (byte r1 = (byte)(r0 + 1); r1 < 5; r1++) {
                    ranks[1] = r1;
                    for (byte r2 = (byte)(r1 + 1); r2 < 6; r2++) {
                        ranks[2] = r2;
                        for (byte r3 = (byte)(r2 + 1); r3 < 7; r3++) {
                            ranks[3] = r3;
                            for (byte r4 = (byte)(r3 + 1); r4 < 8; r4++) {
                                ranks[4] = r4;
                                int mask = (1 << r0) | (1 << r1) | (1 << r2) | (1 << r3) | (1 << r4);
                                table[mask] = (sbyte)BijectiveMapping.Encode(ranks);
                            }
                        }
                    }
                }
            }

            return table;
        }

        public static ushort Encode(Card[] cards) {
            ValidateFiveCards(cards, nameof(Encode));

            Dictionary<Rank, int> histogram = new();
            Suit firstSuit = cards[0].Suit;
            bool isFlush = true;

            for (int i = 0; i < cards.Length; i++) {
                Rank rank = cards[i].Rank;
                if (!histogram.TryGetValue(rank, out int count))
                    count = 0;
                histogram[rank] = ++count;
                isFlush &= cards[i].Suit == firstSuit;
            }

            Rank[] sorted = Array.ConvertAll(cards, c => c.Rank);
            Array.Sort(sorted, (a, b) => {
                int count1 = histogram[a];
                int count2 = histogram[b];
                if (count1 != count2)
                    return count2.CompareTo(count1);
                return b.Value.CompareTo(a.Value);
            });

            bool isStraight = IsStraight(sorted, histogram);

            HandType handType = HandType.HighCard;
            ushort encodedRanks = 0;

            if (isStraight) {
                handType = isFlush ? HandType.StraightFlush : HandType.Straight;
                encodedRanks = EncodeStraight(sorted);
            }
            else if (histogram[sorted[0]] == 4) {
                handType = HandType.FourOfAKind;
                encodedRanks = EncodeFourOfAKind(sorted);
            }
            else if (histogram[sorted[0]] == 3) {
                if (histogram[sorted[3]] == 2) {
                    handType = HandType.FullHouse;
                    encodedRanks = EncodeFullHouse(sorted);
                }
                else {
                    handType = HandType.ThreeOfAKind;
                    encodedRanks = EncodeThreeOfAKind(sorted);
                }
            }
            else if (histogram[sorted[0]] == 2) {
                if (histogram[sorted[2]] == 2) {
                    handType = HandType.TwoPair;
                    encodedRanks = EncodeTwoPair(sorted);
                }
                else {
                    handType = HandType.OnePair;
                    encodedRanks = EncodeOnePair(sorted);
                }
            }
            else if (isFlush) {
                handType = HandType.Flush;
                encodedRanks = EncodeHighCard(sorted);
            }
            else {
                handType = HandType.HighCard;
                encodedRanks = EncodeHighCard(sorted);
            }

            return (ushort)(handType.Value << 12 | encodedRanks);
        }

        public static byte? EncodeLow(Card[] cards) {
            ValidateFiveCards(cards, nameof(EncodeLow));
            return EncodeLow(cards[0], cards[1], cards[2], cards[3], cards[4]);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte? EncodeLow(Card c0, Card c1, Card c2, Card c3, Card c4) {
            int mask = TryToLowBit(c0)
                | TryToLowBit(c1)
                | TryToLowBit(c2)
                | TryToLowBit(c3)
                | TryToLowBit(c4);

            sbyte code = LowCodeByMask[mask];
            return code < 0 ? null : (byte)code;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int TryToLowBit(Card card) {
            int rank = card.Value >> 2;
            if (rank < 7) return 1 << (rank + 1);
            if (rank == 12) return 1;
            return 0;
        }

        private static bool IsStraight(Rank[] sorted, Dictionary<Rank, int> histogram) {
            if (histogram.Count != 5) {
                return false;
            }

            if (sorted[1].Value - sorted[4].Value != 3) {
                return false;
            }

            if (sorted[0] == Rank.ACE && sorted[1] == Rank.FIVE) {
                return true;
            }

            return sorted[0].Value - 1 == sorted[1].Value;
        }

        private static ushort EncodeStraight(Rank[] sorted) {
            if (sorted[0] == Rank.ACE && sorted[1] == Rank.FIVE) {
                return Rank.FIVE.Value;
            }

            return sorted[0].Value;
        }

        private static ushort EncodeFourOfAKind(Rank[] sorted) {
            return (ushort)((sorted[0].Value << 4) | sorted[4].Value);
        }

        private static ushort EncodeFullHouse(Rank[] sorted) {
            return (ushort)((sorted[0].Value << 4) | sorted[3].Value);
        }

        private static ushort EncodeThreeOfAKind(Rank[] sorted) {
            return (ushort)((sorted[0].Value << 8) | sorted[3].Value << 4 | sorted[4].Value);  
        }

        private static ushort EncodeTwoPair(Rank[] sorted) {
            return (ushort)((sorted[0].Value << 8) | sorted[2].Value << 4 | sorted[4].Value);
        }
        private static ushort EncodeOnePair(Rank[] sorted) {
            byte[] kickers = new byte[] { sorted[4].Value, sorted[3].Value, sorted[2].Value };
            kickers = Array.ConvertAll(kickers, r => r > sorted[0].Value ? (byte)(r - 1) : r);
            return (ushort)((sorted[0].Value << 8) | BijectiveMapping.Encode(kickers));
        }

        private static ushort EncodeHighCard(Rank[] sorted) {
            byte[] values = Array.ConvertAll(sorted, r => r.Value);
            Array.Reverse(values);
            return (ushort)BijectiveMapping.Encode(values);
        }

        private static void ValidateFiveCards(Card[] cards, string methodName) {
            ArgumentNullException.ThrowIfNull(cards);
            if (cards.Length != 5) {
                throw new ArgumentException($"Encoder.{methodName} requires exactly 5 cards.", nameof(cards));
            }
        }
    }
}
