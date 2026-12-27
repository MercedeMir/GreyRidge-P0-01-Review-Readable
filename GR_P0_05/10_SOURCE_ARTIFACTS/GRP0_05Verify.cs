#if GR_P0_05_VERIFY
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using GreyRidge.P1;

#if UNITY_STANDALONE
namespace UnityEngine
{
    /// <summary>GR-P0-05 PC verification build shim only (Standalone reference lacks mobile Handheld).</summary>
    public static class Handheld
    {
        public static void Vibrate() { }
    }
}
#endif

namespace GreyRidge.P1.Verify
{
    /// <summary>
    /// GR-P0-05 verification-only built-player hook (Standalone define GR_P0_05_VERIFY only).
    /// Launch with "-grvP005VerifyOut <dir>". Produces REAL built-player URP screenshots:
    ///  1) R4 building render lab (ArmorFactory_R4 / ArtilleryFactory_R4 / ResearchCenter_R4):
    ///     identical lighting/camera/render config for all three, Blue front/side/elevated/RTS,
    ///     Red front/elevated, Blue+Red same-frame; material slot/PBR/texture audit.
    ///  2) Live gameplay at 1280x720 + 1600x900: battle, tech panel, settlement, HUD layout checks.
    ///  3) Real 01_GreyboxBattle integration: R4 blue/red 6/6 spawn via P1BaseSystem, building views,
    ///     overall battlefield, highlands, 3 house variants, roads/materials, ruins, craters, vegetation.
    ///  4) Lighting A/B (P0-04 V13 legacy vs P0-05 final) same camera/resolution/time at 1280x720 & 1600x900.
    /// Inert unless flag present. No gameplay code modified.
    /// </summary>
    public static class GRP0_05Verify
    {
        private const int VerifyLayer = 30;
        private const int ExpectedSlots = 8;
        private const BindingFlags Priv = BindingFlags.Instance | BindingFlags.NonPublic;
        private const BindingFlags Prop = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private static string s_outDir;
        private static bool s_started;

        private sealed class BuildingSpec
        {
            public string id, title, resource, matDir;
        }

        private static readonly BuildingSpec[] Specs =
        {
            new BuildingSpec { id = "V14", title = "ArmorFactory", resource = "P1Buildings/R4/ArmorFactory_R4", matDir = "P1Buildings/Materials/R4/V14/" },
            new BuildingSpec { id = "V15A", title = "ArtilleryFactory", resource = "P1Buildings/R4/ArtilleryFactory_R4", matDir = "P1Buildings/Materials/R4/V15A/" },
            new BuildingSpec { id = "V15B", title = "ResearchCenter", resource = "P1Buildings/R4/ResearchCenter_R4", matDir = "P1Buildings/Materials/R4/V15B/" },
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (s_started) return;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-grvP005VerifyOut") s_outDir = args[i + 1];
            if (string.IsNullOrEmpty(s_outDir)) return;
            s_started = true;
            try { Directory.CreateDirectory(s_outDir); } catch { }
            GameObject host = new GameObject("GRP0_05_VerifyHost");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<Runner>();
        }

        private sealed class Runner : MonoBehaviour
        {
            private readonly List<string> _lines = new List<string>();
            private readonly StringBuilder _log = new StringBuilder();
            private readonly StringBuilder _json = new StringBuilder();
            private bool _allOk = true;
            private int _screenCaptureOk, _screenCaptureFail;
            private int _renderOk, _renderFail;
            private readonly List<string> _captureStatsJson = new List<string>();
            private int _envCaptureCount;
            private int _abPairCount;
            private bool _runtimeChecksOk = true;

            private void L(string s) { _lines.Add(s); _log.AppendLine(s); Debug.Log("[GRP0_05-VERIFY] " + s); }

            private IEnumerator Start()
            {
                int pcLevel = 0;
                string[] qn = QualitySettings.names;
                for (int i = 0; i < qn.Length; i++) if (qn[i] == "PC") pcLevel = i;
                QualitySettings.SetQualityLevel(pcLevel);
                string rpName = GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "NULL";
                L("BOOT unity=" + Application.unityVersion + " version=" + Application.version + " platform=" + Application.platform +
                  " gfx=" + SystemInfo.graphicsDeviceName + " api=" + SystemInfo.graphicsDeviceType + " quality=" + qn[pcLevel] +
                  " rp=" + rpName + " startScene=" + SceneManager.GetActiveScene().name + " screen=" + Screen.width + "x" + Screen.height);

                _json.AppendLine("{");
                _json.AppendLine("  \"task\": \"GR-P0-05\",");
                _json.AppendLine("  \"unityVersion\": \"" + Esc(Application.unityVersion) + "\",");
                _json.AppendLine("  \"platform\": \"" + Application.platform + "\",");
                _json.AppendLine("  \"graphicsDevice\": \"" + Esc(SystemInfo.graphicsDeviceName) + "\",");
                _json.AppendLine("  \"graphicsApi\": \"" + SystemInfo.graphicsDeviceType + "\",");
                _json.AppendLine("  \"qualityLevel\": \"" + Esc(qn[pcLevel]) + "\",");
                _json.AppendLine("  \"renderPipeline\": \"" + Esc(rpName) + "\",");

                yield return WaitRealtime(0.5f);
                Scene startScene = SceneManager.GetActiveScene();
                foreach (GameObject go in startScene.GetRootGameObjects())
                    if (go != null && go != gameObject) go.SetActive(false);

                int labOk = 0;
                List<string> buildingJson = new List<string>();
                foreach (BuildingSpec spec in Specs)
                {
                    yield return null;
                    string bj;
                    bool ok = BuildAndCaptureR4(spec, out bj);
                    buildingJson.Add(bj);
                    if (ok) labOk++; else _allOk = false;
                }
                _json.AppendLine("  \"renderLabOkCount\": " + labOk + ",");
                _json.AppendLine("  \"r4Buildings\": [" + string.Join(",", buildingJson.ToArray()) + "],");

                foreach (GameObject go in startScene.GetRootGameObjects())
                    if (go != null && go != gameObject) go.SetActive(true);
                yield return null;

                bool liveOk = false;
                yield return CaptureLiveGameplaySuite(v => liveOk = v);
                if (!liveOk) _allOk = false;
                if (!_runtimeChecksOk) _allOk = false;
                _json.AppendLine("  \"liveGameplayOk\": " + (liveOk ? "true" : "false") + ",");
                _json.AppendLine("  \"screenCaptureOk\": " + _screenCaptureOk + ",");
                _json.AppendLine("  \"screenCaptureFail\": " + _screenCaptureFail + ",");
                _json.AppendLine("  \"renderCaptureOk\": " + _renderOk + ",");
                _json.AppendLine("  \"renderCaptureFail\": " + _renderFail + ",");
                _json.AppendLine("  \"environmentCaptureCount\": " + _envCaptureCount + ",");
                _json.AppendLine("  \"lightingABPairCount\": " + _abPairCount + ",");
                _json.AppendLine("  \"runtimeChecksOk\": " + (_runtimeChecksOk ? "true" : "false") + ",");
                _json.AppendLine("  \"captureStats\": [" + string.Join(",", _captureStatsJson.ToArray()) + "],");
                _json.AppendLine("  \"ok\": " + (_allOk ? "true" : "false") + ",");
                _json.AppendLine("  \"log\": [" + JoinJson(_lines) + "]");
                _json.AppendLine("}");
                try
                {
                    File.WriteAllText(Path.Combine(s_outDir, "verify.json"), _json.ToString(), new UTF8Encoding(false));
                    File.WriteAllText(Path.Combine(s_outDir, "verify.log"), _log.ToString(), new UTF8Encoding(false));
                }
                catch (Exception ex) { Debug.LogError("[GRP0_05-VERIFY] WRITE_REPORT_EX " + ex); _allOk = false; }
                L("DONE ok=" + _allOk);
                yield return null;
                Application.Quit(_allOk ? 0 : 3);
            }

