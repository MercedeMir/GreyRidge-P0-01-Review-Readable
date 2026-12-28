#!/usr/bin/env python3
"""GR-DEV-01 ROUND 2 — HUD union / core-zone occlusion metrics from real uGUI layout dumps."""
import json, os, sys, glob

BASE = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out"
OUT = os.path.join(BASE, "round2_metrics")
os.makedirs(OUT, exist_ok=True)


def rects_union_area(rects):
    """Exact union area of axis-aligned rectangles via coordinate compression."""
    cleaned = []
    for (x, y, w, h) in rects:
        if w <= 0 or h <= 0:
            continue
        cleaned.append((x, y, x + w, y + h))
    if not cleaned:
        return 0
    xs = sorted({r[0] for r in cleaned} | {r[2] for r in cleaned})
    ys = sorted({r[1] for r in cleaned} | {r[3] for r in cleaned})
    area = 0
    for i in range(len(xs) - 1):
        x0, x1 = xs[i], xs[i + 1]
        if x1 <= x0:
            continue
        for j in range(len(ys) - 1):
            y0, y1 = ys[j], ys[j + 1]
            if y1 <= y0:
                continue
            cx, cy = (x0 + x1) / 2.0, (y0 + y1) / 2.0
            for r in cleaned:
                if r[0] <= cx <= r[2] and r[1] <= cy <= r[3]:
                    area += (x1 - x0) * (y1 - y0)
                    break
    return area


def intersect(a, b):
    x0 = max(a[0], b[0]); y0 = max(a[1], b[1])
    x1 = min(a[0] + a[2], b[0] + b[2]); y1 = min(a[1] + a[3], b[1] + b[3])
    if x1 <= x0 or y1 <= y0:
        return None
    return (x0, y0, x1 - x0, y1 - y0)


def clip_to_view(r, W, H):
    x = max(0.0, min(W, r[0])); y = max(0.0, min(H, r[1]))
    x2 = max(0.0, min(W, r[0] + r[2])); y2 = max(0.0, min(H, r[1] + r[3]))
    return (x, y, x2 - x, y2 - y)


PC_STATES = [
    ("pc_initial", "P0 default", "ui_layout_pc_initial.json", 5.0),
    ("pc_unit_selected", "P1 unit selected", "ui_layout_pc_unit.json", 10.0),
    ("pc_building_selected", "P2 building selected", "ui_layout_pc_building.json", 10.0),
    ("pc_production_panel", "P3 production panel", "ui_layout_pc_production.json", 30.0),
    ("pc_placement_mode", "P4 placement mode", "ui_layout_pc_placement.json", 30.0),
    ("pc_placed_blueprint", "P4 placed blueprint", "ui_layout_pc_placed.json", 30.0),
    ("pc_tech_panel", "P5 tech panel", "ui_layout_pc_tech.json", 30.0),
]
ANDROID_STATES = [
    ("a_initial", "A0 idle", "ui_layout_android_initial.json", 12.0),
    ("a_unit_selection", "A1 unit selected", "ui_layout_android_unit.json", 20.0),
    ("a_building_selection", "A2 building selected", "ui_layout_android_building.json", 20.0),
    ("a_production_panel", "A3 production sheet", "ui_layout_android_production.json", 40.0),
    ("a_placement_mode", "A2-P placement", "ui_layout_android_placement.json", 20.0),
]


