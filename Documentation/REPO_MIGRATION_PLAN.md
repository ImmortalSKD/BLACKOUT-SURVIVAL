# BLACKOUT — Repository Migration Plan (Option 1c)

> **Status: PLANNED — NOT EXECUTED.** Direction approved by the project owner (2026-12-15):
> consolidate into a single Git repository while keeping the Unity project in its existing
> `BLACKOUT/` subfolder. This document is the exact plan for that migration. It runs only on
> explicit final approval. All facts below were verified against the working tree on 2026-12-15.

---

## 1. Current complete directory tree (both repository roots)

```
C:\BLACKOUT\                          ← OUTER repo root
│   .git\                             ← OUTER git directory
│   .gitignore                        (tracked — written for "Unity at repo root", now stale)
│   CLAUDE.md                         (tracked)
│   README.md                         (tracked)
│   Documentation\                    (tracked — GAME_ARCHITECTURE, GAME_DESIGN,
│   │                                    DEVELOPMENT_ROADMAP, SECURITY_POLICY,
│   │                                    SECURITY_AUDIT, THREAT_MODEL, REPO_MIGRATION_PLAN)
│   Backups\.gitkeep                  (tracked)
│   Tools\                            (empty, untracked — nothing to migrate)
│
└── BLACKOUT\                         ← INNER repo root  =  the Unity project
    │   .git\                         ← INNER git directory
    │   .gitignore                    (tracked — Unity template, synced 2026-07-02)
    │   .gitattributes                (tracked — Unity template with LFS rules)
    │   .vscode\                      (UNTRACKED — 3 files; NOT ignored by inner .gitignore)
    │   Assets\
    │   │   InputSystem_Actions.inputactions (+ .meta)
    │   │   Readme.asset (+ .meta)                      ← template cruft, deletion approved separately
    │   │   Scenes\SampleScene.unity (+ .meta)
    │   │   Settings\ (Mobile/PC RP assets, renderers, volume profiles,
    │   │              URP global settings, Build Profiles\Android™.asset)
    │   │   TutorialInfo\ (Readme.cs, ReadmeEditor.cs, StyleSheets, Icons)  ← template cruft
    │   │   _Project\ (new — Scripts/16 modules, Art, Data, Prefabs, Scenes, Tests, Editor)
    │   Packages\ (manifest.json, packages-lock.json)
    │   ProjectSettings\ (31 files)
    │   Library\, Temp\, Logs\, UserSettings\           (ignored by inner .gitignore)
```

Untracked-file census (verified with `git ls-files --others --exclude-standard`):
- Outer repo: `BLACKOUT/` collapsed to one entry (77 non-ignored files inside it under inner rules).
- Inner repo: `.vscode/` (3), `Assets/` (58), `Packages/` (2), `ProjectSettings/` (31) — **77 files** total awaiting their first real commit.

## 2. Which `.git` directory belongs to which repository

| Path | Repository | Evidence |
|---|---|---|
| `C:\BLACKOUT\.git` | Outer (docs/process) | `git rev-parse --show-toplevel` → `C:/BLACKOUT`; tracks the 10 documentation files |
| `C:\BLACKOUT\BLACKOUT\.git` | Inner (Unity project) | `git rev-parse --show-toplevel` → `C:/BLACKOUT/BLACKOUT`; tracks only `.gitignore` + `.gitattributes` |

Both were created independently: the outer by our commit procedure (2026-12-14), the inner by
Unity Hub's "initialize repository" option at project creation.

## 3. Current GitHub remotes

| Repository | Remote URL | State on GitHub |
|---|---|---|
| Outer | `https://github.com/ImmortalSKD/BLACKOUT-SURVIVAL.git` (origin) | `origin/main` = `17385b9` — pushed |
| Inner | `https://github.com/ImmortalSKD/BLACKOUT.git` (origin) | `origin/main` = `bf3308d` "Initial check-in" (2026-12-14) — pushed |

## 4. Which repository contains the Unity project

