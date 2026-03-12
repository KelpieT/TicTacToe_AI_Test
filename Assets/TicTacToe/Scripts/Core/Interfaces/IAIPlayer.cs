using TicTacToe.Core.Enums;

namespace TicTacToe.Core.Interfaces
{
    public interface IAIPlayer
    {
        int GetBestMove(CellState[] board);
    }
}