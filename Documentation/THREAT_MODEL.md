# BLACKOUT — Threat Model

> Version 0.1. Companion to SECURITY_POLICY.md. Method: stride-lite per system that exists or is
> concretely planned. Revisit at each milestone that adds a network or persistence surface.

## 1. Assets worth protecting

| Asset | Why it matters | Current exposure |
|---|---|---|
| Player save file | Hours of progress; corruption = trust-destroying | On-device, unencrypted JSON (planned) |
| Release keystore | Compromise = someone else can ship updates as BLACKOUT | Local only, gitignored |
| AdMob account/IDs | Fraudulent use drains account; hijacked IDs show wrong ads | Not yet created |
| Game's store reputation | Crashy/tampered builds tank reviews | n/a pre-launch |
| Player privacy | No data collected — keeping it that way is an asset | Nothing collected |

## 2. Actors

- **The player** (curious/tampering): edits save JSON, runs mod menus. *Not an enemy* — offline game; we prevent crashes, not curiosity.
- **A malicious app on the same device**: reads/writes external storage if we ever used it (we won't — persistentDataPath is app-private).
- **A fraudulent reward claimant**: tries to extract ad rewards without watching ads. Relevant only after M5.
- **An attacker who steals the keystore**: ships malware-signed updates. Protect by keeping keystore offline, strong password, separate backup.
- **Supply chain**: compromised Unity package / AdMob SDK / asset from internet.

## 3. Threats by system (STRIDE-lite)

### 3.1 Save/load system (exists from M2)
| Threat | Effect | Control (per policy §2) |
|---|---|---|
| Tampering — S>Spoofing: values edited to 999999 fuel | Player-only benefit; offline game | Accept (documented non-goal); validator still clamps to schema so edited values can't crash sim |
| Corruption — T>Tampering / partial write | Crash on load, lost progress | Atomic write + checksum + `.bak` |
| E>Repudiation — n/a (no server) | — | — |
| I>Info disclosure — save contains nothing personal | — | Save contains game state only; never names/IDs of the user |
| D>DoS — huge/malformed file | Hang/crash on load | Size cap on load (e.g. 10 MB), parse in try/catch, fail safe to new-game prompt |
| E>Elevation — none possible (no code exec from data) | — | JSON parsed as data only; never deserialised into types with side effects |

### 3.2 Resource/economy system (from M2)
| Threat | Effect | Control |
|---|---|---|
| Integer underflow/overflow via bugs | Negative fuel breaks economy | Single mutation API with clamps (policy §3); integer types |
| NaN via bad division | Sim freezes, save poisoned | Validator rejects NaN/Inf; division sites assert denominators |
| Reward double-grant | Economy inflation | `GrantReward()` idempotent per reward-id for ad rewards (M5) |

### 3.3 AdMob / rewarded ads (from M5 — written now, applied then)
| Threat | Effect | Control |
|---|---|---|
| Reward without watching (callback spoof / replay) | Free economy currency; harms ad revenue, not players | **Offline tier:** strict client-callback validation (correct ad unit ID, non-null RewardItem, no grant on fail/close) — stops logic bugs, *not* a determined attacker; documented accepted risk until a backend exists. **Backend tier:** server-side verification (SSV/receipt check) required before grant. Grant path internal-only (not exported) |
| Client claims "paid/watched" status we can't verify | Invalid grants | Never trust client-side payment status — entitlements verified against Play Developer API server-side if IAP ever ships (policy §4) |
| Ad SDK data collection beyond disclosure | Privacy/Play policy violation | Review SDK data disclosures at integration; no personalised ads without age gate (policy §4) |
| Test ad units shipped to production | Policy violation, lost revenue | Production IDs injected at build time from gitignored secrets; test IDs are the committed default |

### 3.4 Secrets & signing (exists now in policy form)
| Threat | Effect | Control |
|---|---|---|
| Keystore committed to git | Permanent signing compromise | Gitignore patterns; keystore lives outside repo; if it ever lands: rotate + rewrite history (policy §5) |
| Secrets in build logs | Key leakage | CI secrets masked; local builds print nothing sensitive |
| Decompilation reveals secrets | — | By design: no secrets in client binary at all; ad IDs are public identifiers anyway |

### 3.5 Supply chain (ongoing)
| Threat | Effect | Control |
|---|---|---|
| Compromised third-party package | Code exec in app, data theft | Manifest additions need written reason (arch §8); provenance check for any DLL; milestone dependency audit |
| Malicious asset (mesh/texture with embedded scripts) | Editor-side code exec | Assets from known sources only; review importer warnings; Unity doesn't execute scripts embedded in media, but editor *importer scripts* from asset packs are reviewed before import |

### 3.6 Android platform (from first device build)
| Threat | Effect | Control |
|---|---|---|
| Permission creep via SDK updates | Play rejection, user distrust | Manifest reviewed in diff every time (policy §8) |
| Backup-based save tampering across installs | Minor (offline game) | `allowBackup=false` (policy §8) |
| Debug surface in release build | Cheat menu exposure | Conditional compilation; debug assemblies stripped from release |

## 4. Residual risks accepted

Documented decisions to accept, not fix:

1. **Offline save editing is allowed.** Single-player game; validation exists to prevent crashes and impossible states, not to stop modders.
2. **No client hardening** (obfuscation, root detection, Play Integrity) until any competitive/server-trusted feature exists.
3. **AdMob grants are client-callback-validated only** until a lightweight backend exists. Client-side callback validation cannot stop a determined attacker (everything runs on their device); it stops logic bugs. Accepted because rewards are cosmetic boosts, not purchases; re-visit the moment ad rewards touch anything of value or IAP arrives.
4. **No encryption of saves** — obscurity adds failure modes (lost keys = lost saves) without real security for offline play.

## 5. Review cadence

- Re-read this model whenever: a package is added, AdMob work starts (M5), any networked feature is proposed, or save schema changes.
- Findings from reviews are recorded in SECURITY_AUDIT.md with date and disposition.
