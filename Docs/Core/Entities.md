# Entities (Core)

## TL;DR

- Purpose: Reusable entity view data (float attributes with additive modifiers), behavior runner (first-accept-wins stack), and contracts for per-frame input and behaviors.
- Location: `Assets/Scripts/Core/Entity/Runtime/` (`Madbox.Entities` assembly), tests in `Assets/Scripts/Core/Entity/Tests/` (`Madbox.Entities.Tests`). *(Folder name `Entity` may be renamed to `Entities` in the editor; assembly is `Madbox.Entities`.)*
- **Unity coupling:** This assembly lives under `Core/` for shared gameplay reuse but **is not** a pure domain module: it references `UnityEngine` (`ScriptableObject`, `MonoBehaviour`, `UnityEvent`, transforms, physics hooks, etc.). `Madbox.Entities.asmdef` sets `noEngineReferences: false`. See `Architecture.md` — “Core folder” does not mean “no Unity.”
- Depends on: Unity engine only (no App-layer assemblies).
- Used by: `Madbox.Animation` (`EntityAttributeAnimatorDriver` bridges attributes to `AnimationController`), `Madbox.Player` (`Player` / `PlayerAttribute`), `Madbox.Enemies` (`Enemy` / `EnemyAttribute`), `Madbox.GameView` (`ProjectileData` and thin subclasses of generic runners/drivers).

## Public API

| Symbol | Role |
|--------|------|
| `EntityAttribute` | Base ScriptableObject id for a stat/flag (asset name as logical id via `AttributeName`). |
| `EntityAttributeEntry` | Serialized list item: attribute reference, base float, effective = base + modifiers; optional non-serialized `Action<float>` `OnValueChanged` when the effective value changes. |
| `EntityAttributeModifierEntry` | Serializable pair: attribute reference + additive delta. |
| `Entity` | `attributeEntries`, `attributeModifiers`, `Add/Remove/ClearAttributeModifier`, `Get/SetFloat/BoolAttribute` (set updates base), `AttributeValueChanged` (effective value). Recomputes on modifier changes, base changes, and after deserialize. Subclass for typed accessors. |
| `Damageable` | MonoBehaviour: references an `Entity` and an `EntityAttribute` for max HP; stores `currentHp` locally. `ResetToFullHealth`, `DoDamage` (delegates to `TryApplyDamage`), `TryApplyDamage(amount, attackerWorldPosition)` raises `BeforeDamageApplied` / `Damaged` / `Died` for presentation and invulnerability hooks. Optional `damageDelaySeconds` enforces a minimum time between successful hits (e.g. player post-hit i-frames; mitigates trigger spam). Optional `destroyDelayAfterDeathSeconds` is read by orchestration (e.g. `EnemyService`) to delay destroying the enemy root after death. Pair with a max-HP entry on the same `Entity` (e.g. `EnemyAttribute` / `PlayerAttribute` asset). |
| `DamageKnockbackReceiver` | Optional MonoBehaviour: subscribes to `Damageable.Damaged` and applies a short planar push away from `attackerWorldPosition` in `LateUpdate` (after scripted movement). Uses horizontal velocity on non-kinematic `Rigidbody`s, or a one-step transform offset when kinematic or no body. |
| `IPlayerData` | Scene player contract for enemy AI: `Transform` (implemented by `Madbox.Players.Player`; not LiveOps persistence). |
| `IEntityBehavior<TData,TInput>` | `TryAcceptControl`, `Execute`, `OnQuit` for ordered behaviors. |
| `IEntityFrameInputProvider<TInput>` | `GetFrameInput()` for runners that need per-frame context. |
| `EntityBehaviorRunner<TData,TInput>` | Runs behaviors in order; tracks active flow and `OnQuit` on switch. Override `ShouldRunTick()` to gate the frame (e.g. enemy not initialized). |

## Integration

- `EntityAttributeAnimatorDriver` lives in `Madbox.Animation` (`Assets/Scripts/App/Animation/Runtime/`): maps `EntityAttribute` → `AnimationAttribute` on `AnimationController`, and depends on `Madbox.Entities`.

## Testing

- Assembly: `Madbox.Entities.Tests` (EditMode) for base `Entity` attribute behavior and `EntityBehaviorRunner` priority selection.

## Related

- `Docs/App/Animation.md`
- `Docs/App/GameView.md`
- `Docs/Meta/Player.md`
- `Docs/Meta/Enemies.md`
- `Docs/App/PlayerAttributes.md`
