using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// VISUAL-13 ③：主光 / 环境光运行期调优（纯运行期参数，不改任何 RPAsset，不改任何玩法数值）。
    ///   现状（V12 及之前）：
    ///     P1Light（P1BattleManager.BuildWorld）：Euler(55,-30,0) / intensity 1.15 / color (1,0.96,0.88) / shadows None；
    ///     EnvFillLight（P1EnvArt.ApplyAtmosphere）：Euler(58,-35,0) / intensity 0.32 / color (0.72,0.78,0.86) / shadows None；
    ///     RenderSettings.ambientLight = (0.56,0.60,0.64)；QualitySettings.shadows = Disable（P1BattleManager.Awake，P1-15 性能基线）。
    ///   调优：主光压低机位角（55°→38°）、略转 yaw（-30→-42）、提高强度（1.15→1.42）并稍暖（(1,0.92,0.80)），
    ///         环境光压低（0.56/0.60/0.64 → 0.44/0.48/0.54）、冷色补光略降（0.32→0.26）→ 受光面/背光面对比更强，
    ///         斜阳方向感更明确（阴天雨后转「斜阳破云」的光照氛围）。
    ///   Tuned 是唯一 A/B 开关：false 时逐项还原原始数值（捕获层同机位同帧对照）。
    ///   阴影：正式对局仍保持关闭（P1-15 基线，且 Mobile RPAsset 不支持主光阴影）；
    ///         仅提供 SetShadowsExperiment 供捕获层做「开/关」对照实验，默认不启用。
    /// </summary>
    public static class P1LightingV13
    {
        // ---- 原始参数（V12 及之前，逐项等于源码现值）----
        public const float OrigSunPitch = 55f;
        public const float OrigSunYaw = -30f;
        public const float OrigSunIntensity = 1.15f;
        public static readonly Color OrigSunColor = new Color(1f, 0.96f, 0.88f);
        public static readonly Color OrigAmbient = new Color(0.56f, 0.60f, 0.64f);
        public const float OrigFillIntensity = 0.32f;

        // ---- 调优参数 ----
        public const float TunedSunPitch = 38f;
        public const float TunedSunYaw = -42f;
        public const float TunedSunIntensity = 1.42f;
        public static readonly Color TunedSunColor = new Color(1f, 0.92f, 0.80f);
        public static readonly Color TunedAmbient = new Color(0.48f, 0.52f, 0.57f);
        public const float TunedFillIntensity = 0.30f;

        /// <summary>A/B 开关（默认 true = 正式对局使用调优后的光照）。</summary>
        public static bool Tuned = true;
        public static bool Applied { get; private set; }
        public static bool ShadowsExperimentOn { get; private set; }

        private static Light sunLight;
        private static Light fillLight;
        private static bool captured;

        private static void Capture()
        {
            if (captured) return;
            captured = true;
            Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                Light l = lights[i];
                if (l == null || l.type != LightType.Directional) continue;
                if (l.name == "P1Light") sunLight = l;
                else if (l.name == "EnvFillLight") fillLight = l;
            }
        }

        private static void ApplyState()
        {
            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(Tuned ? TunedSunPitch : OrigSunPitch, Tuned ? TunedSunYaw : OrigSunYaw, 0f);
                sunLight.intensity = Tuned ? TunedSunIntensity : OrigSunIntensity;
                sunLight.color = Tuned ? TunedSunColor : OrigSunColor;
            }
            if (fillLight != null)
                fillLight.intensity = Tuned ? TunedFillIntensity : OrigFillIntensity;
            RenderSettings.ambientLight = Tuned ? TunedAmbient : OrigAmbient;
            // GR-P0-04：仅 PC 独立构建启用低强度主光软阴影（接地感），Editor 测试与移动端保持既有零阴影基线，不改 RPAsset。
            bool pcShadowBuild = !UnityEngine.Application.isEditor && !UnityEngine.Application.isMobilePlatform;
            if (pcShadowBuild && Tuned && !ShadowsExperimentOn)
            {
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 46f;
                QualitySettings.shadowCascades = 2;
                QualitySettings.shadowResolution = ShadowResolution.High;
                if (sunLight != null)
                {
                    sunLight.shadows = LightShadows.Soft;
                    sunLight.shadowStrength = 0.50f;
                    sunLight.shadowBias = 0.06f;
                    sunLight.shadowNormalBias = 0.45f;
                }
            }
            else if (!ShadowsExperimentOn)
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                if (sunLight != null) sunLight.shadows = LightShadows.None;
            }
        }

        /// <summary>由 P1BattleManager.BuildWorld 末尾调用（P1Light / EnvFillLight / 环境光均就绪之后）。</summary>
        public static void Apply()
        {
            Capture();
            ApplyState();
            Applied = true;
            Debug.Log("[P1LightV13] " + DebugString());
        }

        public static void SetTuned(bool on)
        {
            Tuned = on;
            Capture();
            ApplyState();
        }

        /// <summary>捕获层实验用：临时打开主光实时阴影（QualitySettings.shadows + Sun.shadows），默认不启用。</summary>
        public static void SetShadowsExperiment(bool on)
        {
            Capture();
            if (on)
            {
                QualitySettings.shadows = ShadowQuality.All;
                if (sunLight != null) sunLight.shadows = LightShadows.Soft;
            }
            else
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                if (sunLight != null) sunLight.shadows = LightShadows.None;
            }
            ShadowsExperimentOn = on;
        }

        public static string DebugString()
        {
            Vector3 e = sunLight != null ? sunLight.transform.eulerAngles : Vector3.zero;
            return "tuned=" + (Tuned ? 1 : 0) + " applied=" + (Applied ? 1 : 0) +
                   " sun=" + (sunLight != null ? 1 : 0) + " sunEuler=" + e.x.ToString("F0") + "/" + e.y.ToString("F0") +
                   " sunI=" + (sunLight != null ? sunLight.intensity.ToString("F2") : "-") +
                   " sunCol=" + (sunLight != null ? (sunLight.color.r.ToString("F2") + "," + sunLight.color.g.ToString("F2") + "," + sunLight.color.b.ToString("F2")) : "-") +
                   " fill=" + (fillLight != null ? fillLight.intensity.ToString("F2") : "-") +
                   " amb=" + RenderSettings.ambientLight.r.ToString("F2") + "/" + RenderSettings.ambientLight.g.ToString("F2") + "/" + RenderSettings.ambientLight.b.ToString("F2") +
                   " qShadows=" + QualitySettings.shadows + " sunShadows=" + (sunLight != null ? sunLight.shadows.ToString() : "-") +
                   " shadowExp=" + (ShadowsExperimentOn ? 1 : 0);
        }
    }
}