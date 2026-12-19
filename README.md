# BLACKOUT

*A cinematic, isometric 3D survival strategy game set in 2051 — after the lights went out.*

> Every grid on Earth died at once. No warning. No explanation. Two years later, small bands of
> survivors scrape through dead cities, chasing fuel, salvage — and answers. In BLACKOUT you lead
> one of those bands: explore the dark, rebuild the light, and uncover what caused the Blackout.

<p>
  <em>Offline development build 0.2.0 · Relay Ward and Canal Works</em>
</p>

## Download BLACKOUT

The [official Releases page](https://github.com/ImmortalSKD/BLACKOUT-SURVIVAL/releases) is the distribution location. There is no approved public 0.2.0 release. Local Windows and Android test packages are gated on platform validation and release signing. [Installation and controls](Documentation/RELAY_WARD.md) · [Build status](AI_COORDINATION/BLACKOUT-ASTRA-PROGRESS.md)

A new profile opens with a narrated 2049–2051 film. Shelter → View Bunker shows the 3D interior with current repairs and lighting. Choose Replay Intro at the title to see it again. After the Relay 09 decision, take the ferry from Routes to the Industrial Zone. Restore the canal turbine and water tower, search the drained locker and bring supplies home.

## Design goals

- **Explore** abandoned cities in isometric 3D — scavenge ruins, vehicles, and infrastructure.
- **Recruit** survivors with their own needs, skills, and stories.
- **Build & upgrade** a shelter, room by room.
- **Manage electricity** — the flagship mechanic. Generators burn fuel; every floodlight, heater,
  and workshop draws from a budget that never seems big enough. The dark is dangerous.
- **Defend** against raider raids and the environment.
- **Discover** the cause of the blackout through story fragments hidden in the world.

## Tech stack

| | |
|---|---|
| Engine | Unity 6 (URP) |
| Language | C# |
| Camera / Input / Nav | Cinemachine 3 · Unity Input System · AI Navigation |
| 3D assets | Blender |
| Target | **Android first**, architecture Windows-ready |
| Monetisation (later) | Google AdMob rewarded ads only — optional boosts, never pay-to-progress |

## Repository

```
Documentation/    Game design, architecture, roadmap, security docs — start here
Tools/            Build scripts and editor utilities
Backups/          Local-only (gitignored)
BLACKOUT/         Unity project with Assets, Packages and ProjectSettings
```

Key documents:

- [Game Design](Documentation/GAME_DESIGN.md) — vision, pillars, core loop, systems
- [Technical Architecture](Documentation/GAME_ARCHITECTURE.md) — modules, principles, data plan, performance budgets
- [Development Roadmap](Documentation/DEVELOPMENT_ROADMAP.md) — milestones M0–M5+ with exit criteria
- [Security Policy](Documentation/SECURITY_POLICY.md) / [Threat Model](Documentation/THREAT_MODEL.md) / [Audit Log](Documentation/SECURITY_AUDIT.md)

## Development status

Start with the [Relay Ward field guide](Documentation/RELAY_WARD.md). The first chapter includes exploration, shelter upgrades, a generator, supply decisions and branching radio outcomes. See the [roadmap](Documentation/DEVELOPMENT_ROADMAP.md) for remaining scope and the [current validation record](AI_COORDINATION/BLACKOUT-ASTRA-PROGRESS.md) for test and device status.

The [technical blueprint](Documentation/TECHNICAL_BLUEPRINT.md) separates playable content from designs for later milestones. The [0.2.0 release notes](Documentation/RELEASE_0.2.0.md) list test commands, package requirements and distribution gates.

## Verification

From Windows PowerShell run `./Tools/Verify-Blackout.ps1` with the Unity project closed. The command runs EditMode and PlayMode and checks both XML summaries. The optional -FullPrologue switch exercises natural completion. The -Windows and -Android switches request player builds after testing. Android needs the Unity Android support module and access to the Gradle dependencies.

## Contributing / working with the repo

- Unity 6 LTS with Android Build Support modules.
- Open the BLACKOUT subfolder in Unity 6000.7.0f1, then play Assets/_Project/Scenes/Boot.unity.
- Commits are small and single-purpose; docs move with code.
- Never commit secrets, keystores, or generated Unity folders — `.gitignore` handles the rest.

---

*BLACKOUT is developed by ImmortalSKD. The lights went out. We're going to find out why.*
