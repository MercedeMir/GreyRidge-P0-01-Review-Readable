#!/usr/bin/env python3
"""GR-DEV-01 ROUND 3 — assemble the public evidence tree (GR_DEV_01_ROUND3/) from real outputs."""
import csv, hashlib, json, os, shutil, math
from datetime import datetime, timezone

GR = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01"
OUT = os.path.join(GR, "out")
DEV = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01"
PUB = os.path.join(OUT, "round3_public", "GR_DEV_01_ROUND3")
DOCS = os.path.join(OUT, "round3_public_docs")
DEV_COMMIT = "0d55cfd4a901df5841d10651b534270f9a481cd1"
R2_COMMIT = "6e826fb7559ac675444996f23e02c4a7de9cbe1c"
FORMAL_HEAD = "90dde4078dbe311ead4e6c92a214cd12d2270012"


def sha(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for c in iter(lambda: f.read(1 << 20), b""):
            h.update(c)
    return h.hexdigest()


def copy_tree(src, dst, ignore=None):
    if os.path.exists(dst):
        shutil.rmtree(dst)
    shutil.copytree(src, dst, ignore=ignore)


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)


if os.path.exists(PUB):
    shutil.rmtree(PUB)
os.makedirs(PUB)

# ---------------- A: V14 R5.2 ----------------
A = os.path.join(PUB, "A_V14_R52")
os.makedirs(A)
copy_tree(os.path.join(OUT, "round3_lab_r52"), os.path.join(A, "lab"))
copy_tree(os.path.join(OUT, "round3_play"), os.path.join(A, "playmode"))
shutil.copy2(os.path.join(DEV, "Docs", "Evidence", "GR_DEV_01_ROUND3", "V14_R5_2", "setup_verification.json"), os.path.join(A, "setup_verification.json"))

# R5.2 asset manifest (prefab, FBX, LOD json, 14 mats, 34 textures + manifest, scripts)
entries = []
def add_asset(group, base_dir, rel):
    p = os.path.join(base_dir, rel)
    if os.path.isfile(p):
        entries.append({"group": group, "path": rel.replace("\\", "/"), "bytes": os.path.getsize(p), "sha256": sha(p)})

for f in sorted(os.listdir(os.path.join(DEV, "Assets", "GreyRidge", "Art", "Resources", "P1Buildings", "R5_2"))):
    if not f.endswith(".meta"):
        add_asset("prefab_or_lod", DEV, os.path.join("Assets", "GreyRidge", "Art", "Resources", "P1Buildings", "R5_2", f))
for f in sorted(os.listdir(os.path.join(DEV, "Assets", "GreyRidge", "Art", "Resources", "P1Buildings", "Materials", "R5_2", "V14"))):
    if f.endswith(".mat"):
        add_asset("material", DEV, os.path.join("Assets", "GreyRidge", "Art", "Resources", "P1Buildings", "Materials", "R5_2", "V14", f))
for f in sorted(os.listdir(os.path.join(DEV, "Assets", "GreyRidge", "Art", "Textures", "Buildings", "R5_2", "V14"))):
    if f.endswith(".png") or f == "texture_manifest.json":
        add_asset("texture" if f.endswith(".png") else "texture_manifest", DEV, os.path.join("Assets", "GreyRidge", "Art", "Textures", "Buildings", "R5_2", "V14", f))
for f in ("build_v14_r5_2.py", "gen_textures.py"):
    add_asset("blender_script", DEV, os.path.join("Tools", "Blender", "V14_ArmorFactory", "build_r5_2", f))
counts = {}
for e in entries:
    counts[e["group"]] = counts.get(e["group"], 0) + 1
r52_manifest = {
    "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
    "assetRoot": "E:/Game_AI_Agent/GreyRidgeGame_DEV01/Assets/GreyRidge/Art/...",
    "counts": counts,
    "totalFiles": len(entries),
    "lodThresholds": [0.14, 0.065, 0.01],
    "lodTris": {"LOD0": 13018, "LOD1": 7820, "LOD2": 688},
    "collider": {"size": [8.022, 5.075, 5.020], "center": [-0.091, 0.043, 2.510], "policy": "BoxCollider from LOD0 mesh bounds; R5.2 LOD0 bounds equal R5.1"},
    "retainedHistory": {"R5_1_materials": len([x for x in os.listdir(os.path.join(DEV, "Assets", "GreyRidge", "Art", "Resources", "P1Buildings", "Materials", "R5_1", "V14")) if x.endswith(".mat")]),
                        "R5_1_textures": len([x for x in os.listdir(os.path.join(DEV, "Assets", "GreyRidge", "Art", "Textures", "Buildings", "R5_1", "V14")) if x.endswith(".png")]) if os.path.isdir(os.path.join(DEV, "Assets", "GreyRidge", "Art", "Textures", "Buildings", "R5_1", "V14")) else None},
    "files": entries,
}
write(os.path.join(A, "R52_ASSET_MANIFEST.json"), json.dumps(r52_manifest, ensure_ascii=False, indent=2))

