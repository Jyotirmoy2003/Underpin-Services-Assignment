using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>Immutable record of one spin. The presentation layer only plays it back.</summary>
    public sealed class SpinResult
    {
        public SpinResult(
            IReadOnlyList<int> stops,
            IReadOnlyList<SymbolId> payline,
            int bet,
            bool wasFreeSpin,
            SymbolId? winningSymbol,
            long linePayout,
            long jackpotPayout,
            int freeSpinsAwarded)
        {
            Stops = stops;
            Payline = payline;
            Bet = bet;
            WasFreeSpin = wasFreeSpin;
            WinningSymbol = winningSymbol;
            LinePayout = linePayout;
            JackpotPayout = jackpotPayout;
            FreeSpinsAwarded = freeSpinsAwarded;
        }

        /// <summary>Strip index each reel stops on.</summary>
        public IReadOnlyList<int> Stops { get; }

        /// <summary>Symbols on the centre line, left to right.</summary>
        public IReadOnlyList<SymbolId> Payline { get; }

        public int Bet { get; }
        public bool WasFreeSpin { get; }
        public SymbolId? WinningSymbol { get; }
        public long LinePayout { get; }
        public long JackpotPayout { get; }
        public int FreeSpinsAwarded { get; }

        public bool IsWin => WinningSymbol.HasValue;
        public bool IsJackpot => JackpotPayout > 0;
        public long TotalPayout => LinePayout + JackpotPayout;
    }
}
