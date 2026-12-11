#!/usr/bin/env python3
"""Aggregate all 6 domain audit JSON reports into unified D x P criticality
matrices and root-cause statistics."""

from __future__ import annotations

import json
from collections import Counter, defaultdict
from pathlib import Path

BASE = Path("/home/mixa3607/REPOS/mixa3607/SFM-Demo-ArcCreate/research/2026-12-12-upstream-diff")
RDIR = BASE / "reports"
OUT = BASE / "data" / "aggregated_matrix.json"


def load(name: str) -> dict:
    return json.loads((RDIR / name).read_text(encoding="utf-8"))


def main() -> None:
    cs_core = load("cs_core_utility.json")
    cs_gp = load("cs_gameplay.json")
    cs_cm = load("cs_compose.json")
    sh = load("shaders.json")
    ast = load("assets_scenes.json")
    cfg = load("plugins_config.json")

    # 1. File-level D and P counts across all 9 Windows C# assemblies (654 files)
    # Note: cs_core audited 190 files (incl. SceneNames.cs); cs_gp audited 234 files;
    # cs_cm audited 230 files -> 190 + 234 + 230 = 654 files (all non-SfmReconstructionAttribute files;
    # let's verify exact count vs 654 total .cs files in lowered-cs).
    # Adjust ScenecontrolTable.cs in cs_compose from D1/P0 -> D2/P1 (verified IL2CPP inlining dup;
    # was D3/P4 pre-Stage-3a F22 guard in LuaArithmetic.cs).
    asm_table = {}
    for asm, stats in cs_core["assembly_stats"].items():
        asm_table[asm] = {
            "files": stats["total_files"],
            "by_D": dict(stats["by_D"]),
            "by_P": dict(stats["by_P"]),
        }
    for asm, stats in cs_gp["assembly_stats"].items():
        if "total_files" not in stats:
            continue
        asm_table[asm] = {
            "files": stats["total_files"],
            "by_D": dict(stats["by_D"]),
            "by_P": dict(stats["by_P"]),
        }
    cm_stats = cs_cm["assembly_stats"]["ArcCreate.Compose"]
    cm_D = dict(cm_stats["by_D"])
    cm_P = dict(cm_stats["by_P"])
    # Apply verified ScenecontrolTable.cs D1/P0 -> D2/P1 adjustment
    cm_D["D1"] -= 1
    cm_D["D2"] += 1
    cm_P["P0"] -= 1
    cm_P["P1"] += 1
    asm_table["ArcCreate.Compose"] = {
        "files": cm_stats["total_files"],
        "by_D": cm_D,
        "by_P": cm_P,
    }

    cs_total_files = sum(v["files"] for v in asm_table.values())
    cs_by_D = Counter()
    cs_by_P = Counter()
    for v in asm_table.values():
        cs_by_D.update(v["by_D"])
        cs_by_P.update(v["by_P"])

    # Shader file-level matrix (43 matched)
    sh_matrix = Counter()
    sh_by_D = Counter()
    sh_by_P = Counter()
    for s in sh["shaders"]:
        sh_matrix[(s["D"], s["P"])] += 1
        sh_by_D[f"D{s['D']}"] += 1
        sh_by_P[f"P{s['P']}"] += 1

    # 2. Itemized findings across all 6 domains
    all_findings = []

    def add_findings(domain: str, items: list[dict]) -> None:
        for f in items:
            entry = dict(f)
            entry["domain"] = domain
            all_findings.append(entry)

    add_findings("cs_core_utility", cs_core["findings"])
    add_findings("cs_gameplay", cs_gp["findings"])
    add_findings("cs_compose", cs_cm["findings"])
    # Add verified ScenecontrolTable.cs finding (caught during CFG-15 forensic check)
    all_findings.append({
        "id": "CCM-14",
        "domain": "cs_compose",
        "assembly": "ArcCreate.Compose",
        "file": "Assets/Scripts/ArcCreate.Compose/EventsEditor/Scenecontrol/ScenecontrolTable.cs",
        "upstream_file": "Assets/Scripts/Compose/EventsEditor/Scenecontrol/ScenecontrolTable.cs",
        "D": 2,
        "P": 1,
        "stage_origin": "stage2_reconstruct",
        "category": "il2cpp_inlining_duplication",
        "is_systemic": False,
        "summary": "Awake() calls new ScenecontrolLuaEnvironment(this) AND repeats its inlined constructor body (UserData.RegisterAssembly + LuaArithmetic.SetupForBaseType<ValueChannel>()). Caused F22 startup crash (D3/P4) before Stage 3a added HasMember guard in LuaArithmetic.cs; mitigated to D2/P1 at cutoff.",
        "evidence": "Recovered ScenecontrolTable.cs:197-200 vs Upstream L169.",
    })
    add_findings("shaders", sh["findings"])
    add_findings("assets_scenes", ast["findings"])
    add_findings("plugins_config", cfg["findings"])

    # Compute overall itemized matrix (all findings vs non-systemic D2+ regressions)
    item_matrix_all = Counter()
    item_matrix_d2plus = Counter()
    item_matrix_d2plus_p1plus = Counter()
    by_domain_d2plus = defaultdict(Counter)
    by_domain_d2plus_p1plus = defaultdict(Counter)

    real_regressions = []
    for f in all_findings:
        d, p = int(f["D"]), int(f["P"])
        item_matrix_all[(d, p)] += 1
        if d >= 2:
            item_matrix_d2plus[(d, p)] += 1
            by_domain_d2plus[f["domain"]][f"D{d}/P{p}"] += 1
            if p >= 1:
                item_matrix_d2plus_p1plus[(d, p)] += 1
                by_domain_d2plus_p1plus[f["domain"]][f"D{d}/P{p}"] += 1
                real_regressions.append(f)

    # Also build exact C# file-level D x P matrix where possible:
    # For cs_gameplay and cs_compose we have per-file D & P; for cs_core we have per-assembly D & P + itemized D2+ findings.
    # Let's verify exact D x P for all 654 C# files by checking cs_core findings!
    core_d2plus_files = {}
    for f in cs_core["findings"]:
        if f.get("is_systemic"):
            continue
        if f["D"] >= 2:
            fn = f["file"]
            prev = core_d2plus_files.get(fn)
            if prev is None or (f["D"], f["P"]) > prev:
                core_d2plus_files[fn] = (f["D"], f["P"])

    print("=== C# 654 FILES SUMMARY BY ASSEMBLY ===")
    print(f"{'Assembly':<26} {'Files':>5} | {'D0':>3} {'D1':>3} {'D2':>3} {'D3':>3} {'D4':>3} | {'P0':>3} {'P1':>3} {'P2':>3} {'P3':>3} {'P4':>3}")
    for asm in sorted(asm_table.keys()):
        v = asm_table[asm]
        d = v["by_D"]
        p = v["by_P"]
        print(f"{asm:<26} {v['files']:>5} | {d.get('D0',0):>3} {d.get('D1',0):>3} {d.get('D2',0):>3} {d.get('D3',0):>3} {d.get('D4',0):>3} | {p.get('P0',0):>3} {p.get('P1',0):>3} {p.get('P2',0):>3} {p.get('P3',0):>3} {p.get('P4',0):>3}")
    print(f"{'TOTAL C#':<26} {cs_total_files:>5} | {cs_by_D['D0']:>3} {cs_by_D['D1']:>3} {cs_by_D['D2']:>3} {cs_by_D['D3']:>3} {cs_by_D['D4']:>3} | {cs_by_P['P0']:>3} {cs_by_P['P1']:>3} {cs_by_P['P2']:>3} {cs_by_P['P3']:>3} {cs_by_P['P4']:>3}")

    print("\n=== SHADERS 43 FILES MATRIX (D x P) ===")
    for k, v in sorted(sh_matrix.items()):
        print(f"  D{k[0]}/P{k[1]}: {v}")

    print(f"\n=== ALL ITEMIZED FINDINGS ({len(all_findings)} total, {sum(item_matrix_d2plus.values())} D2+, {len(real_regressions)} D2+ & P1+) ===")
    print("Grid (D rows x P cols) for ALL itemized findings:")
    print("       P0   P1   P2   P3   P4  | Total")
    for d in range(5):
        row = [item_matrix_all[(d, p)] for p in range(5)]
        print(f"  D{d}: " + " ".join(f"{x:>4}" for x in row) + f"  | {sum(row):>4}")
    print("Tot: " + " ".join(f"{sum(item_matrix_all[(d, p)] for d in range(5)):>4}" for p in range(5)) + f"  | {len(all_findings):>4}")

    print("\nGrid (D rows x P cols) for REAL REGRESSIONS (D>=2, P>=1):")
    print("       P1   P2   P3   P4  | Total")
    for d in range(2, 5):
        row = [item_matrix_d2plus_p1plus[(d, p)] for p in range(1, 5)]
        print(f"  D{d}: " + " ".join(f"{x:>4}" for x in row) + f"  | {sum(row):>4}")
    print("Tot: " + " ".join(f"{sum(item_matrix_d2plus_p1plus[(d, p)] for d in range(2, 5)):>4}" for p in range(1, 5)) + f"  | {len(real_regressions):>4}")

    print("\n=== ALL D3 FINDINGS ACROSS ENTIRE PROJECT ===")
    for f in sorted(all_findings, key=lambda x: (-x["D"], -x["P"], x["domain"], x["id"])):
        if f["D"] >= 3 or f["P"] >= 3:
            print(f"  [{f['id']}] D{f['D']}/P{f['P']} ({f['domain']}) {f.get('file') or f.get('asset') or f.get('component') or f.get('shader_name')}: {f['summary'][:120]}")

    print("\n=== STAGE 3A FIXES EVALUATED (C#) ===")
    for src in (cs_core, cs_gp, cs_cm):
        for fx in src.get("stage3_fixes_evaluated", []):
            print(" ", json.dumps(fx, ensure_ascii=False)[:180])

    result = {
        "csharp_assemblies": asm_table,
        "csharp_totals": {
            "files": cs_total_files,
            "by_D": dict(cs_by_D),
            "by_P": dict(cs_by_P),
        },
        "shaders_totals": {
            "files": len(sh["shaders"]),
            "by_D": dict(sh_by_D),
            "by_P": dict(sh_by_P),
            "matrix": {f"D{k[0]}/P{k[1]}": v for k, v in sorted(sh_matrix.items())},
        },
        "itemized_findings_total": len(all_findings),
        "itemized_matrix_all": {f"D{k[0]}/P{k[1]}": v for k, v in sorted(item_matrix_all.items())},
        "itemized_matrix_real_regressions": {f"D{k[0]}/P{k[1]}": v for k, v in sorted(item_matrix_d2plus_p1plus.items())},
        "by_domain_real_regressions": {k: dict(v) for k, v in by_domain_d2plus_p1plus.items()},
        "high_severity_findings": [f for f in all_findings if f["D"] >= 3 or f["P"] >= 3],
        "all_findings": all_findings,
    }
    OUT.write_text(json.dumps(result, indent=2), encoding="utf-8")
    print(f"\nWrote {OUT}")


if __name__ == "__main__":
    main()
