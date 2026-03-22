# Main Menu Levels Integration

This ExecPlan is a living document. The sections `Progress`, `Surprises & Discoveries`, `Decision Log`, and `Outcomes & Retrospective` must be kept up to date as work proceeds.

This document must be maintained in accordance with `PLANS.md` at the repository root.

## Purpose / Big Picture

After this change, the Main Menu no longer hardcodes the playable level id string. The same `ILevelService` instance registered with the bootstrap container (via `GameViewInstaller`) supplies `DefaultLevelId`, so when the player starts a run from the menu, `GameViewModel` receives the level id that matches the core `LevelService` catalog (including its fallback list when no custom levels are injected).

A contributor can verify the outcome by running `Madbox.MainMenu.Tests` and the full repository validation gate.

## Progress

- [x] (2026-03-22) Authored ExecPlan (file was missing from tree; created at `Plans/MainMenuLevelsIntegration/MainMenuLevelsIntegration-ExecPlan.md`).
- [x] (2026-03-22) Wired `MainMenuViewModel` to inject `ILevelService` and initialize `SelectedLevelId` from `DefaultLevelId` (with null-service fallback for tests).
- [x] (2026-03-22) Updated Main Menu EditMode tests and documentation; ran validation gate.

## Surprises & Discoveries

- Observation: The referenced path `Plans/MainMenuLevelsIntegration/MainMenuLevelsIntegration-ExecPlan.md` was not present in the worktree at execution time; the plan was authored as part of this execution.

## Decision Log

- Decision: Apply level default in `Construct` after resolving `ILevelService`, not in `Initialize`, so tests can override `SelectedLevelId` after `Construct` and before `Bind` without the bind lifecycle overwriting the value.
  Rationale: `CreateStartGameViewModel` sets `SelectedLevelId` between `Construct` and `Bind`.
  Date/Author: 2026-03-22 / Agent

- Decision: When `ILevelService` is null, fall back to `"whitebox-level-1"` to preserve prior behavior for minimal test doubles.
  Rationale: keeps EditMode tests simple when only `IGoldService` is faked.
  Date/Author: 2026-03-22 / Agent

## Outcomes & Retrospective

Delivered:

1. `MainMenuViewModel` injects `ILevelService` with VContainer and sets `SelectedLevelId` from `DefaultLevelId` (fallback string when the service is absent, for harness-only tests).
2. EditMode regression: `Construct_WhenLevelServiceProvided_SelectedLevelIdMatchesDefault`.
3. `Madbox.MainMenu.Tests`: 5/5 passed (2026-03-22).

Full-repo `validate-changes.cmd` was not clean in this environment for unrelated reasons (pre-existing LiveOps EditMode failures, PlayMode bootstrap/UGS timing, and large analyzer backlog). The Main Menu slice above is validated by targeted EditMode run.

## Context and Orientation

`BootstrapInfraInstaller` installs `GameViewInstaller`, which registers `ILevelService` as `LevelService` in the application container. `MainMenuViewModel` already used `SelectedLevelId` for `StartGame()` but initialized it with a literal matching `LevelService` fallback. Wiring `ILevelService` removes duplication and keeps menu and game session aligned if the default level definition changes.

Relevant files:

- `Assets/Scripts/App/MainMenu/Runtime/MainMenuViewModel.cs`
- `Assets/Scripts/App/GameView/Container/GameViewInstaller.cs`
- `Assets/Scripts/App/Bootstrap/Runtime/BootstrapInfraInstaller.cs`
- `Assets/Scripts/Core/Levels/Runtime/LevelService.cs`

## Plan of Work

Inject `ILevelService` into `MainMenuViewModel` alongside `IGoldService`. In `Construct`, set `SelectedLevelId` from `levelService.DefaultLevelId.Value` when the service is non-null; otherwise use the previous string fallback. Update EditMode tests to pass a `LevelService` instance (or a fake) into `Construct`. Add a regression test that the bound view model exposes the default level id from the service. Update `Docs/App/MainMenu.md` dependency list. Run `Madbox.MainMenu.Tests` and `.agents/scripts/validate-changes.cmd`.

## Validation and Acceptance

1. `MainMenuViewModel.SelectedLevelId` matches `ILevelService.DefaultLevelId` after construction when a service is provided.
2. `StartGame` still opens `GameViewModel` with the selected level id.
3. `Madbox.MainMenu.Tests` passes.
4. `.agents/scripts/validate-changes.cmd` completes clean.

## Interfaces and Dependencies

- `MainMenuViewModel` depends on `Madbox.Levels.Contracts.ILevelService` (via `Madbox.Levels` assembly reference already present).

Non-goals:

- Level selection UI (list, carousel, or multiple buttons).
- Changes to `ILevelService` surface area beyond consumption.

---

Revision Note (2026-03-22): Initial execution integrated Main Menu with injected `ILevelService` default level id.
