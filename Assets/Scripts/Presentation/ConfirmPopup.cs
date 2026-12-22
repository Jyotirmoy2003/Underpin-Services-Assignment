using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Presentation
{
    /// <summary>A modal yes/no question. The opening animation plays whenever it is activated.</summary>
    public sealed class ConfirmPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _body;
        [SerializeField] private Button _yesButton;
        [SerializeField] private Button _noButton;
        [SerializeField] private Button _closeButton;

        private Action<bool> _onAnswered;

        public bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            _yesButton.onClick.AddListener(() => Answer(true));
            _noButton.onClick.AddListener(() => Answer(false));
            _closeButton.onClick.AddListener(() => Answer(false));
        }

        /// <param name="onAnswered">Receives true for yes, and false for no or close.</param>
        public void Show(string title, string body, Action<bool> onAnswered)
        {
            _title.text = title;
            _body.text = body;
            _onAnswered = onAnswered;
            gameObject.SetActive(true);
        }

        private void Answer(bool isYes)
        {
            gameObject.SetActive(false);
            _onAnswered?.Invoke(isYes);
        }
    }
}
