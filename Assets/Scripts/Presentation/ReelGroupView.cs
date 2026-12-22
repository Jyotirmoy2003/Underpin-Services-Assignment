using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SlotGame.Core;
using SlotGame.Data;
using UnityEngine;

namespace SlotGame.Presentation
{
    /// <summary>Starts all reels together and stops them one by one from left to right.</summary>
    public sealed class ReelGroupView : MonoBehaviour
    {
        [SerializeField] private ReelMotionSettings _motion;
        [SerializeField] private ReelView[] _reels;

        /// <summary>Raised each time a reel hits its stop.</summary>
        public event Action ReelLanded;

        public int ReelCount => _reels.Length;

        public void Initialize(ReelStrip strip, Func<SymbolId, Sprite> getSprite, SymbolId attractSymbol)
        {
            // Greet the player with the top prize lined up, as an unused machine would.
            int startStop = Enumerable.Range(0, strip.Length).First(i => strip[i] == attractSymbol);
            foreach (ReelView reel in _reels)
            {
                reel.Initialize(strip, getSprite, startStop);
                reel.Landed += () => ReelLanded?.Invoke();
            }
        }

        /// <summary>Plays a complete spin and ends when the last reel is at rest.</summary>
        public IEnumerator Spin(SpinResult result)
        {
            foreach (ReelView reel in _reels)
            {
                reel.StartSpin();
            }

            yield return new WaitForSeconds(
                _motion.WindUpDuration + _motion.AccelerationDuration + _motion.SpinDuration);

            for (int i = 0; i < _reels.Length; i++)
            {
                _reels[i].StopAt(result.Stops[i], IsSuspenseful(result.Payline, i));
                yield return new WaitWhile(() => _reels[i].IsSpinning);
                yield return new WaitForSeconds(_motion.StopInterval);
            }
        }

        public void SetWinning(bool isWinning)
        {
            foreach (ReelView reel in _reels)
            {
                reel.SetWinning(isWinning);
            }
        }

        /// <summary>True for the last reel when all the others already match.</summary>
        private static bool IsSuspenseful(IReadOnlyList<SymbolId> payline, int reelIndex)
        {
            return reelIndex > 0
                && reelIndex == payline.Count - 1
                && payline.Take(reelIndex).All(symbol => symbol == payline[0]);
        }
    }
}
