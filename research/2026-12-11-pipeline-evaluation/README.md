# SFM Toolkit Real-World Pipeline Evaluation (ArcCreate 1.2.68)

## Questions

1. **Toolkit suitability**: How well does the SFM toolkit work end-to-end on a fresh, non-trivial Windows x64 IL2CPP Unity game (`ArcCreate 1.2.68`, Unity `2022.3.62f3`) starting from a clean template clone?
2. **Effort and time accounting**: What are the actual wall-clock durations, agent iterations/compute costs, and human operator interventions/time for each major pipeline stage (from game baseline acquisition to standalone Unity rebuild and runtime BepInEx mod)?
3. **Reusable agent skills**: What stage-scoped skills (`.agents/skills/`) are needed so a fresh operator can start with *"help me run the pipeline for `<game url/path>`"* and reach completion smoothly?

## Target Baseline & Scope

- **Game**: `ArcCreate` `1.2.68` (production Windows x64 IL2CPP release, Unity `2022.3.62f3`).
- **Source**: Private GitHub release `mixa3607/SFM-Demo-ArcCreate` tag `baseline-1.2.68` (`ArcCreate-1.2.68-StandaloneWindows64-IL2CPP.zip`, 64.42 MiB, SHA-256 `e8a8f804f15784f6035843657e726e9099a2e88b4b11f19d3c2881c5978510ae`).
- **Boundary**: Strictly clean-room (`AGENTS.md`); no upstream `Arcthesia/ArcCreate` sources are ever read or referenced.
- **Target end-state**: Full pipeline from Stage 0 onboarding through Stage 1 static extraction, Stage 2 source recovery/polish/lower, Hard-Lock #2 Unity handoff, Stage 3 standalone Unity rebuild, and at least one live runtime BepInEx mod + profile.

## Measurement Method

For each stage we record:
- **Start / End (ISO-8601 local time)** and **Wall-clock duration** (split into active execution vs. wait/build time where notable).
- **Agent effort**: orchestrator turns/tool calls, batch worker runs (`opencode` steps, concurrency, model, retries, reported token/cost usage if available).
- **Operator effort**: number of interventions, type (approval, secret/config setup, GUI/visual check, decision), and estimated human time.
- **Evidence**: exact commands, exit codes, and output counts.

## Stage Log

| Stage | Status | Start | End | Wall-Clock | Agent Effort | Operator Effort | Key Artifacts / Gate |
| --- | --- | --- | --- | --- | --- | --- | --- |
| **Stage 0 — Baseline & Vendor Setup** | `done (except game.local.yaml)` | `2026-12-11T20:24:32+05:00` | `2026-12-11T20:27:42+05:00` | `3m 10s` (active) | 1 orchestrator turn, ~15 tool calls, $0 external API | 1 decision (`fetch.sh` + `.gitignore` vs LFS), ~1 min | `original/fetch.sh`, `original/manifest.json` (69 files / 183 MB), `game.yaml`, 5 core `vendor/*` installed |
| **Stage 1a — Binary & Code Extraction** | `done` | `2026-12-11T20:34:59+05:00` | `2026-12-11T20:56:13+05:00` | `21m 14s` (dominated by `ida-db` `18m 29s`) | 3 orchestrator turns, 4 script fixes (`Assembly-CSharp` -> `UnityEngine.CoreModule`), $0 external API | 2 decisions (`UnityEngine.CoreModule` smoke checks; keep `Sfm.Tools` unchanged) + 1 interactive `game.local.yaml` questionnaire (`2m 17s`) | `il2cpp.sqlite` (11,651 types), `GameAssembly.dll.i64` (903 MiB), `cpp2il` (26,607/26,607 methods), `decompiled-cs` (655 first-party `.cs`) |
| **Stage 1b — Independent Extracts** | `done` (overlapped with 1a) | `2026-12-11T20:35:09+05:00` | `2026-12-11T20:43:52+05:00` | `42s` compute (`BepInEx` 8s + `unity-assets` 8s + `bepinex-libs` 26s; 1m45s lost to F04 before NTFS fix) | Included in Stage 1a | 1 critical alarm (F04: `profiles.localDir` on NTFS mandatory) | `unity-assets.sqlite` (902 assets, 122 shaders), `bepinex-libs` (112 interop + 32 core DLLs) |
| **Stage 2 — Source Loop** | `pending` | — | — | — | — | — | `reconstructed-cs`, `polished-cs`, `lowered-cs` |
| **Hard-Lock #2 — Unity Handoff** | `pending` | — | — | — | — | — | Freeze tag, `unity-project/sources` |
| **Stage 3a — Unity Project Recovery** | `pending` | — | — | — | — | — | Shaders, assets, scenes, Windows x64 build |
| **Stage 3b — Runtime Mods & Profiles** | `pending` | — | — | — | — | — | Live BepInEx mod + layered profile |

