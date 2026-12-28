#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreyRidge.Editor.VisualProduction
{
    /// <summary>
    /// GR-DEV-01 ROUND 3 R5.2 V14 ArmorFactory asset setup (independent from R5/R5.1; never overwrites prior assets):
    ///  - texture import settings (PC BC7 RGBA / Android ASTC RGBA-4x4)
    ///  - R5/V14 PBR materials (URP/Lit; R=Metallic, G=AO, A=Smoothness, B=1.0, Smoothness=1-Roughness)
    ///  - ArmorFactory_R5_2 prefab with LODGroup + BoxCollider (R5.2 LOD thresholds 0.14/0.065/0.01 (read back from LODGroup, no hard-coded report value))
    ///  - setup_verification.json with real imported formats / material properties / channel consistency
    /// Usage: Unity.exe -batchmode -projectPath &lt;dev&gt; -executeMethod GreyRidge.Editor.VisualProduction.GRDev01V14R52Setup.SetupFromCLI -quit -logFile &lt;log&gt;
    /// </summary>
    public static class GRDev01V14R52Setup
    {
        private const string TexDir = "Assets/GreyRidge/Art/Textures/Buildings/R5_2/V14";
        private const string FbxDir = "Assets/GreyRidge/Art/Resources/P1Buildings/R5_2";
        private const string MatDir = "Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R5_2/V14";
        private const string PrefabPath = "Assets/GreyRidge/Art/Resources/P1Buildings/R5_2/ArmorFactory_R5_2.prefab";
        private const string ReportPath = "Docs/Evidence/GR_DEV_01_ROUND3/V14_R5_2/setup_verification.json";
        private const string Tag = "[GRDev01R52Setup]";
        private static readonly List<string> logLines = new List<string>();

        private static void L(string s)
        {
            Debug.Log(Tag + " " + s);
            logLines.Add(s);
        }

        private static Texture2D LoadTex(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + name + ".png");
        }

        private static void EnsureFolder(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            path = path.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string leaf = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        private static int SourceMax(string file)
        {
            string prefix = file.Contains("M_BldBody") ? "M_BldBody" :
                            file.Contains("M_BldRoof") ? "M_BldRoof" :
                            file.Contains("M_BldConcrete") ? "M_BldConcrete" :
                            file.Contains("M_BldGalv") ? "M_BldGalv" :
                            file.Contains("M_BldStripe") ? "M_BldStripe" : "";
            return (prefix == "M_BldBody") ? 2048 : (prefix == "M_BldRoof" || prefix == "M_BldConcrete" || prefix == "M_BldGalv") ? 1024 : 512;
        }

        private static int AndroidMax(string file)
        {
            if (file.Contains("M_BldBody")) return 1024;
            if (file.Contains("M_BldRoof") || file.Contains("M_BldConcrete") || file.Contains("M_BldMetal") || file.Contains("M_BldGalv")) return 512;
            return 256;
        }

        [MenuItem("GreyRidge/GR-DEV-01 Round3/Setup V14 R5.2 Assets")]
        public static void SetupFromCLI()
        {
            try
            {
                DoSetup();
            }
            catch (Exception e)
            {
                L("FATAL " + e);
                Debug.LogException(e);
                EditorApplication.Exit(3);
            }
        }

        private static void DoSetup()
        {
            L("START " + DateTime.UtcNow.ToString("o") + " unity=" + Application.unityVersion + " activeTarget=" + EditorUserBuildSettings.activeBuildTarget);
            AssetDatabase.Refresh();

            // ---------- 1. textures ----------
            string[] files = Directory.GetFiles(TexDir, "*.png").OrderBy(x => x).ToArray();
            var texReports = new List<string>();
            foreach (string f in files)
            {
                string file = Path.GetFileName(f);
                string assetPath = TexDir + "/" + file;
                var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (imp == null) { L("TEX_IMPORT_MISSING " + assetPath); continue; }
                bool isNormal = file.EndsWith("_Normal.png", StringComparison.Ordinal);
                bool isMask = file.EndsWith("_Mask.png", StringComparison.Ordinal);
                bool isBase = file.EndsWith("_Base.png", StringComparison.Ordinal);
                imp.textureType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                imp.sRGBTexture = isBase;
                imp.alphaSource = TextureImporterAlphaSource.FromInput;
                imp.alphaIsTransparency = false;
                imp.mipmapEnabled = true;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.filterMode = FilterMode.Trilinear;
                imp.anisoLevel = 8;
                imp.isReadable = false;
                imp.textureCompression = TextureImporterCompression.Compressed;
                imp.maxTextureSize = SourceMax(file);
                imp.npotScale = TextureImporterNPOTScale.None;

                var pc = new TextureImporterPlatformSettings();
                pc.name = "Standalone"; pc.overridden = true; pc.maxTextureSize = SourceMax(file);
                pc.format = TextureImporterFormat.BC7; pc.compressionQuality = 50;
                pc.textureCompression = TextureImporterCompression.Compressed;
                imp.SetPlatformTextureSettings(pc);

                var and = new TextureImporterPlatformSettings();
                and.name = "Android"; and.overridden = true; and.maxTextureSize = AndroidMax(file);
                and.format = TextureImporterFormat.ASTC_4x4; and.compressionQuality = 50;
                and.textureCompression = TextureImporterCompression.Compressed;
                imp.SetPlatformTextureSettings(and);

                bool skipTexImport = Array.IndexOf(Environment.GetCommandLineArgs(), "-grr51skipTexImport") >= 0;
                if (!skipTexImport)
                {
                    imp.SaveAndReimport();
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                }
                var t = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                string info = string.Format("TEX {0} type={1} sRGB={2} loadedFormat={3} size={4}x{5} standalone={6}/{7} android={8}/{9} aniso={10}",
                    file, imp.textureType, imp.sRGBTexture, t != null ? t.format.ToString() : "NULL", t != null ? t.width : 0, t != null ? t.height : 0,
                    pc.format, pc.maxTextureSize, and.format, and.maxTextureSize, imp.anisoLevel);
                L(info);
                texReports.Add(info);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // ---------- 2. materials ----------
            EnsureFolder("Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R5_2");
            EnsureFolder(MatDir);
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) throw new Exception("URP Lit shader not found");
            L("SHADER " + lit.name + " guid=" + AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(lit)));

            var defs = new (string mat, string baseName, string normalName, string maskName, float normalScale)[]
            {
                ("M_BldBody_Blue", "M_BldBody_Blue_Base", "M_BldBody_Normal", "M_BldBody_Mask", 1.00f),
                ("M_BldBody_Red", "M_BldBody_Red_Base", "M_BldBody_Normal", "M_BldBody_Mask", 1.00f),
                ("M_BldRoof_Blue", "M_BldRoof_Blue_Base", "M_BldRoof_Normal", "M_BldRoof_Mask", 1.05f),
                ("M_BldRoof_Red", "M_BldRoof_Red_Base", "M_BldRoof_Normal", "M_BldRoof_Mask", 1.05f),
                ("M_BldStripe_Blue", "M_BldStripe_Blue_Base", "M_BldStripe_Normal", "M_BldStripe_Mask", 1.0f),
                ("M_BldStripe_Red", "M_BldStripe_Red_Base", "M_BldStripe_Normal", "M_BldStripe_Mask", 1.0f),
                ("M_BldConcrete", "M_BldConcrete_Base", "M_BldConcrete_Normal", "M_BldConcrete_Mask", 1.15f),
                ("M_BldConcrete_Red", "M_BldConcrete_Red_Base", "M_BldConcrete_Normal", "M_BldConcrete_Mask", 1.15f),
                ("M_BldMetal", "M_BldMetal_Base", "M_BldMetal_Normal", "M_BldMetal_Mask", 0.95f),
                ("M_BldGalv", "M_BldGalv_Base", "M_BldGalv_Normal", "M_BldGalv_Mask", 0.85f),
                ("M_BldDark", "M_BldDark_Base", "M_BldDark_Normal", "M_BldDark_Mask", 1.0f),
                ("M_BldWood", "M_BldWood_Base", "M_BldWood_Normal", "M_BldWood_Mask", 1.0f),
                ("M_BldCanvas", "M_BldCanvas_Base", "M_BldCanvas_Normal", "M_BldCanvas_Mask", 1.0f),
                ("M_BldGlass", "M_BldGlass_Base", "M_BldGlass_Normal", "M_BldGlass_Mask", 0.5f),
            };
            var matReport = new List<string>();
            foreach (var d in defs)
            {
                Texture2D bt = LoadTex(d.baseName), nt = LoadTex(d.normalName), mt = LoadTex(d.maskName);
                if (bt == null || nt == null || mt == null) throw new Exception("Missing texture for " + d.mat + " base=" + (bt != null) + " normal=" + (nt != null) + " mask=" + (mt != null));
                string mp = MatDir + "/" + d.mat + ".mat";
                Material m = AssetDatabase.LoadAssetAtPath<Material>(mp);
                if (m == null) { m = new Material(lit); AssetDatabase.CreateAsset(m, mp); }
                m.shader = lit;
                m.SetTexture("_BaseMap", bt); m.SetTexture("_MainTex", bt);
                m.SetColor("_BaseColor", Color.white);
                m.SetTexture("_BumpMap", nt); m.SetFloat("_BumpScale", d.normalScale);
                m.SetTexture("_MetallicGlossMap", mt); m.SetFloat("_Metallic", 1.0f);
                m.SetTexture("_OcclusionMap", mt); m.SetFloat("_OcclusionStrength", 1.0f);
                m.SetFloat("_Smoothness", 1.0f);
                m.SetFloat("_Glossiness", 1.0f);
                m.SetFloat("_GlossMapScale", 1.0f);
                m.SetFloat("_SmoothnessTextureChannel", 0.0f);
                m.SetFloat("_WorkflowMode", 1.0f);
                m.SetFloat("_Surface", 0.0f);
                m.SetFloat("_Cull", 2.0f);
                m.SetFloat("_ReceiveShadows", 1.0f);
                m.SetFloat("_EnvironmentReflections", 1.0f);
                m.EnableKeyword("_METALLICSPECGLOSSMAP");
                m.EnableKeyword("_NORMALMAP");
                m.EnableKeyword("_OCCLUSIONMAP");
                m.enableInstancing = true;
                EditorUtility.SetDirty(m);
                string mi = string.Format("MAT {0} shader={1} base={2} normal={3} mask={4} _Metallic={5} _Smoothness={6} _SmoothnessTextureChannel={7} _GlossMapScale={8} keywords={9}",
                    d.mat, m.shader.name, bt.name, nt.name, mt.name,
                    m.GetFloat("_Metallic"), m.GetFloat("_Smoothness"), m.GetFloat("_SmoothnessTextureChannel"), m.GetFloat("_GlossMapScale"),
                    string.Join("|", m.shaderKeywords));
                L(mi);
                matReport.Add(mi);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // ---------- 3. prefab ----------
            string[] fbx = { FbxDir + "/ArmorFactory_R5_2_LOD0.fbx", FbxDir + "/ArmorFactory_R5_2_LOD1.fbx", FbxDir + "/ArmorFactory_R5_2_LOD2.fbx" };
            foreach (string p in fbx) AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
            GameObject s0 = AssetDatabase.LoadAssetAtPath<GameObject>(fbx[0]);
            GameObject s1 = AssetDatabase.LoadAssetAtPath<GameObject>(fbx[1]);
            GameObject s2 = AssetDatabase.LoadAssetAtPath<GameObject>(fbx[2]);
            if (s0 == null || s1 == null || s2 == null) throw new Exception("LOD FBX not imported");
            L("FBXROOT LOD0 rot=" + s0.transform.localRotation.eulerAngles.ToString("F2") + " scale=" + s0.transform.localScale.ToString("F3") + " childCount=" + s0.transform.childCount);
            L("FBXROOT LOD1 rot=" + s1.transform.localRotation.eulerAngles.ToString("F2") + " scale=" + s1.transform.localScale.ToString("F3") + " childCount=" + s1.transform.childCount);
            L("FBXROOT LOD2 rot=" + s2.transform.localRotation.eulerAngles.ToString("F2") + " scale=" + s2.transform.localScale.ToString("F3") + " childCount=" + s2.transform.childCount);

            Quaternion rootRot = s0.transform.localRotation;
            GameObject root = new GameObject("ArmorFactory_R5_2");
            root.transform.localRotation = rootRot;
            root.transform.localScale = Vector3.one;
            root.transform.localPosition = Vector3.zero;
            var lodRenderers = new List<Renderer[]>();
            Bounds localBounds = new Bounds(); bool hasBounds = false;
            GameObject[] srcs = { s0, s1, s2 };
            for (int i = 0; i < 3; i++)
            {
                GameObject l = UnityEngine.Object.Instantiate(srcs[i]);
                l.name = "LOD" + i;
                l.transform.SetParent(root.transform, false);
                l.transform.localPosition = Vector3.zero;
                l.transform.localRotation = Quaternion.identity;
                l.transform.localScale = srcs[i].transform.localScale;
                Renderer[] rrs = l.GetComponentsInChildren<Renderer>(true);
                lodRenderers.Add(rrs);
                foreach (Renderer r in rrs)
                {
                    string[] mnames = r.sharedMaterials.Select(x => x != null ? x.name : "NULL").ToArray();
                    L("PREFAB_LOD" + i + " renderer=" + r.name + " tris=" + (r is MeshRenderer && ((MeshRenderer)r).GetComponent<MeshFilter>() != null ? ((MeshRenderer)r).GetComponent<MeshFilter>().sharedMesh.triangles.Length / 3 : 0) + " mats=" + string.Join("|", mnames));
                    if (i == 0 && r is MeshRenderer && ((MeshRenderer)r).GetComponent<MeshFilter>() != null)
                    {
                        Mesh mesh = ((MeshRenderer)r).GetComponent<MeshFilter>().sharedMesh;
                        Bounds mb = mesh.bounds;
                        if (!hasBounds) { localBounds = mb; hasBounds = true; } else localBounds.Encapsulate(mb);
                    }
                }
            }
            // root-local BoxCollider (root local space equals FBX mesh space because child localRotation is identity)
            BoxCollider bc = root.AddComponent<BoxCollider>();
            bc.center = localBounds.center; bc.size = localBounds.size;
            L("COLLIDER center=" + bc.center.ToString("F3") + " size=" + bc.size.ToString("F3") + " (root-local FBX axes)");
            LODGroup lg = root.AddComponent<LODGroup>();
            lg.fadeMode = LODFadeMode.None;
            lg.animateCrossFading = false;
            var lods = new LOD[3];
            // R5.2: same tuned thresholds as R5.1 so standard RTS (ortho 16) resolves LOD0, far ortho >= 32 resolves LOD1, extreme far (<3% projected height) resolves LOD2.
            // GR-DEV-01 ROUND 3 LOD tuning (evidence: out/unity_lab_r51/render_metadata.json):
            // Unity scales LOD screen-relative height by QualitySettings.lodBias (PC=2.0, Mobile=1.0).
            // Using projected geometric relH: standard RTS ortho32 = 0.204 (PC eff 0.408 -> LOD0);
            // far ortho64 = 0.058 (PC eff 0.117 -> LOD1); vfar ortho130 = 0.029 (PC eff 0.057 -> LOD2).
            lods[0] = new LOD(0.14f, lodRenderers[0]);
            lods[1] = new LOD(0.065f, lodRenderers[1]);
            lods[2] = new LOD(0.01f, lodRenderers[2]);
            lg.SetLODs(lods);
            lg.RecalculateBounds();
            Vector3 colliderSize = bc.size;
            Vector3 colliderCenter = bc.center;
            string lodThresholds = string.Join("/", lg.GetLODs().Select(x => x.screenRelativeTransitionHeight.ToString("0.###", CultureInfo.InvariantCulture)).ToArray());
            string realLodsJson = "[" + string.Join(", ", lg.GetLODs().Select(x => x.screenRelativeTransitionHeight.ToString("0.###", CultureInfo.InvariantCulture)).ToArray()) + "]";

            EnsureFolder("Assets/GreyRidge/Art/Resources/P1Buildings/R5_2");
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            if (saved == null) throw new Exception("Prefab save failed");
            L("PREFAB " + PrefabPath + " lods=3 thresholds=" + lodThresholds + " collider=" + colliderSize.ToString("F3"));

            // world bounds test of prefab at identity (prefab root carries FBX axis rotation)
            GameObject probe = (GameObject)PrefabUtility.InstantiatePrefab(saved);
            probe.transform.position = Vector3.zero; probe.transform.rotation = rootRot; probe.transform.localScale = Vector3.one;
            Renderer[] prs = probe.GetComponentsInChildren<Renderer>(true);
            Bounds wb = new Bounds(); bool hb = false;
            foreach (Renderer r in prs) { if (!hb) { wb = r.bounds; hb = true; } else wb.Encapsulate(r.bounds); }
            L("PREFAB_WORLDBOUNDS min=" + wb.min.ToString("F3") + " max=" + wb.max.ToString("F3") + " size=" + wb.size.ToString("F3"));
            var lodgProbe = probe.GetComponent<LODGroup>();
            L("PREFAB_LODGROUP lods=" + (lodgProbe != null ? lodgProbe.GetLODs().Length : -1));
            UnityEngine.Object.DestroyImmediate(probe);

            // ---------- 4. channel consistency (PC BC7 imported vs source PNG) ----------
            var chan = new List<string>();
            string[] masks = { "M_BldBody_Mask", "M_BldRoof_Mask", "M_BldStripe_Mask", "M_BldConcrete_Mask", "M_BldMetal_Mask", "M_BldGalv_Mask", "M_BldDark_Mask", "M_BldWood_Mask", "M_BldCanvas_Mask", "M_BldGlass_Mask" };
            foreach (string mn in masks)
            {
                string p = TexDir + "/" + mn + ".png";
                Texture2D imported = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                byte[] raw = File.ReadAllBytes(p);
                var src = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
                if (!ImageConversion.LoadImage(src, raw, false)) { L("CHK_SRC_DECODE_FAIL " + mn); continue; }
                // Read imported via GPU blit (works for non-readable compressed textures)
                float[][] a = SampleChannels(src);
                float[][] b = SampleChannels(imported);
                UnityEngine.Object.DestroyImmediate(src);
                double[] corr = new double[4], mae = new double[4];
                for (int ch = 0; ch < 4; ch++) { corr[ch] = Pearson(a[ch], b[ch]); mae[ch] = Mae(a[ch], b[ch]); }
                float[] meanA = Mean4(b);
                string line = string.Format("CHK_PC {0} format={1} size={2}x{3} corrR={4:F4} corrG={5:F4} corrB={6:F4} corrA={7:F4} corr_swapRA={8:F4} maeR={9:F2} maeG={10:F2} maeB={11:F2} maeA={12:F2} meanA={13:F2} meanR={14:F2}",
                    mn, imported.format, imported.width, imported.height, corr[0], corr[1], corr[2], corr[3], Pearson(a[0], b[3]), mae[0], mae[1], mae[2], mae[3], meanA[3], meanA[0]);
                L(line);
                chan.Add(line);
            }

            // ---------- 5. report json ----------
            string abs = Path.Combine(Directory.GetParent(Application.dataPath).FullName, ReportPath);
            Directory.CreateDirectory(Path.GetDirectoryName(abs));
            var sb = new StringBuilder();
            sb.Append("{\n  \"generated_utc\": \"" + DateTime.UtcNow.ToString("o") + "\",\n");
            sb.Append("  \"unity_version\": \"" + Application.unityVersion + "\",\n");
            sb.Append("  \"active_build_target\": \"" + EditorUserBuildSettings.activeBuildTarget + "\",\n");
            sb.Append("  \"graphics_device\": \"" + SystemInfo.graphicsDeviceName.Replace("\"", "'") + "\",\n");
            sb.Append("  \"textures\": " + JsonStringArray(texReports) + ",\n");
            sb.Append("  \"materials\": " + JsonStringArray(matReport) + ",\n");
            sb.Append("  \"channel_checks_pc\": " + JsonStringArray(chan) + ",\n");

            sb.Append("  \"prefab\": \"" + PrefabPath + "\",\n  \"prefab_lods\": " + realLodsJson + ",\n  \"prefab_lods_source\": \"LODGroup.GetLODs() read-back at setup time\",\n  \"prefab_collider_size\": \"" + colliderSize.ToString("F3") + "\",\n  \"prefab_collider_center\": \"" + colliderCenter.ToString("F3") + "\",\n  \"collider_policy\": \"BoxCollider from LOD0 mesh bounds; R5.2 LOD0 bounds equal R5.1\"\n}\n");
            File.WriteAllText(abs, sb.ToString(), new UTF8Encoding(false));
            L("REPORT " + abs);
            AssetDatabase.SaveAssets();
            Debug.Log(Tag + " DONE");
            EditorApplication.Exit(0);
        }

        private static string JsonStringArray(List<string> xs)
        {
            var sb = new StringBuilder("[");
            for (int i = 0; i < xs.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\n    \"").Append(xs[i].Replace("\\", "\\\\").Replace("\"", "\\\"")).Append("\"");
            }
            sb.Append("\n  ]");
            return sb.ToString();
        }

        // sample texture to 256x256 linear RGBA float channels
        private static float[][] SampleChannels(Texture tex)
        {
            const int N = 256;
            var rt = RenderTexture.GetTemporary(N, N, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            var prev = RenderTexture.active;
            Graphics.Blit(tex, rt);
            RenderTexture.active = rt;
            var tmp = new Texture2D(N, N, TextureFormat.RGBA32, false, true);
            tmp.ReadPixels(new Rect(0, 0, N, N), 0, 0, false);
            tmp.Apply(false, false);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            Color32[] px = tmp.GetPixels32();
            var chs = new float[4][];
            for (int c = 0; c < 4; c++) chs[c] = new float[px.Length];
            for (int i = 0; i < px.Length; i++)
            {
                chs[0][i] = px[i].r; chs[1][i] = px[i].g; chs[2][i] = px[i].b; chs[3][i] = px[i].a;
            }
            UnityEngine.Object.DestroyImmediate(tmp);
            return chs;
        }

        private static double Pearson(float[] a, float[] b)
        {
            int n = a.Length;
            double sa = 0, sb = 0; for (int i = 0; i < n; i++) { sa += a[i]; sb += b[i]; }
            double ma = sa / n, mb = sb / n, num = 0, da = 0, db = 0;
            for (int i = 0; i < n; i++) { double x = a[i] - ma, y = b[i] - mb; num += x * y; da += x * x; db += y * y; }
            if (da <= 1e-12 || db <= 1e-12) return (da <= 1e-12 && db <= 1e-12) ? 1.0 : 0.0;
            return num / Math.Sqrt(da * db);
        }

        private static double Mae(float[] a, float[] b)
        {
            double s = 0; for (int i = 0; i < a.Length; i++) s += Math.Abs(a[i] - b[i]);
            return s / a.Length;
        }

        private static float[] Mean4(float[][] chs)
        {
            var m = new float[4];
            for (int c = 0; c < 4; c++) { double s = 0; for (int i = 0; i < chs[c].Length; i++) s += chs[c][i]; m[c] = (float)(s / chs[c].Length); }
            return m;
        }
    }
}
#endif
