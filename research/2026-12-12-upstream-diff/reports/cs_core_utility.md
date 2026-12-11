# C# Reconstruction Fidelity Audit: Core & Utility Assemblies (ArcCreate 1.2.68)

**Baseline comparison:**
- **Upstream:** `/mnt/d/SFM/Arcthesia--ArcCreate` (tag `1.2.68`, commit `2843612f`)
- **Recovered Unity project:** `/mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project` (tag `unity-clean-room-cutoff-v1.2.68`, commit `40bd16a`)
- **Pre-Stage-3a baseline:** `/home/mixa3607/REPOS/mixa3607/SFM-Demo-ArcCreate/extracted/lowered-cs/output/`
- **Machine-readable dataset:** `cs_core_utility.json`

## 1. Executive Summary & Per-Assembly `D × P` Distribution

All **190** non-synthetic recovered C# files across the 7 non-Gameplay/non-Compose first-party assemblies were audited directly against upstream — comprising the **189** files paired in `csharp_triage.json` plus `SceneTransition/ArcCreate/SceneTransition/SceneNames.cs`, which exists in both trees but was missed by `csharp_triage.json` due to a UTF-8 BOM on line 1 of upstream `SceneNames.cs`. (The 7 synthetic `SfmReconstructionAttribute.cs` files are excluded from file counts and tracked under systemic `D1` finding `CSU-24`.)

**Classification convention (`D0` vs `D1`):** Every recovered class carries the universal `[Sfm.Reconstruction(...)]` header and XML doc comments. Files whose executable logic, signatures, attributes, and structure are semantically 1:1 with idiomatic upstream C# are classified `D0`; files exhibiting structural reorganization (merged partials, 1-type-per-file splits), lowered C# idioms (expanded UniTask awaiters, inlined `Mathf.Clamp`/`Round`/`Lerp`/base ctors, `[CompilerGenerated]` auto-properties, ICF dead calls), or Windows-irrelevant stripped `#if` branches are classified `D1`.

### Drift (`D`) Breakdown by Assembly

| Assembly | Files | `D0` | `D1` | `D2` | `D3` | `D4` |
|---|---:|---:|---:|---:|---:|---:|
| `ArcCreate.ChartFormat` | 26 | 15 | 11 | 0 | 0 | 0 |
| `ArcCreate.Data` | 11 | 4 | 5 | 2 | 0 | 0 |
| `ArcCreate.Settings` | 13 | 4 | 9 | 0 | 0 | 0 |
| `ArcCreate.Storage` | 15 | 8 | 1 | 5 | 1 | 0 |
| `ArcCreate.Remote.Common` | 10 | 7 | 0 | 3 | 0 | 0 |
| `SceneTransition`\* | 23 | 15 | 6 | 2 | 0 | 0 |
| `ArcCreate.Utility` | 92 | 64 | 21 | 6 | 1 | 0 |
| **Total** | **190** | **117 (61.6%)** | **53 (27.9%)** | **18 (9.5%)** | **2 (1.1%)** | **0 (0.0%)** |

\*`SceneTransition` = 22 files in `csharp_triage.json` + `SceneNames.cs` (BOM-unmatched in triage).

### Pain (`P`) Breakdown by Assembly

| Assembly | Files | `P0` | `P1` | `P2` | `P3` | `P4` |
|---|---:|---:|---:|---:|---:|---:|
| `ArcCreate.ChartFormat` | 26 | 26 | 0 | 0 | 0 | 0 |
| `ArcCreate.Data` | 11 | 10 | 1 | 0 | 0 | 0 |
| `ArcCreate.Settings` | 13 | 13 | 0 | 0 | 0 | 0 |
| `ArcCreate.Storage` | 15 | 12 | 1 | 1 | 1 | 0 |
| `ArcCreate.Remote.Common` | 10 | 7 | 1 | 2 | 0 | 0 |
| `SceneTransition`\* | 23 | 21 | 0 | 2 | 0 | 0 |
| `ArcCreate.Utility` | 92 | 86 | 2 | 4 | 0 | 0 |
| **Total** | **190** | **175 (92.1%)** | **5 (2.6%)** | **9 (4.7%)** | **1 (0.5%)** | **0 (0.0%)** |

