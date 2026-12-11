---
name: sfm-pipeline
description: >-
  Entry point and orchestrator for the SFM (Source-First Modding) pipeline.
  Use when the user asks to run, start, resume, or check the reverse-engineering
  and modding pipeline for a Unity IL2CPP game (including requests like "help me
  run the pipeline for <url or path>").
---

# SFM Pipeline Orchestrator

Guide the operator through the SFM workflow from a compiled Windows x64 Unity
IL2CPP build to recovered C# sources, a standalone Unity Editor project, and
runtime BepInEx mods.

## 1. Triage current state

1. Read `STATUS.md` and `game.yaml`.
2. Run `./tools/doctor.sh` to verify host prerequisites, IDA MCP, vendor tools,
   and onboarding state.
3. Review `AGENTS.md` for project-specific boundaries (especially clean-room
   rules if the game has an open-source upstream, >50 MB commit approval, paid
   API approval, and >30 min run approval).

## 2. Route to the active stage skill

Load and follow the skill matching the first incomplete gate in `STATUS.md`:

| Pipeline Zone | Exit Gate in `STATUS.md` | Skill |
| --- | --- | --- |
| **Stage 0 — Baseline** | `original/files/` verified, `game.yaml` & `game.local.yaml` configured, `vendor/*` installed | `sfm-stage0-onboarding` |
| **Stage 1 — Static Extraction** | `il2cpp-metadata`, `ida-db`, `cpp2il`, `decompiled-cs`, `unity-assets`, `bepinex-libs` | `sfm-stage1-extraction` |
| **Stage 2 — Source Loop** | `reconstructed-cs`, `polished-cs`, `lowered-cs` | `sfm-stage2-source-loop` |
| **Hard-Lock #2 — Unity Handoff** | Freeze Git tag + bootstrapped NTFS Unity repo (`0` compile errors) | `sfm-unity-handoff` |
| **Stage 3a — Unity Recovery** | Custom shaders (`3dmigoto`), fonts/assets, `StandaloneWindows64` build, Phase A static + Phase B live parity bug hunting | `sfm-stage3-unity-recovery` |
| **Stage 3b — Runtime Mods** | Working BepInEx IL2CPP mod in `mods/` + layered NTFS profile in `profiles/` | `sfm-stage3-mods` |

> All six stage skills are maintained under `.agents/skills/`. Always check
> `wsl-windows-interop` whenever invoking Windows executables (`Unity.exe`,
> `git.exe`, `cmd_Decompiler.exe`) or touching `/mnt/<drive>/...`.

## 3. Lock boundaries and operator gates

Never cross these boundaries silently:

- **Hard-Lock #1 (Stage 0)**: Once `original/manifest.json` is generated, never
  modify `original/files/` or launch the game from it.
- **Soft-Lock (Stage 1a)**: Do not regenerate `il2cpp-metadata`, `ida-db`,
  `cpp2il`, or `decompiled-cs` after `extracted/reconstructed-cs/overrides/`
  exist without explicit operator agreement.
- **Paid external APIs (Stage 2)**: Before launching batch `class-reconstruct`
  or `class-polish`, confirm `game.local.yaml` providers/models and report the
  approximate target file count and request volume to the operator.
- **Hard-Lock #2 (Unity Handoff)**: Confirm Stage 2 exit criteria before
  tagging the baseline and bootstrapping `unity-project/sources`. After handoff,
  do not regenerate `extracted/` expecting changes to flow into Unity.
- **Long runs & large commits**: Confirm before runs expected to exceed 30 min
  or commits adding/modifying more than 50 MB.

## 4. Stage completion hygiene

After finishing any stage:
1. Check off completed items in `STATUS.md`.
2. Verify `git status` is clean of temporary/untracked junk and commit
   meaningful, self-contained updates per `AGENTS.md`.
3. Report concrete evidence (counts, verification exit codes) and name the next
   stage and any required operator input.
