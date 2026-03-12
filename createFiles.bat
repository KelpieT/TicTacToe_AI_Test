

REM Base directory
set BASE=D:\MyUnityProjects\TicTacToe_AI_Test\Assets\TicTacToe\Scripts

REM Create folders
mkdir %BASE%\Core\Enums
mkdir %BASE%\Core\Interfaces
mkdir %BASE%\Core\Models
mkdir %BASE%\Services
mkdir %BASE%\MVVM\ViewModels
mkdir %BASE%\MVVM\Views
mkdir %BASE%\Module
mkdir %BASE%\Settings
mkdir %BASE%\Installers
mkdir %BASE%\Example


type nul > %BASE%\Core\Enums\CellState.cs
type nul > %BASE%\Core\Enums\GameResult.cs

REM Interfaces
type nul > %BASE%\Core\Interfaces\IGameBoard.cs
type nul > %BASE%\Core\Interfaces\IAIPlayer.cs
type nul > %BASE%\Core\Interfaces\IGameRules.cs
type nul > %BASE%\Core\Interfaces\ITicTacToeModule.cs

REM Models
type nul > %BASE%\Core\Models\GameBoardModel.cs
type nul > %BASE%\Core\Models\GameStateModel.cs

REM Services
type nul > %BASE%\Services\GameRulesService.cs
type nul > %BASE%\Services\AIPlayerService.cs

REM MVVM ViewModels
type nul > %BASE%\MVVM\ViewModels\TicTacToeViewModel.cs

REM MVVM Views
type nul > %BASE%\MVVM\Views\TicTacToeView.cs
type nul > %BASE%\MVVM\Views\CellView.cs

REM Module
type nul > %BASE%\Module\TicTacToeModule.cs

REM Settings
type nul > %BASE%\Settings\TicTacToeSettings.cs

REM Installers
type nul > %BASE%\Installers\TicTacToeInstaller.cs

REM Example
type nul > %BASE%\Example\GameLauncher.cs

echo Structure created successfully.
pause