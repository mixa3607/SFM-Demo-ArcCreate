#!/usr/bin/env python3
"""Deep automated pre-triage across all matched C# types, shaders,
ProjectSettings, Packages, Scenes, and Assets."""

from __future__ import annotations

import difflib
import json
import re
from collections import defaultdict
from pathlib import Path

UPSTREAM = Path("/mnt/d/SFM/Arcthesia--ArcCreate")
RECOVERED = Path("/mnt/d/SFM/mixa3607--SFM-Demo-ArcCreate/unity-project")
DATA_DIR = Path("/home/mixa3607/REPOS/mixa3607/SFM-Demo-ArcCreate/research/2026-12-12-upstream-diff/data")

STRING_LIT_RE = re.compile(r'"(?:\\.|[^"\\])*"')
NUM_LIT_RE = re.compile(r'(?<![A-Za-z0-9_])-?\d+(?:\.\d+)?(?:[fFdDmMuUlL]+)?(?![A-Za-z0-9_])')
IDENT_RE = re.compile(r'[A-Za-z_][A-Za-z0-9_]*')
ATTR_RE = re.compile(r'\[([A-Za-z_][A-Za-z0-9_\.]*)')
METHOD_SIG_RE = re.compile(
    r'(?m)^\s*(?:(?:public|private|protected|internal|static|virtual|override|abstract|sealed|async|new|extern|unsafe|partial)\s+)+'
    r'(?:[\w<>\[\],\.\?\s]+?)\s+([A-Za-z_][A-Za-z0-9_]*)\s*(?:<[^>]+>)?\s*\('
)
SUSPECT_RE = re.compile(r'\b(?:NotImplementedException|extern\s+|TODO|FIXME|HACK|throw new Exception|0x[0-9a-fA-F]{6,})\b')


def strip_comments_and_ws(text: str) -> str:
    text = re.sub(r'/\*.*?\*/', '', text, flags=re.S)
    text = re.sub(r'//[^\n]*', '', text)
    return re.sub(r'\s+', ' ', text).strip()


def normalize_num(s: str) -> str:
    s = s.rstrip('fFdDmMuUlL')
    try:
        v = float(s)
        if v == int(v):
            return str(int(v))
        return f"{v:.6g}"
    except Exception:
        return s


def read_concat(root: Path, rels: list[str]) -> str:
    parts = []
    for r in rels:
        p = root / "Assets" / r
        if p.exists():
            parts.append(p.read_text(encoding="utf-8", errors="replace"))
    return "\n".join(parts)


