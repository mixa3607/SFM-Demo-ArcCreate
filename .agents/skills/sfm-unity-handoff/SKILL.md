---
name: sfm-unity-handoff
description: >-
  Execute Hard-Lock #2 (Unity Handoff) of the SFM pipeline: freeze the static
  pipeline with an annotated Git tag, initialize the standalone Windows NTFS
  Unity repository (separate submodule repo or orphan branch, with/without Git
  LFS), configure third-party UPM/NuGet/open-source plugins and localAssemblies
  in config/unity-project-bootstrap.yaml, run unity-project-bootstrap, and
  reach 0 C# compile errors + initial audit/shader baseline.
---

# SFM Hard-Lock #2 — Unity Handoff

Transition from the static pipeline (Stages 0–2) into a standalone Unity Editor
repository on Windows NTFS (`unityProject.localDir` in `game.local.yaml`).

> [!IMPORTANT]
> After Unity Handoff, Stages 0–2 are hard-locked for the Unity project. Never
> regenerate `extracted/` expecting changes to flow into the Unity project;
> ongoing fixes live directly in the standalone Unity repository.

## 1. Confirm Handoff Options with the Operator

Before modifying Git or bootstrapping, confirm three decisions with the operator:

1. **Freeze tag**: Confirm Stage 2 outputs (`extracted/lowered-cs`,
   `extracted/reconstructed-cs`, `extracted/polished-cs`) are committed and
   ready to freeze at an annotated tag (e.g., `unity-baseline-v<game.version>`).
2. **Unity repository topology**:
   - **Option A — Separate repository + Git submodule** (`unity-project/sources`,
     `update = none` in `.gitmodules`).
   - **Option B — Orphan branch in the current repository** (e.g. branch
     `unity-project` initialized in `unityProject.localDir` with the same
     `origin`, pushed only on explicit operator request).
3. **Git LFS toggle**: Enable Git LFS (`.gitattributes` from
   `unity-project/template/`) or plain Git (if LFS quota is constrained).

Verify `unityProject.localDir` in `game.local.yaml` points to a Windows NTFS
path (`/mnt/<drive>/...`, never WSL ext4).

## 2. Create the Freeze Tag & Initialize the Unity Repo

1. Tag the clean Stage 2 commit in the main repo:
   ```bash
   git tag -a "unity-baseline-v<version>" -m "Freeze static pipeline for <Game> <version> Unity handoff"
   ```
2. Initialize the standalone Unity repo on NTFS using **Windows `git.exe`**
   (never WSL `git` on `/mnt/<drive>/...`):
   ```bash
   mkdir -p "<unityProject.localDir>"
   ./tools/win-exe.sh git.exe -C "<WIN_UNITY_DIR>" init -b unity-project
   ./tools/win-exe.sh git.exe -C "<WIN_UNITY_DIR>" remote add origin "<remote-url>"
   # If Git LFS enabled:
   ./tools/win-exe.sh git.exe -C "<WIN_UNITY_DIR>" lfs install --local
   ```

## 3. Configure Third-Party Dependencies & `config/unity-project-bootstrap.yaml`

Using the Stage 2 assembly audit (`extracted/il2cpp-metadata/output/il2cpp.sqlite`
and `DummyDll/` versions), classify every non-engine assembly from
`ExportedProject/Assets/Plugins/*.dll`:

- **Unity Registry & Git UPM packages (`packages:`)**: Pin exact versions or
  Git tags/commits (`#vX.Y.Z`) matching the game's compiled API surface. Check
  breaking API changes against `extracted/decompiled-cs/` (e.g., serialization
  format or method signature changes between minor releases). Add matching
  `rebindPlugins:` entries for every UPM assembly so Unity script GUIDs rebind
  from stub DLLs to `Library/PackageCache`.
- **Precompiled binary DLLs (`externalPlugins:`)**: Acquire matching NuGet /
  Asset Store release binaries into `vendor/unity-plugins/install/` and replace
  AssetRipper stub DLLs with `preserveMeta: true` (keeping GUIDs intact).
  **Note**: Do NOT list precompiled `.dll` plugins in `.asmdef` `references:`
  when `overrideReferences: false` — Unity auto-references them and rejects
  `.dll` names in `.asmdef` `references:`.
