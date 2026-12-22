namespace SlotGame.Core
{
    /// <summary>What the player receives when every reel shows <see cref="Symbol"/>.</summary>
    public readonly struct PayoutRule
    {
        public PayoutRule(SymbolId symbol, int betMultiplier, int freeSpins = 0, bool winsJackpot = false)
        {
            Symbol = symbol;
            BetMultiplier = betMultiplier;
            FreeSpins = freeSpins;
            WinsJackpot = winsJackpot;
        }

        public SymbolId Symbol { get; }
        public int BetMultiplier { get; }
        public int FreeSpins { get; }
        public bool WinsJackpot { get; }
    }
}