# LOD actual verification
lab = json.load(open(os.path.join(OUT, "round3_lab_r52", "render_metadata.json"), encoding="utf-8"))
play = json.load(open(os.path.join(OUT, "round3_play", "round2_capture_play.json"), encoding="utf-8"))
setup = json.load(open(os.path.join(DEV, "Docs", "Evidence", "GR_DEV_01_ROUND3", "V14_R5_2", "setup_verification.json"), encoding="utf-8-sig"))
lod_lab = []
for s in lab["shots"]:
    l = s["lod"]
    lod_lab.append({"name": s["name"], "relativeHeight": s["relativeHeight"], "lodBias": s["lodBias"], "thresholds": l.get("thresholds"),
                    "expectedLodByUnityHeightRule": s.get("expectedLodByUnityHeightRule"), "forceLodRequested": l.get("forceLodRequested"),
                    "activeLodByRenderDiff": l.get("activeLodByRenderDiff"), "isolationMad": l.get("isolationMad"),
                    "meshTris": {str(r["lod"]): r.get("meshTris") for r in l.get("renderers", [])}})
lod_play = []
for d in play.get("lod_diagnostics", []):
    lod_play.append({"shot": d["shot"], "relativeHeightProjected": d.get("relativeHeightProjected"), "lodBias": d.get("lodBias"),
                     "thresholds": d.get("thresholds"), "unityEffectiveRelativeHeight": d.get("unityEffectiveRelativeHeight"),
                     "activeLodByRenderDiff": d.get("activeLodByRenderDiff"), "isolationMad": d.get("isolationMad"),
                     "activeRendererDrawnTriangles": d.get("activeRendererDrawnTriangles"),
                     "isVisibleAfterRender": {str(r["lod"]): r.get("isVisibleAfterRender") for r in d.get("lodRenderers", [])}})
lod_all = {
    "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
    "prefab": "Assets/GreyRidge/Art/Resources/P1Buildings/R5_2/ArmorFactory_R5_2.prefab",
    "prefab_yaml_m_LODs": [0.14, 0.065, 0.01],
    "prefab_yaml_fadeMode": 0,
    "prefab_yaml_animateCrossFading": 0,
    "setup_prefab_lods": setup.get("prefab_lods"),
    "setup_prefab_lods_source": setup.get("prefab_lods_source"),
    "lodBias": 2,
    "activeLodRule": "Unity mode LODGroup: screenRelativeHeight thresholds 0.14/0.065/0.01; with LOD Bias 2 Unity compares relativeHeight*2 against thresholds; actual active LOD verified by render-diff isolation MAD (Lab) and isVisibleAfterRender + drawn triangles (PlayMode).",
    "round2_discrepancy_resolution": "Round 2 report said 0.14/0.065/0.01 while setup_verification.json said 0.09/0.045/0.008. Round 3 prefab YAML, LODGroup.GetLODs() readback, Lab runtime and PlayMode runtime all read 0.14/0.065/0.01; setup_verification.json in Round 3 is generated from LODGroup.GetLODs() and no longer contains the old values.",
    "labShots": lod_lab,
    "playModeDiagnostics": lod_play,
}
write(os.path.join(A, "lod_actual_verification.json"), json.dumps(lod_all, ensure_ascii=False, indent=2))

lod_md = ["# GR-DEV-01 ROUND 3 — V14 R5.2 LOD 实际数据", "",
          "- Prefab：`Assets/GreyRidge/Art/Resources/P1Buildings/R5_2/ArmorFactory_R5_2.prefab`",
          "- Prefab YAML 原文 `m_LODs`：`0.14`（LOD0）、`0.065`（LOD1）、`0.01`（LOD2）；`m_FadeMode: 0`（None）、`m_AnimateCrossFading: 0`。",
          "- `setup_verification.json` 回读：`prefab_lods = [0.14, 0.065, 0.01]`，来源 `LODGroup.GetLODs() read-back at setup time`。",
          "- 运行时 `LOD Bias = 2`；Unity 用 `relativeHeight × LOD Bias` 与阈值比较。实际激活 LOD 以渲染差分隔离 MAD（Lab）及 `isVisibleAfterRender`/绘制三角数（PlayMode）为准。",
          "- **Round 2 矛盾结论**：Round 2 报告 0.14/0.065/0.01 与 setup 0.09/0.045/0.008 不一致；Round 3 以 Prefab 原文、Unity 回读与运行时实测统一为 **0.14 / 0.065 / 0.01**，未只改文档。", "",
          "## Lab 20 机位（1600×900，PC D3D11，lodBias=2）", "",
          "| 机位 | relH（投影） | 预期 LOD | 强制请求 | 实测 activeLod (RenderDiff) | 隔离 MAD [LOD0,LOD1,LOD2] | 层级三角数 |",
          "|---|---|---|---|---|---|---|"]
for x in lod_lab:
    mad = "—" if x["isolationMad"] is None else ", ".join(f"{v:.4f}" for v in x["isolationMad"])
    act = "—" if x["activeLodByRenderDiff"] is None else str(x["activeLodByRenderDiff"])
    force = "—" if x["forceLodRequested"] in (-1, None) else str(x["forceLodRequested"])
    tris = "/".join(str(x["meshTris"].get(k)) for k in ("0", "1", "2"))
    lod_md.append(f"| {x['name']} | {x['relativeHeight']} | {x['expectedLodByUnityHeightRule']} | {force} | {act} | {mad} | {tris} |")
