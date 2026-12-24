using System.Collections.Generic;

namespace SlotGame
{
    /// <summary>Checks the middle line and calculates the prize. It has no Unity code, so it is easy to test.</summary>
    public static class PayoutCalculator
    {
        public static SpinResult Evaluate(IReadOnlyList<SymbolData> line, int bet, GameConfig config)
        {
            int freeSpins = CountWilds(line) >= config.WildsNeededForFreeSpins ? config.FreeSpinsAwarded : 0;
            SymbolData winner = FindWinningSymbol(line);
            int payout = winner != null ? bet * winner.PayoutMultiplier : 0;

            return new SpinResult(winner, payout, freeSpins);
        }

        /// <summary>
        /// The player wins only if ALL symbols are the same. A Wild counts as any symbol.
        /// Returns the symbol to pay, or null if there is no win.
        /// </summary>
        private static SymbolData FindWinningSymbol(IReadOnlyList<SymbolData> line)
        {
            SymbolData winner = null;

            foreach (SymbolData symbol in line)
            {
                if (symbol.IsWild)
                {
                    continue;
                }

                if (winner == null)
                {
                    winner = symbol;
                }
                else if (winner != symbol)
                {
                    return null; // Two different normal symbols: no win.
                }
            }

            // If no normal symbol was found, every symbol is a Wild, so the Wild itself is paid.
            return winner != null ? winner : line[0];
        }

        private static int CountWilds(IReadOnlyList<SymbolData> line)
        {
            int count = 0;

            foreach (SymbolData symbol in line)
            {
                if (symbol.IsWild)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
