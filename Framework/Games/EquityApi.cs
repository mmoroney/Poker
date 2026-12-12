using System;
using System.Linq;

namespace Framework.Games
{
    public static class EquityApi
    {
        public static HighEquity[] CalculateHoldem(string partialBoard, string[] holeCards)
        {
            return Holdem.CalculateEquity(partialBoard ?? string.Empty, holeCards);
        }

        public static HighEquity[] CalculateOmahaHigh(string partialBoard, string[] holeCards)
        {
            return OmahaHigh.CalculateEquity(partialBoard ?? string.Empty, holeCards);
        }

        public static HighLowEquity[] CalculateOmahaHighLow(string partialBoard, string[] holeCards, int holeCount)
        {
            ArgumentNullException.ThrowIfNull(holeCards);
            if (holeCount < 2)
                throw new ArgumentOutOfRangeException(nameof(holeCount), "Omaha requires at least 2 hole cards.");

            // parse hole cards with specified holeCount
            Card[][] holeCardsParsed = holeCards.Select(s => Parser.ParseHoleCards(s, holeCount)).ToArray();
            return Equity.CalculateHighLow(Parser.ParsePartialBoard(partialBoard ?? string.Empty), holeCardsParsed);
        }
    }
}
