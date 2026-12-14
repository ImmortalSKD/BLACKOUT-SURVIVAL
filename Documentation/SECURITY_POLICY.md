# BLACKOUT — Security Policy

> Version 0.1. Scope rule: **only implement controls for systems that actually exist.** This document states the policy; THREAT_MODEL.md works the specific threats; SECURITY_AUDIT.md records findings over time.

## 1. Scope

BLACKOUT is an **offline-first single-player** game. There is no server in the current architecture.
The only planned network touchpoints are:

1. **Google AdMob** — rewarded advertisements (future, M5).
2. **Google Play licensing / Play Games** — optional cloud save (future, M6+).

Everything else (save files, economy, progression) lives entirely on device. That shapes the whole
policy: **we defend the integrity of the player's own experience, not a competitive leaderboard.**

Attitude to client tampering: single-player saves belong to the player. We validate saves to protect
against *corruption and obvious tampering crashing the game*, not to wage war against modders. We do
**not** sacrifice engineering time to anti-cheat theatrics for an offline game. Where a control is
cheap and structural (validation pipeline, sane clamps), we build it; where it would be an arms race,
we decline and note it here.

## 2. Save data policy

- All save files pass the **validation pipeline** before any value reaches game state:
  1. Version field present and known (or migratable).
  2. Schema check: required fields, correct types.
  3. Range checks: no negative resources, no NaN/Infinity, survivors ≤ roster cap, elapsed times ≥ 0.
  4. Checksum over payload; mismatch = corrupt → refuse load, keep `.bak`, offer new game.
- On write: write to temp file → flush → atomic rename. Keep exactly one `.bak` of the previous good save.
- Never trust values read from disk as "already validated" — the pipeline is the only entry point for state.

## 3. Economy & resource policy

- All resource mutations go through the `IResourceService` API — no direct field writes from UI or gameplay code.
- Service enforces: non-negative, non-NaN, capacity caps, integer amounts (no float drift on currency-like values).
- Reward grants (ad rewards, mission rewards) go through a single `GrantReward()` path that is logged and auditable.

## 4. Monetisation / AdMob policy (future — apply at M5, not before)

- AdMob App ID and any keys live in a **gitignored file** (`Assets/_Project/Config/secrets.json` or gradle properties) — never committed, never in source.
- The codebase ships with a **test ad unit ID** by default; production IDs injected only at build time via CI/local secrets.
- **Rewarded ad grants are validated before the reward is applied.** Two tiers, clearly distinguished:
  - **Now / offline (client-side only):** validate the AdMob `OnUserEarnedReward` callback strictly — correct ad unit ID, non-null `RewardItem`, reward event fires only after a completed show, no grant on load failure or early close. This defends against bugs and the app's own logic errors; **it cannot defend against a determined attacker**, because everything happens on a device the user controls. Accepted risk (THREAT_MODEL §4): until a backend exists, ad rewards are cosmetic boosts only.
  - **When a lightweight backend exists (server-verified):** redeem the ad through server-side verification (AdMob SSV / RTB callback or server receipt check) before the grant reaches the economy. Client callback alone is then never sufficient for a grant.
- No grant path exposed through any exported Android component.
- No **client-trusted purchase status**: if IAP is ever added, entitlements are verified server-side (Play Developer API) before granting. This policy line exists now so it is never skipped later.
- No personalized ads for a game with no age gate, until legal review says otherwise.
- Third-party SDKs are added only through the package manifest with a written reason (GAME_ARCHITECTURE.md §8) and a licence check; each SDK's data-collection disclosure is reviewed before integration.

## 5. Secrets & credentials policy

- **Nothing secret is ever committed.** This includes keystore files (`*.jks`, `*.keystore`), API keys, signing passwords, service-account JSONs.
- `.gitignore` blocks these patterns; a pre-commit review habit covers the rest.
- If a secret ever lands in history: rotate the credential immediately, then rewrite history (filter-repo) — in that order.
- Release signing is done with a keystore stored **outside the repository** with its own backup (Backups/ is local-only, never pushed).

## 6. Third-party dependency policy

- Every package added to `Packages/manifest.json` needs a one-line reason in GAME_ARCHITECTURE.md §8.
- Audit at each milestone: Unity + URP patch updates reviewed for CVEs; AdMob SDK updated on integration and checked against its release notes before each store submission.
- No ad-hoc DLLs from the internet without source or a well-known provenance.
- Blender files pass through FBX export; no scripts embedded in asset files are executed by Unity.

## 7. Automated testing policy

- The validation pipeline, resource clamps, and reward-grant path **must** have EditMode tests before the systems that use them ship (M2 exit criterion).
- Tests run on every milestone branch; a red test blocks merge.
- Negative tests are first-class: corrupt JSON, negative resources, NaN, truncated files, wrong version.

## 8. Android-specific policy

- `AndroidManifest.xml` additions are reviewed in diff (malware-style permission creep).
- Minimum permissions: no INTERNET permission until AdMob milestone adds it, reviewed then.
- Debug builds: `Application.debug`-style flags (cheat menus, debug HUD) are compiled out of release via conditional compilation (`#if UNITY_EDITOR || DEBUG_TOOLS`), never shipped in release.
- `android:allowBackup="false"` for the app to avoid stale save restoration conflicts with our `.bak` scheme (reviewed when Android settings are configured in M5).

## 9. Incident response (what we'd do)

| Trigger | Response |
|---|---|
| Secret committed | Rotate credential → rewrite history → post-mortem note in SECURITY_AUDIT.md |
| Save-corruption bug report | Reproduce → fix validator → add regression test → release patch |
| AdMob ToS / reward manipulation report | Disable ad feature flag → investigate → fix before re-enable |
| Malicious dependency found | Remove, pin known-good version, audit for data exfiltration in diff |

## 10. Non-goals

- Anti-cheat / obfuscation / integrity attestation for the offline game (documented decision: not worth it for a single-player experience; revisit only if cloud leaderboards or IAP arrive).
- Server infrastructure. None exists; none is planned before M5's ad validation.
- User data collection. The game collects nothing; keep it that way until a feature genuinely requires it.