**The inner repository** (`C:\BLACKOUT\BLACKOUT`, remote `BLACKOUT.git`) contains the Unity
project — `Assets/`, `Packages/`, `ProjectSettings/`, `Library/`. The outer repository contains
only documentation and project instructions. The Unity project's 77 working files are committed
in **neither** repository yet.

## 5. Proposed final directory tree (option 1c)

```
C:\BLACKOUT\                          ← SINGLE repo root (outer repo retained)
│   .git\                             ← OUTER git directory (kept — history preserved)
│   .gitattributes                    ← MOVED here from BLACKOUT\ (macros require top level)
│   .gitignore                        (outer, unchanged — nested BLACKOUT\.gitignore stays too)
│   CLAUDE.md, README.md
│   Documentation\                    (all docs, incl. this plan)
│   Backups\, Tools\
│
└── BLACKOUT\                         ← Unity project, unchanged location; .git\ REMOVED
    │   .gitignore                    (kept nested — its rules stay correctly scoped)
    │   .vscode\                      (ignored — outer rule `.vscode/` now applies)
    │   Assets\ (+ _Project\ tree)
    │   Packages\, ProjectSettings\
    │   Library\, Temp\, ...          (ignored — outer rules already match these unanchored)
```

Single remote after migration: `BLACKOUT-SURVIVAL.git` (see §7). One nested `.gitignore` plus
the root one is standard Git and needs no merge; the inner file's anchored patterns
(`/[Ll]ibrary/` etc.) stay correct because the file does not move.

## 6. What is moved, retained, removed

| Item | Action | Notes |
|---|---|---|
| Outer tracked files (10 docs) + history | **Retained, untouched** | `C:\BLACKOUT\.git` is the surviving history |
| All Unity working files (Assets, Packages, ProjectSettings, nested .gitignore) | **Retained, no file moves** | No GUID/meta churn; Unity never notices except `.gitattributes` leaving its root |
| `BLACKOUT\.gitattributes` | **Moved** to `C:\BLACKOUT\.gitattributes` | Required: the file's `[attr]lfs` / `[attr]unity-yaml` **macros only work in a top-level .gitattributes**. After the move, two anchored paths need updating: `Assets/Plugins/**` → `BLACKOUT/Assets/Plugins/**` and `Packages/packages-lock.json` → `BLACKOUT/Packages/packages-lock.json`. All other patterns are unanchored and match the subtree as-is |
| `C:\BLACKOUT\BLACKOUT\.git\` | **Removed** (the only deletion) | Deletes the inner repo's local history from disk. Its 1 commit holds only the two template config files being re-added at root — nothing else. The copy on GitHub (`BLACKOUT.git`) is untouched by this and remains as the archive |
| Inner history (`bf3308d`) | **Not grafted** into the surviving repo | See §7 for the (not recommended) graft alternative |
| Git LFS objects | **None exist** | Inner repo has committed no binaries; no LFS migration needed |

## 7. Can history and remotes be preserved?

**Outer history: fully preserved.** The migration keeps `C:\BLACKOUT\.git` in place — no
rebase, no filter, **no force-push**. The first post-migration commit simply adds the Unity
files on top of the existing linear history.

**Inner history: preserved on GitHub only.** It is one commit (`bf3308d`) containing two
template config files. Grafting it via `git subtree add` is possible but conflicts with the
files already being on disk and buys nothing — recommended to let `bf3308d` live on as the
archived `BLACKOUT.git` repository. If it must be grafted, that is a separate, riskier
procedure to design later.

**Remotes: exactly one survives.** Recommendation: the single repo keeps
`BLACKOUT-SURVIVAL.git` as `origin` (it carries the real history). The `BLACKOUT.git`
repository on GitHub becomes an archive to delete or rename at the owner's discretion — that
is a GitHub web action only the owner can perform.

## 8. Risks and mitigations

| # | Risk | Mitigation |
|---|---|---|
| 1 | **Nested-repo gitlink**: running `git add BLACKOUT/` from the outer repo *before* the inner `.git` is removed records a broken submodule entry (no `.gitmodules`) | Hard order: remove inner `.git` **first**, add files **after**. Never `git add .` in the outer repo before migration |
| 2 | Unity-generated folders (`Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Obj/`) getting committed | Outer `.gitignore` rules are unanchored and already match under `BLACKOUT/` (verified: outer rules also cover `*.csproj`, `*.sln`, `*.apk`, `Backups/`); nested `.gitignore` additionally applies. Verify with `git check-ignore` post-migration |
| 3 | `.vscode/` (3 files) committed by mistake | Outer rule `.vscode/` (line 24) verified to match `BLACKOUT/.vscode/settings.json` via `git check-ignore`. Post-migration they are ignored automatically |
| 4 | Broken LFS attributes after moving `.gitattributes` | Move is required for macros to work; update the two anchored paths (§6). Run `git lfs install` once (LFS 3.7.0 already installed) and `git lfs ls-files` after adding binaries |
| 5 | GitHub LFS quota (1 GB storage / 1 GB-month bandwidth free tier) | The attributes route all art/audio/models through LFS. Fine at current scale; revisit when art volume grows (see GAME_ARCHITECTURE.md §9 texture budgets) |
| 6 | Unity editor open during migration | Close the editor first. Unity does not own `.git`, but Package Manager resolve and meta generation can touch files mid-operation |
| 7 | Stale doc statements after migration | CLAUDE.md "Repository root IS the Unity project root" is already superseded by the approved-1c wording; after migration the layout section is updated to single-repo phrasing (checklist step 9) |
| 8 | Accidental commit of the migration itself before approval | This plan exists as a document; no command from §9 runs until the owner approves |

## 9. Execution checklist — exact commands (runs only on final approval)

All commands run from `C:\BLACKOUT` unless noted. Every command is additive or reversible
except step 3 — the migration's only destructive command (table below).

```bash
# 0. OWNER: close the Unity editor (no Unity.exe in Task Manager).

