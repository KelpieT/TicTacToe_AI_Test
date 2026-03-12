using TicTacToe.Core.Enums;

namespace TicTacToe.Core.Interfaces
{
    public interface IGameRules
    {
        bool CheckWin(CellState[] board, CellState player);
        bool CheckDraw(CellState[] board);
    }
}