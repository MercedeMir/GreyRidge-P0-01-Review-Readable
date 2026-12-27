using System.Collections.Generic;
using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// ENV-01 阶段 3：基地与建筑细节的纯规则（可 EditMode 单测）。
    /// 只描述"什么状态显示什么外观"与确定性哈希；不涉及任何玩法数值（血量/造价/生产等全部留在 P1Base.cs 不动）。
    /// </summary>
    public static class P1BaseArtRules
    {
        public const int Seed = 2024;
        public const int KindHq = 0, KindFob = 1, KindBarracks = 2;

        // ---- 材质槽（网格子网格顺序）----
        public const int MatConcrete = 0, MatMetal = 1, MatCanvas = 2, MatWood = 3, MatSandbag = 4, MatDark = 5, MatScorch = 6, MatMud = 7, MatAccent = 8, MatDebris = 9, MatCount = 10;
        /// <summary>九套共享基础材质键（混凝土/金属/帆布/木/沙袋/哑黑/烧蚀/泥地/焦黑碎块）+ 1 个按阵营替换的阵营色槽。</summary>
        public static readonly string[] MatKeys = { "concrete", "metal", "canvas", "wood", "sandbag", "dark", "scorch", "mud", "accent", "debris" };
        public static readonly string[] MatLabels = { "混凝土", "金属", "帆布", "木", "沙袋", "哑黑", "烧蚀", "泥地", "阵营色", "焦黑碎块" };

        /// <summary>工地材料堆组数（四角各一组，随施工进度逐组"消耗"）。</summary>
        public const int SiteGroups = 4;
        /// <summary>被毁后的残骸块数（5 块暗色碎块 + 2 块混凝土断板；另有 1 片地面烧痕不算块）。</summary>
        public const int RubbleChunks = 7;

        public static string KindName(int kind) { return kind == KindHq ? "HQ" : (kind == KindFob ? "FOB" : (kind == KindBarracks ? "Barracks" : (kind == 3 ? "ArmorFactory" : (kind == 4 ? "ArtilleryFactory" : (kind == 5 ? "ResearchCenter" : "Bld"))))); }

        /// <summary>该建筑种类的细节件（组件）数：HQ 13 / FOB 10 / 兵营 10。构建时逐件计数写日志。</summary>
        public static int DetailGroups(int kind) { return kind == KindHq ? 13 : 10; }

        // ---- 状态 → 外观（与 P1Base.cs 的 P1Building.state 对应：0 蓝图 1 施工 2 建成 3 受损 4 重损 5 被毁）----
        /// <summary>蓝图/施工中：工地泥迹 + 材料堆。</summary>
        public static bool ShowSite(int state) { return state <= 1; }
        /// <summary>建成/受损/重损：完整外观细节 + 受损叠加。</summary>
        public static bool ShowDetail(int state) { return state >= 2 && state <= 4; }
        /// <summary>被毁：残骸 + 烧痕。</summary>
        public static bool ShowRubble(int state) { return state == 5; }
        /// <summary>受损叠加档位：0 无 / 1 轻损(5 块) / 2 重损(再叠 7 块)；由 P1Building.state 3/4 推导。</summary>
        public static int DamageBandForState(int state) { return state == 4 ? 2 : (state == 3 ? 1 : 0); }
        public static int DamageChunks(int band) { return band <= 0 ? 0 : (band == 1 ? 5 : 12); }

        /// <summary>施工中（state=1）仍保留的材料堆组数：4→3→2→1 随 progress 递减，完工前至少 1 组。</summary>
        public static int PileGroupsForProgress(float progress) { return Mathf.Clamp(Mathf.CeilToInt(SiteGroups * (1f - Mathf.Clamp01(progress))), 1, SiteGroups); }

        /// <summary>屋顶烧灼贴片高度（HQ 平屋顶 = 顶板上表面；FOB = 迷彩篷布上表面；兵营为 V 形屋面，最高檐口高度，贴片高度按 BarracksRoofTopY 逐点求）。</summary>
        public static float RoofScorchY(int kind) { return kind == KindHq ? 3.63f : (kind == KindFob ? 2.07f : 3.28f); }
        /// <summary>兵营 V 形屋面（RoofN 俯仰 +24° / RoofS 俯仰 -24°，谷线在 z=0 y≈2.39，两侧檐口 y≈3.28）在给定 z 处的上表面高度。</summary>
        public static float BarracksRoofTopY(float z)
        {
            const float slope = 0.445f; // tan(24°)
            return z < 0f ? 2.793f - slope * (z + 0.917f) : 2.793f + slope * (z - 0.9175f);
        }
        /// <summary>地面大烧痕 / 残骸烧痕半径（米）。</summary>
        public static float GroundScorchRadius(int kind) { return kind == KindHq ? 4.0f : (kind == KindFob ? 3.2f : 3.6f); }

        /// <summary>确定性哈希（xorshift32）：同一 (index, salt) 永远得到同一值，不依赖 Random。用于碎块/烧斑位置。</summary>
        public static uint Hash(int index, int salt)
        {
            uint s = (uint)(Seed * 7919 + index * 104729 + salt * 1299721) | 1u;
            s ^= s << 13; s ^= s >> 17; s ^= s << 5; s ^= s << 13;
            return s;
        }
        public static float Hash01(int index, int salt) { return (Hash(index, salt) & 0xFFFFFFu) / 16777216f; }
        public static float HashRange(int index, int salt, float a, float b) { return a + (b - a) * Hash01(index, salt); }
    }

    /// <summary>阶段 3 的网格拼装器：按材质槽累计三角形（每个子网格一个材质）。材质全部双面（_Cull=0）。</summary>
    internal sealed class BaseArtMesh
    {
        public readonly List<Vector3> v = new List<Vector3>(256);
        public readonly List<Vector3> n = new List<Vector3>(256);
        public readonly List<Vector2> uv = new List<Vector2>(256);
        public readonly List<int>[] sub;
        public int tris;
        public int groups;

        public BaseArtMesh()
        {
            sub = new List<int>[P1BaseArtRules.MatCount];
            for (int i = 0; i < sub.Length; i++) sub[i] = new List<int>(128);
        }

        private static Vector2 UvOf(Vector3 p, Vector3 nrm, float uvs)
        {
            float ax = Mathf.Abs(nrm.x), ay = Mathf.Abs(nrm.y), az = Mathf.Abs(nrm.z);
            if (ay >= ax && ay >= az) return new Vector2(p.x, p.z) * uvs;
            if (ax >= az) return new Vector2(p.z, p.y) * uvs;
            return new Vector2(p.x, p.y) * uvs;
        }

        public void Tri(int mat, Vector3 a, Vector3 b, Vector3 c, Vector3 nrm, float uvs)
        {
            List<int> t = sub[mat];
            int i0 = v.Count;
            v.Add(a); v.Add(b); v.Add(c);
            n.Add(nrm); n.Add(nrm); n.Add(nrm);
            uv.Add(UvOf(a, nrm, uvs)); uv.Add(UvOf(b, nrm, uvs)); uv.Add(UvOf(c, nrm, uvs));
            t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2); tris++;
        }

        /// <summary>四边形，绕序自动对齐给定法线（双面材质下只影响法线朝向）。</summary>
        public void QuadN(int mat, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 nrm, float uvs)
        {
            Vector3 nn = Vector3.Cross(b - a, c - a);
            if (Vector3.Dot(nn, nrm) < 0f) { Tri(mat, a, c, b, nrm, uvs); Tri(mat, a, d, c, nrm, uvs); }
            else { Tri(mat, a, b, c, nrm, uvs); Tri(mat, a, c, d, nrm, uvs); }
        }

        /// <summary>盒体（中心 + 尺寸 + 欧拉角 pitch/yaw/roll）：5 个可见面（可加底面），法线朝外。</summary>
        public void BoxE(int mat, float cx, float cy, float cz, float w, float h, float d, float yawDeg = 0f, float pitchDeg = 0f, float rollDeg = 0f, float uvs = 0.5f, bool bottom = false)
        {
            Quaternion q = Quaternion.Euler(pitchDeg, yawDeg, rollDeg);
            Vector3 ex = q * Vector3.right, ey = q * Vector3.up, ez = q * Vector3.forward;
            Vector3 c0 = new Vector3(cx, cy, cz);
            float hw = w * 0.5f, hh = h * 0.5f, hd = d * 0.5f;
            QuadN(mat, c0 + ey * hh - ex * hw - ez * hd, c0 + ey * hh + ex * hw - ez * hd, c0 + ey * hh + ex * hw + ez * hd, c0 + ey * hh - ex * hw + ez * hd, ey, uvs);
            if (bottom) QuadN(mat, c0 - ey * hh - ex * hw - ez * hd, c0 - ey * hh + ex * hw - ez * hd, c0 - ey * hh + ex * hw + ez * hd, c0 - ey * hh - ex * hw + ez * hd, -ey, uvs);
            QuadN(mat, c0 + ex * hw - ey * hh - ez * hd, c0 + ex * hw - ey * hh + ez * hd, c0 + ex * hw + ey * hh + ez * hd, c0 + ex * hw + ey * hh - ez * hd, ex, uvs);
            QuadN(mat, c0 - ex * hw - ey * hh - ez * hd, c0 - ex * hw + ey * hh - ez * hd, c0 - ex * hw + ey * hh + ez * hd, c0 - ex * hw - ey * hh + ez * hd, -ex, uvs);
            QuadN(mat, c0 + ez * hd - ex * hw - ey * hh, c0 + ez * hd + ex * hw - ey * hh, c0 + ez * hd + ex * hw + ey * hh, c0 + ez * hd - ex * hw + ey * hh, ez, uvs);
            QuadN(mat, c0 - ez * hd - ex * hw - ey * hh, c0 - ez * hd + ex * hw - ey * hh, c0 - ez * hd + ex * hw + ey * hh, c0 - ez * hd - ex * hw + ey * hh, -ez, uvs);
        }

        public void Box(int mat, float cx, float cy, float cz, float w, float h, float d, float yawDeg = 0f, float uvs = 0.5f)
        {
            BoxE(mat, cx, cy, cz, w, h, d, yawDeg, 0f, 0f, uvs, false);
        }

        /// <summary>正 n 边棱柱（油桶/管件/桅杆），带顶盖。</summary>
        public void Cyl(int mat, float cx, float baseY, float cz, float r, float h, int sides = 8, float uvs = 1f)
        {
            Vector3 topC = new Vector3(cx, baseY + h, cz);
            for (int i = 0; i < sides; i++)
            {
                float a0 = (i / (float)sides) * Mathf.PI * 2f, a1 = ((i + 1) / (float)sides) * Mathf.PI * 2f;
                Vector3 p0 = new Vector3(cx + Mathf.Cos(a0) * r, baseY, cz + Mathf.Sin(a0) * r);
                Vector3 p1 = new Vector3(cx + Mathf.Cos(a1) * r, baseY, cz + Mathf.Sin(a1) * r);
                float am = (a0 + a1) * 0.5f;
                Vector3 nm = new Vector3(Mathf.Cos(am), 0f, Mathf.Sin(am));
                Vector3 u = new Vector3(0f, h, 0f);
                QuadN(mat, p0, p1, p1 + u, p0 + u, nm, uvs);
                Tri(mat, topC, p0 + u, p1 + u, Vector3.up, uvs);
            }
        }

        /// <summary>不规则贴地多边形（烧灼斑/泥迹）：wobble ∈ [0,0.3]，相位由 salt 决定（确定性）。pitchDeg≠0 时绕 x 轴俯仰（贴合斜坡屋面）。</summary>
        public void Disc(int mat, float cx, float y, float cz, float r, int n, float uvs, float wobble = 0.14f, int salt = 0, float rzScale = 1f, float pitchDeg = 0f)
        {
            Vector3 c = new Vector3(cx, y, cz);
            float ph = P1BaseArtRules.Hash01(salt, 17) * 6.2832f;
            float ps = Mathf.Sin(pitchDeg * Mathf.Deg2Rad), pc = Mathf.Cos(pitchDeg * Mathf.Deg2Rad);
            Vector3 nrm = new Vector3(0f, pc, ps);
            for (int i = 0; i < n; i++)
            {
                float a0 = ph + (i / (float)n) * Mathf.PI * 2f, a1 = ph + ((i + 1) / (float)n) * Mathf.PI * 2f;
                float k0 = 1f + wobble * (Mathf.Sin(a0 * 2f + ph) * 0.6f + Mathf.Sin(a0 * 3f + ph * 1.7f) * 0.4f);
                float k1 = 1f + wobble * (Mathf.Sin(a1 * 2f + ph) * 0.6f + Mathf.Sin(a1 * 3f + ph * 1.7f) * 0.4f);
                float dx0 = Mathf.Cos(a0) * r * k0, dz0 = Mathf.Sin(a0) * r * k0 * rzScale;
                float dx1 = Mathf.Cos(a1) * r * k1, dz1 = Mathf.Sin(a1) * r * k1 * rzScale;
                Vector3 p0 = new Vector3(cx + dx0, y - dz0 * ps, cz + dz0 * pc);
                Vector3 p1 = new Vector3(cx + dx1, y - dz1 * ps, cz + dz1 * pc);
                Tri(mat, c, p0, p1, nrm, uvs);
            }
        }

        public Mesh ToMesh(string name)
        {
            Mesh mesh = new Mesh();
            mesh.name = name;
            mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv);
            mesh.subMeshCount = sub.Length;
            for (int i = 0; i < sub.Length; i++) mesh.SetTriangles(sub[i], i);
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    /// <summary>
    /// ENV-01 阶段 3：基地与建筑细节层。
    /// - 建成外观细节（HQ 门廊/扶壁/女儿墙/空调/沙袋/篷布/物资；FOB 沙袋护墙/射击孔/迷彩网/弹药箱/泥土护堤；兵营木角柱/屋脊帆布/烟管/沙袋/物资箱）；
    /// - 施工区（state 0/1）：泥迹 + 四角材料堆（随 progress 4→3→2→1 组递减）；
    /// - 受损叠加（state 3/4）：屋顶/墙面烧灼、碎块、断墙、地面烧痕（5 → 12 块）；
    /// - 被毁（state 5）：残骸 7 块 + 地面烧痕。
    /// 只读 P1Building 的公开字段（state/progress/kind/team/displayName），零 Collider、无每帧分配、只创建一次网格。
    /// </summary>
    public class P1BaseArt : MonoBehaviour
    {
        public static int LastArtBuildings;
        public static int LastArtTris;
        private const string Tag = "[P1BaseArt]";

        private class BuildingArt
        {
            public P1Building b;
            public GameObject detail, dmgLight, dmgHeavy, site, rubble;
            public GameObject[] siteGroups;
            public int lastState = -1, lastBand = -1, lastPileGroups = -1;
        }

        private struct BNoise
        {
            float[] g; int px, py;
            public BNoise(int periodX, int periodY, int seed)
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

        private P1BaseSystem sys;
        private Material[] mats;          // 基础 8 套（MatAccent 槽 = 蓝方，按建筑替换）
        private Material accentBlue, accentRed;
        // VISUAL-05：FBX 建筑模型用的阵营色墙体/屋面（按队取用，纹理沿用程序化混凝土/金属贴图）——VISUAL-06 起仅作 PBR 材质缺失时的回退。
        private Material bldBodyBlue, bldBodyRed, bldRoofBlue, bldRoofRed;
        private Material bldGlass;         // VISUAL-06：玻璃观感回退材质（不透明高光；PBR M_BldGlass 缺失时使用，不再退到 MatDark）
        private readonly Dictionary<string, Material> pbrBldCache = new Dictionary<string, Material>();   // key=Resources/P1Buildings/Materials/<name>；null 值记"已探测但缺失"
        // VISUAL-14（QG01）：装甲工厂专用 PBR 材质子目录（Resources/P1Buildings/Materials/V14/）。
        // 仅在 CreateArt(kind==KindArmorFactory) 期间非空；子目录缺件时 PbrBld 逐件回退到旧的共享 M_Bld* 材质（不破坏其它建筑）。
        private string bldMatSub = "";
        public static int ModelBldCount;   // 只读诊断：成功换用 FBX 模型的建筑数
        public static int ModelBldPbrSlots; // 只读诊断：FBX 建筑槽中命中 PBR 材质（非回退）的槽次数
        private int procTexCount;
        private int totalTris;
        private int nextBuilding;
        private readonly List<BuildingArt> arts = new List<BuildingArt>();

        // ================================ 初始化 ================================
        public void Init(P1BaseSystem baseSys)
        {
            sys = baseSys;
            BuildMaterials();
            SyncBuildings();
            LogSummary();
        }

        private void Update()
        {
            if (sys == null) return;
            if (nextBuilding < sys.Buildings.Count) { SyncBuildings(); LogSummary(); }
            for (int i = 0; i < arts.Count; i++) SyncArt(arts[i]);
        }

        // ================================ 材质（原创程序化贴图 + 共享材质） ================================
        private Texture2D Finish(string name, Color[] px, int size)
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

        /// <summary>混凝土：灰白底 + 大块污渍 + 竖向水渍 + 模板拼缝 + 细颗粒。</summary>
        private Texture2D TexConcrete(int seed, int size = 128)
        {
            BNoise a = new BNoise(4, 4, seed + 3), b = new BNoise(12, 12, seed + 5), c = new BNoise(44, 44, seed + 7), streak = new BNoise(20, 2, seed + 11);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float big = a.Sample(u, v), mid = b.Sample(u, v), fine = c.Sample(u, v), st = streak.Sample(u, v);
                    float shade = 0.86f + 0.10f * (big - 0.5f) + 0.10f * (mid - 0.5f) + 0.08f * (fine - 0.5f);
                    if (st > 0.62f) shade -= (st - 0.62f) * 0.9f;
                    float seam = Mathf.Abs(Mathf.Repeat(v * 4f, 1f) - 0.5f);
                    if (seam > 0.47f) shade -= 0.12f;
                    if (fine > 0.90f) shade += 0.10f; else if (fine < 0.08f) shade -= 0.10f;
                    shade = Mathf.Clamp(shade, 0.56f, 1.0f);
                    px[y * size + x] = new Color(shade, shade * 0.99f, shade * 0.96f, 1f);
                }
            }
            return Finish("BaseArtTex_Concrete", px, size);
        }

        /// <summary>金属（瓦楞板/机件）：沿 u 的波纹肋条 + 斑驳 + 局部锈色。</summary>
        private Texture2D TexMetal(int seed, int size = 128)
        {
            BNoise a = new BNoise(6, 6, seed + 21), b = new BNoise(30, 30, seed + 23), rust = new BNoise(8, 8, seed + 29);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float rib = 0.5f + 0.5f * Mathf.Sin(u * Mathf.PI * 14f);
                    float shade = 0.80f + 0.12f * rib + 0.10f * (b.Sample(u, v) - 0.5f) + 0.08f * (a.Sample(u, v) - 0.5f);
                    float rz = Mathf.Clamp01((rust.Sample(u, v) - 0.66f) * 3.5f);
                    shade = Mathf.Clamp(shade, 0.55f, 1.0f);
                    px[y * size + x] = new Color(Mathf.Clamp01(shade * (1f + 0.10f * rz)), Mathf.Clamp01(shade * (1f - 0.07f * rz)), Mathf.Clamp01(shade * (1f - 0.16f * rz)), 1f);
                }
            }
            return Finish("BaseArtTex_Metal", px, size);
        }

        /// <summary>帆布/麻布：经纬编织纹 + 大块褪色。</summary>
        private Texture2D TexCanvas(int seed, int size = 128)
        {
            BNoise a = new BNoise(5, 5, seed + 31), b = new BNoise(16, 16, seed + 33);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float weave = Mathf.Sin(u * Mathf.PI * 32f) * Mathf.Sin(v * Mathf.PI * 32f);
                    float shade = 0.84f + 0.05f * weave + 0.10f * (a.Sample(u, v) - 0.5f) + 0.08f * (b.Sample(u, v) - 0.5f);
                    shade = Mathf.Clamp(shade, 0.62f, 1.0f);
                    px[y * size + x] = new Color(shade, shade * 0.98f, shade * 0.90f, 1f);
                }
            }
            return Finish("BaseArtTex_Canvas", px, size);
        }

        /// <summary>烧蚀：炭黑底 + 斑驳灰烬。</summary>
        private Texture2D TexScorch(int seed, int size = 128)
        {
            BNoise a = new BNoise(3, 3, seed + 41), b = new BNoise(10, 10, seed + 43), c = new BNoise(40, 40, seed + 47);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float shade = 0.55f + 0.40f * (a.Sample(u, v) - 0.5f) + 0.30f * (b.Sample(u, v) - 0.5f) + 0.12f * (c.Sample(u, v) - 0.5f);
                    shade = Mathf.Clamp(shade, 0.32f, 0.95f);
                    px[y * size + x] = new Color(shade, shade * 0.95f, shade * 0.90f, 1f);
                }
            }
            return Finish("BaseArtTex_Scorch", px, size);
        }

        /// <summary>泥土（施工区泥迹/护堤）。</summary>
        private Texture2D TexDirt(int seed, int size = 128)
        {
            BNoise a = new BNoise(5, 5, seed + 51), b = new BNoise(16, 16, seed + 53), c = new BNoise(56, 56, seed + 57);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float shade = 0.86f + 0.12f * (a.Sample(u, v) - 0.5f) + 0.14f * (b.Sample(u, v) - 0.5f) + 0.14f * (c.Sample(u, v) - 0.5f);
                    shade = Mathf.Clamp(shade, 0.55f, 1.0f);
                    px[y * size + x] = new Color(shade, shade * 0.975f, shade * 0.93f, 1f);
                }
            }
            return Finish("BaseArtTex_Dirt", px, size);
        }

        private static Material MkMat(Shader sh, string key, Color c, Texture tex, float smooth)
        {
            Material m = new Material(sh);
            m.name = "BaseArtMat_" + key;
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);     // 双面：与 ENV 环境层同策略
            if (tex != null) { m.mainTexture = tex; if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex); }
            return m;
        }

        private void BuildMaterials()
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            int sd = P1BaseArtRules.Seed;
            Texture tConcrete = TexConcrete(sd + 101), tMetal = TexMetal(sd + 201), tCanvas = TexCanvas(sd + 301), tScorch = TexScorch(sd + 401), tDirt = TexDirt(sd + 501);
            Texture tWood = Resources.Load<Texture>("P1Battlefield/Tex_Wood");
            mats = new Material[P1BaseArtRules.MatCount];
            // 颜色为线性空间系数（与 ENV-01 阶段 2 同口径：贴图承载明度，系数按目标观感校准）
            mats[P1BaseArtRules.MatConcrete] = MkMat(sh, "concrete", new Color(0.62f, 0.60f, 0.56f), tConcrete, 0.10f);
            mats[P1BaseArtRules.MatMetal] = MkMat(sh, "metal", new Color(0.40f, 0.43f, 0.42f), tMetal, 0.28f);
            mats[P1BaseArtRules.MatCanvas] = MkMat(sh, "canvas", new Color(0.44f, 0.46f, 0.31f), tCanvas, 0.05f);
            mats[P1BaseArtRules.MatWood] = MkMat(sh, "wood", new Color(0.50f, 0.42f, 0.30f), tWood, 0.10f);
            mats[P1BaseArtRules.MatSandbag] = MkMat(sh, "sandbag", new Color(0.60f, 0.55f, 0.43f), tCanvas, 0.05f);
            mats[P1BaseArtRules.MatDark] = MkMat(sh, "dark", new Color(0.10f, 0.105f, 0.11f), null, 0.12f);
            mats[P1BaseArtRules.MatScorch] = MkMat(sh, "scorch", new Color(0.20f, 0.18f, 0.16f), tScorch, 0.03f);   // 焦褐而非纯黑：避免在屋顶/顶盖上像"破洞"
            mats[P1BaseArtRules.MatMud] = MkMat(sh, "mud", new Color(0.40f, 0.33f, 0.25f), tDirt, 0.16f);
            // 焦黑碎块：带混凝土贴图的暗色（被毁/受损的断墙与碎块，不再是纯黑方盒）
            mats[P1BaseArtRules.MatDebris] = MkMat(sh, "debris", new Color(0.33f, 0.30f, 0.27f), tConcrete, 0.05f);
            accentBlue = MkMat(sh, "accent_blue", new Color(0.18f, 0.40f, 0.80f), null, 0.15f);
            accentRed = MkMat(sh, "accent_red", new Color(0.72f, 0.24f, 0.18f), null, 0.15f);
            bldBodyBlue = MkMat(sh, "bld_body_blue", new Color(0.36f, 0.44f, 0.56f), tConcrete, 0.12f);
            bldBodyRed = MkMat(sh, "bld_body_red", new Color(0.56f, 0.38f, 0.30f), tConcrete, 0.12f);
            bldRoofBlue = MkMat(sh, "bld_roof_blue", new Color(0.21f, 0.27f, 0.37f), tMetal, 0.22f);
            bldRoofRed = MkMat(sh, "bld_roof_red", new Color(0.37f, 0.23f, 0.19f), tMetal, 0.22f);
            // VISUAL-06（修 V05-D2）：玻璃回退材质——深蓝青底 + 高光滑 + 少量金属度，走不透明渲染路径（不做透明排序），避免"窗=纯黑"观感。
            bldGlass = MkMat(sh, "bld_glass", new Color(0.11f, 0.17f, 0.22f), null, 0.92f);
            if (bldGlass.HasProperty("_Metallic")) bldGlass.SetFloat("_Metallic", 0.28f);
            pbrBldCache.Clear();   // 每次重建材质都重新探测 Resources（缺贴图时自动回退上面这套旧材质）
            mats[P1BaseArtRules.MatAccent] = accentBlue;
        }

        /// <summary>VISUAL-06：优先取 Resources/P1Buildings/Materials/&lt;resName&gt; 的 PBR 材质；缺失（或场景未构建 PBR 材质）时回退 fallback。</summary>
        private Material PbrBld(string resName, Material fallback)
        {
            string key = bldMatSub + resName;
            Material m;
            if (!pbrBldCache.TryGetValue(key, out m))
            {
                m = null;
                if (bldMatSub.Length > 0)
                {
                    m = Resources.Load<Material>("P1Buildings/Materials/" + bldMatSub + resName);
                    if (m == null) Debug.LogWarning(Tag + " BLD_SUB_MISS P1Buildings/Materials/" + bldMatSub + resName);
                }
                if (m == null) m = Resources.Load<Material>("P1Buildings/Materials/" + resName);
                pbrBldCache[key] = m;
            }
            return m != null ? m : fallback;
        }

        // ================================ 建筑同步 ================================
        private void SyncBuildings()
        {
            for (int i = nextBuilding; i < sys.Buildings.Count; i++)
            {
                P1Building b = sys.Buildings[i];
                if (b == null) continue;
                arts.Add(CreateArt(b));
            }
            nextBuilding = sys.Buildings.Count;
        }

        private BuildingArt CreateArt(P1Building b)
        {
            int kind = b.kind;
            BuildingArt a = new BuildingArt();
            a.b = b;
            GameObject rootGo = new GameObject("BaseArt");
            rootGo.transform.SetParent(b.transform, false);

            Material[] bm = new Material[P1BaseArtRules.MatCount];
            System.Array.Copy(mats, bm, P1BaseArtRules.MatCount);
            bm[P1BaseArtRules.MatAccent] = b.team == 0 ? accentBlue : accentRed;

            BaseArtMesh dm = new BaseArtMesh();
            // VISUAL-05：若建筑建成态换用了 Blender FBX 模型（P1Building.ModelRoot 下 "ModelMesh"），
            // 则按材质名 M_Bld* 重映射到既有材质（墙/屋面按队伍着色），并跳过与之重叠的阶段 3 细节层。
            bool hasBldModel = false;
            Transform bModelRoot = b.ModelRoot;
            if (bModelRoot != null)
            {
                Transform mm = bModelRoot.Find("ModelMesh");
                if (mm != null)
                {
                    // GR-P0-04/05：modelVariant=="R4" 优先取 R4/V14|V15A|V15B；"R3" 回退 R3 材质；"R2" 回退 P0-03 R2 材质；
                    // 旧版模型维持既有 V14/V15A/V15B 目录。逐槽缺件仍回退共享 P1Buildings/Materials/<name>。
                    string varDir = (kind == P1BaseRules.KindArmorFactory) ? "V14/"
                              : (kind == P1BaseRules.KindArtilleryFactory) ? "V15A/"
                              : (kind == P1BaseRules.KindResearchCenter) ? "V15B/" : "";
                    if (b.modelVariant == "R4") bldMatSub = "R4/" + varDir;
                    else if (b.modelVariant == "R3") bldMatSub = "R3/" + varDir;
                    else if (b.modelVariant == "R2") bldMatSub = "R2/" + varDir;
                    else bldMatSub = varDir;
                    try { hasBldModel = RemapBuildingModel(mm, bm, b.team); }
                    finally { bldMatSub = ""; }
                }
            }
            // R42：装甲工厂 / 炮兵工厂 / 研究中心（kind>=3）为立方体派生的新建筑壳体，本层不叠加 阶段 3 的细节/受损贴片（会与平顶/新造型穿模）；仍保留工地泥迹+材料堆与残骸层
            if (!hasBldModel)
            {
                if (kind == P1BaseArtRules.KindHq) AddHqDetail(dm);
                else if (kind == P1BaseArtRules.KindFob) AddFobDetail(dm);
                else if (kind == P1BaseArtRules.KindBarracks) AddBarracksDetail(dm);
            }
            a.detail = MakeGo(rootGo.transform, "Detail", dm, bm);

            BaseArtMesh dl = new BaseArtMesh(), dh = new BaseArtMesh();
            if (kind <= P1BaseArtRules.KindBarracks) AddDamage(dl, dh, kind);
            a.dmgLight = MakeGo(rootGo.transform, "DamageLight", dl, bm);
            a.dmgHeavy = MakeGo(rootGo.transform, "DamageHeavy", dh, bm);

            BaseArtMesh sd = new BaseArtMesh();
            AddSiteDirt(sd, kind);
            a.site = MakeGo(rootGo.transform, "SiteArt", sd, bm);
            a.siteGroups = new GameObject[P1BaseArtRules.SiteGroups];
            int pileTris = 0;
            for (int g = 0; g < a.siteGroups.Length; g++)
            {
                BaseArtMesh gm = new BaseArtMesh();
                AddSitePile(gm, g);
                pileTris += gm.tris;
                a.siteGroups[g] = MakeGo(a.site.transform, "Pile" + g, gm, bm);
            }

            BaseArtMesh rm = new BaseArtMesh();
            AddRubble(rm, kind);
            a.rubble = MakeGo(rootGo.transform, "Rubble", rm, bm);

            a.lastState = -1; a.lastBand = -1; a.lastPileGroups = -1;
            SyncArt(a);
            Debug.Log(Tag + " BASE_ART_BLD name=" + b.displayName + " kind=" + P1BaseArtRules.KindName(kind) +
                      " groups=" + dm.groups + " detailTris=" + dm.tris + " dmgChunks=" + dl.groups + "/" + (dl.groups + dh.groups) + " dmgTris=" + (dl.tris + dh.tris) +
                      " siteTris=" + (sd.tris + pileTris) + " piles=" + P1BaseArtRules.SiteGroups + " rubbleChunks=" + rm.groups + " rubbleTris=" + rm.tris + " model=" + (hasBldModel ? "fbx" : "proc"));
            return a;
        }

        private GameObject MakeGo(Transform parent, string name, BaseArtMesh m, Material[] matsArr)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            if (m.tris == 0) { go.SetActive(false); return go; }
            Mesh mesh = m.ToMesh("BaseArt_" + name);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = matsArr;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            totalTris += m.tris;
            return go;
        }

        /// <summary>VISUAL-05/06：把 FBX 建筑模型的 M_Bld* 材质槽重映射到运行时材质。
        /// VISUAL-06：优先用 Resources/P1Buildings/Materials 下的 PBR 材质（墙体/屋面/饰条按队伍取 _Blue/_Red 变体；
        /// M_BldGlass → 不透明高光滑玻璃材质），PBR 缺失时逐槽回退到旧的运行时程序化材质（仍不把玻璃退回 MatDark）。
        /// 返回 true 表示至少命中一个 M_Bld* 槽（即确实换用了模型）。</summary>
        private bool RemapBuildingModel(Transform model, Material[] bm, int team)
        {
            Renderer[] rs = model.GetComponentsInChildren<Renderer>(true);
            int hits = 0, pbrHits = 0;
            for (int i = 0; i < rs.Length; i++)
            {
                Renderer r = rs[i];
                Material[] ms = r.sharedMaterials;
                for (int k = 0; k < ms.Length; k++)
                {
                    string nm = ms[k] != null ? ms[k].name : "";
                    int cut = nm.IndexOf(" (Instance)");
                    if (cut > 0) nm = nm.Substring(0, cut);
                    Material m = null; bool isPbr = false;
                    switch (nm)
                    {
                        case "M_BldBody": m = PbrBldTeam(team, "M_BldBody", team == 0 ? bldBodyBlue : bldBodyRed, out isPbr); break;
                        case "M_BldRoof": m = PbrBldTeam(team, "M_BldRoof", team == 0 ? bldRoofBlue : bldRoofRed, out isPbr); break;
                        case "M_BldDark": m = PbrBldEx("M_BldDark", mats[P1BaseArtRules.MatDark], out isPbr); break;
                        case "M_BldStripe": m = PbrBldTeam(team, "M_BldStripe", bm[P1BaseArtRules.MatAccent], out isPbr); break;
                        // VISUAL-07（关 V06-D7）：红方建筑（FOB 主体墙等）取土红派生 M_BldConcrete_Red（team tint）；蓝方/中性仍用 M_BldConcrete 不变。
                        case "M_BldConcrete": m = (team == 1) ? PbrBldEx("M_BldConcrete_Red", mats[P1BaseArtRules.MatConcrete], out isPbr) : PbrBldEx("M_BldConcrete", mats[P1BaseArtRules.MatConcrete], out isPbr); break;
                        case "M_BldMetal": m = PbrBldEx("M_BldMetal", mats[P1BaseArtRules.MatMetal], out isPbr); break;
                        case "M_BldWood": m = PbrBldEx("M_BldWood", mats[P1BaseArtRules.MatWood], out isPbr); break;
                        case "M_BldCanvas": m = PbrBldEx("M_BldCanvas", mats[P1BaseArtRules.MatCanvas], out isPbr); break;
                        case "M_BldSandbag": m = PbrBldEx("M_BldSandbag", mats[P1BaseArtRules.MatSandbag], out isPbr); break;
                        case "M_BldGlass": m = PbrBldEx("M_BldGlass", bldGlass, out isPbr); break;   // V05-D2：不再映射为 MatDark
                        default: break;
                    }
                    if (m != null) { ms[k] = m; hits++; if (isPbr) pbrHits++; }
                }
                r.sharedMaterials = ms;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                r.receiveShadows = true;
            }
            if (hits > 0) { ModelBldCount++; ModelBldPbrSlots += pbrHits; }
            Debug.Log(Tag + " BLD_REMAP team=" + team + " sub=" + (bldMatSub.Length > 0 ? bldMatSub : "-") + " slots=" + hits + " pbr=" + pbrHits + " fallback=" + (hits - pbrHits));
            return hits > 0;
        }

        private Material PbrBldTeam(int team, string baseName, Material fallback, out bool isPbr)
        {
            Material m = PbrBld(team == 0 ? baseName + "_Blue" : baseName + "_Red", null);
            if (m == null) m = PbrBld(baseName, null);   // 无阵营变体时退到中性 PBR
            isPbr = m != null;
            return m != null ? m : fallback;
        }

        private Material PbrBldEx(string resName, Material fallback, out bool isPbr)
        {
            Material m = PbrBld(resName, null);
            isPbr = m != null;
            return m != null ? m : fallback;
        }

        /// <summary>按 state/progress 切换外观（只在状态变化时动 GameObject 激活态；施工中按 progress 逐组隐藏材料堆）。</summary>
        private void SyncArt(BuildingArt a)
        {
            P1Building b = a.b;
            if (b == null) return;
            int st = b.state;
            int band = P1BaseArtRules.DamageBandForState(st);
            if (st != a.lastState || band != a.lastBand)
            {
                a.lastState = st; a.lastBand = band;
                bool site = P1BaseArtRules.ShowSite(st);
                bool detail = P1BaseArtRules.ShowDetail(st);
                if (a.detail != null) a.detail.SetActive(detail);
                if (a.dmgLight != null) a.dmgLight.SetActive(detail && band >= 1);
                if (a.dmgHeavy != null) a.dmgHeavy.SetActive(detail && band >= 2);
                if (a.rubble != null) a.rubble.SetActive(P1BaseArtRules.ShowRubble(st));
                if (a.site != null) a.site.SetActive(site);
                a.lastPileGroups = -1;
            }
            if (a.site != null && a.site.activeSelf && a.siteGroups != null)
            {
                int g = st == 0 ? P1BaseArtRules.SiteGroups : P1BaseArtRules.PileGroupsForProgress(b.progress);
                if (g != a.lastPileGroups)
                {
                    a.lastPileGroups = g;
                    for (int i = 0; i < a.siteGroups.Length; i++)
                        if (a.siteGroups[i] != null) a.siteGroups[i].SetActive(i < g);
                }
            }
        }

        private void LogSummary()
        {
            LastArtBuildings = arts.Count;
            LastArtTris = totalTris;
            Debug.Log(Tag + " BASE_ART buildings=" + arts.Count + " tris=" + totalTris + " mats=" + (P1BaseArtRules.MatCount - 1) + " teamAccent=2 tex=" + procTexCount + "+wood seed=" + P1BaseArtRules.Seed +
                      " detailGroups(hq/fob/bar)=" + P1BaseArtRules.DetailGroups(0) + "/" + P1BaseArtRules.DetailGroups(1) + "/" + P1BaseArtRules.DetailGroups(2) +
                      " siteGroups=" + P1BaseArtRules.SiteGroups + " damageChunks(band1/2)=" + P1BaseArtRules.DamageChunks(1) + "/" + P1BaseArtRules.DamageChunks(2) + " rubbleChunks=" + P1BaseArtRules.RubbleChunks);
        }

        // ================================ 细节几何：HQ ================================
        // 建筑局部坐标：门在 -z 方向；HQ 主体 x±2.9 z±2.3 y0.1..3.3，屋顶 3.6，机翼 x2.8..5.0 z-0.9..2.1。
        private static void AddHqDetail(BaseArtMesh m)
        {
            const int C = P1BaseArtRules.MatConcrete, Mt = P1BaseArtRules.MatMetal, Cv = P1BaseArtRules.MatCanvas, W = P1BaseArtRules.MatWood, S = P1BaseArtRules.MatSandbag, D = P1BaseArtRules.MatDark, Ac = P1BaseArtRules.MatAccent;
            // 1) 混凝土基座
            m.Box(C, 0f, 0.13f, 0f, 6.12f, 0.26f, 4.92f, 0f, 0.45f); m.groups++;
            // 2) 入口台阶平台（两级）
            m.Box(C, 0f, 0.12f, -2.86f, 2.3f, 0.24f, 1.05f, 0f, 0.5f);
            m.Box(C, 0f, 0.06f, -3.36f, 2.9f, 0.12f, 0.55f, 0f, 0.5f); m.groups++;
            // 3) 四角混凝土扶壁
            for (int i = 0; i < 4; i++)
            {
                float sx = (i & 1) == 0 ? -1f : 1f, sz = (i & 2) == 0 ? -1f : 1f;
                m.Box(C, sx * 2.96f, 1.72f, sz * 2.37f, 0.30f, 3.35f, 0.20f, 0f, 0.6f);
            }
            m.groups++;
            // 4) 入口两侧混凝土防爆矮墙（留 1.6 m 通道）
            m.Box(C, -1.72f, 0.66f, -2.80f, 1.25f, 1.12f, 0.24f, 4f, 0.5f);
            m.Box(C, 1.72f, 0.66f, -2.80f, 1.25f, 1.12f, 0.24f, -4f, 0.5f); m.groups++;
            // 5) 屋顶女儿墙
            m.Box(C, 0f, 3.74f, -2.46f, 6.2f, 0.26f, 0.16f, 0f, 0.5f);
            m.Box(C, 0f, 3.74f, 2.46f, 6.2f, 0.26f, 0.16f, 0f, 0.5f);
            m.Box(C, -3.07f, 3.74f, 0f, 0.16f, 0.26f, 4.9f, 0f, 0.5f);
            m.Box(C, 3.07f, 3.74f, 0f, 0.16f, 0.26f, 4.9f, 0f, 0.5f); m.groups++;
            // 6) 屋顶检修口 + 机翼基座
            m.Box(C, 1.35f, 3.72f, 0.85f, 0.95f, 0.24f, 0.95f, 0f, 0.6f);
            m.Box(C, 3.9f, 0.08f, 0.6f, 2.45f, 0.16f, 3.25f, 0f, 0.5f); m.groups++;
            // 7) 金属门廊雨棚 + 立柱 + 前沿阵营色饰条
            m.BoxE(Mt, 0f, 2.46f, -2.98f, 2.5f, 0.07f, 1.25f, 0f, 7f, 0f, 0.8f);
            m.Box(Mt, -1.15f, 1.18f, -3.48f, 0.08f, 2.36f, 0.08f, 0f, 1f);
            m.Box(Mt, 1.15f, 1.18f, -3.48f, 0.08f, 2.36f, 0.08f, 0f, 1f);
            m.Box(Ac, 0f, 2.34f, -3.61f, 2.5f, 0.16f, 0.05f, 0f, 1f); m.groups++;
            // 8) 屋顶空调机组 ×2 + 出风格栅 + 通风管
            m.Box(Mt, -1.35f, 3.86f, 1.25f, 1.15f, 0.52f, 0.85f, 0f, 0.9f);
            m.Box(D, -1.35f, 4.13f, 1.25f, 0.9f, 0.03f, 0.62f, 0f, 1f);
            m.Box(Mt, 0.95f, 3.84f, -1.45f, 1.25f, 0.48f, 0.95f, 0f, 0.9f);
            m.Box(D, 0.95f, 4.09f, -1.45f, 1.0f, 0.03f, 0.7f, 0f, 1f);
            m.Cyl(Mt, 2.1f, 3.6f, 1.55f, 0.10f, 0.75f, 8, 1f);
            m.Cyl(Mt, 2.4f, 3.6f, 1.85f, 0.08f, 0.55f, 8, 1f); m.groups++;
            // 9) 附加通信桅杆（主天线之外）
            m.Box(Mt, 1.9f, 4.35f, 1.95f, 0.06f, 1.5f, 0.06f, 0f, 1f);
            m.Box(Mt, 1.9f, 4.95f, 1.95f, 0.55f, 0.05f, 0.05f, 0f, 1f); m.groups++;
            // 10) 入口左侧沙袋垛（三层）
            m.Box(S, -2.25f, 0.30f, -2.78f, 1.15f, 0.32f, 0.52f, 6f, 0.8f);
            m.Box(S, -2.30f, 0.62f, -2.78f, 0.95f, 0.30f, 0.48f, -4f, 0.8f);
            m.Box(S, -2.25f, 0.92f, -2.76f, 0.62f, 0.28f, 0.44f, 5f, 0.8f); m.groups++;
            // 11) 机翼前角沙袋
            m.Box(S, 4.35f, 0.30f, -1.18f, 1.15f, 0.32f, 0.46f, -5f, 0.8f);
            m.Box(S, 4.40f, 0.60f, -1.18f, 0.85f, 0.28f, 0.42f, 4f, 0.8f); m.groups++;
            // 12) 机翼迷彩篷布（两层错叠）
            m.Box(Cv, 3.9f, 2.16f, 0.6f, 2.55f, 0.07f, 3.3f, 0f, 0.6f);
            m.Box(Cv, 3.78f, 2.21f, 0.5f, 1.5f, 0.06f, 2.0f, 9f, 0.6f); m.groups++;
            // 13) 物资箱堆 + 托盘
            m.Box(W, 3.42f, 0.40f, -1.52f, 0.92f, 0.62f, 0.82f, 8f, 0.9f);
            m.Box(W, 3.46f, 0.94f, -1.46f, 0.72f, 0.46f, 0.66f, -6f, 0.9f);
            m.Box(W, 1.95f, 0.13f, -3.3f, 1.0f, 0.10f, 0.8f, 12f, 0.9f); m.groups++;
        }

        // ================================ 细节几何：FOB ================================
        // FOB：掩体 x±2.5 z±2.1 y0..1.7；顶盖 5.4x0.28x4.6 中心 y1.8（1.66..1.94）。
        private static void AddFobDetail(BaseArtMesh m)
        {
            const int C = P1BaseArtRules.MatConcrete, Mt = P1BaseArtRules.MatMetal, Cv = P1BaseArtRules.MatCanvas, W = P1BaseArtRules.MatWood, S = P1BaseArtRules.MatSandbag, D = P1BaseArtRules.MatDark, Ac = P1BaseArtRules.MatAccent, Md = P1BaseArtRules.MatMud;
            // 1) 混凝土基座 + 入口踏步 + 门楣
            m.Box(C, 0f, 0.08f, 0f, 5.25f, 0.16f, 4.45f, 0f, 0.5f);
            m.Box(C, 0f, 0.07f, -2.56f, 1.7f, 0.14f, 0.85f, 0f, 0.5f);
            m.Box(C, 0f, 1.24f, -2.16f, 2.5f, 0.22f, 0.12f, 0f, 0.6f); m.groups++;
            // 2) 顶盖前沿沙袋护墙（下层 3 段 + 上层 2 段）
            m.Box(S, -1.75f, 2.01f, -2.12f, 1.55f, 0.30f, 0.50f, 2f, 0.8f);
            m.Box(S, 0f, 2.01f, -2.14f, 1.55f, 0.30f, 0.50f, -2f, 0.8f);
            m.Box(S, 1.75f, 2.01f, -2.12f, 1.55f, 0.30f, 0.50f, 3f, 0.8f);
            m.Box(S, -0.9f, 2.29f, -2.12f, 1.3f, 0.28f, 0.46f, -3f, 0.8f);
            m.Box(S, 0.8f, 2.29f, -2.12f, 1.3f, 0.28f, 0.46f, 2f, 0.8f); m.groups++;
            // 3) 侧面沙袋
            m.Box(S, 2.78f, 0.34f, 0.4f, 0.52f, 0.32f, 1.25f, 4f, 0.8f);
            m.Box(S, -2.78f, 0.34f, -0.5f, 0.52f, 0.32f, 1.25f, -4f, 0.8f); m.groups++;
            // 4) 射击孔 + 阵营色标牌
            m.Box(D, 0f, 1.02f, -2.16f, 1.05f, 0.26f, 0.10f, 0f, 1f);
            m.Box(Ac, 0f, 1.50f, -2.19f, 1.25f, 0.20f, 0.05f, 0f, 1f); m.groups++;
            // 5) 排烟管 + 副天线
            m.Cyl(Mt, 1.55f, 1.7f, 1.25f, 0.11f, 0.95f, 8, 1f);
            m.Box(Mt, -1.6f, 2.9f, 1.45f, 0.06f, 2.0f, 0.06f, 0f, 1f);
            m.Box(Mt, -1.6f, 3.55f, 1.45f, 0.5f, 0.05f, 0.05f, 0f, 1f); m.groups++;
            // 6) 顶盖后部迷彩篷布 + 角落小篷布
            m.Box(Cv, 0f, 2.02f, 0.75f, 5.65f, 0.07f, 2.7f, 0f, 0.55f);
            m.Box(Cv, -2.25f, 1.99f, 1.85f, 1.1f, 0.06f, 1.1f, 12f, 0.6f); m.groups++;
            // 7) 弹药箱 ×2 组
            m.Box(W, 3.05f, 0.32f, -1.45f, 0.82f, 0.50f, 0.62f, 6f, 0.9f);
            m.Box(W, 3.05f, 0.79f, -1.45f, 0.72f, 0.42f, 0.56f, -5f, 0.9f);
            m.Box(W, -3.1f, 0.32f, 1.2f, 0.92f, 0.50f, 0.62f, -8f, 0.9f); m.groups++;
            // 8) 木板堆
            m.Box(W, -3.05f, 0.16f, -1.4f, 1.25f, 0.12f, 0.55f, 4f, 0.9f);
            m.Box(W, -3.02f, 0.28f, -1.38f, 1.2f, 0.12f, 0.5f, -3f, 0.9f); m.groups++;
            // 9) 底部泥土护堤（三面）
            m.Box(Md, 0f, 0.13f, 2.52f, 4.8f, 0.26f, 0.7f, 0f, 0.5f);
            m.Box(Md, 3.05f, 0.12f, 0.6f, 0.55f, 0.24f, 3.9f, 0f, 0.5f);
            m.Box(Md, -3.05f, 0.12f, 0.6f, 0.55f, 0.24f, 3.9f, 0f, 0.5f); m.groups++;
            // 10) 前沿伪装网（两根支杆 + 前倾网面）
            m.Box(Mt, -2.55f, 2.2f, -2.42f, 0.05f, 0.62f, 0.05f, 0f, 1f);
            m.Box(Mt, 2.55f, 2.2f, -2.42f, 0.05f, 0.62f, 0.05f, 0f, 1f);
            m.BoxE(Cv, 0f, 2.52f, -2.62f, 5.3f, 0.05f, 0.75f, 0f, 28f, 0f, 0.55f); m.groups++;
        }

        // ================================ 细节几何：兵营 ================================
        // 兵营：大厅 6.2x2.3x3.8（x±3.1 z±1.9）；屋面为 V 形（RoofN 俯仰 +24° / RoofS 俯仰 -24°）：谷线 z=0 y≈2.39，两侧檐口 y≈3.28。
        private static void AddBarracksDetail(BaseArtMesh m)
        {
            const int C = P1BaseArtRules.MatConcrete, Mt = P1BaseArtRules.MatMetal, Cv = P1BaseArtRules.MatCanvas, W = P1BaseArtRules.MatWood, S = P1BaseArtRules.MatSandbag, D = P1BaseArtRules.MatDark, Ac = P1BaseArtRules.MatAccent;
            // 1) 四角木角柱
            for (int i = 0; i < 4; i++)
            {
                float sx = (i & 1) == 0 ? -1f : 1f, sz = (i & 2) == 0 ? -1f : 1f;
                m.Box(W, sx * 3.12f, 1.16f, sz * 1.92f, 0.15f, 2.32f, 0.15f, 0f, 0.9f);
            }
            m.groups++;
            // 2) 门窗木框 + 门廊踏板
            m.Box(W, -2.0f, 1.76f, -1.96f, 1.3f, 0.13f, 0.10f, 0f, 0.9f);
            m.Box(W, -2.0f, 0.08f, -2.28f, 1.4f, 0.16f, 0.75f, 0f, 0.9f);
            m.Box(W, 0.8f, 1.05f, -1.97f, 1.05f, 0.09f, 0.12f, 0f, 0.9f);
            m.Box(W, 2.2f, 1.05f, -1.97f, 1.05f, 0.09f, 0.12f, 0f, 0.9f); m.groups++;
            // 3) 屋面谷线帆布压条（沿谷线盖在 V 形折缝上，y 取谷线高度 2.39 + 半厚）
            m.Box(Cv, 0f, 2.475f, 0f, 6.5f, 0.08f, 0.6f, 0f, 0.6f); m.groups++;
            // 4) 排烟铁管 ×2 + 烟囱帽
            m.Cyl(Mt, 2.45f, 2.35f, 1.05f, 0.09f, 0.95f, 8, 1f);
            m.Box(Mt, 2.45f, 3.34f, 1.05f, 0.34f, 0.05f, 0.34f, 0f, 1f);
            m.Cyl(Mt, -2.6f, 2.35f, 1.2f, 0.09f, 0.8f, 8, 1f); m.groups++;
            // 5) 前侧沙袋矮墙（两段）
            m.Box(S, 2.3f, 0.29f, -2.38f, 1.55f, 0.30f, 0.50f, 3f, 0.8f);
            m.Box(S, 2.36f, 0.56f, -2.38f, 1.15f, 0.28f, 0.44f, -3f, 0.8f);
            m.Box(S, -0.75f, 0.29f, -2.34f, 1.25f, 0.30f, 0.48f, -2f, 0.8f); m.groups++;
            // 6) 物资箱堆
            m.Box(W, 3.55f, 0.31f, 1.0f, 0.86f, 0.55f, 0.72f, 5f, 0.9f);
            m.Box(W, 3.55f, 0.83f, 1.0f, 0.72f, 0.45f, 0.6f, -6f, 0.9f);
            m.Box(W, -3.52f, 0.31f, -0.62f, 0.8f, 0.5f, 0.66f, 8f, 0.9f); m.groups++;
            // 7) 右侧帆布侧披
            m.Box(Cv, 3.13f, 1.55f, 0.4f, 0.05f, 1.15f, 2.2f, 0f, 0.6f); m.groups++;
            // 8) 混凝土散水基座
            m.Box(C, 0f, 0.07f, 0f, 6.42f, 0.14f, 4.02f, 0f, 0.5f); m.groups++;
            // 9) 门口阵营色小旗（识别）
            m.Box(Mt, -3.3f, 1.5f, -2.1f, 0.05f, 2.9f, 0.05f, 0f, 1f);
            m.Box(Ac, -3.05f, 2.76f, -2.1f, 0.52f, 0.30f, 0.05f, 0f, 1f); m.groups++;
            // 10) 门口油桶 ×2
            m.Cyl(Mt, 1.35f, 0.04f, -2.5f, 0.27f, 0.86f, 8, 1f);
            m.Cyl(Mt, -0.2f, 0.04f, -3.0f, 0.27f, 0.86f, 8, 1f); m.groups++;
        }

        // ================================ 施工区（蓝图/施工中） ================================
        private static void AddSiteDirt(BaseArtMesh m, int kind)
        {
            // 底板外沿的不规则裸土圈（底板 6.4×6.4 盖住中间，只露外圈泥迹）
            m.Disc(P1BaseArtRules.MatMud, 0f, 0.018f, 0f, 5.1f, 16, 0.45f, 0.13f, 31 + kind, 1f); m.groups++;
        }

        /// <summary>工地四角材料堆之一（g=0..3）；全部落在 6.4×6.4 底板内。</summary>
        private static void AddSitePile(BaseArtMesh m, int g)
        {
            const int C = P1BaseArtRules.MatConcrete, Mt = P1BaseArtRules.MatMetal, W = P1BaseArtRules.MatWood, S = P1BaseArtRules.MatSandbag, Md = P1BaseArtRules.MatMud;
            float sx = (g == 0 || g == 1) ? 1f : -1f;
            float sz = (g == 0 || g == 2) ? 1f : -1f;
            float px = sx * 2.45f, pz = sz * 2.45f;
            const float Y = 0.09f;
            if (g == 0)
            {
                // 托盘 + 两箱 + 沙袋
                m.Box(W, px, Y + 0.06f, pz, 1.25f, 0.12f, 1.0f, 6f * sx, 0.9f);
                m.Box(W, px - 0.1f * sx, Y + 0.42f, pz, 0.85f, 0.60f, 0.75f, 8f * sx, 0.9f);
                m.Box(W, px - 0.05f * sx, Y + 0.95f, pz + 0.05f * sz, 0.68f, 0.44f, 0.6f, -6f * sx, 0.9f);
                m.Box(S, px + 0.05f * sx, Y + 0.17f, pz + 0.68f * sz, 1.05f, 0.32f, 0.46f, 4f * sx, 0.8f);
            }
            else if (g == 1)
            {
                // 砂石堆 + 木板
                m.Box(Md, px, Y + 0.26f, pz, 1.5f, 0.52f, 1.25f, 8f * sx, 0.55f);
                m.Box(Md, px - 0.1f * sx, Y + 0.60f, pz + 0.05f * sz, 0.95f, 0.24f, 0.8f, -6f * sx, 0.55f);
                m.Box(W, px + 0.2f * sx, Y + 0.08f, pz - 0.78f * sz, 1.3f, 0.12f, 0.42f, 10f * sx, 0.9f);
                m.Box(W, px + 0.15f * sx, Y + 0.20f, pz - 0.76f * sz, 1.2f, 0.12f, 0.38f, -4f * sx, 0.9f);
            }
            else if (g == 2)
            {
                // 两箱 + 油桶
                m.Box(W, px, Y + 0.32f, pz, 0.9f, 0.62f, 0.78f, 7f * sx, 0.9f);
                m.Box(W, px - 0.5f * sx, Y + 0.28f, pz + 0.55f * sz, 0.7f, 0.5f, 0.6f, -9f * sx, 0.9f);
                m.Cyl(Mt, px + 0.62f * sx, Y, pz - 0.55f * sz, 0.27f, 0.86f, 8, 1f);
                m.Cyl(Mt, px + 0.1f * sx, Y, pz - 0.78f * sz, 0.27f, 0.86f, 8, 1f);
            }
            else
            {
                // 木料垛 + 混凝土砌块
                m.Box(W, px, Y + 0.07f, pz, 1.4f, 0.12f, 0.26f, 3f * sx, 0.9f);
                m.Box(W, px, Y + 0.07f, pz + 0.32f * sz, 1.4f, 0.12f, 0.26f, -3f * sx, 0.9f);
                m.Box(W, px, Y + 0.20f, pz + 0.1f * sz, 1.35f, 0.12f, 0.3f, 5f * sx, 0.9f);
                m.Box(W, px, Y + 0.33f, pz, 1.25f, 0.12f, 0.28f, -4f * sx, 0.9f);
                m.Box(C, px + 0.1f * sx, Y + 0.16f, pz - 0.62f * sz, 0.85f, 0.32f, 0.45f, 6f * sx, 0.6f);
                m.Box(C, px - 0.05f * sx, Y + 0.48f, pz - 0.6f * sz, 0.8f, 0.3f, 0.42f, -5f * sx, 0.6f);
            }
            m.groups++;
        }

        // ================================ 受损叠加（state 3 / 4） ================================
        // 地面碎块/烧痕都落在工地底板（siteRoot，未缩放顶面 y=0.09）之上；断墙/屋顶烧斑贴合各自屋面。
        private static void AddDamage(BaseArtMesh dl, BaseArtMesh dh, int kind)
        {
            const int C = P1BaseArtRules.MatConcrete, Db = P1BaseArtRules.MatDebris, Sc = P1BaseArtRules.MatScorch, Md = P1BaseArtRules.MatMud;
            const float PlateTop = 0.09f;
            bool inBarracks = kind == P1BaseArtRules.KindBarracks;
            float hw = kind == P1BaseArtRules.KindHq ? 2.9f : (kind == P1BaseArtRules.KindFob ? 2.5f : 3.1f);
            float hd = kind == P1BaseArtRules.KindHq ? 2.3f : (kind == P1BaseArtRules.KindFob ? 2.1f : 1.9f);
            float roofY = P1BaseArtRules.RoofScorchY(kind);
            float roofX = hw - 0.45f;
            float roofZ = inBarracks ? 1.35f : hd - 0.45f;   // 兵营只取屋面斜坡段（避开谷线与檐口）
            float wallZ = hd + 0.05f;
            float wallY = kind == P1BaseArtRules.KindHq ? 2.05f : (kind == P1BaseArtRules.KindFob ? 1.12f : 1.45f);
            float wallX = kind == P1BaseArtRules.KindHq ? 1.55f : (kind == P1BaseArtRules.KindFob ? 1.5f : -0.6f);
            float rMax = inBarracks ? 0.48f : 0.85f;
            int salt = kind * 37;

            // ---- 轻损（band 1）：5 块（屋顶烧斑 ×3 + 前墙烧斑 ×1 + 掉落碎块 ×1）----
            // 每块屋顶烧斑 = 焦褐核心（MatScorch）+ 外围焦黄晕圈（MatMud，略大一圈、贴低 4 mm），同属 1 个组，不计块数。
            for (int i = 0; i < 3; i++)
            {
                float x = P1BaseArtRules.HashRange(salt + i, 1, -roofX, roofX);
                float z = P1BaseArtRules.HashRange(salt + i, 2, -roofZ, roofZ);
                float rr = P1BaseArtRules.HashRange(salt + i, 3, 0.42f, rMax);
                float pitch = inBarracks ? (z < 0f ? 24f : -24f) : 0f;
                float yy = inBarracks ? P1BaseArtRules.BarracksRoofTopY(z) + 0.018f : roofY + 0.012f;
                dl.Disc(Md, x, yy - 0.004f, z, rr * 1.4f, 9, 0.35f, 0.3f, salt + i + 31, 0.8f, pitch);
                dl.Disc(Sc, x, yy, z, rr, 9, 0.6f, 0.22f, salt + i, 0.8f, pitch);
                dl.groups++;
            }
            dl.Box(Sc, wallX, wallY, -wallZ, 1.5f, 0.95f, 0.06f, 0f, 0.8f); dl.groups++;
            dl.Box(Db, hw + 0.55f, PlateTop + 0.17f, -1.1f, 1.1f, 0.34f, 0.8f, 22f, 0.5f); dl.groups++;

            // ---- 重损叠加（band 2）：再 7 块（屋顶烧斑 ×3 + 前角断墙 ×1 + 大残片 ×2 + 地面大烧痕 ×1）----
            for (int i = 0; i < 3; i++)
            {
                float x = P1BaseArtRules.HashRange(salt + 5 + i, 4, -roofX, roofX);
                float z = P1BaseArtRules.HashRange(salt + 5 + i, 5, -roofZ, roofZ);
                float rr = P1BaseArtRules.HashRange(salt + 5 + i, 6, 0.55f, rMax + 0.3f);
                float pitch = inBarracks ? (z < 0f ? 24f : -24f) : 0f;
                float yy = inBarracks ? P1BaseArtRules.BarracksRoofTopY(z) + 0.022f : roofY + 0.016f;
                dh.Disc(Md, x, yy - 0.004f, z, rr * 1.38f, 10, 0.35f, 0.3f, salt + 7 + i + 31, 0.8f, pitch);
                dh.Disc(Sc, x, yy, z, rr, 10, 0.55f, 0.24f, salt + 7 + i, 0.8f, pitch);
                dh.groups++;
            }
            dh.BoxE(Db, -hw + 0.55f, 1.15f, -wallZ, 1.35f, 1.6f, 0.3f, 8f, 0f, 6f, 0.6f); dh.groups++;
            dh.Box(Db, hw + 0.95f, PlateTop + 0.21f, 1.5f, 1.5f, 0.42f, 1.05f, -18f, 0.5f); dh.groups++;
            dh.Box(Db, -hw - 0.7f, PlateTop + 0.19f, 1.9f, 1.25f, 0.38f, 0.9f, 35f, 0.5f); dh.groups++;
            float gr = P1BaseArtRules.GroundScorchRadius(kind);
            dh.Disc(Md, 0.3f, PlateTop + 0.004f, 0f, gr * 0.92f, 14, 0.3f, 0.2f, salt + 29, 0.85f);
            dh.Disc(Sc, 0.3f, PlateTop + 0.007f, 0f, gr * 0.74f, 14, 0.35f, 0.18f, salt + 13, 0.85f); dh.groups++;
        }

        // ================================ 残骸（state 5） ================================
        // 被毁后工地底板被压扁为 siteRoot.localScale=1.06×0.35×1.06 → 顶面 y=0.09×0.35=0.0315；残骸全部坐在这层之上。
        private static void AddRubble(BaseArtMesh m, int kind)
        {
            const int C = P1BaseArtRules.MatConcrete, Db = P1BaseArtRules.MatDebris, Sc = P1BaseArtRules.MatScorch, Md = P1BaseArtRules.MatMud;
            const float PlateTop = 0.0315f;
            float gr = P1BaseArtRules.GroundScorchRadius(kind);
            m.Disc(Md, 0f, PlateTop + 0.004f, 0f, gr * 0.9f, 14, 0.3f, 0.2f, 91 + kind, 1f);
            m.Disc(Sc, 0f, PlateTop + 0.007f, 0f, gr * 0.72f, 14, 0.35f, 0.16f, 71 + kind, 1f);
            for (int i = 0; i < 5; i++)
            {
                float a = (i / 5f) * 6.2832f + P1BaseArtRules.HashRange(i, 5, -0.5f, 0.5f);
                float rr = P1BaseArtRules.HashRange(i, 9, 0.7f, 2.35f);
                float w = P1BaseArtRules.HashRange(i, 11, 0.9f, 1.8f), h = P1BaseArtRules.HashRange(i, 13, 0.24f, 0.52f), d = P1BaseArtRules.HashRange(i, 15, 0.6f, 1.2f);
                m.Box(Db, Mathf.Cos(a) * rr, PlateTop + 0.004f + h * 0.5f, Mathf.Sin(a) * rr * 0.8f, w, h, d, P1BaseArtRules.HashRange(i, 17, 0f, 180f), 0.5f);
                m.groups++;
            }
            for (int i = 0; i < 2; i++)
            {
                float a = 1.1f + i * 2.6f;
                float rr = 1.3f + i * 0.8f;
                m.BoxE(C, Mathf.Cos(a) * rr, PlateTop + 0.20f, Mathf.Sin(a) * rr * 0.8f, 1.5f, 0.16f, 1.0f, 24f + i * 40f, 12f + i * 8f, 0f, 0.5f);
                m.groups++;
            }
        }
    }
}