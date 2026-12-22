using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Presentation
{
    /// <summary>One visible symbol cell on a reel.</summary>
    /// <remarks>
    /// The root is moved and stretched by <see cref="ReelView"/>, while the child icon is scaled by the
    /// Animator. Two objects keep the two from overwriting each other's scale.
    /// </remarks>
    public sealed class ReelSymbolView : MonoBehaviour
    {
        private static readonly int WinningParameter = Animator.StringToHash("Winning");

        [SerializeField] private RectTransform _root;
        [SerializeField] private Image _icon;
        [SerializeField] private Animator _animator;

        public void SetSprite(Sprite sprite) => _icon.sprite = sprite;

        public void SetMotion(float verticalPosition, float stretch, float alpha)
        {
            _root.anchoredPosition = new Vector2(0f, verticalPosition);
            _root.localScale = new Vector3(1f, 1f + stretch, 1f);

            Color color = _icon.color;
            color.a = alpha;
            _icon.color = color;
        }

        public void SetWinning(bool isWinning) => _animator.SetBool(WinningParameter, isWinning);
    }
}
