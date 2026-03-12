using TicTacToe.Core.Interfaces;
using TicTacToe.Core.Models;
using TicTacToe.Module;
using TicTacToe.Services;
using TicTacToe.Settings;
using UnityEngine;
using Zenject;

namespace TicTacToe.Installers
{
    /// <summary>
    /// ScriptableObject installer — drag onto a Context in the scene.
    /// Assign TicTacToeSettings in the inspector.
    /// </summary>
    [CreateAssetMenu(
        fileName = "TicTacToeInstaller",
        menuName  = "TicTacToe/Installer")]
    public class TicTacToeInstaller : ScriptableObjectInstaller<TicTacToeInstaller>
    {
        [SerializeField] private TicTacToeSettings _settings;

        public override void InstallBindings()
        {
            // ── Settings ───────────────────────────────────────────────────────
            Container.BindInstance(_settings).AsSingle();

            // ── Domain Models (stateful, single instance per context) ──────────
            Container.Bind<IGameBoard>()
                     .To<GameBoardModel>()
                     .AsSingle();

            Container.Bind<GameStateModel>()
                     .AsSingle();

            // ── Services (stateless) ───────────────────────────────────────────
            Container.Bind<IGameRules>()
                     .To<GameRulesService>()
                     .AsSingle();

            Container.Bind<IAIPlayer>()
                     .To<AIPlayerService>()
                     .AsSingle();

            // ── Module ─────────────────────────────────────────────────────────
            Container.Bind<ITicTacToeModule>()
                     .To<TicTacToeModule>()
                     .AsSingle();
        }
    }
}