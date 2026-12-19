# BLACKOUT — Technical Architecture

> Version 0.1 — living document. Every module gets a section; update status as code lands.

## 1. Technology stack

| Layer | Choice | Why |
|---|---|---|
| Engine | Unity 6 (LTS) | Current LTS, URP + Android-first performance tooling |
| Rendering | URP | Mobile-suitable, shader graph, forward+ |
| Camera | Cinemachine (3.x API — builtin core package, pinned 6.7.0) | Isometric rig + shake/transitions for free |
| Input | Unity Input System | Touch + mouse/keyboard abstraction for future Windows |
| Navigation | AI Navigation (NavMesh) | Survivor & enemy movement |
| UI | Unity UI (uGUI) | Battle-tested on mobile; UIToolkit deferred unless needed |
| 3D assets | Blender → FBX | Standard pipeline |
| Ads | Google AdMob (later) | Rewarded only; wired last; grants server-validated once a backend exists (SECURITY_POLICY §4) |

**Deliberately excluded:** networking/multiplayer, addressables (until content volume demands), DOTS/ECS (no proven need), custom render pipelines.

## 2. Architecture principles

1. **Modules own their domain.** Each module below is one folder under `Assets/_Project/Scripts/`, with a public surface of interfaces + events. Cross-module calls go through interfaces; modules never reference each other's concrete classes where an interface suffices.
2. **Composition over inheritance.** `MonoBehaviour`s are thin adapters; real logic lives in plain C# classes that are unit-testable without Unity.
3. **Data-driven.** All tunables and content definitions are ScriptableObjects under `Assets/_Project/Data/`. Code reads definitions; definitions never reference scene objects.
4. **Events over polling** where ordering doesn't matter (e.g. `OnResourceChanged`); direct service calls where it does (e.g. save/load pipeline).
5. **Single scene philosophy** — one persistent scene with additive scene loading for districts later. Simpler save/state model for mobile.
6. **Android-first budgets:** no allocations in `Update`; object pooling for transient entities; total install < 300 MB target; 60 fps mid-range device target with a 30 fps fallback mode.

## 3. Bootstrap & lifetime model

Three-tier lifetime:

- **Persistent services** (created once at boot, live for the whole app): `GameManager`, `SaveLoadService`, `EventBus`, `AudioService`, later `AdService`.
  Bootstrapped by a single `GameBootstrap` GameObject in the persistent scene. Each service is a plain C# class registered in a tiny `ServiceLocator`-lite container; `MonoBehaviour` wrappers attach where Unity lifetime is needed.
- **Session systems** (reset on new game / load): world state, survivor roster, shelter grid.
- **Transient entities** (pooled): scavenging effects, projectiles, UI popups.

Current scene flow uses Boot → MainMenu → Shelter, with single-scene transitions and one DontDestroyOnLoad GameBootstrap in Blackout.World. The sceneLoaded callback prepares services before client Start methods. GameBootstrap keeps the save provider, bus and state machine across runs. Session owns the clock, pack, stockpile, daily needs, grid, shelter and exploration. Ending a run disposes subscriptions. The menu can start a fresh session or load the current or previous valid record.

The assembly graph is Core ← Inventory ← Data ← Economy, with World composing all four. Assembly references route the UI, SaveLoad, Audio, Missions, Power, SurvivorAI and Shelter directories into World. Lower assemblies do not reference World. Survival is in Core. The IDs of the original five resources remain stable. Water and ammunition extend the enum. Scrap is displayed as metal and components as electronics.

The pack counts slots, compacts same-item stacks, and rejects whole additions that cannot fit. At home the contents move into the resource stockpile up to the room cap. Daily needs settle at midnight, raids at 22:00 and caches refresh at 06:00. The hourly grid takes one fuel for two intervals of three units each, discharges the cell and serves a rotating priority list. Subscription clients select one channel per event.

## 4. Module map

All code lives under `Assets/_Project/Scripts/<Module>/`. Namespace: `Blackout.<Module>`.
Status legend: ○ planned · ◐ partially implemented · ● implemented & tested

