using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TicTacToe.Core.Enums;
using TicTacToe.MVVM.ViewModels;
using TicTacToe.Settings;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TicTacToe.MVVM.Views
{
    /// <summary>
    /// Root view for the TicTacToe minigame.
    /// Wired to the ViewModel via UniRx subscriptions — no Update() required.
    /// </summary>
    public class TicTacToeView : MonoBehaviour
    {
        [Header("Grid")]
        [SerializeField] private Transform _gridRoot;

        [Header("Status")]
        [SerializeField] private TMP_Text _statusLabel;

        // Injected before InitializeAsync is called
        private TicTacToeSettings   _settings;
        private TicTacToeViewModel  _vm;
        private readonly List<CellView>       _cells       = new(9);
        private readonly CompositeDisposable  _disposables = new();

        // ── Entry point (replaces Start) ───────────────────────────────────────
        public async UniTask InitializeAsync(TicTacToeViewModel vm, TicTacToeSettings settings)
        {
            _vm       = vm;
            _settings = settings;

            await SpawnCellsAsync();
            Bind();
        }

        // ── Cell creation via Addressables ─────────────────────────────────────
        private async UniTask SpawnCellsAsync()
        {
            for (int i = 0; i < 9; i++)
            {
                var handle = Addressables.InstantiateAsync(_settings.CellPrefabReference, _gridRoot);
                await handle.ToUniTask();

                if (handle.Status != AsyncOperationStatus.Succeeded)
                {
                    Debug.LogError($"[TicTacToeView] Failed to instantiate cell {i}");
                    continue;
                }

                var cell = handle.Result.GetComponent<CellView>();
                int idx  = i;                               // capture for closure
                cell.Initialize(idx, _vm.OnCellPressed);
                _cells.Add(cell);
            }
        }

        // ── ViewModel → View bindings (UniRx) ─────────────────────────────────
        private void Bind()
        {
            // Board changes → refresh every cell
            _vm.BoardState
               .Subscribe(RefreshGrid)
               .AddTo(_disposables);

            // Turn / thinking → status label
            _vm.IsPlayerTurn
               .CombineLatest(_vm.IsAIThinking, _vm.IsGameOver,
                   (player, thinking, over) => (player, thinking, over))
               .Subscribe(t => UpdateStatus(t.player, t.thinking, t.over))
               .AddTo(_disposables);

            // Game over → lock all cells
            _vm.IsGameOver
               .Where(v => v)
               .Subscribe(_ => LockAllCells())
               .AddTo(_disposables);
        }

        // ── Helpers ────────────────────────────────────────────────────────────
        private void RefreshGrid(CellState[] board)
        {
            bool playerCanAct = _vm.IsPlayerTurn.Value && !_vm.IsGameOver.Value;

            for (int i = 0; i < _cells.Count; i++)
                _cells[i].Refresh(board[i], interactable: playerCanAct);
        }

        private void LockAllCells()
        {
            foreach (var cell in _cells)
                cell.Refresh(_vm.BoardState.Value[_cells.IndexOf(cell)], interactable: false);
        }

        private void UpdateStatus(bool isPlayerTurn, bool aiThinking, bool gameOver)
        {
            if (gameOver)
            {
                _statusLabel.text = _vm.Result.Value switch
                {
                    GameResult.Win  => "You Win! 🎉",
                    GameResult.Lose => "AI Wins! 🤖",
                    GameResult.Draw => "It's a Draw! 🤝",
                    _               => string.Empty
                };
                return;
            }

            _statusLabel.text = aiThinking
                ? "AI is thinking…"
                : isPlayerTurn ? "Your turn  (X)" : "AI's turn  (O)";
        }

        private void OnDestroy() => _disposables.Dispose();
    }
}