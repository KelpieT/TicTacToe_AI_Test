using TicTacToe.Core.Enums;
using TicTacToe.Core.Interfaces;

namespace TicTacToe.Services
{
    public class GameRulesService : IGameRules
    {
        private static readonly int[][] WinLines =
        {
            new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 }, // rows
            new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 }, // cols
            new[] { 0, 4, 8 }, new[] { 2, 4, 6 }                      // diagonals
        };

        public bool CheckWin(CellState[] board, CellState player)
        {
            foreach (var line in WinLines)
            {
                if (board[line[0]] == player &&
                    board[line[1]] == player &&
                    board[line[2]] == player)
                    return true;
            }
            return false;
        }

        public bool CheckDraw(CellState[] board)
        {
            foreach (var cell in board)
                if (cell == CellState.Empty) return false;
            return true;
        }
    }
}