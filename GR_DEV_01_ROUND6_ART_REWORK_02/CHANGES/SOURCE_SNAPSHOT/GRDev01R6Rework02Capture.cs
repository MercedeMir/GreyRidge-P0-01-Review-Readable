#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using GreyRidge.P1;
using GreyRidge.P1.Telemetry;

namespace GreyRidge.Editor.VisualProduction
{
    /// <summary>
    /// GR-DEV-01-R6-ART-REWORK-02 — real PlayMode evidence capture of the gold sample on the fixed visual bench.
    /// Usage: Unity.exe -batchmode -projectPath &lt;dev&gt; -grr6rw2cap -grr6rw2Out &lt;dir&gt; -logFile &lt;log&gt;
    /// </summary>
    public static class GRDev01R6Rework02Capture
    {
        private const string ScenePath = "Assets/_Project/Scenes/01_GreyboxBattle.unity";
        private const string ArtRoot = "Assets/GreyRidge/Art/Rework02";
        private const string Tag = "[R6RW2Cap]";
        private static string outDir;
        private static int phase, step;
        private static float nextStep, startTime;
        private static P1BattleManager mgr;
        private static P1BaseSystem sys;
        private static Camera cam;
        private static P1Building factory;
        private static GameObject factoryGo;
        private static GameObject zoneGo;
        private static bool hooked, setupDone, retreatDone, sampleDone, preloaded;
        private static readonly List<string> shotNames = new List<string>();
        private static readonly StringBuilder shotsJson = new StringBuilder();
        private static readonly List<Canvas> hudCanvases = new List<Canvas>();
        private static bool hudOn = true;
        private static string lightingReport = "";
        private static string placementReport = "";

        [InitializeOnLoadMethod]
        private static void AutoHook()
        {
            string[] args = Environment.GetCommandLineArgs();
            if (Array.IndexOf(args, "-grr6rw2cap") < 0) return;
            if (hooked) return;
            hooked = true;
            EditorApplication.update += Tick;
        }

        private static string ArgValue(string name, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1];
            return fallback;
        }

        private static void L(string s) { Debug.Log(Tag + " " + s); }
        private static string F(float v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }
        private static float G(float x, float z) { return P1GoldSampleR2.HeightAt(x, z); }

        private static void Tick()
        {
            try
            {
                if (phase == 0)
                {
                    outDir = ArgValue("-grr6rw2Out", Path.Combine(Path.GetTempPath(), "grr6rw2cap"));
                    Directory.CreateDirectory(outDir);
                    EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                    phase = 1;
                    EditorApplication.isPlaying = true;
                    return;
                }
                if (phase == 1)
                {
                    if (!EditorApplication.isPlaying) return;
                    mgr = UnityEngine.Object.FindFirstObjectByType<P1BattleManager>();
                    cam = Camera.main;
                    if (mgr == null || cam == null) return;
                    sys = mgr.BaseSystem;
                    if (sys == null) return;
                    ForcePcRenderSetup();
                    startTime = Time.time;
                    phase = 2; step = 0; nextStep = Time.time + 2.4f;
                    L("START pipeline=" + (QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline.name : "null") +
                      " quality=" + QualitySettings.names[QualitySettings.GetQualityLevel()] + " hdr=" + cam.allowHDR + " msaa=" + cam.allowMSAA +
                      " shadows=" + QualitySettings.shadows + " shadowDist=" + QualitySettings.shadowDistance + " out=" + outDir);
                    return;
                }
                if (phase == 2)
                {
                    if (!EditorApplication.isPlaying || mgr == null || cam == null) { phase = 3; return; }
                    TickCapture();
                    return;
                }
                if (phase == 3)
                {
                    EditorApplication.update -= Tick;
                    L("EXIT ok=True shots=" + shotNames.Count);
                    EditorApplication.Exit(0);
                }
            }
            catch (Exception e)
            {
                L("ERROR " + e);
                EditorApplication.update -= Tick;
                EditorApplication.Exit(3);
            }
        }