            // ============================================================ R4 render lab
            private bool BuildAndCaptureR4(BuildingSpec spec, out string json)
            {
                json = "";
                GameObject root = new GameObject("LabR4_" + spec.id);
                root.layer = VerifyLayer;
                root.transform.SetParent(transform, false);
                try
                {
                    RenderSettings.ambientMode = AmbientMode.Flat;
                    RenderSettings.ambientLight = new Color(0.550f, 0.585f, 0.620f, 1f);   // P0-05 ambient (matches battlefield)
                    RenderSettings.fog = false;
                    RenderSettings.skybox = null;

                    Shader lit = Shader.Find("Universal Render Pipeline/Lit");
                    GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    ground.name = "Ground";
                    ground.layer = VerifyLayer;
                    ground.transform.SetParent(root.transform, false);
                    ground.transform.localPosition = new Vector3(0f, -0.05f, 0f);
                    ground.transform.localScale = new Vector3(90f, 0.1f, 90f);
                    Collider gc = ground.GetComponent<Collider>();
                    if (gc != null) UnityEngine.Object.Destroy(gc);
                    if (lit != null)
                    {
                        Material gm = new Material(lit);
                        if (gm.HasProperty("_BaseColor")) gm.SetColor("_BaseColor", new Color(0.30f, 0.31f, 0.32f, 1f));
                        if (gm.HasProperty("_Smoothness")) gm.SetFloat("_Smoothness", 0.15f);
                        if (gm.HasProperty("_Metallic")) gm.SetFloat("_Metallic", 0f);
                        ground.GetComponent<Renderer>().sharedMaterial = gm;
                    }

                    GameObject sunGo = new GameObject("Sun");
                    sunGo.layer = VerifyLayer;
                    sunGo.transform.SetParent(root.transform, false);
                    sunGo.transform.rotation = Quaternion.Euler(47f, -38f, 0f);   // P0-05 TunedSunPitch/Yaw
                    Light sun = sunGo.AddComponent<Light>();
                    sun.type = LightType.Directional;
                    sun.color = new Color(1.000f, 0.955f, 0.880f, 1f);
                    sun.intensity = 1.34f;
                    sun.shadows = LightShadows.Soft;
                    sun.shadowStrength = 0.62f;
                    sun.cullingMask = 1 << VerifyLayer;

                    GameObject fillGo = new GameObject("Fill");
                    fillGo.layer = VerifyLayer;
                    fillGo.transform.SetParent(root.transform, false);
                    fillGo.transform.rotation = Quaternion.Euler(44f, 142f, 0f);
                    Light fill = fillGo.AddComponent<Light>();
                    fill.type = LightType.Directional;
                    fill.color = new Color(0.74f, 0.82f, 0.93f, 1f);
                    fill.intensity = 0.38f;
                    fill.shadows = LightShadows.None;
                    fill.cullingMask = 1 << VerifyLayer;

                    GameObject camGo = new GameObject("Cam");
                    camGo.layer = VerifyLayer;
                    camGo.transform.SetParent(root.transform, false);
                    Camera cam = camGo.AddComponent<Camera>();
                    cam.orthographic = true;
                    cam.nearClipPlane = 0.1f;
                    cam.farClipPlane = 400f;
                    cam.clearFlags = CameraClearFlags.SolidColor;
                    cam.backgroundColor = new Color(0.620f, 0.680f, 0.720f, 1f);
                    cam.cullingMask = 1 << VerifyLayer;
                    cam.allowHDR = false;
                    cam.allowMSAA = false;
                    cam.depth = 50;

                    int bSlots, bPbr, bTex, bFb, rSlots, rPbr, rTex, rFb;
                    List<string> bMats, rMats, bRaw, rRaw;
                    int bRenderers = 0, rRenderers = 0;
                    long bTris, rTris;
                    GameObject blue = SpawnR4(root.transform, spec, "Blue", 0, Vector3.zero, out bSlots, out bPbr, out bTex, out bFb, out bMats, out bRaw, out bRenderers, out bTris);
                    GameObject red = null;
                    rSlots = rPbr = rTex = rFb = 0; rMats = new List<string>(); rRaw = new List<string>(); rTris = 0;
                    bool allSpawned = blue != null;
                    Bounds bb = blue != null ? ComputeBounds(blue) : new Bounds(new Vector3(0f, 2.5f, 0f), new Vector3(8f, 5f, 5f));
                    Bounds rb = bb;
                    Bounds pb = bb;
                    if (blue != null)
                    {
                        red = SpawnR4(root.transform, spec, "Red", 1, new Vector3(10.0f, 0f, 0f), out rSlots, out rPbr, out rTex, out rFb, out rMats, out rRaw, out rRenderers, out rTris);
                        allSpawned = allSpawned && red != null;
                        if (red != null) { rb = ComputeBounds(red); pb = bb; pb.Encapsulate(rb); }
                    }

                    string pre = spec.id + "_R4_";
                    bool fB = false, sB = false, elB = false, rtsB = false, fR = false, elR = false, pair = false;
                    if (allSpawned)
                    {
                        // Identical camera presets for all three buildings: same pitch/yaw/dist/orthoSize.
                        // Single views: blue at origin only; red hidden.
                        red.SetActive(false);
                        fB = CaptureCam(cam, pre + "front_Blue.png", bb.center, 8f, 0f, 42f, 5.6f);
                        sB = CaptureCam(cam, pre + "side_Blue.png", bb.center, 8f, 90f, 42f, 5.6f);
                        elB = CaptureCam(cam, pre + "elevated_Blue.png", bb.center, 28f, 35f, 44f, 6.4f);
                        rtsB = CaptureCam(cam, pre + "game_rts_Blue.png", bb.center, 52f, 45f, 46f, 6.6f);
                        blue.SetActive(false); red.SetActive(true);
                        fR = CaptureCam(cam, pre + "front_Red.png", rb.center, 8f, 0f, 42f, 5.6f);
                        elR = CaptureCam(cam, pre + "elevated_Red.png", rb.center, 28f, 35f, 44f, 6.4f);
                        blue.SetActive(true);
                        // same-frame Blue + Red comparison (blue at -5, red at +5)
                        blue.transform.localPosition = new Vector3(-5.0f, 0f, 0f);
                        red.transform.localPosition = new Vector3(5.0f, 0f, 0f);
                        Bounds pb2 = new Bounds(bb.center + new Vector3(-5.0f, 0f, 0f), bb.size);
                        Bounds rb2 = new Bounds(rb.center + new Vector3(-5.0f, 0f, 0f), rb.size);
                        pb2.Encapsulate(rb2);
                        pair = CaptureCam(cam, pre + "BlueRed_same_frame.png", pb2.center, 52f, 45f, 54f, 8.6f);
                    }
                    bool slotOk = allSpawned && bSlots == ExpectedSlots && rSlots == ExpectedSlots && bFb == 0 && rFb == 0 &&
                                  bPbr == ExpectedSlots && rPbr == ExpectedSlots && bTex == ExpectedSlots && rTex == ExpectedSlots;
                    bool ok = allSpawned && slotOk && fB && sB && elB && rtsB && fR && elR && pair;
                    L("R4_BUILDING id=" + spec.id + " title=" + spec.title + " ok=" + ok + " blueSlots=" + bSlots + " redSlots=" + rSlots +
                      " bluePbr=" + bPbr + " redPbr=" + rPbr + " blueTex3=" + bTex + " redTex3=" + rTex + " fallback=" + bFb + "/" + rFb +
                      " blueTris=" + bTris + " redTris=" + rTris + " singleBounds=" + bb.size.ToString("F2") + " pairBounds=" + pb.size.ToString("F2") +
                      " images=" + fB + "/" + sB + "/" + elB + "/" + rtsB + "/" + fR + "/" + elR + "/" + pair);
                    StringBuilder sj = new StringBuilder();
                    sj.Append("{");
                    sj.Append("\"id\":\"" + spec.id + "\",\"title\":\"" + spec.title + "\",\"resource\":\"" + spec.resource + "\",\"materialDir\":\"" + spec.matDir + "\",");
                    sj.Append("\"ok\":" + (ok ? "true" : "false") + ",");
                    sj.Append("\"singleBoundsSize\":\"" + bb.size.ToString("F2") + "\",");
                    sj.Append("\"blue\":{\"slots\":" + bSlots + ",\"pbr\":" + bPbr + ",\"tex3\":" + bTex + ",\"fallback\":" + bFb + ",\"renderers\":" + bRenderers + ",\"tris\":" + bTris + ",\"materials\":[" + JoinJson(bMats) + "],\"rawSlots\":[" + JoinJson(bRaw) + "]},");
                    sj.Append("\"red\":{\"slots\":" + rSlots + ",\"pbr\":" + rPbr + ",\"tex3\":" + rTex + ",\"fallback\":" + rFb + ",\"renderers\":" + rRenderers + ",\"tris\":" + rTris + ",\"materials\":[" + JoinJson(rMats) + "],\"rawSlots\":[" + JoinJson(rRaw) + "]},");
                    sj.Append("\"images\":{\"frontBlue\":" + (fB ? "true" : "false") + ",\"sideBlue\":" + (sB ? "true" : "false") + ",\"elevatedBlue\":" + (elB ? "true" : "false") +
                              ",\"gameRtsBlue\":" + (rtsB ? "true" : "false") + ",\"frontRed\":" + (fR ? "true" : "false") + ",\"elevatedRed\":" + (elR ? "true" : "false") + ",\"blueRedSameFrame\":" + (pair ? "true" : "false") + "}");
                    sj.Append("}");
                    json = sj.ToString();
                    return ok;
                }
                catch (Exception ex)
                {
                    L("R4_BUILDING_EX id=" + spec.id + " " + ex.GetType().Name + ": " + ex.Message);
                    return false;
                }
                finally
                {
                    if (root != null) UnityEngine.Object.Destroy(root);
                }
            }

            private static string NormalizeSlot(string raw)
            {
                if (raw == null) return "";
                int cut = raw.IndexOf(" (Instance)", StringComparison.Ordinal);
                if (cut > 0) raw = raw.Substring(0, cut);
                return raw.Trim();
            }

            private static string MapSlot(string raw, int team)
            {
                string n = NormalizeSlot(raw);
                if (n == "M_BldBody") return team == 0 ? "M_BldBody_Blue" : "M_BldBody_Red";
                if (n == "M_BldBody_Blue" || n == "M_BldBody_Red") return n;
                if (n == "M_BldRoof") return team == 0 ? "M_BldRoof_Blue" : "M_BldRoof_Red";
                if (n == "M_BldRoof_Blue" || n == "M_BldRoof_Red") return n;
                if (n == "M_BldStripe") return team == 0 ? "M_BldStripe_Blue" : "M_BldStripe_Red";
                if (n == "M_BldStripe_Blue" || n == "M_BldStripe_Red") return n;
                if (n == "M_BldConcrete") return team == 1 ? "M_BldConcrete_Red" : "M_BldConcrete";
                if (n == "M_BldConcrete_Red") return n;
                if (n == "M_BldDark" || n == "M_BldMetal" || n == "M_BldGlass" || n == "M_BldWood") return n;
                return null;
            }

