# Player (Meta)

## TL;DR

- Purpose: Player module contracts/data, prefab-level player behaviors, and shared wiring types (`Player`, `PlayerAttribute`, `PlayerInputContext`, `IPlayerBehavior`, `PlayerBehaviorRunner`, `PlayerMovementViewBehavior`, `PlayerAttackViewBehavior`, `WeaponVisualController`, `PlayerWeaponController`) used by bootstrap spawn and hero prefabs.
- Location: `Assets/Scripts/Meta/Player/Runtime/` (`Madbox.Player` assembly), tests in `Assets/Scripts/Meta/Player/Tests/` (`Madbox.Player.Tests`).
- Depends on: `Madbox.Entities`.
- Used by: `Madbox.Bootstrap.Runtime` (`PlayerFactory`) and hero prefabs.

## Responsibilities

- Owns `Player` (`Entity` subclass with `IsAlive` / `CanMove` when attributes are assigned).
- Owns `PlayerAttribute` assets for player stat ids.
- Owns shared player runtime contracts used by view logic (`PlayerInputContext`, `IPlayerBehavior`) and the shared runner (`PlayerBehaviorRunner`).
- Owns prefab-level player behavior components (`PlayerMovementViewBehavior`, `PlayerAttackViewBehavior`) that run through `PlayerBehaviorRunner`. Knockback on hit uses `DamageKnockbackReceiver` from `Madbox.Entities` on the hero root. Combat presentation: `DamageReactor` (`Madbox.Animation`) on hurt/death clips.
- Owns player weapon visual synchronization helpers (`WeaponVisualController`, `PlayerWeaponController`) used by bootstrap loadout spawn flow.
- Owns lightweight animation-facing hookups inside player behaviors (for example animation parameters and animation-hit event routing) while keeping shared entity/domain primitives in `Madbox.Entities`.

## Public API

| Symbol | Role |
|--------|------|
| `Player` | Serialized attribute entries; `IsAlive` / `CanMove` via assigned `PlayerAttribute` references. Implements `IPlayerData` (`Transform`) for enemy targeting / `EnemyInputContext`. |
| `PlayerAttribute` | `EntityAttribute` subclass; create via **Create > Madbox > Player > Player Attribute**. |
| `PlayerInputContext` | Immutable per-frame player input snapshot (`MoveDirection`). |
| `IPlayerBehavior` | Player behavior contract (`IEntityBehavior<Player, PlayerInputContext>`). |
| `PlayerBehaviorRunner` | Ordered behavior runner for `IPlayerBehavior` components. |
| `PlayerMovementViewBehavior` | Movement capability: accepts move input, updates transform movement/rotation, and drives locomotion animation bool. |
| `PlayerAttackViewBehavior` | Attack capability: acquires enemy targets, keeps facing, reacts to animation-hit event, and applies damage through `Damageable`. |
| `WeaponVisualController` | Maintains weapon sockets, active slot, and selection change event. |
| `PlayerWeaponController` | Subscribes to `Player.EquippedWeaponChanged` and updates `WeaponVisualController`. |
| `DamageInvulnerabilityFrames` | Listens to `Damageable.BeforeDamageApplied` and blocks extra hits for `invulnerabilityFramesAfterHit` Unity frames after each successful damage (mitigates `OnTriggerStay` multi-hit). |
| `DamageKnockbackReceiver` | Lives in `Madbox.Entities`; add on the hero root (references child `Damageable`). Short knockback when `TryApplyDamage` includes attacker position (e.g. enemy contact). |
| `PlayerWorldHealthHudBinder` | World-space TMP label showing current/max HP from `Damageable`; creates a small canvas child at runtime if unassigned. |

## Related

- `Docs/Core/Entities.md`
