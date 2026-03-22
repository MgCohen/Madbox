# App MainMenu

## TL;DR

- Purpose: minimal Main Menu white-box slice to validate bootstrap startup, DI, navigation + addressables view loading, and MVVM bind propagation.
- Location: `Assets/Scripts/App/MainMenu/`.
- Depends on: `Scaffold.MVVM.View`, `Scaffold.MVVM.ViewModel`, `Madbox.Gold`, `Madbox.Levels` (`ILevelService` default level for Start Game), `VContainer`.

## Responsibilities

- Owns menu-local viewmodel/view flow for displaying current gold backed by `GoldWallet`.
- Owns button-to-viewmodel command routing for `+1` gold.
- Owns Start Game command routing to `GameView` using `SelectedLevelId` (initialized from `ILevelService.DefaultLevelId` when injected).
- Does not own economy rules beyond invoking `IGoldService`.

## Public API

- `MainMenuViewModel.AddOneGold()`: increments gold through injected `IGoldService`.
- `MainMenuViewModel.StartGame()`: opens `GameViewModel` through `INavigation`.
- `MainMenuView`: binds `viewModel.Gold` to TextMeshPro text and button clicks to `AddOneGold` and `StartGame`.

## Testing

- EditMode test assembly: `Madbox.MainMenu.Tests`.
- Run:

```powershell
& ".\.agents\scripts\run-editmode-tests.ps1" -AssemblyNames "Madbox.MainMenu.Tests"
```

## Notes

- All menu text uses `TextMeshProUGUI`.
- Main menu is opened by `BootstrapScope.OnBootstrapCompleted(...)`.
