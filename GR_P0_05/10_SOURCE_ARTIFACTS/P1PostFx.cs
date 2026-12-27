using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GreyRidge.P1
{
    /// <summary>
    /// GR-P0-05：后处理运行期实例化与画面层次调优（不修改任何受保护 RPAsset，也不改写 Resources 中的 Profile 资产）。
    ///   - 加载 Resources/P1PostFx/P1PostFx_Profile.asset 后立刻 Instantiate 成运行期副本，只改副本参数：
    ///       ColorAdjustments: postExposure 0.35→0.70 / contrast 12→8 / saturation 10→16 / colorFilter 微暖；
    ///       Bloom: threshold 0.86→1.04 / intensity 0.42→0.22 / scatter 0.65→0.56（压住白墙/金属高光）；
    ///       Vignette: intensity 0.24→0.10 / smoothness 0.45→0.58（减少四角压暗丢细节）；
    ///       ShadowsMidtonesHighlights（运行期新增副本组件）：阴影 +14%~+16% 提亮、高光 -4% 抑制过曝。
    ///   - SetLegacyAB(true) 切回 Profile 资产原始值，供同镜头 A/B 对照；SetEnabled 仍是总开关。
    ///   - 纯表现层：不触碰任何玩法逻辑/数值/对象层次。
    /// </summary>
    public static class P1PostFx
    {
        public const string ProfileResourcePath = "P1PostFx/P1PostFx_Profile";
        public const string VolumeObjectName = "P1PostFxVolume";
        public const float VolumePriority = 100f;

        /// <summary>A/B 开关（默认 true = 正式对局启用后处理）。</summary>
        public static bool Enabled = true;
        /// <summary>true = 切回 GR-P0-04 Profile 原始参数（仅 A/B 取证）；false = P0-05 调优。</summary>
        public static bool LegacyAB = false;
        public static bool Installed { get; private set; }
        public static string Status = "not-installed";

        private static Volume vol;
        private static VolumeProfile sourceProf;
        private static VolumeProfile runtimeProf;
        private static UniversalAdditionalCameraData camData;
        private static bool origRenderPostProcessing;
        private static bool haveOrig;

        private static ColorAdjustments colorAdj;
        private static Bloom bloomFx;
        private static Vignette vignetteFx;
        private static ShadowsMidtonesHighlights smhFx;

        private static bool origCaptured;
        private static float origPostExposure, origContrast, origSaturation;
        private static Color origFilter;
        private static float origBloomThreshold, origBloomIntensity, origBloomScatter;
        private static float origVignetteIntensity, origVignetteSmoothness;
        private static Vector4 origSmhShadows, origSmhMidtones, origSmhHighlights;

        // P0-05 目标值
        public const float P005PostExposure = 0.70f;
        public const float P005Contrast = 8f;
        public const float P005Saturation = 16f;
        public static readonly Color P005Filter = new Color(1.0f, 0.995f, 0.975f, 1f);
        public const float P005BloomThreshold = 1.04f;
        public const float P005BloomIntensity = 0.22f;
        public const float P005BloomScatter = 0.56f;
        public const float P005VignetteIntensity = 0.10f;
        public const float P005VignetteSmoothness = 0.58f;
        public static readonly Vector4 P005SmhShadows = new Vector4(1.14f, 1.15f, 1.18f, 0.005f);
        public static readonly Vector4 P005SmhMidtones = new Vector4(1.02f, 1.02f, 1.02f, 0f);
        public static readonly Vector4 P005SmhHighlights = new Vector4(0.96f, 0.96f, 0.975f, 0f);

        /// <summary>由 P1CameraRig.Awake 调用（相机参数就绪之后）。</summary>
        public static void Install(Camera cam)
        {
            if (cam == null) { Status = "no-camera"; return; }
            camData = cam.GetUniversalAdditionalCameraData();
            if (camData == null) { Status = "no-urp-camera-data"; return; }
            if (!haveOrig) { origRenderPostProcessing = camData.renderPostProcessing; haveOrig = true; }

            if (runtimeProf == null)
            {
                sourceProf = Resources.Load<VolumeProfile>(ProfileResourcePath);
                if (sourceProf == null)
                {
                    // 资产缺失：不报错、不改变相机行为，保持无后处理原状（回退安全）
                    Status = "profile-missing:" + ProfileResourcePath;
                    Installed = false;
                    Debug.Log("[P1PostFx] PROFILE_MISSING path=" + ProfileResourcePath + " → 保持无后处理（fallback）");
                    return;
                }
                runtimeProf = Object.Instantiate(sourceProf);
                runtimeProf.name = sourceProf.name + "_P005Runtime";
                runtimeProf.hideFlags = HideFlags.HideAndDontSave;
                CaptureAndTuneComponents();
            }
            if (vol == null)
            {
                GameObject go = new GameObject(VolumeObjectName);
                vol = go.AddComponent<Volume>();
                vol.isGlobal = true;
                vol.priority = VolumePriority;
                vol.sharedProfile = runtimeProf;
            }
            vol.weight = Enabled ? 1f : 0f;
            vol.enabled = true;
            camData.renderPostProcessing = true;
            Installed = true;
            Status = "installed";
            Debug.Log("[P1PostFx] INSTALL source=" + sourceProf.name + " runtime=" + runtimeProf.name +
                      " components=" + (runtimeProf.components != null ? runtimeProf.components.Count : 0) +
                      " isGlobal=" + vol.isGlobal + " priority=" + vol.priority + " weight=" + vol.weight +
                      " renderPostProcessing=" + camData.renderPostProcessing + " enabled=" + Enabled +
                      " postExposure=" + (colorAdj != null ? colorAdj.postExposure.value.ToString("F2") : "-") +
                      " contrast=" + (colorAdj != null ? colorAdj.contrast.value.ToString("F1") : "-") +
                      " saturation=" + (colorAdj != null ? colorAdj.saturation.value.ToString("F1") : "-") +
                      " bloomI=" + (bloomFx != null ? bloomFx.intensity.value.ToString("F2") : "-") +
                      " vignette=" + (vignetteFx != null ? vignetteFx.intensity.value.ToString("F2") : "-") +
                      " hdr=" + cam.allowHDR + " msaa=" + cam.allowMSAA + " rpAsset=" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "null"));
        }

        private static void CaptureAndTuneComponents()
        {
            runtimeProf.TryGet(out colorAdj);
            runtimeProf.TryGet(out bloomFx);
            runtimeProf.TryGet(out vignetteFx);
            if (!runtimeProf.TryGet(out smhFx)) smhFx = runtimeProf.Add<ShadowsMidtonesHighlights>();
            if (!origCaptured)
            {
                origCaptured = true;
                if (colorAdj != null)
                {
                    origPostExposure = colorAdj.postExposure.value;
                    origContrast = colorAdj.contrast.value;
                    origSaturation = colorAdj.saturation.value;
                    origFilter = colorAdj.colorFilter.value;
                }
                if (bloomFx != null)
                {
                    origBloomThreshold = bloomFx.threshold.value;
                    origBloomIntensity = bloomFx.intensity.value;
                    origBloomScatter = bloomFx.scatter.value;
                }
                if (vignetteFx != null)
                {
                    origVignetteIntensity = vignetteFx.intensity.value;
                    origVignetteSmoothness = vignetteFx.smoothness.value;
                }
                if (smhFx != null)
                {
                    origSmhShadows = smhFx.shadows.value;
                    origSmhMidtones = smhFx.midtones.value;
                    origSmhHighlights = smhFx.highlights.value;
                }
            }
            ApplyTuning();
        }

        private static void ApplyTuning()
        {
            if (runtimeProf == null) return;
            bool legacy = LegacyAB;
            if (colorAdj != null)
            {
                colorAdj.active = true;
                colorAdj.postExposure.Override(legacy ? origPostExposure : P005PostExposure);
                colorAdj.contrast.Override(legacy ? origContrast : P005Contrast);
                colorAdj.saturation.Override(legacy ? origSaturation : P005Saturation);
                colorAdj.colorFilter.Override(legacy ? origFilter : P005Filter);
            }
            if (bloomFx != null)
            {
                bloomFx.active = true;
                bloomFx.threshold.Override(legacy ? origBloomThreshold : P005BloomThreshold);
                bloomFx.intensity.Override(legacy ? origBloomIntensity : P005BloomIntensity);
                bloomFx.scatter.Override(legacy ? origBloomScatter : P005BloomScatter);
            }
            if (vignetteFx != null)
            {
                vignetteFx.active = true;
                vignetteFx.intensity.Override(legacy ? origVignetteIntensity : P005VignetteIntensity);
                vignetteFx.smoothness.Override(legacy ? origVignetteSmoothness : P005VignetteSmoothness);
            }
            if (smhFx != null)
            {
                if (legacy)
                {
                    smhFx.active = false;
                }
                else
                {
                    smhFx.active = true;
                    smhFx.shadows.Override(P005SmhShadows);
                    smhFx.midtones.Override(P005SmhMidtones);
                    smhFx.highlights.Override(P005SmhHighlights);
                }
            }
        }

        /// <summary>总开关：weight 0/1（Volume 权重为 0 时 URP 不应用该 Profile）。</summary>
        public static void SetEnabled(bool on)
        {
            Enabled = on;
            if (vol != null) vol.weight = on ? 1f : 0f;
            Status = Installed ? ("installed" + (on ? ":on" : ":off")) : Status;
        }

        /// <summary>GR-P0-05 A/B：true 使用 Profile 原始参数（GR-P0-04 画面），false 使用 P0-05 调优。</summary>
        public static void SetLegacyAB(bool on)
        {
            LegacyAB = on;
            if (runtimeProf == null) return;
            CaptureAndTuneComponents();
            ApplyTuning();
        }

        /// <summary>只读诊断字符串（捕获层日志核对用）。</summary>
        public static string DebugString()
        {
            return "postfx=" + (Enabled ? 1 : 0) + " legacyAB=" + (LegacyAB ? 1 : 0) +
                   " installed=" + (Installed ? 1 : 0) + " weight=" + (vol != null ? vol.weight.ToString("F0") : "-") +
                   " prior=" + (vol != null ? vol.priority.ToString("F0") : "-") +
                   " rpp=" + (camData != null ? (camData.renderPostProcessing ? 1 : 0).ToString() : "-") +
                   " runtime=" + (runtimeProf != null ? runtimeProf.name : "-") + " status=" + Status;
        }
    }
}