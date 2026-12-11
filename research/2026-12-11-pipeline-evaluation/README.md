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
| **Stage 2 — Source Loop** | `done` | `2026-12-11T21:08:27+05:00` | `2026-12-12T02:13:00+05:00` | `~5h 04m` (incl. F07/F10/F13/F14/F15 diagnosis & 25m wasted on F14) | 24 reconstruct batches (`540/540` classes: `538` auto + `2` surgical, `313.7M` tok) + 9 polish batches (`654/654` files, `27.0M` clean + `41.2M` wasted pre-F15) | 6 decisions/interventions (`ida-db` gitignore, open-source exclusion, `config/runs/`, `concurrency=16` + RAM bench, step-cap rule, F15 `Sfm.Tools` approval) | All `9/9` assemblies (`654` `.cs`), `0` IL diffs, `0` C# `9.0` syntax/semantic errors |
| **Hard-Lock #2 — Unity Handoff** | `done` | `2026-12-12T02:14:00+05:00` | `2026-12-12T02:36:21+05:00` | `~22m` (incl. acquiring 13 third-party plugins, patching bootstrap for `primaryAssembly: null`, 2 compile fix iterations, initial 89 MiB LFS commit `448f954`) | 3 orchestrator turns, 3 bootstrap/compile runs (`2m 51s` + `5s` + `37s`), $0 external API | 2 decisions (orphan branch + Git LFS on NTFS + pull OSS plugins; >50 MB initial commit approval) | Tag `unity-baseline-v1.2.68`, `0` C# compile errors (`16` local + `9` UPM + `6` DLLs), `0` missing scripts in all 5 Windows scenes |
| **Stage 3a — Unity Project Recovery** | `done` | `2026-12-12T02:36:21+05:00` | `2026-12-12T03:42:12+05:00` | `~42m` active (`13m` shaders/fonts/first build + `29m` Phase A static & Phase B live visual parity bug-hunting & fixes) | 1 orchestrator + 4 shader subagents + 3 Phase A bug-hunting subagents + 1 Phase B live parity subagent, $0 external API | 2 decisions (subagent delegation for bulk shader decomp; Phase A + Phase B final bug-hunting approval) | `0` dummy shaders, `56/56` shaders pass, `StandaloneWindows64` `0` compile/runtime/shutdown errors, `0.0000%` `>15px` visual diff (`MAE 0.0945/255`) vs original |
| **Stage 3b — Runtime Mods & Profiles** | `done` | `2026-12-12T02:49:14+05:00` | `2026-12-12T02:51:29+05:00` | `~2m 15s` (`UnityExplorer` build `2.6s`, `Sfm.Mods.ComposeTweaks` authored + built/tested/published `3.2s`, NTFS profile sync + live IL2CPP launch & verification `25s`) | 1 orchestrator turn, $0 external API | 0 interventions | `Sfm.Mods.ComposeTweaks` + `ConfigReloader` + `UnityExplorer` verified live in `BepInEx/LogOutput.log` (`ComposeManager.UseGameplay` Harmony postfix + native `Services.Popups.Notify` toast) |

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

### F07 — `class-reconstruct` crashes on pure-`.asmdef` games even when `classReconstruct.assembly` is set (Stage 2)
- **Observation**: Running `deno task run --set classReconstruct.assembly=ArcCreate.Data ...` exited with code `2`: `No such file or directory (os error 2): realpath '.../extracted/decompiled-cs/output/cpp2il/Assembly-CSharp'`.
- **Evidence**: `tools/deno/class-reconstruct/batch.ts:159` called `readGameLayout()` with no overrides, which caused `tools/deno/mcp-reconstruct/config.ts:178` to run `Deno.realPath` on the default `mcpReconstruct.assembly` (`Assembly-CSharp`) before `batch.ts:161` substituted the configured `assembly`.
- **Resolution in this run**: Passed `{ overrides: [["mcpReconstruct.assembly", assembly]] }` to `readGameLayout(...)` in `tools/deno/class-reconstruct/batch.ts`. Verified `deno task check` passed and `ArcCreate.Data` pilot started cleanly.

### F08 — Triage for "errors-first" reconstruction requires both `measure.py` patterns and iterative `dotnet build` (Stage 2)
- **Observation**: Grepping only for `IL_` labels missed `ArcCreate.Data.ColorSettings` (which had `Cpp2ILHelpers.NoteDecompilerIssue` + `_002Ector()` with zero `IL_` labels) and `ArcCreate.Data.ProjectSettings` (which had zero structural markers in `measure.py`, yet failed `dotnet build` on `net10.0` + `DummyDll` due to private `List<T>.Enumerator._current` (`CS0122`) and cross-class references to `ChartSettings.*__BackingField` (`CS1061`) once `ChartSettings` was reconstructed with real auto-properties).
- **Evidence**:
  - `vendor/cpp2il/sources/utils/measure.py --report-only` ran across all 9 first-party assemblies in ~10s and exposed `7,083` `NoteDecompilerIssue`, `2,036` `goto_IL`, and `699` silent corruptions (including `ArcCreate.Compose`: `232/233` Roslyn-clean against Cpp2IL DLLs despite `3,034` `NoteDecompilerIssue` and `268` silent corruptions!).
  - `dotnet build` on materialized `extracted/reconstructed-cs/output/ArcCreate.Data/ArcCreate.Data.csproj` immediately caught `ColorSettings.cs` (1 error) and then `ProjectSettings.cs` (5 errors) in `1.7s`; after reconstructing those 4 classes out of 11, `dotnet build` succeeded with `0 Warning(s), 0 Error(s)`.
- **Skill / Toolkit takeaway**: The authoritative Stage 2 errors-first loop is: (1) run `measure.py --report-only` for assembly-wide health + per-file scan of all 16 structural/semantic corruption patterns (`+ _002Ector`), (2) reconstruct dirty classes, (3) materialize `reconstructed-cs/extract.sh` and run `dotnet build` to catch hidden `CS0122`/`CS1061` (`Enumerator._current` / `*__BackingField`) files, repeating until 0 compile errors.

### F09 — Run configs should be persisted under `config/runs/` (Stage 2 UX)
- **Observation**: `tools/deno/class-reconstruct/runs/` and `tools/deno/class-polish/runs/` are gitignored, so passing ad-hoc `--set` CLI flags loses batch history in Git.
- **Resolution in this run**: Adopted `config/runs/class-reconstruct/*.yaml` and `config/runs/class-polish/*.yaml` passed via `--config <path>` and committed alongside `overrides/`, `plans/`, and `manifests/`.

