# BLACKOUT — Development Roadmap

> Version 0.1. Milestones are cumulative; each ends with a working build on a real Android device.
> Status: ☐ not started · ◐ in progress · ☑ done

## M0 — Foundation
**Goal:** empty repo → correctly configured Unity 6 project with all foundational systems stubbed.

- ☑ Repository: .gitignore, README, documentation set (design, architecture, roadmap, security)
- ☑ Architecture: module map, namespaces, bootstrap model, data plan agreed
- ☑ Create Unity 6 URP project (single-repo consolidation: project lives at `BLACKOUT/` subfolder)
- ☑ Pin packages (URP, Cinemachine 3, Input System, AI Navigation, Test Framework)
- ☑ Folder structure under `Assets/_Project/` (Scripts per module, Data, Prefabs, Scenes)
- ◐ URP mobile settings: ASTC textures, forward+, disabled HDR extras, mobile shadow config —
  *Mobile HDR off and shadow distance 45. ASTC and device profiling pending*
- ☑ `GameBootstrap` + service locator + event bus + game state machine skeleton
- ☑ `Boot` scene (empty by design) + `Shelter` scene, built and wired batch-mode via
  `Blackout.EditorTools.SceneBuilder.BuildScenes`; both registered in Build Settings
- ☑ Version-controlled `.gitignore` verified against first Unity commit

**Exit criteria:** Unity project opens clean, empty boot flow runs, no warnings, first commit green.
*Compile-verified in batch mode 2026-12-17 (0 errors, 0 warnings). The current Boot → MainMenu → Shelter flow is covered by WardJourney. Device run pending.*

## M1 — First playable

- ◐ Boot, MainMenu and Shelter registered. Cinemachine follow, click or tap routes, drag, pinch, keyboard and wheel are wired. The editor journey verifies scene transitions and agent travel via the HUD.
- ◐ The existing NavMesh, six sites, carved obstacles, day and night lighting, resource strip and moving player are integrated. A physical touch and sustained frame rate pass remains outstanding.

## M2 — Economy core

- ☑ Resource caps, overflow protection, validation and events for seven resource kinds.
- ☑ Stack capacity, item definitions, transfer logic, seeded loot, timed searches and depletion.
- ☑ Food, warmth and water needs, recovery, health and daily clock integration.
- ☑ Canonical JSON v1, bounds checks, CRC32, verified temporary writes, backup rotation and fallback. EditMode includes a three-day simulation and reload. PlayMode verifies a return through the title.
- ◐ Exit gate still requires a real device, an OS-level close and a mid-day resume under device storage conditions.

## M3 — Shelter and power

- ◐ Seven fixed-position improvements including bunks, generator, radio, clinic, workshop, wall and lockers. Free grid placement remains planned.
- ◐ Fuel, battery, priority, load shedding, generator wear, repairs, light and night effects are wired. A numerical raid at 22:00 consumes ammunition and can cost food and health.
- ◐ An editor journey covers the first night, home deposit, building and lighting. Device balance and performance remain open.

## M4 — People and story

- ◐ Relay Ward has eight beats, five records, a character side objective, an ambulance decision and three outcome texts. Ivo and Nila can join. The player assigns a shared duty.
- ◐ Day/night ambience, motor sound and confirmation pulse are synthesized. Authored recordings, a full expedition roster, independent NPC simulation and further environments remain planned.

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
