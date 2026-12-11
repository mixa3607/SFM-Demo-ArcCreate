# C# Reconstruction Fidelity Audit: `ArcCreate.Gameplay` (+ `ArcCreate.Remote.Gameplay`)

**Baseline compared:**
- **Upstream:** `/mnt/d/SFM/Arcthesia--ArcCreate` (tag `1.2.68`, commit `2843612f`)
- **Stage 2 Lowered C#:** `/home/mixa3607/REPOS/mixa3607/SFM-Demo-ArcCreate/extracted/lowered-cs/output/ArcCreate.Gameplay/`
- **Stage 3a Recovered Unity Project:** `/mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project` (tag `unity-clean-room-cutoff-v1.2.68`, commit `40bd16a`)
- **Machine-readable companion:** [cs_gameplay.json](file:///home/mixa3607/REPOS/mixa3607/SFM-Demo-ArcCreate/research/2026-12-12-upstream-diff/reports/cs_gameplay.json)

---

## 1. Executive Summary

Across all **234 matched recovered C# files** in `ArcCreate.Gameplay` (plus 1 pipeline provenance file, `SfmReconstructionAttribute.cs`, for 235 `.cs` files on disk):

- **95.7% (224 / 234) are semantically 1:1 with upstream** (`44 D0` + `180 D1`), with **0 `D4` unrecoverable/stubbed files** remaining after Stage 3a (the single Stage 2 `extern` stub in `Easing.InConst` was resolved cleanly in Stage 3a).
- **10 files (4.3%) contain behavioral or metadata drift (`6 D3`, `4 D2`)**, ALL originating in Stage 2 `class-reconstruct`:
  - **2 critical judgement timing bugs (`D3 / P3`)** in `TouchInputHandler.cs` and `AutoInputHandler.cs`: both swapped `AutoAtTiming` for `ExpireAtTiming` in `HandleTapRequests`, shifting manual Touch/Mouse lane taps by **-120 ms** and delaying Autoplay/AutoController Tap & ArcTap hits by **+120 ms** (plus delaying Autoplay Hold unlocks past `EndTiming + 100 ms`).
  - **3 critical Scenecontrol JSON deserialization bugs (`D3 / P3`)** in `Controller.cs` (assigning all 10 `Enable*Module` flags *before* channel setters, forcing every module enabled on import), `ValueToTextChannel.cs`, and `FloorPositionChannel.cs` (unboxing Newtonsoft.Json `Int64` tokens directly as `(int)` instead of `(long)`, throwing `InvalidCastException`).
  - **1 Scenecontrol runtime mutation bug (`D3 / P2`)** in `KeyChannel.cs` (`RemoveKeyAtTiming` calls `keySearch.Search(timing)` instead of `keySearch.Sort()`, leaving `CachedBinarySearch.count` stale and triggering `ArgumentOutOfRangeException`).
  - **1 high-impact missing `try/catch` (`D2 / P3`)** in `HitsoundService.cs` (`LoadCustomSfx` can fault `UniTask.WhenAll` before `IsLoaded = true`, permanently stalling `GameplayManager.Update()` if any custom `.wav` fails to load).
  - **3 lower-impact `D2` issues** in `Scene.cs` (`D2 / P2`), `GameplayManager.cs` (`D2 / P1`), and `Hold.cs` (`D2 / P1`).
- **9 of 14 subsystems have zero `D2+` defects:** `Audio`, `Camera`, `Chart`, `InputFeedback`, `Particle`, `Render`, `Score`, `Skin`, and `Utility` are 100% semantically faithful. Automated cross-checks across all 234 files confirmed **0 missing public API members**, **0 shader property name mismatches**, **0 missing runtime/MoonSharp/Emmy attributes**, **0 `I18n.S` key mismatches**, and **257/257 byte-exact `Perlin.perm` table parity**.
- **Upstream-only exclusions are 100% explained by Windows x64 build stripping:** `NativeAudioHitsoundPlayer` (`#if USE_NATIVE_AUDIO`, Android/iOS only) and the entire 3-file `ArcCreate.Remote.Gameplay` assembly (`includePlatforms: ["Android", "Editor", "iOS"]`) were never compiled into `original/files/`.

---

## 2. Criticality Matrix & Subsystem Breakdown

### 2.1 `ArcCreate.Gameplay` Criticality Matrix (`D` × `P`, 234 matched files)

| Drift \ Pain | `P0` (Zero) | `P1` (Mild) | `P2` (Moderate) | `P3` (High) | `P4` (Blocker) | **Row Total** |
|---|---:|---:|---:|---:|---:|---:|
| **`D0` (Exact 1:1)** | 44 | 0 | 0 | 0 | 0 | **44 (18.8%)** |
| **`D1` (Cosmetic / Structural)** | 143 | 37 | 0 | 0 | 0 | **180 (76.9%)** |
| **`D2` (Subtle Behavioral / Metadata)** | 0 | 2 | 1 | 1 | 0 | **4 (1.7%)** |
| **`D3` (Material Runtime Logic)** | 0 | 0 | 1 | 5 | 0 | **6 (2.6%)** |
| **`D4` (Missing / Broken)** | 0 | 0 | 0 | 0 | 0 | **0 (0.0%)** |
| **Col Total** | **187 (79.9%)** | **39 (16.7%)** | **2 (0.9%)** | **6 (2.6%)** | **0 (0.0%)** | **234 (100%)** |

### 2.2 Breakdown by Subsystem

| Subsystem | Files | `D0` | `D1` | `D2` | `D3` | `D4` | Notable `D2+` Findings |
|---|---:|---:|---:|---:|---:|---:|---|
| `Audio` | 13 | 2 | 11 | 0 | 0 | 0 | Clean |
| `Camera` | 2 | 1 | 1 | 0 | 0 | 0 | Clean |
| `Chart` | 15 | 2 | 13 | 0 | 0 | 0 | Clean |
| `Core` | 9 | 6 | 2 | 1 | 0 | 0 | `CGP-09` (`GameplayManager.cs`) |
| `Data` | 23 | 4 | 18 | 1 | 0 | 0 | `CGP-10` (`Hold.cs`) |
| `Hitsound` | 4 | 2 | 1 | 1 | 0 | 0 | `CGP-07` (`HitsoundService.cs`) |
| `InputFeedback` | 2 | 1 | 1 | 0 | 0 | 0 | Clean |
| `Judgement` | 23 | 12 | 9 | 0 | 2 | 0 | `CGP-01` (`TouchInputHandler.cs`), `CGP-02` (`AutoInputHandler.cs`) |
| `Particle` | 4 | 2 | 2 | 0 | 0 | 0 | Clean |
| `Render` | 6 | 2 | 4 | 0 | 0 | 0 | Clean |
| `Scenecontrol` | 106 | 5 | 96 | 1 | 4 | 0 | `CGP-03`, `CGP-04`, `CGP-05`, `CGP-06`, `CGP-08` |
| `Score` | 5 | 2 | 3 | 0 | 0 | 0 | Clean |
| `Skin` | 14 | 3 | 11 | 0 | 0 | 0 | Clean |
| `Utility` | 8 | 0 | 8 | 0 | 0 | 0 | Clean (Stage 3a fixed `Easing.InConst`) |
| **Total** | **234** | **44** | **180** | **4** | **6** | **0** | **10 files with `D2+` drift** |

---

## 3. Detailed `D3` Findings (Material Runtime Divergence)

### `CGP-01` — `TouchInputHandler.cs` (`D3 / P3`, Stage 2 `class-reconstruct`)
- **Recovered:** [TouchInputHandler.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Judgement/Input/TouchInputHandler.cs#L56-L150)
- **Upstream:** [TouchInputHandler.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Judgement/Input/TouchInputHandler.cs#L53-L116)
- **Defect:** In `HandleTapRequests`, every `LaneTapJudgementRequest` timing calculation reads `request.ExpireAtTiming` instead of `request.AutoAtTiming`:
  - Recovered L56: `int timingDiff = request.ExpireAtTiming - currentTiming;` (upstream L53: `req.AutoAtTiming - currentTiming`)
  - Recovered L89: `laneTiming = request.ExpireAtTiming;` (upstream L72 / L115: uses `req.AutoAtTiming`)
  - Recovered L149: passes `currentTiming - laneTiming` (i.e. `currentTiming - ExpireAtTiming`) into `ProcessLaneTapJudgement`.
- **Root cause:** `LaneTapJudgementRequest` has two adjacent `int` fields (`ExpireAtTiming` and `AutoAtTiming`); the Stage 2 reconstructor confused the two struct offsets for lane taps (while correctly reading `AutoAtTiming` for `ArcTapJudgementRequest` at L103, L135).
- **Runtime impact:** `Tap` sets `AutoAtTiming = Timing` and `ExpireAtTiming = Timing + 120` (`Values.MissJudgeWindow`). An on-time manual tap is judged as **`-120 ms` (Early Miss)**, making Max/Perfect hits impossible before expiration and biasing Tap-vs-ArcTap tie-breaking by +120 ms (and Hold unlock tie-breaking by `EndTiming + 100 - Timing`). Because `MouseInputHandler` inherits `HandleTapRequests` directly, **both Touch and Mouse manual play are severely broken** in the rebuilt player.

### `CGP-02` — `AutoInputHandler.cs` (`D3 / P3`, Stage 2 `class-reconstruct`)
- **Recovered:** [AutoInputHandler.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Judgement/Input/AutoInputHandler.cs#L14-L35)
- **Upstream:** [AutoInputHandler.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Judgement/Input/AutoInputHandler.cs#L19-L35)
- **Defect:** `HandleTapRequests` checks `if (currentTiming >= request.ExpireAtTiming)` on L20 (`laneTapRequests`) and L29 (`arcTapRequests`), instead of `request.AutoAtTiming` (upstream L19, L29). (`HandleHoldRequests` L43 and `HandleArcRequests` L57 correctly use `AutoAtTiming`.) The generated XML summary on L14 even rationalizes the wrong field ("whose ExpireAtTiming has passed, judging it as a miss (offset 0)").
- **Runtime impact:** In Autoplay, AutoController (`AutoControllerInputHandler` inherits `HandleTapRequests`), and `Autoplay`-flagged timing groups, all Tap and ArcTap notes trigger hitsounds, particles, and judgements **120 ms late** (audibly and visually desynced from music and from Hold/Arc ticks), and Hold notes never unlock/clip until `EndTiming + 100 ms` (after the hold ends).

### `CGP-03` — `Controller.cs` (`D3 / P3`, Stage 2 `class-reconstruct`)
- **Recovered:** [Controller.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Scenecontrol/Controller.cs#L677-L804)
- **Upstream:** [Controller.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Scenecontrol/Controllers/Controller.cs#L623-L746)
- **Defect:** In `DeserializeProperties`, all 10 module enable flags across all 9 controller interface blocks (`EnablePositionModule` L679, `EnableColorModule` L694, `EnableLayerModule` L707, `EnableTextModule` L716, `EnableNoteGroupModule` L727, `EnableDropRateModule` L750, `EnableCameraModule` L763, `EnableRectModule` L771, `EnableTextureModule` L785, `EnableTrackModule` L795) are assigned **before** assigning the module's channel properties.
  - Upstream explicitly saves `bool enable = (bool)properties[offset++];` (and `drEnable` on L693), assigns every channel property, and writes `Enable*Module = enable` **last**, because every concrete controller's channel property setter unconditionally sets `Enable*Module = true`.
  - Note that `CopyAllChannelsFrom` (recovered L99-209) preserved the correct post-assignment order.
- **Runtime impact:** Loading any serialized scenecontrol JSON via `ScenecontrolService.Import` forces **every module on every deserialized controller to `true`**, causing disabled modules (e.g., unused Camera, Track, Text, Color, Rect, or DropRate channels) to overwrite active HUD/camera/track state every frame.

### `CGP-04` — `ValueToTextChannel.cs` (`D3 / P3`, Stage 2 `class-reconstruct`)
- **Recovered:** [ValueToTextChannel.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Scenecontrol/ValueToTextChannel.cs#L44-L51)
- **Upstream:** [ValueToTextChannel.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Scenecontrol/Channels/TextChannels/ValueToTextChannel.cs#L35-L42)
- **Defect:** `DeserializeProperties` unboxes JSON integers directly to `int`:
  - Recovered L48-49: `charArray = new char[(int)properties[1]]; precision = (int)properties[2];`
  - Upstream L39-40: `charArray = new char[(long)properties[1]]; precision = (int)(long)properties[2];`
- **Runtime impact:** `SerializedUnit.Properties` is deserialized by Newtonsoft.Json as `List<object>`, where JSON integer literals are boxed as `System.Int64` (`long`). Direct unboxing to `int` throws `System.InvalidCastException` whenever a chart imports a scenecontrol JSON containing a `ValueToTextChannel`.

### `CGP-05` — `FloorPositionChannel.cs` (`D3 / P3`, Stage 2 `class-reconstruct`)
- **Recovered:** [FloorPositionChannel.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Scenecontrol/FloorPositionChannel.cs#L26-L30)
- **Upstream:** [FloorPositionChannel.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Scenecontrol/Channels/ContextChannels/FloorPositionChannel.cs#L21-L26)
- **Defect:** `DeserializeProperties` L28 writes `group = Services.Chart.GetTimingGroup((int)properties[0]);` instead of upstream L23 `int tg = (int)(long)properties[0];`.
- **Runtime impact:** Identical Newtonsoft.Json boxed-`Int64` failure as `CGP-04`: throws `System.InvalidCastException` on importing any scenecontrol JSON referencing a `FloorPositionChannel`.

### `CGP-06` — `KeyChannel.cs` (`D3 / P2`, Stage 2 `class-reconstruct`)
- **Recovered:** [KeyChannel.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Scenecontrol/KeyChannel.cs#L112-L160)
- **Upstream:** [KeyChannel.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Scenecontrol/Channels/EffectChannels/KeyChannel.cs#L122-L167)
- **Defect:**
  1. `RemoveKeyAtTiming(int timing)` (L149-160) calls `keySearch.Search(timing);` on L158 instead of `keySearch.Sort();` (upstream L165) after `keys.RemoveAt(index);`.
  2. `AddKey(...)` (L115, L142-144) also runs an unnecessary `keySearch.Sort()` before lookup and allocates a throwaway `new CachedBisect<Key, int>(keys, k => k.Timing, this); bisect.Sort();` on every insertion.
- **Runtime impact:** `CachedBinarySearch<Key, int>` updates its internal `count = list.Count` and resets checkpoints **only** inside `Sort()` (`CachedBinarySearch.cs` L64-65). Calling `Search()` instead leaves `count == keys.Count + 1`. Any subsequent query reaching the last remaining key (`cachedIndex == keys.Count - 1 < count - 1`) indexes `list[cachedIndex + 1]` inside `RecalculateCheckpoints()` (L132) and throws `ArgumentOutOfRangeException` (and removing the last key crashes immediately on `list[0]`). Rated `P2` because `RemoveKeyAtTiming` is only triggered by Lua scripts that dynamically delete keyframes. Siblings `KeyStringChannel.cs` and `KeyTextChannel.cs` correctly call `keySearch.Sort()`.

---

## 4. Detailed `D2` Findings (Subtle Behavioral / Exception / Metadata Drift)

### `CGP-07` — `HitsoundService.cs` (`D2 / P3`, Stage 2 `class-reconstruct`)
- **Recovered:** [HitsoundService.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Hitsound/HitsoundService.cs#L173-L195)
- **Upstream:** [HitsoundService.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Hitsound/HitsoundService.cs#L140-L159)
- **Defect:** `LoadCustomSfx` dropped the `try { ... } catch { }` block around `UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.WAV)` and `await req.SendWebRequest()`.
- **Runtime impact:** Upstream silently skips missing or unreadable custom hitsound `.wav` files. Without the `try/catch`, any failed request throws `UnityWebRequestException`, faulting `await UniTask.WhenAll(tasks)` in `LoadCustomSfxs` (L156) before `IsLoaded = true` (L157) executes. Because `GameplayManager.IsLoaded` requires `Services.Hitsound.IsLoaded`, **a single broken custom SFX permanently stalls gameplay**.

### `CGP-08` — `Scene.cs` (`D2 / P2`, Stage 2 `class-reconstruct`)
- **Recovered:** [Scene.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Scenecontrol/Scene.cs#L37-L238) and [L825-L1025](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Scenecontrol/Scene.cs#L825-L1025)
- **Upstream:** [Scene.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Scenecontrol/Controllers/Scene.cs#L435-L910)
- **Defects:**
  1. `GetNoteGroup(int tg)` (recovered L948-967 vs upstream L541-563) omits `try { ... } catch { return null; }`: an out-of-range timing group index raises an exception in Lua instead of returning `nil`.
  2. `WaitForTasksCompleteStateMachine.MoveNext` (recovered L220-228 vs upstream L626-635) catches task exceptions and logs them, but omits `Services.Scenecontrol.Clean()` (upstream L633), leaking spawned scenecontrol objects when a sprite fails to load.
  3. `GetSpriteStateMachine.MoveNext` (recovered L55-168 vs upstream L856-909) moves the `WaitForCache` polling loop inside `try/catch` and retains compiler-lowered `IAsyncStateMachine` structs (`GetSpriteStateMachine`, `WaitForTasksCompleteStateMachine`) with a dead `State == int.MinValue` branch.
  4. `CreateSprite` (L832 vs upstream L441) sets `SpriteRenderer.sharedMaterial` instead of `SpriteRenderer.material` (in Unity, both setters assign the material reference directly without cloning; minor idiom drift).

### `CGP-09` — `GameplayManager.cs` (`D2 / P1`, Stage 2 `class-reconstruct`)
- **Recovered:** [GameplayManager.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/GameplayManager.cs#L131-L204)
- **Upstream:** [GameplayManager.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/GameplayManager.cs#L70-L119)
- **Defects:**
  1. `ImportTestChartAndroid` (L159-204) was lowered from `async UniTask` to manual `UniTaskCompletionSource`, placing `awaiter.GetResult()` (L167, L174) **outside** the `try/catch` in `FinishImportTestChartAndroid` (L183-203), so a web request exception escapes unhandled instead of faulting `completionSource` (affects only the Android direct-boot test scene path).
  2. XML summary on `OnNoBootScene` (L131) states it "forces keyboard input mode", whereas `Settings.InputMode.Value = 4` (L143) is `InputMode.Mouse`.

### `CGP-10` — `Hold.cs` (`D2 / P1`, Stage 2 `class-reconstruct`)
- **Recovered:** [Hold.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Data/Hold.cs#L290-L299)
- **Upstream:** [Hold.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Data/Events/Hold.cs#L291-L300)
- **Defect:** `RequestTapJudgement` L295 sets `ExpireAtTiming = EndTiming + Values.HoldParticlePersistDuration` instead of upstream L296 `EndTiming + Values.GoodJudgeWindow`.
- **Runtime impact:** None on the pinned baseline (both constants are `const int = 100`), but misleads modders and couples particle persistence to Hold unlock expiry if either constant is edited.

---

## 5. Systemic `D1` Categories

| ID | Category | Scope | `D / P` | Summary |
|---|---|---|---|---|
| `CGP-S01` | Constant & enum literal inlining | ~32 files | `D1 / P1` | Compile-time `const` fields (`Values.*`, `Constants.*`, `SceneNames.SelectScene`, `Mathf.Deg2Rad`) and enum casts (`InputMode`, `ScoreDisplayMode`, `FrPmPosition`, `EarlyLateTextPosition`) are folded into raw literals (`53.5f`, `100`, `120`, `200`, `2000`, `4`, `2`, `"Select"`). |
| `CGP-S02` | Lowered control flow & async state machines | ~40 files | `D1 / P1` | Expanded `Mathf.Clamp`/`Lerp`/`RoundToInt`, inlined `Easing.OutBounce`, `string.Format` in place of `$""`, `if/else` chains in `ScenecontrolSerialization`, manual `UniTaskCompletionSource` callbacks (`AudioService`, `ParticleService`, `GameplayData`, `GameplayManager`), and manual `IAsyncStateMachine` structs in `Scene.cs`. |
| `CGP-S03` | File splits & partial merges | 16 files | `D1 / P0` | One-type-per-file emission split `Interfaces.cs` (10 files), `NoiseChannel.cs` (+ `Perlin.cs`), and `TriggerValueDispatch.cs` (+ `TriggerValueDispatchEvent.cs`), and merged `Arc.*.cs` (3 partials) and `TimingGroup.*.cs` (3 partials). |
| `CGP-S04` | Provenance attributes & XML docs | 176 files + 1 | `D1 / P0` | `[Sfm.Reconstruction(Model, Run, Notes)]` backed by `SfmReconstructionAttribute.cs`, plus synthesized `<summary>` comments. |
| `CGP-S05` | Platform-stripped code | 4 upstream files | `D1 / P0` | `NativeAudioHitsoundPlayer.cs` and `ArcCreate.Remote.Gameplay` (3 files) compiled out of Windows x64 baseline (see Section 7). |

---

## 6. Stage 3a Fix Evaluation (`lowered-cs` → `unity-project` → `upstream`)

An exact diff across all 235 files in `extracted/lowered-cs/output/ArcCreate.Gameplay/` vs `unity-project/Assets/Scripts/ArcCreate.Gameplay/` confirmed that **only 2 files were modified in Stage 3a**:

1. **[Easing.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Utility/Easing.cs#L28-L31)** (`InConst`) — **Verdict: Exact Match**
   - `lowered-cs` (L28): `public static extern float InConst(float start, float end, float x);` (`D4 / P4` compile & runtime blocker).
   - `unity-project` (L28-31): `public static float InConst(float start, float end, float x) { return start; }`.
   - `upstream` ([Easing.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Utility/Easing.cs#L112-L115)): `public static float InConst(float start, float end, float x) { return start; }`.
   - *Assessment:* Resolved the only `D4` stub in `ArcCreate.Gameplay` with 100% accuracy. All other easing curves and `StringMapping` (including upstream's own `"bnb" -> OutBounce` quirk) match upstream to float32 precision.

2. **[GameplayManager.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/GameplayManager.cs#L101-L125)** (`SetCameraViewportRect`, `SetCameraEnabled`) — **Verdict: Defensive Superset**
   - `lowered-cs` (L103-112): Unconditional `backgroundCamera.rect = rect; overlayCamera.rect = rect; Values.ScreenSize = ...` and `backgroundCamera.enabled = enable; overlayCamera.enabled = enable;` — identical to upstream L51-62.
   - `unity-project` (L101-125): Wraps each camera access in `if (backgroundCamera != null)` / `if (overlayCamera != null)`.
   - `upstream` ([GameplayManager.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/GameplayManager.cs#L51-L62)): Direct accesses without null guards.
   - *Assessment:* Strictly safer during editor inspection or scene teardown; zero runtime divergence during normal gameplay.

---

## 7. Recovered-Only & Upstream-Only Types

### 7.1 Recovered-Only Types (3 types)
- **`Scene.GetSpriteStateMachine` & `Scene.WaitForTasksCompleteStateMachine`** (`private struct : IAsyncStateMachine` nested in [Scene.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/ArcCreate/Gameplay/Scenecontrol/Scene.cs#L37-L238)): Compiler-generated UniTask async state machines from upstream `Scene.GetSprite` and `Scene.WaitForTasksComplete` that Stage 2 materialized explicitly instead of lifting back to `async UniTask` syntax (see `CGP-08` for the omitted `Services.Scenecontrol.Clean()` call in `WaitForTasksCompleteStateMachine`).
- **`Sfm.ReconstructionAttribute`** ([SfmReconstructionAttribute.cs](file:///mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project/Assets/Scripts/ArcCreate.Gameplay/SfmReconstructionAttribute.cs)): 13-line internal provenance attribute added by the pipeline.

### 7.2 Upstream-Only Types & Assembly (4 files)
- **`NativeAudioHitsoundPlayer`** ([NativeAudioHitsoundPlayer.cs](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Gameplay/Hitsound/NativeAudioHitsoundPlayer.cs)): Entire file is wrapped in `#if USE_NATIVE_AUDIO`, and `HitsoundService.Awake` instantiates it only under `#if (UNITY_ANDROID || UNITY_IOS) && USE_NATIVE_AUDIO && !UNITY_EDITOR`. Expectedly stripped from Windows x64 (`D1 / P0`).
- **`ArcCreate.Remote.Gameplay`** (3 files under `Assets/Scripts/Remote/GameplayControl/`):
  - `RemoteDeviceRow.cs` (48 lines)
  - `RemoteGameplayControl.cs` (397 lines)
  - `RemoteManager.cs` (406 lines)
  - [ArcCreate.Remote.Gameplay.asmdef](file:///mnt/d/SFM/Arcthesia--ArcCreate/Assets/Scripts/Remote/GameplayControl/ArcCreate.Remote.Gameplay.asmdef) sets `"includePlatforms": ["Android", "Editor", "iOS"]`. Unity excludes this assembly completely from `StandaloneWindows64` builds, so it does not exist in `original/files/` and has zero impact on Windows x64 modding or gameplay.
