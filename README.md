# Madbox - Technical Test Notes

This README captures the execution notes for the game test.

## 1) Approach to the test (game-making phases)

Work followed the repo’s layered bootstrap and module boundaries (see `Architecture.md` and `AGENTS.md`):

1. **Foundation / plumbing** — Infra (VContainer scopes, UGS, Cloud Code), then Core services such as **LiveOps** (`ILiveOpsService` / `LiveOpsService`) so remote game data is available before feature modules that depend on it.
2. **Gameplay building blocks** — Core entities and Meta modules (e.g. enemies, player behaviors) with explicit `.asmdef` dependencies and EditMode tests where practical.
3. **App / presentation** — Bootstrap, main menu, battle/game views, MVVM-style views and view models wired through the container.
4. **Quality loop** — Roslyn analyzers, regression tests for fixes, and validation scripts under `.agents/scripts/` (e.g. `validate-changes.cmd`) as the milestone gate.

## 2) Time spent per phase

*(Replace the placeholders below with your own numbers; the repository does not record time automatically.)*


| Phase                                        | Approx. time |
| -------------------------------------------- | ------------ |
| Setup, architecture alignment, tooling       | _h           |
| LiveOps / Cloud Code / UGS integration       | _h           |
| Core + Meta gameplay (enemies, player, etc.) | _h           |
| UI, scenes, prefabs, polish                  | _h           |
| Tests, analyzers, fixes                      | _h           |
| **Total**                                    | _h           |


## 3) Features that were difficult and why

- **Cross-layer ordering** — Services such as LiveOps must run after UGS/Cloud Code and before modules that read `GetModuleData<T>()`; mis-ordering breaks bootstrap. The project documents this in `Docs/Core/LiveOps.md` and related plans.
- **Assembly boundaries** — Custom analyzers and `.asmdef` rules catch accidental references; satisfying them while wiring DI and tests adds iteration time.
- **Unity + testability** — Separating engine-facing code from pure logic and writing EditMode tests without full scenes requires discipline consistent with `Docs/AutomatedTesting.md`.

## 4) Features that could be improved and how

- **Content pipeline** — Further standardize Addressables labels and catalog usage (`Docs/Infra/Addressables.md`) so level and asset loads stay predictable at scale.
- **Remote failure UX** — Clear offline/degraded modes when `GameDataRequest` or follow-up `CallAsync` calls fail (retry, cache policy, user messaging).
- **Observability** — Structured logging or telemetry around LiveOps calls and bootstrap phases to speed up diagnosis in production-like builds.

## 5) If I could go one step further

- Deeper **Live Ops** feature modules (progression, events, A/B configs) using the existing `IGameClientModule` / `GameClientModuleBase<T>` pattern and shared DTOs in `Madbox.LiveOps.DTO`.
- **PlayMode** coverage for critical flows that are hard to simulate in EditMode, alongside the existing EditMode suite.
- **Performance profiling** pass on battle scenes and enemy spawning once content grows.

## 6) Live Ops system explanation

**Live Ops** in this project is the **typed Unity client** for the **Unity Cloud Code** module named LiveOps, using shared **DTO** assemblies (`Madbox.LiveOps.DTO.dll`).

- `**ILiveOpsService` / `LiveOpsService`** (`Assets/Scripts/Core/LiveOps/Runtime/`) sends module requests via `**ICloudCodeModuleService**` using the payload shape `{ "request": <serialized ModuleRequest> }`.
- On bootstrap, `**LiveOpsService**` implements `**IAsyncLayerInitializable**`: it runs an initial `**GameDataRequest**`, receives aggregated `**GameData**`, and stores it so callers can use `**GetModuleData<T>()**` for typed slices (levels, ads, etc.).
- `**CallAsync**` can invoke other module endpoints; `**ModuleResponseDispatchService**` dispatches nested `**ModuleResponse**` entries to registered `**IResponseHandler**` implementations by matching response types.
- Feature code can derive from `**GameClientModuleBase<T>**` so `**InitializeAsync**` pulls `**T**` from `**ILiveOpsService**` after the initial fetch (ordering is handled by layer registration—see `LiveOpsInstaller` / `BootstrapCoreInstaller`).
- Backend contracts and build layout are described in `Docs/LiveOps.md` (repo root backend under `LiveOps/`) and the client API in `Docs/Core/LiveOps.md`.

## 7) Additional comments

- Single sources of truth: `**Architecture.md**` for module map, `**AGENTS.md**` for agent/build/test expectations, `**Docs/**` for per-module behavior.
- The stack is Unity **2022.3 LTS**, **URP**, **VContainer**, **MVVM**, **Addressables**, and **custom Roslyn analyzers** under `Analyzers/Scaffold/`.