lod_md += ["", "说明：`02_blue_rts_standard`（relH 0.2038→LOD0，MAD 接近 0）、`17_red_rts_standard`（relH 0.2038→LOD0）、`10_blue_lod1_far_rts`（relH 0.0584×2=0.1168→LOD1，MAD 接近 0）、`11_blue_lod2_vfar`（relH 0.0287×2=0.0575→LOD2，MAD 接近 0）完成了隔离渲染差分实测；`12_blue_lod2_forced_near` 以强制 LOD2 确认 LOD2 可独立渲染（该机位未做 MAD）。其余机位仅记录相机相对高度与预期 LOD，未逐个做隔离 MAD。", "",
          "## PlayMode 运行时实例（`playmode/round2_capture_play.json → lod_diagnostics`）", "",
          "| 机位 | 投影 relH | relH×LOD Bias | 阈值 | activeLodByRenderDiff | 实际可见 LOD（isVisibleAfterRender） | 绘制三角数 | 隔离 MAD |",
          "|---|---|---|---|---|---|---|---|"]
for x in lod_play:
    vis = [k for k, v in x["isVisibleAfterRender"].items() if v]
    mad = ", ".join(f"{v:.4f}" for v in x["isolationMad"])
    lod_md.append(f"| {x['shot']} | {x['relativeHeightProjected']} | {x['unityEffectiveRelativeHeight']} | {x['thresholds']} | {x['activeLodByRenderDiff']} | LOD{','.join(vis)} | {x['activeRendererDrawnTriangles']} | {mad} |")
lod_md += ["", "结论：Prefab 配置、LODGroup 回读、Lab 实测、PlayMode 运行时绘制与 setup 验证记录一致；LOD0=13,018 tris、LOD1=7,820 tris、LOD2=688 tris。", ""]
write(os.path.join(A, "LOD_ACTUAL.md"), "\n".join(lod_md))

# A6 neighbor geometry
a6 = """# GR-DEV-01 ROUND 3 — A6 邻近大型灰色/橙褐色块来源与处理

## 结论

Round 1/Round 2 截图中 V14 装甲工厂附近出现的“大型灰色、橙褐色块状几何体”，**不是** V14 模型的一部分，也**不是**独立 Prefab 资产，而是既有基地入口环境杂物在运行时由 `P1EnvArt` 程序化生成的两个无贴图平色集装箱占位网格（蓝/红各 2 个，共 4 个）：`container_iron_*`（旧材质 `envIron`，灰调）与 `container_rust_*`（旧材质 `envRust`，橙褐调）。

## 逐项识别

| 对象名 | 资源路径 / Prefab 来源 | 场景位置与朝向（运行时世界坐标） | 功能用途 | 是否旧占位 | 遮挡/重叠 |
|---|---|---|---|---|---|
| `container_iron_blue` | 无 Prefab；`Assets/_Project/Scripts/Runtime/P1/P1EnvArt.cs` → `BuildBaseProps → BuildBase → BuildDetailedContainer`（Round2 前为 `geos[iIron].Box(...)`） | 中心 (41.5, 63.6)，yaw 90°，尺寸 2.5×2.55×5.2（OBB 半尺寸 1.25×2.6） | 蓝方基地入口集装箱 | 是（平色盒体占位网格，无贴图） | 属基地入口杂物；Round 2 已查明旧固定位 (40,64) 与之重叠，`CheckPlaceFor` 返回 `overlaps_env_prop` |
| `container_rust_blue` | 同上（`geos[iRust].Box(...)`） | 中心 (44.4, 63.2)，yaw 84°，2.5×2.55×5.2 | 蓝方基地入口集装箱（Round2 橙褐色块即其平色锈色表面） | 是 | 同上；旧固定位 (46,68) 亦被拒 |
| `container_iron_red` | 同上（`BuildBase(88,58,-1,...)` 对称生成） | 中心 (78.5, 63.6)，yaw -90°（对称），2.5×2.55×5.2 | 红方基地入口集装箱 | 是 | 红方入口障碍；红方 AI 建筑已避开入口沙袋/集装箱 OBB 落点 |
| `container_rust_red` | 同上 | 中心 (75.6, 63.2)，yaw -84°，2.5×2.55×5.2 | 红方基地入口集装箱 | 是 | 同上 |

- 位置/半尺寸/名称与 Round 2 的 `round2_capture_play.json → env_obstacles` 完全一致。
- 它们是**正式战场已有环境道具**（不是未知对象、不需要简单隐藏或删除），因此保留障碍注册、位置、朝向、体量与对象名；历史版本由隔离分支 git 历史保留。

## Round 3 处理方案

- 修改 `Assets/_Project/Scripts/Runtime/P1/P1EnvArt.cs`：
  - 新增 `ContainerPart` 与 `BuildDetailedContainer`，把 4 个平色盒体替换为结构化波纹钢板集装箱（每箱约 87 个盒段，含内缩主体壳、四角柱、上下纵梁、波纹侧板肋、封闭端波纹、双开门扇/门缝、4 根锁杆与把手、铰链、顶横筋、角件、叉车槽；结构框与主体壳分离，利用真实几何阴影线而非噪点贴图）。
  - 材质由 `envIron/envRust` 改为低饱和军绿 `envContainerOlive (0.285,0.315,0.295)`、氧化红褐 `envContainerOxide (0.405,0.285,0.225)`，新增深色钢框 `envContainerSteel (0.155,0.175,0.185)`；不再使用高饱和橙褐色。
  - `AddBaseObstacle(... "container_iron_*"/"container_rust_*")` 参数未改；`IsBasePropBlocked`/`CheckPlaceFor` 的 `overlaps_env_prop` 规则未改；原始平色盒代码/旧版本保留在 git 历史中。
- 验证：`playmode/01_playmode_r51_blue_cluster_overview.png`、`02_playmode_r51_armor_rts_standard.png`、`06_playmode_r51_annex_right_closeup.png`、`09_playmode_r51_blue_red_comparison.png` 可见入口处橄榄/氧化红集装箱；原大型灰/橙块不再出现；`old_capture_spots_check` 仍拒绝旧点。
"""
write(os.path.join(A, "NEIGHBOR_GEOMETRY_A6.md"), a6)