        private static void ForcePcRenderSetup()
        {
            var pcAsset = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
            if (pcAsset != null)
            {
                int level = Array.IndexOf(QualitySettings.names, "PC");
                if (level >= 0) QualitySettings.SetQualityLevel(level, true);
                QualitySettings.renderPipeline = pcAsset;
            }
            QualitySettings.lodBias = 2.0f;
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadows = UnityEngine.ShadowQuality.All;
            QualitySettings.shadowDistance = 72f;
            QualitySettings.shadowCascades = 4;
            QualitySettings.shadowResolution = UnityEngine.ShadowResolution.High;
            QualitySettings.shadowProjection = ShadowProjection.StableFit;
            cam.allowHDR = true;
            cam.allowMSAA = true;
            UniversalAdditionalCameraData ucd = cam.GetUniversalAdditionalCameraData();
            if (ucd != null)
            {
                ucd.renderPostProcessing = true;
                ucd.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                ucd.antialiasingQuality = AntialiasingQuality.High;
                ucd.renderShadows = true;
                ucd.requiresDepthTexture = true;
            }
            P1LightingV13.Apply();
            P1LightingV13.SetShadowsExperiment(true);
            Light sun = null, fill = null;
            foreach (Light l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (l.name == "P1Light") sun = l; else if (l.name == "EnvFillLight") fill = l;
            }
            if (sun != null)
            {
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.74f;
                sun.shadowBias = 0.05f;
                sun.shadowNormalBias = 0.65f;
                sun.intensity = 1.36f;
                sun.color = new Color(1.0f, 0.945f, 0.855f);
                sun.transform.rotation = Quaternion.Euler(43f, -36f, 0f);
            }
            if (fill != null)
            {
                fill.intensity = 0.26f;
                fill.color = new Color(0.90f, 0.915f, 0.925f);
                fill.transform.rotation = Quaternion.Euler(42f, 142f, 0f);
            }
            RenderSettings.ambientLight = new Color(0.55f, 0.565f, 0.56f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.62f, 0.64f, 0.62f);
            RenderSettings.fogStartDistance = 75f;
            RenderSettings.fogEndDistance = 260f;
            Shader.SetGlobalFloat("_R6ReworkPcPass", 1f);
            lightingReport = "pcPipeline=" + (QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline.name : "null") +
                " hdr=" + cam.allowHDR + " msaa=" + QualitySettings.antiAliasing + " shadows=" + QualitySettings.shadows +
                " shadowDist=" + QualitySettings.shadowDistance + " cascades=" + QualitySettings.shadowCascades +
                " sunEuler=" + (sun != null ? sun.transform.eulerAngles.ToString("F1") : "null") +
                " sunIntensity=" + (sun != null ? sun.intensity.ToString("F2") : "null") +
                " shadowStrength=" + (sun != null ? sun.shadowStrength.ToString("F2") : "null") +
                " ambient=" + RenderSettings.ambientLight.ToString("F3") + " postFx=" + (P1PostFx.Installed ? "installed" : P1PostFx.Status);
        }

        private static void PreloadAssets()
        {
            if (preloaded) return;
            preloaded = true;
            int nm = 0, nt = 0;
            string[] allPaths = AssetDatabase.GetAllAssetPaths();
            Array.Sort(allPaths);
            foreach (string path in allPaths)
            {
                if (!path.StartsWith(ArtRoot + "/", StringComparison.Ordinal)) continue;
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (path.StartsWith(ArtRoot + "/Models/", StringComparison.Ordinal) && ext == ".fbx")
                {
                    GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (go == null) continue;
                    string n = Path.GetFileNameWithoutExtension(path);
                    P1GoldSampleR2.RegisterModel(n, go);
                    nm++;
                    Renderer r = go.GetComponentInChildren<Renderer>();
                    if (r != null)
                    {
                        string mats = "";
                        Material[] ms = r.sharedMaterials;
                        for (int i = 0; i < ms.Length; i++) mats += (i > 0 ? "," : "") + (ms[i] != null ? ms[i].name : "null");
                        L("MODEL " + n + " size=" + r.bounds.size.ToString("F2") + " mats=[" + mats + "]");
                    }
                }
                else if ((path.StartsWith(ArtRoot + "/Textures/", StringComparison.Ordinal) || path.StartsWith(ArtRoot + "/Ground/", StringComparison.Ordinal)) && (ext == ".jpg" || ext == ".jpeg" || ext == ".png"))
                {
                    Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    if (t == null) continue;
                    P1GoldSampleR2.RegisterTexture(Path.GetFileNameWithoutExtension(path), t);
                    nt++;
                }
            }
            L("PRELOAD models=" + nm + " textures=" + nt);
        }

