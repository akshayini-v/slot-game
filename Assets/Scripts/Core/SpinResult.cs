namespace SlotGame
{
    /// <summary>What the player gets from one spin.</summary>
    public readonly struct SpinResult
    {
        public SpinResult(SymbolData winningSymbol, int payout, int freeSpins)
        {
            WinningSymbol = winningSymbol;
            Payout = payout;
            FreeSpins = freeSpins;
        }

        /// <summary>The symbol that was paid, or null if the spin lost.</summary>
        public SymbolData WinningSymbol { get; }

        public int Payout { get; }
        public int FreeSpins { get; }
        public bool IsWin => WinningSymbol != null;
    }
}