**Key takeaways:**
- **Zero `D4`/`P4` failures.** Every class, interface, enum, struct, and method across all 7 assemblies was reconstructed with zero stubs or broken types. `ArcCreate.ChartFormat` (26 files) and `ArcCreate.Settings` (13 files) achieved **0 `D2+` defects** — even faithfully reproducing upstream's own quirks (e.g., `split[2].Length` in `AffChartReader.ParseArc`, `"Scroll.Hozirontal"` in `Settings.cs`, `valid ? val : 1` for `judgeoffset*` in `RawTimingGroup.Parse`, unsigned `1916670891` constant-folded hash seed in `StorageUnit.GetHashCode`).
- **Only 2 `D3` runtime/API bugs exist:**
  1. `StorageData.SwitchToPlayScene` (`CSU-01`, `D3/P3`): drops `gameplay.ShouldNotifyOnAudioEnd = true` and `gameplay.EnablePauseMenu = true`, breaking end-of-song Result transition and score persistence in Play mode.
  2. `LuaRunner.GetCommonEmmySharp` (`CSU-02`, `D3/P2`): IL2CPP inlined `EmmySharpBuilder.ForThisAssembly()`, shifting `Assembly.GetCallingAssembly()` up one stack frame to the caller assembly instead of `ArcCreate.Utility`.
- **Exception-handling erosion is the dominant `D2` failure mode:** 5 of the 10 `P2`-level `D2` findings (`FileImportManager`, `MessageChannel`, `FileHoster`, `Shell`, `WaveformGenerator`) stem from Stage 2 dropping or shrinking `try/catch` blocks during native-to-C# reconstruction.

---

## 2. Evaluation of Stage 3a Edits (`lowered-cs` → `unity-project` vs Upstream)

Diffing `extracted/lowered-cs/output/` against `unity-project/Assets/Scripts/` across all 7 assemblies confirmed that **exactly 4 files** were modified in Stage 3a. Remarkably, **all 4 `lowered-cs` files matched upstream verbatim** at those sites — Stage 3a introduced zero regressions and actually fixed two latent upstream bugs:

| File & Method | `lowered-cs` (Pre-Stage-3a) | `unity-project` (Stage 3a) | Upstream (`1.2.68`) | Verdict (`D`/`P`) |
|---|---|---|---|---|
| `ArcCreate.Storage` `FileImportManager.cs:379` (`ImportFromUri`) | `new UnityWebRequest(uri)` | `UnityWebRequest.Get(uri)` | `new UnityWebRequest(uri)` (`FileImportManager.IO.cs:38`) | **Beneficial fix of latent upstream NRE** (`D2/P0`, `CSU-18`). `new UnityWebRequest(uri)` leaves `downloadHandler == null`, so line 42 (`req.downloadHandler.data`) throws `NullReferenceException` in upstream; `UnityWebRequest.Get(uri)` attaches a `DownloadHandlerBuffer`. |
| `ArcCreate.Storage` `StorageData.cs:308-312` (`GetAudioClipStreaming`) | `while (req.result == ConnectionError && req.downloadedBytes < 1024) await UniTask.NextFrame();` | Removed `while` loop | Same `while` loop (`StorageData.cs:252-255`) | **Beneficial fix of latent upstream infinite hang** (`D2/P0`, `CSU-19`). `ConnectionError` is terminal with `downloadedBytes == 0`, so upstream spins forever on audio load failure; removing it lets execution reach `if (!string.IsNullOrEmpty(req.error)) return null;`. |
| `ArcCreate.Utility` `I18n.cs:60` (`Initialize`) | `Settings.Locale.Value` | `ArcCreate.Settings.Locale.Value` | `Settings.Locale.Value` (`I18n.cs:45`) | **Exact semantic match** (`D0/P0`). Explicit namespace qualification to resolve `Settings` type ambiguity in Unity Editor compilation. |
| `ArcCreate.Utility` `LuaArithmetic.cs:32-35` (`SetupForBaseType<T>`) | Unconditional `AddMember(key, value)` | Guarded with `if (!HasMember(key))` (commit `f115f6e`) | Unconditional `AddMember(key, value)` (`LuaArithmetic.cs:32`) | **Defensive guard** (`D2/P0`, `CSU-20`). Prevents MoonSharp `ArgumentException` on duplicate member key if `SetupForBaseType<T>` runs more than once or a subclass already registers an `op_*` member. |

---

## 3. Itemized `D3` and `D2` Findings

### Material Runtime / API Divergences (`D3`)

