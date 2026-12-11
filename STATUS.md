# Pipeline Status

Stage tracking for the active game baseline declared in [`game.yaml`](game.yaml).
Stage definitions, propagation rules, and exit criteria live in [`docs/workflow.md`](docs/workflow.md).

## Stage 0 — Baseline (Hard-Lock #1)

- [x] `original/files/` verified with `original/manifest.json` (`./original/check.sh`)
- [x] `game.yaml` configured (`game.name`, `game.version`, `game.exeName`, `game.dataDir`, `game.unityVersion`)
- [x] Local providers and secrets configured in gitignored `game.local.yaml`

## Stage 1 — Static Extraction (Soft-Lock)

### Stage 1a — Binary & code extraction
- [x] `extracted/il2cpp-metadata`
- [x] `extracted/ida-db`
- [x] `extracted/cpp2il`
- [x] `extracted/decompiled-cs`

### Stage 1b — Independent extracts
- [x] `extracted/unity-assets`
- [x] `extracted/bepinex-libs`

## Stage 2 — Source Loop (Replayable until Unity Handoff)

- [x] `extracted/reconstructed-cs`
- [x] `extracted/polished-cs`
- [x] `extracted/lowered-cs`

## Hard-Lock #2 — Unity Handoff

- [x] Static pipeline frozen at baseline Git tag (`unity-baseline-v1.2.68`)
- [x] Standalone Unity Editor repository bootstrapped (`0` compile errors on `2022.3.62f3`, orphan branch `unity-project` at `unityProject.localDir`)

> [!IMPORTANT]
> Once Unity Handoff is completed, Stages 0–2 are hard-locked for the Unity project. Do not regenerate `extracted/` expecting changes to flow into `unity-project/sources`; ongoing Unity fixes belong directly in the standalone Unity repository.

## Stage 3 — Ongoing Work

- [x] **Unity project** (`unityProject.localDir`, orphan branch `unity-project`) — all 42 custom shaders recovered (`0` errors), 10 dynamic TMP fonts fixed, `StandaloneWindows64` built, Phase A static & Phase B live visual parity bug-hunting passed (`0` log errors, `0.0000%` `>15px` diff on main Compose screen)
- [x] **Runtime mods & profiles** (`mods/`, `profiles/`) — `UnityExplorer` + `Sfm.Mods.ConfigReloader` + `Sfm.Mods.ComposeTweaks` verified live on `profiles/compose-tweaks` (NTFS)
