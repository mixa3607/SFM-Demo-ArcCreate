#!/usr/bin/env bash
set -euo pipefail
cd -- "$(dirname -- "${BASH_SOURCE[0]}")"

repo="mixa3607/SFM-Demo-ArcCreate"
tag="baseline-1.2.68"
asset="ArcCreate-1.2.68-StandaloneWindows64-IL2CPP.zip"
sha256="e8a8f804f15784f6035843657e726e9099a2e88b4b11f19d3c2881c5978510ae"

if [[ -e files ]]; then
    echo "original/files/ already exists; skipping download."
    if [[ -f manifest.json ]]; then
        ./check.sh
    fi
    exit 0
fi

if ! command -v gh >/dev/null 2>&1; then
    echo "FAIL: GitHub CLI (gh) is required to download private release $repo@$tag" >&2
    exit 1
fi

work="$(mktemp -d .fetch.XXXXXX)"
trap 'rm -rf -- "$work"' EXIT

gh release download "$tag" \
    --repo "$repo" \
    --pattern "$asset" \
    --dir "$work"

echo "$sha256  $work/$asset" | sha256sum -c -

python3 - "$work/$asset" "$work/files" <<'PY'
from pathlib import Path
import shutil
import sys
import zipfile

archive = Path(sys.argv[1])
dest = Path(sys.argv[2])
dest.mkdir(parents=True, exist_ok=True)

with zipfile.ZipFile(archive) as zf:
    for info in zf.infolist():
        target = (dest / info.filename).resolve()
        if dest.resolve() not in target.parents and target != dest.resolve():
            sys.exit(f"FAIL: archive entry escapes destination: {info.filename}")
    zf.extractall(dest)

top = list(dest.iterdir())
if len(top) == 1 and top[0].is_dir():
    inner = top[0]
    tmp_parent = dest.parent / "files_unwrapped"
    inner.rename(tmp_parent)
    shutil.rmtree(dest)
    tmp_parent.rename(dest)
PY

mv -- "$work/files" files

if [[ -f manifest.json ]]; then
    ./check.sh
else
    echo "Fetched baseline into $(pwd)/files (run ./original/init-manifest.sh after configuring game.yaml)."
fi
