#if GR_P0_04_VERIFY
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
    /// <summary>GR-P0-04 PC verification build shim only (Standalone reference lacks mobile Handheld).</summary>
    public static class Handheld
    {
        public static void Vibrate() { }
    }
}
#endif

namespace GreyRidge.P1.Verify
{
    /// <summary>
    /// GR-P0-04 verification-only built-player hook (Standalone define GR_P0_04_VERIFY only).
    /// Launch with "-grvP004VerifyOut <dir>". Produces REAL built-player URP screenshots:
    ///  1) R3 building render lab (ArmorFactory_R3 / ArtilleryFactory_R3 / ResearchCenter_R3):
    ///     identical lighting/camera/render config for all three, Blue front/side/elevated/RTS,
    ///     Red front/elevated, Blue+Red same-frame; material slot/PBR/texture audit.
    ///  2) Live gameplay smoke test at 1280x720: battle, tech panel expanded, settlement capture.
    /// Inert unless flag present. No gameplay code modified.
    /// </summary>
    public static class GRP0_04Verify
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
            new BuildingSpec { id = "V14", title = "ArmorFactory", resource = "P1Buildings/R3/ArmorFactory_R3", matDir = "P1Buildings/Materials/R3/V14/" },
            new BuildingSpec { id = "V15A", title = "ArtilleryFactory", resource = "P1Buildings/R3/ArtilleryFactory_R3", matDir = "P1Buildings/Materials/R3/V15A/" },
            new BuildingSpec { id = "V15B", title = "ResearchCenter", resource = "P1Buildings/R3/ResearchCenter_R3", matDir = "P1Buildings/Materials/R3/V15B/" },
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (s_started) return;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-grvP004VerifyOut") s_outDir = args[i + 1];
            if (string.IsNullOrEmpty(s_outDir)) return;
            s_started = true;
            try { Directory.CreateDirectory(s_outDir); } catch { }
            GameObject host = new GameObject("GRP0_04_VerifyHost");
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

            private void L(string s) { _lines.Add(s); _log.AppendLine(s); Debug.Log("[GRP0_04-VERIFY] " + s); }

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
                _json.AppendLine("  \"task\": \"GR-P0-04\",");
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
                    bool ok = BuildAndCaptureR3(spec, out bj);
                    buildingJson.Add(bj);
                    if (ok) labOk++; else _allOk = false;
                }
                _json.AppendLine("  \"renderLabOkCount\": " + labOk + ",");
                _json.AppendLine("  \"r3Buildings\": [" + string.Join(",", buildingJson.ToArray()) + "],");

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
                catch (Exception ex) { Debug.LogError("[GRP0_04-VERIFY] WRITE_REPORT_EX " + ex); _allOk = false; }
                L("DONE ok=" + _allOk);
                yield return null;
                Application.Quit(_allOk ? 0 : 3);
            }

            // ============================================================ R3 render lab
            private bool BuildAndCaptureR3(BuildingSpec spec, out string json)
            {
                json = "";
                GameObject root = new GameObject("LabR3_" + spec.id);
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
                    GameObject blue = SpawnR3(root.transform, spec, "Blue", 0, Vector3.zero, out bSlots, out bPbr, out bTex, out bFb, out bMats, out bRaw, out bRenderers, out bTris);
                    GameObject red = null;
                    rSlots = rPbr = rTex = rFb = 0; rMats = new List<string>(); rRaw = new List<string>(); rTris = 0;
                    bool allSpawned = blue != null;
                    Bounds bb = blue != null ? ComputeBounds(blue) : new Bounds(new Vector3(0f, 2.5f, 0f), new Vector3(8f, 5f, 5f));
                    Bounds rb = bb;
                    Bounds pb = bb;
                    if (blue != null)
                    {
                        red = SpawnR3(root.transform, spec, "Red", 1, new Vector3(10.0f, 0f, 0f), out rSlots, out rPbr, out rTex, out rFb, out rMats, out rRaw, out rRenderers, out rTris);
                        allSpawned = allSpawned && red != null;
                        if (red != null) { rb = ComputeBounds(red); pb = bb; pb.Encapsulate(rb); }
                    }

                    string pre = spec.id + "_R3_";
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
                    L("R3_BUILDING id=" + spec.id + " title=" + spec.title + " ok=" + ok + " blueSlots=" + bSlots + " redSlots=" + rSlots +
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
                    L("R3_BUILDING_EX id=" + spec.id + " " + ex.GetType().Name + ": " + ex.Message);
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

            private GameObject SpawnR3(Transform parent, BuildingSpec spec, string label, int team, Vector3 localPos,
                out int slots, out int pbrHits, out int tex3ch, out int fallbacks, out List<string> mats, out List<string> rawSlots,
                out int rendererCount, out long tris)
            {
                slots = 0; pbrHits = 0; tex3ch = 0; fallbacks = 0; rendererCount = 0; tris = 0;
                mats = new List<string>(); rawSlots = new List<string>();
                GameObject prefab = Resources.Load<GameObject>(spec.resource);
                if (prefab == null) { L("PREFAB_MISSING " + spec.resource); return null; }
                GameObject go = UnityEngine.Object.Instantiate(prefab, parent);
                go.name = spec.id + "_R3_" + label;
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
                    bool bfOk = false;
                    yield return CaptureBattlefieldBuildings(mgr, v => bfOk = v);
                    if (!bfOk) ok = false;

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
                    // GR-P0-04：更高分辨率（1600x900）HUD 布局 / 科技面板复核，随后恢复 1280x720。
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

            // ============================================================ GR-P0-04 real battlefield integration
            private IEnumerator CaptureBattlefieldBuildings(P1BattleManager mgr, Action<bool> setResult)
            {
                bool ok = true;
                P1BaseSystem sys = mgr.BaseSystem;
                P1Building[] preBases = UnityEngine.Object.FindObjectsByType<P1Building>(FindObjectsSortMode.None);
                foreach (P1Building pb in preBases) L("BF_PREEXIST kind=" + pb.kind + " team=" + pb.team + " variant=" + pb.modelVariant + " pos=" + pb.transform.position.ToString("F1"));
                // 在真实 01_GreyboxBattle 场景中通过游戏内建筑生成路径（P1BaseSystem.SpawnBuilding）补建三座核心建筑（蓝/红各一座，完成态），
                // 以验证正式运行时加载路径（R3 优先、阵营材质、阴影、接地、道路与 HUD）。
                EnsureCoreBuildingsForEvidence(sys);
                yield return null;
                yield return new WaitForEndOfFrame();
                yield return WaitRealtime(0.7f);
                yield return new WaitForEndOfFrame();
                P1Building[] bases = UnityEngine.Object.FindObjectsByType<P1Building>(FindObjectsSortMode.None);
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
                                        Material exp = mapped != null ? Resources.Load<Material>("P1Buildings/Materials/R3/" + dir + mapped) : null;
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
                            bool bOk = found.modelVariant == "R3" && mm != null && slots > 0 && fb == 0 && r3 == slots;
                            L("BF_BUILDING id=" + id + " kind=" + kind + " team=" + team + " variant=" + found.modelVariant + " model=" + (mm != null) +
                              " slots=" + slots + " r3Slots=" + r3 + " fallbackOrMissingTex=" + fb + " tris=" + tris +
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
                }
                catch (Exception ex) { L("BF_EX " + ex.GetType().Name + ": " + ex.Message); ok = false; }
                finally { if (bcGo != null) UnityEngine.Object.Destroy(bcGo); }
                L("BF_SUMMARY coreBuildings=" + coreCount + " ok=" + ok);
                setResult(ok);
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