### F10 — Inter-batch worker `notes.jsonl` audit exposed 4 concrete checker/harness friction patterns (Stage 2)
- **Observation**: Across 34 classes in `Remote.Common`, `Settings`, `Storage`, and `ChartFormat`, all 34 passed (`0` failures), but **3 classes burned `25.1M` tokens** (`66%` of the entire 38-class token spend!) fighting checker friction, documented by workers in `notes.jsonl`:
  1. **`UniTask` async state-machine / awaiter attribution** (`MessageChannel` `33` steps / `2.75M` tok; `FileImportManager` `73` steps / `15.44M` tok; `StorageData` `51` steps / `6.93M` tok):
     - `AsyncUniTaskMethodBuilder.get_Task` inlines `UniTask.FromException` into kickoff methods in IL2CPP, whereas idiomatic `async UniTask` with `throw` compiles to `builder.SetException`.
     - `await req.SendWebRequest()` in `UniTask` binds to `GetAwaiter(AsyncOperation)` in Roslyn (or compiler-generated `MoveNext` calls aren't attributed), so `UnityWebRequestAsyncOperationAwaiter.{get_IsCompleted,UnsafeOnCompleted,GetResult}` are reported missing, forcing workers to write explicit forwarding awaiter wrappers.
  2. **MSVC `/OPT:ICF` alias** (`ChartError` `26` steps / `1.14M` tok): `Option<int>.None()` at `0x180cf4950` was symbolicated as `Result<object>.Ok()`. Fixed via `config/reconstruct.yaml` (`icfAliases: Result.Ok -> Option.None`).
  3. **`TrivialStubBody` false positive** (`StorageFileAccessWrapper`): genuine native 64-byte `throw new NotImplementedException();` was rejected as a stub, forcing a local variable split (`var ex = new NotImplementedException(); throw ex;`).
  4. **Inlined base `.ctor` field initializer** (`RawArc`): base `RawEvent` field initializer `Length = -1` was inlined into `RawArc..ctor` by IL2CPP and required redundantly in `RawArc..ctor`.
- **Toolkit takeaway**: Checking `runs/*/*/notes.jsonl` between batches is essential; fixing `UniTask` awaiter/builder attribution in `Sfm.Tools` (future toolkit improvement) would cut token spend dramatically on `UniTask`-heavy games.

### F11 — Raw `dotnet build` produces false positives on `reconstructed-cs/output/`; use `sfm-tools polish apply` as the compile gate (Stage 2)
- **Observation**: Running raw `dotnet build` on `extracted/reconstructed-cs/output/ArcCreate.Storage/ArcCreate.Storage.csproj` reported 3 errors (`CS0617` on `[CreateAssetMenu(fileName=..., menuName=...)]` due to stripped DummyDll setters, and `CS0012` on `System, Version=0.0.0.0` from `DummyDll/ArcCreate.ChartFormat.dll`).
- **Evidence**: Running `./tools/sfm-tools.sh polish apply --project ... --target ... --plan <empty>` (which invokes `ProjectLoader` with `RestoreStrippedAttributePropertyGetters` and `DesktopAssemblyIdentityComparer.Default`) returned `passed: true, compileErrors: []` in `1.43s`.
- **Skill takeaway**: Use `sfm-tools polish apply` (with an empty plan `{ "renames": [], "comments": [] }` and no `--output`) instead of raw `dotnet build` as the Stage 2 assembly compile check.

### F12 — Default `steps: 120` causes quadratic token blowups on stuck/ICF classes; use size-tiered step caps (Stage 2)
- **Observation**: Across the first 50 completed `class-reconstruct` tasks (`Data`, `Remote.Common`, `Settings`, `Storage`, `ChartFormat`, `SceneTransition`), step/token distribution is heavily right-skewed: `min=6`, `p50=13` (`254k` tok), `p75=17` (`518k` tok), `p90=33` (`2.75M` tok), `max=73` (`15.44M` tok). Because context grows every step, cumulative tokens scale quadratically ($\propto S^2$): a single class fighting an unconfigured `/OPT:ICF` alias or `UniTask`/delegate quirk burns `2M–15M` tokens (`SceneTransitionManager`: `43` steps / `4.47M` tok due to folded `AsyncOperationAwaiter.get_IsCompleted` at `0x1819F3DE0`; `GreetingScene`: `30` steps / `1.79M` tok on `UnityEvent.AddListener` method group).
- **Resolution in this run**:
  - Added verified ICF alias `UnityWebRequestAsyncOperationAwaiter.get_IsCompleted -> AsyncOperationAwaiter.get_IsCompleted` to `config/reconstruct.yaml`.
  - Adopted size-tiered Pass-1 step caps in `config/runs/class-reconstruct/` for upcoming large assemblies (`steps: 30` for `<15 KB` decompiled files, `steps: 50` for `>=15 KB`), failing fast to diagnose ICF/harness issues before retrying failed tasks.
- **Toolkit recommendation**: Consider lowering `classReconstruct.steps` default (or supporting per-task step/context budgets) so runaway workers fail fast instead of burning 10–15M tokens inventing workarounds.

### F13 — Checker contract & native-facts bugs surfaced in `ArcCreate.Utility` `notes.jsonl` (Stage 2 → Stage 3 risk)
- **Observation**: Reading `notes.jsonl` after `ArcCreate.Utility` (`57/57` passed in `13m 04s`, `23.27M` tok, `408k` avg/class) revealed three distinct `Sfm.Tools` checker bugs:
  1. **Implicit conversion operators (`op_Implicit`) not recognized by `ContractVerifier`**: On `Option<T>`, `Result<E>`, `Result<T, E>`, and `TextSpan<T>`, idiomatic `public static implicit operator ...` was rejected as `Missing method 'op_Implicit'`, forcing workers to emit plain static `op_Implicit` methods instead of real C# implicit operators. **Stage 3 action required**: restore real `implicit operator` syntax on those 4 types once handed off to Unity so cross-assembly callers compile!
  2. **x64 hidden struct return buffer (`RCX`) misattributed as `this` field write**: On `Result<T, E>.UnwrapOrElse` and `UnorderedList<T>.get_Item`, writing to a >8-byte struct return buffer in `RCX` triggered false missing-own-field-write failures.
  3. **`async`/`await` syntax vs emitted IL (recurring from F10)**: Confirmed on 5 more classes (`I18n`, `CreditsView`, `ExternalAudioClip`, `ExternalSprite`, `ExternalTexture`, burning `~8.4M` tok combined).
  4. **Inlined BCL `LinkedList` exception strings (`LRUCache<K, V>`)**: `NativeFactsVerifier` required BCL-inlined `LinkedList` error literals; also `[MethodImpl(MethodImplOptions.Synchronized)]` was unavailable in the compile harness reference set.

### F14 — `class-polish` / `polish apply` skips baseline compilation on empty plans, causing silent token burn on broken baselines (Stage 2)
- **Observation**: When a baseline assembly in `extracted/reconstructed-cs/output/<asm>/` has `[before]` compile errors, `sfm-tools polish apply` with an empty plan (`{"renames":[],"comments":[]}`) short-circuits to `passed: true, compileErrors: [], checkedTypes: 0` without compiling the project. Consequently, `class-polish` launches all workers without checking baseline compilability; every non-empty rename/comment proposal fails verification (`[before] CS0012/CS0029`), workers retry up to 5 times, and either fall back to empty plans (`0` renames, `0` comments!) or fail with `VERIFY-FAILED`.
- **Evidence**: Across `ArcCreate.Storage` (`2.08M` tok), `ArcCreate.Utility` (`8.15M` tok), and `ArcCreate.Gameplay` (`30.92M` tok), `class-polish` burned **`41.15M` tokens** and `~23 min` producing **`0` renames and `0` comments** (`1,095` rejected attempts) before the bug was spotted and `ArcCreate.Compose` was cancelled mid-run. By contrast, the 5 assemblies without `[before]` errors (`Data`, `Remote.Common`, `Settings`, `ChartFormat`, `SceneTransition`) passed `83/83` cleanly in `221s` total (`3.09M` tok, `41` renames, `279` comments).
- **Toolkit recommendation**: `class-polish` must run a 1-second baseline compile preflight at batch startup and abort with exit code `2` if `[before]` has any compile errors.

### F15 — `DummyDll` `System, Version=0.0.0.0, PublicKeyToken=null` refs cause `CS0012` in both `Sfm.Tools polish` and `Sfm.Tools lower` (Stage 2 hard blocker)
- **Observation**: `Il2CppDumper` emits `AssemblyRef` entries to `System` with `Version=0.0.0.0, PublicKeyToken=null`. Both `Polish/ProjectLoader.cs` and `Lower/CSharpLowerService.cs` load `.NET 10` strong-named BCL reference assemblies (`System, Version=4.0.0.0, PublicKeyToken=b77a5c561934e089`) while skipping `DummyDll/System.dll`. `DesktopAssemblyIdentityComparer.Default` does not unify `PublicKeyToken=null` with `b77a5c561934e089`, causing `CS0012` whenever any referenced `DummyDll` exposes `System.Uri` (`UnityWebRequestModule`, `ArcCreate.ChartFormat`) or `System.Net.IPAddress` (`ArcCreate.Remote.Common`).
- **Evidence**:
  - `ArcCreate.Storage`: 7 `[before]` errors (`CS0012` on `Uri` in `StorageFileAccessWrapper`, `GameplayLoader`, `StorageData`); `./tools/sfm-tools.sh lower` also failed with `passed: false, semanticErrors: 7` (same `CS0012`).
  - `ArcCreate.Utility`: 3 `CS0012` on `Uri` + `CS0029` in `StringParser.cs` (from F13 `op_Implicit` bug).
  - `ArcCreate.Gameplay`: 15 `CS0012`/`CS1503` on `Uri` (`HitsoundService`, `GameplayData`, `Scene`).
  - `ArcCreate.Compose`: 5 `CS0012` on `Uri` / `IPAddress` (`RawEditorFileAccess`, `ImageFileSelectField`, `RemoteService`).
- **Impact**: Hard-blocks both `class-polish` and `extracted/lowered-cs/extract.sh` on any Unity game using `System.Uri` or `System.Net.IPAddress` across assemblies or via `UnityWebRequest`. Requires normalizing `Version=0.0.0.0, PublicKeyToken=null` BCL refs (or a custom `AssemblyIdentityComparer`) in `Sfm.Tools`.
- **Resolution in this run**: Added `CandidateCompiler.NormalizeBclAssemblyReferences(ModuleDefinition)` and wired it in both `Polish/ProjectLoader.cs` and `Lower/CSharpLowerService.cs` (plus skipped `DummyDll/System.dll` in `CSharpLowerService.cs`), and restored real `public static implicit operator` on `Option.cs`, `Result.cs`, and `TextSpan.cs` (`audit-verified/surgical-fix`).

### F16 — `unity-project-bootstrap` hardcoded non-null `primaryAssembly` and overwrote upstream `.asmdef` files (Hard-Lock #2)
- **Observation**: Pure-`.asmdef` games have no `Assembly-CSharp` primary assembly, and non-UPM open-source script plugins staged via `localAssemblies` need custom `sourceDir` paths and preserved upstream `.asmdef` `versionDefines` (e.g. `Kyub.EmojiSearch.asmdef` defines `TMP_1_4_0_OR_NEWER`..`TMP_3_0_4_OR_NEWER`).
- **Evidence**: `bootstrapSectionSchema` rejected `primaryAssembly: null`, `installLocalAssembly` only read from `loweredRoot/<name>`, and overwriting `Kyub.EmojiSearch.asmdef` with `versionDefines: []` caused 6 compile errors (`CS0115`/`CS0122`) against `com.unity.textmeshpro@3.0.6`.
- **Resolution in this run**: Updated `tools/deno/unity-project-bootstrap/{config.ts,prepare_phase.ts}` to allow `primaryAssembly: null`, support optional `sourceDir` per local assembly, and preserve `${spec.name}.asmdef` when provided in `sourceDir`.

### F17 — `vendor/unity-plugins/fetch.ts` supports only raw single-file downloads (Hard-Lock #2)
- **Observation**: Real Unity games rely on NuGet `.nupkg` archives (`UltraLiteDB`, `NAudio`, `MoonSharp`, `YamlDotNet`, `Jace`), Asset Store `.zip` bundles (`DOTween`), and non-UPM GitHub script repos (`MaterialIcon`, `UIGradient`, `ColorPicker`, `Kyub.EmojiSearch`, `ShellFileDialogs`, `StandaloneFileBrowser`), whereas `vendor/unity-plugins/fetch.ts` downloads only single files directly.
- **Resolution in this run**: Staged the 6 binary DLLs and 7 open-source script trees under gitignored `vendor/unity-plugins/install/` directly; full archive/git support in `fetch.ts` is deferred to the later toolkit backport pass.

### F18 — `unity-project-bootstrap/test/bootstrap_test.ts` asserts empty template values on live `config/unity-project-bootstrap.yaml` (Hard-Lock #2)
- **Observation**: `bootstrap_test.ts:168-179` parses the repository's live `config/unity-project-bootstrap.yaml` and asserts `unpackPackageResources == []`, causing `deno task test` to fail as soon as the operator configures a real game.
- **Resolution in this run**: Split the assertion so template defaults are verified against `appsettings.yaml` while `config/unity-project-bootstrap.yaml` is verified to parse validly (`10/10` tests pass).

### F19 — Open-source plugin version drift and game-specific edits surface at first Unity compile (Hard-Lock #2)
- **Observation**: Even after `0` errors across all 9 reconstructed ArcCreate assemblies, first Unity compile uncovered 3 minor third-party deltas:
  1. `com.yasirkula.dynamicpanels` switched from `BinaryFormatter` (`SerializeCanvasToArray`) to JSON in `v1.3.4+` → pinned to `v1.3.3` (matching `extracted/decompiled-cs/output/cpp2il/DynamicPanels.Runtime/`).
  2. `ColorPicker` had a 5-line custom helper `SetColorWithoutNotify(Color)` added by ArcCreate → restored from decompiled `ColorPicker.cs`.
  3. Unstripped `YamlDotNet 12.3.1` introduced `YamlDotNet.Serialization.Settings`, causing `CS0104` ambiguity in `ArcCreate.Utility/I18n.cs(60,26)` → qualified `ArcCreate.Settings`.
  4. `Assembly-CSharp-firstpass/Crystal/SafeArea.cs` remained an empty AssetRipper stub → restored real `Crystal.SafeArea` logic.
  5. `audit` flagged 38 missing scripts across `Select` (33), `Remote` (4), and `Result` (1) — confirmed via `asset-ripper.log` and `DummyDll/` to be mobile-only assemblies (`ArcCreate.Selection`, `ArcCreate.Remote`) absent from the Windows desktop build; all 5 Windows Compose scenes (`Boot`, `Greeting`, `Storage`, `Compose`, `Gameplay`) have `0` missing scripts.

### F20 — `sfm-tools unity extract-shaders` reads only Unity 2020.3 `m_SubPrograms` and extracts 0 DXBC on Unity 2022.3 (Stage 3a)
- **Observation**: Running `./tools/sfm-tools.sh unity extract-shaders` against ArcCreate's Unity `2022.3.62f3` `primary-content` JSON dumps reported `Extracted 44 shaders (0 DXBC, decompiled=0/0)`.
- **Evidence**: In Unity `2021.2+` (`2022.3`), AssetRipper emits an empty `m_SubPrograms: []` and stores compiled subprograms in tier-indexed `m_PlayerSubPrograms` (tier 3 for D3D11 desktop) with parameter layouts in `m_CommonParameters`. Furthermore, slicing DXBC to end-of-chunk includes trailing Unity parameter bytes that make 3Dmigoto fail with `Error: 80004005`; slicing using the DXBC header's exact `uint32` length at `dxbc_pos + 24` yielded `122/122` (`100%`) clean HLSL decompilations in `~4s`.
- **Resolution in this run**: Extracted all 42 custom shaders (`122/122` DXBC subprograms) via a scratch script (`scratch/extract_shaders_2022.py`) and delegated reconstruction across 4 parallel subagents (`~4.5m` total; `56/56` shaders passed `./Tools/unity.sh verify-shaders` with `0` errors / `0` warnings on first run).
- **Toolkit recommendation**: Update `UnityShaderExtractService.cs` + `UnityShaderBlobParser.cs` to fall back to `m_PlayerSubPrograms` + `m_CommonParameters` and trim DXBC using `header[24..28]`.

### F21 — Dynamic `TMP_FontAsset` assets lose cleared 0x0 atlases on AssetRipper export (Stage 3a)
- **Observation**: All 10 dynamic TMP fonts (`m_AtlasPopulationMode: 1`, `m_ClearDynamicDataOnBuild: 1`) referenced missing `m_AtlasTextures` GUIDs because AssetRipper cannot export cleared 0x0 runtime atlas textures as PNGs, causing `MissingReferenceException` spam in `audit-project.log`.
- **Resolution in this run**: Added `Assets/Editor/SfmFixDynamicFonts.cs` in the Unity repo to create clean `Alpha8` sub-asset atlas textures (`1024x1024` / `512x512`) and bind `_MainTex` on each font's material (`fixed=10`, `MissingReferenceException` dropped to `0`).
- **Toolkit recommendation**: Consider shipping `SfmFixDynamicFonts` (or an automatic check in `SfmProjectAudit`) inside `unity-project/template/Assets/Editor/`.

### F22 — Unstripped `MoonSharp 2.0.0` triggers duplicate `op_UnaryPlus` registration in `LuaArithmetic.SetupForBaseType<ValueChannel>` (Stage 3a)
- **Observation**: First launch smoke-test of rebuilt `StandaloneWindows64/ArcCreate.exe` ran `5,473` frames cleanly (`Shader warmup: 80 shaders 2012 combinations 0.215s`), but logged `ArgumentException: Multiple members named op_UnaryPlus are being added to type ArcCreate.Gameplay.Scenecontrol.AccumulatingTriggerChannel` during `ScenecontrolTable.Awake()`.
- **Resolution in this run**: Guarded `dispatchingUserDataDescriptor.AddMember(...)` with `if (!dispatchingUserDataDescriptor.HasMember(operatorMember.Key))` in `ArcCreate.Utility/ArcCreate/Utility/Lua/LuaArithmetic.cs` (`f115f6e`); incremental rebuild took `3.3s` and re-launch ran `10,593` frames with `0` startup exceptions.

### F23 — UPM packages shadow `Assets/Resources/` prefabs and hide game-specific plugin forks (Stage 3a Phase A bug hunting)
- **Observation**: Installing stock `com.yasirkula.dynamicpanels#v1.3.3` and `com.yasirkula.simplefilebrowser#v1.7.8` via UPM silently shadowed ArcCreate's custom `Assets/Resources/DynamicPanel*.prefab` and `SimpleFileBrowserCanvas.prefab` (verified in `data.unity3d` `ResourceManager` ordering), discarding ArcCreate's dark theme, localized tab names, `MaterialIcon` glyphs, and `DarkSkin.asset`, while `v1.7.8` had migrated `SimpleFileBrowser` from UGUI to TMP and ArcCreate's `DynamicPanels` was a customized fork (`TMP_Text nameHolder`, `MaterialIcon materialIconHolder`, `activeWidth`/`inactiveWidth`, `materialIconCode`).
- **Resolution in this run**: Vendored `DynamicPanels` (with ArcCreate's 4 fork customizations restored from `dump.cs`/`cpp2il`) and `SimpleFileBrowser v1.6.6` (last pre-TMP release, `16/16` `.cs.meta` GUIDs identical!) under `Assets/Plugins/ThirdParty/` without their conflicting `Resources/` prefabs, removing both UPM entries (`6e8f3f6`).

### F24 — AssetRipper tight-trimmed standalone `Assets/Sprite/*.asset` files stretch `UI.Image` icons/logos (Stage 3a Phase B live visual parity)
- **Observation**: Side-by-side 1280×720 pixel comparison of Original (`profiles/vanilla`) vs Rebuilt immediately exposed stretched logos/icons (`LogoFull`, `DiscordLogo`, `KofiLogo`, `Pallete*`, `Axis*`, `Pause*`, `Info` — `1.15%` / `0.52%` `>15px` diff). AssetRipper exported `63` 1:1 standalone `Assets/Sprite/*.asset` files with tight-trimmed `m_Rect < Texture2D size` and `textureRectOffset == (0, 0)`, stripping transparent margin padding that `UI.Image` relies on.
- **Resolution in this run**: Remapped `229` references across `12` YAML files for all `63` tight-trimmed 1:1 sprites to their native `Assets/Texture2D/*.png` `{fileID: 21300000, guid: <pngGuid>, type: 3}` (excluding the `5` intentional 4×4 sheet tiles `*_9.asset`) and deleted the redundant `.asset` files (`40bd16a`). Main Compose screen pixel diff dropped from `0.52%` (`4,827` px `>15`) to **`0.0000%` (`0` px `>15`, `MAE 0.0945/255`)**!

### F25 — AssetRipper `.png.meta` `platformSettings` compresses Cursor, SMAA LUT, and static TMP SDF atlases to lossy BC7 (Stage 3a Phase A bug hunting)
- **Observation**: AssetRipper placed original formats in the legacy Unity 5 `textureFormat` field while setting `platformSettings[DefaultTexturePlatform]` to `textureCompression: 2` (BC7), breaking `Cursor.SetCursor()` on `ResizeCursor.png` and degrading `Saira-*`/`LiberationSans` static SDF atlases.
- **Resolution in this run**: Set `textureType: 7` + `textureCompression: 0` on `ResizeCursor.png.meta` and `textureCompression: 0` on all 3 static SDF atlas `.png.meta` files (`6e8f3f6`).

### F26 — Stage 2 workaround leaks & secondary TMP material presets caught by Phase A static bug hunting
- **Observation**: Phase A audit caught `Easing.InConst` left as `public static extern` without `[DllImport]` (Stage 2 ICF workaround → runtime crash), secondary preset `Assets/Material/NotoSans-Regular SDF Overlay.mat` still holding the deleted pre-fix atlas GUID (breaking `EarlyLateText`), newer `ColorPicker` `IMaterialModifier` firing `onColorChanged` mid-rebuild, `PanelLayoutManager.LoadCustomLayouts()` NRE on clean `PlayerPrefs` + `IsValidName` missing `return false`, `StorageData.GetAudioClipStreaming` infinite loop on `ConnectionError`, `FileImportManager.ImportFromUri` missing `DownloadHandlerBuffer`, `TimingGrid.OnDestroy` `+=` leak, `SFB`/`ShellFileDialogs` missing default save extension, and both shutdown NREs (`GameplayManager` & `PanelLayoutManager`).
- **Resolution in this run**: Fixed all confirmed bugs in `6e8f3f6`; Phase B confirmed `0` runtime and `0` shutdown exceptions in `rebuilt_after_player.log` (cleaner than Original's 2 shutdown NREs).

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

### Stage 2 — Source Loop (Pilot: `ArcCreate.Data`)
- Started: `2026-12-11T21:08:27+05:00`, pilot completed: `2026-12-11T21:16:20+05:00` (`7m 53s` including F07 fix and triage).
- Third-party vs first-party audit (`31` non-engine assemblies in `il2cpp.sqlite`):
  - **9 primary game assemblies** (`config/reconstruct.yaml`): `ArcCreate.Data`, `ArcCreate.Remote.Common`, `ArcCreate.Settings`, `ArcCreate.Storage`, `ArcCreate.ChartFormat`, `SceneTransition`, `ArcCreate.Utility`, `ArcCreate.Gameplay`, `ArcCreate.Compose` (`654` `.cs` files = `389` static-dirty + `172` clean class/struct + `93` enum/interface).
  - **22 third-party/open-source/UPM/NuGet assemblies** (excluded from Stage 2 under Mode 1; to be wired via UPM/NuGet/plugins at Stage 3): `Unity.TextMeshPro`, `Unity.Postprocessing.Runtime`, `Newtonsoft.Json`, `UniTask`, `DOTween` + `Demigiant.DOTween`, `NAudio` (`1.8.4.0`), `MoonSharp.Interpreter` (`2.0.0.0`), `YamlDotNet`, `UltraLiteDB` (`1.4.2.0`), `Jace` (`1.0.0.0`), `DynamicPanels.Runtime`, `SimpleFileBrowser.Runtime`, `NativeFilePicker.Runtime`, `SFB.Runtime`, `ShellFileDialogs`, `Tayx.Graphy`, `Kyub.EmojiSearch`, `UIGradient`, `MaterialIcon`, `ColorPicker`, `Assembly-CSharp-firstpass` (`Crystal/SafeArea.cs`).
- `measure.py --report-only` baseline scorecard across all 9 primary assemblies (~10s total):
  - `681` scored files (`632/681` Roslyn-clean against Cpp2IL DLLs), `7,083` `NoteDecompilerIssue`, `2,036` `goto_IL`, `434` Roslyn errors, `699` silent corruptions (`discarded_out`, `empty_if`, `null_init_deref`, `null_receiver_call`, `ptr_deref_cast`, `unsafe_as`, `const_cond_branch`, `missing_method_throw`).
- `ArcCreate.Data` end-to-end pilot (`opencode-go/deepseek-v4.1-flash`):
  - `class-reconstruct` (`#high`, 4/11 classes):
    - `ChartSettings`: `119.3s`, `9` steps, `189,809` tokens (`144,896` cache_read)
    - `PlayResult`: `112.0s`, `13` steps, `227,116` tokens (`192,768` cache_read)
    - `ColorSettings`: `60.0s`, `9` steps, `96,901` tokens (`76,032` cache_read)
    - `ProjectSettings`: `35.5s`, `6` steps, `57,407` tokens (`43,008` cache_read)
    - **Subtotal reconstruct**: `4/4 passed`, `571,233` tokens (`~142.8k` avg/class; matches ~`300k` budget planning rule once larger classes are included).
  - `reconstruct export` + `reconstructed-cs/extract.sh` + `dotnet build`: `0 Warning(s), 0 Error(s)` (`1.86s`).
  - `class-polish` (`#low`, `11/11` files, concurrency `4` / verify `2`): `74s`, `11/11 passed`, `15/15` renames, `33` XML comments, `284,023` total tokens (`~25.8k` avg/file — ~6–10x cheaper than `reconstruct`).
  - `polish export` + `polished-cs/extract.sh`: `passed: true`, `0` compile errors, `0` IL diffs (`14` types, `170` methods, `1,380` IL instructions in `1.9s`).
  - `lowered-cs/extract.sh`: `passed: true`, `12/12` files lowered to C# `9.0`, `0` syntax/semantic errors.
- Small-assembly wave (`04..07`, `34/34` passed in `52m 11s`) & **RAM benchmark (`ram-benchmark.json`)**:
  - `04-ArcCreate.Remote.Common` (`4` classes, `concurrency=4`): `1014.0s`, `3.53M` tok (skewed by `MessageChannel` `2.75M`), peak `opencode` `1.59 GiB`, WSL delta **`+2.51 GiB`**.
  - `05-ArcCreate.Settings` (`3` classes, `concurrency=3`): `130.9s`, `0.77M` tok (`256k`/class), peak `opencode` `1.05 GiB`, WSL delta **`+2.08 GiB`**.
  - `06-ArcCreate.Storage` (`10` classes, `concurrency=8`): `1404.6s`, `24.75M` tok (skewed by `FileImportManager` `15.44M` + `StorageData` `6.93M` due to F10 `UniTask` awaiter), peak `opencode` `2.94 GiB`, WSL delta **`+3.51 GiB`**.
  - `07-ArcCreate.ChartFormat` (`17` classes, `concurrency=16`): `578.7s`, `8.54M` tok (`502k`/class), peak `opencode` `5.57 GiB` (`32` procs = 2/worker), `dotnet` `0.31 GiB`, `deno` `0.37 GiB`, WSL delta **`+5.07 GiB`** (total WSL used `9.46 / 31 GiB`).
  - **Empirical RAM formula for `class-reconstruct`**: `~1.5 GiB` fixed (`ida-nexus` `~1.23 GiB` + `deno` + `dotnet`) + `~350–380 MiB` per concurrent worker → `concurrency=4` needs `~3 GiB`, `concurrency=8` needs `~4.5–5 GiB`, `concurrency=16` needs `~7–8 GiB` free RAM.
  - Token median/typical excluding the 3 F10 `UniTask` outliers: `~360k`/class across the remaining `35` classes (`13.0M / 35`).
  - Post-Pass-1 compile check across 5 assemblies: `Data` (0 errors), `Settings` (0 errors), `Storage` (0 errors via `polish apply`), `Remote.Common` (1 clean file `BroadcastSender.cs`), `ChartFormat` (1 clean file `ChartFileErrors.cs`).
- Medium-assembly wave (`08..09`, `69/69` passed in `29m 30s` at `concurrency=16`):
  - `08-SceneTransition-errors.yaml` (`12/12` passed, `987s`, `~8.4M` tok; `SceneTransitionManager` `976s` / `4.47M` due to folded `AsyncOperationAwaiter.get_IsCompleted` at `0x1819F3DE0`; `polish apply` compile check: `0` errors).
  - `09-ArcCreate.Utility-errors.yaml` (`57/57` passed, `784s` = `13m 04s` = `4.4` classes/min, `23.27M` tok = `408k` avg/class; `polish apply` compile check: `0` errors; 13 tasks with `notes.jsonl`, see F13).
- Large-assembly wave 1 (`ArcCreate.Gameplay`, size-tiered `steps=30/50`, `concurrency=16`, `34m 43s` total):
  - `10-ArcCreate.Gameplay-errors-std.yaml` (`110/112` passed, `954s` = `15m 54s` = `7.0` classes/min, `41.11M` tok = `367k` avg/class; 2 step-capped at 30 steps: `ShortNoteGroup<Note>` `1.19M` tok, `ImageController` `1.52M` tok — queued for `14-ArcCreate.Gameplay-retry.yaml`).
  - `11-ArcCreate.Gameplay-errors-large.yaml` (`33/33` passed, `1129s` = `18m 49s`, `58.36M` tok = `1.77M` avg/class for large `>=15 KB` gameplay controllers/services; `polish apply` compile check: `0` errors).
  - Additional notes caught: `CachedBisect.Sort` ↔ `CachedBinarySearch.Sort` generic sharing (added to `icfAliases`), `Math.PI`/`Mathf.PI` stripped from `DummyDll` constants (`JudgementDebug`, `SineChannel`), and `__TargetShadowed` subclass mismatch on `ValueChannel`.
- Large-assembly wave 2 (`ArcCreate.Compose`, size-tiered `steps=30/50`, `concurrency=16`, `53m 51s` incl. Gameplay retry):
  - `14-ArcCreate.Gameplay-retry.yaml` (`1/2` passed: `ShortNoteGroup<Note>` passed in `137s`; `ImageController` blocked by inlined private `Controller.isPersistent` setter → closed via `audit-verified/surgical-fix`).
  - `12-ArcCreate.Compose-errors-std.yaml` (`97/99` passed, `33.46M` tok = `338k`/class; 2 step-capped at 30 steps, both passed in `15-ArcCreate.Compose-retry.yaml`).
  - `13-ArcCreate.Compose-errors-large.yaml` (`40/40` passed, `27m 22s`, `88.77M` tok).
- Clean-class wave (`16..24-*-clean.yaml`, `steps=25`, `concurrency=16`, `~29m` total):
  - Filtered out `22` zero-method POD/const-only types (`Constants`, `Ports`, `20` data structs in `Gameplay`/`Compose`).
  - `148/149` clean classes auto-passed (`CanvasController` hit the exact same `Controller.isPersistent` bug as `ImageController` → closed via `audit-verified/surgical-fix`).
- **Stage 2 Grand Totals (`9/9` primary assemblies, `654` `.cs` files)**:
  - **`class-reconstruct`**: `540/540` classes (`538` auto-passed = `99.63%`, `2` `audit-verified/surgical-fix` + `4` `implicit operator` surgical fixes); `544` worker runs; **`313.72M` tokens** (`23.24M` in + `284.49M` cache read [`90.7%` hit rate] + `4.58M` reasoning + `1.41M` out; `576.7k` avg/run, `~250k` median).
  - **`class-polish`**: **`654/654` files passed (`100%`)** after F15 fix; `1,162/1,633` renames, `2,607` XML comments; **`26.98M` tokens** (`~41k`/file, `42m 24s` total; plus `41.15M` wasted prior to catching F14/F15).
  - **`polished-cs/extract.sh` & `lowered-cs/extract.sh`**: `9/9` assemblies materialized with **`0` compile errors, `0` IL diffs, and `0` C# `9.0` syntax/semantic errors**.

### Hard-Lock #2 — Unity Handoff
- Freeze tag: `unity-baseline-v1.2.68` on `76d8e1b`.
- Standalone Unity repo initialized on NTFS at `/mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project` (orphan branch `unity-project`, Git LFS enabled locally; `~89 MiB` tracked-candidate size across `Assets/`, `Packages/`, `ProjectSettings/`, `Tools/`).
- `unity-project-bootstrap` run:
  - Phase 1 (`prepare`): synced `ExportedProject` + `template/`, installed `16` `localAssemblies` (`7` OSS + `9` ArcCreate), replaced `6` external binary DLLs, removed `2` zero-ref stub DLLs, rebound all `16` local stub DLLs with **`0` unresolved script GUIDs**.
  - Phase 2 (`resolve-packages`): resolved `42` packages in `Library/PackageCache` (`9` configured UPM/Git packages).
  - Phase 3 (`rebind`): unpacked `17` TMP shaders, rebound `9` UPM stub DLLs (**`3,390` scripts remapped, `0` unresolved**; **`57` shaders remapped**).
  - Phase 4 (`verify-compile`): after fixing `ShellFileDialogs/Properties`, `Kyub.EmojiSearch.asmdef` `versionDefines`, `I18n.cs` `CS0104`, `UnityDynamicPanels` `v1.3.3`, and `ColorPicker.SetColorWithoutNotify`, Unity `2022.3.62f3` compiled cleanly with **`unityExitCode=0, errors=0`** (`37s`).
- Post-bootstrap diagnostics:
  - `./Tools/unity.sh audit`: `99` materials (`0` broken shaders), `0` missing scripts in all 5 Windows scenes (`Boot`, `Greeting`, `Storage`, `Compose`, `Gameplay`), `38` expected missing scripts in mobile-only scenes (`Select`, `Result`, `Remote`), plus `TMP_FontAsset.m_AtlasTextures` `MissingReferenceException` logged for Stage 3a.
  - `./Tools/unity.sh verify-shaders`: `86` shaders compiled (`0` errors); `73` AssetRipper `DummyShader` stubs remain in `Assets/Shader/` (`30` package/built-in/OSS + `43` custom shaders) for Stage 3a recovery.

### Stage 3a — Unity Project Recovery
- Initial bootstrap commit on NTFS (`unity-project` orphan branch): `448f954` (`3,377` files, `~89 MiB`, `16s`).
- Third-party shader/compute & font repair (`dc0fd70`):
  - Remapped `12/12` `PostProcessing` ComputeShaders (`Assets/ComputeShader/*.asset` → `com.unity.postprocessing@3.4.0`), removed `30` zero-ref package dummy shaders + `12` dummy compute assets, replaced `UI_ColorPicker.shader` from upstream OSS.
  - Fixed all `10` dynamic `TMP_FontAsset` atlases via `Assets/Editor/SfmFixDynamicFonts.cs` (`MissingReferenceException` in `audit-project.log`: `0`).
- Custom shader recovery (`dc0fd70`):
  - Installed `vendor/3dmigoto` (`cmd_Decompiler v1.4.10`); extracted and decompiled `122/122` DXBC subprograms across all `42` custom shaders (`0` failures).
  - Spawned 4 parallel subagents (`Custom/BlendModes/*` 16, `Gameplay/*` core 7, `Gameplay/*` FX + `Compose/*` 8, `Sprites/*` + `UI/*` + `Particles/Grid` 11; `~4.5m` wall-clock).
  - `./Tools/unity.sh verify-shaders`: **`56/56` shaders passed (`errorShaders=0, totalErrors=0, totalWarnings=0`)**, **`0` `DummyShader` files remaining**.
- Build & smoke-test (`f115f6e`):
  - `./Tools/unity.sh build`: `Result=Succeeded, Backend=Mono2x, Errors=0, Size=120,630,080 bytes` (`37s` initial, `3.3s` incremental).
  - Live 12-second launch smoke-test (`player-smoke.log`): `ALIVE=True`, `TITLE=ArcCreate`, `Shader warmup: 80 shaders 2012 combinations 0.220s`, **`0` startup errors** across `10,593` frames after guarding duplicate MoonSharp operator registration in `LuaArithmetic.cs`.
- Final Two-Phase Bug Hunting (`6e8f3f6`, `40bd16a`):
  - **Phase A (3 parallel static audit subagents)**: caught and fixed `Easing.InConst` `extern` crash, `DynamicPanels` fork + `Resources/` shadowing, `SimpleFileBrowser v1.6.6` pre-TMP vendoring + `Resources/` shadowing, `NotoSans-Regular SDF Overlay.mat` dangling `_MainTex`, `ColorPicker` classic `image.material` lifecycle, `PanelLayoutManager` fresh-install NRE & duplicate check & shutdown NRE, `GameplayManager`/`GameplayViewport` shutdown NRE, `StorageData` infinite loop, `FileImportManager` `UnityWebRequest.Get`, `TimingGrid.OnDestroy` leak, `SFB`/`ShellFileDialogs` save extension, `ResizeCursor` + static SDF atlas compression (`6e8f3f6`).
  - **Phase B (live Original via `profiles/vanilla` vs Rebuilt 1280×720 parity subagent)**: verified `0` runtime/shutdown errors in Rebuilt (vs `2` shutdown NREs in Original), pixel-identical dark theme/tabs/localization/TMP fonts/3D viewport/Layout & New Project modals, and caught `63` tight-trimmed standalone `Assets/Sprite/*.asset` files stretching UI logos/icons. Remapping `229` refs to native `Texture2D` sprites (`40bd16a`) brought main Compose screen diff to **`0` pixels `>15/255` (`0.0000%`, `MAE 0.0945/255`)** and Welcome modal screen to `MAE 0.1061/255` (`max_diff=22`).

### Stage 3b — Runtime Mods & Profiles
- Built `mods/mixa3607--UnityExplorer/build.sh` (`2.6s`, Docker Buildx cached).
- Authored real ArcCreate IL2CPP mod `Sfm.Mods.ComposeTweaks` (`mods/mixa3607--SfmMods/src/Mods.ComposeTweaks/`) hooking `ArcCreate.Compose.ComposeManager.UseGameplay` via Harmony, reading `ArcCreate.Settings.Locale`, supporting live `TargetFrameRateOverride` (hot-reloadable via `ConfigReloader`), and displaying native in-game toasts via `Services.Popups.Notify`.
- `dotnet build/test/publish src/Sfm.Mods.slnx -c Release`: `0 Warning(s), 0 Error(s)`, `2/2` tests passed (`3.2s`).
- Wired `profiles/compose-tweaks/profile.yaml` and verified live on Windows NTFS via `./tools/sfm-tools.sh profile run/status/stop`:
  - Synced `310` files + patched `2` BepInEx configs in `3s`.
  - `BepInEx/LogOutput.log` confirmed all 3 plugins loaded cleanly (`UnityExplorer 4.13.6`, `Sfm.Mods.ConfigReloader 0.1.0`, `Sfm.Mods.ComposeTweaks 0.1.0`) and `ComposeManager.UseGameplay` Harmony postfix fired in-game (`Displayed startup toast: 'SFM ComposeTweaks active (ArcCreate 1.2.68)'`).

## End-to-End Effort & Time Summary

| Metric | Value | Notes |
| --- | --- | --- |
| **Total pipeline wall-clock** | **~6h 35m** | Stage 0 (`3m`) + Stage 1 (`21m`, IDA `18.5m`) + Stage 2 (`5h 04m`) + Hard-Lock #2 (`22m`) + Stage 3a (`42m`, incl. `29m` Phase A+B bug hunting) + Stage 3b (`2m`) |
| **Stage 2 batch worker spend (`opencode-go/deepseek-v4.1-flash`)** | **381.9M tokens total** (`340.7M` clean + `41.2M` wasted pre-F15) — **12.5% of a $10/mo subscription quota (~$1.25 effective)** | `class-reconstruct`: `313.7M` (`90.7%` cache read, `544` runs, `~250k` median / `577k` avg); `class-polish`: `27.0M` clean (`~41k`/file, `654/654` passed) |
| **Orchestrator & subagent spend (Stages 0–3b)** | **Unquantified share of a $20/mo Google AI Pro subscription (`Gemini 4 Neon`)** (`$0` direct pay-per-token API) | Main session fit within **2 `/compact` cycles** + **8 clean-room subagents** (`4` shader reconstructors, `3` Phase A static bug hunters, `1` Phase B live parity verifier); post-cutoff upstream-diff research used `6` additional subagents |
| **Total operator interventions** | **~14 decisions / ~10–15 min active human time** | Baseline mode, `Assembly-CSharp` fix, NTFS `profiles.localDir` alarm, interactive `game.local.yaml` (`2m 17s`), `ida-db` gitignore, OSS exclusion, `config/runs/`, `concurrency=16` + step caps, F15 fix approval, orphan+LFS handoff, >50 MB Unity commit approval, subagent delegation policy, Phase A+B bug-hunting gate |
| **Toolkit friction items logged** | **26 (`F01`–`F26`)** | Full evidence recorded above for the upcoming backport/regression pass |

## Skill Development Tracker

| Skill | Target Stage | Status | Notes |
| --- | --- | --- | --- |
| `sfm-pipeline` | Entry point / orchestrator | `refined` | `.agents/skills/sfm-pipeline/SKILL.md` (routes to all 6 stage skills + lock boundaries) |
| `sfm-stage0-onboarding` | Stage 0 | `refined` | `.agents/skills/sfm-stage0-onboarding/SKILL.md` (interactive `game.local.yaml` interview + NTFS locality checks + Mode A/B baseline) |
| `sfm-stage1-extraction` | Stage 1a + 1b | `refined` | `.agents/skills/sfm-stage1-extraction/SKILL.md` (4-wave schedule, IDA exclusivity, NTFS guard, LFS vs gitignore+`.bak`, `.asmdef` triage) |
| `sfm-stage2-source-loop` | Stage 2 | `refined` | `.agents/skills/sfm-stage2-source-loop/SKILL.md` (OSS exclusion vs full run, `300k`/class budget, `config/runs/`, `measure.py`, RAM sizing, size-tiered step caps, `notes.jsonl` audit) |
| `sfm-unity-handoff` | Hard-Lock #2 | `refined` | `.agents/skills/sfm-unity-handoff/SKILL.md` (submodule vs orphan branch, LFS toggle, `primaryAssembly: null`, OSS plugin staging, compile + audit baseline) |
| `sfm-stage3-unity-recovery` | Stage 3a | `refined` | `.agents/skills/sfm-stage3-unity-recovery/SKILL.md` (ComputeShader rebind, dynamic TMP font fixer, 3Dmigoto Unity 2022.3, subagent delegation gate, final Phase A static + Phase B live parity bug-hunting gates) |
| `sfm-stage3-mods` | Stage 3b | `refined` | `.agents/skills/sfm-stage3-mods/SKILL.md` (BepInEx IL2CPP mod authoring, `SfmMods` targets/analyzers, UnityExplorer, NTFS layered profiles + `LogOutput.log` verification) |
