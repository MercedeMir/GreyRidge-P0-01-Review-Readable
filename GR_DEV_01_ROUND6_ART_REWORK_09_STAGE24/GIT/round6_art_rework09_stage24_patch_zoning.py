# -*- coding: utf-8 -*-
import io, re
p = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01\Assets\_Project\Scripts\Runtime\P1\P1BattlefieldArt.cs"
s = io.open(p, encoding="utf-8").read()

start_mark = "            // 2) 低矮灌木团：路肩外侧 / 草甸边缘 / 高地坡脚，成簇而非等距排列。"
end_mark = "            var rA = SpawnBatch(\"P006_SlopeRocks_A\", bP006RockA, matP006RockA);"
i0 = s.index(start_mark); i1 = s.index(end_mark)
assert i0 < i1

new_block = r'''            // 2) REWORK-09 STAGE24：分区驱动的三维灌木散点（A/B/C 三种立体灌木，固定种子 20270101）。
            //    分区：森林核心 / 林地边缘 / 道路两侧 / 废墟周边 / 开阔战场 / 不可玩区域；各分区有独立密度、物种配比、尺寸区间与成簇噪声。
            var rv = new System.Random(20270101);
            var sp0 = new Vector4[400]; var sp1 = new Vector4[400]; var sp2 = new Vector4[400];
            int[] sn = { 0, 0, 0 };
            Vector4[][] spAll = { sp0, sp1, sp2 };
            int[] zShrub = new int[6];
            var zoneAnchor = new Vector4[6];
            var gs = new Vector4[400];
            uint ph = 2166136261u;
            int targetShrubs = 190, tries = 0, accepted = 0;
            while (accepted < targetShrubs && tries < 80000)
            {
                tries++;
                float x = -6f + (float)rv.NextDouble() * 132f;
                float z = -8f + (float)rv.NextDouble() * 96f;
                if (x < TerrainX0 + 1.5f || x > TerrainX1 - 1.5f || z < TerrainZ0 + 1.5f || z > TerrainZ1 - 1.5f) continue;
                float roadM = P006RoadMargin(x, z);
                if (roadM < 0.55f) continue;                         // 道路主体禁植
                if (P006InBasePad(x, z, 1.0f)) continue;             // 蓝/红基地与出生区
                if (P006InHouseZone(x, z, 2.4f)) continue;           // 民房与院落
                if (P006NearRuin(x, z, 1.6f)) continue;              // 废墟墙基
                if (P006NearCrater(x, z, 1.30f)) continue;           // 弹坑
                if (Occupied(x, z, 1.15f)) continue;                 // 岩石/道具/其它占用
                int zi = (int)VegZoneAt(x, z);
                float clump = Fbm(x * 0.085f + 61f, z * 0.085f + 29f, 4331u, 3);
                float dens = Mathf.Clamp01((clump - 0.44f) * 3.2f);
                if (zi == (int)VegZone.Roadside) dens = Mathf.Max(dens, 0.42f * Mathf.Clamp01(1f - (roadM - 0.55f) / 3.9f));
                if ((float)rv.NextDouble() > ZoneShrubW[zi] * dens * 0.62f) continue;
                float u = (float)rv.NextDouble();
                float wa = ZoneSpecW[zi, 0], wb = ZoneSpecW[zi, 1], wc = ZoneSpecW[zi, 2];
                int species = u < wa ? 0 : (u < wa + wb ? 1 : 2);
                float sc = Mathf.Lerp(ZoneScaleLo[zi], ZoneScaleHi[zi], (float)rv.NextDouble());
                float yaw = (float)rv.NextDouble() * 360f;
                spAll[species][sn[species]++] = new Vector4(x, z, sc, yaw);
                clutterOccupied.Add(new Vector3(x, z, 0.30f + 0.62f * sc));
                zShrub[zi]++;
                if (zShrub[zi] == 1) zoneAnchor[zi] = new Vector4(x, z, zi, 0f);
                zoneAnchor[zi].w = zShrub[zi];
                ph = Fnv(ph, species == 0 ? wc : (species == 1 ? wb : wa)); ph = Fnv(ph, Mathf.RoundToInt(x * 100f)); ph = Fnv(ph, Mathf.RoundToInt(z * 100f)); ph = Fnv(ph, Mathf.RoundToInt(sc * 1000f));
                accepted++;
            }

            // 3) 草甸草丛层（REWORK-09：760 丛数量不变，改为分区权重 + 成簇噪声分布；路肩外扩带为自然过渡）。
            int clumpTarget = 760, ctries = 0;
            int[] zGrass = new int[6];
            while (p006Clumps < clumpTarget && ctries < 80000)
            {
                ctries++;
                float x = -4f + (float)rv.NextDouble() * 128f;
                float z = -6f + (float)rv.NextDouble() * 92f;
                if (x < TerrainX0 + 1f || x > TerrainX1 - 1f || z < TerrainZ0 + 1f || z > TerrainZ1 - 1f) continue;
                float roadM = P006RoadMargin(x, z);
                if (roadM < 0.30f || P006InBasePad(x, z, 0.5f) || P006InHouseZone(x, z, 1.5f) || P006NearRuin(x, z, 1.0f) || P006NearCrater(x, z, 1.20f)) continue;
                if (Occupied(x, z, 0.35f)) continue;
                if (Mathf.Abs(x - 60f) < 2.5f && Mathf.Abs(z - 40f) < 2.5f) continue;
                float meadow = Fbm(x * 0.075f + 5f, z * 0.075f + 23f, 991u, 3);
                bool shoulder = roadM > 0.30f && roadM < 3.6f;
                if (!shoulder && meadow < 0.56f) continue;
                int zi = (int)VegZoneAt(x, z);
                if ((float)rv.NextDouble() > ZoneGrassW[zi]) continue;
                bool dry = Fbm(x * 0.06f + 31f, z * 0.06f + 17f, 997u, 2) > 0.55f;
                float h = 0.14f + (float)rv.NextDouble() * 0.16f;
                float spread = 0.14f + (float)rv.NextDouble() * 0.09f;
                AddP006GrassClump(x, z, h, spread, 20000 + p006Clumps * 13 + 7, dry);
                if (p006Clumps < gs.Length) gs[p006Clumps] = new Vector4(x, z, h, spread);
                zGrass[zi]++;
                ph = Fnv(ph, 7); ph = Fnv(ph, Mathf.RoundToInt(x * 100f)); ph = Fnv(ph, Mathf.RoundToInt(z * 100f)); ph = Fnv(ph, Mathf.RoundToInt(h * 1000f));
                p006Clumps++;
            }

            // 三种灌木合并字段（每物种 1 个 GO、3 个子网格，共享材质）
            int trisA, trisB, trisC;
            var goA = P1Round6Art.BuildShrubField(root, "P006_Shrubs_A_LowWide", sp0, sn[0], 0, out trisA);
            var goB = P1Round6Art.BuildShrubField(root, "P006_Shrubs_B_MediumBranched", sp1, sn[1], 1, out trisB);
            var goC = P1Round6Art.BuildShrubField(root, "P006_Shrubs_C_TallWild", sp2, sn[2], 2, out trisC);
            VegShrubsA = sp0; VegShrubsB = sp1; VegShrubsC = sp2; VegGrass = gs; VegGrassCount = p006Clumps;
            VegShrubCounts = new int[] { sn[0], sn[1], sn[2] }; VegZoneAnchors = zoneAnchor; VegZoneShrub = zShrub; VegZoneGrass = zGrass;
            VegPlacementHash = ph;
            VegZoneLog = "seed=20270101 zones=[ForestCore,ForestEdge,Roadside,RuinZone,OpenBattle,NonPlayable] shrubSpecies=[LowWide,MediumBranched,TallWild] shrubsBySpecies=[" + sn[0] + "," + sn[1] + "," + sn[2] + "] shrubsByZone=[" + string.Join(",", Array.ConvertAll(zShrub, v => v.ToString())) + "] grassByZone=[" + string.Join(",", Array.ConvertAll(zGrass, v => v.ToString())) + "] placementHash=" + ph.ToString("X8");
            Debug.Log("[P1Art] VEGETATION_ZONES " + VegZoneLog);
            Debug.Log("[P1Art] VEGETATION_SHRUB_TRIS A=" + trisA + " B=" + trisB + " C=" + trisC + " renderers=" + ((goA != null) ? 1 : 0) + ((goB != null) ? 1 : 0) + ((goC != null) ? 1 : 0));

'''
tail_old = '''            var bo = SpawnBatch("P006_Shrubs_Olive", bP006BushOlive, matP006BushOlive);
            var bd = SpawnBatch("P006_Shrubs_Dry", bP006BushDry, matP006BushDry);
            if (matLeafCardGreen != null)
            {
                var lco = SpawnBatch("P006_ShrubLeafCards_Olive", bP006LeafOlive, matLeafCardGreen, false);
                var lcd = SpawnBatch("P006_ShrubLeafCards_Dry", bP006LeafDry, matLeafCardDry, false);
                if (lco != null) { var mr = lco.GetComponent<Renderer>(); if (mr != null) mr.receiveShadows = false; }
                if (lcd != null) { var mr = lcd.GetComponent<Renderer>(); if (mr != null) mr.receiveShadows = false; }
            }
'''
tail_new = '''            // REWORK-09 STAGE24：旧“球块 + 贴地叶卡”灌木路径（P006_Shrubs_Olive/Dry、P006_ShrubLeafCards_*）已停用，由上面三种立体灌木批次取代。
            var p006ShrubRend = new List<Renderer>();
            if (goA != null) p006ShrubRend.Add(goA.GetComponent<Renderer>());
            if (goB != null) p006ShrubRend.Add(goB.GetComponent<Renderer>());
            if (goC != null) p006ShrubRend.Add(goC.GetComponent<Renderer>());
            foreach (var r_ in p006ShrubRend) { if (r_ != null) { r_.receiveShadows = true; r_.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; } }
            { var bl = new List<Renderer>(); if (bushRenderers != null) bl.AddRange(bushRenderers); bl.AddRange(p006ShrubRend); bushRenderers = bl.ToArray(); }
'''
assert tail_old in s
s = s[:i0] + new_block + s[i1:]
s = s.replace(tail_old, tail_new)

