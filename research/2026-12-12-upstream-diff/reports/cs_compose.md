# C# Reconstruction Fidelity Audit: `ArcCreate.Compose` (+ `ArcCreate.Selection` Exclusion)

- **Upstream baseline**: `/mnt/d/SFM/Arcthesia--ArcCreate` (tag `1.2.68`, commit `2843612f`)
- **Recovered Unity project**: `/mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project` (tag `unity-clean-room-cutoff-v1.2.68`, commit `40bd16a`)
- **Stage 2 output**: `extracted/lowered-cs/output/ArcCreate.Compose/`
- **Machine-readable companion**: [`cs_compose.json`](cs_compose.json)

---

## 1. Executive Summary & Criticality Matrix

All **230** recovered game C# files in `ArcCreate.Compose` (plus generated `SfmReconstructionAttribute.cs`, covering all **246** common types with **0** upstream-only types) were systematically compared against upstream across method signatures, call graphs, member writes, event subscriptions, field initializers, numeric/string literals, enums, attributes (`[SerializeField]`, MoonSharp, EmmySharp, Navigation), preprocessor directives, and control flow.

| Metric | D0 | D1 | D2 | D3 | D4 | Total |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **Files by Drift (`D`)** | **25** (10.9%) | **192** (83.5%) | **10** (4.3%) | **3** (1.3%) | **0** (0.0%) | **230** |
| | **P0** | **P1** | **P2** | **P3** | **P4** | **Total** |
| **Files by Pain (`P`)** | **219** (95.2%) | **3** (1.3%) | **7** (3.0%) | **1** (0.4%) | **0** (0.0%) | **230** |

### Key Structural Invariants Verified (All 230 Files)
- **Types**: `246 / 246` upstream types present (`0` missing). Only 2 synthetic types exist in recovered (`Sfm.ReconstructionAttribute` and `ArcCreate.Compose.Components.UnityWebRequestAsyncOperationAwaitable`).
- **Enums**: `0` discrepancies in enum names, underlying types, member names, or numeric values.
- **Unity Serialization**: `0` missing or extra `[SerializeField]` fields across all MonoBehaviours.
- **MoonSharp & EmmySharp Metadata**: `0` missing `[MoonSharpUserData]`, `[MoonSharpHidden]`, `[EmmySingleton]`, `[EmmyGroup]`, `[EmmyDoc]`, `[EmmyChoice]`, `[EmmyAlias]`, or `[EmmyDeprecated]` attributes across all 42 `Macros` files.
- **Unrecoverable / Stubbed Methods (`D4`)**: `0`.
- **Dominant Failure Mode**: **9 of the 10 functional regressions** (`CCM-02` through `CCM-10`) stem from a single systemic root cause — **IL2CPP/Cpp2IL exception-handler (`try`/`catch`/`finally`) loss** during Stage 1/2. Only **1** regression (`CCM-01`, `FrameRenderer.cs`) is a dropped statement during Stage 2 reconstruction, though it is the highest-impact defect (`D3/P3`, breaking video export completely).

---

## 2. Subsystem Breakdown

