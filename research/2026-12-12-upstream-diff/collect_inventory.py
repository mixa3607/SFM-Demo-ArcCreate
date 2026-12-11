#!/usr/bin/env python3
"""Collect structural inventory and quantitative metrics comparing upstream
Arcthesia/ArcCreate (tag 1.2.68) against clean-room recovered artifacts
(unity-clean-room-cutoff-v1.2.68 and clean-room-cutoff-v1.2.68)."""

from __future__ import annotations

import json
import os
import re
from collections import defaultdict
from pathlib import Path

UPSTREAM = Path("/mnt/d/SFM/Arcthesia--ArcCreate")
RECOVERED_UNITY = Path("/mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project")
LOWERED_CS = Path("/home/mixa3607/REPOS/mixa3607/SFM-Demo-ArcCreate/extracted/lowered-cs/output")
OUT_DIR = Path("/home/mixa3607/REPOS/mixa3607/SFM-Demo-ArcCreate/research/2026-12-12-upstream-diff/data")
OUT_DIR.mkdir(parents=True, exist_ok=True)

TYPE_DECL_RE = re.compile(
    r"(?m)^\s*(?:(?:public|internal|private|protected|static|sealed|abstract|partial|unsafe|readonly|ref)\s+)*"
    r"(?:class|struct|interface|enum|delegate\s+[\w<>,\.\?\s\[\]]+)\s+([A-Za-z_][A-Za-z0-9_]*)"
)
NAMESPACE_RE = re.compile(r"(?m)^\s*namespace\s+([A-Za-z0-9_\.]+)")
SHADER_NAME_RE = re.compile(r'Shader\s+"([^"]+)"')


def count_loc(path: Path) -> tuple[int, int]:
    """Return (total_lines, non_empty_non_comment_lines)."""
    try:
        text = path.read_text(encoding="utf-8", errors="replace")
    except Exception:
        return (0, 0)
    lines = text.splitlines()
    code = 0
    in_block = False
    for raw in lines:
        s = raw.strip()
        if not s:
            continue
        if in_block:
            if "*/" in s:
                in_block = False
            continue
        if s.startswith("/*"):
            if "*/" not in s:
                in_block = True
            continue
        if s.startswith("//"):
            continue
        code += 1
    return (len(lines), code)


def extract_types(path: Path) -> tuple[str, list[str]]:
    text = path.read_text(encoding="utf-8", errors="replace")
    ns_m = NAMESPACE_RE.search(text)
    ns = ns_m.group(1) if ns_m else ""
    types = TYPE_DECL_RE.findall(text)
    return ns, types


def scan_asmdefs(root: Path) -> dict[str, dict]:
    result = {}
    for p in sorted(root.rglob("*.asmdef")):
        try:
            data = json.loads(p.read_text(encoding="utf-8", errors="replace"))
        except Exception:
            continue
        name = data.get("name", p.stem)
        result[name] = {
            "path": str(p.relative_to(root)),
            "dir": str(p.parent.relative_to(root)),
            "includePlatforms": data.get("includePlatforms", []),
            "excludePlatforms": data.get("excludePlatforms", []),
            "references": data.get("references", []),
        }
    return result


def scan_cs_under(root: Path, base_dir: Path) -> list[dict]:
    items = []
    if not base_dir.exists():
        return items
    for p in sorted(base_dir.rglob("*.cs")):
        total, code = count_loc(p)
        ns, types = extract_types(p)
        items.append({
            "rel": str(p.relative_to(root)),
            "name": p.name,
            "stem": p.stem,
            "total_lines": total,
            "code_lines": code,
            "namespace": ns,
            "types": types,
        })
    return items


def assign_assembly(rel_path: str, asmdefs: dict[str, dict]) -> str:
    best_name = "<Assembly-CSharp>"
    best_len = -1
    for name, info in asmdefs.items():
        d = info["dir"]
        if rel_path.startswith(d + "/") and len(d) > best_len:
            best_name = name
            best_len = len(d)
    return best_name


def scan_shaders(root: Path, subdir: str) -> list[dict]:
    base = root / subdir
    items = []
    if not base.exists():
        return items
    for ext in ("*.shader", "*.shadergraph", "*.shadersubgraph", "*.cginc", "*.hlsl", "*.compute"):
        for p in sorted(base.rglob(ext)):
            text = p.read_text(encoding="utf-8", errors="replace")
            m = SHADER_NAME_RE.search(text)
            total, code = count_loc(p)
            items.append({
                "rel": str(p.relative_to(root)),
                "ext": p.suffix,
                "shader_name": m.group(1) if m else "",
                "total_lines": total,
                "code_lines": code,
                "bytes": p.stat().st_size,
            })
    return items


