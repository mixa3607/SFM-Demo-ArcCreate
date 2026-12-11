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
| **Stage 1a — Binary & Code Extraction** | `pending` | — | — | — | — | — | `il2cpp-metadata`, `ida-db`, `cpp2il`, `decompiled-cs` |
| **Stage 1b — Independent Extracts** | `pending` | — | — | — | — | — | `unity-assets`, `bepinex-libs` |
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

## Skill Development Tracker

| Skill | Target Stage | Status | Notes |
| --- | --- | --- | --- |
| `sfm-pipeline` | Entry point / orchestrator | `drafted` | `.agents/skills/sfm-pipeline/SKILL.md` |
| `sfm-stage0-onboarding` | Stage 0 | `drafted` | `.agents/skills/sfm-stage0-onboarding/SKILL.md` (covers both `fetch.sh` and LFS modes + `.asmdef` inspection) |
| `sfm-stage1-extraction` | Stage 1a + 1b | `planned` | Static extraction recipes, parallelization, IDA MCP / BepInEx prerequisites |
| `sfm-stage2-source-loop` | Stage 2 | `planned` | `class-reconstruct`, `icfAliases`, `class-polish`, `lowered-cs` |
| `sfm-unity-handoff` | Hard-Lock #2 | `planned` | Freeze tag, `unity-project-bootstrap`, submodule pin, first Unity compile |
| `sfm-stage3-unity-recovery` | Stage 3a | `planned` | Shaders (`3dmigoto`), assets/scenes, parity audit, `StandaloneWindows64` build |
| `sfm-stage3-mods` | Stage 3b | `planned` | BepInEx mods (`mods/`) and layered `profiles/` |
