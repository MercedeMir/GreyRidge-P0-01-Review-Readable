# 05_V14_ARMOR_FACTORY_R2 — V14 ArmorFactory R3（用户指令称 R2 返工版）

- 运行时资源：`P1Buildings/R3/ArmorFactory_R3`（优先），旧版 V14/V15A/V15B 与 P0-03 R2 资产保留可回退。
- 运行时三角数：Blender 14,012 / Unity 运行时 14,012；包围盒：9.22 × 6.38 × 6.40 m。
- 材质槽顺序（FBX，8 槽）：Concrete, Body, Stripe, Metal, Roof, Dark, Glass, Wood；红/蓝双方逐槽命中 `P1Buildings/Materials/R3/V14/`（8/8 PBR，8/8 三通道贴图，0 fallback，0 缺贴图）。
- 统一 PBR 降反射参数：Body smoothness 0.55、Roof 0.40、Stripe 0.48、Concrete 0.48、Metal 0.52、Dark 0.46、Wood 0.50；Glass smoothness 0.72、Emission (0.012, 0.020, 0.026)。
- 美术返工要点：保留双坡主厂房、翼楼、附楼、塔吊与烟囱；屋面肋条 7→4、天窗减为 2；新增混凝土门柱/门楣入口；附楼改单坡屋面并以钢梁铰接；翼楼肋条 6→3；降低屋顶/金属反射。
- 真实 Unity URP 截图（7 张，attempt8 构建 / run attempt5，1280×720，D3D11，PC_RPAsset）：`V14_R3_front_Blue.png`、`V14_R3_side_Blue.png`、`V14_R3_elevated_Blue.png`、`V14_R3_game_rts_Blue.png`、`V14_R3_front_Red.png`、`V14_R3_elevated_Red.png`、`V14_R3_BlueRed_same_frame.png`。
- 资产清单/哈希：`asset_hashes.csv`（114 个文件：FBX+meta、12 材质+meta、44 贴图+meta）；`unity_verify_entry.json`（运行时槽位/贴图/包围盒实际校验）；源脚本与 manifest 见 `../R3_SOURCE/`。
- **声明：以上仅为视觉资产变更与实拍证据，不自行签署美术 PASS；请 ChatGPT 独立审查。**