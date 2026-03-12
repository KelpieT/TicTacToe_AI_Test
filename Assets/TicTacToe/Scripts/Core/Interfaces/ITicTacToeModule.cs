using Cysharp.Threading.Tasks;
using TicTacToe.Core.Enums;

namespace TicTacToe.Core.Interfaces
{
    public interface ITicTacToeModule
    {
        UniTask<GameResult> StartModule();
    }
}