| Subsystem | Files | D0 | D1 | D2 | D3 | D4 | P0 | P1 | P2 | P3 | P4 | Notable Findings |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| `(root)` | 6 | 1 | 5 | 0 | 0 | 0 | 6 | 0 | 0 | 0 | 0 | Clean (`ComposeManager`, `EasterEggs`, `Values`, etc.) |
| `Components` | 34 | 1 | 31 | 2 | 0 | 0 | 33 | 1 | 0 | 0 | 0 | `CCM-10` (`PanelLayoutManager`), `CCM-12` (`GameplayViewport`), `SYS-06` (`ImageFileSelectField`) |
| `Cursor` | 2 | 1 | 1 | 0 | 0 | 0 | 2 | 0 | 0 | 0 | 0 | `SYS-05` (`#if UNITY_EDITOR TestCursor` stripped) |
| `Editing` | 8 | 0 | 8 | 0 | 0 | 0 | 8 | 0 | 0 | 0 | 0 | Clean (`Clipboard`, `Dragging`, `Measurer`, `Mirror`, `NoteCreation`, `NotePallete`) |
| `EventsEditor` | 23 | 3 | 19 | 0 | 1 | 0 | 21 | 1 | 1 | 0 | 0 | `CCM-02` (`ScenecontrolLuaEnvironment`), `CameraTable` (`D1/P1` inlined `Mathf.Round`) |
| `Grid` | 14 | 5 | 7 | 2 | 0 | 0 | 13 | 0 | 1 | 0 | 0 | `CCM-06` (`LuaVerticalGridSettings`), `CCM-11` (`TimingGrid` Stage 3a fix) |
| `History` | 8 | 2 | 6 | 0 | 0 | 0 | 8 | 0 | 0 | 0 | 0 | Clean — 100% semantically 1:1 across all undo/redo commands |
| `Macros` | 42 | 2 | 38 | 2 | 0 | 0 | 40 | 0 | 2 | 0 | 0 | `CCM-04` (`MacroLuaEnvironment`), `CCM-05` (`Persistent`), `LuaTimingGroup.Delete` (`D1/P0`) |
| `Navigation` | 29 | 5 | 24 | 0 | 0 | 0 | 29 | 0 | 0 | 0 | 0 | Clean (`KeybindUtils` 1417L expanded dict, all 3 regexes exact) |
| `Popups` | 16 | 1 | 15 | 0 | 0 | 0 | 16 | 0 | 0 | 0 | 0 | Clean (property setter inlining only) |
| `Project` | 26 | 2 | 23 | 1 | 0 | 0 | 25 | 1 | 0 | 0 | 0 | `CCM-09` (`Startup`); `Exporter`/`ExportUI`/`RawEditor`/`ChartAnalyzer`/`ProjectService` clean |
| `Remote` | 2 | 0 | 1 | 0 | 1 | 0 | 1 | 0 | 1 | 0 | 0 | `CCM-03` (`RemoteService`), `SYS-06` (`SwitchToMainThreadAsync`) |
| `Rendering` | 5 | 0 | 2 | 2 | 1 | 0 | 3 | 0 | 1 | 1 | 0 | `CCM-01` (`FrameRenderer` **D3/P3**), `CCM-08` (`RenderSetting`), `CCM-13` (`VideoRenderService`) |
| `Selection` | 6 | 1 | 4 | 1 | 0 | 0 | 5 | 0 | 1 | 0 | 0 | `CCM-07` (`InspectorMenu`); `SelectionService` & `NoteRaycaster` clean |
| `Timeline` | 9 | 1 | 8 | 0 | 0 | 0 | 9 | 0 | 0 | 0 | 0 | Clean (`TicksDisplay`, `TimestampMarker`, `WaveformDisplay`, `TimelineService`, `Marker`) |
| **Total** | **230** | **25** | **192** | **10** | **3** | **0** | **219** | **3** | **7** | **1** | **0** | |

---

## 3. All `D2` and `D3` Findings

### `D3` — Material Runtime / Editor / Export Divergences

#### `CCM-01` — `Rendering/FrameRenderer.cs` (`D3 / P3`) — Missing `RedirectStandardOutput = true` breaks video export completely
- **Origin**: Stage 2 (`class-reconstruct` / `class-polish`, dropped property assignment)
- **Upstream**: `Scripts/Compose/Rendering/FrameRenderer.cs` L295–315
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Rendering/FrameRenderer.cs` L265–286
- **Evidence**: Upstream sets `RedirectStandardInput = true`, `RedirectStandardError = true`, and **`RedirectStandardOutput = true`** (U304) on `ProcessStartInfo` before calling `ffmpegProcess.BeginOutputReadLine()` (U314). Recovered sets `RedirectStandardInput` (R270) and `RedirectStandardError` (R271), **omits `RedirectStandardOutput = true`**, and still calls `process.BeginOutputReadLine()` (R285).
- **Impact**: In .NET/IL2CPP, `Process.BeginOutputReadLine()` unconditionally throws `InvalidOperationException` when `RedirectStandardOutput == false`. `RenderVideo()` catches this at R99, logs `Compose.Exception.Render.FFmpeg.Start`, disposes `ffmpegProcess`, and then fails in the frame loop (`R138: !ffmpegProcess.HasExited`). **Every video export fails immediately.**

#### `CCM-02` — `EventsEditor/ScenecontrolLuaEnvironment.cs` (`D3 / P2`) — Dropped `try/catch` breaks numeric `argCount` overload of `addScenecontrol`
- **Origin**: Stage 1/2 (Cpp2IL/IL2CPP exception-handler loss)
- **Upstream**: `Scripts/Compose/EventsEditor/Scenecontrol/ScenecontrolLuaEnvironment.cs` L112–127
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/EventsEditor/ScenecontrolLuaEnvironment.cs` L90–92
- **Evidence**: Upstream wraps `argNames.Table.Values.Select(val => val.String).ToArray()` in `try { ... } catch { int count = (int)Math.Round(argNames.Number); ... }` so Lua scripts can call `addScenecontrol("mytype", 3, fn)` with a numeric parameter count (auto-generating `"1"`, `"2"`, `"3"`) instead of a table of names. Recovered unconditionally accesses `argNames.Table.Values` at R90 with no `try/catch`.
- **Impact**: Any chart scenecontrol script using the numeric-count form of `addScenecontrol` throws `NullReferenceException` when loading the chart's scenecontrol scripts.

