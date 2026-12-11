---
name: sfm-stage1-extraction
description: >-
  Execute Stage 1 (Static Extraction) of the SFM pipeline for a Windows x64
  Unity IL2CPP game: il2cpp-metadata, BepInEx payload build, unity-assets,
  ida-db, bepinex-libs, cpp2il, and decompiled-cs, plus dataset triage for
  Stage 2.
---

# SFM Stage 1 — Static Extraction

Run all static extraction recipes in dependency order with safe parallelism,
producing the databases, IDA database, recovered IL, decompiled C#, BepInEx
interop libraries, and AssetRipper export required for Stage 2 and Stage 3.

> **Soft-Lock rule:** Once Stage 2 reconstruction overrides accumulate under
> `extracted/reconstructed-cs/overrides/`, do not regenerate Stage 1a outputs
> without explicit operator agreement.

## 1. Pre-flight check

Run `./tools/doctor.sh` and confirm **`0 failed`**, specifically:
- `original/files/` and `original/manifest.json` present.
- `IDA Pro 9.5 MCP` reachable (`mcp.idaPro.url`).
- `profiles.localDir` configured in `game.local.yaml` on Windows NTFS
  (`/mnt/<drive>/...`) — mandatory before running `extracted/bepinex-libs`.
- Core vendor tools installed (`il2cpp-dumper`, `cpp2il`, `ilspy`,
  `asset-ripper`).

## 2. Run extraction in 4 waves

Respect two concurrency constraints:
1. **Only one IDA MCP job at a time** (`ida-db` must finish before `cpp2il`).
2. **Never run `bepinex-libs` until `mods/BepInEx--BepInEx/build.sh` finishes
   and `profiles.localDir` points to Windows NTFS.**

### Wave 1 (run in parallel)
```bash
./extracted/il2cpp-metadata/extract.sh
./mods/BepInEx--BepInEx/build.sh
./extracted/unity-assets/extract.sh
```
- `il2cpp-metadata` produces `dump.cs`, `script.json`, `il2cpp.h`, `DummyDll/`,
  and `il2cpp.sqlite`.
- `mods/BepInEx--BepInEx/build.sh` builds the Windows x64 IL2CPP BepInEx
  payload (required by `bepinex-libs`).
- `unity-assets` runs headless AssetRipper + `build_index.py`
  (`primary-content/`, `unity-project/`, `unity-assets.sqlite`).

### Wave 2 (run in parallel after `il2cpp-metadata` & `BepInEx` finish)
```bash
./extracted/ida-db/extract.sh
./extracted/bepinex-libs/extract.sh
```
- `ida-db` opens `GameAssembly.dll` in IDA Pro 9.5 via `ida-mcp`, applies
  headers/enums/methods/strings/metadata/`.pdata`, and saves
  `GameAssembly.dll.i64` + `.bak`. Expect ~10–25 min for a ~40 MB binary; check
  `extracted/ida-db/.extract.*/extract.log` for per-phase progress if long.
- `bepinex-libs` syncs a temporary profile on `profiles.localDir` (NTFS),
  launches the game on Windows, waits for `Chainloader startup complete` +
  `interop/assembly-hash.txt`, stops the game, and publishes `output/core/` +
  `output/interop/`. If it hangs without creating `BepInEx/LogOutput.log`,
  verify the run directory is on Windows NTFS (not `\\wsl.localhost\...`).

### Wave 3 (after `ida-db` finishes)
```bash
./extracted/cpp2il/extract.sh
```
Exports IDA hints from a disposable copy of `GameAssembly.dll.i64`, then runs
Cpp2IL (`--output-as dll_il_recovery --ida-hints`).

### Wave 4 (after `cpp2il` and `bepinex-libs` finish)
```bash
./extracted/decompiled-cs/extract.sh
```
Decompiles all `cpp2il/*.dll` and `bepinex-libs/output/interop/*.dll` via
`ilspycmd` into `output/cpp2il/` and `output/bepinex-interop/`.

## 3. Dataset triage (prepares Stage 2 & Stage 3)

After extraction finishes, query both SQLite indexes (read-only):

1. **`extracted/il2cpp-metadata/output/il2cpp.sqlite`**:
   - List non-Unity/non-BCL assemblies from `types` (`GROUP BY image`) with
     total and top-level type counts.
   - Separate first-party game assemblies (either `Assembly-CSharp` or modular
     `.asmdef` assemblies) from third-party libraries / UPM packages to prepare
     `config/reconstruct.yaml` (`reconstruct.userAssemblies`).
2. **`extracted/unity-assets/output/unity-assets.sqlite`**:
   - List custom shaders (`shaders` table) and identify render pipeline
     (Built-in RP, URP, HDRP) plus UPM packages (`TextMeshPro`, `PostProcessing`,
     `Addressables`, etc.).
   - Check `extracted/decompiled-cs/output/extract.log` for major decompilation
     error counts.

## 4. Large-artifact storage choice & exit check

1. Check sizes of heavy Stage 1 outputs (`extracted/ida-db/output/GameAssembly.dll.i64`
   can be 500 MB–1 GB+; `bepinex-libs/output.tar` via `sfm-tools lfs pack` can
   be 50–100 MB). Choose one of two modes with the operator (per `AGENTS.md`,
   always confirm before committing >50 MB):
   - **Mode A (Git LFS)**: commit `.i64` / `output.tar` to Git LFS to save
     ~15–25 min on fresh clones or recovery.
   - **Mode B (Gitignore + local `.bak`)**: add `/output/` to
     `extracted/ida-db/.gitignore` and rely on local `GameAssembly.dll.i64.bak`
     (re-running `./extracted/ida-db/extract.sh` on a fresh clone).
2. Mark all Stage 1a and Stage 1b items done in `STATUS.md`.
3. Report exact per-step durations, assembly/type counts, shader counts, and
   proposed `config/reconstruct.yaml` `userAssemblies` to the operator before
   entering Stage 2.
