using System.Collections.Generic;
using SlotGame.Core;
using SlotGame.Data;
using UnityEngine;

namespace SlotGame.Presentation
{
    /// <summary>Lists every winning combination. Built from the config, so it always tells the truth.</summary>
    public sealed class PaytableView : MonoBehaviour
    {
        [SerializeField] private PaytableRowView _rowPrefab;
        [SerializeField] private Transform _rowParent;

        private readonly List<PaytableRowView> _rows = new List<PaytableRowView>();

        public void Initialize(IEnumerable<SymbolDefinition> symbols)
        {
            foreach (SymbolDefinition symbol in symbols)
            {
                PaytableRowView row = Instantiate(_rowPrefab, _rowParent);
                row.Initialize(symbol);
                _rows.Add(row);
            }
        }

        public void ShowPayoutsFor(int bet)
        {
            foreach (PaytableRowView row in _rows)
            {
                row.ShowPayoutFor(bet);
            }
        }

        /// <summary>Highlights the row of the winning symbol, or none when null.</summary>
        public void Highlight(SymbolId? winner)
        {
            foreach (PaytableRowView row in _rows)
            {
                row.SetHighlighted(row.Symbol.Id == winner);
            }
        }
    }
}
