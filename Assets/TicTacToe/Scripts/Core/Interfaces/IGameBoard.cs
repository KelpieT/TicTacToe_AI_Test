using TicTacToe.Core.Enums;
using UniRx;

namespace TicTacToe.Core.Interfaces
{
    public interface IGameBoard
    {
        IReadOnlyReactiveProperty<CellState[]> BoardState { get; }
        bool TrySetCell(int index, CellState state);
        CellState GetCell(int index);
        void Reset();
    }
}