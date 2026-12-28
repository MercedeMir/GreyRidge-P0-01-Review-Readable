#if GR_DEV01_ROUND3_VERIFY
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using GreyRidge.P1;

namespace GreyRidge.P1.Verify
{
    /// <summary>
    /// GR-DEV-01 ROUND 3 — built Development Windows player verification + reliable PC performance sampler.
    /// Compiled ONLY into the Round3 Development verification build (define GR_DEV01_ROUND3_VERIFY).
    /// Inert unless launched with "-grr3VerifyOut &lt;dir&gt;" (plus "-p1ugui" to enable the PC uGUI layer).
    /// It runs inside the real built game on the real 01_GreyboxBattle scene:
    ///   boot screenshot -> uGUI active -> initial idle perf + screenshot -> place FOB/ArmorFactory/Artillery/Research
    ///   via the real placement rules (test supply injected, logged) -> multi-building perf + screenshot ->
    ///   real UI button clicks (squad / building cycle / production panel / queue tank) -> production perf + wait for
    ///   the tank to roll out -> order squad 0 to attack the nearest red unit -> combat perf when damage is observed ->
    ///   write pc_verify.json / pc_verify.log and exit 0 (all checks true) or 3.
    /// </summary>
    public static class GRDev01Round3Verify
    {
        private static string s_outDir;
        private static bool s_started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (s_started) return;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-grr3VerifyOut") s_outDir = args[i + 1];
            if (string.IsNullOrEmpty(s_outDir)) return;
            s_started = true;
            try { Directory.CreateDirectory(s_outDir); } catch { }
            GameObject host = new GameObject("GRR3_VerifyHost");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<Runner>();
        }

        private sealed class Runner : MonoBehaviour
        {
            private readonly StringBuilder _log = new StringBuilder();
            private readonly List<string> _lines = new List<string>();
            private readonly List<string> _perfJson = new List<string>();
            private readonly List<string> _shotsJson = new List<string>();
            private readonly List<string> _checksJson = new List<string>();
            private readonly List<string> _clickLog = new List<string>();
            private bool _allOk = true;
            private P1BattleManager _mgr;
            private P1BaseSystem _sys;
            private P1UgUiLayer _ui;
            private ProfilerRecorder _draw, _setPass, _tris, _mainThread, _texMem;
            private readonly string _ci = "0.####";

            private void L(string s)
            {
                _lines.Add(s);
                _log.AppendLine(s);
                Debug.Log("[GRR3-VERIFY] " + s);
            }

            private void Check(string key, bool ok, string detail)
            {
                if (!ok) _allOk = false;
                _checksJson.Add("{\"key\":\"" + key + "\",\"ok\":" + (ok ? "true" : "false") + ",\"detail\":\"" + Esc(detail) + "\"}");
                L("CHECK " + key + "=" + (ok ? "ok" : "FAIL") + " " + detail);
            }

            private static string Esc(string s) { return (s ?? "").Replace("\\", "/").Replace("\"", "'").Replace("\n", " ").Replace("\r", " "); }
            private string F(float v) { return v.ToString(_ci, CultureInfo.InvariantCulture); }
            private string D(double v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }

            private IEnumerator Start()
            {
                int pcLevel = 0;
                string[] qn = QualitySettings.names;
                for (int i = 0; i < qn.Length; i++) if (qn[i] == "PC") pcLevel = i;
                if (qn.Length > 0) QualitySettings.SetQualityLevel(pcLevel);
                string rpName = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null ? UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name : "NULL";
                L("BOOT unity=" + Application.unityVersion + " version=" + Application.version + " platform=" + Application.platform +
                  " gfx=" + SystemInfo.graphicsDeviceName + " api=" + SystemInfo.graphicsDeviceType + " quality=" + (qn.Length > 0 ? qn[pcLevel] : "none") +
                  " rp=" + rpName + " screen=" + Screen.width + "x" + Screen.height + " scene=" + SceneManager.GetActiveScene().name);

                _draw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
                _setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
                _tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
                _mainThread = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15);
                _texMem = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Texture Memory");

                yield return new WaitForSecondsRealtime(0.8f);
                yield return Capture("pc_r2_01_mainmenu");
                L("MAINMENU scene=" + SceneManager.GetActiveScene().name);

