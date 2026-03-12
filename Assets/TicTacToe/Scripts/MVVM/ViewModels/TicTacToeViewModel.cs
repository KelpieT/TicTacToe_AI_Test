using System;
using Cysharp.Threading.Tasks;
using TicTacToe.Core.Enums;
using TicTacToe.Core.Interfaces;
using TicTacToe.Core.Models;
using UniRx;

namespace TicTacToe.MVVM.ViewModels
{
    public class TicTacToeViewModel : IDisposable
    {
        // ── Exposed reactive state ─────────────────────────────────────────────
        public IReadOnlyReactiveProperty<CellState[]> BoardState   => _board.BoardState;
        public IReadOnlyReactiveProperty<bool>        IsPlayerTurn => _state.IsPlayerTurn;
        public IReadOnlyReactiveProperty<bool>        IsGameOver   => _state.IsGameOver;
        public IReadOnlyReactiveProperty<bool>        IsAIThinking => _state.IsAIThinking;
        public IReadOnlyReactiveProperty<GameResult>  Result       => _state.Result;

        // Emits once when the game is finished, then completes
        public IObservable<GameResult> OnGameFinished => _finishedSubject;

        // ── Private ────────────────────────────────────────────────────────────
        private readonly IGameBoard      _board;
        private readonly GameStateModel  _state;
        private readonly IAIPlayer       _ai;
        private readonly IGameRules      _rules;

        private readonly Subject<GameResult>  _finishedSubject = new();
        private readonly CompositeDisposable  _disposables     = new();

        // ── Constructor ────────────────────────────────────────────────────────
        public TicTacToeViewModel(
            IGameBoard     board,
            GameStateModel state,
            IAIPlayer      ai,
            IGameRules     rules)
        {
            _board = board;
            _state = state;
            _ai    = ai;
            _rules = rules;
        }

        // ── Player input ───────────────────────────────────────────────────────
        public void OnCellPressed(int index)
        {
            if (_state.IsGameOver.Value)   return;
            if (!_state.IsPlayerTurn.Value) return;
            if (_board.GetCell(index) != CellState.Empty) return;

            _board.TrySetCell(index, CellState.X);

            if (TryResolve(CellState.X, GameResult.Win))  return;
            if (TryResolveDrawAfter())                     return;

            _state.IsPlayerTurn.Value = false;
            RunAITurnAsync().Forget();
        }

        // ── AI turn (async, no Unity Update loop) ──────────────────────────────
        private async UniTaskVoid RunAITurnAsync()
        {
            _state.IsAIThinking.Value = true;
            
            // Brief pause so the player can see their move before AI responds
            await UniTask.Delay(TimeSpan.FromSeconds(0.6f));

            _state.IsPlayerTurn.Value = true;
            int move = _ai.GetBestMove(_board.BoardState.Value);
            if (move >= 0) _board.TrySetCell(move, CellState.O);

            _state.IsAIThinking.Value = false;

            if (TryResolve(CellState.O, GameResult.Lose)) return;
            if (TryResolveDrawAfter())                    return;

        }

        // ── Helpers ────────────────────────────────────────────────────────────
        private bool TryResolve(CellState marker, GameResult result)
        {
            if (!_rules.CheckWin(_board.BoardState.Value, marker)) return false;
            Finish(result);
            return true;
        }

        private bool TryResolveDrawAfter()
        {
            if (!_rules.CheckDraw(_board.BoardState.Value)) return false;
            Finish(GameResult.Draw);
            return true;
        }

        private void Finish(GameResult result)
        {
            _state.Result.Value    = result;
            _state.IsGameOver.Value = true;
            _finishedSubject.OnNext(result);
            _finishedSubject.OnCompleted();
        }

        public void Dispose()
        {
            _disposables.Dispose();
            _finishedSubject.Dispose();
        }
    }
}