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
using UnityEngine.Rendering;
using GreyRidge.P1;
using GreyRidge.P1.Telemetry;

namespace GreyRidge.Editor.VisualProduction
{
    /// <summary>
    /// GR-DEV-01 ROUND 2 — real PlayMode evidence tool (R5.1 in-scene + LOD diagnostics + tank scale + UI PC/Android).
    /// Usage: Unity.exe -batchmode -projectPath &lt;dev&gt; -grr3cap &lt;play|ui_pc|ui_android&gt; -grr3capOut &lt;dir&gt;
    ///        [-p1ugui | -p1ugui-android] [-p1ugilog &lt;path&gt;] -logFile &lt;log&gt;
    /// All images are real URP renders of the live PlayMode battle scene read back from a RenderTexture (no compositing/AI).
    /// </summary>
    public static class GRDev01Round3PlayCapture
    {
        private const string ScenePath = "Assets/_Project/Scenes/01_GreyboxBattle.unity";
        private const string Tag = "[GRR3Cap]";
        private static string mode, outDir, logArg;
        private static int phase, step;
        private static float nextStep;
        private static P1BattleManager mgr;
        private static P1BaseSystem sys;
        private static P1CameraRig rig;
        private static Camera cam;
        private static P1UgUiLayer ui;
        private static RenderTexture persistentRt;
        private static int capW = 1920, capH = 1080;
        private static float capScale = 1f;
        private static GameObject blueArmorGo, blueArtyGo, blueResearchGo, redArmorGo;
        private static P1Building blueArmor, blueArty, blueResearch, redArmor;
        private static float startTime;
        private static bool hooked, setupDone, retreatDone, camScaled;
        private static readonly List<string> shotNames = new List<string>();
        private static readonly StringBuilder report = new StringBuilder();
        private static readonly List<string> lodJson = new List<string>();
        private static readonly List<string> stepStates = new List<string>();
        private static bool allOk = true;
        private static int tankBefore;
        private static float prodDeadline;