- **`CSU-01` — `ArcCreate.Storage` / `StorageData.cs` (`D3/P3`, `stage2_reconstruct`)**
  - **Issue:** `SwitchToPlayScene` omits `gameplay.ShouldNotifyOnAudioEnd = true;` and `gameplay.EnablePauseMenu = true;`.
  - **Evidence:** Upstream `Assets/Scripts/Storage/StorageData.cs:325-336` sets both properties immediately after `await new GameplayLoader(...).Load(level, chart)` (and checks `if (rep is IGameplayControl gameplayControl)`). Recovered `Assets/Scripts/ArcCreate.Storage/ArcCreate/Storage/StorageData.cs:361-370` uses `rep.GetComponent<IGameplayControl>()` and omits both assignments. Because `Values.ShouldNotifyOnAudioEnd` defaults to `false` (`Values.cs:217`), `AudioService` never invokes `OnPlayComplete` at song end — breaking Result scene transition and `PlayHistory` score saving in Play mode. Leaving Compose mode (which clears `EnablePauseMenu`) also leaves Play mode's pause menu disabled.

- **`CSU-02` — `ArcCreate.Utility` / `LuaRunner.cs` (`D3/P2`, `stage2_reconstruct`)**
  - **Issue:** `GetCommonEmmySharp()` inlines `EmmySharpBuilder.ForThisAssembly()`, shifting `Assembly.GetCallingAssembly()` up one stack frame.
  - **Evidence:** Upstream `Assets/Scripts/Utility/Lua/LuaRunner.cs:100` calls `EmmySharpBuilder.ForThisAssembly()`, where `Assembly.GetCallingAssembly()` resolves `ArcCreate.Utility`. Recovered `Assets/Scripts/ArcCreate.Utility/ArcCreate/Utility/Lua/LuaRunner.cs:106-108` inlines `new EmmySharpBuilder(); Assembly callingAssembly = Assembly.GetCallingAssembly(); builder.AppendAssembly(callingAssembly);`, capturing the caller of `GetCommonEmmySharp()` (e.g., `ArcCreate.Compose` or `ArcCreate.Gameplay`) and omitting `ArcCreate.Utility`'s Lua types (`XY`, `XYZ`, `RGBA`, `HSVA`, `Convert`) from EmmyLua stubs.

### Subtle Behavioral, Exception-Handling, Metadata, and Editor-Runtime Drift (`D2`)

- **`CSU-03` — `ArcCreate.Storage` / `StorageData.cs` (`D2/P2`, `stage2_reconstruct`)**
  - `NotifyStorageChange()` (`StorageData.cs:204-205` vs upstream `:131-132`) writes `SelectedPack.Value = ...` and `SelectedChart.Value = ...` instead of `SetValueWithoutNotify(...)`, firing `OnValueChange` listeners prematurely before `OnStorageChange?.Invoke()`. Additionally, `GetLastSelectedChart` (`StorageData.cs:399` vs upstream `:363`) drops C# tuple element names `(LevelStorage level, ChartSettings chart)` → `(LevelStorage, ChartSettings)`.

- **`CSU-04` — `ArcCreate.Storage` / `FileImportManager.cs` (`D2/P2`, `stage2_reconstruct`)**
  - `CheckPackageImportInPersistentDirectory()` (`FileImportManager.cs:248-252` vs upstream `:299-308`) drops the `try { await ImportArchive(...); imported.Add(...); } catch (Exception e) { error += e.Message + "\n"; }` block, leaving `string error` dead and turning a single corrupt `.arcpkg` into an unhandled exception that aborts subsequent imports and `.imported` renames.
  - `ImportLevelArchive()` catch block (`FileImportManager.cs:451-454` vs upstream `FileImportManager.IO.cs:103-106`) deletes `FileStatics.TempPath` instead of `FileStatics.TempImportPath`, conflicting with the still-open `TempPath/importing.arcpkg` handle when called from `ImportFromUri`.

- **`CSU-05` — `ArcCreate.Remote.Common` / `MessageChannel.cs` (`D2/P2`, `stage2_reconstruct`)**
  - `ListenForData()` (`MessageChannel.cs:170-173` vs upstream `:159-163`) places `listener = new TcpListener(IPAddress.Any, listenOnPort); listener.Start();` *outside* the `try` block. A port-conflict `SocketException` crashes the listener thread unhandled and never invokes `OnError`. Also drops `catch (ThreadAbortException) {}`.

- **`CSU-06` — `ArcCreate.Remote.Common` / `FileHoster.cs` (`D2/P2`, `stage2_reconstruct`)**
  - `Listen()` (`FileHoster.cs:122-126` vs upstream `:113-122`) drops `try { ... } catch (Exception) {}` inside `while (true)`, so any transient `HttpListenerException` terminates the HTTP asset server thread permanently.

- **`CSU-07` — `ArcCreate.Remote.Common` / `BroadcastReceiver.cs` (`D2/P1`, `stage2_reconstruct`)**
  - `Receive()` (`BroadcastReceiver.cs:54-67` vs upstream `:59-67`) drops `catch (ThreadAbortException) { break; }` before `catch (Exception ex)`, logging a spurious `"Error receiving ..."` line whenever `Dispose()` aborts the receiver thread.

