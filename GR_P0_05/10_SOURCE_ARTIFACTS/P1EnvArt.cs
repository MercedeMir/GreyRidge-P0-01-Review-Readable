// ENV-01 阶段 2：全地图道路环境系统（雨后泥路 / 路肩碎石与排水沟 / 车辙 / 泥泞段 / 积水 / 路侧草丛 / 基地入口杂物）
// 设计要点：
//   1) 以 P1BattlefieldMap 的实际道路几何（主路 + 南北环路 + 三条纵向连接道，6 段中心线）为唯一依据，
//      沿每条道路的里程按固定间距确定性采样（同一 seed → 同一结果），不再依赖"候选点碰运气"。
//   2) 所有可放置判定为纯函数（P1EnvRules.*RejectReason），无效候选记录原因并在同段沿路前进 / 左右微偏移重试。
//   3) 全部为无碰撞体静态视觉层，只读道路/地形规则，不改寻路、掩体、P1Terrain.HeightAt、基地/战斗数值。
//   4) 材质：6 套原创环境材质（干燥泥土 / 潮湿泥土 / 泥泞路面 / 积水表面 / 碎石路肩 / 草地），
//      其中 4 张为运行时程序化生成的 256² 可平铺噪声贴图，积水为原创轻量 URP Shader（GreyRidge/P1EnvWater）。
//   5) 共享材质 + 每材质一个合并网格 + 静态合批；运行时零分配（除水面 shader 的 _Time 涟漪）。
using System.Collections.Generic;
using UnityEngine;

namespace GreyRidge.P1
{
    public enum EnvRoadKind { Main = 0, Ring = 1, Vertical = 2 }

    /// <summary>道路中心线（与 P1BattlefieldMap.BuildRoads 完全一致：主路宽 5.4 m，环路/纵路宽 4.2 m）。</summary>
    public struct EnvRoadSeg
    {
        public float x0, z0, x1, z1;
        public float dx, dz;      // 单位方向（起点→终点）
        public float halfW;       // 车行道半宽
        public float length;
        public EnvRoadKind kind;
    }

    /// <summary>沿道路方向的长条元素（车辙 / 路肩碎石 / 排水沟）。</summary>
    public struct EnvStrip
    {
        public float cx, cz;      // 中心
        public float dx, dz;      // 沿路方向
        public float len, width;
        public byte roadKind;
        public byte heavy;        // 1 = 主路重车外轮迹（较窄较淡）
    }

    /// <summary>团块元素（泥泞段 / 水坑）。rx 沿道路方向，rz 垂直道路方向。</summary>
    public struct EnvBlob
    {
        public float x, z, rx, rz;
        public float dx, dz;      // 所在道路方向（长轴方向）
        public byte type;         // 0 = 车辙带内（被碾压区域），1 = 路肩
        public byte roadKind;
    }

    public struct EnvTuft
    {
        public float x, z, h, w, yaw;
        public byte kind;         // 0 = 空地散草，1 = 沿路路侧，2 = 被压倒的植被
    }

    public sealed class EnvPlan
    {
        public int Seed;
        public List<EnvStrip> Ruts = new List<EnvStrip>();
        public List<EnvStrip> Shoulders = new List<EnvStrip>();
        public List<EnvStrip> Ditches = new List<EnvStrip>();
        public List<EnvBlob> Soils = new List<EnvBlob>();
        public List<EnvBlob> Muds = new List<EnvBlob>();
        public List<EnvBlob> Puddles = new List<EnvBlob>();
        public List<EnvTuft> Grass = new List<EnvTuft>();

        public int[] RutsPerKind = new int[3];
        public int[] ShouldersPerKind = new int[3];
        public int[] MudPerKind = new int[3];
        public int[] PuddlePerKind = new int[3];

        public int PuddleRutTotal, PuddleShoulderTotal;
        public int MudRutTotal, MudShoulderTotal;
        public int CandPuddles, CandMuds;
        public int[] PuddleRejects = new int[9];
        public int[] MudRejects = new int[9];
        public int PuddleSpacingRejects, MudSpacingRejects;
        public int RutSkippedPlaza;
        public int GrassField, GrassRoadside, GrassFlattened;
    }

    /// <summary>确定性伪随机（xorshift32，不依赖 System.Random 实现细节）。</summary>
    public struct EnvRng
    {
        uint s;
        public EnvRng(int seed) { s = (uint)seed * 2654435761u + 0x9E3779B9u; if (s == 0u) s = 1u; }
        public uint NextU() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        public float Next01() { return (NextU() & 0xFFFFFFu) / 16777216f; }
        public float Range(float a, float b) { return a + (b - a) * Next01(); }
    }

    /// <summary>ENV-01 纯规则（可单测）：道路网、可放置判定、确定性采样计划。</summary>
    public static class P1EnvRules
    {
        public const int Seed = 2024;
        public const float GrassMaxHeight = 0.55f;          // 草丛高度上限（不遮步兵轮廓）
        public const float RutWidth = 0.24f;
        public const float RutHalfGauge = 1.5f;             // 车辙距道路中心线的半轮距（轮距 3.0 m）
        public const float MainRoadHalf = 3.5f;

        // 8 栋民房（与 P1BattlefieldMap.BuildBuildings 一致）的避让半径
        public static readonly float[] BuildingsX = { 30f, 50f, 80f, 100f, 30f, 52f, 80f, 104f };
        public static readonly float[] BuildingsZ = { 9.5f, 8.5f, 9.5f, 9f, 71f, 72f, 71f, 71.5f };
        public const float BuildingClearRadius = 6.5f;

        public const float CenterFreeHalf = 1.15f;          // 中心通行带半宽：水坑不得侵入
        public const float RutBandHalf = 0.35f;             // 车行道内仅允许贴近车辙带的半宽
        public const float PuddleShoulderExtra = 2.7f;      // 路肩带外缘距车行道边界的最大距离
        public const float MudShoulderExtra = 2.4f;
        public const float PuddleMinSpacing = 4.2f;
        public const float MudMinSpacing = 5.0f;
        public const float PlazaExclude = 10.5f;
        public const float GateClearRadius = 3.5f;

        // 拒绝原因编码（0 = 合法）
        public const int RejOk = 0;
        public const int RejCenterBand = 1;     // 车道中心通行带 / 车行道内非车辙带
        public const int RejFarFromRoad = 2;    // 离所有道路过远或越过道路端点
        public const int RejPlaza = 3;          // 中央据点广场
        public const int RejBasePad = 4;        // 双方基地台地
        public const int RejHighGround = 5;     // 高地顶面/裙边
        public const int RejBuilding = 6;       // 民房避让圈
        public const int RejOtherRoad = 7;      // 落在其它道路车行道内（路口）
        public const int RejBaseGate = 8;       // 基地出入口

        // 6 段道路中心线：主路 (2,40)-(118,40)；北环路 z=26；南环路 z=54；纵路 x=34 / 60 / 86
        public static readonly EnvRoadSeg[] Roads = new EnvRoadSeg[]
        {
            MakeRoad(2f, 40f, 118f, 40f, 2.7f, EnvRoadKind.Main),
            MakeRoad(34f, 26f, 86f, 26f, 2.1f, EnvRoadKind.Ring),
            MakeRoad(34f, 54f, 86f, 54f, 2.1f, EnvRoadKind.Ring),
            MakeRoad(34f, 23.9f, 34f, 56.1f, 2.1f, EnvRoadKind.Vertical),
            MakeRoad(60f, 23.9f, 60f, 56.1f, 2.1f, EnvRoadKind.Vertical),
            MakeRoad(86f, 23.9f, 86f, 56.1f, 2.1f, EnvRoadKind.Vertical),
        };

        static EnvRoadSeg MakeRoad(float x0, float z0, float x1, float z1, float halfW, EnvRoadKind kind)
        {
            float dx = x1 - x0, dz = z1 - z0;
            float len = Mathf.Sqrt(dx * dx + dz * dz);
            return new EnvRoadSeg { x0 = x0, z0 = z0, x1 = x1, z1 = z1, dx = dx / len, dz = dz / len, halfW = halfW, length = len, kind = kind };
        }

        public static string KindName(int k) { return k == 0 ? "Main" : (k == 1 ? "Ring" : "Vertical"); }

