# Tic-tac-toe

## 🏗️ Architecture Map

ITicTacToeModule          ← contract consumed by the rest of the game
       │
TicTacToeModule           ← orchestrator, StartModule() returns UniTask<GameResult>
  ├── TicTacToeViewModel  ← all reactive game logic (UniRx)
  │     ├── IGameBoard    ← board state (ReactiveProperty<CellState[]>)
  │     ├── IAIPlayer     ← minimax, injected
  │     └── IGameRules    ← win/draw detection, injected
  └── TicTacToeView       ← MonoBehaviour, binds to ViewModel via Subscribe()
        └── CellView[]    ← 9 cells, spawned from Addressables at runtime

## Промпт на код Claude Sonnet 4.6

Using C#, Unity 6000.3 LTS. cross-platform minigame tic-tac-toe
Use zenject, unirx, unitask, addressable
Use SOLID, MVVM
Write minigame as module, without standart unity methods, like Start(), Update().
This module must launch by untask method StartModule and this method must return result when minigame finished with status finished game (win,draw,lose)
UI must contain 3X3 buttons with TMP_Text with setted value X, O, blank - when empty
First turn is player turn.
Player set X
When Player set X AI picks the move with the best posible combination and set O to Empty cell in grid

Правка была одна - в классе TicTacToeViewModel в методе RunAITurnAsync переместил _state.IsAIThinking.Value = true до задержки

## Промпт на батник по созданию файлов ChatGPT

bat file to create .cs files and folders by this struct Assets/TicTacToe/ Scripts/ Core/ Enums/ → CellState, GameResult Interfaces/ → IGameBoard, IAIPlayer, IGameRules, ITicTacToeModule Models/ → GameBoardModel, GameStateModel Services/ → GameRulesService, AIPlayerService (Minimax) MVVM/ ViewModels/ → TicTacToeViewModel Views/ → TicTacToeView, CellView Module/ → TicTacToeModule (StartModule entry point) Settings/ → TicTacToeSettings Installers/ → TicTacToeInstaller Example/ → GameLauncher

Правка была одна - поправил BASE path на свой

## Ссылка на видео

[Видео](https://drive.google.com/file/d/19NlvCzPQYpdo0DX0mxYsfglSdGBfoBFk/view?usp=sharing)
