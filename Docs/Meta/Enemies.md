# Enemies (Meta)

## Purpose

Unity-side enemy actors for the battle slice (`Enemy`, `EnemyService`, AI behaviors). Behaviors are evaluated each frame through a small priority runner so higher-priority actions win for that frame, matching the player-side “first winning behavior” pattern.

## Public API

| Type | Role |
|------|------|
| `Enemy` | `Entity` on the enemy root: hit detection, stats, and `Initialize()` after spawn/pool get; used by `EnemyService` / `EnemyFactory`. See **`Docs/Core/Entities.md`**. |
| `EnemyService` / `EnemyFactory` | Spawn and track alive `Enemy` instances. |
| `PrefabPool<T>` | Lightweight per-prefab pool with `WarmUp`, `Get`, `Release`, and `Unload`. |
| `EnemyInputContext` | Carries `PlayerData` (`IPlayerData` from **`Docs/Core/Entities.md`**): fixed reference; no per-frame resolution. |
| `EnemyFrameContextProvider` | `IEntityFrameInputProvider<EnemyInputContext>`: assign `playerRoot` once (hero `GameObject` with `Player`). Optional `SetPlayerRoot` after spawn. `GetFrameInput()` returns the same context. |
| `IEnemyBehavior` | `IEntityBehavior<Enemy, EnemyInputContext>`: priority stack like `IPlayerBehavior`. |
| `EnemyBehaviorRunner` | `EntityBehaviorRunner<Enemy, EnemyInputContext>`; skips ticks until `Enemy.Initialize()`. |
| `EntityAttributeAnimatorDriver` | In **`Madbox.Animation`**: maps `EntityAttribute` → `AnimationAttribute` on `AnimationController`; assign `Enemy` as the entity reference (same component as on the hero). |
| `BeeDashAttackEnemyBehavior` / `BeeChaseEnemyBehavior` | Bee preset behaviors: dash when in range (then cooldown), else chase on XZ. Located under `Assets/Scripts/Meta/Enemies/Runtime/Units/Bee/` to keep unit-specific logic grouped. |
| `EnemyCombatFeedback` | Subscribes to `Damageable` hit/death: horizontal knockback away from attacker, plays animator states (default `Damage` / `Die` via `AnimationController`), invokes `EnemyDeathLifecycle` on death. |
| `EnemyDeathLifecycle` | After death: disables colliders and enemy AI behaviours; `EnemyService` delays `Destroy` by `destroyDelaySeconds` so the death clip can finish. |
| `EnemyWorldHealthBarView` | Optional world-space UI bar bound to `Damageable`; builds a minimal bar at runtime if unassigned. |
| `EnemyPlayerContactDamage` | Trigger contact damage to the player; passes attacker position into `TryApplyDamage` for knockback on the player side if used. |

`EnemyService.Tick(deltaTime)` must run each frame while a battle is active so delayed enemy destroys complete after the death presentation.

## Usage

1. On an enemy root: `Enemy`, optional `Damageable` (see **`Docs/Core/Entities.md`**: max-HP `EntityAttribute` on `Enemy`, e.g. `Assets/Data/Attributes/MaxHp.asset`), `AnimationController`, `EntityAttributeAnimatorDriver` (link `Enemy` + controller; add attribute bindings as needed), `EnemyFrameContextProvider` (`playerRoot` = hero), ordered `IEnemyBehavior` components, and `EnemyBehaviorRunner`. See `Assets/Prefabs/Enemies/BeeEnemy.prefab`.
2. Assign `playerRoot` on `EnemyFrameContextProvider` to the hero instance (or call `SetPlayerRoot` after spawn).
3. Tune dash/chase on the bee behavior components. Optional `Rigidbody` on the same object enables impulse dash or velocity chase.

Object pool example:

```csharp
var pool = new PrefabPool<Enemy>(
    enemyPrefab,
    onGet: enemy => enemy.Initialize());

pool.WarmUp(8);
Enemy enemy = pool.Get();
// ... gameplay usage ...
pool.Release(enemy);
pool.Unload();
```

## Design notes

- Movement defaults to transform deltas on the XZ plane; physics paths are opt-in when a non-kinematic `Rigidbody` is present and the corresponding toggles are enabled.
- Attack cooldown starts when the dash segment finishes, not when it begins.
- `PrefabPool<T>` is intentionally local/simple: no global pooling service and no Addressables coupling. Callers own prefab/handle serialization and choose if pools are shared or private.
