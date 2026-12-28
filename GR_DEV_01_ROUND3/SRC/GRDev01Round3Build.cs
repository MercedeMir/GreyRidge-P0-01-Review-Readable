#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreyRidge.Editor.VisualProduction
{
    /// <summary>
    /// GR-DEV-01 ROUND 3 — isolated dev-worktree build entry points (Windows Development perf player + Android Release APK).
    /// Only changes PlayerSettings / EditorUserBuildSettings in memory; never calls AssetDatabase.SaveAssets().
    /// Usage:
    ///   Unity.exe -batchmode -projectPath &lt;dev&gt; -grr3build pc|android [-grr3buildOut &lt;dir&gt;] -logFile &lt;log&gt;
    /// </summary>
    public static class GRDev01Round3Build
    {
        private const string Tag = "[GRR3Build]";
        private const string WindowsDefines = "GR_CLOSEOUT_VERIFY;GR_DEV01_ROUND3_VERIFY";

        private static string Arg(string name, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == name) return args[i + 1];
            return fallback;
        }

        private static string Root() { return Directory.GetParent(Application.dataPath).FullName; }

        private static string Sha256(string path)
        {
            using (FileStream s = File.OpenRead(path))
            using (SHA256 h = SHA256.Create())
            {
                byte[] hash = h.ComputeHash(s);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static string[] EnabledScenes()
        {
            var list = new List<string>();
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
                if (s != null && s.enabled && File.Exists(Path.Combine(Root(), s.path))) list.Add(s.path);
            if (list.Count == 0) throw new InvalidOperationException("No enabled scenes in EditorBuildSettings");
            return list.ToArray();
        }

        public static void Run()
        {
            try
            {
                string what = Arg("-grr3build", "pc");
                Debug.Log(Tag + " RUN_START what=" + what + " at=" + DateTime.Now.ToString("HH:mm:ss"));
                if (what == "pc") BuildWindowsInternal();
                else if (what == "android") BuildAndroidInternal();
                else throw new ArgumentException("unknown -grr3build " + what);
            }
            catch (Exception ex)
            {
                Debug.LogError(Tag + " EXCEPTION " + ex);
                EditorApplication.Exit(1);
            }
        }

        // ------------------------------------------------------------------ Windows PC verification build
        private static void BuildWindowsInternal()
        {
            string root = Root();
            string outDir = Arg("-grr3buildOut", Path.Combine(root, "Docs", "Evidence", "GR_DEV_01_ROUND3", "build"));
            Directory.CreateDirectory(outDir);
            string buildDir = Path.Combine(root, "Builds", "Round3", "PC");
            Directory.CreateDirectory(buildDir);
            string exePath = Path.Combine(buildDir, "GreyRidgeFrontline_R3_Win64.exe");
            Debug.Log(Tag + " STEP 1 scenes_enumerated");
            string[] scenes = EnabledScenes();
            Debug.Log(Tag + " STEP 2 scenes=" + scenes.Length);

            Debug.Log(Tag + " STEP 3 settings_basic_start");
            PlayerSettings.companyName = "GreyRidge";
            PlayerSettings.productName = "灰脊战线";
            PlayerSettings.bundleVersion = "0.42";
            Debug.Log(Tag + " STEP 4 appid");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.greyridge.frontline");
            Debug.Log(Tag + " STEP 5 backend");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            Debug.Log(Tag + " STEP 6 gfx");
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
            Debug.Log(Tag + " STEP 7 window");
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.usePlayerLog = true;
            Debug.Log(Tag + " STEP 8 defines");
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Standalone, new[] { "GR_CLOSEOUT_VERIFY", "GR_DEV01_ROUND3_VERIFY" });
            PlayerSettings.enableFrameTimingStats = true;
            Debug.Log(Tag + " STEP 9 buildplayer_prepare frameTimingStats=" + PlayerSettings.enableFrameTimingStats);

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            };
            Debug.Log(Tag + " PC_BUILD_START exe=" + exePath + " scenes=" + string.Join(";", scenes) + " unity=" + Application.unityVersion +
                      " backend=Mono2x gfx=D3D11 defines=" + WindowsDefines + " options=Development");
            DateTime t0 = DateTime.UtcNow;
            BuildReport report = BuildPipeline.BuildPlayer(opts);
            BuildSummary sum = report.summary;
            double sec = (DateTime.UtcNow - t0).TotalSeconds;
            Debug.Log(Tag + " PC_BUILD_REPORT result=" + sum.result + " errors=" + sum.totalErrors + " warnings=" + sum.totalWarnings + " bytes=" + sum.totalSize + " sec=" + sec.ToString("0.0", CultureInfo.InvariantCulture));
            if (sum.result != BuildResult.Succeeded || !File.Exists(exePath))
            {
                Debug.LogError(Tag + " PC_BUILD_FAILED result=" + sum.result + " exeExists=" + File.Exists(exePath));
                EditorApplication.Exit(1);
                return;
            }
            FileInfo fi = new FileInfo(exePath);
            long totalBytes = 0; int files = 0;
            foreach (string f in Directory.GetFiles(buildDir, "*", SearchOption.AllDirectories)) { totalBytes += new FileInfo(f).Length; files++; }
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"target\": \"StandaloneWindows64\",");
            sb.AppendLine("  \"unityVersion\": \"" + Application.unityVersion + "\",");
            sb.AppendLine("  \"builtAtUtc\": \"" + DateTime.UtcNow.ToString("o") + "\",");
            sb.AppendLine("  \"buildOptions\": \"Development\",");
            sb.AppendLine("  \"enableFrameTimingStats\": " + (PlayerSettings.enableFrameTimingStats ? "true" : "false") + ",");
            sb.AppendLine("  \"scriptingBackend\": \"Mono2x\",");
            sb.AppendLine("  \"graphicsApi\": \"Direct3D11\",");
            sb.AppendLine("  \"scriptingDefines\": \"" + WindowsDefines + "\",");
            sb.AppendLine("  \"scenes\": \"" + string.Join(";", scenes) + "\",");
            sb.AppendLine("  \"exe\": \"" + exePath.Replace("\\", "/") + "\",");
            sb.AppendLine("  \"exeBytes\": " + fi.Length + ",");
            sb.AppendLine("  \"exeSha256\": \"" + Sha256(exePath) + "\",");
            sb.AppendLine("  \"buildDirFiles\": " + files + ",");
            sb.AppendLine("  \"buildDirTotalBytes\": " + totalBytes + ",");
            sb.AppendLine("  \"result\": \"" + sum.result + "\",");
            sb.AppendLine("  \"totalErrors\": " + sum.totalErrors + ",");
            sb.AppendLine("  \"totalWarnings\": " + sum.totalWarnings + ",");
            sb.AppendLine("  \"buildSeconds\": " + sec.ToString("0.0", CultureInfo.InvariantCulture));
            sb.AppendLine("}");
            File.WriteAllText(Path.Combine(outDir, "pc_build_record.json"), sb.ToString(), new UTF8Encoding(false));
            File.WriteAllText(Path.Combine(buildDir, "pc_build_record.json"), sb.ToString(), new UTF8Encoding(false));
            Debug.Log(Tag + " PC_BUILD_OK bytes=" + fi.Length + " sha256=" + Sha256(exePath));
            EditorApplication.Exit(0);
        }

        // ------------------------------------------------------------------ Android Release build (ASTC)
        private static void BuildAndroidInternal()
        {
            string root = Root();
            string outDir = Arg("-grr3buildOut", Path.Combine(root, "Docs", "Evidence", "GR_DEV_01_ROUND3", "build"));
            Directory.CreateDirectory(outDir);
            string buildDir = Path.Combine(root, "Builds", "Round3", "Android");
            Directory.CreateDirectory(buildDir);
            string apkPath = Path.Combine(buildDir, "GreyRidgeFrontline_R3_v0.42-dev_arm64_release.apk");
            if (File.Exists(apkPath)) File.Delete(apkPath);
            string[] scenes = EnabledScenes();

            PlayerSettings.companyName = "GreyRidge";
            PlayerSettings.productName = "灰脊战线";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.greyridge.frontline");
            PlayerSettings.bundleVersion = "0.42";
            PlayerSettings.Android.bundleVersionCode = 42;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3, GraphicsDeviceType.Vulkan });
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)29;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
            PlayerSettings.Android.forceSDCardPermission = false;
            PlayerSettings.Android.useCustomKeystore = false;
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Android, new string[0]);
            // Force ASTC texture compression for the Android build (per-build setting; not persisted to the project by this script).
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            WriteTextureAudit(outDir);

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            Debug.Log(Tag + " ANDROID_BUILD_START apk=" + apkPath + " scenes=" + string.Join(";", scenes) + " unity=" + Application.unityVersion +
                      " backend=IL2CPP abi=ARM64 gfx=OpenGLES3,Vulkan subtarget=" + EditorUserBuildSettings.androidBuildSubtarget + " options=" + opts.options);
            DateTime t0 = DateTime.UtcNow;
            BuildReport report = BuildPipeline.BuildPlayer(opts);
            BuildSummary sum = report.summary;
            double sec = (DateTime.UtcNow - t0).TotalSeconds;
            Debug.Log(Tag + " ANDROID_BUILD_REPORT result=" + sum.result + " errors=" + sum.totalErrors + " warnings=" + sum.totalWarnings + " bytes=" + sum.totalSize + " sec=" + sec.ToString("0.0", CultureInfo.InvariantCulture));
            if (sum.result != BuildResult.Succeeded || !File.Exists(apkPath))
            {
                Debug.LogError(Tag + " ANDROID_BUILD_FAILED result=" + sum.result + " apkExists=" + File.Exists(apkPath));
                EditorApplication.Exit(1);
                return;
            }
            FileInfo fi = new FileInfo(apkPath);
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"target\": \"Android\",");
            sb.AppendLine("  \"unityVersion\": \"" + Application.unityVersion + "\",");
            sb.AppendLine("  \"builtAtUtc\": \"" + DateTime.UtcNow.ToString("o") + "\",");
            sb.AppendLine("  \"buildOptions\": \"None (Release)\",");
            sb.AppendLine("  \"scriptingBackend\": \"IL2CPP\",");
            sb.AppendLine("  \"targetArchitecture\": \"ARM64\",");
            sb.AppendLine("  \"graphicsApis\": \"OpenGLES3;Vulkan\",");
            sb.AppendLine("  \"minSdk\": 29,");
            sb.AppendLine("  \"targetSdk\": 36,");
            sb.AppendLine("  \"androidBuildSubtarget\": \"" + EditorUserBuildSettings.androidBuildSubtarget + "\",");
            sb.AppendLine("  \"signing\": \"debug keystore (useCustomKeystore=false, development QA only)\",");
            sb.AppendLine("  \"scenes\": \"" + string.Join(";", scenes) + "\",");
            sb.AppendLine("  \"apk\": \"" + apkPath.Replace("\\", "/") + "\",");
            sb.AppendLine("  \"apkBytes\": " + fi.Length + ",");
            sb.AppendLine("  \"apkSha256\": \"" + Sha256(apkPath) + "\",");
            sb.AppendLine("  \"result\": \"" + sum.result + "\",");
            sb.AppendLine("  \"totalErrors\": " + sum.totalErrors + ",");
            sb.AppendLine("  \"totalWarnings\": " + sum.totalWarnings + ",");
            sb.AppendLine("  \"buildSeconds\": " + sec.ToString("0.0", CultureInfo.InvariantCulture));
            sb.AppendLine("}");
            File.WriteAllText(Path.Combine(outDir, "android_build_record.json"), sb.ToString(), new UTF8Encoding(false));
            File.WriteAllText(Path.Combine(buildDir, "android_build_record.json"), sb.ToString(), new UTF8Encoding(false));
            Debug.Log(Tag + " ANDROID_BUILD_OK bytes=" + fi.Length + " sha256=" + Sha256(apkPath));
            EditorApplication.Exit(0);
        }

        private static void WriteTextureAudit(string outDir)
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"note\": \"Editor-side importer audit for Round3 R5.2 textures; per-texture size/channels and Android platform format settings. Actual built texture compression is additionally checked from the Android build log / APK.\",");
            sb.AppendLine("  \"textures\": [");
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/GreyRidge/Art/Textures/Buildings/R5_2/V14" });
            Array.Sort(guids, StringComparer.Ordinal);
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (imp == null || tex == null) continue;
                TextureImporterPlatformSettings and = imp.GetPlatformTextureSettings("Android");
                TextureImporterPlatformSettings pc = imp.GetPlatformTextureSettings("Standalone");
                string line = "    {\"asset\":\"" + path + "\",\"width\":" + tex.width + ",\"height\":" + tex.height +
                              ",\"sourceHasAlpha\":" + (imp.DoesSourceTextureHaveAlpha() ? "true" : "false") +
                              ",\"editorLoadedFormat\":\"" + tex.format + "\",\"importerCompression\":\"" + imp.textureCompression + "\"" +
                              ",\"maxTextureSize\":" + imp.maxTextureSize + ",\"androidOverride\":" + (and.overridden ? "true" : "false") +
                              ",\"androidFormat\":\"" + and.format + "\",\"androidMaxSize\":" + and.maxTextureSize +
                              ",\"androidCompression\":\"" + and.textureCompression + "\",\"pcOverride\":" + (pc.overridden ? "true" : "false") +
                              ",\"pcFormat\":\"" + pc.format + "\"}";
                bool last = true;
                for (int j = i + 1; j < guids.Length; j++)
                {
                    string p2 = AssetDatabase.GUIDToAssetPath(guids[j]);
                    if (AssetImporter.GetAtPath(p2) is TextureImporter && AssetDatabase.LoadAssetAtPath<Texture2D>(p2) != null) { last = false; break; }
                }
                sb.AppendLine(line + (last ? "" : ","));
            }
            sb.AppendLine("  ]");
            sb.AppendLine("}");
            File.WriteAllText(Path.Combine(outDir, "r52_texture_importer_audit.json"), sb.ToString(), new UTF8Encoding(false));
        }
    }
}
#endif