old_log = '''            Debug.Log("[P1Art] P006_DRESSING slopeRocks=" + (StatRocks - rocksBefore) + " shrubClusters=" + clusters + " shrubsTotalDelta=" + (StatBushes - bushesBefore) +
                      " grassClumps=" + p006Clumps + " addedRenderers=8 leafCards=" + ((bP006LeafOlive.t.Count + bP006LeafDry.t.Count) / 6) + " tris=" + ((bP006RockA.t.Count + bP006RockB.t.Count + bP006BushOlive.t.Count + bP006BushDry.t.Count + bP006Grass.t.Count + bP006GrassDry.t.Count + bP006LeafOlive.t.Count + bP006LeafDry.t.Count) / 3));'''
new_log = '''            Debug.Log("[P1Art] P006_DRESSING slopeRocks=" + (StatRocks - rocksBefore) + " shrubClusters=0(old-path-off) shrubsTotalDelta=" + (StatBushes - bushesBefore) + " volumetricShrubs=" + (sn[0] + sn[1] + sn[2]) +
                      " grassClumps=" + p006Clumps + " addedRenderers=" + (2 + p006ShrubRend.Count + ((gg != null) ? 1 : 0) + ((gd != null) ? 1 : 0)) + " tris=" + ((bP006RockA.t.Count + bP006RockB.t.Count + bP006Grass.t.Count + bP006GrassDry.t.Count) / 3 + trisA + trisB + trisC));'''
