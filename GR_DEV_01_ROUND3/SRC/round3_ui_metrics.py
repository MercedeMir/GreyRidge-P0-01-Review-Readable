#!/usr/bin/env python3
"""GR-DEV-01 ROUND 3 — HUD union / core-zone occlusion / multi-resolution / Android transient+steady metrics."""
import json, os

BASE = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out"
OUT = os.path.join(BASE, "round3_metrics")
os.makedirs(OUT, exist_ok=True)


def rects_union_area(rects):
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
    ("pc_queue_feedback", "P3 queue feedback (toast)", "ui_layout_pc_queue_toast.json", 30.0),
    ("pc_placement_mode", "P4 placement mode", "ui_layout_pc_placement.json", 30.0),
    ("pc_placed_blueprint", "P4 placed blueprint", "ui_layout_pc_placed.json", 30.0),
    ("pc_tech_panel", "P5 tech panel", "ui_layout_pc_tech.json", 30.0),
]
PC_RES = [
    ("pc_1920", "round3_ui_pc", "1920x1080"),
    ("pc_1600", "round3_ui_pc_1600", "1600x900"),
    ("pc_2560", "round3_ui_pc_2560", "2560x1440"),
    ("pc_1280", "round3_ui_pc_1280", "1280x720"),
]
ANDROID_STATES = [
    ("a_initial", "A0 idle", "ui_layout_android_initial.json", 12.0),
    ("a_unit_selection", "A1 unit selected", "ui_layout_android_unit.json", 20.0),
    ("a_building_selection", "A2 building selected", "ui_layout_android_building.json", 20.0),
    ("a_production_panel", "A3 production sheet", "ui_layout_android_production.json", 40.0),
    ("a_production_queue_toast", "A3 queue feedback (toast)", "ui_layout_android_queue_toast.json", 40.0),
    ("a_placement_mode", "A2-P placement", "ui_layout_android_placement.json", 20.0),
    ("a_after_cancel_toast", "A3 placement cancelled (toast)", "ui_layout_android_after_cancel_toast.json", 40.0),
]


def is_toast(e):
    n = str(e.get("name", "")).split("/")[-1]
    return n.startswith("a_toast")