#### `CCM-03` — `Remote/RemoteService.cs` (`D3 / P2`) — Dropped `try/catch` in `StartSession` locks manual-IP UI on connection failure
- **Origin**: Stage 1/2 (Cpp2IL/IL2CPP async exception-handler loss)
- **Upstream**: `Scripts/Compose/Remote/RemoteService.cs` L187–198
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Remote/RemoteService.cs` L209–226
- **Evidence**: Upstream wraps `await channel.SetupSender(ipAddress, Ports.Gameplay, code)` in `try/catch (Exception e)` which logs the error, shows `Remote.Exception.InvalidIP`, calls `channel?.Dispose()`, resets `SetState(RemoteState.Idle)` (which re-enables `manualIPButton` and `manualIPField`), and returns. Recovered awaits `channel.SetupSender(...)` at R217 without `try/catch`.
- **Impact**: If manual-IP connection fails (unreachable host / wrong IP), `manualIPButton` and `manualIPField` remain permanently disabled (`interactable = false` from R176–177), `channel` leaks, no error notification appears, and an unobserved UniTask exception escapes.

---

### `D2` — Subtle Behavioral, Exception-Handling, and Stage 3a Fix Drifts

#### `CCM-04` — `Macros/MacroLuaEnvironment.cs` (`D2 / P2`) — Dropped `finally` block leaks macro picker selection on error
- **Origin**: Stage 1/2 (Cpp2IL/IL2CPP async `finally` loss)
- **Upstream**: `Scripts/Compose/Macros/MacroLuaEnvironment.cs` L171–178
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Macros/MacroLuaEnvironment.cs` L195–201
- **Evidence**: Upstream clears `picker.Selected = null;` inside `finally` (U175–178) so it runs even when `catch (Exception e)` rethrows (U173). Recovered places `picker.Selected = null;` *after* `try/catch` (R200); when a Lua macro throws, R197 rethrows before R200 executes, leaving the failed macro highlighted as selected/active in the macro picker UI.

#### `CCM-05` — `Macros/Persistent.cs` (`D2 / P2`) — Dropped `try/catch` in `Persistent.Get` breaks Lua `pcall`/`xpcall` error wrapping
- **Origin**: Stage 1/2 (Cpp2IL/IL2CPP exception-handler loss)
- **Upstream**: `Scripts/Compose/Macros/API/Persistent.cs` L96–104
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Macros/Persistent.cs` L109–113
- **Evidence**: Upstream wraps `script.DoString("return " + row.Value)` in `try/catch (Exception e) { throw new ScriptRuntimeException(e.ToString()); }` so Lua macros can handle malformed persisted values with `pcall`/`xpcall` (matching the `[EmmyDoc]` contract at U83–84). Recovered calls `script.DoString(code)` unwrapped at R112, allowing non-`ScriptRuntimeException` errors (e.g., `SyntaxErrorException`) to bypass Lua `pcall`.

#### `CCM-06` — `Grid/LuaVerticalGridSettings.cs` (`D2 / P2`) — Dropped `try/catch` leaks `InstructionLimitReachedException`
- **Origin**: Stage 1/2 (Cpp2IL/IL2CPP exception-handler loss)
- **Upstream**: `Scripts/Compose/Grid/Vertical/LuaVerticalGridSettings.cs` L15–23
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Grid/LuaVerticalGridSettings.cs` L34–38
- **Evidence**: Upstream's constructor catches `InstructionLimitReachedException` and rethrows `new ComposeException(e.Message)` (for clean error reporting in `GridService`). Recovered drops the `try/catch`, letting `InstructionLimitReachedException` escape raw if a custom vertical-grid Lua script triggers the instruction limit.