| Module | Namespace | Owns | Status |
|---|---|---|---|
| Core | `Blackout.Core` | Bootstrap, service locator, game state machine (Boot/MainMenu/Expedition/Shelter/GameOver), time-of-day clock, event bus | ◐ |
| Player | `Blackout.Player` | Direct player-survivor control for expeditions (move/interact); touch input adapters | ◐ |
| Camera | `Blackout.CameraRig` | Cinemachine isometric rig: pan/zoom/edge-scroll, focus targets, shake | ◐ |
| Inventory | `Blackout.Inventory` | Item definitions (SO), stacks, transfers, capacity, equipped gear | ◐ |
| Resources | `Blackout.Resources` | Stockpile model: fuel, scrap, food, medicine, components; change validation; change events | ● |
| Survival | `Blackout.Survival` | Hunger, warmth, morale, health over time; day-based needs tick | ◐ |
| Shelter | `Blackout.Shelter` | Build/upgrade system: grid/placement, construction timers, room definitions | ◐ |
| Power | `Blackout.Power` | Electricity simulation: generators, storage, distribution graph, load shedding | ◐ |
| SurvivorAI | `Blackout.Survivors` | Survivor agents: needs-driven behaviour tree/FSM, assignments, combat basics | ◐ |
| World | `Blackout.World` | District maps, scavenge nodes, landmarks, ambient props, map streaming | ◐ |
| DayNight | `Blackout.DayNight` | Day/night cycle: sun/moon lighting, skybox, ambience triggers, night danger window | ◐ |
| Missions | `Blackout.Missions` | Objectives, story chapter gating, data-slate collectibles | ◐ |
| Audio | `Blackout.Audio` | Music/ambience states, SFX bank, mixer groups, mobile-friendly voice limits | ◐ |
| UI | `Blackout.UI` | HUD, build menu, inventory screens, power board, toasts; MVP per-screen presenters | ◐ |
| SaveLoad | `Blackout.SaveLoad` | Versioned save files, JSON + checksum, validation pipeline, cloud-later | ◐ |
| Monetisation | `Blackout.Monetisation` | AdMob rewarded-ads adapter (future): request/show, strict client-callback validation now, server-verified grants when a backend exists, reward grant | ○ |

Dependency rule: lower modules (Core, Resources, Inventory) never reference upper modules (UI, Monetisation). UI reads everything; almost nothing reads UI. Power/Shelter/Survival depend on Resources; Missions reads everything, writes through services only.

### Event bus conventions

Strongly-typed struct events (e.g. `ResourceChangedEvent { ResourceId, Old, New }`) dispatched through `IEventBus`; UI and audio subscribe, gameplay publishes. Keep payloads immutable.

### Editor tooling (`Blackout.EditorTools`)

The original SceneBuilder is now guarded against overwriting the authored scenes. Use DistrictBuilder.Install on the foundation for the playable district. See AI_COORDINATION/reports/ASTRA_SCENE_DESIGN.md for the scene and build workflow.

## 5. ScriptableObject data plan

```
Assets/_Project/Data/
  Items/        ItemDefinition (id, name, icon, stack size, category, tags)
  Buildings/    BuildingDefinition (id, prefab ref, cost, power draw, footprint, upgrade chain)
  Survivors/    SurvivorArchetype (traits, needs rates, combat stats)
  Districts/    DistrictDefinition (map ref, node tables, threat tables, unlock conditions)
  Power/        GeneratorDefinition, PowerStorageDefinition
  Progression/  ChapterDefinition, MissionDefinition
  Economy/      LootTable, EconomyTuning (global rates)
  Audio/        AudioBank
```

Rules: SOs are content, not state — runtime state lives in plain C# models held by services. SOs never hold scene references. Editor tooling (custom inspectors) comes after the data shapes stabilise.

## 6. Save/load design (summary)

- Single JSON document, schema-versioned (`"v": 1`), stored under `Application.persistentDataPath`.
- **Validation pipeline on load:** version migration → schema check → range checks (no negative/NaN resources, sane survivor state) → checksum. Corrupt/tampered save → refuse load, offer new game, keep `.bak` copy of previous save.
- See SECURITY_POLICY.md §2 for the policy and THREAT_MODEL.md §3.1 for the threats behind this.

## 7. Testing strategy

- Plain C# logic (inventory, resources, power sim, save validation) gets **Unity Test Framework EditMode tests** — these are the priority because they run fast and cover the rules that matter.
- PlayMode tests for save/load round-trip and one smoke test per new big system.
- Test assemblies under `Assets/_Project/Tests/` (EditMode + PlayMode).
- Rule: security-relevant logic (validation, economy bounds) does not ship without tests.

## 8. Package manifest (installed & pinned — project created 2026-12-14)

