#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GreyRidge.Editor.VisualProduction
{
    /// <summary>
    /// GR-DEV-01-R6-ART-REWORK-02 — configure import settings for the CC0 scan FBX models and PBR textures.
    /// Usage: Unity.exe -batchmode -projectPath &lt;dev&gt; -executeMethod GreyRidge.Editor.VisualProduction.GRDev01R6Rework02Import.Run -quit -logFile &lt;log&gt;
    /// </summary>
    public static class GRDev01R6Rework02Import
    {
        private const string Root = "Assets/GreyRidge/Art/Rework02";

        public static void Run()
        {
            try
            {
                AssetDatabase.Refresh();
                int models = ImportModels(), tex = ImportTextures();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[R2_IMPORT] done models=" + models + " textures=" + tex);
            }
            catch (Exception e)
            {
                Debug.LogError("[R2_IMPORT] ERROR " + e);
                EditorApplication.Exit(1);
            }
        }

        private static int ImportModels()
        {
            string dir = Root + "/Models";
            if (!Directory.Exists(dir)) { Debug.LogWarning("[R2_IMPORT] missing " + dir); return 0; }
            string[] files = Directory.GetFiles(dir, "*.fbx");
            Array.Sort(files);
            int n = 0;
            foreach (string f in files)
            {
                string assetPath = f.Replace('\\', '/');
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                ModelImporter mi = AssetImporter.GetAtPath(assetPath) as ModelImporter;
                if (mi == null) { Debug.LogWarning("[R2_IMPORT] no ModelImporter " + assetPath); continue; }
                mi.importAnimation = false;
                mi.animationType = ModelImporterAnimationType.None;
                mi.importCameras = false;
                mi.importLights = false;
                mi.importBlendShapes = false;
                mi.importNormals = ModelImporterNormals.Import;
                mi.importTangents = ModelImporterTangents.CalculateMikk;
                mi.meshCompression = ModelImporterMeshCompression.Off;
                mi.isReadable = false;
                mi.generateSecondaryUV = false;
                mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
                mi.SaveAndReimport();
                n++;
            }
            return n;
        }

        private static int ImportTextures()
        {
            int n = 0;
            n += ImportTexDir(Root + "/Textures");
            n += ImportTexDir(Root + "/Ground");
            return n;
        }

        private static int ImportTexDir(string dir)
        {
            if (!Directory.Exists(dir)) { Debug.LogWarning("[R2_IMPORT] missing " + dir); return 0; }
            string[] files = Directory.GetFiles(dir);
            Array.Sort(files);
            int n = 0;
            foreach (string f in files)
            {
                string ext = Path.GetExtension(f).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png") continue;
                string assetPath = f.Replace('\\', '/');
                string name = Path.GetFileNameWithoutExtension(f);
                TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (ti == null)
                {
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                    ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                }
                if (ti == null) { Debug.LogWarning("[R2_IMPORT] no TextureImporter " + assetPath); continue; }
                bool normal = name.EndsWith("_nor_gl", StringComparison.OrdinalIgnoreCase) || name.EndsWith("_NormalGL", StringComparison.OrdinalIgnoreCase);
                bool ms = name.EndsWith("_ms", StringComparison.OrdinalIgnoreCase);
                bool arm = name.EndsWith("_arm", StringComparison.OrdinalIgnoreCase) || name.EndsWith("_ARM", StringComparison.OrdinalIgnoreCase);
                bool ao = name.EndsWith("_ao", StringComparison.OrdinalIgnoreCase) || name.EndsWith("_AO", StringComparison.OrdinalIgnoreCase);
                bool control = name == "GroundR2_Control";
                bool data = ms || arm || ao || control;
                bool groundAlbedo = name == "GroundR2_Albedo";
                bool groundMap = name.StartsWith("GroundR2_", StringComparison.Ordinal);

                ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                ti.sRGBTexture = !(normal || data);
                ti.alphaSource = (ms || control) ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
                ti.alphaIsTransparency = false;
                ti.isReadable = false;
                ti.mipmapEnabled = true;
                ti.wrapMode = groundMap ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                ti.filterMode = FilterMode.Trilinear;
                ti.anisoLevel = groundMap ? 8 : 6;
                ti.maxTextureSize = groundAlbedo ? 4096 : 2048;
                ti.textureCompression = TextureImporterCompression.CompressedHQ;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.SaveAndReimport();
                n++;
            }
            return n;
        }
    }
}
#endif