#### `CCM-07` — `Selection/InspectorMenu.cs` (`D2 / P2`) — Dropped `try/catch` leaves invalid formula text unreset in Inspector
- **Origin**: Stage 1/2 (Cpp2IL/IL2CPP exception-handler loss)
- **Upstream**: `Scripts/Compose/Selection/InspectorMenu.cs` L543–662
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Selection/InspectorMenu.cs` L564–703
- **Evidence**: Upstream wraps `ModifyNotesFloatProperty` in `try { ... } catch { Rebuild(); throw; }` so typing an invalid `=...` formula resets the input field back to the note's real value via `Rebuild()`. Recovered drops the `try/catch`, leaving the invalid expression string stuck in the UI input field after `Evaluator.Calculate` throws.

#### `CCM-08` — `Rendering/RenderSetting.cs` (`D2 / P2`) — Dropped `try/catch` in `LoadSettings` crashes on corrupt PlayerPrefs JSON
- **Origin**: Stage 1/2 (Cpp2IL/IL2CPP exception-handler loss)
- **Upstream**: `Scripts/Compose/Rendering/RenderSetting.cs` L78–85
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Rendering/RenderSetting.cs` L79–83
- **Evidence**: Upstream catches deserialization exceptions around `JsonConvert.DeserializeObject<Dictionary<string, RenderSetting>>(data)` and resets `settings = DefaultSettings`. Recovered omits the `try/catch`; malformed JSON in `Compose.RenderSettings.DefaultSettings` throws an unhandled `JsonException` during `VideoRenderService.Awake()`. (Empty/absent PlayerPrefs still fall back safely via R88 `settings == null || settings.Count == 0`.)

#### `CCM-09` — `Project/Startup.cs` (`D2 / P1`) — Dropped `try/catch` in `AssignRecentProjects` crashes on corrupt recent-projects JSON
- **Origin**: Stage 1/2 (Cpp2IL/IL2CPP exception-handler loss)
- **Upstream**: `Scripts/Compose/Project/Startup/Startup.cs` L78–98
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Project/Startup.cs` L86–103
- **Evidence**: Upstream wraps `JsonConvert.DeserializeObject<List<string>>(recentProjectsPrefs)` and recent-button assignment in `try { ... } catch { }`. Recovered drops the `try/catch`, so corrupted `Startup.RecentProjects` PlayerPrefs throws in `Startup.Awake()`.

#### `CCM-10` — `Components/PanelLayoutManager.cs` (`D2 / P1`) — Dropped `try/catch` in `LoadCustomLayouts` + Stage 3a fixes over upstream bugs
- **Origin**: Stage 1/2 (dropped `try/catch` + inlined `labelInput` clear) + Stage 3a (intentional bug fixes)
- **Upstream**: `Scripts/Compose/Components/PanelLayoutManager.cs` L31–40, L103–116, L144–147, L164–183
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Components/PanelLayoutManager.cs` L60–68, L127–145, L178–186, L207–219
- **Evidence**: See Section 4 below for the full 3-way evaluation. Residual minor risk (`P1`): malformed non-empty JSON in `Compose.CustomPanelLayout` still throws `JsonException` because upstream's `try/catch` (U172–182) was not restored.

#### `CCM-11` — `Grid/TimingGrid.cs` (`D2 / P0`) — Stage 3a fix for genuine upstream `OnDestroy()` event leak (`+=` -> `-=`)
- **Origin**: Stage 3a intentional fix
- **Upstream**: `Scripts/Compose/Grid/Timing/TimingGrid.cs` L190
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Grid/TimingGrid.cs` L190
- **Evidence**: Upstream L190 literally contains the bug `gameplayData.AudioClip.OnValueChange += OnAudioChange;` inside `OnDestroy()`. `lowered-cs` faithfully reproduced `+=`, and Stage 3a fixed it to `-=`. Strictly improves behavior (`P0`).

#### `CCM-12` — `Components/GameplayViewport.cs` (`D2 / P0`) — Stage 3a destroyed-object guard (`HasLiveGameplay`)
- **Origin**: Stage 3a intentional lifecycle hardening
- **Upstream**: `Scripts/Compose/Components/GameplayViewport.cs` L19, L46, L56
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Components/GameplayViewport.cs` L27–28, L33, L49, L57
- **Evidence**: Replaces `Services.Gameplay != null` with `HasLiveGameplay` (`!(Services.Gameplay is UnityEngine.Object unityObj) || unityObj != null`) to prevent `MissingReferenceException` on destroyed `IGameplayControl` during scene teardown (`P0`).