- **`CSU-08` — `SceneTransition` / `SceneNames.cs` & `SceneTransitionManager.cs` (`D2/P2`, `il2cpp_strip`)**
  - Upstream `SceneNames.cs:14-27` uses `#if UNITY_EDITOR` to set `DefaultScene = GreetingScene` and `RequiredScenes = { StorageScene }` (vs `ComposeScene` and empty array in `UNITY_STANDALONE`). Recovered `SceneNames.cs:24-33` hardcodes `"Compose"` and `new string[0]`, and `SceneTransitionManager.LoadDefaultScene()` (`SceneTransitionManager.cs:150-151` vs upstream `:163-164`) has the `const string` folded directly to `"Compose"`. Unity Editor play mode therefore boots `Compose` without `Storage` instead of `Greeting` + `Storage`, and fixing `SceneNames.cs` alone is insufficient without also un-folding `SceneTransitionManager.cs`.

- **`CSU-09` — `ArcCreate.Utility` / `LRUCache.cs` (`D2/P2`, `stage2_reconstruct`)**
  - Both `Get(K key)` and `Add(K key, V value)` (`LRUCache.cs:27, 58` vs upstream `:21, 35`) drop `[MethodImpl(MethodImplOptions.Synchronized)]`, removing thread synchronization from `cacheMap` / `lruList` mutations.

- **`CSU-10` — `ArcCreate.Utility` / `Shell.cs` (`D2/P2`, `stage2_reconstruct`)**
  - `OpenFileDialog(ExtensionFilter, ...)` (`Shell.cs:31-45` vs upstream `:34-55`) and `SaveFileDialog(ExtensionFilter, ...)` (`Shell.cs:74-87` vs upstream `:78-100`) drop their `try { ... } catch { return null; }` blocks, letting `StandaloneFileBrowser` exceptions escape uncaught.

- **`CSU-11` — `ArcCreate.Utility` / `WaveformGenerator.cs` (`D2/P2`, `stage2_reconstruct`)**
  - `EncodeTexture()` (`WaveformGenerator.cs:25-38` vs upstream `:22-42`) collapses `while (maxSize > 1024) { try { ... break; } catch { maxSize /= 2; } }` into a single unguarded `if (MaxTextureSize > MinTextureSize)` allocation at `16384`px width, failing on GPUs with `< 16384` max texture size.

- **`CSU-12` — `ArcCreate.Storage` / `FileStatics.cs` (`D2/P1`, `il2cpp_strip`)**
  - Stripped `#if UNITY_EDITOR` branches (`FileStatics.cs:17-37` upstream vs `:54-69` recovered) replace `.imported` / `.temporary` / `.checkimport` under `Application.dataPath` with `Application.persistentDataPath`, sharing persistent storage between Editor play mode and Standalone builds.

- **`CSU-13` — `ArcCreate.Data` / `ChartSettings.cs` (`D2/P1`, `stage2_reconstruct`)**
  - Lost C# tuple element names (`[TupleElementNames]`) on `ParseChartConstant()` (`(int diff, bool isPlus)` → `(int, bool)`, `ChartSettings.cs:173`) and `ParseDifficultyName(int)` (`(string name, string number)` → `(string, string)`, `ChartSettings.cs:180`).

- **`CSU-14` — `ArcCreate.Utility` / `SettingsInputFieldInteger.cs` (`D2/P1`, `stage2_reconstruct`)**
  - Added spurious `[SerializeField]` attributes to private runtime fields `input` and `setting` (`SettingsInputFieldInteger.cs:13-15` vs upstream `:10-11`).

- **`CSU-15` — `ArcCreate.Storage` / `StorageUnit.cs`, `CharacterStorage.cs`, `PackStorage.cs` (`D2/P0`, `stage2_reconstruct`)**
  - `ValidateSelf(out string reason)` assigns `reason = null` instead of `reason = string.Empty` on the `return true` path (`StorageUnit.cs:72`, `CharacterStorage.cs:65`, `PackStorage.cs:53`). Callers only inspect `reason` on `false`.

- **`CSU-16` — `ArcCreate.Data` / `Constants.cs` (`D2/P0`, `stage2_reconstruct`)**
  - `AndroidVersionCode` getter (`Constants.cs:35-38` vs upstream `:23-26`) lowers `using (var version = new AndroidJavaClass(...))` without `try/finally`, skipping `Dispose()` if `GetStatic<int>` throws (Android-only).

