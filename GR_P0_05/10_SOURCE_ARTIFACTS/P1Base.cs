using System.Collections.Generic;
using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>R40：基地建设核心规则（原创数值，纯函数部分可单测）。</summary>
    public static class P1BaseRules
    {
        public const int KindHq = 0, KindFob = 1, KindBarracks = 2;
        // R42：生产与科技建筑（装甲工厂 / 炮兵工厂 / 研究中心）
        public const int KindArmorFactory = 3, KindArtilleryFactory = 4, KindResearchCenter = 5;
        public const int BuildingKindCount = 6;

        public const int CostFob = 120;
        public const int CostBarracks = 90;
        public const int CostArmorFactory = 120;
        public const int CostArtilleryFactory = 110;
        public const int CostResearchCenter = 100;
        public const float BuildTimeFob = 10f;
        public const float BuildTimeBarracks = 8f;
        public const float BuildTimeArmorFactory = 10f;
        public const float BuildTimeArtilleryFactory = 9f;
        public const float BuildTimeResearchCenter = 8f;
        public const float HpHq = 1200f;
        public const float HpFob = 600f;
        public const float HpBarracks = 420f;
        public const float HpArmorFactory = 520f;
        public const float HpArtilleryFactory = 480f;
        public const float HpResearchCenter = 400f;
        public const float Footprint = 3.2f;          // 建筑占地半宽（m）
        public const float HqBuildRadius = 30f;       // HQ 周围可建造半径
        public const float FobBuildRadius = 26f;      // FOB 周围可建造半径
        public const float MinFobDistFromHq = 18f;    // FOB 不能贴着 HQ 造
        public const float MapMinX = 6f, MapMaxX = 114f, MapMinZ = 8f, MapMaxZ = 72f;

        public const int InitialSupply = 300;
        public const int InitialManpower = 12;
        public const int TruckLoad = 60;              // 每趟送达补给
        public const float TruckSpeed = 4.2f;
        public const float TruckHp = 80f;
        public const float EngSpeed = 2.6f;
        public const float EngHp = 120f;

        public const int InfSupply = 50, InfManpower = 4;
        public const float InfTime = 6f;
        public const int UnitCap = 24;                // 部队上限（每名步兵 1）

        // ---- R41：经济与后勤 ----
        public const int FobCapPer = 6;                 // 每个已建成 FOB 提供的前线部队上限
        public const int MaxUnitCap = 48;
        public const int CaptureMinUnits = 2;           // 控制中央广场所需最少存活单位
        public const float CaptureRadius = 7f;
        public const float CaptureIncomeInterval = 5f;  // 收益结算周期
        public const int CaptureIncomeSupply = 15, CaptureIncomeManpower = 1;
        public const float ResupplyRadiusFob = 14f, ResupplyRadiusHq = 10f;
        public const float AiRedThinkInterval = 1f;
        public const float AiRedFobX = 68f, AiRedFobZ = 58f, AiRedBarracksX = 80f, AiRedBarracksZ = 58f;
        // R42：红方 AI 工厂点位（均在红 HQ(88,58) 建造半径 30 m 内、平地、不压道路、不与既有建筑/高地重叠）
        public const float AiRedArmorX = 86f, AiRedArmorZ = 66f;      // （避开 (80,71) 的灰盒民房与中北高地）
        public const float AiRedArtilleryX = 93f, AiRedArtilleryZ = 67f;
        // R43-A：红方 AI 研究中心点位（红 HQ(88,58) 建造半径 30 m 内、平地、不压道路、不与既有建筑/民房/高地重叠；含 3 个候选）
        public const float AiRedResearchX = 96f, AiRedResearchZ = 58f;
        public static readonly float[] AiRedResearchXs = { 96f, 95f, 100f };
        public static readonly float[] AiRedResearchZs = { 58f, 50f, 64f };
        public const int AiRedResearchPlaceBuffer = 30;     // 建研究中心时保留的补给缓冲
        public const int AiRedMaxTanks = 4;      // AI 自产坦克上限（含初始 1 辆，防止无脑爆兵）
        public const int AiRedMaxGuns = 2;       // AI 自产野战炮上限（含初始 1 门）

        // ---- R42：生产与科技（与玩家/红 AI 共用同一套规则） ----
        public const int UnitInfantry = 100, UnitTank = 101, UnitFieldGun = 102, UnitHowitzer = 103, UnitMlrs = 104;
        public const int QueueCap = 4;                 // 每阵营生产队列长度上限
        public const int VehicleCapPerTeam = 4;        // 每阵营装甲+炮兵单位上限（含开局 1 坦克 + 1 野战炮）→ 最多再生产 2 台
        public const int TankSupply = 150;
        public const float TankTime = 12f;
        public const int FieldGunSupply = 120;
        public const float FieldGunTime = 10f;
        public const int HowitzerSupply = 200;
        public const float HowitzerTime = 14f;
        public const int MlrsSupply = 260;
        public const float MlrsTime = 16f;

        public static string KindKey(int kind)
        {
            switch (kind)
            {
                case KindHq: return "hq";
                case KindFob: return "fob";
                case KindBarracks: return "barracks";
                case KindArmorFactory: return "armor_factory";
                case KindArtilleryFactory: return "artillery_factory";
                case KindResearchCenter: return "research_center";
            }
            return "unknown";
        }

        public static string KindLabel(int kind)
        {
            switch (kind)
            {
                case KindHq: return "总部";
                case KindFob: return "前线基地";
                case KindBarracks: return "兵营";
                case KindArmorFactory: return "装甲工厂";
                case KindArtilleryFactory: return "炮兵工厂";
                case KindResearchCenter: return "研究中心";
            }
            return "未知建筑";
        }

        public static string KindNameSuffix(int kind)
        {
            switch (kind)
            {
                case KindHq: return "HQ";
                case KindFob: return "FOB";
                case KindBarracks: return "Barracks";
                case KindArmorFactory: return "ArmorFactory";
                case KindArtilleryFactory: return "ArtilleryFactory";
                case KindResearchCenter: return "ResearchCenter";
            }
            return "Bld";
        }

        public static int CostOf(int kind)
        {
            switch (kind)
            {
                case KindFob: return CostFob;
                case KindBarracks: return CostBarracks;
                case KindArmorFactory: return CostArmorFactory;
                case KindArtilleryFactory: return CostArtilleryFactory;
                case KindResearchCenter: return CostResearchCenter;
            }
            return 0;
        }

        public static float BuildTimeOf(int kind)
        {
            switch (kind)
            {
                case KindFob: return BuildTimeFob;
                case KindBarracks: return BuildTimeBarracks;
                case KindArmorFactory: return BuildTimeArmorFactory;
                case KindArtilleryFactory: return BuildTimeArtilleryFactory;
                case KindResearchCenter: return BuildTimeResearchCenter;
            }
            return 8f;
        }

        public static float HpOf(int kind)
        {
            switch (kind)
            {
                case KindHq: return HpHq;
                case KindFob: return HpFob;
                case KindBarracks: return HpBarracks;
                case KindArmorFactory: return HpArmorFactory;
                case KindArtilleryFactory: return HpArtilleryFactory;
                case KindResearchCenter: return HpResearchCenter;
            }
            return HpBarracks;
        }

        /// <summary>该建筑是否为生产建筑（可被摧毁后中断队列）。</summary>
        public static bool IsProductionBuilding(int kind)
        {
            return kind == KindBarracks || kind == KindArmorFactory || kind == KindArtilleryFactory;
        }

        // ---- 生产单位定义 ----
        public static bool UnitImplemented(int unitKind)
        {
            // 自行火炮 / 多管火箭炮：暂无对应战斗单位 → 不允许入队（不生成没有战斗功能的展示单位）
            return unitKind == UnitInfantry || unitKind == UnitTank || unitKind == UnitFieldGun;
        }

        public static string UnitKey(int unitKind)
        {
            switch (unitKind)
            {
                case UnitInfantry: return "infantry_squad";
                case UnitTank: return "main_battle_tank";
                case UnitFieldGun: return "field_gun";
                case UnitHowitzer: return "howitzer";
                case UnitMlrs: return "mlrs";
            }
            return "unknown";
        }

        public static string UnitName(int unitKind)
        {
            switch (unitKind)
            {
                case UnitInfantry: return "步兵班";
                case UnitTank: return "主战坦克";
                case UnitFieldGun: return "野战炮";
                case UnitHowitzer: return "自行火炮";
                case UnitMlrs: return "多管火箭炮";
            }
            return "未知单位";
        }

        public static int UnitSupplyCost(int unitKind)
        {
            switch (unitKind)
            {
                case UnitInfantry: return InfSupply;
                case UnitTank: return TankSupply;
                case UnitFieldGun: return FieldGunSupply;
                case UnitHowitzer: return HowitzerSupply;
                case UnitMlrs: return MlrsSupply;
            }
            return 0;
        }

        public static int UnitManpowerCost(int unitKind)
        {
            return unitKind == UnitInfantry ? InfManpower : 0;
        }

        public static float UnitTime(int unitKind)
        {
            switch (unitKind)
            {
                case UnitInfantry: return InfTime;
                case UnitTank: return TankTime;
                case UnitFieldGun: return FieldGunTime;
                case UnitHowitzer: return HowitzerTime;
                case UnitMlrs: return MlrsTime;
            }
            return 1f;
        }

        /// <summary>生产该单位所需的已建成建筑类型。</summary>
        public static int UnitBuildingKind(int unitKind)
        {
            switch (unitKind)
            {
                case UnitInfantry: return KindBarracks;
                case UnitTank: return KindArmorFactory;
                case UnitFieldGun: return KindArtilleryFactory;
                case UnitHowitzer: return KindArtilleryFactory;
                case UnitMlrs: return KindArtilleryFactory;
            }
            return KindBarracks;
        }

        /// <summary>装甲/炮兵单位额外需要已建成 FOB（前线油弹补给前提）。</summary>
        public static bool UnitRequiresFob(int unitKind)
        {
            return unitKind == UnitTank || unitKind == UnitFieldGun || unitKind == UnitHowitzer || unitKind == UnitMlrs;
        }

        public static int VehicleCapFor(int team) { return VehicleCapPerTeam; }

        /// <summary>入队校验（纯函数）：返回 "" 可入队；否则原因键。</summary>
        public static string QueueRejectReason(bool unitImplemented, bool hasBuilding, string noBuildingReason, bool requiresFob, bool hasFob, bool queueFull, int supply, int cost, int manpowerNeeded, int manpower)
        {
            if (!unitImplemented) return "unit_unavailable";
            if (!hasBuilding) return noBuildingReason;
            if (requiresFob && !hasFob) return "requires_fob";
            if (queueFull) return "queue_busy";
            if (supply < cost) return "insufficient_supply";
            if (manpowerNeeded > 0 && manpower < manpowerNeeded) return "insufficient_manpower";
            return "";
        }

        /// <summary>纯函数：阵营部队上限 = 基础 24 + 6 × 已建成 FOB 数（封顶 48）。</summary>
        public static int UnitCapFor(int builtFobs) { return Mathf.Min(MaxUnitCap, UnitCap + FobCapPer * Mathf.Max(0, builtFobs)); }

        /// <summary>纯函数：广场控制方（-1 无人/争夺；0 蓝；1 红）。</summary>
        public static int ControlSide(int blueInZone, int redInZone)
        {
            bool b = blueInZone >= CaptureMinUnits, r = redInZone >= CaptureMinUnits;
            return b && !r ? 0 : (r && !b ? 1 : -1);
        }

        /// <summary>纯函数： HQ(10 m) / FOB(14 m) 补给范围内的单位可补弹。</summary>
        public static bool InResupplyRange(float dist, int ownerKind)
        {
            return dist <= (ownerKind == KindHq ? ResupplyRadiusHq : ResupplyRadiusFob);
        }

        // ---- R41 弹药与后勤 ----
        public const float ResupplyTickInterval = 0.8f;   // 每 0.8 s 补 1 发
        public const int ResupplyCostPerRound = 2;        // 每补 1 发消耗 2 补给
        public const float TruckRespawnDelay = 12f;       // 卡车被毁后 12 s 从 HQ 重新派车

        public static float Flat(float ax, float az, float bx, float bz)
        {
            float dx = ax - bx, dz = az - bz;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        /// <summary>纯函数：主干道/环路/纵向道路走廊（建筑不得压在道路与出入口上）。</summary>
        public static bool IsRoadCorridor(float x, float z)
        {
            if (z >= 35.8f && z <= 44.2f && x >= 0f && x <= 120f) return true;            // 主路
            if (z >= 23.2f && z <= 28.8f && x >= 30f && x <= 90f) return true;            // 北环路
            if (z >= 51.2f && z <= 56.8f && x >= 30f && x <= 90f) return true;            // 南环路
            if (x >= 31.2f && x <= 36.8f && z >= 23f && z <= 57f) return true;            // 纵向 x≈34
            if (x >= 57.2f && x <= 62.8f && z >= 23f && z <= 57f) return true;            // 纵向 x≈60
            if (x >= 83.2f && x <= 88.8f && z >= 23f && z <= 57f) return true;            // 纵向 x≈86
            if (Flat(x, z, 60f, 40f) <= 9.5f) return true;                               // 中央广场
            return false;
        }

        /// <summary>纯函数：点是否在可建造范围（HQ 或已建成 FOB 的半径内）。</summary>
        public static bool InBuildRange(float x, float z, float cx, float cz, float radius)
        {
            return Flat(x, z, cx, cz) <= radius;
        }

        public static bool CanAfford(int supply, int cost)
        {
            return supply >= cost;
        }

        public static bool Overlaps(float ax, float az, float bx, float bz, float footprintA, float footprintB)
        {
            return Flat(ax, az, bx, bz) < footprintA + footprintB;
        }

        /// <summary>纯函数：施工进度增量（1 名工程 1 倍速率）。</summary>
        public static float ProgressStep(float dt, float buildTime)
        {
            return dt / Mathf.Max(0.1f, buildTime);
        }

        /// <summary>纯函数：爆炸对建筑的线性衰减伤害。</summary>
        public static float AreaDamage(float dist, float radius, float maxDamage)
        {
            if (dist >= radius) return 0f;
            return maxDamage * (1f - dist / radius);
        }
    }

    /// <summary>R40：基地实体公共基类（总部/前线基地/兵营/工程/卡车）。</summary>
    public abstract class P1BaseEntity : MonoBehaviour
    {
        public int team;
        public string displayName;
        public float hp;
        public float maxHp;
        public bool alive = true;
        public abstract void ApplyDamage(float dmg, string source, P1BaseSystem sys);
    }

    /// <summary>R40：可建造建筑（HQ / FOB / 兵营）。生命周期：蓝图(0)→施工中(1)→建成(2)→受损(3)→严重受损(4)→被摧毁(5)。</summary>
    public class P1Building : P1BaseEntity
    {
        public int kind;
        public int state;                 // 0 蓝图 1 施工中 2 建成 3 受损 4 严重受损 5 被摧毁
        public float progress;            // 0..1
        public bool hasEngineer;
        public float buildTime = 8f;
        public float yaw;
        public string modelVariant = "";   // GR-P0-04：R3 = P0-04 R2 返工资产；R2 = P0-03 R2 回退；空 = 旧版
        public int DamageBand { get { float k = hp / Mathf.Max(1f, maxHp); return k <= 0.3f ? 2 : (k <= 0.7f ? 1 : 0); } }

        private Transform modelRoot;      // 完整外观（建成后显示）
        public Transform ModelRoot { get { return modelRoot; } }
        private Transform siteRoot;       // 工地底板/蓝图角柱（始终可见直到被毁）
        private Transform progressRoot;   // 施工中临时框架（随进度升高）
        private P1BaseSystem sys;
        private float lastBand = -1f;
        private float progressLogged = -1f;

        public string KindLabel { get { return P1BaseRules.KindLabel(kind); } }
        public string StateLabel
        {
            get
            {
                if (state == 0) return "蓝图";
                if (state == 1) return "施工 " + Mathf.RoundToInt(progress * 100f) + "%";
                if (state == 2) return "建成";
                if (state == 3) return "受损";
                if (state == 4) return "严重受损";
                return "已摧毁";
            }
        }

        public void Setup(P1BaseSystem system, int kindId, int teamId, Vector3 pos, float rotYaw, float startProgress, float hpOverride)
        {
            sys = system;
            kind = kindId;
            team = teamId;
            yaw = rotYaw;
            displayName = (team == 0 ? "Blue_" : "Red_") + P1BaseRules.KindNameSuffix(kind);
            maxHp = hpOverride > 0f ? hpOverride : P1BaseRules.HpOf(kind);
            hp = maxHp;
            buildTime = P1BaseRules.BuildTimeOf(kind);
            transform.position = new Vector3(pos.x, P1Terrain.HeightAt(pos.x, pos.z), pos.z);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            BuildVisual();
            progress = Mathf.Clamp01(startProgress);
            state = progress >= 1f ? 2 : 0;   // R40 fix：开局 HQ（progress=1）必须是「建成」状态，否则不算建造范围/补给来源
            ApplyStateVisual();
        }

        private static Transform Box(Transform parent, string name, Vector3 lp, Vector3 ls, Material m, Vector3 le)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Collider c = go.GetComponent<Collider>();
            if (c != null) Destroy(c);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = lp;
            go.transform.localEulerAngles = le;
            go.transform.localScale = ls;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = m;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            return go.transform;
        }

        private void BuildVisual()
        {
            Material body = sys.Mat(team == 0 ? new Color(0.30f, 0.38f, 0.50f) : new Color(0.50f, 0.32f, 0.26f));
            Material roof = sys.Mat(team == 0 ? new Color(0.18f, 0.24f, 0.34f) : new Color(0.34f, 0.20f, 0.17f));
            Material dark = sys.Mat(new Color(0.12f, 0.12f, 0.13f));
            Material stripe = sys.Mat(team == 0 ? new Color(0.24f, 0.52f, 0.95f) : new Color(0.88f, 0.30f, 0.24f));
            Material site = sys.Mat(new Color(0.30f, 0.29f, 0.27f));

            GameObject sr = new GameObject("Site"); sr.transform.SetParent(transform, false); siteRoot = sr.transform;
            Box(siteRoot, "Plate", new Vector3(0f, 0.05f, 0f), new Vector3(6.4f, 0.08f, 6.4f), site, Vector3.zero);
            Box(siteRoot, "Post1", new Vector3(-3.0f, 0.55f, -3.0f), new Vector3(0.08f, 1.1f, 0.08f), stripe, Vector3.zero);
            Box(siteRoot, "Post2", new Vector3(3.0f, 0.55f, -3.0f), new Vector3(0.08f, 1.1f, 0.08f), stripe, Vector3.zero);
            Box(siteRoot, "Post3", new Vector3(-3.0f, 0.55f, 3.0f), new Vector3(0.08f, 1.1f, 0.08f), stripe, Vector3.zero);
            Box(siteRoot, "Post4", new Vector3(3.0f, 0.55f, 3.0f), new Vector3(0.08f, 1.1f, 0.08f), stripe, Vector3.zero);

            GameObject pr = new GameObject("Progress"); pr.transform.SetParent(transform, false); progressRoot = pr.transform;
            Box(progressRoot, "Frame", new Vector3(0f, 0.45f, 0f), new Vector3(5.2f, 0.8f, 4.6f), stripe, Vector3.zero);

            GameObject mr = new GameObject("Model"); mr.transform.SetParent(transform, false); modelRoot = mr.transform;
            // GR-P0-05：三座核心建筑优先加载 R4 定向精修版（独立资源目录，可逐级回退 R3 -> R2 -> 旧版 P0-02 资产）。
            // R4 资产由 Tools/Blender/P0_05 生成；旧版 FBX/材质/贴图完全保留，不覆盖。
            string kindName = P1BaseArtRules.KindName(kind);
            GameObject bldPrefab = null;
            string variant = "";
            bool coreFactory = kind == P1BaseRules.KindArmorFactory || kind == P1BaseRules.KindArtilleryFactory || kind == P1BaseRules.KindResearchCenter;
            if (coreFactory)
            {
                bldPrefab = Resources.Load<GameObject>("P1Buildings/R4/" + kindName + "_R4");
                if (bldPrefab != null) variant = "R4";
                if (bldPrefab == null)
                {
                    bldPrefab = Resources.Load<GameObject>("P1Buildings/R3/" + kindName + "_R3");
                    if (bldPrefab != null) variant = "R3";
                }
                if (bldPrefab == null)
                {
                    bldPrefab = Resources.Load<GameObject>("P1Buildings/R2/" + kindName + "_R2");
                    if (bldPrefab != null) variant = "R2";
                }
            }
            if (bldPrefab == null) bldPrefab = Resources.Load<GameObject>("P1Buildings/" + kindName);
            modelVariant = bldPrefab != null ? variant : "";
            if (bldPrefab != null)
            {
                GameObject binst = Instantiate(bldPrefab, modelRoot);
                binst.name = "ModelMesh";
                binst.transform.localPosition = Vector3.zero;
                // 保留 prefab 根节点的导入轴向旋转（Blender 直出单网格 FBX 根为 (270,0,0) 做 Z-up→Y-up），清成 identity 会让模型横躺。
                binst.transform.localRotation = bldPrefab.transform.localRotation;
                // R3/R4 统一收敛到 0.92 倍，与 8m 格网、单位体量和 6.4m 场地底板保持合理比例（仍显著大于旧 6.4m 壳体）。
                binst.transform.localScale = (variant == "R4" || variant == "R3") ? Vector3.one * 0.92f : Vector3.one;
                return;
            }
            if (kind == P1BaseRules.KindHq)
            {
                Box(modelRoot, "Hall", new Vector3(0f, 1.7f, 0f), new Vector3(5.8f, 3.2f, 4.6f), body, Vector3.zero);
                Box(modelRoot, "Roof", new Vector3(0f, 3.45f, 0f), new Vector3(6.2f, 0.3f, 5.0f), roof, Vector3.zero);
                Box(modelRoot, "Wing", new Vector3(3.9f, 1.1f, 0.6f), new Vector3(2.2f, 2.0f, 3.0f), body, Vector3.zero);
                Box(modelRoot, "Door", new Vector3(0f, 0.9f, -2.34f), new Vector3(1.1f, 1.8f, 0.12f), dark, Vector3.zero);
                Box(modelRoot, "Antenna", new Vector3(-2.4f, 4.6f, 1.9f), new Vector3(0.1f, 2.2f, 0.1f), dark, Vector3.zero);
                Box(modelRoot, "Flag", new Vector3(-2.4f, 5.6f, 1.9f), new Vector3(0.9f, 0.55f, 0.06f), stripe, Vector3.zero);
                Box(modelRoot, "Stripe", new Vector3(0f, 3.0f, -2.34f), new Vector3(4.6f, 0.22f, 0.12f), stripe, Vector3.zero);
            }
            else if (kind == P1BaseRules.KindFob)
            {
                Box(modelRoot, "Bunker", new Vector3(0f, 0.85f, 0f), new Vector3(5.0f, 1.7f, 4.2f), body, Vector3.zero);
                Box(modelRoot, "Lid", new Vector3(0f, 1.8f, 0f), new Vector3(5.4f, 0.28f, 4.6f), roof, Vector3.zero);
                Box(modelRoot, "SandbagFL", new Vector3(-2.7f, 0.35f, -2.4f), new Vector3(1.0f, 0.7f, 0.7f), roof, Vector3.zero);
                Box(modelRoot, "SandbagFR", new Vector3(2.7f, 0.35f, -2.4f), new Vector3(1.0f, 0.7f, 0.7f), roof, Vector3.zero);
                Box(modelRoot, "SandbagBR", new Vector3(2.7f, 0.35f, 2.4f), new Vector3(1.0f, 0.7f, 0.7f), roof, Vector3.zero);
                Box(modelRoot, "Mast", new Vector3(1.8f, 3.1f, 1.4f), new Vector3(0.09f, 2.6f, 0.09f), dark, Vector3.zero);
                Box(modelRoot, "Flag", new Vector3(1.8f, 4.2f, 1.4f), new Vector3(0.8f, 0.45f, 0.06f), stripe, Vector3.zero);
                Box(modelRoot, "Stripe", new Vector3(0f, 1.35f, -2.14f), new Vector3(4.2f, 0.22f, 0.12f), stripe, Vector3.zero);
            }
            else if (kind == P1BaseRules.KindArmorFactory)
            {
                // R42 装甲工厂：大跨度厂房 + 锯齿采光顶 + 卷帘大门 + 排烟烟囱 + 侧附楼
                Box(modelRoot, "Hall", new Vector3(0f, 1.3f, 0f), new Vector3(6.2f, 2.6f, 4.2f), body, Vector3.zero);
                Box(modelRoot, "RoofA", new Vector3(0f, 2.78f, -1.1f), new Vector3(6.5f, 0.22f, 2.1f), roof, new Vector3(14f, 0f, 0f));
                Box(modelRoot, "RoofB", new Vector3(0f, 2.78f, 1.1f), new Vector3(6.5f, 0.22f, 2.1f), roof, new Vector3(-14f, 0f, 0f));
                Box(modelRoot, "Skylight", new Vector3(0f, 3.05f, 0f), new Vector3(5.0f, 0.12f, 0.7f), dark, Vector3.zero);
                Box(modelRoot, "Gate", new Vector3(0f, 1.05f, -2.14f), new Vector3(3.6f, 2.0f, 0.12f), dark, Vector3.zero);
                Box(modelRoot, "GateStripe", new Vector3(0f, 2.2f, -2.14f), new Vector3(4.4f, 0.16f, 0.12f), stripe, Vector3.zero);
                Box(modelRoot, "Annex", new Vector3(3.6f, 0.9f, 0.9f), new Vector3(1.8f, 1.8f, 2.4f), body, Vector3.zero);
                Box(modelRoot, "Chimney", new Vector3(-2.7f, 3.4f, 1.4f), new Vector3(0.45f, 1.6f, 0.45f), dark, Vector3.zero);
            }
            else if (kind == P1BaseRules.KindArtilleryFactory)
            {
                // R42 炮兵工厂：双跨厂房 + 平顶 + 两扇大门 + 起重龙门架 + 阵营条带
                Box(modelRoot, "Hall", new Vector3(0f, 1.2f, 0f), new Vector3(6.2f, 2.4f, 4.2f), body, Vector3.zero);
                Box(modelRoot, "Roof", new Vector3(0f, 2.52f, 0f), new Vector3(6.6f, 0.24f, 4.6f), roof, Vector3.zero);
                Box(modelRoot, "DoorA", new Vector3(-1.6f, 1.0f, -2.14f), new Vector3(1.7f, 1.9f, 0.12f), dark, Vector3.zero);
                Box(modelRoot, "DoorB", new Vector3(1.6f, 1.0f, -2.14f), new Vector3(1.7f, 1.9f, 0.12f), dark, Vector3.zero);
                Box(modelRoot, "Stripe", new Vector3(0f, 2.1f, -2.14f), new Vector3(5.4f, 0.18f, 0.12f), stripe, Vector3.zero);
                Box(modelRoot, "GantryL", new Vector3(-2.9f, 1.6f, 2.5f), new Vector3(0.22f, 3.2f, 0.22f), dark, Vector3.zero);
                Box(modelRoot, "GantryR", new Vector3(2.9f, 1.6f, 2.5f), new Vector3(0.22f, 3.2f, 0.22f), dark, Vector3.zero);
                Box(modelRoot, "GantryTop", new Vector3(0f, 3.2f, 2.5f), new Vector3(6.0f, 0.22f, 0.22f), stripe, Vector3.zero);
            }
            else if (kind == P1BaseRules.KindResearchCenter)
            {
                // R42 研究中心：主楼 + 圆顶观测罩（叠层）+ 窗带 + 雷达板 + 天线
                Box(modelRoot, "Hall", new Vector3(0f, 1.15f, 0f), new Vector3(5.4f, 2.3f, 4.0f), body, Vector3.zero);
                Box(modelRoot, "Roof", new Vector3(0f, 2.42f, 0f), new Vector3(5.8f, 0.2f, 4.4f), roof, Vector3.zero);
                Box(modelRoot, "Dome1", new Vector3(-0.9f, 2.66f, 0.2f), new Vector3(2.2f, 0.32f, 2.2f), roof, Vector3.zero);
                Box(modelRoot, "Dome2", new Vector3(-0.9f, 2.96f, 0.2f), new Vector3(1.5f, 0.34f, 1.5f), roof, Vector3.zero);
                Box(modelRoot, "Dome3", new Vector3(-0.9f, 3.24f, 0.2f), new Vector3(0.8f, 0.26f, 0.8f), dark, Vector3.zero);
                Box(modelRoot, "WindowBand", new Vector3(0f, 1.5f, -2.02f), new Vector3(4.4f, 0.42f, 0.1f), dark, Vector3.zero);
                Box(modelRoot, "Door", new Vector3(-1.9f, 0.85f, -2.04f), new Vector3(0.9f, 1.7f, 0.12f), dark, Vector3.zero);
                Box(modelRoot, "Stripe", new Vector3(0f, 2.15f, -2.02f), new Vector3(5.0f, 0.16f, 0.1f), stripe, Vector3.zero);
                Box(modelRoot, "Dish", new Vector3(2.0f, 3.2f, 1.0f), new Vector3(0.16f, 1.3f, 0.16f), dark, Vector3.zero);
                Box(modelRoot, "DishPad", new Vector3(2.0f, 3.9f, 1.0f), new Vector3(1.3f, 0.9f, 0.1f), stripe, new Vector3(-28f, 22f, 0f));
            }
            else
            {
                Box(modelRoot, "Hall", new Vector3(0f, 1.15f, 0f), new Vector3(6.2f, 2.3f, 3.8f), body, Vector3.zero);
                Box(modelRoot, "RoofN", new Vector3(0f, 2.72f, -0.95f), new Vector3(6.6f, 0.16f, 2.3f), roof, new Vector3(24f, 0f, 0f));
                Box(modelRoot, "RoofS", new Vector3(0f, 2.72f, 0.95f), new Vector3(6.6f, 0.16f, 2.3f), roof, new Vector3(-24f, 0f, 0f));
                Box(modelRoot, "Door", new Vector3(-2.0f, 0.9f, -1.94f), new Vector3(0.9f, 1.6f, 0.12f), dark, Vector3.zero);
                Box(modelRoot, "Window1", new Vector3(0.8f, 1.35f, -1.94f), new Vector3(0.9f, 0.5f, 0.1f), dark, Vector3.zero);
                Box(modelRoot, "Window2", new Vector3(2.2f, 1.35f, -1.94f), new Vector3(0.9f, 0.5f, 0.1f), dark, Vector3.zero);
                Box(modelRoot, "Stripe", new Vector3(0f, 2.22f, -1.94f), new Vector3(5.6f, 0.18f, 0.1f), stripe, Vector3.zero);
            }
        }

        /// <summary>按 state/progress 切换外观（工地底板/角柱 → 施工框架随进度升高 → 完整外观；摧毁后只留残骸底板）。</summary>
        private void ApplyStateVisual()
        {
            bool built = state == 2 || state == 3 || state == 4;
            bool building = state == 0 || state == 1;
            if (modelRoot != null) modelRoot.gameObject.SetActive(built);
            if (progressRoot != null)
            {
                progressRoot.gameObject.SetActive(building);
                float k = Mathf.Clamp01(progress);
                progressRoot.localScale = new Vector3(Mathf.Lerp(0.35f, 1f, k), Mathf.Lerp(0.35f, 1.0f, k), Mathf.Lerp(0.35f, 1f, k));
            }
            if (siteRoot != null)
            {
                siteRoot.gameObject.SetActive(state != 5);
                siteRoot.localScale = state == 0 ? Vector3.one : new Vector3(1f, 1f, 1f);
            }
        }

        public void TickVisual()
        {
            if (alive && state == 1)
            {
                if (progressRoot != null) progressRoot.localScale = new Vector3(Mathf.Lerp(0.35f, 1f, progress), Mathf.Lerp(0.35f, 1.0f, progress), Mathf.Lerp(0.35f, 1f, progress));
                float q = Mathf.Floor(progress * 4f);
                if (q > progressLogged && q >= 1f && q <= 3f)
                {
                    progressLogged = q;
                    sys.Log("BUILD_PROGRESS site=" + displayName + " percent=" + Mathf.RoundToInt(progress * 100f));
                }
            }
        }

        // VISUAL-11 ②b：工厂/科研 3 栋建成后冒低频烟柱（走既有 column 池，纯视觉；不改任何玩法/经济/生产/耐久）
        private float smokeAcc = 1.15f;
        private const float ChimneyInterval = 1.15f;

        /// <summary>烟囱/屋顶排气口在建筑本地坐标。FBX 导入映射（实测 MilitaryTruck 子节点同法）: Unity 本地 = (−bx, bz, −by)：
        /// ArmorFactory 高烟囱顶 (bl −2.30,−1.30, 4.31) → (2.30, 4.31, 1.30)；ArtilleryFactory 屋顶排气口 (bl 1.80,−1.00, 2.86) → (−1.80, 2.86, 1.00)；
        /// ResearchCenter 屋顶排气口 (bl −1.80,1.20, 2.80) → (1.80, 2.80, −1.20)。</summary>
        private static Vector3 ChimneyLocal(int kind)
        {
            if (kind == P1BaseRules.KindArmorFactory) return new Vector3(2.30f, 4.31f, 1.30f);
            if (kind == P1BaseRules.KindArtilleryFactory) return new Vector3(-1.80f, 2.86f, 1.00f);
            return new Vector3(1.80f, 2.80f, -1.20f);
        }

        /// <summary>VISUAL-12 ②：建筑受损反馈（只读 hp/maxHp，纯视觉）—— HP ≤ 50% 起每 ~1.05 s 屋面/墙面冒 1 团深灰烟；
        /// HP ≤ 25% 加快到 0.80 s 并加橙红火光 + 更浓黑烟；被毁（alive=false 后不再进入本方法）即停受损烟，
        /// 由 ApplyDamage 摧毁分支调一次 CombatVfx.BuildingWreck 冒 7 s 残骸大烟柱。</summary>
        private float damageSmokeAcc;
        private int damageSmokeBand;   // 0 未起烟 / 1 中损 / 2 重损（只用于日志）
        private const float DamageMidThreshold = 0.50f;
        private const float DamageHeavyThreshold = 0.25f;
        private const float DamageMidInterval = 1.05f;
        private const float DamageHeavyInterval = 0.80f;

        /// <summary>受损烟/火发射点（建筑本地坐标）：屋面/墙面中部（由各建筑 FBX 屋面高度目测标定，烟从屋面冒出后上飘）。</summary>
        private static Vector3 DamageSmokeLocal(int kind)
        {
            // 屋面高度取自 Tools\Blender\build_factory_buildings.py：装甲工厂屋脊 z=3.25 → 取 3.50 在屋脊上方；炮兵工厂平屋顶 H+0.14=2.54 → 取 2.80；科研中心 H+0.14=2.44 → 取 2.70。
            if (kind == P1BaseRules.KindArmorFactory) return new Vector3(-0.9f, 3.50f, -0.1f);
            if (kind == P1BaseRules.KindArtilleryFactory) return new Vector3(0.9f, 2.80f, 0.1f);
            if (kind == P1BaseRules.KindResearchCenter) return new Vector3(-0.6f, 2.70f, 0.3f);
            return new Vector3(0f, 2.3f, 0f);
        }

        /// <summary>VISUAL-12 ②：每帧由 P1BaseSystem.Tick 调用（该循环只新增这一行调用）。
        /// state==2（完好）：原有 VISUAL-11 ②b 烟囱/屋顶排气口低频灰白烟柱（不变）；
        /// state==3/4（受损）：只读 hp/maxHp → ≤50% 深灰烟、≤25% 火光 + 浓黑烟（见 P1CombatVfxV12.BuildingDamageSmoke）。</summary>
        public void TickAmbient(float dt)
        {
            bool isChimneyKind = kind == P1BaseRules.KindArmorFactory || kind == P1BaseRules.KindArtilleryFactory || kind == P1BaseRules.KindResearchCenter;
            if (state == 2)
            {
                if (!isChimneyKind) return;
                smokeAcc += dt;
                if (smokeAcc < ChimneyInterval) return;
                smokeAcc -= ChimneyInterval;
                if (sys == null || sys.mgr == null || sys.mgr.CombatVfx == null) return;
                Vector3 wp = transform.TransformPoint(ChimneyLocal(kind));
                if (!smokeProbeLogged)
                {
                    smokeProbeLogged = true;
                    sys.Log("CHIMNEY_SMOKE bld=" + displayName + " kind=" + P1BaseRules.KindKey(kind) + " world=" + wp.x.ToString("F1") + "," + wp.y.ToString("F2") + "," + wp.z.ToString("F1") + " bldPos=" + transform.position.x.ToString("F1") + "," + transform.position.y.ToString("F2") + "," + transform.position.z.ToString("F1"));
                }
                sys.mgr.CombatVfx.ChimneySmoke(wp, team, kind);
                return;
            }
            // ---- VISUAL-12 ②：受损反馈（只读 HP；不改血量/伤害/胜负）----
            if (state != 3 && state != 4) return;
            float frac = hp / Mathf.Max(1f, maxHp);
            if (frac > DamageMidThreshold) return;
            bool heavy = frac <= DamageHeavyThreshold;
            float interval = heavy ? DamageHeavyInterval : DamageMidInterval;
            damageSmokeAcc += dt;
            if (damageSmokeAcc < interval) return;
            damageSmokeAcc = 0f;
            if (sys == null || sys.mgr == null || sys.mgr.CombatVfx == null) return;
            Vector3 dp = transform.TransformPoint(DamageSmokeLocal(kind));
            int band = heavy ? 2 : 1;
            if (damageSmokeBand != band)
            {
                damageSmokeBand = band;
                sys.Log("BLD_DAMAGE_SMOKE bld=" + displayName + " kind=" + P1BaseRules.KindKey(kind) + " band=" + (heavy ? "heavy" : "mid") + " hp=" + Mathf.Max(0f, hp).ToString("F1") + "/" + maxHp.ToString("F1") +
                         " frac=" + frac.ToString("F2") + " state=" + state + " interval=" + interval.ToString("F2") + " world=" + dp.x.ToString("F1") + "," + dp.y.ToString("F2") + "," + dp.z.ToString("F1"));
            }
            sys.mgr.CombatVfx.BuildingDamageSmoke(dp, team, frac, kind);
        }
        private bool smokeProbeLogged;

        /// <summary>推进施工进度；进度到 1 即建成启用。</summary>
        public void AddProgress(float dt)
        {
            if (!alive || state >= 2) return;
            progress += P1BaseRules.ProgressStep(dt, buildTime);
            if (state == 0) sys.Log("BUILD_START site=" + displayName);
            state = 1;
            if (progress >= 1f)
            {
                progress = 1f;
                state = 2;
                hasEngineer = false;
                ApplyStateVisual();
                sys.OnBuildingCompleted(this);
            }
        }

        public override void ApplyDamage(float dmg, string source, P1BaseSystem sysRef)
        {
            if (!alive || state == 5) return;
            if (state < 2)
            {
                // 蓝图/施工中被毁：取消工地，释放工程单位（不留幽灵工地）
                sysRef.CancelSite(this, "damaged_during_construction:" + source);
                return;
            }
            // R42 防御技术·加固工事：己方建筑受到的伤害 ×0.80（未研究时为 1.0，不改变既有数值）
            float eff = dmg * sysRef.BuildingDamageMul(team);
            hp -= eff;
            sysRef.Log("BUILD_DAMAGE site=" + displayName + " dmg=" + eff.ToString("F1") + " hp=" + Mathf.Max(0f, hp).ToString("F1") + " source=" + source);
            if (hp <= 0f)
            {
                hp = 0f;
                alive = false;
                state = 5;
                hasEngineer = false;
                ApplyStateVisual();
                if (siteRoot != null)
                {
                    siteRoot.gameObject.SetActive(true);
                    siteRoot.localScale = new Vector3(1.06f, 0.35f, 1.06f);
                }
                sysRef.Log("BUILD_DESTROYED site=" + displayName + " kind=" + KindLabel + " pos=" + transform.position.x.ToString("F1") + "," + transform.position.z.ToString("F1"));
                // VISUAL-12 ②：被毁建筑残骸大烟柱（只增视觉一行，不改任何伤害/胜负逻辑；受损烟因 alive=false 自动停止）
                if (sysRef.mgr != null && sysRef.mgr.CombatVfx != null)
                    sysRef.mgr.CombatVfx.BuildingWreck(new Vector3(transform.position.x, transform.position.y + 0.9f, transform.position.z));
                sysRef.OnBuildingDestroyed(this);
                return;
            }
            int band = DamageBand;
            if (band != lastBand)
            {
                lastBand = band;
                state = band == 2 ? 4 : (band == 1 ? 3 : 2);
            }
        }
    }

    /// <summary>R40：工程单位（灰盒工程车）。接受施工指派→走到工地→施工。</summary>
    public class P1Engineer : P1BaseEntity
    {
        public P1Building site;
        public string stateLabel = "待命";
        private P1BaseSystem sys;
        private List<Vector3> path;
        private int pathIndex;
        private float yaw;
        private bool moving;

        public void Setup(P1BaseSystem system, int teamId, Vector3 pos)
        {
            sys = system;
            team = teamId;
            displayName = team == 0 ? "Blue_Eng" : "Red_Eng";
            maxHp = P1BaseRules.EngHp;
            hp = maxHp;
            transform.position = new Vector3(pos.x, P1Terrain.HeightAt(pos.x, pos.z), pos.z);
            Material body = sys.Mat(team == 0 ? new Color(0.62f, 0.52f, 0.22f) : new Color(0.60f, 0.38f, 0.20f));
            Material dark = sys.Mat(new Color(0.14f, 0.14f, 0.15f));
            Material stripe = sys.Mat(team == 0 ? new Color(0.24f, 0.52f, 0.95f) : new Color(0.88f, 0.30f, 0.24f));
            GameObject mr = new GameObject("Model"); mr.transform.SetParent(transform, false);
            P1BuildingPart(mr.transform, "Body", new Vector3(0f, 0.72f, 0f), new Vector3(1.7f, 0.85f, 2.9f), body);
            P1BuildingPart(mr.transform, "Cab", new Vector3(0f, 0.80f, 1.15f), new Vector3(1.5f, 0.7f, 0.9f), dark);
            P1BuildingPart(mr.transform, "Crane", new Vector3(0.55f, 1.45f, -0.6f), new Vector3(0.18f, 1.3f, 0.18f), stripe);
            P1BuildingPart(mr.transform, "CraneArm", new Vector3(0.55f, 2.05f, -0.15f), new Vector3(0.16f, 0.16f, 1.3f), stripe);
            P1BuildingPart(mr.transform, "WheelL1", new Vector3(-0.9f, 0.32f, 0.9f), new Vector3(0.22f, 0.64f, 0.64f), dark);
            P1BuildingPart(mr.transform, "WheelR1", new Vector3(0.9f, 0.32f, 0.9f), new Vector3(0.22f, 0.64f, 0.64f), dark);
            P1BuildingPart(mr.transform, "WheelL2", new Vector3(-0.9f, 0.32f, -0.9f), new Vector3(0.22f, 0.64f, 0.64f), dark);
            P1BuildingPart(mr.transform, "WheelR2", new Vector3(0.9f, 0.32f, -0.9f), new Vector3(0.22f, 0.64f, 0.64f), dark);
        }

        public static void P1BuildingPart(Transform parent, string name, Vector3 lp, Vector3 ls, Material m)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Collider c = go.GetComponent<Collider>();
            if (c != null) Destroy(c);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = lp;
            go.transform.localScale = ls;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = m;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
        }

        /// <summary>指派到工地：寻路走过去（工地已取消/被毁则忽略）。</summary>
        public bool AssignTo(P1Building target, string via)
        {
            if (!alive || target == null || !target.alive || target.state >= 2) return false;
            if (site != null && site != target) site.hasEngineer = false;
            site = target;
            target.hasEngineer = true;
            path = sys.mgr.Grid != null ? sys.mgr.Grid.FindPath(transform.position, target.transform.position) : null;
            pathIndex = 0;
            moving = path != null && path.Count > 0;
            stateLabel = "前往工地";
            sys.Log("ENG_ORDER eng=" + displayName + " site=" + target.displayName + " via=" + via);
            return true;
        }

        public void Tick(float dt)
        {
            if (!alive) { stateLabel = "已击毁"; return; }
            if (site != null && (!site.alive || site.state >= 2 || site.state == 5))
            {
                // 工地完成/被毁/取消：解除关联（不留下幽灵工地）
                site.hasEngineer = false;
                if (site.alive && site.state >= 2) site = null;
                else site = null;
                stateLabel = "待命";
            }
            if (site == null) return;
            if (moving)
            {
                Vector3 pos = transform.position;
                pos.y = 0f;
                Vector3 goal = site.transform.position;
                goal.y = 0f;
                Vector3 flatToGoal = goal - pos;
                float distToGoal = flatToGoal.magnitude;
                if (distToGoal <= 4.2f)
                {
                    moving = false;
                    stateLabel = "施工中";
                    sys.Log("ENG_ARRIVE eng=" + displayName + " site=" + site.displayName + " dist=" + distToGoal.ToString("F1"));
                    return;
                }
                if (path == null || pathIndex >= path.Count)
                {
                    path = sys.mgr.Grid != null ? sys.mgr.Grid.FindPath(transform.position, goal) : null;
                    pathIndex = 0;
                    if (path == null || path.Count == 0) { moving = false; return; }
                }
                Vector3 wp = path[pathIndex];
                wp.y = 0f;
                Vector3 d = wp - pos;
                float dist = d.magnitude;
                if (dist <= 0.35f) { pathIndex++; return; }
                Vector3 dir = d / dist;
                float want = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                yaw = Mathf.MoveTowardsAngle(yaw, want, 160f * dt);
                pos += dir * Mathf.Min(dist, P1BaseRules.EngSpeed * dt);
                pos.y = P1Terrain.HeightAt(pos.x, pos.z);
                transform.position = pos;
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                return;
            }
            // 到达后在工地旁施工
            stateLabel = "施工中";
            site.AddProgress(dt);
        }

        public override void ApplyDamage(float dmg, string source, P1BaseSystem sysRef)
        {
            if (!alive) return;
            hp -= dmg;
            sysRef.Log("ENG_DAMAGE eng=" + displayName + " dmg=" + dmg.ToString("F1") + " hp=" + Mathf.Max(0f, hp).ToString("F1") + " source=" + source);
            if (hp <= 0f)
            {
                hp = 0f;
                alive = false;
                stateLabel = "已击毁";
                if (site != null)
                {
                    site.hasEngineer = false;
                    sysRef.Log("ENG_DESTROYED eng=" + displayName + " site=" + site.displayName + " -> site released (可指派其他工程继续)");
                    site = null;
                }
                else sysRef.Log("ENG_DESTROYED eng=" + displayName);
                Renderer[] rs = GetComponentsInChildren<Renderer>();
                Material charred = sysRef.Mat(new Color(0.10f, 0.095f, 0.09f));
                for (int i = 0; i < rs.Length; i++) rs[i].sharedMaterial = charred;
            }
        }
    }

    /// <summary>R40：补给卡车（HQ ↔ 已建成 FOB 往返运输）。载货 → 抵达交付 → 空车返程。</summary>
    public class P1SupplyTruck : P1BaseEntity
    {
        public int cargo;
        public string stateLabel = "待命";
        public int deliveries;
        private P1BaseSystem sys;
        private P1Building target;
        private List<Vector3> path;
        private int pathIndex;
        private float yaw;
        private float waitTimer;
        private bool carryingDelivery;   // true = 去程送货；false = 返程
        // VISUAL-11 ①：车轮滚动（只读视觉层）—— 按本帧位移量旋转 6 个车轮子对象（Blender 重导出 MilitaryTruck.fbx，轴心在各轮心，本地 X 轴为轮轴）
        private const float WheelRadius = 0.49f;
        private Transform[] wheelTs;
        private Quaternion[] wheelBaseRot;
        private float wheelSpinDeg;
        private float dustAcc;   // VISUAL-12 ①：车尾扬尘发射间隔累加（纯视觉）
        public float WheelSpinDeg { get { return wheelSpinDeg; } }
        public int WheelNodeCount { get { return wheelTs != null ? wheelTs.Length : 0; } }
        /// <summary>VISUAL-11 诊断：1 号车轮（Wheel_FL）本地欧拉 X（= 轮轴自转角，供两帧对比取证）。</summary>
        public float Wheel0EulerX { get { return (wheelTs != null && wheelTs.Length > 0 && wheelTs[0] != null) ? wheelTs[0].localEulerAngles.x : -1f; } }
        public string WheelNodeNames
        {
            get
            {
                if (wheelTs == null || wheelTs.Length == 0) return "-";
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < wheelTs.Length; i++) { if (i > 0) sb.Append(","); sb.Append(wheelTs[i] != null ? wheelTs[i].name : "null"); }
                return sb.ToString();
            }
        }

        private void ApplyWheelSpin()
        {
            if (wheelTs == null) return;
            for (int i = 0; i < wheelTs.Length; i++)
            {
                if (wheelTs[i] == null) continue;
                wheelTs[i].localRotation = wheelBaseRot[i] * Quaternion.Euler(wheelSpinDeg, 0f, 0f);
            }
        }

        public void Setup(P1BaseSystem system, int teamId, Vector3 pos)
        {
            sys = system;
            team = teamId;
            displayName = team == 0 ? "Blue_Truck" : "Red_Truck";
            maxHp = P1BaseRules.TruckHp;
            hp = maxHp;
            transform.position = new Vector3(pos.x, P1Terrain.HeightAt(pos.x, pos.z), pos.z);
            Material body = sys.Mat(new Color(0.30f, 0.34f, 0.26f));
            Material cab = sys.Mat(new Color(0.16f, 0.17f, 0.16f));
            Material dark = sys.Mat(new Color(0.10f, 0.10f, 0.11f));
            Material stripe = sys.Mat(team == 0 ? new Color(0.24f, 0.52f, 0.95f) : new Color(0.88f, 0.30f, 0.24f));
            GameObject mr = new GameObject("Model"); mr.transform.SetParent(transform, false);
            // VISUAL-05：优先用 Blender 6×6 军用卡车模型（Resources/P1Models/MilitaryTruck）；缺失时回退旧盒体。
            GameObject truckPrefab = Resources.Load<GameObject>("P1Models/MilitaryTruck");
            if (truckPrefab != null)
            {
                GameObject tinst = Instantiate(truckPrefab, mr.transform);
                tinst.name = "TruckModel";
                tinst.transform.localPosition = Vector3.zero;
                // 保留 FBX 根节点轴向旋转 (270,0,0)：模型车头 -Y(Blender) → +Z(Unity)，与旧盒体卡车车头 +Z 一致。
                tinst.transform.localRotation = truckPrefab.transform.localRotation;
                tinst.transform.localScale = Vector3.one;
                Material teamTint = sys.Mat(team == 0 ? new Color(0.34f, 0.42f, 0.50f) : new Color(0.52f, 0.34f, 0.28f));
                Renderer[] trs = tinst.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < trs.Length; i++)
                {
                    Renderer r = trs[i];
                    Material[] ms = r.sharedMaterials;
                    for (int k = 0; k < ms.Length; k++)
                    {
                        string nm = ms[k] != null ? ms[k].name : "";
                        int cut = nm.IndexOf(" (Instance)");
                        if (cut > 0) nm = nm.Substring(0, cut);
                        if (!nm.StartsWith("M_Truck")) continue;
                        Material m = Resources.Load<Material>("P1Models/Materials/" + nm);
                        if (m == null)
                        {
                            if (nm == "M_TruckCanvas") m = teamTint;
                            else if (nm == "M_TruckOlive") m = body;
                            else if (nm == "M_TruckDark") m = cab;
                            else m = dark;
                        }
                        if (m != null) ms[k] = m;
                    }
                    r.sharedMaterials = ms;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                    r.receiveShadows = true;
                }
                // VISUAL-11 ①：收集 6 个车轮子对象（Wheel_FL/FR/ML/MR/RL/RR）及其基旋转，供 Tick 里按位移量滚动（纯视觉）
                var wl = new List<Transform>();
                Transform[] allTs = tinst.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < allTs.Length; i++)
                {
                    if (allTs[i] != null && allTs[i].name != null && allTs[i].name.StartsWith("Wheel_")) wl.Add(allTs[i]);
                }
                wl.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
                wheelTs = wl.ToArray();
                wheelBaseRot = new Quaternion[wheelTs.Length];
                var wsb = new System.Text.StringBuilder();
                for (int i = 0; i < wheelTs.Length; i++)
                {
                    wheelBaseRot[i] = wheelTs[i].localRotation;
                    if (i > 0) wsb.Append(",");
                    wsb.Append(wheelTs[i].name).Append("@").Append(wheelTs[i].localPosition.x.ToString("F2")).Append("/").Append(wheelTs[i].localPosition.y.ToString("F2")).Append("/").Append(wheelTs[i].localPosition.z.ToString("F2"));
                }
                sys.Log("TRUCK_WHEELS truck=" + displayName + " nodes=" + wheelTs.Length + " radius=" + WheelRadius.ToString("F2") + " [" + wsb + "]");
                return;
            }
            P1Engineer.P1BuildingPart(mr.transform, "Cargo", new Vector3(0f, 0.95f, -0.45f), new Vector3(1.7f, 1.2f, 2.2f), body);
            P1Engineer.P1BuildingPart(mr.transform, "Cab", new Vector3(0f, 0.85f, 1.2f), new Vector3(1.6f, 1.0f, 0.9f), cab);
            P1Engineer.P1BuildingPart(mr.transform, "Stripe", new Vector3(0f, 1.52f, -0.45f), new Vector3(1.74f, 0.16f, 2.24f), stripe);
            P1Engineer.P1BuildingPart(mr.transform, "WheelL1", new Vector3(-0.9f, 0.32f, 0.95f), new Vector3(0.22f, 0.64f, 0.64f), dark);
            P1Engineer.P1BuildingPart(mr.transform, "WheelR1", new Vector3(0.9f, 0.32f, 0.95f), new Vector3(0.22f, 0.64f, 0.64f), dark);
            P1Engineer.P1BuildingPart(mr.transform, "WheelL2", new Vector3(-0.9f, 0.32f, -0.95f), new Vector3(0.22f, 0.64f, 0.64f), dark);
            P1Engineer.P1BuildingPart(mr.transform, "WheelR2", new Vector3(0.9f, 0.32f, -0.95f), new Vector3(0.22f, 0.64f, 0.64f), dark);
        }

        private void GoTo(P1Building t)
        {
            target = t;
            path = t != null ? sys.mgr.Grid.FindPath(transform.position, t.transform.position) : null;
            pathIndex = 0;
        }

        public void Tick(float dt)
        {
            if (!alive) { stateLabel = "已击毁"; return; }
            if (waitTimer > 0f) { waitTimer -= dt; return; }
            if (!carryingDelivery)
            {
                // R42 修复（R41 补给刷取漏洞）：空车必须回到 HQ 附近才能重新装载；此前在 FOB 交付后原地立刻重装，
                // 导致「交付→原地重装→再交付」每帧循环，补给无限暴涨（红方 AI 同规则同样受益，会破坏 R42 经济约束）。
                P1Building hqHere = sys.NearestBuiltBuilding(team, P1BaseRules.KindHq, transform.position);
                if (hqHere == null) { stateLabel = "待命（无HQ）"; return; }
                float hqDist = P1BaseRules.Flat(transform.position.x, transform.position.z, hqHere.transform.position.x, hqHere.transform.position.z);
                if (hqDist <= 5.5f)
                {
                    // 在 HQ 装载：只有存在已建成的己方 FOB 才出车
                    P1Building fob = sys.NearestBuiltBuilding(team, P1BaseRules.KindFob, transform.position);
                    if (fob == null) { stateLabel = "待命（无FOB）"; return; }
                    cargo = sys.TruckLoadFor(team);   // R42 后勤技术·扩编车队：60 → 100（未研究时仍为 60）
                    carryingDelivery = true;
                    GoTo(fob);
                    stateLabel = "载货出发→" + fob.displayName;
                    sys.Log("TRUCK_LOAD truck=" + displayName + " cargo=" + cargo + " -> " + fob.displayName + " route=" + (path != null ? path.Count : 0) + " cells");
                    if (path == null || path.Count == 0) { waitTimer = 1.5f; return; }
                    return;
                }
                // 不在 HQ：继续返程（target 应为 HQ；若不在则重新寻路回 HQ）
                if (target != hqHere) GoTo(hqHere);
                stateLabel = "空车返程→HQ";
            }
            if (target == null || !target.alive || target.state != 2)
            {
                // 目标 FOB 被毁/不可用：路线中断，空车返程
                sys.Log("SUPPLY_ROUTE_BROKEN truck=" + displayName + " reason=target_lost");
                carryingDelivery = false;
                cargo = 0;
                waitTimer = 2f;
                stateLabel = "路线中断，返程";
                return;
            }
            Vector3 pos = transform.position; pos.y = 0f;
            Vector3 goal = target.transform.position; goal.y = 0f;
            float distGoal = (goal - pos).magnitude;
            if (distGoal <= 4.6f || path == null || pathIndex >= path.Count)
            {
                if (!carryingDelivery)
                {
                    // 回到 HQ 待命并重新装载
                    waitTimer = 1.0f;
                    stateLabel = "返程抵达HQ";
                    return;
                }
                // 到达 FOB：交付补给
                sys.Deliver(team, cargo, target);
                deliveries++;
                sys.Log("TRUCK_DELIVER truck=" + displayName + " fob=" + target.displayName + " deliveries=" + deliveries);
                cargo = 0;
                carryingDelivery = false;
                P1Building hq = sys.NearestBuiltBuilding(team, P1BaseRules.KindHq, transform.position);
                if (hq != null) GoTo(hq); else path = null;
                stateLabel = "空车返程→HQ";
                if (path == null || path.Count == 0) waitTimer = 1.5f;
                return;
            }
            Vector3 wp = path[pathIndex]; wp.y = 0f;
            Vector3 d = wp - pos; float dist = d.magnitude;
            if (dist <= 0.4f) { pathIndex++; return; }
            Vector3 dir = d / dist;
            float want = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            yaw = Mathf.MoveTowardsAngle(yaw, want, 150f * dt);
            float prevX = pos.x, prevZ = pos.z;   // VISUAL-11 ①：本帧位移量（仅供车轮滚动视觉用）
            pos += dir * Mathf.Min(dist, P1BaseRules.TruckSpeed * dt);
            pos.y = P1Terrain.HeightAt(pos.x, pos.z);
            transform.position = pos;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            float movedXZ = Mathf.Sqrt((pos.x - prevX) * (pos.x - prevX) + (pos.z - prevZ) * (pos.z - prevZ));
            if (movedXZ > 0.0001f && movedXZ < 5f)
            {
                wheelSpinDeg += movedXZ / WheelRadius * Mathf.Rad2Deg;
                ApplyWheelSpin();
                // VISUAL-12 ①：车尾接地扬尘（纯视觉，按 0.18 s 固定间隔；仅本帧确有位移才累积，静止不发）
                dustAcc += dt;
                if (dustAcc >= P1CombatVfx.VehicleDustInterval)
                {
                    dustAcc = 0f;
                    if (sys != null && sys.mgr != null && sys.mgr.CombatVfx != null)
                    {
                        Vector3 tfw = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                        sys.mgr.CombatVfx.VehicleDust(pos - tfw * 2.7f, tfw, 1);
                    }
                }
            }
            else dustAcc = 0f;
        }

        public override void ApplyDamage(float dmg, string source, P1BaseSystem sysRef)
        {
            if (!alive) return;
            hp -= dmg;
            sysRef.Log("TRUCK_DAMAGE truck=" + displayName + " dmg=" + dmg.ToString("F1") + " hp=" + Mathf.Max(0f, hp).ToString("F1") + " source=" + source);
            if (hp <= 0f)
            {
                hp = 0f;
                alive = false;
                stateLabel = "已击毁";
                sysRef.Log("TRUCK_DESTROYED truck=" + displayName + " cargo_lost=" + cargo + " -> SUPPLY_ROUTE_BROKEN");
                sysRef.Log("SUPPLY_ROUTE_BROKEN truck=" + displayName + " reason=truck_destroyed");
                Renderer[] rs = GetComponentsInChildren<Renderer>();
                Material charred = sysRef.Mat(new Color(0.10f, 0.095f, 0.09f));
                for (int i = 0; i < rs.Length; i++) rs[i].sharedMaterial = charred;
            }
        }
    }

    /// <summary>
    /// R40：基地系统（双方 HQ、工程单位、建造/施工/FOB/兵营生产、补给资源与补给卡车、建筑可被炮击摧毁）。
    /// 蓝方由玩家操作（建设菜单/放置预览/生产按钮），红方本轮只有 HQ + 工程单位（建设 AI 留待 R41）。
    /// </summary>
    public class P1BaseSystem : MonoBehaviour
    {
        public P1BattleManager mgr { get; private set; }
        public readonly int[] Supply = new int[2];
        public readonly int[] Manpower = new int[2];
        public readonly int[] ProducedSquads = new int[2];
        public readonly List<P1BaseEntity> Entities = new List<P1BaseEntity>();
        public readonly List<P1Building> Buildings = new List<P1Building>();
        public bool[] BaseEliminated = new bool[2];

        // R41：每阵营一套生产槽（蓝=玩家，红=AI 经营）
        // R42：扩展为每阵营一条多单位队列（List<int>，容量 QueueCap=4）：prodQueue[team][0] 为队首（生产中），其余排队。
        // prodActiveArr / prodProgressArr / prodTimeArr 语义保持为"队首"状态（兼容旧 HUD / 断言 / 日志）。
        public readonly bool[] prodActiveArr = new bool[2];
        public readonly float[] prodProgressArr = new float[2];
        public readonly float[] prodTimeArr = { P1BaseRules.InfTime, P1BaseRules.InfTime };
        public readonly List<int>[] prodQueue = { new List<int>(P1BaseRules.QueueCap), new List<int>(P1BaseRules.QueueCap) };
        public readonly int[] ProducedTanks = new int[2];
        public readonly int[] ProducedArtillery = new int[2];
        public bool prodActive { get { return prodActiveArr[0]; } }
        public float prodProgress { get { return prodProgressArr[0]; } }
        public int prodKind = -1;
        public float prodTime { get { return prodTimeArr[0]; } }
        public int QueueHead(int team) { return prodQueue[team].Count > 0 ? prodQueue[team][0] : -1; }
        public int QueueCount(int team) { return prodQueue[team].Count; }
        public bool ProdPaused { get { return ProdPausedFor(0); } }
        public int UnitCapFor(int team) { return P1BaseRules.UnitCapFor(CountBuildings(team, P1BaseRules.KindFob, true)); }

        // R42：科技状态（每阵营独立）：techDoneArr[team, tech]；研究槽位 researchActive/researchTech/researchProgress/researchTime
        public readonly bool[,] techDoneArr = new bool[2, P1TechRules.Count];
        public readonly bool[] researchActive = new bool[2];
        public readonly int[] researchTech = { -1, -1 };
        public readonly float[] researchProgress = new float[2];
        public readonly float[] researchTime = new float[2];
        public readonly int[] ResearchDoneCount = new int[2];

        public bool TechDone(int team, int tech)
        {
            return tech >= 0 && tech < P1TechRules.Count && techDoneArr[team, tech];
        }

        // 科技真实效果入口（未研究时恒等；被 P1Tank / P1Artillery / P1Base 读取）
        public float TankDamageMul(int team) { return P1TechRules.TankDamageMul(TechDone(team, P1TechRules.TechArmor)); }
        public float ArtilleryDamageMul(int team) { return P1TechRules.ArtilleryDamageMul(TechDone(team, P1TechRules.TechArtillery)); }
        public float BuildingDamageMul(int team) { return P1TechRules.BuildingDamageMul(TechDone(team, P1TechRules.TechDefense)); }
        public int TruckLoadFor(int team) { return P1TechRules.TruckLoad(P1BaseRules.TruckLoad, TechDone(team, P1TechRules.TechLogistics)); }
        public int InfSupplyCostFor(int team) { return P1TechRules.InfSupplyCost(P1BaseRules.InfSupply, TechDone(team, P1TechRules.TechInfantry)); }
        public int InfManpowerCostFor(int team) { return P1TechRules.InfManpowerCost(P1BaseRules.InfManpower, TechDone(team, P1TechRules.TechInfantry)); }

        /// <summary>R42：存活装甲车辆（坦克）数。</summary>
        public int CountTanks(int team)
        {
            int n = 0;
            if (mgr == null || mgr.Tanks == null) return 0;
            for (int i = 0; i < mgr.Tanks.Tanks.Count; i++) { P1Tank t = mgr.Tanks.Tanks[i]; if (t != null && t.alive && t.team == team) n++; }
            return n;
        }

        /// <summary>R42：存活野战炮数。</summary>
        public int CountArtillery(int team)
        {
            int n = 0;
            if (mgr == null || mgr.Tanks == null) return 0;
            for (int i = 0; i < mgr.Tanks.Artillery.Count; i++) { P1Artillery a = mgr.Tanks.Artillery[i]; if (a != null && a.alive && a.team == team) n++; }
            return n;
        }

        /// <summary>R42：存活装甲+炮兵单位合计（受 VehicleCapFor 约束 → 达到上限时车辆生产暂停）。</summary>
        public int VehicleCount(int team) { return CountTanks(team) + CountArtillery(team); }

        /// <summary>R42：队首是否因上限暂停（步兵班→部队上限；坦克/野战炮→车辆上限）。</summary>
        public bool ProdPausedFor(int team)
        {
            if (prodQueue[team].Count == 0) return false;
            int unit = prodQueue[team][0];
            if (P1BaseRules.UnitBuildingKind(unit) == P1BaseRules.KindBarracks)
                return mgr != null && mgr.Units != null && LiveCount(team) >= UnitCapFor(team);
            return VehicleCount(team) >= P1BaseRules.VehicleCapFor(team);
        }

        public string ProdPauseReason(int team)
        {
            if (prodQueue[team].Count == 0) return "";
            return P1BaseRules.UnitBuildingKind(prodQueue[team][0]) == P1BaseRules.KindBarracks ? "unit_cap" : "vehicle_cap";
        }
        public int LiveCount(int team)
        {
            int n = 0;
            if (mgr == null || mgr.Units == null) return 0;
            for (int i = 0; i < mgr.Units.Count; i++) { P1Unit u = mgr.Units[i]; if (u != null && u.alive && u.team == team) n++; }
            return n;
        }
        // R41：补给线路 / 据点收益 / 红方 AI 状态（仅日志与 HUD）
        private readonly bool[] routeBroken = new bool[2];
        private float captureTimer;
        private float aiTimer;
        private int aiStage;
        private int aiSquadsQueued;
        public int CaptureControl = -1;
        public int CaptureTicks;
        public readonly int[] IncomeTotal = new int[2];
        private readonly float[] truckRespawn = new float[2];
        private float resupplyTimer;

        // 放置预览（预览模型放在 BattleManager 侧，这里只给合法性与位置）
        public bool MenuOpen;
        public int PlacementKind = -1;   // -1 未放置；1 FOB；2 兵营
        public float PlaceYaw;
        public Vector3 LastReasonPoint;
        public string LastReason = "";
        public bool LastPointValid;

        private readonly Dictionary<int, Material> matCache = new Dictionary<int, Material>();
        private Shader shader;
        private Transform root;
        private System.Random rng;
        private int serial;

        public void Log(string line)
        {
            if (mgr != null) mgr.Log(line);
        }

        public Material Mat(Color c)
        {
            int key = ((int)(c.r * 255f) << 16) | ((int)(c.g * 255f) << 8) | (int)(c.b * 255f);
            Material m;
            if (matCache.TryGetValue(key, out m)) return m;
            m = new Material(shader);
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            matCache[key] = m;
            return m;
        }

        public void Init(P1BattleManager manager, Transform parent)
        {
            mgr = manager;
            shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            root = new GameObject("BaseSystem").transform;
            root.SetParent(parent, false);
            rng = new System.Random(2024);
            Supply[0] = P1BaseRules.InitialSupply; Supply[1] = P1BaseRules.InitialSupply;
            Manpower[0] = P1BaseRules.InitialManpower; Manpower[1] = P1BaseRules.InitialManpower;

            // HQ：蓝 (32,58) 红 (88,58)（北环路外侧空地，视野内可见；避开公路走廊/高地/民房/双方出生点）
            SpawnBuilding(P1BaseRules.KindHq, 0, new Vector3(32f, 0f, 58f), 0f, 1f, -1f);
            SpawnBuilding(P1BaseRules.KindHq, 1, new Vector3(88f, 0f, 58f), 180f, 1f, -1f);
            // 初始工程单位（各 1）
            SpawnEngineer(0, new Vector3(16f, 0f, 28f));
            SpawnEngineer(1, new Vector3(104f, 0f, 28f));
            // 蓝方初始补给卡车（停在 HQ 旁）
            SpawnTruck(0, new Vector3(25f, 0f, 58f));

            Log("BASE_INIT supply=" + Supply[0] + "/" + Supply[1] + " manpower=" + Manpower[0] + "/" + Manpower[1] + " cost_fob=" + P1BaseRules.CostFob + " cost_barracks=" + P1BaseRules.CostBarracks +
                " buildtime_fob=" + P1BaseRules.BuildTimeFob.ToString("F0") + " buildtime_barracks=" + P1BaseRules.BuildTimeBarracks.ToString("F0") + " hq_hp=" + P1BaseRules.HpHq.ToString("F0") +
                " fob_hp=" + P1BaseRules.HpFob.ToString("F0") + " bld_hp=" + P1BaseRules.HpBarracks.ToString("F0") + " range_hq=" + P1BaseRules.HqBuildRadius.ToString("F0") + " range_fob=" + P1BaseRules.FobBuildRadius.ToString("F0") +
                " truck_load=" + P1BaseRules.TruckLoad + " inf_cost=" + P1BaseRules.InfSupply + "s/" + P1BaseRules.InfManpower + "m cap=" + P1BaseRules.UnitCap +
                " blue_hq=" + Buildings[0].displayName + " red_hq=" + Buildings[1].displayName);
        }

        private P1Building SpawnBuilding(int kind, int team, Vector3 pos, float yaw, float startProgress, float hpOverride)
        {
            GameObject go = new GameObject((team == 0 ? "Blue_" : "Red_") + P1BaseRules.KindNameSuffix(kind));
            go.transform.SetParent(root, false);
            P1Building b = go.AddComponent<P1Building>();
            b.Setup(this, kind, team, pos, yaw, startProgress, hpOverride);
            Buildings.Add(b);
            Entities.Add(b);
            return b;
        }

        private P1Engineer SpawnEngineer(int team, Vector3 pos)
        {
            GameObject go = new GameObject(team == 0 ? "Blue_Eng" : "Red_Eng");
            go.transform.SetParent(root, false);
            P1Engineer e = go.AddComponent<P1Engineer>();
            e.Setup(this, team, pos);
            Entities.Add(e);
            return e;
        }

        private P1SupplyTruck SpawnTruck(int team, Vector3 pos)
        {
            GameObject go = new GameObject(team == 0 ? "Blue_Truck" : "Red_Truck");
            go.transform.SetParent(root, false);
            P1SupplyTruck t = go.AddComponent<P1SupplyTruck>();
            t.Setup(this, team, pos);
            Entities.Add(t);
            return t;
        }

        public P1Building NearestBuiltBuilding(int team, int kind, Vector3 from)
        {
            P1Building best = null;
            float bestD = float.MaxValue;
            for (int i = 0; i < Buildings.Count; i++)
            {
                P1Building b = Buildings[i];
                if (b == null || !b.alive || b.team != team || b.kind != kind || b.state != 2) continue;
                float d = P1BaseRules.Flat(b.transform.position.x, b.transform.position.z, from.x, from.z);
                if (d < bestD) { bestD = d; best = b; }
            }
            return best;
        }

        public P1Engineer Engineer(int team, int index)
        {
            int n = 0;
            for (int i = 0; i < Entities.Count; i++)
            {
                P1Engineer e = Entities[i] as P1Engineer;
                if (e == null || e.team != team) continue;
                if (n == index) return e;
                n++;
            }
            return null;
        }

        public P1SupplyTruck Truck(int team, int index)
        {
            int n = 0;
            for (int i = 0; i < Entities.Count; i++)
            {
                P1SupplyTruck t = Entities[i] as P1SupplyTruck;
                if (t == null || t.team != team) continue;
                if (n == index) return t;
                n++;
            }
            return null;
        }

        public int CountBuildings(int team, int kind, bool builtOnly)
        {
            int n = 0;
            for (int i = 0; i < Buildings.Count; i++)
            {
                P1Building b = Buildings[i];
                if (b != null && b.alive && b.team == team && b.kind == kind && (!builtOnly || b.state == 2)) n++;
            }
            return n;
        }

        public int CountAliveUnits(int team)
        {
            int n = 0;
            if (mgr == null || mgr.Units == null) return 0;
            for (int i = 0; i < mgr.Units.Count; i++)
            {
                P1Unit u = mgr.Units[i];
                if (u != null && u.alive && u.team == team) n++;
            }
            return n;
        }

        // ---------------- 放置合法性 ----------------

        /// <summary>带原因的放置合法性检查（蓝方）。</summary>
        public bool CheckPlace(int kind, Vector3 p, out string reason) { return CheckPlaceFor(0, kind, p, out reason); }

        /// <summary>带原因的放置合法性检查（按阵营；蓝方 UI 与红方 AI 共用同一套规则）。</summary>
        public bool CheckPlaceFor(int team, int kind, Vector3 p, out string reason)
        {
            reason = "";
            if (p.x < P1BaseRules.MapMinX || p.x > P1BaseRules.MapMaxX || p.z < P1BaseRules.MapMinZ || p.z > P1BaseRules.MapMaxZ) { reason = "out_of_map"; return false; }
            if (P1BaseRules.IsRoadCorridor(p.x, p.z)) { reason = "road_corridor"; return false; }
            bool inRange = false;
            bool nearHq = false;
            for (int i = 0; i < Buildings.Count; i++)
            {
                P1Building b = Buildings[i];
                if (b == null || !b.alive || b.team != team || b.state != 2) continue;
                float r = b.kind == P1BaseRules.KindHq ? P1BaseRules.HqBuildRadius : (b.kind == P1BaseRules.KindFob ? P1BaseRules.FobBuildRadius : 0f);
                if (r <= 0f) continue;
                float d = P1BaseRules.Flat(p.x, p.z, b.transform.position.x, b.transform.position.z);
                if (d <= r) inRange = true;
                if (b.kind == P1BaseRules.KindHq && d < P1BaseRules.MinFobDistFromHq) nearHq = true;
            }
            if (!inRange) { reason = "out_of_build_range"; return false; }
            if (kind == P1BaseRules.KindFob && nearHq) { reason = "too_close_to_hq"; return false; }
            for (int i = 0; i < Buildings.Count; i++)
            {
                P1Building b = Buildings[i];
                if (b == null || !b.alive) continue;
                if (P1BaseRules.Overlaps(p.x, p.z, b.transform.position.x, b.transform.position.z, P1BaseRules.Footprint, P1BaseRules.Footprint)) { reason = "overlaps_" + b.displayName; return false; }
            }
            for (int i = 0; i < Entities.Count; i++)
            {
                P1BaseEntity e = Entities[i];
                if (e == null || e is P1Building || !e.alive) continue;
                if (P1BaseRules.Overlaps(p.x, p.z, e.transform.position.x, e.transform.position.z, P1BaseRules.Footprint, 1.6f)) { reason = "overlaps_" + e.displayName; return false; }
            }
            return true;
        }

        public void BeginPlacement(int kind)
        {
            PlacementKind = kind;
            MenuOpen = false;
            LastReason = "";
            Log("BUILD_MENU select=" + P1BaseRules.KindNameSuffix(kind) + " kind=" + P1BaseRules.KindKey(kind) + " cost=" + P1BaseRules.CostOf(kind) + " supply=" + Supply[0]);
        }

        public void CancelPlacement(string why)
        {
            if (PlacementKind >= 0) Log("BUILD_CANCEL why=" + why);
            PlacementKind = -1;
        }

        public void RotatePlacement()
        {
            PlaceYaw = Mathf.Repeat(PlaceYaw + 45f, 360f);
            Log("BUILD_ROTATE yaw=" + PlaceYaw.ToString("F0"));
        }

        public void ResetLastReason() { LastReason = ""; LastReasonPoint = new Vector3(-999f, 0f, -999f); }

        /// <summary>每帧由 BattleManager 用当前指针世界落点调用：缓存合法性（同一格只记一次原因，避免刷屏/分配）。</summary>
        public bool EvaluatePoint(Vector3 p)
        {
            int kind = PlacementKind;
            if (kind < 0) return false;
            string reason;
            bool ok = CheckPlace(kind, p, out reason);
            if (Supply[0] < P1BaseRules.CostOf(kind)) { ok = false; reason = "insufficient_supply"; }
            LastPointValid = ok;
            if (!ok && (LastReason != reason || P1BaseRules.Flat(LastReasonPoint.x, LastReasonPoint.z, p.x, p.z) > 6f))
            {
                LastReason = reason;
                LastReasonPoint = p;
                Log("BUILD_PREVIEW_INVALID reason=" + reason + " at=" + p.x.ToString("F1") + "," + p.z.ToString("F1"));
            }
            return ok;
        }

        /// <summary>点击地图确认放置：再次校验（资源/位置/重叠）→ 扣费一次 → 蓝图 → 派最近的己方工程前往。</summary>
        public bool TryPlaceAt(Vector3 p, out string reason)
        {
            int kind = PlacementKind;
            if (kind < 0) { reason = "no_placement"; return false; }
            if (!CheckPlace(kind, p, out reason)) { Log("BUILD_REJECTED kind=" + P1BaseRules.KindKey(kind) + " reason=" + reason + " at=" + p.x.ToString("F1") + "," + p.z.ToString("F1")); return false; }
            int cost = P1BaseRules.CostOf(kind);
            if (!P1BaseRules.CanAfford(Supply[0], cost)) { reason = "insufficient_supply"; Log("BUILD_REJECTED kind=" + P1BaseRules.KindKey(kind) + " reason=insufficient_supply supply=" + Supply[0] + " cost=" + cost); return false; }
            Supply[0] -= cost;                                  // 唯一一次扣费（发生在蓝图创建成功这一刻）
            serial++;
            P1Building b = SpawnBuilding(kind, 0, p, PlaceYaw, 0f, -1f);
            Log("BUILD_PLACED site=" + b.displayName + " kind=" + b.KindLabel + " at=" + p.x.ToString("F1") + "," + p.z.ToString("F1") + " yaw=" + PlaceYaw.ToString("F0") + " cost=" + cost + " supply_left=" + Supply[0]);
            PlacementKind = -1;
            P1Engineer eng = NearestFreeEngineer(0, p);
            if (eng != null) eng.AssignTo(b, "auto");
            return true;
        }

        /// <summary>R41：AI 直接放置（与玩家 TryPlaceAt 同一套 CheckPlaceFor/扣费/指派工程，只是不经放置预览）。</summary>
        public bool AiPlace(int team, int kind, Vector3 p, int yaw, out string reason)
        {
            if (!CheckPlaceFor(team, kind, p, out reason)) return false;
            int cost = P1BaseRules.CostOf(kind);
            if (!P1BaseRules.CanAfford(Supply[team], cost)) { reason = "insufficient_supply"; return false; }
            Supply[team] -= cost;
            serial++;
            P1Building b = SpawnBuilding(kind, team, p, yaw, 0f, -1f);
            Log("AI_PLACED team=" + team + " site=" + b.displayName + " kind=" + b.KindLabel + " at=" + p.x.ToString("F1") + "," + p.z.ToString("F1") + " cost=" + cost + " supply_left=" + Supply[team]);
            P1Engineer eng = NearestFreeEngineer(team, p);
            if (eng != null) eng.AssignTo(b, "ai");
            return true;
        }

        private P1Engineer NearestFreeEngineer(int team, Vector3 p)
        {
            P1Engineer best = null; float bestD = float.MaxValue;
            for (int i = 0; i < Entities.Count; i++)
            {
                P1Engineer e = Entities[i] as P1Engineer;
                if (e == null || e.team != team || !e.alive) continue;
                float d = P1BaseRules.Flat(e.transform.position.x, e.transform.position.z, p.x, p.z) + (e.site != null ? 40f : 0f);
                if (d < bestD) { bestD = d; best = e; }
            }
            return best;
        }

        /// <summary>玩家点选未完工工地（蓝图/施工中/工程已阵亡）：重新指派工程继续施工。</summary>
        public bool ReassignEngineer(P1Building site)
        {
            if (site == null || !site.alive || site.state >= 2) return false;
            P1Engineer e = NearestFreeEngineer(site.team, site.transform.position);
            if (e == null) { Log("ENG_REASSIGN_FAILED site=" + site.displayName + " reason=no_engineer"); return false; }
            Log("ENG_REASSIGN site=" + site.displayName + " eng=" + e.displayName);
            return e.AssignTo(site, "reassign");
        }

        /// <summary>施工中的工地被毁：取消该工地、释放工程单位（不留幽灵工地、不退款）。</summary>
        public void CancelSite(P1Building site, string why)
        {
            if (site == null) return;
            site.alive = false;
            site.state = 5;
            site.hasEngineer = false;
            for (int i = 0; i < Entities.Count; i++)
            {
                P1Engineer e = Entities[i] as P1Engineer;
                if (e != null && e.site == site) e.site = null;
            }
            Log("BUILD_CANCELLED site=" + site.displayName + " why=" + why);
        }

        public void OnBuildingCompleted(P1Building b)
        {
            Log("BUILD_COMPLETE site=" + b.displayName + " kind=" + b.KindLabel + " hp=" + b.hp.ToString("F0") + " supply=" + Supply[0] + " built_fob=" + CountBuildings(0, P1BaseRules.KindFob, true) + " built_barracks=" + CountBuildings(0, P1BaseRules.KindBarracks, true));
            if (b.kind == P1BaseRules.KindFob)
            {
                Log("FOB_ONLINE fob=" + b.displayName + " build_radius=" + P1BaseRules.FobBuildRadius.ToString("F0") + " pos=" + b.transform.position.x.ToString("F1") + "," + b.transform.position.z.ToString("F1") + " -> 补给卡车开始运输");
                P1SupplyTruck t = Truck(b.team, 0);
                if (t != null && t.alive) t.stateLabel = "待命";
            }
        }

        public void OnBuildingDestroyed(P1Building b)
        {
            // 该建筑失效：其上的生产/补给能力随之失效（由各查询实时按 alive/state 判定）
            bool hq = false, fob = false;
            for (int i = 0; i < Buildings.Count; i++)
            {
                P1Building o = Buildings[i];
                if (o == null || !o.alive || o.team != b.team) continue;
                if (o.kind == P1BaseRules.KindHq) hq = true;
                if (o.kind == P1BaseRules.KindFob) fob = true;
            }
            if (!hq && !fob && !BaseEliminated[b.team])
            {
                BaseEliminated[b.team] = true;
                Log("BASE_ELIMINATED team=" + (b.team == 0 ? "blue" : "red") + " reason=all_hq_and_fob_destroyed");
            }
        }

        // ---------------- 生产（兵营） ----------------

        public int QueueInfantry(out string reason)
        {
            return QueueInfantry(0, out reason);
        }

        public int QueueInfantry(int team, out string reason)
        {
            return QueueUnit(team, P1BaseRules.UnitInfantry, out reason);
        }

        /// <summary>R42：统一生产入队（步兵班 / 主战坦克 / 野战炮 ...）。蓝方 UI 与红方 AI 共用同一套规则：建筑前提 + FOB 前提 + 队列容量 + 资源 + 人力。</summary>
        public int QueueUnit(int unitKind, out string reason) { return QueueUnit(0, unitKind, out reason); }

        public int QueueUnit(int team, int unitKind, out string reason)
        {
            reason = "";
            int bldKind = P1BaseRules.UnitBuildingKind(unitKind);
            bool hasBld = CountBuildings(team, bldKind, true) > 0;
            bool reqFob = P1BaseRules.UnitRequiresFob(unitKind);
            bool hasFob = !reqFob || CountBuildings(team, P1BaseRules.KindFob, true) > 0;
            bool full = prodQueue[team].Count >= P1BaseRules.QueueCap;
            int cost = unitKind == P1BaseRules.UnitInfantry ? InfSupplyCostFor(team) : P1BaseRules.UnitSupplyCost(unitKind);
            int mp = unitKind == P1BaseRules.UnitInfantry ? InfManpowerCostFor(team) : P1BaseRules.UnitManpowerCost(unitKind);
            string rej = P1BaseRules.QueueRejectReason(P1BaseRules.UnitImplemented(unitKind), hasBld, "no_" + P1BaseRules.KindKey(bldKind), reqFob, hasFob, full, Supply[team], cost, mp, Manpower[team]);
            if (rej.Length > 0)
            {
                reason = rej;
                Log("PROD_REJECTED team=" + team + " unit=" + P1BaseRules.UnitKey(unitKind) + " reason=" + rej +
                    (rej == "insufficient_supply" ? " supply=" + Supply[team] + " cost=" + cost : "") +
                    (rej == "insufficient_manpower" ? " manpower=" + Manpower[team] : ""));
                return -1;
            }
            Supply[team] -= cost;
            Manpower[team] -= mp;
            prodQueue[team].Add(unitKind);
            prodActiveArr[team] = true;
            prodKind = team;
            if (prodQueue[team].Count == 1)
            {
                prodProgressArr[team] = 0f;
                prodTimeArr[team] = P1BaseRules.UnitTime(unitKind);
            }
            Log("PROD_QUEUE team=" + team + " unit=" + P1BaseRules.UnitKey(unitKind) + " cost=" + cost + "s/" + mp + "m time=" + P1BaseRules.UnitTime(unitKind).ToString("F0") +
                " supply_left=" + Supply[team] + " manpower_left=" + Manpower[team] + " queue=" + prodQueue[team].Count);
            return prodQueue[team].Count - 1;
        }

        public void CancelProduction() { CancelProduction(0); }

        /// <summary>取消队首（生产中）的那一项并全额退还其扣除（与入队扣费成对出现，只退一次）。</summary>
        public void CancelProduction(int team, string why = "player")
        {
            if (prodQueue[team].Count == 0)
            {
                if (prodActiveArr[team]) { prodActiveArr[team] = false; prodProgressArr[team] = 0f; }
                return;
            }
            int unit = prodQueue[team][0];
            int cost = unit == P1BaseRules.UnitInfantry ? InfSupplyCostFor(team) : P1BaseRules.UnitSupplyCost(unit);
            int mp = unit == P1BaseRules.UnitInfantry ? InfManpowerCostFor(team) : P1BaseRules.UnitManpowerCost(unit);
            Supply[team] += cost;
            Manpower[team] += mp;
            prodQueue[team].RemoveAt(0);
            if (prodQueue[team].Count > 0)
            {
                prodProgressArr[team] = 0f;
                prodTimeArr[team] = P1BaseRules.UnitTime(prodQueue[team][0]);
            }
            else
            {
                prodActiveArr[team] = false;
                prodProgressArr[team] = 0f;
            }
            Log("PROD_CANCELLED team=" + team + " why=" + why + " refund=" + cost + "s/" + mp + "m supply=" + Supply[team] + " manpower=" + Manpower[team] +
                " unit=" + P1BaseRules.UnitKey(unit) + " queue_left=" + prodQueue[team].Count);
        }

        /// <summary>整条队列全部取消并逐项全额退还（生产建筑被毁时使用）。</summary>
        public void CancelAllProduction(int team, string why)
        {
            int n = prodQueue[team].Count;
            if (n == 0)
            {
                if (prodActiveArr[team]) { prodActiveArr[team] = false; prodProgressArr[team] = 0f; }
                return;
            }
            int refundS = 0, refundM = 0;
            for (int i = 0; i < n; i++)
            {
                int unit = prodQueue[team][i];
                int cost = unit == P1BaseRules.UnitInfantry ? InfSupplyCostFor(team) : P1BaseRules.UnitSupplyCost(unit);
                int mp = unit == P1BaseRules.UnitInfantry ? InfManpowerCostFor(team) : P1BaseRules.UnitManpowerCost(unit);
                Supply[team] += cost;
                Manpower[team] += mp;
                refundS += cost; refundM += mp;
            }
            prodQueue[team].Clear();
            prodActiveArr[team] = false;
            prodProgressArr[team] = 0f;
            Log("PROD_CANCELLED team=" + team + " why=" + why + " refund=" + refundS + "s/" + refundM + "m supply=" + Supply[team] + " manpower=" + Manpower[team] + " queue_left=0 cancelled=" + n);
        }

        // ---------------- R42：科技研究（研究中心） ----------------

        public bool StartResearch(int tech, out string reason) { return StartResearch(0, tech, out reason); }

        public bool StartResearch(int team, int tech, out string reason)
        {
            reason = "";
            bool hasCenter = CountBuildings(team, P1BaseRules.KindResearchCenter, true) > 0;
            bool done = P1TechRules.Valid(tech) && techDoneArr[team, tech];
            bool busy = researchActive[team];
            int pb = P1TechRules.Valid(tech) ? P1TechRules.PrereqBuilding(tech) : -1;
            bool hasPrereq = pb < 0 || CountBuildings(team, pb, true) > 0;
            int cost = P1TechRules.Valid(tech) ? P1TechRules.Cost(tech) : 0;
            string rej = P1TechRules.StartRejectReason(hasCenter, done, busy, hasPrereq, Supply[team], cost);
            if (rej.Length > 0)
            {
                reason = rej;
                Log("TECH_REJECTED team=" + team + " tech=" + P1TechRules.Key(tech) + " reason=" + rej + (rej == "insufficient_supply" ? " supply=" + Supply[team] + " cost=" + cost : ""));
                return false;
            }
            Supply[team] -= cost;
            researchActive[team] = true;
            researchTech[team] = tech;
            researchProgress[team] = 0f;
            researchTime[team] = P1TechRules.Time(tech);
            Log("TECH_START team=" + team + " tech=" + P1TechRules.Key(tech) + " name=" + P1TechRules.Name(tech) + " cost=" + cost + " time=" + P1TechRules.Time(tech).ToString("F0") + " supply_left=" + Supply[team]);
            return true;
        }

        /// <summary>取消当前研究并全额退还（与开始研究扣费成对出现）。</summary>
        public void CancelResearch(int team, string why = "player")
        {
            if (!researchActive[team]) return;
            int tech = researchTech[team];
            int cost = P1TechRules.Cost(tech);
            Supply[team] += cost;
            researchActive[team] = false;
            researchTech[team] = -1;
            researchProgress[team] = 0f;
            researchTime[team] = 0f;
            Log("TECH_CANCELLED team=" + team + " why=" + why + " tech=" + P1TechRules.Key(tech) + " refund=" + cost + " supply=" + Supply[team]);
        }

        private void TickResearch(float dt)
        {
            for (int tm = 0; tm < 2; tm++)
            {
                if (!researchActive[tm]) continue;
                if (CountBuildings(tm, P1BaseRules.KindResearchCenter, true) <= 0) { CancelResearch(tm, "research_center_destroyed"); continue; }
                researchProgress[tm] += dt;
                if (researchProgress[tm] < researchTime[tm]) continue;
                int tech = researchTech[tm];
                techDoneArr[tm, tech] = true;
                ResearchDoneCount[tm]++;
                researchActive[tm] = false;
                researchTech[tm] = -1;
                researchProgress[tm] = 0f;
                researchTime[tm] = 0f;
                Log("TECH_DONE team=" + tm + " tech=" + P1TechRules.Key(tech) + " name=" + P1TechRules.Name(tech) + " effect=" + P1TechRules.EffectDesc(tech) + " done=" + ResearchDoneCount[tm] + " supply=" + Supply[tm]);
            }
        }

        public void Deliver(int team, int amount, P1Building at)
        {
            Supply[team] += amount;
            Log("SUPPLY_DELIVERED team=" + team + " amount=" + amount + " at=" + at.displayName + " supply=" + Supply[team]);
        }

        /// <summary>爆炸/炮击对基地实体（建筑/工程/卡车）的范围伤害（线性衰减）。</summary>
        public void AreaDamage(Vector3 p, float radius, float maxDamage, int attackerTeam, string source)
        {
            if (Entities.Count == 0) return;
            for (int i = 0; i < Entities.Count; i++)
            {
                P1BaseEntity e = Entities[i];
                if (e == null || !e.alive || e.team == attackerTeam) continue;
                float d = P1BaseRules.Flat(e.transform.position.x, e.transform.position.z, p.x, p.z);
                float dmg = P1BaseRules.AreaDamage(d, radius, maxDamage);
                if (dmg <= 0.5f) continue;
                e.ApplyDamage(dmg, source, this);
            }
        }

        public void Tick(float dt)
        {
            if (mgr == null) return;
            // 1) 工程 / 卡车 / 建筑外观
            for (int i = 0; i < Entities.Count; i++)
            {
                P1BaseEntity e = Entities[i];
                if (e == null) continue;
                P1Engineer eng = e as P1Engineer;
                if (eng != null) { eng.Tick(dt); continue; }
                P1SupplyTruck tr = e as P1SupplyTruck;
                if (tr != null) { tr.Tick(dt); continue; }
                P1Building b = e as P1Building;
                if (b != null && b.alive) b.TickVisual();
                if (b != null && b.alive) b.TickAmbient(dt);   // VISUAL-11 ②b：工厂/科研烟囱低频烟柱（纯视觉）
            }
            // 2) R42：生产队列（每阵营一条：兵营→步兵班；装甲工厂→主战坦克；炮兵工厂→野战炮；受建筑前提 / 车辆上限 / 部队上限 / 资源约束）
            for (int tm = 0; tm < 2; tm++)
            {
                if (prodQueue[tm].Count == 0)
                {
                    if (prodActiveArr[tm]) { prodActiveArr[tm] = false; prodProgressArr[tm] = 0f; }
                    continue;
                }
                int unit = prodQueue[tm][0];
                int reqBld = P1BaseRules.UnitBuildingKind(unit);
                if (CountBuildings(tm, reqBld, true) <= 0) { CancelAllProduction(tm, P1BaseRules.KindKey(reqBld) + "_destroyed"); continue; }   // 生产建筑被毁 → 整队取消并逐项全额退还
                if (ProdPausedFor(tm))
                {
                    if (Time.frameCount % 120 == 0)
                    {
                        if (reqBld == P1BaseRules.KindBarracks) Log("PROD_PAUSED team=" + tm + " reason=unit_cap units=" + LiveCount(tm) + " cap=" + UnitCapFor(tm));
                        else Log("PROD_PAUSED team=" + tm + " reason=vehicle_cap vehicles=" + VehicleCount(tm) + " cap=" + P1BaseRules.VehicleCapFor(tm));
                    }
                    continue;
                }
                prodProgressArr[tm] += dt;
                if (prodProgressArr[tm] < prodTimeArr[tm]) continue;
                if (unit == P1BaseRules.UnitInfantry)
                {
                    P1Building br = NearestBuiltBuilding(tm, P1BaseRules.KindBarracks, new Vector3(20f, 0f, 40f));
                    Vector3 sp = br != null ? new Vector3(br.transform.position.x + (tm == 0 ? 5.5f : -5.5f), 0f, br.transform.position.z) : new Vector3(24f, 0f, 40f);
                    bool ok = mgr.SpawnProducedSquad(tm, sp, ProducedSquads[tm]);
                    if (ok) ProducedSquads[tm]++;
                    Log("PROD_DONE team=" + tm + " unit=infantry_squad serial=" + (ProducedSquads[tm] - 1) + " spawned=" + (ok ? "true" : "false") + " units_alive=" + CountAliveUnits(tm) + " supply=" + Supply[tm] + " manpower=" + Manpower[tm] + " cap=" + UnitCapFor(tm));
                }
                else if (unit == P1BaseRules.UnitTank)
                {
                    P1Building fac = NearestBuiltBuilding(tm, P1BaseRules.KindArmorFactory, new Vector3(tm == 0 ? 20f : 100f, 0f, 40f));
                    Vector3 sp = fac != null ? new Vector3(fac.transform.position.x, 0f, fac.transform.position.z + (tm == 0 ? -5.5f : 4.5f)) : new Vector3(tm == 0 ? 44f : 76f, 0f, 62f);
                    int idx = mgr.Tanks != null ? mgr.Tanks.SpawnProducedTank(tm, sp, tm == 0 ? 0f : 180f) : -1;
                    bool ok = idx >= 0;
                    if (ok) ProducedTanks[tm]++;
                    if (ok && tm == 1 && mgr.Tanks != null) mgr.Tanks.Order(idx, new Vector3(82f, 0f, 40f));   // 红方 AI：新下线的坦克自动推进到中央公路（与开局红坦克同一集结点）
                    Log("PROD_DONE team=" + tm + " unit=main_battle_tank serial=" + idx + " spawned=" + (ok ? "true" : "false") + " tanks_alive=" + CountTanks(tm) + " vehicles=" + VehicleCount(tm) + " supply=" + Supply[tm] + " vcap=" + P1BaseRules.VehicleCapFor(tm));
                }
                else if (unit == P1BaseRules.UnitFieldGun)
                {
                    P1Building fac = NearestBuiltBuilding(tm, P1BaseRules.KindArtilleryFactory, new Vector3(tm == 0 ? 20f : 100f, 0f, 40f));
                    Vector3 sp = fac != null ? new Vector3(fac.transform.position.x, 0f, fac.transform.position.z - 5.5f) : new Vector3(tm == 0 ? 40f : 80f, 0f, 62f);
                    int idx = mgr.Tanks != null ? mgr.Tanks.SpawnProducedArtillery(tm, sp) : -1;
                    bool ok = idx >= 0;
                    if (ok) ProducedArtillery[tm]++;
                    Log("PROD_DONE team=" + tm + " unit=field_gun serial=" + idx + " spawned=" + (ok ? "true" : "false") + " artillery_alive=" + CountArtillery(tm) + " vehicles=" + VehicleCount(tm) + " supply=" + Supply[tm] + " vcap=" + P1BaseRules.VehicleCapFor(tm));
                }
                prodQueue[tm].RemoveAt(0);
                if (prodQueue[tm].Count > 0)
                {
                    prodProgressArr[tm] = 0f;
                    prodTimeArr[tm] = P1BaseRules.UnitTime(prodQueue[tm][0]);
                    prodActiveArr[tm] = true;
                }
                else
                {
                    prodActiveArr[tm] = false;
                    prodProgressArr[tm] = 0f;
                }
            }
            // 2b) R42：科技研究（研究中心；每阵营一个研究槽位）
            TickResearch(dt);            // 3) R41 补给线路连通性：有已建成 FOB 但该阵营没有存活卡车 → 前线失联（物流被切断）
            for (int tm = 0; tm < 2; tm++)
            {
                int fobs = CountBuildings(tm, P1BaseRules.KindFob, true);
                bool truck = false;
                for (int i = 0; i < Entities.Count; i++) { P1SupplyTruck tk = Entities[i] as P1SupplyTruck; if (tk != null && tk.alive && tk.team == tm) { truck = true; break; } }
                bool broken = fobs > 0 && !truck;
                if (broken && !routeBroken[tm]) Log("SUPPLY_ROUTE_BROKEN team=" + tm + " fobs=" + fobs + " reason=no_truck -> 前线 FOB 缺补，补给/生产受限");
                else if (!broken && routeBroken[tm]) Log("SUPPLY_ROUTE_RESTORED team=" + tm + " fobs=" + fobs + " truck=" + (truck ? "true" : "false"));
                routeBroken[tm] = broken;
                // R41：线路断开（卡车被毁/无车）→ 等待 12 s 后从 HQ 重新派车；有车即恢复
                if (broken)
                {
                    truckRespawn[tm] += dt;
                    if (truckRespawn[tm] >= P1BaseRules.TruckRespawnDelay)
                    {
                        truckRespawn[tm] = 0f;
                        P1Building hq = NearestBuiltBuilding(tm, P1BaseRules.KindHq, Vector3.zero);
                        if (hq != null)
                        {
                            P1SupplyTruck nt = SpawnTruck(tm, new Vector3(hq.transform.position.x + (tm == 0 ? -6f : 6f), 0f, hq.transform.position.z + 4f));
                            Log("TRUCK_DISPATCHED team=" + tm + " truck=" + nt.displayName + " from=" + hq.displayName + " supply=" + Supply[tm]);
                        }
                    }
                }
                else truckRespawn[tm] = 0f;
            }
            // 4) R41 中央广场控制收益（每 5 s 结算一次；仅控制方 ≥2 个存活单位在广场内且对方 <2 个；无控制则无收益）
            captureTimer += dt;
            if (captureTimer >= P1BaseRules.CaptureIncomeInterval)
            {
                captureTimer -= P1BaseRules.CaptureIncomeInterval;
                int bi = 0, ri = 0;
                for (int i = 0; i < mgr.Units.Count; i++)
                {
                    P1Unit u = mgr.Units[i];
                    if (u == null || !u.alive) continue;
                    if (P1BaseRules.Flat(u.transform.position.x, u.transform.position.z, 60f, 40f) <= P1BaseRules.CaptureRadius) { if (u.team == 0) bi++; else ri++; }
                }
                int ctl = P1BaseRules.ControlSide(bi, ri);
                CaptureControl = ctl;
                CaptureTicks++;
                if (ctl >= 0)
                {
                    Supply[ctl] += P1BaseRules.CaptureIncomeSupply;
                    Manpower[ctl] += P1BaseRules.CaptureIncomeManpower;
                    IncomeTotal[ctl] += P1BaseRules.CaptureIncomeSupply;
                    Log("CAPTURE_INCOME team=" + ctl + " blue_in=" + bi + " red_in=" + ri + " +supply=" + P1BaseRules.CaptureIncomeSupply + " +manpower=" + P1BaseRules.CaptureIncomeManpower + " supply=" + Supply[ctl] + " manpower=" + Manpower[ctl]);
                }
                else if (bi + ri > 0) Log("CAPTURE_CONTESTED blue_in=" + bi + " red_in=" + ri);
            }
            // 5) R41 战场弹药补给：己方单位靠近已建成 HQ(10 m)/FOB(14 m) 时每 0.8 s 补 1 发，每发扣 2 补给
            resupplyTimer += dt;
            if (resupplyTimer >= P1BaseRules.ResupplyTickInterval)
            {
                resupplyTimer -= P1BaseRules.ResupplyTickInterval;
                TickResupply();
            }
            // 6) R41 红方 AI 基础经营
            TickRedAI(dt);
        }

        /// <summary>R41：单位是否位于己方已建成 HQ / FOB 的补给圈内。</summary>
        private bool InResupplySite(int team, Vector3 pos)
        {
            for (int i = 0; i < Buildings.Count; i++)
            {
                P1Building b = Buildings[i];
                if (b == null || !b.alive || b.team != team || b.state != 2) continue;
                if (b.kind != P1BaseRules.KindHq && b.kind != P1BaseRules.KindFob) continue;
                float d = P1BaseRules.Flat(pos.x, pos.z, b.transform.position.x, b.transform.position.z);
                if (P1BaseRules.InResupplyRange(d, b.kind)) return true;
            }
            return false;
        }

        /// <summary>R41：弹药补给结算（坦克炮弹 / 野战炮弹 / 反装甲班火箭）；每发消耗 2 补给，补给不足则暂停。</summary>
        private void TickResupply()
        {
            if (mgr == null || mgr.Tanks == null) return;
            for (int i = 0; i < mgr.Tanks.Tanks.Count; i++)
            {
                P1Tank tk = mgr.Tanks.Tanks[i];
                if (tk == null || !tk.alive || tk.shells >= P1TankRules.ShellsMax) continue;
                if (!InResupplySite(tk.team, tk.transform.position)) continue;
                if (Supply[tk.team] < P1BaseRules.ResupplyCostPerRound) { if (Time.frameCount % 300 == 0) Log("AMMO_RESUPPLY_PAUSED unit=" + tk.displayName + " reason=insufficient_supply supply=" + Supply[tk.team]); continue; }
                Supply[tk.team] -= P1BaseRules.ResupplyCostPerRound;
                tk.shells++;
                Log("AMMO_RESUPPLY unit=" + tk.displayName + " kind=Tank ammo=" + tk.shells + "/" + P1TankRules.ShellsMax + " cost=" + P1BaseRules.ResupplyCostPerRound + " supply=" + Supply[tk.team]);
            }
            for (int i = 0; i < mgr.Tanks.Artillery.Count; i++)
            {
                P1Artillery ar = mgr.Tanks.Artillery[i];
                if (ar == null || !ar.alive || ar.shells >= P1ArtilleryRules.ShellsMax) continue;
                if (!InResupplySite(ar.team, ar.transform.position)) continue;
                if (Supply[ar.team] < P1BaseRules.ResupplyCostPerRound) continue;
                Supply[ar.team] -= P1BaseRules.ResupplyCostPerRound;
                ar.shells++;
                Log("AMMO_RESUPPLY unit=" + ar.displayName + " kind=Artillery ammo=" + ar.shells + "/" + P1ArtilleryRules.ShellsMax + " cost=" + P1BaseRules.ResupplyCostPerRound + " supply=" + Supply[ar.team]);
            }
            for (int i = 0; i < mgr.Tanks.AntiArmor.Count; i++)
            {
                P1AntiArmorSquad a = mgr.Tanks.AntiArmor[i];
                if (a == null || !a.alive || a.ammoLeft >= P1AntiArmorRules.Ammo) continue;
                if (!InResupplySite(a.team, a.transform.position)) continue;
                if (Supply[a.team] < P1BaseRules.ResupplyCostPerRound) continue;
                Supply[a.team] -= P1BaseRules.ResupplyCostPerRound;
                a.ammoLeft++;
                Log("AMMO_RESUPPLY unit=" + a.displayName + " kind=AntiArmor ammo=" + a.ammoLeft + "/" + P1AntiArmorRules.Ammo + " cost=" + P1BaseRules.ResupplyCostPerRound + " supply=" + Supply[a.team]);
            }
        }

        /// <summary>R41/R42 红方 AI：工程建 FOB → 建兵营 → 建装甲工厂 → 按经济/兵力生产步兵班与主战坦克（经济宽裕再开炮兵工厂产野战炮）。
        /// 与玩家完全同一套规则：CheckPlaceFor / 扣费 / 工程 / 队列 / 建筑前提 / FOB 前提 / 车辆与部队上限；工厂被毁 → 队列自动取消并全额退还，条件允许时再重建。</summary>
        private void TickRedAI(float dt)
        {
            aiTimer += dt;
            if (aiTimer < P1BaseRules.AiRedThinkInterval) return;
            aiTimer = 0f;
            if (BaseEliminated[1]) return;
            int fobsAny = CountBuildings(1, P1BaseRules.KindFob, false);
            int fobsBuilt = CountBuildings(1, P1BaseRules.KindFob, true);
            int barAny = CountBuildings(1, P1BaseRules.KindBarracks, false);
            int barBuilt = CountBuildings(1, P1BaseRules.KindBarracks, true);
            string why = "";
            if (fobsAny == 0 && aiStage < 1)
            {
                if (AiPlace(1, P1BaseRules.KindFob, new Vector3(P1BaseRules.AiRedFobX, 0f, P1BaseRules.AiRedFobZ), 180, out why)) aiStage = 1;
                else if (Time.frameCount % 300 == 0) Log("AI_RED fob_place_failed reason=" + why);
                return;
            }
            if (fobsBuilt > 0 && barAny == 0 && aiStage < 2)
            {
                if (AiPlace(1, P1BaseRules.KindBarracks, new Vector3(P1BaseRules.AiRedBarracksX, 0f, P1BaseRules.AiRedBarracksZ), 180, out why)) aiStage = 2;
                return;
            }
            // ---- R42：装甲工厂 / 炮兵工厂（与玩家同一套 AiPlace：CheckPlaceFor 合法性 + 扣费 + 派工程） ----
            int armorAny = CountBuildings(1, P1BaseRules.KindArmorFactory, false);
            int armorBuilt = CountBuildings(1, P1BaseRules.KindArmorFactory, true);
            int artyAny = CountBuildings(1, P1BaseRules.KindArtilleryFactory, false);
            int artyBuilt = CountBuildings(1, P1BaseRules.KindArtilleryFactory, true);
            // 先补 2 个步兵班再开装甲工厂（避免把开局兵力全部押在工厂上导致前线被速推——「根据现有兵力与经济决定生产」）
            if (barBuilt > 0 && armorAny == 0 && aiSquadsQueued >= 2)
            {
                if (AiPlace(1, P1BaseRules.KindArmorFactory, new Vector3(P1BaseRules.AiRedArmorX, 0f, P1BaseRules.AiRedArmorZ), 180, out why))
                    Log("AI_RED build=armor_factory supply_left=" + Supply[1] + " stage=" + aiStage);
                else if (Time.frameCount % 300 == 0) Log("AI_RED armor_place_failed reason=" + why + " supply=" + Supply[1]);
            }
            if (armorBuilt > 0 && artyAny == 0 && ProducedTanks[1] >= 1 && Supply[1] >= P1BaseRules.CostArtilleryFactory + P1BaseRules.FieldGunSupply)
            {
                if (AiPlace(1, P1BaseRules.KindArtilleryFactory, new Vector3(P1BaseRules.AiRedArtilleryX, 0f, P1BaseRules.AiRedArtilleryZ), 180, out why))
                    Log("AI_RED build=artillery_factory supply_left=" + Supply[1]);
                else if (Time.frameCount % 300 == 0) Log("AI_RED artillery_place_failed reason=" + why + " supply=" + Supply[1]);
            }
            // ---- R43-A：红方 AI 研究中心（与玩家同一套 AiPlace：CheckPlaceFor 合法性 + 扣费 + 派工程；两座工厂已建成且经济有余力时；3 个候选点位依次尝试） ----
            int researchAny = CountBuildings(1, P1BaseRules.KindResearchCenter, false);
            int researchBuilt = CountBuildings(1, P1BaseRules.KindResearchCenter, true);
            if (armorBuilt > 0 && artyBuilt > 0 && researchAny == 0 && Supply[1] >= P1BaseRules.CostResearchCenter + P1BaseRules.AiRedResearchPlaceBuffer)
            {
                for (int c = 0; c < P1BaseRules.AiRedResearchXs.Length; c++)
                {
                    Vector3 rp = new Vector3(P1BaseRules.AiRedResearchXs[c], 0f, P1BaseRules.AiRedResearchZs[c]);
                    if (AiPlace(1, P1BaseRules.KindResearchCenter, rp, 180, out why))
                    {
                        Log("AI_RED build=research_center site=" + rp.x.ToString("F0") + "," + rp.z.ToString("F0") + " supply_left=" + Supply[1]);
                        break;
                    }
                    else if (Time.frameCount % 300 == 0) Log("AI_RED research_place_failed reason=" + why + " supply=" + Supply[1] + " try=" + c);
                }
            }
            // ---- R42 / GR-P0-02 P0-D-02：装甲/炮兵/步兵生产决策与科技研究独立评估 ----
            // 生产请求失败（缺 FOB / 资源不足 / 队列已满 / 建筑或上限不满足）只影响该项决策，绝不再中断本 Tick 的后续决策。
            // 每 Tick 每项生产最多提交一次；队列为空时才尝试下一项，保证不会重复排队/重复扣费。
            if (armorBuilt > 0 && prodQueue[1].Count == 0)
            {
                int redTanks = CountTanks(1), blueTanks = CountTanks(0);
                bool wantTank = redTanks < blueTanks + 1 && redTanks < P1BaseRules.AiRedMaxTanks && VehicleCount(1) < P1BaseRules.VehicleCapFor(1);
                if (wantTank)
                {
                    int q = QueueUnit(1, P1BaseRules.UnitTank, out why);
                    if (q >= 0)
                        Log("AI_RED queue_tank supply_left=" + Supply[1] + " red_tanks=" + redTanks + " blue_tanks=" + blueTanks + " vehicles=" + VehicleCount(1) + " vcap=" + P1BaseRules.VehicleCapFor(1));
                    else if (Time.frameCount % 300 == 0)
                        Log("AI_RED queue_tank_rejected reason=" + why + " supply=" + Supply[1]);
                }
            }
            if (artyBuilt > 0 && prodQueue[1].Count == 0)
            {
                int redGuns = CountArtillery(1);
                bool wantGun = redGuns < P1BaseRules.AiRedMaxGuns && VehicleCount(1) < P1BaseRules.VehicleCapFor(1);
                if (wantGun)
                {
                    int q = QueueUnit(1, P1BaseRules.UnitFieldGun, out why);
                    if (q >= 0)
                        Log("AI_RED queue_field_gun supply_left=" + Supply[1] + " red_guns=" + redGuns + " vehicles=" + VehicleCount(1) + " vcap=" + P1BaseRules.VehicleCapFor(1));
                    else if (Time.frameCount % 300 == 0)
                        Log("AI_RED queue_field_gun_rejected reason=" + why + " supply=" + Supply[1]);
                }
            }
            // ---- R41 原有：兵营按资源/人力/上限产兵（队列空时排 1 个班；已被 R42 队列取代 prodActiveArr 判定） ----
            if (barBuilt > 0 && prodQueue[1].Count == 0 && aiSquadsQueued < 3 && LiveCount(1) + P1BaseRules.InfManpower <= UnitCapFor(1))
            {
                if (QueueInfantry(1, out why) >= 0)
                {
                    aiSquadsQueued++;
                    Log("AI_RED queue_infantry n=" + aiSquadsQueued + " supply_left=" + Supply[1] + " manpower_left=" + Manpower[1] + " cap=" + UnitCapFor(1) + " live=" + LiveCount(1));
                }
            }
            // ---- R43-A：红方 AI 科技研究（与玩家共用 P1TechRules.PickAiTech ／ StartResearch ／ TickResearch；完成后与玩家吃同一套效果入口） ----
            if (researchBuilt > 0 && !researchActive[1])
            {
                int aiTech = P1TechRules.PickAiTech(armorBuilt > 0, artyBuilt > 0,
                    techDoneArr[1, P1TechRules.TechInfantry], techDoneArr[1, P1TechRules.TechArmor], techDoneArr[1, P1TechRules.TechArtillery],
                    techDoneArr[1, P1TechRules.TechLogistics], techDoneArr[1, P1TechRules.TechDefense], Supply[1]);
                if (aiTech >= 0)
                {
                    if (StartResearch(1, aiTech, out why))
                        Log("AI_RED start_research tech=" + P1TechRules.Key(aiTech) + " cost=" + P1TechRules.Cost(aiTech) + " supply_left=" + Supply[1]);
                    else if (Time.frameCount % 300 == 0) Log("AI_RED research_failed reason=" + why);
                }
            }
        }
        // ---------------- HUD 文本（由 BattleManager 以 0.5 s 节奏缓存） ----------------

        public string StatusLine1()
        {
            int bld = 0;
            for (int k = 0; k < P1BaseRules.BuildingKindCount; k++) bld += CountBuildings(0, k, true);
            return "补给 " + Supply[0] + "  人力 " + Manpower[0] + "  部队 " + CountAliveUnits(0) + "/" + UnitCapFor(0) + "  车辆 " + VehicleCount(0) + "/" + P1BaseRules.VehicleCapFor(0) + "  建筑 " + bld;
        }

        public string StatusLine2()
        {
            P1SupplyTruck t = Truck(0, 0);
            P1Engineer e = Engineer(0, 0);
            string fob = CountBuildings(0, P1BaseRules.KindFob, true) > 0 ? ("FOB×" + CountBuildings(0, P1BaseRules.KindFob, true)) : "无FOB";
            string truck = t == null ? "无车" : (t.alive ? ("卡车:" + t.stateLabel + " 载" + t.cargo) : "卡车:已击毁");
            string eng = e == null ? "无工程" : (e.alive ? ("工程:" + e.stateLabel) : "工程:已击毁");
            string line = fob + "  " + truck + "  " + eng;
            if (prodActive) line += "  生产:" + (ProdPaused ? "暂停(上限)" : Mathf.RoundToInt(prodProgress / prodTime * 100f) + "%");
            if (routeBroken[0]) line += "  补给线:中断";
            line += "  广场:" + (CaptureControl == 0 ? "我方" : (CaptureControl == 1 ? "敌方" : "无人"));
            line += "  敌建筑:" + (CountBuildings(1, P1BaseRules.KindFob, true) + CountBuildings(1, P1BaseRules.KindBarracks, true) + CountBuildings(1, P1BaseRules.KindArmorFactory, true) + CountBuildings(1, P1BaseRules.KindArtilleryFactory, true));
            return line;
        }

        public void LogFinal()
        {
            Log("BASE_FINAL blue_supply=" + Supply[0] + " red_supply=" + Supply[1] + " blue_manpower=" + Manpower[0] + " red_manpower=" + Manpower[1] +
                " blue_built_bld=" + (CountBuildings(0, P1BaseRules.KindHq, true) + CountBuildings(0, P1BaseRules.KindFob, true) + CountBuildings(0, P1BaseRules.KindBarracks, true)) +
                " blue_fob_built=" + CountBuildings(0, P1BaseRules.KindFob, true) + " blue_fob_total=" + CountBuildings(0, P1BaseRules.KindFob, false) +
                " blue_barracks_built=" + CountBuildings(0, P1BaseRules.KindBarracks, true) + " blue_produced_squads=" + ProducedSquads[0] +
                " blue_hq_alive=" + (CountBuildings(0, P1BaseRules.KindHq, true) > 0 ? "true" : "false") + " red_hq_alive=" + (CountBuildings(1, P1BaseRules.KindHq, true) > 0 ? "true" : "false") +
                " blue_eliminated=" + (BaseEliminated[0] ? "true" : "false") + " red_eliminated=" + (BaseEliminated[1] ? "true" : "false") +
                " blue_cap=" + UnitCapFor(0) + " red_cap=" + UnitCapFor(1) + " blue_route_broken=" + (routeBroken[0] ? "true" : "false") + " red_route_broken=" + (routeBroken[1] ? "true" : "false") +
                " red_income_total=" + IncomeTotal[1] + " blue_income_total=" + IncomeTotal[0] + " capture_ticks=" + CaptureTicks + " ai_stage=" + aiStage + " ai_red_squads_queued=" + aiSquadsQueued +
                " red_fob_built=" + CountBuildings(1, P1BaseRules.KindFob, true) + " red_barracks_built=" + CountBuildings(1, P1BaseRules.KindBarracks, true) + " red_produced_squads=" + ProducedSquads[1] +
                " blue_armor_built=" + CountBuildings(0, P1BaseRules.KindArmorFactory, true) + " blue_artillery_built=" + CountBuildings(0, P1BaseRules.KindArtilleryFactory, true) + " blue_research_built=" + CountBuildings(0, P1BaseRules.KindResearchCenter, true) +
                " blue_produced_tanks=" + ProducedTanks[0] + " blue_produced_guns=" + ProducedArtillery[0] + " red_armor_built=" + CountBuildings(1, P1BaseRules.KindArmorFactory, true) + " red_artillery_built=" + CountBuildings(1, P1BaseRules.KindArtilleryFactory, true) + " red_research_built=" + CountBuildings(1, P1BaseRules.KindResearchCenter, true) +
                " red_produced_tanks=" + ProducedTanks[1] + " red_produced_guns=" + ProducedArtillery[1] + " blue_tanks_alive=" + CountTanks(0) + " red_tanks_alive=" + CountTanks(1) +
                " blue_tech_done=" + ResearchDoneCount[0] + " red_tech_done=" + ResearchDoneCount[1] + " blue_vehicles=" + VehicleCount(0) + " red_vehicles=" + VehicleCount(1) +
                " blue_queue=" + prodQueue[0].Count + " red_queue=" + prodQueue[1].Count);
        }
    }
}