using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// GR-P0-05：整体光照与阴影层次运行期调优（纯运行期参数，不改任何受保护 RPAsset，不改任何玩法数值）。
    ///   - 默认（Tuned=true, LegacyAB=false）为 P0-05 战场光照：
    ///       主光 pitch 47 / yaw -38 / intensity 1.34 / 暖中性色；环境光提升到 0.55/0.585/0.62 保留暗部细节；
    ///       补光改到相反方位 (44,142) intensity 0.38 冷天光色，避免画面发平，同时托住建筑背光面；
    ///       PC 独立构建启用 2 级联软阴影（distance 60 / strength 0.62 / bias 0.05 / normalBias 0.60）。
    ///   - SetLegacyAB(true) 逐项切回 GR-P0-04（V13 Tuned）参数：仅用于同镜头光照 A/B 取证。
    ///   - SetTuned(false) 逐项还原最早 V12 基线：保留历史回退/对照能力。
    ///   - PC 与 Mobile 边界分离：仅 !isEditor && !isMobilePlatform 的 PC 实跑开实时阴影；
    ///     Editor 测试与移动端保持零阴影基线，不修改 PC_RPAsset/Mobile_RPAsset。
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

        // ---- GR-P0-04 V13 参数（保留，供光照 A/B 的 A 侧与历史对照）----
        public const float V13SunPitch = 38f;
        public const float V13SunYaw = -42f;
        public const float V13SunIntensity = 1.42f;
        public static readonly Color V13SunColor = new Color(1f, 0.92f, 0.80f);
        public static readonly Color V13Ambient = new Color(0.48f, 0.52f, 0.57f);
        public const float V13FillIntensity = 0.30f;
        public static readonly Color V13FillColor = new Color(0.72f, 0.78f, 0.86f);
        public const float V13ShadowStrength = 0.50f;
        public const float V13ShadowDistance = 46f;

        // ---- GR-P0-05 调优参数（正式对局）----
        public const float TunedSunPitch = 47f;
        public const float TunedSunYaw = -38f;
        public const float TunedSunIntensity = 1.34f;
        public static readonly Color TunedSunColor = new Color(1f, 0.955f, 0.88f);
        public static readonly Color TunedAmbient = new Color(0.55f, 0.585f, 0.62f);
        public const float TunedFillIntensity = 0.38f;
        public static readonly Color TunedFillColor = new Color(0.74f, 0.82f, 0.93f);
        public const float TunedShadowStrength = 0.62f;
        public const float TunedShadowDistance = 60f;

        // ---- 兼容旧命名（保持外部代码/日志引用不中断）----
        public const float TunedSunPitchLegacy = V13SunPitch;

        /// <summary>A/B 开关（默认 true = 正式对局使用调优后的光照）。</summary>
        public static bool Tuned = true;
        /// <summary>true 时切到 GR-P0-04 V13 光照用于同镜头 A/B；仅取证用，不参与正式对局。</summary>
        public static bool LegacyAB = false;
        public static bool Applied { get; private set; }
        public static bool ShadowsExperimentOn { get; private set; }

        private static Light sunLight;
        private static Light fillLight;
        private static bool captured;

        private static void Capture()
        {
            if (captured && sunLight != null && fillLight != null) return;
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
            bool legacyV13 = Tuned && LegacyAB;
            float pitch = !Tuned ? OrigSunPitch : (legacyV13 ? V13SunPitch : TunedSunPitch);
            float yaw = !Tuned ? OrigSunYaw : (legacyV13 ? V13SunYaw : TunedSunYaw);
            float sunI = !Tuned ? OrigSunIntensity : (legacyV13 ? V13SunIntensity : TunedSunIntensity);
            Color sunC = !Tuned ? OrigSunColor : (legacyV13 ? V13SunColor : TunedSunColor);
            Color amb = !Tuned ? OrigAmbient : (legacyV13 ? V13Ambient : TunedAmbient);
            float fillI = !Tuned ? OrigFillIntensity : (legacyV13 ? V13FillIntensity : TunedFillIntensity);
            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
                sunLight.intensity = sunI;
                sunLight.color = sunC;
            }
            if (fillLight != null)
            {
                fillLight.intensity = fillI;
                fillLight.color = legacyV13 || !Tuned ? V13FillColor : TunedFillColor;
                fillLight.transform.rotation = legacyV13 || !Tuned ? Quaternion.Euler(58f, -35f, 0f) : Quaternion.Euler(44f, 142f, 0f);
            }
            RenderSettings.ambientLight = amb;
            // 仅 PC 独立构建启用主光软阴影（接地感）；Editor 测试与移动端保持既有零阴影基线，不改 RPAsset。
            bool pcShadowBuild = !UnityEngine.Application.isEditor && !UnityEngine.Application.isMobilePlatform;
            if (pcShadowBuild && Tuned && !ShadowsExperimentOn)
            {
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = legacyV13 ? V13ShadowDistance : TunedShadowDistance;
                QualitySettings.shadowCascades = 2;
                QualitySettings.shadowResolution = ShadowResolution.High;
                if (sunLight != null)
                {
                    sunLight.shadows = LightShadows.Soft;
                    sunLight.shadowStrength = legacyV13 ? V13ShadowStrength : TunedShadowStrength;
                    sunLight.shadowBias = 0.05f;
                    sunLight.shadowNormalBias = 0.60f;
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
            LegacyAB = false;
            Capture();
            ApplyState();
        }

        /// <summary>GR-P0-05 A/B：true 应用 GR-P0-04 V13 光照，false 应用 GR-P0-05 正式光照。</summary>
        public static void SetLegacyAB(bool on)
        {
            Tuned = true;
            LegacyAB = on;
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
            string profile = !Tuned ? "legacyV12" : (LegacyAB ? "V13_R3" : "P005_FINAL");
            return "profile=" + profile + " tuned=" + (Tuned ? 1 : 0) + " legacyAB=" + (LegacyAB ? 1 : 0) +
                   " applied=" + (Applied ? 1 : 0) +
                   " sun=" + (sunLight != null ? 1 : 0) + " sunEuler=" + e.x.ToString("F0") + "/" + e.y.ToString("F0") +
                   " sunI=" + (sunLight != null ? sunLight.intensity.ToString("F2") : "-") +
                   " sunCol=" + (sunLight != null ? (sunLight.color.r.ToString("F2") + "," + sunLight.color.g.ToString("F2") + "," + sunLight.color.b.ToString("F2")) : "-") +
                   " fill=" + (fillLight != null ? fillLight.intensity.ToString("F2") : "-") +
                   " fillCol=" + (fillLight != null ? (fillLight.color.r.ToString("F2") + "," + fillLight.color.g.ToString("F2") + "," + fillLight.color.b.ToString("F2")) : "-") +
                   " amb=" + RenderSettings.ambientLight.r.ToString("F2") + "/" + RenderSettings.ambientLight.g.ToString("F2") + "/" + RenderSettings.ambientLight.b.ToString("F2") +
                   " shadowDist=" + QualitySettings.shadowDistance.ToString("F0") +
                   " qShadows=" + QualitySettings.shadows + " sunShadows=" + (sunLight != null ? sunLight.shadows.ToString() : "-") +
                   " shadowStrength=" + (sunLight != null ? sunLight.shadowStrength.ToString("F2") : "-") +
                   " shadowExp=" + (ShadowsExperimentOn ? 1 : 0);
        }
    }
}