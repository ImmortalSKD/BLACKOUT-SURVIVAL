# BLACKOUT — Development Roadmap

> Version 0.1. Milestones are cumulative; each ends with a working build on a real Android device.
> Status: ☐ not started · ◐ in progress · ☑ done

## M0 — Foundation (current)
**Goal:** empty repo → correctly configured Unity 6 project with all foundational systems stubbed.

- ☑ Repository: .gitignore, README, documentation set (design, architecture, roadmap, security)
- ☑ Architecture: module map, namespaces, bootstrap model, data plan agreed
- ☐ Create Unity 6 URP project at repo root *(manual editor step)*
- ☐ Pin packages (URP, Cinemachine 3, Input System, AI Navigation, Test Framework)
- ☐ Folder structure under `Assets/_Project/` (Scripts per module, Data, Prefabs, Scenes)
- ☐ URP mobile settings: ASTC textures, forward+, disabled HDR extras, mobile shadow config
- ☐ `GameBootstrap` + service locator + event bus + game state machine skeleton
- ☐ `Boot` scene + empty persistent `Shelter` scene wired through state machine
- ☐ Version-controlled `.gitignore` verified against first Unity commit

**Exit criteria:** Unity project opens clean, empty boot flow runs on device, no warnings, first commit green.

## M1 — First playable: walk, look, touch
**Goal:** a survivor walks around a greybox district on a phone, under a day/night sky.

- ☐ Cinemachine isometric rig: pan, pinch-zoom, tap-to-move
- ☐ Input System touch + mouse abstraction (future Windows support)
- ☐ Player survivor: NavMesh movement, interaction detector, greybox model
- ☐ One greybox district scene (blocking geometry, NavMesh, 3 scavenge node prefabs)
- ☐ Day/night cycle v1: rotating sun, ambient colour ramp, one light
- ☐ Interaction: search a scavenge node → pickup popup → item into inventory
- ☐ Basic HUD: day counter, resource ticker

**Exit criteria:** 60 fps on a mid-range phone; a full minute of wandering feels good.

## M2 — Economy core
**Goal:** the resource/gameplay spine works end to end.

- ☐ Resource stockpile service (fuel, scrap, food, medicine, components) with validation + events
- ☐ Inventory module: ItemDefinitions (SO), stacks, transfer logic
- ☐ Loot tables (SO) wired to scavenge nodes
- ☐ Survival needs v1: hunger/warmth drain over days, effects at zero
- ☐ Save/load v1: versioned JSON, validation pipeline, `.bak` rotation
- ☐ EditMode tests: inventory, resources, save validation (security-relevant = mandatory)

**Exit criteria:** play 3 in-game days, close app mid-day, reload — state is consistent and validated.

## M3 — Shelter & power
**Goal:** the flagship loop — build, power, survive the night.

- ☐ Grid placement system + build menu (uGUI)
- ☐ 4 greybox buildings: generator, storage, bed, floodlight
- ☐ Power simulation v1: generator → storage → consumers, load shedding, fuel burn
- ☐ Day/night interaction: floodlights consume power; darkness penalties at night
- ☐ Raider night raid v1 (simple wave, number-based combat)
- ☐ Power board UI: live generation vs. load

**Exit criteria:** a full day cycle: scavenge fuel by day, budget power at night, survive a raid.

## M4 — People & narrative
**Goal:** it becomes a story about survivors, not systems.

- ☐ Survivor recruitment (radio building → recruits arrive)
- ☐ Survivor agents: needs-driven assignment AI (work/rest/eat)
- ☐ Expedition party model: send 1–4 survivors, control leader directly
- ☐ Missions module + first story chapter (3 data slates, 1 landmark)
- ☐ Audio v1: ambience states (day/night/storm), core SFX bank
- ☐ Morale system v1

**Exit criteria:** recruit two survivors, assign roles, complete first story chapter.

## M5 — Production & polish
**Goal:** looks and feels like the box art.

- ☐ Art pass: real models/textures for shelter + first district, lighting bake
- ☐ UI art pass, iconography, feedback juice (tweens, audio on all actions)
- ☐ Performance hardening: pooling everywhere, memory audit, 30 fps mode
- ☐ Tutorial flow + first-time user experience
- ☐ AdMob integration + strict client-callback validation; server-side reward verification the moment a lightweight backend exists (the only time Monetisation module is built)
- ☐ Closed test track on Google Play + staging reward validation

**Exit criteria:** polished vertical slice on a real device, ready for soft launch.

## M6+ — Post-slice (not planned in detail)
- Additional districts, factions, story chapters
- Cloud saves (Google Play Games)
- Windows/Steam adaptation pass
- Localization

---

## Definition of done (any milestone)
- Runs on a real mid-range Android device without warnings or errors.
- New systems have EditMode tests where they touch economy/security.
- Docs updated: GAME_ARCHITECTURE module statuses, this roadmap, CLAUDE.md status section.
- No TODOs without a roadmap item.

## Working cadence
- Small commits per system; milestone branches merged to `main` when exit criteria are met.
- Each session: pick the next unchecked roadmap item, implement, test, update docs.
