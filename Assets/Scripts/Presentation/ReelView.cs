using System;
using System.Collections;
using SlotGame.Core;
using SlotGame.Data;
using UnityEngine;

namespace SlotGame.Presentation
{
    /// <summary>Animates one reel and brings it to rest on a stop that was decided beforehand.</summary>
    /// <remarks>
    /// The whole reel is described by a single number: <see cref="_position"/>, the strip coordinate at the
    /// centre line. The symbol with strip index k is drawn (k - position) cells above the centre, so an
    /// increasing position moves the symbols down. A handful of cells is enough to draw an endless strip.
    /// </remarks>
    public sealed class ReelView : MonoBehaviour
    {
        [SerializeField] private ReelMotionSettings _motion;
        [Tooltip("An odd number of cells. The middle one shows the payline.")]
        [SerializeField] private ReelSymbolView[] _cells;
        [Tooltip("Distance between two symbols.")]
        [SerializeField] private float _cellHeight = 100f;

        private ReelStrip _strip;
        private Func<SymbolId, Sprite> _getSprite;
        private float _position;
        private float _speed;
        private int? _requestedStop;
        private float _brakingDistance;

        /// <summary>Raised when the reel hits its stop, just before it bounces back into place.</summary>
        public event Action Landed;

        public bool IsSpinning { get; private set; }

        private ReelSymbolView CentreCell => _cells[_cells.Length / 2];

        public void Initialize(ReelStrip strip, Func<SymbolId, Sprite> getSprite, int startStop)
        {
            _strip = strip;
            _getSprite = getSprite;
            _position = strip.Wrap(startStop);
            Redraw();
        }

        public void StartSpin()
        {
            if (IsSpinning)
            {
                return;
            }

            _requestedStop = null;
            IsSpinning = true;
            StartCoroutine(SpinRoutine());
        }

        /// <summary>Asks a spinning reel to brake and land on the given strip index.</summary>
        public void StopAt(int stop, bool withSuspense)
        {
            _brakingDistance = withSuspense ? _motion.SuspenseBrakingDistance : _motion.BrakingDistance;
            _requestedStop = stop;
        }

        public void SetWinning(bool isWinning) => CentreCell.SetWinning(isWinning);

        private IEnumerator SpinRoutine()
        {
            yield return WindUp();
            yield return Accelerate();

            while (_requestedStop == null)
            {
                Advance(_motion.TopSpeed);
                yield return null;
            }

            // Keep going until the stop is exactly one braking distance away. Every stop therefore
            // looks the same, wherever the reel happened to be when it was told to stop.
            int target = FindNextPosition(_requestedStop.Value, _position + _brakingDistance);
            float brakingPoint = target - _brakingDistance;
            while (_position + _motion.TopSpeed * Time.deltaTime < brakingPoint)
            {
                Advance(_motion.TopSpeed);
                yield return null;
            }

            yield return Brake(target + _motion.OvershootDistance);
            Landed?.Invoke();
            yield return Settle(target);

            // Wrapping keeps the number small, so float precision does not decay over a long session.
            _position = _strip.Wrap(target);
            _speed = 0f;
            Redraw();
            IsSpinning = false;
        }

        private IEnumerator WindUp()
        {
            float start = _position;
            for (float time = 0f; time < _motion.WindUpDuration; time += Time.deltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, time / _motion.WindUpDuration);
                _position = start - _motion.WindUpDistance * progress;
                Redraw();
                yield return null;
            }
        }

        private IEnumerator Accelerate()
        {
            for (float time = 0f; time < _motion.AccelerationDuration; time += Time.deltaTime)
            {
                Advance(_motion.TopSpeed * time / _motion.AccelerationDuration);
                yield return null;
            }
        }

        private IEnumerator Brake(float end)
        {
            float start = _position;
            float distance = end - start;

            // Constant deceleration from top speed to zero covers "distance" in 2 * distance / speed.
            // Using that duration makes the reel brake without a visible change of speed.
            float duration = 2f * distance / _motion.TopSpeed;
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float remaining = 1f - time / duration;
                _position = end - distance * remaining * remaining;
                _speed = _motion.TopSpeed * remaining;
                Redraw();
                yield return null;
            }

            _position = end;
            _speed = 0f;
            Redraw();
        }

        private IEnumerator Settle(float target)
        {
            float start = _position;
            for (float time = 0f; time < _motion.SettleDuration; time += Time.deltaTime)
            {
                _position = Mathf.SmoothStep(start, target, time / _motion.SettleDuration);
                Redraw();
                yield return null;
            }
        }

        private void Advance(float speed)
        {
            _speed = speed;
            _position += speed * Time.deltaTime;
            Redraw();
        }

        /// <summary>First position at or after <paramref name="earliest"/> that shows the given stop.</summary>
        private int FindNextPosition(int stop, float earliest)
        {
            int position = Mathf.CeilToInt(earliest);
            return position + _strip.Wrap(stop - position);
        }

        private void Redraw()
        {
            int centre = Mathf.RoundToInt(_position);
            int halfCount = _cells.Length / 2;
            float speedRatio = Mathf.Clamp01(_speed / _motion.TopSpeed);
            float stretch = _motion.SpeedStretch * speedRatio;
            float alpha = Mathf.Lerp(1f, _motion.TopSpeedAlpha, speedRatio);

            for (int i = 0; i < _cells.Length; i++)
            {
                int stripIndex = centre + i - halfCount;
                _cells[i].SetSprite(_getSprite(_strip[stripIndex]));
                _cells[i].SetMotion((stripIndex - _position) * _cellHeight, stretch, alpha);
            }
        }
    }
}
