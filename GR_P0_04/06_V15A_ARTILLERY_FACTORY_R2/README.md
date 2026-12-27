# 06_V15A_ARTILLERY_FACTORY_R2 — V15A ArtilleryFactory R3（用户指令称 R2 返工版）

- 运行时资源：`P1Buildings/R3/ArtilleryFactory_R3`（优先），旧版 V14/V15A/V15B 与 P0-03 R2 资产保留可回退。
- 运行时三角数：Blender 15,204 / Unity 运行时 15,180；包围盒：9.35 × 8.22 × 6.83 m。
- 材质槽顺序（FBX，8 槽）：Concrete, Stripe, Body, Metal, Roof, Glass, Dark, Wood；红/蓝双方逐槽命中 `P1Buildings/Materials/R3/V15A/`（8/8 PBR，8/8 三通道贴图，0 fallback，0 缺贴图）。
- 统一 PBR 降反射参数：Body smoothness 0.55、Roof 0.40、Stripe 0.48、Concrete 0.48、Metal 0.52、Dark 0.46、Wood 0.50；Glass smoothness 0.72、Emission (0.012, 0.020, 0.026)。
- 美术返工要点：保留三跨锯齿厂房、雷达塔、桁架吊装、锅炉附楼；每跨锯齿重复肋 3→1 细缝+跨间梁；前龙门桁架斜撑 11→6（跨 W 桁架）；雷达塔改紧凑方塔并直连主厂房西墙；删除横跨屋顶 flying bridge/jib；双烟囱降高并以 H 型钢框连接；锅炉附楼屋面肋 5→2。
- 真实 Unity URP 截图（7 张，attempt8 构建 / run attempt5，1280×720，D3D11，PC_RPAsset）：`V15A_R3_front_Blue.png`、`V15A_R3_side_Blue.png`、`V15A_R3_elevated_Blue.png`、`V15A_R3_game_rts_Blue.png`、`V15A_R3_front_Red.png`、`V15A_R3_elevated_Red.png`、`V15A_R3_BlueRed_same_frame.png`。
- 资产清单/哈希：`asset_hashes.csv`（114 个文件：FBX+meta、12 材质+meta、44 贴图+meta）；`unity_verify_entry.json`（运行时槽位/贴图/包围盒实际校验）；源脚本与 manifest 见 `../R3_SOURCE/`。
- **声明：以上仅为视觉资产变更与实拍证据，不自行签署美术 PASS；请 ChatGPT 独立审查。**