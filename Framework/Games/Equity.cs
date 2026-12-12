using System;

namespace Framework.Games {
    internal static class Equity {
        public static Rational[] CalculateHigh(Card[] partialBoard, Card[][] holeCards, Func<Card[], Card[], ushort> makeHand) {
            Card[] deck = ValidateAndBuildDeck(partialBoard, holeCards);
            int playerCount = holeCards.Length;
            Rational[] wins = CreateZeroEquities(playerCount);
            Rational[] shares = CreateShares(playerCount, denominatorScale: 1);
            int[] winners = new int[playerCount];
            int count = 0;

            foreach (Card[] fullBoard in Chooser.EnumerateBoards(deck, partialBoard)) {
                count++;
                int winnerCount = FindHighWinners(fullBoard, holeCards, makeHand, winners);
                AddShares(wins, winners, winnerCount, shares[winnerCount]);
            }

            return NormalizeEquities(wins, count);
        }

        public static Rational[] CalculateHighLow(Card[] partialBoard, Card[][] holeCards) {
            Card[] deck = ValidateAndBuildDeck(partialBoard, holeCards);
            int playerCount = holeCards.Length;
            Rational[] wins = CreateZeroEquities(playerCount);
            Rational[] fullPotShares = CreateShares(playerCount, denominatorScale: 1);
            Rational[] halfPotShares = CreateShares(playerCount, denominatorScale: 2);
            int[] highWinners = new int[playerCount];
            int[] lowWinners = new int[playerCount];
            int count = 0;

            foreach (Card[] fullBoard in Chooser.EnumerateBoards(deck, partialBoard)) {
                count++;
                FindHighLowWinners(fullBoard, holeCards, highWinners, out int highCount, lowWinners, out int lowCount);

                if (lowCount == 0) {
                    AddShares(wins, highWinners, highCount, fullPotShares[highCount]);
                }
                else {
                    AddShares(wins, highWinners, highCount, halfPotShares[highCount]);
                    AddShares(wins, lowWinners, lowCount, halfPotShares[lowCount]);
                }
            }

            return NormalizeEquities(wins, count);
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

        private static Rational[] CreateZeroEquities(int playerCount) {
            Rational[] wins = new Rational[playerCount];
            Array.Fill(wins, Rational.Zero);
            return wins;
        }

        private static Rational[] CreateShares(int playerCount, int denominatorScale) {
            Rational[] shares = new Rational[playerCount + 1];
            for (int k = 1; k <= playerCount; k++) {
                shares[k] = new Rational(1, (long)k * denominatorScale);
            }
            return shares;
        }

        private static void AddShares(Rational[] wins, int[] winners, int winnerCount, Rational share) {
            for (int k = 0; k < winnerCount; k++) {
                wins[winners[k]] += share;
            }
        }

        private static Rational[] NormalizeEquities(Rational[] wins, int boardCount) {
            for (int i = 0; i < wins.Length; i++) {
                wins[i] /= boardCount;
            }
            return wins;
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
            int[] lowWinners,
            out int lowCount) {
            highCount = 0;
            lowCount = 0;
            ushort bestHigh = 0;
            byte? bestLow = null;

            for (int i = 0; i < holeCards.Length; i++) {
                OmahaShared.MakeHighLowHands(fullBoard, holeCards[i], out ushort currentHigh, out byte? currentLow);

                if (currentHigh > bestHigh) {
                    bestHigh = currentHigh;
                    highWinners[0] = i;
                    highCount = 1;
                }
                else if (currentHigh == bestHigh) {
                    highWinners[highCount++] = i;
                }

                if (currentLow is null)
                    continue;

                if (bestLow is null || currentLow < bestLow) {
                    bestLow = currentLow;
                    lowWinners[0] = i;
                    lowCount = 1;
                }
                else if (currentLow == bestLow) {
                    lowWinners[lowCount++] = i;
                }
            }
        }
    }
}