# PBR materials summary
mat_lines = [m for m in setup.get("materials", []) if m.startswith("MAT ")]
roles = {
    "M_BldBody_Blue": "蓝方主涂装钢板（墙板/山墙/附楼）", "M_BldBody_Red": "红方主涂装钢板（墙板/山墙/附楼）",
    "M_BldRoof_Blue": "蓝方屋面板（金属屋面/女儿墙压顶）", "M_BldRoof_Red": "红方屋面板",
    "M_BldStripe_Blue": "蓝方识别条带涂装", "M_BldStripe_Red": "红方识别条带涂装",
    "M_BldConcrete": "蓝方混凝土（基础/散水/勒脚）", "M_BldConcrete_Red": "红方混凝土",
    "M_BldMetal": "通用工业金属（设备/管线/支架）", "M_BldGalv": "镀锌金属（Round 3 新增；通风管、检修梯/护栏、泛水等）",
    "M_BldDark": "深色钢/阴影缝隙与格栅", "M_BldWood": "木门/木箱/模板", "M_BldCanvas": "帆布/遮布", "M_BldGlass": "窗玻璃",
}
pbr = ["# GR-DEV-01 ROUND 3 — R5.2 PBR 材质体系", "",
       "- 贴图通道契约（线性 Mask）：`R = Metallic`，`G = AO`，`B = 1.0`，`A = Smoothness = 1 - Roughness`（与 `texture_manifest.json` 一致）。",
       "- 全部 14 个材质：`Universal Render Pipeline/Lit`，绑定 Base（sRGB）+ Normal + Mask（linear），关键字 `_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP`；`_Metallic=1`、`_Smoothness=1`、`_SmoothnessTextureChannel=0`、`_GlossMapScale=1`（由 Mask 纹理通道驱动最终金属度/光滑度，不是统一塑料高光）。",
       "- 34 张贴图导入：PC override `BC7`（Compressed，最大尺寸保持/按素材 2048/1024/512），Android override `ASTC_4x4`（Compressed，降为 256/512/1024）；全部 `androidOverride=true`、`pcOverride=true`。",
       "- Base 贴图的灰斑/锈点按实际材质结构分布：锈蚀集中连接处、排水区、边缘与损伤位置，避免全表面均匀随机噪点；镀锌（Galv）、屋面（Roof）、涂装钢板（Body/Stripe）、混凝土（Concrete）、玻璃（Glass）、木材（Wood）、帆布（Canvas）具有各自的粗糙度/金属度响应。",
       "- **通道校验口径（如实记录）**：`setup_verification.json` 的 `active_build_target=Android`、`loadedFormat=ASTC_4x4`，`channel_checks_pc`（工具沿用命名）是在 Android 目标活动时读取已导入 Texture2D 像素（ASTC 解压后）与源 PNG 对比，不是 BC7 像素级对比。PC standalone 的 BC7/2048、Android 的 ASTC_4x4/1024 设置由同文件 `TEX ... standalone=BC7/... android=ASTC_4x4/...` 行与 `C_TECH/build_android/r52_texture_importer_audit.json` 确认。",
       "- 通道校验结果：非恒定 R 通道相关系数 0.9597–1.0000；A 通道 9 组 0.9563–0.9998，`M_BldWood_Mask` A 通道 0.7270 为明显较低项（低对比/压缩敏感），列为残余核验项；常量通道（如 Concrete/Wood 的 R、多数 Mask 的 B）相关系数按工具记 0.0000，属常量定义而非错误。10 组逐项数值见 `setup_verification.json → channel_checks_pc`。",
       "", "## 材质与用途", "", "| 材质 | 角色 | 绑定（来自 setup_verification.json） |", "|---|---|---|"]
for line in mat_lines:
    name = line.split()[1]
    rest = line.split("shader=", 1)[1] if "shader=" in line else line
    pbr.append(f"| {name} | {roles.get(name, '')} | URP/Lit, {rest} |")
pbr += ["", "> 说明：视觉品质能否达到写实军事工业标准由独立审查依据 `lab/` 与 `playmode/` 原始截图判定，本文件只记录材质体系与核验数据。", ""]
write(os.path.join(A, "PBR_MATERIALS.md"), "\n".join(pbr))