Project runs **Unity 6000.7.0f1** (Universal 3D / URP template). Sources and versions below are the
actual resolved state in `BLACKOUT/Packages/manifest.json` + `packages-lock.json` (verified
2026-12-15, including a clean batch-mode re-resolve and compile after the embedded-package
cleanup). Two notes on Unity 6.6+ packaging: **Cinemachine is a core package** — since Unity 6.6
it ships inside the editor (BuiltInPackages) and its version number tracks the editor (6.7.0 in
Unity 6000.7; the code namespace/API is still the Cinemachine 3.x `Unity.Cinemachine` line —
3.1.x was the last registry-distributed line). Even core packages still need a `manifest.json`
entry to resolve — nothing pulls Cinemachine transitively, so `"com.unity.cinemachine": "6.7.0"`
is pinned explicitly and locks as `builtin`. Unity also renumbered some packages when
6.x-line versioning began (Input System, Test Framework).

| Package | Source | Resolved (6000.7) | Reason |
|---|---|---|---|
| com.unity.render-pipelines.universal | registry | 17.7.0 | Rendering |
| com.unity.cinemachine | **builtin** (manifest pin `"6.7.0"`; editor core package) | 6.7.0 (= editor 6000.7; 3.x API) | Camera rig |
| com.unity.splines | registry (transitive dep of Cinemachine, depth 1) | 2.9.2 (Cinemachine declares ≥ 2.8.4) | Pulled in by Cinemachine |
| com.unity.inputsystem | builtin | 6.7.0 (renumbered from the 1.x line) | Touch + KB/M |
| com.unity.ai.navigation | registry (manifest pin 2.0.17) | 2.0.17 (latest; min Unity 6000.0) | NavMesh |
| com.unity.test-framework | builtin | 1.9.0 (renumbered from 1.4.x) | Tests |
| com.unity.ugui | builtin | 2.7.0 (TMP now ships inside uGUI in Unity 6; no standalone TMP package) | Text |
| (later) Google AdMob | registry, added at M5 | latest at M5 | Rewarded ads — added only when that milestone starts |

Nothing else without a written reason here.

**History note (2026-12-15):** Cinemachine and AI Navigation were briefly present as *embedded*
copies (`Packages/com.unity.cinemachine` 6.7.0, `Packages/com.unity.ai.navigation` 2.0.17 —
created via Package Manager "Embed" during an editor session). Embedded copies override manifest
pins and would have committed ~39 MB of package source to git, so both were removed with the
project closed (backups in `Backups/package-backups-2026-12-15/`). AI Navigation stays pinned at
2.0.17 from the registry. Cinemachine was initially left with no manifest entry on the assumption
the editor auto-injects core packages — a batch-mode verify proved it does not (0 package
registrations, no `Unity.Cinemachine.dll`); the explicit `"com.unity.cinemachine": "6.7.0"` pin
was then re-added and verified to resolve as `builtin` with `Unity.Cinemachine.dll` compiled and
zero resolution/compile errors. Lesson recorded: **builtin ≠ automatic — a package resolves only
if it is in the manifest or is a dependency of something that is.**

**Project location note (2026-12-15):** the Unity project lives at `C:\BLACKOUT\BLACKOUT`
(a subfolder), not at the repository root as originally planned. The approved direction is
option 1c — single Git repository, Unity project stays in the subfolder. The exact migration
plan (removing the nested `.git` Unity Hub created, moving `.gitattributes` to root) is in
[REPO_MIGRATION_PLAN.md](REPO_MIGRATION_PLAN.md) and runs only on final approval.

## 9. Performance plan (Android)

- Draw calls: shared material palette, GPU instancing for props, static batching for shelter/world geometry.
- Pool everything transient (effects, popups, projectiles).
- Zero-allocation hot paths: no LINQ in `Update`, cached component references, event dispatch without boxing (struct events, generic bus).
- Lighting: baked lightmaps for shelter/districts; real-time limited to player-carried light + generator floodlights; one directional light.
- Texture budget: 2K max for hero assets, 512–1K for props, ASTC compression.
- TextMeshPro: reuse font assets, avoid per-frame `SetText` on changing labels (use `SetVerticesDirty` only when value changes).

### Android packaging

The platform-specific launcher override belongs at Assets/Plugins/Android/LauncherManifest.xml. It disables system backup and removes the internet permission introduced by the generated Unity library manifest. This is a platform build file outside the gameplay folder. Reassess before adding an online service. The application ID is com.immortalskd.blackout.

## 10. Risks & mitigations

| Risk | Mitigation |
|---|---|
| Power sim becomes O(n²) as shelter grows | Cap systems per shelter; event-driven recalculation on topology change only |
| Save bloat from world state | Save only deltas that matter (opened nodes, not prop positions) |
| AdMob integration blocks release | Strictly last milestone; adapter interface lets gameplay ship without it |
| Scope creep in survivor AI | Behaviour tree scoped to needs + assignments; combat stays simple, number-based until M4 |
| Isometric art readable on phones | Validate every tile/prop at 5" screen early (M1 art test) |