        private static P1Building FindLast(int team, int kind)
        {
            for (int i = sys.Buildings.Count - 1; i >= 0; i--)
            {
                P1Building b = sys.Buildings[i];
                if (b != null && b.team == team && b.kind == kind && b.alive) return b;
            }
            return null;
        }

        private static P1Building PlaceFactoryExact(out string note)
        {
            note = "";
            string why = "";
            int team = 0, kind = P1BaseRules.KindArmorFactory, yaw = 0;
            float x = P1GoldSampleR2.FactoryPos.x, z = P1GoldSampleR2.FactoryPos.z;
            if (sys.CheckPlaceFor(team, kind, new Vector3(x, 0f, z), out why) && sys.AiPlace(team, kind, new Vector3(x, 0f, z), yaw, out why))
            {
                P1Building b = FindLast(team, kind);
                if (b != null) b.AddProgress(100f);
                note = "PLACE_FACTORY_EXACT at=" + F(x) + "," + F(z) + " yaw=" + yaw;
                L(note);
                return b;
            }
            string firstWhy = why;
            float[] radii = { 0.6f, 1.2f, 2.0f, 3.0f, 4.5f };
            for (int ri = 0; ri < radii.Length; ri++)
            {
                float rad = radii[ri];
                for (int a = 0; a < 16; a++)
                {
                    float ang = a * 22.5f * Mathf.Deg2Rad;
                    Vector3 p = new Vector3(x + Mathf.Cos(ang) * rad, 0f, z + Mathf.Sin(ang) * rad);
                    if (!sys.CheckPlaceFor(team, kind, p, out why)) continue;
                    if (!sys.AiPlace(team, kind, p, yaw, out why)) continue;
                    P1Building b = FindLast(team, kind);
                    if (b != null) b.AddProgress(100f);
                    note = "PLACE_FACTORY_NEAR exactBlockedWhy=" + firstWhy + " at=" + F(p.x) + "," + F(p.z) + " offset=" + F(rad) + " yaw=" + yaw + " actual=" + (b != null ? b.transform.position.ToString("F2") : "null");
                    L(note);
                    return b;
                }
            }
            note = "PLACE_FACTORY_FAILED why=" + firstWhy;
            L(note);
            return null;
        }

        private static void CacheHud()
        {
            hudCanvases.Clear();
            foreach (Canvas c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c != null && c.rootCanvas == c && c.gameObject.activeInHierarchy) hudCanvases.Add(c);
            L("HUD_CANVASES n=" + hudCanvases.Count);
        }
        private static void SetHud(bool on)
        {
            if (hudOn == on) return;
            hudOn = on;
            for (int i = 0; i < hudCanvases.Count; i++) if (hudCanvases[i] != null) hudCanvases[i].gameObject.SetActive(on);
        }

