# GR-DEV-01 ROUND 3 — R5.2 PBR 材质体系

- 贴图通道契约（线性 Mask）：`R = Metallic`，`G = AO`，`B = 1.0`，`A = Smoothness = 1 - Roughness`（与 `texture_manifest.json` 一致）。
- 全部 14 个材质：`Universal Render Pipeline/Lit`，绑定 Base（sRGB）+ Normal + Mask（linear），关键字 `_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP`；`_Metallic=1`、`_Smoothness=1`、`_SmoothnessTextureChannel=0`、`_GlossMapScale=1`（由 Mask 纹理通道驱动最终金属度/光滑度，不是统一塑料高光）。
- 34 张贴图导入：PC override `BC7`（Compressed，最大尺寸保持/按素材 2048/1024/512），Android override `ASTC_4x4`（Compressed，降为 256/512/1024）；全部 `androidOverride=true`、`pcOverride=true`。
- Base 贴图的灰斑/锈点按实际材质结构分布：锈蚀集中连接处、排水区、边缘与损伤位置，避免全表面均匀随机噪点；镀锌（Galv）、屋面（Roof）、涂装钢板（Body/Stripe）、混凝土（Concrete）、玻璃（Glass）、木材（Wood）、帆布（Canvas）具有各自的粗糙度/金属度响应。
- **通道校验口径（如实记录）**：`setup_verification.json` 的 `active_build_target=Android`、`loadedFormat=ASTC_4x4`，`channel_checks_pc`（工具沿用命名）是在 Android 目标活动时读取已导入 Texture2D 像素（ASTC 解压后）与源 PNG 对比，不是 BC7 像素级对比。PC standalone 的 BC7/2048、Android 的 ASTC_4x4/1024 设置由同文件 `TEX ... standalone=BC7/... android=ASTC_4x4/...` 行与 `C_TECH/build_android/r52_texture_importer_audit.json` 确认。
- 通道校验结果：非恒定 R 通道相关系数 0.9597–1.0000；A 通道 9 组 0.9563–0.9998，`M_BldWood_Mask` A 通道 0.7270 为明显较低项（低对比/压缩敏感），列为残余核验项；常量通道（如 Concrete/Wood 的 R、多数 Mask 的 B）相关系数按工具记 0.0000，属常量定义而非错误。10 组逐项数值见 `setup_verification.json → channel_checks_pc`。

## 材质与用途

| 材质 | 角色 | 绑定（来自 setup_verification.json） |
|---|---|---|
| M_BldBody_Blue | 蓝方主涂装钢板（墙板/山墙/附楼） | URP/Lit, Universal Render Pipeline/Lit base=M_BldBody_Blue_Base normal=M_BldBody_Normal mask=M_BldBody_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldBody_Red | 红方主涂装钢板（墙板/山墙/附楼） | URP/Lit, Universal Render Pipeline/Lit base=M_BldBody_Red_Base normal=M_BldBody_Normal mask=M_BldBody_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldRoof_Blue | 蓝方屋面板（金属屋面/女儿墙压顶） | URP/Lit, Universal Render Pipeline/Lit base=M_BldRoof_Blue_Base normal=M_BldRoof_Normal mask=M_BldRoof_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldRoof_Red | 红方屋面板 | URP/Lit, Universal Render Pipeline/Lit base=M_BldRoof_Red_Base normal=M_BldRoof_Normal mask=M_BldRoof_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldStripe_Blue | 蓝方识别条带涂装 | URP/Lit, Universal Render Pipeline/Lit base=M_BldStripe_Blue_Base normal=M_BldStripe_Normal mask=M_BldStripe_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldStripe_Red | 红方识别条带涂装 | URP/Lit, Universal Render Pipeline/Lit base=M_BldStripe_Red_Base normal=M_BldStripe_Normal mask=M_BldStripe_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldConcrete | 蓝方混凝土（基础/散水/勒脚） | URP/Lit, Universal Render Pipeline/Lit base=M_BldConcrete_Base normal=M_BldConcrete_Normal mask=M_BldConcrete_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldConcrete_Red | 红方混凝土 | URP/Lit, Universal Render Pipeline/Lit base=M_BldConcrete_Red_Base normal=M_BldConcrete_Normal mask=M_BldConcrete_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldMetal | 通用工业金属（设备/管线/支架） | URP/Lit, Universal Render Pipeline/Lit base=M_BldMetal_Base normal=M_BldMetal_Normal mask=M_BldMetal_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldGalv | 镀锌金属（Round 3 新增；通风管、检修梯/护栏、泛水等） | URP/Lit, Universal Render Pipeline/Lit base=M_BldGalv_Base normal=M_BldGalv_Normal mask=M_BldGalv_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldDark | 深色钢/阴影缝隙与格栅 | URP/Lit, Universal Render Pipeline/Lit base=M_BldDark_Base normal=M_BldDark_Normal mask=M_BldDark_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldWood | 木门/木箱/模板 | URP/Lit, Universal Render Pipeline/Lit base=M_BldWood_Base normal=M_BldWood_Normal mask=M_BldWood_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldCanvas | 帆布/遮布 | URP/Lit, Universal Render Pipeline/Lit base=M_BldCanvas_Base normal=M_BldCanvas_Normal mask=M_BldCanvas_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |
| M_BldGlass | 窗玻璃 | URP/Lit, Universal Render Pipeline/Lit base=M_BldGlass_Base normal=M_BldGlass_Normal mask=M_BldGlass_Mask _Metallic=1 _Smoothness=1 _SmoothnessTextureChannel=0 _GlossMapScale=1 keywords=_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP |

> 说明：视觉品质能否达到写实军事工业标准由独立审查依据 `lab/` 与 `playmode/` 原始截图判定，本文件只记录材质体系与核验数据。
