using SlotGame.Core;
using UnityEngine;

namespace SlotGame.Data
{
    /// <summary>Artwork and payout of one symbol, editable in the Inspector.</summary>
    [CreateAssetMenu(menuName = "Slot Game/Symbol", fileName = "Symbol")]
    public sealed class SymbolDefinition : ScriptableObject
    {
        [SerializeField] private SymbolId _id;
        [SerializeField] private Sprite _sprite;

        [Header("Payout for matching every reel")]
        [SerializeField, Min(0)] private int _betMultiplier = 1;
        [SerializeField, Min(0)] private int _freeSpins;
        [SerializeField] private bool _winsJackpot;

        public SymbolId Id => _id;
        public Sprite Sprite => _sprite;
        public int BetMultiplier => _betMultiplier;
        public int FreeSpins => _freeSpins;
        public bool WinsJackpot => _winsJackpot;

        public PayoutRule ToPayoutRule() => new PayoutRule(_id, _betMultiplier, _freeSpins, _winsJackpot);
    }
}