#### `CCM-13` — `Rendering/VideoRenderService.cs` (`D2 / P0`) — Redundant `DefaultSettings` PlayerPrefs write in `OnDestroy()`
- **Origin**: Stage 2 (IL2CPP inlining artifact of `RenderSetting.SaveSettings()`)
- **Upstream**: `Scripts/Compose/Rendering/VideoRenderService.cs` L230
- **Recovered**: `Scripts/ArcCreate.Compose/ArcCreate/Compose/Rendering/VideoRenderService.cs` L271–274
- **Evidence**: Upstream calls only `RenderSetting.SaveSettings();`. Recovered first serializes `RenderSetting.DefaultSettings` into PlayerPrefs (R271–273) and then immediately calls `RenderSetting.SaveSettings()` on R274, overwriting both keys with the real `settings`. Final persisted values are identical (`P0`). (Note: Upstream's own `OnDestroy` subscription typos at U231 `ffmpegPathField.OnValueChanged += OnFFmpegPath` and U243 `cancelButton.onClick.AddListener(OnCancelRenderButton)` were faithfully reproduced at R275 and R287.)

---

## 4. Stage 3a Fixes & `UnityWebRequestAsyncOperationAwaitable` Evaluation

Comparing `extracted/lowered-cs/output/ArcCreate.Compose/` against `unity-project/Assets/Scripts/ArcCreate.Compose/` across all 231 `.cs` files confirms that **exactly 3 files** were edited in Stage 3a (`GameplayViewport.cs`, `PanelLayoutManager.cs`, `TimingGrid.cs`). `ImageFileSelectField.cs` was untouched in Stage 3a.

| File | `lowered-cs` (Stage 2) | `unity-project` (Stage 3a) | `upstream` (1.2.68) | Assessment |
| :--- | :--- | :--- | :--- | :--- |
| **`Components/GameplayViewport.cs`** | `if (Services.Gameplay != null)` in `Update`/`OnEnable`/`OnDisable` (1:1 with upstream) | Added `HasLiveGameplay` checking Unity destroyed-object lifetime on `IGameplayControl` | Plain `Services.Gameplay == null` interface check (U19/46/56) | **Valid hardening (`D2/P0`)**: Prevents `MissingReferenceException` during scene unload; identical during active play. |
| **`Components/PanelLayoutManager.cs`** | Faithfully reproduced upstream's missing `return false;` in `IsValidName`; dropped `try/catch` in `LoadCustomLayouts` (exposing NRE on fresh install because `LoadCustomLayouts` returned `null` when key was absent); unguarded `OnDestroy`; inlined `TMP_InputField` clear in `OnSaveLayoutButton` | Added `return false;` in `IsValidName` (R64); changed `LoadCustomLayouts` to `!string.IsNullOrEmpty(json)`, null-checked `serializedLayouts`, returned `new Dictionary<string, byte[]>()` instead of `null`; added `isQuitting` + null guards in `OnDestroy`/`SaveLayoutForNextSession` | `IsValidName` (U31–40) **genuinely forgot `return false;`** (overwriting `reason` to `""` and returning `true`); `LoadCustomLayouts` (U164–183) returned `null` if `data == null` and relied on `try/catch` for `""`/corrupt JSON | **Fixes 1 real upstream bug + 1 Stage 1/2 fresh-install crash + shutdown NREs (`D2/P1`)**: Only residual gap is missing `try/catch` around `JsonConvert.DeserializeObject` for corrupt non-empty JSON. |
| **`Grid/TimingGrid.cs`** | Faithfully reproduced `gameplayData.AudioClip.OnValueChange += OnAudioChange;` in `OnDestroy()` (R190) | Fixed R190 `+=` to `-=` | U190 **literally has `+=`** in `OnDestroy()` (real upstream event leak bug; both also omit unsubscribing `BeatlineDensity`) | **Fixes a genuine upstream bug (`D2/P0`)**: Clean improvement with zero downside. |
| **`Components/ImageFileSelectField.cs`** | Already contained `private readonly struct UnityWebRequestAsyncOperationAwaitable : ICriticalNotifyCompletion` (R67–103) | Byte-identical to `lowered-cs` | U51 directly calls `await request.SendWebRequest();` via UniTask extension method | **Semantically 1:1 (`D1/P0`)**: Zero-allocation `readonly struct` forwarding `IsCompleted`/`OnCompleted`/`UnsafeOnCompleted`/`GetResult` directly to `UnityAsyncExtensions.GetAwaiter(operation)`. |

---

## 5. Systemic `D1` Categories (192 Files)

| ID | Category | Scope | Pain | Notes |
| :--- | :--- | :--- | :---: | :--- |
| `CCM-SYS-01` | `[Sfm.Reconstruction]` provenance + XML docs | 197 / 230 files + `SfmReconstructionAttribute.cs` | `P0` | Stage 2 metadata; 33 simple interfaces/enums/structs omit it (25 pure `D0`). |
| `CCM-SYS-02` | File/type layout splitting & partial merge | 14 split files (from 6 upstream) + `KeybindUtils.cs` (merged from 2 partials) | `P0` | `DialogField`/`DialogFieldType`, `MacroBuilder`/`FolderBuilder`/`Macro`/`Folder`, `Keybind`/`KeybindResponse`, `Notification`/`Severity`, `ButtonSetting`/`ButtonColor`, `SelectionService`/`SelectionMode`; `KeybindUtils.cs` expands dictionary initializer to 1,417L (all 3 regexes verified identical). |
| `CCM-SYS-03` | Constant folding, IL2CPP inlining & syntax lowering | 58+ files | `P0` (`P1` in `CameraTable.cs`) | Folded `Priority` sums, `Gameplay.Values.*`, `Ports.*`, `short.MaxValue -> 32767`; `$"..."` -> `string.Format`/concat; `switch` -> `if/else`; `CameraTable.BeginFreeCamera` R223–410 expands 6 `Mathf.Round` calls into ~180 lines of manual banker's rounding (`D1/P1`). Notably, `LuaTimingGroup.Delete()` R262–265 (`if (Instance == null) throw null;`) faithfully reflects IL2CPP dead-branch elimination of upstream's own NRE bug (`if (Instance == null && Instance.GroupNumber != 0)` at U244). |
| `CCM-SYS-04` | Explicit transitive interfaces & `[CompilerGenerated]` | 32 files | `P0` | `IEventSystemHandler` on 23 UI handlers, `IScenecontrolType` on 5 built-in scenecontrols, `[CompilerGenerated]` on 4 files (`Table`, `Row`, `ColorInputField`, `MarkerRange`). |
| `CCM-SYS-05` | Stripped `#if UNITY_EDITOR` / `#else` / `Profiler` | 4 files | `P0` | `CursorService.TestCursor`, `ScenecontrolLuaEnvironment` (`[EditorScope("TestLua")]`, parameterless ctor, `TestReimport`), `MacroLuaEnvironment.MacroDefFolder` non-Windows `#else` branch, and Release-stripped `Profiler.BeginSample/EndSample` in `FrameRenderer`. |
| `CCM-SYS-06` | Synthetic UniTask awaitable wrappers | 2 files | `P0` | `ImageFileSelectField.UnityWebRequestAsyncOperationAwaitable` and `RemoteService.SwitchToMainThreadAsync()`. |

---

## 6. Upstream-Only `ArcCreate.Selection` (64 Files) — Confirmed Excluded from Windows Builds

`ArcCreate.Selection` (`Assets/Scripts/Selection/`, **64 `.cs` files** implementing mobile song selection, result screen, greeting/title UI, and storage browsing) is **intentionally absent** from the Windows x64 baseline and is **not** a reconstruction gap:

1. **Assembly Platform Exclusion (`Assets/Scripts/Selection/ArcCreate.Selection.asmdef`)**: Explicitly declares:
   ```json
   "excludePlatforms": [
       "LinuxStandalone64",
       "macOSStandalone",
       "WindowsStandalone32",
       "WindowsStandalone64"
   ]
   ```
   By contrast, `Assets/Scripts/Compose/ArcCreate.Compose.asmdef` explicitly restricts to desktop via `"includePlatforms": ["Editor", "LinuxStandalone64", "macOSStandalone", "WindowsStandalone32", "WindowsStandalone64"]`.
2. **Platform Entry-Point Defines (`Assets/Scripts/SceneTransition/SceneNames.cs` L14–26)**: Under `#elif UNITY_STANDALONE`, `DefaultScene = ComposeScene` and `RequiredScenes = new string[0]` (whereas mobile/Editor boots into `GreetingScene` + `StorageScene`).
3. **Shared Build Settings (`ProjectSettings/EditorBuildSettings.asset` & `.github/workflows/release_public.yml`)**: All 8 scenes (`Boot`, `Compose`, `Gameplay`, `Remote`, `Select`, `Storage`, `Result`, `Greeting`) stay enabled in `EditorBuildSettings.asset` so CI can build `StandaloneWindows64`, `Android`, and `iOS` from one project, while Unity's asmdef platform filter strips `ArcCreate.Selection.dll` completely from Windows x64 IL2CPP builds (`original/files/`).