        /// <summary>点到第 seg 段中心线的投影：s 为沿路里程（未截断，可能越界），lat 为左正右负的横向偏移，dist 为到线段的欧氏距离。</summary>
        public static void ProjectToRoad(int seg, float x, float z, out float s, out float lat, out float dist)
        {
            EnvRoadSeg r = Roads[seg];
            float px = x - r.x0, pz = z - r.z0;
            s = px * r.dx + pz * r.dz;
            float nx = -r.dz, nz = r.dx;
            lat = px * nx + pz * nz;
            float sc = Mathf.Clamp(s, 0f, r.length);
            float qx = x - (r.x0 + r.dx * sc), qz = z - (r.z0 + r.dz * sc);
            dist = Mathf.Sqrt(qx * qx + qz * qz);
        }

        public struct RoadHit { public int seg; public float s; public float lat; public float dist; }

        /// <summary>最近的道路段（按到线段的欧氏距离）。</summary>
        public static RoadHit NearestRoad(float x, float z)
        {
            RoadHit best = new RoadHit { seg = 0, s = 0f, lat = 0f, dist = float.MaxValue };
            for (int i = 0; i < Roads.Length; i++)
            {
                float s, lat, d;
                ProjectToRoad(i, x, z, out s, out lat, out d);
                if (d < best.dist) { best.seg = i; best.s = s; best.lat = lat; best.dist = d; }
            }
            return best;
        }

        /// <summary>点是否落在"除 excludeSeg 之外"的某条道路车行道内（含 margin 余量），用于路口避让。</summary>
        public static bool InOtherRoadCarriageway(float x, float z, int excludeSeg, float margin)
        {
            for (int i = 0; i < Roads.Length; i++)
            {
                if (i == excludeSeg) continue;
                float s, lat, d;
                ProjectToRoad(i, x, z, out s, out lat, out d);
                if (d <= Roads[i].halfW + margin) return true;
            }
            return false;
        }

        /// <summary>道路第 seg 段上里程 s、横向偏移 lat 处的世界坐标。</summary>
        public static void RoadPoint(int seg, float s, float lat, out float x, out float z)
        {
            EnvRoadSeg r = Roads[seg];
            x = r.x0 + r.dx * s - r.dz * lat;
            z = r.z0 + r.dz * s + r.dx * lat;
        }

        /// <summary>水坑可放置判定（返回拒绝原因；RejOk=0 表示合法）。</summary>
        public static int PuddleRejectReason(float x, float z)
        {
            RoadHit h = NearestRoad(x, z);
            EnvRoadSeg r = Roads[h.seg];
            float latAbs = Mathf.Abs(h.lat);
            if (h.s < 0.2f || h.s > r.length - 0.2f) return RejFarFromRoad;
            if (latAbs > r.halfW + PuddleShoulderExtra) return RejFarFromRoad;
            if (latAbs < CenterFreeHalf) return RejCenterBand;
            if (latAbs <= r.halfW + 0.05f)
            {
                // 车行道内只允许贴着车辙带（被车辆反复碾压后积水的车辙坑）
                if (Mathf.Abs(latAbs - RutHalfGauge) > RutBandHalf) return RejCenterBand;
            }
            if (InOtherRoadCarriageway(x, z, h.seg, 0.9f)) return RejOtherRoad;
            if (P1BaseRules.Flat(x, z, 60f, 40f) <= PlazaExclude) return RejPlaza;
            if (InBasePad(x, z)) return RejBasePad;
            if (P1BaseRules.Flat(x, z, 32f, 56.5f) <= GateClearRadius || P1BaseRules.Flat(x, z, 88f, 56.5f) <= GateClearRadius) return RejBaseGate;
            if (P1Terrain.OnHighGround(x, z)) return RejHighGround;
            for (int i = 0; i < BuildingsX.Length; i++)
                if (P1BaseRules.Flat(x, z, BuildingsX[i], BuildingsZ[i]) < BuildingClearRadius) return RejBuilding;
            return RejOk;
        }

        public static bool PuddleAllowed(float x, float z) { return PuddleRejectReason(x, z) == RejOk; }

        /// <summary>泥泞段可放置判定：路肩带或车行道内（不要求避开中心带——泥泞路面可横跨车道），避开路口/广场/基地/建筑/高地。</summary>
        public static int MudRejectReason(float x, float z)
        {
            RoadHit h = NearestRoad(x, z);
            EnvRoadSeg r = Roads[h.seg];
            float latAbs = Mathf.Abs(h.lat);
            if (h.s < 0.2f || h.s > r.length - 0.2f) return RejFarFromRoad;
            if (latAbs > r.halfW + MudShoulderExtra) return RejFarFromRoad;
            if (InOtherRoadCarriageway(x, z, h.seg, 0.9f)) return RejOtherRoad;
            if (P1BaseRules.Flat(x, z, 60f, 40f) <= PlazaExclude) return RejPlaza;
            if (InBasePad(x, z)) return RejBasePad;
            if (P1BaseRules.Flat(x, z, 32f, 56.5f) <= GateClearRadius || P1BaseRules.Flat(x, z, 88f, 56.5f) <= GateClearRadius) return RejBaseGate;
            if (P1Terrain.OnHighGround(x, z)) return RejHighGround;
            for (int i = 0; i < BuildingsX.Length; i++)
                if (P1BaseRules.Flat(x, z, BuildingsX[i], BuildingsZ[i]) < BuildingClearRadius) return RejBuilding;
            return RejOk;
        }

        public static bool MudAllowed(float x, float z) { return MudRejectReason(x, z) == RejOk; }

        static bool InBasePad(float x, float z)
        {
            if (x >= 2f && x <= 24f && z >= 25f && z <= 55f) return true;
            if (x >= 96f && x <= 118f && z >= 25f && z <= 55f) return true;
            return false;
        }

        /// <summary>草丛可放：不在任何道路走廊内、不在建筑避让圈内、不在双方基地台地、不在高地上。</summary>
        public static bool GrassAllowed(float x, float z)
        {
            if (P1BaseRules.IsRoadCorridor(x, z)) return false;
            if (InBasePad(x, z)) return false;
            if (P1Terrain.OnHighGround(x, z)) return false;
            for (int i = 0; i < BuildingsX.Length; i++)
                if (P1BaseRules.Flat(x, z, BuildingsX[i], BuildingsZ[i]) < BuildingClearRadius) return false;
            return true;
        }

        /// <summary>车辙两条带的横向坐标（沿 x 方向的道路，中心线 zCenter）。</summary>
        public static float[] RutOffsets(float zCenter) { return new[] { zCenter - RutHalfGauge, zCenter + RutHalfGauge }; }

        /// <summary>车辙是否在道路车行道内（离中心线不超过 MainRoadHalf - 0.5）。</summary>
        public static bool RutInsideCarriageway(float zCenter, float rutZ) { return Mathf.Abs(rutZ - zCenter) <= MainRoadHalf - 0.5f; }

        static bool TooClose(List<EnvBlob> list, float x, float z, float minDist)
        {
            float d2 = minDist * minDist;
            for (int i = 0; i < list.Count; i++)
            {
                float dx = list[i].x - x, dz = list[i].z - z;
                if (dx * dx + dz * dz < d2) return true;
            }
            return false;
        }

