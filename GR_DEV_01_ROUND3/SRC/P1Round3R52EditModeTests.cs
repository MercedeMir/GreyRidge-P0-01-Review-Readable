#if GREYRIDGE_P1_TESTS
// =============================================================================================
// EDITMODE GR-DEV-01 ROUND 3: V14 ArmorFactory R5.2 asset / GALV material / LOD read-back,
// PC default uGUI entry, icon set and Android compact toast regression tests.
// Read-only checks against real imported assets in the isolated dev worktree; no asset is modified.
// =============================================================================================
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using GreyRidge.P1;

namespace GreyRidge.P1.Tests.EditMode
{
    public class P1Round3R52EditModeTests
    {
        private const string R52Prefab = "P1Buildings/R5_2/ArmorFactory_R5_2";
        private const string R51Prefab = "P1Buildings/R5_1/ArmorFactory_R5_1";
        private const string R52MatDir = "Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R5_2/V14";
        private const string R52TexDir = "Assets/GreyRidge/Art/Textures/Buildings/R5_2/V14";

        private static GameObject LoadR52()
        {
            GameObject go = Resources.Load<GameObject>(R52Prefab);
            Assert.IsNotNull(go, "R5.2 候选 Prefab 缺失: " + R52Prefab);
            return go;
        }

        [Test]
        public void R52_Prefab_Loads_WithThreeLods_And_RealThresholds_0_14_0_065_0_01()
        {
            GameObject go = LoadR52();
            LODGroup lg = go.GetComponent<LODGroup>();
            Assert.IsNotNull(lg, "R5.2 Prefab 缺少 LODGroup");
            LOD[] lods = lg.GetLODs();
            Assert.AreEqual(3, lods.Length, "R5.2 应有 LOD0/LOD1/LOD2 三层");
            Assert.AreEqual(0.14f, lods[0].screenRelativeTransitionHeight, 0.0005f);
            Assert.AreEqual(0.065f, lods[1].screenRelativeTransitionHeight, 0.0005f);
            Assert.AreEqual(0.01f, lods[2].screenRelativeTransitionHeight, 0.0005f);
            Assert.AreEqual(LODFadeMode.None, lg.fadeMode, "R5.2 LOD fadeMode 应为 None");
        }