                SceneManager.LoadScene("01_GreyboxBattle", LoadSceneMode.Single);
                float deadline = Time.realtimeSinceStartup + 15f;
                while (Time.realtimeSinceStartup < deadline)
                {
                    _mgr = UnityEngine.Object.FindFirstObjectByType<P1BattleManager>();
                    _ui = P1UgUiLayer.Instance;
                    if (_mgr != null && _mgr.BaseSystem != null && Camera.main != null && _ui != null) break;
                    yield return null;
                }
                if (_mgr == null || _mgr.BaseSystem == null) { Check("scene_loaded", false, "P1BattleManager/BaseSystem missing"); Finish(); yield break; }
                _sys = _mgr.BaseSystem;
                Check("scene_loaded", SceneManager.GetActiveScene().name == "01_GreyboxBattle", "activeScene=" + SceneManager.GetActiveScene().name);
                Check("ugui_active_default", _ui != null && !_ui.AndroidLayout, _ui == null ? "ui=null" : ("layout=" + (_ui.AndroidLayout ? "android" : "pc") + " screen=" + Screen.width + "x" + Screen.height + " (no -p1ugui arg required)"));
                Check("icon_set_12_required", P1UiIconSet.RequiredKeys.Length == 12 && P1UiIconSet.Get("infantry") != null && P1UiIconSet.Get("tank") != null && P1UiIconSet.Get("antitank") != null && P1UiIconSet.Get("fieldgun") != null && P1UiIconSet.Get("engineer") != null && P1UiIconSet.Get("supply") != null && P1UiIconSet.Get("building") != null && P1UiIconSet.Get("production") != null && P1UiIconSet.Get("build") != null && P1UiIconSet.Get("tech") != null && P1UiIconSet.Get("command") != null && P1UiIconSet.Get("minimap") != null, "required=12 version=" + P1UiIconSet.Version);
                Check("pc_ui_default_without_p1ugui_arg", Environment.CommandLine.IndexOf("-p1ugui", StringComparison.Ordinal) < 0 && _ui != null, "commandLineHasP1ugui=False");

                yield return new WaitForSecondsRealtime(1.2f);
                var initB = new StringBuilder();
                for (int i = 0; i < _sys.Buildings.Count; i++)
                {
                    P1Building b = _sys.Buildings[i];
                    if (b == null) continue;
                    if (initB.Length > 0) initB.Append(" | ");
                    initB.Append(b.displayName + ":" + b.KindLabel + ":state=" + b.state + ":variant=" + (b.modelVariant ?? "") + "@" + F(b.transform.position.x) + "," + F(b.transform.position.z));
                }
                L("INITIAL_BUILDINGS " + initB);

                // S0: idle base
                yield return SampleWindow("idle_base", 10.0f);
                yield return Capture("pc_r2_02_battle_initial");

                // test-only supply injection (logged, same practice as editor evidence capture)
                _sys.Supply[0] = 1500; _sys.Supply[1] = 1500;
                L("TEST_SUPPLY_INJECTED blue=1500 red=1500 (test-only)");

                P1Building fob = EnsureBuilding(0, P1BaseRules.KindFob, 48f, 47f, 0);
                P1Building armor = EnsureBuilding(0, P1BaseRules.KindArmorFactory, 34.75f, 65.5f, 0);
                P1Building arty = EnsureBuilding(0, P1BaseRules.KindArtilleryFactory, 48f, 58f, 0);
                P1Building research = EnsureBuilding(0, P1BaseRules.KindResearchCenter, 25.87f, 52.86f, 0);
                Check("armor_factory_built", armor != null && armor.alive && armor.state == 2, armor == null ? "null" : (armor.displayName + " state=" + armor.state));
                Check("armor_r52_variant", armor != null && armor.modelVariant == "R5_2", "variant=" + (armor != null ? armor.modelVariant : "null"));
                string whyOld = "";
                bool oldOk = _sys.CheckPlaceFor(0, P1BaseRules.KindArmorFactory, new Vector3(40f, 0f, 64f), out whyOld);
                Check("old_capture_spot_blocked", !oldOk, "40,64 valid=" + oldOk + " reason=" + whyOld);

                yield return new WaitForSecondsRealtime(2.2f);
                yield return SampleWindow("multi_building", 10.0f);
                yield return Capture("pc_r2_03_multi_building");

                // --- real UI interaction: select squad -> command bar -> building cycle -> production panel -> queue tank
                bool c1 = Click("pc_squad_btn");
                yield return new WaitForSecondsRealtime(0.25f);
                Check("ui_select_squad", c1 && _mgr.UgUiSelectedSquad == 0, "handled=" + c1 + " selectedSquad=" + _mgr.UgUiSelectedSquad);

