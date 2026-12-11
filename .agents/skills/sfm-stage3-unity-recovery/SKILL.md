---
name: sfm-stage3-unity-recovery
description: >-
  Execute Stage 3a (Unity Project Recovery) of the SFM pipeline inside the
  standalone Windows NTFS Unity repository: remap package ComputeShaders and
  clean zero-ref dummy shaders, restore dynamic TMP_FontAsset atlases, extract
  and 3Dmigoto-decompile custom DXBC shaders, delegate bulk shader recovery via
  parallel subagents (after asking the operator), verify shaders/audit, build
  StandaloneWindows64, and smoke-test the rebuilt executable.
---

# SFM Stage 3a — Unity Project Recovery

Turn the bootstrapped Unity project (`0` C# compile errors from Hard-Lock #2)
into a visually faithful, shader-complete, launchable `StandaloneWindows64`
rebuild.

All edits in this stage happen directly inside the standalone Windows NTFS
Unity repository (`unityProject.localDir`), committed via
`./tools/win-exe.sh git.exe -C "<WIN_UNITY_DIR>"`.

## 1. Remap ComputeShaders & Clean Third-Party Dummy Shaders

1. Run `sfm-tools unity rebind` against `Assets/ComputeShader` (if present, e.g.
   `com.unity.postprocessing` compute shaders exported as dummy `.asset` files):
   ```bash
   ./tools/sfm-tools.sh unity rebind \
     --project "<unityProject.localDir>" \
     --dummy-compute-dir "<unityProject.localDir>/Assets/ComputeShader"
   ```
   Remove `Assets/ComputeShader/` once all references are remapped cleanly.
2. Audit `Assets/Shader/*.shader` for `DummyShader` stubs and cross-check which
   GUIDs are still referenced by any `.mat`, `.prefab`, `.unity`, `.asset`, or
   `.controller`:
   - Delete zero-reference package/built-in dummy duplicates (`PostProcessing`,
     `TextMeshPro`, `Graphy`, etc.) and their `.meta` files.
   - For open-source third-party shaders (e.g. `UI/ColorPicker`), replace the
     `.shader` body in-place from the upstream open-source shader while
     preserving the `.shader.meta` GUID.

## 2. Repair Dynamic `TMP_FontAsset` Atlases

AssetRipper cannot export 0x0 cleared dynamic TMP font atlases
(`m_AtlasPopulationMode: 1`, `m_ClearDynamicDataOnBuild: 1`), leaving dangling
`m_AtlasTextures` GUIDs that throw `MissingReferenceException` on scene load.

1. Check `Logs/audit-project.log` for `m_AtlasTextures` `MissingReferenceException`
   or scan `*.asset` for `m_AtlasPopulationMode: 1` with missing texture GUIDs.
2. Add a small Editor batchmode utility (referencing `Unity.TextMeshPro` in
   `Assets/Editor/Sfm.Editor.asmdef`) that allocates a blank
   `Texture2D(atlasWidth, atlasHeight, TextureFormat.Alpha8, false)` sub-asset
   via `AssetDatabase.AddObjectToAsset(tex, font)`, assigns `m_AtlasTextures[0]`
   and `m_AtlasTexture` via `SerializedObject`, sets
   `font.material.SetTexture(ShaderUtilities.ID_MainTex, tex)`, and calls
   `AssetDatabase.SaveAssets()`.
3. Re-run `./Tools/unity.sh audit` and confirm `MissingReferenceException` count
   is `0`.

## 3. Extract & 3Dmigoto-Decompile Custom Shaders

1. Install 3Dmigoto if not yet present:
   ```bash
   ./vendor/3dmigoto/fetch.sh
   ```
2. Extract DXBC subprograms and decompile via `vendor/3dmigoto/install/cmd_Decompiler.exe`:
   ```bash
   ./tools/sfm-tools.sh unity extract-shaders \
     --unity-db extracted/unity-assets/output/unity-assets.sqlite \
     --primary-root extracted/unity-assets/output \
     --out-dir "<scratch-dir>/extracted-shaders" \
     --name-prefix "<Prefix1/>" ...
   ```
   - **Unity 2021.2+ / 2022.3 caveat**: If `sfm-tools unity extract-shaders`
     reports `0 DXBC` because `m_SubPrograms` is empty, extract directly from
     `m_PlayerSubPrograms` (desktop D3D11 tier, typically last non-empty tier)
     and `m_CommonParameters` in `extracted/unity-assets/output/primary-content/Assets/Shader/*.json`.
   - Always slice exact DXBC container bytes using the `uint32` length at
     `dxbc_pos + 24` before passing to `cmd_Decompiler.exe -D` (trailing Unity
     parameter bytes cause `Error: 80004005`).
   - Stage `.bin` files + `cmd_Decompiler.exe` on NTFS and batch-decompile in a
     single `./tools/win-ps.sh` loop.

## 4. Reconstruct Custom Shaders (Operator Delegation Gate)

> [!IMPORTANT]
> Before launching bulk shader reconstruction (or any other large
> parallelizable recovery task), **ask the operator** whether to spawn parallel
> subagents for the dirty work (recommended) or use an alternative harness/batch
> approach.

When spawning parallel subagents:
- Partition shaders into disjoint groups by family (e.g. `BlendModes/*`,
  `Gameplay/*` core, `Gameplay/*` FX + `Compose/*`, `Sprites/*` + `UI/*`) with
  zero file overlap.
- Instruct each subagent to:
  - Follow `AGENTS.md` clean-room rules strictly.
  - Overwrite ONLY `Assets/Shader/<stem>.shader` in-place (NEVER modify or
    delete `.shader.meta` files).
  - Match exact `Shader "..."` name, `Properties` (attributes, types, defaults),
    Pass `Tags`, `GrabPass`, `Cull`, `ZWrite`, `ZTest`, `Blend`, `BlendOp`,
    `ColorMask`, `Stencil`, keywords (`#pragma multi_compile*`), GPU instancing
    (`UNITY_INSTANCING_BUFFER_START`), and CB uniform bindings.
  - **NEVER run `Unity.exe` inside subagents** (Unity locks the project folder;
    verification runs once in the coordinator).

After all subagents complete, run from the Unity project directory:
```bash
grep -l 'DummyShader' Assets/Shader/*.shader | wc -l   # expect 0
./Tools/unity.sh verify-shaders                        # expect errorShaders=0, totalErrors=0
```

## 5. Build & Smoke-Test `StandaloneWindows64`

1. Commit shader and asset recovery cleanly in the NTFS Unity repo.
2. Build the Windows x64 player:
   ```bash
   cd "<unityProject.localDir>"
   ./Tools/unity.sh build
   ```
   Confirm `[SfmBuild] Result=Succeeded, Errors=0`.
3. Launch the built executable briefly (~10–15s) via `./tools/win-ps.sh` with
   `-logFile <buildDir>\player-smoke.log`, confirm the process stays alive with
   a window title, close cleanly, and inspect `player-smoke.log`:
   - Verify `Shader warmup` succeeds with `0` shader/material errors.
   - Fix any startup exceptions (e.g. unstripped third-party interop quirks like
     duplicate MoonSharp operator registration) directly in the Unity repo,
     commit, rebuild, and re-verify `0` startup exceptions.
4. Optionally hand off to the operator for interactive visual inspection in the
   rebuilt player or Unity Editor (`./Tools/unity.sh open`).
