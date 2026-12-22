using System;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Presentation
{
    /// <summary>The handle on the side of the machine. Clicking it requests a spin.</summary>
    public sealed class LeverView : MonoBehaviour
    {
        private static readonly int PullTrigger = Animator.StringToHash("Pull");

        [SerializeField] private Button _button;
        [SerializeField] private Animator _animator;

        public event Action Clicked;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke());

        public void SetInteractable(bool isInteractable) => _button.interactable = isInteractable;

        public void PlayPull() => _animator.SetTrigger(PullTrigger);
    }
}
