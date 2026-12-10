using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Games {
    internal static class Equity {
        public static Rational[] CalculateHigh(Card[] partialBoard, Card[][] holeCards, Func<Card[], Card[], ushort> makeHand) {
            Card[] deck = ValidateAndBuildDeck(partialBoard, holeCards);
            Rational[] wins = Enumerable.Range(start: 0, count: holeCards.Length)
                .Select(_ => Rational.Zero)
                .ToArray();

            int count = 0;

            foreach (Card[] fullBoard in GetFullBoards(deck, partialBoard)) {
                count++;
                Rational[] result = GetWinsHigh(fullBoard, holeCards, makeHand);
                for (int i = 0; i < result.Length; i++)
                    wins[i] = wins[i] + result[i];
            }

            return wins.Select(i => i / count).ToArray();
        }

        public static Rational[] CalculateHighLow(Card[] partialBoard, Card[][] holeCards) {
            Card[] deck = ValidateAndBuildDeck(partialBoard, holeCards);
            Rational[] wins = Enumerable.Range(start: 0, count: holeCards.Length)
                .Select(_ => Rational.Zero)
                .ToArray();

            int count = 0;

            foreach (Card[] fullBoard in GetFullBoards(deck, partialBoard)) {
                count++;
                Rational[] highResult = GetWinsHigh(fullBoard, holeCards, OmahaShared.MakeHighHand);
                Rational[]? lowResult = GetWinsLow(fullBoard, holeCards);

                for (int i = 0; i < holeCards.Length; i++)
                    wins[i] = wins[i] + ((lowResult is null) ? highResult[i] : (highResult[i] + lowResult[i]) / 2);
            }

            return wins.Select(i => i / count).ToArray();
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

        private static IEnumerable<Card[]> GetFullBoards(Card[] deck, Card[] partialBoard) {
            foreach (Card[] fullBoard in Chooser.Choose(deck, 5 - partialBoard.Length)) {
                yield return partialBoard.Concat(fullBoard).ToArray();
            }
        }

        private static Rational[] GetWinsHigh(Card[] fullBoard, Card[][] holeCards, Func<Card[], Card[], ushort> makeHand) {
            HashSet<int> winners = new();
            ushort bestHand = 0;

            for (int i = 0; i < holeCards.Length; i++) {
                ushort currentHand = makeHand(fullBoard, holeCards[i]);
                if (currentHand > bestHand) {
                    bestHand = currentHand;
                    winners.Clear();
                    winners.Add(i);
                }
                else if (currentHand == bestHand)
                    winners.Add(i);
            }


            Rational result = Rational.One / winners.Count;
            Rational[] wins = Enumerable.Range(start: 0, count: holeCards.Length)
                .Select(_ => Rational.Zero)
                .ToArray();

            for (int i = 0; i < holeCards.Length; i++) {
                if (winners.Contains(i))
                    wins[i] = result;
            }

            return wins;
        }

        private static Rational[]? GetWinsLow(Card[] fullBoard, Card[][] holeCards) {
            HashSet<int> winners = new();
            byte? bestLow = null;

            for (int i = 0; i < holeCards.Length; i++) {
                byte? currentHand = OmahaShared.MakeLowHand(fullBoard, holeCards[i]);
                if (currentHand is null)
                    continue;

                if (bestLow is null || currentHand < bestLow) {
                    bestLow = currentHand;
                    winners.Clear();
                    winners.Add(i);
                }
                else if (currentHand == bestLow)
                    winners.Add(i);
            }

            if (bestLow is null)
                return null;

            Rational result = Rational.One / winners.Count;
            Rational[] wins = Enumerable.Range(start: 0, count: holeCards.Length)
                .Select(_ => Rational.Zero)
                .ToArray();

            for (int i = 0; i < holeCards.Length; i++) {
                if (winners.Contains(i))
                    wins[i] = result;
            }

            return wins;
        }
    }
}
