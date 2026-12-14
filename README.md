# BLACKOUT

*A cinematic, isometric 3D survival strategy game set in 2049 — after the lights went out.*

> Every grid on Earth died at once. No warning. No explanation. Two years later, small bands of
> survivors scrape through dead cities, chasing fuel, salvage — and answers. In BLACKOUT you lead
> one of those bands: explore the dark, rebuild the light, and uncover what caused the Blackout.

<p>
  <em>Status: pre-production — architecture and documentation phase.</em>
</p>

## The game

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
Assets/           Unity project (created at milestone M0 exit)
```

Key documents:

- [Game Design](Documentation/GAME_DESIGN.md) — vision, pillars, core loop, systems
- [Technical Architecture](Documentation/GAME_ARCHITECTURE.md) — modules, principles, data plan, performance budgets
- [Development Roadmap](Documentation/DEVELOPMENT_ROADMAP.md) — milestones M0–M5+ with exit criteria
- [Security Policy](Documentation/SECURITY_POLICY.md) / [Threat Model](Documentation/THREAT_MODEL.md) / [Audit Log](Documentation/SECURITY_AUDIT.md)

## Development status

Pre-production. The current milestone is **M0 — Foundation**: standing up the Unity 6 project,
package set, folder structure, and bootstrap code. See the
[Roadmap](Documentation/DEVELOPMENT_ROADMAP.md) for what's next.

## Contributing / working with the repo

- Unity 6 LTS with Android Build Support modules.
- Open the project at the repository root once it exists (M0).
- Commits are small and single-purpose; docs move with code.
- Never commit secrets, keystores, or generated Unity folders — `.gitignore` handles the rest.

---

*BLACKOUT is developed by ImmortalSKD. The lights went out. We're going to find out why.*