            private GameObject SpawnR4(Transform parent, BuildingSpec spec, string label, int team, Vector3 localPos,
                out int slots, out int pbrHits, out int tex3ch, out int fallbacks, out List<string> mats, out List<string> rawSlots,
                out int rendererCount, out long tris)
            {
                slots = 0; pbrHits = 0; tex3ch = 0; fallbacks = 0; rendererCount = 0; tris = 0;
                mats = new List<string>(); rawSlots = new List<string>();
                GameObject prefab = Resources.Load<GameObject>(spec.resource);
                if (prefab == null) { L("PREFAB_MISSING " + spec.resource); return null; }
                GameObject go = UnityEngine.Object.Instantiate(prefab, parent);
                go.name = spec.id + "_R4_" + label;
                go.transform.localPosition = localPos;
                go.transform.localRotation = prefab.transform.localRotation;
                go.transform.localScale = Vector3.one;
                SetLayerRecursive(go, VerifyLayer);
                Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
                foreach (Renderer r in rs)
                {
                    rendererCount++;
                    MeshFilter mf = r.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null && mf.sharedMesh.isReadable) tris += mf.sharedMesh.triangles.Length / 3;
                    Material[] ms = r.sharedMaterials;
                    for (int k = 0; k < ms.Length; k++)
                    {
                        string rawName = ms[k] != null ? ms[k].name : "";
                        rawSlots.Add(NormalizeSlot(rawName));
                        slots++;
                        string mapped = MapSlot(rawName, team);
                        if (mapped == null) { fallbacks++; mats.Add("UNMAPPED:" + NormalizeSlot(rawName)); continue; }
                        Material m = Resources.Load<Material>(spec.matDir + mapped);
                        if (m == null) { fallbacks++; mats.Add(mapped + "|MISSING"); continue; }
                        ms[k] = m;
                        pbrHits++;
                        bool lit = m.shader != null && m.shader.name == "Universal Render Pipeline/Lit";
                        bool hasBase = m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null;
                        bool hasBump = m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap") != null;
                        bool hasMs = m.HasProperty("_MetallicGlossMap") && m.GetTexture("_MetallicGlossMap") != null;
                        bool hasOccl = m.HasProperty("_OcclusionMap") && m.GetTexture("_OcclusionMap") != null;
                        if (hasBase && hasBump && hasMs) tex3ch++;
                        mats.Add(mapped + "|shader=" + (m.shader != null ? m.shader.name : "NULL") + "|base=" + hasBase + "|normal=" + hasBump +
                                 "|metalSmooth=" + hasMs + "|occl=" + hasOccl + "|lit=" + lit);
                    }
                    r.sharedMaterials = ms;
                    r.shadowCastingMode = ShadowCastingMode.On;
                    r.receiveShadows = true;
                }
                return go;
            }

            private static Bounds ComputeBounds(GameObject go)
            {
                Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
                bool has = false;
                Bounds b = new Bounds(go.transform.position, Vector3.zero);
                foreach (Renderer r in rs)
                {
                    if (r == null) continue;
                    if (!has) { b = r.bounds; has = true; }
                    else b.Encapsulate(r.bounds);
                }
                return b;
            }

            private static void SetLayerRecursive(GameObject go, int layer)
            {
                go.layer = layer;
                foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            }

            private bool CaptureCam(Camera cam, string fileName, Vector3 target, float pitch, float yaw, float dist, float orthoSize)
            {
                return CaptureCamSize(cam, fileName, target, pitch, yaw, dist, orthoSize, 1280, 720);
            }

