using System;
using System.Numerics;

namespace Framework.Games {
    internal static class Equity {
        public static HighEquity[] CalculateHigh(Card[] partialBoard, Card[][] holeCards, Func<Card[], Card[], ushort> makeHand) {
            Card[] deck = ValidateAndBuildDeck(partialBoard, holeCards);
            int playerCount = holeCards.Length;
            Rational[] equities = CreateZeroRationals(playerCount);
            Rational[] shares = CreateShares(playerCount, denominatorScale: 1);
            int[] winners = new int[playerCount];
            int[] winCounts = new int[playerCount];
            int[] chopCounts = new int[playerCount];
            int count = 0;

            foreach (Card[] fullBoard in Chooser.EnumerateBoards(deck, partialBoard)) {
                count++;
                int winnerCount = FindHighWinners(fullBoard, holeCards, makeHand, winners);

                if (winnerCount == 1) {
                    int idx = winners[0];
                    equities[idx] += Rational.One;
                    winCounts[idx]++;
                }
                else {
                    Rational share = shares[winnerCount];
                    for (int k = 0; k < winnerCount; k++) {
                        int idx = winners[k];
                        equities[idx] += share;
                        chopCounts[idx]++;
                    }
                }
            }

            HighEquity[] results = new HighEquity[playerCount];
            for (int i = 0; i < playerCount; i++) {
                results[i] = new HighEquity(
                    equities[i] / count,
                    new Rational(winCounts[i], count),
                    new Rational(chopCounts[i], count));
            }

            return results;
        }

        public static HighLowEquity[] CalculateHighLow(Card[] partialBoard, Card[][] holeCards) {
            Card[] deck = ValidateAndBuildDeck(partialBoard, holeCards);
            int playerCount = holeCards.Length;
            Rational[] totalEquities = CreateZeroRationals(playerCount);
            Rational[] highEquities = CreateZeroRationals(playerCount);
            Rational[] lowEquities = CreateZeroRationals(playerCount);
            Rational[] fullPotShares = CreateShares(playerCount, denominatorScale: 1);
            Rational[] halfPotShares = CreateShares(playerCount, denominatorScale: 2);
            int[] highWinners = new int[playerCount];
            int[] lowWinners = new int[playerCount];
            int[] highScoopCounts = new int[playerCount];
            int[] highTieCounts = new int[playerCount];
            int[] lowScoopCounts = new int[playerCount];
            int[] lowTieCounts = new int[playerCount];
            int[] potScoopCounts = new int[playerCount];
            int[] potChopCounts = new int[playerCount];
            int count = 0;

            foreach (Card[] fullBoard in Chooser.EnumerateBoards(deck, partialBoard)) {
                count++;
                FindHighLowWinners(
                    fullBoard,
                    holeCards,
                    highWinners,
                    out int highCount,
                    out ulong highMask,
                    lowWinners,
                    out int lowCount,
                    out ulong lowMask);

                RecordHalfOutcomes(highEquities, highScoopCounts, highTieCounts, highWinners, highCount, fullPotShares[highCount]);

                if (lowCount == 0) {
                    AddShares(totalEquities, highWinners, highCount, fullPotShares[highCount]);
                    if (highCount == 1) {
                        potScoopCounts[highWinners[0]]++;
                    }
                    else {
                        IncrementCounts(potChopCounts, highWinners, highCount);
                    }
                }
                else {
                    RecordHalfOutcomes(lowEquities, lowScoopCounts, lowTieCounts, lowWinners, lowCount, fullPotShares[lowCount]);
                    AddShares(totalEquities, highWinners, highCount, halfPotShares[highCount]);
                    AddShares(totalEquities, lowWinners, lowCount, halfPotShares[lowCount]);

                    ulong anyMask = highMask | lowMask;
                    if (highCount == 1 && lowCount == 1 && highWinners[0] == lowWinners[0]) {
                        int scooper = highWinners[0];
                        potScoopCounts[scooper]++;
                        anyMask &= ~(1UL << scooper);
                    }

                    while (anyMask != 0) {
                        int idx = BitOperations.TrailingZeroCount(anyMask);
                        potChopCounts[idx]++;
                        anyMask &= anyMask - 1;
                    }
                }
            }

            HighLowEquity[] results = new HighLowEquity[playerCount];
            for (int i = 0; i < playerCount; i++) {
                results[i] = new HighLowEquity(
                    totalEquities[i] / count,
                    highEquities[i] / count,
                    lowEquities[i] / count,
                    new Rational(highScoopCounts[i], count),
                    new Rational(highTieCounts[i], count),
                    new Rational(lowScoopCounts[i], count),
                    new Rational(lowTieCounts[i], count),
                    new Rational(potScoopCounts[i], count),
                    new Rational(potChopCounts[i], count));
            }

            return results;
        }