def analyze(folder, fname, threshold, platform):
    path = os.path.join(BASE, folder, fname)
    if not os.path.exists(path):
        return {"file": fname, "missing": True}
    d = json.load(open(path, encoding="utf-8"))
    W = d["viewport"]["w"]; H = d["viewport"]["h"]
    els = d.get("hud_elements", [])
    rects = []
    transients = []
    for e in els:
        r = e["rect"]
        rr = clip_to_view((r["x"], r["y"], r["w"], r["h"]), W, H)
        rects.append(rr)
        # Android toast is a short-lived feedback strip (A3 queue feedback etc.). Report peak (incl. toast) and
        # steady-state (excl. toast) separately so the A3 threshold compares against the sheet state itself.
        if str(e.get("name", "")).endswith("a_toast"):
            transients.append(rr)
    union = rects_union_area(rects)
    steady_union = rects_union_area([r for r in rects if r not in transients])
    screen = W * H
    if platform == "pc":
        core = (384, 216, 1152, 648)
    else:
        core = (0.2 * W, 0.2 * H, 0.6 * W, 0.6 * H)
    core_area = core[2] * core[3]
    core_hits = []
    core_union = rects_union_area([r for r in rects if intersect(r, core) is not None])
    # interactive controls audit
    ctrl = d.get("controls", [])
    bad_size = []
    min_ctrl = None
    for c in ctrl:
        r = c["rect"]
        s = min(r["w"], r["h"])
        if min_ctrl is None or s < min_ctrl[0]:
            min_ctrl = (s, c["key"], r["w"], r["h"])
        if platform == "android":
            dp = s / 2.0
            if dp < 47.99:
                bad_size.append({"key": c["key"], "w_dp": r["w"] / 2.0, "h_dp": r["h"] / 2.0})
        else:
            if s < 32:
                bad_size.append({"key": c["key"], "w": r["w"], "h": r["h"]})
    max_y = max([c["rect"]["y"] + c["rect"]["h"] for c in ctrl], default=0)
    min_y1 = min([c["rect"]["y"] for c in ctrl], default=0)
    # out-of-viewport / touch-buffer checks
    out_of_view = [c["key"] for c in ctrl if c["rect"]["x"] < 0 or c["rect"]["y"] < 0 or c["rect"]["x"] + c["rect"]["w"] > W + 0.5 or c["rect"]["y"] + c["rect"]["h"] > H + 0.5]
    res = {
        "file": fname,
        "platform": platform,
        "viewport": [W, H],
        "screen_area_px": screen,
        "hud_elements": len(els),
        "controls": len(ctrl),
        "hud_union_px": union,
        "hud_pct": round(union / screen * 100.0, 2),
        "hud_union_steady_px": steady_union,
        "hud_pct_steady": round(steady_union / screen * 100.0, 2),
        "transient_toast_present": len(transients) > 0,
        "visible_battle_px": screen - union,
        "visible_battle_pct": round((screen - union) / screen * 100.0, 2),
        "core_rect_px": [round(v, 1) for v in core],
        "core_area_px": core_area,
        "core_occlusion_px": core_union,
        "core_occlusion_pct": round(core_union / core_area * 100.0, 3),
        "threshold_pct": threshold,
        "pass_area": (union / screen * 100.0) <= threshold + 1e-9,
        "pass_area_steady": (steady_union / screen * 100.0) <= threshold + 1e-9,
        "pass_core_zero": core_union == 0,
        "min_control_px": min_ctrl,
        "bad_size_controls": bad_size,
        "out_of_viewport_controls": out_of_view,
    }
    if platform == "android":
        res["dp_area_union"] = round(union / 4.0, 1)
        res["dp_area_pct"] = round(union / screen * 100.0, 2)
        res["dp_area_union_steady"] = round(steady_union / 4.0, 1)
        res["dp_area_pct_steady"] = round(steady_union / screen * 100.0, 2)
        res["bottom_max_y_px"] = max_y
        res["bottom_buffer_px"] = H - max_y
        res["bottom_buffer_dp"] = round((H - max_y) / 2.0, 1)
        res["margin_left_px"] = min([c["rect"]["x"] for c in ctrl], default=0)
        res["margin_right_px"] = W - max([c["rect"]["x"] + c["rect"]["w"] for c in ctrl], default=W)
        res["min_control_dp"] = round(min_ctrl[0] / 2.0, 1) if min_ctrl else None
        res["left_battlefield_visible_dp"] = 456  # spec reference: sheet starts at x=456dp
        # Android spec table thresholds are area-based (A0 <=12%, A1/A2/A2-P <=20%, A3 <=40%). The PC-only 0%
        # core-zone rule is not applied here; central-60% intersection stays reported as reference only.
        res["pass_android"] = bool(res["pass_area"] and len(bad_size) == 0 and len(out_of_view) == 0)
        res["pass_android_steady"] = bool(res["pass_area_steady"] and len(bad_size) == 0 and len(out_of_view) == 0)
    return res


