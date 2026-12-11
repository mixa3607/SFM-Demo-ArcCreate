# Third-Party Plugins, UPM Packages, `.asmdef`, and `ProjectSettings/` Fidelity Audit

- **Upstream baseline**: `/mnt/d/SFM/Arcthesia--ArcCreate` (tag `1.2.68`, commit `2843612f`)
- **Recovered Unity project**: `/mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project` (tag `unity-clean-room-cutoff-v1.2.68`, commit `40bd16a`)
- **Target platform**: Windows x64 Standalone (`StandaloneWindows64`, Unity `2022.3.62f3`)

## Executive Summary & Criticality Matrix

| Category | Overall Drift (`D`) | Overall Pain (`P`) | Key Takeaway |
|---|---:|---:|---|
| **UPM Packages** (`Packages/`) | `D2` | `P1` | 35/37 common packages exact; `TMP 3.0.6` vs `3.0.9`, `UniTask 2.5.9` vs `2.3.3`; `com.kyub.emojisearch` (used in Windows Compose & Gameplay!) recovered via 100%-identical vendored runtime C#; `Graphy` & `NativeFilePicker` cleanly moved to UPM. |
| **Third-Party Plugins** (`Assets/Plugins/`) | `D3` | `P2` | `MoonSharp`, `NAudio`, `UltraLiteDB` byte-identical; `SimpleFileBrowser`, `SafeArea`, `ColorPicker`, `UIGradient` near-1:1. **Two D3/P2 fork divergences**: `DynamicPanels/PanelManager.cs` allows floating tab detachment (disabled in upstream fork) and `StandaloneFileBrowser.cs` checks `UNITY_STANDALONE_WIN` before `UNITY_EDITOR`. **F22 solved**: `MoonSharp.Interpreter.dll` is identical; F22 was a duplicate call in recovered `ScenecontrolTable.Awake()`. |
| **Assembly Definitions** (`.asmdef`) | `D2` | `P2` | Core runtime `.asmdef` graph matches (`DynamicPanels.Runtime`, `SimpleFileBrowser.Runtime`, `ArcCreate.Remote.Common` exact); mobile-only assemblies cleanly omitted. Loss of `ArcCreate.Editor` (9 custom inspectors/tools), `Tests`, and plugin Editor assemblies hurts Editor authoring/testing. |
| **`ProjectSettings/`** | `D3` | `P2` | Exceptional baseline fidelity (`ProjectVersion`, `TagManager`, `TimeManager`, `InputManager`, `AudioManager` DSP 512, Gamma color space, Legacy Input, 8 build scenes in exact order). **One D3/P2 risk**: `GraphicsSettings.m_InstancingStripping` is `0` (Strip Unused) vs upstream `2` (Keep All) despite dynamic `Graphics.DrawMeshInstanced` gameplay rendering. |

Finding distribution across all **24 cataloged findings** (`CFG-01`–`CFG-24`):
- **`D3` (Material divergence)**: **3** (`CFG-01`, `CFG-02`, `CFG-03`) — all `P2` (0 blockers / 0 `D4` / 0 `P3`–`P4`)
- **`D2` (Subtle version/API/config drift)**: **14** (`CFG-04`, `CFG-05`, `CFG-09`–`CFG-14`, `CFG-17`, `CFG-19`–`CFG-23`)
- **`D1` (Cosmetic/structural)**: **6** (`CFG-06`–`CFG-08`, `CFG-16`, `CFG-18`, `CFG-24`)
- **`D0` (Notable exact / forensic confirmation)**: **1** (`CFG-15`, MoonSharp F22 audit)

---

## 1. UPM Packages (`Packages/manifest.json` & `packages-lock.json`)

Out of **37 common manifest dependencies**, **35 match exact versions**. Every difference in `manifest.json` and `packages-lock.json` is accounted for below:

| Package | Upstream (`1.2.68`) | Recovered (`40bd16a`) | Status | `D` / `P` | Impact |
|---|---|---|---|---|---|
| `com.unity.textmeshpro` | `3.0.9` | `3.0.6` | Version drift | `D2` / `P1` | 3 patch versions behind (`CFG-04`); misses 3.0.7–3.0.9 SDF/RichText/InputField bugfixes. |
| `com.cysharp.unitask` | git HEAD (`2.3.3`, `c7eedf85c79e`) | `#2.5.9` (`27a0c06ede7b`) | Version drift | `D2` / `P0` | Backwards-compatible minor bump (`CFG-05`); pinning tag is safer than floating HEAD. |
| `com.kyub.emojisearch` | git UPM (`aac0902ef4`) | Vendored in `Assets/Plugins/ThirdParty/Kyub.EmojiSearch/` | UPM → Vendored | `D1` / `P1` | **Actively used in Windows `Compose.unity` and `Gameplay.unity`!** (`TMP_EmojiTextUGUI`). All 3 runtime `.cs` files (`TMP_EmojiSearchEngine.cs` 469L, `TMP_EmojiSpriteAsset.cs` 110L, `TMP_EmojiTextUGUI.cs` 477L) are **100% line-for-line identical** (`diff_lines=0`). Only 6 Editor scripts (`TMP_EmojiTextUGUIEditor`, `TMP_EmojiSpriteAssetImporter`, etc.) are omitted (`CFG-06`). |
| `com.tayx.graphy` | Vendored `Assets/Plugins/Graphy/` (`3.0.2`) | UPM `#v3.0.5` (`0874cf1e1a75`) | Vendored → UPM | `D1` / `P0` | `[Graphy].prefab` is instantiated in `Scenes/Boot.unity`; recovered `Boot.unity` preserves the exact `GraphyManager` script GUID `c80e6d63202cef44ca3ffdaccec693be` (`CFG-07`). |
| `com.yasirkula.nativefilepicker` | Vendored `Assets/Plugins/NativeFilePicker/` (`1.3.0`) | UPM `#v1.4.4` (`f2347e789ccf`) | Vendored → UPM | `D1` / `P0` | Only called inside `#if UNITY_IOS \|\| UNITY_ANDROID` in `FileImportManager.cs` (`CFG-07`); inert on Windows. |
| `com.unity.test-framework` + `ext.nunit` | `1.1.33` / `1.0.6` | Omitted | Dev-only | `D1` / `P1` | Prevents running Unity Test Runner (`CFG-08`). |
| `com.unity.ide.visualstudio` / `vscode` | `2.0.22` / `1.2.5` | Omitted | IDE-only | `D1` / `P1` | Minor IDE `.csproj` setup friction (`CFG-08`). |
| `com.unity.toolchain.linux-x86_64` + `sysroot*` | `2.0.4` / `2.0.5` | Omitted | Cross-build | `D1` / `P0` | Linux IL2CPP cross-compile only (`CFG-08`). |

---

## 2. Third-Party Plugins (`Assets/Plugins/`)

Upstream `Assets/Plugins/` contains **288 `.cs` files + 20 binary/native files** across 21 libraries/DLLs. Recovered `Assets/Plugins/` contains **95 `.cs` files + 6 DLLs** (`Assets/Plugins/ThirdParty/` + `Assembly-CSharp-firstpass/`).

### 2.1 Complete Third-Party Inventory

