---
name: sfm-stage2-source-loop
description: >-
  Execute Stage 2 (Source Loop: class-reconstruct, class-polish, and lowered-cs)
  of the SFM pipeline. Covers assembly selection (open-source exclusion vs full
  run), token/cost budgeting (~300k tokens/class), Cpp2IL measure.py + dotnet
  build errors-first triage, persisted batch configs under config/runs/, and
  verification gates.
---

# SFM Stage 2 — Source Loop (`reconstruct` → `polish` → `lower`)

Recover compiling, IL2CPP-verified, clean C# sources targeting `game.langVersion`
from Stage 1 decompiled outputs before **Hard-Lock #2 (Unity Handoff)**.

## 1. Choose assembly scope with the operator

Inspect all non-Unity/non-BCL assemblies in `extracted/il2cpp-metadata/output/il2cpp.sqlite`
and their `Properties/AssemblyInfo.cs` versions, then agree on one of two modes:

- **Mode 1 (Recommended — Exclude open-source / UPM / NuGet packages)**:
  Identify third-party libraries (UPM packages, NuGet DLLs, known MIT Unity
  plugins, Asset Store binaries) and record them for Stage 3
  (`config/unity-project-bootstrap.yaml`). Reconstruct only first-party game
  assemblies and proprietary/unidentified plugins.
- **Mode 2 (Full run)**: Reconstruct all non-engine assemblies without hunting
  down upstream packages.

Write the final target list into `config/reconstruct.yaml` under
`reconstruct.userAssemblies` so cross-assembly IL2CPP mangled types resolve.

## 2. Quality triage & operator budget approval (mandatory)

1. Run Cpp2IL's quality analyzer (`vendor/cpp2il/sources/utils/measure.py --report-only`)
   per target assembly to obtain a macro scorecard (`NoteDecompilerIssue`,
   `goto_IL`, silent semantic corruption like `null_init_deref` / `discarded_out` /
   `ptr_deref_cast`, and Roslyn clean count).
2. Scan each target assembly per file for Cpp2IL/ILSpy artifacts:
   - Exclude pure `enum`, `interface`, and zero-method POD/const-only structs &
     classes (types with zero non-empty `rva` rows in `il2cpp.sqlite`
     `dump_methods`, which `class-reconstruct` rejects with `No native method
     addresses`).
   - `NoteDecompilerIssue` / `Cpp2ILHelpers`
   - `goto IL_xxxx` / `//IL_xxxx` / `IL_xxxx:`
   - `_002Ector`
   - `DecompilerException` / `Error decompiling`
   - Silent corruption patterns from `measure.py` (`discarded_out`,
     `empty_if`, `null_init_deref`, `null_receiver_call`, `ptr_deref_cast`,
     `unsafe_as`, `const_cond_branch`, `missing_method_throw`, `dead_nullref`,
     `find_entry`)
3. **Budget disclosure before calling paid APIs**:
   - Warn the operator that `class-reconstruct` consumes on average **~300k
     tokens per class** (combined input + cache read + reasoning + output;
     smaller data classes ~60–230k, larger gameplay/UI classes 300k+).
   - Quote `target_classes × 300k` total tokens for the planned pass and
     **recommend setting a spend limit on the API key** in `game.local.yaml`.
   - Recommend the **errors-first policy**: reconstruct classes with
     errors/artifacts first (plus any compile-broken classes caught by
     `dotnet build`), treating already-clean classes as an optional second pass.
     Apply the same policy to `class-polish` (noting that `class-polish` uses
     ~10x fewer tokens — ~25k tokens/file — so polishing whole assemblies is
     usually cheap).

## 3. Persist batch configs under `config/runs/`

Because `tools/deno/class-*/runs/` is gitignored, **always save every batch
configuration as a committed YAML file** under:
- `config/runs/class-reconstruct/<NN>-<assembly>-<batch>.yaml`
- `config/runs/class-polish/<NN>-<assembly>[-<batch>].yaml`

Launch workers strictly with `--config <path>` instead of ad-hoc `--set` flags
so the exact reconstruction history is preserved in Git.

## 4. Run a single-assembly pilot first

On a new game (especially modular `.asmdef` games), run the **smallest** target
assembly end-to-end before launching large batches:

1. **Reconstruct** (`tools/deno/class-reconstruct`):
   ```bash
   cd tools/deno/class-reconstruct
   deno task run --config ../../../config/runs/class-reconstruct/01-<asm>-errors.yaml
   ```
   - **Between every batch, inspect worker notes** (`notes.json` /
     `reconstruct_report_note` entries in `runs/<batch>/` and
     `extracted/reconstructed-cs/manifests/<asm>.json`) as well as any
     unusually slow or `check-failed` tasks (`stdout.jsonl` / `check.json`).
     Workers report harness issues, missing `/OPT:ICF` aliases, or false
     checker rejections via `reconstruct_report_note` — catch and fix these
     before launching the next batch.
   - Review any `check-failed` classes: check for MSVC `/OPT:ICF` COMDAT
     callee aliases and declare verified aliases in `config/reconstruct.yaml`
     (`reconstruct.icfAliases`), or retry/surgically fix against Hex-Rays.