def scan_tree_counts(root: Path) -> dict[str, dict]:
    counts: dict[str, dict[str, int]] = {}
    assets = root / "Assets"
    if not assets.exists():
        return counts
    for child in sorted(assets.iterdir()):
        if not child.is_dir():
            continue
        by_ext: dict[str, int] = defaultdict(int)
        total = 0
        for p in child.rglob("*"):
            if p.is_file() and p.suffix != ".meta":
                by_ext[p.suffix.lower() or "<noext>"] += 1
                total += 1
        counts[child.name] = {"total": total, "by_ext": dict(sorted(by_ext.items()))}
    return counts


def main() -> None:
    print("Scanning asmdefs...")
    up_asmdefs = scan_asmdefs(UPSTREAM / "Assets")
    rec_asmdefs = scan_asmdefs(RECOVERED_UNITY / "Assets")

    print("Scanning upstream C# scripts...")
    up_scripts = scan_cs_under(UPSTREAM / "Assets", UPSTREAM / "Assets" / "Scripts")
    up_editor = scan_cs_under(UPSTREAM / "Assets", UPSTREAM / "Assets" / "Editor")
    up_tests = scan_cs_under(UPSTREAM / "Assets", UPSTREAM / "Assets" / "Tests")
    up_plugins = scan_cs_under(UPSTREAM / "Assets", UPSTREAM / "Assets" / "Plugins")
    for item in up_scripts:
        item["assembly"] = assign_assembly(item["rel"], up_asmdefs)

    print("Scanning recovered Unity C# scripts...")
    rec_scripts = scan_cs_under(RECOVERED_UNITY / "Assets", RECOVERED_UNITY / "Assets" / "Scripts")
    rec_plugins = scan_cs_under(RECOVERED_UNITY / "Assets", RECOVERED_UNITY / "Assets" / "Plugins")
    rec_editor = scan_cs_under(RECOVERED_UNITY / "Assets", RECOVERED_UNITY / "Assets" / "Editor")
    for item in rec_scripts:
        item["assembly"] = assign_assembly(item["rel"], rec_asmdefs)

    print("Scanning lowered-cs C# scripts...")
    low_scripts = scan_cs_under(LOWERED_CS, LOWERED_CS)
    for item in low_scripts:
        item["assembly"] = Path(item["rel"]).parts[0]

    # Compare lowered-cs vs recovered Unity Assets/Scripts (Phase A/B edits)
    low_by_asm_file = {(x["assembly"], x["name"]): x for x in low_scripts}
    rec_by_asm_file = {(x["assembly"], x["name"]): x for x in rec_scripts}
    unity_script_diffs = []
    for key in sorted(set(low_by_asm_file) | set(rec_by_asm_file)):
        if key not in low_by_asm_file:
            unity_script_diffs.append({"key": key, "status": "only_in_unity"})
        elif key not in rec_by_asm_file:
            unity_script_diffs.append({"key": key, "status": "only_in_lowered"})
        else:
            p1 = LOWERED_CS / low_by_asm_file[key]["rel"]
            p2 = RECOVERED_UNITY / "Assets" / rec_by_asm_file[key]["rel"]
            if p1.read_bytes() != p2.read_bytes():
                unity_script_diffs.append({
                    "key": key,
                    "status": "modified_in_unity",
                    "lowered_loc": low_by_asm_file[key]["code_lines"],
                    "unity_loc": rec_by_asm_file[key]["code_lines"],
                })

    # Per-assembly summary
    up_by_asm: dict[str, list[dict]] = defaultdict(list)
    for item in up_scripts:
        up_by_asm[item["assembly"]].append(item)
    rec_by_asm: dict[str, list[dict]] = defaultdict(list)
    for item in rec_scripts:
        rec_by_asm[item["assembly"]].append(item)

    # Map upstream types -> files and recovered types -> files for the 9 common assemblies
    common_asms = sorted(set(rec_by_asm.keys()))
    asm_comparison = {}
    type_mapping = {}

    for asm in sorted(set(up_by_asm.keys()) | set(rec_by_asm.keys())):
        u_files = up_by_asm.get(asm, [])
        r_files = rec_by_asm.get(asm, [])
        u_type_map: dict[str, list[str]] = defaultdict(list)
        for f in u_files:
            for t in f["types"]:
                u_type_map[f"{f['namespace']}.{t}" if f["namespace"] else t].append(f["rel"])
        r_type_map: dict[str, list[str]] = defaultdict(list)
        for f in r_files:
            for t in f["types"]:
                r_type_map[f"{f['namespace']}.{t}" if f["namespace"] else t].append(f["rel"])
        u_types = set(u_type_map.keys())
        r_types = set(r_type_map.keys())
        asm_comparison[asm] = {
            "upstream_files": len(u_files),
            "upstream_total_lines": sum(x["total_lines"] for x in u_files),
            "upstream_code_lines": sum(x["code_lines"] for x in u_files),
            "upstream_types": len(u_types),
            "recovered_files": len(r_files),
            "recovered_total_lines": sum(x["total_lines"] for x in r_files),
            "recovered_code_lines": sum(x["code_lines"] for x in r_files),
            "recovered_types": len(r_types),
            "common_types": len(u_types & r_types),
            "upstream_only_types": sorted(u_types - r_types),
            "recovered_only_types": sorted(r_types - u_types),
        }
        if asm in common_asms:
            pairs = []
            for t in sorted(u_types & r_types):
                pairs.append({
                    "type": t,
                    "upstream": u_type_map[t],
                    "recovered": r_type_map[t],
                })
            type_mapping[asm] = {
                "common": pairs,
                "upstream_only": {t: u_type_map[t] for t in sorted(u_types - r_types)},
                "recovered_only": {t: r_type_map[t] for t in sorted(r_types - u_types)},
            }

    print("Scanning shaders...")
    up_shaders = scan_shaders(UPSTREAM, "Assets/Shaders")
    up_plugin_shaders = scan_shaders(UPSTREAM, "Assets/Plugins")
    rec_shaders = scan_shaders(RECOVERED_UNITY, "Assets/Shader")
    rec_plugin_shaders = scan_shaders(RECOVERED_UNITY, "Assets/Plugins")

    print("Scanning top-level asset folder counts...")
    up_tree = scan_tree_counts(UPSTREAM)
    rec_tree = scan_tree_counts(RECOVERED_UNITY)

    summary = {
        "upstream_commit": "2843612f (tag: 1.2.68)",
        "recovered_unity_commit": "40bd16a (tag: unity-clean-room-cutoff-v1.2.68)",
        "recovered_main_commit": "5ef892e (tag: clean-room-cutoff-v1.2.68)",
        "upstream_asmdefs": up_asmdefs,
        "recovered_asmdefs": rec_asmdefs,
        "upstream_extra_cs": {
            "Editor": {"files": len(up_editor), "code_lines": sum(x["code_lines"] for x in up_editor)},
            "Tests": {"files": len(up_tests), "code_lines": sum(x["code_lines"] for x in up_tests)},
            "Plugins": {"files": len(up_plugins), "code_lines": sum(x["code_lines"] for x in up_plugins)},
        },
        "recovered_extra_cs": {
            "Editor": {"files": len(rec_editor), "code_lines": sum(x["code_lines"] for x in rec_editor)},
            "Plugins": {"files": len(rec_plugins), "code_lines": sum(x["code_lines"] for x in rec_plugins)},
        },
        "lowered_vs_unity_scripts_diffs": unity_script_diffs,
        "assembly_comparison": asm_comparison,
        "shaders": {
            "upstream_Assets_Shaders": up_shaders,
            "upstream_Assets_Plugins_shaders": up_plugin_shaders,
            "recovered_Assets_Shader": rec_shaders,
            "recovered_Assets_Plugins_shaders": rec_plugin_shaders,
        },
        "asset_tree_counts": {
            "upstream": up_tree,
            "recovered": rec_tree,
        },
    }

    (OUT_DIR / "inventory.json").write_text(json.dumps(summary, indent=2), encoding="utf-8")
    (OUT_DIR / "type_mapping.json").write_text(json.dumps(type_mapping, indent=2), encoding="utf-8")

    # Print crisp console summary
    print("\n=== ASSEMBLY COMPARISON ===")
    print(f"{'Assembly':<28} {'UpFiles':>7} {'UpLOC':>7} {'UpTyp':>6} | {'RecFile':>7} {'RecLOC':>7} {'RecTyp':>6} | {'Common':>6} {'UpOnly':>6} {'RecOnly':>7}")
    for asm, c in asm_comparison.items():
        print(
            f"{asm:<28} {c['upstream_files']:>7} {c['upstream_code_lines']:>7} {c['upstream_types']:>6} | "
            f"{c['recovered_files']:>7} {c['recovered_code_lines']:>7} {c['recovered_types']:>6} | "
            f"{c['common_types']:>6} {len(c['upstream_only_types']):>6} {len(c['recovered_only_types']):>7}"
        )

    print(f"\nLowered vs Unity Assets/Scripts diffs ({len(unity_script_diffs)}):")
    for d in unity_script_diffs:
        print(" ", d)

    print(f"\nShaders: upstream Assets/Shaders={len(up_shaders)} (plugins={len(up_plugin_shaders)}), recovered Assets/Shader={len(rec_shaders)} (plugins={len(rec_plugin_shaders)})")
    print(f"Extra C#: upstream Editor={len(up_editor)}, Tests={len(up_tests)}, Plugins={len(up_plugins)} | recovered Editor={len(rec_editor)}, Plugins={len(rec_plugins)}")
    print(f"Wrote {OUT_DIR / 'inventory.json'} and {OUT_DIR / 'type_mapping.json'}")


if __name__ == "__main__":
    main()
