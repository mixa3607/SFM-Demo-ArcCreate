# Unity Assets & Scenes Fidelity Audit — ArcCreate 1.2.68

Comparing upstream [`Arcthesia/ArcCreate` `Assets/`](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets) (tag `1.2.68`, commit `2843612f`) against clean-room recovered [`unity-project/Assets/`](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets) (tag `unity-clean-room-cutoff-v1.2.68`, commit `40bd16a`), using the strict Criticality Matrix (`D0`–`D4` Drift, `P0`–`P4` Pain).

## Executive Summary

| Category | Upstream | Recovered | Overall D | Overall P | Headline Assessment |
|---|---:|---:|---:|---:|---|
| **Scenes** | 8 | 8 | `D2` | `P2` | All 5 active Windows scenes have **0 missing scripts**, **0 dangling refs**, and exact Camera/Canvas/RenderSettings/PostProcessing parity; 278 `PrefabInstance` links flattened (`D1/P2`); 3 mobile-only scenes have 38 missing scripts (`D3/P1`). |
| **Prefabs** | 89 | 58 | `D2` | `P2` | All 51 active runtime prefabs + all 4 `Resources/` prefabs have 0 missing scripts and exact GO/MB counts; 30 scene-baked/unused prefabs absent as standalone `.prefab`s; 16 nested `PrefabInstance` links flattened; 7 mobile-only prefabs have 10 missing scripts. |
| **Materials** | 74 | 86 | `D1` | `P1` | **71/71 active materials** match 100% on Shader (incl. 6 Graphy UPM shaders), queue, instancing, colors, and active textures; 13 extra `.mat`s are extracted TMP sub-assets; 3 unreferenced materials stripped. |
| **Textures & Sprites** | 234 | 289 (+110 `.asset`) | `D3` | `P2` | **Highest defect density**: Phase B tight-mesh remapping shrank 9-slice borders by 1–12 px on 6 sprites (4 active) and shifted pivots (>0.005) on 22 active + 14 mobile sprites; app icons (`Logo*`) missing; 23 Uncompressed UI icons re-compressed; `VideoFileIcon` downscaled `64x80`→`51x64`; 110 sprites remain standalone `Assets/Sprite/*.asset`. |
| **Fonts & TMP** | 16 bins + 13 TMP | 13 bins + 13 TMP | `D2` | `P1` | **13/13 recovered `.ttf`/`.otf` binaries are SHA256 identical**; **13/13 `TMP_FontAsset`s** and `TMP Settings.asset` match upstream 100%; 3 source fonts missing (`Saira-Medium/Regular.ttf`, `NORTHWEST-B.otf`) because Saira SDF was already static (`popMode=0`) upstream. |
| **ScriptableObjects** | 68 | 66 | `D2` | `P0` | **65/65 active SOs** (incl. `PostProcessing Profile` 10/10 effect docs) are **100% semantically identical**; 3 unused/mobile SOs stripped (`Grid`, `LightSkin`, `NativeFilePickerCustomTypes`). |
| **AudioClips** | 11 | 10 | `D2` | `P2` | 10/10 active clips match channels, sample rate, and exact duration to 0.0001s; 8 lossless `.wav`s (incl. 32-bit float `Arc`/`Tap` hitsounds) transcoded to `.ogg` Vorbis with `.meta` quality lowered `1.0`→`0.75` (double-lossy rebuild risk); 1 unused clip stripped. |
| **Meshes** | 5 `.fbx` | 14 `.asset` | `D2` | `P2` | **14/14 active sub-meshes** recovered 1:1 from the 5 upstream `.fbx` files; editable DCC `.fbx` source format lost (moderate 3D modding pain). |
| **StreamingAssets & Resources** | 21 + 14 | 21 + 17 | `D2` | `P1` | **21/21 `StreamingAssets` are SHA256 byte-for-byte identical (`D0/P0`)**; all 14 `Resources/` assets recovered; TMP subdirectories lowercased (`fonts & materials`, `sprite assets`, `style sheets`) vs Title Case in `TMP Settings.asset`. |