2. **Export & materialize `reconstructed-cs`**:
   ```bash
   ./tools/sfm-tools.sh reconstruct export --assembly <asm>
   rm -rf extracted/reconstructed-cs/output
   ./extracted/reconstructed-cs/extract.sh
   ```
3. **Iterative assembly compile gate** (catches hidden Cpp2IL breakages):
   Do **not** rely solely on raw `dotnet build` (which triggers false positives
   like `CS0617` on `[CreateAssetMenu]` due to stripped `DummyDll` setters and
   `CS0012` on `System, Version=0.0.0.0` across sibling `DummyDll` references).
   Instead, validate whole-assembly compilation via `Sfm.Tools` `polish apply`
   with an empty plan (`{"renames":[],"comments":[]}`) and no `--output` (which
   applies `RestoreStrippedAttributePropertyGetters` and
   `DesktopAssemblyIdentityComparer.Default` in ~1.5s):
   ```bash
   echo '{"renames":[],"comments":[]}' > /tmp/empty-plan.json
   ./tools/sfm-tools.sh polish apply \
     --project extracted/reconstructed-cs/output/<asm>/<asm>.csproj \
     --target extracted/reconstructed-cs/output/<asm>/<any-file.cs> \
     --plan /tmp/empty-plan.json
   ```
   - Even files with zero static markers can fail compilation due to private
     BCL fields (`CS0122`, e.g. `List<T>.Enumerator._current`,
     `UdpClient.m_ClientSocket`) or cross-class `*__BackingField` references
     (`CS1061`) once a referenced class gets real auto-properties.
   - Add any failing classes to a follow-up `config/runs/class-reconstruct/`
     batch, re-export, re-materialize, and re-check until `compileErrors: []`.
4. **Polish** (`tools/deno/class-polish`):
   ```bash
   cd tools/deno/class-polish
   deno task run --config ../../../config/runs/class-polish/01-<asm>.yaml
   ./tools/sfm-tools.sh polish export --assembly <asm>
   rm -rf extracted/polished-cs/output
   ./extracted/polished-cs/extract.sh
   ```
   Confirm `passed: true`, `compileErrors: []`, and `ilDiffs: []`.
5. **Lower to `game.langVersion`**:
   ```bash
   rm -rf extracted/lowered-cs/output
   ./extracted/lowered-cs/extract.sh
   ```
   Confirm `passed: true`, `syntaxErrors: 0`, and `semanticErrors: 0`.

## 5. Scale across remaining assemblies (dependency order)

Process assemblies **bottom-up** in dependency order (leaf data/format/utility
assemblies first, top-level gameplay/UI assemblies last) so cross-assembly
references compile cleanly at every step:
- **Size-tiered step caps (prevent quadratic token blowups)**: Do **not** leave
  `classReconstruct.steps: 120` uncapped on bulk Pass 1. Because prompt context
  grows every step, cumulative tokens scale quadratically (`p50=13` steps /
  `~250k` tok, `p75=17` steps / `~520k` tok, while a worker fighting an
  unconfigured ICF alias at `50–73` steps burns `7M–15M` tok).
  - Split large assemblies by decompiled `.cs` size into separate `config/runs/`
    batches: **`steps: 30`** for standard classes (`<15 KB`) and **`steps: 50`**
    for large classes (`>=15 KB`).
  - Let stuck tasks fail fast, inspect `notes.jsonl` and `check.json`, add any
    verified `/OPT:ICF` aliases to `config/reconstruct.yaml`, then retry only
    the failed tasks with a higher step cap (`steps: 60`).
- **Concurrency & RAM sizing for `class-reconstruct`**: empirical footprint is
  **`~1.5 GiB` fixed** (`ida-nexus` `~1.23 GiB` + `deno` + `dotnet`) plus
  **`~350–380 MiB` per concurrent worker**:
  - `concurrency: 4` → `~3 GiB` free RAM
  - `concurrency: 8` → `~4.5–5 GiB` free RAM
  - `concurrency: 16` (recommended default on 16+ GiB hosts) → `~7–8 GiB` free RAM
  For `class-polish`, use `concurrency: 16–24` with `verifyConcurrency: 4`.
- Confirm with the operator before launching any single batch expected to run
  longer than 30 minutes.
- Commit `config/runs/`, `extracted/reconstructed-cs/{overrides,manifests}/`,
  and `extracted/polished-cs/{plans,manifests}/` incrementally per assembly.

## 6. Stage 2 exit check

1. All target assemblies compile cleanly in `extracted/reconstructed-cs/output/`,
   pass IL-equivalent polishing in `extracted/polished-cs/output/`, and lower
   with 0 errors to `game.langVersion` in `extracted/lowered-cs/output/`.
2. Mark `reconstructed-cs`, `polished-cs`, and `lowered-cs` checked in
   `STATUS.md`.
3. Hand off to `sfm-unity-handoff` (**Hard-Lock #2**).