        /// <summary>确定性环境生成计划：同 seed 同结果；纯函数、无 Unity 对象依赖（可 EditMode 单测）。</summary>
        public static EnvPlan BuildPlan(int seed)
        {
            EnvPlan p = new EnvPlan { Seed = seed };
            EnvRng rng = new EnvRng(seed);

            // ---------- 1) 沿每条道路：路肩碎石 / 排水沟 / 裸露土壤 / 车辙 ----------
            for (int si = 0; si < Roads.Length; si++)
            {
                EnvRoadSeg r = Roads[si];
                bool main = r.kind == EnvRoadKind.Main;
                int rk = (int)r.kind;

                // 1a) 路肩碎石（3.2–5.6 m 分段，宽窄抖动，段间留小缺口：不笔直不成线）
                for (int side = -1; side <= 1; side += 2)
                {
                    float s = 0.45f;
                    while (s < r.length - 0.6f)
                    {
                        float len = Mathf.Min(rng.Range(main ? 3.2f : 2.6f, main ? 5.6f : 4.2f), r.length - 0.2f - s);
                        float w = rng.Range(main ? 0.95f : 0.65f, main ? 1.55f : 1.05f);
                        float jit = rng.Range(-0.05f, 0.05f);
                        if (len >= 0.9f)
                        {
                            float sc = s + len * 0.5f;
                            float lat = side * (r.halfW + w * 0.5f + 0.03f + jit);
                            float x, z;
                            RoadPoint(si, sc, lat, out x, out z);
                            bool blocked = InOtherRoadCarriageway(x, z, si, 0.7f) || P1BaseRules.Flat(x, z, 60f, 40f) < 9.2f;
                            if (!blocked)
                            {
                                p.Shoulders.Add(new EnvStrip { cx = x, cz = z, dx = r.dx, dz = r.dz, len = len, width = w, roadKind = (byte)rk });
                                p.ShouldersPerKind[rk]++;
                                // 排水沟：约 55% 的碎石段外侧有，长度略短
                                if (rng.Next01() < 0.55f)
                                {
                                    float dw = rng.Range(0.20f, 0.36f);
                                    float dlat = side * (r.halfW + w + 0.10f + dw * 0.5f);
                                    float dxp, dzp;
                                    RoadPoint(si, sc, dlat, out dxp, out dzp);
                                    if (!InOtherRoadCarriageway(dxp, dzp, si, 0.5f) && P1BaseRules.Flat(dxp, dzp, 60f, 40f) > 9.2f)
                                        p.Ditches.Add(new EnvStrip { cx = dxp, cz = dzp, dx = r.dx, dz = r.dz, len = len * rng.Range(0.7f, 0.95f), width = dw, roadKind = (byte)rk });
                                }
                                // 裸露土壤斑：约 34% 的碎石段外侧
                                if (rng.Next01() < 0.34f)
                                {
                                    float slat = side * (r.halfW + rng.Range(1.35f, 1.95f));
                                    float sx, sz;
                                    RoadPoint(si, sc + rng.Range(-0.5f, 0.5f), slat, out sx, out sz);
                                    if (!InOtherRoadCarriageway(sx, sz, si, 0.4f))
                                        p.Soils.Add(new EnvBlob { x = sx, z = sz, rx = rng.Range(0.55f, 0.95f), rz = rng.Range(0.34f, 0.58f), dx = r.dx, dz = r.dz, type = 1, roadKind = (byte)rk });
                                }
                            }
                        }
                        s += len + rng.Range(0.10f, 0.55f);
                    }
                }

                // 1b) 车辙：两条成对轮迹带（轮距 3.0 m），分段 1.8–3.4 m + 抖动 + 缺口
                for (int lane = 0; lane < 2; lane++)
                {
                    float lat0 = (lane == 0 ? -1f : 1f) * RutHalfGauge;
                    float s = 0.8f;
                    while (s < r.length - 1.0f)
                    {
                        float len = rng.Range(1.8f, 3.4f);
                        if (rng.Next01() < 0.16f) { s += rng.Range(0.8f, 1.5f); continue; }
                        float lat = lat0 + rng.Range(-0.12f, 0.12f);
                        float w = RutWidth * rng.Range(0.72f, 1.05f);
                        float sc = s + len * 0.5f;
                        float x, z;
                        RoadPoint(si, sc, lat, out x, out z);
                        if (P1BaseRules.Flat(x, z, 60f, 40f) < 8.9f) { p.RutSkippedPlaza++; s += len + rng.Range(0.06f, 0.35f); continue; }
                        p.Ruts.Add(new EnvStrip { cx = x, cz = z, dx = r.dx, dz = r.dz, len = len, width = w, roadKind = (byte)rk });
                        p.RutsPerKind[rk]++;
                        s += len + rng.Range(0.06f, 0.35f);
                    }
                }

                // 1c) 主路重车外轮迹：额外一组较窄轮印，局部出现（非全程）
                if (main)
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float s = rng.Range(6f, 12f);
                        while (s < r.length - 3f)
                        {
                            float len = rng.Range(1.4f, 2.6f);
                            float lat = side * rng.Range(2.02f, 2.24f);
                            float sc = s + len * 0.5f;
                            float x, z;
                            RoadPoint(si, sc, lat, out x, out z);
                            if (P1BaseRules.Flat(x, z, 60f, 40f) > 9.6f && !InOtherRoadCarriageway(x, z, si, 0.4f))
                            {
                                p.Ruts.Add(new EnvStrip { cx = x, cz = z, dx = r.dx, dz = r.dz, len = len, width = RutWidth * rng.Range(0.68f, 0.92f), roadKind = (byte)rk, heavy = 1 });
                                p.RutsPerKind[rk]++;
                            }
                            s += len + rng.Range(4f, 9f);
                        }
                    }
                }
            }

            // ---------- 2) 泥泞重点区域（沿路确定性候选 + 无效则沿路/偏移重试） ----------
            for (int si = 0; si < Roads.Length; si++)
            {
                EnvRoadSeg r = Roads[si];
                bool main = r.kind == EnvRoadKind.Main;
                int rk = (int)r.kind;
                float spacing = main ? 19.0f : 16.5f;
                float s = main ? 13.5f : 5.0f;
                int k = 0;
                while (s < r.length - 1.6f)
                {
                    k++;
                    int side = (k % 2 == 0) ? 1 : -1;
                    bool onRoad = rng.Next01() < 0.60f;
                    float lat = onRoad ? side * rng.Range(0.85f, 1.85f) : side * (r.halfW + rng.Range(0.35f, 1.15f));
                    float rx = rng.Range(1.7f, 2.7f), rz = rng.Range(0.85f, 1.30f);
                    bool placed = false;
                    for (int attempt = 0; attempt < 3 && !placed; attempt++)
                    {
                        float sc = s + (attempt == 0 ? 0f : (attempt == 1 ? 2.4f : -2.4f));
                        float l2 = lat + (attempt == 0 ? 0f : (attempt == 1 ? 0.45f : -0.45f) * side);
                        if (sc < 1.2f + rx || sc > r.length - 1.2f - rx) continue;
                        float x, z;
                        RoadPoint(si, sc, l2, out x, out z);
                        p.CandMuds++;
                        int why = MudRejectReason(x, z);
                        if (why != RejOk) { p.MudRejects[why]++; continue; }
                        if (TooClose(p.Muds, x, z, MudMinSpacing)) { p.MudSpacingRejects++; continue; }
                        p.Muds.Add(new EnvBlob { x = x, z = z, rx = rx, rz = rz, dx = r.dx, dz = r.dz, type = onRoad ? (byte)0 : (byte)1, roadKind = (byte)rk });
                        p.MudPerKind[rk]++;
                        if (onRoad) p.MudRutTotal++; else p.MudShoulderTotal++;
                        placed = true;
                    }
                    s += spacing * rng.Range(0.85f, 1.2f);
                }
            }

            // ---------- 3) 水坑（车辙内积水 + 路肩积水；沿路确定性候选 + 无效则沿路/左右重试） ----------
            for (int si = 0; si < Roads.Length; si++)
            {
                EnvRoadSeg r = Roads[si];
                bool main = r.kind == EnvRoadKind.Main;
                int rk = (int)r.kind;
                float spacing = main ? 14.0f : 12.5f;
                // 主路：从蓝方台地以东 (x≈30) 开始，避开台地；环/纵路：从端部内侧开始
                float s = main ? 28.0f : (r.kind == EnvRoadKind.Ring ? 4.6f : 3.6f);
                int k = 0;
                while (s < r.length - 1.8f)
                {
                    k++;
                    int side = (k % 2 == 0) ? 1 : -1;
                    bool rutType = rng.Next01() < 0.58f;
                    float lat = rutType ? side * (RutHalfGauge + rng.Range(-0.12f, 0.16f)) : side * (r.halfW + rng.Range(0.6f, 1.65f));
                    float rx = rutType ? rng.Range(0.95f, 1.65f) : rng.Range(0.72f, 1.28f);
                    float rz = rutType ? rng.Range(0.30f, 0.46f) : rng.Range(0.46f, 0.82f);
                    bool placed = false;
                    for (int attempt = 0; attempt < 4 && !placed; attempt++)
                    {
                        float ds = attempt == 0 ? 0f : (attempt == 1 ? 2.4f : (attempt == 2 ? -2.4f : 4.8f));
                        float dlat = attempt == 0 ? 0f : ((attempt == 1 || attempt == 3) ? 0.32f : -0.32f) * side;
                        float sc = s + ds;
                        float l2 = lat + dlat;
                        if (sc < 0.4f + rx || sc > r.length - 0.4f - rx) continue;
                        float x, z;
                        RoadPoint(si, sc, l2, out x, out z);
                        p.CandPuddles++;
                        int why = PuddleRejectReason(x, z);
                        if (why != RejOk) { p.PuddleRejects[why]++; continue; }
                        if (TooClose(p.Puddles, x, z, PuddleMinSpacing)) { p.PuddleSpacingRejects++; continue; }
                        p.Puddles.Add(new EnvBlob { x = x, z = z, rx = rx, rz = rz, dx = r.dx, dz = r.dz, type = rutType ? (byte)0 : (byte)1, roadKind = (byte)rk });
                        p.PuddlePerKind[rk]++;
                        if (rutType) p.PuddleRutTotal++; else p.PuddleShoulderTotal++;
                        placed = true;
                    }
                    s += spacing * rng.Range(0.85f, 1.2f);
                }
            }

