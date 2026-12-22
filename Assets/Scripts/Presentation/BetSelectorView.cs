using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Presentation
{
    /// <summary>Lets the player step through the available bets.</summary>
    public sealed class BetSelectorView : MonoBehaviour
    {
        [SerializeField] private Button _lowerButton;
        [SerializeField] private Button _raiseButton;
        [SerializeField] private TMP_Text _amountText;

        private IReadOnlyList<int> _options;
        private int _index;
        private bool _isInteractable = true;

        /// <summary>Raised when the player changes the bet.</summary>
        public event Action<int> BetChanged;

        public int CurrentBet => _options[_index];

        private void Awake()
        {
            _lowerButton.onClick.AddListener(() => Step(-1));
            _raiseButton.onClick.AddListener(() => Step(1));
        }

        /// <param name="options">Available bets in ascending order.</param>
        public void Initialize(IReadOnlyList<int> options)
        {
            _options = options;
            _index = 0;
            Refresh();
        }

        /// <summary>Shows the given bet without raising <see cref="BetChanged"/>.</summary>
        public void Select(int bet)
        {
            for (int i = 0; i < _options.Count; i++)
            {
                if (_options[i] == bet)
                {
                    _index = i;
                }
            }

            Refresh();
        }

        public void SetInteractable(bool isInteractable)
        {
            _isInteractable = isInteractable;
            Refresh();
        }

        private void Step(int direction)
        {
            int index = Mathf.Clamp(_index + direction, 0, _options.Count - 1);
            if (index == _index)
            {
                return;
            }

            _index = index;
            Refresh();
            BetChanged?.Invoke(CurrentBet);
        }

        private void Refresh()
        {
            _amountText.text = CreditFormat.Format(CurrentBet);
            _lowerButton.interactable = _isInteractable && _index > 0;
            _raiseButton.interactable = _isInteractable && _index < _options.Count - 1;
        }
    }
}
