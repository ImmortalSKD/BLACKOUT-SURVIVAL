# BLACKOUT — Security Audit Log

> Version 0.1. Running record: each audit = date, scope, findings, disposition.
> Findings move to THREAT_MODEL.md as permanent model entries when they're structural.

## Audit 0 — 2026-12-14 — Initial (documentation milestone)

**Scope:** repository state, policies, no code exists yet.

| # | Finding | Severity | Disposition |
|---|---|---|---|
| 0.1 | Repository has no commits yet; remote `ImmortalSKD/BLACKOUT-SURVIVAL` is empty | Info | First commit will be docs + .gitignore; verify gitignore works with Unity-generated files at M0 |
| 0.2 | No secrets exist in repo (nothing to leak yet) | Pass | Keystore/admob policies already in place in SECURITY_POLICY.md §5 ahead of need |
| 0.3 | Save validation, resource clamps, reward path specified but **unimplemented** | Info | Implementation scheduled M2 (save/resources) and M5 (rewards); tests are exit criteria — tracked in DEVELOPMENT_ROADMAP.md |
| 0.4 | No third-party dependencies present | Pass | Dependency reason-log rule active in GAME_ARCHITECTURE.md §8 |
| 0.5 | Android manifest does not exist yet | Info | INTERNET permission deferred until AdMob milestone; manifest-in-diff review rule active (policy §8) |

**Result:** no blocking findings. Policies recorded before code exists — cheapest time to do it.

## Next scheduled audits

- **Audit 1 — at M0 exit:** Unity project created; check committed file list (no Library/Temp/logs leaked), package manifest matches §8, project settings don't embed credentials.
- **Audit 2 — at M2 exit:** save pipeline + resource service code review against policy §2/§3; negative tests present and red-without-fix.
- **Audit 3 — at M5:** AdMob integration review against policy §4 + THREAT_MODEL §3.3; manifest permission diff; test-ID default check.
- **Ongoing:** every new package → one-line reason + audit note.

## 2026-12-19 | Relay Ward implementation review

- Entry review found no tracked Library, Temp, log, keystore, key or environment files by filename. Manifest and package lock stayed unchanged. The graph of eight project and test assemblies passed a cycle and missing-project-reference check.
- The item store now rejects invalid IDs, negative capacity, capacity below occupancy and whole additions that cannot fit. Tests include integer overflow, invalid enum values, slot overflow and failed transfers. Stock levels change through ResourceService.
- Save tests cover canonical v1 payloads, CRC mismatch, absent keys, unsupported version, negative values, invalid floating point input, truncation, large files, recovery and preservation of the last valid backup. The reader has a 32 KiB limit. Player-facing saves use a separate location from editor batch runs. No ad or external reward path exists.
- Remaining verification includes Android process interruption during write, cross-platform replace semantics, malformed nested input robustness, OS backup behavior, an independent red-without-fix review and release signing. Release certification remains open.

### Android test package

The generated library requested INTERNET despite the offline game configuration. The launcher manifest removes that declaration and sets allowBackup false. Verified both on the assembled ARM64 APK. The only uses-permission entry was the package-specific receiver permission. The v2 signature verified using Android build-tools 36.0.0. Debug signing is suitable only for testing. Android release lint, a release keystore and a device interruption test remain outstanding.
