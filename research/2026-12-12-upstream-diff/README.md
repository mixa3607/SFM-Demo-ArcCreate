# Upstream Source Diff & Criticality Matrix (`ArcCreate 1.2.68`)

Post-cutoff empirical evaluation comparing the clean-room recovered SFM artifacts against the real upstream Unity repository, unlocked after tagging the clean-room cutoff.

- **Upstream baseline**: `/mnt/d/SFM/Arcthesia--ArcCreate` (`2843612f`, tag `1.2.68`)
- **Recovered Unity project**: `/mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project` (`40bd16a`, tag `unity-clean-room-cutoff-v1.2.68`)
- **Recovered Stage 2 C#**: `extracted/lowered-cs/output/` (`5ef892e`, tag `clean-room-cutoff-v1.2.68`)
- **Methodology**: Automated inventory ([collect_inventory.py](collect_inventory.py)), pre-triage ([analyze_diffs.py](analyze_diffs.py)), 6 parallel domain audits ([reports/](reports/)), and unified aggregation ([aggregate_matrix.py](aggregate_matrix.py) → [data/aggregated_matrix.json](data/aggregated_matrix.json)).

## Criticality Rubric

| Scale | Drift (`D` — Distance from Upstream) | Pain (`P` — Practical Impact) |
|---:|---|---|
| **0** | `D0` Exact / semantically 1:1 (only formatting, comments, or local names differ) | `P0` **Zero pain** — no effect on modding, reading C#, or authoring assets |
| **1** | `D1` Cosmetic / structural (layout, lowered syntax, inlined `.cginc`, stripped Editor/mobile-only code) | `P1` **Mild annoyance** — slightly slower to navigate or tweak, easy workaround |
| **2** | `D2` Subtle behavioral, math, default, or metadata drift | `P2` **Moderate pain** — misleads a modder, hurts Editor UX, or causes subtle bugs in rebuilt player |
| **3** | `D3` Material runtime logic, visual, or authoring divergence | `P3` **High pain** — breaks a mechanic, ruins rendering/audio in rebuilt player, or corrupts new assets |
| **4** | `D4` Missing / corrupted / unrecoverable runtime logic or asset | `P4` **Blocker** — crashes immediately or unusable |

## Executive Verdict