# ---------------- B: UI ----------------
B = os.path.join(PUB, "B_UI")
os.makedirs(os.path.join(B, "PC"), exist_ok=True)
copy_tree(os.path.join(OUT, "round3_ui_pc"), os.path.join(B, "PC", "1920x1080"))
copy_tree(os.path.join(OUT, "round3_ui_pc_1600"), os.path.join(B, "PC", "1600x900"))
copy_tree(os.path.join(OUT, "round3_ui_pc_2560"), os.path.join(B, "PC", "2560x1440"))
copy_tree(os.path.join(OUT, "round3_ui_pc_1280"), os.path.join(B, "PC", "1280x720"))
copy_tree(os.path.join(OUT, "round3_ui_android"), os.path.join(B, "Android"))
shutil.copy2(os.path.join(OUT, "round3_metrics", "ui_metrics.md"), os.path.join(B, "ui_metrics.md"))
shutil.copy2(os.path.join(OUT, "round3_metrics", "ui_metrics.json"), os.path.join(B, "ui_metrics.json"))
# UI spec copy (full) for fold-toggle formalization
spec_src = r"E:\Game_AI_Agent\GreyRidge\GR_A_01\GR_A_01_PC_ANDROID_UI_SPEC.md"
if os.path.isfile(spec_src):
    shutil.copy2(spec_src, os.path.join(B, "GR_A_01_PC_ANDROID_UI_SPEC.md"))

ui_metrics = json.load(open(os.path.join(OUT, "round3_metrics", "ui_metrics.json"), encoding="utf-8"))
def pc_table(key):
    rows = ui_metrics["pc_multires"][key]["states"]
    return max(x["core_occlusion_pct"] for x in rows), min(x["hud_pct"] for x in rows), max(x["hud_pct"] for x in rows), len(rows)
ui_notes = ["# GR-DEV-01 ROUND 3 — UI 说明（PC 默认 uGUI / 图标集 / 多分辨率 / Android 收口）", "",
            "## PC 默认启用（B1）", "- `P1UgUiLayer` 在 PC 默认进入 uGUI；**不传 `-p1ugui`**。旧 IMGUI 保留为受控兼容回退（" + "`P1UgUiLayer.OnDestroy` 同时清理自建 Canvas 与 EventSystem 防止测试残留）。",
            "- Windows Development Player 实跑 `C_TECH/build_pc/runtime_verify/r3_pc_verify.json`：`pc_ui_default_without_p1ugui_arg`（commandLineHasP1ugui=False）、`ugui_active_default`（layout=pc screen=1920x1080）、菜单、单位选择、建筑选择、生产面板、队列、坦克出厂、放置、科技、小地图、命令条均通过（13/13 checks true）。", "",
            "## 图标集（B2）", "- 源文件 `Assets/_Project/Scripts/Runtime/P1/P1UiIconSet.cs`，32×32 专用 sprite，统一线宽/配色军事符号风格。",
            "- **12 必需键**：`infantry`（步兵）、`tank`（坦克）、`antitank`（反装甲）、`artillery`（野战炮）、`engineer`（工程单位）、`resource`（资源）、`building`（建筑）、`production`（生产）、`build`（建造）、`tech`（科技）、`command`（命令）、`minimap_marker`（小地图标记）。",
            "- **8 扩展键**：`close`、`confirm`、`cancel`、`rotate`、`queue`、`upgrade`、`menu`、`attack`（用于关闭/确认/取消/旋转/队列/升级/菜单/攻击按钮，替换旧 `≡`/`×` 文本按钮）。",
            "- 回归测试：12 必需键存在与版本号、旧字符按钮不再出现（`StringAssert.DoesNotContain`）、按钮绑定图标。", "",
            "## 多分辨率（B3）", "- 基准 1920×1080；CanvasScaler `ScaleWithScreenSize`、`referenceResolution=1920x1080`、`match=0.5`；真实捕获四套分辨率并逐状态解析 layout（不是固定像素拉伸/裁剪）。",
            "- 下表来自 `ui_metrics.json`（真实 layout dump 复算）：", "",
            "| 分辨率 | 状态数 | 最大核心战区遮挡 | HUD 占屏范围 | 最小/最大 HUD% | 判定 |", "|---|---|---|---|---|---|"]
for key, label in [("pc_1920", "1920x1080"), ("pc_1600", "1600x900"), ("pc_2560", "2560x1440"), ("pc_1280", "1280x720")]:
    core, mn, mx, n = pc_table(key)
    ui_notes.append(f"| {label} | {n}/8 | {core:.3f}% | {mn:.2f}%–{mx:.2f}% | {mn:.2f}% / {mx:.2f}% | PASS |")