        [InitializeOnLoadMethod]
        private static void AutoHook()
        {
            string[] args = Environment.GetCommandLineArgs();
            if (Array.IndexOf(args, "-grr3cap") < 0) return;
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

        private static void Tick()
        {
            try
            {
                if (phase == 0)
                {
                    mode = ArgValue("-grr3cap", "play");
                    outDir = ArgValue("-grr3capOut", Path.Combine(Path.GetTempPath(), "grr2cap"));
                    logArg = ArgValue("-p1ugilog", "");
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
                    rig = UnityEngine.Object.FindFirstObjectByType<P1CameraRig>();
                    if (mgr == null || cam == null) return;
                    sys = mgr.BaseSystem;
                    if (sys == null) return;
                    int level = Array.IndexOf(QualitySettings.names, "PC");
                    if (level >= 0) QualitySettings.SetQualityLevel(level, true);
                    var pcAsset = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
                    if (pcAsset != null) QualitySettings.renderPipeline = pcAsset;
                    startTime = Time.time;
                    phase = 2; step = 0; nextStep = Time.time + 2.2f;
                    L("START mode=" + mode + " quality=" + QualitySettings.names[QualitySettings.GetQualityLevel()] + " pipeline=" + (QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline.name : "null") + " lodBias=" + QualitySettings.lodBias + " screen=" + Screen.width + "x" + Screen.height + " out=" + outDir);
                    report.Append("{\n  \"mode\": \"" + mode + "\",\n  \"unity_version\": \"" + Application.unityVersion + "\",\n  \"quality\": \"" + QualitySettings.names[QualitySettings.GetQualityLevel()] + "\",\n  \"lod_bias\": " + F(QualitySettings.lodBias) + ",\n  \"screen\": \"" + Screen.width + "x" + Screen.height + "\",\n");
                    return;
                }
                if (phase == 2)
                {
                    if (!EditorApplication.isPlaying || mgr == null || cam == null) { phase = 3; return; }
                    TickMode();
                    return;
                }
                if (phase == 3)
                {
                    EditorApplication.update -= Tick;
                    L("EXIT ok=" + allOk + " shots=" + shotNames.Count);
                    EditorApplication.Exit(allOk ? 0 : 2);
                }
            }
            catch (Exception e)
            {
                L("ERROR " + e);
                EditorApplication.update -= Tick;
                EditorApplication.Exit(3);
            }
        }

        private static string F(float v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }

        private static void TickMode()
        {
            float t = Time.time - startTime;
            if (t >= 0.5f && !retreatDone)
            {
                // Keep the match alive during evidence capture: retreat player infantry with normal Move orders (same practice as P1ProdCapture).
                retreatDone = true;
                for (int i = 0; i < mgr.Units.Count; i++)
                {
                    P1Unit u = mgr.Units[i];
                    if (u != null && u.alive && u.team == 0) u.IssueOrder(P1UnitMode.Move, new Vector3(8f, 0f, 30f), mgr, P1OrderSource.Player);
                }
            }
            if (t >= 1.6f && !setupDone)
            {
                setupDone = true;
                sys.Supply[0] = 1500; sys.Supply[1] = 1500;
                L("TEST_SUPPLY_INJECTED blue=1500 red=1500 (test-only, logged like P1ProdCapture)");
                if (mode == "play") SetupPlayBuildings(); else SetupUiBuildings();
            }
            if (!setupDone) return;
            if (mode == "play") TickPlay();
            else TickUi();
        }

        // ------------------------------------------------------------------ placement helpers
        private static P1Building FindLast(int team, int kind)
        {
            for (int i = sys.Buildings.Count - 1; i >= 0; i--)
            {
                P1Building b = sys.Buildings[i];
                if (b != null && b.team == team && b.kind == kind && b.alive) return b;
            }
            return null;
        }

        private static P1Building PlaceNear(int team, int kind, float cx, float cz, int yaw, float startAng)
        {
            for (int ring = 0; ring < 12; ring++)
            {
                float rad = 8f + ring * 1.8f;
                for (int a = 0; a < 36; a++)
                {
                    float ang = (startAng + a * 10f) * Mathf.Deg2Rad;
                    Vector3 p = new Vector3(cx + Mathf.Cos(ang) * rad, 0f, cz + Mathf.Sin(ang) * rad);
                    string why;
                    if (!sys.CheckPlaceFor(team, kind, p, out why)) continue;
                    if (!sys.AiPlace(team, kind, p, yaw, out why))
                    {
                        L("PLACE_FAIL team=" + team + " kind=" + kind + " at=" + F(p.x) + "," + F(p.z) + " why=" + why);
                        continue;
                    }
                    P1Building b = FindLast(team, kind);
                    if (b != null) b.AddProgress(100f);
                    L("PLACE team=" + team + " kind=" + P1BaseRules.KindKey(kind) + " at=" + F(p.x) + "," + F(p.z) + " state=" + (b != null ? b.state : -1) + " supply_left=" + sys.Supply[team]);
                    return b;
                }
            }
            L("PLACE_EXHAUSTED team=" + team + " kind=" + P1BaseRules.KindKey(kind));
            return null;
        }

        private static P1Building PlaceAtOrNear(int team, int kind, float x, float z, int yaw, string whyTag = "")
        {
            string why = "";
            float[] radii = { 0f, 1.5f, 3f, 4.5f, 6f };
            for (int ri = 0; ri < radii.Length; ri++)
            {
                float rad = radii[ri];
                int n = rad <= 0f ? 1 : 24;
                for (int a = 0; a < n; a++)
                {
                    float ang = a * 15f * Mathf.Deg2Rad;
                    Vector3 p = new Vector3(x + Mathf.Cos(ang) * rad, 0f, z + Mathf.Sin(ang) * rad);
                    if (!sys.CheckPlaceFor(team, kind, p, out why)) continue;
                    if (!sys.AiPlace(team, kind, p, yaw, out why)) continue;
                    P1Building b = FindLast(team, kind);
                    if (b != null) b.AddProgress(100f);
                    L("PLACE" + (whyTag.Length > 0 ? "_" + whyTag : "") + " team=" + team + " kind=" + P1BaseRules.KindKey(kind) + " at=" + F(p.x) + "," + F(p.z) + " (target=" + F(x) + "," + F(z) + " ring=" + F(rad) + ") state=" + (b != null ? b.state : -1) + " supply_left=" + sys.Supply[team]);
                    return b;
                }
                if (ri == 0) L("EXACT_REJECTED" + (whyTag.Length > 0 ? "_" + whyTag : "") + " team=" + team + " kind=" + P1BaseRules.KindKey(kind) + " at=" + F(x) + "," + F(z) + " why=" + why);
            }
            L("PLACE_EXHAUSTED team=" + team + " kind=" + P1BaseRules.KindKey(kind) + " why=" + why);
            return null;
        }

        private static void SetupPlayBuildings()
        {
            P1Building fob = PlaceNear(0, P1BaseRules.KindFob, 48f, 47f, 0, 0f);
            // GR-DEV-01 ROUND 2 (A7): fixed capture layout away from the old base props. Armor Factory stays at the
            // open west side of the entrance containers; artillery factory is moved south-east so it no longer
            // hides the armor factory west gable; research center sits south-west as in the old cluster.
            blueArmor = PlaceAtOrNear(0, P1BaseRules.KindArmorFactory, 34.75f, 65.5f, 0, "armor");
            blueArty = PlaceAtOrNear(0, P1BaseRules.KindArtilleryFactory, 48.0f, 58.0f, 0, "artillery");
            blueResearch = PlaceAtOrNear(0, P1BaseRules.KindResearchCenter, 25.87f, 52.86f, 0, "research");
            redArmor = PlaceNear(1, P1BaseRules.KindArmorFactory, 88f, 58f, 180, 20f);
            blueArmorGo = blueArmor != null ? blueArmor.gameObject : null;
            blueArtyGo = blueArty != null ? blueArty.gameObject : null;
            blueResearchGo = blueResearch != null ? blueResearch.gameObject : null;
            redArmorGo = redArmor != null ? redArmor.gameObject : null;
            string why1, why2, why3;
            bool old1 = sys.CheckPlaceFor(0, P1BaseRules.KindArmorFactory, new Vector3(40f, 0f, 64f), out why1);
            bool old2 = sys.CheckPlaceFor(0, P1BaseRules.KindArtilleryFactory, new Vector3(46f, 0f, 68f), out why2);
            bool old3 = sys.CheckPlaceFor(0, P1BaseRules.KindResearchCenter, new Vector3(36f, 0f, 70f), out why3);
            L("OLD_SPOT_CHECKS 40,64 valid=" + old1 + " reason=" + why1 + " | 46,68 valid=" + old2 + " reason=" + why2 + " | 36,70 valid=" + old3 + " reason=" + why3);
            var obs = P1EnvArt.GetBasePropObstacles();
            var sb = new StringBuilder();
            sb.Append("  \"env_obstacles\": [");
            for (int i = 0; i < obs.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("{\"name\":\"" + obs[i].name + "\",\"cx\":" + F(obs[i].cx) + ",\"cz\":" + F(obs[i].cz) + ",\"hx\":" + F(obs[i].hx) + ",\"hz\":" + F(obs[i].hz) + "}");
            }
            sb.Append("],\n");
            sb.Append("  \"old_capture_spots_check\": [{\"x\":40,\"z\":64,\"valid\":" + (old1 ? "true" : "false") + ",\"reason\":\"" + why1 + "\"},{\"x\":46,\"z\":68,\"valid\":" + (old2 ? "true" : "false") + ",\"reason\":\"" + why2 + "\"},{\"x\":36,\"z\":70,\"valid\":" + (old3 ? "true" : "false") + ",\"reason\":\"" + why3 + "\"}],\n");
            sb.Append("  \"placed\": {\"blue_armor\":" + PosJson(blueArmor) + ",\"blue_artillery\":" + PosJson(blueArty) + ",\"blue_research\":" + PosJson(blueResearch) + ",\"red_armor\":" + PosJson(redArmor) + "},\n");
            report.Append(sb.ToString());
        }

        private static void SetupUiBuildings()
        {
            PlaceNear(0, P1BaseRules.KindFob, 48f, 47f, 0, 0f);
            blueArmor = PlaceAtOrNear(0, P1BaseRules.KindArmorFactory, 34.75f, 65.5f, 0, "ui_armor");
            PlaceNear(0, P1BaseRules.KindBarracks, 32f, 58f, 0, 70f);
            ui = P1UgUiLayer.Instance;
            if (ui == null) { L("UI_LAYER_MISSING args=" + string.Join(" ", Environment.GetCommandLineArgs())); allOk = false; return; }
            if (mode == "ui_android") { capW = 1600; capH = 720; capScale = 2f; }
            else if (mode == "ui_pc_1600") { capW = 1600; capH = 900; capScale = 900f / 1080f; }
            else if (mode == "ui_pc_2560") { capW = 2560; capH = 1440; capScale = 1440f / 1080f; }
            else if (mode == "ui_pc_1280") { capW = 1280; capH = 720; capScale = 720f / 1080f; }
            else { capW = 1920; capH = 1080; capScale = 1f; }
            ui.OverrideCaptureScale(capScale);
            // Keep a persistent RT attached to the camera so uGUI ScreenSpaceCamera canvas pixelRect, EventSystem raycasts
            // and layout dumps all use the exact capture resolution instead of the batchmode window size.
            int rw = capW, rh = capH;
            persistentRt = new RenderTexture(rw, rh, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            persistentRt.antiAliasing = 1; persistentRt.Create();
            cam.targetTexture = persistentRt;
            cam.aspect = (float)rw / rh;
            L("UI_LAYER layout=" + (ui.AndroidLayout ? "android" : "pc") + " captureScale=" + capScale.ToString("0.####", CultureInfo.InvariantCulture) + " persistentRT=" + rw + "x" + rh + " camPixelRect=" + cam.pixelRect + " screen=" + Screen.width + "x" + Screen.height);
            FrameCluster();
            Canvas.ForceUpdateCanvases();
        }

        private static string PosJson(P1Building b)
        {
            if (b == null) return "null";
            Vector3 p = b.transform.position;
            return "{\"x\":" + F(p.x) + ",\"z\":" + F(p.z) + ",\"state\":" + b.state + ",\"displayName\":\"" + b.displayName + "\"}";
        }

        // ------------------------------------------------------------------ camera + capture
        private static void SetPose(Vector3 target, float pitch, float yaw, float ortho, float dist)
        {
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            cam.transform.rotation = rot;
            cam.transform.position = target - rot * Vector3.forward * dist;
            cam.orthographic = true;
            cam.orthographicSize = ortho;
            cam.nearClipPlane = 0.1f; cam.farClipPlane = 900f;
        }

        private static void FrameCluster()
        {
            Vector3 t = blueArmor != null ? blueArmor.transform.position : new Vector3(32f, 0f, 58f);
            SetPose(new Vector3(36f, 0.8f, 60f), 50f, 24f, 17f, 55f);
        }

        private static byte[] RenderToPng(int w, int h, out Color32[] px)
        {
            if (persistentRt != null && persistentRt.width == w && persistentRt.height == h)
            {
                cam.aspect = (float)w / h;
                Canvas.ForceUpdateCanvases();
                cam.Render(); cam.Render();
                RenderTexture pPrevA = RenderTexture.active;
                RenderTexture.active = persistentRt;
                Texture2D ptex = new Texture2D(w, h, TextureFormat.RGB24, false);
                ptex.ReadPixels(new Rect(0, 0, w, h), 0, 0); ptex.Apply();
                byte[] ppng = ptex.EncodeToPNG(); px = ptex.GetPixels32();
                RenderTexture.active = pPrevA;
                UnityEngine.Object.DestroyImmediate(ptex);
                return ppng;
            }
            RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.antiAliasing = 1; rt.Create();
            RenderTexture prevA = RenderTexture.active; RenderTexture prevT = cam.targetTexture; float prevAspect = cam.aspect;
            cam.aspect = (float)w / h; cam.targetTexture = rt;
            Canvas.ForceUpdateCanvases();
            cam.Render(); cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            byte[] png = tex.EncodeToPNG(); px = tex.GetPixels32();
            RenderTexture.active = prevA; cam.targetTexture = prevT; cam.aspect = prevAspect;
            UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
            return png;
        }

        private static float Mad(Color32[] a, Color32[] b)
        {
            double s = 0; int n = a.Length;
            for (int i = 0; i < n; i++) s += Math.Abs(a[i].r - b[i].r) + Math.Abs(a[i].g - b[i].g) + Math.Abs(a[i].b - b[i].b);
            return (float)(s / (n * 3.0));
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

        private static void Shot(string name, int w = 0, int h = 0)
        {
            if (w <= 0) { w = capW; h = capH; }
            Color32[] px; byte[] png = RenderToPng(w, h, out px);
            string path = Path.Combine(outDir, name + ".png");
            File.WriteAllBytes(path, png);
            shotNames.Add(name);
            int n = px.Length; double sr = 0, sg = 0, sb = 0; int stepN = Mathf.Max(1, n / 80000); int cnt = 0;
            for (int i = 0; i < n; i += stepN) { sr += px[i].r; sg += px[i].g; sb += px[i].b; cnt++; }
            double mr = sr / cnt, mg = sg / cnt, mb = sb / cnt;
            L("SHOT " + name + " bytes=" + png.Length + " meanRGB=" + mr.ToString("0.0") + "," + mg.ToString("0.0") + "," + mb.ToString("0.0") + " sha256=" + Sha256File(path).Substring(0, 16));
        }

        // ------------------------------------------------------------------ PLAY mode (R5.1 in-scene evidence)
        private static void TickPlay()
        {
            if (Time.time < nextStep) return;
            nextStep = Time.time + 0.35f;
            if (blueArmorGo == null) { L("NO_BLUE_ARMOR"); allOk = false; Finish(); return; }
            Vector3 A = blueArmorGo.transform.position;
            LODGroup lg = blueArmorGo.GetComponentInChildren<LODGroup>(true);
            Renderer[] lodR = FindLodRenderers(blueArmorGo);
            switch (step)
            {
                case 0:
                    {
                        Vector3 t = new Vector3(36f, 0.8f, 60f);
                        SetPose(t, 50f, 24f, 20f, 55f);
                        Shot("01_playmode_r51_blue_cluster_overview");
                        break;
                    }
                case 1: SetPose(new Vector3(A.x, A.y + 0.85f, A.z), 52f, 0f, 16f, 50f); Shot("02_playmode_r51_armor_rts_standard"); break;
                case 2: SetPose(new Vector3(A.x, A.y + 0.85f, A.z), 38f, -28f, 11f, 42f); Shot("03_playmode_r51_armor_mid_oblique"); break;
                case 3:
                    // Front close-up from an elevated south-east angle: keeps the HQ block, research dome, truck and containers out of the sight line.
                    SetPose(A + new Vector3(-0.20f, 2.00f, -2.20f), 28f, -22f, 3.4f, 14f);
                    Shot("04_playmode_r51_front_closeup");
                    break;
                case 4:
                    // Left (west) gable: camera from the plateau side (south-west); artillery factory no longer sits here.
                    SetPose(A + new Vector3(-2.60f, 1.70f, -0.30f), 15f, 62f, 3.0f, 11.5f);
                    Shot("05_playmode_r51_left_gable_closeup");
                    break;
                case 5:
                    // Annex right (east) side: high three-quarter angle from north-east to look over the old entrance containers.
                    SetPose(A + new Vector3(2.90f, 2.40f, -0.20f), 28f, -125f, 2.2f, 8.5f);
                    Shot("06_playmode_r51_annex_right_closeup");
                    break;
                case 6:
                    // Rear boiler: camera from north-north-east so the old house at (30,71) stays outside the frame.
                    SetPose(A + new Vector3(1.30f, 1.50f, 1.90f), 16f, -149f, 3.0f, 11f);
                    Shot("07_playmode_r51_rear_boiler_closeup");
                    break;
                case 7: SetPose(A + new Vector3(0f, 1.43f, 0.14f), 55f, 24f, 3.2f, 34f); Shot("08_playmode_r51_roof_hvac_closeup"); break;
                case 8:
                    {
                        if (redArmorGo == null) { L("NO_RED_ARMOR"); allOk = false; break; }
                        Vector3 R = redArmorGo.transform.position;
                        Vector3 mid = (A + R) * 0.5f + Vector3.up * 0.8f;
                        float span = Vector3.Distance(A, R);
                        SetPose(mid, 48f, 28f, Mathf.Max(11f, span * 0.62f + 5f), 90f);
                        Shot("09_playmode_r51_blue_red_comparison");
                        break;
                    }
                case 9:
                    SetPose(new Vector3(A.x, A.y + 0.6f, A.z), 50f, 10f, 64f, 38f);
                    ShotLodDiag("10_playmode_r51_lod1_far_ortho64", blueArmorGo, lg, lodR);
                    break;
                case 10:
                    SetPose(new Vector3(A.x, A.y + 0.6f, A.z), 50f, 10f, 130f, 38f);
                    ShotLodDiag("11_playmode_r51_lod2_vfar_ortho130", blueArmorGo, lg, lodR);
                    break;
                case 11:
                    {
                        // Queue a real tank and capture the production-state overview first.
                        int before = CountBlueTanks();
                        string why;
                        int q = sys.QueueUnit(0, P1BaseRules.UnitTank, out why);
                        L("PRODUCTION_QUEUE tank_idx=" + q + " why=" + why + " supply=" + sys.Supply[0] + " blue_tanks_before=" + before);
                        report.Append("  \"production_probe\": {\"queue_len\":" + sys.QueueCount(0) + ",\"supply_after\":" + sys.Supply[0] + ",\"reason\":\"" + (why ?? "") + "\",\"blue_tanks_before\":" + before + "},\n");
                        SetPose(new Vector3(A.x + 3f, 0.8f, A.z - 4f), 46f, 18f, 15f, 48f);
                        Shot("13_playmode_r51_cluster_production_state");
                        tankBefore = before;
                        prodDeadline = Time.time + 30f;
                        break;
                    }
                case 12:
                    {
                        // Wait for the real produced tank to spawn (TankTime = 12 s), then frame factory + tank for scale.
                        P1Tank tank = FindLastBlueTank();
                        int now = CountBlueTanks();
                        if (now <= tankBefore && Time.time < prodDeadline) { return; } // keep polling, do not advance step
                        if (tank == null) { L("NO_PRODUCED_BLUE_TANK count=" + now); allOk = false; Finish(); return; }
                        Vector3 tp = tank.transform.position;
                        Vector3 mid = Vector3.Lerp(A, tp, 0.45f) + Vector3.up * 1.4f;
                        float d = Vector3.Distance(A, tp);
                        // View from the south-east so the HQ block at (32,58) cannot occlude the produced tank at (34.75,60).
                        SetPose(mid, 32f, -25f, Mathf.Max(5.6f, d * 0.45f + 3.2f), 38f);
                        Shot("12_playmode_r51_tank_scale_comparison");
                        Renderer tankR = tank.GetComponentInChildren<Renderer>();
                        Bounds tb = tankR != null ? tankR.bounds : new Bounds(tp, Vector3.zero);
                        Bounds abAll = blueArmorGo.GetComponentInChildren<Renderer>().bounds; foreach (Renderer r in blueArmorGo.GetComponentsInChildren<Renderer>(true)) abAll.Encapsulate(r.bounds);
                        Bounds abLod0 = lodR[0] != null ? lodR[0].bounds : abAll;
                        L("SCALE factory_all_size=" + abAll.size.ToString("F2") + " factory_lod0_size=" + abLod0.size.ToString("F2") + " tank_size=" + tb.size.ToString("F2") + " tank_pos=" + tp.ToString("F2") + " tank_yaw=" + tank.transform.eulerAngles.y.ToString("F0") + " factory_to_tank_flat=" + d.ToString("F2") + " blue_tanks_now=" + now);
                        report.Append("  \"scale\": {\"factory_all_children_bounds\": \"" + abAll.size.ToString("F2") + "\",\"factory_lod0_bounds\": \"" + abLod0.size.ToString("F2") + "\",\"tank_bounds_size\": \"" + tb.size.ToString("F2") + "\",\"produced_tank_pos\": \"" + tp.ToString("F2") + "\",\"factory_to_tank_flat\": " + F(d) + ",\"factory_lod0_height_over_tank_height\": " + F(abLod0.size.y / Mathf.Max(0.01f, tb.size.y)) + "},\n");
                        break;
                    }
                default:
                    Finish();
                    break;
            }
            step++;
        }

        private static int CountBlueTanks()
        {
            int n = 0;
            if (mgr == null || mgr.Tanks == null) return 0;
            for (int i = 0; i < mgr.Tanks.Tanks.Count; i++) { P1Tank t = mgr.Tanks.Tanks[i]; if (t != null && t.alive && t.team == 0) n++; }
            return n;
        }

        private static P1Tank FindLastBlueTank()
        {
            if (mgr == null || mgr.Tanks == null) return null;
            P1Tank best = null;
            for (int i = 0; i < mgr.Tanks.Tanks.Count; i++) { P1Tank t = mgr.Tanks.Tanks[i]; if (t != null && t.alive && t.team == 0) best = t; }
            return best;
        }

        private static Renderer[] FindLodRenderers(GameObject go)
        {
            Renderer[] rs = new Renderer[3];
            string[] names = { "LOD0", "LOD1", "LOD2" };
            for (int i = 0; i < 3; i++)
            {
                foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) if (t.name == names[i]) { rs[i] = t.GetComponent<Renderer>(); break; }
            }
            return rs;
        }

        private static void ShotLodDiag(string name, GameObject go, LODGroup lg, Renderer[] lodR)
        {
            int w = 1920, h = 1080;
            Color32[] px; byte[] png = RenderToPng(w, h, out px);
            string path = Path.Combine(outDir, name + ".png");
            File.WriteAllBytes(path, png);
            shotNames.Add(name);
            string flags = "";
            for (int i = 0; i < 3; i++)
            {
                if (i > 0) flags += ",";
                if (lodR[i] == null) { flags += "{\"lod\":" + i + ",\"missing\":true}"; continue; }
                MeshFilter mf = lodR[i].GetComponent<MeshFilter>();
                int tris = mf != null && mf.sharedMesh != null ? mf.sharedMesh.triangles.Length / 3 : 0;
                flags += "{\"lod\":" + i + ",\"renderer\":\"" + lodR[i].name + "\",\"enabled\":" + (lodR[i].enabled ? "true" : "false") + ",\"activeInHierarchy\":" + (lodR[i].gameObject.activeInHierarchy ? "true" : "false") + ",\"isVisibleAfterRender\":" + (lodR[i].isVisible ? "true" : "false") + ",\"meshTris\":" + tris + "}";
            }
            string madJson = "null"; int active = -1; long drawnTris = -1;
            if (lg != null && lodR[0] != null && lodR[1] != null && lodR[2] != null)
            {
                bool lgWas = lg.enabled;
                lg.enabled = false;
                float[] mad = new float[3]; float min = float.MaxValue;
                for (int i = 0; i < 3; i++)
                {
                    for (int k = 0; k < 3; k++) lodR[k].enabled = (k == i);
                    Color32[] ipx; RenderToPng(w, h, out ipx);
                    mad[i] = Mad(px, ipx);
                    if (mad[i] < min) { min = mad[i]; active = i; }
                }
                for (int k = 0; k < 3; k++) lodR[k].enabled = true;
                lg.enabled = lgWas;
                madJson = "[" + F(mad[0]) + "," + F(mad[1]) + "," + F(mad[2]) + "]";
                if (active >= 0 && lodR[active] != null)
                {
                    MeshFilter amf = lodR[active].GetComponent<MeshFilter>();
                    drawnTris = amf != null && amf.sharedMesh != null ? amf.sharedMesh.triangles.Length / 3 : 0;
                }
            }
            // projected geometric height of the LOD0 renderer bounds at this camera pose
            float geomH = 0f, simpleH = 0f;
            if (lodR[0] != null)
            {
                Bounds rb = lodR[0].bounds; Vector3 mn = rb.min, mx = rb.max; float minY = 2f, maxY = -2f;
                for (int c = 0; c < 8; c++)
                {
                    Vector3 p = new Vector3((c & 1) == 0 ? mn.x : mx.x, (c & 2) == 0 ? mn.y : mx.y, (c & 4) == 0 ? mn.z : mx.z);
                    Vector3 vp = cam.WorldToViewportPoint(p);
                    if (vp.y < minY) minY = vp.y; if (vp.y > maxY) maxY = vp.y;
                }
                geomH = Mathf.Max(0f, maxY - minY);
                simpleH = rb.size.y / (2f * cam.orthographicSize);
            }
            string th = "[]";
            if (lg != null) { th = "[" + F(lg.GetLODs()[0].screenRelativeTransitionHeight) + "," + F(lg.GetLODs()[1].screenRelativeTransitionHeight) + "," + F(lg.GetLODs()[2].screenRelativeTransitionHeight) + "]"; }
            string entry = "{\"shot\":\"" + name + "\",\"png_sha256\":\"" + Sha256File(path) + "\",\"camera\":{\"target\":\"" + (blueArmorGo.transform.position + Vector3.up * 0.6f).ToString("F2") + "\",\"pitch\":\"50\",\"yaw\":\"10\",\"ortho\":" + F(cam.orthographicSize) + ",\"dist\":\"38\",\"pos\":\"" + cam.transform.position.ToString("F2") + "\",\"euler\":\"" + cam.transform.eulerAngles.ToString("F1") + "\",\"heightAboveGround\":" + F(cam.transform.position.y) + "},\"lodBias\":" + F(QualitySettings.lodBias) + ",\"thresholds\":" + th + ",\"relativeHeightProjected\":" + F(geomH) + ",\"relativeHeightSimple\":" + F(simpleH) + ",\"unityEffectiveRelativeHeight\":\"" + F(geomH * QualitySettings.lodBias) + " (projected*lodBias; empirically verified by MAD)\",\"lodRenderers\":[" + flags + "],\"activeLodByRenderDiff\":" + active + ",\"isolationMad\":" + madJson + ",\"activeRendererDrawnTriangles\":" + drawnTris + "}";
            lodJson.Add(entry);
            L("LODDIAG " + name + " ortho=" + cam.orthographicSize + " relH=" + F(geomH) + " activeLod=" + active + " drawnTris=" + drawnTris + " mad=" + madJson + " flags=[" + flags + "]");
        }

        // ------------------------------------------------------------------ UI mode (PC / Android)
        private static void TickUi()
        {
            if (ui == null) { if (Time.time > startTime + 6f) { allOk = false; Finish(); } return; }
            if (Time.time < nextStep) return;
            nextStep = Time.time + 0.32f;
            FrameCluster(); // keep battlefield framing stable while interacting with HUD
            if (mode.StartsWith("ui_pc")) StepPc(); else StepAndroid();
        }

        private static void UiState(string tag)
        {
            P1Building sb = mgr.UgUiSelectedBuilding;
            string s = "{\"tag\":\"" + tag + "\",\"supply\":" + sys.Supply[0] + ",\"manpower\":" + sys.Manpower[0] + ",\"tickets\":[" + mgr.Tickets[0] + "," + mgr.Tickets[1] + "],\"selectedSquad\":" + mgr.UgUiSelectedSquad + ",\"selectedTank\":" + mgr.UgUiSelectedTank + ",\"selectedBuilding\":\"" + (sb != null ? sb.displayName : "") + "\",\"commandMode\":" + mgr.UgUiCommandMode + ",\"queueCount\":" + sys.QueueCount(0) + ",\"queueHead\":" + sys.QueueHead(0) + ",\"placementKind\":" + sys.PlacementKind + ",\"placeYaw\":" + F(sys.PlaceYaw) + ",\"sheet\":\"" + ui.CurrentSheet + "\",\"pcPanelOpen\":" + (ui.PcPanelOpen ? "true" : "false") + "}";
            stepStates.Add(s);
            L("UISTATE " + s);
        }

        private static void Click(string key)
        {
            // GR-DEV-01 R2: re-align the ScreenSpaceCamera canvas to the fixed framing camera before dispatching the pointer.
            // Combat feedback camera kicks could otherwise leave the canvas plane one frame behind the camera, making
            // GraphicRaycaster miss a control even though the logical pointer point is correct.
            if (persistentRt != null && cam != null && ui != null)
            {
                FrameCluster();
                cam.targetTexture = persistentRt;
                cam.aspect = (float)persistentRt.width / persistentRt.height;
                cam.Render();
                Canvas.ForceUpdateCanvases();
            }
            bool ok = ui.ClickButton(key);
            L("CLICK " + key + " handled=" + ok);
            if (!ok) allOk = false;
        }

        private static void StepPc()
        {
            switch (step)
            {
                case 0:
                    Shot("pc_01_battle_initial");
                    File.WriteAllText(Path.Combine(outDir, "ui_layout_pc_initial.json"), ui.LayoutDumpJson(), new UTF8Encoding(false));
                    UiState("pc_initial");
                    break;
                case 1: Click("pc_squad_btn"); break;
                case 2: Shot("pc_02_unit_selected"); File.WriteAllText(Path.Combine(outDir, "ui_layout_pc_unit.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("pc_unit_selected"); break;
                // cycle team-0 buildings until the Armor Factory is selected (HQ -> FOB -> ArmorFactory)
                case 3: Click("pc_cmd_4"); break;
                case 4: Click("pc_bld_cycle"); break;
                case 5: Click("pc_bld_cycle"); break;
                case 6: Shot("pc_03_building_selected"); File.WriteAllText(Path.Combine(outDir, "ui_layout_pc_building.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("pc_building_selected"); break;
                case 7: Click("pc_bld_build"); break;
                case 8:
                    Shot("pc_04_production_panel");
                    File.WriteAllText(Path.Combine(outDir, "ui_layout_pc_production.json"), ui.LayoutDumpJson(), new UTF8Encoding(false));
                    UiState("pc_production_panel");
                    break;
                case 9: Click("pc_prod_tank"); break;
                case 10: Shot("pc_05_production_queue_active"); File.WriteAllText(Path.Combine(outDir, "ui_layout_pc_queue_toast.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("pc_queue_active"); break;
                case 11: Click("pc_build_3"); break;
                case 12: Shot("pc_06_placement_mode"); File.WriteAllText(Path.Combine(outDir, "ui_layout_pc_placement.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("pc_placement_mode"); break;
                case 13: Click("pc_place_rotate"); break;
                case 14: Click("pc_place_ok"); break;
                case 15: Shot("pc_07_placed_blueprint"); File.WriteAllText(Path.Combine(outDir, "ui_layout_pc_placed.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("pc_placed_blueprint"); break;
                case 16: Click("pc_tech_btn"); break;
                case 17: Shot("pc_08_tech_panel"); File.WriteAllText(Path.Combine(outDir, "ui_layout_pc_tech.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("pc_tech_panel"); FinishUi(); break;
                default: FinishUi(); break;
            }
            step++;
        }

        private static void StepAndroid()
        {
            switch (step)
            {
                case 0:
                    Shot("a_01_initial", 1600, 720);
                    File.WriteAllText(Path.Combine(outDir, "ui_layout_android_initial.json"), ui.LayoutDumpJson(), new UTF8Encoding(false));
                    UiState("a_initial");
                    break;
                case 1: Click("a_fab_squad"); break;
                case 2: Click("a_sq_0"); break;
                case 3: Click("a_sq_atk"); break;
                case 4: Shot("a_02_unit_selection", 1600, 720); File.WriteAllText(Path.Combine(outDir, "ui_layout_android_unit.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("a_unit_selection"); break;
                case 5: Click("a_sq_bld"); break;
                case 6: Click("a_bld_cycle"); break;
                case 7: Click("a_bld_cycle"); break;
                case 8: Click("a_bld_cycle"); break;
                case 9: Shot("a_03_building_selection", 1600, 720); File.WriteAllText(Path.Combine(outDir, "ui_layout_android_building.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("a_building_selection"); break;
                case 10: Click("a_bld_close"); break;
                case 11: Canvas.ForceUpdateCanvases(); break; // let the FAB bar re-activate and rebuild before the next touch
                case 12: Click("a_fab_build"); break;
                case 13: Click("a_tab_prod"); break;
                case 14:
                    Shot("a_04_production_panel", 1600, 720);
                    File.WriteAllText(Path.Combine(outDir, "ui_layout_android_production.json"), ui.LayoutDumpJson(), new UTF8Encoding(false));
                    UiState("a_production_panel");
                    break;
                case 15: Click("a_prod_tank"); break;
                case 16: Shot("a_05_production_queue_active", 1600, 720); File.WriteAllText(Path.Combine(outDir, "ui_layout_android_queue_toast.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("a_queue_active"); break;
                case 17: Click("a_tab_build"); break;
                case 18: Click("a_build_3"); break;
                case 19: Shot("a_06_touch_placement_mode", 1600, 720); File.WriteAllText(Path.Combine(outDir, "ui_layout_android_placement.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("a_placement_mode"); break;
                case 20: Click("a_place_rot"); break;
                case 21: Click("a_place_cancel"); break;
                case 22: Shot("a_07_touch_after_placement_cancel", 1600, 720); File.WriteAllText(Path.Combine(outDir, "ui_layout_android_after_cancel_toast.json"), ui.LayoutDumpJson(), new UTF8Encoding(false)); UiState("a_after_cancel"); FinishUi(); break;
                default: FinishUi(); break;
            }
            step++;
        }

        private static void FinishUi()
        {
            if (ui == null) { Finish(); return; }
            string suffix = mode == "ui_android" ? "android" : ("pc_" + capW + "x" + capH);
            ui.DumpEventLog(Path.Combine(outDir, "ui_events_" + suffix + ".jsonl"));
            string ev = ui.EventLogJsonLines();
            int pointerCount = 0, handledCount = 0;
            foreach (string line in ev.Split('\n')) { if (line.Contains("\"kind\":\"pointer\"")) { pointerCount++; if (line.Contains("\"handled\":true") || line.Contains("handled=true")) handledCount++; } }
            report.Append("  \"ui_layout\": \"" + suffix + "\",\n  \"pointer_events\": " + pointerCount + ",\n  \"pointer_handled\": " + handledCount + ",\n  \"steps\": [\n    " + string.Join(",\n    ", stepStates.ToArray()) + "\n  ],\n");
            Finish();
        }

        private static void Finish()
        {
            if (mode == "play")
            {
                report.Append("  \"lod_diagnostics\": [\n    " + string.Join(",\n    ", lodJson.ToArray()) + "\n  ],\n");
            }
            if (ui != null) File.WriteAllText(Path.Combine(outDir, "ui_events_" + (mode == "ui_android" ? "android" : ("pc_" + capW + "x" + capH)) + ".jsonl"), ui.EventLogJsonLines() + "\n", new UTF8Encoding(false));
            var sb = new StringBuilder();
            sb.Append("  \"shots\": [");
            for (int i = 0; i < shotNames.Count; i++)
            {
                if (i > 0) sb.Append(",");
                string p = Path.Combine(outDir, shotNames[i] + ".png");
                sb.Append("{\"name\":\"" + shotNames[i] + "\",\"bytes\":" + (File.Exists(p) ? new FileInfo(p).Length : 0) + ",\"sha256\":\"" + (File.Exists(p) ? Sha256File(p) : "") + "\"}");
            }
            sb.Append("]\n}\n");
            string json = report.ToString() + sb.ToString();
            File.WriteAllText(Path.Combine(outDir, "round2_capture_" + mode + ".json"), json, new UTF8Encoding(false));
            L("SUMMARY " + Path.Combine(outDir, "round2_capture_" + mode + ".json") + " shots=" + shotNames.Count);
            phase = 3;
            EditorApplication.isPlaying = false;
        }
    }
}
#endif