- **Zero `D4` and zero `P4` blockers** across the entire project (654 C# files, 43 custom shaders, 8 scenes, 51 active prefabs, 71 active materials, 65 ScriptableObjects, 13 TMP fonts, 21 StreamingAssets, 37 UPM packages, and all `ProjectSettings`).
- **C# fidelity (654 files across 9 Windows-compiled assemblies)**: **610 / 654 (93.3%)** are semantically 1:1 (`D0: 186`, `D1: 424`), **580 / 654 (88.7%)** have zero practical pain (`P0`), and **690 / 693 (99.57%)** compiled types match upstream (the 3 absent types are `#if UNITY_ANDROID || UNITY_IOS` `NativeAudioHitsoundPlayer`, `#if UNITY_EDITOR` `FastInputFieldEditor`, and a UTF-8 BOM parser mismatch on `SceneNames`).
- **Shader fidelity (43 / 43 matched shaders)**: **Zero rendering regressions (`D3=0`, `D4=0`, `P2+=0`)** — 12× `D0`, 23× `D1`, 8× `D2` (7× Windows-stripped Android ETC1 alpha-split guards + 1× `UI/ColorPicker` `color.a *= IN.color.a`). Both upstream-only non-plugin shaders (`Sprites/FadeMiddle`, `Unlit/Mesh`) were dead/unreferenced in upstream.
- **All 8 high-pain (`P3`) bugs sit exclusively in Stage 2 C#** (`7× D3/P3`, `1× D2/P3`) behind interactive runtime paths (chart gameplay input/autoplay, Scenecontrol JSON import, FFmpeg video render, Select→Play transition, missing custom hitsound `.wav`) — invisible to idle UI smoke tests.
- **Stage 3a blind bug-hunting validated**: of 9 C# files patched in Stage 3a without seeing upstream, **5 fixed genuine latent upstream bugs** (`TimingGrid.OnDestroy +=`, `PanelLayoutManager.IsValidName`, `FileImportManager.ImportFromUri`, `StorageData.GetAudioClipStreaming`, `DynamicPanels/PanelTab` typo), **1 restored a Stage 2 `extern` stub verbatim** (`Easing.InConst`), and **1 masked a Stage 2 inlining-duplication crash** (`ScenecontrolTable.Awake` → `LuaArithmetic`).

## Unified Criticality Matrices

### 1. All Itemized Findings Across All 6 Domains (`112` entries; `64` real regressions `D≥2, P≥1`, `63` unique after cross-domain icon dedup)

| Drift \ Pain | `P0` | `P1` | `P2` | `P3` | `P4` | Total |
|---|---:|---:|---:|---:|---:|---:|
| **`D0`** | 1 | 0 | 0 | 0 | 0 | **1** |
| **`D1`** | 18 | 9 | 3 | 0 | 0 | **30** |
| **`D2`** | 17 | 24 | 21 | 1 | 0 | **63** |
| **`D3`** | 0 | 2 | 9 | 7 | 0 | **18** |
| **`D4`** | 0 | 0 | 0 | 0 | 0 | **0** |
| **Total** | **36** | **35** | **33** | **8** | **0** | **112** |

> [!NOTE]
> `AST-11` (`D3/P2`, missing `Logo*.png` textures + empty `m_BuildTargetIcons`) and `CFG-19` (`D2/P1`, empty `m_BuildTargetIcons` in `ProjectSettings.asset`) describe the same missing app-icon issue from the asset and config perspectives (`63` unique `D≥2, P≥1` defects).

### 2. Reconstructed C# Files by Assembly (`654` files)

| Assembly | Files | `D0` | `D1` | `D2` | `D3` | `D4` | `P0` | `P1` | `P2` | `P3` | `P4` | Report |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| `ArcCreate.ChartFormat` | 26 | 15 | 11 | 0 | 0 | 0 | 26 | 0 | 0 | 0 | 0 | [cs_core_utility.md](reports/cs_core_utility.md) |
| `ArcCreate.Data` | 11 | 4 | 5 | 2 | 0 | 0 | 10 | 1 | 0 | 0 | 0 | [cs_core_utility.md](reports/cs_core_utility.md) |
| `ArcCreate.Settings` | 13 | 4 | 9 | 0 | 0 | 0 | 13 | 0 | 0 | 0 | 0 | [cs_core_utility.md](reports/cs_core_utility.md) |
| `ArcCreate.Storage` | 15 | 8 | 1 | 5 | 1 | 0 | 12 | 1 | 1 | 1 | 0 | [cs_core_utility.md](reports/cs_core_utility.md) |
| `ArcCreate.Remote.Common` | 10 | 7 | 0 | 3 | 0 | 0 | 7 | 1 | 2 | 0 | 0 | [cs_core_utility.md](reports/cs_core_utility.md) |
| `SceneTransition` | 23 | 15 | 6 | 2 | 0 | 0 | 21 | 0 | 2 | 0 | 0 | [cs_core_utility.md](reports/cs_core_utility.md) |
| `ArcCreate.Utility` | 92 | 64 | 21 | 6 | 1 | 0 | 86 | 2 | 4 | 0 | 0 | [cs_core_utility.md](reports/cs_core_utility.md) |
| `ArcCreate.Gameplay` | 234 | 44 | 180 | 4 | 6 | 0 | 187 | 39 | 2 | 6 | 0 | [cs_gameplay.md](reports/cs_gameplay.md) |
| `ArcCreate.Compose` | 230 | 25 | 191 | 11 | 3 | 0 | 218 | 4 | 7 | 1 | 0 | [cs_compose.md](reports/cs_compose.md) |
| **Total C#** | **654** | **186** | **424** | **33** | **11** | **0** | **580** | **48** | **18** | **8** | **0** | |

Upstream-only assemblies excluded from the Windows Standalone build (`D1/P0` at runtime; `D2/P2` for Editor/Test authoring): `ArcCreate.Selection` (64 files, `excludePlatforms` includes Windows), `ArcCreate.Remote.Gameplay` (3 files, `includePlatforms: Android/Editor/iOS`), `Assets/Editor` (9 files), `Assets/Tests` (6 files).

### 3. Reconstructed Custom Shaders (`43` matched + `2` dead upstream-only)

| Drift \ Pain | `P0` | `P1` | `P2`–`P4` | Total | Notes |
|---|---:|---:|---:|---:|---|
| **`D0`** | 12 | 0 | 0 | **12** | Bit-exact GPU math & render state |
| **`D1`** | 9 | 14 | 0 | **23** | 14× inlined `BlendModes.cginc` / `ColorSpace.cginc` (`P1`); 9× cosmetic pragma/tag/Int→Float (`P0`) |
| **`D2`** | 6 | 2 | 0 | **8** | 7× Android-only `UNITY_TEXTURE_ALPHASPLIT_ALLOWED` stripped by FXC; 1× `UI/ColorPicker` `IN.color.a` (`P1`) |
| **`D3`–`D4`** | 0 | 0 | 0 | **0** | Full details in [shaders.md](reports/shaders.md) |

### 4. Domain-Level Overview (Assets, Scenes, Plugins, Config)

| Domain | Scope | Overall `D` / `P` | `D3` Items | `D2, P≥1` Items | Report |
|---|---|---:|---:|---:|---|
| Shaders | 43 matched (+2 dead) | `D1` / `P1` | 0 | 1 | [shaders.md](reports/shaders.md) |
| Scenes | 5 active + 3 mobile | `D2` / `P2` | 1 (`P1`, mobile-only) | 0 | [assets_scenes.md](reports/assets_scenes.md) |
| Prefabs | 51 active + 4 Resources + 7 mobile | `D2` / `P2` | 1 (`P1`, mobile-only) | 1 | [assets_scenes.md](reports/assets_scenes.md) |
| Materials | 71 / 71 active | `D1` / `P1` | 0 | 0 | [assets_scenes.md](reports/assets_scenes.md) |
| Textures & Sprites | 234 up vs 289 + 110 assets | `D3` / `P2` | 2 (`P2`) | 4 | [assets_scenes.md](reports/assets_scenes.md) |
| Fonts & TMP | 13/13 TMP, 13/16 font bins | `D2` / `P1` | 0 | 1 | [assets_scenes.md](reports/assets_scenes.md) |
| ScriptableObjects | 65 / 65 active | `D2` / `P0` | 0 | 0 | [assets_scenes.md](reports/assets_scenes.md) |
| AudioClips | 10 / 10 active (8 `.wav`→`.ogg`) | `D2` / `P2` | 0 | 1 | [assets_scenes.md](reports/assets_scenes.md) |
| Meshes | 5 `.fbx` → 14 `.asset` | `D2` / `P2` | 0 | 1 | [assets_scenes.md](reports/assets_scenes.md) |
| StreamingAssets & Resources | 21/21 SHA256 exact + 14/14 Res | `D2` / `P1` | 0 | 1 | [assets_scenes.md](reports/assets_scenes.md) |
| UPM Packages | 35/37 exact, 2 version diffs | `D2` / `P1` | 0 | 1 | [plugins_config.md](reports/plugins_config.md) |
| Third-Party Plugins | Forked + vendored + NuGet | `D3` / `P2` | 2 (`P2`) | 5 | [plugins_config.md](reports/plugins_config.md) |
| `.asmdef` | 19 recovered vs 28 upstream | `D2` / `P2` | 0 | 1 | [plugins_config.md](reports/plugins_config.md) |
| `ProjectSettings` | All 15+ settings assets | `D3` / `P2` | 1 (`P2`) | 5 | [plugins_config.md](reports/plugins_config.md) |

## Complete Register of High-Severity Findings (`D3` or `P3` — `19` items)

| ID | Score | Domain | Target | Defect Summary | Root Cause |
|---|---|---|---|---|---|
| `CGP-01` | `D3/P3` | Gameplay | `TouchInputHandler.cs` | `HandleTapRequests` reads `ExpireAtTiming` instead of `AutoAtTiming`, shifting all manual Touch/Mouse lane taps by `-120 ms` (on-time → Early Miss) | Stage 2 LLM struct-field swap |
| `CGP-02` | `D3/P3` | Gameplay | `AutoInputHandler.cs` | `HandleTapRequests` checks `ExpireAtTiming` instead of `AutoAtTiming`, delaying all Autoplay Tap/ArcTap hits by `+120 ms` and Hold unlocks by `+100 ms` | Stage 2 LLM struct-field swap |
| `CGP-03` | `D3/P3` | Gameplay | `Controller.cs` | `DeserializeProperties` assigns all 10 `Enable*Module` flags *before* setting channels, so setters force all modules `true` on `ScenecontrolService.Import` | Stage 2 LLM ordering error |
| `CGP-04` | `D3/P3` | Gameplay | `ValueToTextChannel.cs` | `DeserializeProperties` unboxes JSON integers as `(int)` instead of `(long)`/`(int)(long)` → `InvalidCastException` on Newtonsoft boxed `Int64` | Stage 2 LLM unboxing error |
| `CGP-05` | `D3/P3` | Gameplay | `FloorPositionChannel.cs` | `DeserializeProperties` unboxes `properties[0]` as `(int)` instead of `(int)(long)` → `InvalidCastException` on JSON import | Stage 2 LLM unboxing error |
| `CCM-01` | `D3/P3` | Compose | `FrameRenderer.cs` | `GetFFmpegProcess` omits `RedirectStandardOutput = true` while calling `BeginOutputReadLine()` → throws `InvalidOperationException`, breaking video export | Stage 2 LLM dropped setter |
| `CSU-01` | `D3/P3` | Storage | `StorageData.cs` | `SwitchToPlayScene` drops `ShouldNotifyOnAudioEnd = true` and `EnablePauseMenu = true`, breaking song-end Result transition and pause menu in Play mode | Stage 2 LLM dropped setters |
| `CGP-07` | `D2/P3` | Gameplay | `HitsoundService.cs` | `LoadCustomSfx` drops `try/catch` around `GetAudioClip`, so one missing custom `.wav` faults `UniTask.WhenAll` and permanently stalls `GameplayManager.Update` | Stage 1/2 dropped EH block |
| `CGP-06` | `D3/P2` | Gameplay | `KeyChannel.cs` | `RemoveKeyAtTiming` calls `keySearch.Search(timing)` instead of `keySearch.Sort()`, leaving `CachedBinarySearch.count` stale → `ArgumentOutOfRangeException` | Stage 2 LLM wrong method call |
| `CCM-02` | `D3/P2` | Compose | `ScenecontrolLuaEnvironment.cs` | Dropped `try/catch` in `AddScenecontrol` removes numeric arg-count overload (`addScenecontrol(name, count, fn)`) → NRE | Stage 1/2 dropped EH block |
| `CCM-03` | `D3/P2` | Compose | `RemoteService.cs` | Dropped `try/catch` around `await channel.SetupSender` leaves manual-IP UI permanently disabled and leaks `channel` on error | Stage 1/2 dropped EH block |
| `CSU-02` | `D3/P2` | Utility | `LuaRunner.cs` | `GetCommonEmmySharp` inlined `EmmySharpBuilder.ForThisAssembly()`, shifting `Assembly.GetCallingAssembly()` up one frame and omitting `XY`/`XYZ`/`RGBA`/`HSVA`/`Convert` from EmmyLua output | IL2CPP inlining artifact |
| `AST-09` | `D3/P2` | Assets | 6 remapped 9-slice sprites | Phase B commit `40bd16a` copied tight-rect-relative `m_Border` onto full-canvas `TextureImporter.spriteBorder` without `textureRectOffset`, shrinking 9-slice borders by `1–12 px` | Stage 3a Phase B remap bug |
| `AST-11` | `D3/P2` | Assets | `Logo.png`, `LogoDesktop.png` | App icon textures absent and `ProjectSettings.m_BuildTargetIcons` empty (rebuilt `.exe` gets default Unity icon) | AssetRipper / player strip |
| `CFG-01` | `D3/P2` | Plugins | `DynamicPanels/PanelManager.cs` | Missed ArcCreate fork patch disabling tab detachment into floating windows (14/18 files and all 4 `PanelTab` fork fields matched) | Clean-room fork recovery gap |
| `CFG-02` | `D3/P2` | Plugins | `StandaloneFileBrowser.cs` | Reversed `#if` order checks `UNITY_STANDALONE_WIN` before `UNITY_EDITOR` (invokes Win32 COM in Windows Editor Play-mode; breaks macOS/Linux Editor compile) | Clean-room plugin recovery bug |
| `CFG-03` | `D3/P2` | Config | `GraphicsSettings.asset` | `m_InstancingStripping` is `0` (Strip Unused) vs upstream `2` (Keep All) despite dynamic `Graphics.DrawMeshInstanced` across 7 gameplay shaders | AssetRipper / bootstrap default |
| `AST-02` | `D3/P1` | Scenes | `Select`/`Result`/`Remote.unity` | 38 missing scripts across the 3 mobile-only scenes (still listed in `EditorBuildSettings.asset`, unreachable on Windows) | Platform-excluded assemblies |
| `AST-06` | `D3/P1` | Prefabs | 7 mobile-only prefabs | 10 missing scripts across 7 mobile-only prefabs (`0` missing across all 51 active Windows prefabs) | Platform-excluded assemblies |

## Root-Cause Taxonomy of Real Regressions

```mermaid
flowchart LR
    T["64 Real Regressions (D>=2, P>=1)\n63 unique across 6 domains"] --> CS["C# Stage 1/2 (35)"]
    T --> AS["Assets & Scenes (14)"]
    T --> PC["Plugins, UPM & Config (14)"]
    T --> SH["Shaders (1)"]

    CS --> EH["Dropped try/catch/finally EH\n18 items (51% of C#)"]
    CS --> LLM["Stage 2 LLM Logic/Offset/Unbox\n11 items (ALL 7 D3/P3 bugs)"]
    CS --> INL["IL2CPP Inlining Artifacts\n2 items (LuaRunner, ScenecontrolTable)"]
    CS --> STR["Compile-Time #if Stripping\n2 items (SceneNames, FileStatics)"]
    CS --> META["Decompiler Metadata\n2 items (tuple names, SerializeField)"]

    AS --> AR["AssetRipper Binary/Export Loss\n10 items (BC7, .ogg, .fbx, icons, mobile)"]
    AS --> PHB["Stage 3a Phase B Remap Bug\n2 items (spriteBorder/spritePivot offset)"]
    AS --> MOB["Mobile-Only Scene/Prefab Strips\n2 items (AST-02, AST-06)"]

    PC --> PS["ProjectSettings & Editor Strips\n8 items (m_InstancingStripping, Editor asmdefs)"]
    PC --> PLG["Plugin Version/Fork Drift\n6 items (DynamicPanels, SFB, DOTween, YamlDotNet)"]

    SH --> SH1["UI/ColorPicker IN.color.a\n1 item (D2/P1)"]
```

### Key Root-Cause Insights

1. **Cpp2IL / IL2CPP Exception-Handler Erosion (`18 / 35` = `51.4%` of all C# regressions)**: Over half of all C# defects stem from a single upstream extraction gap — dropped or truncated `try`/`catch`/`finally` blocks (`CCM-02`..`CCM-10`, `CSU-04`..`CSU-07`, `CSU-10`, `CSU-11`, `CGP-07`..`CGP-09`). Fixing EH recovery in Stage 1/2 (or inspecting native SEH `.pdata`/`.xdata` unwind info in `GameAssembly.dll` during reconstruction) would eliminate half of all C# defects in one stroke.
2. **Silent Struct-Field & Unboxing Misreads (`7 / 8` of all `P3` bugs)**: Stage 2's compile/contract/lowering gates verify *signatures*, not *bodies*. When two struct fields share a type (`ExpireAtTiming` vs `AutoAtTiming`) or `object` unboxing differs subtly (`(int)` vs `(int)(long)`), the code compiles cleanly and boots silently — failing only under live gameplay or JSON roundtrip.
3. **Forensic Resolution of Stage 3a F22 (`MoonSharp op_UnaryPlus`)**: `MoonSharp.Interpreter.dll` was byte-for-byte identical to upstream (`SHA-256 1db76110...`). Upstream never hit F22 because `ScenecontrolTable.Awake()` only called `new ScenecontrolLuaEnvironment(this)`. IL2CPP inlined that constructor into `ScenecontrolTable.Awake()`, and Stage 2 emitted *both* the `new` call and the inlined body (`ScenecontrolTable.cs:197-200`), running `LuaArithmetic.SetupForBaseType<ValueChannel>()` twice (`D3/P4` pre-Stage-3a, mitigated to `D2/P1` by the `HasMember` guard in `LuaArithmetic.cs`).
4. **AssetRipper Loss vs Authoring UX**: Runtime rendering, materials, ScriptableObjects, fonts, and `StreamingAssets` achieved near-100% fidelity, while the main non-C# pain is *authoring ergonomics* — 278 flattened scene `PrefabInstance` links + 16 nested prefabs (`D1/P2`), `.fbx` → `.asset` meshes (`D2/P2`), lossless `.wav` → `.ogg` (`D2/P2`), BC7-recompressed UI icons (`D2/P2`), and missing `ArcCreate.Editor` tools (`D2/P2`).
5. **Phase B Sprite Remap Lesson**: Fixing visual stretching by remapping 63 tight-mesh `Sprite/*.asset` files to native `Texture2D` sprites achieved `0.0000%` `>15px` diff on Compose, but naively copying `m_Border`/`m_Pivot` without adding back `textureRectOffset` caused `AST-09` (`D3/P2`) and `AST-10` (`D2/P2`). Any future toolkit sprite-remapper must transform borders and pivots from tight-rect space back to full-texture space.

## Stage 3a Clean-Room Fix Scorecard (`9` Modified C# Files)

| File | `lowered-cs` vs Upstream | Stage 3a Clean-Room Edit | Post-Cutoff Verdict |
|---|---|---|---|
| `Easing.cs` (`InConst`) | `extern` stub (`D4/P4`) | Replaced with `return start;` | **Exact match** to upstream L112–115 |
| `TimingGrid.cs` (`OnDestroy`) | Faithfully reproduced upstream `+=` leak | Changed `+=` → `-=` | **Fixed real upstream bug** (`D2/P0`) |
| `PanelLayoutManager.cs` (`IsValidName`) | Faithfully reproduced missing `return false;` | Added `return false;` + fresh-install & shutdown guards | **Fixed real upstream bug** + mitigated dropped EH (`D2/P1` residual corrupt-JSON catch) |
| `FileImportManager.cs` (`ImportFromUri`) | Faithfully reproduced `new UnityWebRequest(uri)` null `downloadHandler` | Switched to `UnityWebRequest.Get(uri)` | **Fixed real upstream latent NRE** (`D2/P0`) |
| `StorageData.cs` (`GetAudioClipStreaming`) | Faithfully reproduced infinite `while (ConnectionError)` loop | Removed infinite loop | **Fixed real upstream hang** (`D2/P0`) |
| `GameplayManager.cs` (`SetCamera*`) | Matched upstream | Added null checks on cameras | **Defensive superset** (`D2/P0`) |
| `GameplayViewport.cs` | Matched upstream | Added `HasLiveGameplay` destroyed-object guard | **Defensive superset** (`D2/P0`) |
| `I18n.cs` (`Initialize`) | Unqualified `Settings.Locale` (`CS0104` vs `YamlDotNet`) | Qualified `ArcCreate.Settings.Locale` | **Exact semantic match** (`D0/P0`) |
| `LuaArithmetic.cs` (`SetupForBaseType`) | Matched upstream | Added `if (!HasMember)` guard | **Masked Stage 2 `ScenecontrolTable` inlining bug (F22)** (`D2/P0`) |

*(Bonus: recovered `ScenecontrolTable.OnDestroy()` calling `base.Awake()` was also an authentic upstream copy-paste bug at upstream L185; recovered `DynamicPanels/PanelTab.cs` fixed an authentic upstream `rect.sizeDelta.x` typo to `.y`.)*

## Domain Sub-Reports & Raw Data

- **C# Core & Utility (7 assemblies, 190 files)**: [reports/cs_core_utility.md](reports/cs_core_utility.md) | [reports/cs_core_utility.json](reports/cs_core_utility.json)
- **C# Gameplay (234 files)**: [reports/cs_gameplay.md](reports/cs_gameplay.md) | [reports/cs_gameplay.json](reports/cs_gameplay.json)
- **C# Compose (230 files)**: [reports/cs_compose.md](reports/cs_compose.md) | [reports/cs_compose.json](reports/cs_compose.json)
- **Shaders (43 matched + 2 dead)**: [reports/shaders.md](reports/shaders.md) | [reports/shaders.json](reports/shaders.json)
- **Scenes, Prefabs & Assets (9 categories)**: [reports/assets_scenes.md](reports/assets_scenes.md) | [reports/assets_scenes.json](reports/assets_scenes.json)
- **Plugins, Packages, `.asmdef` & `ProjectSettings`**: [reports/plugins_config.md](reports/plugins_config.md) | [reports/plugins_config.json](reports/plugins_config.json)
- **Inventory & Aggregated Data**: [data/inventory.json](data/inventory.json), [data/csharp_triage.json](data/csharp_triage.json), [data/aggregated_matrix.json](data/aggregated_matrix.json)
