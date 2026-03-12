using Cysharp.Threading.Tasks;
using TicTacToe.Core.Enums;
using TicTacToe.Core.Interfaces;
using TicTacToe.Core.Models;
using TicTacToe.MVVM.ViewModels;
using TicTacToe.MVVM.Views;
using TicTacToe.Settings;
using UniRx;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TicTacToe.Module
{
    /// <summary>
    /// Self-contained minigame module.
    ///
    /// Usage:
    ///   var result = await _module.StartModule();
    ///
    /// Returns a GameResult (Win / Draw / Lose) once the game is over.
    /// No Unity lifecycle methods (Start, Update, etc.) are used.
    /// </summary>
    public class TicTacToeModule : ITicTacToeModule
    {
        private readonly IGameBoard        _board;
        private readonly GameStateModel    _state;
        private readonly IAIPlayer         _ai;
        private readonly IGameRules        _rules;
        private readonly TicTacToeSettings _settings;

        private TicTacToeViewModel _vm;
        private GameObject         _viewRoot;

        // ── Zenject constructor injection ──────────────────────────────────────
        public TicTacToeModule(
            IGameBoard        board,
            GameStateModel    state,
            IAIPlayer         ai,
            IGameRules        rules,
            TicTacToeSettings settings)
        {
            _board    = board;
            _state    = state;
            _ai       = ai;
            _rules    = rules;
            _settings = settings;
        }

        // ── Public API ─────────────────────────────────────────────────────────
        public async UniTask<GameResult> StartModule()
        {
            // 1. Reset domain models
            _board.Reset();
            _state.Reset();

            // 2. Build ViewModel
            _vm = new TicTacToeViewModel(_board, _state, _ai, _rules);

            // 3. Load & initialise View via Addressables (no Resources.Load)
            _viewRoot = await LoadViewAsync();
            if (_viewRoot == null)
            {
                Debug.LogError("[TicTacToeModule] View prefab failed to load. Returning Draw.");
                return GameResult.Draw;
            }

            var view = _viewRoot.GetComponent<TicTacToeView>();
            await view.InitializeAsync(_vm, _settings);

            // 4. Await game completion via UniTaskCompletionSource
            var tcs = new UniTaskCompletionSource<GameResult>();

            using var sub = _vm.OnGameFinished
                               .Subscribe(r => tcs.TrySetResult(r));

            var result = await tcs.Task;

            // 5. Show result briefly before cleaning up
            await UniTask.Delay(System.TimeSpan.FromSeconds(2f));

            Cleanup();
            return result;
        }

        // ── Private ────────────────────────────────────────────────────────────
        private async UniTask<GameObject> LoadViewAsync()
        {
            var handle = Addressables.InstantiateAsync(_settings.ViewPrefabReference);
            await handle.ToUniTask();

            return handle.Status == AsyncOperationStatus.Succeeded
                ? handle.Result
                : null;
        }

        private void Cleanup()
        {
            _vm?.Dispose();
            _vm = null;

            if (_viewRoot != null)
            {
                Addressables.ReleaseInstance(_viewRoot);
                _viewRoot = null;
            }
        }
    }
}