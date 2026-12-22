using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Presentation
{
    /// <summary>Credit displays, the message line and the general buttons.</summary>
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private CreditCounter _balance;
        [SerializeField] private CreditCounter _lastWin;
        [SerializeField] private CreditCounter _jackpot;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private Button _spinButton;
        [SerializeField] private TMP_Text _spinLabel;
        [SerializeField] private Button _soundButton;
        [SerializeField] private TMP_Text _soundLabel;
        [SerializeField] private Button _restartButton;

        public event Action SpinClicked;
        public event Action SoundClicked;
        public event Action RestartClicked;

        private void Awake()
        {
            _spinButton.onClick.AddListener(() => SpinClicked?.Invoke());
            _soundButton.onClick.AddListener(() => SoundClicked?.Invoke());
            _restartButton.onClick.AddListener(() => RestartClicked?.Invoke());
        }

        public void SetValuesImmediately(long balance, long lastWin, long jackpot)
        {
            _balance.SetImmediately(balance);
            _lastWin.SetImmediately(lastWin);
            _jackpot.SetImmediately(jackpot);
        }

        public void ShowBalance(long balance) => _balance.CountTo(balance);
        public void ShowLastWin(long win) => _lastWin.CountTo(win);
        public void ClearLastWin() => _lastWin.SetImmediately(0);
        public void ShowJackpot(long prize) => _jackpot.CountTo(prize);
        public void ShowMessage(string message) => _message.text = message;
        public void ShowSoundState(bool isOn) => _soundLabel.text = isOn ? "SOUND: ON" : "SOUND: OFF";

        public void SetInteractable(bool isInteractable)
        {
            _spinButton.interactable = isInteractable;
            _restartButton.interactable = isInteractable;
            _spinLabel.alpha = isInteractable ? 1f : 0.4f;
        }
    }
}
