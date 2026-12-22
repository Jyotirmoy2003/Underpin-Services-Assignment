using TMPro;
using UnityEngine;

namespace SlotGame.Presentation
{
    /// <summary>A credit amount that counts smoothly towards its new value.</summary>
    public sealed class CreditCounter : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0.01f)] private float _duration = 0.8f;

        private double _shown;
        private double _from;
        private long _target;
        private float _elapsed;

        private void Awake() => enabled = false;

        public void SetImmediately(long value)
        {
            _target = value;
            _shown = value;
            Refresh();
            enabled = false;
        }

        public void CountTo(long value)
        {
            _from = _shown;
            _target = value;
            _elapsed = 0f;
            enabled = true;
        }

        // Update only runs while counting, because the component disables itself at the end.
        private void Update()
        {
            _elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(_elapsed / _duration);
            float eased = 1f - (1f - progress) * (1f - progress);
            _shown = progress < 1f ? _from + (_target - _from) * eased : _target;
            Refresh();
            enabled = progress < 1f;
        }

        private void Refresh() => _text.text = CreditFormat.Format((long)_shown);
    }
}