        private static Card[] ValidateAndBuildDeck(Card[] partialBoard, Card[][] holeCards) {
            ArgumentNullException.ThrowIfNull(partialBoard);
            ArgumentNullException.ThrowIfNull(holeCards);

            if (holeCards.Length == 0)
                throw new ArgumentException("At least one hand must be provided.", nameof(holeCards));

            if (Array.Exists(holeCards, hand => hand is null))
                throw new ArgumentException("Hole card arrays cannot be null.", nameof(holeCards));

            if (partialBoard.Length > 5)
                throw new ArgumentException("Board cannot contain more than 5 cards.", nameof(partialBoard));

            Card[] deck = Deck.Build(holeCards, partialBoard);
            int cardsNeeded = 5 - partialBoard.Length;
            if (deck.Length < cardsNeeded)
                throw new ArgumentException("Not enough cards remaining in the deck to complete the board.", nameof(holeCards));

            return deck;
        }

        private static Rational[] CreateZeroRationals(int playerCount) {
            Rational[] values = new Rational[playerCount];
            Array.Fill(values, Rational.Zero);
            return values;
        }

        private static Rational[] CreateShares(int playerCount, int denominatorScale) {
            Rational[] shares = new Rational[playerCount + 1];
            for (int k = 1; k <= playerCount; k++) {
                shares[k] = new Rational(1, (long)k * denominatorScale);
            }
            return shares;
        }

        private static void RecordHalfOutcomes(
            Rational[] equities,
            int[] scoopCounts,
            int[] tieCounts,
            int[] winners,
            int winnerCount,
            Rational share) {
            AddShares(equities, winners, winnerCount, share);
            if (winnerCount == 1) {
                scoopCounts[winners[0]]++;
            }
            else {
                IncrementCounts(tieCounts, winners, winnerCount);
            }
        }

        private static void AddShares(Rational[] wins, int[] winners, int winnerCount, Rational share) {
            for (int k = 0; k < winnerCount; k++) {
                wins[winners[k]] += share;
            }
        }

        private static void IncrementCounts(int[] counts, int[] winners, int winnerCount) {
            for (int k = 0; k < winnerCount; k++) {
                counts[winners[k]]++;
            }
        }

        private static int FindHighWinners(Card[] fullBoard, Card[][] holeCards, Func<Card[], Card[], ushort> makeHand, int[] winners) {
            int winnerCount = 0;
            ushort bestHand = 0;

            for (int i = 0; i < holeCards.Length; i++) {
                ushort currentHand = makeHand(fullBoard, holeCards[i]);
                if (currentHand > bestHand) {
                    bestHand = currentHand;
                    winners[0] = i;
                    winnerCount = 1;
                }
                else if (currentHand == bestHand) {
                    winners[winnerCount++] = i;
                }
            }

            return winnerCount;
        }

        private static void FindHighLowWinners(
            Card[] fullBoard,
            Card[][] holeCards,
            int[] highWinners,
            out int highCount,
            out ulong highMask,
            int[] lowWinners,
            out int lowCount,
            out ulong lowMask) {
            highCount = 0;
            highMask = 0;
            lowCount = 0;
            lowMask = 0;
            ushort bestHigh = 0;
            byte? bestLow = null;

            for (int i = 0; i < holeCards.Length; i++) {
                OmahaShared.MakeHighLowHands(fullBoard, holeCards[i], out ushort currentHigh, out byte? currentLow);

                if (currentHigh > bestHigh) {
                    bestHigh = currentHigh;
                    highWinners[0] = i;
                    highCount = 1;
                    highMask = 1UL << i;
                }
                else if (currentHigh == bestHigh) {
                    highWinners[highCount++] = i;
                    highMask |= 1UL << i;
                }

                if (currentLow is null)
                    continue;

                if (bestLow is null || currentLow < bestLow) {
                    bestLow = currentLow;
                    lowWinners[0] = i;
                    lowCount = 1;
                    lowMask = 1UL << i;
                }
                else if (currentLow == bestLow) {
                    lowWinners[lowCount++] = i;
                    lowMask |= 1UL << i;
                }
            }
        }
    }
}