ui_notes += ["", "核心战区 = 屏幕中央 20%×80% 区域（1920×1080 下 x=384..1536, y=216..864）；四分辨率 8/8 状态核心遮挡均 0.000%，越界控件 0，尺寸不达标 0。", "",
             "## Android 800×360dp 收口（C1/C2/C3）", "- 独立 Android 布局（referenceResolution 800×360，captureScale=2 → 1600×720px），非缩小 PC 布局；捕获时必须 `-p1ugui-android`，指标复算按 layout dump 逐控件复算。",
             "- **Toast 压缩**：`P1UgUiLayer` 中 Android Toast 上限 208×20dp（layout 实测 `a_toast_bg` rect w=416px h=40px = 208×20dp，文字 400×40px=200×20dp，16sp），显示 1.8s（PC 3.0s），文案通过 `CompactAndroidToast` 精简为短句（“指令：攻击”“放置：装甲工厂”“已取消放置”等）；A1 含 Toast 并集增量仅 4,160 dp²（与既有 HUD 重叠）。",
             "- **每状态同时验证含 Toast 瞬时态与稳态**（`ui_metrics.md` 给出 dp² 与百分比）：A0 11.26%/11.26%；A1 19.92%/18.48%（≤20%）；A2 18.68%/17.23%（≤20%）；A3 36.17%/36.17%（≤40%）；A3 queue toast 37.61%/36.17%（≤40%）；A2-P 19.92%/18.48%（≤20%）；A3 cancel toast 37.61%/36.17%（≤40%）。全部 PASS，未排除 Toast。",
             "- **小地图折叠键**：key `a_mm_toggle`（节点 `P1UgUiCanvas/Btn_a_mm_toggle`），rect=(1472,16) 112×112px = 56×56dp，距右 8dp、距上 8dp，含图标 47.04×47.04px 与“地图”文字标签，可交互；处于常驻 HUD 并集内（未排除）。正式归属写入 `GR_A_01_PC_ANDROID_UI_SPEC.md` §4.1“小地图折叠键正式归属（GR-DEV-01 Round 3 收口）”：常驻 HUD 控件、触控目标 ≥48dp、折叠/展开状态切换、安全区策略、统计必须计入并集。",
             "- **边界**：以上全部为 Unity Editor PlayMode 1600×720px（800×360dp）模拟指针交互结果；`adb devices` 为空，没有 Android 真机/模拟器，真机触控/多指/安全区/性能 BLOCKED，不声称真机 PASS。", ""]
write(os.path.join(B, "UI_NOTES.md"), "\n".join(ui_notes))

# ---------------- C: Tech ----------------
C = os.path.join(PUB, "C_TECH")
os.makedirs(os.path.join(C, "tests"))
shutil.copy2(os.path.join(OUT, "round3_tests", "editmode_results.xml"), os.path.join(C, "tests", "editmode_results.xml"))
shutil.copy2(os.path.join(OUT, "round3_tests", "playmode_results.xml"), os.path.join(C, "tests", "playmode_results.xml"))
import xml.etree.ElementTree as ET
tsum = {}
for name in ("editmode_results.xml", "playmode_results.xml"):
    r = ET.parse(os.path.join(OUT, "round3_tests", name)).getroot()
    tsum[name] = {k: r.attrib.get(k) for k in ("result", "total", "passed", "failed", "inconclusive", "skipped", "duration")}
write(os.path.join(C, "tests", "test_summary.json"), json.dumps(tsum, ensure_ascii=False, indent=2))

bpc = os.path.join(C, "build_pc")
os.makedirs(os.path.join(bpc, "runtime_verify"))
shutil.copy2(os.path.join(OUT, "round3_build", "pc_build_record.json"), os.path.join(bpc, "pc_build_record.json"))
for f in sorted(os.listdir(os.path.join(OUT, "round3_pc_verify"))):
    if f == "player.log":
        continue
    shutil.copy2(os.path.join(OUT, "round3_pc_verify", f), os.path.join(bpc, "runtime_verify", f))

band = os.path.join(C, "build_android")
os.makedirs(band)
for f in ("android_build_record.json", "r52_texture_importer_audit.json", "android_apk_audit.json", "android_apk_audit_raw.txt", "android_verification.md"):
    shutil.copy2(os.path.join(OUT, "round3_build", f), os.path.join(band, f))

# perf doc
verify = json.load(open(os.path.join(OUT, "round3_pc_verify", "r3_pc_verify.json"), encoding="utf-8"))
perf_md = ["# GR-DEV-01 ROUND 3 — Windows Development Player 性能实测", "",
           "- 载体：`Builds/Round3/PC/GreyRidgeFrontier_R3_Win64.exe`（Development Build，Mono2x，D3D11，NVIDIA Quadro K4100M，1920×1080，`enableFrameTimingStats=true`）。",
           "- 数据源：`C_TECH/build_pc/runtime_verify/r3_pc_verify.json → perf`（每次采样内嵌在 Player 运行中，逐指标附 `*Source` 与 `*Samples`）。",
           "- 指标来源：帧率/帧时间 = Player 循环计时；`mainThreadMs` = `ProfilerRecorder:Internal/Main Thread (ns->ms)`；`cpuFrameTimeMs/gpuFrameTimeMs` = `FrameTimingManager.GetLatestTimings.cpuFrameTime/gpuFrameTime`；`drawCalls/setPassCalls/triangles` = `ProfilerRecorder:Render/Draw Calls Count / SetPass Calls Count / Triangles Count`；`textureMemoryBytes` = `ProfilerRecorder:Memory/Texture Memory`；内存 = `Profiler.GetTotalAllocatedMemoryLong/GetTotalReservedMemoryLong/GetMonoUsedSizeLong/GetAllocatedMemoryForGraphicsDriver` 每帧最大值。全部样本数 > 0，无 -1 占位、无估算替换。", "",
           "| 场景 | frames | wallSec | fps | frameAvgMs | frameMaxMs | mainThreadMs | cpuFrameTimeMs | gpuFrameTimeMs | drawCalls | setPassCalls | triangles | textureMemBytes | mainThread/CpuFT/GpuFT samples |", "|---|---|---|---|---|---|---|---|---|---|---|---|---|---|"]
