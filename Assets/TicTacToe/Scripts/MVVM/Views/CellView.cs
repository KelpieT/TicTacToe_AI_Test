using System;
using TMPro;
using TicTacToe.Core.Enums;
using UnityEngine;
using UnityEngine.UI;

namespace TicTacToe.MVVM.Views
{
    /// <summary>
    /// Pure view — no game logic. Receives state via Initialize / Refresh.
    /// No Start() / Update() used.
    /// </summary>
    public class CellView : MonoBehaviour
    {
        [SerializeField] private Button   _button;
        [SerializeField] private TMP_Text _label;

        private int          _index;
        private Action<int>  _onClick;

        // ── Initialization (replaces Start) ────────────────────────────────────
        public void Initialize(int index, Action<int> onClick)
        {
            _index   = index;
            _onClick = onClick;
            _button.onClick.AddListener(HandleClick);
            Refresh(CellState.Empty, interactable: true);
        }

        // ── State update ───────────────────────────────────────────────────────
        public void Refresh(CellState state, bool interactable)
        {
            _label.text = state switch
            {
                CellState.X => "X",
                CellState.O => "O",
                _           => string.Empty
            };
            _button.interactable = interactable && state == CellState.Empty;
        }

        // ── Internal ───────────────────────────────────────────────────────────
        private void HandleClick() => _onClick?.Invoke(_index);

        private void OnDestroy() => _button.onClick.RemoveListener(HandleClick);
    }
}