- **`CSU-17` — `ArcCreate.Utility` / `SettingsDropdown.cs` (`D2/P0`, `stage2_reconstruct`)**
  - `Dropdown` getter (`SettingsDropdown.cs:22` vs upstream `:18`) uses C# `dropdown ?? (dropdown = GetComponent<TMP_Dropdown>())` instead of Unity's overloaded `dropdown == null`, bypassing destroyed-object equality (mitigated by `[RequireComponent(typeof(TMP_Dropdown))]`).

- **`CSU-18`, `CSU-19`, `CSU-20` — Stage 3a Intentional Divergences (`D2/P0`, `stage3_fix`)**
  - See Section 2 (`FileImportManager.ImportFromUri`, `StorageData.GetAudioClipStreaming`, `LuaArithmetic.SetupForBaseType<T>`).

---

## 4. Systemic `D1` Patterns & Upstream-Only Editor/Test Inventory

### Systemic `D1` Patterns
- **`CSU-21` (`D1/P1`, `il2cpp_strip`) — Stripped Editor Scripts, Custom Inspectors, and NUnit Tests:**
  - **Upstream `Assets/Editor/` (9 files, absent in recovered):**
    - Custom Inspectors (6): `AnimatorEditor.cs` (`ScriptedAnimator`), `AudioServiceEditor.cs` (`AudioService`), `EffectServiceEditor.cs` (`ParticleService`), `I18nTextEditor.cs` (`I18nText`), `StorageEditor.cs` (`FileImportManager`), `WaveformDisplayEditor.cs` (`WaveformDisplay`).
    - Editor menu / build utilities (3): `EmmyTest.cs` (`[MenuItem("ArcCreate/TestEmmy/Scenecontrol")]`), `EntitlementsPostprocessStep.cs` (`[PostProcessBuild(2)]` iOS entitlements), `ScriptBatch.cs` (`[MenuItem]` Linux build helper).
  - **Embedded Editor type in `ArcCreate.Utility`:** `ArcCreate.Utility.FastInputFieldEditor` (`Assets/Scripts/Utility/Components/FastInputField.cs:462-473`) and the `#if UNITY_EDITOR PrefabUtility.IsPartOfPrefabAsset` guard (`:451-456`) were stripped. Without `FastInputFieldEditor`, Unity renders `FastInputField` with `UnityEngine.UI.InputFieldEditor`, hiding its 4 serialized fields (`horizontalScrollbar`, `verticalScrollbar`, `marginLeft`, `marginRight`) in Normal Inspector mode (`P1`).
  - **Upstream `Assets/Tests/` (6 NUnit files, absent in recovered, `P0`):** `ChartFormat/AffChartLineReaderTest.cs` (280L), `ChartFormat/ChartFileReaderTest.cs` (379L), `ChartFormat/ChartSerializerTest.cs` (250L), `Remote/MessagePackagerTest.cs` (123L), `Scenecontrol/KeyChannelTest.cs` (87L), `Scenecontrol/TextChannelTest.cs` (163L).
- **`CSU-22` (`D1/P0`, `il2cpp_strip`) — Stripped Mobile `#if UNITY_ANDROID` / `#if UNITY_IOS` Blocks:** Empty method bodies in `FileImportManager.ImportPackageFromFilePicker` & `CheckPackageImport`, plus stripped Android `Screen.resolutions.Max` refresh-rate query in `Settings.OnInitialize`. Zero impact on Windows Standalone.
- **`CSU-23` (`D1/P0`, `stage2_reconstruct`) — Lowered UniTask Awaiters:** 8 files expand `await req.SendWebRequest()` / `UnloadSceneAsync` into manual `UniTaskCompletionSource` + `UnsafeOnCompleted` wrappers or `StorageData.UnityWebRequestAwaiter` (`StorageData.cs`, `FileImportManager.cs`, `SceneTransitionManager.cs`, `I18n.cs`, `CreditsView.cs`, `ExternalSprite.cs`, `ExternalAudioClip.cs`, `ExternalTexture.cs`).
- **`CSU-24` (`D1/P0`, `stage2_reconstruct`) — Structural & Lowering Cosmetics:** Merged partial classes (`AffChartReader.cs`, `FileImportManager.cs`), 1-type-per-file splits (`ClearResult`/`Grade`/`ClearResultUtility`, 6 `Settings` enums, `TransitionState`), 7 synthetic `SfmReconstructionAttribute.cs` files, `[CompilerGenerated]` auto-properties (`ColorSettings.cs`, `Database.cs`), inlined `Length = -1` in 8 `Raw*` constructors, inlined `Mathf.Clamp`/`Round`/`Lerp`/`Vector2.==`, and ICF dead call `_ = Result<object>.Ok()` in `ChartError.cs:111`.
