using TicTacToe.Core.Enums;
using TicTacToe.Core.Interfaces;
using UniRx;

namespace TicTacToe.Core.Models
{
    public class GameBoardModel : IGameBoard
    {
        private const int BoardSize = 9;

        private readonly ReactiveProperty<CellState[]> _boardState =
            new ReactiveProperty<CellState[]>(new CellState[BoardSize]);

        public IReadOnlyReactiveProperty<CellState[]> BoardState => _boardState;

        public bool TrySetCell(int index, CellState state)
        {
            if (index < 0 || index >= BoardSize) return false;
            if (_boardState.Value[index] != CellState.Empty) return false;

            var snapshot = (CellState[])_boardState.Value.Clone();
            snapshot[index] = state;
            _boardState.Value = snapshot;
            return true;
        }

        public CellState GetCell(int index) => _boardState.Value[index];

        public void Reset() => _boardState.Value = new CellState[BoardSize];
    }
}