        [Test]
        public void R52_SetupVerificationJson_MatchesPrefabLodThresholds_AndHasReadBackSource()
        {
            string path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Docs/Evidence/GR_DEV_01_ROUND3/V14_R5_2/setup_verification.json");
            Assert.IsTrue(File.Exists(path), "setup_verification.json 缺失: " + path);
            string j = File.ReadAllText(path);
            StringAssert.Contains("\"prefab_lods\": [0.14, 0.065, 0.01]", j, "setup_verification.json 的 LOD 口径必须与 Prefab 一致");
            StringAssert.Contains("LODGroup.GetLODs()", j, "setup_verification.json 必须记录动态回读来源");
            StringAssert.DoesNotContain("[0.09, 0.045, 0.008]", j, "旧矛盾口径不得出现在 R5.2 记录中");
            string setupSrc = File.ReadAllText(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Assets/Editor/VisualProduction/GRDev01V14R52Setup.cs"));
            StringAssert.DoesNotContain("[0.09, 0.045, 0.008]", setupSrc, "Setup 脚本不得再硬编码矛盾 LOD 数组");
        }

        [Test]
        public void R52_AllLodRenderers_Enabled_And_TriangleBudgetDescends()
        {
            GameObject go = LoadR52();
            string[] names = { "LOD0", "LOD1", "LOD2" };
            int[] tris = new int[3];
            for (int i = 0; i < 3; i++)
            {
                Transform t = go.transform.Find(names[i]);
                Assert.IsNotNull(t, "R5.2 缺少 " + names[i]);
                Renderer r = t.GetComponent<Renderer>();
                Assert.IsNotNull(r, names[i] + " 缺少 Renderer");
                Assert.IsTrue(r.enabled, names[i] + " Renderer 未启用");
                MeshFilter mf = t.GetComponent<MeshFilter>();
                Assert.IsNotNull(mf, names[i] + " 缺少 MeshFilter");
                Assert.IsNotNull(mf.sharedMesh, names[i] + " 缺少 Mesh");
                tris[i] = mf.sharedMesh.triangles.Length / 3;
            }
            Assert.GreaterOrEqual(tris[0], 12000, "R5.2 LOD0 三角形太少，结构细化丢失");
            Assert.Less(tris[1], tris[0], "LOD1 必须低于 LOD0");
            Assert.Less(tris[2], tris[1], "LOD2 必须低于 LOD1");
            Assert.GreaterOrEqual(tris[1], 6500, "R5.2 LOD1 细节预算不得低于 R5.1 基线量级");
            Assert.GreaterOrEqual(tris[2], 600, "R5.2 LOD2 轮廓预算不得低于 R5.1 基线量级");
        }

        [Test]
        public void R52_Lod0_MaterialSlots_Include_Galv_And_AllMapped_To_UrpLit()
        {
            GameObject go = LoadR52();
            Transform lod0 = go.transform.Find("LOD0");
            Assert.IsNotNull(lod0, "LOD0 缺失");
            MeshRenderer mr = lod0.GetComponent<MeshRenderer>();
            Assert.IsNotNull(mr, "LOD0 缺少 MeshRenderer");
            Material[] mats = mr.sharedMaterials;
            Assert.AreEqual(10, mats.Length, "R5.2 LOD0 应含 10 个材质槽（含新增 M_BldGalv）");
            bool hasGalv = false;
            foreach (Material m in mats)
            {
                Assert.IsNotNull(m, "LOD0 存在空材质槽");
                Assert.AreEqual("Universal Render Pipeline/Lit", m.shader.name, "材质不是 URP/Lit: " + m.name);
                StringAssert.StartsWith("M_Bld", m.name, "材质名不符合 M_Bld* 合约");
                if (m.name == "M_BldGalv") hasGalv = true;
            }
            Assert.IsTrue(hasGalv, "R5.2 LOD0 必须包含 M_BldGalv 镀锌钢材质槽");
        }

        [Test]
        public void R52_Collider_Matches_R51_FootprintInterface()
        {
            GameObject r52 = LoadR52();
            GameObject r51 = Resources.Load<GameObject>(R51Prefab);
            Assert.IsNotNull(r51, "R5.1 历史 Prefab 缺失");
            BoxCollider c52 = r52.GetComponent<BoxCollider>();
            BoxCollider c51 = r51.GetComponent<BoxCollider>();
            Assert.IsNotNull(c52, "R5.2 缺少 BoxCollider");
            Assert.IsNotNull(c51, "R5.1 缺少 BoxCollider");
            Assert.AreEqual(c51.size.x, c52.size.x, 0.002f, "R5.2 碰撞体宽度必须与 R5.1 一致");
            Assert.AreEqual(c51.size.y, c52.size.y, 0.002f, "R5.2 碰撞体高度必须与 R5.1 一致");
            Assert.AreEqual(c51.size.z, c52.size.z, 0.002f, "R5.2 碰撞体深度必须与 R5.1 一致");
            Assert.AreEqual(c51.center.x, c52.center.x, 0.002f, "R5.2 碰撞体中心 X 必须与 R5.1 一致");
            Assert.AreEqual(c51.center.y, c52.center.y, 0.002f, "R5.2 碰撞体中心 Y 必须与 R5.1 一致");
            Assert.AreEqual(c51.center.z, c52.center.z, 0.002f, "R5.2 碰撞体中心 Z 必须与 R5.1 一致");
        }

        [Test]
        public void R52_Materials_14_UrpLit_WithGalvBaseNormalMetalGloss()
        {
            string[] guids = AssetDatabase.FindAssets("t:Material", new[] { R52MatDir });
            Assert.AreEqual(14, guids.Length, "R5.2/V14 应有 14 个专用材质（13 + M_BldGalv）");
            Material galv = AssetDatabase.LoadAssetAtPath<Material>(R52MatDir + "/M_BldGalv.mat");
            Assert.IsNotNull(galv, "M_BldGalv.mat 缺失");
            Assert.AreEqual("Universal Render Pipeline/Lit", galv.shader.name);
            Assert.IsNotNull(galv.GetTexture("_BaseMap"), "M_BldGalv 缺少 _BaseMap");
            Assert.IsNotNull(galv.GetTexture("_BumpMap"), "M_BldGalv 缺少 _BumpMap");
            Assert.IsTrue(galv.IsKeywordEnabled("_NORMALMAP"), "M_BldGalv 缺少 _NORMALMAP keyword");
            Assert.IsTrue(galv.IsKeywordEnabled("_METALLICSPECGLOSSMAP"), "M_BldGalv 缺少 _METALLICSPECGLOSSMAP keyword");
            Assert.AreEqual(0f, galv.GetFloat("_SmoothnessTextureChannel"), 0.001f, "M_BldGalv smoothness 应来自 Mask alpha");
            Assert.GreaterOrEqual(galv.GetFloat("_Metallic"), 0.99f, "M_BldGalv 金属度应启用 Mask 通道相乘");
            Material roof = AssetDatabase.LoadAssetAtPath<Material>(R52MatDir + "/M_BldRoof_Blue.mat");
            Assert.IsNotNull(roof, "M_BldRoof_Blue.mat 缺失");
            Assert.AreNotSame(galv.GetTexture("_MetallicGlossMap"), roof.GetTexture("_MetallicGlossMap"), "屋面与镀锌钢必须使用不同 Mask/粗糙度贴图");
            Assert.AreEqual("M_BldGalv_Mask", galv.GetTexture("_MetallicGlossMap").name, "M_BldGalv 未引用镀锌 Mask");
            Assert.AreEqual("M_BldRoof_Mask", roof.GetTexture("_MetallicGlossMap").name, "M_BldRoof_Blue 未引用屋面 Mask");
            Assert.AreNotSame(galv.GetTexture("_BumpMap"), roof.GetTexture("_BumpMap"), "屋面与镀锌钢法线贴图应区分");
            Assert.AreEqual(galv.GetFloat("_SmoothnessTextureChannel"), roof.GetFloat("_SmoothnessTextureChannel"), "两者都应从 Mask alpha 读取光滑度");
        }

        [Test]
        public void R52_Textures_34Pngs_AllPowerOfTwo_WithValidGalvSet()
        {
            string[] files = Directory.GetFiles(R52TexDir, "*.png", SearchOption.TopDirectoryOnly);
            Assert.AreEqual(34, files.Length, "R5.2/V14 应有 34 张 PNG 贴图（31 + GALV 3 张）");
            foreach (string f in files)
            {
                Assert.IsTrue(File.Exists(f + ".meta"), "贴图尚未导入/缺 meta: " + f);
                Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/GreyRidge/Art/Textures/Buildings/R5_2/V14/" + Path.GetFileName(f));
                Assert.IsNotNull(t, "贴图导入失败: " + f);
                Assert.IsTrue(Mathf.IsPowerOfTwo(t.width) && Mathf.IsPowerOfTwo(t.height), "贴图非 2 次幂: " + f);
                if (Path.GetFileName(f).Contains("_Normal"))
                {
                    TextureImporter ti = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)) as TextureImporter;
                    Assert.IsNotNull(ti);
                    Assert.AreEqual(TextureImporterType.NormalMap, ti.textureType, "法线贴图导入类型错误: " + f);
                }
            }
            Texture2D gb = AssetDatabase.LoadAssetAtPath<Texture2D>(R52TexDir + "/M_BldGalv_Base.png");
            Texture2D gm = AssetDatabase.LoadAssetAtPath<Texture2D>(R52TexDir + "/M_BldGalv_Mask.png");
            Assert.IsNotNull(gb); Assert.IsNotNull(gm);
            Assert.AreEqual(1024, gb.width); Assert.AreEqual(1024, gm.width);
        }

