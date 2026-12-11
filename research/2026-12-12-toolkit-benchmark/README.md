# SFM Toolkit Cross-Game Benchmark (3 Real Projects)

Comparative evaluation of the SFM toolkit across all three Unity IL2CPP titles processed to date, spanning a closed-source commercial 3D game, modern URP + Addressables, and pure-`.asmdef` modular C# architectures.

- **Game 1 (Internal Closed-Source Baseline)**: Commercial 3D Unity IL2CPP title (anonymized internal R&D baseline)
- **Game 2 (Demo #1)**: `Chop Chop 1.0` (`SFM-Demo-ChopChop`, upstream `UnityTechnologies/open-project-1@608eac98`)
- **Game 3 (Demo #2)**: `ArcCreate 1.2.68` (`SFM-Demo-ArcCreate`, upstream `Arcthesia/ArcCreate@2843612f`)

## Quantitative Comparison

| Metric | Game 1: Commercial 3D Title (Internal) | Game 2: `Chop Chop 1.0` | Game 3: `ArcCreate 1.2.68` |
|---|---|---|---|
| **Source availability** | Closed-source commercial 3D game | Open-source (clean-room + post-lock audit) | Open-source (clean-room + post-lock audit) |
| **Unity / IL2CPP / C#** | `2022.3.62f2` / C# `9.0` | `2020.3.17f1` / IL2CPP `v27.1` / C# `8.0` | `2022.3.62f3` / IL2CPP `v31.1` / C# `9.0` |
| **Render Pipeline** | Built-in RP + PostProcessing + `lilToon` + `UTS2` + `UniVRM` | **URP `10.6.0` + 43 ShaderGraphs** | Built-in RP + PostProcessing + GPU Instancing |
| **Unpacked game size** | `2,674.3 MiB` (`24` files; rebuilt `5.80 GB`) | `811.8 MiB` (`76` files) | `182.7 MiB` (`69` files) |
| **IL2CPP binary surface** | `76` images, `10,508` types, `167,943` methods | `60` images, `5,854` types, `74,984` methods | `82` images, `11,651` types, `144,410` methods |
| **`GameAssembly.dll.i64`** | `965.6 MiB` | `456.9 MiB` | `902.9 MiB` |
| **Unity assets (`sqlite`)** | `8,790` (`10` scenes / `45,455` GOs, `394` prefabs, `1,299` mats) | `4,670` (`15` scenes / `19,442` GOs, `106` prefabs, `514` mats) | `902` (`8` scenes / `5` active, `51` active prefabs, `71` active mats) |
| **Assembly layout** | `Assembly-CSharp` + `3` paid/closed plugin `.asmdef`s | `Assembly-CSharp` + `UOP1.StateMachine` | **Pure `.asmdef` (`9` first-party, no `Assembly-CSharp`)** |
| **Recovered C# (`lowered-cs`)** | **`1,210` files / `143,543` lines** (`4` asms) | `362` files / `22,129` lines (`2` asms) | `663` files / `77,277` lines (`9` asms) |
| **Stage 2 reconstructed / polished** | `931` overrides / `1,171` polish plans | `340` classes / `341` polish plans | `540` classes / `654` polish files |
| **Stage 2 worker cost (`deepseek-v4.1-flash`)** | Research / multi-model sweep phase | **~4% of $10/mo (~$0.40)** | **12.5% of $10/mo (~$1.25)** (`381.9M` tok) |
| **Orchestrator + subagents (`Gemini 4 Neon`)** | Multi-week greenfield toolkit R&D | Unquantified share of $20/mo Pro (1 cycle, ~48 prompts incl. tooling) | Unquantified share of $20/mo Pro (2 `/compact`s + 14 subagents, ~14 decisions) |
| **Custom shaders recovered** | `19/19` custom Built-in RP (`142/142` total, `0` err) | `16/16` custom URP from ShaderGraphs (`0` math diffs, `D0`) | `43/43` custom Built-in RP (`0` render regressions, `D3=0`) |
| **Standalone build verified** | Yes (`5.80 GB`, `0` C#/shader errors) | Yes (`60 FPS` frame-locked wipe video) | Yes (`0` log errors, `0.0000%` `>15px` Compose UI diff) |
| **Runtime BepInEx mods verified** | `Mods.Graphics`, `Mods.Localization`, `Mods.ConfigReloader` | `ChefFu` (code) + **`ChefsWardrobe` (Unity AssetBundle)** | `Sfm.Mods.ComposeTweaks` + `ConfigReloader` + `UnityExplorer` |
| **Post-audit C# fidelity** | `90.6%` clean (`858/947` via IDA semantic audit; `16` crit / `51` high across early runs) | **`99.4%` runtime `D0`** (`0` logic bugs in `110` gameplay/SM files; `2` LLM guard drops total) | **`93.3%` `D0`/`D1`** (`610/654`; `35` real regs: `18` EH loss + `11` Stage 2 LLM) |
| **Post-audit `P4` / `P3` blockers** | N/A (closed-source; no upstream oracle) | **`0` `P4`** / `5` `P3` (`1` C# + `4` Unity/AssetRipper) | **`0` `P4`** / `8` `P3` (all `8` in Stage 2 C#, `0` in shaders/assets) |

## Feature & Stress-Test Coverage Matrix

```mermaid
flowchart TB
    subgraph Covered["Proven Across the 3-Game Suite"]
        A["Game 1: Commercial 3D Title (Internal)<br/>2.6 GiB · 45k GOs · 143k LOC<br/>Paid Asset Store plugins (ES3, DynamicBone, Decal)<br/>Custom asset encryption assembly<br/>UniVRM / lilToon / UTS2 · 3D NavMesh/Mecanim"]
        B["Game 2: Chop Chop<br/>URP 10.6 + 43 ShaderGraphs -> HLSL D0<br/>Addressables (878) · Localization (495)<br/>New Input System · Timeline (10)<br/>AssetBundle Mod authored in recovered Unity"]
        C["Game 3: ArcCreate<br/>Pure .asmdef (no Assembly-CSharp)<br/>Heavy UniTask async/await · MoonSharp Lua VM<br/>43 custom HLSL shaders (BlendModes + Instancing)<br/>Custom forks of OSS plugins · UltraLiteDB"]
    end

    subgraph Unproven["Still Untested in Real-World Unity Gamedev"]
        U1["HDRP / Unity 6 (6000.x)"]
        U2["Burst / DOTS (lib_burst_generated.dll)"]
        U3["Obfuscation / Metadata Encryption / Anti-Cheat"]
        U4["10–30+ GB AA Asset Scale + FMOD/Wwise"]
    end

    Covered -.-> Unproven
```

## Recurring Systemic Findings Across All 3 Games

Comparing all three post-mortems cleanly separates **one-off per-game friction** from **universal toolkit defects** that appeared in multiple games:

1. **Cpp2IL / IL2CPP Exception-Handler Loss (`try/catch/finally` dropped)** — *Games 1, 2, 3*:
   - Appeared in all three corpora; accounted for **51.4% (`18/35`) of all C# regressions in ArcCreate** and drove defensive try/catch omissions in Chop Chop. Highest-ROI Stage 1/2 fix.
2. **Silent Stage 2 LLM Body Errors Passing Signature-Only Checks** — *Games 1, 2, 3*:
   - Game 1 (`87` LLM mistakes in early audit), Game 2 (`2` dropped null/validity guards + `#if false` evasion), Game 3 (`7` `D3/P3` struct-field-swap / JSON `(int)`-vs-`(long)` / missing-setter bugs + `ScenecontrolTable` duplicated inlined ctor).
   - **Shared lesson**: `polished-cs` and `lowered-cs` introduced **0.0% semantic regressions** in both Chop Chop and ArcCreate; all surviving C# runtime defects originate in **Stage 1a (Cpp2IL EH/attributes)** or **Stage 2a (LLM body reconstruction)**.
3. **3Dmigoto DXBC Shader Recovery Scales Exceptionally Well** — *Games 1, 2, 3*:
   - **`78 / 78` custom shaders across all 3 games** (`19` Built-in + `16` URP ShaderGraph + `43` Built-in BlendModes/Instancing) compiled with **zero errors and zero `D3`/`D4` visual regressions** (verified against upstream on `59/59` shaders across Chop Chop + ArcCreate).
4. **AssetRipper Recurring Export Traps** — *Games 2 & 3*:
   - **Audio degradation**: `.ogg.meta` `quality` regressed (`0` in Chop Chop, `0.75` + lossless `.wav`→`.ogg` in ArcCreate).
   - **9-slice sprite border drift (`1–12 px`)**: appeared in both Chop Chop (`7` UI sprites) and ArcCreate (`6` tight-trimmed sprites via `textureRectOffset`).
   - **Hidden `ProjectSettings` stripping flags**: `m_BuildTargetGroupLightmapEncodingQuality: []` (Chop Chop RGBM shadow washout, `D3/P3`) and `m_InstancingStripping: 0` (ArcCreate GPU instancing strip, `D3/P2`).
   - **Prefab flattening (`D1/P2` authoring pain)**: `2,600` `PrefabInstance`s in Chop Chop, `278` in ArcCreate — unavoidable Unity build physics, zero runtime impact.
5. **Cost & Autonomy Curve Across Generations**:
   - **Stage 2 amortized cost**: `~$0.40` (`340` classes, Chop Chop) to `~$1.25` (`540` classes, ArcCreate) on `deepseek-v4.1-flash` (`~$0.0012–$0.0023` per class including polish).
   - **Operator effort**: dropped from multi-week R&D (Game 1) → `~48` prompts over ~1 day incl. tooling build-out (Game 2) → **`~14` decisions / ~10–15 min active human time** end-to-end (Game 3).
   - **Zero `P4` blockers** in either upstream-audited project, and **zero defects blocking BepInEx IL2CPP runtime modding** against the original binaries across all 3 games.