def analyze(folder, fname, threshold, platform):
    path = os.path.join(BASE, folder, fname)
    if not os.path.exists(path):
        return {"file": fname, "missing": True, "folder": folder}
    d = json.load(open(path, encoding="utf-8"))
    W = d["viewport"]["w"]; H = d["viewport"]["h"]
    els = d.get("hud_elements", [])
    rects = []; transient_rects = []; steady_rects = []
    for e in els:
        r = e["rect"]
        rr = clip_to_view((r["x"], r["y"], r["w"], r["h"]), W, H)
        rects.append(rr)
        if is_toast(e):
            transient_rects.append(rr)
        else:
            steady_rects.append(rr)
    union = rects_union_area(rects)
    steady_union = rects_union_area(steady_rects)
    screen = W * H
    if platform == "pc":
        # GR-A-01 §5 PC core battle zone: center 60% x 60% (at 1920x1080 = x=384..1536, y=216..864)
        core = (0.2 * W, 0.2 * H, 0.6 * W, 0.6 * H)
    else:
        core = (0.2 * W, 0.2 * H, 0.6 * W, 0.6 * H)
    core_area = core[2] * core[3]
    core_union = rects_union_area([r for r in rects if intersect(r, core) is not None])
    core_steady_union = rects_union_area([r for r in steady_rects if intersect(r, core) is not None])
    ctrl = d.get("controls", [])
    bad_size = []; min_ctrl = None
    for c in ctrl:
        r = c["rect"]; s = min(r["w"], r["h"])
        if min_ctrl is None or s < min_ctrl[0]:
            min_ctrl = (s, c["key"], r["w"], r["h"])
        if platform == "android":
            if s / 2.0 < 47.99:
                bad_size.append({"key": c["key"], "w_dp": r["w"] / 2.0, "h_dp": r["h"] / 2.0})
        else:
            # PC min interactive target: 32 screen px at reference 1920x1080; scale target proportionally to resolution height
            min_need = 32.0 * (H / 1080.0)
            if s < min_need - 0.51:
                bad_size.append({"key": c["key"], "w": r["w"], "h": r["h"], "min_need_px": round(min_need, 1)})
    max_y = max([c["rect"]["y"] + c["rect"]["h"] for c in ctrl], default=0)
    out_of_view = [c["key"] for c in ctrl if c["rect"]["x"] < -0.5 or c["rect"]["y"] < -0.5 or c["rect"]["x"] + c["rect"]["w"] > W + 0.5 or c["rect"]["y"] + c["rect"]["h"] > H + 0.5]
    res = {
        "file": fname, "folder": folder, "platform": platform, "viewport": [W, H], "screen_area_px": screen,
        "canvas": d.get("canvas", {}),
        "hud_elements": len(els), "controls": len(ctrl),
        "hud_union_px": union, "hud_pct": round(union / screen * 100.0, 2),
        "hud_union_steady_px": steady_union, "hud_pct_steady": round(steady_union / screen * 100.0, 2),
        "transient_toast_present": len(transient_rects) > 0,
        "toast_rects_px": [list(map(round, r, [2, 2, 2, 2])) for r in transient_rects],
        "visible_battle_px": screen - union, "visible_battle_pct": round((screen - union) / screen * 100.0, 2),
        "core_rect_px": [round(v, 1) for v in core], "core_area_px": core_area,
        "core_occlusion_px": core_union, "core_occlusion_pct": round(core_union / core_area * 100.0, 3),
        "core_occlusion_steady_pct": round(core_steady_union / core_area * 100.0, 3),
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
        res["bottom_buffer_dp"] = round((H - max_y) / 2.0, 1)
        res["margin_left_px"] = min([c["rect"]["x"] for c in ctrl], default=0)
        res["margin_right_px"] = W - max([c["rect"]["x"] + c["rect"]["w"] for c in ctrl], default=W)
        res["min_control_dp"] = round(min_ctrl[0] / 2.0, 1) if min_ctrl else None
        mm = None
        for c in ctrl:
            if "minimap" in str(c.get("key", "")) or "mm_toggle" in str(c.get("key", "")):
                mm = c
        res["minimap_toggle_control"] = mm
        res["pass_android"] = bool(res["pass_area"] and res["pass_area_steady"] and len(bad_size) == 0 and len(out_of_view) == 0)
        res["pass_android_steady"] = bool(res["pass_area_steady"] and len(bad_size) == 0 and len(out_of_view) == 0)
    else:
        res["pass_pc"] = bool(res["pass_area"] and res["pass_core_zero"] and len(bad_size) == 0 and len(out_of_view) == 0)
    return res


def main():
    out = {"pc_1920": [], "pc_multires": {}, "android": []}
    for sid, label, fname, th in PC_STATES:
        r = analyze("round3_ui_pc", fname, th, "pc"); r["state"] = sid; r["label"] = label
        out["pc_1920"].append(r)
    for res_key, folder, res_label in PC_RES:
        states = []
        for sid, label, fname, th in PC_STATES:
            r = analyze(folder, fname, th, "pc"); r["state"] = sid; r["label"] = label
            states.append(r)
        out["pc_multires"][res_key] = {"resolution": res_label, "states": states}
    for sid, label, fname, th in ANDROID_STATES:
        r = analyze("round3_ui_android", fname, th, "android"); r["state"] = sid; r["label"] = label
        out["android"].append(r)
    json.dump(out, open(os.path.join(OUT, "ui_metrics.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=2)

    L = ["# GR-DEV-01 ROUND 3 — UI 布局实测指标（来自真实 Unity 运行 layout dump）", "",
         "## PC 1920×1080（uGUI 默认启用，不传 -p1ugui；核心战区 x=384..1536, y=216..864, 746,496 px²）", "",
         "| 状态 | HUD 并集 px² | 占全屏 | 核心区遮挡 | 阈值 | 判定 | 最小控件 px | 尺寸不达标 | 越界 |",
         "|---|---|---|---|---|---|---|---|---|"]
    for r in out["pc_1920"]:
        if r.get("missing"):
            L.append(f"| {r['label']} | MISSING {r['file']} |"); continue
        L.append(f"| {r['label']} | {r['hud_union_px']:,} | {r['hud_pct']:.2f}% | {r['core_occlusion_pct']:.2f}% | ≤{r['threshold_pct']:.0f}% | {'PASS' if r['pass_pc'] else 'FAIL'} | {r['min_control_px'][0]:.0f} | {len(r['bad_size_controls'])} | {len(r['out_of_viewport_controls'])} |")
    L += ["", "## PC 多分辨率适配（1600×900 / 1920×1080 / 2560×1440 / 1280×720；CanvasScaler ScaleWithScreenSize match=0.5）", "",
          "| 分辨率 | 状态数 | 核心区遮挡最大 | HUD 占屏范围 | 越界控件 | 尺寸不达标控件 | 全状态通过 |",
          "|---|---|---|---|---|---|---|"]
    for res_key, folder, res_label in PC_RES:
        st = out["pc_multires"][res_key]["states"]
        ok = [r for r in st if not r.get("missing")]
        miss = len(st) - len(ok)
        max_core = max([r["core_occlusion_pct"] for r in ok], default=-1)
        min_hud = min([r["hud_pct"] for r in ok], default=0); max_hud = max([r["hud_pct"] for r in ok], default=0)
        bad = sum(len(r["bad_size_controls"]) for r in ok); oov = sum(len(r["out_of_viewport_controls"]) for r in ok)
        allpass = miss == 0 and all(r["pass_pc"] for r in ok)
        L.append(f"| {res_label} | {len(ok)}/{len(st)} | {max_core:.3f}% | {min_hud:.2f}%–{max_hud:.2f}% | {oov} | {bad} | {'PASS' if allpass else 'FAIL'} |")
        # per-state detail for non-1920
        if res_key != "pc_1920":
            L += ["", f"### {res_label} 逐状态", "", "| 状态 | HUD 并集 px² | 占全屏 | 核心区遮挡 | 阈值 | 判定 | 控件数 |", "|---|---|---|---|---|---|---|"]
            for r in ok:
                L.append(f"| {r['label']} | {r['hud_union_px']:,} | {r['hud_pct']:.2f}% | {r['core_occlusion_pct']:.2f}% | ≤{r['threshold_pct']:.0f}% | {'PASS' if r['pass_pc'] else 'FAIL'} | {r['controls']} |")
    L += ["", "## Android 800×360 dp（1600×720 px，全屏 288,000 dp²；每状态同时校核含 Toast 瞬时状态与稳态，阈值按 GR-A-01 §4.2）", "",
          "| 状态 | 含Toast并集 dp² | 占全屏（含Toast） | 稳态并集 dp² | 占全屏（稳态） | 阈值 | 含Toast判定 | 稳态判定 | Toast | 最小控件 dp | 尺寸不达标 | 越界 |",
          "|---|---|---|---|---|---|---|---|---|---|---|---|"]
    all_android_ok = True
    for r in out["android"]:
        if r.get("missing"):
            L.append(f"| {r['label']} | MISSING {r['file']} |"); all_android_ok = False; continue
        if not r["pass_android"]:
            all_android_ok = False
        toast_txt = "有" if r["transient_toast_present"] else "无"
        L.append(f"| {r['label']} | {r['dp_area_union']:,.0f} | {r['dp_area_pct']:.2f}% | {r['dp_area_union_steady']:,.0f} | {r['dp_area_pct_steady']:.2f}% | ≤{r['threshold_pct']:.0f}% | {'PASS' if r['pass_area'] else 'FAIL'} | {'PASS' if r['pass_area_steady'] else 'FAIL'} | {toast_txt} | {r['min_control_dp']:.0f} | {len(r['bad_size_controls'])} | {len(r['out_of_viewport_controls'])} |")
    L += ["", "**Android 全部状态判定（含 Toast 与稳态）：" + ("PASS" if all_android_ok else "FAIL") + "**", ""]
    mm = next((r.get("minimap_toggle_control") for r in out["android"] if r.get("minimap_toggle_control")), None)
    if mm:
        r = mm["rect"]
        L.append(f"小地图折叠键：key=`{mm.get('key')}` rect=({r['x']:.0f},{r['y']:.0f}) {r['w']:.0f}×{r['h']:.0f}px = {r['w']/2:.0f}×{r['h']/2:.0f}dp；距右边缘 {(1600-r['x']-r['w'])/2:.0f}dp，距上边缘 {r['y']/2:.0f}dp；纳入 HUD 并集统计（未排除）。")
    open(os.path.join(OUT, "ui_metrics.md"), "w", encoding="utf-8").write("\n".join(L) + "\n")
    print("\n".join(L))


main()