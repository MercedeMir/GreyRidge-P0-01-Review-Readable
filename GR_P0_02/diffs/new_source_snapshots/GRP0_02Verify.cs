#if GR_P0_02_VERIFY
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using GreyRidge.P1;

#if UNITY_STANDALONE
namespace UnityEngine
{
    /// <summary>
    /// GR-P0-02 PC verification build shim only: Windows Standalone reference assemblies do not
    /// include mobile-only UnityEngine.Handheld while P1Settings.cs calls Handheld.Vibrate().
    /// Compiled only under GR_P0_02_VERIFY in Standalone; never in Editor or Android builds.
    /// </summary>
    public static class Handheld
    {
        public static void Vibrate() { }
    }
}
#endif

namespace GreyRidge.P1.Verify
{
    /// <summary>
    /// GR-P0-02 verification-only built-player hook (Standalone define GR_P0_02_VERIFY only).
    /// Launch with "-grvP002VerifyOut <dir>".
    /// Produces REAL built-player URP screenshots and runtime checks:
    ///  - 1280x720 and 1920x1080 live HUD (battle, production panel, tech panel, unit selected, pause, settlement);
    ///  - per-building (V14 ArmorFactory, V15A ArtilleryFactory, V15B ResearchCenter) real URP renders:
    ///    Blue/Red hero isolated display view + Blue+Red game-angle RTS view from built Resources;
    ///  - material slot/PBR/texture audit and HUD rect overlap/bounds checks.
    /// Inert unless the command line flag is present. No gameplay code is modified.
    /// </summary>
    public static class GRP0_02Verify
    {
        private const int VerifyLayer = 30;
        private const int ExpectedSlots = 8;
        private const BindingFlags Priv = BindingFlags.Instance | BindingFlags.NonPublic;
        private static string s_outDir;
        private static bool s_started;

        private sealed class BuildingSpec
        {
            public string id, title, resource, matDir;
            public int expectedSlots;
        }

        private static readonly BuildingSpec[] Specs =
        {
            new BuildingSpec { id = "V14", title = "ArmorFactory", resource = "P1Buildings/ArmorFactory", matDir = "P1Buildings/Materials/V14/", expectedSlots = 8 },
            new BuildingSpec { id = "V15A", title = "ArtilleryFactory", resource = "P1Buildings/ArtilleryFactory", matDir = "P1Buildings/Materials/V15A/", expectedSlots = 9 },
            new BuildingSpec { id = "V15B", title = "ResearchCenter", resource = "P1Buildings/ResearchCenter", matDir = "P1Buildings/Materials/V15B/", expectedSlots = 8 },
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (s_started) return;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-grvP002VerifyOut") s_outDir = args[i + 1];
            if (string.IsNullOrEmpty(s_outDir)) return;
            s_started = true;
            try { Directory.CreateDirectory(s_outDir); } catch { }
            GameObject host = new GameObject("GRP0_02_VerifyHost");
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

            private void L(string s) { _lines.Add(s); _log.AppendLine(s); Debug.Log("[GRP0_02-VERIFY] " + s); }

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
                _json.AppendLine("  \"task\": \"GR-P0-02\",");
                _json.AppendLine("  \"unityVersion\": \"" + Esc(Application.unityVersion) + "\",");
                _json.AppendLine("  \"appVersion\": \"" + Esc(Application.version) + "\",");
                _json.AppendLine("  \"platform\": \"" + Application.platform + "\",");
                _json.AppendLine("  \"graphicsDevice\": \"" + Esc(SystemInfo.graphicsDeviceName) + "\",");
                _json.AppendLine("  \"graphicsApi\": \"" + SystemInfo.graphicsDeviceType + "\",");
                _json.AppendLine("  \"qualityLevel\": \"" + Esc(qn[pcLevel]) + "\",");
                _json.AppendLine("  \"renderPipeline\": \"" + Esc(rpName) + "\",");

                // ---------- 1) Real building URP render lab (must run before gameplay scene load: proven order) ----------
                yield return WaitRealtime(0.5f);
                Scene startScene = SceneManager.GetActiveScene();
                foreach (GameObject go in startScene.GetRootGameObjects())
                    if (go != null && go != gameObject) go.SetActive(false);

                List<GameObject> labRoots = new List<GameObject>();
                int labOk = 0;
                List<string> buildingJson = new List<string>();
                foreach (BuildingSpec spec in Specs)
                {
                    yield return null;
                    string bj;
                    bool ok = BuildAndCaptureBuilding(spec, out bj);
                    buildingJson.Add(bj);
                    if (ok) labOk++; else _allOk = false;
                }
                _json.AppendLine("  \"renderLabOkCount\": " + labOk + ",");
                _json.AppendLine("  \"buildings\": [" + string.Join(",", buildingJson.ToArray()) + "],");

                // Restore menu roots before loading the real battle scene.
                foreach (GameObject go in startScene.GetRootGameObjects())
                    if (go != null && go != gameObject) go.SetActive(true);
                yield return null;

                // ---------- 2) Real gameplay HUD captures at 1280x720 and 1920x1080 ----------
                List<string> screenJson = new List<string>();
                bool ok720 = false, ok1080 = false;
                yield return CaptureResolutionSuite(1280, 720, screenJson, v => ok720 = v);
                yield return CaptureResolutionSuite(1920, 1080, screenJson, v => ok1080 = v);
                if (!ok720 || !ok1080) _allOk = false;
                _json.AppendLine("  \"screenSuites\": [" + string.Join(",", screenJson.ToArray()) + "],");
                _json.AppendLine("  \"screenCaptureOk\": " + _screenCaptureOk + ",");
                _json.AppendLine("  \"screenCaptureFail\": " + _screenCaptureFail + ",");
                _json.AppendLine("  \"renderCaptureOk\": " + _renderOk + ",");
                _json.AppendLine("  \"renderCaptureFail\": " + _renderFail + ",");
                _json.AppendLine("  \"ok\": " + (_allOk ? "true" : "false") + ",");
                _json.AppendLine("  \"log\": [" + JoinJson(_lines) + "]");
                _json.AppendLine("}");
                try
                {
                    File.WriteAllText(Path.Combine(s_outDir, "verify.json"), _json.ToString(), new UTF8Encoding(false));
                    File.WriteAllText(Path.Combine(s_outDir, "verify.log"), _log.ToString(), new UTF8Encoding(false));
                }
                catch (Exception ex) { Debug.LogError("[GRP0_02-VERIFY] WRITE_REPORT_EX " + ex); _allOk = false; }
                L("DONE ok=" + _allOk);
                yield return null;
                Application.Quit(_allOk ? 0 : 3);
            }