                bool c2 = Click("pc_cmd_4");
                yield return new WaitForSecondsRealtime(0.25f);
                L("UI_BUILDING_AFTER_CMD4 " + (_mgr.UgUiSelectedBuilding != null ? _mgr.UgUiSelectedBuilding.displayName : "none"));
                bool selectedArmor = false;
                for (int i = 0; i < 10 && !selectedArmor; i++)
                {
                    if (_mgr.UgUiSelectedBuilding != null && _mgr.UgUiSelectedBuilding.kind == P1BaseRules.KindArmorFactory) { selectedArmor = true; break; }
                    Click("pc_bld_cycle");
                    yield return new WaitForSecondsRealtime(0.25f);
                }
                Check("ui_select_armor_factory", selectedArmor, "selected=" + (_mgr.UgUiSelectedBuilding != null ? _mgr.UgUiSelectedBuilding.displayName : "none"));

                bool c3 = Click("pc_bld_build");
                yield return new WaitForSecondsRealtime(0.3f);
                Check("ui_production_panel_open", c3 && _ui.PcPanelOpen, "handled=" + c3 + " pcPanelOpen=" + _ui.PcPanelOpen);

                int supplyBefore = _sys.Supply[0];
                int tankBefore = _sys.ProducedTanks[0];
                bool c4 = Click("pc_prod_tank");
                yield return new WaitForSecondsRealtime(0.3f);
                Check("ui_queue_tank", c4 && _sys.QueueCount(0) == 1 && _sys.Supply[0] < supplyBefore, "handled=" + c4 + " queue=" + _sys.QueueCount(0) + " head=" + _sys.QueueHead(0) + " supply " + supplyBefore + "->" + _sys.Supply[0]);

                yield return new WaitForSecondsRealtime(1.6f);
                yield return SampleWindow("production", 10.0f);
                yield return Capture("pc_r2_04_production_queue");

                float t0 = Time.realtimeSinceStartup;
                while (_sys.ProducedTanks[0] <= tankBefore && Time.realtimeSinceStartup - t0 < 40f) yield return null;
                float prodElapsed = Time.realtimeSinceStartup - t0;
                Check("production_tank_rolled_out", _sys.ProducedTanks[0] > tankBefore, "producedTanks " + tankBefore + "->" + _sys.ProducedTanks[0] + " elapsed=" + F(prodElapsed) + "s queue=" + _sys.QueueCount(0));
                yield return new WaitForSecondsRealtime(0.6f);
                yield return Capture("pc_r2_05_tank_produced");

                // --- basic combat: order blue squad 0 to attack the nearest red infantry unit
                P1Unit target = null; float best = float.MaxValue; Vector3 blueC = Vector3.zero; int blueN = 0;
                for (int i = 0; i < _mgr.Units.Count; i++)
                {
                    P1Unit u = _mgr.Units[i];
                    if (u != null && u.alive && u.team == 0 && u.squadIndex == 0) { blueC += u.transform.position; blueN++; }
                }
                if (blueN > 0) blueC /= blueN;
                for (int i = 0; i < _mgr.Units.Count; i++)
                {
                    P1Unit u = _mgr.Units[i];
                    if (u == null || !u.alive || u.team != 1) continue;
                    float d = Vector3.Distance(blueC, u.transform.position);
                    if (d < best) { best = d; target = u; }
                }
                float redHpBefore = 0f;
                for (int i = 0; i < _mgr.Units.Count; i++) { P1Unit u = _mgr.Units[i]; if (u != null && u.alive && u.team == 1) redHpBefore += u.hp; }
                bool ordered = false;
                if (blueN > 0 && target != null)
                {
                    for (int i = 0; i < _mgr.Units.Count; i++)
                    {
                        P1Unit u = _mgr.Units[i];
                        if (u != null && u.alive && u.team == 0 && u.squadIndex == 0)
                        { u.IssueOrder(P1UnitMode.Attack, target.transform.position, _mgr); ordered = true; }
                    }
                }
                L("COMBAT_ORDER blueSquad0=" + blueN + " target=" + (target != null ? target.displayName : "none") + " dist=" + F(best) + " redTotalHp=" + F(redHpBefore) + " ordered=" + ordered);
                bool engaged = false; float redHpNow = redHpBefore; float t1 = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t1 < 70f)
                {
                    redHpNow = 0f; int redAlive = 0;
                    for (int i = 0; i < _mgr.Units.Count; i++) { P1Unit u = _mgr.Units[i]; if (u != null && u.team == 1 && u.alive) { redHpNow += u.hp; redAlive++; } }
                    if (redHpNow < redHpBefore - 0.5f) { engaged = true; break; }
                    yield return null;
                }
                L("COMBAT_RESULT engaged=" + engaged + " redTotalHp " + F(redHpBefore) + "->" + F(redHpNow) + " elapsed=" + F(Time.realtimeSinceStartup - t1) + "s");
                Check("basic_combat_damage_observed", engaged, "redTotalHp " + F(redHpBefore) + "->" + F(redHpNow) + " elapsed=" + F(Time.realtimeSinceStartup - t1) + "s");
                if (engaged) yield return SampleWindow("combat", 10.0f);
                if (engaged) yield return SampleWindow("sustained_combat", 20.0f);
                yield return Capture("pc_r2_06_combat");

