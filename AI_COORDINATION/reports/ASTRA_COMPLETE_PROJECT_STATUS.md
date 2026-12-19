# BLACKOUT | takeover inventory, 19 December 2026

## Current result

Relay Ward is playable in the editor. The complete chapter journey passed and all 74 EditMode tests passed. The Windows x64 standalone reached the title screen. An ARM64 Android test APK passed package checks. Android installation, phone gameplay, performance, release lint and production signing remain unverified. The entry matrix below describes the inherited state. The second matrix covers the implemented systems.

## Entry evidence
Local main at 0b1345f, 15 commits, no tracking branch. The origin URL matches ImmortalSKD/BLACKOUT-SURVIVAL and returned no main or HEAD at entry. Migration 27cef04 retained the nested Unity path. The old inner bundle verifies. Earlier camera and scene fixes (3b95524, 6c52da1, 7420f3d, 51a6e4d) preceded 4d16888. Its reported Lit GUID f21d… does not match installed URP Lit 933532a4fcc9baf4fa0491de14d08ed7. Art moved to Data/Art in the working tree. The scene, tests and assembly graph also changed outside HEAD. Backups/astra-entry-20261219-203334 holds source tar, both patches, index and bundle.

The audit at 4d16888 and the rejected task 003 describe earlier states. The present lineage is 4d16888 → 72ce184 → 0b1345f. Task 004 and independent verification supersede the rejection. Both old T1 result files report 23 passes. The T2 report's a3f8b2c is unavailable here. Inventory retry logs contain CS0234/0246, and nested loot logs report missing LootTable. The task 005 lock and pending 005–008 files are historical inputs. The fresh baseline (reports/logs/astra-baseline.log and astra-initial.xml) compiled in Unity 6000.7.0f1 and passed 23 resource + 29 inventory tests, superseding the unsubstantiated 37 inventory claim. No play test was inferred from this.

## Entry inventory
Every existing source below compiled in the baseline. “None” in the test column means no module tests were found at entry. Empty folders had no code to compile.

|Module & intended scope|Entry status|Files under Scripts and dependencies|Entry tests and integration gaps|
|---|---|---|---|
|Core, app lifetime|PARTIALLY IMPLEMENTED|Bootstrapper, GameBootstrap, EventBus, ServiceLocator, GameStateMachine, GameState, TimeOfDayService, interfaces including IInteractable, ItemId, LootTable. Unity, Resources|Indirect bus coverage. Duplicate World startup, unverified Boot path|
|Player, movement|PARTIALLY IMPLEMENTED|IPlayerController, PlayerController, PlayerInputAdapter. Core, Camera, NavMesh, Input|None. Agent attached but Interact bound to E/controller, no tap|
|Camera, isometric controls|PARTIALLY IMPLEMENTED|CameraInputHandler, IsometricCameraRig. Cinemachine, Input|None. Follow offset zero, drag/zoom unverified|
|Inventory, stacks and transfer|PARTIALLY IMPLEMENTED|IInventoryService, InventoryService, InventoryChangedEvent, ItemCategory, Data/Items/ItemDefinition. Core|29 passed. Counts only, no stack limits, transfers or item assets|
|Resources, stockpile|VERIFIED COMPLETE|IResourceService, ResourceService, ResourceType, ResourceChangedEvent. Core event bus|23 passed for T1. No water or ammo, live UI or saves|
|Survival, daily needs|NOT IMPLEMENTED|No source. Planned clock and stockpile|None|
|Shelter, construction|NOT IMPLEMENTED|Scene only. Planned stockpile and power|None|
|Power, distribution|NOT IMPLEMENTED|No source. Planned fuel and clock|None|
|SurvivorAI, recruits and duties|NOT IMPLEMENTED|No source. Planned survival and shelter|None|
|World, scavenging|PARTIALLY IMPLEMENTED|ScavengeNode, duplicate Bootstrapper and GameBootstrap. Core and Inventory|None. Three identical IDs, no loot assets, empty city|
|DayNight, lighting|PARTIALLY IMPLEMENTED|DayNightCycle, SkyboxController. Core clock|None. Sun wired, skybox unused, 20 minute clock|
|Missions, progression|NOT IMPLEMENTED|No source. Planned world events|None|
|Audio, ambience|NOT IMPLEMENTED|No source. Planned power and clock|None|
|UI, menus and status|SKELETON ONLY|HudPresenter. Core, TMP and uGUI|None. Canvas exists, display fields null|
|SaveLoad, persistence|NOT IMPLEMENTED|No source. Planned session snapshot|None|
|Monetisation, optional ads|NOT IMPLEMENTED|No source. Future verified reward grants|None. Deferred by design|

ResourceService centralizes integer mutations under a lock, rejects negative caps and invalid enum values with ArgumentOutOfRangeException, ignores nonpositive adds, rejects nonpositive or unaffordable spends, widens sums to long before clamping and reports truncation. Already-full adds are silent. One notification per actual change on each of two channels, so subscribers select one. Overflow and invalid-type regression tests were missing.