| Upstream Library | Upstream Form & Version | Recovered Form & Version | `D` / `P` | Verdict |
|---|---|---|---|---|
| **DynamicPanels** | Vendored fork (`18` runtime + `1` Editor `.cs`) | Vendored `ThirdParty/DynamicPanels` (`18` runtime `.cs`) | **`D3` / `P2`** | **14/18 runtime `.cs` 100% semantically identical**; missed fork patch in `PanelManager.cs` (`CFG-01`), subtle `PanelTab.cs` fix + missing Editor (`CFG-09`). |
| **StandaloneFileBrowser + ShellFileDialogs** | Vendored fork (`6` `.cs` + `ShellFileDialogs.dll` + unused `Ookii.Dialogs.dll` + Linux/Mac/WebGL libs) | `ThirdParty/SFB.Runtime` (`4` `.cs`) + `ThirdParty/ShellFileDialogs` (`34` `.cs`) | **`D3` / `P2`** | Reversed `#if` order in `StandaloneFileBrowser.cs` (`CFG-02`); filter/save-path nuances in `StandaloneFileBrowserWindows.cs` (`CFG-10`). |
| **SimpleFileBrowser** | Vendored `v1.6.6` (`16` runtime + `3` Android `.cs` + `.aar`) | `ThirdParty/SimpleFileBrowser` `v1.6.6` (`16` runtime `.cs`) | `D1` / `P0` | **15/16 runtime `.cs` byte-identical**; `FileBrowser.cs` differs by only 3 macOS `#if` lines (`CFG-16`). |
| **ColorPicker** | Vendored fork (`2` `.cs` + shader + mat + 2 PNGs) | `ThirdParty/ColorPicker` (`2` `.cs`) + `Assets/Shader/UI_ColorPicker.shader` | `D2` / `P0` | Phase A reconstruction achieved near-1:1 runtime parity (`SetColorWithoutNotify` + direct `_HSV` vector, no `IMaterialModifier`); `ColorPreview` fields made `[SerializeField, FormerlySerializedAs] private` (`CFG-14`). |
| **MoonSharp.Interpreter.dll** | Precompiled DLL `v2.0.0.0` (`366,592` B) | Precompiled DLL `v2.0.0.0` (`366,592` B) | **`D0` / `P0`** | **Byte-for-byte identical** (SHA-256 `1db76110f2169863`). See F22 forensic section below (`CFG-15`). |
| **NAudio.dll** | Precompiled DLL `v1.8.4.0` (`479,232` B) | Precompiled DLL `v1.8.4.0` (`479,232` B) | `D0` / `P0` | **Byte-for-byte identical** (SHA-256 `afe31e250907a6f6`). |
| **UltraLiteDB.dll** | Precompiled DLL `v1.4.2` (`176,128` B) | Precompiled DLL `v1.4.2` (`176,128` B) | `D0` / `P0` | **Byte-for-byte identical** (SHA-256 `10bd7e83824c8864`). |
| **Jace.dll** | Precompiled DLL `v1.0` (`57,344` B, SHA `28ffb25f91aaf5e3`) | Precompiled DLL `v1.0.0` (`57,344` B, SHA `41d23f373768a2b3`) | `D1` / `P0` | Same `FileVersion 1.0.0.0` & byte size; different NuGet build hash (`CFG-16`). |
| **DOTween** | `DOTween.dll` `v1.2.705` + `DOTweenEditor.dll` + `8` module `.cs` | `DOTween.dll` `v1.2.825` + `9` module `.cs` (no Editor DLL) | `D2` / `P1` | Minor version bump + missing `DOTweenEditor.dll`; `DOTweenSettings.asset` is 100% identical (`CFG-12`). |
| **YamlDotNet** | Vendored legacy Unity source port (`189` `.cs`, 2008–2014 era) | Precompiled NuGet `YamlDotNet.dll` `v12.3.1` (`237,056` B) | `D2` / `P1` | Major version jump; compiles/runs cleanly on Mono (`CFG-11`). |
| **SafeAreaHelper (`Crystal.SafeArea`)** | `Assets/Plugins/SafeAreaHelper/SafeArea.cs` (`233` L) | `Assembly-CSharp-firstpass/Crystal/SafeArea.cs` (`162` L) | `D0` / `P0` | **Complete 1:1 semantic reconstruction** (NOT an empty stub): all 5 `SimDevice` values, all 4 `NSA_*` normalized rects, `ConformX`/`ConformY`/`Logging`, `Refresh`/`ApplySafeArea` (`CFG-16`). |
| **MaterialIcons** | `MaterialIcon.cs` + `3` Editor `.cs` + TTF | `ThirdParty/MaterialIcon/MaterialIcon.cs` | `D2` / `P1` | Runtime adds harmless `_fontScale = 1f`; missing visual icon picker Editor window (`CFG-13`). |
| **UIGradient** | `6` `.cs` files | `ThirdParty/UIGradient` (`6` `.cs` files) | `D0` / `P0` | 2 byte-identical (`SetDirty`, `UIGradientUtils`), 4 formatting-only diffs; 100% semantically identical (`CFG-16`). |
| **Graphy** | Vendored `v3.0.2` (`27` `.cs` + prefabs/shaders) | UPM `com.tayx.graphy#v3.0.5` | `D1` / `P0` | Clean UPM replacement with matching `Boot.unity` GUID (`CFG-07`). |
| **NativeFilePicker** | Vendored `v1.3.0` (`7` `.cs` + `.aar`/`.mm`) | UPM `com.yasirkula.nativefilepicker#v1.4.4` | `D1` / `P0` | Mobile-only (`#if UNITY_IOS \|\| UNITY_ANDROID`), unused on Windows (`CFG-07`). |
| **FuzzySharp.dll** | Precompiled DLL `v2.0.2` (`39,936` B) | Omitted | `D1` / `P0` | Only referenced by mobile-only `ArcCreate.Selection` (`LevelListBuilder.cs`, excluded on Windows/Linux/macOS) (`CFG-16`). |
| **E7.NativeAudio** | `Plugins/Native Audio/Runtime/E7.NativeAudio.asmdef` (**0 `.cs` files**) | Omitted | `D1` / `P0` | Paid mobile plugin gitignored in upstream; gated behind `#if USE_NATIVE_AUDIO` (not defined on Windows) (`CFG-16`). |
| **Test-only DLLs** (`NSubstitute`, `Castle.Core`, `System.Threading.Tasks.Extensions`, `System.Runtime.CompilerServices.Unsafe`) | Precompiled DLLs in `Assets/Plugins/` | Omitted | `D1` / `P0` | Used only by `Tests.asmdef` (plus 2 dead `using NSubstitute;` lines in upstream `Clipboard.cs`/`InspectorMenu.cs`) (`CFG-16`). |
| **MoonSharp.VsCodeDebugger.dll** | Precompiled DLL (`54,272` B) | Omitted | `D1` / `P0` | **0 references** anywhere in upstream codebase (`CFG-15`). |
| **Android/ArcCreateHelper.java** | Android helper (`1,279` B) + `AndroidManifest.xml` | Omitted | `D1` / `P0` | Android-only (`CFG-16`). |

