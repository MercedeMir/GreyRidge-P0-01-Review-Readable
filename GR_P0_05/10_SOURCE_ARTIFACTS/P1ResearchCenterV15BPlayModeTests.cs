#if GREYRIDGE_P1_TESTS
// =============================================================================================
// PLAYMODE VISUAL-15B: ResearchCenter 正式接入后的真实运行时回归（无 mock，走真实 P1BattleManager / P1BaseSystem）。
//   1) 蓝方：无研究中心时 StartResearch 被拒 no_research_center → 真实放置（TryPlaceAt，扣 100）→ 完工 →
//      ModelMesh 运行时材质槽必须逐槽命中 V15B 专用 PBR 资源
//      （Concrete / Dark / Metal / Body_Blue / Glass / Stripe_Blue / Roof_Blue / Wood，URP/Lit，贴图齐全）；
//      真实开始研究步兵科技（扣费）→ 摧毁研究中心 → 研究自动取消并全额退款、不免费完成科技、
//      Detail 层隐藏 / Rubble 显示、无中心时再 StartResearch 返回 no_research_center 且不扣费。
//   2) 红方：AiPlace(1, KindResearchCenter, 红方研究中心点位) → 完工 → 运行时命中 V15B 红方变体
//      （Body_Red / Roof_Red / Stripe_Red / Concrete_Red + 中性件）；与蓝方材质/贴图资产不同；重叠点位被 footprint 契约拒绝；
//      红方研究中心可正常 StartResearch(1, TechLogistics)。
//   说明：与既有 R42 测试同法——Supply 由测试直接注入；放置后用公开 API AddProgress(100) 立即完工；其余全是真实运行时逻辑。
// =============================================================================================
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using GreyRidge.P1;

namespace GreyRidge.P1.Tests.PlayMode
{
    public class P1ResearchCenterV15BPlayModeTests
    {
        // GR-P0-05：正式战场默认加载 P0-05 R4 定向精修资产（8 槽，FBX 材质槽顺序）；R3/R2/旧版 V15B 资产仍保留可回退。
        private const string MatRoot = "P1Buildings/Materials/R4/V15B/";
        private static readonly string[] SlotsBlue =
        {
            "M_BldConcrete", "M_BldDark", "M_BldBody_Blue", "M_BldMetal",
            "M_BldGlass", "M_BldStripe_Blue", "M_BldRoof_Blue", "M_BldWood"
        };
        private static readonly string[] SlotsRed =
        {
            "M_BldConcrete_Red", "M_BldDark", "M_BldBody_Red", "M_BldMetal",
            "M_BldGlass", "M_BldStripe_Red", "M_BldRoof_Red", "M_BldWood"
        };