            // ============================================================ building render lab
            private bool BuildAndCaptureBuilding(BuildingSpec spec, out string json)
            {
                json = "";
                GameObject root = new GameObject("Lab_" + spec.id);
                root.layer = VerifyLayer;
                root.transform.SetParent(transform, false);
                try
                {
                    RenderSettings.ambientMode = AmbientMode.Flat;
                    RenderSettings.ambientLight = new Color(0.440f, 0.480f, 0.540f, 1f);
                    RenderSettings.fog = false;
                    RenderSettings.skybox = null;

                    Shader lit = Shader.Find("Universal Render Pipeline/Lit");
                    GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    ground.name = "Ground";
                    ground.layer = VerifyLayer;
                    ground.transform.SetParent(root.transform, false);
                    ground.transform.localPosition = new Vector3(0f, -0.05f, 0f);
                    ground.transform.localScale = new Vector3(80f, 0.1f, 80f);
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
                    sunGo.transform.rotation = Quaternion.Euler(38f, 318f, 0f);
                    Light sun = sunGo.AddComponent<Light>();
                    sun.type = LightType.Directional;
                    sun.color = new Color(1.000f, 0.920f, 0.800f, 1f);
                    sun.intensity = 1.42f;
                    sun.shadows = LightShadows.Soft;
                    sun.cullingMask = 1 << VerifyLayer;

                    GameObject camGo = new GameObject("Cam");
                    camGo.layer = VerifyLayer;
                    camGo.transform.SetParent(root.transform, false);
                    Camera cam = camGo.AddComponent<Camera>();
                    cam.orthographic = true;
                    cam.nearClipPlane = 0.1f;
                    cam.farClipPlane = 300f;
                    cam.clearFlags = CameraClearFlags.SolidColor;
                    cam.backgroundColor = new Color(0.620f, 0.680f, 0.720f, 1f);
                    cam.cullingMask = 1 << VerifyLayer;
                    cam.allowHDR = false;
                    cam.allowMSAA = false;
                    cam.depth = 50;

                    float blueX = -3.6f, redX = 3.6f;
                    int bSlots, bPbr, bTex, bFb, rSlots, rPbr, rTex, rFb;
                    List<string> bMats, rMats, bRaw, rRaw;
                    int bRenderers = 0, rRenderers = 0;
                    long bTris, rTris;
                    GameObject blue = SpawnBuilding(root.transform, spec, "Blue", 0, new Vector3(blueX, 0f, 0f), out bSlots, out bPbr, out bTex, out bFb, out bMats, out bRaw, out bRenderers, out bTris);
                    GameObject red = SpawnBuilding(root.transform, spec, "Red", 1, new Vector3(redX, 0f, 0f), out rSlots, out rPbr, out rTex, out rFb, out rMats, out rRaw, out rRenderers, out rTris);
                    bool allSpawned = blue != null && red != null;
                    Bounds bb = blue != null ? ComputeBounds(blue) : new Bounds(new Vector3(blueX, 1.8f, 0f), new Vector3(5f, 4f, 5f));
                    Bounds rb = red != null ? ComputeBounds(red) : new Bounds(new Vector3(redX, 1.8f, 0f), new Vector3(5f, 4f, 5f));
                    Bounds pb = bb; pb.Encapsulate(rb);

                    bool bHero = false, rHero = false, pairRts = false, bRts = false, rRts = false;
                    if (allSpawned)
                    {
                        float heroSize = Mathf.Max(bb.extents.y * 1.45f, Mathf.Max(bb.extents.x, bb.extents.z) * 0.95f);
                        // Isolated hero views: hide the other team so no neighboring mesh enters the frame.
                        red.SetActive(false);
                        bHero = CaptureWithCamera(cam, spec.id + "_" + spec.title + "_Blue_hero.png", bb.center, 16f, 24f, 12f, heroSize);
                        red.SetActive(true); blue.SetActive(false);
                        rHero = CaptureWithCamera(cam, spec.id + "_" + spec.title + "_Red_hero.png", rb.center, 16f, 24f, 12f, heroSize);
                        blue.SetActive(true);
                        // Game-style isometric RTS camera angle (matches in-game camera pitch/yaw family) on the pair.
                        float pairSize = Mathf.Max(pb.extents.y * 1.6f + 1.5f, pb.extents.x * 0.95f);
                        pairRts = CaptureWithCamera(cam, spec.id + "_" + spec.title + "_BlueRed_game_rts.png", pb.center, 52f, 45f, 30f, pairSize);
                        // Single-building game-camera view for silhouette recognition at RTS distance.
                        float singleRts = Mathf.Max(bb.extents.y * 1.7f + 1.5f, Mathf.Max(bb.extents.x, bb.extents.z) * 1.45f);
                        red.SetActive(false);
                        bRts = CaptureWithCamera(cam, spec.id + "_" + spec.title + "_Blue_game_rts.png", bb.center, 52f, 45f, 30f, singleRts);
                        red.SetActive(true); blue.SetActive(false);
                        rRts = CaptureWithCamera(cam, spec.id + "_" + spec.title + "_Red_game_rts.png", rb.center, 52f, 45f, 30f, singleRts);
                        blue.SetActive(true);
                    }
                    bool slotOk = allSpawned && bSlots == spec.expectedSlots && rSlots == spec.expectedSlots && bFb == 0 && rFb == 0 &&
                                  bPbr == spec.expectedSlots && rPbr == spec.expectedSlots && bTex == spec.expectedSlots && rTex == spec.expectedSlots;
                    bool ok = allSpawned && slotOk && bHero && rHero && pairRts && bRts && rRts;
                    L("BUILDING id=" + spec.id + " title=" + spec.title + " ok=" + ok + " blueSlots=" + bSlots + " redSlots=" + rSlots +
                      " bluePbr=" + bPbr + " redPbr=" + rPbr + " blueTex3=" + bTex + " redTex3=" + rTex + " fallback=" + bFb + "/" + rFb +
                      " blueTris=" + bTris + " redTris=" + rTris + " boundsSize=" + pb.size.ToString("F2") + " images=" + bHero + "/" + rHero + "/" + pairRts + "/" + bRts + "/" + rRts);

                    StringBuilder sj = new StringBuilder();
                    sj.Append("{");
                    sj.Append("\"id\":\"" + spec.id + "\",\"title\":\"" + spec.title + "\",\"resource\":\"" + spec.resource + "\",\"materialDir\":\"" + spec.matDir + "\",");
                    sj.Append("\"ok\":" + (ok ? "true" : "false") + ",");
                    sj.Append("\"boundsSize\":\"" + pb.size.ToString("F2") + "\",");
                    sj.Append("\"blue\":{\"slots\":" + bSlots + ",\"pbr\":" + bPbr + ",\"tex3\":" + bTex + ",\"fallback\":" + bFb + ",\"renderers\":" + bRenderers + ",\"tris\":" + bTris + ",\"materials\":[" + JoinJson(bMats) + "],\"rawSlots\":[" + JoinJson(bRaw) + "]},");
                    sj.Append("\"red\":{\"slots\":" + rSlots + ",\"pbr\":" + rPbr + ",\"tex3\":" + rTex + ",\"fallback\":" + rFb + ",\"renderers\":" + rRenderers + ",\"tris\":" + rTris + ",\"materials\":[" + JoinJson(rMats) + "],\"rawSlots\":[" + JoinJson(rRaw) + "]},");
                    sj.Append("\"images\":{\"blueHero\":" + (bHero ? "true" : "false") + ",\"redHero\":" + (rHero ? "true" : "false") + ",\"pairGameRts\":" + (pairRts ? "true" : "false") + ",\"blueGameRts\":" + (bRts ? "true" : "false") + ",\"redGameRts\":" + (rRts ? "true" : "false") + "}");
                    sj.Append("}");
                    json = sj.ToString();
                    return ok;
                }
                catch (Exception ex)
                {
                    L("BUILDING_EX id=" + spec.id + " " + ex.GetType().Name + ": " + ex.Message);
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
                if (n == "M_BldRoof") return team == 0 ? "M_BldRoof_Blue" : "M_BldRoof_Red";
                if (n == "M_BldStripe") return team == 0 ? "M_BldStripe_Blue" : "M_BldStripe_Red";
                if (n == "M_BldConcrete") return team == 1 ? "M_BldConcrete_Red" : "M_BldConcrete";
                if (n == "M_BldDark" || n == "M_BldMetal" || n == "M_BldGlass" || n == "M_BldWood" || n == "M_BldCanvas") return n;
                return null;
            }

            private GameObject SpawnBuilding(Transform parent, BuildingSpec spec, string label, int team, Vector3 localPos,
                out int slots, out int pbrHits, out int tex3ch, out int fallbacks, out List<string> mats, out List<string> rawSlots,
                out int rendererCount, out long tris)
            {
                slots = 0; pbrHits = 0; tex3ch = 0; fallbacks = 0; rendererCount = 0; tris = 0;
                mats = new List<string>(); rawSlots = new List<string>();
                GameObject prefab = Resources.Load<GameObject>(spec.resource);
                if (prefab == null) { L("PREFAB_MISSING " + spec.resource); return null; }
                GameObject go = UnityEngine.Object.Instantiate(prefab, parent);
                go.name = spec.id + "_" + label;
                go.transform.localPosition = localPos;
                go.transform.localRotation = prefab.transform.localRotation;
                go.transform.localScale = Vector3.one;
                SetLayerRecursive(go, VerifyLayer);
                Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
                foreach (Renderer r in rs)
                {
                    rendererCount++;
                    MeshFilter mf = r.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null) tris += mf.sharedMesh.triangles.Length / 3;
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

            private bool CaptureWithCamera(Camera cam, string fileName, Vector3 target, float pitch, float yaw, float dist, float orthoSize)
            {
                const int W = 1280, H = 720;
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
                    cam.Render();
                    RenderTexture prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    tex = new Texture2D(W, H, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                    tex.Apply();
                    RenderTexture.active = prev;
                    cam.targetTexture = null;
                    Color32[] px = tex.GetPixels32();
                    double sum = 0, sumSq = 0; int min = 255, max = 0;
                    for (int i = 0; i < px.Length; i++)
                    {
                        Color32 c = px[i];
                        double lum = (c.r + c.g + c.b) / 3.0;
                        if (lum < min) min = (int)lum; if (lum > max) max = (int)lum;
                        sum += lum; sumSq += lum * lum;
                    }
                    double mean = sum / px.Length;
                    double std = Math.Sqrt(Math.Max(0.0, sumSq / px.Length - mean * mean));
                    byte[] png = tex.EncodeToPNG();
                    File.WriteAllBytes(Path.Combine(s_outDir, fileName), png);
                    bool nonSolid = (max - min) > 30 && std > 4.0 && png != null && png.Length > 8000;
                    L("RENDER file=" + fileName + " dims=" + W + "x" + H + " bytes=" + (png != null ? png.Length : 0) +
                      " lumStd=" + std.ToString("F2") + " nonSolid=" + nonSolid);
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

            // ============================================================ HUD suites
            private IEnumerator CaptureResolutionSuite(int w, int h, List<string> outJson, Action<bool> setResult)
            {
                bool ok = true;
                Screen.SetResolution(w, h, FullScreenMode.Windowed);
                yield return null; yield return null;
                yield return WaitRealtime(0.8f);
                bool dimsOk = Screen.width == w && Screen.height == h;
                if (!dimsOk)
                {
                    // One more attempt with explicit size + wait; record actual.
                    Screen.SetResolution(w, h, FullScreenMode.Windowed);
                    yield return WaitRealtime(0.8f);
                    dimsOk = Screen.width == w && Screen.height == h;
                }
                L("RESOLUTION request=" + w + "x" + h + " actual=" + Screen.width + "x" + Screen.height + " dimsOk=" + dimsOk);
                if (!dimsOk) ok = false;

                SceneManager.LoadScene("01_GreyboxBattle", LoadSceneMode.Single);
                yield return null;
                yield return WaitRealtime(2.0f);
                yield return new WaitForEndOfFrame();
                P1BattleManager mgr = UnityEngine.Object.FindFirstObjectByType<P1BattleManager>();
                if (mgr == null) { L("MANAGER_MISSING " + w + "x" + h); ok = false; }
                else
                {
                    // Wait initialized
                    int wait = 0;
                    while (!(bool)GetField(mgr, "initialized") && wait++ < 120) yield return null;

                    string p = w + "x" + h;
                    ok &= CaptureScreen(p + "_battle_prod_expanded.png");
                    string layout = AnalyzeHudLayout(mgr, p);
                    L("HUD_LAYOUT " + p + " " + layout);

                    // Unit selection through real HUD card hit-testing.
                    ClickGui(mgr, RectMethod(mgr, "CardRect", 0).center);
                    yield return null; yield return new WaitForEndOfFrame();
                    int sel = (int)GetField(mgr, "selectedSquad");
                    L("SELECT squad=" + sel + " via=card0_click");
                    if (sel < 0) ok = false;
                    ok &= CaptureScreen(p + "_unit_selected.png");

                    // Tech panel expand through real header hit-testing.
                    ClickGui(mgr, RectMethod(mgr, "TechHeaderBtnRect").center);
                    yield return null; yield return new WaitForEndOfFrame();
                    bool techExp = (bool)GetField(mgr, "hudTechExpanded");
                    L("TECH_PANEL expanded=" + techExp + " via=header_click");
                    if (!techExp) ok = false;
                    string techLayout = AnalyzeTechLayout(mgr);
                    L("HUD_TECH_LAYOUT " + p + " " + techLayout);
                    if (techLayout.IndexOf("overlaps=0", StringComparison.Ordinal) < 0 || techLayout.IndexOf("insideDock=True", StringComparison.Ordinal) < 0) ok = false;
                    ok &= CaptureScreen(p + "_tech_expanded.png");

                    // Collapse tech back and pause through real pause button hit-testing.
                    ClickGui(mgr, RectMethod(mgr, "TechHeaderBtnRect").center);
                    yield return null;
                    ClickGui(mgr, RectMethod(mgr, "PauseBtnRect").center);
                    yield return null; yield return new WaitForEndOfFrame();
                    bool paused = (bool)GetField(mgr, "paused");
                    L("PAUSE paused=" + paused + " via=btn_click");
                    if (!paused) ok = false;
                    ok &= CaptureScreen(p + "_pause.png");

                    // Resume through real pause panel button, then trigger settlement by empty tickets + real victory evaluation.
                    ClickGui(mgr, RectMethod(mgr, "PauseResumeBtnRect").center);
                    yield return null;
                    int[] tickets = (int[])GetField(mgr, "Tickets");
                    tickets[0] = 0;
                    Invoke(mgr, "EvaluateVictoryGdd");
                    yield return null; yield return new WaitForEndOfFrame();
                    bool over = (bool)GetField(mgr, "gameOver");
                    string reason = (string)GetField(mgr, "lastEndReason");
                    string result = (string)GetField(mgr, "resultText");
                    L("SETTLEMENT gameOver=" + over + " reason=" + reason + " result=" + result);
                    if (!over) ok = false;
                    ok &= CaptureScreen(p + "_settlement.png");
                }
                if (!ok) _allOk = false;
                setResult(ok);
                outJson.Add("{\"resolution\":\"" + w + "x" + h + "\",\"dimsOk\":" + ((Screen.width == w && Screen.height == h) ? "true" : "false") + ",\"ok\":" + (ok ? "true" : "false") + "}");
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

            private static readonly BindingFlags Prop = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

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
                // Inverse of ToGui(raw) = (raw.x / s, (Screen.height - raw.y) / s).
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
                Rect bottom = new Rect(cx, 972f, cw, 92f); // bottom hint + tactical command + VFX cluster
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