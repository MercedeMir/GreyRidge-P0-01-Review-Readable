#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace GreyRidge.Editor.VisualProduction
{
    /// <summary>
    /// GR-DEV-01-R6-ART-REWORK-02 — editor-side shader and resource-reference verification.
    /// Usage: Unity.exe -batchmode -projectPath &lt;DEV01&gt; -buildTarget StandaloneWindows64
    ///   -executeMethod GreyRidge.Editor.VisualProduction.GRDev01R6Rework02Verify.Run
    ///   -grr6rw2verifyOut &lt;json&gt; -logFile &lt;log&gt;
    /// Read-only: does not modify assets or scene files; exits 0 only when all checks pass.
    /// </summary>
    public static class GRDev01R6Rework02Verify
    {
        private const string Root = "Assets/GreyRidge/Art/Rework02";
        private const string Tag = "[R6RW2Verify]";

        private static string Arg(string name, string fallback)
        {
            string[] a = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < a.Length; i++) if (a[i] == name) return a[i + 1];
            return fallback;
        }

        private static string J(string s)
        {
            if (s == null) return "null";
            return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", " | ") + "\"";
        }

        public static void Run()
        {
            string outPath = Arg("-grr6rw2verifyOut", Path.Combine(Path.GetTempPath(), "r6rw2_verify.json"));
            var sb = new StringBuilder();
            var failures = new List<string>();
            var shaderMessages = new List<string>();
            bool ok = true;
            try
            {
                // ---- 1. Ground shader ----
                Shader ground = AssetDatabase.LoadAssetAtPath<Shader>("Assets/GreyRidge/Art/Shaders/GRGroundR2.shader");
                bool groundFound = ground != null;
                bool groundSupported = ground != null && ground.isSupported;
                int groundPasses = ground != null ? ground.passCount : 0;
                var msgs = ground != null ? ShaderUtil.GetShaderMessages(ground) : null;
                int errCount = 0, warnCount = 0;
                if (msgs != null)
                {
                    foreach (var m in msgs)
                    {
                        if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) errCount++;
                        else warnCount++;
                        shaderMessages.Add((m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error ? "ERROR: " : "WARN: ") + m.message + " (" + m.file + ":" + m.line + ")");
                    }
                }
                string[] requiredProps = {
                    "_BaseColor", "_Albedo", "_NormalMap", "_ARM", "_Control",
                    "_DetailGrass", "_DetailGrassN", "_DetailGravel", "_DetailGravelN",
                    "_DetailMud", "_DetailMudN", "_DetailLitter", "_DetailLitterN",
                    "_WorldRect", "_DetailTiles", "_MeanGrass", "_MeanGravel", "_MeanMud", "_MeanLitter",
                    "_DetailStrength", "_NormalStrength", "_DetailNormalStrength", "_DetailFade", "_AmbientScale"
                };
                var missingProps = new List<string>();
                if (ground != null)
                {
                    foreach (string p in requiredProps) if (ground.FindPropertyIndex(p) < 0) missingProps.Add(p);
                }
                bool shaderOk = groundFound && groundSupported && groundPasses > 0 && errCount == 0 && missingProps.Count == 0;
                if (!shaderOk) failures.Add("GroundR2ShaderCheck");

                // URP default lit shader (used by scan PBR materials)
                Shader lit = Shader.Find("Universal Render Pipeline/Lit");
                bool litFound = lit != null && lit.isSupported;
                int litErrors = 0;
                if (lit != null)
                {
                    var lm = ShaderUtil.GetShaderMessages(lit);
                    if (lm != null) foreach (var m in lm) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) litErrors++;
                }
                if (!litFound || litErrors > 0) { failures.Add("URPLitShaderCheck"); shaderOk = false; }

                // ---- 2. Model FBX resource references ----
                string modelsDir = Root + "/Models";
                var fbxList = new List<string>();
                if (Directory.Exists(modelsDir))
                {
                    foreach (string f in Directory.GetFiles(modelsDir, "*.fbx"))
                    {
                        string ap = f.Replace('\\', '/');
                        fbxList.Add(ap);
                    }
                }
                fbxList.Sort(StringComparer.Ordinal);
                var modelRows = new List<string>();
                int modelsOk = 0, modelMissingMesh = 0, modelNullMaterial = 0, modelRendererCount = 0;
                long modelTris = 0;
                foreach (string ap in fbxList)
                {
                    UnityEngine.Object[] objs = AssetDatabase.LoadAllAssetsAtPath(ap);
                    int meshes = 0, renderers = 0, nullMats = 0;
                    long tris = 0;
                    foreach (UnityEngine.Object o in objs)
                    {
                        Mesh mesh = o as Mesh;
                        if (mesh != null)
                        {
                            meshes++;
                            tris += (long)mesh.triangles.Length / 3L;
                        }
                        Renderer r = o as Renderer;
                        if (r != null)
                        {
                            renderers++;
                            Material[] sm = r.sharedMaterials;
                            if (sm == null || sm.Length == 0) nullMats++;
                            else foreach (Material m in sm) if (m == null) nullMats++;
                        }
                    }
                    if (meshes == 0) modelMissingMesh++;
                    if (nullMats > 0) modelNullMaterial++;
                    if (meshes > 0) modelsOk++;
                    modelRendererCount += renderers;
                    modelTris += tris;
                    modelRows.Add("{\"asset\": " + J(ap) + ", \"meshes\": " + meshes + ", \"renderers\": " + renderers + ", \"triangles\": " + tris + ", \"nullMaterialRefs\": " + nullMats + "}");
                }
                if (fbxList.Count == 0 || modelMissingMesh > 0) failures.Add("ModelMeshReferenceCheck");

                // ---- 3. Texture resources ----
                int texOk = 0, texBad = 0, texTotal = 0;
                var badTex = new List<string>();
                foreach (string sub in new[] { "/Textures", "/Ground" })
                {
                    string dir = Root + sub;
                    if (!Directory.Exists(dir)) continue;
                    foreach (string f in Directory.GetFiles(dir))
                    {
                        string ext = Path.GetExtension(f).ToLowerInvariant();
                        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png") continue;
                        texTotal++;
                        string ap = f.Replace('\\', '/');
                        Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(ap);
                        if (t != null && t.width > 0 && t.height > 0) texOk++;
                        else { texBad++; badTex.Add(ap); }
                    }
                }
                if (texTotal == 0 || texBad > 0) failures.Add("TextureReferenceCheck");

                // ---- 4. Scripts / runtime entry points ----
                // P1GoldSampleR2HouseRuin is a partial class of P1GoldSampleR2, so compile-time typeof covers both files.
                Type tGold = typeof(GreyRidge.P1.P1GoldSampleR2);
                bool housePartialFile = File.Exists("Assets/_Project/Scripts/Runtime/P1/P1GoldSampleR2HouseRuin.cs");
                Type tData = typeof(GreyRidge.P1.P1GoldSampleR2Data);
                bool scriptsOk = tGold != null && tData != null && housePartialFile
                    && tGold.GetMethod("Build", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static) != null
                    && tGold.GetMethod("HeightAt", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static) != null;
                if (!scriptsOk) failures.Add("RuntimeScriptReferenceCheck");

                // ---- 5. Enabled build scene ----
                bool sceneEnabled = false;
                foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
                    if (s != null && s.enabled && s.path == "Assets/_Project/Scenes/01_GreyboxBattle.unity") sceneEnabled = true;
                if (!sceneEnabled) failures.Add("BuildSceneCheck");

                ok = failures.Count == 0;

                sb.Append("{\n");
                sb.Append("  \"task\": \"GR-DEV-01-R6-ART-REWORK-02\",\n");
                sb.Append("  \"check\": \"Editor shader and resource-reference verification\",\n");
                sb.Append("  \"generatedAtUtc\": " + J(DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture)) + ",\n");
                sb.Append("  \"unityVersion\": " + J(Application.unityVersion) + ",\n");
                sb.Append("  \"buildTarget\": \"StandaloneWindows64\",\n");
                sb.Append("  \"readOnlyCheck\": true,\n");
                sb.Append("  \"passed\": " + (ok ? "true" : "false") + ",\n");
                sb.Append("  \"failures\": [" + (failures.Count == 0 ? "" : J(string.Join(",", failures.ToArray()))) + "],\n");
                sb.Append("  \"groundShader\": {\"assetPath\": \"Assets/GreyRidge/Art/Shaders/GRGroundR2.shader\", \"found\": " + (groundFound ? "true" : "false") + ", \"name\": " + J(groundFound ? ground.name : null) + ", \"isSupported\": " + (groundSupported ? "true" : "false") + ", \"passCount\": " + groundPasses + ", \"errorCount\": " + errCount + ", \"warningCount\": " + warnCount + ", \"requiredPropertyCount\": " + requiredProps.Length + ", \"missingProperties\": [" + (missingProps.Count == 0 ? "" : J(string.Join(",", missingProps.ToArray()))) + "], \"messages\": [" + (shaderMessages.Count == 0 ? "" : J(string.Join("; ", shaderMessages.ToArray()))) + "]} ,\n");
                sb.Append("  \"urpLitShader\": {\"found\": " + (litFound ? "true" : "false") + ", \"errorCount\": " + litErrors + "},\n");
                sb.Append("  \"models\": {\"dir\": \"Assets/GreyRidge/Art/Rework02/Models\", \"fbxCount\": " + fbxList.Count + ", \"modelsWithMesh\": " + modelsOk + ", \"modelsMissingMesh\": " + modelMissingMesh + ", \"modelsWithNullMaterialRefs\": " + modelNullMaterial + ", \"rendererCount\": " + modelRendererCount + ", \"totalTriangles\": " + modelTris + ", \"rows\": [" + string.Join(", ", modelRows.ToArray()) + "]},\n");
                sb.Append("  \"textures\": {\"checked\": " + texTotal + ", \"loadedNonEmpty\": " + texOk + ", \"bad\": " + texBad + ", \"badPaths\": " + (badTex.Count == 0 ? "[]" : "[" + J(string.Join("\", \"", badTex.ToArray())) + "]") + "},\n");
                sb.Append("  \"runtimeScripts\": {\"P1GoldSampleR2\": " + (tGold != null ? "true" : "false") + ", \"P1GoldSampleR2HouseRuinPartialFile\": " + (housePartialFile ? "true" : "false") + ", \"P1GoldSampleR2Data\": " + (tData != null ? "true" : "false") + ", \"BuildEntryPresent\": " + (tGold != null && tGold.GetMethod("Build", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static) != null ? "true" : "false") + "},\n");
                sb.Append("  \"buildSceneEnabled\": " + (sceneEnabled ? "true" : "false") + "\n");
                sb.Append("}\n");
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPath)));
                File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
                Debug.Log(Tag + " DONE passed=" + ok + " fbx=" + fbxList.Count + " tex=" + texOk + "/" + texTotal + " failures=" + string.Join(",", failures.ToArray()));
                EditorApplication.Exit(ok ? 0 : 1);
            }
            catch (Exception e)
            {
                Debug.LogError(Tag + " EXCEPTION " + e);
                EditorApplication.Exit(1);
            }
        }
    }
}
#endif