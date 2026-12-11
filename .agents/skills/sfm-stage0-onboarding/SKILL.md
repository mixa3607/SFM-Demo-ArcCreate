---
name: sfm-stage0-onboarding
description: >-
  Execute Stage 0 (Baseline & Vendor Setup) of the SFM pipeline. Use when
  onboarding a new Windows x64 Unity IL2CPP game from a URL, GitHub release,
  or local directory: acquiring original/files/, detecting game.yaml settings,
  generating original/manifest.json, installing vendor/* tools, and preparing
  game.local.yaml.
---

# SFM Stage 0 — Baseline & Vendor Setup

Establish the immutable **Hard-Lock #1** baseline (`original/files/`,
`original/manifest.json`, `game.yaml`) and install pinned vendor tools.

## 1. Host pre-flight

Run `./tools/doctor.sh`. Stop and report any `[FAIL]` items (host installs
require operator approval). `[WARN]` items for `game.local.yaml`, `original/`,
`vendor/*`, and Unity Editor are expected before onboarding completes.

## 2. Acquire the game baseline into `original/files/`

Choose the storage strategy with the operator based on source reproducibility:

### Mode A — Pinned external source (GitHub release / stable URL)
Prefer this when a reliable, version-pinned archive exists (avoids bloating
Git LFS with 100+ MB of binaries):
1. Add `original/.gitignore` ignoring `/files/` and `/.fetch.*/`.
2. Write `original/fetch.sh` pinning the source (tag/URL + asset name) and its
   exact SHA-256 checksum:
   - Use `gh release download` for private GitHub releases; `curl -fsSL` for
     public URLs.
   - Verify checksum via `sha256sum -c -`.
   - Extract `.zip` archives using Python `zipfile` (do not assume `unzip` is
     installed) with path-traversal validation, unwrapping a single top-level
     directory if present.
   - Move atomically into `original/files/` and run `./check.sh` if
     `original/manifest.json` already exists.
3. Update `original/README.md` to mention `fetch.sh`.
4. Commit `original/fetch.sh`, `original/.gitignore`, and `original/manifest.json`
   (not `original/files/`).

### Mode B — Local path / non-reproducible dump
Use when the operator only provides a local directory or archive:
1. Copy the untouched game directory into `original/files/`.
2. Keep `original/files/**` tracked in Git LFS (already configured in
   `.gitattributes`). Get explicit operator approval if the commit exceeds
   50 MB.

Never launch the game inside `original/files/` or edit files inside it.

## 3. Inspect baseline and configure `game.yaml`

Run a read-only inspection of `original/files/`:
1. Confirm `GameAssembly.dll` and `<DataDir>/il2cpp_data/Metadata/global-metadata.dat`
   exist (confirming a Windows x64 IL2CPP build).
2. Identify:
   - `game.exeName`: executable stem (`<Name>.exe` without `.exe`).
   - `game.dataDir`: `<Name>_Data`.
   - `game.unityVersion`: exact Unity version string matching
     `20\d\d\.\d+\.\d+[abfp]\d+` inside `<DataDir>/globalgamemanagers`.
   - `game.langVersion`: `"8.0"` for Unity `2020.3`, `"9.0"` for Unity `2022.3`.
3. Inspect `<DataDir>/ScriptingAssemblies.json` to note user assemblies early
   (some games use modular `.asmdef` assemblies instead of `Assembly-CSharp`).
4. Update `game.yaml` and verify config resolution:
   ```bash
   ./tools/sfm-tools.sh config dump --no-local
   ```

## 4. Freeze and verify the manifest

```bash
./original/init-manifest.sh
./original/check.sh
```

Ensure `original/check.sh` exits `0`. Never use `--force` to repair a failing
check after onboarding.

## 5. Install pinned vendor tools

Install the five core Stage 1–2 tools **sequentially** (four of them run
`git submodule update`, which races on `.git/index.lock` if executed in
parallel):

```bash
for tool in opencode il2cpp-dumper cpp2il ilspy asset-ripper; do
    ./vendor/"$tool"/fetch.sh
done
```

Optional Stage 3 tools (`vendor/3dmigoto`, `vendor/unity-plugins`) can be
installed now or deferred until Stage 3.

## 6. Interactive `game.local.yaml` setup (immediately after game detection)

Do **not** leave `game.local.yaml` as a passive TODO for the operator — run a
short interactive questionnaire right after `game.yaml` is populated so
`profiles.localDir` is ready before Stage 1b (`bepinex-libs`).

1. Inspect available Windows NTFS drives (`df -h /mnt/[a-z]`) and derive a
   clean repo slug (e.g., `<owner>--<repo>` from `git remote get-url origin`)
   to propose concrete defaults such as `/mnt/<drive>/SFM/<slug>/profiles` and
   `/mnt/<drive>/SFM/<slug>/unity-project`.
2. Ask the operator (via `ask_question` or structured prompts) for:
   - **`profiles.localDir`**: Windows NTFS path (`/mnt/<drive>/...`, outside
     the repo). **Mandatory before Stage 1b (`bepinex-libs`)** because
     launching Windows games with BepInEx/Doorstop from WSL ext4
     (`\\wsl.localhost\...`) silently breaks BepInEx initialization.
   - **`unityProject.localDir`**: Windows NTFS path (`/mnt/<drive>/...`,
     required before Stage 3). Keep the main repo itself on WSL Linux `ext4`.
   - **LLM provider(s) for `opencode`** (used at Stage 2): e.g., OpenCode Go
     (`deepseek-v4.1-flash`), Nous Research, custom OpenAI-compatible, or defer.
   - **Secret handling**: default to writing `game.local.yaml` (gitignored)
     with `sk-replace-me` placeholders so the operator inserts API keys
     directly into the file without pasting secrets into chat.
3. Write `game.local.yaml` from the operator's answers (copying provider
   templates from `game.local.example.yaml`).
4. Confirm Unity Editor matching `game.unityVersion` is detected by
   `./tools/doctor.sh` (or note `UNITY_EXE` if installed outside default
   `C:\`/`D:\Program Files\Unity\Hub\Editor`).

## 7. Stage 0 exit check

1. Run `./tools/doctor.sh` and confirm `0 failed`, baseline OK, and all five
   core `vendor/*` tools installed.
2. Update completed Stage 0 checkboxes in `STATUS.md`.
3. Commit `game.yaml`, `original/` changes (`manifest.json`, `fetch.sh`,
   `.gitignore`, `README.md`), and `STATUS.md`.