### 2.2 Deep Dive: Custom-Forked Third-Party Plugins

#### A. `DynamicPanels` (`CFG-01`, `CFG-09`)
1. **14 of 18 runtime `.cs` files are 100% semantically identical** (12 byte-identical, plus `DynamicPanelsCanvas.cs` and `PanelHeader.cs` differing only in parenthesis whitespace).
2. **`PanelManager.cs` (`D3` / `P2` — `CFG-01`)**: Upstream ArcCreate forked `PanelManager.cs` to forbid tearing tabs off into floating windows and to preview dragged tabs at tab dimensions:
   - Upstream:
     ```csharp
     previewPanel.sizeDelta = ((RectTransform)panelTab.transform).rect.size;
     ...
     AnchorZonesSetActive(false);
     targetAnchor?.Execute(panelTab, draggingPointer);
     draggedPanel = null;
     ```
   - Recovered (stock yasirkula behavior):
     ```csharp
     previewPanel.sizeDelta = panelTab.Panel.FloatingSize;
     ...
     if (targetAnchor == null || !targetAnchor.Execute(panelTab, draggingPointer))
     {
         Panel detachedPanel = DetachPanelTab(draggedPanel, draggedPanel.GetTabIndex(panelTab.Content));
         ...
         detachedPanel.MoveTo(draggingPointer.position);
     }
     ```
   - **Impact**: In the rebuilt player, dragging a Compose tab outside an anchor zone detaches it into a floating unanchored window instead of snapping back.