            // ---------- 4) 草丛：空地散草（≤300，同阶段 1 规则）+ 沿路路侧杂草 + 被压倒植被 ----------
            int placedGrass = 0, tries = 0;
            while (placedGrass < 300 && tries < 1400)
            {
                tries++;
                float x = rng.Range(6f, 114f), z = rng.Range(12f, 70f);
                if (!GrassAllowed(x, z)) continue;
                p.Grass.Add(new EnvTuft { x = x, z = z, h = rng.Range(0.24f, GrassMaxHeight), w = rng.Range(0.36f, 0.72f), yaw = rng.Range(0f, 180f), kind = 0 });
                placedGrass++;
            }
            p.GrassField = placedGrass;
            for (int si = 0; si < Roads.Length; si++)
            {
                EnvRoadSeg r = Roads[si];
                for (int side = -1; side <= 1; side += 2)
                {
                    float s = rng.Range(0.6f, 2.2f);
                    while (s < r.length - 0.6f)
                    {
                        float lat = side * (r.halfW + rng.Range(2.55f, 3.3f));
                        float x, z;
                        RoadPoint(si, s, lat, out x, out z);
                        bool flat = rng.Next01() < 0.10f;
                        float h = flat ? rng.Range(0.05f, 0.11f) : rng.Range(0.16f, 0.40f);
                        float w = flat ? rng.Range(0.55f, 0.98f) : rng.Range(0.36f, 0.68f);
                        float yaw = rng.Range(0f, 180f);
                        if (GrassAllowed(x, z))
                        {
                            p.Grass.Add(new EnvTuft { x = x, z = z, h = h, w = w, yaw = yaw, kind = flat ? (byte)2 : (byte)1 });
                            if (flat) p.GrassFlattened++; else p.GrassRoadside++;
                        }
                        s += rng.Range(2.4f, 4.8f);
                    }
                }
            }
            return p;
        }
    }

    public class P1EnvArt : MonoBehaviour
    {
        /// <summary>最近一次 Init 生成的环境计划（只读诊断 / 截图工具取景使用）。</summary>
        public static EnvPlan LastPlan;

        private class Geo
        {
            public readonly List<Vector3> v = new List<Vector3>(64);
            public readonly List<Vector3> n = new List<Vector3>(64);
            public readonly List<Vector2> uv = new List<Vector2>(64);
            public readonly List<int> t = new List<int>(96);
            public int tris;
            public void Tri(Vector3 a, Vector3 b, Vector3 c, float uvScale) { TriUV(a, b, c, new Vector2(a.x, a.z) * uvScale, new Vector2(b.x, b.z) * uvScale, new Vector2(c.x, c.z) * uvScale); }
            public void TriUV(Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc)
            {
                Vector3 nn = Vector3.Cross(b - a, c - a).normalized;
                if (nn.y < 0f) nn = -nn;
                int i0 = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(nn); n.Add(nn); n.Add(nn);
                uv.Add(ua); uv.Add(ub); uv.Add(uc);
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2); tris++;
            }
            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float uvScale) { Tri(a, b, c, uvScale); Tri(a, c, d, uvScale); }
            /// <summary>XZ 平面上的凸多边形（顶点 Vector3 的 y 有效），uv 取世界 xz。</summary>
            public void Poly(List<Vector3> p, float uvScale)
            {
                if (p.Count < 3) return;
                float area = 0f;
                for (int i = 0; i < p.Count; i++) { Vector3 a = p[i], b = p[(i + 1) % p.Count]; area += a.x * b.z - b.x * a.z; }
                bool flip = area > 0f;
                for (int i = 1; i + 1 < p.Count; i++)
                {
                    if (flip) Tri(p[0], p[i + 1], p[i], uvScale); else Tri(p[0], p[i], p[i + 1], uvScale);
                }
            }
            /// <summary>三角扇（水面用）：中心 c 带独立 uv，边界顶点带各自 uv（径向深度）。</summary>
            public void Fan(Vector3 c, Vector2 cuv, List<Vector3> p, List<Vector2> puv)
            {
                if (p.Count < 3) return;
                float area = 0f;
                for (int i = 0; i < p.Count; i++) { Vector3 a = p[i], b = p[(i + 1) % p.Count]; area += a.x * b.z - b.x * a.z; }
                bool flip = area > 0f;
                for (int i = 0; i < p.Count; i++)
                {
                    int j = (i + 1) % p.Count;
                    if (flip) TriUV(c, p[j], p[i], cuv, puv[j], puv[i]); else TriUV(c, p[i], p[j], cuv, puv[i], puv[j]);
                }
            }
            /// <summary>矩形盒（顶面 + 4 侧面），baseY 为底面 y，yaw 为 Y 轴旋转角（度）。</summary>
            public void Box(float cx, float cz, float w, float h, float d, float yaw, float baseY, float uvScale)
            {
                float r = yaw * Mathf.Deg2Rad; float cs = Mathf.Cos(r), sn = Mathf.Sin(r);
                Vector3 P(float lx, float ly, float lz) { float x = lx * cs + lz * sn; float z = -lx * sn + lz * cs; return new Vector3(cx + x, baseY + ly, cz + z); }
                float hw = w * 0.5f, hd = d * 0.5f;
                Vector3 a = P(-hw, 0, -hd), b = P(hw, 0, -hd), c = P(hw, 0, hd), e = P(-hw, 0, hd);
                Vector3 a1 = P(-hw, h, -hd), b1 = P(hw, h, -hd), c1 = P(hw, h, hd), e1 = P(-hw, h, hd);
                Quad(a1, e1, c1, b1, uvScale);
                Quad(a, b, b1, a1, uvScale); Quad(b, c, c1, b1, uvScale); Quad(c, e, e1, c1, uvScale); Quad(e, a, a1, e1, uvScale);
            }
        }

        private struct MatDef { public string key; public Color c; public string tex; public float smooth; public string shader; }
        private readonly List<MatDef> defs = new List<MatDef>();
        private readonly List<Geo> geos = new List<Geo>();
        private readonly Dictionary<string, int> matIdx = new Dictionary<string, int>();
        private readonly Dictionary<string, Texture2D> procTex = new Dictionary<string, Texture2D>();

        private Transform root;
        private EnvRng planRng;          // 网格阶段的可重复随机（形状抖动），与计划 RNG 分离
        private int cntProp;
        private int procTexCount;

        private int M(string key, Color c, string tex = null, float smooth = 0.12f, string shader = null)
        {
            int idx;
            if (matIdx.TryGetValue(key, out idx)) return idx;
            defs.Add(new MatDef { key = key, c = c, tex = tex, smooth = smooth, shader = shader });
            geos.Add(new Geo());
            idx = geos.Count - 1; matIdx[key] = idx; return idx;
        }

        // ======================= 程序化贴图（原创，无外部资源） =======================
        /// <summary>可平铺 2D 值噪声：周期 (px, py) 的随机格点 + smoothstep 双线性插值。</summary>
        private struct Noise2D
        {
            float[] g; int px, py;
            public Noise2D(int periodX, int periodY, int seed)
            {
                px = periodX; py = periodY; g = new float[px * py];
                uint s = (uint)seed * 747796405u + 2891336453u; if (s == 0u) s = 1u;
                for (int i = 0; i < g.Length; i++) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; g[i] = (s & 0xFFFFu) / 65536f; }
            }
            public float Sample(float u, float v)
            {
                float x = u * px, y = v * py;
                int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
                float fx = x - x0, fy = y - y0;
                fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
                int xa = ((x0 % px) + px) % px, xb = (xa + 1) % px, ya = ((y0 % py) + py) % py, yb = (ya + 1) % py;
                float a = g[ya * px + xa], b = g[ya * px + xb], c = g[yb * px + xa], d = g[yb * px + xb];
                return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
            }
        }

        private Texture2D FinishTex(string name, Color[] px, int size)
        {
            Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, true);
            t.name = name;
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            t.SetPixels(px);
            t.Apply(true, false);
            procTexCount++;
            return t;
        }

        /// <summary>泥地（潮湿/泥泞/车辙共用）：大块湿斑更暗，中尺度泥团，细颗粒与小石子。</summary>
        private Texture2D TexMud(int seed, int size = 256)
        {
            Noise2D a = new Noise2D(4, 4, seed + 11), b = new Noise2D(14, 14, seed + 23), c = new Noise2D(56, 56, seed + 37);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float big = a.Sample(u, v), mid = b.Sample(u, v), fine = c.Sample(u, v);
                    float shade = 0.80f + 0.22f * (big - 0.5f) + 0.20f * (mid - 0.5f) + 0.15f * (fine - 0.5f);
                    float wet = Mathf.Clamp01((big - 0.50f) * 3.4f);
                    shade *= Mathf.Lerp(1.0f, 0.78f, wet);
                    if (fine > 0.88f) shade += 0.15f; else if (fine < 0.09f) shade -= 0.12f;
                    shade = Mathf.Clamp(shade, 0.46f, 1.0f);
                    px[y * size + x] = new Color(shade, shade * 0.985f, shade * 0.945f, 1f);
                }
            }
            return FinishTex("EnvTex_Mud", px, size);
        }

        /// <summary>干燥泥土：更亮、颗粒感强、低对比。</summary>
        private Texture2D TexDryDirt(int seed, int size = 256)
        {
            Noise2D a = new Noise2D(5, 5, seed + 41), b = new Noise2D(18, 18, seed + 53), c = new Noise2D(64, 64, seed + 67);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float big = a.Sample(u, v), mid = b.Sample(u, v), fine = c.Sample(u, v);
                    float shade = 0.86f + 0.12f * (big - 0.5f) + 0.14f * (mid - 0.5f) + 0.16f * (fine - 0.5f);
                    if (fine > 0.90f) shade += 0.14f; else if (fine < 0.08f) shade -= 0.14f;
                    shade = Mathf.Clamp(shade, 0.56f, 1.0f);
                    px[y * size + x] = new Color(shade, shade * 0.975f, shade * 0.93f, 1f);
                }
            }
            return FinishTex("EnvTex_DryDirt", px, size);
        }

        /// <summary>碎石路肩：块状石子（高值噪声团块）嵌在暗色土缝里。</summary>
        private Texture2D TexGravel(int seed, int size = 256)
        {
            Noise2D a = new Noise2D(6, 6, seed + 71), b = new Noise2D(40, 40, seed + 83), c = new Noise2D(72, 72, seed + 97), d = new Noise2D(128, 128, seed + 101);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float big = a.Sample(u, v), stone = b.Sample(u, v), speck = c.Sample(u, v), fine = d.Sample(u, v);
                    float shade;
                    if (stone > 0.56f)
                    {
                        float k = Mathf.Clamp01((stone - 0.56f) / 0.30f);
                        shade = 0.70f + 0.15f * k + 0.07f * (speck - 0.5f) + 0.06f * (fine - 0.5f);
                    }
                    else
                    {
                        shade = 0.54f + 0.12f * big + 0.07f * (speck - 0.5f);
                    }
                    shade = Mathf.Clamp(shade, 0.50f, 1.0f);
                    px[y * size + x] = new Color(shade, shade * 0.97f, shade * 0.92f, 1f);
                }
            }
            return FinishTex("EnvTex_Gravel", px, size);
        }

        /// <summary>草地：沿 v 方向拉长的草叶条纹 + 大块黄绿变化。</summary>
        private Texture2D TexGrass(int seed, int size = 256)
        {
            Noise2D a = new Noise2D(4, 4, seed + 103), b = new Noise2D(48, 5, seed + 113), c = new Noise2D(96, 10, seed + 127), d = new Noise2D(16, 16, seed + 131);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float big = a.Sample(u, v), blade = b.Sample(u, v), blade2 = c.Sample(u, v), clump = d.Sample(u, v);
                    float shade = 0.80f + 0.20f * (blade - 0.5f) + 0.15f * (blade2 - 0.5f) + 0.15f * (clump - 0.5f) + 0.10f * (big - 0.5f);
                    shade = Mathf.Clamp(shade, 0.50f, 1.0f);
                    float dry = Mathf.Clamp01((big - 0.45f) * 1.8f + (clump - 0.5f) * 0.8f);
                    float r = shade * (0.94f + 0.16f * dry), g = shade * (1.00f + 0.04f * dry), bl = shade * (0.86f - 0.10f * dry);
                    px[y * size + x] = new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(bl), 1f);
                }
            }
            return FinishTex("EnvTex_Grass", px, size);
        }

        private Texture2D Proc(string key, int seed)
        {
            Texture2D t;
            if (procTex.TryGetValue(key, out t) && t != null) return t;
            if (key == "mud") t = TexMud(seed);
            else if (key == "dirt") t = TexDryDirt(seed);
            else if (key == "gravel") t = TexGravel(seed);
            else t = TexGrass(seed);
            procTex[key] = t;
            return t;
        }

        // ================================ 初始化 ================================
        public void Init(Transform parent)
        {
            root = new GameObject("EnvArt").transform;
            root.SetParent(parent, false);
            EnvPlan plan = P1EnvRules.BuildPlan(P1EnvRules.Seed);
            LastPlan = plan;
            planRng = new EnvRng(P1EnvRules.Seed ^ 0x5A5A);

            // 六套原创环境材质（颜色为 sRGB 目标观感；贴图只承载明度/颗粒）
            // 注意：线性色彩空间下 Lit 材质的 _BaseColor 以线性值参与计算，且与贴图（sRGB→线性）相乘，
            // 因此这里的数值是按"最终观感 ≈ 主路底色 (0.36,0.32,0.26) 的明暗比例"反推校准过的线性系数。
            int iGravel = M("envGravel", new Color(0.60f, 0.57f, 0.49f), "P:gravel", 0.10f);   // P0-05 碎石路肩（提亮以匹配新地表/道路）
            int iDitch = M("envDitch", new Color(0.31f, 0.27f, 0.215f), "P:mud", 0.26f);      // 排水沟湿土
            int iDry = M("envDryDirt", new Color(0.64f, 0.58f, 0.47f), "P:dirt", 0.08f);       // P0-05 干燥泥土
            int iWet = M("envWetMud", new Color(0.37f, 0.32f, 0.25f), "P:mud", 0.30f);         // P0-05 潮湿泥土（与外围泥斑轻微对比）
            int iMud = M("envMudRoad", new Color(0.48f, 0.42f, 0.33f), "P:mud", 0.24f);       // P0-05 泥泞路面（收敛对比，不形成深黑斑块）
            int iRut = M("envRut", new Color(0.41f, 0.35f, 0.28f), "P:mud", 0.22f);           // P0-05 车辙压痕（柔和压印）
            int iWater = M("envWater", new Color(0.30f, 0.35f, 0.38f), null, 0.9f, "P1Battlefield/EnvWater"); // 积水表面（原创 Shader）
            int iGrassA = M("envGrassA", new Color(0.20f, 0.25f, 0.11f), "P:grass", 0.04f);      // GR-P0-05 第三轮：压回 V4 草地橄榄绿线性明度（原值偏亮发青，成片时像薄荷色水洼）
            int iGrassB = M("envGrassB", new Color(0.24f, 0.25f, 0.12f), "P:grass", 0.04f);      // 偏枯/暖黄
            int iGrassDry = M("envGrassDry", new Color(0.28f, 0.26f, 0.14f), "P:grass", 0.04f);  // 路侧杂草
            int iSand = M("envSandbag", new Color(0.72f, 0.66f, 0.52f), "P:dirt", 0.05f);
            int iIron = M("envIron", new Color(0.34f, 0.37f, 0.38f), null, 0.30f);
            int iRust = M("envRust", new Color(0.50f, 0.36f, 0.28f), null, 0.2f);
            int iCrate = M("envCrate", new Color(0.62f, 0.52f, 0.36f), "R:Tex_Wood", 0.1f);
            int iDrum = M("envDrum", new Color(0.38f, 0.44f, 0.36f), null, 0.35f);

            // P0-05: V4 world-mapped ground already paints continuous irregular shoulders / scorch;
            // old rectangular shoulder strips, ditch strips and soil blobs produced visible tan slabs and were removed.
            // Puddles rendered as flat teal patches in PC lighting; removed to keep ground natural.
            // Subtle ruts and sparse mud stains remain on the road mesh (no blocky geometry).
            // GR-P0-05 第三轮：A/B 实拍确认独立车辙条/泥斑网格在 RTS 镜头下呈硬边土黄色“贴片/椭圆”，与 V2/V4 路面颗粒叠加显脏；
            // V4/V2 贴图已含车辙/砂石/湿泥变化，故停用全部路肩/水洼/车辙/泥斑几何层，仅保留带贴图草丛与基地入口杂物。
            // BuildShoulders(plan, iGravel, iDitch, iDry);
            // BuildRuts(plan, iRut);
            // BuildMuds(plan, iMud, iWet);
            // BuildPuddles(plan, iWet, iWater);
            // BuildGrass(plan, iGrassA, iGrassB, iGrassDry); // GR-P0-05 第三轮：交叉三角草卡在近景读作深色“小三角/纸片”，停用；植被层次由 V4 地表纹理 + 灌木/树木承担。
            BuildBaseProps(iSand, iIron, iRust, iCrate, iDrum);

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            if (lit == null) lit = Shader.Find("Sprites/Default");
            Shader waterSh = Resources.Load<Shader>("P1Battlefield/EnvWater");
            if (waterSh == null) waterSh = Shader.Find("GreyRidge/P1EnvWater");
            bool waterOk = waterSh != null;

            int renderers = 0, tris = 0;
            for (int i = 0; i < geos.Count; i++)
            {
                Geo g = geos[i];
                if (g.v.Count == 0) continue;
                MatDef d = defs[i];
                bool isWater = d.shader != null && waterOk;
                Material m = new Material(isWater ? waterSh : lit);
                m.name = "EnvMat_" + d.key;
                if (!isWater && m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);   // 双面：平面/盒体不因绕序被剔除
                if (isWater)
                {
                    // 原创水面参数：深水冷青灰 / 近岸浅灰绿 / 阴天天光；掠射角反射增强；俯视保留 ~30% 天光
                    m.SetColor("_DeepColor", new Color(0.13f, 0.17f, 0.195f, 1f));
                    m.SetColor("_ShallowColor", new Color(0.40f, 0.45f, 0.45f, 1f));
                    m.SetColor("_SkyColor", new Color(0.80f, 0.84f, 0.88f, 1f));
                    m.SetColor("_HorizonColor", new Color(0.88f, 0.90f, 0.91f, 1f));
                    m.SetFloat("_ReflStrength", 1.0f);
                    m.SetFloat("_RippleScale", 2.4f);
                    m.SetFloat("_RippleStrength", 0.20f);
                    m.SetFloat("_RippleSpeed", 0.55f);
                    m.SetFloat("_GlintStrength", 0.34f);
                    m.SetFloat("_FogNear", 48f);
                    m.SetFloat("_FogFar", 170f);
                    m.SetColor("_FogTint", new Color(0.80f, 0.83f, 0.85f, 1f));
                }
                else
                {
                    m.color = d.c;
                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", d.c);
                    if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", d.smooth);
                    if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", d.smooth);
                    if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.0f);
                    Texture tex = null;
                    if (!string.IsNullOrEmpty(d.tex))
                    {
                        if (d.tex.StartsWith("P:")) tex = Proc(d.tex.Substring(2), P1EnvRules.Seed);
                        else if (d.tex.StartsWith("R:")) tex = Resources.Load<Texture>("P1Battlefield/" + d.tex.Substring(2));
                    }
                    if (tex != null) { m.mainTexture = tex; if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex); }
                }
                Mesh mesh = new Mesh();
                mesh.name = "EnvArt_" + d.key;
                if (g.v.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(g.v); mesh.SetNormals(g.n); mesh.SetUVs(0, g.uv); mesh.SetTriangles(g.t, 0);
                mesh.RecalculateBounds();
                GameObject go = new GameObject("Env_" + d.key);
                go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                MeshRenderer mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = m;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = !isWater;   // P0-05: 地面层接收建筑/植被/废墟阴影
                renderers++; tris += g.tris;
            }
            StaticBatchingUtility.Combine(root.gameObject);
            ApplyAtmosphere();
            Log(plan, renderers, tris, waterOk);
            Debug.Log("[P1Env] ENV_ART_BUILT shoulders=" + (geos[iGravel].v.Count > 0 ? 1 : 0) + " ditches=" + (geos[iDitch].v.Count > 0 ? 1 : 0) +
                      " soils=" + (geos[iDry].v.Count > 0 ? 1 : 0) + " puddles=" + (geos[iWater].v.Count > 0 ? 1 : 0) + " (P0-05: V4 ground handles shoulders/scorch; flat strips/puddles suppressed)");
        }

        private static string RejSummary(int[] r, int spacing)
        {
            // 顺序：中心带 / 远离道路 / 广场 / 基地台地 / 高地 / 民房 / 其它道路 / 基地口 / 间距
            return "center=" + r[1] + ",far=" + r[2] + ",plaza=" + r[3] + ",pad=" + r[4] + ",high=" + r[5] + ",bld=" + r[6] + ",xroad=" + r[7] + ",gate=" + r[8] + ",spacing=" + spacing;
        }

        private void Log(EnvPlan p, int renderers, int tris, bool waterOk)
        {
            Debug.Log("[P1Env] ENV_ART renderers=" + renderers + " tris=" + tris + " ruts=" + p.Ruts.Count + " mud=" + p.Muds.Count + " puddles=" + p.Puddles.Count + " grass=" + p.Grass.Count + " props=" + cntProp + " shoulder=" + p.Shoulders.Count + " ditch=" + p.Ditches.Count + " soil=" + p.Soils.Count + " seed=" + p.Seed + " waterShader=" + (waterOk ? "custom" : "fallback") + " procTex=" + procTexCount);
            Debug.Log("[P1Env] ENV_COVER ruts(main/ring/vert)=" + p.RutsPerKind[0] + "/" + p.RutsPerKind[1] + "/" + p.RutsPerKind[2] + " shoulder=" + p.ShouldersPerKind[0] + "/" + p.ShouldersPerKind[1] + "/" + p.ShouldersPerKind[2] + " mud=" + p.MudPerKind[0] + "/" + p.MudPerKind[1] + "/" + p.MudPerKind[2] + " puddles=" + p.PuddlePerKind[0] + "/" + p.PuddlePerKind[1] + "/" + p.PuddlePerKind[2] + " mudRoad=" + p.MudRutTotal + " mudShoulder=" + p.MudShoulderTotal + " pudRut=" + p.PuddleRutTotal + " pudShoulder=" + p.PuddleShoulderTotal + " grass(field/roadside/flat)=" + p.GrassField + "/" + p.GrassRoadside + "/" + p.GrassFlattened + " rutSkipPlaza=" + p.RutSkippedPlaza);
            Debug.Log("[P1Env] ENV_SAMPLE candPud=" + p.CandPuddles + " rejPud[" + RejSummary(p.PuddleRejects, p.PuddleSpacingRejects) + "] candMud=" + p.CandMuds + " rejMud[" + RejSummary(p.MudRejects, p.MudSpacingRejects) + "]");
            for (int i = 0; i < p.Puddles.Count; i++)
            {
                EnvBlob b = p.Puddles[i];
                Debug.Log("[P1Env] ENV_PUDDLE i=" + i + " road=" + P1EnvRules.KindName(b.roadKind) + " type=" + (b.type == 0 ? "rut" : "shoulder") + " x=" + b.x.ToString("F1") + " z=" + b.z.ToString("F1") + " rx=" + b.rx.ToString("F2") + " rz=" + b.rz.ToString("F2"));
            }
            for (int i = 0; i < p.Muds.Count; i++)
            {
                EnvBlob b = p.Muds[i];
                Debug.Log("[P1Env] ENV_MUD i=" + i + " road=" + P1EnvRules.KindName(b.roadKind) + " type=" + (b.type == 0 ? "road" : "shoulder") + " x=" + b.x.ToString("F1") + " z=" + b.z.ToString("F1") + " rx=" + b.rx.ToString("F2") + " rz=" + b.rz.ToString("F2"));
            }
        }

        private static void ApplyAtmosphere()
        {
            // 阴天/雨后：冷灰环境光 + 线性雾略收紧 + 低强度冷色补光（与阶段 1 保持一致，不新增实时阴影）
            RenderSettings.ambientLight = new Color(0.55f, 0.585f, 0.62f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.66f, 0.72f, 0.76f);
            RenderSettings.fogStartDistance = 62f;
            RenderSettings.fogEndDistance = 195f;
            GameObject lg = new GameObject("EnvFillLight");
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(0.74f, 0.82f, 0.93f);
            l.intensity = 0.38f;
            l.shadows = LightShadows.None;
            lg.transform.rotation = Quaternion.Euler(44f, 142f, 0f);   // P0-05: 相反方位冷天光补光
            Debug.Log("[P1Env] ENV_ATMOSPHERE p0-05 fog=62..195 ambient=0.55,0.585,0.62 fill=0.38 dir=44,142 noshadow");
        }

        // ---------- 层高（全部在道路面 0.045 之上，层间 ≥ 2.5 mm 防 z-fight） ----------
        private const float YDitch = 0.0380f;
        private const float YSoil = 0.0405f;
        private const float YShoulder = 0.0425f;
        private const float YMud = 0.0462f;
        private const float YMudCore = 0.0488f;
        private const float YRut = 0.0518f;
        private const float YRim = 0.0552f;
        private const float YSplash = 0.0558f;
        private const float YWater = 0.0592f;

        private static void Strip(Geo g, EnvStrip st, float y, float uvScale)
        {
            float hx = st.dx * st.len * 0.5f, hz = st.dz * st.len * 0.5f;
            float nx = -st.dz * st.width * 0.5f, nz = st.dx * st.width * 0.5f;
            Vector3 a = new Vector3(st.cx - hx - nx, y, st.cz - hz - nz);
            Vector3 b = new Vector3(st.cx + hx - nx, y, st.cz + hz - nz);
            Vector3 c = new Vector3(st.cx + hx + nx, y, st.cz + hz + nz);
            Vector3 d = new Vector3(st.cx - hx + nx, y, st.cz - hz + nz);
            g.Quad(a, d, c, b, uvScale);   // 俯视顺时针绕序：正面朝上（阶段 1 的逆序四边形被背面剔除，导致车辙/路肩从未显示）
        }

        /// <summary>不规则团块多边形（沿道路方向拉长；rx 沿路、rz 垂直；irregular ∈ [0,0.5]）。</summary>
        private static List<Vector3> BlobPoly(float cx, float cz, float dx, float dz, float rx, float rz, int n, float y, float irregular, float scale, ref EnvRng rng)
        {
            List<Vector3> p = new List<Vector3>(n);
            float nx = -dz, nz = dx;
            float ph = rng.Range(0f, 6.2832f);
            float skew = rng.Range(-0.20f, 0.20f);
            for (int i = 0; i < n; i++)
            {
                float a = ph + (i / (float)n) * Mathf.PI * 2f;
                float k = (1f + irregular * (0.55f * Mathf.Sin(a * 2f + ph) + 0.30f * Mathf.Sin(a * 3f + ph * 1.7f) + 0.18f * Mathf.Sin(a * 5f + ph * 0.6f))) * scale;
                if (k < 0.35f) k = 0.35f;
                float u = Mathf.Cos(a) * rx * k, v = Mathf.Sin(a) * rz * k;
                float uu = u + v * skew;
                p.Add(new Vector3(cx + dx * uu + nx * v, y, cz + dz * uu + nz * v));
            }
            return p;
        }

        /// <summary>水面三角扇：uv = 归一化局部坐标（中心 0 → 岸线 ≈1），供 Shader 做深浅渐变。</summary>
        private static void WaterFan(Geo g, float cx, float cz, float dx, float dz, float rx, float rz, int n, float y, ref EnvRng rng)
        {
            float nx = -dz, nz = dx;
            float ph = rng.Range(0f, 6.2832f);
            float skew = rng.Range(-0.20f, 0.20f);
            List<Vector3> poly = new List<Vector3>(n);
            List<Vector2> uvs = new List<Vector2>(n);
            for (int i = 0; i < n; i++)
            {
                float a = ph + (i / (float)n) * Mathf.PI * 2f;
                float k = 1f + 0.22f * Mathf.Sin(a * 2f + ph) + 0.14f * Mathf.Sin(a * 3f + ph * 1.6f) + 0.08f * Mathf.Sin(a * 5f + ph * 0.7f);
                float u = Mathf.Cos(a) * k, v = Mathf.Sin(a) * k;
                float uu = u + v * skew;
                poly.Add(new Vector3(cx + dx * (uu * rx) + nx * (v * rz), y, cz + dz * (uu * rx) + nz * (v * rz)));
                uvs.Add(new Vector2(u, v));
            }
            g.Fan(new Vector3(cx, y, cz), new Vector2(0f, 0f), poly, uvs);
        }

        // ---------- 路肩：碎石带 + 排水沟 + 裸露土壤斑（全路网） ----------
        private void BuildShoulders(EnvPlan plan, int iGravel, int iDitch, int iDry)
        {
            for (int i = 0; i < plan.Shoulders.Count; i++) Strip(geos[iGravel], plan.Shoulders[i], YShoulder, 0.42f);
            for (int i = 0; i < plan.Ditches.Count; i++) Strip(geos[iDitch], plan.Ditches[i], YDitch, 0.55f);
            for (int i = 0; i < plan.Soils.Count; i++)
            {
                EnvBlob b = plan.Soils[i];
                List<Vector3> poly = BlobPoly(b.x, b.z, b.dx, b.dz, b.rx, b.rz, 10, YSoil, 0.34f, 1f, ref planRng);
                geos[iDry].Poly(poly, 0.55f);
            }
        }

        // ---------- 车辙（全路网：主路/环路/纵路，成对轮迹，沿道路方向） ----------
        private void BuildRuts(EnvPlan plan, int iRut)
        {
            Geo g = geos[iRut];
            List<Vector3> oct = new List<Vector3>(8);
            for (int i = 0; i < plan.Ruts.Count; i++)
            {
                EnvStrip st = plan.Ruts[i];
                float y = st.heavy == 1 ? YRut - 0.0008f : YRut;
                if (st.heavy == 1) { Strip(g, st, y, 0.85f); continue; }
                // 两端收窄的凸八边形：车辙压痕两头浅、中间深，不再是硬边"木板"
                float hl = st.len * 0.5f, hw = st.width * 0.5f;
                float tp = Mathf.Min(0.42f, hl * 0.35f);
                float nx = -st.dz, nz = st.dx, fx = st.dx, fz = st.dz;
                oct.Clear();
                oct.Add(new Vector3(st.cx - fx * hl - nx * hw * 0.55f, y, st.cz - fz * hl - nz * hw * 0.55f));
                oct.Add(new Vector3(st.cx - fx * (hl - tp) - nx * hw, y, st.cz - fz * (hl - tp) - nz * hw));
                oct.Add(new Vector3(st.cx + fx * (hl - tp) - nx * hw, y, st.cz + fz * (hl - tp) - nz * hw));
                oct.Add(new Vector3(st.cx + fx * hl - nx * hw * 0.55f, y, st.cz + fz * hl - nz * hw * 0.55f));
                oct.Add(new Vector3(st.cx + fx * hl + nx * hw * 0.55f, y, st.cz + fz * hl + nz * hw * 0.55f));
                oct.Add(new Vector3(st.cx + fx * (hl - tp) + nx * hw, y, st.cz + fz * (hl - tp) + nz * hw));
                oct.Add(new Vector3(st.cx - fx * (hl - tp) + nx * hw, y, st.cz - fz * (hl - tp) + nz * hw));
                oct.Add(new Vector3(st.cx - fx * hl + nx * hw * 0.55f, y, st.cz - fz * hl + nz * hw * 0.55f));
                g.Poly(oct, 0.85f);
            }
        }

        // ---------- 泥泞段：主体不规则泥斑 + 更湿更暗的芯部 ----------
        private void BuildMuds(EnvPlan plan, int iMud, int iWet)
        {
            for (int i = 0; i < plan.Muds.Count; i++)
            {
                EnvBlob b = plan.Muds[i];
                int n = 14 + (int)(planRng.Next01() * 5f);
                List<Vector3> outer = BlobPoly(b.x, b.z, b.dx, b.dz, b.rx, b.rz, n, YMud, 0.30f, 1f, ref planRng);
                geos[iMud].Poly(outer, 0.50f);
                // 芯部：更湿更暗（中心偏移一点，避免同心圆感）
                float ox = planRng.Range(-0.25f, 0.25f) * b.rx, oz = planRng.Range(-0.25f, 0.25f) * b.rz;
                List<Vector3> core = BlobPoly(b.x + b.dx * ox - b.dz * oz, b.z + b.dz * ox + b.dx * oz, b.dx, b.dz, b.rx, b.rz, n, YMudCore, 0.34f, planRng.Range(0.52f, 0.70f), ref planRng);
                geos[iWet].Poly(core, 0.70f);
            }
        }

        // ---------- 积水：湿泥边环 + 泥浆溅点 + 水面（自定义 Shader，径向深uv） ----------
        private void BuildPuddles(EnvPlan plan, int iWet, int iWater)
        {
            Geo wet = geos[iWet], water = geos[iWater];
            for (int i = 0; i < plan.Puddles.Count; i++)
            {
                EnvBlob b = plan.Puddles[i];
                // 湿泥边环（1.34 倍外扩，不规则）
                List<Vector3> rim = BlobPoly(b.x, b.z, b.dx, b.dz, b.rx, b.rz, 16, YRim, 0.34f, 1.28f, ref planRng);
                wet.Poly(rim, 0.80f);
                // 泥浆溅点：外环 2–3 个小湿泥斑（局部泥浆痕迹，打破"圆形贴纸"边界）
                int splashes = 2 + (planRng.Next01() < 0.5f ? 1 : 0);
                for (int k = 0; k < splashes; k++)
                {
                    float a = planRng.Range(0f, 6.2832f);
                    float rr = planRng.Range(1.16f, 1.50f);
                    float sx = b.x + b.dx * (Mathf.Cos(a) * b.rx * rr) - b.dz * (Mathf.Sin(a) * b.rz * rr);
                    float sz = b.z + b.dz * (Mathf.Cos(a) * b.rx * rr) + b.dx * (Mathf.Sin(a) * b.rz * rr);
                    List<Vector3> sp = BlobPoly(sx, sz, b.dx, b.dz, planRng.Range(0.22f, 0.48f), planRng.Range(0.16f, 0.32f), 8, YSplash, 0.34f, 1f, ref planRng);
                    wet.Poly(sp, 1.0f);
                }
                // 水面
                WaterFan(water, b.x, b.z, b.dx, b.dz, b.rx * 0.94f, b.rz * 0.94f, 18, YWater, ref planRng);
            }
        }

        // ---------- 草丛（交叉双片；空地散草 / 沿路杂草 / 被压倒植被） ----------
        private void BuildGrass(EnvPlan plan, int iA, int iB, int iDry)
        {
            for (int i = 0; i < plan.Grass.Count; i++)
            {
                EnvTuft t = plan.Grass[i];
                // GR-P0-05 第三轮：成片空地草丛（kind=0）数千张交叉三角卡在 RTS 镜头下叠成两团淡青绿色块，与 V4 草地割裂；只保留沿路杂草/压草。
                if (t.kind == 0) continue;
                float gy = P1Terrain.HeightAt(t.x, t.z);
                int m;
                if (t.kind == 0) m = (i % 3 == 0) ? iB : iA;
                else if (t.kind == 2) m = iDry;
                else m = (i % 2 == 0) ? iDry : iA;
                Geo g = geos[m];
                float yaw = t.yaw * Mathf.Deg2Rad; float cs = Mathf.Cos(yaw), sn = Mathf.Sin(yaw);
                for (int c = 0; c < 2; c++)
                {
                    float ang = (c == 0 ? 0f : 90f) * Mathf.Deg2Rad; float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                    float dx = (t.w * 0.5f) * ca, dz = (t.w * 0.5f) * sa;
                    Vector3 a = new Vector3(t.x - dx * cs + dz * sn, gy, t.z - dx * sn - dz * cs);
                    Vector3 b = new Vector3(t.x + dx * cs - dz * sn, gy, t.z + dx * sn + dz * cs);
                    if (t.kind == 2)
                    {
                        // 被压倒：贴地铺开的宽片
                        Vector3 c0 = new Vector3(t.x, gy + 0.012f, t.z + t.w * 0.35f);
                        g.Tri(a, b, c0, 1f);
                    }
                    else
                    {
                        Vector3 t1 = new Vector3(a.x * 0.35f + b.x * 0.65f, gy + t.h, a.z * 0.35f + b.z * 0.65f);
                        Vector3 t2 = new Vector3(a.x * 0.65f + b.x * 0.35f, gy + t.h * 0.9f, a.z * 0.65f + b.z * 0.35f);
                        g.Tri(a, b, t1, 1f); g.Tri(a, b, t2, 1f);
                    }
                }
            }
        }

        // ---------- 基地入口杂物：蓝 (32,58) / 红 (88,58) ----------
        private void BuildBaseProps(int iSand, int iIron, int iRust, int iCrate, int iDrum)
        {
            BuildBase(32f, 58f, 1f, iSand, iIron, iRust, iCrate, iDrum);
            BuildBase(88f, 58f, -1f, iSand, iIron, iRust, iCrate, iDrum);
        }

        private void BuildBase(float hx, float hz, float side, int iSand, int iIron, int iRust, int iCrate, int iDrum)
        {
            float sx = side;
            // 入口沙袋墙：2 段，留 3 m 通道
            for (int i = 0; i < 2; i++)
            {
                float px = hx + sx * (3.2f + i * 3.6f), pz = hz - 3.4f;
                geos[iSand].Box(px, pz, 3.0f, 0.42f, 0.55f, (i == 0 ? 8f : -6f) * sx, 0.04f, 0.6f); cntProp++;
                geos[iSand].Box(px + 0.1f, pz, 2.2f, 0.36f, 0.5f, (i == 0 ? 4f : -3f) * sx, 0.46f, 0.6f); cntProp++;
            }
            // 集装箱 2 个（错位，铁锈/军绿）
            geos[iIron].Box(hx + sx * 9.5f, hz + 5.6f, 2.5f, 2.55f, 5.2f, 90f, 0.04f, 0.35f); cntProp++;
            geos[iRust].Box(hx + sx * 12.4f, hz + 5.2f, 2.5f, 2.55f, 5.2f, 84f, 0.04f, 0.35f); cntProp++;
            // 油桶 4 个（两两成组，稍歪）
            for (int i = 0; i < 4; i++)
            {
                float bx = hx + sx * (5.6f + (i % 2) * 0.72f + (i >= 2 ? 2.4f : 0f)), bz = hz + 3.6f + (i >= 2 ? 0.5f : 0f) + planRng.Range(-0.1f, 0.1f);
                geos[iDrum].Box(bx, bz, 0.56f, 0.9f, 0.56f, planRng.Range(0f, 40f), 0.04f, 1f); cntProp++;
            }
            // 物资箱堆 3 个
            geos[iCrate].Box(hx + sx * 6.4f, hz - 5.4f, 1.5f, 0.85f, 1.1f, 12f * sx, 0.04f, 0.7f); cntProp++;
            geos[iCrate].Box(hx + sx * 6.5f, hz - 5.3f, 1.1f, 0.7f, 0.9f, -8f * sx, 0.89f, 0.7f); cntProp++;
            geos[iCrate].Box(hx + sx * 8.1f, hz - 5.2f, 1.2f, 0.7f, 1.0f, 20f * sx, 0.04f, 0.7f); cntProp++;
            // 发电机（带顶盖的小箱）与通信天线杆
            geos[iIron].Box(hx - sx * 3.8f, hz + 2.2f, 1.5f, 1.0f, 1.1f, 6f * sx, 0.04f, 1f); cntProp++;
            geos[iIron].Box(hx - sx * 5.6f, hz + 4.4f, 0.14f, 6.2f, 0.14f, 0f, 0.04f, 1f); cntProp++;
            geos[iIron].Box(hx - sx * 5.6f, hz + 4.4f, 0.9f, 0.08f, 0.08f, 20f, 5.8f, 1f); cntProp++;
        }
    }
}