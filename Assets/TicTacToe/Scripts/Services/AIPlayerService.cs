using TicTacToe.Core.Enums;
using TicTacToe.Core.Interfaces;

namespace TicTacToe.Services
{
    /// <summary>
    /// Unbeatable AI via Minimax — always picks the optimal move for O.
    /// </summary>
    public class AIPlayerService : IAIPlayer
    {
        private const CellState AI     = CellState.O;
        private const CellState Player = CellState.X;

        private readonly IGameRules _rules;

        public AIPlayerService(IGameRules rules) => _rules = rules;

        public int GetBestMove(CellState[] board)
        {
            int bestScore = int.MinValue;
            int bestCell  = -1;

            for (int i = 0; i < board.Length; i++)
            {
                if (board[i] != CellState.Empty) continue;

                var next = Clone(board);
                next[i]  = AI;

                int score = Minimax(next, depth: 0, isMaximising: false);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestCell  = i;
                }
            }
            return bestCell;
        }

        // ── Minimax ────────────────────────────────────────────────────────────
        private int Minimax(CellState[] board, int depth, bool isMaximising)
        {
            if (_rules.CheckWin(board, AI))     return  10 - depth;
            if (_rules.CheckWin(board, Player)) return depth - 10;
            if (_rules.CheckDraw(board))        return 0;

            if (isMaximising)
            {
                int best = int.MinValue;
                for (int i = 0; i < board.Length; i++)
                {
                    if (board[i] != CellState.Empty) continue;
                    var next = Clone(board);
                    next[i]  = AI;
                    best = System.Math.Max(best, Minimax(next, depth + 1, false));
                }
                return best;
            }
            else
            {
                int best = int.MaxValue;
                for (int i = 0; i < board.Length; i++)
                {
                    if (board[i] != CellState.Empty) continue;
                    var next = Clone(board);
                    next[i]  = Player;
                    best = System.Math.Min(best, Minimax(next, depth + 1, true));
                }
                return best;
            }
        }

        private static CellState[] Clone(CellState[] src) => (CellState[])src.Clone();
    }
}