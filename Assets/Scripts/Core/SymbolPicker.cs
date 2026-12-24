using System;
using System.Collections.Generic;

namespace SlotGame
{
    /// <summary>
    /// The random number generator (RNG) of the game.
    /// Every pick is independent: past spins and the player's balance never change the odds.
    /// </summary>
    public class SymbolPicker
    {
        private readonly IReadOnlyList<SymbolData> symbols;
        private readonly Random random;
        private readonly int totalWeight;

        public SymbolPicker(IReadOnlyList<SymbolData> symbols, Random random)
        {
            this.symbols = symbols;
            this.random = random;

            foreach (SymbolData symbol in symbols)
            {
                totalWeight += symbol.Weight;
            }
        }

        /// <summary>Picks one symbol. Its chance is: its weight / the total weight.</summary>
        public SymbolData Pick()
        {
            // Think of a line that is totalWeight long, where each symbol owns a part as long as its weight.
            // We choose a random point on the line and find who owns that point.
            int point = random.Next(totalWeight);

            foreach (SymbolData symbol in symbols)
            {
                if (point < symbol.Weight)
                {
                    return symbol;
                }

                point -= symbol.Weight;
            }

            throw new InvalidOperationException("The symbol list is empty.");
        }

        /// <summary>Picks the final symbol for every reel.</summary>
        public SymbolData[] PickLine(int reelCount)
        {
            var line = new SymbolData[reelCount];

            for (int i = 0; i < reelCount; i++)
            {
                line[i] = Pick();
            }

            return line;
        }
    }
}