Core already had no Inventory dependency in the working tree. Inventory had its own assembly pointing toward Core, as did World toward both. This compiled without a cycle but duplicated registration at runtime. No package upgrade was warranted.

## Relay Ward implementation

**PLAYABLE in Unity PlayMode.** This is one complete first-night loop and a playable first chapter. The statuses below apply to the broader roadmap. See ASTRA_TESTING_STATUS.md for precise evidence and platform limitations. All listed code was compiled for the editor. Paths are relative to BLACKOUT/Assets/_Project/Scripts unless stated otherwise.

|Module|Current classification|Implementation and dependencies|Evidence and remaining work|
|---|---|---|---|
|Core|PARTIALLY IMPLEMENTED|World/Bootstrapper.cs and GameBootstrap.cs own app startup. Core retains locator, bus, state, time and ItemId. World/Session.cs scopes a run.|WardJourney checks one bootstrap across menu and scene reload. Additional expedition states remain.|
|Player|PARTIALLY IMPLEMENTED|PlayerController, PlayerInputAdapter and World/DistrictView. Input System, NavMeshAgent and Core.|WardJourney traverses actual routes and interacts. Raw input, device touch and occlusion need broader testing.|
|Camera|PARTIALLY IMPLEMENTED|IsometricCameraRig and CameraInputHandler. Cinemachine and Input System. Offset, snap, bounded drag and zoom.|Journey checks in-front centering. Pinch and focus recovery need hands-on testing.|
|Inventory|PARTIALLY IMPLEMENTED|InventoryService, interface and events, Data/Items/*.asset. Core item IDs, stack policies and slot-preserving transfers.|29 inherited tests plus split, merge, transfer, overflow, deposit and reload coverage. Equippable gear remains planned.|
|Resources|VERIFIED COMPLETE|ResourceType extended to seven ordered resources. Existing ResourceService and events used by every stockpile mutation.|23 inherited tests and new bad-enum and overflow cases. Pack, store, building, power, consumption and reload integrated. Scope is the local stockpile.|
|Survival|PARTIALLY IMPLEMENTED|SurvivalNeedsService, World/Session, Data/SurvivalTuning and Resources/District.asset. Clock, event bus and stock.|Daily, shortage, raid and multi-day tests. Group ration model, simple wounds. Environmental and individual needs need depth.|
|Shelter|PARTIALLY IMPLEMENTED|ShelterService and DistrictView. Seven room flags, costs, capacity, repairs and visible upgrades.|Bunks and generator via PlayMode buttons. Further buildings in domain tests. Free placement and timers pending.|
|Power|PARTIALLY IMPLEMENTED|PowerGrid and Session. Generator, wear, fuel, battery, rotating circuit priority, consumer effects and shedding.|Battery, shortage and live lighting tests. One local generator. Multiple networks and balancing pending.|
|SurvivorAI|PARTIALLY IMPLEMENTED|SurvivorAI/Crew.cs, Session, RelayStory. Shared assignment, morale, rations, recruitment and trust.|Chapter tests reach recruitment and radio choice. One visible companion. No independent roster simulation or full combat.|
|World|PARTIALLY IMPLEMENTED|ScavengeNode, ScavengeService, DistrictView, Data/Economy/LootTable, five caches, RelayWard.prefab, WardArt editor tool.|Seed, grant, time, depletion and traversal tests. One city block. Relay represented by an entrance.|
|DayNight|PARTIALLY IMPLEMENTED|DayNightCycle, TimeOfDayService and DistrictView. Ten-minute configurable clock, lighting, torch and night risk.|Dawn, midnight and restored light checked. Weather and mobile lighting pass pending. SkyboxController unused.|
|Missions|PARTIALLY IMPLEMENTED|RelayStory and Session. Eight chapter beats, chart side objective, five records, radio choice and three outcome texts.|All three decision combinations tested at domain level. The Common Current path also passed in PlayMode. No multi-chapter content engine.|
|Audio|PARTIALLY IMPLEMENTED|CitySound with Unity AudioSource, controller and generator state. Generated drone, motor and signal.|Loaded in PlayMode. Listening, mixing, voice and production audio review pending.|
|UI|PARTIALLY IMPLEMENTED|FieldUI, MainMenu, HudPresenter. uGUI and Input System. Slots, settings, credits, HUD, routes, crew, power, log and pause.|Captured rendered menu, city, routes, board and powered ward. Automated button events for critical actions. Mobile accessibility pending.|
|SaveLoad|PARTIALLY IMPLEMENTED|SavePayload and SaveLoadService. Unity JSON, CRC32, temp verification, atomic replacement and one backup. Session position, time, stores, carry, power, crew and story.|Malformed input, backup recovery, three simulated days and in-editor session reload passed. Physical interruption and Android behavior remain open.|
|Monetisation|NOT IMPLEMENTED|No code or dependencies.|Deferred per policy. No ads or network rewards.|

## What is still open

M1 through M4 have overlapping playable work and remain open under the physical-device exit rule. M5 production art, original music, a sustained Android performance audit and store readiness are outstanding. Additional districts, cloud saves, free building placement, independent companion simulation, and a full campaign remain future work. No release or percentage-complete claim is made.