## Observations & Toolkit Friction Log

Observations are recorded separately from hypotheses and recommendations.

### F01 — `original/files/` storage model assumes Git LFS commit only (Stage 0)
- **Observation**: `docs/setup.md`, `original/README.md`, and `.gitattributes` assume `original/files/` is committed directly into Git LFS. When a game baseline already has a reliable, version-pinned download source (such as a GitHub Release asset with a SHA-256 digest), committing 65+ MiB of unpacked game files into Git LFS duplicates storage and triggers the >50 MB commit gate.
- **Evidence**: `ArcCreate-1.2.68-StandaloneWindows64-IL2CPP.zip` is 64.42 MiB on GitHub Releases (`baseline-1.2.68`); `.gitignore` has no rule for `/original/files/`, and `original/` has no `fetch.sh` convention.
- **Resolution in this run**: Added `original/fetch.sh` (pinned to release tag + archive SHA-256) and gitignored `/original/files/` while still committing `original/manifest.json` so `./original/check.sh` remains the immutable baseline verifier.
- **Skill / Toolkit takeaway**: `sfm-stage0-onboarding` should explicitly support both baseline acquisition modes: (a) reproducible `original/fetch.sh` + gitignored `original/files/` when a pinned URL/release exists, and (b) Git LFS tracking when the operator provides only a local directory/archive.

### F02 — `tools/doctor.sh` reports missing Unity Editor before `game.yaml` is customized (Stage 0)
- **Observation**: Initial `./tools/doctor.sh` warned that Unity `2022.3.0f1` was missing (because `game.yaml` still had the template version). After setting `game.unityVersion: "2022.3.62f3"`, `doctor.sh` resolved `/mnt/d/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe` cleanly.
- **Evidence**: Second `./tools/doctor.sh` run exited `0` with `[OK] Unity Editor 2022.3.62f3`.
- **Minor note**: Running `./tools/win-ps.sh 'Get-ChildItem "C:\...", "D:\..." -ErrorAction SilentlyContinue | Select-Object FullName; exit 0'` produced empty stdout even though `D:\Program Files\Unity\Hub\Editor\2022.3.62f3` exists; worth checking why `win-ps.sh` / PowerShell returned empty when the first path in an array did not exist (low priority).

### F03 — All 4 Stage 1 extraction recipes hardcode `Assembly-CSharp.dll` (Stage 0 static audit → blocks Stage 1)
- **Observation**: `ArcCreate` uses modular `.asmdef` user assemblies (`ArcCreate.Compose.dll`, `ArcCreate.Gameplay.dll`, `ArcCreate.ChartFormat.dll`, `ArcCreate.Data.dll`, `ArcCreate.Storage.dll`, `ArcCreate.Utility.dll`, `ArcCreate.Settings.dll`, `ArcCreate.Remote.Common.dll`, `SceneTransition.dll`, `Assembly-CSharp-firstpass.dll`) and has **no** `Assembly-CSharp.dll`.
- **Evidence**: `original/files/ArcCreate_Data/ScriptingAssemblies.json` lists 110 assemblies and does not contain `Assembly-CSharp.dll`. Meanwhile, four Stage 1 scripts hardcode smoke checks for `Assembly-CSharp.dll`:
  - `extracted/il2cpp-metadata/extract.sh:32` (`DummyDll/Assembly-CSharp.dll`)
  - `extracted/cpp2il/extract.sh:43` (`test -s "$work/data/Assembly-CSharp.dll"`)
  - `extracted/bepinex-libs/extract.sh:107` (`test -s "$work/data/interop/Assembly-CSharp.dll"`)
  - `extracted/decompiled-cs/extract.sh:18,19,64,65` (`Assembly-CSharp.dll` and `Assembly-CSharp.csproj`)
- **Impact**: Stage 1 cannot complete on any pure-`.asmdef` Unity game without generalizing these smoke checks (e.g., checking a non-empty set of extracted assemblies / `mscorlib.dll` / `UnityEngine.CoreModule.dll` or reading a target assembly from `config/reconstruct.yaml`).
- **Positive note**: Stage 2 tools (`Sfm.Tools`, `class-reconstruct`, `class-polish`, `mcp-reconstruct`) already accept `--assembly` / `config/reconstruct.yaml` `userAssemblies`, though several default strings and `extracted/reconstructed-cs/extract.sh` still give `Assembly-CSharp` special-case handling (to be verified in Stage 2).