        private static void TickCapture()
        {
            float t = Time.time - startTime;
            if (t >= 0.5f && !retreatDone)
            {
                retreatDone = true;
                for (int i = 0; i < mgr.Units.Count; i++)
                {
                    P1Unit u = mgr.Units[i];
                    if (u != null && u.alive && u.team == 0) u.IssueOrder(P1UnitMode.Move, new Vector3(2f, 0f, 36f), mgr, P1OrderSource.Player);
                }
            }
            if (t >= 1.4f && !setupDone)
            {
                setupDone = true;
                sys.Supply[0] = 1500; sys.Supply[1] = 1500;
                factory = PlaceFactoryExact(out placementReport);
                factoryGo = factory != null ? factory.gameObject : null;
                nextStep = Time.time + 1.6f;
            }
            if (!setupDone || Time.time < nextStep) return;
            if (!sampleDone)
            {
                sampleDone = true;
                PreloadAssets();
                zoneGo = P1GoldSampleR2.Build(mgr, factoryGo != null ? factoryGo.transform : null);
                // Static-asset capture: stop building TickAmbient (chimney smoke) after construction is complete.
                // Gameplay component itself is not modified on disk and production/interaction code stays intact.
                if (factoryGo != null)
                {
                    int stopped = 0;
                    foreach (MonoBehaviour mb in factoryGo.GetComponentsInChildren<MonoBehaviour>(true))
                    {
                        if (mb != null && mb.GetType().Name == "P1Building") { mb.enabled = false; stopped++; }
                    }
                    L("CAPTURE_FACTORY_AMBIENT_DISABLED n=" + stopped);
                }
                int vfxHidden = P1GoldSampleR2.HideTransientVfx();
                int blueHidden = HideBlueMarkers();
                L("CAPTURE_TRANSIENT_VFX_HIDDEN n=" + vfxHidden + " blueMarkersHidden=" + blueHidden);
                CacheHud();
                SetHud(false);
                WriteAssetMetrics();
                nextStep = Time.time + 1.2f;
                return;
            }
            nextStep = Time.time + 0.42f;
            TickShots();
        }

        private static void SetPose(Vector3 target, float pitch, float yaw, float ortho, float dist)
        {
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            cam.transform.rotation = rot;
            cam.transform.position = target - rot * Vector3.forward * dist;
            cam.orthographic = true;
            cam.orthographicSize = ortho;
            cam.nearClipPlane = 0.1f; cam.farClipPlane = 900f;
        }
        private static void SetPosePersp(Vector3 target, float pitch, float yaw, float fov, float dist)
        {
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            cam.transform.rotation = rot;
            cam.transform.position = target - rot * Vector3.forward * dist;
            cam.orthographic = false;
            cam.fieldOfView = fov;
            cam.nearClipPlane = 0.08f; cam.farClipPlane = 900f;
        }

        private static byte[] RenderToPng(int w, int h, out Color32[] px)
        {
            RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.antiAliasing = 4; rt.Create();
            RenderTexture prevA = RenderTexture.active; RenderTexture prevT = cam.targetTexture; float prevAspect = cam.aspect;
            cam.aspect = (float)w / h; cam.targetTexture = rt;
            cam.Render(); cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            byte[] png = tex.EncodeToPNG(); px = tex.GetPixels32();
            RenderTexture.active = prevA; cam.targetTexture = prevT; cam.aspect = prevAspect;
            UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
            return png;
        }

