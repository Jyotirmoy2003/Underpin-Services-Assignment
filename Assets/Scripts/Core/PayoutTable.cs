using System;
using System.Collections.Generic;
using System.Linq;

namespace SlotGame.Core
{
    /// <summary>Decides whether a payline wins and which rule applies.</summary>
    public sealed class PayoutTable
    {
        private readonly Dictionary<SymbolId, PayoutRule> _rules;

        public PayoutTable(IEnumerable<PayoutRule> rules)
        {
            _rules = rules.ToDictionary(rule => rule.Symbol);
        }

        public IReadOnlyCollection<PayoutRule> Rules => _rules.Values;

        /// <summary>The single win condition of the game: every reel shows the same symbol.</summary>
        public bool TryGetWin(IReadOnlyList<SymbolId> payline, out PayoutRule rule)
        {
            rule = default;
            if (payline == null || payline.Count == 0)
            {
                throw new ArgumentException("The payline is empty.", nameof(payline));
            }

            for (int i = 1; i < payline.Count; i++)
            {
                if (payline[i] != payline[0])
                {
                    return false;
                }
            }

            return _rules.TryGetValue(payline[0], out rule);
        }
    }
}
