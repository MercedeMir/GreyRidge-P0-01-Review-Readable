using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreyRidge.P1
{
    /// <summary>
    /// GR-DEV-01 ROUND 6 G轨：V14 R5.3 定向结构精修（运行时叠加层；不修改 prefab / FBX / LOD 阈值 / 既有 R53_R5Detail）。
    /// 针对 R5.3 仍偏盒状的轮廓问题，在避开 R5.3 既有细节（-X 披屋、+X 桁架管廊、-Z 装卸雨棚、+Z 管汇冷却罐）的前提下，
    /// 追加新的造型结构：屋脊锯齿天窗排（采光玻璃 + 钢框 + 斜面屋面，坐在屋面上）、屋脊两端排气筒、
    /// 正面左侧扶壁墩 + 重型门式雨棚入口、左后角悬挑吊车梁与吊钩、右后墙外挂钢爬梯。
    /// 全部使用 R6 深色工业材质（混凝土/钢/深钢/深色屋面/深玻璃），与 R5.3 蓝灰钢构协调，不新建资产文件、不参与玩法。
    /// </summary>
    public static class P1R6R53Refine
    {
        private const int GConcrete = 0, GSteel = 1, GDark = 2, GRoof = 3, GGlass = 4;

        private static Material darkMatCache;
        private static Material roofMatCache;

        private static Material NewLit(string name, Color color, float smoothness, float metallic, string baseTex, float tiling)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            Material m = new Material(sh);
            m.name = name;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            m.color = color;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (!string.IsNullOrEmpty(baseTex))
            {
                Texture2D t = Resources.Load<Texture2D>("P1Battlefield/" + baseTex);
                if (t != null && m.HasProperty("_BaseMap"))
                {
                    m.SetTexture("_BaseMap", t);
                    m.SetTextureScale("_BaseMap", new Vector2(tiling, tiling));
                }
                Texture2D n = Resources.Load<Texture2D>("P1Battlefield/" + baseTex.Replace("_Base", "_Normal"));
                if (n != null && m.HasProperty("_BumpMap"))
                {
                    m.SetTexture("_BumpMap", n);
                    m.EnableKeyword("_NORMALMAP");
                    m.SetFloat("_BumpScale", 0.9f);
                }
            }
            return m;
        }

        public static void Attach(Transform modelRoot)
        {
            if (modelRoot == null) return;
            if (modelRoot.Find("R63_R6Structure") != null) return;

            Material[] mats = new Material[5];
            mats[GConcrete] = NewLit("R63_Concrete", new Color(0.50f, 0.50f, 0.48f), 0.12f, 0f, "Tex_R6_Plaster_Base", 1.4f);
            mats[GSteel] = NewLit("R63_Steel", new Color(0.23f, 0.25f, 0.26f), 0.38f, 0.55f, null, 1f);
            mats[GDark] = NewLit("R63_DarkSteel", new Color(0.075f, 0.085f, 0.095f), 0.26f, 0.25f, null, 1f);
            if (roofMatCache == null) roofMatCache = NewLit("R63_RoofDark", new Color(0.21f, 0.22f, 0.23f), 0.30f, 0.30f, null, 1f);
            mats[GRoof] = roofMatCache;
            if (darkMatCache == null) darkMatCache = NewLit("R63_Glass", new Color(0.030f, 0.044f, 0.056f), 0.86f, 0.0f, null, 1f);
            mats[GGlass] = darkMatCache;

            P1Round6Art.Kit kc = new P1Round6Art.Kit(), ks = new P1Round6Art.Kit(), kd = new P1Round6Art.Kit(), kr = new P1Round6Art.Kit(), kg = new P1Round6Art.Kit();
            Quaternion I = Quaternion.identity;
            Color w = Color.white;

            // ---------- 1) 正面（-Z）左侧：2 个扶壁墩 + 重型门式雨棚入口（避开 R5 雨棚 x≥1.15 与左侧披屋） ----------
            float[] px = { -3.55f, -2.70f };
            for (int i = 0; i < px.Length; i++)
            {
                float x = px[i];
                kc.Box(new Vector3(x, 0.22f, -2.66f), new Vector3(0.52f, 0.44f, 0.62f), I, w, 1.3f);           // footing
                kc.Box(new Vector3(x, 1.78f, -2.62f), new Vector3(0.30f, 2.70f, 0.46f), I, w, 1.3f);          // pier
                kc.Box(new Vector3(x, 2.10f, -2.86f), new Vector3(0.36f, 1.25f, 0.12f), Quaternion.Euler(-14f, 0f, 0f), w, 1.3f); // sloped haunch
                kc.Box(new Vector3(x, 3.20f, -2.60f), new Vector3(0.42f, 0.16f, 0.58f), I, w, 1.3f);          // cap
                kd.Box(new Vector3(x, 3.32f, -2.60f), new Vector3(0.20f, 0.06f, 0.40f), I, w, 1.3f);
                ks.Box(new Vector3(x, 2.78f, -2.90f), new Vector3(0.06f, 0.06f, 0.52f), I, w, 1f);            // tie anchor
            }
            // 门式雨棚入口 x[-1.85,-0.05], 外沿 z=-3.02
            float gx0 = -1.88f, gx1 = -0.02f, gcx = (gx0 + gx1) * 0.5f, gz = -2.94f;
            for (int s = 0; s < 2; s++)
            {
                float x = s == 0 ? gx0 : gx1;
                kc.Box(new Vector3(x, 1.62f, gz), new Vector3(0.28f, 3.16f, 0.34f), I, w, 1.3f);
                kc.Box(new Vector3(x, 0.16f, gz), new Vector3(0.46f, 0.32f, 0.52f), I, w, 1.3f);
                kd.Box(new Vector3(x, 3.04f, gz + 0.20f), new Vector3(0.055f, 0.92f, 0.055f), Quaternion.Euler(-48f, 0f, 0f), w, 1f);
            }
            kc.Box(new Vector3(gcx, 3.30f, gz), new Vector3(gx1 - gx0 + 0.62f, 0.32f, 0.42f), I, w, 1.3f);
            kr.Box(new Vector3(gcx, 3.58f, gz - 0.40f), new Vector3(gx1 - gx0 + 0.80f, 0.085f, 1.34f), Quaternion.Euler(8f, 0f, 0f), w, 1.1f);
            kd.Box(new Vector3(gcx, 3.635f, gz - 0.40f), new Vector3(gx1 - gx0 + 0.86f, 0.035f, 0.07f), Quaternion.Euler(8f, 0f, 0f), w, 1f);
            // 钢门 + 门框（贴在既有入口凹龛外侧）
            kd.Box(new Vector3(gcx, 1.18f, -2.555f), new Vector3(1.38f, 2.18f, 0.07f), I, w, 1f);
            ks.Box(new Vector3(gcx, 1.18f, -2.60f), new Vector3(1.16f, 2.02f, 0.035f), I, w, 1f);
            kd.Box(new Vector3(gcx, 1.18f, -2.625f), new Vector3(0.025f, 1.95f, 0.02f), I, w, 1f);
            ks.Box(new Vector3(gcx + 0.40f, 1.10f, -2.66f), new Vector3(0.035f, 0.18f, 0.05f), I, w, 1f);
            kc.Box(new Vector3(gcx, 0.10f, gz - 0.18f), new Vector3(gx1 - gx0 + 0.7f, 0.22f, 1.05f), I, w, 1.3f);

            // ---------- 2) 屋脊锯齿天窗排（4 齿，坐在屋面 z∈[-0.72,0.72]，y 4.33→5.30） ----------
            float[] tx = { -2.40f, -1.20f, 0.00f, 1.20f, 2.40f };
            float yb = 4.33f, yt = 5.30f, hz = 0.70f;
            for (int i = 0; i < tx.Length - 1; i++)
            {
                float x0 = tx[i], x1 = tx[i + 1];
                // 垂直采光玻璃（朝 -X）
                kg.Box(new Vector3(x0 + 0.035f, (yb + yt) * 0.5f + 0.01f, 0f), new Vector3(0.035f, yt - yb - 0.16f, hz * 2f - 0.12f), I, w, 1f);
                // 钢框：竖梃 3 根 + 上下横梁
                kd.Box(new Vector3(x0 + 0.015f, (yb + yt) * 0.5f, -hz + 0.05f), new Vector3(0.07f, yt - yb, 0.07f), I, w, 1f);
                kd.Box(new Vector3(x0 + 0.015f, (yb + yt) * 0.5f, 0f), new Vector3(0.07f, yt - yb, 0.055f), I, w, 1f);
                kd.Box(new Vector3(x0 + 0.015f, (yb + yt) * 0.5f, hz - 0.05f), new Vector3(0.07f, yt - yb, 0.07f), I, w, 1f);
                kd.Box(new Vector3(x0 + 0.015f, yt - 0.035f, 0f), new Vector3(0.09f, 0.07f, hz * 2f + 0.04f), I, w, 1f);
                kd.Box(new Vector3(x0 + 0.015f, yb + 0.05f, 0f), new Vector3(0.09f, 0.08f, hz * 2f + 0.04f), I, w, 1f);
                // 斜面屋面从 (x0, yt) 下斜到 (x1, yb)
                Vector3 a = new Vector3(x0 + 0.06f, yt + 0.015f, 0f), b = new Vector3(x1 + 0.045f, yb - 0.015f, 0f);
                Vector3 d = b - a;
                Quaternion rq = Quaternion.FromToRotation(Vector3.right, d.normalized);
                kr.Box((a + b) * 0.5f, new Vector3(d.magnitude + 0.10f, 0.07f, hz * 2f + 0.06f), rq, w, 1.1f);
                ks.Box((a + b) * 0.5f + new Vector3(0f, 0.045f, 0f), new Vector3(d.magnitude + 0.06f, 0.035f, 0.08f), rq, w, 1f);
                // 两端封板（深色薄钢）
                kd.Box(new Vector3((x0 + x1) * 0.5f + 0.03f, (yb + yt) * 0.5f + 0.02f, hz), new Vector3(0.55f, 0.52f, 0.045f), Quaternion.Euler(0f, 0f, -18f), w, 1f);
                kd.Box(new Vector3((x0 + x1) * 0.5f + 0.03f, (yb + yt) * 0.5f + 0.02f, -hz), new Vector3(0.55f, 0.52f, 0.045f), Quaternion.Euler(0f, 0f, -18f), w, 1f);
            }
            kd.Box(new Vector3(0f, 4.30f, hz + 0.08f), new Vector3(5.12f, 0.075f, 0.09f), I, w, 1f);
            kd.Box(new Vector3(0f, 4.30f, -hz - 0.08f), new Vector3(5.12f, 0.075f, 0.09f), I, w, 1f);

            // ---------- 3) 屋脊两端排气筒（2 高 + 1 矮），坐在屋面上，锥形防雨帽 ----------
            Vector3[] st = { new Vector3(-3.15f, 4.36f, 0.30f), new Vector3(3.15f, 4.36f, 0.25f), new Vector3(2.95f, 4.18f, 0.95f) };
            float[] sh = { 1.95f, 1.45f, 0.90f };
            for (int i = 0; i < st.Length; i++)
            {
                Vector3 b = st[i]; float h = sh[i];
                ks.Cylinder(b, b + Vector3.up * h, 0.155f, 0.14f, 10, w, 1f, false);
                kd.Cylinder(b + Vector3.up * 0.10f, b + Vector3.up * 0.32f, 0.21f, 0.21f, 10, w, 1f, true);
                ks.Cylinder(b + Vector3.up * (h + 0.05f), b + Vector3.up * (h + 0.24f), 0.28f, 0.05f, 10, w, 1f, true);
                kd.Cylinder(b + Vector3.up * (h * 0.72f), b + Vector3.up * (h * 0.79f), 0.162f, 0.158f, 10, w, 1f, false);
                for (int s = 0; s < 3; s++)
                {
                    float ang = s * 120f * Mathf.Deg2Rad;
                    Vector3 o = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * 0.15f;
                    kd.Box(b + Vector3.up * (h + 0.04f) + o, new Vector3(0.03f, 0.14f, 0.03f), I, w, 1f);
                }
            }

            // ---------- 4) 左后角悬挑吊车梁 + 拉杆 + 吊钩（x -4.0→-6.0, z=2.15，避开披屋 z≤1.30 与背墙管汇） ----------
            float hz2 = 2.10f;
            ks.Box(new Vector3(-5.00f, 3.52f, hz2), new Vector3(2.05f, 0.20f, 0.14f), I, w, 1f);        // I 型吊梁腹板
            kd.Box(new Vector3(-5.00f, 3.62f, hz2), new Vector3(2.05f, 0.035f, 0.20f), I, w, 1f);        // 上翼缘
            kd.Box(new Vector3(-5.00f, 3.42f, hz2), new Vector3(2.05f, 0.035f, 0.20f), I, w, 1f);        // 下翼缘
            kc.Box(new Vector3(-4.09f, 3.52f, hz2), new Vector3(0.16f, 0.56f, 0.36f), I, w, 1.3f);        // 靠墙牛腿
            ks.Cylinder(new Vector3(-4.03f, 4.26f, hz2), new Vector3(-5.86f, 3.66f, hz2), 0.035f, 0.035f, 6, w, 1f, true); // 斜拉杆
            kc.Box(new Vector3(-4.05f, 4.28f, hz2), new Vector3(0.14f, 0.22f, 0.28f), I, w, 1.3f);
            // 电动葫芦 + 吊链 + 吊钩
            ks.Box(new Vector3(-5.35f, 3.34f, hz2), new Vector3(0.34f, 0.22f, 0.26f), I, w, 1f);
            kd.Cylinder(new Vector3(-5.35f, 3.24f, hz2), new Vector3(-5.35f, 1.95f, hz2), 0.018f, 0.018f, 5, w, 1f, false);
            ks.Box(new Vector3(-5.35f, 1.84f, hz2), new Vector3(0.16f, 0.24f, 0.12f), I, w, 1f);
            kd.Box(new Vector3(-5.35f, 1.62f, hz2), new Vector3(0.05f, 0.22f, 0.12f), I, w, 1f);
            kd.Box(new Vector3(-5.24f, 1.55f, hz2), new Vector3(0.18f, 0.05f, 0.10f), I, w, 1f);
            // 电缆卷筒与张紧线
            kc.Box(new Vector3(-4.28f, 3.20f, hz2 + 0.28f), new Vector3(0.30f, 0.34f, 0.22f), I, w, 1.3f);
            kd.Cylinder(new Vector3(-4.18f, 3.14f, hz2 + 0.28f), new Vector3(-5.20f, 3.26f, hz2 + 0.28f), 0.022f, 0.022f, 5, w, 1f, false);

            // ---------- 5) 右后墙外挂钢爬梯（x=4.10, z=2.30，避开 +X 桁架 z≤1.95 与背墙冷却罐） ----------
            float lx = 4.10f, lz = 2.32f;
            for (int r = -1; r <= 1; r += 2)
            {
                kd.Box(new Vector3(lx, 2.34f, lz + r * 0.20f), new Vector3(0.055f, 4.36f, 0.055f), I, w, 1f);
            }
            for (int i = 0; i < 12; i++)
            {
                float y = 0.38f + i * 0.35f;
                ks.Box(new Vector3(lx + 0.025f, y, lz), new Vector3(0.035f, 0.035f, 0.44f), I, w, 1f);
            }
            // 墙面支撑 + 安全护笼立杆与 3 道弧箍（简化为折线三边）
            for (int i = 0; i < 3; i++)
            {
                float y = 1.1f + i * 1.35f;
                kd.Box(new Vector3(4.045f, y, lz - 0.20f), new Vector3(0.05f, 0.05f, 0.10f), I, w, 1f);
                kd.Box(new Vector3(4.045f, y, lz + 0.20f), new Vector3(0.05f, 0.05f, 0.10f), I, w, 1f);
            }
            for (int r = -1; r <= 1; r += 2)
            {
                kd.Box(new Vector3(4.38f, 2.28f, lz + r * 0.24f), new Vector3(0.045f, 2.55f, 0.045f), I, w, 1f);
            }
            for (int i = 0; i < 4; i++)
            {
                float y = 1.05f + i * 0.72f;
                kd.Box(new Vector3(4.16f, y, lz - 0.24f), new Vector3(0.055f, 0.04f, 0.52f), I, w, 1f);
                kd.Box(new Vector3(4.375f, y, lz), new Vector3(0.045f, 0.04f, 0.50f), I, w, 1f);
                kd.Box(new Vector3(4.24f, y, lz - 0.24f), new Vector3(0.30f, 0.04f, 0.045f), I, w, 1f);
                kd.Box(new Vector3(4.24f, y, lz + 0.24f), new Vector3(0.30f, 0.04f, 0.045f), I, w, 1f);
            }

            Transform root = new GameObject("R63_R6Structure").transform;
            root.SetParent(modelRoot, false);
            root.localPosition = Vector3.zero; root.localRotation = Quaternion.identity; root.localScale = Vector3.one;
            P1Round6Art.Kit[] kits = { kc, ks, kd, kr, kg };
            string[] keys = { "Concrete", "Steel", "DarkSteel", "RoofDark", "Glass" };
            int tris = 0;
            for (int i = 0; i < keys.Length; i++)
            {
                P1Round6Art.Kit k = kits[i];
                if (k.v.Count == 0) continue;
                GameObject go = new GameObject("R63_" + keys[i]);
                go.transform.SetParent(root, false);
                MeshFilter mf = go.AddComponent<MeshFilter>();
                mf.sharedMesh = k.ToMesh("R63_" + keys[i]);
                MeshRenderer mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mats[i];
                mr.shadowCastingMode = ShadowCastingMode.On;
                mr.receiveShadows = true;
                tris += k.tri.Count / 3;
            }
            Debug.Log("[R63_R6Structure] attached groups=" + keys.Length + " tris=" + tris + " layout=ridge_sawtooth+stacks+front_buttress_portal+hoist+ladder");
        }
    }
}