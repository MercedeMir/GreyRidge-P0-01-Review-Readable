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

            /// <summary>世界 UV 的平面三角形（法线自动朝上修正），用于广场/地形/弹坑等贴图映射。</summary>
            public void TriUV(Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc)
            {
                Vector3 nn = Vector3.Cross(b - a, c - a).normalized;
                if (nn.y < 0f) { Vector3 tmp = b; b = c; c = tmp; Vector2 tu = ub; ub = uc; uc = tu; nn = -nn; }
                int i0 = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(nn); n.Add(nn); n.Add(nn);
                uv.Add(ua); uv.Add(ub); uv.Add(uc);
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2);
            }

            /// <summary>追加带显式法线的三角形（保持顶点顺序，用于连续曲面）。</summary>
            public void AddSmoothTri(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc,
                                     Vector2 ua, Vector2 ub, Vector2 uc)
            {
                int i0 = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(na); n.Add(nb); n.Add(nc);
                uv.Add(ua); uv.Add(ub); uv.Add(uc);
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
                // P0-05 fix: Face normal = cross(up, right). For a roof slope facing +Z the up vector must point DOWN-slope (+Z),
                // otherwise the slope normal faces downward and the whole roof is back-face culled.
                Vector3 upSlopePlus = (Z * hw - Y * h).normalized;    // 从 +Z 屋脊指向 +Z 屋檐（朝外法线朝上 +Z）
                Vector3 upSlopeMinus = (-Y * h - Z * hw).normalized;  // 从 -Z 屋脊指向 -Z 屋檐（朝外法线朝上 -Z）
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
                // GR-P0-05：地面四边形改用世界空间 UV（1 次平铺 = 5.8 m），降低近景重复感并让新 V2 道路/广场贴图有合适尺度。
                const float s = 1f / 5.8f;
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

        /// <summary>资源加载：优先新 V2/V4 贴图，缺失时回退旧版（回退安全）。</summary>
        private static Texture2D LoadMapTex(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            Texture2D t = Resources.Load<Texture2D>("P1Battlefield/" + name);
            if (t == null && name == "Tex_P1GroundPBR_Base_V4") t = Resources.Load<Texture2D>("P1Battlefield/Tex_P1GroundPBR_Base_V3");
            if (t == null && name.EndsWith("_V2")) t = Resources.Load<Texture2D>("P1Battlefield/" + name.Substring(0, name.Length - 3));
            return t;
        }

        private static void ApplyGroundMaps(Material m)
        {
            if (m == null) return;
            Texture2D basePbr = LoadMapTex("Tex_P1GroundPBR_Base_V4");
            Texture2D nrm = Resources.Load<Texture2D>("P1Battlefield/Tex_P1GroundPBR_Normal_V3");
            if (nrm == null) nrm = Resources.Load<Texture2D>("P1Battlefield/Tex_P1GroundPBR_Normal");
            Texture2D ms = Resources.Load<Texture2D>("P1Battlefield/Tex_P1GroundPBR_MS_V3");
            if (ms == null) ms = Resources.Load<Texture2D>("P1Battlefield/Tex_P1GroundPBR_MS");
            Texture2D ao = Resources.Load<Texture2D>("P1Battlefield/Tex_P1GroundPBR_AO");
            if (basePbr != null)
            {
                if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", basePbr); m.SetTextureScale("_BaseMap", Vector2.one); }
                if (m.HasProperty("_MainTex")) { m.SetTexture("_MainTex", basePbr); m.mainTextureScale = Vector2.one; }
            }
            if (nrm != null && m.HasProperty("_BumpMap"))
            {
                m.SetTexture("_BumpMap", nrm);
                m.EnableKeyword("_NORMALMAP");
                m.SetFloat("_BumpScale", 1.15f);
            }
            if (ms != null && m.HasProperty("_MetallicGlossMap"))
            {
                m.SetTexture("_MetallicGlossMap", ms);
                m.EnableKeyword("_METALLICSPECGLOSSMAP");
                m.SetFloat("_SmoothnessTextureChannel", 0f);
                m.SetFloat("_Metallic", 1f);
                m.SetFloat("_Smoothness", 1f);
            }
            if (ao != null && m.HasProperty("_OcclusionMap"))
            {
                m.SetTexture("_OcclusionMap", ao);
                m.EnableKeyword("_OCCLUSIONMAP");
                m.SetFloat("_OcclusionStrength", 1.0f);
            }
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
                Texture2D tex = LoadMapTex(texName);
                if (tex != null)
                {
                    if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", new Vector2(1f, 1f)); }
                    if (m.HasProperty("_MainTex")) { m.SetTexture("_MainTex", tex); m.mainTextureScale = new Vector2(1f, 1f); }
                }
            }
            if (normalName != null)
            {
                Texture2D nrm = LoadMapTex(normalName);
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
            // GR-P0-05：两处高地已并入 P1BattlefieldArt 的 1.0 m 连续地形网格（同一材质/UV/平滑法线），不再叠加 hillGround 覆盖片。
            BuildCraters();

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
                // P0-05：立体的民房/帐篷/路缘/碎石等投射阴影；纯平地贴片不投影；所有层接收阴影（含地形/高地/草）。
                bool flat = kv.Key == "road" || kv.Key == "plaza" || kv.Key == "dash" || kv.Key == "padBlue" || kv.Key == "padRed" ||
                            kv.Key == "trimBlue" || kv.Key == "trimRed" || kv.Key == "hillGround" ||
                            kv.Key == "craterChar" || kv.Key == "craterSoil" || kv.Key == "craterRim";
                mr.shadowCastingMode = flat ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On;
                mr.receiveShadows = true;
                renderers++;
            }
            StaticBatchingUtility.Combine(root.gameObject);
            Debug.Log("[P1Map] BATTLEFIELD_MAP renderers=" + renderers + " structures=" + statStructures + " buildings=" + buildings + " roads=1 highlands=" + P1Terrain.Plateaus.Length + " maxhill=" + P1Terrain.DefaultTop.ToString("F1") + " groundMap=V4 craters=3D");
        }

        private int buildings;

        // 材质表：全部纯色/复用既有烘焙贴图（缺失时自动回退旧贴图或纯色），原创。
        private void EnsureMats()
        {
            // GR-P0-05：道路/广场换用无缝 V2 细节贴图（T 尺度 5.8m 世界 UV + 法线）；台地/高地和底层地表共用 V4 世界底图。
            // GR-P0-05 第三轮：路面/广场在 PC 光照下偏暗，抬升反照率回到“压实土路 / 石板”的中暖明度；中心虚线降对比避免像木板。
            Lit("road", new Color(1.52f, 1.42f, 1.26f), 0.04f, "Tex_RoadDirt_V2", "Tex_RoadDirt_Normal");
            Lit("plaza", new Color(1.32f, 1.26f, 1.15f), 0.05f, "Tex_PlazaSlabs_V2", "Tex_PlazaSlabs_Normal");
            Lit("kerb", new Color(0.80f, 0.77f, 0.70f), 0.06f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("dash", new Color(0.20f, 0.17f, 0.13f), 0.02f, null);
            Lit("padBlue", new Color(0.80f, 0.86f, 0.94f), 0.06f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("padRed", new Color(0.94f, 0.84f, 0.80f), 0.06f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("trimBlue", new Color(0.24f, 0.48f, 0.82f), 0.10f, null);
            Lit("trimRed", new Color(0.80f, 0.32f, 0.26f), 0.10f, null);
            Lit("concrete", new Color(0.92f, 0.91f, 0.88f), 0.06f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("wood", new Color(0.42f, 0.31f, 0.20f), 0.05f, "Tex_Wood");
            Lit("metal", new Color(0.24f, 0.25f, 0.26f), 0.30f, null);
            Lit("tentBlue", new Color(0.24f, 0.36f, 0.52f), 0.04f, null);
            Lit("tentRed", new Color(0.52f, 0.28f, 0.22f), 0.04f, null);
            Lit("flagBlue", new Color(0.20f, 0.46f, 0.96f), 0.10f, null);
            Lit("flagRed", new Color(0.90f, 0.24f, 0.20f), 0.10f, null);
            // 保留旧材质键（回退/兼容），但民房 R3 调性不再使用纯色大盒子。
            Lit("wall", new Color(0.94f, 0.90f, 0.82f), 0.05f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("wallAlt", new Color(1.00f, 0.96f, 0.88f), 0.05f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("roof", new Color(0.94f, 0.95f, 0.98f), 0.06f, "Tex_RoofTiles", "Tex_RoofTiles_Normal");
            Lit("roofAlt", new Color(0.66f, 0.74f, 0.84f), 0.08f, "Tex_RoofTiles", "Tex_RoofTiles_Normal");
            Lit("dark", new Color(0.06f, 0.06f, 0.06f), 0.02f, null);
            Lit("sign", new Color(0.72f, 0.66f, 0.42f), 0.04f, null);
            // GR-P0-05 民用建筑材质语言：灰泥 / 红砖 / 灰石 / 木构 / 瓦屋面 / 玻璃 / 百叶 / 石线脚（有限且可区分）
            Lit("plasterA", new Color(0.95f, 0.90f, 0.80f), 0.04f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("stoneWall", new Color(0.72f, 0.73f, 0.69f), 0.05f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("brick", new Color(1.00f, 0.94f, 0.90f), 0.05f, "Tex_HouseBrick_V2", "Tex_HouseBrick_Normal_V2");
            Lit("timber", new Color(0.48f, 0.35f, 0.23f), 0.05f, "Tex_Wood");
            Lit("timberDark", new Color(0.30f, 0.22f, 0.15f), 0.05f, "Tex_Wood");
            Lit("doorWood", new Color(0.40f, 0.27f, 0.16f), 0.06f, "Tex_Wood");
            Lit("glassWin", new Color(0.32f, 0.43f, 0.52f), 0.66f, null);
            Lit("shutterGreen", new Color(0.33f, 0.45f, 0.31f), 0.05f, "Tex_Wood");
            Lit("shutterBlue", new Color(0.32f, 0.41f, 0.50f), 0.05f, "Tex_Wood");
            Lit("trimStone", new Color(0.90f, 0.88f, 0.82f), 0.04f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            Lit("roofTile", new Color(0.95f, 0.55f, 0.42f), 0.06f, "Tex_RoofTiles_V2", "Tex_RoofTiles_Normal_V2");
            Lit("roofBrown", new Color(0.62f, 0.47f, 0.37f), 0.06f, "Tex_RoofTiles_V2", "Tex_RoofTiles_Normal_V2");
            Lit("roofSlate", new Color(0.56f, 0.63f, 0.72f), 0.07f, "Tex_RoofTiles_V2", "Tex_RoofTiles_Normal_V2");
            Lit("roofSlateDark", new Color(0.41f, 0.47f, 0.55f), 0.07f, "Tex_RoofTiles_V2", "Tex_RoofTiles_Normal_V2");
            // GR-P0-05：3D 弹坑 / 焦土 / 抛土环 / 碎石块
            // P0-05: low-relief earth-textured crater layers (no flat black donut; blends with V4 scorch underneath).
            // GR-P0-05 第三轮：弹坑改用无贴图暖土色（之前 Tex_Earth × 低亮度色在 PC 光照下近黑，形成厚重“甜甜圈”）。
            // 线性值直接对应目标明度：坑芯最暗、坑缘与草地接近，形成柔和过渡。
            Lit("craterChar", new Color(0.060f, 0.047f, 0.034f), 0.03f, null);
            Lit("craterSoil", new Color(0.105f, 0.084f, 0.060f), 0.03f, null);
            Lit("craterRim", new Color(0.145f, 0.120f, 0.082f), 0.03f, null);
            Lit("rubble", new Color(0.58f, 0.55f, 0.48f), 0.04f, "Tex_ConcreteStain", "Tex_ConcreteStain_Normal");
            // GR-P0-05：高地连续网格直接复用底层地表 V4 世界底图 + V3 法线/粗糙度/AO，与地形无缝同色。
            Lit("hillGround", new Color(0.95f, 0.96f, 0.91f), 0.03f, null);
            ApplyGroundMaps(mats["hillGround"]);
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
            // P0-05：广场改为世界 UV 扇形三角 + 单一朝上绕序，让石板缝按世界坐标连续排布（旧版每三角 0..1 UV 导致板缝错乱）。
            const float ps = 1f / 5.8f;
            Vector3 pc = new Vector3(60f, y + 0.008f, 40f);
            Vector2 pcu = new Vector2(pc.x * ps, pc.z * ps);
            for (int i = 0; i < N; i++)
            {
                float a0 = (i + 0.5f) / N * Mathf.PI * 2f;
                float a1 = (i + 1.5f) / N * Mathf.PI * 2f;
                Vector3 p0 = new Vector3(60f + Mathf.Cos(a0) * pr, y + 0.008f, 40f + Mathf.Sin(a0) * pr);
                Vector3 p1 = new Vector3(60f + Mathf.Cos(a1) * pr, y + 0.008f, 40f + Mathf.Sin(a1) * pr);
                plaza.TriUV(pc, p1, p0, pcu, new Vector2(p1.x * ps, p1.z * ps), new Vector2(p0.x * ps, p0.z * ps));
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

        // ---------------- 民用建筑群（P0-05：三种统一语言、彼此可辨识的民房变体） ----------------
        // 变体：0 = 木构灰泥农舍（timber-frame farmhouse，灰泥墙+木构架+百叶+石板/陶瓦）；
        //       1 = 红砖工坊民居（red-brick workshop house，砖墙+石线脚+陶瓦+外露椽尾+宽工坊窗）；
        //       2 = 灰石二层小楼（stone two-storey townhouse，石墙+腰线+门廊双柱+阳台+上下两层窗）。
        // 位置/朝向/占地与旧版 8 栋完全一致：只做视觉替换，不新增碰撞体，不改变寻路/掩体/建筑放置规则。
        private void HB(string key, Vector3 c, Quaternion q, float yaw, float lx, float ly, float lz, float sx, float sy, float sz)
        {
            G(key).Box(c + q * new Vector3(lx, ly, lz), new Vector3(sx, sy, sz), yaw);
        }

        private void HBeam(string key, Vector3 c, Quaternion q, float yaw, float lx, float ly, float lz, float sx, float sy, float sz)
        {
            HB(key, c, q, yaw, lx, ly, lz, sx, sy, sz);
        }

        private void AddHouseWindow(Vector3 c, Quaternion q, float yaw, float lx, float ly, float lz, float w, float h,
                                    bool onXWall, float outSign, bool shutters, string shutterKey, string frameKey = "trimStone")
        {
            if (!onXWall)
            {
                HB("glassWin", c, q, yaw, lx, ly, lz, w, h, 0.09f);
                HB(frameKey, c, q, yaw, lx, ly + h * 0.5f + 0.03f, lz, w + 0.22f, 0.10f, 0.15f);
                HB(frameKey, c, q, yaw, lx, ly - h * 0.5f - 0.03f, lz, w + 0.22f, 0.10f, 0.15f);
                HB(frameKey, c, q, yaw, lx - w * 0.5f - 0.03f, ly, lz, 0.10f, h + 0.20f, 0.15f);
                HB(frameKey, c, q, yaw, lx + w * 0.5f + 0.03f, ly, lz, 0.10f, h + 0.20f, 0.15f);
                HB(frameKey, c, q, yaw, lx, ly, lz, 0.055f, h, 0.11f);
                HB(frameKey, c, q, yaw, lx, ly, lz, w, 0.055f, 0.11f);
                HB("trimStone", c, q, yaw, lx, ly - h * 0.5f - 0.10f, lz + outSign * 0.06f, w + 0.36f, 0.09f, 0.25f);
                HB("trimStone", c, q, yaw, lx, ly + h * 0.5f + 0.11f, lz + outSign * 0.03f, w + 0.36f, 0.10f, 0.17f);
                if (shutters)
                {
                    float sw = w * 0.40f;
                    float sxo = w * 0.5f + sw * 0.5f + 0.05f;
                    HB(shutterKey, c, q, yaw, lx - sxo, ly, lz + outSign * 0.055f, sw, h * 0.96f, 0.07f);
                    HB(shutterKey, c, q, yaw, lx + sxo, ly, lz + outSign * 0.055f, sw, h * 0.96f, 0.07f);
                }
            }
            else
            {
                HB("glassWin", c, q, yaw, lx, ly, lz, 0.09f, h, w);
                HB(frameKey, c, q, yaw, lx, ly + h * 0.5f + 0.03f, lz, 0.15f, 0.10f, w + 0.22f);
                HB(frameKey, c, q, yaw, lx, ly - h * 0.5f - 0.03f, lz, 0.15f, 0.10f, w + 0.22f);
                HB(frameKey, c, q, yaw, lx, ly, lz - w * 0.5f - 0.03f, 0.15f, h + 0.20f, 0.10f);
                HB(frameKey, c, q, yaw, lx, ly, lz + w * 0.5f + 0.03f, 0.15f, h + 0.20f, 0.10f);
                HB(frameKey, c, q, yaw, lx, ly, lz, 0.11f, h, 0.055f);
                HB(frameKey, c, q, yaw, lx, ly, lz, 0.11f, 0.055f, w);
                HB("trimStone", c, q, yaw, lx + outSign * 0.06f, ly - h * 0.5f - 0.10f, lz, 0.25f, 0.09f, w + 0.36f);
                HB("trimStone", c, q, yaw, lx + outSign * 0.03f, ly + h * 0.5f + 0.11f, lz, 0.17f, 0.10f, w + 0.36f);
                if (shutters)
                {
                    float sw = w * 0.40f;
                    float szo = w * 0.5f + sw * 0.5f + 0.05f;
                    HB(shutterKey, c, q, yaw, lx + outSign * 0.055f, ly, lz - szo, 0.07f, h * 0.96f, sw);
                    HB(shutterKey, c, q, yaw, lx + outSign * 0.055f, ly, lz + szo, 0.07f, h * 0.96f, sw);
                }
            }
        }

        private void AddHouseDoor(Vector3 c, Quaternion q, float yaw, float doorX, float doorW, float wid, float face,
                                  string frameKey, bool doubleLeaf)
        {
            float z = face * (wid * 0.5f + 0.045f);
            float hDoor = 2.05f;
            HB(frameKey, c, q, yaw, doorX - doorW * 0.5f - 0.08f, 0.50f + hDoor * 0.5f, z, 0.15f, hDoor + 0.22f, 0.20f);
            HB(frameKey, c, q, yaw, doorX + doorW * 0.5f + 0.08f, 0.50f + hDoor * 0.5f, z, 0.15f, hDoor + 0.22f, 0.20f);
            HB(frameKey, c, q, yaw, doorX, 0.50f + hDoor + 0.11f, z, doorW + 0.46f, 0.17f, 0.22f);
            if (doubleLeaf)
            {
                float lw = doorW * 0.5f - 0.035f;
                HB("doorWood", c, q, yaw, doorX - doorW * 0.25f, 0.50f + hDoor * 0.5f, z + face * 0.03f, lw, hDoor - 0.04f, 0.10f);
                HB("doorWood", c, q, yaw, doorX + doorW * 0.25f, 0.50f + hDoor * 0.5f, z + face * 0.03f, lw, hDoor - 0.04f, 0.10f);
                HB("glassWin", c, q, yaw, doorX - doorW * 0.25f, 0.50f + hDoor * 0.72f, z + face * 0.085f, lw * 0.52f, 0.44f, 0.035f);
                HB("glassWin", c, q, yaw, doorX + doorW * 0.25f, 0.50f + hDoor * 0.72f, z + face * 0.085f, lw * 0.52f, 0.44f, 0.035f);
            }
            else
            {
                HB("doorWood", c, q, yaw, doorX, 0.50f + hDoor * 0.5f, z + face * 0.03f, doorW, hDoor - 0.04f, 0.10f);
                HB("glassWin", c, q, yaw, doorX, 0.50f + hDoor * 0.74f, z + face * 0.085f, doorW * 0.42f, 0.46f, 0.035f);
                HB("metal", c, q, yaw, doorX + doorW * 0.32f, 1.48f, z + face * 0.09f, 0.07f, 0.16f, 0.06f);
            }
            // 石阶/门槛（增强接地）
            HB("trimStone", c, q, yaw, doorX, 0.09f, face * (wid * 0.5f + 0.34f), doorW + 0.62f, 0.18f, 0.62f);
            HB("concrete", c, q, yaw, doorX, 0.045f, face * (wid * 0.5f + 0.76f), doorW + 0.85f, 0.09f, 0.42f);
        }

        private void AddRidgeCap(string roofKey, Vector3 c, Quaternion q, float yaw, float len, float h, float rh, float width)
        {
            HB(roofKey, c, q, yaw, 0f, h + rh + 0.105f, 0f, len + 0.92f, 0.13f, 0.30f);
            HB("trimStone", c, q, yaw, 0f, h + rh + 0.175f, 0f, len + 0.82f, 0.05f, 0.16f);
        }

        private void AddChimney(Vector3 c, Quaternion q, float yaw, float lx, float lz, float h, float rh, string bodyKey)
        {
            float top = h + rh + 0.62f;
            float bot = h + rh * 0.15f;
            HB(bodyKey, c, q, yaw, lx, (top + bot) * 0.5f, lz, 0.58f, top - bot, 0.58f);
            HB("trimStone", c, q, yaw, lx, top + 0.045f, lz, 0.76f, 0.11f, 0.76f);
            HB("dark", c, q, yaw, lx, top + 0.12f, lz, 0.32f, 0.10f, 0.32f);
        }

        private void BuildBuildings()
        {
            // x, z, 长, 宽, 墙高, 屋脊高, 偏航（位置、朝向、尺寸与旧版 8 栋完全一致）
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
                float x = spec[i, 0], z = spec[i, 1], len = spec[i, 2], wid = spec[i, 3], h = spec[i, 4], rh = spec[i, 5], yaw = spec[i, 6];
                bool south = z < 40f;       // 南侧房屋正面朝北（+Z），北侧朝南（-Z）
                float face = south ? 1f : -1f;
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                Vector3 c = new Vector3(x, 0f, z);
                int variant = i % 3;
                if (variant == 0) BuildHouseFarm(c, q, yaw, len, wid, h, rh, face, i);
                else if (variant == 1) BuildHouseBrick(c, q, yaw, len, wid, h, rh, face, i);
                else BuildHouseStone(c, q, yaw, len, wid, h, rh, face, i);
                buildings++;
                statStructures++;
            }
        }

        // ---- 变体 A：木构灰泥农舍（暖灰泥 + 深木构架 + 百叶窗 + 石板/陶瓦双坡顶 + 门廊） ----
        private void BuildHouseFarm(Vector3 c, Quaternion q, float yaw, float len, float wid, float h, float rh, float face, int idx)
        {
            float rEff = rh + 0.12f;
            string roofKey = (idx % 2 == 0) ? "roofSlate" : "roofTile";
            string shutterKey = (idx % 4 < 2) ? "shutterGreen" : "shutterBlue";
            // 墙体、石砌勒脚、顶部木腰带
            HB("plasterA", c, q, yaw, 0f, h * 0.5f, 0f, len, h, wid);
            HB("stoneWall", c, q, yaw, 0f, 0.24f, 0f, len + 0.28f, 0.48f, wid + 0.28f);
            HB("timber", c, q, yaw, 0f, 0.52f, 0f, len + 0.06f, 0.10f, wid + 0.06f);
            HB("timber", c, q, yaw, 0f, h - 0.08f, face * (wid * 0.5f + 0.025f), len + 0.08f, 0.17f, 0.10f);
            HB("timber", c, q, yaw, 0f, h - 0.08f, -face * (wid * 0.5f + 0.025f), len + 0.08f, 0.17f, 0.10f);
            // 四角木柱 + 正面木立柱
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    HB("timberDark", c, q, yaw, sx * (len * 0.5f - 0.03f), h * 0.5f, sz * (wid * 0.5f - 0.03f), 0.19f, h + 0.04f, 0.19f);
            float doorX = -len * 0.23f;
            foreach (float sx in new float[] { -len * 0.36f, len * 0.02f, len * 0.37f })
                HB("timber", c, q, yaw, sx, h * 0.5f, face * (wid * 0.5f + 0.035f), 0.11f, h - 0.10f, 0.08f);
            // 主屋顶 + 檐板 + 屋脊帽
            G(roofKey).Gable(c + Vector3.up * h, len + 0.94f, wid + 0.94f, rEff, yaw);
            HB("timberDark", c, q, yaw, 0f, h - 0.02f, face * (wid * 0.5f + 0.45f), len + 0.96f, 0.11f, 0.11f);
            HB("timberDark", c, q, yaw, 0f, h - 0.02f, -face * (wid * 0.5f + 0.45f), len + 0.96f, 0.11f, 0.11f);
            AddRidgeCap(roofKey, c, q, yaw, len, h, rEff, wid);
            // 门 + 门廊小雨棚 + 木托架
            AddHouseDoor(c, q, yaw, doorX, 1.00f, wid, face, "timberDark", false);
            HB(roofKey, c, q, yaw, doorX, 2.44f, face * (wid * 0.5f + 0.47f), 1.78f, 0.10f, 1.02f);
            HB("timberDark", c, q, yaw, doorX, 2.35f, face * (wid * 0.5f + 0.90f), 1.84f, 0.09f, 0.09f);
            for (int s = -1; s <= 1; s += 2)
                HB("timberDark", c, q, yaw, doorX + s * 0.78f, 2.28f, face * (wid * 0.5f + 0.48f), 0.09f, 0.09f, 0.92f);
            // 正面窗 ×2（带百叶）+ 侧面窗 + 背面窗
            float winY = 1.80f;
            AddHouseWindow(c, q, yaw, len * 0.10f, winY, face * (wid * 0.5f + 0.045f), 1.06f, 0.92f, false, face, true, shutterKey, "timberDark");
            AddHouseWindow(c, q, yaw, len * 0.34f, winY, face * (wid * 0.5f + 0.045f), 0.82f, 0.92f, false, face, true, shutterKey, "timberDark");
            AddHouseWindow(c, q, yaw, len * 0.5f + 0.045f, winY, 0.08f * face, 0.95f, 0.90f, true, 1f, true, shutterKey, "timberDark");
            AddHouseWindow(c, q, yaw, -(len * 0.5f + 0.045f), winY, -0.10f * face, 0.95f, 0.90f, true, -1f, false, shutterKey, "timberDark");
            AddHouseWindow(c, q, yaw, len * 0.16f, winY, -face * (wid * 0.5f + 0.045f), 0.90f, 0.86f, false, -face, false, shutterKey, "timberDark");
            // 石烟囱
            AddChimney(c, q, yaw, len * 0.29f, wid * 0.16f, h, rEff, "stoneWall");
            // 部分农舍带侧向木棚（打破同变体复制感）
            if ((idx % 2) == 0)
            {
                float bx = -(len * 0.5f + 0.52f);
                float bl = 0.95f, bw = wid * 0.56f, bh = 1.95f;
                HB("timber", c, q, yaw, bx, bh * 0.5f, -wid * 0.08f, bl, bh, bw);
                HB("roofBrown", c, q, yaw, bx, bh + 0.06f, -wid * 0.08f, bl + 0.26f, 0.11f, bw + 0.24f);
                HB("timberDark", c, q, yaw, bx - bl * 0.48f, bh * 0.5f, -wid * 0.08f - bw * 0.5f, 0.11f, bh, 0.11f);
                HB("timberDark", c, q, yaw, bx - bl * 0.48f, bh * 0.5f, -wid * 0.08f + bw * 0.5f, 0.11f, bh, 0.11f);
                HB("doorWood", c, q, yaw, bx + bl * 0.5f + 0.02f, 0.92f, -wid * 0.08f, 0.07f, 1.62f, 0.72f);
            }
        }

        // ---- 变体 B：红砖工坊民居（红砖墙 + 石线脚/角柱 + 陶瓦 + 外露椽尾 + 宽工坊窗） ----
        private void BuildHouseBrick(Vector3 c, Quaternion q, float yaw, float len, float wid, float h, float rh, float face, int idx)
        {
            float rEff = rh + 0.22f;
            string roofKey = (idx % 2 == 0) ? "roofTile" : "roofBrown";
            // 砖墙 + 混凝土勒脚 + 石角柱 + 腰线 + 石檐口
            HB("brick", c, q, yaw, 0f, 0.34f + (h - 0.34f) * 0.5f, 0f, len, h - 0.34f, wid);
            HB("concrete", c, q, yaw, 0f, 0.19f, 0f, len + 0.24f, 0.38f, wid + 0.24f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    HB("trimStone", c, q, yaw, sx * (len * 0.5f - 0.02f), h * 0.5f, sz * (wid * 0.5f - 0.02f), 0.24f, h, 0.24f);
            HB("trimStone", c, q, yaw, 0f, h * 0.56f, face * (wid * 0.5f + 0.035f), len + 0.04f, 0.14f, 0.10f);
            HB("trimStone", c, q, yaw, 0f, h * 0.56f, -face * (wid * 0.5f + 0.035f), len + 0.04f, 0.14f, 0.10f);
            HB("trimStone", c, q, yaw, len * 0.5f + 0.035f, h * 0.56f, 0f, 0.10f, 0.14f, wid + 0.04f);
            HB("trimStone", c, q, yaw, -(len * 0.5f + 0.035f), h * 0.56f, 0f, 0.10f, 0.14f, wid + 0.04f);
            HB("trimStone", c, q, yaw, 0f, h - 0.12f, face * (wid * 0.5f + 0.05f), len + 0.28f, 0.20f, 0.17f);
            HB("trimStone", c, q, yaw, 0f, h - 0.12f, -face * (wid * 0.5f + 0.05f), len + 0.28f, 0.20f, 0.17f);
            HB("trimStone", c, q, yaw, len * 0.5f + 0.05f, h - 0.12f, 0f, 0.17f, 0.20f, wid + 0.28f);
            HB("trimStone", c, q, yaw, -(len * 0.5f + 0.05f), h - 0.12f, 0f, 0.17f, 0.20f, wid + 0.28f);
            // 主屋顶 + 屋脊帽 + 外露椽尾
            G(roofKey).Gable(c + Vector3.up * h, len + 0.86f, wid + 0.86f, rEff, yaw);
            AddRidgeCap(roofKey, c, q, yaw, len, h, rEff, wid);
            for (int k = 0; k < 5; k++)
            {
                float rx = -len * 0.40f + k * (len * 0.80f / 4f);
                HB("timberDark", c, q, yaw, rx, h - 0.07f, face * (wid * 0.5f + 0.40f), 0.11f, 0.12f, 0.34f);
                HB("timberDark", c, q, yaw, rx, h - 0.07f, -face * (wid * 0.5f + 0.40f), 0.11f, 0.12f, 0.34f);
            }
            // 工坊门 + 平砖雨棚 + 木托架
            float doorX = -len * 0.22f;
            AddHouseDoor(c, q, yaw, doorX, 1.24f, wid, face, "timberDark", false);
            HB("roofBrown", c, q, yaw, doorX, 2.52f, face * (wid * 0.5f + 0.48f), 2.02f, 0.11f, 1.02f);
            HB("trimStone", c, q, yaw, doorX, 2.45f, face * (wid * 0.5f + 0.96f), 2.08f, 0.10f, 0.10f);
            for (int s = -1; s <= 1; s += 2)
                HB("timberDark", c, q, yaw, doorX + s * 0.90f, 2.34f, face * (wid * 0.5f + 0.48f), 0.10f, 0.10f, 0.94f);
            // 宽工坊窗（2×2 分格）+ 小侧窗
            AddHouseWindow(c, q, yaw, len * 0.13f, 1.86f, face * (wid * 0.5f + 0.045f), 1.55f, 1.12f, false, face, false, "shutterGreen", "trimStone");
            AddHouseWindow(c, q, yaw, len * 0.38f, 1.86f, face * (wid * 0.5f + 0.045f), 0.66f, 1.02f, false, face, false, "shutterGreen", "trimStone");
            AddHouseWindow(c, q, yaw, len * 0.5f + 0.045f, 1.86f, 0.05f * face, 1.08f, 0.96f, true, 1f, false, "shutterGreen", "trimStone");
            AddHouseWindow(c, q, yaw, -(len * 0.5f + 0.045f), 1.86f, 0.0f, 1.08f, 0.96f, true, -1f, false, "shutterGreen", "trimStone");
            AddHouseWindow(c, q, yaw, -len * 0.10f, 1.86f, -face * (wid * 0.5f + 0.045f), 1.15f, 0.92f, false, -face, false, "shutterGreen", "trimStone");
            // 砖烟囱 + 石帽
            AddChimney(c, q, yaw, -len * 0.28f, -wid * 0.14f, h, rEff, "brick");
            // 部分砖房带侧向砖附房
            if ((idx % 2) == 1)
            {
                float bx = len * 0.5f + 0.50f;
                float bl = 0.95f, bw = wid * 0.58f, bh = h * 0.74f;
                HB("brick", c, q, yaw, bx, bh * 0.5f, -wid * 0.05f, bl, bh, bw);
                HB("concrete", c, q, yaw, bx, 0.18f, -wid * 0.05f, bl + 0.18f, 0.36f, bw + 0.18f);
                HB("roofBrown", c, q, yaw, bx, bh + 0.06f, -wid * 0.05f, bl + 0.28f, 0.12f, bw + 0.26f);
                HB("doorWood", c, q, yaw, bx - bl * 0.5f - 0.02f, 0.90f, -wid * 0.05f, 0.07f, 1.55f, 0.72f);
            }
        }

        // ---- 变体 C：灰石二层小楼（灰石墙 + 石腰线/角柱 + 深色石板顶 + 双柱门廊 + 小阳台 + 两层窗） ----
        private void BuildHouseStone(Vector3 c, Quaternion q, float yaw, float len, float wid, float h, float rh, float face, int idx)
        {
            float rEff = rh + 0.14f;
            string roofKey = (idx % 2 == 0) ? "roofSlateDark" : "roofSlate";
            string shutterKey = "shutterGreen";
            // 灰石墙体 + 深色石勒脚 + 石角柱 + 两层腰线/檐口
            HB("stoneWall", c, q, yaw, 0f, h * 0.5f, 0f, len, h, wid);
            HB("concrete", c, q, yaw, 0f, 0.26f, 0f, len + 0.26f, 0.52f, wid + 0.26f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    HB("trimStone", c, q, yaw, sx * (len * 0.5f - 0.01f), h * 0.5f, sz * (wid * 0.5f - 0.01f), 0.26f, h, 0.26f);
            float bandY = h * 0.52f;
            HB("trimStone", c, q, yaw, 0f, bandY, face * (wid * 0.5f + 0.04f), len + 0.08f, 0.16f, 0.12f);
            HB("trimStone", c, q, yaw, 0f, bandY, -face * (wid * 0.5f + 0.04f), len + 0.08f, 0.16f, 0.12f);
            HB("trimStone", c, q, yaw, len * 0.5f + 0.04f, bandY, 0f, 0.12f, 0.16f, wid + 0.08f);
            HB("trimStone", c, q, yaw, -(len * 0.5f + 0.04f), bandY, 0f, 0.12f, 0.16f, wid + 0.08f);
            HB("trimStone", c, q, yaw, 0f, h - 0.13f, face * (wid * 0.5f + 0.06f), len + 0.34f, 0.22f, 0.20f);
            HB("trimStone", c, q, yaw, 0f, h - 0.13f, -face * (wid * 0.5f + 0.06f), len + 0.34f, 0.22f, 0.20f);
            HB("trimStone", c, q, yaw, len * 0.5f + 0.06f, h - 0.13f, 0f, 0.20f, 0.22f, wid + 0.34f);
            HB("trimStone", c, q, yaw, -(len * 0.5f + 0.06f), h - 0.13f, 0f, 0.20f, 0.22f, wid + 0.34f);
            // 主屋顶 + 屋脊帽 + 前后小老虎窗/山墙通风口
            G(roofKey).Gable(c + Vector3.up * h, len + 0.92f, wid + 0.92f, rEff, yaw);
            AddRidgeCap(roofKey, c, q, yaw, len, h, rEff, wid);
            // 中央古典门廊：双石柱 + 柱头/柱础 + 门楣 + 阳台板 + 栏杆
            float doorX = 0f;
            float colZ = face * (wid * 0.5f + 0.60f);
            for (int s = -1; s <= 1; s += 2)
            {
                float px = doorX + s * 0.96f;
                HB("trimStone", c, q, yaw, px, 1.34f, colZ, 0.26f, 2.28f, 0.26f);
                HB("trimStone", c, q, yaw, px, 0.14f, colZ, 0.40f, 0.28f, 0.40f);
                HB("trimStone", c, q, yaw, px, 2.52f, colZ, 0.38f, 0.16f, 0.38f);
            }
            HB("trimStone", c, q, yaw, doorX, 2.68f, face * (wid * 0.5f + 0.42f), 2.30f, 0.24f, 0.62f);
            HB("trimStone", c, q, yaw, doorX, 2.86f, face * (wid * 0.5f + 0.44f), 2.42f, 0.12f, 1.04f);
            // 阳台栏杆（从正面可见）
            float railZ = face * (wid * 0.5f + 0.92f);
            HB("metal", c, q, yaw, doorX, 3.28f, railZ, 2.28f, 0.06f, 0.06f);
            for (int k = 0; k < 5; k++)
                HB("metal", c, q, yaw, doorX - 1.10f + k * 0.55f, 3.08f, railZ, 0.045f, 0.42f, 0.045f);
            // 双扇门 + 门框
            AddHouseDoor(c, q, yaw, doorX, 1.10f, wid, face, "trimStone", true);
            // 正面：下层两窗 + 上层三窗；侧面两层窗；背面两窗
            float loY = 1.36f, upY = h - 0.72f;
            AddHouseWindow(c, q, yaw, -len * 0.34f, loY, face * (wid * 0.5f + 0.045f), 0.82f, 1.02f, false, face, true, shutterKey);
            AddHouseWindow(c, q, yaw, len * 0.34f, loY, face * (wid * 0.5f + 0.045f), 0.82f, 1.02f, false, face, true, shutterKey);
            AddHouseWindow(c, q, yaw, -len * 0.33f, upY, face * (wid * 0.5f + 0.045f), 0.78f, 0.96f, false, face, true, shutterKey);
            AddHouseWindow(c, q, yaw, 0.0f, upY, face * (wid * 0.5f + 0.045f), 0.78f, 0.96f, false, face, true, shutterKey);
            AddHouseWindow(c, q, yaw, len * 0.33f, upY, face * (wid * 0.5f + 0.045f), 0.78f, 0.96f, false, face, true, shutterKey);
            for (int s = -1; s <= 1; s += 2)
            {
                float sx = s * (len * 0.5f + 0.045f);
                AddHouseWindow(c, q, yaw, sx, loY, -wid * 0.18f, 0.74f, 0.96f, true, (float)s, true, shutterKey);
                AddHouseWindow(c, q, yaw, sx, upY, -wid * 0.18f, 0.74f, 0.96f, true, (float)s, true, shutterKey);
            }
            AddHouseWindow(c, q, yaw, -len * 0.24f, upY, -face * (wid * 0.5f + 0.045f), 0.78f, 0.92f, false, -face, true, shutterKey);
            AddHouseWindow(c, q, yaw, len * 0.24f, upY, -face * (wid * 0.5f + 0.045f), 0.78f, 0.92f, false, -face, true, shutterKey);
            // 石烟囱
            AddChimney(c, q, yaw, len * 0.30f, wid * 0.15f, h, rEff, "stoneWall");
        }

        // ---------------- P0-05：连续高地网格（消除梯形色块） ----------------
        // 玩法/高度场 P1Terrain.HeightAt 完全不变；仅把原先“顶面四边形 + 4 块斜坡四边形”的硬边拼片
        // 换成按约 0.8m 步长采样 HeightAt 的连续网格 + 平滑法线 + 与底层地形同一张 V4 世界底图 UV。
        private static Vector3 HighlandNormal(float x, float z)
        {
            const float e = 0.55f;
            float dx = (P1Terrain.HeightAt(x + e, z) - P1Terrain.HeightAt(x - e, z)) / (2f * e);
            float dz = (P1Terrain.HeightAt(x, z + e) - P1Terrain.HeightAt(x, z - e)) / (2f * e);
            return new Vector3(-dx, 1f, -dz).normalized;
        }

        private static Vector2 TerrainMapUV(float x, float z)
        {
            return new Vector2((x - P1BattlefieldArt.TerrainX0) / (P1BattlefieldArt.TerrainX1 - P1BattlefieldArt.TerrainX0),
                               (z - P1BattlefieldArt.TerrainZ0) / (P1BattlefieldArt.TerrainZ1 - P1BattlefieldArt.TerrainZ0));
        }

        private void BuildHighlands()
        {
            Geo hill = G("hillGround");
            for (int i = 0; i < P1Terrain.Plateaus.Length; i++)
            {
                P1Terrain.Plateau p = P1Terrain.Plateaus[i];
                float ext = p.slope + 1.8f;
                float x0 = p.cx - p.hx - ext, x1 = p.cx + p.hx + ext;
                float z0 = p.cz - p.hz - ext, z1 = p.cz + p.hz + ext;
                int nx = Mathf.CeilToInt((x1 - x0) / 0.8f);
                int nz = Mathf.CeilToInt((z1 - z0) / 0.8f);
                int baseIdx = hill.v.Count;
                for (int iz = 0; iz <= nz; iz++)
                {
                    float z = Mathf.Lerp(z0, z1, iz / (float)nz);
                    for (int ix = 0; ix <= nx; ix++)
                    {
                        float x = Mathf.Lerp(x0, x1, ix / (float)nx);
                        float y = P1Terrain.HeightAt(x, z) + 0.022f;   // 仅 2.2cm 覆盖层，不改变单位脚下高度
                        hill.v.Add(new Vector3(x, y, z));
                        hill.n.Add(HighlandNormal(x, z));
                        hill.uv.Add(TerrainMapUV(x, z));
                    }
                }
                for (int iz = 0; iz < nz; iz++)
                {
                    for (int ix = 0; ix < nx; ix++)
                    {
                        int a = baseIdx + iz * (nx + 1) + ix;
                        int b = a + 1;
                        int c = a + nx + 1;
                        int d = c + 1;
                        hill.t.Add(a); hill.t.Add(c); hill.t.Add(b);   // 朝上（x×z 顺序与烘焙 Terrain 一致）
                        hill.t.Add(b); hill.t.Add(c); hill.t.Add(d);
                    }
                }
                statStructures += 6;
            }
        }

        // ---------------- P0-05：手工布点 3D 弹坑 + 焦土环 + 抛土/碎石（替代 V3 贴图中的规则椭圆阵列） ----------------
        // x, z, rx, rz, 旋转角；全部避开主路/环路/纵道/广场/基地台地/民房（与 V4 贴图焦土坐标一致）。
        public static readonly float[,] P005CraterSites =
        {
            { 46f, 33f, 2.2f, 1.8f, 0.4f }, { 72f, 48f, 2.0f, 1.7f, -0.6f }, { 54f, 48f, 1.8f, 1.5f, 0.2f },
            { 78f, 33f, 1.9f, 1.6f, -0.3f }, { 42f, 49f, 1.6f, 1.4f, 0.7f }, { 68f, 32f, 1.5f, 1.3f, -0.5f },
            { 91f, 49f, 1.8f, 1.5f, 0.3f }, { 50f, 60f, 1.8f, 1.5f, -0.4f }, { 90f, 62f, 1.9f, 1.6f, 0.5f },
            { 28f, 58f, 1.6f, 1.4f, -0.2f }, { 93f, 33f, 1.5f, 1.3f, 0.6f }, { 27f, 18f, 1.6f, 1.4f, -0.7f },
        };

        private static float CraterRingH(float r)
        {
            float[] rr = { 0f, 0.25f, 0.48f, 0.72f, 0.92f, 1.0f, 1.18f, 1.38f, 1.60f };
            float[] hh = { 0.005f, 0.007f, 0.011f, 0.020f, 0.033f, 0.043f, 0.047f, 0.026f, 0.005f };
            if (r <= 0f) return hh[0];
            for (int i = 1; i < rr.Length; i++)
            {
                if (r <= rr[i])
                {
                    float t = (r - rr[i - 1]) / (rr[i] - rr[i - 1]);
                    return Mathf.Lerp(hh[i - 1], hh[i], t);
                }
            }
            return hh[hh.Length - 1];
        }

        private static float CraterJitter(float a, float phase)
        {
            return 1f + 0.14f * Mathf.Sin(3f * a + phase) + 0.08f * Mathf.Sin(5f * a + phase * 2.3f) + 0.04f * Mathf.Sin(7f * a + phase * 0.7f);
        }

        private static Vector3 CraterPoint(float cx, float cz, float rx, float rz, float rot, float phase, float r, float a, out Vector2 uv)
        {
            float rr = r * CraterJitter(a, phase);
            float lx = Mathf.Cos(a) * rx * rr;
            float lz = Mathf.Sin(a) * rz * rr;
            float cs = Mathf.Cos(rot), sn = Mathf.Sin(rot);
            float x = cx + lx * cs - lz * sn;
            float z = cz + lx * sn + lz * cs;
            float y = P1Terrain.HeightAt(x, z) + 0.016f + CraterRingH(r);
            uv = new Vector2(x / 3.4f, z / 3.4f);
            return new Vector3(x, y, z);
        }

        private static Vector3 CraterNormal(float cx, float cz, float rx, float rz, float rot, float phase, float x, float z)
        {
            const float e = 0.07f;
            float dx = (CraterYAt(cx, cz, rx, rz, rot, phase, x + e, z) - CraterYAt(cx, cz, rx, rz, rot, phase, x - e, z)) / (2f * e);
            float dz = (CraterYAt(cx, cz, rx, rz, rot, phase, x, z + e) - CraterYAt(cx, cz, rx, rz, rot, phase, x, z - e)) / (2f * e);
            return new Vector3(-dx, 1f, -dz).normalized;
        }

        private static float CraterYAt(float cx, float cz, float rx, float rz, float rot, float phase, float x, float z)
        {
            float ddx = x - cx, ddz = z - cz;
            float cs = Mathf.Cos(rot), sn = Mathf.Sin(rot);
            float lx = ddx * cs + ddz * sn;
            float lz = -ddx * sn + ddz * cs;
            float a = Mathf.Atan2(lz / rz, lx / rx);
            float rho = Mathf.Sqrt((lx / rx) * (lx / rx) + (lz / rz) * (lz / rz));
            float jit = Mathf.Max(0.5f, CraterJitter(a, phase));
            float r = Mathf.Clamp(rho / jit, 0f, 1.6f);
            return P1Terrain.HeightAt(x, z) + 0.016f + CraterRingH(r);
        }

        private static void AddUpTri(Geo g, Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Vector2 ua, Vector2 ub, Vector2 uc)
        {
            if (Vector3.Cross(b - a, c - a).y < 0f)
            {
                Vector3 tv = b; b = c; c = tv;
                Vector3 tn = nb; nb = nc; nc = tn;
                Vector2 tu = ub; ub = uc; uc = tu;
            }
            g.AddSmoothTri(a, b, c, na, nb, nc, ua, ub, uc);
        }

        private void AppendCraterBand(Geo g, float cx, float cz, float rx, float rz, float rot, float phase, float[] rs, int segs)
        {
            bool center = rs[0] <= 0.0005f;
            int firstRing = center ? 1 : 0;
            int ringCount = rs.Length - firstRing;
            Vector3[][] pts = new Vector3[ringCount][];
            Vector3[][] nrm = new Vector3[ringCount][];
            Vector2[][] uvs = new Vector2[ringCount][];
            for (int k = 0; k < ringCount; k++)
            {
                float r = rs[firstRing + k];
                pts[k] = new Vector3[segs]; nrm[k] = new Vector3[segs]; uvs[k] = new Vector2[segs];
                for (int j = 0; j < segs; j++)
                {
                    float a = (j / (float)segs) * Mathf.PI * 2f;
                    Vector2 uv;
                    Vector3 p = CraterPoint(cx, cz, rx, rz, rot, phase, r, a, out uv);
                    pts[k][j] = p; uvs[k][j] = uv;
                    nrm[k][j] = CraterNormal(cx, cz, rx, rz, rot, phase, p.x, p.z);
                }
            }
            if (center)
            {
                Vector2 cuv;
                Vector3 cp = CraterPoint(cx, cz, rx, rz, rot, phase, 0f, 0f, out cuv);
                Vector3 cn = new Vector3(0f, 1f, 0f);
                for (int j = 0; j < segs; j++)
                {
                    int j1 = (j + 1) % segs;
                    AddUpTri(g, cp, pts[0][j], pts[0][j1], cn, nrm[0][j], nrm[0][j1], cuv, uvs[0][j], uvs[0][j1]);
                }
            }
            for (int k = 0; k + 1 < ringCount; k++)
            {
                for (int j = 0; j < segs; j++)
                {
                    int j1 = (j + 1) % segs;
                    AddUpTri(g, pts[k][j], pts[k][j1], pts[k + 1][j], nrm[k][j], nrm[k][j1], nrm[k + 1][j], uvs[k][j], uvs[k][j1], uvs[k + 1][j]);
                    AddUpTri(g, pts[k][j1], pts[k + 1][j1], pts[k + 1][j], nrm[k][j1], nrm[k + 1][j1], nrm[k + 1][j], uvs[k][j1], uvs[k + 1][j1], uvs[k + 1][j]);
                }
            }
        }

        private void BuildCraters()
        {
            Geo gChar = G("craterChar"), gSoil = G("craterSoil"), gRim = G("craterRim"), gRub = G("rubble");
            float[] charRings = { 0f, 0.25f, 0.50f, 0.68f };
            float[] soilRings = { 0.68f, 0.92f, 1.10f };
            float[] rimRings = { 1.10f, 1.35f, 1.62f };
            System.Random rng = new System.Random(20261227);
            for (int i = 0; i < P005CraterSites.GetLength(0); i++)
            {
                float cx = P005CraterSites[i, 0], cz = P005CraterSites[i, 1];
                // GR-P0-05 第三轮：3D 弹坑收小到 V4 焦土光晕内侧（0.82×），避免大块深色覆盖压过地表。
                float rx = P005CraterSites[i, 2] * 0.82f, rz = P005CraterSites[i, 3] * 0.82f, rot = P005CraterSites[i, 4];
                float phase = (float)(rng.NextDouble() * Mathf.PI * 2.0);
                // GR-P0-05 第三轮：3D 分层环面在真实 PC 光照下始终读作深色“甜甜圈/梯田”，与 V4 烘培焦土环叠加过重；
                // 改为只用 V4 地表内的柔和焦土/抛土渐变（见 Tools/Blender/P0_05/gen_p005_textures.py gen_ground），3D 层仅保留抛土外缘碎石块。
                // AppendCraterBand(gChar, cx, cz, rx, rz, rot, phase, charRings, 28);
                // AppendCraterBand(gSoil, cx, cz, rx, rz, rot, phase, soilRings, 28);
                // AppendCraterBand(gRim, cx, cz, rx, rz, rot, phase, rimRings, 28);
                // 抛土环外缘碎石块（每坑 3–4 块；低矮扁平，避免整齐方盒感）
                int chunks = 3 + rng.Next(2);
                for (int k = 0; k < chunks; k++)
                {
                    float ang = (float)(rng.NextDouble() * Mathf.PI * 2.0);
                    float rr = 1.06f + (float)rng.NextDouble() * 0.46f;
                    float lx = Mathf.Cos(ang) * rx * rr, lz = Mathf.Sin(ang) * rz * rr;
                    float cs = Mathf.Cos(rot), sn = Mathf.Sin(rot);
                    float wx = cx + lx * cs - lz * sn, wz = cz + lx * sn + lz * cs;
                    float sx = 0.16f + (float)rng.NextDouble() * 0.22f;
                    float sy = 0.06f + (float)rng.NextDouble() * 0.09f;
                    float sz = 0.15f + (float)rng.NextDouble() * 0.20f;
                    float wy = CraterYAt(cx, cz, rx, rz, rot, phase, wx, wz) + sy * 0.18f;
                    gRub.Box(new Vector3(wx, wy, wz), new Vector3(sx, sy, sz), (float)(rng.NextDouble() * 180.0));
                }
                statStructures += 2;
            }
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