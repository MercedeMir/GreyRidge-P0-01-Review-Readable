using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreyRidge.Editor
{
    /// <summary>
    /// GR-P0-05 validation-only build entry points.
    /// Writes artifacts ONLY under E:\Game_AI_Agent\GreyRidge\P0_05_EVIDENCE\builds\...,
    /// changes PlayerSettings in memory only (never SaveAssets / never touches scenes, RPAssets or signing files),
    /// refuses to overwrite non-empty attempt dir. Standalone verification build compiles GR_P0_05_VERIFY
    /// (inert without -grvP005VerifyOut).
    /// </summary>
    public static class GreyRidgeP005Build
    {
        private const string EvidenceBuildsRoot = @"E:\Game_AI_Agent\GreyRidge\P0_05_EVIDENCE\builds";

        [Serializable]
        private sealed class BuildRecord
        {
            public string task = "GR-P0-05";
            public string attempt;
            public string builtAtUtc;
            public string unityVersion;
            public string target;
            public string outputPath;
            public long bytes;
            public string sha256;
            public long totalSize;
            public string result;
            public int totalErrors;
            public int totalWarnings;
            public string totalTime;
            public string scenes;
            public string scriptingBackend;
            public string graphicsApis;
            public string configuration;
            public string bundleVersion;
            public string applicationIdentifier;
            public int versionCode;
            public string gitHead;
        }

        public static void BuildPcDevelopment()
        {
            try { BuildPcDevelopmentInternal(); }
            catch (Exception ex)
            {
                Debug.LogError("[GRP005] PC_BUILD_EXCEPTION " + ex);
                try
                {
                    string dir = Path.Combine(EvidenceBuildsRoot, "PC", GetArg("-grp005Attempt", "attempt1"));
                    Directory.CreateDirectory(dir);
                    File.WriteAllText(Path.Combine(dir, "pc-build-exception.txt"), ex.ToString(), new UTF8Encoding(false));
                }
                catch { }
                EditorApplication.Exit(1);
            }
        }

        private static string ProjectRoot() { return Directory.GetParent(Application.dataPath).FullName; }

        private static string GetArg(string name, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
            return fallback;
        }

        private static string Sha256(string path)
        {
            using (FileStream stream = File.OpenRead(path))
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(stream);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static string[] EnabledScenes(string root)
        {
            var enabled = new List<string>();
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
                if (s != null && s.enabled && File.Exists(Path.Combine(root, s.path))) enabled.Add(s.path);
            if (enabled.Count == 0) throw new InvalidOperationException("No enabled scenes in EditorBuildSettings");
            return enabled.ToArray();
        }

        private static void PrepareEmptyAttemptDir(string dir)
        {
            if (Directory.Exists(dir) && Directory.GetFileSystemEntries(dir).Length > 0)
                throw new InvalidOperationException("Attempt output directory already contains files (refusing to overwrite prior attempt): " + dir);
            Directory.CreateDirectory(dir);
        }

        private static void BuildPcDevelopmentInternal()
        {
            string root = ProjectRoot();
            string attempt = GetArg("-grp005Attempt", "attempt1");
            string outDir = Path.Combine(EvidenceBuildsRoot, "PC", attempt);
            PrepareEmptyAttemptDir(outDir);
            string exePath = Path.Combine(outDir, "GreyRidgeFrontline_P0_05_Win64.exe");
            string[] scenes = EnabledScenes(root);
            string scenesJoined = string.Join(";", scenes);

            // GR-P0-05 修复：Unity 6000.7 在退出时会把 PlayerSettings 改动写回 ProjectSettings.asset。
            // 构建期间修改的字段在 finally 中全部恢复为进入时值，避免污染受保护文件（P0-05 PlayMode attempt1 失败根因）。
            string ovCompany = PlayerSettings.companyName;
            string ovProduct = PlayerSettings.productName;
            string ovBundle = PlayerSettings.bundleVersion;
            string ovAppId = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Standalone);
            bool ovRunBg = PlayerSettings.runInBackground;
            bool ovResizable = PlayerSettings.resizableWindow;
            FullScreenMode ovFull = PlayerSettings.fullScreenMode;
            int ovW = PlayerSettings.defaultScreenWidth, ovH = PlayerSettings.defaultScreenHeight;
            string ovDefines = PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Standalone);
            ScriptingImplementation ovBackend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone);
            GraphicsDeviceType[] ovApis = PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64);
            try
            {
            PlayerSettings.companyName = "GreyRidge";
            PlayerSettings.productName = "灰脊战线";
            PlayerSettings.bundleVersion = "0.44-p0-05-pc-verify";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.greyridge.frontline");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.usePlayerLog = true;
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Standalone, new string[] { "GR_P0_05_VERIFY" });

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            };

            Debug.Log("[GRP005] PC_BUILD_START attempt=" + attempt + " exe=" + exePath + " scenes=" + scenesJoined +
                      " unity=" + Application.unityVersion + " backend=Mono2x gfx=D3D11 configuration=Development defines=GR_P0_05_VERIFY");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Debug.Log("[GRP005] PC_BUILD_REPORT result=" + summary.result + " errors=" + summary.totalErrors +
                      " warnings=" + summary.totalWarnings + " time=" + summary.totalTime + " bytes=" + summary.totalSize);
            if (summary.result != BuildResult.Succeeded || !File.Exists(exePath))
            {
                Debug.LogError("[GRP005] PC_BUILD_FAILED result=" + summary.result + " exeExists=" + File.Exists(exePath));
                EditorApplication.Exit(1);
                return;
            }
            FileInfo fi = new FileInfo(exePath);
            BuildRecord rec = new BuildRecord
            {
                attempt = attempt,
                builtAtUtc = DateTime.UtcNow.ToString("o"),
                unityVersion = Application.unityVersion,
                target = "StandaloneWindows64",
                outputPath = exePath,
                bytes = fi.Length,
                sha256 = Sha256(exePath),
                totalSize = (long)summary.totalSize,
                result = summary.result.ToString(),
                totalErrors = summary.totalErrors,
                totalWarnings = summary.totalWarnings,
                totalTime = summary.totalTime.ToString(),
                scenes = scenesJoined,
                scriptingBackend = "Mono2x",
                graphicsApis = "Direct3D11",
                configuration = "Development; defines=GR_P0_05_VERIFY (Standalone only, in-memory); verification-only hook inert without -grvP005VerifyOut",
                bundleVersion = "0.44-p0-05-pc-verify",
                applicationIdentifier = "com.greyridge.frontline",
                gitHead = TryGitHead(root)
            };
            File.WriteAllText(Path.Combine(outDir, "pc-build-record.json"), JsonUtility.ToJson(rec, true), new UTF8Encoding(false));
            Debug.Log("[GRP005] PC_BUILD_OK exe=" + exePath + " bytes=" + fi.Length + " sha256=" + rec.sha256);
            }
            finally
            {
                PlayerSettings.companyName = ovCompany;
                PlayerSettings.productName = ovProduct;
                PlayerSettings.bundleVersion = ovBundle;
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, ovAppId);
                PlayerSettings.runInBackground = ovRunBg;
                PlayerSettings.resizableWindow = ovResizable;
                PlayerSettings.fullScreenMode = ovFull;
                PlayerSettings.defaultScreenWidth = ovW;
                PlayerSettings.defaultScreenHeight = ovH;
                PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Standalone, ovDefines);
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ovBackend);
                if (ovApis != null && ovApis.Length > 0) PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, ovApis);
            }
        }

        private static string TryGitHead(string root)
        {
            try
            {
                string headFile = Path.Combine(root, ".git", "HEAD");
                if (!File.Exists(headFile)) return "none";
                string head = File.ReadAllText(headFile).Trim();
                if (!head.StartsWith("ref:")) return head;
                string refPath = head.Substring(4).Trim().Replace('/', Path.DirectorySeparatorChar);
                string refFile = Path.Combine(root, ".git", refPath);
                return File.Exists(refFile) ? File.ReadAllText(refFile).Trim() : "none";
            }
            catch { return "unknown"; }
        }
    }
}