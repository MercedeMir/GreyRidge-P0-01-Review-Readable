using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// 第五轮 P4 / R37：战斗粒子表现层（只读表现，对象池 + 公告板软圆片，不依赖 ParticleSystem 模块）。
    /// 全部由 P1CombatFeedback / P1TankSystem 的真实逻辑事件驱动：
    ///   OnShot      -> 枪口硝烟 + 枪口焰
    ///   命中/近失   -> 落点尘土 + 火花
    ///   阵亡        -> 倒地扬尘
    ///   坦克开炮    -> 炮口大焰 + 炮口烟
    ///   炮弹飞行    -> 淡烟尾迹
    ///   炮弹爆炸    -> 火球 + 黑烟 + 扬尘环 + 火花（R37 新增）
    /// 只播放视觉烟尘，不参与命中判定、不产生任何伤害。
    /// R37：新增三档质量开关（高/中/关），关闭后不再生成任何粒子；中档粒子数量减半；对象全部池化复用。
    /// 纹理由运行时程序化生成（原创）。
    /// VISUAL-05：接入 P1Vfx 图集贴图（4×4 翻页烟/火、星芒爆闪、环境尘环、烧痕/弹坑贴花）——
    ///   池化结构、事件入口与质量档不变；贴图缺失时自动回退到 32² 软圆片 / 64² 尘环（VISUAL-01A 行为）。
    ///   爆炸改为多阶段分层（错峰延迟队列）：爆闪 → 火球翻页 → 尘环 → 抛土 → 烟柱 → 烟团 → 扬尘 → 火星 → 残烟 → 贴花。
    /// </summary>
    public partial class P1CombatVfx : MonoBehaviour
    {
        public const int QualityHigh = 2;
        public const int QualityMedium = 1;
        public const int QualityOff = 0;
        public const string QualityPrefKey = "gr.vfx.quality";

        private static int qualityCache = -1;

        /// <summary>R37：特效质量档位 0=关 1=中 2=高（存 PlayerPrefs，默认高）。</summary>
        /// <summary>VISUAL-01A 诊断计数（纯表现层统计，供取证/测试观察是否真的走到入口；不参与任何逻辑）。</summary>
        public static int MuzzleCount;
        public static int ExplosionCount;
        public static int RocketLaunchCount;
        public static Vector3 LastExplosionPos;
        public static Vector3 LastMuzzlePos;

        /// <summary>VISUAL-05 只读诊断：图集贴图是否加载成功（true=图集 / false=旧软圆片回退）。</summary>
        public static bool AtlasReady;
        public static int DecalCount;

        public static int Quality
        {
            get
            {
                if (qualityCache < 0) qualityCache = Mathf.Clamp(PlayerPrefs.GetInt(QualityPrefKey, QualityHigh), QualityOff, QualityHigh);
                return qualityCache;
            }
        }

        public static void SetQuality(int q)
        {
            qualityCache = Mathf.Clamp(q, QualityOff, QualityHigh);
            PlayerPrefs.SetInt(QualityPrefKey, qualityCache);
            PlayerPrefs.Save();
            Debug.Log("[P1] VFX_QUALITY level=" + qualityCache + " label=" + QualityLabel(qualityCache));
        }

        /// <summary>R38-A 纯函数：档位循环 高→中→关→高（非法值按高处理）。</summary>
        public static int NextQuality(int q)
        {
            if (q >= QualityHigh) return QualityMedium;
            if (q == QualityMedium) return QualityOff;
            return QualityHigh;
        }

        public static int CycleQuality()
        {
            SetQuality(NextQuality(Quality));
            return Quality;
        }

        public static string QualityLabel(int q)
        {
            return q >= QualityHigh ? "高" : (q == QualityMedium ? "中" : "关");
        }

        /// <summary>R37 纯函数（供 EditMode 测试）：某档位下实际生成的粒子数。</summary>
        public static int CountForQuality(int baseCount, int q)
        {
            if (q <= QualityOff) return 0;
            if (q == QualityMedium) return Mathf.Max(1, baseCount / 2);
            return baseCount;
        }

        private const int SmokePool = 96;   // VISUAL-12 ①：20 → 40 → 64 → 96（载具行驶扬尘走 smoke 池；实测 40/64 峰值打满且 ow=312/199，见 VFX_POOL_MEM / PoolV12DebugString 日志与报告）
        private const int DustPool = 48;
        private const int SparkPool = 20;
        private const int BlastPool = 16;  // VISUAL-05 火球翻页池（原 14）
        private const int TrailPool = 24;
        private const int FlashPool = 10;   // VISUAL-01A：瞬时爆闪
        private const int RingPool = 10;    // VISUAL-01A：地面冲击尘环
        private const int DebrisPool = 36;  // VISUAL-01A：泥土/碎石抛射体
        private const int ColumnPool = 64;  // VISUAL-01A：上升烟柱（VISUAL-05 由 14 增至 16；VISUAL-12 由 16 增至 64：完好烟囱 + 建筑受损烟 + 被毁建筑/载具残骸烟柱；32 时实测打满并覆盖、56 时峰值 52/56，见报告）
        private const int DecalPool = 6;    // VISUAL-05：地面烧痕贴花
        private const int CraterPool = 6;   // VISUAL-05：弹坑贴花
        private const int PendingMax = 96;  // VISUAL-05：错峰延迟队列（爆炸残烟等）

        private class Puff
        {
            public Transform tr;
            public MeshRenderer rend;
            public Material mat;
            public Pool pool;
            public bool active;
            public Vector3 vel;
            public float ttl;
            public float life;
            public float size0;
            public float size1;
            public Color color;
            public float drag;
            public float gravity;
            public float spin;
            public float roll;   // VISUAL-13 ①：绕公告板法线的自转角（度），每帧累加 spin*dt
        }

        private class Pool
        {
            public Puff[] items;
            public int cursor;
            public int frames = 1;        // 1 = 单帧贴图；16 = 4×4 图集翻页
            public float dis0 = 0.35f;    // 起始消融（越大越接近原样显示贴图 alpha）
            public float dis1 = 0.35f;    // 结束消融
            public bool flat;             // 贴地平面（等距平铺 Quad）
            public bool isDecal;          // 贴花：长保持 + 末段淡出
        }

        private struct PendingSpawn
        {
            public bool active;
            public float delay;
            public int poolId;            // 0 smoke 1 dust 2 spark 3 blast 4 trail 5 flash 6 ring 7 debris 8 column
            public Vector3 pos;
            public Vector3 vel;
            public float s0, s1, life, drag, grav, spin;
            public Color col;
        }

        private Pool smoke, dust, spark, blast, trail, flash, ring, debris, column, decal, crater;

        // ------------------------------------------------------------------ VISUAL-13 ①
        // 烟/尘/火/光快照牌（非贴地池）朝向修复：
        //   修复前：BuildPool 固定 Euler(55,45,0)（= 默认 RTS 相机朝向），相机一旦偏转（yaw 202°/低 pitch 等）
        //           Quad 与视线夹角变小 → 投影变薄甚至近乎侧视不可见（V12-D1）。
        //   修复后：每帧把 Quad 的 rotation 设为主相机 rotation（同一坐标系下 Quad 局部 +Z 即相机 forward），
        //           再绕局部 Z 叠加累积自转 roll —— 任意机位都是正面朝向相机的真 billboard。
        //   贴地池（ring/decal/crater，pool.flat）保持原 Euler(90,0,0) 平铺不变。
        // BillboardFaceCamera 是唯一的 A/B 开关：false 时逐帧旋转退化为旧的固定朝向（同机位同参数对照用）。
        public static bool BillboardFaceCamera = true;
        private static readonly Quaternion FixedBillboardRot = Quaternion.Euler(55f, 45f, 0f);
        private static Quaternion bbCamRot = Quaternion.identity;
        private static bool bbCamValid;
        private static Camera bbCam;
        /// <summary>VISUAL-13 只读诊断：当前帧生效的公告板相机 yaw / pitch（供捕获层 A/B 日志核对）。</summary>
        public static string BillboardDebugString()
        {
            Vector3 e = bbCamRot.eulerAngles;
            return "billboard=" + (BillboardFaceCamera ? 1 : 0) + " camValid=" + (bbCamValid ? 1 : 0) +
                   " camYaw=" + e.y.ToString("F1") + " camPitch=" + e.x.ToString("F1");
        }

        private static void CacheBillboardCamera()
        {
            if (bbCam == null) bbCam = Camera.main;
            if (bbCam != null)
            {
                bbCamRot = bbCam.transform.rotation;
                bbCamValid = true;
            }
        }

        private static Quaternion PuffRotation(float roll)
        {
            Quaternion face = (BillboardFaceCamera && bbCamValid) ? bbCamRot : FixedBillboardRot;
            return face * Quaternion.Euler(0f, 0f, roll);
        }

        /// <summary>VISUAL-13 捕获层同帧 A/B 用：切换 BillboardFaceCamera 后在 cam.Render() 之前调用，
        /// 立即按当前相机朝向刷新所有活跃的非贴地快照牌（同 Tick 内不会走 Update，不刷新会残留上一帧朝向）。</summary>
        public static void RefreshBillboardNow()
        {
            P1CombatVfx inst = FindFirstObjectByType<P1CombatVfx>();
            if (inst == null) return;
            bbCam = null;
            CacheBillboardCamera();
            inst.RefreshBillboards();
        }

        private void RefreshBillboards()
        {
            RefreshPoolBillboards(smoke);
            RefreshPoolBillboards(dust);
            RefreshPoolBillboards(spark);
            RefreshPoolBillboards(blast);
            RefreshPoolBillboards(trail);
            RefreshPoolBillboards(flash);
            RefreshPoolBillboards(debris);
            RefreshPoolBillboards(column);
        }

        private static void RefreshPoolBillboards(Pool pool)
        {
            if (pool == null || pool.flat || pool.isDecal) return;
            Puff[] items = pool.items;
            for (int i = 0; i < items.Length; i++)
            {
                Puff p = items[i];
                if (p == null || !p.active) continue;
                p.tr.rotation = PuffRotation(p.roll);
            }
        }
        private PendingSpawn[] pending;
        private int pendingCursor;
        private System.Random rng;
        private MaterialPropertyBlock mpb;
        private Texture2D texScorch, texCrater;
        private bool ready;

        public void Init()
        {
            rng = new System.Random(77123);
            mpb = new MaterialPropertyBlock();
            pending = new PendingSpawn[PendingMax];
            pendingCursor = 0;

            Texture2D soft = MakeSoftDisc(32);
            // 统一用设备上确定存在的 URP/Lit，并在运行时把材质配置为 Alpha 混合透明（不依赖 ParticleSystem 或可能未打包的 Unlit/Sprites 着色器）。
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            if (sh == null) sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (sh == null) sh = Shader.Find("Standard");
            Material fallbackMat = new Material(sh);
            fallbackMat.name = "Vfx_SoftPuff";
            fallbackMat.mainTexture = soft;
            if (fallbackMat.HasProperty("_BaseMap")) fallbackMat.SetTexture("_BaseMap", soft);
            if (fallbackMat.HasProperty("_BaseColor")) fallbackMat.SetColor("_BaseColor", Color.white);
            fallbackMat.color = Color.white;
            fallbackMat.SetOverrideTag("RenderType", "Transparent");
            if (fallbackMat.HasProperty("_Surface")) fallbackMat.SetFloat("_Surface", 1f);
            if (fallbackMat.HasProperty("_Blend")) fallbackMat.SetFloat("_Blend", 0f);
            if (fallbackMat.HasProperty("_SrcBlend")) fallbackMat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (fallbackMat.HasProperty("_DstBlend")) fallbackMat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (fallbackMat.HasProperty("_ZWrite")) fallbackMat.SetFloat("_ZWrite", 0f);
            if (fallbackMat.HasProperty("_Cull")) fallbackMat.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);
            fallbackMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            fallbackMat.DisableKeyword("_ALPHATEST_ON");
            fallbackMat.renderQueue = 3000;
            Material mat = fallbackMat;   // 软圆片回退材质（贴图缺失或旧路径）
            int smokeFrames = 1;
            float smokeDis0 = 0.35f, smokeDis1 = 0.35f;

            // VISUAL-05：优先加载原创图集贴图（Assets/GreyRidge/Art/Resources/P1Vfx/）；缺失时沿用旧软圆片。
            Texture2D tSmoke = Resources.Load<Texture2D>("P1Vfx/Tex_VfxSmoke_4x4");
            Texture2D tFire = Resources.Load<Texture2D>("P1Vfx/Tex_VfxFire_4x4");
            Texture2D tFlash = Resources.Load<Texture2D>("P1Vfx/Tex_VfxFlash");
            Texture2D tRing = Resources.Load<Texture2D>("P1Vfx/Tex_VfxRing");
            Texture2D tSpark = Resources.Load<Texture2D>("P1Vfx/Tex_VfxSpark");
            texScorch = Resources.Load<Texture2D>("P1Vfx/Tex_VfxScorch");
            texCrater = Resources.Load<Texture2D>("P1Vfx/Tex_VfxCrater");
            AtlasReady = tSmoke != null && tFire != null;

            // VISUAL-04B：若 URP 软粒子 Shader（GreyRidge/VFX/SoftSmoke：软深度淡出 + 贴图自消融）可用则替换，失败/缺失自动沿用上方 URP/Lit 圆片回退。
            // GR-P0-04：Shader.Find 在裁剪后的 Player 构建中找不到未被材质引用的自定义 VFX Shader（会退回不透明 URP/Lit 白片）。
            // 通过 Resources 下的材质资产（M_VfxSoftSmoke / M_VfxFlameCore）确保自定义 Shader 进入构建并被取回。
            Shader vfxSh = Shader.Find("GreyRidge/VFX/SoftSmoke");
            if (vfxSh == null)
            {
                Material smRes = Resources.Load<Material>("P1Vfx/M_VfxSoftSmoke");
                if (smRes != null) vfxSh = smRes.shader;
            }
            if (vfxSh != null)
            {
                Material sm = new Material(vfxSh);
                sm.name = tSmoke != null ? "Vfx_SoftSmokeAtlas" : "Vfx_SoftSmoke";
                sm.SetTexture("_MainTex", tSmoke != null ? (Texture)tSmoke : soft);
                sm.SetColor("_Color", Color.white);
                sm.SetFloat("_SoftDistance", 0.8f);
                // 图集贴图自带 alpha 密度与演化，消融阈值取接近透传（_Dissolve→1 时 edge→1）；软圆片沿用 0.35。
                sm.SetFloat("_Dissolve", tSmoke != null ? 0.97f : 0.35f);
                sm.SetFloat("_SoftwareFade", 1f);
                sm.renderQueue = 3000;
                mat = sm;
                if (tSmoke != null) { smokeFrames = 16; smokeDis0 = 0.975f; smokeDis1 = 0.86f; }
            }

            Transform root = new GameObject("VfxPuffs").transform;
            root.SetParent(transform.parent, false);
            root.localRotation = Quaternion.identity;

            // ---- VISUAL-04B/05：爆闪/枪口焰池用 Additive GreyRidge/VFX/FlameCore（HDR 强度 + 自消融）----
            Material flashMat = mat;
            Shader flameSh = Shader.Find("GreyRidge/VFX/FlameCore");
            if (flameSh == null)
            {
                Material fmRes = Resources.Load<Material>("P1Vfx/M_VfxFlameCore");
                if (fmRes != null) flameSh = fmRes.shader;
            }
            if (flameSh != null)
            {
                Material fm = new Material(flameSh);
                fm.name = tFlash != null ? "Vfx_FlashStar" : "Vfx_FlameCore";
                fm.SetTexture("_MainTex", tFlash != null ? (Texture)tFlash : soft);
                fm.SetColor("_Color", new Color(1.0f, 0.94f, 0.82f, 1f));
                // VISUAL-06：深度淡出失效修复后 3.0 的 HDR 强度在 1080p 下会把爆闪糊成一整块纯白，降到 1.9 保留星芒形状与暖边。
                fm.SetFloat("_Intensity", 1.9f);
                fm.SetFloat("_SoftDistance", 0.4f);
                fm.SetFloat("_Dissolve", tFlash != null ? 0.93f : 0.25f);
                fm.renderQueue = 3010;
                flashMat = fm;
            }

            // 火球翻页材质（FireAtlas）：RGB 自带黄→橙→红→暗，_Color 用近白做轻微暖化；缺失时回退到 flashMat。
            Material fireMat = flashMat;
            int fireFrames = 1;
            float fireDis0 = 0.97f, fireDis1 = 0.97f;
            if (flameSh != null && tFire != null)
            {
                Material fm = new Material(flameSh);
                fm.name = "Vfx_FireAtlas";
                fm.SetTexture("_MainTex", tFire);
                fm.SetColor("_Color", new Color(1.0f, 0.97f, 0.92f, 1f));
                fm.SetFloat("_Intensity", 2.9f);
                fm.SetFloat("_SoftDistance", 0.3f);
                fm.SetFloat("_Dissolve", 0.97f);
                fm.renderQueue = 3005;
                fireMat = fm;
                fireFrames = 16; fireDis0 = 0.975f; fireDis1 = 0.90f;
            }

            // 火星/曳光材质（SparkTex，细长亮核）；缺失时用 flashMat。
            Material sparkMat = flashMat;
            if (flameSh != null && tSpark != null)
            {
                Material sm2 = new Material(flameSh);
                sm2.name = "Vfx_Spark";
                sm2.SetTexture("_MainTex", tSpark);
                sm2.SetColor("_Color", new Color(1.0f, 0.86f, 0.52f, 1f));
                sm2.SetFloat("_Intensity", 3.2f);
                sm2.SetFloat("_SoftDistance", 0.2f);
                sm2.SetFloat("_Dissolve", 0.97f);
                sm2.renderQueue = 3012;
                sparkMat = sm2;
            }

            // 尘环材质（RingTex）：单帧软环带，消融接近透传。
            Material ringMat = mat;
            if (vfxSh != null && tRing != null)
            {
                Material rm = new Material(vfxSh);
                rm.name = "Vfx_RingTex";
                rm.SetTexture("_MainTex", tRing);
                rm.SetColor("_Color", Color.white);
                rm.SetFloat("_SoftDistance", 0.5f);
                rm.SetFloat("_Dissolve", 0.97f);
                rm.SetFloat("_SoftwareFade", 1f);
                rm.renderQueue = 3000;
                ringMat = rm;
            }
            else
            {
                ringMat = new Material(mat);
                ringMat.name = "Vfx_RingMat";
                Texture2D ringTex = MakeRing(64);
                ringMat.mainTexture = ringTex;
                if (ringMat.HasProperty("_BaseMap")) ringMat.SetTexture("_BaseMap", ringTex);
            }

            // 贴花材质（URP/Lit 透明，BaseMap = 烧痕 / 弹坑；队列低于烟，先铺地再叠烟）。
            Material scorchMat = MakeTransparentLit(sh, texScorch, "Vfx_ScorchDecal", 2990);
            Material craterMat = MakeTransparentLit(sh, texCrater, "Vfx_CraterDecal", 2991);

            smoke = BuildPool(root, mat, "Smoke", SmokePool, smokeFrames, smokeDis0, smokeDis1, false, false);
            dust = BuildPool(root, mat, "Dust", DustPool, smokeFrames, smokeDis0, smokeDis1, false, false);
            spark = BuildPool(root, sparkMat, "Spark", SparkPool, 1, 0.97f, 0.97f, false, false);
            blast = BuildPool(root, fireMat, "Blast", BlastPool, fireFrames, fireDis0, fireDis1, false, false);
            trail = BuildPool(root, mat, "Trail", TrailPool, smokeFrames, smokeDis0, smokeDis1, false, false);
            flash = BuildPool(root, flashMat, "Flash", FlashPool, 1, 0.97f, 0.97f, false, false);
            ring = BuildPool(root, ringMat, "Ring", RingPool, 1, 0.97f, 0.97f, true, false);
            debris = BuildPool(root, fallbackMat, "Debris", DebrisPool, 1, 0.55f, 0.55f, false, false);
            column = BuildPool(root, mat, "Column", ColumnPool, smokeFrames, smokeDis0, smokeDis1, false, false);
            decal = texScorch != null ? BuildPool(root, scorchMat, "Scorch", DecalPool, 1, 1f, 1f, true, true) : null;
            crater = texCrater != null ? BuildPool(root, craterMat, "Crater", CraterPool, 1, 1f, 1f, true, true) : null;
            InitV09();   // VISUAL-09：燃烧残骸发射源槽位（只增不改，见 P1CombatVfxV09.cs）
            InitV12();   // VISUAL-12：建筑残骸大烟柱槽位（见 P1CombatVfxV12.cs）
            CacheBillboardCamera();   // VISUAL-13 ①：初始化时缓存主相机朝向
            ready = true;
            Debug.Log("[P1] VFX_INIT atlas=" + AtlasReady + " smokeFrames=" + smokeFrames + " fireFrames=" + fireFrames + " flash=" + (tFlash != null) + " ring=" + (tRing != null) + " scorch=" + (texScorch != null) + " crater=" + (texCrater != null));
            LogPoolMemV12();   // VISUAL-12：smoke/column 池对象内存只读统计（Profiler.GetRuntimeMemorySizeLong）
        }

        private static Material MakeTransparentLit(Shader sh, Texture2D tex, string name, int queue)
        {
            Material m = new Material(sh);
            m.name = name;
            if (tex != null) { m.mainTexture = tex; if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex); }
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
            m.color = Color.white;
            m.SetOverrideTag("RenderType", "Transparent");
            if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
            if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
            if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.05f);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHATEST_ON");
            m.renderQueue = queue;
            return m;
        }

        private Pool BuildPool(Transform root, Material baseMat, string prefix, int count, int frames, float dis0, float dis1, bool flat, bool isDecal)
        {
            Pool p = new Pool { items = new Puff[count], frames = frames, dis0 = dis0, dis1 = dis1, flat = flat, isDecal = isDecal };
            for (int i = 0; i < count; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
                go.name = "Puff_" + prefix + "_" + i;
                Collider c = go.GetComponent<Collider>();
                if (c != null) Destroy(c);
                go.transform.SetParent(root, false);
                // 非贴地池初始朝向（VISUAL-13 ① 起由 Spawn/UpdatePuffs 每帧设为相机朝向，这里只是初始值）；贴地类（尘环/贴花）平铺。
                go.transform.rotation = flat ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.Euler(55f, 45f, 0f);
                // 个别内置 Quad 网格不带顶点色通道，Sprites/Default 会把缺省顶点色当作全透明；
                // 这里复制一份带白色顶点色的网格，并给每个烟团独立材质实例按 _Color 着色，保证任何管线都能显示。
                MeshFilter mf = go.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    Mesh m2 = Instantiate(mf.sharedMesh);
                    var cols = new Color[m2.vertexCount];
                    for (int k = 0; k < cols.Length; k++) cols[k] = Color.white;
                    m2.colors = cols;
                    mf.sharedMesh = m2;
                }
                Material mi = new Material(baseMat);
                mi.name = "Vfx_Puff_" + prefix + "_" + i;
                mi.color = Color.white;
                var mr = go.GetComponent<MeshRenderer>();
                mr.sharedMaterial = mi;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
                go.SetActive(false);
                p.items[i] = new Puff { tr = go.transform, rend = mr, mat = mi, pool = p };
            }
            return p;
        }

        /// <summary>VISUAL-01A：尘环贴图（径向高斯亮带，中心透明），原创程序化生成。</summary>
        private static Texture2D MakeRing(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, true);
            t.name = "Tex_VfxRing";
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[n * n];
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x - c) / c, dy = (y - c) / c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float band = Mathf.Exp(-((d - 0.74f) * (d - 0.74f)) / 0.012f);
                    float inner = Mathf.Clamp01((d - 0.35f) / 0.35f);
                    float a = Mathf.Clamp01(band * inner) * Mathf.Clamp01((1f - d) * 6f);
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels(px);
            t.Apply(true);
            return t;
        }
        private static Texture2D MakeSoftDisc(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, true);
            t.name = "Tex_VfxSoftDisc";
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[n * n];
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x - c) / c, dy = (y - c) / c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * (3f - 2f * a);
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels(px);
            t.Apply(true);
            return t;
        }

        private float R(float a, float b) { return a + (float)rng.NextDouble() * (b - a); }

        /// <summary>地面高度（解析地形 + 台地），贴地尘环/贴花落点用。</summary>
        private static float GroundY(float x, float z) { return P1Terrain.HeightAt(x, z) + P1BattlefieldArt.TerrainHeight(x, z); }

        private void Spawn(Pool pool, Vector3 pos, Vector3 vel, float size0, float size1, float life, Color col, float drag, float gravity, float spin)
        {
            if (!ready || pool == null) return;
            Puff p = pool.items[pool.cursor];
            if (p.active) { if (pool == smoke) SmokeOverwriteActive++; else if (pool == column) ColumnOverwriteActive++; }   // VISUAL-12：只读诊断计数（池溢出监测），不改行为
            pool.cursor = (pool.cursor + 1) % pool.items.Length;
            p.active = true;
            p.vel = vel;
            p.ttl = life;
            p.life = life;
            p.size0 = size0;
            p.size1 = size1;
            p.color = col;
            p.drag = drag;
            p.gravity = gravity;
            p.spin = spin;
            p.tr.position = pos;
            p.tr.localScale = Vector3.one * size0;
            p.roll = 0f;
            if (pool.isDecal) p.tr.rotation = Quaternion.Euler(90f, R(0f, 360f), 0f);
            else if (!pool.flat)
            {
                // VISUAL-13 ①：非贴地快照牌出生即朝向主相机（flat 贴地池保持 Euler(90,0,0) 平铺）
                if (BillboardFaceCamera && !bbCamValid) CacheBillboardCamera();
                p.tr.rotation = PuffRotation(0f);
            }
            p.tr.gameObject.SetActive(true);
            Apply(p, 0f);
        }

        /// <summary>贴花专用：地面平铺、随机朝向，life 秒后淡出。</summary>
        private void SpawnDecal(Pool pool, Vector3 pos, float size, float life, Color col)
        {
            if (pool == null) return;
            Spawn(pool, pos, Vector3.zero, size, size, life, col, 0f, 0f, 0f);
            DecalCount++;
        }

        private void Schedule(int poolId, float delay, Vector3 pos, Vector3 vel, float s0, float s1, float life, Color col, float drag, float grav, float spin)
        {
            if (pending == null) return;
            pending[pendingCursor] = new PendingSpawn
            {
                active = true, delay = delay, poolId = poolId, pos = pos, vel = vel,
                s0 = s0, s1 = s1, life = life, col = col, drag = drag, grav = grav, spin = spin
            };
            pendingCursor = (pendingCursor + 1) % pending.Length;
        }

        private Pool PoolById(int id)
        {
            switch (id)
            {
                case 0: return smoke;
                case 1: return dust;
                case 2: return spark;
                case 3: return blast;
                case 4: return trail;
                case 5: return flash;
                case 6: return ring;
                case 7: return debris;
                case 8: return column;
                default: return null;
            }
        }

        private void Apply(Puff p, float k)
        {
            Color c = p.color;
            if (p.pool != null && p.pool.isDecal)
            {
                // 贴花：快速淡入（前 ~12% 寿命）→ 长保持 → 最后 3 s 淡出。
                float fadeIn = Mathf.Clamp01(k * 9f);
                float fadeOut = Mathf.Clamp01(p.ttl / 3.0f);
                c.a = p.color.a * fadeIn * fadeOut;
            }
            else
            {
                c.a = p.color.a * Mathf.Clamp01(k * 1.6f) * Mathf.Clamp01((1f - k) * 3.2f + 0.15f);
            }
            if (p.mat != null)
            {
                p.mat.color = c;
                if (p.mat.HasProperty("_BaseColor")) p.mat.SetColor("_BaseColor", c);
            }
            mpb.SetColor("_Color", c);
            mpb.SetColor("_RendererColor", Color.white);
            mpb.SetColor("_BaseColor", c);
            Pool pl = p.pool;
            if (pl != null && pl.frames > 1)
            {
                // 4×4 图集翻页：帧序 从左到右、从上到下（贴图第 0 行在 v 顶部）。
                int f = Mathf.Min(pl.frames - 1, (int)(k * pl.frames));
                int col = f % 4, row = f / 4;
                mpb.SetVector("_MainTex_ST", new Vector4(0.25f, 0.25f, col * 0.25f, (3 - row) * 0.25f));
                mpb.SetFloat("_Dissolve", Mathf.Lerp(pl.dis0, pl.dis1, k));
            }
            else
            {
                mpb.SetVector("_MainTex_ST", new Vector4(1f, 1f, 0f, 0f));
                mpb.SetFloat("_Dissolve", pl != null ? Mathf.Lerp(pl.dis0, pl.dis1, k) : 0.35f);
            }
            p.rend.SetPropertyBlock(mpb);
        }

        /// <summary>枪口硝烟：真实开火事件时在逻辑枪口点喷出淡烟，沿射向飘散。</summary>
        public void Muzzle(Vector3 origin, Vector3 dir)
        {
            if (!ready) return;
            int q = Quality;
            if (q <= QualityOff) return;
            // 枪口焰（短促高亮，v1.51：在默认 RTS 缩放下也能看到一点橙色火光）
            Spawn(flash, origin + dir * 0.22f, dir * R(0.6f, 1.2f), R(0.45f, 0.62f), R(0.85f, 1.15f), R(0.07f, 0.11f),
                new Color(1f, 0.86f, 0.58f, 1f), 1.5f, 0f, 0f);
            int smokeCount = CountForQuality(2, q);
            // 枪口硝烟（RTS 俯视缩放下需 ≥1 m 才可辨认；v1.51 再提亮并放大到 1.2-1.7 m）
            for (int i = 0; i < smokeCount; i++)
            {
                Vector3 v = dir * R(1.1f, 2.2f) + new Vector3(R(-0.2f, 0.2f), R(0.2f, 0.5f), R(-0.2f, 0.2f));
                Spawn(smoke, origin + dir * R(0.08f, 0.35f), v, R(0.50f, 0.68f), R(1.20f, 1.70f), R(0.45f, 0.70f),
                    new Color(0.93f, 0.93f, 0.90f, R(0.62f, 0.80f)), 3.2f, -0.15f, R(-60f, 60f));
            }
        }

        /// <summary>R37 坦克主炮炮口：更大的火球 + 浓烟 + 火星。VISUAL-05：星芒爆闪 + 火球翻页 + 贴地冲击尘。</summary>
        public void TankMuzzle(Vector3 origin, Vector3 dir)
        {
            MuzzleCount++;
            LastMuzzlePos = new Vector3(origin.x, origin.y, origin.z);
            if (!ready) return;
            int q = Quality;
            if (q <= QualityOff) return;
            // ① 炮口爆闪（星芒贴图，Additive）
            Spawn(flash, origin + dir * 0.55f, dir * R(1.2f, 2.0f), R(1.4f, 1.8f), R(2.8f, 3.4f), R(0.07f, 0.11f),
                new Color(1f, 0.93f, 0.78f, 1f), 2.0f, 0f, 0f);
            // ② 炮口火球（FireAtlas 翻页）
            int nf = CountForQuality(2, q);
            for (int i = 0; i < nf; i++)
            {
                Spawn(blast, origin + dir * R(0.4f, 0.9f), dir * R(2.0f, 3.8f) + Vector3.up * R(0f, 0.4f),
                    R(0.95f, 1.25f), R(2.1f, 2.7f), R(0.20f, 0.30f),
                    i == 0 ? new Color(1f, 0.96f, 0.86f, 1f) : new Color(1f, 0.86f, 0.68f, 1f), 2.2f, 0f, R(-24f, 24f));
            }
            // ③ 炮口烟团（SmokeAtlas 翻页）
            int n = CountForQuality(5, q);
            for (int i = 0; i < n; i++)
            {
                Vector3 v = dir * R(1.8f, 3.6f) + new Vector3(R(-0.4f, 0.4f), R(0.25f, 0.7f), R(-0.4f, 0.4f));
                Spawn(smoke, origin + dir * R(0.2f, 0.8f), v, R(0.85f, 1.15f), R(2.2f, 2.9f), R(0.8f, 1.25f),
                    new Color(0.86f, 0.85f, 0.81f, R(0.72f, 0.88f)), 3.0f, -0.2f, R(-70f, 70f));
            }
            // ④ 炮口贴地冲击尘（侧向）
            int nd = CountForQuality(3, q);
            for (int i = 0; i < nd; i++)
            {
                Vector3 side = new Vector3(R(-1f, 1f), 0f, R(-1f, 1f)).normalized * R(1.6f, 3.0f);
                Spawn(dust, new Vector3(origin.x, Mathf.Max(0.1f, origin.y - 0.9f), origin.z) + side * 0.4f, side + Vector3.up * R(0.2f, 0.5f),
                    R(0.6f, 0.8f), R(1.5f, 2.1f), R(0.55f, 0.9f), new Color(0.78f, 0.70f, 0.56f, R(0.50f, 0.68f)), 3.0f, -0.2f, R(-60f, 60f));
            }
            // ⑤ 火星
            int ns = CountForQuality(4, q);
            for (int i = 0; i < ns; i++)
            {
                Vector3 v = dir * R(2.5f, 5.0f) + new Vector3(R(-1.2f, 1.2f), R(0.3f, 1.2f), R(-1.2f, 1.2f));
                Spawn(spark, origin, v, R(0.22f, 0.32f), R(0.06f, 0.10f), R(0.16f, 0.30f), new Color(1f, 0.80f, 0.42f, 1f), 1.0f, 3.5f, 0f);
            }
        }

        /// <summary>R37 炮弹尾迹：飞行途中每隔一小段时间留下的一团淡烟。</summary>
        public void ShellTrail(Vector3 pos)
        {
            if (!ready) return;
            if (Quality <= QualityOff) return;
            Spawn(trail, pos, new Vector3(R(-0.15f, 0.15f), R(0.05f, 0.25f), R(-0.15f, 0.15f)), R(0.38f, 0.50f), R(1.05f, 1.40f), R(0.34f, 0.50f),
                new Color(0.86f, 0.86f, 0.84f, R(0.42f, 0.58f)), 2.6f, -0.05f, R(-40f, 40f));
        }

        /// <summary>R37 残骸黑烟：被击毁的装甲单位持续冒出的浓烟柱（约 4.5 s）。VISUAL-05：翻页烟 + 更长寿命/更大体积。</summary>
        public void SmokeColumn(Vector3 pos)
        {
            if (!ready) return;
            if (Quality <= QualityOff) return;
            Spawn(smoke, pos + new Vector3(R(-0.25f, 0.25f), 0f, R(-0.25f, 0.25f)), new Vector3(R(-0.25f, 0.25f), R(1.4f, 2.2f), R(-0.25f, 0.25f)),
                R(0.95f, 1.30f), R(2.9f, 3.8f), R(1.5f, 2.3f), new Color(0.18f, 0.175f, 0.17f, R(0.74f, 0.90f)), 0.6f, -0.18f, R(-30f, 30f));
        }

        /// <summary>落点尘土 / 火花：命中物体或近失时在真实落点扬起尘团（非血肉目标带少量火花）。</summary>
        public void Impact(Vector3 point, Vector3 dir, bool softTarget)
        {
            if (!ready) return;
            int q = Quality;
            if (q <= QualityOff) return;
            int n = CountForQuality(softTarget ? 3 : 5, q);
            for (int i = 0; i < n; i++)
            {
                Vector3 v = -dir * R(0.2f, 0.8f) + new Vector3(R(-0.8f, 0.8f), R(0.5f, 1.4f), R(-0.8f, 0.8f));
                Spawn(dust, point + new Vector3(R(-0.1f, 0.1f), R(0f, 0.12f), R(-0.1f, 0.1f)), v, R(0.42f, 0.58f), R(1.25f, 1.75f), R(0.50f, 0.80f),
                    new Color(0.88f, 0.79f, 0.60f, R(0.66f, 0.86f)), 3.0f, -0.35f, R(-70f, 70f));
            }
            if (!softTarget)
            {
                // 硬目标命中：小爆闪 + 4 颗火星
                Spawn(flash, point, Vector3.zero, R(0.45f, 0.65f), R(1.05f, 1.45f), R(0.05f, 0.08f), new Color(1f, 0.92f, 0.78f, 1f), 1f, 0f, 0f);
                int ns = CountForQuality(4, q);
                for (int i = 0; i < ns; i++)
                {
                    Vector3 v = -dir * R(1.2f, 2.4f) + new Vector3(R(-1.2f, 1.2f), R(0.6f, 1.9f), R(-1.2f, 1.2f));
                    Spawn(spark, point, v, R(0.20f, 0.30f), R(0.07f, 0.11f), R(0.16f, 0.28f), new Color(1f, 0.84f, 0.45f, 1f), 1.2f, 3.2f, 0f);
                }
            }
        }

        /// <summary>阵亡扬尘：单位倒地时在地面扬起一圈尘土（纯视觉）。</summary>
        public void Casualty(Vector3 groundPos)
        {
            if (!ready) return;
            int q = Quality;
            if (q <= QualityOff) return;
            int n = CountForQuality(5, q);
            for (int i = 0; i < n; i++)
            {
                float a = R(0f, Mathf.PI * 2f);
                Vector3 v = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * R(0.4f, 1.0f) + Vector3.up * R(0.2f, 0.55f);
                Spawn(dust, groundPos + new Vector3(Mathf.Cos(a) * 0.3f, 0.14f, Mathf.Sin(a) * 0.3f), v, R(0.55f, 0.74f), R(1.55f, 2.15f), R(0.65f, 1.05f),
                    new Color(0.86f, 0.77f, 0.60f, R(0.62f, 0.80f)), 3.0f, -0.25f, R(-50f, 50f));
            }
        }

        /// <summary>
        /// R37 炮弹爆炸（纯视觉；伤害由 P1TankSystem 按逻辑半径结算，与粒子无关）：
        /// 火球闪光 + 黑烟柱 + 地面扬尘环 + 飞溅火星。
        /// VISUAL-05：多阶段分层（爆闪 → 火球翻页 → 冲击尘环 → 抛土 → 烟柱 → 烟团 → 扬尘 → 火星 → 错峰残烟 → 烧痕/弹坑贴花）。
        /// </summary>
        public void Explosion(Vector3 groundPoint, float radius)
        {
            ExplosionCount++;
            LastExplosionPos = new Vector3(groundPoint.x, 0.25f, groundPoint.z);
            if (!ready) return;
            int q = Quality;
            if (q <= QualityOff) return;
            float p = Mathf.Clamp(radius / 3.5f, 0.6f, 1.6f);
            Vector3 c = new Vector3(groundPoint.x, 0.25f, groundPoint.z);
            float gy = GroundY(groundPoint.x, groundPoint.z);

            // ---- ① 0–0.1 s 瞬时爆闪（星芒贴图 Additive）----
            // VISUAL-07（关 V06-D1）：原 2.4p→5.4p / life 0.07–0.11 / 顶点色 α=1.0 在 1080p 下糊成占满画面的大块纯白（f00 采样 35.5% 像素纯白）。
            // 第一版收到 1.9p→3.5p / α 0.58 仍 16.1% 纯白 → 再收到 1.25p→2.1p（次闪 0.95p→1.5p）、α 0.38/0.24，时长同前（≤0.1 s）。
            int nfl = CountForQuality(2, q);
            for (int i = 0; i < nfl; i++)
            {
                Spawn(flash, c + Vector3.up * (0.40f + 0.24f * i) + new Vector3(R(-0.2f, 0.2f), 0f, R(-0.2f, 0.2f)), Vector3.up * R(0.2f, 0.6f),
                    (i == 0 ? 1.25f : 0.95f) * p, (i == 0 ? 2.1f : 1.5f) * p, i == 0 ? R(0.070f, 0.090f) : R(0.055f, 0.075f),
                    i == 0 ? new Color(1f, 0.97f, 0.88f, 0.38f) : new Color(1f, 0.84f, 0.58f, 0.24f), 2.0f, 0f, 0f);
            }
            // ---- ② 0–0.6 s 火球（FireAtlas 16 帧演化）：2 核心 + 3 外焰 ----
            int nb = CountForQuality(5, q);
            for (int i = 0; i < nb; i++)
            {
                Vector3 off = new Vector3(R(-0.45f, 0.45f) * p, R(0.05f, 0.60f), R(-0.45f, 0.45f) * p);
                bool core = i < 2;
                Vector3 v = new Vector3(R(-0.4f, 0.4f), R(1.0f, 2.2f), R(-0.4f, 0.4f));
                Spawn(blast, c + off, v,
                    (core ? R(1.5f, 1.9f) : R(1.1f, 1.5f)) * p, (core ? R(3.0f, 3.8f) : R(2.3f, 2.9f)) * p,
                    core ? R(0.30f, 0.42f) : R(0.42f, 0.62f),
                    core ? new Color(1f, 0.96f, 0.86f, 1f) : new Color(1f, 0.88f, 0.72f, 1f), 1.2f, 0.6f, R(-30f, 30f));
            }
            // ---- ③ 0–0.6 s 贴地冲击尘环（RingTex 平铺扩张）----
            Spawn(ring, new Vector3(groundPoint.x, gy + 0.05f, groundPoint.z), Vector3.zero, 1.2f * p, 7.6f * p, 0.52f,
                new Color(0.86f, 0.80f, 0.68f, R(0.80f, 0.94f)), 0f, 0f, 0f);
            if (q >= QualityHigh)
                Spawn(ring, new Vector3(groundPoint.x, gy + 0.06f, groundPoint.z), Vector3.zero, 0.8f * p, 4.8f * p, 0.36f,
                    new Color(0.94f, 0.90f, 0.82f, R(0.62f, 0.78f)), 0f, 0f, 0f);
            // ---- ④ 0–1.0 s 泥土/碎石抛射 ----
            int nde = CountForQuality(10, q);
            for (int i = 0; i < nde; i++)
            {
                float a = R(0f, Mathf.PI * 2f);
                Vector3 v = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * R(1.8f, 5.2f) * p + Vector3.up * R(3.4f, 7.4f) * p;
                Spawn(debris, new Vector3(groundPoint.x + Mathf.Cos(a) * 0.4f, gy + 0.22f, groundPoint.z + Mathf.Sin(a) * 0.4f), v,
                    R(0.18f, 0.30f) * Mathf.Sqrt(p), R(0.05f, 0.09f), R(0.60f, 1.00f), new Color(0.32f, 0.26f, 0.19f, 0.95f), 0.4f, 15.0f, R(-180f, 180f));
            }
            // ---- ⑤ 0.05–2.8 s 上升烟柱（SmokeAtlas 翻页，由暖灰渐变到亮暖灰）----
            // VISUAL-07（关 V06-D2）：原 (0.30,0.28,0.25)→(0.60,0.56,0.50) 在 1080p+线性空间下烟柱偏暗成一团深褐；
            // 提亮并拉大深浅层次（底部暖灰 → 顶部亮灰），尺寸略收。
            int ncol = CountForQuality(7, q);
            for (int i = 0; i < ncol; i++)
            {
                Spawn(column, c + new Vector3(R(-0.45f, 0.45f) * p, R(0.4f, 1.2f) + i * 0.22f, R(-0.45f, 0.45f) * p),
                    new Vector3(R(-0.25f, 0.25f), R(1.6f, 2.8f), R(-0.25f, 0.25f)), R(1.10f, 1.45f) * p, R(2.5f, 3.4f) * p, R(1.9f, 3.0f),
                    Color.Lerp(new Color(0.46f, 0.39f, 0.32f, 0.74f), new Color(0.80f, 0.74f, 0.66f, 0.56f), i / (float)Mathf.Max(1, ncol - 1)),
                    0.9f, -0.10f, R(-25f, 25f));
            }
            // ---- ⑥ 0–2.2 s 烟团包围（SmokeAtlas，从火球周围翻滚扩散）----
            // VISUAL-07（关 V06-D2）：分层取色——底层 3 团偏暖土色（尘/余烬反光），往上层逐团由中灰升到亮灰（值 0.42→0.80，抖动 ±0.05），
            // α 由 0.60–0.82 降到 0.46–0.62（叠 9 层后仍能看到层次而非一坨纯黑），尺寸 1.15–1.55p→3.2–4.5p 收到 1.05–1.40p→2.5–3.4p。
            int ns = CountForQuality(9, q);
            for (int i = 0; i < ns; i++)
            {
                float a = R(0f, Mathf.PI * 2f);
                bool low = i < 3;
                Vector3 v = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * R(0.3f, 1.1f) + Vector3.up * (low ? R(0.5f, 1.1f) : R(1.1f, 2.4f));
                float tf = i / (float)Mathf.Max(1, ns - 1);
                float g0 = Mathf.Lerp(0.42f, 0.80f, tf) + R(-0.05f, 0.05f);
                Color sc = new Color(g0, g0 * 0.95f, g0 * 0.88f, Mathf.Lerp(0.46f, 0.62f, tf));
                if (low) sc = Color.Lerp(sc, new Color(0.86f, 0.70f, 0.50f, sc.a), 0.55f);
                Spawn(smoke, c + new Vector3(R(-0.6f, 0.6f) * p, low ? R(0.15f, 0.45f) : R(0.45f, 1.0f), R(-0.6f, 0.6f) * p), v,
                    R(1.05f, 1.40f) * p, R(2.5f, 3.4f) * p, R(1.2f, 2.0f), sc, 1.4f, -0.28f, R(-35f, 35f));
            }
            // ---- ⑦ 地面扬尘环（SmokeAtlas 尘色）----
            int nd = CountForQuality(10, q);
            for (int i = 0; i < nd; i++)
            {
                float a = (i / (float)Mathf.Max(1, nd)) * Mathf.PI * 2f + R(-0.2f, 0.2f);
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Spawn(dust, new Vector3(groundPoint.x, gy + 0.15f, groundPoint.z) + dir * R(0.5f, 1.0f) * p, dir * R(2.6f, 4.8f) + Vector3.up * R(0.3f, 0.9f),
                    R(0.75f, 1.0f) * p, R(2.1f, 3.0f) * p, R(0.75f, 1.25f), new Color(0.74f, 0.66f, 0.52f, R(0.66f, 0.84f)), 2.8f, -0.2f, R(-50f, 50f));
            }
            // ---- ⑧ 飞溅火星 ----
            int nk = CountForQuality(10, q);
            for (int i = 0; i < nk; i++)
            {
                float a = R(0f, Mathf.PI * 2f);
                Vector3 v = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * R(1.5f, 4.5f) + Vector3.up * R(2.5f, 6.0f);
                Spawn(spark, c + Vector3.up * 0.2f, v, R(0.28f, 0.42f), R(0.07f, 0.13f), R(0.35f, 0.70f),
                    i % 2 == 0 ? new Color(1f, 0.90f, 0.62f, 1f) : new Color(1f, 0.62f, 0.28f, 1f), 0.8f, 9.5f, 0f);
            }
            // ---- ⑨ 错峰残烟（0.45–1.3 s 后缓缓上飘、2.2–3.2 s 淡出；不齐灭）----
            // VISUAL-07（关 V06-D2）：残烟同步提亮 + 收尺寸（0.44→0.58 灰、α 0.46–0.64→0.34–0.50、2.8–3.9p→2.2–3.0p）。
            if (q >= QualityMedium)
            {
                int nr = CountForQuality(5, q);
                for (int i = 0; i < nr; i++)
                {
                    float a = R(0f, Mathf.PI * 2f);
                    float rr = R(0.4f, 1.6f) * p;
                    Schedule(0, R(0.45f, 1.30f),
                        new Vector3(groundPoint.x + Mathf.Cos(a) * rr, gy + R(0.4f, 1.1f), groundPoint.z + Mathf.Sin(a) * rr),
                        new Vector3(R(-0.2f, 0.2f), R(0.5f, 1.0f), R(-0.2f, 0.2f)),
                        R(1.0f, 1.4f) * p, R(2.2f, 3.0f) * p, R(2.2f, 3.2f),
                        new Color(0.58f, 0.55f, 0.50f, R(0.34f, 0.50f)), 0.7f, -0.08f, R(-20f, 20f));
                }
            }
            // ---- ⑩ 贴花：烧痕 + 弹坑（仅中/高档；6+6 池化，22–26 s 后淡出）----
            if (q >= QualityMedium)
            {
                SpawnDecal(decal, new Vector3(groundPoint.x, gy + 0.050f, groundPoint.z), R(4.8f, 6.4f) * p, R(18f, 26f), new Color(1f, 1f, 1f, 0.94f));
                SpawnDecal(crater, new Vector3(groundPoint.x, gy + 0.058f, groundPoint.z), R(2.3f, 3.0f) * p, R(20f, 28f), new Color(1f, 1f, 1f, 1f));
            }
        }

        /// <summary>VISUAL-01A：反装甲火箭发射——发射筒尾部后喷火焰 + 后喷烟 + 前向推烟（纯视觉）。VISUAL-05：星芒 + 火球翻页 + 烟团。</summary>
        public void RocketLaunch(Vector3 origin, Vector3 dir)
        {
            RocketLaunchCount++;
            if (!ready) return;
            int q = Quality;
            if (q <= QualityOff) return;
            Vector3 back = -dir;
            int nf = CountForQuality(3, q);
            for (int i = 0; i < nf; i++)
            {
                Vector3 v = back * R(2.2f, 4.2f) + new Vector3(R(-0.3f, 0.3f), R(0f, 0.3f), R(-0.3f, 0.3f));
                Spawn(flash, origin + back * 0.45f, v, R(0.55f, 0.85f), R(1.1f, 1.8f), R(0.08f, 0.13f), new Color(1f, 0.88f, 0.60f, 1f), 3.0f, 0f, 0f);
            }
            Spawn(blast, origin + back * 0.5f, back * R(2.0f, 3.0f), R(0.55f, 0.8f), R(1.4f, 1.9f), R(0.18f, 0.26f), new Color(1f, 0.90f, 0.74f, 1f), 2.0f, 0f, 0f);
            int ns = CountForQuality(5, q);
            for (int i = 0; i < ns; i++)
            {
                Vector3 v = back * R(1.6f, 3.4f) + new Vector3(R(-0.3f, 0.3f), R(0.1f, 0.45f), R(-0.3f, 0.3f));
                Spawn(smoke, origin + back * R(0.2f, 0.7f), v, R(0.6f, 0.85f), R(1.8f, 2.6f), R(0.55f, 0.9f),
                    new Color(0.82f, 0.82f, 0.80f, R(0.55f, 0.75f)), 2.6f, -0.12f, R(-50f, 50f));
            }
            Spawn(dust, origin + back * 0.5f + Vector3.down * 0.3f, back * R(2.5f, 4.0f) + Vector3.up * R(0.4f, 0.9f), 0.6f, 1.8f, 0.6f,
                new Color(0.72f, 0.64f, 0.50f, 0.6f), 2.6f, -0.15f, R(-40f, 40f));
        }

        private void UpdatePuffs(Pool pool, float dt)
        {
            if (pool == null) return;
            Puff[] items = pool.items;
            for (int i = 0; i < items.Length; i++)
            {
                Puff p = items[i];
                if (!p.active) continue;
                p.ttl -= dt;
                if (p.ttl <= 0f)
                {
                    p.active = false;
                    p.tr.gameObject.SetActive(false);
                    continue;
                }
                if (!pool.isDecal)
                {
                    Vector3 v = p.vel;
                    v.y -= p.gravity * dt;
                    v *= Mathf.Clamp01(1f - p.drag * dt);
                    p.vel = v;
                    p.tr.position += v * dt;
                    if (pool.flat)
                    {
                        // 贴地池（尘环）：保持 Euler(90,0,0) 平铺，仅绕自身法线自转（旧行为）
                        if (p.spin != 0f) p.tr.Rotate(0f, 0f, p.spin * dt, Space.Self);
                    }
                    else
                    {
                        // VISUAL-13 ①：真 billboard —— 面向主相机 + 累积自转 roll（修复前为固定 Euler(55,45,0) + 自转）
                        p.roll += p.spin * dt;
                        p.tr.rotation = PuffRotation(p.roll);
                    }
                }
                float k = 1f - p.ttl / p.life;
                float sz = Mathf.Lerp(p.size0, p.size1, k * (2f - k));
                p.tr.localScale = new Vector3(sz, sz, 1f);
                Apply(p, k);
            }
        }

        private void Update()
        {
            if (!ready) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            CacheBillboardCamera();   // VISUAL-13 ①：每帧取主相机朝向（相机平移/旋转/绕点旋转都实时跟随）
            // VISUAL-05：错峰延迟队列（爆炸残烟等）
            if (pending != null)
            {
                for (int i = 0; i < pending.Length; i++)
                {
                    if (!pending[i].active) continue;
                    pending[i].delay -= dt;
                    if (pending[i].delay > 0f) continue;
                    PendingSpawn s = pending[i];
                    pending[i].active = false;
                    Spawn(PoolById(s.poolId), s.pos, s.vel, s.s0, s.s1, s.life, s.col, s.drag, s.grav, s.spin);
                }
            }
            UpdatePuffs(smoke, dt);
            TickWreckBurn(dt);   // VISUAL-09：被毁载具燃烧残骸（火 + 黑烟柱）发射源推进
            TickV12(dt);         // VISUAL-12：被毁建筑残骸大烟柱发射源推进 + smoke/column 池活跃峰值统计（只读）
            UpdatePuffs(dust, dt);
            UpdatePuffs(spark, dt);
            UpdatePuffs(blast, dt);
            UpdatePuffs(trail, dt);
            UpdatePuffs(flash, dt);
            UpdatePuffs(ring, dt);
            UpdatePuffs(debris, dt);
            UpdatePuffs(column, dt);
            UpdatePuffs(decal, dt);
            UpdatePuffs(crater, dt);
        }
    }
}