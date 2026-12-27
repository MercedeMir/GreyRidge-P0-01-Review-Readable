using System.Collections.Generic;
using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// R37：可玩战场结构层（纯运行时程序化灰盒，原创、无外部素材、无碰撞体）。
    /// 在既有 P1BattlefieldArt（地表/林带/废墟/山体，均位于可玩区之外）之上补充“可读的战场空间结构”：
    ///   - 公路网：中央横向主路（蓝方基地→红方基地）+ 南北环路 + 三条纵向连接道 + 中央据点小广场（路面仅抬高 4.5 cm 的贴地网格，不阻挡通行）；
    ///   - 双方基地：蓝（西，x≈13）/ 红（东，x≈107）部署区地台、识别色边线、旗杆、帐篷、地堡、补给箱、瞭望塔（全部位于可玩区两端，不占中央交战区）；
    ///   - 建筑群：南北两侧边缘 8 栋灰盒民房（墙体 + 双坡屋顶 + 门 + 窗 + 烟囱），作为方向地标与不可通行区域的视觉提示（无碰撞体，逻辑上不挡路）；
    ///   - 路标：路口方向牌（木杆 + 牌面）。
    /// 只做视觉：不改 P1Grid、不改掩体（layer 8 / Collider / 名称）、不改任何玩法数值与胜负规则。
    /// </summary>
    public class P1BattlefieldMap : MonoBehaviour
    {
        private Shader shader;
        private readonly Dictionary<string, Geo> batches = new Dictionary<string, Geo>();
        private readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        private Transform root;
        private int statStructures;

        public int StatStructures { get { return statStructures; } }

        // ---------------- 几何批处理 ----------------
        private class Geo
        {
            public readonly List<Vector3> v = new List<Vector3>();
            public readonly List<Vector3> n = new List<Vector3>();
            public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<int> t = new List<int>();

            /// <summary>四边形：按“从外侧看 左下→左上→右上→右下”的顺序给出四点，法线自动取朝外。</summary>
            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                Vector3 nn = Vector3.Cross(b - a, c - a).normalized;
                if (nn.sqrMagnitude < 0.0001f) nn = Vector3.up;
                int i0 = v.Count;
                v.Add(a); v.Add(b); v.Add(c); v.Add(d);
                n.Add(nn); n.Add(nn); n.Add(nn); n.Add(nn);
                uv.Add(new Vector2(0f, 0f)); uv.Add(new Vector2(0f, 1f)); uv.Add(new Vector2(1f, 1f)); uv.Add(new Vector2(1f, 0f));
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2);
                t.Add(i0); t.Add(i0 + 2); t.Add(i0 + 3);
            }

            /// <summary>由中心 + 屏幕右向量 r + 屏幕上向量 u + 半宽/半高生成一块四边形。</summary>
            public void Face(Vector3 c, Vector3 r, Vector3 u, float hw, float hh)
            {
                r = r.normalized; u = u.normalized;
                Vector3 bl = c - r * hw - u * hh;
                Vector3 tl = c - r * hw + u * hh;
                Vector3 tr = c + r * hw + u * hh;
                Vector3 br = c + r * hw - u * hh;
                Quad(bl, tl, tr, br);
            }

            public void Tri(Vector3 a, Vector3 b, Vector3 c)
            {
                Vector3 nn = Vector3.Cross(b - a, c - a).normalized;
                int i0 = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(nn); n.Add(nn); n.Add(nn);
                uv.Add(new Vector2(0f, 0f)); uv.Add(new Vector2(0f, 1f)); uv.Add(new Vector2(1f, 0.5f));
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2);
            }

            /// <summary>盒体（可绕 Y 偏航）。center 为盒体中心。</summary>
            public void Box(Vector3 center, Vector3 size, float yaw)
            {
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                Vector3 X = q * Vector3.right, Y = Vector3.up, Z = q * Vector3.forward;
                float hx = size.x * 0.5f, hy = size.y * 0.5f, hz = size.z * 0.5f;
                // +X / -X
                Face(center + X * hx, Z, Y, hz, hy);
                Face(center - X * hx, -Z, Y, hz, hy);
                // +Z / -Z
                Face(center + Z * hz, -X, Y, hx, hy);
                Face(center - Z * hz, X, Y, hx, hy);
                // +Y / -Y
                Face(center + Y * hy, X, Z, hx, hz);
                Face(center - Y * hy, -X, Z, hx, hz);
            }

            public void Box(Vector3 center, Vector3 size) { Box(center, size, 0f); }

            /// <summary>双坡屋顶（三角棱柱）：中心为屋檐平面中心，length 沿局部 X，width 沿局部 Z，h 为屋脊高。</summary>
            public void Gable(Vector3 center, float length, float width, float h, float yaw)
            {
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                Vector3 X = q * Vector3.right, Z = q * Vector3.forward, Y = Vector3.up;
                float hl = length * 0.5f, hw = width * 0.5f;
                float L = Mathf.Sqrt(h * h + hw * hw);
                Vector3 upSlopePlus = (Y * h - Z * hw).normalized;   // 从 +Z 屋檐指向屋脊
                Vector3 upSlopeMinus = (Y * h + Z * hw).normalized;  // 从 -Z 屋檐指向屋脊
                // +Z 坡面
                Face(center + Y * (h * 0.5f) + Z * (hw * 0.5f), X, upSlopePlus, hl, L * 0.5f);
                // -Z 坡面
                Face(center + Y * (h * 0.5f) - Z * (hw * 0.5f), -X, upSlopeMinus, hl, L * 0.5f);
                // 两端山墙三角
                Vector3 blL = center - X * hl - Z * hw;
                Vector3 brL = center - X * hl + Z * hw;
                Vector3 apL = center - X * hl + Y * h;
                Tri(blL, brL, apL);
                Vector3 blR = center + X * hl - Z * hw;
                Vector3 brR = center + X * hl + Z * hw;
                Vector3 apR = center + X * hl + Y * h;
                Tri(brR, blR, apR);
            }

            /// <summary>贴地矩形（y 固定，法线朝上）。</summary>
            public void Ground(float x0, float z0, float x1, float z1, float y)
            {
                int ui = uv.Count;
                Face(new Vector3((x0 + x1) * 0.5f, y, (z0 + z1) * 0.5f), Vector3.right, Vector3.forward, (x1 - x0) * 0.5f, (z1 - z0) * 0.5f);
                // GR-P0-04：地面四边形改用世界空间 UV（1 次平铺 = 3.6 m），路面/广场/基地台地可承接真实细节贴图。
                const float s = 1f / 3.6f;
                for (int i = ui; i < uv.Count; i++) uv[i] = new Vector2(v[i].x * s, v[i].z * s);
            }

            public Mesh ToMesh(string name)
            {
                Mesh m = new Mesh();
                m.name = name;
                if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(v);
                m.SetNormals(n);
                m.SetUVs(0, uv);
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }

        private Geo G(string key)
        {
            Geo g;
            if (!batches.TryGetValue(key, out g)) { g = new Geo(); batches[key] = g; }
            return g;
        }

        private Material Lit(string key, Color c, float smooth, string texName, string normalName = null)
        {
            Material m;
            if (mats.TryGetValue(key, out m)) return m;
            m = new Material(shader);
            m.name = "Map_" + key;
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (texName != null)
            {
                Texture2D tex = Resources.Load<Texture2D>("P1Battlefield/" + texName);
                if (tex != null)
                {
                    if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", new Vector2(1f, 1f)); }
                    if (m.HasProperty("_MainTex")) { m.SetTexture("_MainTex", tex); m.mainTextureScale = new Vector2(1f, 1f); }
                }
            }
            if (normalName != null)
            {
                Texture2D nrm = Resources.Load<Texture2D>("P1Battlefield/" + normalName);
                if (nrm != null && m.HasProperty("_BumpMap"))
                {
                    m.SetTexture("_BumpMap", nrm);
                    m.EnableKeyword("_NORMALMAP");
                    m.SetFloat("_BumpScale", 0.9f);
                }
            }
            mats[key] = m;
            return m;
        }

        public void Init(Transform parent)
        {
            shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            root = new GameObject("BattlefieldMap").transform;
            root.SetParent(parent, false);
            EnsureMats();

            BuildRoads();
            BuildBase(0);
            BuildBase(1);
            BuildBuildings();
            BuildSignposts();
            BuildHighlands();

            int renderers = 0;
            foreach (KeyValuePair<string, Geo> kv in batches)
            {
                Geo g = kv.Value;
                if (g.v.Count == 0) continue;
                GameObject go = new GameObject("MapBatch_" + kv.Key);
                go.transform.SetParent(root, false);
                Mesh m = g.ToMesh("MapMesh_" + kv.Key);
                go.AddComponent<MeshFilter>().sharedMesh = m;
                MeshRenderer mr = go.AddComponent<MeshRenderer>();
                Material mat;
                if (!mats.TryGetValue(kv.Key, out mat)) mat = Lit("fallback", Color.gray, 0.05f, null);
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
                renderers++;
            }
            StaticBatchingUtility.Combine(root.gameObject);
            Debug.Log("[P1Map] BATTLEFIELD_MAP renderers=" + renderers + " structures=" + statStructures + " buildings=" + buildings + " roads=1 highlands=" + P1Terrain.Plateaus.Length + " maxhill=" + P1Terrain.DefaultTop.ToString("F1") + "");
        }

        private int buildings;

        // 材质表：全部纯色/复用既有烘焙贴图（缺失时自动纯色），原创。
        private void EnsureMats()
        {
            // GR-P0-04：道路/广场/台地改用 512² 无缝地表细节贴图 + 法线（石基/泥路/板岩），不再依赖大面积纯色平涂。
            Lit("road", new Color(1.00f, 0.97f, 0.92f), 0.05f, "Tex_RoadDirt", "Tex_RoadDirt_Normal");
            Lit("plaza", new Color(0.95f, 0.94f, 0.90f), 0.06f, "Tex_PlazaSlabs", "Tex_PlazaSlabs_Normal");
            Lit("kerb", new Color(0.88f, 0.86f, 0.80f), 0.07f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("dash", new Color(0.44f, 0.385f, 0.30f), 0.02f, null);
            Lit("padBlue", new Color(0.56f, 0.68f, 0.86f), 0.07f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("padRed", new Color(0.88f, 0.58f, 0.50f), 0.07f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("trimBlue", new Color(0.24f, 0.48f, 0.82f), 0.10f, null);
            Lit("trimRed", new Color(0.80f, 0.32f, 0.26f), 0.10f, null);
            Lit("concrete", new Color(0.92f, 0.91f, 0.88f), 0.06f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("wood", new Color(0.42f, 0.31f, 0.20f), 0.05f, "Tex_Wood");
            Lit("metal", new Color(0.24f, 0.25f, 0.26f), 0.30f, null);
            Lit("tentBlue", new Color(0.24f, 0.36f, 0.52f), 0.04f, null);
            Lit("tentRed", new Color(0.52f, 0.28f, 0.22f), 0.04f, null);
            Lit("flagBlue", new Color(0.20f, 0.46f, 0.96f), 0.10f, null);
            Lit("flagRed", new Color(0.90f, 0.24f, 0.20f), 0.10f, null);
            Lit("wall", new Color(0.94f, 0.90f, 0.82f), 0.05f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("wallAlt", new Color(1.00f, 0.96f, 0.88f), 0.05f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("roof", new Color(0.94f, 0.95f, 0.98f), 0.06f, "Tex_RoofTiles", "Tex_RoofTiles_Normal");
            Lit("roofAlt", new Color(0.66f, 0.74f, 0.84f), 0.08f, "Tex_RoofTiles", "Tex_RoofTiles_Normal");
            Lit("dark", new Color(0.06f, 0.06f, 0.06f), 0.02f, null);
            Lit("sign", new Color(0.72f, 0.66f, 0.42f), 0.04f, null);
            // GR-P0-04：两处高地台地/斜坡改用可平铺的 Tex_Ground / Tex_Earth 细节贴图（世界 UV，1 次平铺 = 4 m），消除大面积纯绿/纯土黄平涂三角面。
            Lit("hillTop", new Color(1.00f, 1.00f, 0.82f), 0.03f, "Tex_Ground", null);
            Lit("hillSlope", new Color(1.00f, 0.92f, 0.80f), 0.03f, "Tex_Earth", null);
        }

        // ---------------- 公路网 ----------------
        private void BuildRoads()
        {
            Geo road = G("road");
            const float y = 0.045f;
            // 中央主路（蓝方基地 → 红方基地），宽 5.4 m
            road.Ground(2f, 37.3f, 118f, 42.7f, y);
            // 北环路 / 南环路（z=26 / z=54），x 34..86，宽 4.2 m
            road.Ground(34f, 23.9f, 86f, 28.1f, y);
            road.Ground(34f, 51.9f, 86f, 56.1f, y);
            // 纵向连接道 x=34 / 60 / 86，宽 4.2 m
            road.Ground(31.9f, 23.9f, 36.1f, 56.1f, y);
            road.Ground(57.9f, 23.9f, 62.1f, 56.1f, y);
            road.Ground(83.9f, 23.9f, 88.1f, 56.1f, y);
            // 中央据点小广场（八边形近似圆，半径 8 m）
            Geo plaza = G("plaza");
            const int N = 8;
            float pr = 8f;
            for (int i = 0; i < N; i++)
            {
                float a0 = (i + 0.5f) / N * Mathf.PI * 2f;
                float a1 = (i + 1.5f) / N * Mathf.PI * 2f;
                Vector3 p0 = new Vector3(60f + Mathf.Cos(a0) * pr, y + 0.008f, 40f + Mathf.Sin(a0) * pr);
                Vector3 p1 = new Vector3(60f + Mathf.Cos(a1) * pr, y + 0.008f, 40f + Mathf.Sin(a1) * pr);
                Vector3 c = new Vector3(60f, y + 0.008f, 40f);
                // 朝上：从上方看逆时针为背面，这里直接用朝上的法线做双面三角（顺序 c → p1 → p0）
                plaza.Tri(c, p1, p0);
                plaza.Tri(c, p0, p1);
            }
            // 路缘石（主路两侧短桩，每 10 m 一块，交替两侧）
            Geo kerb = G("kerb");
            for (int i = 0; i < 12; i++)
            {
                float x = 8f + i * 9.4f;
                float z = (i % 2 == 0) ? 37.1f : 42.9f;
                kerb.Box(new Vector3(x, 0.14f, z), new Vector3(1.6f, 0.28f, 0.3f), 0f);
            }
            // 路面中线虚线
            Geo dash = G("dash");
            for (int i = 0; i < 10; i++)
            {
                float x = 14f + i * 10f;
                if (x > 46f && x < 74f) continue; // 中央广场不画
                dash.Ground(x, 39.7f, x + 3.2f, 40.3f, y + 0.01f);
            }
        }

        // ---------------- 双方基地 ----------------
        private void BuildBase(int team)
        {
            bool blue = team == 0;
            float cx = blue ? 13f : 107f;
            string padKey = blue ? "padBlue" : "padRed";
            string trimKey = blue ? "trimBlue" : "trimRed";
            string canvasKey = blue ? "tentBlue" : "tentRed";
            string flagKey = blue ? "flagBlue" : "flagRed";
            float dir = blue ? 1f : -1f;   // 朝地图中心的方向
            Geo pad = G(padKey);
            Geo trim = G(trimKey);
            Geo conc = G("concrete");
            Geo wood = G("wood");
            Geo metal = G("metal");
            Geo canvas = G(canvasKey);
            Geo flag = G(flagKey);

            // 部署区地台（x ∈ [2,24] 或 [96,118]，z ∈ [25,55]）与识别色边线
            pad.Ground(cx - 11f, 25f, cx + 11f, 55f, 0.03f);
            trim.Ground(cx - 11f, 25f, cx + 11f, 25.6f, 0.036f);
            trim.Ground(cx - 11f, 54.4f, cx + 11f, 55f, 0.036f);
            trim.Ground(blue ? cx - 11f : cx + 10.4f, 25f, blue ? cx - 10.4f : cx + 11f, 55f, 0.036f);
            // 出发线（面向中枢的一条粗识别线）
            trim.Ground(blue ? cx + 10.4f : cx - 11f, 30f, blue ? cx + 11f : cx - 10.4f, 50f, 0.036f);

            // 帐篷 ×2（三角棱柱顶 + 侧墙用木箱近似，颜色为队伍识别色）
            float[] tz = { 29.5f, 50.5f };
            for (int i = 0; i < 2; i++)
            {
                float tx = cx - dir * 4.5f;
                canvas.Box(new Vector3(tx, 1.0f, tz[i]), new Vector3(4.6f, 2.0f, 3.4f), 0f);
                canvas.Gable(new Vector3(tx, 2.0f, tz[i]), 4.8f, 3.8f, 1.4f, 0f);
                wood.Box(new Vector3(tx + dir * 2.35f, 0.95f, tz[i]), new Vector3(0.12f, 1.7f, 0.95f), 0f); // 门帘
            }

            // 地堡 ×2（低矮混凝土盒 + 顶部压顶 + 射孔）
            float[] bz = { 24.5f, 55.5f };
            for (int i = 0; i < 2; i++)
            {
                float bx = cx + dir * 3.5f;
                conc.Box(new Vector3(bx, 1.0f, bz[i]), new Vector3(5.0f, 2.0f, 3.6f), 0f);
                conc.Box(new Vector3(bx, 2.08f, bz[i]), new Vector3(5.4f, 0.22f, 4.0f), 0f);
                metal.Box(new Vector3(bx + dir * 2.52f, 1.35f, bz[i]), new Vector3(0.1f, 0.32f, 2.2f), 0f);
            }

            // 旗杆 ×2（杆 + 旗面，位于基地后沿）
            float[] fz = { 28f, 52f };
            for (int i = 0; i < 2; i++)
            {
                float fx = blue ? 4.2f : 115.8f;
                metal.Box(new Vector3(fx, 3.2f, fz[i]), new Vector3(0.14f, 6.4f, 0.14f), 0f);
                metal.Box(new Vector3(fx, 6.45f, fz[i]), new Vector3(0.32f, 0.16f, 0.32f), 0f);
                flag.Box(new Vector3(fx + dir * 1.05f, 5.55f, fz[i]), new Vector3(1.9f, 1.1f, 0.07f), 0f);
            }

            // 补给箱堆（帐篷旁）
            float[] cx0 = { -7.2f, -6.6f, -7.2f, -6.0f };
            float[] cz0 = { 33.2f, 33.6f, 32.6f, 33.1f };
            for (int i = 0; i < 4; i++)
            {
                float lift = i == 3 ? 0.95f : 0.46f;
                wood.Box(new Vector3(cx + cx0[i], lift, cz0[i]), new Vector3(0.95f, i == 3 ? 0.9f : 0.9f, 0.95f), (i * 17) % 30 - 15f);
            }
            wood.Box(new Vector3(cx - 6.9f, 0.42f, 46.6f), new Vector3(2.4f, 0.8f, 1.1f), 8f * dir);
            wood.Box(new Vector3(cx - 6.6f, 1.22f, 46.7f), new Vector3(2.0f, 0.75f, 1.0f), -6f * dir);

            // 瞭望塔（基地后角）：4 腿 + 平台 + 护栏 + 顶棚
            float wx = blue ? 5.2f : 114.8f;
            float wz = blue ? 33.5f : 46.5f;
            for (int lx = -1; lx <= 1; lx += 2)
                for (int lz = -1; lz <= 1; lz += 2)
                    wood.Box(new Vector3(wx + lx * 0.9f, 2.2f, wz + lz * 0.9f), new Vector3(0.18f, 4.4f, 0.18f), 0f);
            wood.Box(new Vector3(wx, 4.5f, wz), new Vector3(2.4f, 0.16f, 2.4f), 0f);
            for (int s = 0; s < 4; s++)
            {
                float a = s * 90f;
                Quaternion q = Quaternion.Euler(0f, a, 0f);
                wood.Box(new Vector3(wx, 4.95f, wz) + q * new Vector3(0f, 0f, 1.12f), new Vector3(2.3f, 0.72f, 0.1f), a);
            }
            canvas.Gable(new Vector3(wx, 5.9f, wz), 2.9f, 2.9f, 0.9f, 0f);
        }

        // ---------------- 建筑群（南北边缘 8 栋灰盒民房） ----------------
        private void BuildBuildings()
        {
            // x, z, 长, 宽, 墙高, 屋脊高, 偏航
            float[,] spec =
            {
                { 30f, 9.5f, 5.4f, 4.2f, 3.2f, 1.5f, 8f },
                { 50f, 8.5f, 6.2f, 4.4f, 3.6f, 1.7f, -6f },
                { 80f, 9.5f, 5.2f, 4.2f, 3.0f, 1.4f, 5f },
                { 100f, 9f, 4.6f, 4.0f, 3.0f, 1.3f, -9f },
                { 30f, 71f, 5.4f, 4.2f, 3.2f, 1.5f, -5f },
                { 52f, 72f, 6.2f, 4.4f, 3.6f, 1.7f, 6f },
                { 80f, 71f, 5.2f, 4.2f, 3.0f, 1.4f, 10f },
                { 104f, 71.5f, 4.6f, 4.0f, 3.4f, 1.4f, -4f },
            };
            for (int i = 0; i < spec.GetLength(0); i++)
            {
                bool alt = (i % 2) == 1;
                bool altRoof = (i % 3) == 1;
                Geo wall = G(alt ? "wallAlt" : "wall");
                Geo roof = G(altRoof ? "roofAlt" : "roof");
                Geo dark = G("dark");
                Geo conc = G("concrete");
                float x = spec[i, 0], z = spec[i, 1], len = spec[i, 2], wid = spec[i, 3], h = spec[i, 4], rh = spec[i, 5], yaw = spec[i, 6];
                bool south = z < 40f;       // 南侧房屋正面朝北（+Z），北侧朝南（-Z）
                float face = south ? 1f : -1f;
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                Vector3 c = new Vector3(x, 0f, z);
                wall.Box(c + Vector3.up * (h * 0.5f), new Vector3(len, h, wid), yaw);
                // 勒脚
                conc.Box(c + Vector3.up * 0.18f, new Vector3(len + 0.25f, 0.36f, wid + 0.25f), yaw);
                roof.Gable(c + Vector3.up * h, len + 0.7f, wid + 0.7f, rh, yaw);
                // 门（正面中央偏一侧）+ 两扇窗
                Vector3 fz = q * new Vector3(0f, 0f, face * (wid * 0.5f + 0.02f));
                dark.Box(c + Vector3.up * 1.05f + fz + q * new Vector3(-len * 0.22f, 0f, 0f), new Vector3(1.05f, 2.1f, 0.08f), yaw);
                for (int w = 0; w < 2; w++)
                {
                    float off = (w == 0 ? 0.12f : 0.33f) * len;
                    dark.Box(c + Vector3.up * 1.85f + fz + q * new Vector3(off, 0f, 0f), new Vector3(0.85f, 0.85f, 0.08f), yaw);
                }
                // 侧窗（朝路一侧）
                Vector3 side = q * new Vector3(-(len * 0.5f + 0.02f) * face, 0f, 0f);
                dark.Box(c + Vector3.up * 1.85f + side, new Vector3(0.08f, 0.8f, 0.8f), yaw);
                // 烟囱
                conc.Box(c + Vector3.up * (h + rh + 0.25f) + q * new Vector3(len * 0.28f, 0f, wid * 0.18f), new Vector3(0.55f, 1.3f, 0.55f), yaw);
                buildings++;
                statStructures++;
            }
        }

        // ---------------- 路口方向牌 ----------------
        // R40（R37-D1）：两处台地（顶面 + 四面斜坡裙边），坐标与 P1Terrain.Plateaus 完全一致（单位高度/炮弹落点共用同一 HeightAt）。
        private void BuildHighlands()
        {
            Geo top = G("hillTop");
            Geo slope = G("hillSlope");
            for (int i = 0; i < P1Terrain.Plateaus.Length; i++)
            {
                P1Terrain.Plateau p = P1Terrain.Plateaus[i];
                float x0 = p.cx - p.hx, x1 = p.cx + p.hx, z0 = p.cz - p.hz, z1 = p.cz + p.hz;
                float topY = p.top + 0.012f;
                float s = p.slope;
                top.Quad(new Vector3(x0, topY, z0), new Vector3(x0, topY, z1), new Vector3(x1, topY, z1), new Vector3(x1, topY, z0));
                slope.Quad(new Vector3(x0, topY, z1), new Vector3(x0, 0.012f, z1 + s), new Vector3(x1, 0.012f, z1 + s), new Vector3(x1, topY, z1));
                slope.Quad(new Vector3(x0, topY, z0), new Vector3(x1, topY, z0), new Vector3(x1, 0.012f, z0 - s), new Vector3(x0, 0.012f, z0 - s));
                slope.Quad(new Vector3(x0, topY, z0), new Vector3(x0 - s, 0.012f, z0 - s), new Vector3(x0 - s, 0.012f, z1 + s), new Vector3(x0, topY, z1));
                slope.Quad(new Vector3(x1, topY, z1), new Vector3(x1 + s, 0.012f, z1 + s), new Vector3(x1 + s, 0.012f, z0 - s), new Vector3(x1, topY, z0));
                statStructures += 6;
            }
            // 世界空间 UV（1 次平铺 = 4 m），让高地表面承接可平铺地表细节。
            const float hs = 1f / 4f;
            for (int i = 0; i < top.v.Count; i++) top.uv[i] = new Vector2(top.v[i].x * hs, top.v[i].z * hs);
            for (int i = 0; i < slope.v.Count; i++) slope.uv[i] = new Vector2(slope.v[i].x * hs, slope.v[i].z * hs);
        }
        private void BuildSignposts()
        {
            Geo wood = G("wood");
            Geo metal = G("metal");
            Geo sign = G("sign");
            float[,] spots =
            {
                { 33f, 24.5f, 0f }, { 87f, 24.5f, 180f }, { 33f, 55.5f, 0f }, { 87f, 55.5f, 180f },
                { 59f, 24.8f, 0f }, { 61f, 55.2f, 180f },
            };
            for (int i = 0; i < spots.GetLength(0); i++)
            {
                Vector3 p = new Vector3(spots[i, 0], 0f, spots[i, 1]);
                float yaw = spots[i, 2];
                wood.Box(p + Vector3.up * 1.2f, new Vector3(0.14f, 2.4f, 0.14f), 0f);
                sign.Box(p + Vector3.up * 2.15f, new Vector3(1.5f, 0.5f, 0.08f), yaw);
                metal.Box(p + Vector3.up * 0.08f, new Vector3(0.5f, 0.16f, 0.5f), 0f);
                statStructures++;
            }
        }
    }
}