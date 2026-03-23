# Battle (App)

## Purpose

Provides a Unity-native battle slice that runs from `LevelDefinition`: Addressables scene load, prefab-based enemies via `EnemyService`, and rule evaluation through `RuleHandlerRegistry`.

- Location: `Assets/Scripts/App/Battle/Runtime/` (`Madbox.Battle`), tests in `Assets/Scripts/App/Battle/Tests/`.

## Public API

| Type | Role |
|------|------|
| `BattleGame` | Mutable battle session: spawn enemies, tick time, evaluate rules, raise `OnCompleted`. |
| `BattleGameFactory` | Constructs `BattleGame`, loads/spawns enemies from level entries, and (for gameplay sessions) creates session world root in the loaded scene, resolves `Arena` spawn data, spawns the player, and assigns arena `CinemachineVirtualCamera.Follow` and `CinemachineVirtualCamera.LookAt` when configured. |
| `RuleHandlerRegistry` | Maps `LevelRuleDefinition` asset types to `RuleHandler<TRule>` implementations. |

## Usage

1. Register rule handlers on a `RuleHandlerRegistry` (for example `TimeElapsedCompleteRule` → `TimeElapsedCompleteRuleHandler`).
2. Register `EnemyService` (transient) and inject `Func<EnemyService>` plus `RuleHandlerRegistry` into `BattleGameFactory` when using `CreatePrepareStartAfterAdditiveSceneLoadAsync` (see `BattleGameplayInstaller`).
3. After an additive level load via `ISceneFlowService`, call `BattleGameFactory.CreatePrepareStartAfterAdditiveSceneLoadAsync` with the `SceneFlowLoadResult` and `LevelDefinition`.
4. Tick `BattleGame` each frame while running.

## Design notes

- Level assets remain data-only; rule logic lives in handlers, not on ScriptableObjects.
- Enemy loads use `Addressables` directly on serialized references; there is no separate resolver type in this assembly.
- `GameSessionCoordinator` only loads/unloads the level scene; `BattleGameFactory` owns battle and session world setup.
- Enemy spawn positions: when the level `Arena` exposes play-area bounds (`BoxCollider` via `Arena.TryGetWorldBounds`), enemies are placed at random XZ inside those bounds with **Y fixed** to the arena enemy spawn origin. Otherwise spawns use randomized offsets around that origin on XZ only. `EnemyFactory` forces world `SetPositionAndRotation` after instantiate so prefab default local positions cannot override spawn.
