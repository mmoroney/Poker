using System;

namespace Framework.Games {
    internal static class OmahaShared {
        public static ushort MakeHighHand(Card[] board, Card[] holeCards)
            => Evaluate(board, holeCards, evaluateLow: false, out _);

        public static void MakeHighLowHands(Card[] board, Card[] holeCards, out ushort bestHigh, out byte? bestLow)
            => bestHigh = Evaluate(board, holeCards, evaluateLow: true, out bestLow);

        private static ushort Evaluate(Card[] board, Card[] holeCards, bool evaluateLow, out byte? bestLow) {
            ushort bestHigh = 0;
            bestLow = null;
            int holeLen = holeCards.Length;

            for (int b0 = 0; b0 < 3; b0++) {
                Card cb0 = board[b0];
                for (int b1 = b0 + 1; b1 < 4; b1++) {
                    Card cb1 = board[b1];
                    for (int b2 = b1 + 1; b2 < 5; b2++) {
                        Card cb2 = board[b2];
                        for (int h0 = 0; h0 < holeLen - 1; h0++) {
                            Card ch0 = holeCards[h0];
                            for (int h1 = h0 + 1; h1 < holeLen; h1++) {
                                Card ch1 = holeCards[h1];
                                ushort high = LookupTable.Lookup(cb0, cb1, cb2, ch0, ch1);
                                if (high > bestHigh) {
                                    bestHigh = high;
                                }

                                if (evaluateLow) {
                                    byte? low = Encoder.EncodeLow(cb0, cb1, cb2, ch0, ch1);
                                    if (low is not null && (bestLow is null || low < bestLow)) {
                                        bestLow = low;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return bestHigh;
        }
    }
}
