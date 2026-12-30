using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreyRidge.P1
{
    /// <summary>
    /// GR-DEV-01-R6-ART-REWORK-02 gold sample builder (runtime, visual only).
    /// Uses CC0 Poly Haven scanned models + PBR textures + a baked macro/detail ground; no gameplay components,
    /// colliders, prefabs or existing assets are modified. Legacy renderers inside the gold-sample frame are
    /// disabled at runtime only (objects, colliders, LOD data and ship logic remain intact).
    /// </summary>
    public static partial class P1GoldSampleR2
    {
        public const string ZoneName = "R2_GOLD_SAMPLE_ZONE";
        public static readonly Vector3 HousePos = new Vector3(15.5f, 0f, 11.0f);
        public static readonly Vector3 RuinPos = new Vector3(29.2f, 0f, 11.8f);
        public static readonly Vector3 RocksPos = new Vector3(42.0f, 0f, 8.8f);
        public static readonly Vector3 TreesPos = new Vector3(46.8f, 0f, 15.8f);
        public static readonly Vector3 FactoryPos = new Vector3(37.8f, 0f, 31.0f);
        public static readonly Vector4 WorldRect = new Vector4(-16f, -22f, 88f, 74f);

        public static bool Built { get; private set; }
        public static int SpawnedInstances { get; private set; }
        public static int SpawnFailures { get; private set; }
        public static int LegacyHiddenRenderers { get; private set; }
        public static int FactoryStyledRenderers { get; private set; }
        public static int GroundVerts { get; private set; }
        public static int GroundTris { get; private set; }
        public static string LightingModule = "";
        public static readonly List<string> Notes = new List<string>();

        private static readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();
        private static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();
        private static readonly HashSet<string> missingModels = new HashSet<string>();
        private static int serial;
        private static Transform zoneRoot;

        // ------------------------------------------------------------------ registry (filled by editor capture via AssetDatabase)
        public static void ClearRegistry()
        {
            models.Clear(); textures.Clear(); matCache.Clear(); missingModels.Clear();
            Built = false; SpawnedInstances = 0; SpawnFailures = 0; LegacyHiddenRenderers = 0; FactoryStyledRenderers = 0;
            GroundVerts = 0; GroundTris = 0; serial = 0; Notes.Clear(); zoneRoot = null;
        }
        public static void RegisterModel(string name, GameObject go) { if (!string.IsNullOrEmpty(name) && go != null) models[name] = go; }
        public static void RegisterTexture(string name, Texture2D t) { if (!string.IsNullOrEmpty(name) && t != null) textures[name] = t; }
        public static int RegisteredModelCount { get { return models.Count; } }
        public static int RegisteredTextureCount { get { return textures.Count; } }
        private static GameObject Model(string n) { GameObject g; models.TryGetValue(n, out g); return g; }
        private static Texture2D Tex(string n) { Texture2D t; textures.TryGetValue(n, out t); return t; }
        private static void Note(string s) { if (!Notes.Contains(s)) Notes.Add(s); }

        // ------------------------------------------------------------------ height field
        public static float HeightAt(float x, float z)
        {
            float h = P1Round6Art.GroundY(x, z) + 0.055f;
            h += 0.010f * Mathf.Sin(x * 0.37f + z * 0.21f) + 0.007f * Mathf.Sin(x * 0.93f - z * 0.61f);
            // battle crater next to the ruin (matches baked ground crater centre / radius)
            float dx = x - 32.85f, dz = z - 16.35f;
            float r = Mathf.Sqrt(dx * dx + dz * dz);
            if (r < 3.3f)
            {
                if (r < 1.75f) { float t = r / 1.75f; h -= 0.34f * Mathf.Pow(Mathf.Max(0f, 1f - t * t), 1.25f); }
                float rim = Mathf.Exp(-Mathf.Pow((r - 1.86f) / 0.46f, 2f));
                h += 0.105f * rim;
            }
            // shallow road ruts / wet hollows along the baked road centre line
            float roadCz = RoadCenterZ(x);
            if (roadCz > -100f)
            {
                float dR = Mathf.Abs(z - roadCz);
                if (dR < 3.0f)
                {
                    float shoulder = Mathf.SmoothStep(0f, 1f, 1f - Mathf.Clamp01((dR - 1.4f) / 1.6f));
                    h -= 0.025f * shoulder;
                    float rut1 = Mathf.Exp(-Mathf.Pow((dR - 0.72f) / 0.22f, 2f));
                    h -= 0.028f * rut1;
                }
            }
            return h;
        }

        private static float RoadCenterZ(float x)
        {
            float[] xs = { -18f, -6f, 5f, 15.5f, 24.5f, 33.5f, 43f, 53f, 63f, 74f };
            float[] zs = { 21.2f, 20.6f, 21.4f, 22.5f, 22.0f, 21.0f, 22.2f, 23.4f, 22.8f, 23.8f };
            if (x <= xs[0] || x >= xs[xs.Length - 1]) return -999f;
            for (int i = 0; i < xs.Length - 1; i++)
            {
                if (x >= xs[i] && x <= xs[i + 1])
                {
                    float t = (x - xs[i]) / (xs[i + 1] - xs[i]);
                    t = t * t * (3f - 2f * t);
                    return Mathf.Lerp(zs[i], zs[i + 1], t);
                }
            }
            return -999f;
        }

        // ------------------------------------------------------------------ material helpers
        private static Shader LitShader()
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            return s;
        }

        private static void SetAllScales(Material m, float tiling)
        {
            Vector2 v = new Vector2(tiling, tiling);
            string[] props = { "_BaseMap", "_BumpMap", "_MetallicGlossMap", "_OcclusionMap" };
            for (int i = 0; i < props.Length; i++) if (m.HasProperty(props[i])) m.SetTextureScale(props[i], v);
        }

        private static Material MatFull(string key, string diff, string nor, string ms, string ao, Color tint, float tiling, float bump, bool twoSided)
        {
            Material m;
            if (matCache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(LitShader());
            m.name = "R2_" + key;
            Texture2D td = Tex(diff), tn = Tex(nor), tm = Tex(ms), ta = Tex(ao);
            if (td == null) Note("MISS_TEX " + diff);
            if (m.HasProperty("_BaseMap")) { if (td != null) m.SetTexture("_BaseMap", td); }
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", tint);
            m.color = tint;
            if (m.HasProperty("_BumpMap")) { if (tn != null) m.SetTexture("_BumpMap", tn); m.EnableKeyword("_NORMALMAP"); m.SetFloat("_BumpScale", bump); }
            if (m.HasProperty("_MetallicGlossMap"))
            {
                if (tm != null) m.SetTexture("_MetallicGlossMap", tm);
                m.EnableKeyword("_METALLICSPECGLOSSMAP");
                m.SetFloat("_Smoothness", 1f);
                m.SetFloat("_Metallic", 1f);
            }
            if (m.HasProperty("_OcclusionMap"))
            {
                if (ta != null) m.SetTexture("_OcclusionMap", ta);
                m.EnableKeyword("_OCCLUSIONMAP");
                m.SetFloat("_OcclusionStrength", 0.9f);
            }
            if (twoSided && m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
            SetAllScales(m, tiling);
            m.enableInstancing = true;
            matCache[key] = m;
            return m;
        }

        private static Material MatPlain(string key, Color color, float smoothness, float metallic)
        {
            Material m;
            if (matCache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(LitShader());
            m.name = "R2_" + key;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            m.color = color;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            matCache[key] = m;
            return m;
        }

        private static Material MatPlasterHouse() { return MatFull("House_Plaster", "PH_damaged_plaster_diff", "PH_damaged_plaster_nor_gl", "PH_damaged_plaster_ms", "PH_damaged_plaster_ao", new Color(0.98f, 0.95f, 0.90f), 0.48f, 1.15f, false); }
        private static Material MatPlasterDampHouse() { return MatFull("House_PlasterDamp", "PH_worn_cracked_plaster_diff", "PH_worn_cracked_plaster_nor_gl", "PH_worn_cracked_plaster_ms", "PH_worn_cracked_plaster_ao", new Color(0.84f, 0.82f, 0.77f), 0.50f, 1.2f, false); }
        private static Material MatWoodHouse() { return MatFull("House_Wood", "PH_weathered_brown_planks_diff", "PH_weathered_brown_planks_nor_gl", "PH_weathered_brown_planks_ms", "PH_weathered_brown_planks_ao", new Color(0.86f, 0.83f, 0.77f), 0.52f, 1.1f, false); }
        private static Material MatBrickHouse() { return MatFull("House_Brick", "PH_worn_brick_wall_diff", "PH_worn_brick_wall_nor_gl", "PH_worn_brick_wall_ms", "PH_worn_brick_wall_ao", new Color(0.92f, 0.88f, 0.84f), 0.46f, 1.15f, false); }
        private static Material MatStoneHouse() { return MatFull("House_Stone", "PH_old_stone_wall_diff", "PH_old_stone_wall_nor_gl", "PH_old_stone_wall_ms", "PH_old_stone_wall_ao", new Color(0.92f, 0.90f, 0.86f), 0.46f, 1.1f, false); }
        private static Material MatConcrete() { return MatFull("Concrete", "PH_concrete_floor_worn_001_diff", "PH_concrete_floor_worn_001_nor_gl", "PH_concrete_floor_worn_001_ms", "PH_concrete_floor_worn_001_ao", new Color(0.92f, 0.92f, 0.90f), 0.42f, 1.0f, false); }
        private static Material MatMetal() { return MatFull("Metal", "PH_rusty_metal_02_diff", "PH_rusty_metal_02_nor_gl", "PH_rusty_metal_02_ms", "PH_rusty_metal_02_ao", new Color(0.76f, 0.76f, 0.74f), 0.7f, 1.0f, false); }
        private static Material MatGlass() { return MatPlain("Glass", new Color(0.035f, 0.048f, 0.058f, 1f), 0.92f, 0.15f); }
        private static Material MatRoofClay() { return MatFull("RoofClay", "PH_grey_roof_tiles_02_diff", "PH_grey_roof_tiles_02_nor_gl", "PH_grey_roof_tiles_02_ms", "PH_grey_roof_tiles_02_ao", new Color(0.94f, 0.91f, 0.86f), 0.28f, 1.3f, false); }
        private static Material MatRidgeClay() { return MatFull("RidgeClay", "PH_grey_roof_tiles_02_diff", "PH_grey_roof_tiles_02_nor_gl", "PH_grey_roof_tiles_02_ms", "PH_grey_roof_tiles_02_ao", new Color(0.76f, 0.74f, 0.70f), 0.52f, 1.2f, false); }

        // ruin materials (two-sided continuous shells)
        private static Material MatRuinPlaster() { return MatFull("Ruin_Plaster", "PH_damaged_plaster_diff", "PH_damaged_plaster_nor_gl", "PH_damaged_plaster_ms", "PH_damaged_plaster_ao", new Color(0.88f, 0.85f, 0.80f), 0.40f, 1.25f, true); }
        private static Material MatRuinBrick() { return MatFull("Ruin_Brick", "PH_worn_brick_wall_diff", "PH_worn_brick_wall_nor_gl", "PH_worn_brick_wall_ms", "PH_worn_brick_wall_ao", new Color(0.84f, 0.76f, 0.69f), 0.52f, 1.2f, true); }
        private static Material MatRuinCharBrick() { return MatFull("Ruin_CharBrick", "PH_worn_brick_wall_diff", "PH_worn_brick_wall_nor_gl", "PH_worn_brick_wall_ms", "PH_worn_brick_wall_ao", new Color(0.50f, 0.45f, 0.41f), 0.52f, 1.25f, true); }
        private static Material MatCharWood() { return MatFull("Ruin_CharWood", "PH_weathered_brown_planks_diff", "PH_weathered_brown_planks_nor_gl", "PH_weathered_brown_planks_ms", "PH_weathered_brown_planks_ao", new Color(0.68f, 0.59f, 0.51f), 0.72f, 1.3f, true); }
        private static Material MatRubble() { return MatFull("Ruin_Rubble", "PH_old_stone_wall_diff", "PH_old_stone_wall_nor_gl", "PH_old_stone_wall_ms", "PH_old_stone_wall_ao", new Color(0.82f, 0.76f, 0.70f), 0.72f, 1.3f, true); }
        private static Material MatRubblePlaster() { return MatFull("Ruin_RubblePlaster", "PH_damaged_plaster_diff", "PH_damaged_plaster_nor_gl", "PH_concrete_floor_worn_001_ms", "PH_damaged_plaster_ao", new Color(0.74f, 0.70f, 0.64f), 0.8f, 1.25f, true); }

        // factory materials
        private static Material MatFactoryConcrete() { return MatFull("F_Concrete", "PH_concrete_floor_worn_001_diff", "PH_concrete_floor_worn_001_nor_gl", "PH_concrete_floor_worn_001_ms", "PH_concrete_floor_worn_001_ao", new Color(0.95f, 0.94f, 0.91f), 0.44f, 1.0f, false); }
        private static Material MatFactoryBrick() { return MatFull("F_Brick", "PH_worn_brick_wall_diff", "PH_worn_brick_wall_nor_gl", "PH_worn_brick_wall_ms", "PH_worn_brick_wall_ao", new Color(0.88f, 0.82f, 0.76f), 0.44f, 1.15f, false); }
        private static Material MatFactoryWallSteel() { return MatFull("F_WallSteel", "PH_worn_corrugated_iron_diff", "PH_worn_corrugated_iron_nor_gl", "PH_worn_corrugated_iron_ms", "PH_worn_corrugated_iron_ao", new Color(0.90f, 0.95f, 0.97f), 0.48f, 1.25f, false); }
        private static Material MatFactoryRoof() { return MatFull("F_Roof", "PH_worn_corrugated_iron_diff", "PH_worn_corrugated_iron_nor_gl", "PH_worn_corrugated_iron_ms", "PH_worn_corrugated_iron_ao", new Color(0.70f, 0.75f, 0.79f), 0.46f, 1.2f, false); }
        private static Material MatFactorySteel() { return MatFull("F_Steel", "PH_metal_plate_02_diff", "PH_metal_plate_02_nor_gl", "PH_metal_plate_02_ms", "PH_metal_plate_02_ao", new Color(0.64f, 0.67f, 0.68f), 0.52f, 1.1f, false); }
        private static Material MatFactoryGalv() { return MatFull("F_Galv", "PH_metal_plate_02_diff", "PH_metal_plate_02_nor_gl", "PH_metal_plate_02_ms", "PH_metal_plate_02_ao", new Color(0.90f, 0.93f, 0.95f), 0.56f, 1.0f, false); }
        private static Material MatFactoryYellow() { return MatPlain("F_Yellow", new Color(0.64f, 0.48f, 0.12f, 1f), 0.42f, 0.15f); }
        private static Material MatFactoryDark() { return MatPlain("F_Dark", new Color(0.065f, 0.075f, 0.082f, 1f), 0.22f, 0.05f); }

        private static Material MatTankShell() { return MatFull("Prop_TankShell", "PH_worn_corrugated_iron_diff", "PH_worn_corrugated_iron_nor_gl", "PH_worn_corrugated_iron_ms", "PH_worn_corrugated_iron_ao", new Color(0.86f, 0.88f, 0.85f), 0.42f, 1.1f, false); }
        private static Material MatPipe() { return MatFull("Prop_Pipe", "PH_rusty_metal_02_diff", "PH_rusty_metal_02_nor_gl", "PH_rusty_metal_02_ms", "PH_rusty_metal_02_ao", new Color(0.68f, 0.66f, 0.62f), 0.8f, 1.0f, false); }
        private static Material MatCrate() { return MatFull("Prop_Crate", "PH_weathered_brown_planks_diff", "PH_weathered_brown_planks_nor_gl", "PH_weathered_brown_planks_ms", "PH_weathered_brown_planks_ao", new Color(0.84f, 0.80f, 0.73f), 0.85f, 1.1f, false); }
        private static Material MatBarrelBlue() { return MatFull("Prop_BarrelBlue", "PH_metal_plate_02_diff", "PH_metal_plate_02_nor_gl", "PH_metal_plate_02_ms", "PH_metal_plate_02_ao", new Color(0.28f, 0.41f, 0.52f), 0.9f, 1.0f, false); }
        private static Material MatBarrelRust() { return MatFull("Prop_BarrelRust", "PH_rusty_metal_02_diff", "PH_rusty_metal_02_nor_gl", "PH_rusty_metal_02_ms", "PH_rusty_metal_02_ao", new Color(0.64f, 0.50f, 0.40f), 0.9f, 1.0f, false); }

        // ------------------------------------------------------------------ scan slot mapping
        private static string LookupSlotTex(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return null;
            for (int i = 0; i < P1GoldSampleR2Data.SlotKeys.Length; i++)
                if (P1GoldSampleR2Data.SlotKeys[i] == slot) return P1GoldSampleR2Data.SlotTexBases[i];
            return null;
        }
        private static string CleanMatName(string n)
        {
            if (string.IsNullOrEmpty(n)) return "";
            int idx = n.IndexOf(" (Instance)", StringComparison.Ordinal);
            if (idx >= 0) n = n.Substring(0, idx);
            // strip Unity duplicate suffix ".001" etc only if the base does not exist
            return n.Trim();
        }
        private static string[] OrderFor(string model)
        {
            for (int i = 0; i < P1GoldSampleR2Data.ModelNames.Length; i++)
                if (P1GoldSampleR2Data.ModelNames[i] == model) return P1GoldSampleR2Data.ModelSlots[i];
            return null;
        }
        private static bool IsFoliage(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return false;
            return slot.IndexOf("leaves", StringComparison.OrdinalIgnoreCase) >= 0 || slot.IndexOf("twig", StringComparison.OrdinalIgnoreCase) >= 0
                || slot.IndexOf("fern", StringComparison.OrdinalIgnoreCase) >= 0 || slot.IndexOf("shrub", StringComparison.OrdinalIgnoreCase) >= 0
                || slot.IndexOf("weed", StringComparison.OrdinalIgnoreCase) >= 0 || slot.IndexOf("bush", StringComparison.OrdinalIgnoreCase) >= 0;
        }
        private static Color ScanTint(string slot)
        {
            if (slot == null) return new Color(0.95f, 0.94f, 0.92f);
            if (slot == "jacaranda_tree_leaves") return new Color(0.94f, 0.93f, 0.96f);
            if (IsFoliage(slot)) return new Color(0.82f, 0.90f, 0.78f);
            return new Color(0.95f, 0.94f, 0.92f);
        }
        private static bool IsKnownSlot(string s) { return LookupSlotTex(s) != null; }
        private static string ResolveSlot(string model, int idx, string imported)
        {
            string c = CleanMatName(imported);
            if (IsKnownSlot(c)) return c;
            if (c.IndexOf(".", StringComparison.Ordinal) > 0)
            {
                string cut = c.Substring(0, c.LastIndexOf('.'));
                if (IsKnownSlot(cut)) return cut;
            }
            string[] ord = OrderFor(model);
            if (ord != null && ord.Length > 0) return ord[Mathf.Min(idx, ord.Length - 1)];
            return c;
        }
        private static Material ScanMat(string slot, string texBase, Color tint, string prefix)
        {
            string key = prefix + "_" + slot;
            Material m;
            if (matCache.TryGetValue(key, out m) && m != null) return m;
            if (texBase == null) { Note("SCAN_UNKNOWN_SLOT " + slot); return MatConcrete(); }
            // P1GoldSampleR2Data.SlotTexBases stores the full diffuse base name (e.g. "boulder_01_diff")
            string stem = texBase.EndsWith("_diff", StringComparison.Ordinal) ? texBase.Substring(0, texBase.Length - 5) : texBase;
            Material mm = MatFull(key, texBase, stem + "_nor_gl", stem + "_ms", stem + "_ao", tint, 1.0f, 1.15f, false);
            // Dense CC0 scan foliage packs metallic into its MS map; force dielectric + low smoothness so close leaves
            // read as matte vegetation instead of glossy plastic cutouts.
            if (IsFoliage(slot))
            {
                if (mm.HasProperty("_Metallic")) mm.SetFloat("_Metallic", 0f);
                if (mm.HasProperty("_Smoothness")) mm.SetFloat("_Smoothness", 0.42f);
            }
            return mm;
        }

        private static Bounds CalcBounds(Renderer[] rs)
        {
            bool has = false; Bounds b = new Bounds(Vector3.zero, Vector3.zero);
            for (int i = 0; i < rs.Length; i++)
            {
                if (rs[i] == null) continue;
                if (!has) { b = rs[i].bounds; has = true; } else b.Encapsulate(rs[i].bounds);
            }
            return b;
        }

        /// <summary>Spawn a CC0 scan instance. bboxGround=true places bounds.min.y at height-bury (rocks/logs); false places model origin at height-sink (trees/shrubs).</summary>
        public static GameObject Spawn(Transform parent, string model, float x, float z, float yaw, float scale, float sinkOrBury, bool bboxGround,
            string matPrefix = null, Color? tintOverride = null, string customName = null)
        {
            GameObject prefab = Model(model);
            if (prefab == null)
            {
                SpawnFailures++;
                if (missingModels.Add(model)) Note("MISSING_MODEL " + model);
                return null;
            }
            GameObject inst = UnityEngine.Object.Instantiate(prefab);
            if (inst == null) { SpawnFailures++; return null; }
            Quaternion keepRot = inst.transform.localRotation;
            Vector3 keepScale = inst.transform.localScale;
            GameObject holder = new GameObject(customName ?? ("R2_" + model + "_" + serial++));
            holder.transform.SetParent(parent, false);
            holder.transform.position = Vector3.zero;
            holder.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            holder.transform.localScale = Vector3.one * scale;
            inst.transform.SetParent(holder.transform, false);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = keepRot;
            inst.transform.localScale = keepScale;
            inst.SetActive(true);

            Renderer[] rs = holder.GetComponentsInChildren<Renderer>(true);
            for (int r = 0; r < rs.Length; r++)
            {
                Renderer rr = rs[r];
                if (rr == null) continue;
                Material[] src = rr.sharedMaterials;
                Material[] dst = new Material[src.Length];
                for (int i = 0; i < src.Length; i++)
                {
                    string slot = ResolveSlot(model, i, src[i] != null ? src[i].name : null);
                    string texBase = LookupSlotTex(slot);
                    Color tint = tintOverride ?? ScanTint(slot);
                    string prefix = matPrefix ?? "Scan";
                    dst[i] = ScanMat(slot, texBase, tint, prefix);
                }
                rr.sharedMaterials = dst;
                rr.shadowCastingMode = ShadowCastingMode.On;
                rr.receiveShadows = true;
            }

            float gy = HeightAt(x, z);
            float y = gy - sinkOrBury;
            if (bboxGround)
            {
                Bounds b = CalcBounds(rs);
                y -= b.min.y;
            }
            holder.transform.position = new Vector3(x, y, z);
            SpawnedInstances++;
            return holder;
        }

        public static GameObject KitObj(Transform parent, string name, P1Round6Art.Kit kit, Material mat, bool cast = true)
        {
            if (kit == null || kit.v.Count == 0) return null;
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = kit.ToMesh(name);
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = cast ? ShadowCastingMode.On : ShadowCastingMode.Off;
            mr.receiveShadows = true;
            return go;
        }

        // ------------------------------------------------------------------ legacy visual hiding (non-destructive)
        private static void HideLegacyVisuals(Transform zone, Transform factoryRoot)
        {
            Renderer[] all = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            int remaining = 0;
            for (int i = 0; i < all.Length; i++)
            {
                Renderer r = all[i];
                if (r == null || !r.enabled) continue;
                if (r.transform.IsChildOf(zone)) continue;
                bool isParticle = false;
                {
                    string tn = r.GetType().Name;
                    isParticle = tn.IndexOf("Particle", StringComparison.Ordinal) >= 0 || tn.IndexOf("Trail", StringComparison.Ordinal) >= 0 || tn.IndexOf("Line", StringComparison.Ordinal) >= 0;
                }
                bool factoryChild = factoryRoot != null && r.transform.IsChildOf(factoryRoot);
                bool unitChild = r.GetComponentInParent<P1Unit>() != null;
                if (!isParticle && factoryChild) continue;
                if (!isParticle && unitChild) continue;
                if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer) && !isParticle) continue;
                // Hide every legacy map renderer globally (old map art, showcase houses, old terrain tiles, health-bar
                // meshes and old VFX). This is runtime-visual only: colliders, gameplay components and unit/factory
                // renderers are untouched. The gold sample zone and its far ground apron are the sole environment.
                r.enabled = false;
                if (!isParticle) LegacyHiddenRenderers++;
            }
            // diagnostic: enabled mesh renderers still visible that are not ours (should be factory children + units)
            for (int i = 0; i < all.Length; i++)
            {
                Renderer r = all[i];
                if (r == null || !r.enabled) continue;
                if (r.transform.IsChildOf(zone)) continue;
                if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
                remaining++;
                if (remaining <= 16)
                {
                    bool fchild = factoryRoot != null && r.transform.IsChildOf(factoryRoot);
                    bool uchild = r.GetComponentInParent<P1Unit>() != null;
                    Transform pt = r.transform.parent;
                    Bounds b = r.bounds;
                    Note("REMAIN " + (pt != null ? pt.name : "-") + "/" + r.gameObject.name + " factory=" + fchild + " unit=" + uchild + " pos=" + b.center.ToString("F1") + " size=" + b.size.ToString("F1"));
                }
            }
            Note("LEGACY_HIDDEN_RENDERERS " + LegacyHiddenRenderers + " remaining=" + remaining + " (runtime visual only; colliders/functions untouched)");
        }

        /// <summary>Capture-time helper: suppress pooled/transient VFX renderers (e.g. chimney smoke) outside the gold zone.</summary>
        public static int HideTransientVfx()
        {
            int n = 0;
            Renderer[] all = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                Renderer r = all[i];
                if (r == null || !r.enabled) continue;
                if (zoneRoot != null && r.transform.IsChildOf(zoneRoot)) continue;
                string tn = r.GetType().Name;
                bool vfx = tn.IndexOf("Particle", StringComparison.Ordinal) >= 0 || tn.IndexOf("Trail", StringComparison.Ordinal) >= 0 || tn.IndexOf("Line", StringComparison.Ordinal) >= 0;
                if (!vfx) continue;
                r.enabled = false; n++;
            }
            return n;
        }

        // ------------------------------------------------------------------ V14 factory restyle (runtime material swap only)
        private static void StyleFactory(Transform factoryRoot)
        {
            if (factoryRoot == null) { Note("FACTORY_ROOT_NULL"); return; }
            Renderer[] rs = factoryRoot.GetComponentsInChildren<Renderer>(true);
            int styled = 0;
            for (int i = 0; i < rs.Length; i++)
            {
                Renderer r = rs[i];
                if (r == null || !r.enabled) continue;
                string rn = r.gameObject.name;
                string mn = r.sharedMaterial != null ? CleanMatName(r.sharedMaterial.name) : "";
                Material nm = null;
                if (mn.StartsWith("R6V14_", StringComparison.Ordinal) || rn.StartsWith("R63_", StringComparison.Ordinal))
                {
                    if (mn == "R6V14_Concrete" || rn == "R63_Concrete") nm = MatFactoryConcrete();
                    else if (mn == "R6V14_Brick" || rn == "R63_Brick") nm = MatFactoryBrick();
                    else if (mn == "R6V14_CorrugatedWall" || rn == "R63_WallSteel") nm = MatFactoryWallSteel();
                    else if (mn == "R6V14_Roof" || rn == "R63_Roof") nm = MatFactoryRoof();
                    else if (mn == "R6V14_SteelStructure" || rn == "R63_Structure") nm = MatFactorySteel();
                    else if (mn == "R6V14_Galvanized" || rn == "R63_Galv") nm = MatFactoryGalv();
                    else if (mn == "R6V14_Glass" || rn == "R63_Glass") nm = MatGlass();
                    else if (mn == "R6V14_SafetyYellow" || rn == "R63_SafetyYellow") nm = MatFactoryYellow();
                    else if (mn == "R6V14_DarkOpening" || rn == "R63_DarkOpening") nm = MatFactoryDark();
                }
                if (nm != null)
                {
                    Material[] arr = r.sharedMaterials;
                    for (int k = 0; k < arr.Length; k++) arr[k] = nm;
                    r.sharedMaterials = arr;
                    styled++;
                }
            }
            FactoryStyledRenderers = styled;
            Note("STYLE_FACTORY_V14 renderers=" + styled);
        }

        // ------------------------------------------------------------------ main entry
        public static GameObject Build(P1BattleManager mgr, Transform factoryRoot)
        {
            if (Built && zoneRoot != null) return zoneRoot.gameObject;
            Built = true;
            SpawnedInstances = 0; SpawnFailures = 0; LegacyHiddenRenderers = 0; FactoryStyledRenderers = 0; serial = 0;
            Notes.Clear();
            GameObject zgo = new GameObject(ZoneName);
            zoneRoot = zgo.transform;
            if (mgr != null) zoneRoot.SetParent(mgr.transform, false);
            zoneRoot.position = Vector3.zero;
            zoneRoot.rotation = Quaternion.identity;
            zoneRoot.localScale = Vector3.one;

            StyleFactory(factoryRoot);
            HideLegacyVisuals(zoneRoot, factoryRoot);

            BuildGround(zoneRoot);
            BuildHouse(zoneRoot);
            BuildRuin(zoneRoot);
            BuildRocks(zoneRoot);
            BuildTrees(zoneRoot);
            BuildShrubs(zoneRoot);
            BuildFactoryProps(zoneRoot);

            Note("SPAWN instanced=" + SpawnedInstances + " failures=" + SpawnFailures + " ground_verts=" + GroundVerts + " ground_tris=" + GroundTris);
            Debug.Log("[R2_GOLD] built instances=" + SpawnedInstances + " failed=" + SpawnFailures + " legacyHidden=" + LegacyHiddenRenderers + " factoryStyled=" + FactoryStyledRenderers + " groundTris=" + GroundTris + " notes=" + string.Join(" | ", Notes.ToArray()));
            return zgo;
        }

        // ------------------------------------------------------------------ ground mesh
        private static void BuildGround(Transform parent)
        {
            const int nx = 240, nz = 216;
            const float x0 = -32f, x1 = 88f, z0 = -40f, z1 = 68f;
            float dx = (x1 - x0) / nx, dz = (z1 - z0) / nz;
            Vector3[] verts = new Vector3[(nx + 1) * (nz + 1)];
            Vector3[] norms = new Vector3[verts.Length];
            Vector2[] uvs = new Vector2[verts.Length];
            for (int j = 0; j <= nz; j++)
            {
                float z = z0 + j * dz;
                for (int i = 0; i <= nx; i++)
                {
                    float x = x0 + i * dx;
                    int idx = j * (nx + 1) + i;
                    float h = HeightAt(x, z);
                    verts[idx] = new Vector3(x, h, z);
                    float hL = HeightAt(x - 0.3f, z), hR = HeightAt(x + 0.3f, z);
                    float hD = HeightAt(x, z - 0.3f), hU = HeightAt(x, z + 0.3f);
                    norms[idx] = new Vector3(hL - hR, 0.6f, hD - hU).normalized;
                    uvs[idx] = new Vector2((x - WorldRect.x) / WorldRect.z, (z - WorldRect.y) / WorldRect.w);
                }
            }
            int[] tris = new int[nx * nz * 6];
            int t = 0;
            for (int j = 0; j < nz; j++)
            {
                for (int i = 0; i < nx; i++)
                {
                    int a = j * (nx + 1) + i, b = a + 1, c = a + nx + 1, d = c + 1;
                    tris[t++] = a; tris[t++] = c; tris[t++] = b;
                    tris[t++] = b; tris[t++] = c; tris[t++] = d;
                }
            }
            Mesh mesh = new Mesh();
            mesh.name = "R2_GroundR2_MacroDetail";
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.vertices = verts; mesh.normals = norms; mesh.uv = uvs; mesh.triangles = tris;
            mesh.RecalculateBounds();
            GroundVerts = verts.Length; GroundTris = tris.Length / 3;

            Shader sh = Shader.Find("GreyRidge/GroundR2");
            Material gm;
            if (sh != null)
            {
                gm = new Material(sh);
                gm.name = "R2_GroundR2_Material";
                SetTexProp(gm, "_Albedo", "GroundR2_Albedo");
                SetTexProp(gm, "_NormalMap", "GroundR2_NormalGL");
                SetTexProp(gm, "_ARM", "GroundR2_ARM");
                SetTexProp(gm, "_Control", "GroundR2_Control");
                SetTexProp(gm, "_DetailGrass", "Detail_Grass_diff"); SetTexProp(gm, "_DetailGrassN", "Detail_Grass_nor_gl");
                SetTexProp(gm, "_DetailGravel", "Detail_Gravel_diff"); SetTexProp(gm, "_DetailGravelN", "Detail_Gravel_nor_gl");
                SetTexProp(gm, "_DetailMud", "Detail_Mud_diff"); SetTexProp(gm, "_DetailMudN", "Detail_Mud_nor_gl");
                SetTexProp(gm, "_DetailLitter", "Detail_Litter_diff"); SetTexProp(gm, "_DetailLitterN", "Detail_Litter_nor_gl");
                gm.SetVector("_WorldRect", WorldRect);
                gm.SetVector("_DetailTiles", new Vector4(0.42f, 0.55f, 0.50f, 0.36f));
                gm.SetVector("_MeanGrass", new Vector4(0.2951f, 0.2512f, 0.1228f, 1f));
                gm.SetVector("_MeanGravel", new Vector4(0.1918f, 0.0992f, 0.0511f, 1f));
                gm.SetVector("_MeanMud", new Vector4(0.0814f, 0.0296f, 0.0118f, 1f));
                gm.SetVector("_MeanLitter", new Vector4(0.3912f, 0.2443f, 0.1170f, 1f));
                gm.SetFloat("_DetailStrength", 0.95f);
                gm.SetFloat("_NormalStrength", 1.05f);
                gm.SetFloat("_DetailNormalStrength", 0.55f);
                gm.SetVector("_DetailFade", new Vector4(130f, 320f, 0f, 0f));
                gm.SetFloat("_AmbientScale", 0.95f);
                gm.SetColor("_BaseColor", Color.white);
                Note("GROUND_SHADER GreyRidge/GroundR2");
            }
            else
            {
                Note("GROUND_SHADER_FALLBACK Lit (GRGroundR2 not found)");
                gm = new Material(LitShader());
                gm.name = "R2_GroundR2_Fallback";
                Texture2D a = Tex("GroundR2_Albedo");
                if (a != null && gm.HasProperty("_BaseMap")) gm.SetTexture("_BaseMap", a);
            }
            GameObject go = new GameObject("R2_GroundR2_MacroDetail");
            go.transform.SetParent(parent, false);
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = gm;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = true;

            // Far terrain apron: same material, 3cm below the detailed inner mesh, covers the horizon so legacy
            // terrain tiles never show behind the gold sample. Macro map clamps at its edges and is fog-softened.
            const int onx = 150, onz = 170;
            const float ox0 = -100f, ox1 = 160f, oz0 = -140f, oz1 = 150f;
            float odx = (ox1 - ox0) / onx, odz = (oz1 - oz0) / onz;
            Vector3[] ov = new Vector3[(onx + 1) * (onz + 1)];
            Vector3[] on = new Vector3[ov.Length];
            Vector2[] ouv = new Vector2[ov.Length];
            // apron uses edge-clamped terrain height so the horizon stays a flat continuation of the gold-sample field
            // instead of reproducing the legacy terrain hills outside the detailed inner mesh.
            for (int j = 0; j <= onz; j++)
            {
                float z = oz0 + j * odz;
                for (int i = 0; i <= onx; i++)
                {
                    float x = ox0 + i * odx;
                    int idx = j * (onx + 1) + i;
                    ov[idx] = new Vector3(x, ApronHeight(x, z) - 0.03f, z);
                    float hL = ApronHeight(x - 0.6f, z), hR = ApronHeight(x + 0.6f, z);
                    float hD = ApronHeight(x, z - 0.6f), hU = ApronHeight(x, z + 0.6f);
                    on[idx] = new Vector3(hL - hR, 1.2f, hD - hU).normalized;
                    ouv[idx] = new Vector2((x - WorldRect.x) / WorldRect.z, (z - WorldRect.y) / WorldRect.w);
                }
            }
            int[] otris = new int[onx * onz * 6];
            int ot = 0;
            for (int j = 0; j < onz; j++)
            {
                for (int i = 0; i < onx; i++)
                {
                    int a = j * (onx + 1) + i, b = a + 1, c = a + onx + 1, d = c + 1;
                    otris[ot++] = a; otris[ot++] = c; otris[ot++] = b;
                    otris[ot++] = b; otris[ot++] = c; otris[ot++] = d;
                }
            }
            Mesh outer = new Mesh();
            outer.name = "R2_GroundR2_FarApron";
            outer.indexFormat = IndexFormat.UInt32;
            outer.vertices = ov; outer.normals = on; outer.uv = ouv; outer.triangles = otris;
            outer.RecalculateBounds();
            GameObject go2 = new GameObject("R2_GroundR2_FarApron");
            go2.transform.SetParent(parent, false);
            MeshFilter mf2 = go2.AddComponent<MeshFilter>();
            mf2.sharedMesh = outer;
            MeshRenderer mr2 = go2.AddComponent<MeshRenderer>();
            mr2.sharedMaterial = gm;
            mr2.shadowCastingMode = ShadowCastingMode.Off;
            mr2.receiveShadows = true;
        }

        private static float ApronHeight(float x, float z)
        {
            float cx = Mathf.Clamp(x, -32f, 88f), cz = Mathf.Clamp(z, -40f, 68f);
            float edge = HeightAt(cx, cz);
            float flat = HeightAt(29f, 15f);
            float ox = Mathf.Max(0f, Mathf.Max(-32f - x, x - 88f));
            float oz = Mathf.Max(0f, Mathf.Max(-40f - z, z - 68f));
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Sqrt(ox * ox + oz * oz) / 32f));
            // follow the detailed inner terrain exactly at the seam, then ease out to a flat field-level plain so the
            // distant apron never forms terraced ring hills.
            return Mathf.Lerp(edge, flat, t);
        }

        private static void SetTexProp(Material m, string prop, string texName)
        {
            if (!m.HasProperty(prop)) return;
            Texture2D t = Tex(texName);
            if (t == null) Note("MISS_TEX " + texName); else m.SetTexture(prop, t);
        }

        // ------------------------------------------------------------------ rocks (15 unique scans, no repeated scaling of one rock)
        private static void BuildRocks(Transform parent)
        {
            GameObject grp = new GameObject("R2_Rocks_Outcrop");
            grp.transform.SetParent(parent, false);
            Transform p = grp.transform;
            Spawn(p, "boulder_nama_b", 41.25f, 8.55f, 22f, 1.26f, 0.34f, true);
            Spawn(p, "rock_face", 43.55f, 9.65f, 96f, 0.94f, 0.42f, true);
            Spawn(p, "boulder_nama_a", 43.25f, 7.20f, 114f, 1.12f, 0.26f, true);
            Spawn(p, "boulder_hero", 40.25f, 9.95f, -42f, 1.36f, 0.22f, true);
            Spawn(p, "rock_m01_01", 42.95f, 10.65f, 70f, 0.82f, 0.24f, true);
            Spawn(p, "rock_m01_02", 39.25f, 7.15f, 160f, 0.72f, 0.22f, true);
            Spawn(p, "rock_m01_03", 38.85f, 9.75f, 24f, 0.92f, 0.20f, true);
            Spawn(p, "rock_m01_04", 44.45f, 6.25f, 212f, 0.70f, 0.17f, true);
            Spawn(p, "rock_m01_05", 42.35f, 6.05f, 125f, 0.62f, 0.15f, true);
            Spawn(p, "rock_m01_06", 44.95f, 11.15f, 300f, 0.68f, 0.19f, true);
            Spawn(p, "rock_m02_07", 40.65f, 6.20f, 46f, 0.90f, 0.17f, true);
            Spawn(p, "rock_m02_08", 39.75f, 11.75f, 96f, 1.00f, 0.12f, true);
            Spawn(p, "rock_m02_09", 43.35f, 11.85f, 250f, 0.92f, 0.15f, true);
            Spawn(p, "rock_m02_10", 45.35f, 8.35f, 16f, 0.80f, 0.19f, true);
            Spawn(p, "rock_m02_11", 41.35f, 11.55f, 176f, 0.58f, 0.11f, true);
            Spawn(p, "rock_m02_12", 37.95f, 8.10f, 222f, 0.76f, 0.12f, true);
            Spawn(p, "rock_m02_13", 45.60f, 10.25f, 305f, 0.68f, 0.15f, true);
            // All 17 rock scans are unique single instances (no repeated scaled copy for the outcrop).
        }

        // ------------------------------------------------------------------ trees (all CC0 scans; dead trees are scanned trunk+branch skeletons)
        private static void BuildTrees(Transform parent)
        {
            GameObject grp = new GameObject("R2_Trees_Forest");
            grp.transform.SetParent(parent, false);
            Transform p = grp.transform;
            // main broadleaf grove around (46.8, 15.8)
            Spawn(p, "tree_jacaranda", 48.60f, 13.20f, 20f, 0.85f, 0.10f, false);
            Spawn(p, "tree_oak_a", 45.40f, 13.90f, 110f, 0.94f, 0.10f, false);
            Spawn(p, "tree_oak_b", 49.60f, 18.00f, 250f, 1.00f, 0.10f, false);
            Spawn(p, "tree_oak_b", 43.90f, 17.30f, 30f, 0.82f, 0.10f, false);
            Spawn(p, "tree_acacia", 50.90f, 14.60f, 60f, 1.05f, 0.10f, false);
            Spawn(p, "tree_acacia", 43.10f, 12.70f, 200f, 0.92f, 0.10f, false);
            // west / east / south / north conifers
            Spawn(p, "tree_fir_a", 55.20f, 12.50f, 10f, 0.72f, 0.12f, false);
            Spawn(p, "tree_fir_c", 57.50f, 16.80f, 80f, 0.90f, 0.12f, false);
            Spawn(p, "tree_fir_c", 52.80f, 6.20f, 150f, 0.78f, 0.12f, false);
            Spawn(p, "tree_fir_a", 59.40f, 10.50f, 220f, 0.62f, 0.12f, false);
            Spawn(p, "tree_fir_a", 57.85f, 9.75f, 60f, 0.88f, 0.12f, false);
            Spawn(p, "tree_fir_c", 53.55f, 15.80f, 310f, 0.92f, 0.12f, false);
            Spawn(p, "tree_fir_a", 60.55f, 14.20f, 140f, 0.82f, 0.12f, false);
            Spawn(p, "tree_fir_c", 55.95f, 18.70f, 20f, 0.95f, 0.12f, false);
            Spawn(p, "tree_fir_a", 51.45f, 11.15f, 265f, 0.78f, 0.12f, false);
            // south forest belt (z < -4)
            Spawn(p, "tree_oak_a", 6.00f, -5.20f, 10f, 0.90f, 0.12f, false);
            Spawn(p, "tree_oak_b", 12.50f, -7.40f, 70f, 0.95f, 0.12f, false);
            Spawn(p, "tree_acacia", 19.20f, -6.00f, 140f, 1.00f, 0.12f, false);
            Spawn(p, "tree_oak_b", 31.60f, -5.80f, 280f, 0.90f, 0.12f, false);
            Spawn(p, "tree_acacia", 38.20f, -7.20f, 40f, 1.08f, 0.12f, false);
            Spawn(p, "tree_oak_b", 44.60f, -6.10f, 110f, 0.95f, 0.12f, false);
            Spawn(p, "tree_fir_a", 51.80f, -5.40f, 180f, 0.70f, 0.12f, false);
            Spawn(p, "tree_fir_c", 58.00f, -7.20f, 240f, 0.95f, 0.12f, false);
            Spawn(p, "tree_oak_b", -4.20f, -6.00f, 55f, 0.90f, 0.12f, false);
            Spawn(p, "tree_acacia", -10.60f, -8.20f, 130f, 1.00f, 0.12f, false);
            // west belt
            Spawn(p, "tree_oak_a", -8.00f, 4.20f, 20f, 0.90f, 0.12f, false);
            Spawn(p, "tree_oak_b", -9.60f, 14.30f, 95f, 0.92f, 0.12f, false);
            Spawn(p, "tree_fir_c", -7.00f, 36.00f, 165f, 0.85f, 0.12f, false);
            // east belt
            Spawn(p, "tree_oak_a", 62.20f, 27.00f, 15f, 0.85f, 0.12f, false);
            Spawn(p, "tree_fir_a", 64.20f, 35.50f, 85f, 0.66f, 0.12f, false);
            Spawn(p, "tree_oak_b", 60.70f, 41.00f, 155f, 0.90f, 0.12f, false);
            // north belt (behind factory, frame backdrop)
            Spawn(p, "tree_fir_c", 20.00f, 48.60f, 115f, 0.82f, 0.12f, false);
            Spawn(p, "tree_oak_b", 28.00f, 48.00f, 185f, 0.88f, 0.12f, false);
            Spawn(p, "tree_acacia", 34.80f, 48.80f, 255f, 1.00f, 0.12f, false);
            Spawn(p, "tree_oak_a", 42.40f, 47.40f, 325f, 0.85f, 0.12f, false);

            // standing dead trees + dead log near the rock outcrop / grove edge
            Spawn(p, "dead_tree_standing_b", 43.85f, 13.25f, 118f, 0.86f, 0.08f, false, "Dead", new Color(0.42f, 0.385f, 0.35f), "R2_DeadTree_A");
            Spawn(p, "dead_tree_standing_c", 41.25f, 15.85f, 262f, 0.78f, 0.08f, false, "Dead", new Color(0.46f, 0.42f, 0.38f), "R2_DeadTree_B");
            Spawn(p, "dead_tree_standing", 47.20f, 10.60f, 40f, 0.95f, 0.08f, false, "Dead", new Color(0.44f, 0.40f, 0.36f), "R2_DeadTree_C");
            Spawn(p, "dead_log", 40.25f, 11.65f, 32f, 1.05f, 0.02f, true);
            Spawn(p, "dead_log", 46.60f, 11.85f, 118f, 0.80f, 0.02f, true);
        }

        // ------------------------------------------------------------------ shrubs / ferns / weeds (CC0 scan geometry)
        private struct ShrubSpec { public string model; public float x, z, scale, yaw; public ShrubSpec(string m, float x, float z, float s, float y) { model = m; this.x = x; this.z = z; scale = s; yaw = y; } }
        private static void BuildShrubs(Transform parent)
        {
            GameObject grp = new GameObject("R2_Shrubs_Undergrowth");
            grp.transform.SetParent(parent, false);
            Transform p = grp.transform;
            ShrubSpec[] a = {
                // house base / steps
                new ShrubSpec("shrub02_a",10.20f,14.80f,0.80f,20f), new ShrubSpec("fern_b",11.00f,16.30f,1.00f,80f), new ShrubSpec("shrub02_b",20.60f,13.40f,0.85f,140f),
                new ShrubSpec("bush_rooibos_a",21.10f,8.00f,1.10f,210f), new ShrubSpec("fern_a",12.40f,6.40f,1.20f,310f), new ShrubSpec("weed_a",14.45f,16.85f,1.50f,30f),
                new ShrubSpec("weed_a",16.20f,17.10f,1.20f,160f), new ShrubSpec("shrub03_a",9.70f,11.80f,1.30f,250f), new ShrubSpec("shrub02_c",18.00f,15.90f,0.65f,70f),
                new ShrubSpec("fern_b",20.20f,10.20f,0.90f,190f), new ShrubSpec("weed_a",18.40f,16.60f,1.30f,260f),
                // ruin wall feet + rubble
                new ShrubSpec("shrub02_b",24.40f,11.80f,0.90f,50f), new ShrubSpec("fern_b",25.10f,15.30f,1.10f,120f), new ShrubSpec("bush_rooibos_b",33.60f,10.10f,1.10f,200f),
                new ShrubSpec("shrub02_a",34.20f,14.00f,0.70f,290f), new ShrubSpec("weed_a",31.80f,15.10f,1.50f,15f), new ShrubSpec("weed_a",28.40f,15.60f,1.30f,95f),
                new ShrubSpec("fern_a",26.80f,8.20f,1.20f,170f), new ShrubSpec("bush_rooibos_c",31.40f,7.00f,1.20f,240f), new ShrubSpec("shrub03_a",27.20f,16.40f,1.40f,330f),
                new ShrubSpec("weed_a",30.10f,14.40f,1.25f,60f),
                // rock outcrop base
                new ShrubSpec("bush_rooibos_a",39.30f,10.70f,1.25f,10f), new ShrubSpec("shrub02_c",39.90f,11.60f,0.62f,75f), new ShrubSpec("fern_b",40.60f,11.40f,1.10f,145f),
                new ShrubSpec("shrub02_b",44.90f,11.70f,0.80f,220f), new ShrubSpec("bush_rooibos_b",45.20f,7.60f,1.20f,300f), new ShrubSpec("fern_a",38.40f,7.40f,1.25f,25f),
                new ShrubSpec("weed_a",41.00f,5.60f,1.40f,110f), new ShrubSpec("shrub03_a",42.60f,5.40f,1.40f,185f),
                // main grove floor
                new ShrubSpec("shrub02_a",44.20f,16.80f,0.85f,35f), new ShrubSpec("shrub02_c",49.80f,17.80f,0.70f,110f), new ShrubSpec("bush_rooibos_a",44.60f,19.40f,1.20f,190f),
                new ShrubSpec("fern_b",48.90f,19.70f,1.15f,265f), new ShrubSpec("shrub02_b",51.70f,14.60f,0.90f,340f), new ShrubSpec("fern_a",45.40f,12.00f,1.10f,55f),
                new ShrubSpec("shrub03_a",43.20f,14.00f,1.25f,130f), new ShrubSpec("weed_a",47.40f,11.60f,1.40f,205f), new ShrubSpec("bush_rooibos_c",50.40f,12.20f,1.20f,280f),
                // road shoulders / verges
                new ShrubSpec("weed_a",22.80f,19.60f,1.50f,10f), new ShrubSpec("weed_a",23.50f,19.90f,1.30f,95f), new ShrubSpec("bush_rooibos_b",24.70f,24.70f,1.10f,170f),
                new ShrubSpec("fern_b",26.60f,24.40f,1.00f,245f), new ShrubSpec("shrub02_a",31.00f,25.00f,0.70f,320f), new ShrubSpec("weed_a",32.40f,23.90f,1.40f,35f),
                new ShrubSpec("shrub03_a",34.50f,24.60f,1.30f,110f), new ShrubSpec("fern_a",43.80f,24.80f,1.20f,185f), new ShrubSpec("bush_rooibos_a",46.20f,24.90f,1.15f,260f),
                new ShrubSpec("shrub02_b",49.50f,25.10f,0.75f,335f), new ShrubSpec("weed_a",52.60f,25.40f,1.50f,50f), new ShrubSpec("fern_b",9.80f,23.80f,1.05f,125f),
                new ShrubSpec("shrub02_c",5.50f,23.60f,0.70f,200f), new ShrubSpec("weed_a",2.80f,20.00f,1.40f,275f), new ShrubSpec("bush_rooibos_c",55.20f,24.60f,1.20f,350f),
                // forest edge
                new ShrubSpec("shrub02_c",7.20f,-3.80f,0.85f,15f), new ShrubSpec("fern_b",12.50f,-4.20f,1.25f,90f), new ShrubSpec("shrub02_a",19.20f,-3.00f,0.90f,165f),
                new ShrubSpec("bush_rooibos_a",25.40f,-3.60f,1.25f,240f), new ShrubSpec("fern_a",16.20f,-1.80f,1.20f,315f), new ShrubSpec("shrub02_b",33.00f,-2.20f,0.90f,30f),
                new ShrubSpec("shrub02_c",41.00f,-2.40f,0.80f,105f), new ShrubSpec("fern_b",47.80f,-2.00f,1.10f,180f), new ShrubSpec("bush_rooibos_b",53.80f,-2.60f,1.20f,255f),
                new ShrubSpec("shrub02_a",59.00f,-3.00f,0.85f,330f), new ShrubSpec("fern_a",64.00f,-2.00f,1.20f,45f), new ShrubSpec("shrub03_a",29.00f,-2.20f,1.25f,120f),
                new ShrubSpec("bush_rooibos_c",36.20f,-1.80f,1.15f,195f), new ShrubSpec("fern_b",50.50f,-0.50f,1.10f,270f),
                // factory front landscape strip (low planting, clear of doors/apron)
                new ShrubSpec("shrub02_a",28.80f,26.20f,0.75f,20f), new ShrubSpec("fern_b",29.60f,26.40f,1.00f,95f), new ShrubSpec("bush_rooibos_a",45.80f,26.80f,1.20f,170f),
                new ShrubSpec("shrub02_b",46.60f,27.20f,0.80f,245f), new ShrubSpec("weed_a",27.40f,25.20f,1.40f,320f), new ShrubSpec("fern_a",47.40f,28.40f,1.10f,35f),
                new ShrubSpec("shrub03_a",24.00f,26.00f,1.30f,110f), new ShrubSpec("bush_rooibos_b",25.10f,25.70f,1.10f,185f),
            };
            for (int i = 0; i < a.Length; i++)
                Spawn(p, a[i].model, a[i].x, a[i].z, a[i].yaw, a[i].scale, 0.02f, false);
        }

        // ------------------------------------------------------------------ V14 exterior industrial props (does not touch V14 components)
        private static void BuildFactoryProps(Transform parent)
        {
            GameObject grp = new GameObject("R2_FactoryProps");
            grp.transform.SetParent(parent, false);
            Transform p = grp.transform;
            BuildTank(p, 32.35f, 29.60f, 5.30f, 1.15f);
            BuildTank(p, 32.55f, 33.00f, 4.85f, 1.15f);
            BuildTankPipes(p);
            BuildCrateCluster(p, 35.45f, 27.10f);
            BuildBarrelCluster(p, 40.05f, 27.35f);
            BuildLampPost(p, 35.95f, 26.35f, -1f);
            BuildLampPost(p, 40.65f, 26.30f, -1f);
            BuildElectricalCabinet(p, 41.15f, 28.15f);
            BuildLoadingDock(p, 42.55f, 31.50f);
        }

        private static void BuildTank(Transform parent, float x, float z, float h, float r)
        {
            float gy = HeightAt(x, z);
            GameObject go = new GameObject("R2_Tank_" + Mathf.RoundToInt(z * 10f));
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, gy, z);
            P1Round6Art.Kit pad = new P1Round6Art.Kit(), shell = new P1Round6Art.Kit(), metal = new P1Round6Art.Kit();
            pad.Cylinder(new Vector3(0f, -0.25f, 0f), new Vector3(0f, 0.34f, 0f), r + 0.30f, r + 0.26f, 26, Color.white, 1f, true);
            shell.Cylinder(new Vector3(0f, 0.30f, 0f), new Vector3(0f, h, 0f), r, r, 30, Color.white, 0.55f, false);
            shell.Cylinder(new Vector3(0f, h, 0f), new Vector3(0f, h + 0.55f, 0f), r, r * 0.46f, 30, Color.white, 0.55f, true);
            metal.Cylinder(new Vector3(0f, 1.55f, 0f), new Vector3(0f, 1.64f, 0f), r + 0.025f, r + 0.025f, 30, Color.white, 1f, false);
            metal.Cylinder(new Vector3(0f, h * 0.62f, 0f), new Vector3(0f, h * 0.62f + 0.09f, 0f), r + 0.025f, r + 0.025f, 30, Color.white, 1f, false);
            metal.Cylinder(new Vector3(0f, h + 0.50f, 0f), new Vector3(0f, h + 0.28f, 0f), 0.15f, 0.15f, 12, Color.white, 1f, true);
            metal.Cylinder(new Vector3(0f, h + 0.50f, 0f), new Vector3(0f, h + 0.95f, 0f), 0.15f, 0.15f, 12, Color.white, 1f, true);
            // ladder on the south face (towards the gold-sample cameras)
            float lz = -(r + 0.09f);
            for (int s = -1; s <= 1; s += 2)
                metal.Box(new Vector3(s * 0.24f, (0.45f + h + 0.25f) * 0.5f, lz), new Vector3(0.045f, h + 0.20f, 0.045f), Quaternion.identity, Color.white, 1f);
            for (int k = 0; k < 12; k++)
                metal.Cylinder(new Vector3(-0.24f, 0.62f + k * 0.385f, lz), new Vector3(0.24f, 0.62f + k * 0.385f, lz), 0.022f, 0.022f, 6, Color.white, 1f, true);
            // top handrail loop
            for (int k = 0; k < 12; k++)
            {
                float ang = k * Mathf.PI * 2f / 12f;
                float ang2 = (k + 1) * Mathf.PI * 2f / 12f;
                metal.Cylinder(new Vector3(Mathf.Cos(ang) * (r + 0.02f), h + 0.95f, Mathf.Sin(ang) * (r + 0.02f)),
                    new Vector3(Mathf.Cos(ang2) * (r + 0.02f), h + 0.95f, Mathf.Sin(ang2) * (r + 0.02f)), 0.03f, 0.03f, 5, Color.white, 1f, true);
            }
            KitObj(go.transform, "R2_Tank_Pad", pad, MatFactoryConcrete());
            KitObj(go.transform, "R2_Tank_Shell", shell, MatTankShell());
            KitObj(go.transform, "R2_Tank_Metal", metal, MatFactoryGalv());
        }

        private static void BuildTankPipes(Transform parent)
        {
            P1Round6Art.Kit k = new P1Round6Art.Kit();
            float[] tz = { 29.60f, 33.00f }; float[] ty = { 1.35f, 2.15f };
            for (int i = 0; i < 2; i++)
            {
                float x0 = 32.35f + 1.12f + (i == 1 ? 0.2f : 0f), x1 = 34.08f;
                float y = HeightAt(32.4f, tz[i]) + ty[i];
                k.Cylinder(new Vector3(x0, y, tz[i]), new Vector3(x1, y, tz[i]), 0.105f, 0.105f, 12, Color.white, 1f, true);
                k.Cylinder(new Vector3(33.75f, y, tz[i]), new Vector3(33.75f, y - 0.55f, tz[i]), 0.105f, 0.105f, 10, Color.white, 1f, true);
            }
            // overhead pipe bridge along west wall linking both tanks
            float wy = HeightAt(33f, 31f) + 4.15f;
            k.Cylinder(new Vector3(32.55f, wy, 29.3f), new Vector3(32.55f, wy, 33.4f), 0.075f, 0.075f, 10, Color.white, 1f, true);
            k.Cylinder(new Vector3(32.55f, wy, 29.3f), new Vector3(34.08f, wy, 29.3f), 0.075f, 0.075f, 10, Color.white, 1f, true);
            KitObj(parent, "R2_Tank_Pipes", k, MatPipe());
        }

        private static void BuildCrateCluster(Transform parent, float x, float z)
        {
            float gy = HeightAt(x, z);
            GameObject go = new GameObject("R2_Crates"); go.transform.SetParent(parent, false); go.transform.position = new Vector3(x, gy, z);
            P1Round6Art.Kit k = new P1Round6Art.Kit();
            System.Random rnd = new System.Random(7102);
            float[,] data = { { 0f, 0.42f, 0f, 0.86f, 0.74f, 0.82f, 8f }, { 1.0f, 0.40f, 0.1f, 0.90f, 0.70f, 0.75f, -12f }, { -0.02f, 1.02f, 0.02f, 0.72f, 0.56f, 0.68f, 20f }, { 0.45f, 0.34f, -0.95f, 1.10f, 0.62f, 0.80f, 5f } };
            for (int i = 0; i < data.GetLength(0); i++)
            {
                Vector3 c = new Vector3(data[i, 0], data[i, 1], data[i, 2]);
                Quaternion q = Quaternion.Euler(0f, data[i, 6], 0f);
                Vector3 sz = new Vector3(data[i, 3], data[i, 4], data[i, 5]);
                k.BevelBox(c, sz, q, Color.white, 1.0f, 0.025f);
                // corner battens + braces so crates read as timber shipping crates
                for (int sx = -1; sx <= 1; sx += 2) for (int szn = -1; szn <= 1; szn += 2)
                    k.Box(c + q * new Vector3(sx * (sz.x * 0.5f - 0.04f), 0f, szn * (sz.z * 0.5f - 0.04f)), new Vector3(0.075f, sz.y + 0.015f, 0.075f), q, Color.white, 1.0f);
                k.Box(c + q * new Vector3(0f, sz.y * 0.5f - 0.07f, 0f), new Vector3(sz.x + 0.01f, 0.08f, 0.07f), q, Color.white, 1.0f);
                k.Box(c + q * new Vector3(0f, -sz.y * 0.5f + 0.07f, 0f), new Vector3(sz.x + 0.01f, 0.08f, 0.07f), q, Color.white, 1.0f);
            }
            // pallet under the ground row
            for (int b = 0; b < 5; b++)
                k.Box(new Vector3(-0.1f + b * 0.26f, 0.055f, 0.02f), new Vector3(0.17f, 0.05f, 1.05f), Quaternion.identity, Color.white, 1.0f);
            for (int b = 0; b < 3; b++)
                k.Box(new Vector3(-0.1f, 0.025f, -0.42f + b * 0.42f), new Vector3(1.25f, 0.05f, 0.10f), Quaternion.identity, Color.white, 1.0f);
            KitObj(go.transform, "R2_Crates_Mesh", k, MatCrate());
        }

        private static void BuildBarrelCluster(Transform parent, float x, float z)
        {
            float gy = HeightAt(x, z);
            GameObject go = new GameObject("R2_Barrels"); go.transform.SetParent(parent, false); go.transform.position = new Vector3(x, gy, z);
            P1Round6Art.Kit blue = new P1Round6Art.Kit(), rust = new P1Round6Art.Kit(), ring = new P1Round6Art.Kit();
            Vector3[] c = { new Vector3(0f, 0f, 0f), new Vector3(0.62f, 0f, 0.15f), new Vector3(0.30f, 0f, 0.62f), new Vector3(-0.52f, 0f, 0.38f) };
            for (int i = 0; i < c.Length; i++)
            {
                P1Round6Art.Kit k = (i % 2 == 0) ? blue : rust;
                float r = 0.29f, h = 0.88f;
                k.Cylinder(c[i] + new Vector3(0f, 0.02f, 0f), c[i] + new Vector3(0f, h, 0f), r, r, 18, Color.white, 0.9f, true);
                ring.Cylinder(c[i] + new Vector3(0f, 0.24f, 0f), c[i] + new Vector3(0f, 0.28f, 0f), r + 0.018f, r + 0.018f, 18, Color.white, 1f, false);
                ring.Cylinder(c[i] + new Vector3(0f, 0.61f, 0f), c[i] + new Vector3(0f, 0.65f, 0f), r + 0.018f, r + 0.018f, 18, Color.white, 1f, false);
                k.Cylinder(c[i] + new Vector3(0f, h, 0f), c[i] + new Vector3(0f, h + 0.035f, 0f), 0.07f, 0.07f, 8, Color.white, 1f, true);
            }
            KitObj(go.transform, "R2_Barrels_Blue", blue, MatBarrelBlue());
            KitObj(go.transform, "R2_Barrels_Rust", rust, MatBarrelRust());
            KitObj(go.transform, "R2_Barrels_Rings", ring, MatPipe());
        }

        private static void BuildLampPost(Transform parent, float x, float z, float armDirZ)
        {
            float gy = HeightAt(x, z);
            GameObject go = new GameObject("R2_Lamp"); go.transform.SetParent(parent, false); go.transform.position = new Vector3(x, gy, z);
            P1Round6Art.Kit baseK = new P1Round6Art.Kit(), pole = new P1Round6Art.Kit(), head = new P1Round6Art.Kit();
            baseK.Cylinder(new Vector3(0f, -0.15f, 0f), new Vector3(0f, 0.28f, 0f), 0.20f, 0.16f, 12, Color.white, 1f, true);
            pole.Cylinder(new Vector3(0f, 0.24f, 0f), new Vector3(0f, 5.15f, 0f), 0.085f, 0.055f, 12, Color.white, 1f, true);
            pole.Box(new Vector3(0f, 5.08f, armDirZ * 0.44f), new Vector3(0.075f, 0.075f, 0.98f), Quaternion.identity, Color.white, 1f);
            head.BevelBox(new Vector3(0f, 5.00f, armDirZ * 0.92f), new Vector3(0.34f, 0.12f, 0.46f), Quaternion.Euler(armDirZ * 8f, 0f, 0f), Color.white, 1f, 0.02f);
            KitObj(go.transform, "R2_Lamp_Base", baseK, MatFactoryConcrete());
            KitObj(go.transform, "R2_Lamp_Pole", pole, MatFactoryGalv());
            KitObj(go.transform, "R2_Lamp_Head", head, MatFactorySteel());
        }

        private static void BuildElectricalCabinet(Transform parent, float x, float z)
        {
            float gy = HeightAt(x, z);
            GameObject go = new GameObject("R2_ElectricalCabinet"); go.transform.SetParent(parent, false); go.transform.position = new Vector3(x, gy, z);
            P1Round6Art.Kit pad = new P1Round6Art.Kit(), cab = new P1Round6Art.Kit(), dark = new P1Round6Art.Kit();
            pad.BevelBox(new Vector3(0f, 0.08f, 0f), new Vector3(1.35f, 0.28f, 0.78f), Quaternion.identity, Color.white, 0.8f, 0.03f);
            cab.BevelBox(new Vector3(0f, 0.92f, 0f), new Vector3(1.05f, 1.42f, 0.50f), Quaternion.identity, Color.white, 1.0f, 0.025f);
            cab.Box(new Vector3(0f, 1.68f, 0f), new Vector3(1.14f, 0.07f, 0.58f), Quaternion.identity, Color.white, 1.0f);
            dark.Box(new Vector3(0f, 0.95f, -0.262f), new Vector3(0.72f, 0.95f, 0.02f), Quaternion.identity, Color.white, 1.0f);
            dark.Box(new Vector3(-0.22f, 0.52f, 0.30f), new Vector3(0.07f, 0.70f, 0.07f), Quaternion.identity, Color.white, 1.0f);
            dark.Box(new Vector3(0.16f, 0.52f, 0.30f), new Vector3(0.05f, 0.70f, 0.05f), Quaternion.identity, Color.white, 1.0f);
            KitObj(go.transform, "R2_Cab_Pad", pad, MatFactoryConcrete());
            KitObj(go.transform, "R2_Cab_Body", cab, MatFactoryGalv());
            KitObj(go.transform, "R2_Cab_Door", dark, MatFactorySteel());
        }

        private static void BuildLoadingDock(Transform parent, float x, float z)
        {
            float gy = HeightAt(x, z);
            GameObject go = new GameObject("R2_LoadingDock"); go.transform.SetParent(parent, false); go.transform.position = new Vector3(x, gy, z);
            P1Round6Art.Kit conc = new P1Round6Art.Kit(), crate = new P1Round6Art.Kit(), steel = new P1Round6Art.Kit();
            conc.BevelBox(new Vector3(0f, 0.38f, 0f), new Vector3(1.55f, 0.86f, 4.20f), Quaternion.identity, Color.white, 0.7f, 0.05f);
            conc.BevelBox(new Vector3(1.05f, 0.17f, -1.30f), new Vector3(0.75f, 0.44f, 1.25f), Quaternion.identity, Color.white, 0.7f, 0.04f);
            conc.BevelBox(new Vector3(1.42f, 0.04f, -1.30f), new Vector3(0.70f, 0.22f, 1.25f), Quaternion.identity, Color.white, 0.7f, 0.035f);
            steel.Cylinder(new Vector3(0.78f, 0.80f, -2.05f), new Vector3(0.78f, 0.80f, 2.05f), 0.055f, 0.055f, 8, Color.white, 1f, true);
            steel.Cylinder(new Vector3(0.78f, 0.45f, -2.05f), new Vector3(0.78f, 1.42f, -2.05f), 0.05f, 0.05f, 8, Color.white, 1f, true);
            steel.Cylinder(new Vector3(0.78f, 0.45f, 2.05f), new Vector3(0.78f, 1.42f, 2.05f), 0.05f, 0.05f, 8, Color.white, 1f, true);
            // crates on dock top (top y = 0.81)
            crate.BevelBox(new Vector3(-0.1f, 1.22f, 0.85f), new Vector3(0.95f, 0.80f, 0.90f), Quaternion.Euler(0f, 8f, 0f), Color.white, 1.0f, 0.025f);
            crate.BevelBox(new Vector3(-0.15f, 1.18f, -0.35f), new Vector3(0.82f, 0.72f, 0.86f), Quaternion.Euler(0f, -12f, 0f), Color.white, 1.0f, 0.025f);
            crate.BevelBox(new Vector3(-0.12f, 1.96f, 0.80f), new Vector3(0.66f, 0.62f, 0.64f), Quaternion.Euler(0f, 22f, 0f), Color.white, 1.0f, 0.022f);
            KitObj(go.transform, "R2_Dock_Concrete", conc, MatFactoryConcrete());
            KitObj(go.transform, "R2_Dock_Crates", crate, MatCrate());
            KitObj(go.transform, "R2_Dock_PipeRail", steel, MatPipe());
        }
    }
}