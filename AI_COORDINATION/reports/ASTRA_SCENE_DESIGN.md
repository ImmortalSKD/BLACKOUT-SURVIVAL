# BLACKOUT | Relay Ward scene guide

## Scene order and lifetime

|Build index|Unity scene|Hierarchy and function|
|---|---|---|
|0|Boot|Intentionally empty. World/Bootstrapper creates one persistent GameBootstrap before scene load. Its callback requests the title. No camera, lighting or NavMesh is required while this scene dispatches.|
|1|MainMenu|Skyline camera and listener, Last light, Burning transformer with Embers, a RelayWard instance and Title canvas. The camera slowly drifts. The city is scenery here, with no player movement or running simulation.|
|2|Shelter|Ground and its persisted NavMesh, Main Camera with CinemachineBrain and CitySound, CameraRig, Sun, Player with NavMeshAgent and DistrictView, RelayWard, six interaction sites, seven upgrades, practical lights, Ivo and the HUD canvas.|

Scenes live under BLACKOUT/Assets/_Project/Scenes. Single-mode transitions leave the bootstrap alive. Start a new run from the menu or open Shelter directly in Play mode for a fresh session. The menu instance has no saved session loaded into live services until the player chooses a record. Time stops in field panels. The game saves when returning to the title, pausing the app, quitting normally, and every minute of active play. Normal app shutdown is not guaranteed on mobile.

## Navigation and light

Movement uses the original 60 by 60 baked ground. Baked data stays at Scenes/Shelter/NavMesh-Ground.asset. The ward prefab carves obstacles around buildings, vehicles, the yard and the base. Select the street, a marker, or Routes. Mobile uses tap, drag and pinch. Desktop uses left click, middle drag, wheel and directional keys. The camera follows from 38 units back and resumes after panning. A mint chevron indicates Mara. The home entrance is outside the shelter footprint.

|Destination|XZ|Role|
|---|---|---|
|Home|−1.6, −3.4|Transfer pack into stores. Open Shelter for fixed-position improvements and rest.|
|Depot|7, 1|Metal, electronics, possible fuel. Ivo after the restart.|
|Market|−8, 5|Food, water and possible metal.|
|Yard|5, −8|Fuel, metal and possible electronics.|
|Clinic|−1, 12|Medicine, water and possible ammunition. Family chart after recruitment.|
|Relay 09|13, −3|Sealed until the radio decision. Reveals the restart order.|

Each site has two attempts per dawn cycle. The search cost is added to the clock immediately. The yard supplies the generator. Street pools and the shelter window respond to the lights circuit. Fan and motor respond to the engine. The radio beacon responds to the radio circuit. The clinic and workshop operate through hourly simulation. The night torch follows the player.

## Content and maintenance

DistrictBuilder.Install was executed once in Unity against the existing foundation. The installer guards against a second application. Edit the saved scenes, prefab and ScriptableObjects in Unity for ongoing work. SceneBuilder is a historical foundation generator and now refuses to overwrite existing scenes. The prefab groups static detail into meshes by material using WardArt. Moving pieces and upgrades remain independent. The shared ward prefab also appears in the title. Gameplay uses one directional light, localized points and one camera. Mobile HDR is off, render scale remains 0.8, and shadow distance is 45. No performance conclusion is drawn from editor frame timing.

The prototype uses procedural low-poly geometry, shared colors, moving limbs, a turning generator, a flickering transformer and synthesized audio. Production character art, a separate underground interior, additional maps, occlusion handling for tall towers, animation clips, authored music, physical device profiling and a touch comfort pass remain open.
