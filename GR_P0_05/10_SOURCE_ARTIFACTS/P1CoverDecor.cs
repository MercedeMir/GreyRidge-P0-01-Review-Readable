using System.Collections.Generic;
using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// 第七轮 / 第十一轮：掩体视觉装饰（只读表现层，不改 D-20 掩体数据模型 / 碰撞体 / 锁定高度）。
    /// 原掩体方块保留其 Collider（layer 8，LOS/射线判定完全不变），仅关闭其 MeshRenderer，
    /// 并在同一 Transform 下挂轻量程序化子网格：
    ///   Sandbag  -> 3 层错缝沙袋堆（俯视 2.4 x 0.8 m，顶面 0.79 m &lt;= GDD 0.80 m）
    ///   LowWall  -> 4 层错缝砌块石墙（2.8 x 0.65 m，顶面 1.14 m &lt;= GDD 1.20 m）
    ///   Trench   -> 土垒（两层土块）+ 正面木板护壁（3.2 x 1.2 m，顶面 &lt;= 1.00 m）
    /// 所有子物体不带 Collider，随 cover.visual 一起被销毁。
    ///
    /// 第十一轮（掩体去“灰盒”质感）：
    ///   - 运行时生成两张 64x64 原创程序化贴图：颗粒（石材/土块）与粗麻织纹（沙袋），随材质 UV 平铺；
    ///     烘焙资源 Tex_Wood 存在时木板护壁直接用其木纹，缺失时回退颗粒贴图。
    ///   - 矮墙砌块由冷灰改为与残屋一致的暖色石灰岩调色板，底层一圈为沾土深色基座层，顶层一端做缺角残块，
    ///     墙脚加 3 块散落碎石与 3 丛贴地草丛（不投影）；沙袋/战壕同加粗麻织纹与颗粒、墙脚草丛。
    ///   - 材质按类型共享（首次 Apply 时创建一次），减少静态合批后的子批次数量；形状/尺寸/高度与第七轮完全一致。
    /// </summary>
    public static class P1CoverDecor
    {
        private const string ResDir = "P1Battlefield/";

        private static Mesh pillowMesh;
        private static Mesh boxMesh;
        private static Mesh tuftMesh;
        private static Shader decorShader;

        // 第十一轮：共享贴图与共享材质（首次 Apply 创建一次，全部只读）。
        private static bool assetsReady;
        private static Texture2D texGrain;
        private static Texture2D texWeave;
        private static Texture2D texWood;
        private static Material bagA, bagB, bagC;
        private static Material blockA, blockB, blockC, blockBase, rubble;
        private static Material dirtA, dirtB, wood, grass;

        private static Shader DecorShader
        {
            get
            {
                if (decorShader == null)
                {
                    decorShader = Shader.Find("Universal Render Pipeline/Lit");
                    if (decorShader == null) decorShader = Shader.Find("Standard");
                    if (decorShader == null) decorShader = Shader.Find("Sprites/Default");
                }
                return decorShader;
            }
        }

        private static Material Mat(Color c, float smooth, Texture2D tex, float tiling)
        {
            Material m = new Material(DecorShader);
            m.name = "CoverDecor";
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            m.color = c;
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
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

        /// <summary>64x64 原创程序化贴图：weave=true 为粗麻织纹（沙袋），false 为石材/土块颗粒。均值约 0.85，作为基色乘数。</summary>
        private static Texture2D MakeGrain(string name, int seed, bool weave)
        {
            const int N = 64;
            var t = new Texture2D(N, N, TextureFormat.RGB24, true);
            t.name = name;
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                {
                    float v;
                    if (weave)
                    {
                        float a = ((x & 1) == 0 ? 0.93f : 1.0f) * ((y & 1) == 0 ? 1.0f : 0.91f);
                        float wn = Mathf.PerlinNoise((x + seed) * 0.21f, (y + seed * 0.7f) * 0.21f);
                        v = (0.76f + 0.24f * wn) * a;
                        if ((y & 3) == 0) v *= 0.90f; // 横向粗麻线
                    }
                    else
                    {
                        float n1 = Mathf.PerlinNoise((x + seed * 3.1f) * 0.17f, (y + seed * 1.7f) * 0.17f);
                        float n2 = Mathf.PerlinNoise((x - seed * 2.3f) * 0.58f, (y + seed * 4.1f) * 0.58f);
                        v = 0.72f + 0.28f * (n1 * 0.58f + n2 * 0.42f);
                    }
                    v = Mathf.Clamp01(v);
                    px[y * N + x] = new Color(Mathf.Clamp01(v * 1.02f), v, Mathf.Clamp01(v * 0.97f), 1f);
                }
            }
            t.SetPixels(px);
            t.Apply(true);
            return t;
        }

        private static void EnsureAssets()
        {
            if (assetsReady) return;
            assetsReady = true;
            texGrain = MakeGrain("CoverDecorGrain", 11, false);
            texWeave = MakeGrain("CoverDecorWeave", 5, true);
            texWood = Resources.Load<Texture2D>(ResDir + "Tex_Wood");

            // 沙袋：粗麻织纹 + 三种土黄（织纹均值 0.85 已计入基色）。
            // GR-P0-05：沙袋线性色压暗收敛（原 0.70/0.61/0.44 在 PC 亮光下偏黄发亮，像奶油卷）；改为哑光土黄麻袋色。
            bagA = Mat(new Color(0.44f, 0.39f, 0.29f), 0.04f, texWeave, 1f);
            bagB = Mat(new Color(0.36f, 0.32f, 0.24f), 0.04f, texWeave, 1f);
            bagC = Mat(new Color(0.40f, 0.35f, 0.26f), 0.04f, texWeave, 1f);

            // 矮墙：暖色石灰岩调色板（贴近残屋石墙），底层为沾土深色基座。
            blockA = Mat(new Color(0.72f, 0.68f, 0.59f), 0.05f, texGrain, 1f);
            blockB = Mat(new Color(0.61f, 0.58f, 0.50f), 0.05f, texGrain, 1f);
            blockC = Mat(new Color(0.66f, 0.61f, 0.52f), 0.05f, texGrain, 1f);
            blockBase = Mat(new Color(0.50f, 0.46f, 0.39f), 0.04f, texGrain, 1f);
            rubble = Mat(new Color(0.56f, 0.53f, 0.46f), 0.04f, texGrain, 1f);

            // 战壕：土垒颗粒 + 木板木纹（Tex_Wood 缺失时回退颗粒）。
            dirtA = Mat(new Color(0.42f, 0.34f, 0.24f), 0.03f, texGrain, 1f);
            dirtB = Mat(new Color(0.35f, 0.28f, 0.20f), 0.03f, texGrain, 1f);
            wood = texWood != null
                ? Mat(new Color(0.95f, 0.87f, 0.76f), 0.05f, texWood, 1f)
                : Mat(new Color(0.46f, 0.36f, 0.25f), 0.05f, texGrain, 1f);

            // 墙脚草丛：与战场草丛同一色系（绿）。
            grass = Mat(new Color(0.27f, 0.33f, 0.20f), 0.02f, null, 1f);
        }

        /// <summary>低模“枕头”形（沙袋/土块用）：经纬球压扁，约 96 三角；第十一轮补 UV（u 环绕，v 由顶到底）。</summary>
        private static Mesh PillowMesh
        {
            get
            {
                if (pillowMesh != null) return pillowMesh;
                const int seg = 8, rings = 4;
                var v = new List<Vector3>();
                var uv = new List<Vector2>();
                var t = new List<int>();
                for (int r = 0; r <= rings; r++)
                {
                    float phi = Mathf.PI * r / rings;
                    float y = Mathf.Cos(phi), rad = Mathf.Sin(phi);
                    for (int s = 0; s <= seg; s++)
                    {
                        float th = Mathf.PI * 2f * s / seg;
                        // 超椭圆化：让沙袋更“方”一点
                        float cx = Mathf.Cos(th), cz = Mathf.Sin(th);
                        v.Add(new Vector3(Mathf.Sign(cx) * Mathf.Pow(Mathf.Abs(cx), 0.72f) * rad, y, Mathf.Sign(cz) * Mathf.Pow(Mathf.Abs(cz), 0.72f) * rad));
                        uv.Add(new Vector2(s / (float)seg, 1f - r / (float)rings));
                    }
                }
                int stride = seg + 1;
                for (int r = 0; r < rings; r++)
                {
                    for (int s = 0; s < seg; s++)
                    {
                        int a = r * stride + s, b = a + 1;
                        int c = a + stride, d = b + stride;
                        t.Add(a); t.Add(c); t.Add(b);
                        t.Add(b); t.Add(c); t.Add(d);
                    }
                }
                pillowMesh = new Mesh();
                pillowMesh.name = "P1CoverPillow";
                pillowMesh.SetVertices(v);
                pillowMesh.SetUVs(0, uv);
                pillowMesh.SetTriangles(t, 0);
                pillowMesh.RecalculateNormals();
                pillowMesh.RecalculateBounds();
                return pillowMesh;
            }
        }

        private static Mesh BoxMesh
        {
            get
            {
                if (boxMesh != null) return boxMesh;
                GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                boxMesh = tmp.GetComponent<MeshFilter>().sharedMesh;
                Object.Destroy(tmp);
                return boxMesh;
            }
        }

        /// <summary>墙脚草丛：6 片细长草叶（双面绕序、法线统一朝上，与地表同光照），单位高约 1、半径约 0.6。</summary>
        private static Mesh TuftMesh
        {
            get
            {
                if (tuftMesh != null) return tuftMesh;
                var v = new List<Vector3>();
                var n = new List<Vector3>();
                var uv = new List<Vector2>();
                var t = new List<int>();
                var r = new System.Random(4242);
                for (int b = 0; b < 6; b++)
                {
                    float ang = b / 6f * Mathf.PI * 2f + R(r, -0.3f, 0.3f);
                    float bx = Mathf.Cos(ang) * R(r, 0f, 0.22f), bz = Mathf.Sin(ang) * R(r, 0f, 0.22f);
                    float h = R(r, 0.55f, 1.0f);
                    float lean = R(r, 0.18f, 0.5f);
                    Vector3 dir = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                    Vector3 side = new Vector3(-dir.z, 0f, dir.x);
                    Vector3 baseC = new Vector3(bx, 0f, bz);
                    float w = R(r, 0.07f, 0.11f);
                    Vector3 tip = baseC + dir * lean + Vector3.up * h;
                    int i0 = v.Count;
                    v.Add(baseC - side * w); v.Add(baseC + side * w); v.Add(tip);
                    n.Add(Vector3.up); n.Add(Vector3.up); n.Add(Vector3.up);
                    uv.Add(new Vector2(0f, 0f)); uv.Add(new Vector2(1f, 0f)); uv.Add(new Vector2(0.5f, 1f));
                    t.Add(i0); t.Add(i0 + 2); t.Add(i0 + 1);
                    t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2);
                }
                tuftMesh = new Mesh();
                tuftMesh.name = "P1CoverDecorTuft";
                tuftMesh.SetVertices(v);
                tuftMesh.SetNormals(n);
                tuftMesh.SetUVs(0, uv);
                tuftMesh.SetTriangles(t, 0);
                tuftMesh.RecalculateBounds();
                return tuftMesh;
            }
        }

        private static GameObject Child(GameObject visual, Vector3 visualScale, Mesh mesh, Material mat, Vector3 worldOffset, Vector3 worldEuler, Vector3 worldSize)
        {
            var go = new GameObject("Decor");
            go.layer = visual.layer;
            go.transform.SetParent(visual.transform, false);
            go.transform.localPosition = new Vector3(worldOffset.x / visualScale.x, worldOffset.y / visualScale.y, worldOffset.z / visualScale.z);
            go.transform.localRotation = Quaternion.Euler(worldEuler);
            go.transform.localScale = new Vector3(worldSize.x / visualScale.x, worldSize.y / visualScale.y, worldSize.z / visualScale.z);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            return go;
        }

        private static void AddTuft(GameObject visual, Vector3 vs, Vector3 offset, float w, float h, System.Random rng)
        {
            var g = Child(visual, vs, TuftMesh, grass, offset, new Vector3(0f, R(rng, 0f, 360f), 0f), new Vector3(w, h, w));
            g.name = "Tuft";
            var mr = g.GetComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = true;
        }

        /// <summary>装饰入口：关闭原方块渲染，按掩体类型生成子网格。确定性散列（同一 id 每次一致）。</summary>
        public static void Apply(GameObject visual, P1CoverType type, int seed)
        {
            if (visual == null) return;
            var mr = visual.GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = false;
            Vector3 vs = visual.transform.localScale;
            if (vs.x <= 0.01f || vs.y <= 0.01f || vs.z <= 0.01f) return;
            EnsureAssets();
            var rng = new System.Random(7919 + seed * 131);
            if (type == P1CoverType.Sandbag) BuildSandbags(visual, vs, rng);
            else if (type == P1CoverType.LowWall) BuildLowWall(visual, vs, rng);
            else BuildTrench(visual, vs, rng);
        }

        private static float R(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

        private static void BuildSandbags(GameObject visual, Vector3 vs, System.Random rng)
        {
            // vs = (2.4, 0.8, 0.8)，visual 本地原点在中心，所以世界偏移相对中心 = 高度 - 0.5*vs.y。
            Material[] bags = { bagA, bagB, bagC };
            float gy = -vs.y * 0.5f;
            float bagW = 0.60f, bagH = 0.27f, bagD = 0.46f;
            for (int row = 0; row < 3; row++)
            {
                int n = row == 0 ? 4 : (row == 1 ? 3 : 2);
                float cy = bagH * 0.5f + row * bagH * 0.94f - vs.y * 0.5f;
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * bagW + (row % 2 == 1 ? bagW * 0.5f : 0f) * (row == 1 ? 0.55f : 0f);
                    if (row == 2) x = (i == 0 ? -0.30f : 0.30f);
                    float z = R(rng, -0.05f, 0.05f);
                    float yaw = R(rng, -7f, 7f), roll = R(rng, -4f, 4f);
                    Material m = bags[(row + i + rng.Next(2)) % 3];
                    var g = Child(visual, vs, PillowMesh, m, new Vector3(x, cy, z), new Vector3(0f, yaw, roll), new Vector3(bagW * 0.98f, bagH * 1.04f, bagD));
                    g.name = "Bag";
                }
            }
            // 顶部压一袋半埋的散袋，打破平齐轮廓（仍在 0.80 m 之内）
            Child(visual, vs, PillowMesh, bagB, new Vector3(0.05f, vs.y * 0.5f - 0.11f, 0.02f), new Vector3(0f, R(rng, -20f, 20f), 3f), new Vector3(0.52f, 0.22f, 0.42f)).name = "Bag";
            // 第十一轮：墙脚两丛贴地草
            AddTuft(visual, vs, new Vector3(-vs.x * 0.5f - 0.06f, gy + 0.01f, vs.z * 0.5f * 0.5f), R(rng, 0.32f, 0.44f), R(rng, 0.14f, 0.22f), rng);
            AddTuft(visual, vs, new Vector3(vs.x * 0.5f + 0.04f, gy + 0.01f, -vs.z * 0.5f * 0.6f), R(rng, 0.32f, 0.44f), R(rng, 0.14f, 0.22f), rng);
        }

        private static void BuildLowWall(GameObject visual, Vector3 vs, System.Random rng)
        {
            // vs = (2.8, 1.2, 0.65)
            float bw = 0.68f, bh = 0.285f, bd = vs.z * 0.96f;
            float gy = -vs.y * 0.5f;
            Material[] body = { blockA, blockB, blockC };
            for (int row = 0; row < 4; row++)
            {
                float cy = bh * 0.5f + row * bh - vs.y * 0.5f;
                bool odd = row % 2 == 1;
                int n = odd ? 3 : 4;
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * bw + (odd ? 0.06f : 0f);
                    float z = R(rng, -0.022f, 0.022f);
                    float sx = bw * R(rng, 0.95f, 0.985f);
                    float sy = bh * R(rng, 0.93f, 0.97f);
                    float y = cy;
                    Material m = row == 0 ? blockBase : body[rng.Next(body.Length)];
                    if (row == 3 && i == 0)
                    {
                        // 第十一轮：顶层左端缺角，残块只剩约半高（顶面仍 <= 1.20 m）
                        sy = bh * 0.52f;
                        y = bh * 0.5f + row * bh - (bh - sy) * 0.5f - vs.y * 0.5f;
                    }
                    var g = Child(visual, vs, BoxMesh, m, new Vector3(x, y, z), new Vector3(R(rng, -1.0f, 1.0f), R(rng, -3f, 3f), R(rng, -1.0f, 1.0f)), new Vector3(sx, sy, bd * R(rng, 0.96f, 1.0f)));
                    g.name = row == 0 ? "BlockBase" : "Block";
                }
                if (odd)
                {
                    // 两端的半块，错缝收口（顶层缺角端不放）
                    for (int e = -1; e <= 1; e += 2)
                    {
                        if (row == 3 && e == -1) continue;
                        float x = e * (vs.x * 0.5f - bw * 0.25f);
                        Child(visual, vs, BoxMesh, e < 0 ? blockB : blockC, new Vector3(x, cy, R(rng, -0.02f, 0.02f)), new Vector3(0f, R(rng, -4f, 4f), 0f), new Vector3(bw * 0.49f, bh * 0.95f, bd * 0.98f)).name = "Block";
                    }
                }
            }
            // 缺角端墙脚散落碎石（3 块，贴地半埋）
            for (int k = 0; k < 3; k++)
            {
                float sx = R(rng, 0.16f, 0.26f), sy = R(rng, 0.10f, 0.17f), sz = R(rng, 0.14f, 0.22f);
                float x = -vs.x * 0.5f + R(rng, 0.02f, 0.55f);
                float z = (k == 1 ? -1f : 1f) * (vs.z * 0.5f + R(rng, 0.12f, 0.26f));
                var g = Child(visual, vs, BoxMesh, k == 0 ? blockC : rubble, new Vector3(x, gy + sy * 0.45f, z), new Vector3(R(rng, -12f, 12f), R(rng, 0f, 360f), R(rng, -12f, 12f)), new Vector3(sx, sy, sz));
                g.name = "Rubble";
            }
            // 墙脚草丛（3 丛，贴地不投影）
            for (int k = 0; k < 3; k++)
            {
                float side = (k % 2 == 0) ? 1f : -1f;
                float x = k == 0 ? -vs.x * 0.5f + 0.22f : R(rng, -vs.x * 0.42f, vs.x * 0.42f);
                float z = side * (vs.z * 0.5f + R(rng, 0.04f, 0.14f));
                AddTuft(visual, vs, new Vector3(x, gy + 0.01f, z), R(rng, 0.34f, 0.48f), R(rng, 0.15f, 0.24f), rng);
            }
        }

        private static void BuildTrench(GameObject visual, Vector3 vs, System.Random rng)
        {
            // vs = (3.2, 1.0, 1.2)：土垒 + 正面(+z，防守方一侧)木板护壁
            float gy = -vs.y * 0.5f;
            float cw = 0.82f, ch = 0.44f, cd = vs.z * 0.82f;
            // 底层 4 块 + 上层 3 块（收拢成土堤断面）
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * cw;
                Child(visual, vs, PillowMesh, (i % 2 == 0) ? dirtA : dirtB, new Vector3(x, ch * 0.45f - vs.y * 0.5f, -0.06f), new Vector3(0f, R(rng, -6f, 6f), R(rng, -3f, 3f)), new Vector3(cw * 1.04f, ch * 0.95f, cd)).name = "Clod";
            }
            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1f) * cw * 0.92f;
                Child(visual, vs, PillowMesh, (i % 2 == 0) ? dirtB : dirtA, new Vector3(x, ch * 1.32f - vs.y * 0.5f, -0.08f), new Vector3(0f, R(rng, -8f, 8f), R(rng, -4f, 4f)), new Vector3(cw * 0.98f, ch * 0.85f, cd * 0.86f)).name = "Clod";
            }
            // 木板护壁：5 块竖板 + 上沿横梁（贴在 +z 面，最高 0.92 m < 1.0 m）
            float zf = vs.z * 0.5f - 0.02f;
            for (int i = 0; i < 5; i++)
            {
                float x = (i - 2f) * 0.50f;
                Child(visual, vs, BoxMesh, wood, new Vector3(x, 0.02f - vs.y * 0.5f + 0.44f, zf), new Vector3(R(rng, -2f, 2f), R(rng, -2.5f, 2.5f), R(rng, -1.5f, 1.5f)), new Vector3(0.46f, 0.84f, 0.06f)).name = "Plank";
            }
            Child(visual, vs, BoxMesh, wood, new Vector3(0f, vs.y * 0.5f - 0.10f, zf), new Vector3(0f, 0f, 0f), new Vector3(vs.x * 0.94f, 0.08f, 0.07f)).name = "Rail";
            // 第十一轮：土垒背侧两丛贴地草
            AddTuft(visual, vs, new Vector3(-vs.x * 0.36f, gy + 0.01f, -vs.z * 0.5f - 0.06f), R(rng, 0.36f, 0.5f), R(rng, 0.16f, 0.26f), rng);
            AddTuft(visual, vs, new Vector3(vs.x * 0.30f, gy + 0.01f, -vs.z * 0.5f - 0.02f), R(rng, 0.36f, 0.5f), R(rng, 0.16f, 0.26f), rng);
        }
    }
}