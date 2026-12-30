using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreyRidge.P1
{
    public static partial class P1GoldSampleR2
    {
        // ================================================================== HOUSE (R6 geometry reused, PBR materials + continuous tiled roof rebuilt)
        private static void BuildHouse(Transform parent)
        {
            GameObject house = P1Round6Art.BuildHouseSample(parent, HousePos, 188f);
            if (house == null) { Note("HOUSE_BUILD_FAILED"); return; }
            house.name = "R2_Gold_House";
            float dy = HeightAt(HousePos.x, HousePos.z) - P1Round6Art.GroundY(HousePos.x, HousePos.z);
            house.transform.position += new Vector3(0f, dy, 0f);

            // R6_House is a zero-transform container: its kit meshes are baked in world coordinates by BuildHouseSample.
            // Disable every legacy roof renderer whatever its exact child name, then drop our new roof on a holder
            // placed at the house footprint (previously it was accidentally built around the world origin).
            Renderer[] rs = house.GetComponentsInChildren<Renderer>(true);
            int roofDisabled = 0, restyled = 0;
            for (int i = 0; i < rs.Length; i++)
            {
                Renderer r = rs[i];
                if (r == null) continue;
                if (r.gameObject.name.IndexOf("Roof", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    r.gameObject.SetActive(false);
                    roofDisabled++;
                }
            }
            Note("HOUSE_OLD_ROOFS_DISABLED " + roofDisabled);
            for (int i = 0; i < rs.Length; i++)
            {
                Renderer r = rs[i];
                if (r == null || !r.gameObject.activeInHierarchy) continue;
                string n = r.gameObject.name;
                Material nm = null;
                if (n.EndsWith("_PlasterDamp", StringComparison.Ordinal)) nm = MatPlasterDampHouse();
                else if (n.EndsWith("_Plaster", StringComparison.Ordinal)) nm = MatPlasterHouse();
                else if (n.EndsWith("_Wood", StringComparison.Ordinal)) nm = MatWoodHouse();
                else if (n.EndsWith("_Glass", StringComparison.Ordinal)) nm = MatGlass();
                else if (n.EndsWith("_Brick", StringComparison.Ordinal)) nm = MatBrickHouse();
                else if (n.EndsWith("_Foundation", StringComparison.Ordinal)) nm = MatStoneHouse();
                else if (n.EndsWith("_Concrete", StringComparison.Ordinal)) nm = MatConcrete();
                else if (n.EndsWith("_Metal", StringComparison.Ordinal)) nm = MatMetal();
                if (nm != null)
                {
                    Material[] arr = r.sharedMaterials;
                    for (int k = 0; k < arr.Length; k++) arr[k] = nm;
                    r.sharedMaterials = arr;
                    restyled++;
                }
            }
            Note("HOUSE_RESTYLED_RENDERERS " + restyled);

            // ---- new continuous clay-tile roof planes (replace old box tiles; wooden deck/rafters remain)
            float W = 9.2f, D = 7.2f, hd = 3.6f, wallTop = 3.80f, ridgeY = 5.98f, roofOver = 0.55f, run = 4.15f, rise = 2.18f;
            float slopeLen = Mathf.Sqrt(run * run + rise * rise), pitch = Mathf.Atan2(rise, run) * Mathf.Rad2Deg, roofLen = W + 1.05f;
            GameObject roofRoot = new GameObject("R2_HouseRoof");
            roofRoot.transform.SetParent(house.transform, false);
            roofRoot.transform.position = new Vector3(HousePos.x, HeightAt(HousePos.x, HousePos.z), HousePos.z);
            roofRoot.transform.rotation = Quaternion.Euler(0f, 188f, 0f);
            P1Round6Art.Kit rk = new P1Round6Art.Kit(), rcap = new P1Round6Art.Kit();
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 mid = new Vector3(0f, (ridgeY + wallTop) * 0.5f, s * run * 0.5f);
                Quaternion q = Quaternion.Euler(s * pitch, 0f, 0f);
                rk.Box(mid + q * new Vector3(0f, 0.112f, 0f), new Vector3(roofLen, 0.072f, slopeLen + 0.02f), q, Color.white, 1.0f);
            }
            int ridgeN = Mathf.RoundToInt(roofLen / 0.42f);
            for (int i = 0; i < ridgeN; i++)
            {
                float x0 = -roofLen * 0.5f + i * (roofLen / ridgeN);
                float x1 = Mathf.Min(roofLen * 0.5f + 0.02f, x0 + (roofLen / ridgeN) * 1.07f);
                rcap.Cylinder(new Vector3(x0, ridgeY + 0.205f, 0f), new Vector3(x1, ridgeY + 0.205f, 0f), 0.158f, 0.158f, 10, Color.white, 1.0f, true);
            }
            // porch lean-to roof slab (replaces old tile rows in R6_House_Roof)
            float doorCx = -0.55f, porchDepth = 1.48f, porchW = 2.45f, porchY = wallTop - 0.55f, porchTilt = -14f;
            Quaternion pq = Quaternion.Euler(porchTilt, 0f, 0f);
            Vector3 pMid = new Vector3(doorCx, porchY - 0.02f, -hd - porchDepth * 0.5f);
            rk.Box(pMid + pq * new Vector3(0f, 0.098f, -0.02f), new Vector3(porchW + 0.18f, 0.062f, 1.74f), pq, Color.white, 1.0f);
            KitObj(roofRoot.transform, "R2_HouseRoof_Main", rk, MatRoofClay());
            KitObj(roofRoot.transform, "R2_HouseRoof_RidgeCaps", rcap, MatRidgeClay());

            // ---- yard details in world coordinates under zone root: stepping stones, broken fence, firewood stack
            BuildHouseYard(parent);
        }

        private static void BuildHouseYard(Transform zone)
        {
            // stepping stones from the front steps to the road
            P1Round6Art.Kit stones = new P1Round6Art.Kit();
            float[,] path = { { 15.55f, 16.55f, 0.62f, 0.46f, 8f }, { 15.72f, 17.35f, 0.56f, 0.44f, -12f }, { 15.90f, 18.20f, 0.60f, 0.48f, 17f }, { 16.02f, 19.05f, 0.52f, 0.42f, -8f }, { 16.12f, 19.90f, 0.58f, 0.44f, 22f }, { 16.20f, 20.72f, 0.50f, 0.40f, -15f } };
            for (int i = 0; i < path.GetLength(0); i++)
            {
                float x = path[i, 0], z = path[i, 1], gy = HeightAt(x, z);
                stones.BevelBox(new Vector3(x, gy + 0.025f, z), new Vector3(path[i, 2], 0.085f, path[i, 3]), Quaternion.Euler(0f, path[i, 4], 0f), Color.white, 1.0f, 0.025f);
            }
            KitObj(zone, "R2_HouseYard_SteppingStones", stones, MatStoneHouse());

            // broken timber fence at the garden edges (leaves path open x 14.2..17.2)
            P1Round6Art.Kit fence = new P1Round6Art.Kit();
            float[] px = { 10.6f, 12.1f, 13.55f, 17.85f, 19.25f, 20.6f };
            float[] pz = { 16.05f, 16.15f, 16.22f, 16.25f, 16.28f, 16.15f };
            float[] ph = { 1.05f, 0.96f, 0.62f, 0.88f, 1.02f, 0.70f };
            for (int i = 0; i < px.Length; i++)
            {
                float gy = HeightAt(px[i], pz[i]);
                fence.BevelBox(new Vector3(px[i], gy + ph[i] * 0.5f - 0.08f, pz[i]), new Vector3(0.12f, ph[i] + 0.16f, 0.12f), Quaternion.Euler((i == 2 ? 5f : 0f), i * 17f, (i == 5 ? -4f : 0f)), Color.white, 1.1f, 0.016f);
            }
            for (int seg = 0; seg < px.Length - 1; seg++)
            {
                if (seg == 2) continue; // open gate/path gap
                for (int rail = 0; rail < 2; rail++)
                {
                    if (seg == 3 && rail == 1) continue; // broken upper rail
                    Vector3 a = new Vector3(px[seg], HeightAt(px[seg], pz[seg]) + (rail == 0 ? 0.42f : 0.80f), pz[seg]);
                    Vector3 b = new Vector3(px[seg + 1], HeightAt(px[seg + 1], pz[seg + 1]) + (rail == 0 ? 0.40f : 0.72f), pz[seg + 1]);
                    Vector3 d = b - a; float len = d.magnitude;
                    fence.BevelBox((a + b) * 0.5f, new Vector3(0.055f, 0.11f, len), Quaternion.FromToRotation(Vector3.forward, d.normalized), Color.white, 1.1f, 0.012f);
                }
            }
            KitObj(zone, "R2_HouseYard_Fence", fence, MatWoodHouse());

            // firewood stack outside the south-east corner
            P1Round6Art.Kit wood = new P1Round6Art.Kit();
            float wx = 18.75f, wz = 8.05f, wgy = HeightAt(wx, wz);
            for (int r = 0; r < 5; r++)
            {
                int n = 5 - (r >= 3 ? 1 : 0);
                for (int c = 0; c < n; c++)
                {
                    float x = wx + (c - n * 0.5f) * 0.20f + (r % 2) * 0.06f;
                    float y = wgy + 0.11f + r * 0.185f;
                    wood.Cylinder(new Vector3(x, y, wz - 0.38f), new Vector3(x + (Hash01(c, r) - 0.5f) * 0.05f, y + 0.01f, wz + 0.38f), 0.092f, 0.088f, 8, Color.white, 1.3f, true);
                }
            }
            KitObj(zone, "R2_HouseYard_Firewood", wood, MatWoodHouse());
        }
        private static float Hash01(int a, int b) { float h = Mathf.Sin(a * 12.9898f + b * 78.233f) * 43758.5453f; return h - Mathf.Floor(h); }

        // ================================================================== RUIN (new continuous irregular wall shells, not stacked blocks)
        private static float H3(float x, float y, float z)
        {
            float h = Mathf.Sin(x * 127.1f + y * 311.7f + z * 74.7f) * 43758.5453f;
            return h - Mathf.Floor(h);
        }
        private static float N2(float x, float y, float seed)
        {
            int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
            float fx = x - ix, fy = y - iy;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = H3(ix, iy, seed), b = H3(ix + 1, iy, seed), c = H3(ix, iy + 1, seed), d = H3(ix + 1, iy + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }
        private static float Fbm2(float x, float y, float seed)
        {
            float s = 0f, amp = 0.55f, norm = 0f;
            for (int i = 0; i < 3; i++) { s += amp * N2(x, y, seed + i * 3.7f); norm += amp; x = x * 2.05f + 11.3f; y = y * 2.05f + 5.1f; amp *= 0.5f; }
            return s / norm;
        }

        private static float RuinTop(int wall, float s)
        {
            if (wall == 0) // front wall, s 0..10.4 (left -> right)
            {
                float t = Mathf.Clamp01(s / 10.4f); float h;
                if (t < 0.56f) h = Mathf.Lerp(3.25f, 2.15f, t / 0.56f);
                else if (t < 0.72f) h = Mathf.Lerp(2.15f, 1.15f, (t - 0.56f) / 0.16f);
                else if (t < 0.88f) h = Mathf.Lerp(0.55f, 0.30f, (t - 0.72f) / 0.16f);
                else h = Mathf.Lerp(0.85f, 0.18f, (t - 0.88f) / 0.12f);
                h += (Fbm2(s * 1.35f, 3.1f, 11.3f) - 0.5f) * 0.55f + (H3(s * 4.1f, 2.0f, 5.5f) - 0.5f) * 0.14f;
                return Mathf.Clamp(h, 0.12f, 3.55f);
            }
            if (wall == 1) // back wall
            {
                float t = Mathf.Clamp01(s / 10.4f); float h;
                if (t < 0.38f) h = Mathf.Lerp(2.65f, 2.0f, t / 0.38f);
                else if (t < 0.56f) h = Mathf.Lerp(2.0f, 0.5f, (t - 0.38f) / 0.18f);
                else if (t < 0.78f) h = Mathf.Lerp(0.38f, 0.28f, (t - 0.56f) / 0.22f);
                else h = Mathf.Lerp(1.5f, 0.55f, (t - 0.78f) / 0.22f);
                h += (Fbm2(s * 1.3f, 5.3f, 17.9f) - 0.5f) * 0.50f + (H3(s * 3.7f, 7.0f, 2.9f) - 0.5f) * 0.14f;
                return Mathf.Clamp(h, 0.12f, 3.1f);
            }
            if (wall == 2) // left standing gable wall, s 0..6.8 (front -> back)
            {
                float t = Mathf.Clamp01(s / 6.8f);
                float peak = 1f - Mathf.Abs(t - 0.52f) * 2f; peak = Mathf.Clamp01(peak);
                float h = 2.55f + peak * 2.35f;
                h -= Mathf.Exp(-Mathf.Pow((t - 0.34f) / 0.085f, 2f)) * 1.15f;
                h += (Fbm2(s * 1.3f, 7.7f, 23.1f) - 0.5f) * 0.55f + (H3(s * 4.3f, 1.3f, 9.1f) - 0.5f) * 0.15f;
                return Mathf.Clamp(h, 0.80f, 5.25f);
            }
            // right wall mostly collapsed low stub
            {
                float t = Mathf.Clamp01(s / 6.8f);
                float h = Mathf.Lerp(0.78f, 0.26f, t);
                h += Mathf.Exp(-Mathf.Pow((t - 0.82f) / 0.12f, 2f)) * 0.62f;
                h += (Fbm2(s * 1.7f, 9.1f, 31.7f) - 0.5f) * 0.36f;
                return Mathf.Clamp(h, 0.10f, 1.38f);
            }
        }

        private static bool RuinOpening(int wall, float s, float y)
        {
            if (wall == 0)
            {
                float x = s - 5.2f;
                if (x > -4.15f && x < -2.85f && y > 0.95f && y < 2.20f) return true;
                if (x > 0.55f && x < 1.45f && y < 1.85f) return true; // broken doorway opening (breach)
            }
            else if (wall == 1)
            {
                float x = s - 5.2f;
                if (x > 1.25f && x < 2.55f && y > 1.05f && y < 2.05f) return true;
            }
            return false;
        }

        private static P1Round6Art.Kit RuinMat(int wall, float s, float yMid, float topH, bool outer, P1Round6Art.Kit kp, P1Round6Art.Kit kb, P1Round6Art.Kit kc)
        {
            // Continuous plaster shell with coherent exposed-brick bands at the broken top, low damp base and on
            // collapsed low stubs. No per-quad random material patches (which produced checker-like blocks).
            float low = 0.42f + 0.10f * Fbm2(s * 0.8f, wall * 2.3f, 5.7f);
            if (topH < 0.95f) return kb;                      // low collapsed wall stub is mostly exposed brick/stone
            if (topH - yMid < 0.44f) return kb;               // broken top band exposes masonry below the plaster
            if (yMid < low) return kb;                        // damp base course
            return kp;
        }

        private static void RuinWall(P1Round6Art.Kit kp, P1Round6Art.Kit kb, P1Round6Art.Kit kc, int wall, Vector3 origin, Vector3 dir, Vector3 outN, float length, float maxH, Transform rootT, float rootY)
        {
            const float T = 0.38f, ds = 0.16f, dy = 0.17f;
            int ni = Mathf.CeilToInt(length / ds), nj = Mathf.CeilToInt(maxH / dy);
            float seed = 31.7f + wall * 13.1f;

            bool Valid(int i, int j)
            {
                if (i < 0 || j < 0 || i >= ni) return false;
                float sm = Mathf.Min(length, (i + 0.5f) * ds);
                float yc = (j + 0.5f) * dy;
                float top = RuinTop(wall, sm);
                if (yc >= top) return false;
                if (RuinOpening(wall, sm, yc)) return false;
                return true;
            }
            Vector3 P(float s, float y, int side)
            {
                float wave = 0.032f * Mathf.Sin(s * 2.9f + wall * 1.7f) + 0.030f * (N2(s * 1.1f, y * 0.9f + wall * 4.1f, seed) - 0.5f);
                float off = side * (T * 0.5f + wave);
                Vector3 basePos = origin + dir * s + outN * off;
                float yy = y - 0.22f;
                // Bottom row is individually skirted down to the actual terrain height so sloped ground near the
                // crater can never open a gap under the wall, while the wall top keeps its full authored height.
                if (y < 0.005f && rootT != null)
                {
                    Vector3 wp = rootT.TransformPoint(basePos);
                    float gLocal = HeightAt(wp.x, wp.z) - rootY;
                    yy = Mathf.Min(yy, gLocal - 0.28f);
                }
                return basePos + Vector3.up * yy;
            }

            for (int i = 0; i < ni; i++)
            {
                float s0 = i * ds, s1 = Mathf.Min(length, (i + 1) * ds);
                for (int j = 0; j < nj; j++)
                {
                    if (!Valid(i, j)) continue;
                    float y0 = j * dy;
                    float t0 = Mathf.Min((j + 1) * dy, RuinTop(wall, s0));
                    float t1 = Mathf.Min((j + 1) * dy, RuinTop(wall, s1));
                    if (t0 <= y0 + 0.015f) t0 = y0 + 0.015f;
                    if (t1 <= y0 + 0.015f) t1 = y0 + 0.015f;

                    // outer face
                    float topActual = RuinTop(wall, s0 + 0.08f);
                    P1Round6Art.Kit ko = RuinMat(wall, s0 + 0.08f, (y0 + t0) * 0.5f, topActual, true, kp, kb, kc);
                    Vector2 ua = new Vector2(s0, y0), ub = new Vector2(s0, t0), uc = new Vector2(s1, t1), ud = new Vector2(s1, y0);
                    ko.Poly(P(s0, y0, 1), P(s0, t0, 1), P(s1, t1, 1), P(s1, y0, 1), outN, ua, ub, uc, ud, Color.white);
                    // inner face
                    P1Round6Art.Kit ki = RuinMat(wall, s0 + 0.08f, (y0 + t0) * 0.5f, topActual, false, kp, kb, kc);
                    ki.Poly(P(s0, y0, -1), P(s0, t0, -1), P(s1, t1, -1), P(s1, y0, -1), -outN, ua, ub, uc, ud, Color.white);

                    // broken top cap
                    if (!Valid(i, j + 1))
                    {
                        P1Round6Art.Kit kt = (H3(i * 1.7f, j * 2.3f, seed) < 0.38f) ? kc : kb;
                        kt.Poly(P(s0, t0, 1), P(s1, t1, 1), P(s1, t1, -1), P(s0, t0, -1), Vector3.up,
                            new Vector2(s0, 0f), new Vector2(s1, 0f), new Vector2(s1, T), new Vector2(s0, T), Color.white);
                    }
                    // exposed jamb / end caps
                    if (!Valid(i - 1, j))
                    {
                        P1Round6Art.Kit kt = (H3(i, j, seed + 2.1f) < 0.30f) ? kc : kb;
                        kt.Poly(P(s0, y0, 1), P(s0, t0, 1), P(s0, t0, -1), P(s0, y0, -1), -dir,
                            new Vector2(0f, y0), new Vector2(T, y0), new Vector2(T, t0), new Vector2(0f, t0), Color.white);
                    }
                    if (!Valid(i + 1, j))
                    {
                        P1Round6Art.Kit kt = (H3(i + 5, j + 3, seed + 4.3f) < 0.30f) ? kc : kb;
                        kt.Poly(P(s1, y0, 1), P(s1, t0, 1), P(s1, t0, -1), P(s1, y0, -1), dir,
                            new Vector2(0f, y0), new Vector2(T, y0), new Vector2(T, t0), new Vector2(0f, t0), Color.white);
                    }
                }
            }
        }

        private static void AddBeam(P1Round6Art.Kit kit, Vector3 a, Vector3 b, float w, float h)
        {
            Vector3 d = b - a; float len = d.magnitude;
            if (len < 0.01f) return;
            Quaternion q = Quaternion.FromToRotation(Vector3.forward, d.normalized);
            kit.BevelBox((a + b) * 0.5f, new Vector3(w, h, len), q, Color.white, 1.2f, 0.022f);
        }

        private struct MoundSpec { public Vector3 c; public float rx, rz, h, seed; public Material mat; public string name; }
        private static readonly MoundSpec[] Mounds = new MoundSpec[]
        {
            new MoundSpec{ c = new Vector3(-0.3f,0f,-2.65f), rx = 2.50f, rz = 1.45f, h = 0.82f, seed = 4.1f, name = "R2_Ruin_RubbleFront" },
            new MoundSpec{ c = new Vector3(1.3f,0f,0.40f), rx = 2.00f, rz = 1.70f, h = 0.65f, seed = 8.7f, name = "R2_Ruin_RubbleInterior" },
            new MoundSpec{ c = new Vector3(2.9f,0f,-1.90f), rx = 1.15f, rz = 0.90f, h = 0.40f, seed = 12.3f, name = "R2_Ruin_RubbleRight" },
            new MoundSpec{ c = new Vector3(0.6f,0f,2.70f), rx = 1.50f, rz = 0.85f, h = 0.36f, seed = 15.1f, name = "R2_Ruin_RubbleBack" },
        };
        private static float MoundHeightAt(float x, float z)
        {
            float best = 0f;
            for (int m = 0; m < Mounds.Length; m++)
            {
                MoundSpec s = Mounds[m];
                float nx = (x - s.c.x) / s.rx, nz = (z - s.c.z) / s.rz;
                float r2 = nx * nx + nz * nz;
                if (r2 >= 1f) continue;
                float b = Mathf.Max(0f, 1f - Mathf.Pow(r2, 0.85f));
                float h = s.h * Mathf.Pow(b, 1.15f) * (0.65f + 0.70f * Fbm2((x - s.c.x) * 1.3f + s.seed, (z - s.c.z) * 1.3f, s.seed));
                if (h > best) best = h;
            }
            return best;
        }
        private static float MoundRaw(MoundSpec s, float lx, float lz)
        {
            float nx = lx / s.rx, nz = lz / s.rz;
            float r2 = nx * nx + nz * nz;
            if (r2 >= 1f) return 0f;
            float b = Mathf.Max(0f, 1f - Mathf.Pow(r2, 0.85f));
            return s.h * Mathf.Pow(b, 1.15f) * (0.65f + 0.70f * Fbm2(lx * 1.3f + s.seed, lz * 1.3f, s.seed));
        }

        private static void BuildMound(Transform ruin, MoundSpec s)
        {
            int n = 24;
            Vector3[] v = new Vector3[(n + 1) * (n + 1)];
            Vector2[] uv = new Vector2[v.Length];
            for (int j = 0; j <= n; j++)
            {
                for (int i = 0; i <= n; i++)
                {
                    float lx = Mathf.Lerp(-s.rx, s.rx, i / (float)n);
                    float lz = Mathf.Lerp(-s.rz, s.rz, j / (float)n);
                    float h = MoundRaw(s, lx, lz);
                    v[j * (n + 1) + i] = new Vector3(s.c.x + lx, 0.015f + h, s.c.z + lz);
                    uv[j * (n + 1) + i] = new Vector2(lx * 0.55f + 0.5f, lz * 0.55f + 0.5f);
                }
            }
            int[] tris = new int[n * n * 6]; int t = 0;
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                int a = j * (n + 1) + i, b = a + 1, c = a + n + 1, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
            Mesh m = new Mesh(); m.name = s.name; m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.uv = uv; m.triangles = tris; m.RecalculateNormals(); m.RecalculateBounds();
            GameObject go = new GameObject(s.name); go.transform.SetParent(ruin, false);
            MeshFilter mf = go.AddComponent<MeshFilter>(); mf.sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = s.mat;
            mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true;
        }

        private static void BuildRuin(Transform parent)
        {
            GameObject ruin = new GameObject("R2_Gold_Ruin");
            ruin.transform.SetParent(parent, false);
            float ruinRootY = HeightAt(RuinPos.x, RuinPos.z);
            ruin.transform.position = new Vector3(RuinPos.x, ruinRootY, RuinPos.z);
            ruin.transform.rotation = Quaternion.Euler(0f, 172f, 0f);

            P1Round6Art.Kit kp = new P1Round6Art.Kit(), kb = new P1Round6Art.Kit(), kc = new P1Round6Art.Kit();
            const float hw = 5.2f, hd = 3.4f;
            // front (z=-hd), back (z=+hd), left standing gable (x=-hw), right collapsed stub (x=+hw)
            RuinWall(kp, kb, kc, 0, new Vector3(-hw, 0f, -hd), Vector3.right, Vector3.back, hw * 2f, 3.6f, ruin.transform, ruinRootY);
            RuinWall(kp, kb, kc, 1, new Vector3(-hw, 0f, hd), Vector3.right, Vector3.forward, hw * 2f, 3.15f, ruin.transform, ruinRootY);
            RuinWall(kp, kb, kc, 2, new Vector3(-hw, 0f, -hd), Vector3.forward, Vector3.left, hd * 2f, 5.3f, ruin.transform, ruinRootY);
            RuinWall(kp, kb, kc, 3, new Vector3(hw, 0f, -hd), Vector3.forward, Vector3.right, hd * 2f, 1.42f, ruin.transform, ruinRootY);
            KitObj(ruin.transform, "R2_Ruin_Walls_Plaster", kp, MatRuinPlaster());
            KitObj(ruin.transform, "R2_Ruin_Walls_Brick", kb, MatRuinBrick());
            KitObj(ruin.transform, "R2_Ruin_Walls_CharBrick", kc, MatRuinCharBrick());
            // Continuous surviving masonry footing course under the front wall; follows the crater slope downward and
            // keeps the ruin visibly rooted in the terrain at every corner.
            P1Round6Art.Kit footing = new P1Round6Art.Kit();
            footing.BevelBox(new Vector3(-0.05f, -0.10f, -hd), new Vector3(hw * 2f + 0.10f, 1.25f, 0.50f), Quaternion.identity, Color.white, 1.5f, 0.03f);
            footing.BevelBox(new Vector3(-3.85f, -0.12f, -hd), new Vector3(2.70f, 1.35f, 0.66f), Quaternion.identity, Color.white, 1.8f, 0.04f);
            KitObj(ruin.transform, "R2_Ruin_Footing_Front", footing, MatRuinBrick());

            // rubble mounds
            for (int i = 0; i < Mounds.Length; i++)
            {
                Mounds[i].mat = (i == 1) ? MatRubblePlaster() : MatRubble();
                BuildMound(ruin.transform, Mounds[i]);
            }

            // charred timbers (leaning / fallen beams), broken window frame remnants
            P1Round6Art.Kit beams = new P1Round6Art.Kit();
            AddBeam(beams, new Vector3(-4.70f, 3.05f, -0.70f), new Vector3(0.60f, 0.62f, 0.10f), 0.17f, 0.20f);
            AddBeam(beams, new Vector3(-4.70f, 2.65f, 1.65f), new Vector3(1.10f, 0.55f, 1.00f), 0.16f, 0.19f);
            AddBeam(beams, new Vector3(-2.20f, 0.55f, -2.75f), new Vector3(1.70f, 0.90f, -1.30f), 0.18f, 0.21f);
            AddBeam(beams, new Vector3(-1.20f, 3.30f, 2.35f), new Vector3(2.20f, 0.78f, 1.45f), 0.15f, 0.18f);
            AddBeam(beams, new Vector3(-4.85f, 4.30f, 0.55f), new Vector3(-2.35f, 3.10f, 0.45f), 0.15f, 0.17f);
            beams.BevelBox(new Vector3(-3.50f, 2.24f, -3.29f), new Vector3(1.36f, 0.12f, 0.15f), Quaternion.Euler(1.5f, 0f, -2.2f), Color.white, 1.3f, 0.02f);
            beams.BevelBox(new Vector3(-3.52f, 1.58f, -3.31f), new Vector3(0.085f, 1.18f, 0.085f), Quaternion.Euler(0f, 0f, 1.8f), Color.white, 1.3f, 0.016f);
            KitObj(ruin.transform, "R2_Ruin_CharredTimbers", beams, MatCharWood());

            // scattered brick / tile / concrete debris around breaches and rubble mounds (small fragments only)
            P1Round6Art.Kit bBrick = new P1Round6Art.Kit(), bChar = new P1Round6Art.Kit(), bTile = new P1Round6Art.Kit(), bConc = new P1Round6Art.Kit();
            System.Random rnd = new System.Random(9201);
            for (int i = 0; i < 88; i++)
            {
                bool front = i < 54;
                float x = front ? Rnd(rnd, -3.1f, 2.9f) : Rnd(rnd, -0.4f, 3.1f);
                float z = front ? Rnd(rnd, -4.35f, -1.55f) : Rnd(rnd, 1.4f, 4.25f);
                if (!front && i < 70) { z = Rnd(rnd, 2.2f, 4.3f); x = Rnd(rnd, -2.2f, 2.8f); }
                float y = MoundHeightAt(x, z) + 0.035f + (float)rnd.NextDouble() * 0.05f;
                float bl = Rnd(rnd, 0.19f, 0.30f), bw = Rnd(rnd, 0.06f, 0.10f), bh = Rnd(rnd, 0.09f, 0.145f);
                Quaternion q = Quaternion.Euler(Rnd(rnd, -28f, 28f), Rnd(rnd, 0f, 360f), Rnd(rnd, -25f, 25f));
                P1Round6Art.Kit k = rnd.NextDouble() < 0.22 ? bChar : bBrick;
                k.BevelBox(new Vector3(x, y, z), new Vector3(bl, bw, bh), q, Color.white, 2.2f, 0.006f);
            }
            for (int i = 0; i < 22; i++)
            {
                float x = Rnd(rnd, -2.6f, 2.8f), z = Rnd(rnd, -4.2f, -1.4f);
                float y = MoundHeightAt(x, z) + 0.03f + (float)rnd.NextDouble() * 0.05f;
                bTile.BevelBox(new Vector3(x, y, z), new Vector3(Rnd(rnd, 0.22f, 0.30f), 0.034f, Rnd(rnd, 0.15f, 0.21f)),
                    Quaternion.Euler(Rnd(rnd, -18f, 18f), Rnd(rnd, 0f, 360f), Rnd(rnd, -16f, 16f)), Color.white, 1.6f, 0.008f);
            }
            for (int i = 0; i < 14; i++)
            {
                float x = Rnd(rnd, -2.4f, 3.0f), z = Rnd(rnd, -4.0f, -1.2f);
                float y = MoundHeightAt(x, z) + 0.07f;
                bConc.BevelBox(new Vector3(x, y, z), new Vector3(Rnd(rnd, 0.23f, 0.42f), Rnd(rnd, 0.13f, 0.23f), Rnd(rnd, 0.20f, 0.36f)),
                    Quaternion.Euler(Rnd(rnd, -20f, 20f), Rnd(rnd, 0f, 360f), Rnd(rnd, -18f, 18f)), Color.white, 1.2f, 0.025f);
            }
            KitObj(ruin.transform, "R2_Ruin_Debris_Brick", bBrick, MatRuinBrick());
            KitObj(ruin.transform, "R2_Ruin_Debris_CharBrick", bChar, MatRuinCharBrick());
            KitObj(ruin.transform, "R2_Ruin_Debris_Tile", bTile, MatRoofClay());
            KitObj(ruin.transform, "R2_Ruin_Debris_Concrete", bConc, MatConcrete());
        }
        private static float Rnd(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }
    }
}