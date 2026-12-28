#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GreyRidge.Editor.VisualProduction
{
    /// <summary>
    /// GR-DEV-01 ROUND 3 — V14 ArmorFactory R5.2 real-Unity visual lab (edit-mode URP, real prefab + R5_2/V14 PBR materials including M_BldGalv).
    /// Captures R5.1 from the same real prefab that runtime loads, with:
    ///  - standard / overcast / neutral (controlled material-check) lighting
    ///  - real render-difference proof of which LOD renderer LODGroup draws (isolated-LOD MAD)
    ///  - non-destructive diagnostic shots with fog disabled for far-LOD visibility (flagged per shot)
    /// Usage: Unity.exe -batchmode -projectPath &lt;dev&gt; -executeMethod GreyRidge.Editor.VisualProduction.GRDev01V14R52Lab.RunFromCLI
    ///        -grr52labOut &lt;dir&gt; -grr52labQuality PC -logFile &lt;log&gt;
    /// </summary>
    public static class GRDev01V14R52Lab
    {
        private const string Tag = "[GRDev01R52Lab]";
        private const int W = 1600, H = 900;
        private const string PrefabPath = "Assets/GreyRidge/Art/Resources/P1Buildings/R5_2/ArmorFactory_R5_2.prefab";
        private static string outDir;
        private static string quality = "PC";
        private static int phase;
        private static int tick;
        private static Camera cam;
        private static Light sun, fill;
        private static Volume postFx;
        private static GameObject blueRoot, redRoot;
        private static Bounds blueBounds, redBounds;
        private static readonly List<string> logLines = new List<string>();
        private static readonly List<string> shotReports = new List<string>();

        private struct Shot
        {
            public string name; public int root; public Vector3 offset; public float pitch, yaw, ortho, dist;
            public int lighting; // 0 standard, 1 overcast, 2 neutral
            public bool noFog, diagLod; public int forceLod;
            public Shot(string n, int r, Vector3 off, float p, float y, float o, int li = 0, bool nf = false, bool diag = false, int force = -1, float d = -1f)
            { name = n; root = r; offset = off; pitch = p; yaw = y; ortho = o; lighting = li; noFog = nf; diagLod = diag; forceLod = force; dist = d > 0f ? d : Mathf.Max(30f, o * 3.2f); }
        }

        private static readonly Shot[] Shots = new[]
        {
            new Shot("01_blue_hero_quarter", 0, new Vector3(0, 0, 0), 18f, 28f, 5.4f),
            new Shot("02_blue_rts_standard", 0, new Vector3(0, -0.2f, 0), 52f, 0f, 16f, 0, false, true),
            new Shot("03_blue_rts_mid_oblique", 0, new Vector3(0, 0, 0), 38f, -32f, 11f),
            new Shot("04_blue_front_closeup", 0, new Vector3(-0.15f, -1.15f, -1.80f), 8f, 10f, 2.6f),
            new Shot("05_blue_left_gable_closeup", 0, new Vector3(2.45f, -0.35f, -0.65f), 8f, -70f, 2.7f),
            new Shot("06_blue_annex_right_closeup", 0, new Vector3(-2.55f, -0.45f, -0.75f), 6f, 72f, 2.6f),
            new Shot("07_blue_rear_boiler_closeup", 0, new Vector3(1.20f, -0.35f, 1.90f), 14f, 155f, 3.0f),
            new Shot("08_blue_roof_hvac_closeup", 0, new Vector3(0.0f, 1.55f, 0.15f), 55f, 24f, 3.2f),
            new Shot("09_blue_ground_low_angle", 0, new Vector3(0, -0.35f, 0), 5f, 22f, 5.0f),
            new Shot("10_blue_lod1_far_rts", 0, new Vector3(0, -0.1f, 0), 50f, 10f, 64f, 0, true, true),
            new Shot("11_blue_lod2_vfar", 0, new Vector3(0, 0, 0), 50f, 10f, 130f, 0, true, true),
            new Shot("12_blue_lod2_forced_near", 0, new Vector3(0, 0, 0), 50f, 10f, 32f, 0, true, false, 2),
            new Shot("13_blue_neutral_front", 0, new Vector3(-0.15f, -1.15f, -1.80f), 8f, 10f, 2.6f, 2),
            new Shot("14_blue_neutral_rear_shadow", 0, new Vector3(1.20f, -0.35f, 1.90f), 14f, 155f, 3.0f, 2),
            new Shot("15_blue_red_rts_comparison", 0, new Vector3(5.15f, 0, 0), 45f, 15f, 13.5f),
            new Shot("16_red_hero_quarter", 1, new Vector3(0, 0, 0), 18f, 28f, 5.4f),
            new Shot("17_red_rts_standard", 1, new Vector3(0, -0.2f, 0), 52f, 0f, 16f, 0, false, true),
            new Shot("18_red_front_dock_closeup", 1, new Vector3(-0.15f, -1.15f, -1.80f), 8f, 10f, 2.6f),
            new Shot("19_red_rear_boiler_chimney", 1, new Vector3(1.20f, -0.35f, 1.90f), 14f, 155f, 3.0f),
            new Shot("20_blue_overcast_lighting", 0, new Vector3(0, 0, 0), 18f, 28f, 5.4f, 1),
        };

        private static string ArgValue(string name, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1];
            return fallback;
        }

        private static void L(string s) { Debug.Log(Tag + " " + s); logLines.Add(s); }

        [MenuItem("GreyRidge/GR-DEV-01 Round3/Render V14 R5.2 Lab")]
        public static void RunFromCLI()
        {
            outDir = ArgValue("-grr52labOut", Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Docs/Evidence/GR_DEV_01_ROUND3/V14_R5_2/lab_render"));
            quality = ArgValue("-grr52labQuality", "PC");
            phase = 0; tick = 0;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        private static void Tick()
        {
            try
            {
                if (phase == 0)
                {
                    Directory.CreateDirectory(outDir);
                    BuildLab();
                    phase = 1; tick = 0; return;
                }
                if (phase == 1)
                {
                    tick++;
                    if (tick < 5) return;
                    RenderAll();
                    WriteMetadata();
                    L("DONE shots=" + shotReports.Count);
                    EditorApplication.update -= Tick;
                    EditorApplication.Exit(0);
                }
            }
            catch (Exception e)
            {
                L("FATAL " + e);
                Debug.LogException(e);
                EditorApplication.update -= Tick;
                EditorApplication.Exit(3);
            }
        }

        private static void BuildLab()
        {
            L("START " + DateTime.UtcNow.ToString("o") + " unity=" + Application.unityVersion + " out=" + outDir + " quality=" + quality + " gpu=" + SystemInfo.graphicsDeviceName + " api=" + SystemInfo.graphicsDeviceType);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            int qi = Array.IndexOf(QualitySettings.names, quality);
            if (qi >= 0) QualitySettings.SetQualityLevel(qi, true);
            if (quality == "PC")
            {
                var pc = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
                if (pc != null) QualitySettings.renderPipeline = pc;
            }
            L("SETTINGS quality=" + QualitySettings.names[QualitySettings.GetQualityLevel()] + " pipeline=" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "null") + " colorSpace=" + QualitySettings.activeColorSpace);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.skybox = null;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;

            var sunGo = new GameObject("GRR52_Sun");
            sun = sunGo.AddComponent<Light>(); sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft; sun.shadowBias = 0.05f; sun.shadowNormalBias = 0.4f;
            RenderSettings.sun = sun;
            var fillGo = new GameObject("GRR52_Fill");
            fill = fillGo.AddComponent<Light>(); fill.type = LightType.Directional; fill.shadows = LightShadows.None;
            ApplyLighting(0);
            L("LIGHTING_STANDARD sunEuler=38,-42,0 sunI=1.35 shadowStrength=0.75 fillEuler=32,142,0 fillI=0.42 opposite-side fill ambient=0.46,0.50,0.55 fog=48..170");

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            Material groundMat = new Material(lit);
            Texture2D gtex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/GreyRidge/Art/Textures/Ground109/Ground109_1K-JPG_Color.jpg");
            if (gtex != null)
            {
                groundMat.SetTexture("_BaseMap", gtex); groundMat.SetTextureScale("_BaseMap", new Vector2(60f, 60f));
                groundMat.SetColor("_BaseColor", new Color(1f, 0.98f, 0.94f, 1f)); groundMat.SetFloat("_Metallic", 0f); groundMat.SetFloat("_Smoothness", 0.08f);
            }
            else { groundMat.SetColor("_BaseColor", new Color(0.285f, 0.27f, 0.235f, 1f)); groundMat.SetFloat("_Smoothness", 0.10f); }
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "GRR52_Ground"; ground.transform.position = Vector3.zero; ground.transform.localScale = new Vector3(60f, 1f, 60f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMat; ground.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; ground.GetComponent<Renderer>().receiveShadows = true;

            GameObject volGo = new GameObject("GRR52_PostFx");
            postFx = volGo.AddComponent<Volume>(); postFx.isGlobal = true; postFx.priority = 100f; postFx.weight = 1f;
            VolumeProfile prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/GreyRidge/Art/Resources/P1PostFx/P1PostFx_Profile.asset");
            if (prof == null) L("WARN_POSTFX_PROFILE_MISSING");
            else { postFx.sharedProfile = prof; L("POSTFX profile=" + prof.name + " components=" + prof.components.Count); }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null) throw new Exception("R5.1 prefab missing: " + PrefabPath);
            blueRoot = new GameObject("GRR52_BlueRoot"); blueRoot.transform.position = new Vector3(-5.15f, 0f, 0f);
            redRoot = new GameObject("GRR52_RedRoot"); redRoot.transform.position = new Vector3(5.25f, 0f, 0f);
            blueBounds = Spawn(prefab, blueRoot.transform, 0);
            redBounds = Spawn(prefab, redRoot.transform, 1);
            L("BLUE_BOUNDS min=" + blueBounds.min.ToString("F2") + " max=" + blueBounds.max.ToString("F2") + " size=" + blueBounds.size.ToString("F2"));
            L("RED_BOUNDS min=" + redBounds.min.ToString("F2") + " max=" + redBounds.max.ToString("F2") + " size=" + redBounds.size.ToString("F2"));

            var camGo = new GameObject("GRR52_MainCam"); camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 6f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 900f;
            cam.clearFlags = CameraClearFlags.SolidColor; if (cam != null) cam.backgroundColor = new Color(0.62f, 0.68f, 0.72f, 1f);
            cam.allowMSAA = false; cam.allowHDR = false;
            UniversalAdditionalCameraData ad = camGo.AddComponent<UniversalAdditionalCameraData>(); ad.renderPostProcessing = true;
            cam.transform.position = new Vector3(0, 20, -30); cam.transform.rotation = Quaternion.Euler(35, 0, 0);
            EditorSceneManager.SaveScene(scene, "Assets/GreyRidge/Art/Scenes/GRDev01_R52_Lab.unity");
            L("LAB_SCENE_SAVED Assets/GreyRidge/Art/Scenes/GRDev01_R52_Lab.unity");
        }

        private static void ApplyLighting(int mode)
        {
            if (mode == 2)
            {
                // Controlled neutral test environment for material inspection only.
                sun.intensity = 1.0f; sun.color = Color.white; sun.transform.rotation = Quaternion.Euler(35f, -40f, 0f); sun.shadowStrength = 0.65f;
                fill.intensity = 0.50f; fill.color = Color.white; fill.transform.rotation = Quaternion.Euler(30f, 140f, 0f);
                RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.58f, 0.58f, 0.58f);
                RenderSettings.fog = false; RenderSettings.fogColor = new Color(0.55f, 0.55f, 0.55f);
                if (postFx != null) postFx.weight = 0f;
                if (cam != null) cam.backgroundColor = new Color(0.42f, 0.43f, 0.44f, 1f);
            }
            else if (mode == 1)
            {
                sun.intensity = 0.75f; sun.color = new Color(0.82f, 0.88f, 0.96f); sun.transform.rotation = Quaternion.Euler(52f, -28f, 0f); sun.shadowStrength = 0.72f;
                fill.intensity = 0.46f; fill.color = new Color(0.72f, 0.78f, 0.86f); fill.transform.rotation = Quaternion.Euler(30f, 145f, 0f);
                RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.54f, 0.57f, 0.61f);
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = new Color(0.66f, 0.69f, 0.73f); RenderSettings.fogStartDistance = 48f; RenderSettings.fogEndDistance = 170f;
                if (postFx != null) postFx.weight = 1f;
                if (cam != null) cam.backgroundColor = new Color(0.62f, 0.68f, 0.72f, 1f);
            }
            else
            {
                sun.intensity = 1.35f; sun.color = new Color(1f, 0.94f, 0.86f); sun.transform.rotation = Quaternion.Euler(38f, -42f, 0f); sun.shadowStrength = 0.75f;
                fill.intensity = 0.42f; fill.color = new Color(0.72f, 0.79f, 0.89f); fill.transform.rotation = Quaternion.Euler(32f, 142f, 0f);
                RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.46f, 0.50f, 0.55f);
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = new Color(0.62f, 0.66f, 0.69f); RenderSettings.fogStartDistance = 48f; RenderSettings.fogEndDistance = 170f;
                if (postFx != null) postFx.weight = 1f;
                if (cam != null) cam.backgroundColor = new Color(0.62f, 0.68f, 0.72f, 1f);
            }
        }

        private static Bounds Spawn(GameObject prefab, Transform parent, int team)
        {
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.name = team == 0 ? "ArmorFactory_R5_2_Blue" : "ArmorFactory_R5_2_Red";
            inst.transform.SetParent(parent, false);
            inst.transform.localPosition = Vector3.zero; inst.transform.localRotation = prefab.transform.localRotation; inst.transform.localScale = Vector3.one * 0.92f;
            int slots = 0, mapped = 0, missing = 0;
            Renderer[] rs = inst.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer r in rs)
            {
                Material[] ms = r.sharedMaterials;
                for (int k = 0; k < ms.Length; k++)
                {
                    slots++;
                    string raw = ms[k] != null ? ms[k].name : "";
                    int cut = raw.IndexOf(" (Instance)"); if (cut > 0) raw = raw.Substring(0, cut);
                    string sub = null;
                    switch (raw)
                    {
                        case "M_BldBody": sub = team == 0 ? "M_BldBody_Blue" : "M_BldBody_Red"; break;
                        case "M_BldRoof": sub = team == 0 ? "M_BldRoof_Blue" : "M_BldRoof_Red"; break;
                        case "M_BldStripe": sub = team == 0 ? "M_BldStripe_Blue" : "M_BldStripe_Red"; break;
                        case "M_BldConcrete": sub = team == 1 ? "M_BldConcrete_Red" : "M_BldConcrete"; break;
                        case "M_BldMetal": sub = "M_BldMetal"; break;
                        case "M_BldDark": sub = "M_BldDark"; break;
                        case "M_BldWood": sub = "M_BldWood"; break;
                        case "M_BldCanvas": sub = "M_BldCanvas"; break;
                        case "M_BldGlass": sub = "M_BldGlass"; break;
                        default: break;
                    }
                    Material nm = sub != null ? Resources.Load<Material>("P1Buildings/Materials/R5_2/V14/" + sub) : null;
                    if (nm != null) { ms[k] = nm; mapped++; }
                    else { missing++; L("MAT_MISS team=" + team + " renderer=" + r.name + " slot=" + k + " raw=" + raw + " sub=" + sub); }
                }
                r.sharedMaterials = ms; r.shadowCastingMode = ShadowCastingMode.On; r.receiveShadows = true;
            }
            L("MAT_SUMMARY team=" + team + " renderers=" + rs.Length + " slots=" + slots + " mapped=" + mapped + " missing=" + missing);
            Bounds b = new Bounds(); bool has = false;
            foreach (Renderer r in rs) { if (!has) { b = r.bounds; has = true; } else b.Encapsulate(r.bounds); }
            LODGroup lg = inst.GetComponent<LODGroup>();
            if (lg != null)
            {
                LOD[] lods = lg.GetLODs();
                L("LODGROUP team=" + team + " count=" + lods.Length + " thresholds=" + string.Join("/", lods.Select(x => x.screenRelativeTransitionHeight.ToString("0.###"))) + " collider=" + (inst.GetComponent<BoxCollider>() != null ? inst.GetComponent<BoxCollider>().size.ToString("F2") : "none"));
                for (int i = 0; i < rs.Length; i++)
                {
                    MeshFilter mf = rs[i].GetComponent<MeshFilter>();
                    L("LOD_RENDERER team=" + team + " path=" + rs[i].name + " tris=" + (mf != null && mf.sharedMesh != null ? mf.sharedMesh.triangles.Length / 3 : -1) + " mats=" + rs[i].sharedMaterials.Length);
                }
            }
            return b;
        }

        private static void RenderAll()
        {
            foreach (Shot s in Shots)
            {
                ApplyLighting(s.lighting);
                if (s.noFog) RenderSettings.fog = false;
                Bounds b = s.root == 0 ? blueBounds : redBounds;
                Vector3 target = b.center + s.offset;
                RenderShot(s, target);
            }
            ApplyLighting(0);
        }

        private static byte[] RenderBytes(out Color32[] pxOut)
        {
            RenderTexture rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); rt.antiAliasing = 1; rt.Create();
            RenderTexture prevA = RenderTexture.active; RenderTexture prevT = cam.targetTexture; float prevAspect = cam.aspect;
            cam.aspect = (float)W / H; cam.targetTexture = rt; cam.Render(); cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = prevA; cam.targetTexture = prevT; cam.aspect = prevAspect;
            byte[] png = tex.EncodeToPNG(); pxOut = tex.GetPixels32();
            UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
            return png;
        }

        private static float Mad(Color32[] a, Color32[] b)
        {
            double s = 0; int n = a.Length;
            for (int i = 0; i < n; i++) { s += Math.Abs(a[i].r - b[i].r) + Math.Abs(a[i].g - b[i].g) + Math.Abs(a[i].b - b[i].b); }
            return (float)(s / (n * 3.0));
        }

        private static void RenderShot(Shot s, Vector3 target)
        {
            Quaternion rot = Quaternion.Euler(s.pitch, s.yaw, 0f);
            cam.transform.rotation = rot;
            cam.transform.position = target - rot * Vector3.forward * s.dist;
            cam.orthographic = true; cam.orthographicSize = s.ortho;
            cam.aspect = (float)W / H;
            GameObject rootGo = s.root == 0 ? blueRoot : redRoot;
            LODGroup lg = rootGo.GetComponentInChildren<LODGroup>(true);
            Renderer[] lodR = new Renderer[3];
            string[] lodRNames = { "LOD0", "LOD1", "LOD2" };
            for (int i = 0; i < 3; i++)
            {
                Transform t = rootGo.transform.Find(lodRNames[i]);
                if (t == null) { foreach (Transform c in rootGo.GetComponentsInChildren<Transform>(true)) if (c.name == lodRNames[i]) { t = c; break; } }
                lodR[i] = t != null ? t.GetComponent<Renderer>() : null;
            }
            // projected geometric relative height of the active-LOD0 visual bounds at this camera pose
            float relH = 0f, relW = 0f;
            Bounds wb = s.root == 0 ? blueBounds : redBounds;
            if (lodR[0] != null)
            {
                Bounds rb = lodR[0].bounds; Vector3 mn = rb.min, mx = rb.max; float minY = 2f, maxY = -2f, minX = 2f, maxX = -2f;
                for (int c = 0; c < 8; c++)
                {
                    Vector3 p = new Vector3((c & 1) == 0 ? mn.x : mx.x, (c & 2) == 0 ? mn.y : mx.y, (c & 4) == 0 ? mn.z : mx.z);
                    Vector3 vp = cam.WorldToViewportPoint(p);
                    if (vp.y < minY) minY = vp.y; if (vp.y > maxY) maxY = vp.y; if (vp.x < minX) minX = vp.x; if (vp.x > maxX) maxX = vp.x;
                }
                relH = Mathf.Max(0f, maxY - minY); relW = Mathf.Max(0f, maxX - minX);
            }
            if (lg != null && s.forceLod >= 0) lg.ForceLOD(s.forceLod);

            Color32[] px; byte[] png = RenderBytes(out px);
            string path = Path.Combine(outDir, s.name + ".png");
            File.WriteAllBytes(path, png);

            // native renderer flags right after the real render
            var lodFlags = new List<string>();
            var lodTris = new List<long>();
            for (int i = 0; i < 3; i++)
            {
                Renderer r = lodR[i];
                if (r == null) { lodFlags.Add("{\"lod\":" + i + ",\"missing\":true}"); lodTris.Add(0); continue; }
                MeshFilter mf = r.GetComponent<MeshFilter>();
                long tris = mf != null && mf.sharedMesh != null ? mf.sharedMesh.triangles.Length / 3 : 0;
                lodTris.Add(tris);
                lodFlags.Add("{\"lod\":" + i + ",\"renderer\":\"" + r.name + "\",\"enabled\":" + (r.enabled ? "true" : "false") + ",\"activeInHierarchy\":" + (r.gameObject.activeInHierarchy ? "true" : "false") + ",\"isVisible\":" + (r.isVisible ? "true" : "false") + ",\"meshTris\":" + tris + "}");
            }

            // real-render isolation proof: disable LODGroup, draw exactly one LOD renderer at a time; the
            // candidate whose isolated render matches the normal render (MAD ~ 0) is the LOD Unity actually drew.
            string activeLodJson = "null";
            string isoMadJson = "null";
            int activeLod = -1;
            if (s.diagLod && lg != null && lodR[0] != null && lodR[1] != null && lodR[2] != null)
            {
                bool lgWas = lg.enabled;
                lg.enabled = false;
                float[] mad = new float[3];
                float min = float.MaxValue;
                for (int i = 0; i < 3; i++)
                {
                    for (int k = 0; k < 3; k++) lodR[k].enabled = (k == i);
                    Color32[] ipx; RenderBytes(out ipx);
                    mad[i] = Mad(px, ipx);
                    if (mad[i] < min) { min = mad[i]; activeLod = i; }
                }
                for (int k = 0; k < 3; k++) lodR[k].enabled = true;
                lg.enabled = lgWas;
                isoMadJson = "[" + mad[0].ToString("0.0000", CultureInfo.InvariantCulture) + "," + mad[1].ToString("0.0000", CultureInfo.InvariantCulture) + "," + mad[2].ToString("0.0000", CultureInfo.InvariantCulture) + "]";
                activeLodJson = activeLod.ToString();
            }
            if (lg != null && s.forceLod >= 0) lg.ForceLOD(-1);

            // image stats
            var check = new Texture2D(2, 2, TextureFormat.RGB24, false); bool dec = check.LoadImage(png, false);
            Color32[] spx = check.GetPixels32(); int n = spx.Length; double sr = 0, sg = 0, sumB = 0, sl = 0, sl2 = 0; double minL = 255, maxL = 0; var uniq = new HashSet<int>();
            int step = Mathf.Max(1, n / 160000);
            for (int i = 0; i < n; i += step)
            {
                Color32 c = spx[i]; double lum = 0.2126 * c.r + 0.7152 * c.g + 0.0722 * c.b;
                sr += c.r; sg += c.g; sumB += c.b; sl += lum; sl2 += lum * lum; if (lum < minL) minL = lum; if (lum > maxL) maxL = lum;
                uniq.Add(((c.r >> 4) << 8) | ((c.g >> 4) << 4) | (c.b >> 4));
            }
            UnityEngine.Object.DestroyImmediate(check);
            double cnt = Math.Ceiling((double)n / step); double meanL = sl / cnt; double std = Math.Sqrt(Math.Max(0, sl2 / cnt - meanL * meanL));
            bool ok = dec && std >= 3.0 && uniq.Count >= 12 && maxL - minL >= 20;
            string sha = Sha256File(path); long bytes = new FileInfo(path).Length;
            string lightingName = s.lighting == 2 ? "neutral" : (s.lighting == 1 ? "overcast" : "standard");

            double simpleRelH = wb.size.y / (2f * s.ortho);
            float lodBias = QualitySettings.lodBias;
            double unityRelH = simpleRelH * lodBias;
            int expectedLod = 0;
            if (lg != null)
            {
                LOD[] lodsAll = lg.GetLODs();
                for (int i = 0; i < lodsAll.Length; i++) { if (unityRelH < lodsAll[i].screenRelativeTransitionHeight) expectedLod = Mathf.Min(i + 1, lodsAll.Length - 1); }
            }
            var sb = new StringBuilder();
            sb.Append("{\n    \"name\": \"" + s.name + "\", \"png\": \"" + path.Replace('\\', '/') + "\", \"width\": " + W + ", \"height\": " + H + ", \"bytes\": " + bytes + ", \"sha256\": \"" + sha + "\",\n");
            sb.Append("    \"team\": \"" + (s.root == 0 ? "blue" : "red") + "\", \"lighting\": \"" + lightingName + "\", \"fogDisabledForDiagnostic\": " + (s.noFog ? "true" : "false") + ",\n");
            sb.Append("    \"camera\": {\"target\": \"" + Fmt(target) + "\", \"pitch\": " + F(s.pitch) + ", \"yaw\": " + F(s.yaw) + ", \"ortho\": " + F(s.ortho) + ", \"dist\": " + F(s.dist) + ", \"pos\": \"" + cam.transform.position.ToString("F2") + "\", \"euler\": \"" + cam.transform.eulerAngles.ToString("F1") + "\", \"heightAboveGround\": " + F(cam.transform.position.y) + ", \"heightAboveTarget\": " + F(cam.transform.position.y - target.y) + "},\n");
            sb.Append("    \"relativeHeight\": " + F(relH) + ", \"relativeWidth\": " + F(relW) + ", \"relativeHeightSimple\": " + F(simpleRelH) + ", \"lodBias\": " + F(lodBias) + ", \"unityRelativeHeightByBoundsY\": " + F(unityRelH) + ", \"expectedLodByUnityHeightRule\": " + expectedLod + ",\n");
            sb.Append("    \"lod\": {\"forceLodRequested\": " + s.forceLod + ", \"thresholds\": [" + string.Join(",", lg != null ? lg.GetLODs().Select(x => F(x.screenRelativeTransitionHeight)).ToArray() : new string[0]) + "], \"renderers\": [" + string.Join(",", lodFlags.ToArray()) + "], \"activeLodByRenderDiff\": " + activeLodJson + ", \"isolationMad\": " + isoMadJson + "},\n");
            sb.Append("    \"imageCheck\": {\"decode\": " + (dec ? "true" : "false") + ", \"pass\": " + (ok ? "true" : "false") + ", \"meanR\": " + F(sr / cnt) + ", \"meanG\": " + F(sg / cnt) + ", \"meanB\": " + F(sumB / cnt) + ", \"lumStd\": " + F(std) + ", \"minLum\": " + F(minL) + ", \"maxLum\": " + F(maxL) + ", \"uniqueQ12\": " + uniq.Count + "}\n  }");
            shotReports.Add(sb.ToString());
            L("SHOT " + s.name + " bytes=" + bytes + " check=" + (ok ? "PASS" : "FAIL") + " std=" + F(std) + " relH=" + F(relH) + " relW=" + F(relW) + " activeLod=" + (s.forceLod >= 0 ? ("forced" + s.forceLod) : activeLodJson) + " isoMad=" + isoMadJson + " sha256=" + sha.Substring(0, 16));
        }

        private static string F(double v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }
        private static string Fmt(Vector3 v) { return v.ToString("F2"); }

        private static void WriteMetadata()
        {
            string p = Path.Combine(outDir, "render_metadata.json");
            var sb = new StringBuilder();
            sb.Append("{\n  \"tool\": \"GRDev01V14R52Lab\",\n  \"unity_version\": \"" + Application.unityVersion + "\",\n");
            sb.Append("  \"gpu\": \"" + SystemInfo.graphicsDeviceName.Replace("\"", "'") + "\",\n  \"graphics_api\": \"" + SystemInfo.graphicsDeviceType + "\",\n");
            sb.Append("  \"quality\": \"" + QualitySettings.names[QualitySettings.GetQualityLevel()] + "\",\n  \"pipeline\": \"" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "null") + "\",\n");
            sb.Append("  \"prefab\": \"" + PrefabPath + "\",\n  \"width\": " + W + ", \"height\": " + H + ",\n  \"shot_count\": " + shotReports.Count + ",\n  \"shots\": [\n  ");
            sb.Append(string.Join(",\n  ", shotReports));
            sb.Append("\n  ]\n}\n");
            File.WriteAllText(p, sb.ToString(), new UTF8Encoding(false));
            File.WriteAllLines(Path.Combine(outDir, "lab.log"), logLines);
            L("METADATA " + p);
        }

        private static string Sha256File(string path)
        {
            using (SHA256 sha = SHA256.Create()) using (FileStream fs = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(fs); var sb = new StringBuilder();
                for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("X2"));
                return sb.ToString();
            }
        }
    }
}
#endif