        private static string Sha256File(string path)
        {
            using (SHA256 sha = SHA256.Create()) using (FileStream fs = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(fs); StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("X2"));
                return sb.ToString();
            }
        }

        private static int HideBlueMarkers()
        {
            int n = 0;
            foreach (Renderer r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (r == null || !r.enabled) continue;
                if (zoneGo != null && r.transform.IsChildOf(zoneGo.transform)) continue;
                if (!(r is MeshRenderer)) continue;
                Material m = r.sharedMaterial;
                if (m == null) continue;
                Color c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : (m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white);
                if (c.b > 0.5f && c.b > c.r * 1.6f && c.b > c.g * 1.25f)
                {
                    r.enabled = false; n++;
                }
            }
            return n;
        }

        // Capture-only final pass: hide pooled VFX / late spawns outside the gold zone, plus blue selection/health
        // marker meshes on the factory, while leaving zone assets, factory shell and units intact.
        private static int CleanLateVisuals()
        {
            int n = 0;
            foreach (Renderer r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (r == null || !r.enabled) continue;
                if (zoneGo != null && r.transform.IsChildOf(zoneGo.transform)) continue;
                if (r.GetComponentInParent<P1Unit>() != null) continue;
                string tn = r.GetType().Name;
                bool vfx = tn.IndexOf("Particle", StringComparison.Ordinal) >= 0 || tn.IndexOf("Trail", StringComparison.Ordinal) >= 0 || tn.IndexOf("Line", StringComparison.Ordinal) >= 0;
                bool factoryChild = factoryGo != null && r.transform.IsChildOf(factoryGo.transform);
                if (vfx) { r.enabled = false; n++; continue; }
                if (!factoryChild && (r is MeshRenderer || r is SkinnedMeshRenderer)) { r.enabled = false; n++; continue; }
                if (factoryChild && r is MeshRenderer)
                {
                    Material m = r.sharedMaterial;
                    if (m == null) continue;
                    Color c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : (m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white);
                    if (c.b > 0.5f && c.b > c.r * 1.6f && c.b > c.g * 1.25f) { r.enabled = false; n++; }
                }
            }
            return n;
        }

        private static void Shot(string name, string group)
        {
            SetHud(false);
            P1GoldSampleR2.HideTransientVfx();
            CleanLateVisuals();
            int w = 1920, h = 1080;
            Color32[] px; byte[] png = RenderToPng(w, h, out px);
            string path = Path.Combine(outDir, name + ".png");
            File.WriteAllBytes(path, png);
            shotNames.Add(name);
            int n = px.Length; double sr = 0, sg = 0, sb = 0; int stepN = Mathf.Max(1, n / 80000); int cnt = 0;
            for (int i = 0; i < n; i += stepN) { sr += px[i].r; sg += px[i].g; sb += px[i].b; cnt++; }
            double mr = sr / cnt, mg = sg / cnt, mb = sb / cnt;
            string sha = Sha256File(path);
            L("SHOT " + name + " group=" + group + " bytes=" + png.Length + " meanRGB=" + mr.ToString("0.0") + "," + mg.ToString("0.0") + "," + mb.ToString("0.0") + " sha256=" + sha.Substring(0, 16));
            if (shotsJson.Length > 0) shotsJson.Append(",\n");
            shotsJson.Append("    {\"name\":\"" + name + "\",\"group\":\"" + group + "\",\"file\":\"" + name + ".png\",\"width\":" + w + ",\"height\":" + h +
                ",\"bytes\":" + png.Length + ",\"meanRGB\":[" + mr.ToString("0.0", CultureInfo.InvariantCulture) + "," + mg.ToString("0.0", CultureInfo.InvariantCulture) + "," + mb.ToString("0.0", CultureInfo.InvariantCulture) +
                "],\"sha256\":\"" + sha + "\"}");
        }

        private static void TickShots()
        {
            Vector3 h = P1GoldSampleR2.HousePos, r = P1GoldSampleR2.RuinPos, k = P1GoldSampleR2.RocksPos;
            float hy = P1GoldSampleR2.HeightAt(h.x, h.z), ry = P1GoldSampleR2.HeightAt(r.x, r.z), ky = P1GoldSampleR2.HeightAt(k.x, k.z);
            Vector3 fpos = factoryGo != null ? factoryGo.transform.position : P1GoldSampleR2.FactoryPos;
            float fy = P1GoldSampleR2.HeightAt(fpos.x, fpos.z);
            switch (step)
            {
                // A. RTS standard orthographic top view
                case 0: SetPose(new Vector3(29.5f, 0.3f, 14.5f), 82f, 180f, 25.0f, 96f); Shot("A_rts_top_gold", "A"); break;
                // B. RTS oblique view
                case 1: SetPose(new Vector3(29.5f, 0.8f, 15.5f), 47f, 192f, 23.0f, 86f); Shot("B_rts_oblique_gold", "B"); break;
                // C1-C2 ground close / transition
                case 2: SetPosePersp(new Vector3(24.3f, G(24.3f, 18.6f) + 0.25f, 18.6f), 18f, 200f, 36f, 4.2f); Shot("C1_ground_close", "C"); break;
                case 3: SetPosePersp(new Vector3(25.0f, G(25.0f, 16.5f) + 0.55f, 16.5f), 24f, 195f, 40f, 12f); Shot("C2_ground_transition_mid", "C"); break;
                // C3-C4 house
                case 4: SetPosePersp(new Vector3(h.x, hy + 2.20f, h.z), 12f, 181f, 38f, 15.5f); Shot("C3_house_front_close", "C"); break;
                case 5: SetPosePersp(new Vector3(h.x + 0.5f, hy + 2.05f, h.z + 0.1f), 15f, 221f, 38f, 16.5f); Shot("C4_house_corner_close", "C"); break;
                // C5-C6 ruin
                case 6: SetPosePersp(new Vector3(r.x, ry + 1.55f, r.z), 16f, 187f, 40f, 16.5f); Shot("C5_ruin_front_close", "C"); break;
                case 7: SetPosePersp(new Vector3(r.x, ry + 1.55f, r.z), 25f, 226f, 40f, 19f); Shot("C6_ruin_oblique", "C"); break;
                // C7 rocks
                case 8: SetPosePersp(new Vector3(k.x, ky + 0.75f, k.z + 0.2f), 10f, 25f, 38f, 10.5f); Shot("C7_rocks_close", "C"); break;
                // C8 broadleaf grove
                case 9: SetPosePersp(new Vector3(46.8f, P1GoldSampleR2.HeightAt(46.8f, 15.0f) + 5.0f, 15.0f), 4f, 200f, 46f, 20f); Shot("C8_broadleaf_close", "C"); break;
                // C9 conifer
                case 10: SetPosePersp(new Vector3(55.8f, P1GoldSampleR2.HeightAt(55.8f, 13.2f) + 6.0f, 13.2f), 5f, 202f, 42f, 18.5f); Shot("C9_conifer_close", "C"); break;
                // C10 deadwood + shrubs
                case 11: SetPosePersp(new Vector3(39.3f, P1GoldSampleR2.HeightAt(39.3f, 12.4f) + 1.25f, 12.4f), 8f, 172f, 38f, 11.5f); Shot("C10_deadwood_shrub_close", "C"); break;
                // C11 shrub close
                case 12: SetPosePersp(new Vector3(25.1f, P1GoldSampleR2.HeightAt(25.1f, 15.3f) + 0.35f, 15.3f), 20f, 4f, 36f, 2.9f); Shot("C11_shrub_close", "C"); break;
                // D. mid-distance environment integration
                case 13: SetPosePersp(new Vector3(27.5f, 2.2f, 11.0f), 15f, 180f, 32f, 26f); Shot("D1_environment_mid", "D"); break;
                case 14: SetPose(new Vector3(28.5f, 0.8f, 12.0f), 36f, 194f, 16.2f, 84f); Shot("D2_environment_oblique", "D"); break;
                case 15: SetPosePersp(new Vector3(34.5f, 2.4f, 24.0f), 11f, 0f, 38f, 25f); Shot("D3_factory_environment_mid", "D"); break;
                // E. full gold sample overview
                case 16: SetPose(new Vector3(29.0f, 0.8f, 14.5f), 55f, 188f, 26.0f, 92f); Shot("E1_gold_full_rts", "E"); break;
                // F. real RTS distance view (no HUD)
                case 17: SetPose(new Vector3(29.5f, 0.6f, 15.5f), 55f, 188f, 18.5f, 84f); Shot("F1_real_rts_distance", "F"); break;
                // G. V14 factory
                case 18: SetPosePersp(new Vector3(fpos.x, fy + 2.35f, fpos.z - 0.4f), 10f, 4f, 40f, 18f); Shot("G1_factory_front", "G"); break;
                case 19: SetPosePersp(new Vector3(fpos.x, fy + 2.25f, fpos.z - 0.2f), 12f, 35f, 40f, 16f); Shot("G2_factory_side", "G"); break;
                case 20: SetPose(new Vector3(fpos.x, fy + 1.2f, fpos.z - 0.2f), 48f, 195f, 15.5f, 58f); Shot("G3_factory_rts", "G"); break;
                case 21: SetPosePersp(new Vector3(fpos.x - 1.6f, fy + 0.7f, fpos.z - 3.7f), 12f, 12f, 42f, 8f); Shot("G4_factory_yard_close", "G"); break;
                default:
                    {
                        string json = "{\n  \"capture\": \"GR-DEV-01-R6-ART-REWORK-02 gold sample fixed visual bench\",\n  \"scene\": \"" + ScenePath + "\",\n  \"unity_version\": \"" + Application.unityVersion + "\",\n" +
                            "  \"lighting\": \"" + lightingReport.Replace("\"", "'") + "\",\n" +
                            "  \"placement\": \"" + placementReport.Replace("\"", "'") + "\",\n" +
                            "  \"gold_sample\": {\"zone\":\"" + P1GoldSampleR2.ZoneName + "\",\"instances\":" + P1GoldSampleR2.SpawnedInstances + ",\"failures\":" + P1GoldSampleR2.SpawnFailures +
                            ",\"legacy_hidden_renderers\":" + P1GoldSampleR2.LegacyHiddenRenderers + ",\"factory_styled_renderers\":" + P1GoldSampleR2.FactoryStyledRenderers +
                            ",\"ground_vertices\":" + P1GoldSampleR2.GroundVerts + ",\"ground_triangles\":" + P1GoldSampleR2.GroundTris + "},\n" +
                            "  \"shots\": [\n" + shotsJson + "\n  ]\n}\n";
                        File.WriteAllText(Path.Combine(outDir, "rework02_capture_manifest.json"), json);
                        L("MANIFEST_WRITTEN shots=" + shotNames.Count + " lighting=" + lightingReport);
                        Finish();
                        break;
                    }
            }
            step++;
        }
        private static void Finish() { phase = 3; }

        private static long MeshTris(Mesh m)
        {
            if (m == null) return 0;
            long t = 0;
            for (int i = 0; i < m.subMeshCount; i++) t += (long)m.GetIndexCount(i) / 3;
            return t;
        }

        private static void WriteGroup(StringBuilder sb, string name, Transform t, ref bool first, HashSet<Material> mats, ref long totalTris, ref long totalVerts, ref int totalDraws, ref int shadowCasters)
        {
            Renderer[] rs = t.GetComponentsInChildren<Renderer>(true);
            long tris = 0, verts = 0; int draws = 0, casters = 0;
            Bounds b = new Bounds(t.position, Vector3.zero); bool hasB = false;
            var matNames = new List<string>();
            for (int i = 0; i < rs.Length; i++)
            {
                Renderer rr = rs[i];
                if (rr == null) continue;
                if (!rr.enabled || !rr.gameObject.activeInHierarchy) continue;
                MeshFilter mf = rr.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) { tris += MeshTris(mf.sharedMesh); verts += mf.sharedMesh.vertexCount; }
                Material[] mms = rr.sharedMaterials;
                for (int q = 0; q < mms.Length; q++)
                {
                    if (mms[q] != null) { mats.Add(mms[q]); matNames.Add(mms[q].name); }
                    draws++;
                }
                if (rr.shadowCastingMode != ShadowCastingMode.Off) casters++;
                if (!hasB) { b = rr.bounds; hasB = true; } else b.Encapsulate(rr.bounds);
            }
            totalTris += tris; totalVerts += verts; totalDraws += draws; shadowCasters += casters;
            if (!first) sb.Append(",\n"); first = false;
            sb.Append("    {\"name\":\"" + name + "\",\"renderers\":" + rs.Length + ",\"draws\":" + draws + ",\"triangles\":" + tris + ",\"vertices\":" + verts +
                ",\"shadow_casters\":" + casters + ",\"bounds_min\":\"" + (hasB ? b.min.ToString("F2") : "0") + "\",\"bounds_max\":\"" + (hasB ? b.max.ToString("F2") : "0") + "\",\"materials\":[\"" + string.Join("\",\"", matNames.ToArray()) + "\"]}");
        }

        private static void WriteAssetMetrics()
        {
            try
            {
                var sb = new StringBuilder();
                sb.Append("{\n  \"generated_by\": \"GRDev01R6Rework02Capture.WriteAssetMetrics\",\n");
                sb.Append("  \"gold_sample_instances\": " + P1GoldSampleR2.SpawnedInstances + ",\n");
                sb.Append("  \"gold_sample_spawn_failures\": " + P1GoldSampleR2.SpawnFailures + ",\n");
                sb.Append("  \"legacy_hidden_renderers\": " + P1GoldSampleR2.LegacyHiddenRenderers + ",\n");
                sb.Append("  \"factory_styled_renderers\": " + P1GoldSampleR2.FactoryStyledRenderers + ",\n");
                sb.Append("  \"placement\": \"" + placementReport.Replace("\"", "'") + "\",\n");
                sb.Append("  \"notes\": [\"" + string.Join("\",\"", P1GoldSampleR2.Notes.ToArray()).Replace("\"", "'") + "\"],\n");
                sb.Append("  \"zone_objects\": [\n");
                bool first = true; long totalTris = 0, totalVerts = 0; int totalDraws = 0, shadowCasters = 0;
                HashSet<Material> mats = new HashSet<Material>();
                if (zoneGo != null)
                {
                    foreach (Transform obj in zoneGo.transform)
                        WriteGroup(sb, obj.name, obj, ref first, mats, ref totalTris, ref totalVerts, ref totalDraws, ref shadowCasters);
                }
                sb.Append("\n  ],\n  \"totals\": {\"draws\":" + totalDraws + ",\"triangles\":" + totalTris + ",\"vertices\":" + totalVerts + ",\"shadow_casters\":" + shadowCasters + "},\n");
                long ft = 0, fv = 0; int fd = 0, fsc = 0; bool ff = true;
                sb.Append("  \"factory_object\": [\n");
                if (factoryGo != null)
                    WriteGroup(sb, "V14_ArmorFactory_R63", factoryGo.transform, ref ff, mats, ref ft, ref fv, ref fd, ref fsc);
                sb.Append("\n  ],\n  \"factory_totals\": {\"draws\":" + fd + ",\"triangles\":" + ft + ",\"vertices\":" + fv + ",\"shadow_casters\":" + fsc + "},\n");

                long sceneTris = 0; int sceneEnabled = 0;
                foreach (MeshRenderer mr in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                {
                    if (mr == null || !mr.enabled || !mr.gameObject.activeInHierarchy) continue;
                    MeshFilter mf = mr.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null) { sceneTris += MeshTris(mf.sharedMesh); sceneEnabled++; }
                }
                sb.Append("  \"active_scene_mesh_renderers\": " + sceneEnabled + ",\n  \"active_scene_mesh_triangles\": " + sceneTris + ",\n");

                long texBytes = 0; int texCount = 0;
                sb.Append("  \"textures\": [\n"); bool tf = true;
                var seen = new HashSet<Texture>();
                string[] props = { "_BaseMap", "_BumpMap", "_MetallicGlossMap", "_OcclusionMap", "_Albedo", "_NormalMap", "_ARM", "_Control", "_DetailGrass", "_DetailGrassN", "_DetailGravel", "_DetailGravelN", "_DetailMud", "_DetailMudN", "_DetailLitter", "_DetailLitterN" };
                foreach (Material m in mats)
                {
                    if (m == null) continue;
                    for (int p = 0; p < props.Length; p++)
                    {
                        if (!m.HasProperty(props[p])) continue;
                        Texture tex = m.GetTexture(props[p]);
                        if (tex == null || seen.Contains(tex)) continue;
                        seen.Add(tex);
                        long bytes = Profiler.GetRuntimeMemorySizeLong(tex);
                        texBytes += bytes; texCount++;
                        if (!tf) sb.Append(",\n"); tf = false;
                        sb.Append("    {\"material\":\"" + m.name + "\",\"prop\":\"" + props[p] + "\",\"texture\":\"" + tex.name + "\",\"width\":" + tex.width + ",\"height\":" + tex.height + ",\"runtime_bytes\":" + bytes + "}");
                    }
                }
                sb.Append("\n  ],\n  \"texture_count\": " + texCount + ",\n  \"texture_total_runtime_bytes\": " + texBytes + "\n}\n");
                File.WriteAllText(Path.Combine(outDir, "rework02_asset_metrics.json"), sb.ToString());
                L("METRICS_WRITTEN zone_draws=" + totalDraws + " zone_tris=" + totalTris + " factory_tris=" + ft + " scene_tris_active=" + sceneTris + " tex=" + texCount + " texBytes=" + texBytes);
            }
            catch (Exception e) { L("METRICS_ERROR " + e); }
        }
    }
}
#endif