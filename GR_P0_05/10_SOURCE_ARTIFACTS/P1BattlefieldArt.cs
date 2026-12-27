using System.Collections.Generic;
using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// 第五轮 P3 / 第六轮 P6-1：正式战斗场景的战场环境美术层（纯程序化、原创、不引入任何外部素材）。
    /// 只做视觉装饰：所有装饰物都不带碰撞体，并且全部放在可玩区 [0,120]x[0,80] 之外（地表贴图层除外），
    /// 因此不改变寻路网格、掩体逻辑（layer 8 / Collider / 命名均不动）、视线与任何玩法数值。
    ///
    /// 第六轮：优先加载 Resources/P1Battlefield 下由编辑器烘焙器 P1BattlefieldArtBaker 生成的
    /// 连续地形网格（P1Terrain）+ 1:1 地表 splat 贴图（Tex_P1GroundSplat）+ 石材/木材/泥土贴图；
    /// 烘焙资源缺失时（例如未同步的 probe 工程）自动回退到第五轮的纯运行时程序化路径。
    /// 地形在可玩区 [FlatX0,FlatX1]x[FlatZ0,FlatZ1] 内严格 y=0，只在边缘 20 m 抬升（纯视觉，不参与碰撞/寻路）。
    /// </summary>
    public class P1BattlefieldArt : MonoBehaviour
    {
        // ---- 地形/空间常量（与编辑器烘焙器 P1BattlefieldArtBaker 共用，保证网格/贴图/树位置一致） ----
        public const float TerrainX0 = -60f, TerrainX1 = 180f, TerrainZ0 = -52f, TerrainZ1 = 132f;
        public const float FlatX0 = -4f, FlatX1 = 124f, FlatZ0 = -6f, FlatZ1 = 86f;
        public const float RiseWidth = 64f;
        private const string ResDir = "P1Battlefield/";

        // 第五轮回退路径的原始配色（运行时 256 噪声贴图 + 纯色材质）。
        private static readonly Color ColGrassA = new Color(0.235f, 0.290f, 0.205f);
        private static readonly Color ColGrassB = new Color(0.290f, 0.330f, 0.215f);
        private static readonly Color ColDirt = new Color(0.345f, 0.300f, 0.220f);
        private static readonly Color ColCrater = new Color(0.255f, 0.215f, 0.155f);
        private static readonly Color ColTrunk = new Color(0.250f, 0.185f, 0.125f);
        private static readonly Color ColStone = new Color(0.455f, 0.440f, 0.410f);
        private static readonly Color ColStoneDark = new Color(0.355f, 0.345f, 0.325f);
        private static readonly Color ColWood = new Color(0.330f, 0.250f, 0.170f);
        private static readonly Color ColRock = new Color(0.400f, 0.405f, 0.410f);
        private static readonly Color ColSnow = new Color(0.760f, 0.790f, 0.830f);

        // ---- 第六轮共用布局数据（烘焙器读取：用于地表 AO / 弹坑 / 霜雪） ----
        /// <summary>弹坑位置 x,z 与半径（与第五轮一致；第六轮起烘焙进 splat 贴图，不再生成深色圆盘）。</summary>
        public static readonly float[,] CraterPoints =
        {
            { 36f, 27f, 1.9f }, { 41f, 53f, 2.4f }, { 49f, 17f, 1.5f }, { 58f, 40f, 2.6f }, { 61f, 63f, 1.8f },
            { 71f, 29f, 2.1f }, { 76f, 52f, 1.6f }, { 85f, 39f, 2.2f }, { 33f, 41f, 1.4f }, { 88f, 21f, 1.7f }
        };

        /// <summary>残屋中心与半宽/半深（x, z, halfW, halfD），与 AddRuin 参数一致。</summary>
        public static readonly Vector4[] RuinRects =
        {
            new Vector4(-15f, 29f, 7f, 4.5f), new Vector4(135f, 55f, 8f, 5f),
            new Vector4(42f, 97f, 6.5f, 4.5f), new Vector4(84f, -17f, 6f, 4f)
        };

        /// <summary>12 个掩体位置（x,z）与类型半径（与 P1BattleManager.AddCover 一致；仅用于地表烘焙接触 AO，不改掩体逻辑/D-20）。</summary>
        public static readonly Vector3[] CoverSpots =
        {
            new Vector3(45f, 31f, 1.45f), new Vector3(45f, 49f, 1.65f), new Vector3(52f, 23f, 1.85f), new Vector3(52f, 57f, 1.45f),
            new Vector3(57f, 34f, 1.65f), new Vector3(57f, 46f, 1.45f), new Vector3(75f, 31f, 1.65f), new Vector3(75f, 49f, 1.45f),
            new Vector3(68f, 23f, 1.45f), new Vector3(68f, 57f, 1.85f), new Vector3(63f, 34f, 1.45f), new Vector3(63f, 46f, 1.65f)
        };

        private static Vector4[] treeLayout;
        /// <summary>VISUAL-10 ③：草丛（GrassTufts_*，2400 丛）位置只读清单（x,0,z）；仅供编辑器取证找密集草点，不参与任何逻辑。</summary>
        public static readonly List<Vector3> GrassTuftPts = new List<Vector3>();
        /// <summary>林带布局：x, z, 树高（米）, 偏航角。52 棵，全部在可玩区外、地形足迹内，确定性生成。</summary>
        public static Vector4[] TreeLayout
        {
            get { if (treeLayout == null) treeLayout = BuildTreeLayout(); return treeLayout; }
        }

        private static Vector4[] BuildTreeLayout()
        {
            var r = new System.Random(20261223);
            var list = new List<Vector4>(56);
            // 北侧林带（可玩区 z>80 之外）
            for (int i = 0; i < 20; i++) TryAddTree(list, r, -21f + i * 8.3f + Rnd(r, -2.4f, 2.4f), 85.5f + Rnd(r, 0f, 15.5f), Rnd(r, 7.6f, 11.4f));
            // 南侧林带
            for (int i = 0; i < 14; i++) TryAddTree(list, r, -21f + i * 11.8f + Rnd(r, -3f, 3f), -7.5f - Rnd(r, 0f, 13.5f), Rnd(r, 6.8f, 10.6f));
            // 西侧林带
            for (int i = 0; i < 9; i++) TryAddTree(list, r, -6.5f - Rnd(r, 0f, 15f), 2f + i * 9.4f + Rnd(r, -2.6f, 2.6f), Rnd(r, 7f, 11f));
            // 东侧林带
            for (int i = 0; i < 9; i++) TryAddTree(list, r, 125.5f + Rnd(r, 0f, 15f), 2f + i * 9.4f + Rnd(r, -2.6f, 2.6f), Rnd(r, 7f, 11f));
            // 远景林带（第六轮扩边后新增）：北侧远坡 / 南侧远坡 / 西北 / 东北，给俯视画面更远的纵深剪影。
            for (int i = 0; i < 12; i++) TryAddTree(list, r, -44f + i * 19f + Rnd(r, -5f, 5f), 106f + Rnd(r, 0f, 18f), Rnd(r, 8.5f, 12.5f));
            for (int i = 0; i < 9; i++) TryAddTree(list, r, -44f + i * 25f + Rnd(r, -6f, 6f), -27f - Rnd(r, 0f, 19f), Rnd(r, 8f, 12f));
            for (int i = 0; i < 6; i++) TryAddTree(list, r, -27f - Rnd(r, 0f, 22f), 4f + i * 14f + Rnd(r, -4f, 4f), Rnd(r, 8f, 12f));
            for (int i = 0; i < 6; i++) TryAddTree(list, r, 147f + Rnd(r, 0f, 22f), 4f + i * 14f + Rnd(r, -4f, 4f), Rnd(r, 8f, 12f));
            return list.ToArray();
        }

        private static void TryAddTree(List<Vector4> list, System.Random r, float x, float z, float h)
        {
            x = Mathf.Clamp(x, TerrainX0 + 1.5f, TerrainX1 - 1.5f);
            z = Mathf.Clamp(z, TerrainZ0 + 1.5f, TerrainZ1 - 1.5f);
            for (int i = 0; i < RuinRects.Length; i++)
            {
                float dx = x - RuinRects[i].x, dz = z - RuinRects[i].y;
                if (dx * dx + dz * dz < 9.5f * 9.5f) return;
            }
            list.Add(new Vector4(x, z, h, Rnd(r, 0f, 360f)));
        }

        private static float Rnd(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

        // ---- 地形高度 / 噪声（静态函数：烘焙器直接调用） ----
        public static float Sstep(float e0, float e1, float x)
        {
            float t = Mathf.Clamp01((x - e0) / (e1 - e0));
            return t * t * (3f - 2f * t);
        }

        private static float Hash2(int x, int y, uint seed)
        {
            unchecked
            {
                uint h = seed;
                h ^= (uint)(x * 374761393);
                h = (h << 13) | (h >> 19);
                h += (uint)(y * 668265263);
                h ^= h >> 15;
                h *= 1274126177u;
                h ^= h >> 13;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }

        private static float ValueNoise(float x, float y, uint seed)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
            float fx = x - xi, fy = y - yi;
            float sx = fx * fx * (3f - 2f * fx), sy = fy * fy * (3f - 2f * fy);
            float a = Hash2(xi, yi, seed), b = Hash2(xi + 1, yi, seed);
            float c = Hash2(xi, yi + 1, seed), d = Hash2(xi + 1, yi + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, sx), Mathf.Lerp(c, d, sx), sy);
        }

        public static float Fbm(float x, float y, uint seed, int octaves)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += ValueNoise(x, y, seed + (uint)(i * 131)) * amp;
                norm += amp;
                x *= 2.03f; y *= 2.03f; amp *= 0.5f;
            }
            return sum / norm;
        }

        /// <summary>解析地形高度（米）：可玩区外扩的平坦核心 [FlatX0,FlatX1]x[FlatZ0,FlatZ1] 内严格 y=0，
        /// 向外 20 m 内平滑抬升到约 3–8 m（噪声起伏），给地平线真实起伏剪影。可玩区内的单位/掩体/寻路完全不受影响。</summary>
        public static float TerrainHeight(float x, float z)
        {
            float dx = Mathf.Max(Mathf.Max(FlatX0 - x, x - FlatX1), 0f);
            float dz = Mathf.Max(Mathf.Max(FlatZ0 - z, z - FlatZ1), 0f);
            float d = Mathf.Sqrt(dx * dx + dz * dz);
            if (d <= 0f) return 0f;
            float t = Sstep(0f, 1f, d / RiseWidth);
            float n = Fbm(x * 0.030f + 31f, z * 0.030f + 17f, 5u, 4);
            float n2 = Fbm(x * 0.090f + 3f, z * 0.090f + 8f, 9u, 3);
            return t * (2.8f + 9.5f * n) + t * 0.8f * n2;
        }

        // ---- 实例状态 ----
        private Transform root;
        private Shader shader;
        private Material matGround, matStone, matStoneDark, matWood, matTrunk, matRock, matSnow, matCrater;
        private Material matPine, matPineFrost, matPineSnow, matPineCool, matPineWarm, matLeafWarm;
        private Material matBush, matBushFrost, matTuftGreen, matTuftDry, matPropWood, matHay;
        private Mesh bushMesh, cylMesh;
        private int StatBushes, StatTufts, StatProps;
        private MeshBatch bBush, bBushFrost, bTuftGreen, bTuftDry, bPropsWood, bPropsHay;
        private readonly List<Vector3> clutterOccupied = new List<Vector3>();
        private Mesh coneMesh;
        private Mesh tierMesh;
        private bool bakedAssets;
        private int splatVersion;

        public int StatRenderers { get; private set; }
        public int StatTrees { get; private set; }
        public int StatRuins { get; private set; }
        public int StatRocks { get; private set; }
        public int StatCraters { get; private set; }
        public bool StatBakedTerrain { get { return bakedAssets; } }

        public void Init(Transform parent)
        {
            shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            rng = new System.Random(20261222);
            root = new GameObject("BattlefieldArt").transform;
            root.SetParent(parent, false);

            // 第六轮：烘焙资源（缺失时逐项回退）。
            // 第十二轮：优先使用地表 splat V2（独立资源，缺失时回退 V1，再缺失回退运行时 256 贴图）。
            Texture2D splatV2 = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundSplat_V2");
            Texture2D splat = splatV2 != null ? splatV2 : Resources.Load<Texture2D>(ResDir + "Tex_P1GroundSplat");
            splatVersion = splatV2 != null ? 2 : (splat != null ? 1 : 0);
            Mesh terrain = Resources.Load<Mesh>(ResDir + "P1Terrain");
            Texture2D texStone = Resources.Load<Texture2D>(ResDir + "Tex_Stone");
            Texture2D texWood = Resources.Load<Texture2D>(ResDir + "Tex_Wood");
            Texture2D texRock = Resources.Load<Texture2D>(ResDir + "Tex_Ground");
            bakedAssets = splat != null;

            if (bakedAssets)
            {
                matGround = Lit("Art_GroundSplat", Color.white, 0f, 0.03f, splat, 1f);
                ApplyGroundPbr(matGround);   // VISUAL-03C：CC0 PBR 地表（Base/Normal/MetallicSmoothness/AO）
            }
            else matGround = Lit("Art_Ground", Color.white, 0f, 0.05f, MakeGroundTexture(), 4f);
            matCrater = Lit("Art_Crater", new Color(0.32f, 0.26f, 0.19f), 0f, 0.05f, null, 1f);
            matTrunk = texWood != null ? Lit("Art_Trunk", new Color(0.68f, 0.56f, 0.45f), 0f, 0.03f, texWood, 1f) : Lit("Art_Trunk", ColTrunk, 0f, 0.05f, null, 1f);
            matStone = texStone != null ? Lit("Art_Stone", new Color(0.78f, 0.75f, 0.68f), 0f, 0.05f, texStone, 2f) : Lit("Art_Stone", ColStone, 0f, 0.08f, null, 1f);
            matStoneDark = texStone != null ? Lit("Art_StoneDark", new Color(0.61f, 0.59f, 0.53f), 0f, 0.05f, texStone, 2f) : Lit("Art_StoneDark", ColStoneDark, 0f, 0.08f, null, 1f);
            matWood = texWood != null ? Lit("Art_Wood", new Color(0.86f, 0.76f, 0.65f), 0f, 0.06f, texWood, 1f) : Lit("Art_Wood", ColWood, 0f, 0.05f, null, 1f);
            matRock = texRock != null ? Lit("Art_Rock", new Color(0.72f, 0.74f, 0.73f), 0f, 0.05f, texRock, 0.6f) : Lit("Art_Rock", ColRock, 0f, 0.10f, null, 1f);
            matSnow = Lit("Art_Snow", ColSnow, 0f, 0.12f, null, 1f);
            // 第六轮针叶树：8 层锯齿枝裙，上 3 层霜/雪（沿用 LookDev v5 的层次配色）。
            matPine = Lit("Art_Pine", new Color(0.200f, 0.300f, 0.190f), 0f, 0.04f, null, 1f);
            matPineCool = Lit("Art_PineCool", new Color(0.170f, 0.270f, 0.200f), 0f, 0.04f, null, 1f);   // P0-05 色相/明度变异
            matPineWarm = Lit("Art_PineWarm", new Color(0.260f, 0.310f, 0.180f), 0f, 0.04f, null, 1f);   // P0-05 暖橄榄松
            matLeafWarm = Lit("Art_LeafWarm", new Color(0.330f, 0.360f, 0.200f), 0f, 0.04f, null, 1f);   // P0-05 阔叶暖绿
            matPineFrost = Lit("Art_PineFrost", new Color(0.220f, 0.310f, 0.290f), 0f, 0.04f, null, 1f);
            matPineSnow = Lit("Art_PineSnow", new Color(0.34f, 0.42f, 0.30f), 0f, 0.04f, null, 1f);   // P0-05: 雪尖改为霜绿枝叶，避免绿色战场上出现悬浮白蓝块
            // 第九轮：战场细部（灌木 / 草丛 / 杂物）。
            matBush = Lit("Art_Bush", new Color(0.235f, 0.330f, 0.200f), 0f, 0.03f, null, 1f);
            matBushFrost = Lit("Art_BushFrost", new Color(0.290f, 0.365f, 0.310f), 0f, 0.03f, null, 1f);
            matTuftGreen = Lit("Art_TuftGreen", new Color(0.350f, 0.420f, 0.250f), 0f, 0.02f, null, 1f);
            matTuftDry = Lit("Art_TuftDry", new Color(0.460f, 0.430f, 0.280f), 0f, 0.02f, null, 1f);
            matPropWood = texWood != null ? Lit("Art_PropWood", new Color(0.82f, 0.78f, 0.70f), 0f, 0.05f, texWood, 0.8f) : Lit("Art_PropWood", ColWood, 0f, 0.05f, null, 1f);
            matHay = Lit("Art_Hay", new Color(0.640f, 0.570f, 0.370f), 0f, 0.02f, null, 1f);
            // 第十二轮：中段微细节材质（共享、纯色/贴图，枯草斑偏灰黄以区别于第九轮绿草丛）。
            matDryPatch = Lit("Art_DryPatch", new Color(0.500f, 0.470f, 0.300f), 0f, 0.02f, null, 1f);
            matWeed = Lit("Art_WeedStalk", new Color(0.520f, 0.460f, 0.300f), 0f, 0.02f, null, 1f);
            matDebris = Lit("Art_Debris", new Color(0.340f, 0.310f, 0.270f), 0f, 0.04f, null, 1f);
            matPebble = texRock != null ? Lit("Art_Pebble", new Color(0.80f, 0.82f, 0.84f), 0f, 0.05f, texRock, 1.2f) : Lit("Art_Pebble", new Color(0.42f, 0.41f, 0.38f), 0f, 0.06f, null, 1f);

            coneMesh = BuildConeMesh(2.0f, 4.2f, 8);

            DressGround(parent, terrain);
            if (!bakedAssets) BuildCraters();
            BuildTrees();
            BuildRuins();
            BuildRocks();
            if (terrain == null) BuildHills();
            BuildFenceLine();
            BuildClutter();
            BuildMicroDetail();
            BuildFieldProps();   // VISUAL-08：Blender 散落物（沙袋垛 / 弹药箱堆 / 油桶群）
            ApplyAtmosphere();

            // 合并静态批次，压低移动端 draw call（装饰物全部不移动）。
            // VISUAL-07 修正（V07-D1）：风摆树（挂 P1TreeWind 的包装节点及其子树）必须排除在静态合批之外——
            // StaticBatchingUtility.Combine 会把当时的局部→世界矩阵烘焙进合并网格，之后 P1TreeWind 再旋转外层节点不会反映到渲染帧
            // （VISUAL-06 加了风摆却看不出摆动的原因；VISUAL-07 用 20° 诊断倾斜证伪 static 批内可动）。其余装饰物照旧合批。
            {
                Renderer[] rAll = root.GetComponentsInChildren<Renderer>(true);
                var batchList = new System.Collections.Generic.List<GameObject>(rAll.Length);
                int windRenderers = 0;
                for (int i = 0; i < rAll.Length; i++)
                {
                    Renderer rr = rAll[i];
                    if (rr == null) continue;
                    if (rr.GetComponentInParent<P1TreeWind>() != null) { windRenderers++; continue; }
                    batchList.Add(rr.gameObject);
                }
                if (windRenderers == 0) StaticBatchingUtility.Combine(root.gameObject);
                else StaticBatchingUtility.Combine(batchList.ToArray(), root.gameObject);
                windBatchExcluded = windRenderers;
            }
            StatRenderers = root.GetComponentsInChildren<Renderer>(true).Length;
            Debug.Log("[P1Art] BATTLEFIELD_ART renderers=" + StatRenderers + " trees=" + StatTrees + " windExcludedRenderers=" + windBatchExcluded + " ruins=" + StatRuins + " rocks=" + StatRocks +
                " craters=" + StatCraters + " terrain=" + (terrain != null ? "baked" : "tiles") + " splat=" + (splatVersion == 2 ? "bakedV2" : (splatVersion == 1 ? "bakedV1" : "runtime256")) + " groundPbr=" + (groundPbrApplied ? "cc0_3layer" : "off") +
                " bushes=" + StatBushes + " tufts=" + StatTufts + " props=" + StatProps);
        }

        // ------------------------------------------------------------------ VISUAL-03C ground PBR
        /// <summary>
        /// VISUAL-03C：把 CC0 PBR 地表贴图（Base / Normal / MetallicSmoothness / AO，由 P1GroundPbrBaker 烘焙进 Resources/P1Battlefield）
        /// 接到正式对局地表材质（URP/Lit）。贴图缺失或管线不支持属性时逐项跳过，保持既有 splat 行为（probe 内置管线安全）。
        /// </summary>
        private bool groundPbrApplied;
        private void ApplyGroundPbr(Material m)
        {
            if (m == null) return;
            // GR-P0-05：优先使用 V4 地表（自然橄榄/枯草/裸土斑块 + 路肩过渡 + 不规则焦土，不再带规则弹坑阵列与十字路烘焙纹）；
            // 缺失时逐级回退 V3 → V2 旧资源（回退安全）。
            Texture2D basePbr = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundPBR_Base_V4");
            if (basePbr == null) basePbr = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundPBR_Base_V3");
            if (basePbr == null) basePbr = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundPBR_Base");
            Texture2D nrm = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundPBR_Normal_V3");
            if (nrm == null) nrm = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundPBR_Normal");
            Texture2D ms = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundPBR_MS_V3");
            if (ms == null) ms = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundPBR_MS");
            Texture2D ao = Resources.Load<Texture2D>(ResDir + "Tex_P1GroundPBR_AO");
            if (basePbr != null)
            {
                if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", basePbr); m.SetTextureScale("_BaseMap", Vector2.one); }
                if (m.HasProperty("_MainTex")) { m.SetTexture("_MainTex", basePbr); m.mainTextureScale = Vector2.one; }
                groundPbrApplied = true;
            }
            if (nrm != null && m.HasProperty("_BumpMap"))
            {
                m.SetTexture("_BumpMap", nrm);
                m.EnableKeyword("_NORMALMAP");
                m.SetFloat("_BumpScale", 1.25f);
            }
            // GR-P0-05 第三轮：地表材质改为全哑光漫反射（金属度 0 / 平滑度 0.04）。
            // 旧逻辑把 MS 贴图按 Metallic=1 接入：高地南向坡面在天光下产生蓝绿色镜面“水膜”反光，是两处青绿大斑块的根因。
            if (m.HasProperty("_MetallicGlossMap"))
            {
                m.SetTexture("_MetallicGlossMap", null);
                m.DisableKeyword("_METALLICSPECGLOSSMAP");
                m.DisableKeyword("_METALLICGLOSSMAP");
                m.SetFloat("_Metallic", 0f);
                m.SetFloat("_Smoothness", 0.04f);
            }
            if (ao != null && m.HasProperty("_OcclusionMap"))
            {
                m.SetTexture("_OcclusionMap", ao);
                m.EnableKeyword("_OCCLUSIONMAP");
                m.SetFloat("_OcclusionStrength", 1.0f);
            }
        }

        // ------------------------------------------------------------------ materials / meshes

        private Material Lit(string name, Color c, float metallic, float smooth, Texture2D tex, float tiling)
        {
            Material m = new Material(shader);
            m.name = name;
            // 颜色按原值传入（与 P1BattleManager.MakeMat 一致，兼容 Built-in / URP / Sprites 回退）。
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            m.color = c;
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (tex != null)
            {
                if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
                if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
                if (m.HasProperty("_BaseMap_ST")) m.SetTextureScale("_BaseMap", new Vector2(tiling, tiling));
                m.mainTextureScale = new Vector2(tiling, tiling);
            }
            return m;
        }

        /// <summary>第五轮回退路径的程序化地表纹理：草地噪声 + 零散土斑（原创生成，无外部素材）。</summary>
        private Texture2D MakeGroundTexture()
        {
            const int N = 256;
            var tex = new Texture2D(N, N, TextureFormat.RGB24, true);
            tex.name = "Tex_P1Ground";
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[N * N];
            uint seed = 0x9E3779B9u;
            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                {
                    float n1 = ValueNoise(x * 0.045f, y * 0.045f, seed);
                    float n2 = ValueNoise(x * 0.16f + 11.3f, y * 0.16f + 7.7f, seed ^ 0x51ED270Bu);
                    float n = n1 * 0.65f + n2 * 0.35f;
                    Color c = Color.Lerp(ColGrassA, ColGrassB, Mathf.Clamp01(n * 1.15f));
                    float d = ValueNoise(x * 0.022f + 3.1f, y * 0.022f + 9.4f, seed ^ 0xA5A5A5A5u);
                    float dirt = Mathf.Clamp01((d - 0.60f) / 0.16f);
                    c = Color.Lerp(c, ColDirt, dirt * 0.75f);
                    float shade = 0.90f + n2 * 0.20f;
                    px[y * N + x] = new Color(c.r * shade, c.g * shade, c.b * shade, 1f);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true);
            return tex;
        }

        private static Mesh BuildConeMesh(float radius, float height, int seg)
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            v.Add(new Vector3(0f, height, 0f)); // apex
            for (int i = 0; i < seg; i++)
            {
                float a = i / (float)seg * Mathf.PI * 2f;
                v.Add(new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius));
            }
            for (int i = 0; i < seg; i++)
            {
                int a = 1 + i, b = 1 + (i + 1) % seg;
                t.Add(0); t.Add(b); t.Add(a);
            }
            v.Add(Vector3.zero);
            int c = v.Count - 1;
            for (int i = 0; i < seg; i++)
            {
                int a = 1 + i, b = 1 + (i + 1) % seg;
                t.Add(c); t.Add(a); t.Add(b);
            }
            var m = new Mesh { name = "ArtCone" };
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static float Hash01(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffffff) / 16777215f;
            }
        }

        /// <summary>锯齿针叶树单层枝裙（与 Art_LookDev v5 的 LookDev_ConiferTier 同一构造：顶点 + 中环 + 28 段长短交替、
        /// 尖端下垂的锯齿裙边 + 底盖），运行时生成一次、所有层复用。</summary>
        private static Mesh BuildTierMesh(float radius, float height, int segments)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            verts.Add(new Vector3(0f, height, 0f));
            uvs.Add(new Vector2(0.5f, 1f));
            int midStart = verts.Count;
            int n = segments;
            for (int i = 0; i <= n; i++)
            {
                int k = i % n;
                float a = i / (float)n * Mathf.PI * 2f;
                float spike = (k & 1) == 0 ? 1f : 0.70f + 0.10f * Hash01(k, 3, 77);
                float r = radius * 0.50f * (0.88f + 0.20f * spike);
                verts.Add(new Vector3(Mathf.Cos(a) * r, height * 0.40f, Mathf.Sin(a) * r));
                uvs.Add(new Vector2(i / (float)n, 0.55f));
            }
            int rimStart = verts.Count;
            for (int i = 0; i <= n; i++)
            {
                int k = i % n;
                float a = i / (float)n * Mathf.PI * 2f;
                float spike = (k & 1) == 0 ? 1f : 0.70f + 0.10f * Hash01(k, 3, 77);
                float r = radius * spike * (0.94f + 0.10f * Hash01(k, 9, 31));
                float droop = -0.14f * radius * Mathf.Clamp01((spike - 0.70f) / 0.30f);
                verts.Add(new Vector3(Mathf.Cos(a) * r, droop, Mathf.Sin(a) * r));
                uvs.Add(new Vector2(i / (float)n, 0f));
            }
            int bottom = verts.Count;
            verts.Add(new Vector3(0f, 0.02f, 0f));
            uvs.Add(new Vector2(0.5f, 0f));
            for (int i = 0; i < n; i++)
            {
                int m0 = midStart + i, m1 = midStart + i + 1, r0 = rimStart + i, r1 = rimStart + i + 1;
                tris.Add(0); tris.Add(m1); tris.Add(m0);
                tris.Add(m0); tris.Add(m1); tris.Add(r0);
                tris.Add(m1); tris.Add(r1); tris.Add(r0);
                tris.Add(bottom); tris.Add(r0); tris.Add(r1);
            }
            var mesh = new Mesh { name = "ArtConiferTier" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private GameObject Spawn(string name, Mesh mesh, Material mat, Vector3 pos, Vector3 euler, Vector3 scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            // 第八轮：装饰物改为投射/接收阴影（PC_RPAsset 下生效；移动档关闭全屏阴影时零开销）。
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            mr.receiveShadows = true;
            return go;
        }

        private GameObject Box(string name, Material mat, Vector3 pos, Vector3 euler, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Collider col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            mr.receiveShadows = true;
            return go;
        }

        // ------------------------------------------------------------------ 第八轮：合并网格批处理（压低 draw call）
        /// <summary>把大量小装饰（树干/枝裙/石墙砌块/木梁）在 Init 时合并成少数几个大网格，每材质 1 个 Renderer。</summary>
        private class MeshBatch
        {
            public readonly List<Vector3> v = new List<Vector3>();
            public readonly List<Vector3> n = new List<Vector3>();
            public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<int> t = new List<int>();

            public void AddMesh(Mesh mesh, Matrix4x4 m)
            {
                Vector3[] mv = mesh.vertices, mn = mesh.normals;
                Vector2[] mu = mesh.uv;
                int[] mt = mesh.triangles;
                Matrix4x4 nm = m.inverse.transpose;
                int b = v.Count;
                bool hasUv = mu != null && mu.Length == mv.Length;
                bool hasN = mn != null && mn.Length == mv.Length;
                for (int i = 0; i < mv.Length; i++)
                {
                    v.Add(m.MultiplyPoint3x4(mv[i]));
                    n.Add(hasN ? nm.MultiplyVector(mn[i]).normalized : Vector3.up);
                    uv.Add(hasUv ? mu[i] : Vector2.zero);
                }
                for (int i = 0; i < mt.Length; i++) t.Add(b + mt[i]);
            }

            private static readonly Vector3[] FaceN = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            private static readonly Vector3[,] FaceC =
            {
                { new Vector3(1,-1,1), new Vector3(1,-1,-1), new Vector3(1,1,-1), new Vector3(1,1,1) },       // +X
                { new Vector3(-1,-1,-1), new Vector3(-1,-1,1), new Vector3(-1,1,1), new Vector3(-1,1,-1) },   // -X
                { new Vector3(-1,1,1), new Vector3(1,1,1), new Vector3(1,1,-1), new Vector3(-1,1,-1) },       // +Y
                { new Vector3(-1,-1,-1), new Vector3(1,-1,-1), new Vector3(1,-1,1), new Vector3(-1,-1,1) },   // -Y
                { new Vector3(-1,-1,1), new Vector3(1,-1,1), new Vector3(1,1,1), new Vector3(-1,1,1) },       // +Z
                { new Vector3(1,-1,-1), new Vector3(-1,-1,-1), new Vector3(-1,1,-1), new Vector3(1,1,-1) },   // -Z
            };

            /// <summary>添加一个带朝向的硬边盒子（24 顶点 / 36 索引，外墙法线独立，砌块之间有明确明暗面）。</summary>
            public void AddBox(Vector3 center, Quaternion rot, Vector3 size)
            {
                Vector3 h = size * 0.5f;
                for (int f = 0; f < 6; f++)
                {
                    int b = v.Count;
                    Vector3 fn = FaceN[f];
                    Vector3 wn = rot * fn;
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 c = FaceC[f, k];
                        Vector3 local = new Vector3(c.x * h.x, c.y * h.y, c.z * h.z);
                        v.Add(center + rot * local);
                        n.Add(wn);
                        uv.Add(k == 0 || k == 1 ? new Vector2(0f, 0f) : new Vector2(1f, 1f));
                    }
                    t.Add(b); t.Add(b + 1); t.Add(b + 2);
                    t.Add(b); t.Add(b + 2); t.Add(b + 3);
                }
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(v);
                m.SetNormals(n);
                m.SetUVs(0, uv);
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }

        private MeshBatch bTrunk, bPine, bFrost, bSnow, bStoneA, bStoneB, bWood;

        private GameObject SpawnBatch(string name, MeshBatch batch, Material mat, bool castShadows = true)
        {
            if (batch == null || batch.v.Count == 0) return null;
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = batch.ToMesh("Art_" + name);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = true;
            Debug.Log("[P1Art] BATCH " + name + " verts=" + batch.v.Count + " tris=" + batch.t.Count / 3);
            return go;
        }

        private float Rnd(float a, float b) { return a + (float)rng.NextDouble() * (b - a); }
        private System.Random rng;

        // ------------------------------------------------------------------ pieces

        /// <summary>地表：烘焙地形网格存在时隐藏旧灰盒瓦片（Ground 物体保留，不删除，G1-2 ground_tiles=96 断言不变），
        /// 生成连续地形网格（splat 贴图 1:1 映射）。否则回退第五轮：把已有地面瓦片的材质换成程序化贴图材质。</summary>
        private void DressGround(Transform host, Mesh terrainMesh)
        {
            if (host == null || host.parent == null) return;
            Transform ground = host.parent.Find("Ground");
            if (terrainMesh != null)
            {
                if (ground != null) ground.gameObject.SetActive(false);
                var go = new GameObject("Terrain");
                go.transform.SetParent(root, false);
                // GR-P0-05：高分辨率连续地形网格（1.0 m 步长），高度 = 边缘抬升 TerrainHeight + 解析台地 P1Terrain.HeightAt。
                // 两处高地与坡面直接长在同一张连续网格里（平滑法线、同一 V4 1:1 世界 UV、同一材质），不再叠加独立高地覆盖片。
                Mesh smooth = BuildP005SmoothTerrain();
                go.AddComponent<MeshFilter>().sharedMesh = smooth != null ? smooth : terrainMesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = matGround;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = true;
                Debug.Log("[P1Art] GROUND_DRESSED terrain=" + (smooth != null ? "smoothP005_1m_with_plateaus" : "baked") + " renderers=1 hiddenTiles=" + (ground != null ? ground.childCount : 0) +
                          (smooth != null ? " verts=" + smooth.vertexCount + " tris=" + (smooth.triangles.Length / 3) : ""));
                return;
            }
            if (ground == null) return;
            MeshRenderer[] rends = ground.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < rends.Length; i++) rends[i].sharedMaterial = matGround;
            Debug.Log("[P1Art] GROUND_DRESSED terrain=tiles renderers=" + rends.Length);
        }

        /// <summary>GR-P0-05：把 P1BattlefieldArt.TerrainHeight（边缘抬升）与 P1Terrain.HeightAt（两处高地台地）合并进一张
        /// 连续地形网格：240×184 m，1.0 m 格（240×184 格，88,320 三角形），平滑法线、V4 地表 1:1 世界 UV。
        /// 纯渲染层：不写入任何碰撞体，单位移动/炮弹落点/建筑放置继续只读纯函数 P1Terrain.HeightAt，数值不变。</summary>
        private Mesh BuildP005SmoothTerrain()
        {
            const float cell = 1.0f;
            float x0 = TerrainX0, x1 = TerrainX1, z0 = TerrainZ0, z1 = TerrainZ1;
            int nx = Mathf.RoundToInt((x1 - x0) / cell);
            int nz = Mathf.RoundToInt((z1 - z0) / cell);
            var verts = new Vector3[(nx + 1) * (nz + 1)];
            var uvs = new Vector2[verts.Length];
            for (int iz = 0; iz <= nz; iz++)
            {
                float z = Mathf.Lerp(z0, z1, iz / (float)nz);
                for (int ix = 0; ix <= nx; ix++)
                {
                    float x = Mathf.Lerp(x0, x1, ix / (float)nx);
                    int i = iz * (nx + 1) + ix;
                    verts[i] = new Vector3(x, TerrainHeight(x, z) + P1Terrain.HeightAt(x, z), z);
                    uvs[i] = new Vector2((x - x0) / (x1 - x0), (z - z0) / (z1 - z0));
                }
            }
            var tris = new int[nx * nz * 6];
            int t = 0;
            for (int iz = 0; iz < nz; iz++)
            {
                for (int ix = 0; ix < nx; ix++)
                {
                    int a = iz * (nx + 1) + ix, b = a + 1, c = a + nx + 1, d = c + 1;
                    tris[t++] = a; tris[t++] = c; tris[t++] = b;
                    tris[t++] = b; tris[t++] = c; tris[t++] = d;
                }
            }
            var mesh = new Mesh { name = "TerrainSmooth_P005", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private void BuildCraters()
        {
            // 第五轮回退路径：烘焙 splat 缺失时仍用深色圆盘表示弹坑（有烘焙贴图时弹坑直接画进地表）。
            int n = CraterPoints.GetLength(0);
            for (int i = 0; i < n; i++)
            {
                float r = CraterPoints[i, 2];
                var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                go.name = "Crater_" + i;
                Collider col = go.GetComponent<Collider>();
                if (col != null) Destroy(col);
                go.transform.SetParent(root, false);
                go.transform.position = new Vector3(CraterPoints[i, 0], 0.062f + i * 0.0004f, CraterPoints[i, 1]);
                go.transform.rotation = Quaternion.Euler(0f, Rnd(0f, 360f), 0f);
                go.transform.localScale = new Vector3(r * 2f, 0.012f, r * 2f);
                var mr = go.GetComponent<MeshRenderer>();
                mr.sharedMaterial = matCrater;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
                StatCraters++;
            }
        }

        /// <summary>第六轮：8 层锯齿枝裙 + 锥形树干 + 雪尖的针叶树（逐棵 Hash 变化），落在解析地形高度上。
        /// 第八轮：不再逐层建 GameObject（77 棵 × 11 = 847 个 Renderer），改为把顶点按材质写入 4 个合并批次。</summary>
        private void AddConifer(float x, float z, float h, float yaw, int idx)
        {
            float s = h / 6.8f;
            float y = TerrainHeight(x, z);
            bTrunk.AddMesh(coneMesh, Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.identity, new Vector3(0.17f * s, 0.62f * s, 0.17f * s)));
            float[] ty = { 1.15f, 1.85f, 2.55f, 3.22f, 3.86f, 4.46f, 5.02f, 5.52f };
            float[] tr = { 2.30f, 2.08f, 1.82f, 1.55f, 1.28f, 1.02f, 0.78f, 0.54f };
            float[] th = { 1.35f, 1.25f, 1.18f, 1.12f, 1.06f, 0.98f, 0.90f, 0.80f };
            int seed = 1700 + idx * 37;
            for (int i = 0; i < ty.Length; i++)
            {
                float jr = 0.93f + 0.14f * Hash01(i, 7, seed);
                float ox = (Hash01(i, 11, seed) - 0.5f) * 0.16f * tr[i];
                float oz = (Hash01(i, 13, seed) - 0.5f) * 0.16f * tr[i];
                float tiltX = (Hash01(i, 17, seed) - 0.5f) * 7f;
                float tiltZ = (Hash01(i, 19, seed) - 0.5f) * 7f;
                float tyaw = Hash01(i, 23, seed) * 360f + yaw;
                MeshBatch b = i >= 7 ? bSnow : (i >= 5 ? bFrost : bPine);
                b.AddMesh(tierMesh, Matrix4x4.TRS(new Vector3(x + ox * s, y + ty[i] * s, z + oz * s),
                    Quaternion.Euler(tiltX, tyaw, tiltZ), new Vector3(tr[i] * jr * s, th[i] * s, tr[i] * jr * s)));
            }
            bSnow.AddMesh(coneMesh, Matrix4x4.TRS(new Vector3(x, y + 6.18f * s, z), Quaternion.identity, new Vector3(0.13f * s, 0.148f * s, 0.13f * s)));
            StatTrees++;
        }

        private void BuildTrees()
        {
            Vector4[] layout = TreeLayout;
            // VISUAL-05：优先用 Blender 植被模型（Resources/P1Models/PineTree 与 BroadleafTree，每 6 棵混 1 棵阔叶树）；
            // 缺失时回退旧的 8 层锥形枝裙合并批次。每棵树仍落在解析地形高度上，按原树高比例缩放。
            GameObject pinePrefab = Resources.Load<GameObject>("P1Models/PineTree");
            GameObject leafPrefab = Resources.Load<GameObject>("P1Models/BroadleafTree");
            // VISUAL-08（关 V07-D2）：树 LOD1（低段数分层）/ LOD2（3 片交叉公告板）由 Tools/Blender/build_tree_lods.py 离线生成。
            GameObject pineL1 = Resources.Load<GameObject>("P1Models/PineTree_LOD1"), pineL2 = Resources.Load<GameObject>("P1Models/PineTree_LOD2");
            GameObject leafL1 = Resources.Load<GameObject>("P1Models/BroadleafTree_LOD1"), leafL2 = Resources.Load<GameObject>("P1Models/BroadleafTree_LOD2");
            if (pinePrefab != null)
            {
                treeModelRenderers = 0;
                int lodGroups = 0, lodTris0 = 0, lodTris1 = 0, lodTris2 = 0;
                int[] pineT = new int[3], leafT = new int[3];
                // P0-05：PC/Editor 提高林带 LOD 细节门槛，让常规 RTS 镜头（ortho 20–38）使用完整树冠模型；
                // 移动端保持原 LOD 阈值与投影策略，不扩大移动端开销。
                bool pcDetail = !Application.isMobilePlatform;
                float cut0 = pcDetail ? 0.11f : TreeLodCut0;
                float cut1 = pcDetail ? 0.04f : TreeLodCut1;
                float cut2 = pcDetail ? 0.015f : TreeLodCut2;
                for (int i = 0; i < layout.Length; i++)
                {
                    float x = layout[i].x, z = layout[i].y, h = layout[i].z, yaw = layout[i].w;
                    float y = TerrainHeight(x, z);
                    bool leaf = leafPrefab != null && (i % 6 == 5);
                    GameObject prefab = leaf ? leafPrefab : pinePrefab;
                    // P0-05：逐树色相/明度变异（同一模型不出现完全相同的绿色块），采用 3 套松针绿 + 2 套阔叶绿。
                    Material treeMat = leaf ? ((i % 2 == 0) ? matLeafWarm : matBush)
                                           : (i % 3 == 0 ? matPine : (i % 3 == 1 ? matPineCool : matPineWarm));
                    float s = h / 6.8f;
                    float sH = s * (0.86f + 0.30f * Hash01(i, 31, 901));
                    float sW = s * (0.90f + 0.22f * Hash01(i, 37, 902));
                    // VISUAL-05 修正：FBX 根节点自带 (270,0,0) 轴向旋转（Blender Z-up→Unity Y-up）。
                    // 原先直接给实例写 rotation = Euler(0,yaw,0) 会把这份旋转抹掉导致整棵树横躺；
                    // 改为"外层朝向/缩放包装节点 → 内层 FBX 实例保留 prefab 根旋转"。
                    GameObject go = new GameObject((leaf ? "Broadleaf_" : "Pine_") + i);
                    go.transform.SetParent(root, false);
                    go.transform.position = new Vector3(x, y, z);
                    go.transform.rotation = Quaternion.Euler(0f, yaw + Hash01(i, 29, 900) * 40f, 0f);
                    go.transform.localScale = new Vector3(sW, sH, sW);
                    // VISUAL-06：两相位风摆（只旋转外层包装节点，绕树根 ~1° 摆动；不写日志、不改位置/碰撞/玩法）。
                    // VISUAL-08（V07-D8）：幅度加大到肉眼可辨——松 ampX 1.2→3.0 / ampZ 0.85→2.2；阔叶 1.7→3.6 / 1.2→2.8（约 ±2.5–3.5°）。
                    P1TreeWind wind = go.AddComponent<P1TreeWind>();
                    wind.phase1 = Hash01(i, 41, 903) * 6.2832f;
                    wind.phase2 = Hash01(i, 43, 904) * 6.2832f;
                    wind.freq1 = 0.46f + 0.16f * Hash01(i, 47, 905);
                    wind.freq2 = 1.18f + 0.34f * Hash01(i, 53, 906);
                    wind.ampX = (leaf ? 3.6f : 3.0f) * (0.85f + 0.3f * Hash01(i, 59, 907));
                    wind.ampZ = (leaf ? 2.8f : 2.2f) * (0.85f + 0.3f * Hash01(i, 61, 908));
                    GameObject meshGo = SpawnTreeMesh(prefab, go.transform, "LOD0");
                    GameObject l1Prefab = leaf ? leafL1 : pineL1, l2Prefab = leaf ? leafL2 : pineL2;
                    GameObject l1Go = null, l2Go = null;
                    if (l1Prefab != null && l2Prefab != null)
                    {
                        l1Go = SpawnTreeMesh(l1Prefab, go.transform, "LOD1");
                        l2Go = SpawnTreeMesh(l2Prefab, go.transform, "LOD2");
                    }
                    Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
                    int t0 = 0, t1 = 0, t2 = 0;
                    for (int r = 0; r < rs.Length; r++)
                    {
                        Renderer rd = rs[r];
                        Material[] ms = rd.sharedMaterials;
                        for (int k = 0; k < ms.Length; k++)
                        {
                            string nm = ms[k] != null ? ms[k].name : "";
                            int cut = nm.IndexOf(" (Instance)");
                            if (cut > 0) nm = nm.Substring(0, cut);
                            Material m = null;
                            if (nm == "M_TreeTrunk") m = matTrunk;
                            else if (nm == "M_TreePine" || nm == "M_TreeLeaf") m = treeMat;
                            else if (nm == "M_TreeLeafDark") m = treeMat;
                            else if (nm == "M_TreeSnow") m = treeMat;   // P0-05: 雪帽并入树冠色系（不再出现白蓝色悬浮块）
                            if (m != null) ms[k] = m;
                        }
                        rd.sharedMaterials = ms;
                        string pn = TreeLodChildName(rd.transform, go.transform);
                        // P0-05：PC 上 LOD0 松/阔叶树均投影，形成接地阴影；LOD1/LOD2 与移动端策略保持不投影。
                        rd.shadowCastingMode = (pn != "LOD0" || (!pcDetail && leaf)) ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On;
                        rd.receiveShadows = true;
                        MeshFilter mf = rd.GetComponent<MeshFilter>();
                        int tt = (mf != null && mf.sharedMesh != null && mf.sharedMesh.isReadable) ? mf.sharedMesh.triangles.Length / 3 : 0;
                        if (pn == "LOD1") t1 += tt; else if (pn == "LOD2") t2 += tt; else t0 += tt;
                    }
                    if (l1Go != null && l2Go != null)
                    {
                        LODGroup lg = go.AddComponent<LODGroup>();
                        lg.SetLODs(new UnityEngine.LOD[]
                        {
                            new UnityEngine.LOD(cut0, meshGo.GetComponentsInChildren<Renderer>(true)),
                            new UnityEngine.LOD(cut1, l1Go.GetComponentsInChildren<Renderer>(true)),
                            new UnityEngine.LOD(cut2, l2Go.GetComponentsInChildren<Renderer>(true)),
                        });
                        lg.RecalculateBounds();
                        lodGroups++;
                    }
                    lodTris0 += t0; lodTris1 += t1; lodTris2 += t2;
                    if (!leaf && pineT[0] == 0) { pineT[0] = t0; pineT[1] = t1; pineT[2] = t2; }
                    else if (leaf && leafT[0] == 0) { leafT[0] = t0; leafT[1] = t1; leafT[2] = t2; }
                    treeModelRenderers += rs.Length;
                    StatTrees++;
                }
                Debug.Log("[P1Art] TREES_MODEL trees=" + layout.Length + " pine=" + (leafPrefab != null ? "PineTree+BroadleafTree" : "PineTree") + " renderers=" + treeModelRenderers + " lodGroups=" + lodGroups);
                Debug.Log("[P1Art] TREES_LOD groups=" + lodGroups + " pcDetail=" + (pcDetail ? 1 : 0) + " cut0=" + cut0.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) +
                          " cut1=" + cut1.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) + " cut2=" + cut2.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) +
                          " trisIfAllLod0=" + lodTris0 + " trisIfAllLod1=" + lodTris1 + " trisIfAllLod2=" + lodTris2 +
                          " pineLod01_2=" + pineT[0] + "/" + pineT[1] + "/" + pineT[2] + " leafLod01_2=" + leafT[0] + "/" + leafT[1] + "/" + leafT[2]);
                return;
            }
            tierMesh = BuildTierMesh(1f, 1f, 28);
            bTrunk = new MeshBatch(); bPine = new MeshBatch(); bFrost = new MeshBatch(); bSnow = new MeshBatch();
            for (int i = 0; i < layout.Length; i++)
                AddConifer(layout[i].x, layout[i].y, layout[i].z, layout[i].w, i);
            SpawnBatch("Trees_Trunk", bTrunk, matTrunk);
            SpawnBatch("Trees_Pine", bPine, matPine);
            SpawnBatch("Trees_PineFrost", bFrost, matPineFrost);
            SpawnBatch("Trees_PineSnow", bSnow, matPineSnow);
            Debug.Log("[P1Art] TREES_MERGED trees=" + layout.Length + " renderers=4 prevRenderers=" + (layout.Length * 11));
        }

        private int treeModelRenderers;
        private int windBatchExcluded;
        public int StatTreeModelRenderers { get { return treeModelRenderers; } }
        public int StatWindExcludedRenderers { get { return windBatchExcluded; } }

        // VISUAL-09（V08-D2 裁定落地）：下调树 LOD 屏幕相对高度阈值，让常规对局视野（游戏内相机默认 orthoSize=20，缩放范围 9–38）就实际触发 LOD1、拉远到 ortho≈45 触发 LOD2。
        // Unity 的屏幕相对高度 ≈ 树世界高度 worldH / (2·ortho)（worldH = LODGroup.size×|lossyScale.y|，实测 77 棵为 6.36–12.87 m，mean 9.62 m；lodBias=1.0）。
        // 「ortho↔阈值」对应关系（worldH 门槛 = cut × 2·ortho）：
        //   LOD0→LOD1（cut0=0.24）：世界高 ≤ 0.48×ortho 的树切 LOD1 —— ortho 20（默认）起 worldH≤9.6 m 的约半数树切 LOD1；
        //     ortho 24（广角）worldH≤11.52 m 的绝大部分树为 LOD1，只剩最高的十几棵仍 LOD0；ortho ≥ 26.8 全部 77 棵到 LOD1（或更低）。
        //   LOD1→LOD2（cut1=0.14）：worldH ≤ 0.28×ortho 的树切 LOD2 —— ortho 24 起仅 2 棵最矮的（≤6.72 m）先到 LOD2，ortho 36 约半数，ortho ≥ 46 几乎全部 LOD2。
        //   cull（cut2=0.03）：worldH ≤ 0.06×ortho 才剔除 —— ortho ≥ 106 起才会发生（对局内 ortho ≤ 38 永不剔除；远景探针 ortho 100 仍不剔除）。
        // 实测定稿依据见 Docs/VISUAL09_Report.md（LOD_PROBE：natural vs ForceLOD(0/1/2) 像素差表）。
        public const float TreeLodCut0 = 0.24f;
        public const float TreeLodCut1 = 0.14f;
        public const float TreeLodCut2 = 0.03f;

        /// <summary>VISUAL-08：取 renderer 所属的 LOD 子树名（LOD0/LOD1/LOD2，即包装节点 go 的直接子节点名；FBX 内部可能再嵌套节点）。</summary>
        public static string TreeLodChildName(Transform t, Transform wrapper)
        {
            while (t != null && t.parent != wrapper) t = t.parent;
            return t != null ? t.name : "";
        }

        /// <summary>VISUAL-08：LOD0/LOD1/LOD2 子树节点实例化（保留 FBX 根旋转；名称用于阴影/三角统计区分）。</summary>
        private static GameObject SpawnTreeMesh(GameObject prefab, Transform parent, string nm)
        {
            GameObject g = Instantiate(prefab, parent);
            g.name = nm;
            g.transform.localPosition = Vector3.zero;
            g.transform.localRotation = prefab.transform.localRotation;
            g.transform.localScale = Vector3.one;
            return g;
        }

        // ---- VISUAL-08：战场散落物（Blender 程序化原创：沙袋垛 / 弹药箱堆 / 油桶群）布点：蓝方基地、前线、红方基地 ----
        // kind: 0 沙袋垛 / 1 弹药箱堆 / 2 油桶群；x, z, yaw(度)。全部在可玩区内平地（TerrainHeight=0），无碰撞体、不改掩体/寻路。
        public static readonly float[,] FieldPropSpots =
        {
            { 0, 27.0f, 54.5f, 20f }, { 1, 25.6f, 57.4f, 12f }, { 2, 29.3f, 57.2f, 0f },
            { 0, 56.5f, 29.0f, 35f }, { 1, 58.8f, 30.4f, -8f }, { 2, 54.6f, 31.0f, 30f },
            { 0, 91.0f, 63.2f, 100f }, { 1, 86.2f, 53.2f, -18f }, { 2, 88.4f, 62.8f, 60f },
        };

        private void BuildFieldProps()
        {
            GameObject[] pf =
            {
                Resources.Load<GameObject>("P1Models/FieldProps/SandbagWall"),
                Resources.Load<GameObject>("P1Models/FieldProps/AmmoCrateStack"),
                Resources.Load<GameObject>("P1Models/FieldProps/FuelDrumCluster"),
            };
            if (pf[0] == null || pf[1] == null || pf[2] == null)
            {
                Debug.LogWarning("[P1Art] FIELD_PROPS missing prefab -> skip");
                return;
            }
            int placed = 0, tris = 0, matsMapped = 0;
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < FieldPropSpots.GetLength(0); i++)
            {
                int kind = (int)FieldPropSpots[i, 0];
                float x = FieldPropSpots[i, 1], z = FieldPropSpots[i, 2], yaw = FieldPropSpots[i, 3];
                float y = TerrainHeight(x, z);
                GameObject go = new GameObject("FldProp_" + kind + "_" + i);
                go.transform.SetParent(root, false);
                go.transform.position = new Vector3(x, y, z);
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                GameObject mg = Instantiate(pf[kind], go.transform);
                mg.name = "Mesh";
                mg.transform.localPosition = Vector3.zero;
                mg.transform.localRotation = pf[kind].transform.localRotation;
                mg.transform.localScale = Vector3.one;
                Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
                for (int r = 0; r < rs.Length; r++)
                {
                    Renderer rd = rs[r];
                    Material[] ms = rd.sharedMaterials;
                    for (int k = 0; k < ms.Length; k++)
                    {
                        string nm = ms[k] != null ? ms[k].name : "";
                        int cut = nm.IndexOf(" (Instance)");
                        if (cut > 0) nm = nm.Substring(0, cut);
                        if (!nm.StartsWith("M_FldProp")) continue;
                        Material m = Resources.Load<Material>("P1Models/Materials/" + nm);
                        if (m != null) { ms[k] = m; matsMapped++; }
                    }
                    rd.sharedMaterials = ms;
                    rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                    rd.receiveShadows = true;
                    MeshFilter mf = rd.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null && mf.sharedMesh.isReadable) tris += mf.sharedMesh.triangles.Length / 3;
                }
                placed++;
                sb.Append(kind).Append('@').Append(x.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(z.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)).Append(' ');
            }
            fieldPropsPlaced = placed;
            Debug.Log("[P1Art] FIELD_PROPS placed=" + placed + " tris=" + tris + " matsMapped=" + matsMapped + " " + sb);
        }
        private int fieldPropsPlaced;
        public int StatFieldProps { get { return fieldPropsPlaced; } }

