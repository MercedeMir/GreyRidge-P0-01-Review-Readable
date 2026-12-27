#if GR_P0_03_VERIFY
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
    /// <summary>GR-P0-03 PC verification build shim only (Standalone reference lacks mobile Handheld).</summary>
    public static class Handheld
    {
        public static void Vibrate() { }
    }
}
#endif

namespace GreyRidge.P1.Verify
{
    /// <summary>
    /// GR-P0-03 verification-only built-player hook (Standalone define GR_P0_03_VERIFY only).
    /// Launch with "-grvP003VerifyOut <dir>". Produces REAL built-player URP screenshots:
    ///  1) R2 building render lab (ArmorFactory_R2 / ArtilleryFactory_R2 / ResearchCenter_R2):
    ///     identical lighting/camera/render config for all three, Blue front/side/elevated/RTS,
    ///     Red front/elevated, Blue+Red same-frame; material slot/PBR/texture audit.
    ///  2) Live gameplay smoke test at 1280x720: battle, tech panel expanded, settlement capture.
    /// Inert unless flag present. No gameplay code modified.
    /// </summary>
    public static class GRP0_03Verify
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
            new BuildingSpec { id = "V14", title = "ArmorFactory", resource = "P1Buildings/R2/ArmorFactory_R2", matDir = "P1Buildings/Materials/R2/V14/" },
            new BuildingSpec { id = "V15A", title = "ArtilleryFactory", resource = "P1Buildings/R2/ArtilleryFactory_R2", matDir = "P1Buildings/Materials/R2/V15A/" },
            new BuildingSpec { id = "V15B", title = "ResearchCenter", resource = "P1Buildings/R2/ResearchCenter_R2", matDir = "P1Buildings/Materials/R2/V15B/" },
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (s_started) return;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-grvP003VerifyOut") s_outDir = args[i + 1];
            if (string.IsNullOrEmpty(s_outDir)) return;
            s_started = true;
            try { Directory.CreateDirectory(s_outDir); } catch { }
            GameObject host = new GameObject("GRP0_03_VerifyHost");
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

            private void L(string s) { _lines.Add(s); _log.AppendLine(s); Debug.Log("[GRP0_03-VERIFY] " + s); }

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
                _json.AppendLine("  \"task\": \"GR-P0-03\",");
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
                    bool ok = BuildAndCaptureR2(spec, out bj);
                    buildingJson.Add(bj);
                    if (ok) labOk++; else _allOk = false;
                }
                _json.AppendLine("  \"renderLabOkCount\": " + labOk + ",");
                _json.AppendLine("  \"r2Buildings\": [" + string.Join(",", buildingJson.ToArray()) + "],");

                foreach (GameObject go in startScene.GetRootGameObjects())
                    if (go != null && go != gameObject) go.SetActive(true);
                yield return null;

                bool liveOk = false;
                yield return CaptureLiveGameplaySuite(v => liveOk = v);
                if (!liveOk) _allOk = false;
                _json.AppendLine("  \"liveGameplayOk\": " + (liveOk ? "true" : "false") + ",");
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
                catch (Exception ex) { Debug.LogError("[GRP0_03-VERIFY] WRITE_REPORT_EX " + ex); _allOk = false; }
                L("DONE ok=" + _allOk);
                yield return null;
                Application.Quit(_allOk ? 0 : 3);
            }

            // ============================================================ R2 render lab
            private bool BuildAndCaptureR2(BuildingSpec spec, out string json)
            {
                json = "";
                GameObject root = new GameObject("LabR2_" + spec.id);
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
                    GameObject blue = SpawnR2(root.transform, spec, "Blue", 0, Vector3.zero, out bSlots, out bPbr, out bTex, out bFb, out bMats, out bRaw, out bRenderers, out bTris);
                    GameObject red = null;
                    rSlots = rPbr = rTex = rFb = 0; rMats = new List<string>(); rRaw = new List<string>(); rTris = 0;
                    bool allSpawned = blue != null;
                    Bounds bb = blue != null ? ComputeBounds(blue) : new Bounds(new Vector3(0f, 2.5f, 0f), new Vector3(8f, 5f, 5f));
                    Bounds rb = bb;
                    Bounds pb = bb;
                    if (blue != null)
                    {
                        red = SpawnR2(root.transform, spec, "Red", 1, new Vector3(10.0f, 0f, 0f), out rSlots, out rPbr, out rTex, out rFb, out rMats, out rRaw, out rRenderers, out rTris);
                        allSpawned = allSpawned && red != null;
                        if (red != null) { rb = ComputeBounds(red); pb = bb; pb.Encapsulate(rb); }
                    }

                    string pre = spec.id + "_R2_";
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
                    L("R2_BUILDING id=" + spec.id + " title=" + spec.title + " ok=" + ok + " blueSlots=" + bSlots + " redSlots=" + rSlots +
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
                    L("R2_BUILDING_EX id=" + spec.id + " " + ex.GetType().Name + ": " + ex.Message);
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
                if (n == "M_BldDark" || n == "M_BldMetal" || n == "M_BldGlass" || n == "M_BldWood") return n;
                return null;
            }

            private GameObject SpawnR2(Transform parent, BuildingSpec spec, string label, int team, Vector3 localPos,
                out int slots, out int pbrHits, out int tex3ch, out int fallbacks, out List<string> mats, out List<string> rawSlots,
                out int rendererCount, out long tris)
            {
                slots = 0; pbrHits = 0; tex3ch = 0; fallbacks = 0; rendererCount = 0; tris = 0;
                mats = new List<string>(); rawSlots = new List<string>();
                GameObject prefab = Resources.Load<GameObject>(spec.resource);
                if (prefab == null) { L("PREFAB_MISSING " + spec.resource); return null; }
                GameObject go = UnityEngine.Object.Instantiate(prefab, parent);
                go.name = spec.id + "_R2_" + label;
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