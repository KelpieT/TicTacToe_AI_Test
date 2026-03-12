using Cysharp.Threading.Tasks;
using TicTacToe.Core.Enums;
using TicTacToe.Core.Interfaces;
using UnityEngine;
using Zenject;

namespace TicTacToe.Example
{
    /// <summary>
    /// Example MonoBehaviour showing how to launch the module from a
    /// scene context. Uses UniTask — no coroutines or Update loop needed.
    /// </summary>
    public class GameLauncher : MonoBehaviour
    {
        [Inject] private ITicTacToeModule _module;

        // Called externally (e.g. from a "Play" button onClick) —
        // not a Unity lifecycle method, but a public method invoked on demand.
        private void Start()
        {
            RunGameAsync().Forget();
        }

        private async UniTaskVoid RunGameAsync()
        {
            Debug.Log("[GameLauncher] Starting TicTacToe…");

            GameResult result = await _module.StartModule();

            Debug.Log($"[GameLauncher] Game finished → {result}");

            // Continue flow: load next scene, show meta-UI, award coins, etc.
            HandleResult(result);
        }

        private static void HandleResult(GameResult result)
        {
            switch (result)
            {
                case GameResult.Win:
                    Debug.Log("Player won — award stars!");
                    break;
                case GameResult.Lose:
                    Debug.Log("AI won — show retry screen.");
                    break;
                case GameResult.Draw:
                    Debug.Log("Draw — no rewards.");
                    break;
            }
        }
    }
}