using System;
using System.Collections.Generic;
using System.Linq;
using SlotGame.Core;
using UnityEngine;

namespace SlotGame.Data
{
    /// <summary>
    /// All balancing data in one asset, so odds and payouts can be tuned without touching code.
    /// The EditMode tests check the return to player that these numbers produce.
    /// </summary>
    [CreateAssetMenu(menuName = "Slot Game/Machine Config", fileName = "SlotMachineConfig")]
    public sealed class SlotMachineConfig : ScriptableObject
    {
        [Tooltip("Listed on the paytable in this order.")]
        [SerializeField] private SymbolDefinition[] _symbols;

        [Tooltip("Symbols printed on each reel. More copies of a symbol means better odds for it.")]
        [SerializeField] private SymbolId[] _reelStrip;

        [Header("Credits")]
        [SerializeField, Min(1)] private int _startingCredits = 1000;
        [SerializeField] private int[] _betOptions = { 10, 50, 100 };

        [Header("Progressive jackpot")]
        [SerializeField, Min(0)] private int _jackpotSeed = 1000;
        [Tooltip("Part of every paid bet that is added to the jackpot.")]
        [SerializeField, Range(0f, 0.2f)] private float _jackpotContribution = 0.05f;

        public IReadOnlyList<SymbolDefinition> Symbols => _symbols;
        public IReadOnlyList<int> BetOptions => _betOptions;
        public int StartingCredits => _startingCredits;
        public int JackpotSeed => _jackpotSeed;
        public float JackpotContribution => _jackpotContribution;
        public int MinBet => _betOptions.Min();
        public int MaxBet => _betOptions.Max();

        public ReelStrip CreateReelStrip() => new ReelStrip(_reelStrip);

        public PayoutTable CreatePayoutTable() => new PayoutTable(_symbols.Select(s => s.ToPayoutRule()));

        public SymbolDefinition GetSymbol(SymbolId id)
        {
            foreach (SymbolDefinition symbol in _symbols)
            {
                if (symbol.Id == id)
                {
                    return symbol;
                }
            }

            throw new ArgumentException($"{name} has no definition for symbol {id}.", nameof(id));
        }
    }
}