# 1. Safety: local tag + offline backup of the inner repo's history
git tag pre-repo-migration
git -C BLACKOUT bundle create ../Backups/blackout-inner-history.bundle --all

# 2. Move .gitattributes to repo root (its [attr] macros only work at top level)
mv BLACKOUT/.gitattributes .gitattributes
#    then fix the two anchored paths inside it:
#      Assets/Plugins/**           -> BLACKOUT/Assets/Plugins/**
#      Packages/packages-lock.json -> BLACKOUT/Packages/packages-lock.json

# 3. THE DESTRUCTIVE STEP — remove the inner repository's git data
rm -rf BLACKOUT/.git

# 4. Register LFS filters (idempotent) + one-time unityyamlmerge driver registration
git lfs install

# 5. Verify BEFORE staging (catches ordering mistakes cheaply)
git check-ignore -v BLACKOUT/Library/anything BLACKOUT/.vscode/settings.json
git ls-files --others --exclude-standard -- BLACKOUT/ | head   # individual files now, not one 'BLACKOUT/' entry

# 6. Stage and commit the consolidation
git add .gitattributes BLACKOUT/
git ls-files --stage | grep ^160000    # must print NOTHING (gitlink check)
git commit -m "chore: consolidate Unity project into a single repository (option 1c)"

# 7. Stage and commit the documentation describing the new layout
#    (CLAUDE.md tense fix to "migrated", outer .gitignore stale header comment)
git add CLAUDE.md Documentation/ .gitignore
git commit -m "docs: single-repo layout, package pins, migration plan"

