# BLACKOUT | takeover development log

## 6c57ae1 | Preserve entry state

- Main started at 0b1345f, after 4d16888 and 72ce184. Reconstructed migration, reports, task history, locks, backup logs, nested Unity logs and the actual source and scene diffs. The untracked inventory and staged World scripts were ahead of published documentation.
- Preserved the exact starting work in Backups/astra-entry-20261219-203334 before changes. The commit records the existing working project plus the entry implementation matrix. Local agent messages, stale XML under Assets and logs were excluded.
- Verification used the installed editor. Baseline compiled and all 52 tests passed. Two bootstrap paths, nonfunctional scene integration, incorrect material reference and missing item behavior remained.

## d57f836 | Reconcile startup, economy and gameplay

- Consolidated lifetime in Scripts/World. Removed redundant scripts from active Core compilation. Preserved both originals in the snapshot. Moved LootTable to Data/Economy with its meta file. Added definitions, asmrefs, survival, inventory validation, time handling, session, shelter, crews, mission choices, load dispatch, camera and input corrections, sound, field UI and v1 persistence. Updated architecture and tests.
- Early iterations found a surplus brace, lifecycle warnings and an invalid test assumption about midnight supplies. Removed the brace, declared the statics lifecycle, isolated the raid, added separate raid verification and removed an obsolete object search overload. The final district EditMode run passed 73 tests. Scene integration came next.

## 20e5471 | Build the playable city and validate the UI

- Upgraded the existing Shelter scene in place and retained Boot and the baked navigation asset. Created MainMenu, RelayWard.prefab, 20 combined mesh assets, shared materials, seven item assets, five loot tables and tuning. Added WardArt, DistrictBuilder, PlayerBuild, Embers, PlayMode assembly and WardJourney. Updated scene list, identifiers, display settings and mobile rendering. Added field guide, architecture, story, scene descriptions and current status.
- First install found Unity's special null handling for missing colliders. The builder now explicitly checks the component. The first PlayMode assembly repeated a test runner reference. Removed the duplicate and reran. The rendered city exposed obscured markers. Repositioned them, marked Mara and improved night contrast. Both interactive journey passes succeeded.
- The Windows x64 build reported success with zero build warnings. Standalone batch launch logged the transition into MainMenu. Verified the packed ZIP contains the player, libraries and game data and passes decompression. Mobile results are recorded in ASTRA_TESTING_STATUS.md.
- The intended origin returned no existing head. Pushed the validated history without force and verified remote main at 20e54710fae01d13311be09fbc331e645359eec1. Subsequent documentation commits follow it.

## efac25e | Chapter regression and packaging

Extended DistrictTests to run all three restart and aid combinations. WardJourney now exercises two recruits, the radio, the underground access marker and a persisted chapter outcome after reload. Added Tools/Verify-Blackout.ps1. Both suites passed through this command. The initial Unity Android export included internet permission even with ForceInternetPermission set to zero. Added Assets/Plugins/Android/LauncherManifest.xml to remove it and disable OS backup. The APK was finalized separately with Gradle using the exported Unity native code and the offline launcher override. Dependency timeouts required a local cache, and the final pass omitted release lint. See the testing report for the full packaging distinction, signing state, digests and remaining checks. Unity-generated transient changes to project settings and prefilter caches were archived in the entry backup. The intended gameplay and package settings remain under version control.

## Reproducible file history

The repository records complete per-file add, edit, move and delete lists. Run `git show --name-status 6c57ae1`, `git show --name-status d57f836` and `git show --name-status 20e5471`. Use `git log -1 -- AI_COORDINATION/reports/ASTRA_TESTING_STATUS.md` to identify the validation report commit. No previous history was rewritten. The historical coordination tree and backups remain local.

## Open work

Make the first physical Android run, check process interruption during writes, profile performance and touch controls, then deepen the districts, interactions and cast. Follow the roadmap for production art, sound and optional monetisation. The first chapter is a playable prototype. Production and device exit gates remain open.
