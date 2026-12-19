# BLACKOUT 0.2.0 · local development packages

This is an offline test build for Windows x64 and Android ARM64. It has no public release designation. The Android application ID is `com.immortalskd.blackout`. The build number is 2.

## What changed

- A 171-second opening covers 2049 and 2051 with narration, environmental sound, a score and optional subtitles. Skip, replay and adjust speech separately.
- The Relay 09 decision opens a route to Canal Works. Restore water, recover the manifest and return by ferry.
- Inspect the three-dimensional bunker under Shelter. The workbench, beds, equipment and light respond to construction and power.
- Updated street edges, barrels, a shop canopy and maintenance equipment distinguish the two playable districts.

See [the field guide](RELAY_WARD.md) for installation, controls and campaign steps. A valid save from the original chapter is recognized. Keep a copy before upgrading. A save written by this version includes fields older builds cannot parse.

## Verification and packaging

Use Unity 6000.7.0f1. From a checkout with Git LFS assets present, close the project editor and run `./Tools/Verify-Blackout.ps1 -Windows -FullPrologue` in PowerShell. Use a graphics device for video and screenshot checks. The full PlayMode test watches the opening to completion. Ordinary batch checks exercise the decoder, skip and menus before continuing the campaign.

The Android editor method `Blackout.EditorTools.PlayerBuild.ExportAndroid` exports an IL2CPP Gradle project to Builds/GradleExport. Use the Unity toolchain and Gradle targets `:launcher:assembleRelease` and `:launcher:bundleRelease` with the complete generated native build. Local test artifacts use debug signing. Do not publish test-signed bundles to a store.

Run `python Tools/Verify-Distributables.py PATH_TO_PACKAGES` against the three local packages to test ZIP integrity and check the exact cinematic, required files and caption timing. Verify APK signatures and alignment independently with Android build tools. Read the SHA-256 manifest distributed alongside the local packages.

## Release gates

- Rehearse installation, update, media playback, touch input, suspend and resume on physical phones. Record thermal, battery, memory and frame-time data.
- Exercise a clean install and a prior profile on supported Windows configurations. Check video color on machines with and without hardware decode.
- Resolve production signing and attribution review. Keep secrets outside version control. Review the package contents and sign approved outputs. Recompute all checksums after signing.
- Require explicit approval of the actual tested artifacts before creating a versioned release. Only then update README with the final public asset URLs.

The roadmap includes broader construction, more districts, individual AI, interactive combat and online services. None of those future systems is a reason to authorize spending, provision accounts or charge a player in this build.
