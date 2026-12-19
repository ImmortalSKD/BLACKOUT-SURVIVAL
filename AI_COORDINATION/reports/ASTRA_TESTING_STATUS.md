# BLACKOUT | validation record

Unity 6000.7.0f1. Run in C:/BLACKOUT/BLACKOUT. All evidence below is local under C:/BLACKOUT/AI_COORDINATION/reports/logs unless otherwise indicated. Generated logs are excluded from Git. The test code is in Assets/_Project/Tests. No prior agent verdict was counted as a fresh test.

|Pass|Observed result|Evidence|
|---|---|---|
|Entry compile|Exit 0, no C# compiler errors|astra-baseline.log|
|Entry EditMode|52 passed, 0 failed, 0 skipped|astra-initial.xml|
|First district EditMode|71 passed, 1 failed. The 22:00 raid removed food before the midnight check.|astra-domain.xml|
|Corrected district EditMode|73 passed, 0 failed, 0 skipped. Includes an isolated raid case.|astra-district.xml|
|Scene installation|Exit 0 after explicitly adding missing colliders. Saved the district, updated scenes and build order.|astra-scene.log|
|PlayMode|1 passed. Navigation, agent arrival, supplies, home, rest, upgrades, lights, reload, single bootstrap.|astra-journey.xml|
|Expanded PlayMode|1 passed. Same journey using UI click events for Routes, Depot, Shelter, Rest, Bunks, Generator, Power and Start.|astra-ui-journey.xml|
|Final EditMode|74 passed, 0 failed, 0 skipped. Three combinations of restart and aid choices.|verify-20261219-212356-EditMode.xml|
|Final PlayMode|1 passed. The journey now continues after the reload to recruit Ivo, build a radio, send fuel for Nila, enter the relay, broadcast the code and verify the saved ending.|verify-20261219-212356-PlayMode.xml|
|Windows x64 build|Succeeded, 113,771,190 bytes reported by Unity, zero build warnings.|astra-windows.log|
|Windows standalone startup|The built player logged None → Boot → MainMenu, then the isolated smoke process was stopped. Gameplay checks were in PlayMode.|astra-player.log|
|Windows distribution|212 ZIP entries, 42,405,560 bytes. All entries decompressed and passed CRC. SHA-256 ce9edbe4179cac4ad8dba578a189d9ac0693446759fe35fc8e6966ee7d1e5cd7.|BLACKOUT-Windows-x64.zip|
|Android ARM64 packaging|Gradle assembleRelease succeeded, 40,279,400 bytes, debug signing. APK v2 signature valid, zipalign -c -P 16 4 exit 0. All 423 ZIP entries passed CRC. SHA-256 90514fdedc0506d79178c1f43589d38b34de4370404220239159233bdfe44870.|astra-gradle-6.log and BLACKOUT-Android-ARM64.apk|

### Android build details

Unity prepared the ARM64 IL2CPP runtime and game data. The initial Unity batch was stopped during the Gradle dependency downloads after finding an unwanted permission in the first generated manifest. That batch is **not** a green Unity Android build. The delivered APK was assembled from a staging copy of its generated Gradle project using the corrected launcher manifest, Unity's JDK and Gradle 9.3.1, the same Android plugin 9.1.1 and verified cached dependencies. Several large remote transfers stalled. The missing artifacts were downloaded from Google's Android repository or Maven Central and compared with published checksums. The final Gradle pass ran offline with :launcher:assembleRelease -x lintVitalRelease. Android release lint was skipped and remains a release gate. Gradle issued deprecation warnings. No production key was used. The debug-signed test APK is also in BLACKOUT/Builds/Android/BLACKOUT.apk.

Package tools reported application com.immortalskd.blackout, version 0.1.0, minimum API 26, target 36 and arm64-v8a. Verified Unity, IL2CPP, Burst and game libraries plus Unity data. The packaged manifest has allowBackup false and only the application-scoped dynamic receiver permission. No INTERNET permission. No physical Android launch or touch test was possible.

PlayMode rendered Title, District, Routes, Board, Power and Outcome to BLACKOUT/Builds/Checks. Screenshots are 1280×720. The frame captures use an offscreen render target for the test. Buttons were dispatched via the Unity event system. Physical touch, sustained frame rate, the audio mix and hardware keyboard/mouse ergonomics were not measured. One Android device enumeration returned zero authorized devices.

EditMode covers stock and inventory notifications, rejection paths, stack packing and transfers, overflow, seeded searches, threshold events, blackout and battery behavior, a raid, timed recovery, the chapter decisions, three simulated days, reload, malformed input, backup fallback and preservation. There is no claim of a manual three-day soak or store-readiness. Unity also logged editor licensing token diagnostics and a package-internal Cinemachine HDRP sample reference. Build-warning counts refer to the build report.

## Reproduce

Run `Tools/Verify-Blackout.ps1` from PowerShell with the interactive editor closed to rerun both suites. Add -Windows or -Android to build after the suites pass. The script records dated logs and checks XML test counts. It was used for the final two test runs.

For individual invocations use the installed Unity.exe with the project closed and `-batchmode -projectPath C:/BLACKOUT/BLACKOUT`. Give each command its own absolute log path via `-logFile`. For EditMode add `-nographics -runTests -testPlatform EditMode -testResults <absolute-xml>`. For the journey use `-force-d3d11 -runTests -testPlatform PlayMode -testResults <absolute-xml>`. Do not add -quit to test runs. For Windows add `-quit -nographics -buildTarget Win64 -executeMethod Blackout.EditorTools.PlayerBuild.Windows`. For Android use `-quit -nographics -buildTarget Android -executeMethod Blackout.EditorTools.PlayerBuild.Android`. Players are written beneath BLACKOUT/Builds. Exclude Unity backup folders when distributing the Windows player.
