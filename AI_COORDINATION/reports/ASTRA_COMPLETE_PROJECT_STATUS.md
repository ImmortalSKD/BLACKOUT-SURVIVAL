# BLACKOUT | takeover inventory, 19 December 2026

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
