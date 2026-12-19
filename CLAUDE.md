# BLACKOUT — Permanent Project Instructions

A cinematic, isometric 3D survival strategy game set in 2049 after a mysterious
global electricity collapse. Unity 6, C#, URP. Target: Android first, Windows-capable.

---

## Project facts

- **Engine:** Unity 6 (URP), C#, Cinemachine 6.7.0 (CM3 API), Unity Input System, AI Navigation (NavMesh), Unity UI (uGUI).
- **Platform:** Android first. Every system must stay phone-viable: low draw calls, object pooling, no per-frame allocations in hot paths, texture/memory budgets, offline-capable core loop.
- **Assets:** Blender for 3D. Keep sources in `Assets/_Project/Art/Source/` only if small; large `.blend` sources stay out of git.
- **Monetisation:** Google AdMob (rewarded ads) for the future Android build — designed in, wired last, server-validated.
- **Repository layout:** the Unity project lives in the `BLACKOUT/` subfolder (`Assets/`,
  `ProjectSettings/`, `Packages/` under `BLACKOUT/`). Approved direction: single Git repository
  (option 1c) — see Documentation/REPO_MIGRATION_PLAN.md for the executed migration.

## Repository layout

```
BLACKOUT/          # Unity project (created 2026-12-14, Unity 6000.7.0f1)
  Assets/
    _Project/      # ALL game code and content lives under this namespace root
      Scripts/     # One folder per module (Core, Player, Camera, Inventory, ...)
      Art/         # Models, materials, textures, animations
      Data/        # ScriptableObject assets
      Prefabs/
      Scenes/
      Tests/       # EditMode + PlayMode
  Packages/        # manifest.json + packages-lock.json
  ProjectSettings/
Documentation/     # Design docs, architecture, roadmap, security docs
Tools/             # Build scripts, editor utilities (not shipped)
Backups/           # Local only — gitignored
```

## Working rules

1. **Inspect before modifying.** Never overwrite an existing file without reading it first.
2. **Ask before destructive changes** (deleting scenes, regenerating folders, force-push, `git reset --hard`).
3. **Do not invent completed features.** Do not claim code works if it has not been opened in Unity and tested. Untested code is labelled as such.
4. **No fake scenes.** A scene that was never created in the editor must not be described as existing. Scripts can be written by hand; scenes/prefabs/SO assets are editor work and are listed as manual setup steps.
5. **Keep scripts small and single-purpose.** One system, one file. Split when a file passes ~300 lines or gains a second responsibility.
6. **Modularity:** systems communicate through small C# interfaces and C# events, never by reaching into each other's internals. No singleton sprawl — at most a handful of core services (see GAME_ARCHITECTURE.md).
7. **Data-driven:** tunables live in ScriptableObjects under `Assets/_Project/Data/`, not hardcoded numbers.
8. **Android performance budget:** keep in mind with every system — pooled objects, no LINQ/allocations in `Update`, batch-friendly art, UI rebuilds minimised.
9. **Security:** save data is validated on load, resource values can never go negative or NaN, ad rewards are validated before being granted (strict client callbacks now; server-verified once a backend exists). See Documentation/SECURITY_POLICY.md. Only implement security controls for systems that actually exist.
10. **Dependencies are added deliberately** — no packages without a stated reason (see rule list in Documentation/GAME_ARCHITECTURE.md).
11. **Documentation is maintained as the project evolves.** A shipped system updates its section in GAME_ARCHITECTURE.md in the same change.
12. **Commits:** small, single-purpose, message = imperative summary of the change. No secrets in history — ever.

## Current status (update this section as milestones complete)

- [x] Repository initialised, documentation complete (see Documentation/)
- [x] M0 foundation at BLACKOUT/ with Unity 6000.7.0f1 and unchanged package pins.
- [x] Editor journey through Boot, MainMenu, Shelter, delivery, bed, generator, title and reload.
- [ ] Device milestones M1–M4 remain open. See Documentation/DEVELOPMENT_ROADMAP.md and AI_COORDINATION/reports/ASTRA_TESTING_STATUS.md.
- The current materials live under Assets/_Project/Data/Art. Existing scenes are authored assets. Never run the historical foundation builder on top of them.

## Session workflow

- Read `Documentation/GAME_ARCHITECTURE.md` before touching code structure.
- Read `Documentation/DEVELOPMENT_ROADMAP.md` to know the current milestone.
- New module? Add its section to GAME_ARCHITECTURE.md in the same commit.
- Anything the player could see or a server could check gets a test eventually; prioritise inventory/economy/save systems.