---

## 1. Scenes (`D2 / P2`)

### Build Settings & Desktop vs. Mobile Platform Gating
Both upstream and recovered [`ProjectSettings/EditorBuildSettings.asset`](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/ProjectSettings/EditorBuildSettings.asset) list all **8 scenes** enabled (`enabled: 1`) in the exact same order (`Boot`, `Compose`, `Gameplay`, `Remote`, `Select`, `Storage`, `Result`, `Greeting`), matching upstream [`Assets/Editor/ScriptBatch.cs`](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Editor/ScriptBatch.cs).

However, upstream explicitly gates 3 scenes (`Select`, `Result`, `Remote`) to mobile builds:
- [`Assets/Scripts/Selection/ArcCreate.Selection.asmdef`](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Selection/ArcCreate.Selection.asmdef): `excludePlatforms: [LinuxStandalone64, macOSStandalone, WindowsStandalone32, WindowsStandalone64]`.
- [`Assets/Scripts/Remote/GameplayControl/ArcCreate.Remote.Gameplay.asmdef`](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Remote/GameplayControl/ArcCreate.Remote.Gameplay.asmdef): `includePlatforms: [Android, Editor, iOS]`.
- [`Assets/Scripts/SceneTransition/SceneNames.cs`](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/SceneTransition/SceneNames.cs#L15-L23): under `#elif UNITY_STANDALONE`, `DefaultScene = ComposeScene` (whereas mobile/Editor uses `GreetingScene` → `SelectScene` → `GameplayScene` → `ResultScene` / `RemoteScene`).

### Per-Scene Comparison

| Scene | Role (Windows) | Up GOs (+stripped) | Rec GOs | Up PrefabInst | Up MBs | Rec MBs | Rec Missing Scripts | Rec Dangling Refs | Cameras / Canvases / RenderSettings |
|---|---|---:|---:|---:|---:|---:|---:|---:|---|
| `Boot` | **Active** | 47 (+1) | 99 | 1 (`[Graphy]`) | 83 | 176 | **0** | **0** | 1 Cam exact; 1→2 Canvases (unpacked `[Graphy]`); RenderSettings exact |
| `Compose` | **Active** | 719 (+172) | 2,056 | 240 | 1,117 | 2,923 | **0** | **0** | 1 Cam, 4 Canvases, 3 CanvasScalers, RenderSettings exact |
| `Gameplay` | **Active** | 189 (+0) | 189 | 0 | 243 | 243 | **0** | **0** | 2 Cams, 13 Canvases, 7 CanvasScalers, RenderSettings & PostProcessing exact |
| `Greeting` | **Active** | 9 (+0) | 9 | 0 | 12 | 12 | **0** | **0** | 1 Cam, 1 Canvas, 1 CanvasScaler, RenderSettings exact |
| `Storage` | **Active** | 37 (+0) | 41 | 2 | 60 | 66 | **0** | **0** | 0 Cams, 1 Canvas, 1 CanvasScaler, RenderSettings exact |
| `Select` | Mobile-only | 421 (+0) | 513 | 35 | 618 | 765 | **33** (`Selection`) | N/A | 1 Cam, 7 Canvases exact |
| `Result` | Mobile-only | 77 (+0) | 77 | 0 | 109 | 109 | **1** (`Selection`) | N/A | 1 Cam, 3 Canvases exact |
| `Remote` | Mobile-only | 21 (+0) | 21 | 0 | 38 | 38 | **4** (`Remote.Gameplay`) | N/A | 0 Cams, 3 Canvases exact |

### Findings
- **`AST-01` (`D1/P2`) — Complete Scene PrefabInstance Flattening**: All **278 `PrefabInstance`** references across upstream scenes (`Compose`: 240, `Select`: 35, `Storage`: 2, `Boot`: 1 `[Graphy]`) were permanently unpacked by Unity's build pipeline / AssetRipper into raw scene GameObjects (`PrefabInst = 0` in all recovered scenes). Runtime hierarchy and component wiring are identical, but editing shared Compose UI widgets (e.g., 39 `NumberInputField`, 33 `TextIconButton`, 26 `Toggle`, 25 `InputField` instances) in Unity Editor requires manual repetition.
- **`AST-02` (`D3/P1`) — 38 Missing Scripts in 3 Mobile-Only Scenes**: Because Unity stripped `ArcCreate.Selection` and `ArcCreate.Remote.Gameplay` from the Windows IL2CPP binary, `Select.unity` (33 MBs across 27 script types), `Result.unity` (1 MB: `ResultScreen`), and `Remote.unity` (4 MBs across 3 script types) contain missing-script components. Unreachable on Windows, though leaving them enabled in `EditorBuildSettings.asset` produces missing-script build warnings.
- **`AST-03` (`D1/P0`) — 8 Generated `LightingData.asset` Files**: Upstream scenes have `m_LightingDataAsset: {fileID: 0}`; recovered scenes link 8 AssetRipper-generated `Assets/Scenes/<Scene>/LightingData.asset` files.

---

## 2. Prefabs (`D2 / P2`)

- **Inventory**: Upstream has **89** `.prefab` files (`77` in `Assets/Prefabs/`, `12` in `Assets/Plugins/`). Recovered has **58** `.prefab` files (`54` in `Assets/GameObject/`, `4` in `Assets/Resources/`).
- **Runtime `Resources/` Prefabs (`D1/P0`)**: All 4 `Resources.Load`-loaded plugin prefabs were recovered into [`Assets/Resources/`](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Resources) with **exact 1:1 GameObject and MonoBehaviour counts** and 0 missing scripts:
  - `DynamicPanel.prefab`: `6 GOs / 13 MBs` (exact)
  - `DynamicPanelPreview.prefab`: `1 GO / 1 MB` (exact)
  - `DynamicPanelTab.prefab`: `5 GOs / 13 MBs` (exact)
  - `SimpleFileBrowserCanvas.prefab`: `119 GOs / 182 MBs` (exact)
- **Active Prefabs (`51/51`)**: **0 unresolved scripts** and **0 dangling asset references**. Upstream duplicate name `GroupRow.prefab` (`Editor/Tables/` vs `Selection/`) was cleanly disambiguated into `GroupRow.prefab` (16 GOs, active) and `GroupRow_0.prefab` (5 GOs, mobile).

### Findings
- **`AST-04` (`D2/P2`) — 30 Upstream Prefabs Absent as Standalone `.prefab` Assets**: Exhaustive reference scanning proved that **25 of the 30** missing prefabs (21 `Assets/Prefabs/Editor/*` UI controls, 3 `Assets/Prefabs/Selection/*` UI controls, and `[Graphy].prefab`) were **only** placed via `PrefabInstance` (`m_SourcePrefab`) and never referenced by C# fields for runtime `Instantiate()`. Unity inlined them into `Compose.unity`, `Boot.unity`, `Select.unity`, and parent prefabs at build time. The remaining 5 (`TextIconButtonSquare.prefab`, `[Graphy] VR.prefab`, and 4 internal Graphy module prefabs) had 0 direct scene references.
- **`AST-05` (`D1/P2`) — Nested Prefabs Flattened**: All **16 nested `PrefabInstance`** links across 11 upstream prefabs (e.g., `ChartRow`, `CustomLayoutRow`, `ArcColorInputField` nesting `IconButton`; `CheckboxMacroField` nesting `Toggle`; `DropdownMacroField` nesting `Dropdown`; `CameraRow` nesting `ColumnName`) were flattened to 0 nested links.
- **`AST-06` (`D3/P1`) — 10 Missing Scripts in 7 Mobile-Only Prefabs**: `DifficultyCell`, `GroupRow_0`, `LevelRow`, `LocaleCell`, `PackCell`, `PlayResultDisplay` (`ArcCreate.Selection`, 9 MBs) and `RemoteDeviceRow` (`ArcCreate.Remote.Gameplay`, 1 MB). Unreachable on Windows.

---

## 3. Materials (`D1 / P1`)

- **Inventory**: Upstream has **74** `.mat` files (`61` `Assets/Materials`, `4` `Assets/Fonts`, `7` `Assets/Plugins`, `2` `Assets/TextMesh Pro`). Recovered has **86** `.mat` files (`82` `Assets/Material`, `4` `Assets/Resources/fonts & materials`).
- **Parity**: **71/71 active matched materials** match upstream **100%** on:
  - Assigned Shader (including all 6 Graphy materials resolving cleanly to `Graphy/Graph Standard` and `Graphy/Graph Mobile` in UPM `com.tayx.graphy`).
  - `m_CustomRenderQueue` and `m_EnableInstancingVariants`.
  - All active color values and `_MainTex` texture bindings (6 gameplay materials gained explicit default property entries `_Properties`, `_Tint`, `_TraceColor` from recovered custom shader `Properties` blocks; `NotePreview` and `LiberationSans SDF - Drop Shadow/Outline` gained default `_Cull: 0` / `_CullMode: 0`).
- **Stale Shader Keywords (`D1/P0`, no visual impact)**: 10 gameplay materials (`Arc`, `ArcCap`, `FloatLine`, `Grid`, `Hold`, `Sprite`, `Tap`, `TapParticle`, `Track`, `TrackEdge`) carried `ETC1_EXTERNAL_ALPHA` and 3 judgement text materials (`TextGoodParticle`, `TextLostParticle`, `TextPerfectParticle`) carried `_COLOROVERLAY_ON _EMISSION` in upstream's Unity 2021 `m_ShaderKeywords`. Unity 2022 (`serializedVersion: 8`) moved them into `m_InvalidKeywords` because their assigned custom shaders (`Gameplay/Arc`, `Gameplay/InstancedSprite`, etc.) do not declare those keywords.

### Findings
- **`AST-07` (`D2/P0`) — 3 Stripped Unused Materials**: `ArcHighlight.mat`, `Background.mat`, and `FadeMiddlle.mat` have **0 references** anywhere in upstream scenes, prefabs, or ScriptableObjects.
- **`AST-08` (`D1/P1`) — 13 Externalized TMP Sub-Asset Materials**: AssetRipper split embedded TMP font atlas and sprite materials into standalone `.mat` files (`Assets/Material/*Atlas Material.mat`, `TextMeshPro_Sprite*.mat`, `LiberationSans SDF Material*.mat`) and flattened folder structure into `Assets/Material/`.

---

## 4. Textures & Sprites (`D3 / P2`)

- **Inventory**: Upstream has **234** textures (`189` `Assets/Textures`, `44` `Assets/Plugins`, `1` `Assets/TextMesh Pro`). Recovered has **289** textures (`288` `Assets/Texture2D`, `1` `Assets/Resources`) plus **110** standalone `Assets/Sprite/*.asset` files.
- **Duplicate Stem Verification**: 8 apparent dimension/stem mismatches (`RankAllGood..RankNone`, `Button`, `Difficulty`) are actually valid disambiguations of upstream duplicate filenames (`Result/ClearResult/Rank*.png` `837x103` → `Rank*_0.png` vs `Result/ClearResultShort/Rank*.png` `229x111` → `Rank*.png`; `Selection/Dialogs/Button.png` vs `Selection/Info/Button.png` → `Button_0.png`; `Gameplay/HUD/Difficulty.png` vs `Result/Difficulty.png` → `Difficulty_0.png`). The **only true dimension mismatch** in the project is `VideoFileIcon.png` (`64x80` → `51x64`).

### Findings
- **`AST-09` (`D3/P2`) — 9-Slice Border Shrinkage from Tight-Mesh Sprite Remapping**:
  Commit `40bd16a` remapped 63 tight-trimmed standalone `Assets/Sprite/*.asset` files (`spriteMeshType: 1`) to native `Texture2D` sprites (`fileID: 21300000`). However, Unity stores compiled tight-mesh `m_Border` relative to the alpha-cropped `m_RD.textureRect`, not the full image canvas. Copying `m_Border` directly onto `TextureImporter.spriteBorder` without adding back `textureRectOffset` shrank 9-slice borders by `1–12 px` (with fractional pixels) on 6 sprites (4 actively used in `Gameplay.unity`):

  | Sprite | Alpha BBox (Dims) | Upstream `spriteBorder` | Recovered `spriteBorder` | Delta | Active / Mobile Refs |
  |---|---|---|---|---|---|
  | `Dialog Background` | `(14,0,1512,900)` (`1526x900`) | `{221, 189, 835, 380}` | `{208.92, 189, 822.92, 380}` | **-12.08 px L/R** | 0 active / 6 `Select` |
  | `Setup Button (Calibration)` | `(5,5,190,46)` (`195x51`) | `{27, 9, 27, 9}` | `{23.92, 5.92, 23.92, 5.92}` | **-3.08 px all** | **1 `Gameplay`** / 9 `Select` |
  | `InfoLight` | `(3,0,681,349)` (`681x350`) | `{113, 0, 0, 0}` | `{111.95, 0, 0, 0}` | **-1.05 px L** | **3 `Gameplay`/SO** / 4 `Select` |
  | `Button` | `(2,0,276,85)` (`279x85`) | `{93, 0, 93, 0}` | `{92.92, 0, 91.92, 0}` | **-1.08 px R** | **4 `Gameplay`** / 14 `Select` |
  | `ButtonSymmetrical` | `(279x85)` | `{57, 0, 59, 0}` | `{56.92, 0, 57.92, 0}` | **-1.08 px R** | **2 `Gameplay`** / 0 mobile |
  | `Settings Panel Background` | — | `{0, 0, 831, 0}` | `{0, 0, 830.92, 0}` | -0.08 px R | 0 active / 3 `Select` |
  | `TrianglePattern` | `(0,0,100,174)` | `{0, 13, 0, 0}` | `{0, 0, 0, 0}` | -13 px B | 0 refs (unreferenced) |

- **`AST-10` (`D2/P2`) — Tight-Mesh Sprite Pivot Drift**: The same tight-crop offset bug shifted `spritePivot` on **84 matched textures** (all 63 Phase B tight-remapped sprites with asymmetric transparent margins). **22 active Windows sprite refs** and **14 mobile sprite refs** shifted by `>0.005` (up to `±0.072`), including `DropdownArrow` (`{0.5,0.5}` → `{0.4545, 0.5722}`), `PalleteSky` (`→ {0.4953, 0.4341}`), `Checkmark` (`→ {0.4997, 0.5560}`), `KofiLogo` (`→ {0.4500, 0.5349}`), all 8 `AxisB..AxisSoSo` Compose icons (`→ ~{0.466, 0.465}`, 26 refs), and `PauseLight`/`PauseConflict` (`→ {0.5267, 0.4673}`). UI `Image` `RectTransform` layout masks this on static screens (explaining 0.0000% >15px visual diff in `40bd16a`), but pivot-based rotations, `SetNativeSize`, or world-space `SpriteRenderer` uses are off-center.
- **`AST-11` (`D3/P2`) — Missing Application Icons (`Logo.png`, `LogoDesktop.png`)**: `Logo.png`, `LogoDesktop.png`, `LogoBack.png`, and `LogoTransparent.png` are missing from `Assets/Texture2D/`, and recovered `ProjectSettings.asset` has `m_BuildTargetIcons: []` (Windows exe icons reside in the PE `.rsrc` section, not Unity asset bundles). Rebuilt `ArcCreate.exe` ships with the default Unity icon.
- **`AST-12` (`D2/P2`) — Systemic `TextureImporter` Compression & MaxSize Drift**:
  - `textureCompression` changed on **202/202** matched textures: `178` changed `Normal (1)` → `High Quality (2)`, **`23` SimpleFileBrowser icons/9-slice backgrounds degraded from `Uncompressed (0)` → `High Quality (2)`** (adding BC7/DXT block artifacts to 32–64 px crisp UI icons), and `1` (`ResizeCursor`) changed `1` → `0`.
  - `25` textures (`24` SimpleFileBrowser icons + `EmojiOne`) lost `maxTextureSize: 32/64/512` caps (reset to `2048`), and `VideoFileIcon.png` was permanently downscaled to `51x64` (`PPU=79.6875`) vs upstream `64x80` (`PPU=100`).
  - (`filterMode: -1` → `1` on 31 textures is `D0/P0`: `-1` resolves to default Bilinear `1`.)
- **`AST-13` (`D2/P1`) — 36 Gameplay Textures Downgraded `Sprite (8)` → `Default (0)`**: Includes `ArcBody`, `ArcCap*`, `ArcTap*`, `Hold*`, `Tap*`, `TapSfx`, `Banner`. All runtime SOs (`NoteJoycon*`, `NoteTouch*`, `Particle*`) reference them as `Texture2D` (`fileID: 2800000`), so upstream's `ArcCap*` pivot `{0.5, 0.3}` was never used at runtime (`0` runtime impact).
- **`AST-14` (`D2/P1`) — Multi-Sprite Sheet Slices Lost on 7 Sheets**: `TapColorless/Conflict/Light/MiraiConflict/MiraiLight` (16 sub-sprites each), `TapSfx` (29), and `EmojiOne` (15) have empty `spriteSheet.sprites` in recovered. Verified **0 runtime impact**: `TapParticle.prefab` (`4x4`) and `TapSfxParticle.prefab` (`6x5`) use ParticleSystem `UVModule` **Grid mode (`mode=0`)** on raw `Texture2D`, and `EmojiOne` uses `TMP_SpriteAsset` glyph rects.
- **`AST-15` (`D1/P2`) — Hybrid Standalone `Assets/Sprite/*.asset` Layout**: 110 non-tight sprites (316 refs across active/mobile scenes, zero overlap with the 63 remapped sprites) remain standalone `Assets/Sprite/*.asset` files. All 110 preserve exact integer `m_Border`, `m_Pivot`, and `m_PixelsToUnits` matching upstream, but create a split editing workflow in Unity Editor.
- **`AST-16` (`D2/P0`) — Stripped Unused/Editor Textures & Extracted Package Textures**: 19 additional upstream-only textures are unused/editor-only (4 unused `DynamicPanels/Cursors/*.psd` — `PanelCursorHandler` is not attached in `Compose.unity`; 5 DOTween editor icons; 4 Graphy editor logos; 6 unused UI textures). 87 recovered-only textures are extracted package/built-in assets (66 PostProcessing `LDR_LLL1_*`/`AreaTex`/`SearchTex`, `EmojiData_v14_google_64.png`, 3 static TMP atlas PNGs, `Splash Screen Unity Logo.png`, and 8 disambiguated duplicate stems).

---

## 5. Fonts & TextMesh Pro (`D2 / P1`)

- **Binary Font Parity**: **13/13** recovered `.ttf`/`.otf` files (`NotoSans-{Bold,Light,Regular}.ttf`, `NotoSans{HK,JP,KR,SC}-Regular.otf`, `NotoSansThai.ttf`, `SourceCodePro-Regular.otf`, `Roboto-{Bold,Regular}.ttf`, `MaterialIcons-Regular.ttf`, `LiberationSans.ttf`) are **SHA256 byte-for-byte identical** to upstream.
- **TMP_FontAsset Parity (`13/13`)**: Every single TMP font asset matches upstream on `m_AtlasPopulationMode` (10 dynamic `popMode=1`, 3 static `popMode=0`: `Saira-Medium SDF`, `Saira-Regular SDF`, `LiberationSans SDF`), atlas size (`1024x1024` / `512x512`), padding (`9` / `3`), render mode (`4165` / `32806` / `4169`), sampling point size (`90`/`89`/`86`/`55`/`35`), line height, `m_SourceFontFile` link, and baked glyph count (`661` for Saira, `250` for LiberationSans).
- **`TMP Settings.asset` Parity**: **100% semantically identical** — default font (`NotoSans-Regular SDF`), all 6 fallback fonts in exact order (`NotoSansJP`, `NotoSansHK`, `NotoSansKR`, `NotoSansSC`, `NotoSansThai`, `NotoSans-Regular`), default sprite asset (`EmojiData_v14_google_apple`), `Default Style Sheet`, line-breaking character lists, and all layout flags match.

### Findings
- **`AST-17` (`D2/P2`) — 3 Missing Source Font Binaries**: `Saira-Medium.ttf` (82.8 KB), `Saira-Regular.ttf` (82.8 KB), and `NORTHWEST-B.otf` (6.0 KB, Graphy) are absent from `Assets/Font/`. Zero runtime impact because `Saira-Medium SDF` and `Saira-Regular SDF` were already baked static (`popMode=0`, `m_SourceFontFile=null`, 661 glyphs) in upstream so Unity never packaged the `.ttf`s into the compiled build. However, modders cannot regenerate Saira SDF atlases with new Unicode glyphs without re-acquiring the open-source Saira `.ttf` files.
- **`AST-18` (`D2/P0`) — 2 Stray Cached Glyphs in `SourceCodePro-Regular SDF.asset`**: Upstream dynamic asset has `0` cached glyphs; recovered commit `40bd16a` serialized `2` cached glyphs during Editor import (harmless at runtime).

---

## 6. ScriptableObjects (`D2 / P0`)

- **Active SO Parity (`65/65` Exact)**: Every single active ScriptableObject — all 62 ArcCreate SOs (`15 ThemeColor`, `11 TrackSkinOption`, `8 StringSO`, `5 ParticleSkinOption`, `4 AccentOption`, `4 SingleLineOption`, `3 AlignmentOption`, `2 NoteSkinOption`, `2 JoyconNoteSkinOption`, `2 TouchNoteSkinOption`, `1 ThemeGroup`, `1 ColorSO`, `1 GameplayData`, `1 SpriteSO`, `1 KeystrokeSprites`, `1 StorageData`), `DOTweenSettings.asset`, `SimpleFileBrowser/DarkSkin.asset`, and `PostProcessing Profile.asset` (**all 10 sub-effect docs**: `AutoExposure`, `Bloom`, `ChromaticAberration`, `ColorGrading`, `DepthOfField`, `Grain`, `LensDistortion`, `MotionBlur`, `Vignette`, `PostProcessing Profile`) — matches upstream **100% semantically**.
- **False-Positive Verification**: Apparent YAML diffs in upstream `KeystrokeSprites.asset` (`releaseContainerSprite`, `pressContainerSprite`, `releaseColor`, `pressColor`) and `NoteJoyconConflict/Light.asset` / `NoteTouchConflict/Light.asset` (`holdHighlightSkin*`) were verified against upstream C# (`KeystrokeSprites.cs`, `JoyconNoteSkinOption.cs`, `TouchNoteSkinOption.cs`) to be **stale dead fields removed from upstream code before 1.2.68** (all 6 `holdHighlightSkin*` GUIDs do not even exist in upstream). The 5 `ParticleSkinOption` assets only add Unity 2022's `Gradient.m_ColorSpace: -1`.

### Findings
- **`AST-19` (`D2/P0`) — 3 Stripped Unused/Mobile SOs**: `ThemeColor/Grid.asset` (0 upstream refs), `SimpleFileBrowser/LightSkin.asset` (unused; Compose uses `DarkSkin`), and `NativeFilePickerCustomTypes.asset` (mobile-only; provided by UPM package in recovered).

---

## 7. AudioClips, Meshes, StreamingAssets & Resources

### AudioClips (`D2 / P2`)
- **Inventory**: Upstream has **11** clips (`8 .wav`, `3 .ogg`); recovered has **10** clips (`10 .ogg`). All 10 active clips match upstream channels (stereo), sample rate (`44100 Hz` × 9, `48000 Hz` `vineboom`), and exact duration to `0.0001 s`.
- **`AST-20` (`D2/P2`) — Lossy `.wav` → `.ogg` Transcoding & Quality Drop (`1.0` → `0.75`)**: All 8 upstream lossless `.wav` clips (including 32-bit IEEE float PCM hitsounds `Arc.wav` and `Tap.wav`) were extracted as lossy Vorbis `.ogg` from the compiled build, and all 10 `.meta` files reverted to Unity's default `quality: 0.75` (vs upstream `1.0`) and omitted `preloadAudioData: 1`, causing double-lossy Vorbis re-encoding at lower bitrate on rebuilt Windows players.
- **`AST-21` (`D2/P0`) — 1 Stripped Unused Clip**: `SongStartPostLoadAlt.wav` (630 KB, 3.5714s) has **0 references** anywhere in upstream scenes, prefabs, or SOs.

### Meshes (`D2 / P2`)
- **Inventory**: Upstream has **5 `.fbx`** files (`ArcDecorations`, `ArcTaps`, `ConnectionLine`, `Hold`, `Tap`); recovered has **14 `.asset`** Mesh files.
- **1:1 Sub-Mesh Mapping**:
  - `ArcDecorations.fbx` → `ArcCap.asset`, `ArcCapController.asset`, `HeightIndicator.asset` (3)
  - `ArcTaps.fbx` → `Arctap.asset`, `ArctapSfx.asset`, `ArctapShadow.asset` (3)
  - `ConnectionLine.fbx` → `ConnectionLine.asset` (1)
  - `Hold.fbx` → `Arc.asset`, `ArcHead.asset`, `Arctap_0.asset` (used by `Compose.unity`), `Hold.asset`, `Trace.asset`, `TraceHead.asset` (6; 3 unused sub-meshes `Beatline`, `ConnectionLine`, `Tap` stripped)
  - `Tap.fbx` → `Tap.asset` (1)
- **`AST-22` (`D2/P2`) — Loss of Editable `.fbx` Source Format**: Runtime geometry is 100% intact, but baking `.fbx` models into serialized Unity `.asset` Mesh blobs prevents direct Blender/DCC round-trip editing and strips `ModelImporter` controls.

### StreamingAssets & Resources (`D2 / P1`)
- **`StreamingAssets/` (`D0/P0`)**: All **21/21** files (`10` `Locales/*.yml`, `locale_list.yml`, `9` `Macros/**/*.lua` incl. EmmyLua `lib.lua`, `credits.txt`) are **SHA256 byte-for-byte identical** to upstream. Neither upstream `1.2.68` nor `original/files/` ships a `default.arcpkg`.
- **`Resources/` (`14` upstream across 4 folders → `17` recovered in `Assets/Resources/`)**: All 14 runtime resources (4 plugin prefabs, `DOTweenSettings`, `TMP Settings`, `LiberationSans SDF` + fallback + presets, `EmojiOne`, `Default Style Sheet`, 2 line-breaking `.txt` files) are present, plus 3 extracted LiberationSans atlas/material files.
- **`AST-23` (`D2/P1`) — Lowercased TMP `Resources/` Subdirectory Casing**: AssetRipper exported `Assets/Resources/fonts & materials/`, `sprite assets/`, and `style sheets/` in lowercase while `TMP Settings.asset` configures Title Case (`Fonts & Materials/`, `Sprite Assets/`, `Style Sheets/`). Safe on case-insensitive Windows NTFS, but breaks `Resources.Load()` on case-sensitive Linux/Android/macOS builds.
