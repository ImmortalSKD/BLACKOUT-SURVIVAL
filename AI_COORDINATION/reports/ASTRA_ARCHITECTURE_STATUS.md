# BLACKOUT | architecture reconciliation

## Verified foundation

Unity 6000.7.0f1, URP 17.7.0, Cinemachine 6.7.0, Input System 6.7.0, Navigation 2.0.17, uGUI 2.7.0 and Test Framework 1.9.0 match the lockfile. No package change. Input uses the new system. The original Player/Interact was keyboard and gamepad only, so PlayerInputAdapter also handles pointer release with a drag threshold, UI raycast exclusion and touch gesture guards. The existing pan, pinch and wheel bindings are retained. The editor assembly builds scenes and players. No runtime module depends on Assembly-CSharp.

|Assembly|Depends on in-project|Responsibilities|
|---|---|---|
|Blackout.Core|None|ServiceLocator, EventBus, state machine, clock, ItemId, ResourceService, daily needs, player controls, camera, day/night|
|Blackout.Inventory|Core|Slot capacity, packed stacks, quantity validation, transfers and immutable change events|
|Blackout.Data|Core, Inventory|ItemDefinition, SurvivalTuning and catalog order|
|Blackout.Economy|Core, Inventory, Data|Seeded LootTable with definition references, integer quantities and search cost|
|Blackout.World|All four|Startup, Session, ScavengeService, scene adapters and sibling asmref folders for shelter, power, crew, missions, UI, sound and saves|

One World bootstrap combines the two inherited startup paths. The former Core duplicates are preserved in the entry backup and commit 6c57ae1. GameBootstrap owns the lifetime of services and scene transitions. Session owns a run. Logic uses plain C# with ScriptableObject data. The seven ordered slots map Fuel, Scrap, Food, Medicine, Components, Water, Ammunition to Fuel, Metal, Food, Medicine, Electronics, Water, Ammo. Changing order requires a save migration. Stockpile caps are 24 each and 60 after lockers. Pack slots are a separate limit. The original resource service remains the only live stockpile writer.

## Save contract

The controller uses Application.persistentDataPath/savedata.json. Editor and batch tests use subdirectories. The version 1 document has a canonical Unity JSON representation plus a CRC32 field. The reader rejects missing or changed fields through strict canonical round-trip comparison, invalid version, oversized input, nonfinite values, impossible bounds, invalid stage combinations and checksum mismatch. This deliberately rejects reformatted JSON. The checksum detects accidental damage. It provides no authentication. A validated temp write is flushed before same-directory replacement. Rotation only promotes a valid primary to .bak. A bad primary leaves the previous valid backup intact. Failed reads allow a fresh start. Cross-platform atomicity still requires Android device testing.

## Tradeoffs

A compact fixed-layout ward replaces freeform placement for this chapter. Most production art budgets remain unmeasured. The single session orchestration class coordinates the hour boundary, actions and story. New districts should reuse the lower services and introduce data-defined sites before increasing the fixed arrays. No credentials, ads, network backend or package upgrades were introduced. All previous coordination logs and locks remain local.
