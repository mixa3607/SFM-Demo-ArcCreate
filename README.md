# SFM (Source-First Modding)

Source-First Modding (`SFM`) is a Windows + WSL2 workshop for recovering compiling, IL-verified C# sources from compiled Unity IL2CPP games, then building standalone Unity Editor projects and runtime mods from real sources instead of blind `DummyDll` stubs.

This repository is currently configured for the target declared in [`game.yaml`](game.yaml); live pipeline progress is tracked in [`STATUS.md`](STATUS.md).

> [!IMPORTANT]
> **Agent-operated workshop:** SFM is designed to be driven end-to-end by an AI coding agent (e.g. OpenCode, Antigravity, Claude Code) rather than executed manually step-by-step by a human. The repository provides structured contracts (`AGENTS.md`, `STATUS.md`, deterministic CLI gates, and MCP servers) so an orchestrator agent can run the heavy multi-stage recovery loop while the human stays in the loop for environment setup, stage locks, visual verification, and modding decisions.

Start by checking host prerequisites with `./tools/doctor.sh`, then hand [`docs/setup.md`](docs/setup.md) and [`docs/workflow.md`](docs/workflow.md) to your coding agent.

## Clean-room demo & audit results

![Original vs Rebuilt — 1:1](./demo-comparison.jpg)

*Side-by-side comparison of the compiled Windows x64 IL2CPP build of **ArcCreate 1.2.68** (`Original`) against the SFM-recovered Unity `2022.3.62f3` rebuild (`Rebuilt`). Standalone Unity project branch: [`unity-project`](https://github.com/mixa3607/SFM-Demo-ArcCreate/tree/unity-project).*

- **Full clean-room pipeline (`Unity 2022.3.62f3`, IL2CPP `v31.1`, pure `.asmdef`):** `540/540` classes reconstructed across all `9` first-party assemblies (no `Assembly-CSharp`), `654/654` files polished (`0` IL diffs) and lowered to C# `9.0` (`0` errors, `77.3k` LOC), `43/43` custom shaders recovered from DXBC (`0` errors), `10/10` dynamic TMP fonts restored, `StandaloneWindows64` rebuild running with `0` runtime/shutdown errors and `0.0000%` `>15px` diff (`MAE 0.0945/255`) on the Compose UI, plus live BepInEx IL2CPP modding (`Sfm.Mods.ComposeTweaks` + `ConfigReloader` + `UnityExplorer`).
- **Post-cutoff upstream audit ([upstream diff report](research/2026-12-12-upstream-diff/README.md)):** **`0` `D4` / `0` `P4` blockers** across the entire project; **`93.3%`** (`610/654`) of C# files are semantically 1:1 (`D0`/`D1`), **`88.7%`** (`580/654`) have zero practical pain (`P0`), **`43/43`** custom shaders have `0` rendering regressions (`D3=0`, `P2+=0`), and all `8` `P3` defects sit in interactive Stage 2 C# paths (`51%` of C# regressions come from Cpp2IL exception-handler loss; blind Stage 3a bug-hunting also fixed `5` genuine latent upstream bugs).
- **Cost, speed & autonomy ([pipeline evaluation](research/2026-12-11-pipeline-evaluation/README.md) · [3-game benchmark](research/2026-12-12-toolkit-benchmark/README.md)):** completed end-to-end in **~6h 35m** wall-clock with **~14 operator decisions (~10–15 min active human time)** using **12.5% of a \$10/month OpenCode Go plan** (~\$1.25 effective, `381.9M` tokens on `deepseek-v4.1-flash`) plus **Google AI Pro (\$20/month)** for the orchestrator and subagents (`$0` pay-per-token API).

## High-level flow

```mermaid
flowchart LR
    original["original/files"] --> extract["1. Extract & Decompile"]
    extract --> source["2. Reconstruct & Polish (LLM + IL verify)"]
    source --> lower["3. Lower to Unity C#"]
    lower --> unity["4a. Standalone Unity Project"]
    lower --> mods["4b. Mods & Profiles"]
    original --> mods
```

Runtime mods (BepInEx) can be built before every class is reconstructed, but the workshop is structured around recovering clean sources first and treating them as the foundation for both Unity project work and mods.

## Documentation

- [Setup & onboarding](docs/setup.md) — hard host requirements (Windows + WSL2, IDA Pro 9.5), game onboarding, `game.yaml` / `game.local.yaml`, and vendor tool setup.
- [Pipeline workflow & stage locks](docs/workflow.md) — stage boundaries, change propagation rules, and exit criteria.
- [Tested stack & field notes](docs/tested-stack.md) — verified Unity line, RE tools, workhorse LLM models, and known boundaries.
- [Repository status](STATUS.md) — current stage checklist for the active game baseline.
- [All docs & dev conventions](docs/README.md) — `.NET` and `Deno` conventions, plus component links.

## Component entry points

- [`extracted/`](extracted/README.md) — extraction and source-materialization recipes.
- [`tools/doctor.sh`](tools/doctor.sh) — preflight check for WSL2/Windows prerequisites, IDA MCP, Unity Editor, and pinned vendor tools.
- [`tools/Sfm.Tools/`](tools/Sfm.Tools/README.md) — `.NET` CLI (`config`, `profile`, `reconstruct`, `polish`, `lower`, `unity`, `lfs`).
- [`tools/deno/`](tools/deno/README.md) — `Deno` tools (`mcp-bridge`, `mcp-reconstruct`, `class-reconstruct`, `class-polish`, `unity-project-bootstrap`).
- [`unity-project/`](unity-project/README.md) — standalone Unity project submodule pointer (`sources/`).
- [`mods/`](mods/README.md) & [`profiles/`](profiles/README.md) — mod recipes and layered Windows game profiles.
- [`AGENTS.md`](AGENTS.md) — repository structure, write boundaries, and contributor rules.

## License

This repository's own code, scripts, and documentation are licensed under the [Mozilla Public License 2.0](LICENSE) (`MPL-2.0`).

Third-party tools and mods referenced as submodules under `vendor/` and `mods/` retain their own upstream licenses. This repository does not include game files or proprietary third-party software (such as IDA Pro or Unity Editor).
