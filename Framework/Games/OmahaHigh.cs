using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Games
{
    public static class OmahaHigh
    {
        public static HighEquity[] CalculateEquity(string partialBoard, string[] holeCards) {
            ArgumentNullException.ThrowIfNull(holeCards);
            Card[][] holeCardsParsed = holeCards.Select(s => Parser.ParseHoleCards(s, 4)).ToArray();
            return Equity.CalculateHigh(Parser.ParsePartialBoard(partialBoard), holeCardsParsed, OmahaShared.MakeHighHand);
        }
    }
}
