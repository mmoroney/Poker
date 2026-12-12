using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Games
{
    public static class Holdem
    {
        public static HighEquity[] CalculateEquity(string partialBoard, string[] holeCards) {
            ArgumentNullException.ThrowIfNull(holeCards);
            Card[][] holeCardsParsed = holeCards.Select(s => Parser.ParseHoleCards(s, 2)).ToArray();
            return Equity.CalculateHigh(Parser.ParsePartialBoard(partialBoard), holeCardsParsed, MakeHoldemHand);
        }

        private static ushort MakeHoldemHand(Card[] board, Card[] holeCards) {
            Span<Card> all = stackalloc Card[7];
            board.CopyTo(all);
            holeCards.CopyTo(all.Slice(5));
            Span<Card> hand = stackalloc Card[5];

            ushort best = 0;
            for (int skip1 = 0; skip1 < 6; skip1++) {
                for (int skip2 = skip1 + 1; skip2 < 7; skip2++) {
                    int idx = 0;
                    for (int i = 0; i < 7; i++) {
                        if (i != skip1 && i != skip2) {
                            hand[idx++] = all[i];
                        }
                    }

                    ushort score = LookupTable.Lookup(hand[0], hand[1], hand[2], hand[3], hand[4]);
                    if (score > best) {
                        best = score;
                    }
                }
            }

            return best;
        }
    }
}