3. **`PanelTab.cs` (`D2` / `P1` — `CFG-09`)**: Recovered faithfully reconstructed all 4 ArcCreate fork additions (`TMP_Text nameHolder`, `MaterialIcon materialIconHolder`, `activeWidth`/`inactiveWidth`, `materialIconCode`). Notably, upstream's `SetActive()` contained an apparent copy-paste typo `rect.sizeDelta = new Vector2(activeWidth, rect.sizeDelta.x);` (reusing `.x` for height), whereas recovered wrote `rect.sizeDelta.y` and added defensive null-checks on `iconHolder`, `closeButton`, `nameHolder`, and `rect`.

#### B. `StandaloneFileBrowser` & `ShellFileDialogs` (`CFG-02`, `CFG-10`)
1. **`StandaloneFileBrowser.cs` (`D3` / `P2` — `CFG-02`)**: Upstream checks `#if UNITY_EDITOR` **first**, guaranteeing Unity Editor Play-mode uses `EditorUtility` dialogs. Recovered checks `#if UNITY_STANDALONE_OSX` → `#elif UNITY_STANDALONE_WIN` → `#elif UNITY_STANDALONE_LINUX` → `#elif UNITY_EDITOR`. Because Unity defines `UNITY_STANDALONE_WIN` in the Windows Editor when targeting Windows, Editor Play-mode runs raw Win32 COM `ShellFileDialogs` instead of `StandaloneFileBrowserEditor`, and macOS/Linux Editors fail to compile due to omitted `StandaloneFileBrowserMac.cs` / `StandaloneFileBrowserLinux.cs`.
2. **`StandaloneFileBrowserWindows.cs` (`D2` / `P1` — `CFG-10`)**:
   - `OpenFilePanel`: Upstream passes `defaultFileName: string.Empty, selectedFilterZeroBasedIndex: null`; recovered passes `null, 0`, adds a fallback `Filter("All Files", "*")`, and labels unnamed filters `ext1,ext2` vs upstream `(*.ext1;*.ext2)`.
   - `SaveFilePanel`: Upstream prepends `GetDirectoryPath(directory)` onto `finalFilename` before calling `FileSaveDialog.ShowDialog(..., directory, finalFilename, ...)` and returns `null` on cancel; recovered passes the bare `fileName` (preventing path duplication in COM `SetFileName`) and returns `string.Empty` on cancel.
   - `StandaloneFileBrowserEditor.cs` and `IStandaloneFileBrowser.cs` are **100% semantically identical**.

