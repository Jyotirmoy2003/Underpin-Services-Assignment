using System.Collections;
using SlotGame.Core;
using SlotGame.Data;
using UnityEngine;

namespace SlotGame.Presentation
{
    /// <summary>Celebrates a win with symbols, paytable, sound and burst, scaled to the size of the win.</summary>
    public sealed class WinPresenter : MonoBehaviour
    {
        [SerializeField] private ReelGroupView _reels;
        [SerializeField] private PaytableView _paytable;
        [SerializeField] private SymbolBurst _burst;
        [SerializeField] private SoundPlayer _sound;

        [Tooltip("Payouts of at least this many times the bet count as a big win.")]
        [SerializeField, Min(1)] private int _bigWinMultiplier = 10;

        [Header("Seconds until the next spin is allowed")]
        [SerializeField, Min(0f)] private float _smallWinDuration = 0.9f;
        [SerializeField, Min(0f)] private float _bigWinDuration = 2.2f;
        [SerializeField, Min(0f)] private float _jackpotDuration = 3.5f;

        /// <summary>Starts the celebration and ends when the player may spin again.</summary>
        /// <remarks>The symbols keep pulsing until <see cref="Clear"/> is called by the next spin.</remarks>
        public IEnumerator Present(SpinResult result, SymbolDefinition symbol)
        {
            WinTier tier = GetTier(result);
            _reels.SetWinning(true);
            _paytable.Highlight(symbol.Id);
            _sound.PlayWin(tier);

            switch (tier)
            {
                case WinTier.Jackpot:
                    _burst.Play(symbol.Sprite, 60);
                    yield return new WaitForSeconds(_jackpotDuration);
                    break;
                case WinTier.Big:
                    _burst.Play(symbol.Sprite, 30);
                    yield return new WaitForSeconds(_bigWinDuration);
                    break;
                default:
                    _burst.Play(symbol.Sprite, 8);
                    yield return new WaitForSeconds(_smallWinDuration);
                    break;
            }
        }

        public void Clear()
        {
            _reels.SetWinning(false);
            _paytable.Highlight(null);
        }

        private WinTier GetTier(SpinResult result)
        {
            if (result.IsJackpot)
            {
                return WinTier.Jackpot;
            }

            return result.TotalPayout >= (long)result.Bet * _bigWinMultiplier ? WinTier.Big : WinTier.Small;
        }
    }
}
