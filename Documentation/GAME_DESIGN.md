# BLACKOUT — Game Design Document

> Version 0.1 — living document. Update as design decisions are made; note what is *planned* vs *implemented*.

## 1. High concept

**BLACKOUT** is a cinematic, isometric 3D survival strategy game set in **2051**, after a mysterious
global electricity collapse known only as **the Blackout**. Every grid on Earth died at once. No
explanation. No recovery.

The player leads a small band of survivors: exploring abandoned cities for salvage, recruiting
strangers, building and upgrading shelters, keeping the lights on with scarce fuel, and defending
what they have — while slowly uncovering what caused the Blackout.

**Fantasy:** "I can keep people alive and bring back the light."

**Pillars** (every feature must serve at least one):

1. **Scarcity with hope** — resources are tight but every find matters; the player always has a next goal.
2. **Light vs. dark** — electricity is the central resource, thematically and mechanically.
3. **Cinematic quiet** — moody, deliberate atmosphere; tension through ambience, not jump scares.
4. **Uncover the mystery** — narrative fragments reward long-term play.

## 2. Core loop

```
            ┌────────────────────────────────────────────┐
            ▼                                            │
  [ Plan expedition ] → [ Explore / scavenge city ]      │
            │                    │                       │
            │             [ Threats: hazards, raiders ]  │
            │                    ▼                       │
            │            [ Return to shelter ]           │
            │                    ▼                       │
            ├─→ [ Build / upgrade shelter ]              │
            ├─→ [ Manage power & fuel ]                  │
            ├─→ [ Care for survivors ]                   │
            │                    ▼                       │
            └── [ Survive the night ] ───────────────────┘
                                 │
                                 ▼
                    [ Story fragment / next objective ]
```

Session shape: short expeditions (3–6 min) feeding longer shelter turns (day/night cycle).
Designed for mobile: progress in small sessions; no penalty for closing the app mid-day.

## 3. Setting & narrative

- **Year 2051.** Cities stand intact but dead: elevators frozen, streets dark, weather wearing everything down.
- **The Blackout** happened ~2 years before gameplay begins. Cause unknown — discovered through the story. The truth is documented privately by the design team, drip-fed via recoverable **data slates**, radio broadcasts, and survivor stories.
- **Tone:** grounded near-future. Practical tech, improvised repairs, human warmth against cold ruins. No zombies; threats are human and environmental.
- **Factions (planned):** independent settlements, raider bands, a cult called **the Current** that worships the outage, and a ghost of the old power authority (story only at first).

## 4. Player-facing systems

Status of each: **PLANNED** (designed, not built) → **PROTOTYPE** (playable, rough) → **IMPLEMENTED** (in-game, tested). The Relay Ward prototype uses the 2051 playable year and a collapse two years before. It implements two playable areas with ferry travel, one shelter with fixed upgrades and a 3D cutaway, seven resource types, two named recruits, three duty choices, five ward accounts, a canal manifest and three outcome texts. See [the story bible](../AI_COORDINATION/reports/ASTRA_STORY_BIBLE.md) for the chapter and [the status report](../AI_COORDINATION/reports/ASTRA_COMPLETE_PROJECT_STATUS.md) for the distinction between tested features and future systems.

### 4.1 Exploration (isometric, 3D)
- Isometric camera with pan, pinch-zoom, edge-tap scrolling.
- Expedition parties of 1–4 survivors travel into city districts (separate small maps).
- Scavenging nodes: searchable buildings, vehicles, infrastructure. Each yields loot with a small time cost and a risk roll.
- Discovery drives progression: new districts, landmarks, story sites.

### 4.2 Threats & defence
- **Environmental:** darkness penalties, cold, structural collapse, contaminated zones.
- **Raider raids** on the shelter at night; defence from structures + assigned defenders + traps.
- Losing a raid costs resources/survivors; never a full game-over cascade (recovery paths always exist).

### 4.3 Day/night & electricity
- Cycle ~8–12 real minutes per in-game day (tunable via SO).
- **Electricity is the flagship mechanic:** generators (fuel) → stored power → distribution to rooms/systems.
- Power allocation is a real choice: floodlights (safety), workshops (production), radio (recruiting), heaters (morale).
- Under-supplied systems degrade or fail; the dark is genuinely dangerous at night.

### 4.4 Progression & meta
- Shelter level as the macro progression spine; research/upgrades unlock recipes and buildings.
- Story chapters unlock at shelter tiers + story sites found.
- **Rewarded ads (future):** strictly optional boosts — e.g. "double expedition loot", "skip crafting timer". Never gates core progress; never required to play. Grant validated server-side once a backend exists; until then, strictly validated client callbacks only (see SECURITY_POLICY.md §4).

### 4.5 Difficulty & failure
- No permanent game-over; failure is loss of progress toward goals (lost survivors can be mourned/replaced).
- Difficulty knobs in SOs: loot rates, threat density, consumption rates.

## 5. Art & audio direction

- **Visuals:** stylised near-future realism, readable silhouettes, isometric-friendly shapes. Warm light pools in cold blue darkness as the core visual contrast.
- **Audio:** quiet ambience, wind/electric hum motifs; generator sound as emotional feedback (a shelter that *sounds* powered feels safe).
- **UX:** diegetic-adjacent minimal HUD; big touch targets; one-hand-capable navigation.

## 6. UX & controls (Android first)

- Tap to move / interact; drag to pan camera; pinch to zoom.
- Bottom bar: Build / Squad / Power / Log. Top bar: day, resources, survivor count.
- Every actionable element ≥ 44dp touch target; destructive confirmations required.

## 7. Open design questions

- Exact expedition model: real-time movement on district map vs. timed away-mission? *(Lean: real-time on small district maps.)*
- Multi-shelter or single home base? *(Lean: single shelter, upgrade tree.)*
- How hard should resource pressure bite in the first hour? *(Lean: gentle hour one, real pressure by day 3–4.)*
- Survivor permadeath: yes/no? *(Lean: death is possible but heavily signposted.)*

## 8. Non-goals (for now)

- Multiplayer of any kind.
- Character creation or procedural faces.
- Console ports.
- Real-money IAP at launch (AdMob rewarded only, later).