def main():
    out = {"pc": [], "android": []}
    for sid, label, fname, th in PC_STATES:
        r = analyze("round2_ui_pc", fname, th, "pc"); r["state"] = sid; r["label"] = label
        out["pc"].append(r)
    for sid, label, fname, th in ANDROID_STATES:
        r = analyze("round2_ui_android", fname, th, "android"); r["state"] = sid; r["label"] = label
        out["android"].append(r)
    json.dump(out, open(os.path.join(OUT, "ui_metrics.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=2)

    lines = ["# GR-DEV-01 ROUND 2 — UI 布局实测指标（来自真实运行 layout dump）", "",
             "## PC 1920×1080（核心战区 x=384..1536, y=216..864, 746,496 px²）", "",
             "| 状态 | HUD 并集 px² | 占全屏 | 全屏可见战场 | 核心区遮挡 | 阈值 | 判定 | 最小控件 | 尺寸不达标控件 |",
             "|---|---|---|---|---|---|---|---|---|"]
    for r in out["pc"]:
        if r.get("missing"):
            lines.append(f"| {r['label']} | MISSING {r['file']} |"); continue
        lines.append(f"| {r['label']} | {r['hud_union_px']:,} | {r['hud_pct']:.2f}% | {r['visible_battle_pct']:.2f}% | {r['core_occlusion_pct']:.2f}% | ≤{r['threshold_pct']:.0f}% | {'PASS' if (r['pass_area'] and r['pass_core_zero']) else 'FAIL'} | {r['min_control_px'][0]:.0f}px | {len(r['bad_size_controls'])} |")
    lines += ["", "## Android 800×360 dp（1600×720 px，全屏 288,000 dp²；阈值按 GR-A-01 §4.2 四态汇总表，按面积判定；中央 60%×60% 相交列为参考值，0% 规则仅适用于 PC）", "",
              "> HUD 并集含所有运行态 HUD 元素（含小地图折叠键 56×56 dp 与瞬时 toast）；“稳态并集”不含瞬时 toast 反馈条。",
              "",
              "| 状态 | HUD 并集 dp²（含瞬时 toast） | 占全屏 | 稳态并集 dp² | 占全屏（稳态） | 阈值 | 稳态判定 | 最小控件 dp | 底部缓冲 dp | 中央60%×60%相交(参考) | 尺寸不达标控件 |",
              "|---|---|---|---|---|---|---|---|---|---|---|"]
    for r in out["android"]:
        if r.get("missing"):
            lines.append(f"| {r['label']} | MISSING {r['file']} |"); continue
        pass_txt = "PASS" if r["pass_android_steady"] and r["pass_android"] else ("稳态PASS / 含toast超阈" if r["pass_android_steady"] and not r["pass_android"] else "FAIL")
        lines.append(f"| {r['label']} | {r['dp_area_union']:,.0f} | {r['dp_area_pct']:.2f}% | {r['dp_area_union_steady']:,.0f} | {r['dp_area_pct_steady']:.2f}% | ≤{r['threshold_pct']:.0f}% | {pass_txt} | {r['min_control_dp']:.0f}dp | {r['bottom_buffer_dp']:.1f} | {r['core_occlusion_pct']:.2f}% | {len(r['bad_size_controls'])} |")
    open(os.path.join(OUT, "ui_metrics.md"), "w", encoding="utf-8").write("\n".join(lines) + "\n")
    print("\n".join(lines))

main()