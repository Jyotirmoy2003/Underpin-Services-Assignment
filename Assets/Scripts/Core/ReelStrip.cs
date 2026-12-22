using System;
using System.Collections.Generic;
using System.Linq;

namespace SlotGame.Core
{
    /// <summary>
    /// The looping band of symbols on a reel. Every stop is equally likely, so a symbol's odds
    /// are simply how many times it is printed on the strip, as on a mechanical machine.
    /// </summary>
    public sealed class ReelStrip
    {
        private readonly SymbolId[] _symbols;

        public ReelStrip(IEnumerable<SymbolId> symbols)
        {
            _symbols = symbols?.ToArray() ?? throw new ArgumentNullException(nameof(symbols));
            if (_symbols.Length == 0)
            {
                throw new ArgumentException("A reel strip needs at least one symbol.", nameof(symbols));
            }
        }

        public int Length => _symbols.Length;

        /// <summary>Symbol at a position. Any integer is valid because the strip loops.</summary>
        public SymbolId this[int position] => _symbols[Wrap(position)];

        /// <summary>Maps any integer position onto a stop index in [0, Length).</summary>
        public int Wrap(int position)
        {
            int remainder = position % _symbols.Length;
            return remainder < 0 ? remainder + _symbols.Length : remainder;
        }

        public double ProbabilityOf(SymbolId symbol) =>
            _symbols.Count(s => s == symbol) / (double)_symbols.Length;
    }
}