// ------------------------------------------------------------------ 残破石屋（第八轮：砌块石墙 + 窗洞木过梁 + 屋架）
        private void BuildRuins()
        {
            bStoneA = new MeshBatch(); bStoneB = new MeshBatch(); bWood = new MeshBatch();
            AddRuin("RuinWest", new Vector3(-15f, 0f, 29f), 14f, 9f, 12f, 3.8f, true, 101);
            AddRuin("RuinEast", new Vector3(135f, 0f, 55f), 16f, 10f, -18f, 4.2f, false, 202);
            AddRuin("RuinNorth", new Vector3(42f, 0f, 97f), 13f, 9f, 6f, 3.6f, true, 303);
            AddRuin("RuinSouth", new Vector3(84f, 0f, -17f), 12f, 8f, -8f, 3.4f, false, 404);
            SpawnBatch("Ruins_Stone", bStoneA, matStone);
            SpawnBatch("Ruins_StoneDark", bStoneB, matStoneDark);
            SpawnBatch("Ruins_Wood", bWood, matWood);
        }

        /// <summary>把一段墙（a→b，墙高 height、厚 thickness）以 0.40 m 一层、0.58–1.02 m 一错缝的砌块写入石料批次；
        /// openings 为墙段参数坐标下的洞口 (s0, s1, yMin, yMax)，ragged 为顶层缺块比例（断墙锯齿轮廓）。</summary>
        private void EmitMasonry(Matrix4x4 rm, Vector3 a, Vector3 b, float height, float thickness, int seed, Vector4[] openings, float ragged)
        {
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.3f || height < 0.1f) return;
            Vector3 dir = d / len;
            Quaternion q = rm.rotation * Quaternion.LookRotation(dir, Vector3.up);
            const float courseH = 0.40f;
            int courses = Mathf.CeilToInt(height / courseH);
            var segs = new List<Vector2>(2);
            var tmp = new List<Vector2>(2);
            for (int c = 0; c < courses; c++)
            {
                float y0 = c * courseH;
                float ch = Mathf.Min(courseH, height - y0);
                if (ch < 0.09f) break;
                float bh = ch - 0.02f;
                float stagger = ((c & 1) == 0 ? 0.02f : 0.31f) + ((c % 3) * 0.12f);
                float s = -stagger;
                int bi = 0;
                while (s < len - 0.02f)
                {
                    float bl = 0.58f + 0.44f * Hash01(bi, c, seed);
                    float s0 = Mathf.Max(s, 0f), s1 = Mathf.Min(s + bl, len);
                    s += bl; bi++;
                    if (s1 - s0 < 0.08f) continue;
                    if (ragged > 0f && y0 + ch >= height - 0.01f && Hash01(bi, c + 91, seed) < ragged) continue;
                    segs.Add(new Vector2(s0, s1));
                    if (openings != null)
                    {
                        for (int oi = 0; oi < openings.Length; oi++)
                        {
                            Vector4 o = openings[oi];
                            if (o.z >= y0 + ch || o.w <= y0) continue;
                            tmp.Clear();
                            for (int k = 0; k < segs.Count; k++)
                            {
                                Vector2 sg = segs[k];
                                if (o.y <= sg.x || o.x >= sg.y) { tmp.Add(sg); continue; }
                                if (o.x > sg.x) tmp.Add(new Vector2(sg.x, o.x));
                                if (o.y < sg.y) tmp.Add(new Vector2(o.y, sg.y));
                            }
                            segs.Clear();
                            for (int k = 0; k < tmp.Count; k++) if (tmp[k].y - tmp[k].x > 0.07f) segs.Add(tmp[k]);
                        }
                    }
                    for (int k = 0; k < segs.Count; k++)
                    {
                        Vector2 sg = segs[k];
                        bool dark = Hash01(bi, c * 7 + 3, seed + 5) < 0.30f;
                        float th = thickness + (Hash01(bi, c + 17, seed) - 0.5f) * 0.07f;
                        Vector3 lp = a + dir * ((sg.x + sg.y) * 0.5f) + Vector3.up * (y0 + ch * 0.5f);
                        (dark ? bStoneB : bStoneA).AddBox(rm.MultiplyPoint3x4(lp), q, new Vector3(th, bh, sg.y - sg.x - 0.02f));
                    }
                    segs.Clear();
                }
            }
        }

        private void EmitStoneLoose(Matrix4x4 rm, Vector3 localCenter, Vector3 localEuler, Vector3 size, bool dark)
        {
            Quaternion q = rm.rotation * Quaternion.Euler(localEuler);
            (dark ? bStoneB : bStoneA).AddBox(rm.MultiplyPoint3x4(localCenter), q, size);
        }

        private void EmitWood(Matrix4x4 rm, Vector3 localCenter, Vector3 localEuler, Vector3 size)
        {
            Quaternion q = rm.rotation * Quaternion.Euler(localEuler);
            bWood.AddBox(rm.MultiplyPoint3x4(localCenter), q, size);
        }

        /// <summary>残破石屋：四面砌块石墙 + 门洞 + 窗洞木过梁 + 残缺屋架 + 碎砖堆（全部在可玩区之外，仅装饰、无碰撞体）。</summary>
        private void AddRuin(string name, Vector3 center, float w, float d, float yaw, float h, bool hasDoor, int seed)
        {
            center.y = TerrainHeight(center.x, center.z) - 0.25f;
            Matrix4x4 rm = Matrix4x4.TRS(center, Quaternion.Euler(0f, yaw, 0f), Vector3.one);
            float hw = w * 0.5f, hd = d * 0.5f;
            const float wallT = 0.46f;
            // 前墙（z = -hd）：门洞 + 门楣木梁
            if (hasDoor)
            {
                float door = 1.6f;
                EmitMasonry(rm, new Vector3(-hw, 0f, -hd), new Vector3(-door * 0.5f, 0f, -hd), h, wallT, seed + 1, null, 0.12f);
                EmitMasonry(rm, new Vector3(door * 0.5f, 0f, -hd), new Vector3(hw, 0f, -hd), h * 0.82f, wallT, seed + 2, null, 0.22f);
                EmitMasonry(rm, new Vector3(-door * 0.5f, 0f, -hd), new Vector3(door * 0.5f, 0f, -hd), h * 0.30f, wallT, seed + 3, null, 0f);
                EmitWood(rm, new Vector3(0f, h * 0.30f + 0.09f, -hd), Vector3.zero, new Vector3(door + 0.55f, 0.18f, wallT + 0.08f));
            }
            else
            {
                EmitMasonry(rm, new Vector3(-hw, 0f, -hd), new Vector3(-hw * 0.15f, 0f, -hd), h, wallT, seed + 1, null, 0.12f);
                EmitMasonry(rm, new Vector3(-hw * 0.15f, 0f, -hd), new Vector3(hw * 0.45f, 0f, -hd), h * 0.55f, wallT, seed + 2, null, 0.18f);
                EmitMasonry(rm, new Vector3(hw * 0.45f, 0f, -hd), new Vector3(hw, 0f, -hd), h * 0.86f, wallT, seed + 3, null, 0.2f);
            }
            // 后墙（z = +hd）：中段开窗洞 + 窗楣木梁
            {
                Vector3 ba = new Vector3(-hw * 0.2f, 0f, hd), bb = new Vector3(hw * 0.5f, 0f, hd);
                float segLen = (bb - ba).magnitude;
                const float winW = 1.1f;
                float ws = segLen * 0.42f - winW * 0.5f + 0.3f;
                if (ws + winW > segLen) ws = Mathf.Max(0.3f, segLen - winW - 0.3f);
                Vector4[] win = { new Vector4(ws, ws + winW, 1.10f, 2.35f) };
                EmitMasonry(rm, ba, bb, h * 0.92f, wallT, seed + 4, win, 0.10f);
                EmitWood(rm, new Vector3(-hw * 0.2f + ws + winW * 0.5f, 2.35f + 0.09f, hd), Vector3.zero, new Vector3(winW + 0.55f, 0.18f, wallT + 0.08f));
            }
            EmitMasonry(rm, new Vector3(-hw, 0f, hd), new Vector3(-hw * 0.2f, 0f, hd), h * 0.72f, wallT, seed + 5, null, 0.22f);
            EmitMasonry(rm, new Vector3(hw * 0.5f, 0f, hd), new Vector3(hw, 0f, hd), h * 0.48f, wallT, seed + 6, null, 0.28f);
            // 左墙（x = -hw）
            EmitMasonry(rm, new Vector3(-hw, 0f, -hd), new Vector3(-hw, 0f, -hd * 0.1f), h * 0.95f, wallT, seed + 7, null, 0.10f);
            EmitMasonry(rm, new Vector3(-hw, 0f, -hd * 0.1f), new Vector3(-hw, 0f, hd * 0.55f), h * 0.42f, wallT, seed + 8, null, 0.25f);
            EmitMasonry(rm, new Vector3(-hw, 0f, hd * 0.55f), new Vector3(-hw, 0f, hd), h * 0.80f, wallT, seed + 9, null, 0.2f);
            // 右墙（x = +hw）：长段带窗洞
            {
                Vector3 ra = new Vector3(hw, 0f, -hd), rb = new Vector3(hw, 0f, hd * 0.15f);
                float rl = (rb - ra).magnitude;
                Vector4[] rwin = null;
                if (rl > 5f)
                {
                    float rs = rl * 0.45f;
                    rwin = new[] { new Vector4(rs, rs + 1.1f, 1.10f, 2.30f) };
                    EmitWood(rm, new Vector3(hw, 2.30f + 0.09f, -hd + rs + 0.55f), new Vector3(0f, 90f, 0f), new Vector3(1.1f + 0.55f, 0.18f, wallT + 0.08f));
                }
                EmitMasonry(rm, ra, rb, h * 0.60f, wallT, seed + 10, rwin, 0.14f);
            }
            EmitMasonry(rm, new Vector3(hw, 0f, hd * 0.15f), new Vector3(hw, 0f, hd), h * 0.88f, wallT, seed + 11, null, 0.2f);
            // 内部残墙（深色石料）
            EmitMasonry(rm, new Vector3(-hw * 0.1f, 0f, -hd), new Vector3(-hw * 0.1f, 0f, -hd * 0.15f), h * 0.6f, 0.36f, seed + 12, null, 0.22f);
            // 残缺屋架：脊檩 + 斜椽（椽子上端搭在脊檩、下端落在侧墙顶；部分缺失）
            float ridgeY = h * 0.86f + 0.90f;
            EmitWood(rm, new Vector3(-hw * 0.15f, ridgeY, 0f), new Vector3(0f, 0f, 3f), new Vector3(w * 0.62f, 0.17f, 0.17f));
            // 山墙端立柱（残存的两根短木柱支撑脊檩）
            EmitWood(rm, new Vector3(-hw * 0.15f - w * 0.29f, ridgeY - 0.32f, 0f), new Vector3(0f, 0f, 1.5f), new Vector3(0.16f, 0.72f, 0.16f));
            if (hasDoor) EmitWood(rm, new Vector3(-hw * 0.15f + w * 0.29f, ridgeY - 0.32f, 0f), new Vector3(0f, 0f, -1.5f), new Vector3(0.16f, 0.72f, 0.16f));
            float drop = ridgeY - h * 0.80f;
            float rafAng = Mathf.Atan2(drop, hd) * Mathf.Rad2Deg;
            float rafLen = Mathf.Sqrt(hd * hd + drop * drop) * 1.04f;
            float rafY = ridgeY - drop * 0.5f;
            for (int i = 0; i < 4; i++)
            {
                float rx = -hw * 0.42f + i * (w * 0.78f / 3f) + Rnd(-0.12f, 0.12f);
                float tilt = rafAng + Rnd(-2.5f, 2.5f);
                EmitWood(rm, new Vector3(rx, rafY, -hd * 0.5f), new Vector3(-tilt, 0f, 0f), new Vector3(0.13f, 0.14f, rafLen));
                if (i != 1) EmitWood(rm, new Vector3(rx, rafY, hd * 0.5f), new Vector3(tilt, 0f, 0f), new Vector3(0.13f, 0.14f, rafLen));
            }
            // 门口与墙脚碎砖堆（P0-05：扩展为四边不规则散落 + 2 根塌落木梁，打破只有正面一堆的重复感；独立随机种子，不影响既有全局 rng 序列）
            for (int i = 0; i < 8; i++)
            {
                Vector3 lp = new Vector3(-hw + Rnd(-1.2f, w * 0.5f), 0.1f + Rnd(0f, 0.3f), -hd - 0.5f - Rnd(0f, 1.4f));
                EmitStoneLoose(rm, lp, new Vector3(Rnd(-10f, 10f), Rnd(0f, 180f), Rnd(-8f, 8f)),
                    new Vector3(Rnd(0.45f, 0.95f), Rnd(0.2f, 0.38f), Rnd(0.4f, 0.8f)), Hash01(i, 5, seed) < 0.6f);
            }
            var extraRng = new System.Random(seed * 7919 + 13);
            for (int i = 0; i < 10; i++)
            {
                // 沿残墙外圈 1.2~2.6 m 环状散落，大小/朝向/明暗随机
                float ang = (float)(extraRng.NextDouble() * System.Math.PI * 2.0);
                float rad = 1.0f + (float)extraRng.NextDouble() * 1.7f;
                float ex = Mathf.Cos(ang) * (hw + rad);
                float ez = Mathf.Sin(ang) * (hd + rad * 0.8f);
                float ey = 0.12f + (float)extraRng.NextDouble() * 0.30f;
                float s = 0.35f + (float)extraRng.NextDouble() * 0.55f;
                EmitStoneLoose(rm, new Vector3(ex, ey, ez),
                    new Vector3(-12f + (float)extraRng.NextDouble() * 24f, (float)extraRng.NextDouble() * 180f, -10f + (float)extraRng.NextDouble() * 20f),
                    new Vector3(s, 0.18f + (float)extraRng.NextDouble() * 0.22f, s * (0.7f + (float)extraRng.NextDouble() * 0.6f)),
                    extraRng.NextDouble() < 0.55);
            }
            for (int i = 0; i < 2; i++)
            {
                float bx = -hw * 0.55f + (float)extraRng.NextDouble() * w * 0.9f;
                float bz = (i == 0 ? -hd : hd) + (i == 0 ? -0.9f : 0.8f) * (float)(extraRng.NextDouble() * 0.7 + 0.6);
                EmitWood(rm, new Vector3(bx, 0.18f, bz),
                    new Vector3((float)(extraRng.NextDouble() - 0.5) * 10f, (float)extraRng.NextDouble() * 170f, (float)(extraRng.NextDouble() - 0.5) * 12f),
                    new Vector3(0.16f, 0.16f, 1.5f + (float)extraRng.NextDouble() * 1.2f));
            }
            StatRuins++;
        }

        /// <summary>边缘岩石位置（第九轮提为静态表：灌木/杂物避让用）。</summary>
        public static readonly float[,] RockPts = { { 6f, 86f }, { 22f, 84f }, { 37f, 87f }, { 58f, 85f }, { 73f, 88f }, { 96f, 84f }, { 112f, 87f },
                             { 9f, -6f }, { 28f, -8f }, { 47f, -5f }, { 66f, -9f }, { 90f, -6f }, { 110f, -8f },
                             { -6f, 12f }, { -9f, 47f }, { -5f, 64f }, { 126f, 18f }, { 129f, 41f }, { 125f, 69f } };

        private void BuildRocks()
        {
            // 边缘岩石（可玩区外 1..3 m 的过渡带），石堆打破直线边界。
            float[,] pts = RockPts;
            for (int i = 0; i < pts.GetLength(0); i++)
            {
                float sx = Rnd(1.2f, 2.6f), sy = Rnd(0.7f, 1.5f), sz = Rnd(1.2f, 2.4f);
                float gy = TerrainHeight(pts[i, 0], pts[i, 1]);
                Box("Rock", matRock, new Vector3(pts[i, 0], gy + sy * 0.35f, pts[i, 1]), new Vector3(Rnd(-12f, 12f), Rnd(0f, 180f), Rnd(-10f, 10f)), new Vector3(sx, sy, sz));
                StatRocks++;
            }
        }

        private void BuildHills()
        {
            // 第五轮回退路径（烘焙地形缺失时）：低多边形球体压扁后放在地平线外，给战场一个封闭的山谷轮廓。
            Vector3[] pos =
            {
                new Vector3(60f, -6f, -78f), new Vector3(60f, -8f, 158f), new Vector3(-62f, -6f, 40f), new Vector3(182f, -7f, 40f),
                new Vector3(-20f, -10f, 128f), new Vector3(142f, -10f, 132f)
            };
            Vector3[] sc =
            {
                new Vector3(150f, 26f, 46f), new Vector3(160f, 30f, 50f), new Vector3(48f, 24f, 130f), new Vector3(52f, 26f, 135f),
                new Vector3(70f, 22f, 60f), new Vector3(74f, 24f, 62f)
            };
            for (int i = 0; i < pos.Length; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = "Hill_" + i;
                Collider c = go.GetComponent<Collider>();
                if (c != null) Destroy(c);
                go.transform.SetParent(root, false);
                go.transform.position = pos[i];
                go.transform.rotation = Quaternion.Euler(0f, Rnd(0f, 360f), 0f);
                go.transform.localScale = sc[i];
                var mr = go.GetComponent<MeshRenderer>();
                mr.sharedMaterial = matSnow;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

// ------------------------------------------------------------------ 第九轮：战场细部（草丛 / 灌木 / 杂物）+ 大气雾
        // 纯视觉、无碰撞：草丛只在可玩区内地表（≤0.40 m 高，避开土路/弹坑/掩体），灌木/木箱/木桶/原木堆/干草垛全部在可玩区之外。
        private static readonly Vector2[] MainRoadPts =
        {
            new Vector2(57f, -24f), new Vector2(61f, 4f), new Vector2(59f, 20f), new Vector2(60f, 40f),
            new Vector2(61f, 58f), new Vector2(63f, 76f), new Vector2(60f, 104f)
        };
        private static readonly Vector2[] CrossRoadPts =
        {
            new Vector2(-24f, 41f), new Vector2(10f, 42f), new Vector2(34f, 40f), new Vector2(60f, 40f),
            new Vector2(86f, 41f), new Vector2(112f, 40f), new Vector2(144f, 42f)
        };
        private static readonly Color FogColor = new Color(0.66f, 0.72f, 0.76f);

        private static float DistToPolyline(float x, float z, Vector2[] pts)
        {
            float best = 1e9f;
            Vector2 p = new Vector2(x, z);
            for (int i = 0; i < pts.Length - 1; i++)
            {
                Vector2 a = pts[i], b = pts[i + 1];
                Vector2 ab = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                float d = Vector2.Distance(p, a + ab * t);
                if (d < best) best = d;
            }
            return best;
        }

        private static bool NearCrater(float x, float z, float extra)
        {
            int n = CraterPoints.GetLength(0);
            for (int i = 0; i < n; i++)
            {
                float dx = x - CraterPoints[i, 0], dz = z - CraterPoints[i, 1];
                float rr = CraterPoints[i, 2] + extra;
                if (dx * dx + dz * dz < rr * rr) return true;
            }
            return false;
        }

        private static bool NearCover(float x, float z, float extra)
        {
            for (int i = 0; i < CoverSpots.Length; i++)
            {
                float dx = x - CoverSpots[i].x, dz = z - CoverSpots[i].y;
                float rr = CoverSpots[i].z + extra;
                if (dx * dx + dz * dz < rr * rr) return true;
            }
            return false;
        }

        private static bool NearRuin(float x, float z, float extra)
        {
            for (int i = 0; i < RuinRects.Length; i++)
            {
                Vector4 q = RuinRects[i];
                // 残屋带偏航角（12°/-18°/6°/-8°），用外接半径做保守排斥。
                float rad = Mathf.Sqrt(q.z * q.z + q.w * q.w) + extra;
                float dx = x - q.x, dz = z - q.y;
                if (dx * dx + dz * dz < rad * rad) return true;
            }
            return false;
        }

        /// <summary>低面数团块（UV 球 + 径向噪声抖动），灌木与干草垛复用。</summary>
        private static Mesh BuildBlobMesh(int seg, int rings, int seed)
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            for (int r = 0; r <= rings; r++)
            {
                float phi = Mathf.PI * r / rings;
                for (int s = 0; s <= seg; s++)
                {
                    float th = 2f * Mathf.PI * s / seg;
                    float j = 0.76f + 0.42f * Hash01(s, r, seed);
                    v.Add(new Vector3(Mathf.Sin(phi) * Mathf.Cos(th) * j, Mathf.Cos(phi) * j, Mathf.Sin(phi) * Mathf.Sin(th) * j));
                }
            }
            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s < seg; s++)
                {
                    int a = r * (seg + 1) + s, b = a + 1, c = a + seg + 1, d = c + 1;
                    t.Add(a); t.Add(b); t.Add(c);
                    t.Add(b); t.Add(d); t.Add(c);
                }
            }
            var m = new Mesh { name = "ArtBlob" };
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.RecalculateNormals();
            // 保证法线朝外：首顶点法线与径向位置反向时翻转绕序。
            if (Vector3.Dot(m.normals[0], v[0]) < 0f)
            {
                for (int i = 0; i < t.Count; i += 3) { int tmp = t[i]; t[i] = t[i + 1]; t[i + 1] = tmp; }
                m.SetTriangles(t, 0);
                m.RecalculateNormals();
            }
            m.RecalculateBounds();
            return m;
        }

        /// <summary>单位圆柱（半径 radius、高 height，底面 y=0，12 段），木桶与原木复用。</summary>
        private static Mesh BuildCylinderMesh(float radius, float height, int seg)
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            for (int i = 0; i <= seg; i++)
            {
                float a = i / (float)seg * Mathf.PI * 2f;
                float cx = Mathf.Cos(a) * radius, cz = Mathf.Sin(a) * radius;
                v.Add(new Vector3(cx, 0f, cz)); v.Add(new Vector3(cx, height, cz));
            }
            for (int i = 0; i < seg; i++)
            {
                int a0 = i * 2, a1 = a0 + 1, b0 = a0 + 2, b1 = a0 + 3;
                t.Add(a0); t.Add(a1); t.Add(b0);
                t.Add(b0); t.Add(a1); t.Add(b1);
            }
            int topC = v.Count; v.Add(new Vector3(0f, height, 0f));
            int botC = v.Count; v.Add(new Vector3(0f, 0f, 0f));
            for (int i = 0; i < seg; i++)
            {
                int a0 = i * 2, b0 = ((i + 1) % seg) * 2;
                t.Add(topC); t.Add(a0 + 1); t.Add(b0 + 1);
                t.Add(botC); t.Add(b0); t.Add(a0);
            }
            var m = new Mesh { name = "ArtCyl" };
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        /// <summary>双面草叶三角（法线朝上，与地表受光一致，不投影）。</summary>
        private static void AddBlade(MeshBatch b, Vector3 p0, Vector3 p1, Vector3 p2)
        {
            int i = b.v.Count;
            b.v.Add(p0); b.v.Add(p1); b.v.Add(p2);
            b.n.Add(Vector3.up); b.n.Add(Vector3.up); b.n.Add(Vector3.up);
            b.uv.Add(new Vector2(0.5f, 0f)); b.uv.Add(new Vector2(0f, 1f)); b.uv.Add(new Vector2(1f, 1f));
            b.t.Add(i); b.t.Add(i + 1); b.t.Add(i + 2);
            b.t.Add(i); b.t.Add(i + 2); b.t.Add(i + 1);
        }

        private void AddTuft(float x, float z, float h, float spread, int seed, bool dry)
        {
            MeshBatch b = dry ? bTuftDry : bTuftGreen;
            float y = TerrainHeight(x, z);
            const int blades = 4;
            for (int i = 0; i < blades; i++)
            {
                float a = Hash01(i, 1, seed) * Mathf.PI * 2f;
                float r0 = Hash01(i, 2, seed) * spread * 0.5f;
                Vector3 bp = new Vector3(x + Mathf.Cos(a) * r0, y + 0.012f, z + Mathf.Sin(a) * r0);
                Vector3 side = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
                float w = 0.018f + 0.022f * Hash01(i, 3, seed);
                float hh = h * (0.60f + 0.55f * Hash01(i, 4, seed));
                Vector3 lean = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (spread * 0.50f * Hash01(i, 5, seed));
                Vector3 tip = bp + lean + Vector3.up * hh;
                AddBlade(b, bp - side * w, bp + side * w, tip);
            }
        }

        private bool Occupied(float x, float z, float r)
        {
            for (int i = 0; i < clutterOccupied.Count; i++)
            {
                Vector3 o = clutterOccupied[i];
                float dx = x - o.x, dz = z - o.y;
                float rr = r + o.z;
                if (dx * dx + dz * dz < rr * rr) return true;
            }
            return false;
        }

        private void AddBush(float x, float z, float radius, float height, int seed, bool frost)
        {
            MeshBatch b = frost ? bBushFrost : bBush;
            float y = TerrainHeight(x, z);
            for (int i = 0; i < 5; i++)
            {
                float ang = Hash01(i, 1, seed) * Mathf.PI * 2f + i * 1.26f;
                float off = i == 0 ? 0f : radius * (0.45f + 0.35f * Hash01(i, 2, seed));
                float rr = i == 0 ? radius : radius * (0.42f + 0.22f * Hash01(i, 3, seed));
                float sx = rr * (0.90f + 0.25f * Hash01(i, 4, seed));
                float sy = (i == 0 ? height : height * 0.66f) * (0.55f + 0.15f * Hash01(i, 5, seed));
                float sz = rr * (0.90f + 0.25f * Hash01(i, 6, seed));
                Vector3 p = new Vector3(x + Mathf.Cos(ang) * off, y + sy * 0.40f, z + Mathf.Sin(ang) * off);
                b.AddMesh(bushMesh, Matrix4x4.TRS(p, Quaternion.Euler(0f, Hash01(i, 7, seed) * 360f, 0f), new Vector3(sx, sy, sz)));
            }
            StatBushes++;
        }

        private void AddCrate(float x, float z, Vector3 size, float yaw, float lift = 0f)
        {
            float y = TerrainHeight(x, z);
            bPropsWood.AddBox(new Vector3(x, y + lift + size.y * 0.5f, z), Quaternion.Euler(0f, yaw, 0f), size);
            StatProps++;
        }

        private void AddBarrel(float x, float z, float r, float h)
        {
            float y = TerrainHeight(x, z);
            bPropsWood.AddMesh(cylMesh, Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.identity, new Vector3(r, h, r)));
            StatProps++;
        }

        private void AddHaystack(float x, float z, float r, float h, int seed)
        {
            float y = TerrainHeight(x, z);
            bPropsHay.AddMesh(bushMesh, Matrix4x4.TRS(new Vector3(x, y + h * 0.36f, z), Quaternion.Euler(0f, Hash01(1, 1, seed) * 360f, 0f), new Vector3(r, h * 0.60f, r)));
            bPropsHay.AddMesh(bushMesh, Matrix4x4.TRS(new Vector3(x + r * 0.08f, y + h * 0.86f, z - r * 0.05f), Quaternion.Euler(0f, 47f, 0f), new Vector3(r * 0.62f, h * 0.42f, r * 0.62f)));
            StatProps++;
        }

        /// <summary>原木堆：下 3 根 + 中 2 根 + 上 1 根沿 yaw 方向平躺叠放。</summary>
        private void AddLogPile(float x, float z, float yaw, int seed)
        {
            float y = TerrainHeight(x, z);
            Quaternion baseRot = Quaternion.Euler(0f, yaw, 0f);
            Quaternion q = baseRot * Quaternion.Euler(0f, 0f, 90f);
            Vector3 axis = q * Vector3.up;
            for (int row = 0; row < 3; row++)
            {
                int cnt = 3 - row;
                for (int i = 0; i < cnt; i++)
                {
                    float side = (i - (cnt - 1) * 0.5f) * 0.36f;
                    float len = 2.1f + 0.5f * Hash01(i, row, seed);
                    Vector3 lp = baseRot * new Vector3(0f, 0.17f + row * 0.30f, side);
                    Vector3 pos = new Vector3(x + lp.x, y + lp.y, z + lp.z) - axis * (len * 0.5f);
                    bPropsWood.AddMesh(cylMesh, Matrix4x4.TRS(pos, q, new Vector3(0.18f, len, 0.18f)));
                }
            }
            StatProps++;
        }

        private void BuildClutter()
        {
            bushMesh = BuildBlobMesh(8, 5, 41);
            cylMesh = BuildCylinderMesh(1f, 1f, 12);
            bBush = new MeshBatch(); bBushFrost = new MeshBatch();
            bTuftGreen = new MeshBatch(); bTuftDry = new MeshBatch();
            bPropsWood = new MeshBatch(); bPropsHay = new MeshBatch();
            clutterOccupied.Clear();
            GrassTuftPts.Clear();

            // 1) 草丛：GR-P0-05 停用纯色三角卡草丛（远/近景呈硬边“纸片三角”，拉低画面）；细碎草叶改由 P1EnvArt 的带贴图草丛承担。
            var r = new System.Random(20261224);
            int tries = 0;
            int tuftTarget = 0;
            while (StatTufts < tuftTarget && tries < 80000)
            {
                tries++;
                float x = -2f + (float)r.NextDouble() * 128f;
                float z = -4f + (float)r.NextDouble() * 92f;
                float mask = Fbm(x * 0.085f + 5f, z * 0.085f + 3f, 71u, 3);
                if (mask < 0.50f && r.NextDouble() > 0.10) continue;
                if (DistToPolyline(x, z, MainRoadPts) < 2.9f) continue;
                if (DistToPolyline(x, z, CrossRoadPts) < 2.0f) continue;
                if (NearCrater(x, z, 0.4f) || NearCover(x, z, 0.7f) || NearRuin(x, z, 0.5f)) continue;
                float h = 0.13f + (float)r.NextDouble() * 0.14f;
                bool dry = Fbm(x * 0.06f + 21f, z * 0.06f + 11f, 83u, 2) > 0.55f;
                AddTuft(x, z, h, 0.14f + (float)r.NextDouble() * 0.08f, StatTufts * 13 + 7, dry);
                GrassTuftPts.Add(new Vector3(x, 0f, z));
                StatTufts++;
            }

            // 占位表：岩石 → 道具 → 灌木逐层避让。
            for (int i = 0; i < RockPts.GetLength(0); i++)
                clutterOccupied.Add(new Vector3(RockPts[i, 0], RockPts[i, 1], 2.3f));

            // 2) 杂物：残屋旁木箱/木桶、林带边原木堆、田边干草垛（全部在可玩区外）。
            float[,] ruinProps = { { -13.2f, 23.0f }, { 40.2f, 91.0f }, { 83.2f, -10.2f }, { 132.4f, 48.0f } };
            for (int i = 0; i < ruinProps.GetLength(0); i++)
            {
                float px = ruinProps[i, 0], pz = ruinProps[i, 1];
                if (Occupied(px, pz, 1.0f)) continue;
                clutterOccupied.Add(new Vector3(px, pz, 1.7f));
                AddCrate(px, pz, new Vector3(0.82f, 0.64f, 0.82f), 14f + i * 11f);
                AddCrate(px + 0.98f, pz + 0.24f, new Vector3(0.68f, 0.56f, 0.70f), -8f + i * 7f);
                AddCrate(px + 0.10f, pz + 0.06f, new Vector3(0.52f, 0.44f, 0.56f), 31f + i * 9f, 0.64f);
                AddBarrel(px - 0.95f, pz + 0.55f, 0.30f, 0.88f);
                AddBarrel(px - 1.10f, pz - 0.15f, 0.28f, 0.82f);
            }
            float[,] logSpots = { { 30f, 90.2f, 25f }, { 51f, 88.8f, -12f }, { 104f, 90.4f, 8f }, { 19f, -9.8f, 18f }, { 76.5f, -10f, -22f }, { 122.6f, 27f, 70f }, { -2.9f, 56f, 84f } };
            for (int i = 0; i < logSpots.GetLength(0); i++)
            {
                float px = logSpots[i, 0], pz = logSpots[i, 1];
                if (Occupied(px, pz, 1.5f)) continue;
                clutterOccupied.Add(new Vector3(px, pz, 1.7f));
                AddLogPile(px, pz, logSpots[i, 2], 900 + i * 17);
            }
            float[,] haySpots = { { 15f, 88.8f }, { 82f, 90.6f }, { 117f, 89.2f }, { 38f, -10.8f }, { 99f, -10.4f }, { 127.6f, 56f } };
            for (int i = 0; i < haySpots.GetLength(0); i++)
            {
                float px = haySpots[i, 0], pz = haySpots[i, 1];
                float hr = 1.45f + 0.35f * Hash01(i, 1, 5);
                if (Occupied(px, pz, hr * 0.8f)) continue;
                clutterOccupied.Add(new Vector3(px, pz, hr * 0.9f));
                AddHaystack(px, pz, hr, 1.9f + 0.5f * Hash01(i, 2, 5), 500 + i * 29);
            }

            // 3) 灌木丛：可玩区外侧过渡带（北/南/西/东四条边带），与岩石/残屋/道具互斥。
            float[,] bands =
            {
                { 2f, 117f, 81.6f, 85.0f },   // 北缘
                { 2f, 117f, -5.0f, -1.4f },   // 南缘
                { -4.0f, -1.4f, 4f, 78f },    // 西缘
                { 121.4f, 124.0f, 4f, 78f }   // 东缘
            };
            for (int bnd = 0; bnd < 4; bnd++)
            {
                float x0 = bands[bnd, 0], x1 = bands[bnd, 1], z0 = bands[bnd, 2], z1 = bands[bnd, 3];
                for (int i = 0; i < 15; i++)
                {
                    float t = (i + 0.2f + 0.6f * Hash01(i, 1, 300 + bnd)) / 15f;
                    float x = Mathf.Lerp(x0, x1, t) + (Hash01(i, 2, 310 + bnd) - 0.5f) * 3f;
                    float z = Mathf.Lerp(z0, z1, Hash01(i, 3, 320 + bnd));
                    float rad = 0.80f + 0.70f * Hash01(i, 4, 330 + bnd);
                    float h = 0.95f + 0.75f * Hash01(i, 5, 340 + bnd);
                    if (x < TerrainX0 + 2f || x > TerrainX1 - 2f || z < TerrainZ0 + 2f || z > TerrainZ1 - 2f) continue;
                    if (Occupied(x, z, rad + 0.3f) || NearRuin(x, z, 0.8f)) continue;
                    bool frost = Hash01(i, 6, 350 + bnd) < 0.38f;
                    AddBush(x, z, rad, h, 700 + bnd * 100 + i * 7, frost);
                    clutterOccupied.Add(new Vector3(x, z, rad));
                }
            }

            var gBush = SpawnBatch("Bushes_Green", bBush, matBush);
            var fBush = SpawnBatch("Bushes_Frost", bBushFrost, matBushFrost);
            var gTuft = SpawnBatch("GrassTufts_Green", bTuftGreen, matTuftGreen, false);
            var dTuft = SpawnBatch("GrassTufts_Dry", bTuftDry, matTuftDry, false);
            SpawnBatch("Props_Wood", bPropsWood, matPropWood);
            SpawnBatch("Props_Hay", bPropsHay, matHay);
            bushRenderers = new Renderer[] { gBush != null ? gBush.GetComponent<Renderer>() : null, fBush != null ? fBush.GetComponent<Renderer>() : null };
            grassRenderers = new Renderer[] { gTuft != null ? gTuft.GetComponent<Renderer>() : null, dTuft != null ? dTuft.GetComponent<Renderer>() : null };
            Debug.Log("[P1Art] CLUTTER bushes=" + StatBushes + " tufts=" + StatTufts + " props=" + StatProps);
        }

        // ------------------------------------------------------------------ 第十二轮：战场中段微细节层（枯草斑 / 枯株 / 弹片碎屑 / 小石块）
        // 纯视觉：全部写入合并批次（共享材质、每类 1 个 Renderer、不投影、无 Collider），成簇非均匀分布，
        // 避开土路、弹坑、掩体、残屋与占位表；单位碰撞/寻路/射击/掩体判定均不读取这些对象。
        // 远距离（相机拉远，正交尺寸 > DetailLodOrtho）由 Update 关闭细碎批次，仅保留大面积地表与掩体细节。
        private const float DetailLodOrtho = 21.5f;
        // 第十三轮：三级表现层 LOD（只按主相机正交尺寸切换 Renderer 可见性，纯视觉、无 Collider、不影响任何玩法）。
        private const float GrassLodOrtho = 30f;   // 超过此尺寸隐藏草丛批次（GrassTufts_*，2400 丛）
        private const float BushLodOrtho = 44f;    // 超过此尺寸隐藏灌木批次（Bushes_*，42 丛）
        private Material matDryPatch, matWeed, matDebris, matPebble;
        private MeshBatch bDryPatch, bWeed, bDebris, bPebble;
        private Mesh pebbleMesh;
        private Renderer[] detailRenderers;
        private Renderer[] grassRenderers;
        private Renderer[] bushRenderers;
        private Camera detailCam;
        private int lodTier = -1;
        private float detailCheckAt;
        public int StatLodTier { get { return lodTier; } }
        public int StatTrisTier0 { get; private set; }
        public int StatTrisTier1 { get; private set; }
        public int StatTrisTier2 { get; private set; }
        public int StatTrisTier3 { get; private set; }
        public int StatRendTier0 { get; private set; }
        public int StatRendTier1 { get; private set; }
        public int StatRendTier2 { get; private set; }
        public int StatRendTier3 { get; private set; }
        private readonly List<Vector2> dryClusterCenters = new List<Vector2>();
        private int StatDryClumps, StatStalks, StatDebris, StatPebbles;

        private void AddDryClump(float x, float z, float h, float spread, int seed)
        {
            float y = TerrainHeight(x, z);
            const int blades = 3;
            for (int i = 0; i < blades; i++)
            {
                float a = Hash01(i, 1, seed) * Mathf.PI * 2f;
                float r0 = Hash01(i, 2, seed) * spread * 0.45f;
                Vector3 bp = new Vector3(x + Mathf.Cos(a) * r0, y + 0.010f, z + Mathf.Sin(a) * r0);
                Vector3 side = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
                float w = 0.022f + 0.020f * Hash01(i, 3, seed);
                float hh = h * (0.55f + 0.60f * Hash01(i, 4, seed));
                Vector3 lean = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (spread * 0.85f * Hash01(i, 5, seed));
                AddBlade(bDryPatch, bp - side * w, bp + side * w, bp + lean + Vector3.up * hh);
            }
            StatDryClumps++;
        }

        private void AddDeadStalk(float x, float z, float h, int seed)
        {
            float y = TerrainHeight(x, z);
            int stalks = 2 + (seed % 2);
            for (int s = 0; s < stalks; s++)
            {
                float ox = (Hash01(s, 1, seed) - 0.5f) * 0.16f, oz = (Hash01(s, 2, seed) - 0.5f) * 0.16f;
                float hh = h * (0.72f + 0.34f * Hash01(s, 3, seed));
                float a = Hash01(s, 4, seed) * Mathf.PI * 2f;
                Vector3 bp = new Vector3(x + ox, y + 0.008f, z + oz);
                Vector3 side = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
                Vector3 lean = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (0.05f + 0.10f * Hash01(s, 5, seed));
                Vector3 tip = bp + lean * hh + Vector3.up * hh;
                AddBlade(bWeed, bp - side * 0.011f, bp + side * 0.011f, tip);
                Vector3 side2 = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                AddBlade(bWeed, bp - side2 * 0.011f, bp + side2 * 0.011f, tip);
                // 顶端下垂的干枯穗头。
                Vector3 droop = tip + lean.normalized * 0.11f - Vector3.up * 0.075f;
                AddBlade(bWeed, tip - side * 0.016f, tip + side * 0.016f, droop);
            }
            StatStalks++;
        }

        private void AddDebrisBit(float x, float z, float len, float wid, bool splinter, int seed)
        {
            float y = TerrainHeight(x, z);
            float th = splinter ? 0.035f : 0.045f + 0.03f * Hash01(1, 2, seed);
            Quaternion rot = Quaternion.Euler(splinter ? 2f + Hash01(2, 1, seed) * 6f : (Hash01(2, 1, seed) - 0.5f) * 26f,
                Hash01(3, 4, seed) * 360f,
                splinter ? (Hash01(4, 1, seed) - 0.5f) * 14f : (Hash01(4, 1, seed) - 0.5f) * 26f);
            Vector3 size = splinter ? new Vector3(len, th, 0.032f) : new Vector3(len, th, wid);
            bDebris.AddBox(new Vector3(x, y + th * 0.35f, z), rot, size);
            StatDebris++;
        }

        private void AddPebble(float x, float z, float s, int seed)
        {
            float y = TerrainHeight(x, z);
            Quaternion rot = Quaternion.Euler((Hash01(1, 1, seed) - 0.5f) * 30f, Hash01(2, 1, seed) * 360f, (Hash01(3, 1, seed) - 0.5f) * 30f);
            bPebble.AddMesh(pebbleMesh, Matrix4x4.TRS(new Vector3(x, y + s * 0.20f, z), rot, new Vector3(s, s * 0.58f, s * 0.84f)));
            StatPebbles++;
        }

        private bool MicroClear(float x, float z, float roadMain, float roadCross, float crater, float cover, float ruin)
        {
            if (DistToPolyline(x, z, MainRoadPts) < roadMain) return false;
            if (DistToPolyline(x, z, CrossRoadPts) < roadCross) return false;
            if (NearCrater(x, z, crater)) return false;
            if (NearCover(x, z, cover)) return false;
            if (NearRuin(x, z, ruin)) return false;
            if (Occupied(x, z, 0.35f)) return false;
            return true;
        }

        private void BuildMicroDetail()
        {
            pebbleMesh = BuildBlobMesh(5, 3, 77);
            bDryPatch = new MeshBatch(); bWeed = new MeshBatch(); bDebris = new MeshBatch(); bPebble = new MeshBatch();
            dryClusterCenters.Clear();
            StatDryClumps = 0; StatStalks = 0; StatDebris = 0; StatPebbles = 0;
            var r = new System.Random(20261225);

            // 1) 低矮枯草斑：先选成簇中心（受低频噪声遮罩，只落在草甸的干燥区域），再在簇内撒 3–7 小丛。
            int clusterTries = 0;
            while (dryClusterCenters.Count < 38 && clusterTries < 9000)
            {
                clusterTries++;
                float cx = -1f + (float)r.NextDouble() * 124f;
                float cz = -3f + (float)r.NextDouble() * 88f;
                float mask = Fbm(cx * 0.048f + 9f, cz * 0.048f + 4f, 512u, 3);
                if (mask < 0.56f) continue;
                if (!MicroClear(cx, cz, 4.2f, 3.0f, 1.1f, 1.5f, 2.2f)) continue;
                bool tooClose = false;
                for (int i = 0; i < dryClusterCenters.Count; i++)
                    if ((dryClusterCenters[i] - new Vector2(cx, cz)).sqrMagnitude < 3.2f * 3.2f) { tooClose = true; break; }
                if (tooClose) continue;
                dryClusterCenters.Add(new Vector2(cx, cz));
                int cnt = 3 + r.Next(5);
                float crad = 0.55f + (float)r.NextDouble() * 0.85f;
                for (int k = 0; k < cnt; k++)
                {
                    float ang = (float)r.NextDouble() * Mathf.PI * 2f;
                    float rr = Mathf.Sqrt((float)r.NextDouble()) * crad;
                    float x = cx + Mathf.Cos(ang) * rr, z = cz + Mathf.Sin(ang) * rr;
                    if (!MicroClear(x, z, 3.8f, 2.6f, 0.9f, 1.25f, 2.0f)) continue;
                    float h = 0.08f + (float)r.NextDouble() * 0.085f;
                    AddDryClump(x, z, h, 0.17f + (float)r.NextDouble() * 0.09f, StatDryClumps * 17 + 5);
                }
            }

            // 2) 零散干枯植被（细高枯株）：60% 长在枯草斑边缘，40% 散落在噪声遮罩区；避开掩体 2.2 m 以上。
            int stalkTarget = 72, stalkTries = 0;
            while (StatStalks < stalkTarget && stalkTries < 6000)
            {
                stalkTries++;
                float x, z;
                if (dryClusterCenters.Count > 0 && r.NextDouble() < 0.6)
                {
                    Vector2 cc = dryClusterCenters[r.Next(dryClusterCenters.Count)];
                    float ang = (float)r.NextDouble() * Mathf.PI * 2f;
                    float rr = 0.35f + (float)r.NextDouble() * 1.25f;
                    x = cc.x + Mathf.Cos(ang) * rr; z = cc.y + Mathf.Sin(ang) * rr;
                }
                else
                {
                    x = -1f + (float)r.NextDouble() * 124f; z = -3f + (float)r.NextDouble() * 88f;
                    if (Fbm(x * 0.052f + 27f, z * 0.052f + 15f, 733u, 2) < 0.55f) continue;
                }
                if (x < -1f || x > 123f || z < -3f || z > 85f) continue;
                if (!MicroClear(x, z, 4.6f, 3.2f, 0.9f, 2.2f, 2.5f)) continue;
                AddDeadStalk(x, z, 0.32f + (float)r.NextDouble() * 0.23f, StatStalks * 23 + 3);
            }

            // 3) 弹片碎屑：60% 散在弹坑外翻土环附近，20% 在掩体外围（不贴脸，不遮挡），20% 在零星扰动区。
            int debrisTarget = 96, debrisTries = 0;
            while (StatDebris < debrisTarget && debrisTries < 6000)
            {
                debrisTries++;
                float x, z;
                double pick = r.NextDouble();
                if (pick < 0.60)
                {
                    int ci = r.Next(CraterPoints.GetLength(0));
                    float ang = (float)r.NextDouble() * Mathf.PI * 2f;
                    float rr = CraterPoints[ci, 2] * (1.05f + (float)r.NextDouble() * 1.25f);
                    x = CraterPoints[ci, 0] + Mathf.Cos(ang) * rr; z = CraterPoints[ci, 1] + Mathf.Sin(ang) * rr;
                }
                else if (pick < 0.80)
                {
                    int ci = r.Next(CoverSpots.Length);
                    float ang = (float)r.NextDouble() * Mathf.PI * 2f;
                    float rr = CoverSpots[ci].z + 1.1f + (float)r.NextDouble() * 1.7f;
                    x = CoverSpots[ci].x + Mathf.Cos(ang) * rr; z = CoverSpots[ci].y + Mathf.Sin(ang) * rr;
                }
                else
                {
                    x = 2f + (float)r.NextDouble() * 116f; z = 0f + (float)r.NextDouble() * 82f;
                    if (Fbm(x * 0.55f + 31f, z * 0.55f + 17f, 421u, 2) < 0.66f) continue;
                }
                if (x < 0f || x > 120f || z < -1f || z > 84f) continue;
                if (DistToPolyline(x, z, MainRoadPts) < 1.9f || DistToPolyline(x, z, CrossRoadPts) < 1.2f) continue;
                if (NearCover(x, z, 0.6f) || NearRuin(x, z, 1.0f)) continue;
                bool splinter = r.NextDouble() < 0.30;
                if (splinter) AddDebrisBit(x, z, 0.22f + (float)r.NextDouble() * 0.26f, 0.04f, true, StatDebris * 11 + 1);
                else AddDebrisBit(x, z, 0.06f + (float)r.NextDouble() * 0.15f, 0.04f + (float)r.NextDouble() * 0.08f, false, StatDebris * 11 + 1);
            }

            // 4) 小石块：成堆或零散，贴近枯草斑/掩体脚/噪声遮罩区；全部在可玩区内，纯视觉无碰撞。
            int pebbleTarget = 120, pebbleTries = 0;
            while (StatPebbles < pebbleTarget && pebbleTries < 8000)
            {
                pebbleTries++;
                float x, z;
                double pick = r.NextDouble();
                if (pick < 0.42 && dryClusterCenters.Count > 0)
                {
                    Vector2 cc = dryClusterCenters[r.Next(dryClusterCenters.Count)];
                    float ang = (float)r.NextDouble() * Mathf.PI * 2f;
                    float rr = 0.3f + (float)r.NextDouble() * 1.4f;
                    x = cc.x + Mathf.Cos(ang) * rr; z = cc.y + Mathf.Sin(ang) * rr;
                }
                else if (pick < 0.62)
                {
                    int ci = r.Next(CoverSpots.Length);
                    float ang = (float)r.NextDouble() * Mathf.PI * 2f;
                    float rr = CoverSpots[ci].z + 0.55f + (float)r.NextDouble() * 1.0f;
                    x = CoverSpots[ci].x + Mathf.Cos(ang) * rr; z = CoverSpots[ci].y + Mathf.Sin(ang) * rr;
                }
                else
                {
                    x = 0f + (float)r.NextDouble() * 120f; z = -2f + (float)r.NextDouble() * 86f;
                    if (Fbm(x * 0.07f + 3f, z * 0.07f + 8f, 613u, 2) < 0.54f) continue;
                }
                if (x < -1f || x > 121f || z < -3f || z > 85f) continue;
                if (DistToPolyline(x, z, MainRoadPts) < 2.3f || DistToPolyline(x, z, CrossRoadPts) < 1.5f) continue;
                if (NearCrater(x, z, 0.5f) || NearCover(x, z, 0.55f) || NearRuin(x, z, 1.2f)) continue;
                AddPebble(x, z, 0.07f + (float)r.NextDouble() * 0.13f, StatPebbles * 19 + 7);
            }

            var d1 = SpawnBatch("Detail_DryPatch", bDryPatch, matDryPatch, false);
            var d2 = SpawnBatch("Detail_WeedStalks", bWeed, matWeed, false);
            var d3 = SpawnBatch("Detail_Debris", bDebris, matDebris, false);
            var d4 = SpawnBatch("Detail_Pebbles", bPebble, matPebble, false);
            detailRenderers = new Renderer[] { d1 != null ? d1.GetComponent<Renderer>() : null, d2 != null ? d2.GetComponent<Renderer>() : null,
                d3 != null ? d3.GetComponent<Renderer>() : null, d4 != null ? d4.GetComponent<Renderer>() : null };
            Debug.Log("[P1Art] MICRO_DETAIL clusters=" + dryClusterCenters.Count + " dryClumps=" + StatDryClumps + " stalks=" + StatStalks +
                " debris=" + StatDebris + " pebbles=" + StatPebbles + " renderers=4 (no colliders, no shadows)");
            ComputeLodBudget();
        }

        /// <summary>第十三轮：统计三级 LOD 各档位的可见 Renderer 数与三角数（只做统计与日志，不改任何对象）。</summary>
        private void ComputeLodBudget()
        {
            var all = root.GetComponentsInChildren<Renderer>(true);
            var hide = new HashSet<Renderer>();
            StatRendTier0 = all.Length;
            StatTrisTier0 = CountTris(all, hide);
            hide.UnionWith(NonNil(detailRenderers));
            StatRendTier1 = all.Length - hide.Count;
            StatTrisTier1 = CountTris(all, hide);
            hide.UnionWith(NonNil(grassRenderers));
            StatRendTier2 = all.Length - hide.Count;
            StatTrisTier2 = CountTris(all, hide);
            hide.UnionWith(NonNil(bushRenderers));
            StatRendTier3 = all.Length - hide.Count;
            StatTrisTier3 = CountTris(all, hide);
            Debug.Log("[P1Art] LOD_BUDGET tier0 renderers=" + StatRendTier0 + " tris=" + StatTrisTier0 +
                " | tier1(>" + DetailLodOrtho + ",hide micro-detail) renderers=" + StatRendTier1 + " tris=" + StatTrisTier1 +
                " | tier2(>" + GrassLodOrtho + ",+hide grass) renderers=" + StatRendTier2 + " tris=" + StatTrisTier2 +
                " | tier3(>" + BushLodOrtho + ",+hide bushes) renderers=" + StatRendTier3 + " tris=" + StatTrisTier3);
        }

        private static List<Renderer> NonNil(Renderer[] arr)
        {
            var l = new List<Renderer>();
            if (arr != null) for (int i = 0; i < arr.Length; i++) if (arr[i] != null) l.Add(arr[i]);
            return l;
        }

        private static int CountTris(Renderer[] all, HashSet<Renderer> hide)
        {
            int tris = 0;
            for (int i = 0; i < all.Length; i++)
            {
                if (hide.Contains(all[i])) continue;
                var mf = all[i].GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    Mesh m = mf.sharedMesh;
                    // VISUAL-05：Blender 直出模型若未开 Read/Write，读 triangles 会报 PrintErrorCantAccessIndices；
                    // 可读时精确计数，不可读时用 vertexCount 粗估（仅为 LOD_BUDGET 统计日志，不影响任何渲染行为）。
                    if (m.isReadable) tris += m.triangles.Length / 3;
                    else tris += m.vertexCount / 2;
                }
            }
            return tris;
        }

        /// <summary>第十三轮：三级表现层 LOD —— 正交相机越远，越早隐藏细碎、低对比的小物件（微细节 → 草丛 → 灌木），
        /// 保留大面积地表、树木、残屋、岩石、木箱干草垛等主体；非正交相机或相机拉近时恢复全部。仅切换 Renderer.enabled。</summary>
        private void Update()
        {
            if (detailRenderers == null || detailRenderers.Length == 0) return;
            float now = Time.unscaledTime;
            if (now < detailCheckAt) return;
            detailCheckAt = now + 0.35f;
            if (detailCam == null) detailCam = Camera.main;
            if (detailCam == null) return;
            int tier = 0;
            if (detailCam.orthographic)
            {
                float s = detailCam.orthographicSize;
                if (s > BushLodOrtho) tier = 3;
                else if (s > GrassLodOrtho) tier = 2;
                else if (s > DetailLodOrtho) tier = 1;
            }
            if (tier == lodTier) return;
            lodTier = tier;
            SetRenderersEnabled(detailRenderers, tier < 1);
            SetRenderersEnabled(grassRenderers, tier < 2);
            SetRenderersEnabled(bushRenderers, tier < 3);
            Debug.Log("[P1Art] LOD tier=" + tier + " ortho=" + (detailCam.orthographic ? detailCam.orthographicSize : -1f));
        }

        private static void SetRenderersEnabled(Renderer[] arr, bool on)
        {
            if (arr == null) return;
            for (int i = 0; i < arr.Length; i++) if (arr[i] != null) arr[i].enabled = on;
        }

        /// <summary>第九轮：线性大气雾（远处林带/残坡融进冷灰雾气，拉开战场纵深）。只改 RenderSettings，纯表现。</summary>
        private void ApplyAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = FogColor;
            RenderSettings.fogStartDistance = 62f;
            RenderSettings.fogEndDistance = 195f;
            Debug.Log("[P1Art] ATMOSPHERE fog=linear start=62 end=190");
        }
        private void BuildFenceLine()
        {
            // 南侧道路边的一排木桩（可玩区外 1.5 m，纯剪影提示）。
            for (int i = 0; i < 24; i++)
            {
                float x = 4f + i * 5f;
                float gy = TerrainHeight(x, -2.4f);
                Box("FencePost", matWood, new Vector3(x, gy + 0.55f, -2.4f), new Vector3(Rnd(-5f, 5f), Rnd(-12f, 12f), Rnd(-6f, 6f)), new Vector3(0.14f, 1.1f + Rnd(-0.15f, 0.2f), 0.14f));
            }
        }
    }
}