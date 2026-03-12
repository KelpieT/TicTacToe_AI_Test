using TicTacToe.Core.Enums;
using UniRx;

namespace TicTacToe.Core.Models
{
    public class GameStateModel
    {
        public ReactiveProperty<bool> IsPlayerTurn  { get; } = new(true);
        public ReactiveProperty<bool> IsGameOver    { get; } = new(false);
        public ReactiveProperty<bool> IsAIThinking  { get; } = new(false);
        public ReactiveProperty<GameResult> Result  { get; } = new(GameResult.Draw);

        public void Reset()
        {
            IsPlayerTurn.Value = true;
            IsGameOver.Value   = false;
            IsAIThinking.Value = false;
        }
    }
}