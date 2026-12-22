using SlotGame.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Presentation
{
    /// <summary>One line of the paytable: the combination and what it pays at the current bet.</summary>
    public sealed class PaytableRowView : MonoBehaviour
    {
        [SerializeField] private Image[] _icons;
        [SerializeField] private TMP_Text _payoutText;
        [SerializeField] private TMP_Text _bonusText;
        [SerializeField] private Image _highlight;

        public SymbolDefinition Symbol { get; private set; }

        public void Initialize(SymbolDefinition symbol)
        {
            Symbol = symbol;
            foreach (Image icon in _icons)
            {
                icon.sprite = symbol.Sprite;
            }

            _bonusText.text = DescribeBonus(symbol);
            _bonusText.gameObject.SetActive(_bonusText.text.Length > 0);
            SetHighlighted(false);
        }

        public void ShowPayoutFor(int bet) =>
            _payoutText.text = CreditFormat.Format((long)bet * Symbol.BetMultiplier);

        public void SetHighlighted(bool isHighlighted) => _highlight.enabled = isHighlighted;

        private static string DescribeBonus(SymbolDefinition symbol)
        {
            if (symbol.WinsJackpot)
            {
                return "+ JACKPOT";
            }

            return symbol.FreeSpins > 0 ? $"+ {symbol.FreeSpins} FREE SPINS" : string.Empty;
        }
    }
}