def analyze_csharp(type_mapping: dict) -> dict:
    results = {}
    for asm, info in type_mapping.items():
        # Group by recovered file so multi-type files don't double count
        rec_to_up: dict[str, set[str]] = defaultdict(set)
        rec_types: dict[str, list[str]] = defaultdict(list)
        for pair in info["common"]:
            for rf in pair["recovered"]:
                rec_types[rf].append(pair["type"])
                for uf in pair["upstream"]:
                    rec_to_up[rf].add(uf)

        file_reports = []
        for rf in sorted(rec_to_up.keys()):
            ufs = sorted(rec_to_up[rf])
            u_text = read_concat(UPSTREAM, ufs)
            r_text = read_concat(RECOVERED, [rf])

            u_clean = strip_comments_and_ws(u_text)
            r_clean = strip_comments_and_ws(r_text)

            u_strings = set(STRING_LIT_RE.findall(u_clean))
            r_strings = set(STRING_LIT_RE.findall(r_clean))
            missing_strings = sorted(u_strings - r_strings)
            extra_strings = sorted(r_strings - u_strings)

            u_nums = set(normalize_num(x) for x in NUM_LIT_RE.findall(u_clean))
            r_nums = set(normalize_num(x) for x in NUM_LIT_RE.findall(r_clean))
            missing_nums = sorted(u_nums - r_nums)
            extra_nums = sorted(r_nums - u_nums)

            u_methods = set(METHOD_SIG_RE.findall(u_text))
            r_methods = set(METHOD_SIG_RE.findall(r_text))
            missing_methods = sorted(u_methods - r_methods)
            extra_methods = sorted(r_methods - u_methods)

            u_attrs = set(ATTR_RE.findall(u_text))
            r_attrs = set(ATTR_RE.findall(r_text))
            missing_attrs = sorted(u_attrs - r_attrs)

            suspects = SUSPECT_RE.findall(r_text)

            u_toks = IDENT_RE.findall(u_clean)
            r_toks = IDENT_RE.findall(r_clean)
            sim = difflib.SequenceMatcher(None, u_toks, r_toks).ratio() if (u_toks or r_toks) else 1.0

            u_len = len(u_clean)
            r_len = len(r_clean)
            len_ratio = (r_len / u_len) if u_len > 0 else 1.0

            # Flag score for prioritization (higher = more divergent / worth close audit)
            flags = []
            if suspects:
                flags.append(f"suspect:{','.join(sorted(set(suspects)))}")
            if missing_methods:
                flags.append(f"miss_meth:{len(missing_methods)}")
            if missing_strings:
                flags.append(f"miss_str:{len(missing_strings)}")
            if extra_strings:
                flags.append(f"extra_str:{len(extra_strings)}")
            if len(missing_nums) >= 3 or len(extra_nums) >= 3:
                flags.append(f"num_diff:-{len(missing_nums)}/+{len(extra_nums)}")
            if sim < 0.55:
                flags.append(f"low_sim:{sim:.2f}")
            if len_ratio < 0.65 or len_ratio > 2.2:
                flags.append(f"len_ratio:{len_ratio:.2f}")
            if missing_attrs:
                flags.append(f"miss_attr:{','.join(missing_attrs[:4])}")

            file_reports.append({
                "recovered": rf,
                "upstream": ufs,
                "types": rec_types[rf],
                "sim": round(sim, 3),
                "u_chars": u_len,
                "r_chars": r_len,
                "len_ratio": round(len_ratio, 2),
                "missing_methods": missing_methods,
                "extra_methods": extra_methods,
                "missing_strings": missing_strings[:10],
                "extra_strings": extra_strings[:10],
                "missing_nums": missing_nums[:10],
                "extra_nums": extra_nums[:10],
                "missing_attrs": missing_attrs,
                "suspects": suspects,
                "flags": flags,
            })

        results[asm] = {
            "file_count": len(file_reports),
            "avg_sim": round(sum(x["sim"] for x in file_reports) / max(len(file_reports), 1), 3),
            "flagged_count": sum(1 for x in file_reports if x["flags"]),
            "upstream_only_types": info["upstream_only"],
            "recovered_only_types": info["recovered_only"],
            "files": sorted(file_reports, key=lambda x: (len(x["flags"]) == 0, x["sim"])),
        }
    return results


def compare_packages() -> dict:
    u_pkg = json.loads((UPSTREAM / "Packages/manifest.json").read_text(encoding="utf-8"))["dependencies"]
    r_pkg = json.loads((RECOVERED / "Packages/manifest.json").read_text(encoding="utf-8"))["dependencies"]
    common = {}
    for k in sorted(set(u_pkg) & set(r_pkg)):
        if u_pkg[k] != r_pkg[k]:
            common[k] = {"upstream": u_pkg[k], "recovered": r_pkg[k]}
    return {
        "upstream_only": {k: u_pkg[k] for k in sorted(set(u_pkg) - set(r_pkg))},
        "recovered_only": {k: r_pkg[k] for k in sorted(set(r_pkg) - set(u_pkg))},
        "version_diffs": common,
        "exact_match_count": sum(1 for k in set(u_pkg) & set(r_pkg) if u_pkg[k] == r_pkg[k]),
    }


def compare_project_settings() -> dict:
    u_dir = UPSTREAM / "ProjectSettings"
    r_dir = RECOVERED / "ProjectSettings"
    u_files = {p.name: p for p in u_dir.iterdir() if p.is_file()}
    r_files = {p.name: p for p in r_dir.iterdir() if p.is_file()}
    return {
        "upstream_only": sorted(set(u_files) - set(r_files)),
        "recovered_only": sorted(set(r_files) - set(u_files)),
        "common": sorted(set(u_files) & set(r_files)),
    }