            private bool CaptureCamSize(Camera cam, string fileName, Vector3 target, float pitch, float yaw, float dist, float orthoSize, int W, int H)
            {
                RenderTexture rt = null; Texture2D tex = null;
                try
                {
                    Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
                    cam.orthographic = true;
                    cam.orthographicSize = Mathf.Max(0.5f, orthoSize);
                    cam.transform.rotation = rot;
                    cam.transform.position = target - rot * Vector3.forward * dist;
                    rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
                    rt.antiAliasing = 1;
                    rt.Create();
                    cam.targetTexture = rt;
                    System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
                    cam.Render();
                    sw.Stop();
                    RenderTexture prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    tex = new Texture2D(W, H, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                    tex.Apply();
                    RenderTexture.active = prev;
                    cam.targetTexture = null;
                    Color32[] px = tex.GetPixels32();
                    double sum = 0, sumSq = 0; int min = 255, max = 0; long dark = 0, bright = 0;
                    for (int i = 0; i < px.Length; i++)
                    {
                        Color32 c = px[i];
                        double lum = (c.r + c.g + c.b) / 3.0;
                        if (lum < min) min = (int)lum; if (lum > max) max = (int)lum;
                        if (lum < 30.0) dark++;
                        if (lum > 235.0) bright++;
                        sum += lum; sumSq += lum * lum;
                    }
                    double mean = sum / px.Length;
                    double std = Math.Sqrt(Math.Max(0.0, sumSq / px.Length - mean * mean));
                    double darkPct = 100.0 * dark / px.Length;
                    double brightPct = 100.0 * bright / px.Length;
                    byte[] png = tex.EncodeToPNG();
                    File.WriteAllBytes(Path.Combine(s_outDir, fileName), png);
                    bool nonSolid = (max - min) > 30 && std > 4.0 && png != null && png.Length > 8000;
                    L("RENDER file=" + fileName + " dims=" + W + "x" + H + " bytes=" + (png != null ? png.Length : 0) +
                      " lumMean=" + mean.ToString("F1") + " lumStd=" + std.ToString("F2") + " darkPct=" + darkPct.ToString("F1") +
                      " brightPct=" + brightPct.ToString("F1") + " renderMs=" + sw.Elapsed.TotalMilliseconds.ToString("F1") +
                      " nonSolid=" + nonSolid);
                    _captureStatsJson.Add("{\"file\":\"" + Esc(fileName) + "\",\"w\":" + W + ",\"h\":" + H + ",\"bytes\":" + (png != null ? png.Length : 0) +
                        ",\"mean\":" + mean.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) +
                        ",\"std\":" + std.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) +
                        ",\"min\":" + min + ",\"max\":" + max +
                        ",\"darkPct\":" + darkPct.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) +
                        ",\"brightPct\":" + brightPct.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) +
                        ",\"renderMs\":" + sw.Elapsed.TotalMilliseconds.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + "}");
                    if (fileName.StartsWith("ENV_") || fileName.StartsWith("AB_")) _envCaptureCount++;
                    if (nonSolid) _renderOk++; else _renderFail++;
                    return nonSolid;
                }
                catch (Exception ex)
                {
                    L("RENDER_EX file=" + fileName + " " + ex.GetType().Name + ": " + ex.Message);
                    _renderFail++;
                    return false;
                }
                finally
                {
                    if (tex != null) UnityEngine.Object.Destroy(tex);
                    if (rt != null) { rt.Release(); UnityEngine.Object.Destroy(rt); }
                }
            }

            // ============================================================ live gameplay smoke suite
            private IEnumerator CaptureLiveGameplaySuite(Action<bool> setResult)
            {
                bool ok = true;
                Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
                yield return null; yield return null;
                yield return WaitRealtime(0.8f);
                bool dimsOk = Screen.width == 1280 && Screen.height == 720;
                L("RESOLUTION request=1280x720 actual=" + Screen.width + "x" + Screen.height + " dimsOk=" + dimsOk);
                if (!dimsOk) ok = false;
                SceneManager.LoadScene("01_GreyboxBattle", LoadSceneMode.Single);
                yield return null;
                yield return WaitRealtime(2.0f);
                yield return new WaitForEndOfFrame();
                P1BattleManager mgr = UnityEngine.Object.FindFirstObjectByType<P1BattleManager>();
                if (mgr == null) { L("MANAGER_MISSING 1280x720"); ok = false; }
                else
                {
                    int wait = 0;
                    while (!(bool)GetField(mgr, "initialized") && wait++ < 120) yield return null;
                    ok &= CaptureScreen("PC_run_1280x720_battle.png");
                    string layout = AnalyzeHudLayout(mgr, "1280x720");
                    L("HUD_LAYOUT 1280x720 " + layout);
                    if (layout.IndexOf("overlaps=0", StringComparison.Ordinal) < 0 || layout.IndexOf("outOfBounds=0", StringComparison.Ordinal) < 0) ok = false;
                    bool bfOk = false;
                    yield return CaptureBattlefieldBuildings(mgr, v => bfOk = v);
                    if (!bfOk) ok = false;
                    yield return null; yield return new WaitForEndOfFrame();
                    ok &= CaptureScreen("PC_run_1280x720_battle_R4_scene.png");

                    ClickGui(mgr, RectMethod(mgr, "TechHeaderBtnRect").center);
                    yield return null; yield return new WaitForEndOfFrame();
                    bool techExp = (bool)GetField(mgr, "hudTechExpanded");
                    L("TECH_PANEL expanded=" + techExp + " via=header_click");
                    if (!techExp) ok = false;
                    string techLayout = AnalyzeTechLayout(mgr);
                    L("HUD_TECH_LAYOUT 1280x720 " + techLayout);
                    if (techLayout.IndexOf("overlaps=0", StringComparison.Ordinal) < 0 || techLayout.IndexOf("insideDock=True", StringComparison.Ordinal) < 0) ok = false;
                    ok &= CaptureScreen("PC_run_1280x720_tech_expanded.png");

                    ClickGui(mgr, RectMethod(mgr, "TechHeaderBtnRect").center);
                    yield return null;
                    // GR-P0-05：更高分辨率（1600x900）HUD 布局 / 科技面板复核，随后恢复 1280x720。
                    Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
                    yield return null; yield return WaitRealtime(0.7f); yield return new WaitForEndOfFrame();
                    bool hiDims = Screen.width == 1600 && Screen.height == 900;
                    L("RESOLUTION_HI request=1600x900 actual=" + Screen.width + "x" + Screen.height + " dimsOk=" + hiDims);
                    if (!hiDims) ok = false;
                    string hiLayout = AnalyzeHudLayout(mgr, "1600x900");
                    L("HUD_LAYOUT 1600x900 " + hiLayout);
                    if (hiLayout.IndexOf("overlaps=0", StringComparison.Ordinal) < 0 || hiLayout.IndexOf("outOfBounds=0", StringComparison.Ordinal) < 0) ok = false;
                    ok &= CaptureScreen("PC_run_1600x900_battle.png");
                    ClickGui(mgr, RectMethod(mgr, "TechHeaderBtnRect").center);
                    yield return null; yield return new WaitForEndOfFrame();
                    bool hiTechExp = (bool)GetField(mgr, "hudTechExpanded");
                    string hiTechLayout = AnalyzeTechLayout(mgr);
                    L("TECH_PANEL_HI 1600x900 expanded=" + hiTechExp + " " + hiTechLayout);
                    if (!hiTechExp || hiTechLayout.IndexOf("overlaps=0", StringComparison.Ordinal) < 0 || hiTechLayout.IndexOf("insideDock=True", StringComparison.Ordinal) < 0) ok = false;
                    ok &= CaptureScreen("PC_run_1600x900_tech_expanded.png");
                    ClickGui(mgr, RectMethod(mgr, "TechHeaderBtnRect").center);
                    yield return null;
                    Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
                    yield return null; yield return WaitRealtime(0.7f); yield return new WaitForEndOfFrame();
                    L("RESOLUTION_RESTORE actual=" + Screen.width + "x" + Screen.height + " (resolved=" + (Screen.width == 1280 && Screen.height == 720) + ")");
                    int[] tickets = (int[])GetField(mgr, "Tickets");
                    tickets[0] = 0;
                    Invoke(mgr, "EvaluateVictoryGdd");
                    yield return null; yield return new WaitForEndOfFrame();
                    bool over = (bool)GetField(mgr, "gameOver");
                    string reason = (string)GetField(mgr, "lastEndReason");
                    string result = (string)GetField(mgr, "resultText");
                    L("SETTLEMENT gameOver=" + over + " reason=" + reason + " result=" + result);
                    if (!over) ok = false;
                    ok &= CaptureScreen("PC_run_1280x720_settlement.png");
                }
                if (!ok) _allOk = false;
                setResult(ok);
            }

            // ============================================================ GR-P0-05 real battlefield integration
            private IEnumerator CaptureBattlefieldBuildings(P1BattleManager mgr, Action<bool> setResult)
            {
                bool ok = true;
                P1BaseSystem sys = mgr.BaseSystem;
                P1Building[] preBases = UnityEngine.Object.FindObjectsByType<P1Building>(FindObjectsSortMode.None);
                foreach (P1Building pb in preBases) L("BF_PREEXIST kind=" + pb.kind + " team=" + pb.team + " variant=" + pb.modelVariant + " pos=" + pb.transform.position.ToString("F1"));
                // 在真实 01_GreyboxBattle 场景中通过游戏内建筑生成路径（P1BaseSystem.SpawnBuilding）补建三座核心建筑（蓝/红各一座，完成态），
                // 以验证正式运行时加载路径（R4 优先、阵营材质、阴影、接地、道路与 HUD）。
                EnsureCoreBuildingsForEvidence(sys);
                yield return null;
                yield return new WaitForEndOfFrame();
                yield return WaitRealtime(0.7f);
                yield return new WaitForEndOfFrame();
                P1Building[] bases = UnityEngine.Object.FindObjectsByType<P1Building>(FindObjectsSortMode.None);
                LogRuntimeChecks(mgr, "battlefield-1280x720");
                L("BF_SCAN scene=" + SceneManager.GetActiveScene().name + " baseEntities=" + bases.Length +
                  " rp=" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "NULL") +
                  " shadows=" + QualitySettings.shadows + " shadowDist=" + QualitySettings.shadowDistance +
                  " ambient=" + RenderSettings.ambientLight + " fog=" + RenderSettings.fog + "(" + RenderSettings.fogStartDistance + ".." + RenderSettings.fogEndDistance + ")");
                int coreCount = 0;
                Camera bc = null;
                GameObject bcGo = null;
                try
                {
                    bcGo = new GameObject("BF_EvidenceCam");
                    bcGo.transform.SetParent(transform, false);
                    bc = bcGo.AddComponent<Camera>();
                    bc.enabled = false;
                    bc.depth = -20;
                    bc.cullingMask = ~(1 << 5);
                    bc.nearClipPlane = 0.3f; bc.farClipPlane = 600f;
                    bc.allowHDR = false; bc.allowMSAA = false;
                    bc.clearFlags = CameraClearFlags.Skybox;
                    // URP 摄像机附加数据：让软粒子/深度淡出与阴影/后处理走与游戏主摄像机一致的 URP 通道。
                    try
                    {
                        UniversalAdditionalCameraData ucd = bcGo.AddComponent<UniversalAdditionalCameraData>();
                        ucd.renderShadows = true;
                        ucd.renderPostProcessing = true;
                        ucd.antialiasing = AntialiasingMode.None;
                        ucd.requiresDepthTexture = true;
                        ucd.requiresColorTexture = false;
                    }
                    catch (Exception uex) { L("BF_URP_CAMDATA_EX " + uex.GetType().Name + ": " + uex.Message); }
                    for (int kind = 3; kind <= 5; kind++)
                    {
                        string id = kind == 3 ? "V14" : kind == 4 ? "V15A" : "V15B";
                        string dir = kind == 3 ? "V14/" : kind == 4 ? "V15A/" : "V15B/";
                        for (int team = 0; team <= 1; team++)
                        {
                            P1Building found = null;
                            foreach (P1Building be in bases) if (be != null && be.kind == kind && be.team == team) { found = be; break; }
                            if (found == null) { L("BF_BUILDING_MISSING kind=" + kind + " team=" + team); ok = false; continue; }
                            coreCount++;
                            Transform mm = found.ModelRoot != null ? found.ModelRoot.Find("ModelMesh") : null;
                            int slots = 0, r3 = 0, fb = 0; long tris = 0; string fbDetail = "";
                            if (mm != null)
                            {
                                foreach (Renderer r in mm.GetComponentsInChildren<Renderer>(true))
                                {
                                    MeshFilter mf = r.GetComponent<MeshFilter>();
                                    if (mf != null && mf.sharedMesh != null && mf.sharedMesh.isReadable) tris += mf.sharedMesh.triangles.Length / 3;
                                    foreach (Material sm in r.sharedMaterials)
                                    {
                                        string raw = sm != null ? sm.name : "";
                                        string mapped = MapSlot(raw, team);
                                        Material exp = mapped != null ? Resources.Load<Material>("P1Buildings/Materials/R4/" + dir + mapped) : null;
                                        slots++;
                                        bool sameTex = exp != null && sm != null &&
                                                       sm.GetTexture("_BaseMap") == exp.GetTexture("_BaseMap") &&
                                                       sm.GetTexture("_BumpMap") == exp.GetTexture("_BumpMap") &&
                                                       sm.GetTexture("_MetallicGlossMap") == exp.GetTexture("_MetallicGlossMap");
                                        bool same = exp != null && sm != null && (sm == exp || (sm.name == exp.name && sameTex));
                                        if (same)
                                        {
                                            r3++;
                                            if (!(exp.HasProperty("_BaseMap") && exp.GetTexture("_BaseMap") != null &&
                                                  exp.HasProperty("_BumpMap") && exp.GetTexture("_BumpMap") != null &&
                                                  exp.HasProperty("_MetallicGlossMap") && exp.GetTexture("_MetallicGlossMap") != null)) { fb++; fbDetail += raw + ":missingTexMap;"; }
                                        }
                                        else
                                        {
                                            fb++;
                                            fbDetail += raw + "->" + mapped + "(exp=" + (exp != null) + ",texEq=" + sameTex + ",sm=" + (sm != null ? sm.name : "null") + ");";
                                        }
                                    }
                                }
                            }
                            bool bOk = found.modelVariant == "R4" && mm != null && slots > 0 && fb == 0 && r3 == slots;
                            L("BF_BUILDING id=" + id + " kind=" + kind + " team=" + team + " variant=" + found.modelVariant + " model=" + (mm != null) +
                              " slots=" + slots + " r4Slots=" + r3 + " fallbackOrMissingTex=" + fb + " tris=" + tris +
                              " pos=" + found.transform.position.ToString("F1") + " ok=" + bOk + (fb > 0 ? " detail=" + fbDetail : ""));
                            if (!bOk) ok = false;
                            if (mm == null) continue;
                            Bounds bb = ComputeBounds(mm.gameObject);
                            float span = Mathf.Max(bb.extents.x * 1.55f, bb.extents.y * 1.75f, bb.extents.z * 1.55f);
                            string pre = "BF_" + id + "_" + (team == 0 ? "Blue" : "Red") + "_";
                            bool f = CaptureCam(bc, pre + "front.png", bb.center, 10f, 0f, span * 3.2f, span);
                            bool s = CaptureCam(bc, pre + "side.png", bb.center, 10f, 90f, span * 3.2f, span);
                            bool e = CaptureCam(bc, pre + "elevated.png", bb.center, 28f, 35f, span * 3.2f, span);
                            bool rt = CaptureCam(bc, pre + "rts.png", bb.center, 52f, 45f, span * 3.2f, span);
                            if (!(f && s && e && rt)) ok = false;
                            if (kind == 3 && team == 0)
                            {
                                // 道路连接：从基地台地入口朝主路拍摄；地形融合：广角斜俯看建筑与地面/植被/阴影。
                                Vector3 roadTarget = found.transform.position + new Vector3(0f, 0.5f, 6f);
                                CaptureCam(bc, "BF_V14_Blue_road_connection.png", roadTarget, 24f, 180f, span * 3.6f, span * 1.45f);
                                CaptureCam(bc, "BF_V14_Blue_terrain_fusion.png", found.transform.position + new Vector3(0f, 0.8f, 0f), 38f, 135f, span * 4.2f, span * 1.8f);
                            }
                            if (kind == 5 && team == 0)
                                CaptureCam(bc, "BF_V15B_Blue_terrain_fusion.png", found.transform.position + new Vector3(0f, 0.8f, 0f), 36f, 35f, span * 4.2f, span * 1.8f);
                        }
                    }
                    // 三座建筑同场整体：蓝方基地三座核心建筑同框（远景 RTS 视角）。
                    P1Building b14 = null, b15a = null, b15b = null;
                    foreach (P1Building q in bases)
                    {
                        if (q == null || q.team != 0) continue;
                        if (q.kind == 3) b14 = q; else if (q.kind == 4) b15a = q; else if (q.kind == 5) b15b = q;
                    }
                    if (b14 != null && b15a != null && b15b != null)
                    {
                        Bounds all = ComputeBounds(b14.gameObject); all.Encapsulate(ComputeBounds(b15a.gameObject)); all.Encapsulate(ComputeBounds(b15b.gameObject));
                        float wide = Mathf.Max(all.extents.x, all.extents.z) * 1.55f;
                        bool okAll = CaptureCam(bc, "BF_AllThree_Blue_rts.png", all.center, 52f, 45f, wide * 3.0f, wide);
                        if (!okAll) ok = false;
                    }
                    // 蓝红阵营同屏战场：包含双方核心建筑群。
                    if (b14 != null)
                    {
                        Bounds both = ComputeBounds(b14.gameObject);
                        foreach (P1Building q in bases) if (q != null && q.team == 1 && (q.kind == 3 || q.kind == 4 || q.kind == 5)) both.Encapsulate(ComputeBounds(q.gameObject));
                        float wide = Mathf.Max(both.extents.x, both.extents.z) * 1.18f;
                        bool okBoth = CaptureCam(bc, "BF_BlueRed_battlefield_sameframe.png", both.center, 48f, 45f, wide * 2.6f, wide);
                        if (!okBoth) ok = false;
                    }
                    // GR-P0-05：整体战场/光照 A/B/高地/民房/道路材质/废墟弹坑/植被真实战场取证。
                    if (bc != null)
                    {
                        LogSceneProbe();
                        bool envOk = CaptureEnvironmentSuite(mgr, bc, b14);
                        if (!envOk) ok = false;
                    }
                }
                catch (Exception ex) { L("BF_EX " + ex.GetType().Name + ": " + ex.Message); ok = false; }
                finally { if (bcGo != null) UnityEngine.Object.Destroy(bcGo); }
                L("BF_SUMMARY coreBuildings=" + coreCount + " ok=" + ok);
                setResult(ok);
            }

            // ============================================================ GR-P0-05 battlefield art direction evidence
            private void LogSceneProbe()
            {
                try
                {
                    var tx = GameObject.Find("Terrain");
                    if (tx != null)
                    {
                        var mr = tx.GetComponent<MeshRenderer>();
                        Material m = mr != null ? mr.sharedMaterial : null;
                        Texture bm = m != null && m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : null;
                        Texture mt = m != null ? m.mainTexture : null;
                        L("PROBE terrainMat=" + (m != null ? m.name : "null") + " baseMap=" + (bm != null ? bm.name + ":" + bm.width + "x" + bm.height : "null") +
                          " mainTex=" + (mt != null ? mt.name + ":" + mt.width + "x" + mt.height : "null") + " color=" + (m != null && m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString() : "?"));
                    }
                    Renderer[] all = UnityEngine.Object.FindObjectsOfType<Renderer>();
                    int listed = 0;
                    for (int i = 0; i < all.Length; i++)
                    {
                        Renderer r = all[i];
                        if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                        string mn = r.sharedMaterial != null ? r.sharedMaterial.name : "null";
                        Bounds bb = r.bounds;
                        bool nearRoad = bb.min.y < 0.8f && bb.max.x >= 36f && bb.min.x <= 54f && bb.max.z >= 35f && bb.min.z <= 46f;
                        bool envish = mn.Contains("Env") || mn.Contains("Art_Ground") || mn.Contains("Map_") || mn.Contains("hill") || mn.Contains("EnvMat");
                        if ((nearRoad && listed < 30) || (envish && r.bounds.size.y < 0.2f && listed < 45))
                        {
                            listed++;
                            var mf = r.GetComponent<MeshFilter>();
                            int vc = mf != null && mf.sharedMesh != null ? mf.sharedMesh.vertexCount : 0;
                            Texture bm = (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_BaseMap")) ? r.sharedMaterial.GetTexture("_BaseMap") : null;
                            L("PROBE_R " + r.name + " parent=" + (r.transform.parent != null ? r.transform.parent.name : "-") + " mat=" + mn +
                              " tex=" + (bm != null ? bm.name : "-") + " v=" + vc + " c=(" + bb.center.x.ToString("F1") + "," + bb.center.y.ToString("F2") + "," + bb.center.z.ToString("F1") + ") sz=(" + bb.size.x.ToString("F1") + "," + bb.size.y.ToString("F2") + "," + bb.size.z.ToString("F1") + ")");
                        }
                    }
                    L("PROBE_END listed=" + listed + " renderers=" + all.Length);
                    Vector3[] pts = { new Vector3(45f, 0.30f, 43.6f), new Vector3(45f, 0.30f, 36.4f), new Vector3(60f, 0.30f, 63f), new Vector3(30f, 0.30f, 60f) };
                    for (int pi = 0; pi < pts.Length; pi++)
                    {
                        int hits = 0;
                        for (int i = 0; i < all.Length; i++)
                        {
                            Renderer r = all[i];
                            if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                            if (!r.bounds.Contains(pts[pi])) continue;
                            hits++;
                            string mn = r.sharedMaterial != null ? r.sharedMaterial.name : "null";
                            Texture bm = (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_BaseMap")) ? r.sharedMaterial.GetTexture("_BaseMap") : null;
                            var mf = r.GetComponent<MeshFilter>();
                            int vc = mf != null && mf.sharedMesh != null ? mf.sharedMesh.vertexCount : 0;
                            Bounds bb = r.bounds;
                            L("PROBE_PT p" + pi + " " + r.name + " parent=" + (r.transform.parent != null ? r.transform.parent.name : "-") + " mat=" + mn +
                              " tex=" + (bm != null ? bm.name : "-") + " v=" + vc + " c=(" + bb.center.x.ToString("F1") + "," + bb.center.y.ToString("F2") + "," + bb.center.z.ToString("F1") + ") sz=(" + bb.size.x.ToString("F1") + "," + bb.size.y.ToString("F2") + "," + bb.size.z.ToString("F1") + ")");
                        }
                        L("PROBE_PT_END p" + pi + " hits=" + hits);
                    }
                    if (tx != null)
                    {
                        var tmf = tx.GetComponent<MeshFilter>();
                        Mesh tm = tmf != null ? tmf.sharedMesh : null;
                        if (tm != null)
                        {
                            Vector2[] uvs = tm.uv;
                            Vector2 mnUv = new Vector2(999f, 999f), mxUv = new Vector2(-999f, -999f);
                            for (int i = 0; i < uvs.Length; i++) { mnUv = Vector2.Min(mnUv, uvs[i]); mxUv = Vector2.Max(mxUv, uvs[i]); }
                            L("PROBE_TERRAIN_MESH uvMin=" + mnUv.ToString("F2") + " uvMax=" + mxUv.ToString("F2") + " uvCount=" + uvs.Length + " submeshes=" + tm.subMeshCount + " verts=" + tm.vertexCount);
                            Vector3[] vs = tm.vertices;
                            float ymin = 999f, ymax = -999f; int hi = 0;
                            for (int i = 0; i < vs.Length; i++) { if (vs[i].y < ymin) ymin = vs[i].y; if (vs[i].y > ymax) ymax = vs[i].y; if (vs[i].y > 0.3f) hi++; }
                            L("PROBE_TERRAIN_MESH yMin=" + ymin.ToString("F2") + " yMax=" + ymax.ToString("F2") + " vertsAbove0.3=" + hi);
                        }
                    }
                }
                catch (Exception ex) { L("PROBE_EX " + ex.Message); }
            }

            private bool CaptureAB(Camera cam, string baseName, Vector3 target, float pitch, float yaw, float dist, float orthoSize, int W, int H)
            {
                P1LightingV13.SetLegacyAB(true);
                P1PostFx.SetLegacyAB(true);
                string stateA = P1LightingV13.DebugString() + " | " + P1PostFx.DebugString();
                bool a = CaptureCamSize(cam, baseName + "_Legacy_P0_04.png", target, pitch, yaw, dist, orthoSize, W, H);
                P1LightingV13.SetLegacyAB(false);
                P1PostFx.SetLegacyAB(false);
                string stateB = P1LightingV13.DebugString() + " | " + P1PostFx.DebugString();
                bool b = CaptureCamSize(cam, baseName + "_P0_05.png", target, pitch, yaw, dist, orthoSize, W, H);
                _abPairCount++;
                L("AB_PAIR name=" + baseName + " dims=" + W + "x" + H + " legacyOk=" + a + " p005Ok=" + b);
                L("AB_STATE_A " + baseName + " " + stateA + " | shadows=" + QualitySettings.shadows + " cascades=" + QualitySettings.shadowCascades + " shadowDist=" + QualitySettings.shadowDistance + " shadowRes=" + QualitySettings.shadowResolution);
                L("AB_STATE_B " + baseName + " " + stateB + " | shadows=" + QualitySettings.shadows + " cascades=" + QualitySettings.shadowCascades + " shadowDist=" + QualitySettings.shadowDistance + " shadowRes=" + QualitySettings.shadowResolution);
                return a && b;
            }

            private static bool PickTree(float minX, float maxX, float minZ, float maxZ, out Vector3 target)
            {
                target = new Vector3(60f, 3.5f, 90f);
                Vector4[] layout = P1BattlefieldArt.TreeLayout;
                if (layout == null) return false;
                for (int i = 0; i < layout.Length; i++)
                {
                    Vector4 v = layout[i];
                    if (v.x >= minX && v.x <= maxX && v.y >= minZ && v.y <= maxZ)
                    {
                        target = new Vector3(v.x, v.z * 0.42f, v.y);
                        return true;
                    }
                }
                return false;
            }

            private bool CaptureEnvironmentSuite(P1BattleManager mgr, Camera cam, P1Building b14)
            {
                bool ok = true;
                L("ENV_BEGIN scene=" + SceneManager.GetActiveScene().name +
                  " unity=" + Application.unityVersion + " gfx=" + SystemInfo.graphicsDeviceName + " api=" + SystemInfo.graphicsDeviceType +
                  " rp=" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "NULL") +
                  " quality=" + QualitySettings.names[QualitySettings.GetQualityLevel()] + " screen=" + Screen.width + "x" + Screen.height);
                L("LIGHT_PARAMS_P005_ACTIVE " + P1LightingV13.DebugString());
                L("POSTFX_PARAMS_P005_ACTIVE " + P1PostFx.DebugString());
                L("POSTFX_VALUES_P005 postExposure=" + P1PostFx.P005PostExposure + " contrast=" + P1PostFx.P005Contrast + " saturation=" + P1PostFx.P005Saturation +
                  " bloomThreshold=" + P1PostFx.P005BloomThreshold + " bloomIntensity=" + P1PostFx.P005BloomIntensity +
                  " vignette=" + P1PostFx.P005VignetteIntensity + " smhShadows=" + P1PostFx.P005SmhShadows + " smhHighlights=" + P1PostFx.P005SmhHighlights);
                L("PERF_CONFIG_P005 shadows=" + QualitySettings.shadows + " shadowCascades=" + QualitySettings.shadowCascades +
                  " shadowDistance=" + QualitySettings.shadowDistance + " shadowResolution=" + QualitySettings.shadowResolution +
                  " sunShadows=" + (P1LightingV13.DebugString().IndexOf("sunShadows=Soft", StringComparison.Ordinal) >= 0));
                Camera main = Camera.main;
                if (main != null)
                    L("CAMERA_MAIN ortho=" + main.orthographic + " orthoSize=" + main.orthographicSize + " euler=" + main.transform.eulerAngles.ToString("F1") +
                      " pos=" + main.transform.position.ToString("F1") + " near=" + main.nearClipPlane + " far=" + main.farClipPlane +
                      " hdr=" + main.allowHDR + " msaa=" + main.allowMSAA + " bg=" + main.backgroundColor);

                // ---- Task A: same camera / resolution / time lighting A/B ----
                Vector3 overviewTarget = new Vector3(60f, 0f, 46f);
                ok &= CaptureAB(cam, "AB_1280x720_overview", overviewTarget, 55f, 45f, 95f, 34f, 1280, 720);
                ok &= CaptureAB(cam, "AB_1600x900_overview", overviewTarget, 55f, 45f, 95f, 34f, 1600, 900);
                Vector3 bTarget = b14 != null ? ComputeBounds(b14.gameObject).center : new Vector3(32f, 2.2f, 58f);
                ok &= CaptureAB(cam, "AB_1280x720_building_closeup", bTarget, 28f, 35f, 35f, 7.4f, 1280, 720);
                ok &= CaptureAB(cam, "AB_1280x720_road", new Vector3(45f, 0.05f, 40f), 28f, 0f, 18f, 5.5f, 1280, 720);
                Vector3 treeNorth;
                PickTree(46f, 108f, 86f, 104f, out treeNorth);
                ok &= CaptureAB(cam, "AB_1280x720_vegetation", treeNorth, 22f, 30f, 16f, 6.0f, 1280, 720);
                ok &= CaptureAB(cam, "AB_1280x720_ruins", new Vector3(42f, 1.2f, 97f), 28f, 35f, 20f, 6.5f, 1280, 720);
                // Ensure final state is P0-05.
                P1LightingV13.SetLegacyAB(false);
                P1PostFx.SetLegacyAB(false);
                L("AB_RESTORE_FINAL " + P1LightingV13.DebugString() + " | " + P1PostFx.DebugString());

                // ---- Task B: highlands (continuous mesh, before/after same preset handled in report with P0-04 baseline) ----
                Vector3[] hlTargets = { new Vector3(16f, 1.8f, 68f), new Vector3(66f, 1.8f, 66.5f) };
                string[] hlNames = { "NW", "NC" };
                for (int i = 0; i < hlTargets.Length; i++)
                {
                    ok &= CaptureCam(cam, "ENV_highland_" + hlNames[i] + "_front.png", hlTargets[i], 18f, 0f, 24f, 9.0f);
                    ok &= CaptureCam(cam, "ENV_highland_" + hlNames[i] + "_elevated.png", hlTargets[i], 35f, 35f, 26f, 10.0f);
                    ok &= CaptureCam(cam, "ENV_highland_" + hlNames[i] + "_rts.png", hlTargets[i], 55f, 45f, 50f, 12.5f);
                }

                // ---- Task C: three house variants (front / side / elevated / RTS) + row groups ----
                string[] hNames = { "A_Farmhouse", "B_BrickWorkshop", "C_StoneTownhouse" };
                Vector3[] hTargets = { new Vector3(30f, 1.8f, 9.5f), new Vector3(50f, 2.0f, 8.5f), new Vector3(80f, 1.8f, 9.5f) };
                float[] hOrtho = { 4.6f, 5.0f, 4.6f };
                for (int i = 0; i < hNames.Length; i++)
                {
                    bool f = CaptureCam(cam, "ENV_house_" + hNames[i] + "_front.png", hTargets[i], 10f, 180f, 16f, hOrtho[i]);
                    bool s = CaptureCam(cam, "ENV_house_" + hNames[i] + "_side.png", hTargets[i], 10f, 90f, 16f, hOrtho[i]);
                    bool e = CaptureCam(cam, "ENV_house_" + hNames[i] + "_elevated.png", hTargets[i], 28f, 150f, 18f, hOrtho[i] + 0.8f);
                    bool r = CaptureCam(cam, "ENV_house_" + hNames[i] + "_rts.png", hTargets[i], 52f, 45f, 34f, hOrtho[i] + 2.2f);
                    if (!(f && s && e && r)) ok = false;
                }
                ok &= CaptureCam(cam, "ENV_houses_south_row.png", new Vector3(65f, 1.8f, 9.5f), 24f, 180f, 48f, 22f);
                ok &= CaptureCam(cam, "ENV_houses_north_row.png", new Vector3(66f, 1.8f, 71.5f), 24f, 0f, 48f, 22f);

                // ---- Task D: road near/mid/RTS + plaza/grass/mud/concrete material comparison ----
                ok &= CaptureCam(cam, "ENV_road_near.png", new Vector3(45f, 0.05f, 40f), 30f, 0f, 16f, 4.8f);
                ok &= CaptureCam(cam, "ENV_road_mid.png", new Vector3(47f, 0.05f, 40f), 42f, 35f, 32f, 10.0f);
                ok &= CaptureCam(cam, "ENV_road_rts.png", new Vector3(60f, 0.05f, 40f), 55f, 45f, 62f, 26.0f);
                ok &= CaptureCam(cam, "ENV_road_loop_mid.png", new Vector3(60f, 0.05f, 26f), 38f, 160f, 32f, 10.0f);
                ok &= CaptureCam(cam, "ENV_material_plaza.png", new Vector3(60f, 0.05f, 40f), 50f, 45f, 24f, 6.5f);
                ok &= CaptureCam(cam, "ENV_material_grass.png", new Vector3(39f, 0.05f, 31f), 45f, 45f, 16f, 4.6f);
                ok &= CaptureCam(cam, "ENV_material_mud_crater_soil.png", new Vector3(46f, 0.05f, 33f), 42f, 45f, 14f, 4.0f);
                ok &= CaptureCam(cam, "ENV_material_concrete_pad.png", new Vector3(32f, 0.1f, 58f), 40f, 45f, 18f, 5.5f);

                // ---- Task E: ruins, craters, vegetation ----
                ok &= CaptureCam(cam, "ENV_ruin_North_near.png", new Vector3(42f, 1.5f, 97f), 28f, 35f, 20f, 6.5f);
                ok &= CaptureCam(cam, "ENV_ruin_North_rts.png", new Vector3(42f, 1.2f, 97f), 55f, 45f, 40f, 12.0f);
                ok &= CaptureCam(cam, "ENV_ruin_West_near.png", new Vector3(-15f, 1.5f, 29f), 28f, 35f, 20f, 6.8f);
                ok &= CaptureCam(cam, "ENV_ruin_East_rts.png", new Vector3(135f, 1.2f, 55f), 52f, 45f, 42f, 13.0f);
                ok &= CaptureCam(cam, "ENV_ruin_South_near.png", new Vector3(84f, 1.4f, -17f), 30f, 35f, 20f, 6.5f);
                ok &= CaptureCam(cam, "ENV_crater_46_33_near.png", new Vector3(46f, 0.1f, 33f), 35f, 45f, 12f, 3.6f);
                ok &= CaptureCam(cam, "ENV_crater_46_33_rts.png", new Vector3(46f, 0.1f, 33f), 55f, 45f, 28f, 7.5f);
                ok &= CaptureCam(cam, "ENV_crater_90_62_near.png", new Vector3(90f, 0.1f, 62f), 35f, 25f, 12f, 3.8f);
                ok &= CaptureCam(cam, "ENV_crater_90_62_rts.png", new Vector3(90f, 0.1f, 62f), 55f, 45f, 28f, 8.0f);
                ok &= CaptureCam(cam, "ENV_vegetation_north_near.png", treeNorth, 22f, 30f, 16f, 6.0f);
                ok &= CaptureCam(cam, "ENV_vegetation_north_rts.png", treeNorth, 55f, 45f, 34f, 12.0f);
                Vector3 treeWest;
                PickTree(-30f, -6f, 15f, 65f, out treeWest);
                ok &= CaptureCam(cam, "ENV_vegetation_west_near.png", treeWest, 22f, 30f, 16f, 6.0f);
                ok &= CaptureCam(cam, "ENV_vegetation_west_rts.png", treeWest, 55f, 45f, 34f, 12.0f);
                ok &= CaptureCam(cam, "ENV_vegetation_northbelt_rts.png", new Vector3(42f, 2f, 92f), 45f, 20f, 44f, 16f);

                // ---- Overall battlefield + red all-three RTS + blue/red wide ----
                ok &= CaptureCam(cam, "ENV_blue_red_battlefield_wide.png", new Vector3(60f, 0f, 50f), 52f, 45f, 95f, 33f);
                P1Building r14 = null, r15a = null, r15b = null;
                foreach (P1Building q in UnityEngine.Object.FindObjectsByType<P1Building>(FindObjectsSortMode.None))
                {
                    if (q == null || q.team != 1) continue;
                    if (q.kind == 3) r14 = q; else if (q.kind == 4) r15a = q; else if (q.kind == 5) r15b = q;
                }
                if (r14 != null && r15a != null && r15b != null)
                {
                    Bounds all = ComputeBounds(r14.gameObject); all.Encapsulate(ComputeBounds(r15a.gameObject)); all.Encapsulate(ComputeBounds(r15b.gameObject));
                    float wide = Mathf.Max(all.extents.x, all.extents.z) * 1.55f;
                    ok &= CaptureCam(cam, "BF_AllThree_Red_rts.png", all.center, 52f, 45f, wide * 3.0f, wide);
                }
                else { L("ENV_RED_ALLTHREE_MISSING"); ok = false; }
                L("ENV_SUMMARY ok=" + ok + " envCaptures=" + _envCaptureCount + " abPairs=" + _abPairCount);
                return ok;
            }

            private void LogRuntimeChecks(P1BattleManager mgr, string tag)
            {
                L("LIGHT_PARAMS_P005 [" + tag + "] " + P1LightingV13.DebugString());
                L("POSTFX_PARAMS_P005 [" + tag + "] " + P1PostFx.DebugString());
                L("ENV_PARAMS [" + tag + "] ambientMode=" + RenderSettings.ambientMode + " ambient=" + RenderSettings.ambientLight +
                  " fog=" + RenderSettings.fog + " fogColor=" + RenderSettings.fogColor + " fogRange=" + RenderSettings.fogStartDistance + ".." + RenderSettings.fogEndDistance +
                  " skybox=" + (RenderSettings.skybox != null ? RenderSettings.skybox.name : "null"));
                Camera mc = Camera.main;
                if (mc != null)
                    L("CAMERA_MAIN [" + tag + "] ortho=" + mc.orthographic + " orthoSize=" + mc.orthographicSize +
                      " euler=" + mc.transform.eulerAngles.ToString("F1") + " pos=" + mc.transform.position.ToString("F1") +
                      " near=" + mc.nearClipPlane + " far=" + mc.farClipPlane + " hdr=" + mc.allowHDR + " msaa=" + mc.allowMSAA);
                // 地形回归：HeightAt 纯函数未改（只换渲染网格），两处高地中心=顶高、坡外=0、坡中单调。
                bool terrainOk = true;
                for (int i = 0; i < P1Terrain.Plateaus.Length; i++)
                {
                    P1Terrain.Plateau p = P1Terrain.Plateaus[i];
                    float c = P1Terrain.HeightAt(p.cx, p.cz);
                    float inside = P1Terrain.HeightAt(p.cx + p.hx * 0.9f, p.cz);
                    float outY = P1Terrain.HeightAt(p.cx + p.hx + p.slope + 2f, p.cz);
                    float mid = P1Terrain.HeightAt(p.cx + p.hx + p.slope * 0.5f, p.cz);
                    bool b = Mathf.Abs(c - p.top) < 0.002f && Mathf.Abs(inside - p.top) < 0.002f && Mathf.Abs(outY) < 0.002f && mid > 0.05f && mid < p.top - 0.05f;
                    if (!b) terrainOk = false;
                    L("TERRAIN_CHECK [" + tag + "] plateau=" + i + " center=" + c.ToString("F3") + " inside=" + inside.ToString("F3") +
                      " slopeMid=" + mid.ToString("F3") + " outside=" + outY.ToString("F3") + " expectedTop=" + p.top + " ok=" + b);
                }
                L("TERRAIN_REGRESSION [" + tag + "] plateaus=" + P1Terrain.Plateaus.Length + " heightAtPureFunctionUnchanged=true ok=" + terrainOk);
                if (!terrainOk) _runtimeChecksOk = false;
                // 回退链资产都存在：R4 / R3 / R2 / legacy 均为 3/3。
                int cR4 = 0, cR3 = 0, cR2 = 0, cLegacy = 0;
                string[] kinds = { "ArmorFactory", "ArtilleryFactory", "ResearchCenter" };
                foreach (string k in kinds)
                {
                    if (Resources.Load<GameObject>("P1Buildings/R4/" + k + "_R4") != null) cR4++;
                    if (Resources.Load<GameObject>("P1Buildings/R3/" + k + "_R3") != null) cR3++;
                    if (Resources.Load<GameObject>("P1Buildings/R2/" + k + "_R2") != null) cR2++;
                    if (Resources.Load<GameObject>("P1Buildings/" + k) != null) cLegacy++;
                }
                bool fallbackOk = cR4 == 3 && cR3 == 3 && cR2 == 3 && cLegacy == 3;
                L("FALLBACK_ASSETS [" + tag + "] R4=" + cR4 + "/3 R3=" + cR3 + "/3 R2=" + cR2 + "/3 legacy=" + cLegacy + "/3 ok=" + fallbackOk);
                if (!fallbackOk) _runtimeChecksOk = false;
                // 地面贴图存在检查。
                string[] texs = { "Tex_P1GroundPBR_Base_V4", "Tex_RoadDirt_V2", "Tex_PlazaSlabs_V2", "Tex_HouseBrick_V2", "Tex_HouseBrick_Normal_V2", "Tex_RoofTiles_V2", "Tex_RoofTiles_Normal_V2" };
                string texLog = "";
                int texOk = 0;
                foreach (string t in texs)
                {
                    Texture2D tx = Resources.Load<Texture2D>("P1Battlefield/" + t);
                    texLog += t + "=" + (tx != null ? tx.width + "x" + tx.height : "MISSING") + ";";
                    if (tx != null) texOk++;
                }
                L("TEXTURE_CHECK [" + tag + "] ok=" + texOk + "/" + texs.Length + " " + texLog);
                if (texOk != texs.Length) _runtimeChecksOk = false;
                P1BaseSystem sys = mgr.BaseSystem;
                if (sys != null)
                {
                    int placed = 0;
                    for (int t = 0; t <= 1; t++) for (int k = 3; k <= 5; k++)
                    {
                        P1Building b = null;
                        foreach (P1Building q in UnityEngine.Object.FindObjectsByType<P1Building>(FindObjectsSortMode.None))
                            if (q != null && q.team == t && q.kind == k && q.alive) { b = q; break; }
                        if (b != null && b.modelVariant == "R4") placed++;
                    }
                    L("R4_SCENE_BUILDINGS [" + tag + "] loadedR4=" + placed + "/6");
                    if (placed != 6) _runtimeChecksOk = false;
                }
                L("RUNTIME_CHECKS [" + tag + "] ok=" + _runtimeChecksOk);
            }

            private void EnsureCoreBuildingsForEvidence(P1BaseSystem sys)
            {
                MethodInfo spawn = typeof(P1BaseSystem).GetMethod("SpawnBuilding", Priv);
                if (spawn == null || sys == null) { L("BF_SPAWN_REFLECT_MISSING"); return; }
                for (int team = 0; team <= 1; team++)
                {
                    for (int kind = 3; kind <= 5; kind++)
                    {
                        bool exists = false;
                        foreach (P1Building b in UnityEngine.Object.FindObjectsByType<P1Building>(FindObjectsSortMode.None))
                            if (b != null && b.team == team && b.kind == kind && b.alive) { exists = true; break; }
                        if (exists) continue;
                        Vector3 p; string how;
                        if (FindValidBuildSpot(sys, team, kind, out p, out how))
                        {
                            float yaw = team == 0 ? 0f : 180f;
                            P1Building nb = spawn.Invoke(sys, new object[] { kind, team, p, yaw, 1f, -1f }) as P1Building;
                            L("BF_SYNTH_SPAWN team=" + team + " kind=" + kind + " at=" + p.ToString("F1") + " via=" + how + " ok=" + (nb != null) + " variant=" + (nb != null ? nb.modelVariant : "null"));
                        }
                        else L("BF_SYNTH_SPAWN team=" + team + " kind=" + kind + " FAILED no_valid_spot via=" + how);
                    }
                }
            }

            private static bool FindValidBuildSpot(P1BaseSystem sys, int team, int kind, out Vector3 p, out string how)
            {
                p = Vector3.zero; how = "";
                if (team == 1)
                {
                    // 红方 AI 预设落位（游戏正式 AI 建造点）
                    Vector3[] ai = kind == 3 ? new[] { new Vector3(P1BaseRules.AiRedArmorX, 0f, P1BaseRules.AiRedArmorZ) }
                                 : kind == 4 ? new[] { new Vector3(P1BaseRules.AiRedArtilleryX, 0f, P1BaseRules.AiRedArtilleryZ) }
                                 : new[] { new Vector3(P1BaseRules.AiRedResearchXs[0], 0f, P1BaseRules.AiRedResearchZs[0]), new Vector3(P1BaseRules.AiRedResearchXs[1], 0f, P1BaseRules.AiRedResearchZs[1]), new Vector3(P1BaseRules.AiRedResearchXs[2], 0f, P1BaseRules.AiRedResearchZs[2]) };
                    foreach (Vector3 c in ai) { string why; if (sys.CheckPlaceFor(1, kind, c, out why)) { p = c; how = "ai_preset"; return true; } else how = why; }
                }
                Vector3 hq = team == 0 ? new Vector3(32f, 0f, 58f) : new Vector3(88f, 0f, 58f);
                // 先试基地台地附近推荐点（蓝方北环路内侧空地 / 红方 HQ 周边）
                float[] dxList = { -10f, 0f, 10f, -14f, 14f, -6f, 6f };
                float[] dzList = { -8f, -12f, -4f, -16f, -20f, 2f, 6f };
                foreach (float dz in dzList) foreach (float dx in dxList)
                {
                    Vector3 c = new Vector3(hq.x + dx, 0f, hq.z + dz);
                    string why; if (sys.CheckPlaceFor(team, kind, c, out why)) { p = c; how = "hq_grid"; return true; } else how = why;
                }
                for (int r = 8; r <= 28; r += 3) for (int a = 0; a < 360; a += 20)
                {
                    float rad = a * Mathf.Deg2Rad;
                    Vector3 c = new Vector3(hq.x + Mathf.Cos(rad) * r, 0f, hq.z + Mathf.Sin(rad) * r);
                    string why; if (sys.CheckPlaceFor(team, kind, c, out why)) { p = c; how = "hq_ring"; return true; } else how = why;
                }
                return false;
            }

            private bool CaptureScreen(string fileName)
            {
                Texture2D shot = null;
                try
                {
                    int sw = Mathf.Max(1, Screen.width), sh = Mathf.Max(1, Screen.height);
                    shot = new Texture2D(sw, sh, TextureFormat.RGB24, false);
                    shot.ReadPixels(new Rect(0, 0, sw, sh), 0, 0);
                    shot.Apply();
                    byte[] png = shot.EncodeToPNG();
                    File.WriteAllBytes(Path.Combine(s_outDir, fileName), png);
                    int min = 255, max = 0; Color32[] px = shot.GetPixels32();
                    for (int i = 0; i < px.Length; i += 97) { Color32 c = px[i]; int lum = (c.r + c.g + c.b) / 3; if (lum < min) min = lum; if (lum > max) max = lum; }
                    bool ok = png != null && png.Length > 5000 && (max - min) > 20;
                    L("SCREEN file=" + fileName + " dims=" + sw + "x" + sh + " bytes=" + (png != null ? png.Length : 0) + " lum=" + min + ".." + max + " ok=" + ok);
                    if (ok) _screenCaptureOk++; else _screenCaptureFail++;
                    return ok;
                }
                catch (Exception ex)
                {
                    L("SCREEN_EX file=" + fileName + " " + ex.GetType().Name + ": " + ex.Message);
                    _screenCaptureFail++;
                    return false;
                }
                finally { if (shot != null) UnityEngine.Object.Destroy(shot); }
            }

            private static float UiScaleOf(P1BattleManager mgr)
            {
                PropertyInfo pi = typeof(P1BattleManager).GetProperty("UiScale", Prop);
                return pi != null ? Convert.ToSingle(pi.GetValue(mgr, null)) : 1f;
            }

            private static Rect RectMethod(P1BattleManager mgr, string name, params object[] args)
            {
                MethodInfo mi = typeof(P1BattleManager).GetMethod(name, Prop);
                if (mi == null) throw new MissingMethodException("P1BattleManager." + name);
                return (Rect)mi.Invoke(mgr, args);
            }

            private static void ClickGui(P1BattleManager mgr, Vector2 guiPoint)
            {
                float s = UiScaleOf(mgr);
                MethodInfo h = typeof(P1BattleManager).GetMethod("HandlePointerDown", Prop);
                Vector2 raw = new Vector2(guiPoint.x * s, Screen.height - guiPoint.y * s);
                h.Invoke(mgr, new object[] { raw });
            }

            private static object GetField(object target, string name)
            {
                FieldInfo f = target.GetType().GetField(name, Priv | BindingFlags.Public);
                if (f == null) throw new MissingFieldException(target.GetType().Name + "." + name);
                return f.GetValue(target);
            }

            private static object Invoke(object target, string name, params object[] args)
            {
                MethodInfo m = target.GetType().GetMethod(name, Prop);
                if (m == null) throw new MissingMethodException(target.GetType().Name + "." + name);
                return m.Invoke(target, args);
            }

            private static string AnalyzeHudLayout(P1BattleManager mgr, string tag)
            {
                float W = Screen.width / UiScaleOf(mgr);
                float cx = Convert.ToSingle(typeof(P1BattleManager).GetProperty("CenterX", Prop).GetValue(mgr, null));
                float cw = Convert.ToSingle(typeof(P1BattleManager).GetProperty("CenterW", Prop).GetValue(mgr, null));
                Rect top = RectMethod(mgr, "TopBarRect");
                Rect dock = RectMethod(mgr, "RightDockRect");
                Rect bottom = new Rect(cx, 972f, cw, 92f);
                List<Rect> cards = new List<Rect>();
                for (int i = 0; i < 6; i++) cards.Add(RectMethod(mgr, "CardRect", i));
                List<Rect> regs = new List<Rect> { top, dock, bottom };
                regs.AddRange(cards);
                int overlaps = 0, oob = 0;
                Rect screen = new Rect(0f, 0f, W, 1080f);
                for (int i = 0; i < regs.Count; i++)
                {
                    Rect a = regs[i];
                    if (a.xMin < -0.01f || a.yMin < -0.01f || a.xMax > screen.xMax + 0.01f || a.yMax > screen.yMax + 0.01f) oob++;
                    for (int j = i + 1; j < regs.Count; j++)
                        if (a.Overlaps(regs[j])) overlaps++;
                }
                bool rightWide = dock.xMin >= W * 0.5f;
                bool cardsLeft = cards[5].xMax < W * 0.5f;
                return "logicalW=" + W.ToString("F1") + " top=" + top + " dock=" + dock + " bottom=" + bottom +
                       " card0=" + cards[0] + " card5=" + cards[5] +
                       " overlaps=" + overlaps + " outOfBounds=" + oob + " rightWide=" + rightWide + " cardsLeft=" + cardsLeft;
            }

            private static string AnalyzeTechLayout(P1BattleManager mgr)
            {
                Rect dock = RectMethod(mgr, "RightDockRect");
                Rect legend = RectMethod(mgr, "LegendRect");
                Rect cancel = RectMethod(mgr, "ResearchCancelBtnRect");
                List<Rect> items = new List<Rect>();
                for (int i = 0; i < 5; i++) items.Add(RectMethod(mgr, "TechBtnRect", i));
                items.Add(cancel);
                int overlaps = 0, outside = 0;
                foreach (Rect r in items)
                {
                    if (r.xMin < dock.xMin - 0.01f || r.xMax > dock.xMax + 0.01f || r.yMin < dock.yMin - 0.01f || r.yMax > legend.yMin + 0.01f) outside++;
                    if (r.Overlaps(legend)) overlaps++;
                }
                for (int i = 0; i < items.Count; i++)
                    for (int j = i + 1; j < items.Count; j++)
                        if (items[i].Overlaps(items[j])) overlaps++;
                return "tech0=" + items[0] + " tech4=" + items[4] + " cancel=" + cancel + " legend=" + legend +
                       " overlaps=" + overlaps + " outsideOrLegend=" + outside + " insideDock=" + (outside == 0);
            }

            private static IEnumerator WaitRealtime(float s) { yield return new WaitForSecondsRealtime(s); }

            private static string Esc(string s)
            {
                if (s == null) return "";
                return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
            }

            private static string JoinJson(List<string> items)
            {
                if (items == null || items.Count == 0) return "";
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < items.Count; i++)
                {
                    if (i > 0) sb.Append(", ");
                    sb.Append("\"").Append(Esc(items[i])).Append("\"");
                }
                return sb.ToString();
            }
        }
    }
}
#endif