#### C. `ColorPicker` (`CFG-14`)
Phase A's clean-room fix (dropping the incompatible `IMaterialModifier` approach and restoring `SetColorWithoutNotify(Color)`) brought `ColorPicker.cs` to near-1:1 runtime parity with upstream's fork:
- Identical HSV ring/square math, `_HSV`/`_AspectRatio`/`_HueCircleInner`/`_SVSquareSize` uniform bindings, and `generatedMaterial` fallback.
- Minor differences: recovered adds null/zero-height guards, omits explicit `v = 0` in `Awake()` (already `0f` by default), and in `ColorPreview.cs` changes `public Graphic previewGraphic; public ColorPicker colorPicker;` to `[SerializeField, FormerlySerializedAs(...)] private` (fully serialization-compatible; 0 external C# callers).

#### D. Forensic Resolution of F22 (`MoonSharp` `op_UnaryPlus` Bug) (`CFG-15`)
During Stage 3a smoke-testing, the rebuilt player threw `ArgumentException: Multiple members named op_UnaryPlus are being added to type ArcCreate.Gameplay.Scenecontrol.AccumulatingTriggerChannel`, which was attributed to *"Unstripped MoonSharp 2.0.0"* and patched with a `HasMember()` guard in `LuaArithmetic.cs`.

**Upstream comparison proves MoonSharp was NOT at fault:**
1. `Assets/Plugins/MoonSharp.Interpreter.dll` is **byte-for-byte identical** (`366,592` B, SHA-256 `1db76110f2169863`) in both repos.
2. Upstream `LuaArithmetic.cs` does **not** have a `HasMember()` guard, and upstream `ValueChannel.cs` has the exact same `public static ValueChannel operator +(ValueChannel a) => a;`.
3. **True root cause**: Upstream `ScenecontrolTable.Awake()` only calls `luaEnvironment = new ScenecontrolLuaEnvironment(this);`, whose constructor calls `LuaArithmetic.SetupForBaseType<ValueChannel>()` **once**. In recovered `ScenecontrolTable.cs:L197–200`, Stage 2 reconstruction emitted both `luaEnvironment = new ScenecontrolLuaEnvironment(this);` **and** a duplicate copy of its inlined constructor body (`UserData.RegisterAssembly(...)` + `LuaArithmetic.SetupForBaseType<ValueChannel>()`), invoking `AddMember("op_UnaryPlus", ...)` **twice** on every `ValueChannel` subclass! (Side note observed at `L218`: recovered `ScenecontrolTable.OnDestroy()` also mistakenly calls `base.Awake()` instead of `base.OnDestroy()`.)

---

## 3. Assembly Definitions (`.asmdef`)

**28 upstream `.asmdef` files vs 19 recovered `.asmdef` files**:

- **Exact reference & setting matches (3)**: `DynamicPanels.Runtime`, `SimpleFileBrowser.Runtime`, `ArcCreate.Remote.Common` (only directory moved to `Plugins/ThirdParty/` for the first two).
- **Omitted upstream `.asmdef`s (12)**:
  - *Mobile-only game assemblies (2)*: `ArcCreate.Selection` (`excludePlatforms`: all desktop), `ArcCreate.Remote.Gameplay` (`includePlatforms`: Android/Editor/iOS) — expected absence in Windows IL2CPP dump (`D1/P0`).
  - *Editor & Test assemblies (6)*: `ArcCreate.Editor` (9 custom inspectors/tools: `AnimatorEditor`, `AudioServiceEditor`, `EffectServiceEditor`, `EmmyTest`, `EntitlementsPostprocessStep`, `I18nTextEditor`, `ScriptBatch`, `StorageEditor`, `WaveformDisplayEditor`), `Tests` (NUnit/NSubstitute), `DynamicPanels.Editor`, `MaterialIcon.Editor` (`D2/P2`, `CFG-17`); `Tayx.Graphy.Editor` and `NativeFilePicker.Editor` are now provided by UPM (`D1/P0`).
  - *Replaced/empty runtime plugin assemblies (4)*: `YamlDotNet` (now `YamlDotNet.dll`), `Tayx.Graphy` (UPM), `NativeFilePicker.Runtime` (UPM), `E7.NativeAudio` (empty in upstream) (`D1/P0`).
- **Recovered-only `.asmdef`s (3)**: `Kyub.EmojiSearch` (vendored runtime), `ShellFileDialogs` (source-reconstructed from DLL), `Sfm.Editor` (SFM audit/font-fix Editor tooling) (`D1/P0`).
- **Shared `.asmdef` config differences (`CFG-18`)**:
  - `overrideReferences`: Upstream sets `true` with explicit `precompiledReferences` on 5 game assemblies (`ArcCreate.ChartFormat`, `ArcCreate.Data`, `ArcCreate.Storage`, `ArcCreate.Utility`, `SceneTransition`); recovered sets `false` (auto-referencing all `Assets/Plugins/*.dll`).
  - `ArcCreate.Compose`: Upstream restricts `includePlatforms` to `[Editor, LinuxStandalone64, macOSStandalone, WindowsStandalone32, WindowsStandalone64]`; recovered leaves `includePlatforms: []` (all platforms).
  - Cleaned dead/mobile references: Dropped upstream's stale `Schwarzer.I18n` (0 code usages in upstream) from `ArcCreate.ChartFormat`, `E7.NativeAudio` from `ArcCreate.Gameplay`, and mobile/YamlDotNet refs; added explicit `UnityEngine.UI` refs in recovered.

---

## 4. `ProjectSettings/` Fidelity

Out of **19 common files**, **7 are byte-for-byte identical** (`ProjectVersion.txt`, `TagManager.asset`, `TimeManager.asset`, `ClusterInputManager.asset`, `MemorySettings.asset`, `UnityConnectSettings.asset`, `VersionControlSettings.asset`) and **12 differ**.

### 4.1 Verified Exact Runtime Invariants (`D0 / P0`)
- **Unity version**: `2022.3.62f3 (96770f904ca7)`
- **Tags, Layers, Sorting Layers (`TagManager.asset`)**: Byte-identical — tag `ArcaeaNote`; layers `8: GameplayBackground`, `9: GameplayNotes`, `10: GameplayUI`, `11: Compose`, `12: Transition`; all 8 sorting layers (`Default`, `Background`, `Track`, `Foreground`, `UI`, `Effect`, `Topmost`, `EditorUI`) with identical `uniqueID`s!
- **Timestep (`TimeManager.asset`)**: Byte-identical (`Fixed Timestep: 0.0083333` = 120 Hz, `Maximum Allowed Timestep: 0.33333334`).
- **Player identity & display**: `companyName: Arcthesia`, `productName: ArcCreate`, `m_ActiveColorSpace: 0` (Gamma), `activeInputHandler: 0` (Legacy Input Manager), `defaultScreenWidth: 1280`, `defaultScreenHeight: 720`, `fullscreenMode: 3` (Windowed), `resizableWindow: 1`, `runInBackground: 1`, `gpuSkinning: 1`, `m_MTRendering: 1`.
- **Scripting defines & API level**: Standalone define `UNITY_POST_PROCESSING_STACK_V2` matches; both resolve Standalone API Compatibility Level to `3` (`.NET Framework`) and Standalone scripting backend default to Mono (`0`, while upstream release CI overrides to IL2CPP + `1.2.68`).
- **Build scenes (`EditorBuildSettings.asset`)**: Exact same **8 enabled scenes in identical order** (`Boot`, `Compose`, `Gameplay`, `Remote`, `Select`, `Storage`, `Result`, `Greeting`).
- **Input axes (`InputManager.asset`)**: **18/18 axes identical** (only Unity 2022.3 `m_UsePhysicalKeys: 1` added on `Cancel`).
- **Audio DSP (`AudioManager.asset`)**: `m_DSPBufferSize: 512`, `m_RequestedDSPBufferSize: 512`, `m_SampleRate: 0`, `m_RealVoiceCount: 32`, `m_VirtualVoiceCount: 512`, `Default Speaker Mode: 2` all match.
- **Quality levels (`QualitySettings.asset`)**: All 6 levels (`Very Low`–`Ultra`) and `m_PerPlatformDefaultQuality.Standalone: 5` (Ultra) match.

### 4.2 Material & Notable Divergences

| File / Setting | Upstream | Recovered | `D` / `P` | Finding & Impact |
|---|---|---|---|---|
| `GraphicsSettings.asset` → `m_InstancingStripping` | `2` (Keep All) | `0` (Strip Unused) | **`D3` / `P2`** | `CFG-03`: 7 core gameplay note shaders (`Arc`, `ArcTap`, `HoldNote`, `InstancedSprite`, `Shadow`, `TapNote`, `Trace`) use `#pragma multi_compile_instancing` and are rendered purely dynamically via `InstancedRenderer` (`Graphics.DrawMeshInstanced`). `Strip Unused` risks stripping `INSTANCING_ON` variants in builds if materials lack static scene renderers. |
| `ProjectSettings.asset` → `m_BuildTargetIcons` | `Logo.png` (128²) + `LogoDesktop.png` (1024²) | `[]` | `D2` / `P1` | `CFG-19`: Rebuilt `ArcCreate.exe` displays the default Unity cube icon. |
| `GraphicsSettings.asset` → `m_AlwaysIncludedShaders` & `m_TierSettings` | `9` built-in shaders, `m_TierSettings: []` | `36` built-in shaders (incl. duplicate `16000`/`16001`), 3 hardcoded Standalone tiers (`m_Automatic: 0`) | `D2` / `P1` | `CFG-20`: Extra 27 shaders increase build/warmup time; non-automatic tier overrides. |
| `AudioManager.asset` → `m_EnableOutputSuspension` | `1` | `0` | `D2` / `P1` | `CFG-21`: Disables FMOD mixer output suspension during silence/background. |
| `PresetManager.asset` → `m_DefaultPresets` | `Assets/Textures/TextureImporter.preset` (`m_EnableMipMap: 0`) | `{}` | `D2` / `P1` | `CFG-22`: Newly imported mod textures default to mipmaps enabled instead of disabled. |
| `ProjectSettings.asset` → packaging/build flags | `m_BuildTargetBatching` (`StaticBatching: 1`), `VertexChannelCompressionMask: 4054`, `m_RenderingPath: 1`, `allowUnsafeCode: 0`, `applicationIdentifier: com.Arcthesia.ArcCreate`, `stripEngineCode: 1`, `useDeterministicCompilation: 1`, `bundleVersion: 0.1` | `[]`, `0`, `0` (overridden by `GraphicsSettings`), `1`, `{}`, `0`, `0`, `1.2.68` | `D2` / `P1` | `CFG-23`: Minor build/optimization/packaging drift (`bundleVersion: 1.2.68` in recovered is actually closer to the shipped binary than upstream's repo placeholder `0.1`). |
| `EditorBuildSettings.asset` → `m_configObjects` | `com.unity.input.settings` (`4a4aa0a19760cec59b251eaa60906889`) | `{}` | `D1` / `P0` | `CFG-24`: Upstream GUID is dangling (0 matching files in upstream repo) and `activeInputHandler: 0` disables New Input System anyway. |
| `QualitySettings`, `DynamicsManager`, `Physics2DSettings`, `EditorSettings`, `VFXManager`, `NavMeshAreas`, upstream-only `boot.config` / `BurstAotSettings_*.json` | Unity 2020/2021 serialized versions, empty `boot.config` | Unity 2022.3 upgraded schemas (`m_AutoSimulation: 1` → `m_SimulationMode: 0`), `m_CurrentQuality: 5` | `D1` / `P0` | `CFG-24`: Semantically identical runtime behavior; harmless AssetRipper-emitted `DelayedCallManager`/`RuntimeInitializeOnLoadManager`/`StreamingManager`. |

---

## 5. Priority Remediation Checklist (If Closing the Gap Post-Study)

1. **`CFG-01` (`D3/P2`)**: Patch `Assets/Plugins/ThirdParty/DynamicPanels/Scripts/PanelManager.cs` to replace the tab-detachment block with `targetAnchor?.Execute(panelTab, draggingPointer);` and set `previewPanel.sizeDelta = ((RectTransform)panelTab.transform).rect.size;`.
2. **`CFG-02` (`D3/P2`)**: Reorder `#if UNITY_EDITOR` first in `Assets/Plugins/ThirdParty/SFB.Runtime/StandaloneFileBrowser.cs` (and guard missing Mac/Linux wrappers).
3. **`CFG-03` (`D3/P2`)**: Set `m_InstancingStripping: 2` (Keep All) in `ProjectSettings/GraphicsSettings.asset` and deduplicate `m_AlwaysIncludedShaders` (`CFG-20`).
4. **`CFG-15` (bonus script fix)**: Remove the duplicate `UserData.RegisterAssembly` + `LuaArithmetic.SetupForBaseType<ValueChannel>()` calls from `ScenecontrolTable.Awake()` (and fix `base.Awake()` → `base.OnDestroy()` in `ScenecontrolTable.OnDestroy()`).
5. **`CFG-04` / `CFG-19` / `CFG-21` / `CFG-22`**: Bump `com.unity.textmeshpro` to `3.0.9`, assign `Logo.png`/`LogoDesktop.png` in `m_BuildTargetIcons`, set `m_EnableOutputSuspension: 1`, and restore default `TextureImporter.preset`.