def compare_shaders(inv: dict) -> dict:
    u_sh = inv["shaders"]["upstream_Assets_Shaders"] + inv["shaders"]["upstream_Assets_Plugins_shaders"]
    r_sh = inv["shaders"]["recovered_Assets_Shader"] + inv["shaders"]["recovered_Assets_Plugins_shaders"]
    u_by_name = {s["shader_name"]: s for s in u_sh if s["shader_name"]}
    r_by_name = {s["shader_name"]: s for s in r_sh if s["shader_name"]}
    matched = []
    for name in sorted(set(u_by_name) & set(r_by_name)):
        matched.append({
            "shader_name": name,
            "upstream": u_by_name[name]["rel"],
            "upstream_lines": u_by_name[name]["code_lines"],
            "recovered": r_by_name[name]["rel"],
            "recovered_lines": r_by_name[name]["code_lines"],
        })
    return {
        "matched": matched,
        "upstream_named_only": [u_by_name[n] for n in sorted(set(u_by_name) - set(r_by_name))],
        "recovered_named_only": [r_by_name[n] for n in sorted(set(r_by_name) - set(u_by_name))],
        "upstream_unnamed_includes_or_graphs": [s for s in u_sh if not s["shader_name"]],
        "recovered_unnamed": [s for s in r_sh if not s["shader_name"]],
    }


def main() -> None:
    inv = json.loads((DATA_DIR / "inventory.json").read_text(encoding="utf-8"))
    type_mapping = json.loads((DATA_DIR / "type_mapping.json").read_text(encoding="utf-8"))

    cs = analyze_csharp(type_mapping)
    pkgs = compare_packages()
    ps = compare_project_settings()
    sh = compare_shaders(inv)

    (DATA_DIR / "csharp_triage.json").write_text(json.dumps(cs, indent=2), encoding="utf-8")
    (DATA_DIR / "packages_diff.json").write_text(json.dumps(pkgs, indent=2), encoding="utf-8")
    (DATA_DIR / "project_settings_diff.json").write_text(json.dumps(ps, indent=2), encoding="utf-8")
    (DATA_DIR / "shaders_diff.json").write_text(json.dumps(sh, indent=2), encoding="utf-8")

    print("=== C# SIMILARITY & TRIAGE SUMMARY ===")
    for asm, info in cs.items():
        print(f"  {asm:<26} files={info['file_count']:>3} avg_sim={info['avg_sim']:.3f} flagged={info['flagged_count']:>3} up_only={list(info['upstream_only_types'].keys())} rec_only={list(info['recovered_only_types'].keys())}")

    print("\n=== PACKAGES DIFF ===")
    print(f"  exact={pkgs['exact_match_count']}, version_diffs={len(pkgs['version_diffs'])}, up_only={len(pkgs['upstream_only'])}, rec_only={len(pkgs['recovered_only'])}")
    for k, v in pkgs["version_diffs"].items():
        print(f"    diff {k}: up={v['upstream']} vs rec={v['recovered']}")
    print("  up_only:", list(pkgs["upstream_only"].keys()))
    print("  rec_only:", list(pkgs["recovered_only"].keys()))

    print("\n=== SHADERS DIFF ===")
    print(f"  matched_by_name={len(sh['matched'])}, up_named_only={len(sh['upstream_named_only'])}, rec_named_only={len(sh['recovered_named_only'])}, up_unnamed={len(sh['upstream_unnamed_includes_or_graphs'])}")
    for s in sh["upstream_named_only"]:
        print(f"    up_only: {s['shader_name']} ({s['rel']})")
    for s in sh["recovered_named_only"]:
        print(f"    rec_only: {s['shader_name']} ({s['rel']})")
    for s in sh["upstream_unnamed_includes_or_graphs"]:
        print(f"    up_unnamed: {s['rel']} ({s['ext']})")


if __name__ == "__main__":
    main()
