# Player attributes

## Purpose

Types **`Player`** and **`PlayerAttribute`** live in **`Madbox.Player`** (see **`Docs/Meta/Player.md`**). Named numeric stats use `PlayerAttribute` ScriptableObject assets (subclass of **`EntityAttribute`**, asset name as id) plus float storage on `Player` (subclass of **`Entity`**). `IsAlive` and `CanMove` are the same pattern: dedicated `PlayerAttribute` assets plus entries in the inherited **`attributeEntries`**. Game View behaviors reference the same assets as the data entries so values stay aligned without duplicated string identifiers.

## Types

| Type | Role |
|------|------|
| `PlayerAttribute` | **`EntityAttribute`** subclass; `AttributeName` is the human-readable id. |
| `AnimationAttribute` | In **`Madbox.Animation`**: `ParameterName` matches the asset name (used by `AnimationController` and `EntityAttributeAnimatorDriver`). |
| `EntityAttributeEntry` | Base serialized list item on **`Entity`**: attribute reference, float value; optional non-serialized `Action<float>` when the effective value changes. |
| `Player` | Extends **`Entity`**: references `isAliveAttribute` and `canMoveAttribute`, inherits `attributeEntries`, exposes `IsAlive` / `CanMove` (via attributes) plus inherited attribute getters/setters and `AttributeValueChanged`. |
| `EntityAttributeAnimatorDriver` | In **`Madbox.Animation`**: maps each `EntityAttribute` (including `PlayerAttribute`) to an `AnimationAttribute` on `AnimationController`; assign `Player` as the entity reference. |

## Bool convention

Booleans are stored as float: `> 0` is true, `0` is false. `SetBoolAttribute` writes `1` or `0`.

## Authoring

1. Create gameplay `EntityAttribute` assets under the shared folder `Assets/Data/Attributes/` (avoid per-unit naming such as `BeeXxx`).
2. Assign `IsAlive` and `CanMove` attribute assets on `Player`, and add one list entry per attribute (including those two) with the default float (`1` for bool true).
3. On each behavior, assign the same `PlayerAttribute` reference used in that list.
4. Optional: add `EntityAttributeAnimatorDriver` bindings (attribute → `AnimationAttribute` asset, float or bool mode). Create `AnimationAttribute` assets under `Assets/Data/AnimationAttributes/` for each animator parameter you reference.