### F04 — Launching profiles / `bepinex-libs` without `profiles.localDir` on Windows NTFS silently breaks BepInEx (Stage 1b)
- **Observation**: `docs/setup.md` marked `profiles.localDir` as optional, and `Sfm.Tools profile run` / `extracted/bepinex-libs/extract.sh` fell back to `<profile>/.run` on WSL `ext4` when `game.local.yaml` was absent. Launching `ArcCreate.exe` from `\\wsl.localhost\...` started the game (`PID=5184`), but Doorstop/BepInEx failed silently (neither `BepInEx/LogOutput.log` nor `BepInEx/interop/` was created), hanging `bepinex-libs/extract.sh` until its 300s timeout.
- **Evidence**: After 1m45s of running `extracted/bepinex-libs/extract.sh` without `game.local.yaml`, `extracted/bepinex-libs/.extract.0QM2Wz/profile/.run/BepInEx/` contained only `core/`. Operator caught the issue and confirmed from prior experience that `profiles.localDir` on NTFS is mandatory.
- **Resolution in this run**:
  - Updated `tools/doctor.sh` to enforce filesystem locality: repo must live on WSL Linux FS (not `/mnt/<drive>/...`), `profiles.localDir` must be configured on Windows NTFS (`/mnt/<drive>/...`), and `unityProject.localDir` must be on Windows NTFS (`/mnt/<drive>/...`).
  - Added an explicit NTFS preflight check in `extracted/bepinex-libs/extract.sh` (kept `Sfm.Tools` code unchanged per operator preference; worth considering a toolkit-level guard later).
  - Updated `docs/setup.md`, `tools/Sfm.Tools/docs/profile.md`, and `sfm-stage0-onboarding` to treat `profiles.localDir` on NTFS as required before Stage 1b.

### F05 — `extracted/ida-db/output/GameAssembly.dll.i64` is 903 MiB and tracked in Git LFS by default (Stage 1a)
- **Observation**: Unlike every other `extracted/*/output/` directory (which ignores `/output/`), `extracted/ida-db/.gitignore` ignores only `/output/*.bak` so `GameAssembly.dll.i64` (903 MiB for ArcCreate) is tracked directly in Git LFS, and `bepinex-libs` defines a ~65 MiB `output.tar` LFS archive in `config/lfs.yaml`.
- **Evidence**: `ls -lh extracted/ida-db/output/` shows `GameAssembly.dll.i64` = `903M`; `du -sh extracted/bepinex-libs/output` = `64.8 MiB`. Both are deterministically reproducible locally (`ida-db` in `18m 29s`, `bepinex-libs` in `26s`) from the pinned baseline.
- **Toolkit takeaway**: For large games, committing ~1 GB of reproducible Stage 1 outputs to Git LFS can exhaust GitHub LFS quotas; operator confirmation (commit to LFS vs. gitignore locally) should be an explicit gate at the end of Stage 1.

### F06 — Interactive `game.local.yaml` onboarding is needed right after baseline detection (Stage 0/1 UX)
- **Observation**: Leaving `game.local.yaml` as a manual "copy from example" instruction caused Stage 1b (`bepinex-libs`) to run before `profiles.localDir` was set, directly triggering F04.
- **Resolution in this run**: Ran an interactive 4-question setup prompt (`ask_question`, `2m 17s` operator time) inspecting available NTFS drives (`df -h /mnt/[a-z]`), generating `game.local.yaml` with `sk-replace-me` secret placeholders, and immediately recorded this interview flow in `sfm-stage0-onboarding`.

## Stage Notes

### Stage 0 — Baseline & Vendor Setup
- Started: `2026-12-11T20:24:32+05:00`, completed: `2026-12-11T20:27:42+05:00` (`3m 10s` active wall-clock).
- Baseline: `ArcCreate 1.2.68`, Unity `2022.3.62f3`, IL2CPP metadata `v31` (`global-metadata.dat` 9,882,984 B, `GameAssembly.dll` 43,200,512 B, 8 scenes `level0`..`level7`, 110 assemblies in `ScriptingAssemblies.json`, 69 files / 183 MB unpacked).
- Sub-step timings:
  - `./original/fetch.sh` (gh release download 64.42 MiB + SHA-256 + unpack): `4.7s`
  - `./tools/sfm-tools.sh config dump --no-local`: `0.23s`
  - `./original/init-manifest.sh` + `./original/check.sh`: `0.38s` + `0.12s`
  - Core `vendor/*/fetch.sh` (sequential, warm Docker Buildx cache): `91s` total (`opencode` 5s, `il2cpp-dumper` 4s, `cpp2il` 17s, `ilspy` 16s, `asset-ripper` 49s).