- **Non-UPM open-source script packages (`localAssemblies:` with `sourceDir:`)**:
  Stage runtime `.cs` files (and any upstream `.asmdef` that defines
  `versionDefines`!) into `vendor/unity-plugins/install/local-src/<Assembly>/`.
  Exclude `Editor/` folders unless needed, preserve directory structure so
  same-named files in subfolders (e.g. `Enums.cs`) do not collide, and keep
  `stubDll: Assets/Plugins/<Assembly>.dll` so script GUIDs rebind cleanly.
- **First-party game assemblies**:
  - Single-assembly games: set `primaryAssembly: Assembly-CSharp`.
  - Pure-`.asmdef` modular games: set `primaryAssembly: null` and list each
    first-party assembly under `localAssemblies:` (defaults to
    `extracted/lowered-cs/output/<name>`).
- **Zero-ref stub DLLs (`removePlugins:`)**: Remove `__Generated.dll` and any
  system shim stubs (`System.Runtime.CompilerServices.Unsafe.dll`, etc.) that
  conflict with Unity's BCL.
- **Package resources & shaders**: Configure `unpackPackageResources:` (e.g.
  `TMP Essential Resources.unitypackage` for TextMeshPro shaders) and
  `remapShaders: true`.

## 4. Run `unity-project-bootstrap` & Resolve Remaining Compile Errors

Run the 4-phase bootstrap (`prepare` → `resolve-packages` → `rebind` →
`verify-compile`):

```bash
cd tools/deno/unity-project-bootstrap
deno task run
```

Check the JSON summary for:
- `prepare.localRebinds`: `0` unresolved script references across all local
  assemblies.
- `rebind.rebindPlugins`: `0` unresolved script references across UPM packages
  (note `allowUnresolved: true` if unused types were stripped).
- `verifyCompile.errors`: Must reach **`0`**.

Common post-bootstrap fixes before re-running
`deno task run --set unityProjectBootstrap.phase=verify-compile`:
- Missing upstream `.asmdef` `versionDefines` (e.g. TextMeshPro version defines
  in third-party plugins).
- Subtle version drift or game-specific helper methods added to vendored
  open-source plugins (verify exact method signatures against
  `extracted/decompiled-cs/output/cpp2il/<ThirdPartyAsm>/`).
- Cross-assembly namespace collisions (`CS0104`) introduced by unstripped
  third-party DLLs (e.g. `YamlDotNet` vs game `Settings`).
- Empty AssetRipper stubs left in `Assembly-CSharp-firstpass` (check
  `Assets/Plugins/Assembly-CSharp-firstpass/` and restore real logic if needed).

## 5. Run Post-Bootstrap Audit & Shader Check

Inside the NTFS Unity repository:

```bash
cd "<unityProject.localDir>"
./Tools/unity.sh audit
./Tools/unity.sh verify-shaders
```

Triage findings before committing the handoff baseline:
- **Missing scripts**: Verify whether any missing scripts come from active
  scenes or from platform-excluded scenes (e.g. mobile-only assemblies absent
  from `original/files/` and logged as `Assembly '...' hasn't been found` in
  `extracted/unity-assets/output/asset-ripper.log`).
- **Dummy shaders**: Check `grep -l DummyShader Assets/Shader/*.shader` —
  `verify-shaders` passes on AssetRipper dummy stubs because they are empty
  valid shaders; real shader recovery happens in Stage 3a
  (`sfm-stage3-unity-recovery`).
- **Asset warnings**: Record `TMP_FontAsset` / material / prefab warnings from
  `Logs/audit-project.log` for Stage 3a.

## 6. Commit the Handoff Baseline

1. Check the size of tracked Unity files (`Assets/`, `Packages/`,
   `ProjectSettings/`, `Tools/`) — ask the operator before committing if >50 MB
   (`AGENTS.md`).
2. Commit in the standalone NTFS Unity repo using `./tools/win-exe.sh git.exe`.
3. Update `STATUS.md`, commit `config/unity-project-bootstrap.yaml` (and any
   bootstrap fixes) in the main repository, and hand off to
   `sfm-stage3-unity-recovery` (and independently `sfm-stage3-mods`).
