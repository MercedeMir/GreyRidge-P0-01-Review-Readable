# GR-DEV-01 ROUND 2 — A6 LOD2 专项调查

## 结论

Round1 的 `10_blue_lod2_vfar.png` 看起来“没有建筑”，不是 LOD2 丢失、Renderer 被禁用、Bounds/轴向错误或材质丢失，而是 **R5 版本的 Lab LOD2 阈值（0.09 / 0.045 / 0.008）与相机相对高度设置**使 LOD2 在远景下只占屏幕极小比例，同时旧 LOD2 网格过于简化；加上 Lab 环境雾色与低对比，导致不可辨认。R5.1 已重做 LOD2 并调整 LODGroup 阈值，在真实运行中验证 LOD2 被激活、Renderer 启用且可读。

## 证据链（实测数据，非估算）

来源：`out/round2_play/round2_capture_play.json` → `lod_diagnostics`（PlayMode 真实运行，PC 质量，LOD Bias=2）；同组数据在 `out/unity_lab_r51/render_metadata.json`。

### 1. LOD1 远景截图 `10_playmode_r51_lod1_far_ortho64`

| 字段 | 值 |
|---|---|
| 相机目标 / pitch / yaw | `(34.75, 0.60, 65.50)` / 50° / 10° |
| 相机世界坐标 / 相对高度 | `(30.51, 29.71, 41.45)` / 29.71m |
| 投影方式 / ortho size | 正交 / 64（相对建筑高度 projected=0.0584） |
| LOD 阈值（Screen Relative Height） | `0.14 / 0.065 / 0.01`，fade None |
| 有效相对高度（projected × LOD Bias） | 0.1168 |
| LOD0 Renderer（enabled / active / 实际可见） | true / true / **false** |
| LOD1 Renderer（enabled / active / 实际可见） | true / true / **true** |
| LOD2 Renderer（enabled / active / 实际可见） | true / true / false |
| 隔离渲染差分判定激活 LOD | **1** |
| 当前实际绘制三角形（仅激活 Renderer 的 Mesh） | **6,732** |

### 2. LOD2 极远截图 `11_playmode_r51_lod2_vfar_ortho130`

| 字段 | 值 |
|---|---|
| 相机目标 / pitch / yaw | `(34.75, 0.60, 65.50)` / 50° / 10° |
| 相机世界坐标 / 相对高度 | `(30.51, 29.71, 41.45)` / 29.71m |
| 正交尺寸 | 130（projected=0.0287） |
| 有效相对高度（projected × LOD Bias） | 0.0575（落在 0.065 与 0.01 之间 → LOD2） |
| LOD0 / LOD1 / LOD2 enabled+active | 全部 true |
| LOD0 / LOD1 / LOD2 实际可见 | false / false / **true** |
| 隔离渲染差分判定激活 LOD | **2** |
| 当前实际绘制三角形（仅 LOD2） | **640** |

> 说明：LOD0(11,610) + LOD1(6,732) + LOD2(640) 仅为各 Mesh 自带的三角形总数（资产预算统计），**不**当作 GPU 实际绘制面数。GPU 实际绘制面数以“当前激活 LOD 的 Renderer”计：上表 6,732 / 640。

## 相机方向与对准检查

- 相机 `LookAt(target)` 指向建筑实际放置点 `(34.75, 0.60, 65.50)`（`Blue_ArmorFactory` 世界坐标），pitch=50°、yaw=10°，与 Lab 的 RTS 标准视角一致；`09_playmode_r51_blue_red_comparison` 同机位可见蓝红双方建筑。
- 没有发生意外视锥剔除：同一正交相机在 ortho64 下可清晰看到建筑；LOD0/LOD1/LOD2 的 Renderer 均 `enabled=true` 且 `activeInHierarchy=true`，材质 Opaque，未丢失。
- 激活 LOD 的判定方式：在相同相机下逐个开关 Renderer 并计算像素差分（isolationMAD），LOD1 差分 `[0.0095, 0, 0.0274]`、LOD2 差分 `[0.0071, 0.0062, 0]`，直接证明实际绘制者。

## R5.1 的修正

- LODGroup 阈值改为 `0.14 / 0.065 / 0.01`，fade None；LOD2 网格重新建模为 640 三角的可读剪影（保留坡屋顶、主体厂房、附楼、烟囱轮廓），并沿用同套 PBR 材质（8 材质槽）。
- Lab 新增 `12_blue_lod2_forced_near.png`（强制 LOD2 近景），可用于单独审查 LOD2 几何形态。
- 局限如实说明：正交极远视角（ortho 130）下建筑在 1280×720 画面中占比仍较小，轮廓可读但细节不可辨，这是 RTS 远景的正常行为；是否满足美术过关由独立审查判定。