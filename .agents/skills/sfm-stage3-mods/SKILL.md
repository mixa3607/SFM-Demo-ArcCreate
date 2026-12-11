---
name: sfm-stage3-mods
description: >-
  Execute Stage 3b (Runtime Mods & Profiles) of the SFM pipeline: build
  UnityExplorer (optional), author and publish a BepInEx Unity IL2CPP mod under
  mods/mixa3607--SfmMods/ referencing Stage 1 bepinex-libs interop DLLs, wire a
  layered profile under profiles/, and verify live runtime execution on Windows
  NTFS via sfm-tools profile run/status/stop and BepInEx/LogOutput.log.
---

# SFM Stage 3b — Runtime Mods & Profiles

Build and verify live BepInEx Unity IL2CPP mods against the immutable baseline
in `original/files/` using layered profiles running on Windows NTFS.

Stage 3b is independent of Hard-Lock #2 / Stage 3a and requires only Stage 1
outputs (`mods/BepInEx--BepInEx/output/payload`, `extracted/bepinex-libs/output`)
and `profiles.localDir` configured on Windows NTFS in `game.local.yaml`.

## 1. Verify Prerequisites

- `./tools/doctor.sh` reports `[OK]` for WSL repo locality and Windows NTFS
  `profiles.localDir`.
- `mods/BepInEx--BepInEx/output/payload/` exists.
- `extracted/bepinex-libs/output/{core,interop}/` exists.
- If the profile includes UnityExplorer (e.g. `profiles/baseline/profile.yaml`),
  build it once via Docker Buildx:
  ```bash
  ./mods/mixa3607--UnityExplorer/build.sh
  ```

## 2. Create a BepInEx IL2CPP Mod

Under `mods/mixa3607--SfmMods/src/`, copy the structure of `_Template/Sfm.Mods.TemplateMod`
(e.g. `Mods.<ModName>/Sfm.Mods.<ModName>/`):

1. **`.csproj`**:
   - `<TargetFramework>net6.0</TargetFramework>`, `<IsBepinExTarget>true</IsBepinExTarget>`.
   - List needed core DLLs in `<BepinExCoreReference Include="..." />`
     (`BepInEx.Core;BepInEx.Unity.Common;BepInEx.Unity.IL2CPP;Il2CppInterop.Runtime;Il2CppInterop.Common;0Harmony`).
   - List game & Unity interop DLLs from `extracted/bepinex-libs/output/interop/`
     in `<BepinExInteropReference Include="..." />` (e.g.
     `Il2Cppmscorlib;UnityEngine;UnityEngine.CoreModule;<GameAsm>`).
   - Reference `../../Shared/Sfm.Mods.Shared/Sfm.Mods.Shared.csproj` with
     `<Private>false</Private>` when sharing helpers.
2. **Code quality gates (`Directory.Build.props`)**:
   - `TreatWarningsAsErrors=true`, `GenerateDocumentationFile=true`,
     `EnforceCodeStyleInBuild=true`, `Nullable=enable`, `LangVersion=14.0`.
   - Add XML doc comments on public types/members (`Plugin`, `Load`).
   - Use `Config.Bind(...)` and hook `SettingChanged` so `Sfm.Mods.ConfigReloader`
     can hot-reload settings live.
   - Use Stage 2 reconstructed C# (`extracted/lowered-cs/`) to choose exact,
     non-inlined IL2CPP Harmony patch targets.
3. **`layer.yaml`** next to the `.csproj`:
   ```yaml
   name: <mod-slug>
   root: /mods/mixa3607--SfmMods/src/Mods.<ModName>/Sfm.Mods.<ModName>/bin/publish
   operations:
     - mode: copy
       path: /
   ```
4. Register the project in `mods/mixa3607--SfmMods/src/Sfm.Mods.slnx`.

## 3. Build, Test, and Publish

From `mods/mixa3607--SfmMods/`:
```bash
dotnet build src/Sfm.Mods.slnx -c Release
dotnet test src/Sfm.Mods.slnx -c Release
dotnet publish src/Sfm.Mods.slnx -c Release
```
Confirm `0 Warning(s), 0 Error(s)` and published files under
`bin/publish/BepInEx/plugins/<AssemblyName>/`.

## 4. Wire a Layered Profile & Verify Live Runtime

1. Create `profiles/<profile-name>/profile.yaml` layering:
   - `/original/layer.yaml`
   - `/mods/BepInEx--BepInEx/layer.yaml` (+ `bepinexConfigSet` for `BepInEx.cfg`)
   - Optional `/mods/mixa3607--UnityExplorer/layer.yaml` (+ config)
   - `/mods/mixa3607--SfmMods/src/Shared/Sfm.Mods.Shared/layer.yaml`
   - `/mods/mixa3607--SfmMods/src/Mods.ConfigReloader/Sfm.Mods.ConfigReloader/layer.yaml`
   - Your mod's `layer.yaml`
2. Sync and launch on NTFS (NEVER launch inside `original/files/`):
   ```bash
   ./tools/sfm-tools.sh profile run profiles/<profile-name>
   ```
3. Wait ~20–25s on first launch (BepInEx downloads Unity base libs and
   generates `interop/` once), then inspect status and `BepInEx/LogOutput.log`:
   ```bash
   ./tools/sfm-tools.sh profile status profiles/<profile-name>
   cat "<runDir>/BepInEx/LogOutput.log"
   ./tools/sfm-tools.sh profile stop profiles/<profile-name>
   ```
4. Verify in `LogOutput.log`:
   - `Chainloader startup complete`
   - Your plugin loaded with `0` exceptions
   - Your Harmony patch or runtime behavior actually fired in-game.

## 5. Commit

Commit mod sources, `layer.yaml`, `Sfm.Mods.slnx`, and `profiles/<name>/profile.yaml`
(do not commit disposable `bin/`/`obj/` or `mods/mixa3607--UnityExplorer/output/`).