                Finish();
            }

            private bool Click(string key)
            {
                bool ok = _ui.ClickButton(key);
                _clickLog.Add("{\"button\":\"" + key + "\",\"handled\":" + (ok ? "true" : "false") + "}");
                L("CLICK " + key + " handled=" + ok);
                if (!ok) _allOk = false;
                return ok;
            }

            private P1Building EnsureBuilding(int team, int kind, float x, float z, int yaw)
            {
                for (int i = 0; i < _sys.Buildings.Count; i++)
                {
                    P1Building b = _sys.Buildings[i];
                    if (b != null && b.alive && b.team == team && b.kind == kind && b.state == 2) return b;
                }
                string why = "";
                float[] radii = { 0f, 1.5f, 3f, 4.5f, 6f, 8f, 10f };
                for (int ri = 0; ri < radii.Length; ri++)
                {
                    float rad = radii[ri]; int n = rad <= 0f ? 1 : 24;
                    for (int a = 0; a < n; a++)
                    {
                        float ang = a * 15f * Mathf.Deg2Rad;
                        Vector3 p = new Vector3(x + Mathf.Cos(ang) * rad, 0f, z + Mathf.Sin(ang) * rad);
                        if (!_sys.CheckPlaceFor(team, kind, p, out why)) continue;
                        if (!_sys.AiPlace(team, kind, p, yaw, out why)) continue;
                        P1Building nb = null;
                        for (int i = _sys.Buildings.Count - 1; i >= 0; i--) { P1Building c = _sys.Buildings[i]; if (c != null && c.team == team && c.kind == kind) { nb = c; break; } }
                        if (nb == null) continue;
                        nb.AddProgress(100f);
                        L("PLACE " + P1BaseRules.KindKey(kind) + " at=" + F(p.x) + "," + F(p.z) + " target=" + F(x) + "," + F(z) + " ring=" + F(rad) + " state=" + nb.state);
                        return nb;
                    }
                }
                L("PLACE_FAILED " + P1BaseRules.KindKey(kind) + " why=" + why);
                return null;
            }

            private IEnumerator Capture(string name)
            {
                yield return new WaitForEndOfFrame();
                string path = Path.Combine(s_outDir, name + ".png");
                // Runtime asmdef does not surface UnityEngine.ScreenCapture in this Unity 6000.7 player build (CS0103);
                // same backbuffer capture approach as the other runtime QA hooks (GRP0_04/05/15B): ReadPixels + EncodeToPNG.
                int w = Screen.width, h = Screen.height;
                Texture2D shot = new Texture2D(w, h, TextureFormat.RGB24, false);
                shot.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                shot.Apply();
                byte[] png = shot.EncodeToPNG();
                UnityEngine.Object.Destroy(shot);
                File.WriteAllBytes(path, png);
                yield return null;
                yield return null;
                bool ok = File.Exists(path) && new FileInfo(path).Length > 5000;
                _shotsJson.Add("{\"name\":\"" + name + "\",\"exists\":" + (ok ? "true" : "false") + ",\"bytes\":" + (ok ? new FileInfo(path).Length : 0) + "}");
                L("SHOT " + name + " ok=" + ok + " bytes=" + (ok ? new FileInfo(path).Length : 0));
            }

            private IEnumerator SampleWindow(string name, float seconds)
            {
                yield return new WaitForEndOfFrame();
                int frames = 0; float t0 = Time.realtimeSinceStartup; float maxMs = 0f; float minMs = 99999f;
                double draw = 0, setPass = 0, tris = 0, main = 0; int validDraw = 0, validSetPass = 0, validTris = 0, validMain = 0;
                double gpuSum = 0, cpuSum = 0; int gpuN = 0, cpuN = 0;
                double texSum = 0; long texMin = long.MaxValue, texMax = 0; int texN = 0;
                long memAllocMax = 0, memReservedMax = 0, monoMax = 0, gfxMax = 0;
                FrameTiming[] timings = new FrameTiming[8];
                while (Time.realtimeSinceStartup - t0 < seconds)
                {
                    float dt = Time.unscaledDeltaTime;
                    float ms = dt * 1000f;
                    if (ms > maxMs) maxMs = ms;
                    if (ms < minMs && ms > 0f) minMs = ms;
                    if (_draw.Valid) { draw += _draw.LastValue; validDraw++; }
                    if (_setPass.Valid) { setPass += _setPass.LastValue; validSetPass++; }
                    if (_tris.Valid) { tris += _tris.LastValue; validTris++; }
                    if (_mainThread.Valid) { main += _mainThread.LastValue; validMain++; }
                    if (_texMem.Valid && _texMem.LastValue > 0) { texSum += _texMem.LastValue; if (_texMem.LastValue < texMin) texMin = _texMem.LastValue; if (_texMem.LastValue > texMax) texMax = _texMem.LastValue; texN++; }
                    long ma = Profiler.GetTotalAllocatedMemoryLong(); if (ma > memAllocMax) memAllocMax = ma;
                    long mr = Profiler.GetTotalReservedMemoryLong(); if (mr > memReservedMax) memReservedMax = mr;
                    long mm = Profiler.GetMonoUsedSizeLong(); if (mm > monoMax) monoMax = mm;
                    long mg = Profiler.GetAllocatedMemoryForGraphicsDriver(); if (mg > gfxMax) gfxMax = mg;
                    FrameTimingManager.CaptureFrameTimings();
                    uint n = FrameTimingManager.GetLatestTimings((uint)timings.Length, timings);
                    for (int i = 0; i < n; i++)
                    {
                        if (timings[i].gpuFrameTime > 0.0001) { gpuSum += timings[i].gpuFrameTime; gpuN++; }
                        if (timings[i].cpuFrameTime > 0.0001) { cpuSum += timings[i].cpuFrameTime; cpuN++; }
                    }
                    frames++;
                    yield return null;
                }
                float wall = Mathf.Max(0.001f, Time.realtimeSinceStartup - t0);
                float fps = frames / wall;
                float avgMs = wall / Mathf.Max(1, frames) * 1000f;
                double mainMs = validMain > 0 ? (main / validMain) * 1e-6 : -1;
                double gpuMs = gpuN > 0 ? gpuSum / gpuN : -1;
                double cpuMs = cpuN > 0 ? cpuSum / cpuN : -1;
                double texAvg = texN > 0 ? texSum / texN : -1;
                int matCount = 0; int rendCount = 0;
                var seen = new HashSet<int>();
                Renderer[] rends = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
                for (int i = 0; i < rends.Length; i++)
                {
                    Renderer r = rends[i];
                    if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                    rendCount++;
                    Material[] ms = r.sharedMaterials;
                    for (int m = 0; m < ms.Length; m++) { Material mat = ms[m]; if (mat != null && seen.Add(mat.GetHashCode())) matCount++; }
                }
                string json = "{\"scenario\":\"" + name + "\",\"frames\":" + frames + ",\"wallSec\":" + F(wall) + ",\"fps\":" + D(fps) + ",\"frameAvgMs\":" + D(avgMs) +
                              ",\"frameMaxMs\":" + D(maxMs) + ",\"frameMinMs\":" + D(minMs) +
                              ",\"mainThreadMs\":" + D(mainMs) + ",\"mainThreadSamples\":" + validMain + ",\"mainThreadSource\":\"ProfilerRecorder:Internal/Main Thread (ns->ms)\",\"cpuFrameTimeMs\":" + D(cpuMs) + ",\"cpuFrameTimeSamples\":" + cpuN + ",\"cpuFrameTimeSource\":\"FrameTimingManager.GetLatestTimings.cpuFrameTime\",\"gpuFrameTimeMs\":" + D(gpuMs) + ",\"gpuFrameTimeSamples\":" + gpuN + ",\"gpuFrameTimeSource\":\"FrameTimingManager.GetLatestTimings.gpuFrameTime\"," +
                              "\"drawCalls\":" + (validDraw > 0 ? D(draw / validDraw) : "-1") + ",\"drawCallsSamples\":" + validDraw + ",\"drawCallsSource\":\"ProfilerRecorder:Render/Draw Calls Count\"," +
                              "\"setPassCalls\":" + (validSetPass > 0 ? D(setPass / validSetPass) : "-1") + ",\"setPassCallsSamples\":" + validSetPass + ",\"setPassCallsSource\":\"ProfilerRecorder:Render/SetPass Calls Count\"," +
                              "\"triangles\":" + (validTris > 0 ? D(tris / validTris) : "-1") + ",\"trianglesSamples\":" + validTris + ",\"trianglesSource\":\"ProfilerRecorder:Render/Triangles Count\"," +
                              "\"textureMemoryBytes\":" + (texN > 0 ? D(texAvg) : "-1") + ",\"textureMemoryMinBytes\":" + (texN > 0 ? texMin : -1) + ",\"textureMemoryMaxBytes\":" + (texN > 0 ? texMax : -1) + ",\"textureMemorySamples\":" + texN + ",\"textureMemorySource\":\"ProfilerRecorder:Memory/Texture Memory\"," +
                              "\"totalAllocatedBytesMax\":" + memAllocMax + ",\"totalReservedBytesMax\":" + memReservedMax + ",\"monoUsedBytesMax\":" + monoMax + ",\"graphicsDriverAllocatedBytesMax\":" + gfxMax + ",\"memorySnapshotSource\":\"Profiler.GetTotalAllocatedMemoryLong/GetTotalReservedMemoryLong/GetMonoUsedSizeLong/GetAllocatedMemoryForGraphicsDriver (per-frame max)\",\"activeRenderers\":" + rendCount + ",\"distinctMaterials\":" + matCount +
                              ",\"screen\":\"" + Screen.width + "x" + Screen.height + "\",\"lodBias\":" + F(QualitySettings.lodBias) + "}";
                _perfJson.Add(json);
                L("PERF " + json);
            }

            private void Finish()
            {
                var sb = new StringBuilder();
                sb.AppendLine("{");
                sb.AppendLine("  \"tool\": \"GRDev01Round3Verify\",");
                sb.AppendLine("  \"developmentBuild\": " + (Debug.isDebugBuild ? "true" : "false") + ",");
                sb.AppendLine("  \"frameTimingStatsEnabled\": \"PlayerSettings.enableFrameTimingStats=true in Round3 build\",");
                sb.AppendLine("  \"unityVersion\": \"" + Application.unityVersion + "\",");
                sb.AppendLine("  \"platform\": \"" + Application.platform + "\",");
                sb.AppendLine("  \"graphicsDevice\": \"" + Esc(SystemInfo.graphicsDeviceName) + "\",");
                sb.AppendLine("  \"graphicsApi\": \"" + SystemInfo.graphicsDeviceType + "\",");
                sb.AppendLine("  \"screen\": \"" + Screen.width + "x" + Screen.height + "\",");
                sb.AppendLine("  \"quality\": \"" + QualitySettings.names[QualitySettings.GetQualityLevel()] + "\",");
                sb.AppendLine("  \"lodBias\": " + F(QualitySettings.lodBias) + ",");
                sb.AppendLine("  \"allOk\": " + (_allOk ? "true" : "false") + ",");
                sb.AppendLine("  \"checks\": [" + string.Join(",", _checksJson.ToArray()) + "],");
                sb.AppendLine("  \"clicks\": [" + string.Join(",", _clickLog.ToArray()) + "],");
                sb.AppendLine("  \"screenshots\": [" + string.Join(",", _shotsJson.ToArray()) + "],");
                sb.AppendLine("  \"perf\": [" + string.Join(",", _perfJson.ToArray()) + "]");
                sb.AppendLine("}");
                try
                {
                    File.WriteAllText(Path.Combine(s_outDir, "r3_pc_verify.json"), sb.ToString(), new UTF8Encoding(false));
                    File.WriteAllText(Path.Combine(s_outDir, "r3_pc_verify.log"), _log.ToString(), new UTF8Encoding(false));
                }
                catch (Exception e) { Debug.LogError("[GRR3-VERIFY] write failed " + e); }
                L("EXIT allOk=" + _allOk);
                Application.Quit(_allOk ? 0 : 3);
            }
        }
    }
}
#endif