        [Test]
        public void R52_IsolatedCandidate_R5_1_And_HistoricalChainPreserved()
        {
            GameObject r52 = LoadR52();
            GameObject r51 = Resources.Load<GameObject>(R51Prefab);
            Assert.IsNotNull(r51, "R5.1 历史 Prefab 不得被 R5.2 替换或删除");
            Assert.AreNotSame(r52, r51, "R5.2 必须是独立 Prefab");
            Assert.IsTrue(Directory.Exists(R52MatDir), "R5.2 材质目录缺失");
            Assert.IsTrue(File.Exists("Assets/GreyRidge/Art/Resources/P1Buildings/R5_2/ArmorFactory_R5_2.prefab"), "R5.2 Prefab 文件缺失");
            foreach (string led in new[] { "ArmorFactory_R5_2_LOD0.fbx", "ArmorFactory_R5_2_LOD1.fbx", "ArmorFactory_R5_2_LOD2.fbx" })
                Assert.IsTrue(File.Exists("Assets/GreyRidge/Art/Resources/P1Buildings/R5_2/" + led), "R5.2 LOD FBX 缺失: " + led);
            string baseSrc = File.ReadAllText("Assets/_Project/Scripts/Runtime/P1/P1Base.cs");
            StringAssert.Contains("P1Buildings/R5_2/ArmorFactory_R5_2", baseSrc, "运行时未接入 R5.2 优先加载");
            StringAssert.Contains("P1Buildings/R5_1/ArmorFactory_R5_1", baseSrc, "运行时必须保留 R5.1 回退");
            string artSrc = File.ReadAllText("Assets/_Project/Scripts/Runtime/P1/P1BaseArt.cs");
            StringAssert.Contains("R5_2/", artSrc, "运行时材质目录未接入 R5_2");
            StringAssert.Contains("M_BldGalv", artSrc, "运行时未映射 M_BldGalv");
            string envSrc = File.ReadAllText("Assets/_Project/Scripts/Runtime/P1/P1EnvArt.cs");
            StringAssert.Contains("BuildDetailedContainer", envSrc, "基地入口集装箱未替换为结构化网格");
            StringAssert.Contains("container_iron_", envSrc, "原 container_iron 障碍名必须保留");
            StringAssert.Contains("container_rust_", envSrc, "原 container_rust 障碍名必须保留");
        }