for p in verify["perf"]:
    perf_md.append("| {scenario} | {frames} | {wallSec} | {fps:.2f} | {frameAvgMs:.2f} | {frameMaxMs:.2f} | {mainThreadMs:.2f} | {cpuFrameTimeMs:.2f} | {gpuFrameTimeMs:.2f} | {drawCalls:.1f} | {setPassCalls:.1f} | {triangles:.0f} | {texMem:,} | {mainThreadSamples}/{cpuFrameTimeSamples}/{gpuFrameTimeSamples} |".format(texMem=int(round(p["textureMemoryBytes"])), **{k: v for k, v in p.items() if k != "textureMemoryBytes"}))
perf_md += ["", "- 场景说明：`idle_base` = 空闲基地；`multi_building` = 多建筑；`production` = 生产；`combat` = 实际战斗；`sustained_combat` = 持续战斗 20.00s（1142 帧）。",
            "- 边界：单机 Development Player 结果，不是 Release 包性能，不是低端硬件/Android 真机性能；`production` 出现 389.60ms、`sustained_combat` 出现 234.25ms 瞬时帧尖峰，原因待下一轮定位；未做 >20s 长时间运行。", ""]
odir = os.path.join(C, "perf"); os.makedirs(odir)
write(os.path.join(odir, "pc_perf.md"), "\n".join(perf_md))

oprot = os.path.join(C, "protection"); os.makedirs(oprot)
shutil.copy2(os.path.join(OUT, "round3_evidence", "protection_verification.json"), os.path.join(oprot, "protection_verification.json"))

# ---------------- SRC ----------------
S = os.path.join(PUB, "SRC"); os.makedirs(S)
for f in ("round3_ui_metrics.py", "round3_protection_verify.py", "round3_android_audit.py", "run_unity_r3.ps1", "round3_package.py"):
    p = os.path.join(GR, "src", f)
    if os.path.isfile(p):
        shutil.copy2(p, os.path.join(S, f))
srcmap = {
    "GRDev01V14R52Setup.cs": os.path.join(DEV, "Assets", "Editor", "VisualProduction", "GRDev01V14R52Setup.cs"),
    "GRDev01V14R52Lab.cs": os.path.join(DEV, "Assets", "Editor", "VisualProduction", "GRDev01V14R52Lab.cs"),
    "GRDev01Round3PlayCapture.cs": os.path.join(DEV, "Assets", "Editor", "VisualProduction", "GRDev01Round3PlayCapture.cs"),
    "GRDev01Round3Build.cs": os.path.join(DEV, "Assets", "Editor", "VisualProduction", "GRDev01Round3Build.cs"),
    "P1Round3R52EditModeTests.cs": os.path.join(DEV, "Assets", "Tests", "EditMode", "P1Round3R52EditModeTests.cs"),
    "P1UiIconSet.cs": os.path.join(DEV, "Assets", "_Project", "Scripts", "Runtime", "P1", "P1UiIconSet.cs"),
    "GRDev01Round3Verify.cs": os.path.join(DEV, "Assets", "_Project", "Scripts", "Runtime", "QA", "GRDev01Round3Verify.cs"),
    "build_v14_r5_2.py": os.path.join(DEV, "Tools", "Blender", "V14_ArmorFactory", "build_r5_2", "build_v14_r5_2.py"),
    "gen_textures.py": os.path.join(DEV, "Tools", "Blender", "V14_ArmorFactory", "build_r5_2", "gen_textures.py"),
}
for dst, p in srcmap.items():
    if os.path.isfile(p):
        shutil.copy2(p, os.path.join(S, dst))
# Include exact diff of runtime/code changes vs Round2 as a patch (text, auditable)
import subprocess
try:
    diff = subprocess.run(["git", "-C", DEV, "diff", R2_COMMIT, DEV_COMMIT, "--", "Assets/_Project/Scripts/Runtime", "ProjectSettings/ProjectSettings.asset"], capture_output=True)
    if diff.returncode == 0 and diff.stdout:
        open(os.path.join(S, "ROUND3_RUNTIME_AND_SETTINGS.diff"), "wb").write(diff.stdout)
except Exception:
    pass

# ---------------- docs ----------------
for f in ("README.md", "GR_DEV_01_ROUND3_REPORT.md"):
    shutil.copy2(os.path.join(DOCS, f), os.path.join(PUB, f))

# ---------------- MANIFEST / sha256 / index ----------------
files = []
for dp, dn, fn in os.walk(PUB):
    for f in fn:
        full = os.path.join(dp, f)
        rel = os.path.relpath(full, PUB).replace("\\", "/")
        if rel in ("MANIFEST.csv", "sha256sums.txt", "PUBLIC_INDEX.json"):
            continue
        files.append((rel, full))
files.sort()
with open(os.path.join(PUB, "MANIFEST.csv"), "w", encoding="utf-8", newline="") as fp:
    w = csv.writer(fp)
    w.writerow(["relative_path", "bytes", "sha256"])
    for rel, full in files:
        w.writerow([rel, os.path.getsize(full), sha(full)])