assert old_log in s
s = s.replace(old_log, new_log)

anchor = "        private void BuildP006Dressing()\n"
assert anchor in s
zone_code = r'''        // ================= REWORK-09 STAGE24：植被分区规则 =================
        public enum VegZone { ForestCore = 0, ForestEdge = 1, Roadside = 2, RuinZone = 3, OpenBattle = 4, NonPlayable = 5 }
        // 分区权重表（下标 = VegZone）：密度权重 / 尺寸区间 / 物种配比(A,B,C) / 草丛权重
        private static readonly float[] ZoneShrubW = { 1.30f, 1.10f, 0.85f, 0.75f, 0.30f, 1.60f };
        private static readonly float[] ZoneGrassW = { 0.70f, 1.25f, 1.50f, 0.55f, 0.50f, 1.20f };
        private static readonly float[] ZoneScaleLo = { 0.95f, 0.85f, 0.78f, 0.72f, 0.62f, 1.05f };
        private static readonly float[] ZoneScaleHi = { 1.30f, 1.15f, 1.05f, 1.00f, 0.88f, 1.40f };
        private static readonly float[,] ZoneSpecW = { { 0.55f, 0.30f, 0.15f }, { 0.40f, 0.40f, 0.20f }, { 0.35f, 0.40f, 0.25f }, { 0.25f, 0.50f, 0.25f }, { 0.70f, 0.25f, 0.05f }, { 0.35f, 0.35f, 0.30f } };
        public static Vector4[] VegShrubsA, VegShrubsB, VegShrubsC, VegGrass, VegZoneAnchors;
        public static int[] VegShrubCounts, VegZoneShrub, VegZoneGrass;
        public static int VegGrassCount;
        public static uint VegPlacementHash;
        public static string VegZoneLog = "";

        private static uint Fnv(uint h, int v) { unchecked { h ^= (uint)v; h *= 16777619u; } return h; }

        /// <summary>分区判定（纯几何 + 固定噪声，确定性）：不可玩区(相机可玩范围外) → 道路两侧(路缘 4.5 m 内) → 废墟周边(7 m 内) → 林地核心(Fbm>0.56) → 林地边缘(0.50~0.56) → 开阔战场。</summary>
        public static VegZone VegZoneAt(float x, float z)
        {
            if (x < 8f || x > 112f || z < 8f || z > 72f) return VegZone.NonPlayable;
            if (P006RoadMargin(x, z) < 4.5f) return VegZone.Roadside;
            if (P006NearRuin(x, z, 7.0f)) return VegZone.RuinZone;
            float f = Fbm(x * 0.032f + 41f, z * 0.032f + 11f, 2024u, 4);
            if (f > 0.560f) return VegZone.ForestCore;
            if (f > 0.500f) return VegZone.ForestEdge;
            return VegZone.OpenBattle;
        }

'''
s = s.replace(anchor, zone_code + anchor, 1)
io.open(p, "w", encoding="utf-8", newline="").write(s)
print("patched ok", len(s))

# 检查 Fbm 签名与 TerrainX0 常量存在
for pat in ["private static float Fbm(float", "TerrainX0", "RuinRects", "P006HouseCenters"]:
    print(pat, pat in s)