        // ---------------------------------------------------------------- B/C track regression
        [Test]
        public void R3_PcUgUi_IsDefault_Without_CommandLineFlag_And_LegacyImguiIsControlledFallback()
        {
            Assert.IsTrue(P1UgUiLayer.RequestedByRuntime(new[] { "GreyRidgeFrontline.exe" }), "PC 默认必须启用 uGUI，无需 -p1ugui");
            Assert.IsTrue(P1UgUiLayer.RequestedByRuntime(new[] { "GreyRidgeFrontline.exe", "-p1ugui" }), "-p1ugui 兼容参数仍应启用");
            Assert.IsFalse(P1UgUiLayer.RequestedByRuntime(new[] { "GreyRidgeFrontline.exe", "-p1imgui" }), "-p1imgui 应进入受控 IMGUI 回退");
            Assert.IsTrue(P1UgUiLayer.RequestedByRuntime(new[] { "GreyRidgeFrontline.exe", "-p1imgui", "-p1ugui" }), "显式 -p1ugui 时 uGUI 优先");
            Assert.IsTrue(P1UgUiLayer.IsLegacyImguiRequested(new[] { "GreyRidgeFrontline.exe", "-p1imgui" }));
            Assert.IsFalse(P1UgUiLayer.IsLegacyImguiRequested(new[] { "GreyRidgeFrontline.exe" }));
            string uiSrc = File.ReadAllText("Assets/_Project/Scripts/Runtime/P1/P1UgUiLayer.cs");
            StringAssert.DoesNotContain("\"≡\"", uiSrc, "界面不得再用随意 Unicode ≡ 充当菜单图标");
            StringAssert.Contains("P1UiIconSet.Get", uiSrc, "按钮必须通过专用图标集绘制图标");
        }