- Post-Stage-0 `./tools/doctor.sh`: `0 failed, 3 warnings` (only `game.local.yaml` and optional Stage 3 vendor tools `3dmigoto` / `unity-plugins`).

### Stage 1 — Static Extraction (1a + 1b)
- Started: `2026-12-11T20:34:59+05:00`, completed: `2026-12-11T20:56:13+05:00` (`21m 14s` total wall-clock including F04 recovery and interactive `game.local.yaml` setup).
- Per-step timings & sizes:
  - `extracted/il2cpp-metadata/extract.sh`: `10s` (`248.9 MiB`, `11,651` types, `144,410` script methods, `14,797` strings, `82` images)
  - `mods/BepInEx--BepInEx/build.sh`: `8s` (warm Docker cache)
  - `extracted/unity-assets/extract.sh`: `8s` (`190.0 MiB`, `902` assets, `3,413` GameObjects, `14,928` components, `122` shaders incl. `31` custom `Compose/*`, `Gameplay/*`, `Custom/BlendModes/*`; Built-in RP + `PostProcessing` v2 + `TextMeshPro`)
  - `extracted/bepinex-libs/extract.sh`: `26s` on NTFS (`64.8 MiB`, `112` interop DLLs + `32` core DLLs; prior run without NTFS `profiles.localDir` hung `1m 45s` until killed per F04)
  - `extracted/ida-db/extract.sh`: `18m 29s` (`1109s`; `GameAssembly.dll.i64` `903 MiB` + `.bak` `903 MiB`; `144,410` methods named, `144,380` typed / `30` type_failed, `14,797` strings typed, `133,807` `.pdata` functions)
  - `extracted/cpp2il/extract.sh`: `69s` (`16.8 MiB`; exported `108,573` functions, `2,170` noreturn, `1,097` switches, `1,565` symbols from IDA; Cpp2IL decompiled `26,607 / 26,607` methods = `100%` in `35s`)
  - `extracted/decompiled-cs/extract.sh`: `46s` (`142.9 MiB`; `0` `DecompilerException` log entries in `extract.log`; across the 10 first-party assemblies: `655` `.cs` files, `307` containing `IL_` labels/fallbacks)
- First-party assembly inventory (`extracted/decompiled-cs/output/cpp2il/`):
  - `ArcCreate.Compose` (230 `.cs`, 120 w/ `IL_`), `ArcCreate.Gameplay` (234, 99), `ArcCreate.Utility` (92, 52), `ArcCreate.ChartFormat` (26, 6), `SceneTransition` (23, 12), `ArcCreate.Storage` (15, 10), `ArcCreate.Settings` (13, 1), `ArcCreate.Data` (11, 2), `ArcCreate.Remote.Common` (10, 4), `Assembly-CSharp-firstpass` (1 `Crystal/SafeArea.cs`, 1).
- Post-Stage-1 `./tools/doctor.sh`: `0 failed, 2 warnings`.

## Skill Development Tracker

| Skill | Target Stage | Status | Notes |
| --- | --- | --- | --- |
| `sfm-pipeline` | Entry point / orchestrator | `drafted` | `.agents/skills/sfm-pipeline/SKILL.md` |
| `sfm-stage0-onboarding` | Stage 0 | `refined` | `.agents/skills/sfm-stage0-onboarding/SKILL.md` (added interactive `game.local.yaml` questionnaire + NTFS requirement) |
| `sfm-stage1-extraction` | Stage 1a + 1b | `drafted` | `.agents/skills/sfm-stage1-extraction/SKILL.md` (4-wave schedule, IDA exclusivity, NTFS guard, LFS gate, `.asmdef` triage) |
| `sfm-stage2-source-loop` | Stage 2 | `planned` | `class-reconstruct`, `icfAliases`, `class-polish`, `lowered-cs` |
| `sfm-unity-handoff` | Hard-Lock #2 | `planned` | Freeze tag, `unity-project-bootstrap`, submodule pin, first Unity compile |
| `sfm-stage3-unity-recovery` | Stage 3a | `planned` | Shaders (`3dmigoto`), assets/scenes, parity audit, `StandaloneWindows64` build |
| `sfm-stage3-mods` | Stage 3b | `planned` | BepInEx mods (`mods/`) and layered `profiles/` |