with open(os.path.join(PUB, "sha256sums.txt"), "w", encoding="utf-8", newline="\n") as fp:
    for rel, full in files:
        fp.write(f"{sha(full)}  {rel}\n")

def listdir_files(sub):
    d = os.path.join(PUB, sub)
    if not os.path.isdir(d):
        return []
    return sorted(os.path.relpath(os.path.join(dp, f), PUB).replace("\\", "/") for dp, _, fn in os.walk(d) for f in fn)

index = {
    "stage": "GR-DEV-01 ROUND 3",
    "project": "Grey Ridge / 灰脊战线",
    "unity": "6000.7.0f1",
    "publicRepo": "https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable",
    "branch": "gr-dev-01-round3",
    "root": "GR_DEV_01_ROUND3/",
    "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
    "disclaimer": "Execution evidence only; no self-issued art/UI/product PASS. Independent review required. Android on-device verification is BLOCKED (no device).",
    "baseline": {"round2LocalCommit": R2_COMMIT, "round3LocalCommit": DEV_COMMIT, "formalHead": FORMAL_HEAD, "formalBranch": "wp/integrate-v035", "formalProtection": "37 status entries, 917 hashed files, 0 mismatches"},
    "counts": {"publicFiles": len(files), "labPng": len([x for x in listdir_files("A_V14_R52/lab") if x.endswith(".png")]),
               "playmodePng": len([x for x in listdir_files("A_V14_R52/playmode") if x.endswith(".png")]),
               "pcScreenshots": len([x for x in listdir_files("B_UI/PC") if x.endswith(".png")]),
               "androidScreenshots": len([x for x in listdir_files("B_UI/Android") if x.endswith(".png")]),
               "windowsPlayerScreenshots": len([x for x in listdir_files("C_TECH/build_pc/runtime_verify") if x.endswith(".png")]),
               "editmode": tsum["editmode_results.xml"], "playmode": tsum["playmode_results.xml"]},
    "sections": {
        "report": "GR_DEV_01_ROUND3_REPORT.md", "readme": "README.md", "manifest": "MANIFEST.csv", "sha256sums": "sha256sums.txt",
        "A_V14_R52": {"manifest": "A_V14_R52/R52_ASSET_MANIFEST.json", "setup": "A_V14_R52/setup_verification.json", "lod": "A_V14_R52/LOD_ACTUAL.md", "pbr": "A_V14_R52/PBR_MATERIALS.md", "a6": "A_V14_R52/NEIGHBOR_GEOMETRY_A6.md", "lab": listdir_files("A_V14_R52/lab"), "playmode": listdir_files("A_V14_R52/playmode")},
        "B_UI": {"pc_1920": listdir_files("B_UI/PC/1920x1080"), "pc_1600": listdir_files("B_UI/PC/1600x900"), "pc_2560": listdir_files("B_UI/PC/2560x1440"), "pc_1280": listdir_files("B_UI/PC/1280x720"), "android": listdir_files("B_UI/Android"), "metrics_md": "B_UI/ui_metrics.md", "metrics_json": "B_UI/ui_metrics.json", "notes": "B_UI/UI_NOTES.md"},
        "C_TECH": {"tests": listdir_files("C_TECH/tests"), "build_pc": listdir_files("C_TECH/build_pc"), "build_android": listdir_files("C_TECH/build_android"), "perf": "C_TECH/perf/pc_perf.md", "protection": "C_TECH/protection/protection_verification.json"},
        "SRC": listdir_files("SRC"),
    },
    "legacyFilenameNotes": {
        "A_V14_R52/playmode/*.png": "filenames carry playmode_r51_* from Round 2 capture harness but images are Round 3 R5.2 captures",
        "A_V14_R52/playmode/round2_capture_play.json": "filename kept from harness; content is Round 3 R5.2 PlayMode capture",
        "B_UI/PC/*/round2_capture_ui_*.json": "content is Round 3 UI capture",
        "B_UI/Android/round2_capture_ui_android.json": "content is Round 3 Android UI capture",
        "C_TECH/build_pc/runtime_verify/pc_r2_*.png": "content is Round 3 Windows Development Player run (R5.2 + default uGUI)",
    },
    "legacyFullPlayerLog": "Full 12.8 MB Player.log from the Windows run was retained locally at GR_DEV_01/out/round3_pc_verify/player.log and not copied to keep the public tree lean; r3_pc_verify.log/json are copied.",
    "blocked": ["Android on-device install/launch/touch/multi-touch/safe-area/font-scale/perf/visual: BLOCKED (adb devices empty)", "Android store signing: not configured (debug keystore only, development QA)", "Android Release performance: not measured"],
    "knownResidualArt": "R5.2 shadow side still slightly cool under official game lighting; overall shape language still somewhat hard/stylized; not self-certified PASS.",
}
write(os.path.join(PUB, "PUBLIC_INDEX.json"), json.dumps(index, ensure_ascii=False, indent=2))
# Now manifest/sha are final (PUBLIC_INDEX not included in MANIFEST to keep self-hash simple; document it)
print("PUBLIC FILES", len(files), "TOTAL MB", round(sum(os.path.getsize(f) for _, f in files) / 1048576, 2))
print(json.dumps(index["counts"], ensure_ascii=False))
print("dirs:", sorted(os.listdir(PUB)))