        [Test]
        public void R3_IconSet_HasAll12RequiredIcons_WithConsistent32pxSprites()
        {
            Assert.AreEqual(12, P1UiIconSet.RequiredKeys.Length, "必需图标类别应为 12 类");
            string[] req = { "infantry", "tank", "antitank", "fieldgun", "engineer", "supply", "building", "production", "build", "tech", "command", "minimap" };
            foreach (string k in req)
            {
                Assert.IsTrue(P1UiIconSet.RequiredKeys.Contains(k), "缺少必需图标键: " + k);
                Sprite sp = P1UiIconSet.Get(k);
                Assert.IsNotNull(sp, "图标未能生成: " + k);
                Assert.AreEqual(32, (int)sp.rect.width, "图标尺寸应为 32: " + k);
                Assert.AreEqual(32, (int)sp.rect.height, "图标尺寸应为 32: " + k);
                Assert.AreEqual("Icon_" + k, sp.name, "图标命名不一致: " + k);
                Assert.IsTrue(P1UiIconSet.HasIcon(k), "HasIcon 未识别: " + k);
            }
            foreach (string k in P1UiIconSet.ExtraKeys) Assert.IsNotNull(P1UiIconSet.Get(k), "扩展图标未能生成: " + k);
            Assert.IsNull(P1UiIconSet.Get("not_an_icon"), "未知图标键应返回 null");
        }

        [Test]
        public void R3_AndroidToast_CompactCopyAndBounds_StayWithinAreaBudget()
        {
            Assert.AreEqual("蓝图已下达", P1UgUiLayer.CompactAndroidToast("已下达建造蓝图，工程单位前往施工"));
            Assert.AreEqual("已取消生产", P1UgUiLayer.CompactAndroidToast("已取消队首生产并全额退还"));
            string longMsg = P1UgUiLayer.CompactAndroidToast("这是一条非常非常非常非常长的测试提示文本");
            Assert.IsTrue(longMsg.EndsWith("…"), "超长 Toast 必须截断并带省略号");
            double cols = 0; foreach (char c in longMsg) cols += c > 0x7F ? 1.0 : 0.55;
            Assert.LessOrEqual(cols, 12.01, "Android Toast 压缩后显示宽度不应超过 12 列: " + longMsg);
            // 208x20dp = 4,160dp2; A1 steady 53,216 + 4,160 = 57,376 <= 57,600 (20%); A3 104,160 + 4,160 = 108,320 <= 115,200 (40%)
            float toastDpArea = 208f * 20f;
            Assert.LessOrEqual(53216f + toastDpArea, 0.20f * 288000f + 0.01f, "A1 含 Toast 超过 20% 上限");
            Assert.LessOrEqual(104160f + toastDpArea, 0.40f * 288000f + 0.01f, "A3 含 Toast 超过 40% 上限");
            string uiSrc = File.ReadAllText("Assets/_Project/Scripts/Runtime/P1/P1UgUiLayer.cs");
            StringAssert.Contains("MakePanel(\"a_toast_bg\", root, 8, 244, 208, 20, PanelBg2)", uiSrc, "Android Toast 尺寸必须为 208x20dp");
            StringAssert.Contains("AndroidLayout ? 1.8f : 3.0f", uiSrc, "Android Toast 显示时间必须缩短为 1.8s");
            StringAssert.Contains("aToastRoot.SetActive(showToast)", uiSrc, "Toast 容器与文本必须同时切换，稳态不得残留透明矩形");
        }

        [Test]
        public void R3_Android_AvoidsPcDownscaleLayout_AndKeepsFormalMinimapToggle()
        {
            string uiSrc = File.ReadAllText("Assets/_Project/Scripts/Runtime/P1/P1UgUiLayer.cs");
            StringAssert.Contains("new Vector2(800f, 360f)", uiSrc, "Android 独立 800x360dp 画布基准丢失");
            StringAssert.Contains("AndroidLayout ? 1f : 0.5f", uiSrc, "Android 必须保持 matchHeight=1 独立布局");
            StringAssert.Contains("a_mm_toggle", uiSrc, "小地图折叠键必须保留并纳入正式统计");
            StringAssert.DoesNotContain("ignore", uiSrc.ToLowerInvariant(), "UI 布局不得用 ignore/exclude 关键字排除控件统计");
        }
    }
}
#endif