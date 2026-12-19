# BLACKOUT development log

## Opening milestone

Baseline d81e8a7 on main. Recovery bundle verified locally and an asset, project settings, package and documentation archive retained. The baseline has 3 scenes, 56 C# files, 29 project materials, 1 prefab and no imported FBX or OBJ in _Project. Relay Ward, two allies, six search locations and local saves remain in place. The Boot scene already hands control to one persistent GameBootstrap. Preserve this route and reuse the existing UI framework.

### Visual implementation plan

1. Stage the electrical city, switchyard and power loss in deep blue, amber and cold white. Revisit the same skyline and plant in the grey light of 2051. Frame a survivor against the damage, leaving the cause unexplained.
2. Use offline 3D rendering for the prologue, with timed subtitles, an independent spoken stem and scored effects. Validate playback on the existing Boot route. The movie is separate from the playable map.
3. Lay out reference views of the bunker, people, districts, weather and power progression before extending the playable environment. Missing assets include deforming character rigs, district-specific buildings, modular interior kits and damage states.
4. Gate the wider world on interactive traversal, save migration, mobile budgets and device tests. Keep remote services and purchase flows separate from the offline campaign until validated.


## 0.2.0 offline expansion

### Opening and timeline · ed87294

The 171-second film follows the 2049 collapse and the 2051 setting. It contains 26 camera shots and 48 caption cues including the emergency dispatch. Original render and audio scripts live in Tools/Prologue. The movie is H.264 with separate compressed voice and atmosphere clips. Subtitles support off, on and large. The menu and film share the voice level. Boot checks a local profile marker and a valid prior record. Replaying never starts or replaces a campaign.

The full Unity PlayMode journey played the movie to its end and returned to the title, then reached the Relay 09 ending in 179.16 seconds overall. A later timing test found a short overlap just before the dispatch. The preceding caption now ends 50 milliseconds before that cue. Windows Media Foundation reports a fallback color conversion. The captured city, title and menu were legible.

### Canal Works · 93933b7

Boot, the menu and both campaign scenes share a persistent session. Industrial.unity is a separate playable industrial area with its own geometry, navigation obstacles, five targets and a ferry stop. Progression requires the Relay 09 decision. Restore the canal line, reconnect the pumps and recover the optional manifest. The shelter generator and the canal turbine operate independently. The pump adds two water at dawn subject to storage capacity.

Saving now covers the district and five job flags. Restore validates the exact previous serialization before accepting defaults. The editor suite exercises the transition and rejects altered older data. Both scenes load individually. Continuous world streaming and a general electrical network editor remain designs.

### Shelter and outdoor art

Twelve private player references guided the cutaway, blue steel, timber storage, striped awning, overgrown street edges and abandoned industrial equipment. Original meshes and the WardInterior shader provide three inspection views. The camera renders when selected. Existing shelter and lighting state determines which furnishings appear. The camera does not make this room independently walkable. Reference screenshots were not embedded or published.

Final local suites passed 83 of 83 EditMode checks and the integrated PlayMode journey. It exercises first launch, skip, repeat launch, replay, captions, volume, a previous player with a save, New Game, Continue, the shelter views, power restoration, radio choice, ferry, water and the locker, resuming inside Industrial and returning to Relay Ward. Full-length playback was also exercised separately. Batch saves use their own directories. Local XML and logs are under AI_COORDINATION/reports/logs.

### Remaining milestones

The first world expansion and the offline opening are playable. The eight further proposed districts, free placement, individual survivor routines, interactive weapon combat, online accounts, three-person co-op, PvP raids, online economy, ads and purchase verification have no production implementation. No phone was attached for Android tests. Measure startup, sustained performance, memory, heat, battery, input and audio on hardware before distribution. Production signing and public release approval remain open. No external services were provisioned.


## Local validation · 20 December 2026

Player source 3247fca. Unity 6000.7.0f1 on Windows. The second full playback check used the compatibility encode. The final suite then covered 83 EditMode tests and the campaign journey including all three camera views. Local logs have the prefixes astra-prologue-final, astra-final and astra-gradle-reference.

| Check | Result |
| --- | --- |
| Windows archive | 216 entries, archive CRC and expected runtime files verified. The separately extracted x64 player entered Boot, played the movie and reached MainMenu. Its next launch went directly to MainMenu. Batch mode isolated the test marker. Neither player log showed a runtime exception. |
| Android export | ARM64 IL2CPP, version 0.2.0, code 2. API 26 minimum and API 36 target. Unity export reported one warning. Gradle assembled the APK and AAB from local dependencies. The local packaging command excluded lintVitalRelease. Android lint remains an open release gate. |
| Android APK | APK v2 signature verified, one test signer. Alignment check passed at 16 KB. The film is uncompressed in the APK. The merged manifest contains no Internet permission. |
| Android bundle | Jar signature verified with a self-signed test certificate. Production signing, installation through generated splits and store validation remain pending. |
| Content | ZIP integrity verified for all three packages. Movie bytes match source in all packages. Android metadata includes the bunker, roadside mesh, pump mission and opening timeline. The standalone movie decodes from start to end with both streams lasting 171 seconds. |

These are local test candidates. No GitHub Release or storefront deployment was made. See the [release checklist](../Documentation/RELEASE_0.2.0.md) and the [technical blueprint](../Documentation/TECHNICAL_BLUEPRINT.md).