        private GameObject _go;
        private P1BattleManager _mgr;
        private P1BaseSystem Bs { get { return _mgr.BaseSystem; } }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _go = new GameObject("P1ArtV15B_PlayModeTest");
            _mgr = _go.AddComponent<P1BattleManager>();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_go != null) Object.Destroy(_go);
            yield return null;
        }

        private P1Building Find(int team, int kind)
        {
            for (int i = Bs.Buildings.Count - 1; i >= 0; i--)
            {
                P1Building b = Bs.Buildings[i];
                if (b != null && b.team == team && b.kind == kind) return b;
            }
            return null;
        }

        private static MeshRenderer GetModelRenderer(P1Building b)
        {
            Assert.IsNotNull(b, "building null");
            Transform mm = b.ModelRoot.Find("ModelMesh");
            Assert.IsNotNull(mm, "ModelRoot/ModelMesh 缺失（未加载 FBX）");
            MeshRenderer[] mrs = mm.GetComponentsInChildren<MeshRenderer>(true);
            Assert.AreEqual(1, mrs.Length, "ResearchCenter 应为单一网格渲染器");
            MeshFilter[] mfs = mm.GetComponentsInChildren<MeshFilter>(true);
            Assert.AreEqual(1, mfs.Length, "ResearchCenter 应为单一连续网格");
            Assert.AreEqual(18004, mfs[0].sharedMesh.triangles.Length / 3, "运行时网格应为 V15B-R4 18,004 tris");
            Assert.AreEqual(0, mm.GetComponentsInChildren<Collider>(true).Length, "不应引入物理 Collider（保持 2D footprint 契约）");
            return mrs[0];
        }

        private static void AssertV15BSlots(P1Building b, string[] expectedSlots, string label)
        {
            MeshRenderer mr = GetModelRenderer(b);
            Material[] ms = mr.sharedMaterials;
            Assert.AreEqual(expectedSlots.Length, ms.Length, label + " slots 数量");
            for (int i = 0; i < expectedSlots.Length; i++)
            {
                Material exp = Resources.Load<Material>(MatRoot + expectedSlots[i]);
                Assert.IsNotNull(exp, label + " 资源缺失: " + MatRoot + expectedSlots[i]);
                Assert.IsNotNull(ms[i], label + " slot " + i + " 为空");
                Assert.AreSame(exp, ms[i], label + " slot " + i + " 必须命中 R4/V15B/" + expectedSlots[i] + "，实际=" + ms[i].name);
                Assert.AreEqual("Universal Render Pipeline/Lit", ms[i].shader.name, label + " slot " + i + " shader");
                Assert.IsNotNull(ms[i].GetTexture("_BaseMap"), label + " slot " + i + " 缺 _BaseMap");
                Assert.IsNotNull(ms[i].GetTexture("_BumpMap"), label + " slot " + i + " 缺 _BumpMap");
                Assert.IsNotNull(ms[i].GetTexture("_MetallicGlossMap"), label + " slot " + i + " 缺 _MetallicGlossMap");
                if (expectedSlots[i] != "M_BldGlass")
                    Assert.IsNotNull(ms[i].GetTexture("_OcclusionMap"), label + " slot " + i + " 缺 _OcclusionMap");
                Assert.AreEqual(512, ms[i].GetTexture("_BaseMap").width, label + " slot " + i + " R4 BaseMap 应为 512");
            }
        }

        [UnityTest]
        public IEnumerator Blue_ResearchCenter_Build_BLDRemapV15B_Researches_AndDestroyRefunds()
        {
            Assert.IsNotNull(Bs);
            Bs.Supply[0] = 1000;

            // ---- 0) 无研究中心：科技研究必须被拒，且不扣费 ----
            string why;
            int sInit = Bs.Supply[0];
            Assert.IsFalse(Bs.StartResearch(0, P1TechRules.TechInfantry, out why), "无研究中心不应开始研究");
            Assert.AreEqual("no_research_center", why, "拒绝原因应为 no_research_center");
            Assert.AreEqual(sInit, Bs.Supply[0], "被拒绝的研究不扣费");
            Assert.IsFalse(Bs.researchActive[0]);

            // ---- 1) 真实放置研究中心（扣 100 一次，蓝图态）----
            Bs.BeginPlacement(P1BaseRules.KindResearchCenter);
            Assert.AreEqual(P1BaseRules.KindResearchCenter, Bs.PlacementKind, "建造按钮进入研究中心放置模式");
            Bs.PlaceYaw = 0f;
            Vector3 site = new Vector3(40f, 0f, 64f);
            string preason;
            Assert.IsTrue(Bs.CheckPlace(P1BaseRules.KindResearchCenter, site, out preason), "合法空位应通过建造预览校验: " + preason);
            Assert.IsTrue(Bs.TryPlaceAt(site, out why), "研究中心放置: " + why);
            Assert.AreEqual(-1, Bs.PlacementKind, "放置后退出预览模式");
            Assert.AreEqual(sInit - P1BaseRules.CostResearchCenter, Bs.Supply[0], "研究中心造价 100 只扣一次");

            P1Building b = Find(0, P1BaseRules.KindResearchCenter);
            Assert.IsNotNull(b, "研究中心已生成");
            Assert.AreEqual(0, b.state, "初始蓝图态");
            Assert.AreEqual(P1BaseRules.KindResearchCenter, b.kind);
            Assert.AreEqual("research_center", P1BaseRules.KindKey(b.kind));
            Assert.AreEqual(P1BaseRules.HpResearchCenter, b.maxHp, 1e-3f, "HP 400 契约未变");
            Assert.AreEqual(40f, b.transform.position.x, 1e-3f, "建造位置 X 未偏移");
            Assert.AreEqual(64f, b.transform.position.z, 1e-3f, "建造位置 Z 未偏移");

            // 重叠/无效占位受 footprint 契约约束（与旧资产一致）
            Bs.BeginPlacement(P1BaseRules.KindResearchCenter);
            Assert.IsFalse(Bs.CheckPlace(P1BaseRules.KindResearchCenter, new Vector3(41.5f, 0f, 63.5f), out preason), "重叠占位应被 footprint 判定拒绝");
            Assert.IsTrue(Bs.CheckPlace(P1BaseRules.KindResearchCenter, new Vector3(36f, 0f, 70f), out preason), "邻近空位应可放置: " + preason);
            Bs.CancelPlacement("test_ui_cancel");
            Assert.AreEqual(-1, Bs.PlacementKind, "取消预览恢复空闲");

            // ---- 2) 完工：运行时材质槽必须命中 V15B 专用 PBR ----
            b.AddProgress(100f);
            Assert.AreEqual(2, b.state, "研究中心建成");
            Assert.AreEqual(P1BaseRules.HpResearchCenter, b.hp, 1e-3f);
            Transform detail = null;
            for (int f = 0; f < 10 && detail == null; f++) { yield return null; detail = b.transform.Find("BaseArt/Detail"); }
            Assert.IsNotNull(detail, "BaseArt/Detail 缺失");
            Assert.IsTrue(detail.gameObject.activeSelf, "建成态 Detail 层应显示");
            AssertV15BSlots(b, SlotsBlue, "BLUE");

            // ---- 3) 真实研究：启动步兵科技（仅需研究中心）→ 扣费，active；尚未完成 ----
            int s0 = Bs.Supply[0];
            int techCost = P1TechRules.Cost(P1TechRules.TechInfantry);
            Assert.IsTrue(Bs.StartResearch(0, P1TechRules.TechInfantry, out why), "研究中心建成后应能开始研究: " + why);
            Assert.AreEqual(s0 - techCost, Bs.Supply[0], "开始研究扣费一次");
            Assert.IsTrue(Bs.researchActive[0], "研究进行中");
            Assert.AreEqual(P1TechRules.TechInfantry, Bs.researchTech[0]);
            Assert.IsFalse(Bs.TechDone(0, P1TechRules.TechInfantry), "研究不应立即完成");

            // ---- 4) 摧毁：进行中的研究取消+全额退款、不免费完成、Detail 隐藏 / Rubble 显示 ----
            int doneBeforeDestroy = Bs.ResearchDoneCount[0];
            b.ApplyDamage(100000f, "test_destroy", Bs);
            Assert.IsFalse(b.alive, "研究中心被摧毁");
            Assert.AreEqual(5, b.state);
            yield return null;
            yield return null;
            Assert.IsFalse(Bs.researchActive[0], "研究中心被毁 → 研究取消");
            Assert.AreEqual(-1, Bs.researchTech[0]);
            Assert.AreEqual(s0, Bs.Supply[0], "研究中心被毁 → 已扣研究费用全额退还");
            Transform rubble = null;
            for (int f = 0; f < 10; f++) { yield return null; rubble = b.transform.Find("BaseArt/Rubble"); if (rubble != null && !detail.gameObject.activeSelf) break; }
            Assert.IsFalse(detail.gameObject.activeSelf, "被毁后 Detail/Model 层应隐藏");
            Assert.IsNotNull(rubble, "BaseArt/Rubble 缺失");
            Assert.IsTrue(rubble.gameObject.activeSelf, "被毁后应显示残骸层");
            float td = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - td < 1.2f) yield return null;
            Assert.IsFalse(Bs.TechDone(0, P1TechRules.TechInfantry), "不得免费完成科技");
            Assert.AreEqual(doneBeforeDestroy, Bs.ResearchDoneCount[0], "ResearchDoneCount 不得增加");
            int s2 = Bs.Supply[0];
            Assert.IsFalse(Bs.StartResearch(0, P1TechRules.TechInfantry, out why), "无研究中心 → 研究被拒");
            Assert.AreEqual("no_research_center", why, "无研究中心 → no_research_center");
            Assert.AreEqual(s2, Bs.Supply[0], "被拒绝的研究不扣费");
        }

        [UnityTest]
        public IEnumerator Red_ResearchCenter_AiPlaced_UsesV15BRedVariants_AndSharesSameMesh()
        {
            Assert.IsNotNull(Bs);
            Bs.Supply[1] = 1000;
            string why;
            int sBefore = Bs.Supply[1];
            Vector3 redSite = new Vector3(P1BaseRules.AiRedResearchX, 0f, P1BaseRules.AiRedResearchZ);
            Assert.IsTrue(Bs.AiPlace(1, P1BaseRules.KindResearchCenter, redSite, 180, out why), "红方研究中心 AiPlace: " + why);
            Assert.AreEqual(sBefore - P1BaseRules.CostResearchCenter, Bs.Supply[1], "红方同样扣 100 一次");
            P1Building red = Find(1, P1BaseRules.KindResearchCenter);
            Assert.IsNotNull(red, "红方研究中心已生成");
            Assert.AreEqual(1, red.team);
            Assert.AreEqual(0, red.state);

            // 重叠点位被拒绝（不扣费）
            int sAfterPlace = Bs.Supply[1];
            Assert.IsFalse(Bs.AiPlace(1, P1BaseRules.KindResearchCenter, new Vector3(redSite.x + 1f, 0f, redSite.z + 1f), 180, out why), "红方重叠占位应被拒绝");
            Assert.AreEqual(sAfterPlace, Bs.Supply[1], "被拒绝的 AI 放置不扣费");

            red.AddProgress(100f);
            Assert.AreEqual(2, red.state, "红方研究中心建成");
            Transform detail = null;
            for (int f = 0; f < 10 && detail == null; f++) { yield return null; detail = red.transform.Find("BaseArt/Detail"); }
            Assert.IsNotNull(detail);
            Assert.IsTrue(detail.gameObject.activeSelf);
            AssertV15BSlots(red, SlotsRed, "RED");

            // 红方研究中心可正常启动研究（后勤科技仅需研究中心）
            Assert.IsTrue(Bs.StartResearch(1, P1TechRules.TechLogistics, out why), "红方研究中心 StartResearch: " + why);
            Assert.IsTrue(Bs.researchActive[1]);
            Bs.CancelResearch(1, "test_cleanup");
            Assert.IsFalse(Bs.researchActive[1]);

            // 红方不是蓝方材质简单复用：关键阵营槽必须为不同资产且命名不同
            Material redBody = Resources.Load<Material>(MatRoot + "M_BldBody_Red");
            Material blueBody = Resources.Load<Material>(MatRoot + "M_BldBody_Blue");
            Assert.IsNotNull(redBody); Assert.IsNotNull(blueBody);
            Assert.AreNotSame(redBody, blueBody, "红蓝主体必须是独立材质");
            Assert.AreNotSame(redBody.GetTexture("_BaseMap"), blueBody.GetTexture("_BaseMap"), "红蓝主体 BaseMap 必须是独立贴图");
            Assert.AreNotSame(Resources.Load<Material>(MatRoot + "M_BldRoof_Red").GetTexture("_BaseMap"),
                              Resources.Load<Material>(MatRoot + "M_BldRoof_Blue").GetTexture("_BaseMap"), "红蓝屋面 BaseMap 必须是独立贴图");
            Assert.AreNotSame(Resources.Load<Material>(MatRoot + "M_BldStripe_Red").GetTexture("_BaseMap"),
                              Resources.Load<Material>(MatRoot + "M_BldStripe_Blue").GetTexture("_BaseMap"), "红蓝涂装条带 BaseMap 必须是独立贴图");
            Material rcRed = Resources.Load<Material>(MatRoot + "M_BldConcrete_Red");
            Material rcBase = Resources.Load<Material>(MatRoot + "M_BldConcrete");
            Assert.IsNotNull(rcRed); Assert.IsNotNull(rcBase);
            Assert.AreNotSame(rcRed, rcBase, "红方混凝土为独立材质（暖色 BaseColor 派生资产）");
            Assert.Greater(rcRed.GetColor("_BaseColor").r, rcRed.GetColor("_BaseColor").b, "红方混凝土 BaseColor 必须偏暖/偏红");
            Assert.Greater(rcRed.GetColor("_BaseColor").r / rcRed.GetColor("_BaseColor").b, rcBase.GetColor("_BaseColor").r / rcBase.GetColor("_BaseColor").b, "红方混凝土 BaseColor 暖度 (r/b) 应高于中性蓝方");
        }
    }
}
#endif