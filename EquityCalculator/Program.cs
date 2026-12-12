using Framework;
using Framework.Games;
using System;
using System.Collections.Generic;
using System.CommandLine;
using System.CommandLine.Invocation;
using System.Linq;

  var handsOption = new Option<string>("--hands", "Comma-separated list of hands (required)") { IsRequired = true };
var boardOption = new Option<string?>("--board", () => null, "Optional board (1-5 cards)");

var root = new RootCommand("EquityCalculator") { handsOption, boardOption };

root.SetHandler((string handsValue, string? boardValue) => {
    ValidateInputs(handsValue, boardValue);
}, handsOption, boardOption);

int exitCode = await root.InvokeAsync(args);
Environment.Exit(exitCode);

static void ValidateInputs(string handsValue, string? boardValue)
{
    // split hands by comma
    string[] handStrings = handsValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    if (handStrings.Length < 2)
    {
        Console.Error.WriteLine("Error: at least two hands must be supplied in --hands (comma-separated).");
        Environment.Exit(1);
    }

    // parse each hand into Card[]
    List<Card[]> hands = new();
    int cardsPerHand = -1;
    var globalSeen = new HashSet<Card>();

    for (int h = 0; h < handStrings.Length; h++)
    {
        string hs = handStrings[h];
        if (hs.Length % 2 != 0)
        {
            Console.Error.WriteLine($"Invalid hand format for hand #{h + 1}: '{hs}'");
            Environment.Exit(1);
        }

        int count = hs.Length / 2;
        // only allow 2, 4, 5 or 6 cards per hand
        if (!(count == 2 || count == 4 || count == 5 || count == 6))
        {
            Console.Error.WriteLine($"Invalid number of cards in hand #{h + 1}: {count}. Must be 2, 4, 5 or 6.");
            Environment.Exit(1);
        }

        if (cardsPerHand == -1) cardsPerHand = count;
        else if (cardsPerHand != count)
        {
            Console.Error.WriteLine("All hands must have the same number of cards.");
            Environment.Exit(1);
        }

        var cards = new Card[count];
        var seen = new HashSet<Card>();
        for (int i = 0; i < count; i++)
        {
            string token = hs.Substring(i * 2, 2);
            try
            {
                var card = Card.Parse(token);
                cards[i] = card;
                if (!seen.Add(card))
                {
                    Console.Error.WriteLine($"Duplicate card '{token}' within hand #{h + 1}.");
                    Environment.Exit(1);
                }
                if (!globalSeen.Add(card))
                {
                    Console.Error.WriteLine($"Duplicate card '{token}' across hands.");
                    Environment.Exit(1);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Invalid card '{token}' in hand #{h + 1}: {ex.Message}");
                Environment.Exit(1);
            }
        }

        hands.Add(cards);
    }

    // optional board validation
    string boardParam = string.IsNullOrWhiteSpace(boardValue) ? string.Empty : boardValue.Trim();
    if (boardParam.Length > 0)
    {
        if (boardParam.Length % 2 != 0)
        {
            Console.Error.WriteLine("Invalid board format.");
            Environment.Exit(1);
        }
        int boardCount = boardParam.Length / 2;
        if (boardCount < 1 || boardCount > 5)
        {
            Console.Error.WriteLine("Board must contain between 1 and 5 cards if supplied.");
            Environment.Exit(1);
        }

        var boardSeen = new HashSet<Card>();
        for (int i = 0; i < boardCount; i++)
        {
            string token = boardParam.Substring(i * 2, 2);
            try
            {
                var card = Card.Parse(token);
                if (!boardSeen.Add(card))
                {
                    Console.Error.WriteLine($"Duplicate card '{token}' within board.");
                    Environment.Exit(1);
                }
                if (!globalSeen.Add(card))
                {
                    Console.Error.WriteLine($"Duplicate card '{token}' between board and hands.");
                    Environment.Exit(1);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Invalid board card '{token}': {ex.Message}");
                Environment.Exit(1);
            }
        }
    }

    // perform equity calculation based on cards per hand
    string gameType;

    if (cardsPerHand == 2 || cardsPerHand == 4)
    {
        gameType = cardsPerHand == 2 ? "holdem" : "omaha high";
        HighEquity[] equities = cardsPerHand == 2
            ? Framework.Games.EquityApi.CalculateHoldem(boardParam, handStrings)
            : Framework.Games.EquityApi.CalculateOmahaHigh(boardParam, handStrings);

        Console.WriteLine(gameType);
        if (!string.IsNullOrWhiteSpace(boardParam))
            Console.WriteLine($"Board: {boardParam}");

        for (int i = 0; i < handStrings.Length; i++)
        {
            HighEquity e = equities[i];
            Console.WriteLine(
                $"{handStrings[i]}: Equity {e.Equity.Value * 100.0:F2}% " +
                $"(Win {e.Win.Value * 100.0:F2}%, Chop {e.Chop.Value * 100.0:F2}%, Lose {e.Lose.Value * 100.0:F2}%)");
        }
    }
    else
    {
        gameType = "omaha high low";
        HighLowEquity[] equities = Framework.Games.EquityApi.CalculateOmahaHighLow(boardParam, handStrings, cardsPerHand);

        Console.WriteLine(gameType);
        if (!string.IsNullOrWhiteSpace(boardParam))
            Console.WriteLine($"Board: {boardParam}");

        for (int i = 0; i < handStrings.Length; i++)
        {
            HighLowEquity e = equities[i];
            Console.WriteLine(
                $"{handStrings[i]}: Equity {e.Equity.Value * 100.0:F2}% " +
                $"(High {e.HighEquity.Value * 100.0:F2}% [Scoop {e.HighScoop.Value * 100.0:F2}%, Tie {e.HighTie.Value * 100.0:F2}%], " +
                $"Low {e.LowEquity.Value * 100.0:F2}% [Scoop {e.LowScoop.Value * 100.0:F2}%, Tie {e.LowTie.Value * 100.0:F2}%], " +
                $"Pot [Scoop {e.Scoop.Value * 100.0:F2}%, Chop {e.Chop.Value * 100.0:F2}%, Lose {e.Lose.Value * 100.0:F2}%])");
        }
    }
}