# 8. Run the §10 verification list
```

9. **OWNER (GitHub web):** Settings → Danger Zone → **Archive this repository** on
   `ImmortalSKD/BLACKOUT.git` (archive, not delete — see table).
10. **OWNER:** reopen Unity; confirm the project loads, Cinemachine 3.1.8 + AI Navigation
    2.0.17 still resolve, Console clean.

**Never run:** `git push` (commits and the tag stay local until the owner approves pushing);
`git reset --hard`; any history filter/rewrite; `git add BLACKOUT/` **before** step 3 (the
gitlink hazard, §8.1).

| Command | Destructive? | Effect | Recovery |
|---|---|---|---|
| `rm -rf BLACKOUT/.git` (step 3) | **Yes — the only one** | Deletes the inner repo's object database (1 commit `bf3308d` = two template config files), refs, and config incl. the `BLACKOUT.git` remote link. **Working files under `BLACKOUT/` are untouched.** | Full: `bf3308d` is on GitHub and in the step-1 bundle in `Backups/` |
| `git tag pre-repo-migration` | No | Local marker only | `git tag -d` |
| `bundle create` | No | Writes one file into gitignored `Backups/` (verified rule, outer line 93) | delete the file |
| `mv BLACKOUT/.gitattributes` | No | Relocates one text file, content preserved | move back |
| `git lfs install` | No (side effect) | Adds `filter.lfs.*` to the **global** git config; idempotent | `git lfs uninstall` |
| `git add` + 2 commits | No | Ordinary forward history | `git revert` |
| GitHub **Archive** (recommended) | No | Read-only flag on `BLACKOUT.git`; history, issues, stars preserved; unarchive is possible | Settings → unarchive |
| GitHub **Delete** (not recommended) | **Yes** | Irreversibly removes the remote incl. issues/stars | none |

## 10. Post-migration verification

```
cd C:\BLACKOUT\BLACKOUT && git rev-parse --show-toplevel   # → C:/BLACKOUT (single root)
git ls-files BLACKOUT/ | wc -l                             # ≥ 77 (Unity files now tracked)
git check-ignore -v BLACKOUT/Library/anything              # ignored
git check-ignore -v BLACKOUT/.vscode/settings.json         # ignored
git log --oneline                                          # linear: docs history + consolidation commit
git status --short                                         # clean after first Unity content commit
```

Unity-side: project opens without import prompts beyond the normal re-focus; Package Manager
shows Cinemachine 3.1.8 + AI Navigation 2.0.17; Console free of errors.

## 11. Migration notes (verified 2026-12-15, pre-approval)

- **No gitlink is possible by construction:** a mode-160000 entry is recorded only when the
  path being added still contains a `.git` directory. Step 3 precedes step 6's `git add`, so
  `BLACKOUT/` enters the index as ordinary files. The `git ls-files --stage | grep ^160000`
  check in step 6 is the belt-and-braces confirmation; if a gitlink ever appeared (only
  possible by violating the order), the fix before committing is `git rm --cached BLACKOUT`.
- **Ignore rules (verified with `git check-ignore` against the current tree):** the *nested*
  `BLACKOUT/.gitignore` already applies to the subtree and keeps doing so after migration —
  `/[Ll]ibrary/`, `/[Tt]emp/`, `/[Oo]bj/`, `/[Ll]ogs/`, `/[Uu]ser[Ss]ettings/` all match
  (inner lines 17–23). The outer rules add coverage for `.vscode/` (outer line 24, verified
  against `BLACKOUT/.vscode/settings.json`) and `Backups/*` (outer line 93). Double coverage
  is standard Git behaviour; nothing needs merging.
- **LFS:** LFS 3.7.0 installed. The move to root is what *activates* tracking — `[attr]`
  macros in a non-top-level `.gitattributes` are ignored. No binaries are committed yet, so
  nothing enters LFS at migration time; `git lfs ls-files` fills as art lands. Watch the
  free-tier quota (1 GB storage / 1 GB-month bandwidth) when art arrives (§8.5).
- **unityyamlmerge driver:** the attributes name `unityyamlmerge` as the merge driver for
  `.unity`/`.prefab`/`.asset`, but the driver needs one-time global registration pointing at
  `<editor>/Data/Tools/UnityYAMLMerge` (Unity "Smart Merge" docs; editor path known:
  6000.7.0f1). Until then git falls back to plain text merges for those files — configure
  during step 4.
