using System.Collections.Generic;
using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// GR-DEV-01 ROUND 5 E轨：V14 R5.3 定向收口（运行时结构细节层）。
    /// 保留 ArmorFactory_R5_3.prefab（含 R5.2 FBX/LOD0-2 与阈值 0.14/0.065/0.01）不覆盖；
    /// 实例化后在其 modelRoot 下追加一个合并静态网格，只复用该实例已有的 R5.3 材质槽：
    ///   - 左侧（-X）浅进深披屋/工具间：斜屋面 + 立柱 + 斜撑 + 半高混凝土墙 + 木百叶
    ///   - 右侧（+X）外露钢桁架与管廊：立柱、横梁、X 斜撑、竖向管束、配电柜与线管
    ///   - 正面（-Z）装卸口悬挑雨棚桁架：斜屋面板、立柱、斜撑、腹杆、双灯
    ///   - 背面（+Z）管汇、法兰、卧式冷却罐与钢托架、检修踏步
    ///   - 屋脊通风天窗/脊帽/双排气帽 + 局部不同材质屋面补板
    ///   - 腰线束带与边柱线脚，打破盒状立面重复；另叠加一层更宽更软的接地 AO 裙边
    /// 纯视觉表现层，无碰撞体，不影响寻路/建造放置/占地规则。
    /// </summary>
    public static class P1R53R5Detail
    {
        private const int MatBody = 0, MatConcrete = 1, MatMetal = 2, MatDark = 3, MatGalv = 4, MatRoof = 5, MatWood = 6;

        private sealed class Batch
        {
            public readonly List<Vector3>[] V = new List<Vector3>[7];
            public readonly List<Vector3>[] N = new List<Vector3>[7];
            public readonly List<int>[] T = new List<int>[7];

            public Batch()
            {
                for (int i = 0; i < 7; i++)
                {
                    V[i] = new List<Vector3>();
                    N[i] = new List<Vector3>();
                    T[i] = new List<int>();
                }
            }

            public void Quad(int mat, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n)
            {
                var v = V[mat]; var nn = N[mat]; var t = T[mat];
                int i0 = v.Count;
                v.Add(a); v.Add(b); v.Add(c); v.Add(d);
                nn.Add(n); nn.Add(n); nn.Add(n); nn.Add(n);
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2);
                t.Add(i0); t.Add(i0 + 2); t.Add(i0 + 3);
            }

            public void Box(int mat, Vector3 c, Vector3 size, Quaternion rot)
            {
                Vector3 u = rot * Vector3.right * (size.x * 0.5f);
                Vector3 v = rot * Vector3.up * (size.y * 0.5f);
                Vector3 w = rot * Vector3.forward * (size.z * 0.5f);
                // +X
                Face(mat, c + u, v, w, -v, -w);
                Face(mat, c - u, w, v, -w, -v);
                Face(mat, c + v, w, u, -w, -u);
                Face(mat, c - v, u, w, -u, -w);
                Face(mat, c + w, u, v, -u, -v);
                Face(mat, c - w, v, u, -v, -u);
            }

            private void Face(int mat, Vector3 org, Vector3 u, Vector3 v, Vector3 du, Vector3 dv)
            {
                Vector3 a = org - u - v, b = org + u - v, cc = org + u + v, d = org - u + v;
                Vector3 n = Vector3.Cross(du.normalized, dv.normalized).normalized;
                Quad(mat, a, b, cc, d, n);
            }

            public void Cyl(int mat, Vector3 baseCenter, float radius, float height, Quaternion rot, int sides = 8)
            {
                Vector3 up = rot * Vector3.up * height;
                int i0 = V[mat].Count;
                for (int i = 0; i < sides; i++)
                {
                    Vector3 r = rot * Quaternion.Euler(0, i * 360f / sides, 0) * Vector3.forward * radius;
                    Vector3 p = baseCenter + r;
                    V[mat].Add(p); V[mat].Add(p + up);
                    Vector3 n = r.normalized;
                    N[mat].Add(n); N[mat].Add(n);
                }
                for (int i = 0; i < sides; i++)
                {
                    int a = i0 + i * 2, b = i0 + ((i + 1) % sides) * 2;
                    Vector3 top = rot * Vector3.up;
                    Vector3 p0 = baseCenter + rot * Quaternion.Euler(0, i * 360f / sides, 0) * Vector3.forward * radius;
                    Vector3 p1 = baseCenter + rot * Quaternion.Euler(0, (i + 1) * 360f / sides, 0) * Vector3.forward * radius;
                    if (Vector3.Cross(p1 - p0, top).sqrMagnitude > 0f && Vector3.Dot(Vector3.Cross(p1 - p0, top), (p0 + p1) * 0.5f - baseCenter - top * 0.5f) > 0f)
                    {
                        T[mat].Add(a); T[mat].Add(b); T[mat].Add(b + 1);
                        T[mat].Add(a); T[mat].Add(b + 1); T[mat].Add(a + 1);
                    }
                    else
                    {
                        T[mat].Add(a); T[mat].Add(b + 1); T[mat].Add(b);
                        T[mat].Add(a); T[mat].Add(a + 1); T[mat].Add(b + 1);
                    }
                }
                Vector3 nTop = (rot * Vector3.up).normalized;
                Vector3 nBot = -nTop;
                for (int i = 0; i < sides; i++)
                {
                    Vector3 p0 = baseCenter + rot * Quaternion.Euler(0, i * 360f / sides, 0) * Vector3.forward * radius;
                    Vector3 p1 = baseCenter + rot * Quaternion.Euler(0, (i + 1) * 360f / sides, 0) * Vector3.forward * radius;
                    int t0 = V[mat].Count;
                    V[mat].Add(baseCenter + up); V[mat].Add(p0 + up); V[mat].Add(p1 + up);
                    N[mat].Add(nTop); N[mat].Add(nTop); N[mat].Add(nTop);
                    T[mat].Add(t0); T[mat].Add(t0 + 1); T[mat].Add(t0 + 2);
                    int b0 = V[mat].Count;
                    V[mat].Add(baseCenter); V[mat].Add(p1); V[mat].Add(p0);
                    N[mat].Add(nBot); N[mat].Add(nBot); N[mat].Add(nBot);
                    T[mat].Add(b0); T[mat].Add(b0 + 1); T[mat].Add(b0 + 2);
                }
            }
        }

        public static void Attach(Transform modelRoot, GameObject binst)
        {
            if (modelRoot == null || binst == null) return;
            if (modelRoot.Find("R53_R5Detail") != null) return;

            // 从实例化 prefab 的材质槽解析同阵营材质（不新建材质资源，不改 prefab）。
            Material[] src = null;
            var rends = binst.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < rends.Length; i++)
            {
                if (rends[i].sharedMaterials != null && rends[i].sharedMaterials.Length > 0) { src = rends[i].sharedMaterials; break; }
            }
            Material[] mats = new Material[7];
            for (int k = 0; k < 7; k++) mats[k] = src != null && src.Length > 0 ? src[0] : null;
            if (src != null)
            {
                Material body = null, conc = null, metal = null, dark = null, galv = null, roof = null, wood = null;
                for (int i = 0; i < src.Length; i++)
                {
                    Material m = src[i]; if (m == null) continue;
                    string n = m.name;
                    if (n.Contains("Body")) body = body ?? m;
                    else if (n.Contains("Concrete")) conc = conc ?? m;
                    else if (n.Contains("Metal")) metal = metal ?? m;
                    else if (n.Contains("Roof")) roof = roof ?? m;
                    else if (n.Contains("Galv")) galv = galv ?? m;
                    else if (n.Contains("Wood")) wood = wood ?? m;
                    else if (n.Contains("Dark")) dark = dark ?? m;
                }
                mats[MatBody] = body ?? src[0];
                mats[MatConcrete] = conc ?? mats[MatBody];
                mats[MatMetal] = metal ?? mats[MatBody];
                mats[MatDark] = dark ?? mats[MatBody];
                mats[MatGalv] = galv ?? mats[MatMetal];
                mats[MatRoof] = roof ?? mats[MatMetal];
                mats[MatWood] = wood ?? mats[MatBody];
            }

            var b = new Batch();
            Quaternion I = Quaternion.identity;

            // ---------- 体量与线脚：腰线束带 + 侧墙壁柱（打破大片平板） ----------
            // 腰线（y=3.18）
            b.Box(MatDark, new Vector3(0f, 3.20f, -2.525f), new Vector3(8.02f, 0.075f, 0.09f), I);
            b.Box(MatDark, new Vector3(0f, 3.20f, 2.525f), new Vector3(8.02f, 0.075f, 0.09f), I);
            b.Box(MatDark, new Vector3(4.025f, 3.20f, 0f), new Vector3(0.09f, 0.075f, 4.98f), I);
            b.Box(MatDark, new Vector3(-4.025f, 3.20f, 0f), new Vector3(0.09f, 0.075f, 4.98f), I);
            b.Box(MatGalv, new Vector3(0f, 3.27f, -2.535f), new Vector3(8.05f, 0.028f, 0.07f), I);
            b.Box(MatGalv, new Vector3(4.035f, 3.27f, 0f), new Vector3(0.07f, 0.028f, 4.98f), I);
            b.Box(MatGalv, new Vector3(-4.035f, 3.27f, 0f), new Vector3(0.07f, 0.028f, 4.98f), I);
            // 侧墙竖向壁柱（前/侧/后共 6 根）
            float[] pilZ = { -1.45f, 1.55f };
            for (int i = 0; i < pilZ.Length; i++)
            {
                b.Box(MatBody, new Vector3(4.055f, 2.12f, pilZ[i]), new Vector3(0.11f, 3.35f, 0.24f), I);
                b.Box(MatMetal, new Vector3(4.085f, 2.12f, pilZ[i]), new Vector3(0.055f, 3.30f, 0.10f), I);
                b.Box(MatBody, new Vector3(-4.055f, 2.12f, pilZ[i]), new Vector3(0.11f, 3.35f, 0.24f), I);
                b.Box(MatMetal, new Vector3(-4.085f, 2.12f, pilZ[i]), new Vector3(0.055f, 3.30f, 0.10f), I);
            }
            float[] pilX = { -2.65f, 0.55f, 3.15f };
            for (int i = 0; i < pilX.Length; i++)
            {
                b.Box(MatMetal, new Vector3(pilX[i], 2.12f, 2.545f), new Vector3(0.16f, 3.35f, 0.07f), I);
                b.Box(MatBody, new Vector3(pilX[i], 2.12f, -2.545f), new Vector3(0.16f, 3.35f, 0.07f), I);
            }

            // ---------- 左侧（-X）浅进深披屋/工具间 ----------
            // 斜屋面：靠墙高、外侧低
            float xWall = -4.01f, xOut = -4.66f, zA = -1.78f, zB = 1.30f;
            float yWall = 2.86f, yOut = 2.20f;
            float lenX = Mathf.Sqrt((xWall - xOut) * (xWall - xOut) + (yWall - yOut) * (yWall - yOut));
            float tiltZ = Mathf.Atan2(yWall - yOut, xWall - xOut) * Mathf.Rad2Deg; // +X 端抬高
            Quaternion roofRot = Quaternion.Euler(0f, 0f, tiltZ);
            Vector3 roofC = new Vector3((xWall + xOut) * 0.5f - 0.04f, (yWall + yOut) * 0.5f, (zA + zB) * 0.5f);
            b.Box(MatRoof, roofC, new Vector3(lenX + 0.16f, 0.055f, zB - zA + 0.18f), roofRot);
            // 屋面压条
            for (int i = 0; i < 4; i++)
            {
                float z = Mathf.Lerp(zA + 0.12f, zB - 0.12f, i / 3f);
                b.Box(MatDark, roofC + new Vector3(-0.03f, 0.045f, z - roofC.z), new Vector3(0.85f, 0.035f, 0.055f), roofRot);
            }
            // 立柱与斜撑
            for (int i = 0; i < 3; i++)
            {
                float z = Mathf.Lerp(zA + 0.10f, zB - 0.10f, i / 2f);
                b.Box(MatMetal, new Vector3(xOut + 0.02f, 1.10f, z), new Vector3(0.09f, 2.16f, 0.09f), I);
                b.Box(MatDark, new Vector3(xOut + 0.02f, 0.09f, z), new Vector3(0.18f, 0.14f, 0.18f), I);
            }
            // 斜撑（X 跨度）
            for (int i = 0; i < 2; i++)
            {
                float z = i == 0 ? zA + 0.14f : zB - 0.14f;
                b.Box(MatMetal, new Vector3(-4.26f, 2.58f, z), new Vector3(0.065f, 0.85f, 0.065f), Quaternion.Euler(0f, 0f, 50f));
            }
            // 下部混凝土矮墙
            b.Box(MatConcrete, new Vector3(xOut - 0.01f, 0.50f, (zA + zB) * 0.5f), new Vector3(0.11f, 0.92f, zB - zA - 0.08f), I);
            b.Box(MatConcrete, new Vector3(xOut - 0.01f, 0.97f, (zA + zB) * 0.5f), new Vector3(0.14f, 0.06f, zB - zA - 0.04f), I);
            // 上部木百叶两段（中间留通风/检修口）
            b.Box(MatWood, new Vector3(xOut + 0.03f, 1.72f, -1.08f), new Vector3(0.055f, 1.02f, 1.05f), I);
            b.Box(MatWood, new Vector3(xOut + 0.03f, 1.72f, 0.92f), new Vector3(0.055f, 1.02f, 0.62f), I);
            for (int i = 0; i < 4; i++)
            {
                b.Box(MatDark, new Vector3(xOut + 0.065f, 1.38f + i * 0.22f, -1.08f), new Vector3(0.035f, 0.04f, 1.0f), I);
                b.Box(MatDark, new Vector3(xOut + 0.065f, 1.38f + i * 0.22f, 0.92f), new Vector3(0.035f, 0.04f, 0.57f), I);
            }
            // 开口处内的深色百叶与设备箱
            b.Box(MatDark, new Vector3(xOut + 0.04f, 1.55f, -0.05f), new Vector3(0.08f, 0.92f, 0.98f), I);
            for (int i = 0; i < 5; i++) b.Box(MatGalv, new Vector3(xOut + 0.08f, 1.21f + i * 0.16f, -0.05f), new Vector3(0.03f, 0.055f, 0.86f), Quaternion.Euler(0f, 0f, -24f));
            b.Box(MatConcrete, new Vector3(xOut + 0.20f, 0.34f, 0.35f), new Vector3(0.34f, 0.52f, 0.50f), I);
            // 披屋落水管
            b.Cyl(MatGalv, new Vector3(xOut + 0.02f, 0.12f, zB - 0.06f), 0.045f, 2.05f, I);
            // 披屋屋面檐沟
            b.Box(MatDark, new Vector3(xOut - 0.06f, yOut - 0.07f, (zA + zB) * 0.5f), new Vector3(0.10f, 0.08f, zB - zA + 0.14f), I);

            // ---------- 右侧（+X）外露钢桁架与管廊 ----------
            float fx0 = 4.10f, fx1 = 4.42f;
            float[] colZ = { -1.95f, 0.0f, 1.95f };
            for (int i = 0; i < 3; i++)
            {
                b.Box(MatMetal, new Vector3(fx1, 2.28f, colZ[i]), new Vector3(0.11f, 4.32f, 0.14f), I);
                b.Box(MatDark, new Vector3(fx1 + 0.005f, 2.28f, colZ[i]), new Vector3(0.03f, 4.20f, 0.20f), I);
                // 与墙连接短梁
                b.Box(MatMetal, new Vector3(4.17f, 1.30f, colZ[i]), new Vector3(0.26f, 0.08f, 0.08f), I);
                b.Box(MatMetal, new Vector3(4.17f, 2.78f, colZ[i]), new Vector3(0.26f, 0.08f, 0.08f), I);
                b.Box(MatMetal, new Vector3(4.17f, 4.20f, colZ[i]), new Vector3(0.26f, 0.08f, 0.08f), I);
            }
            for (int i = 0; i < 3; i++)
            {
                float y = i == 0 ? 1.30f : (i == 1 ? 2.78f : 4.20f);
                b.Box(MatMetal, new Vector3(fx1, y, 0f), new Vector3(0.09f, 0.09f, 4.05f), I);
            }
            // X 斜撑（两个开间）
            float braceLen = Mathf.Sqrt(1.95f * 1.95f + 1.42f * 1.42f);
            float braceAng = Mathf.Atan2(1.42f, 1.95f) * Mathf.Rad2Deg;
            for (int bay = 0; bay < 2; bay++)
            {
                float zc = bay == 0 ? -0.975f : 0.975f;
                b.Box(MatGalv, new Vector3(fx1 - 0.035f, 2.04f, zc), new Vector3(0.045f, braceLen, 0.045f), Quaternion.Euler(braceAng, 0f, 0f));
                b.Box(MatGalv, new Vector3(fx1 + 0.035f, 2.04f, zc), new Vector3(0.045f, braceLen, 0.045f), Quaternion.Euler(-braceAng, 0f, 0f));
            }
            // 竖向管束 + 抱箍
            float[] pipeZ = { -0.85f, -0.55f, -0.25f };
            for (int i = 0; i < pipeZ.Length; i++)
            {
                float r = i == 1 ? 0.095f : 0.07f;
                b.Cyl(MatMetal, new Vector3(4.20f, 0.18f, pipeZ[i]), r, 4.55f, I);
                for (int y = 0; y < 4; y++)
                    b.Box(MatDark, new Vector3(4.17f, 0.85f + y * 1.08f, pipeZ[i]), new Vector3(0.28f, 0.05f, r * 2f + 0.07f), I);
            }
            // 管束顶部弯头转入屋面
            b.Box(MatMetal, new Vector3(4.20f, 4.78f, -0.55f), new Vector3(0.14f, 0.14f, 0.75f), I);
            b.Cyl(MatMetal, new Vector3(4.20f, 4.70f, -0.20f), 0.09f, 0.22f, I);
            // 配电柜（贴 +X 墙）
            b.Box(MatConcrete, new Vector3(4.24f, 0.68f, 1.10f), new Vector3(0.34f, 1.12f, 0.86f), I);
            b.Box(MatMetal, new Vector3(4.42f, 0.70f, 1.10f), new Vector3(0.035f, 0.94f, 0.74f), I);
            b.Box(MatDark, new Vector3(4.44f, 0.92f, 1.10f), new Vector3(0.02f, 0.10f, 0.58f), I);
            b.Box(MatDark, new Vector3(4.44f, 0.68f, 1.10f), new Vector3(0.02f, 0.10f, 0.58f), I);
            b.Box(MatDark, new Vector3(4.24f, 1.27f, 1.10f), new Vector3(0.38f, 0.05f, 0.92f), I);
            b.Cyl(MatGalv, new Vector3(4.26f, 1.29f, 1.10f), 0.045f, 0.62f, I);
            b.Box(MatGalv, new Vector3(4.26f, 1.88f, 1.10f), new Vector3(0.08f, 0.08f, 0.38f), I);

            // ---------- 正面（-Z）装卸口钢雨棚 ----------
            float canX = 2.42f, canW = 2.55f, canZ0 = -2.50f, canZ1 = -3.36f;
            Quaternion canRot = Quaternion.Euler(-9f, 0f, 0f);
            Vector3 canC = new Vector3(canX, 3.14f, (canZ0 + canZ1) * 0.5f);
            b.Box(MatRoof, canC, new Vector3(canW, 0.06f, 0.98f), canRot);
            for (int i = 0; i < 5; i++)
            {
                float x = Mathf.Lerp(canX - canW * 0.5f + 0.10f, canX + canW * 0.5f - 0.10f, i / 4f);
                b.Box(MatDark, new Vector3(x, 3.19f, canC.z), new Vector3(0.055f, 0.04f, 1.0f), canRot);
            }
            // 外沿立柱与斜撑
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? canX - canW * 0.5f + 0.15f : canX + canW * 0.5f - 0.15f;
                b.Box(MatMetal, new Vector3(x, 1.58f, canZ1 + 0.08f), new Vector3(0.09f, 3.0f, 0.09f), I);
                b.Box(MatDark, new Vector3(x, 0.14f, canZ1 + 0.08f), new Vector3(0.16f, 0.18f, 0.16f), I);
                b.Box(MatMetal, new Vector3(x - 0.22f, 2.88f, canZ1 + 0.08f), new Vector3(0.06f, 0.86f, 0.06f), Quaternion.Euler(0f, 0f, 52f));
                b.Box(MatMetal, new Vector3(x, 3.08f, canZ1 + 0.20f), new Vector3(0.06f, 0.58f, 0.06f), Quaternion.Euler(38f, 0f, 0f));
            }
            // 前缘桁架（上下弦 + V 腹杆）
            b.Box(MatMetal, new Vector3(canX, 3.07f, canZ1 + 0.03f), new Vector3(canW - 0.12f, 0.07f, 0.07f), I);
            b.Box(MatMetal, new Vector3(canX, 2.72f, canZ1 + 0.03f), new Vector3(canW - 0.12f, 0.06f, 0.06f), I);
            int seg = 4;
            float span = canW - 0.36f;
            float webLen = Mathf.Sqrt((span / seg) * (span / seg) + 0.35f * 0.35f);
            float webAng = Mathf.Atan2(0.35f, span / seg) * Mathf.Rad2Deg;
            for (int i = 0; i < seg; i++)
            {
                float x = canX - span * 0.5f + span * (i + 0.5f) / seg;
                float ang = (i % 2 == 0) ? webAng : -webAng;
                b.Box(MatGalv, new Vector3(x, 2.895f, canZ1 + 0.03f), new Vector3(webLen, 0.035f, 0.035f), Quaternion.Euler(0f, 0f, ang));
            }
            // 雨棚下两盏工矿灯
            for (int i = 0; i < 2; i++)
            {
                float x = canX + (i == 0 ? -0.70f : 0.70f);
                b.Box(MatDark, new Vector3(x, 2.96f, canZ0 - 0.45f), new Vector3(0.08f, 0.10f, 0.08f), I);
                b.Box(MatGalv, new Vector3(x, 2.88f, canZ0 - 0.45f), new Vector3(0.30f, 0.06f, 0.16f), Quaternion.Euler(0f, 0f, 0f));
            }
            // 雨棚靠墙泛水板
            b.Box(MatDark, new Vector3(canX, 3.20f, canZ0 - 0.02f), new Vector3(canW + 0.06f, 0.10f, 0.09f), I);

            // ---------- 背面（+Z）管汇、冷却罐、踏步 ----------
            // 水平管汇两根（沿 X）
            Quaternion pipeX = Quaternion.Euler(0f, 0f, -90f);
            b.Cyl(MatMetal, new Vector3(-2.55f, 1.22f, 2.66f), 0.085f, 2.95f, pipeX);
            b.Cyl(MatMetal, new Vector3(-2.55f, 1.50f, 2.66f), 0.065f, 2.95f, pipeX);
            float[] flX = { -2.35f, -1.55f, -0.75f, 0.12f };
            for (int i = 0; i < flX.Length; i++)
            {
                b.Cyl(MatDark, new Vector3(flX[i], 1.22f, 2.66f), 0.125f, 0.07f, pipeX);
                b.Cyl(MatDark, new Vector3(flX[i], 1.50f, 2.66f), 0.105f, 0.06f, pipeX);
            }
            for (int i = 0; i < 3; i++)
            {
                float x = -2.20f + i * 1.05f;
                b.Box(MatMetal, new Vector3(x, 1.36f, 2.60f), new Vector3(0.08f, 0.62f, 0.20f), I);
                b.Box(MatDark, new Vector3(x, 1.05f, 2.58f), new Vector3(0.07f, 0.42f, 0.07f), Quaternion.Euler(-28f, 0f, 0f));
            }
            // 管汇转入地面/建筑
            b.Cyl(MatMetal, new Vector3(-2.55f, 0.10f, 2.66f), 0.085f, 1.12f, I);
            // 卧式冷却罐 + 混凝土鞍座 + 顶部接管
            float tankX = 1.55f, tankY = 0.62f, tankZ = 2.84f;
            b.Cyl(MatGalv, new Vector3(tankX - 0.65f, tankY, tankZ), 0.36f, 1.30f, pipeX, 10);
            b.Cyl(MatDark, new Vector3(tankX - 0.71f, tankY, tankZ), 0.43f, 0.08f, pipeX, 10);
            b.Cyl(MatDark, new Vector3(tankX + 0.63f, tankY, tankZ), 0.43f, 0.08f, pipeX, 10);
            b.Cyl(MatDark, new Vector3(tankX - 0.16f, tankY, tankZ), 0.39f, 0.07f, pipeX, 10);
            b.Cyl(MatDark, new Vector3(tankX + 0.14f, tankY, tankZ), 0.39f, 0.07f, pipeX, 10);
            b.Box(MatConcrete, new Vector3(tankX - 0.38f, 0.22f, tankZ), new Vector3(0.20f, 0.44f, 0.80f), I);
            b.Box(MatConcrete, new Vector3(tankX + 0.38f, 0.22f, tankZ), new Vector3(0.20f, 0.44f, 0.80f), I);
            b.Cyl(MatMetal, new Vector3(tankX + 0.20f, tankY + 0.34f, tankZ), 0.075f, 0.50f, I);
            b.Box(MatMetal, new Vector3(tankX + 0.20f, tankY + 0.86f, tankZ - 0.19f), new Vector3(0.14f, 0.14f, 0.48f), I);
            // 检修踏步（4 级钢踏步 + 斜梁）
            for (int i = 0; i < 4; i++)
            {
                float x = -3.25f + i * 0.28f;
                float y = 0.24f + i * 0.21f;
                b.Box(MatDark, new Vector3(x, y, 2.72f), new Vector3(0.30f, 0.045f, 0.78f), I);
            }
            b.Box(MatMetal, new Vector3(-2.83f, 0.62f, 2.36f), new Vector3(1.10f, 0.07f, 0.07f), Quaternion.Euler(0f, 0f, 36f));
            b.Box(MatMetal, new Vector3(-2.83f, 0.62f, 3.08f), new Vector3(1.10f, 0.07f, 0.07f), Quaternion.Euler(0f, 0f, 36f));
            // 背部管廊电缆桥架（沿墙水平）
            b.Box(MatDark, new Vector3(-0.90f, 2.35f, 2.60f), new Vector3(2.9f, 0.08f, 0.16f), I);
            b.Box(MatMetal, new Vector3(-0.90f, 2.30f, 2.60f), new Vector3(2.9f, 0.035f, 0.12f), I);

            // ---------- 屋脊通风天窗、脊帽、排气帽、屋面补板 ----------
            // 屋脊走向 X；前坡朝向 -Z
            b.Box(MatMetal, new Vector3(-0.85f, 5.15f, 0f), new Vector3(2.55f, 0.24f, 1.05f), I);
            b.Box(MatDark, new Vector3(-0.85f, 5.15f, -0.535f), new Vector3(2.25f, 0.15f, 0.03f), I);
            b.Box(MatDark, new Vector3(-0.85f, 5.15f, 0.535f), new Vector3(2.25f, 0.15f, 0.03f), I);
            for (int i = 0; i < 5; i++)
            {
                float x = Mathf.Lerp(-1.85f, 0.15f, i / 4f);
                b.Box(MatGalv, new Vector3(x, 5.15f, -0.555f), new Vector3(0.045f, 0.23f, 0.03f), I);
                b.Box(MatGalv, new Vector3(x, 5.15f, 0.555f), new Vector3(0.045f, 0.23f, 0.03f), I);
            }
            // 天窗双坡帽
            b.Box(MatRoof, new Vector3(-0.85f, 5.33f, -0.30f), new Vector3(2.80f, 0.045f, 0.72f), Quaternion.Euler(-20f, 0f, 0f));
            b.Box(MatRoof, new Vector3(-0.85f, 5.33f, 0.30f), new Vector3(2.80f, 0.045f, 0.72f), Quaternion.Euler(20f, 0f, 0f));
            b.Box(MatDark, new Vector3(-0.85f, 5.455f, 0f), new Vector3(2.86f, 0.055f, 0.10f), I);
            // 脊帽通长压条（避开天窗段分三段）
            b.Box(MatGalv, new Vector3(2.25f, 5.085f, 0f), new Vector3(2.95f, 0.055f, 0.17f), I);
            b.Box(MatGalv, new Vector3(-2.85f, 5.085f, 0f), new Vector3(1.85f, 0.055f, 0.17f), I);
            // 排气帽 x2
            float[] cowlX = { 1.90f, -2.65f };
            for (int i = 0; i < 2; i++)
            {
                float z = i == 0 ? -0.62f : 0.60f;
                float y = 4.52f;
                b.Cyl(MatGalv, new Vector3(cowlX[i], y, z), 0.15f, 0.40f, I);
                b.Cyl(MatDark, new Vector3(cowlX[i], y + 0.40f, z), 0.24f, 0.06f, Quaternion.Euler(0f, 0f, 0f));
                b.Cyl(MatDark, new Vector3(cowlX[i], y + 0.46f, z), 0.05f, 0.42f, Quaternion.Euler(180f, 0f, 0f));
            }
            // 屋面局部检修补板（不同材质明度）
            b.Box(MatGalv, new Vector3(-2.35f, 4.30f, -1.18f), new Vector3(1.30f, 0.035f, 0.62f), Quaternion.Euler(-35f, 0f, 0f));
            b.Box(MatConcrete, new Vector3(0.95f, 4.62f, -0.74f), new Vector3(0.95f, 0.035f, 0.50f), Quaternion.Euler(-35f, 0f, 0f));
            b.Box(MatGalv, new Vector3(2.40f, 4.98f, 0.74f), new Vector3(1.05f, 0.035f, 0.55f), Quaternion.Euler(35f, 0f, 0f));

            // ---------- 生成合并网格 ----------
            Mesh mesh = new Mesh { name = "R53_R5Detail" };
            var allV = new List<Vector3>();
            var allN = new List<Vector3>();
            var allT = new List<int>();
            var subMats = new List<Material>();
            var subStart = new List<int>();
            var subCount = new List<int>();
            for (int s = 0; s < 7; s++)
            {
                if (b.T[s].Count == 0) continue;
                int voff = allV.Count;
                allV.AddRange(b.V[s]);
                allN.AddRange(b.N[s]);
                subStart.Add(allT.Count);
                for (int i = 0; i < b.T[s].Count; i++) allT.Add(b.T[s][i] + voff);
                subCount.Add(b.T[s].Count);
                subMats.Add(mats[s]);
            }
            if (allV.Count == 0) return;
            mesh.SetVertices(allV);
            mesh.SetNormals(allN);
            mesh.subMeshCount = subMats.Count;
            for (int s = 0; s < subMats.Count; s++) mesh.SetTriangles(allT.GetRange(subStart[s], subCount[s]), s);
            mesh.RecalculateBounds();

            var go = new GameObject("R53_R5Detail");
            go.transform.SetParent(modelRoot, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one * 0.92f;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = subMats.ToArray();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            mr.receiveShadows = true;

            // ---------- 接触阴影自然度：原 R5.3 接触 AO 实例材质柔化 + 更宽软裙边 ----------
            Transform aoT = binst.transform.Find("R53_ContactAO");
            if (aoT != null)
            {
                var aoR = aoT.GetComponent<Renderer>();
                if (aoR != null && aoR.sharedMaterial != null)
                {
                    Material softMat = new Material(aoR.sharedMaterial);
                    softMat.name = aoR.sharedMaterial.name + "_R5Soft";
                    Color c = softMat.color;
                    c.a = 0.58f;
                    softMat.color = c;
                    aoR.material = softMat;
                    var skirt = Object.Instantiate(aoT.gameObject, aoT.parent);
                    skirt.name = "R53_ContactAO_SoftSkirt";
                    skirt.transform.localPosition = new Vector3(0f, 0.022f, 0.05f);
                    skirt.transform.localRotation = aoT.localRotation;
                    skirt.transform.localScale = new Vector3(aoT.localScale.x * 1.34f, aoT.localScale.y * 1.32f, 1f);
                    var sr = skirt.GetComponent<Renderer>();
                    if (sr != null)
                    {
                        Material skirtMat = new Material(aoR.sharedMaterial);
                        skirtMat.name = aoR.sharedMaterial.name + "_R5Skirt";
                        Color sc = skirtMat.color; sc.a = 0.34f; skirtMat.color = sc;
                        sr.material = skirtMat;
                        sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                }
            }
            Debug.Log("[R5_R53_DETAIL] attached submeshes=" + subMats.Count + " verts=" + allV.Count + " tris=" + (allT.Count / 3));
        }
    }
}