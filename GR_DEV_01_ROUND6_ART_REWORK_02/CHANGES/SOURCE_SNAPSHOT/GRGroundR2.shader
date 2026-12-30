// GreyRidge GR-DEV-01-R6-ART-REWORK-02 : gold-sample macro ground + 4 world-tiled PBR detail layers
// Macro albedo/normal/ARM/control maps cover the 88m x 74m gold-sample region; control RGBA selects
// grass / gravel-dry soil / mud-wet / forest litter detail layers in world space to preserve cm-scale detail
// in close-ups while the baked macro map carries location-specific colour, roads, crater, yard and wear.
Shader "GreyRidge/GroundR2"
{
    Properties
    {
        _BaseColor ("Tint", Color) = (1,1,1,1)
        _Albedo ("Macro Albedo", 2D) = "white" {}
        _NormalMap ("Macro Normal (GL)", 2D) = "bump" {}
        _ARM ("Macro ARM (R AO, G Rough, B Metal)", 2D) = "white" {}
        _Control ("Control RGBA (R grass, G gravel/dry, B mud/wet, A litter)", 2D) = "black" {}
        _DetailGrass ("Detail Grass Albedo", 2D) = "white" {}
        _DetailGrassN ("Detail Grass Normal", 2D) = "bump" {}
        _DetailGravel ("Detail Gravel Albedo", 2D) = "white" {}
        _DetailGravelN ("Detail Gravel Normal", 2D) = "bump" {}
        _DetailMud ("Detail Mud Albedo", 2D) = "white" {}
        _DetailMudN ("Detail Mud Normal", 2D) = "bump" {}
        _DetailLitter ("Detail Litter Albedo", 2D) = "white" {}
        _DetailLitterN ("Detail Litter Normal", 2D) = "bump" {}
        _WorldRect ("World Xmin, Zmin, SizeX, SizeZ", Vector) = (-16, -22, 88, 74)
        _DetailTiles ("Detail Tiles per metre (grass, gravel, mud, litter)", Vector) = (0.46, 0.55, 0.50, 0.36)
        _MeanGrass ("Mean linear grass detail", Vector) = (0.2876, 0.2355, 0.1395, 1)
        _MeanGravel ("Mean linear gravel detail", Vector) = (0.1918, 0.0992, 0.0511, 1)
        _MeanMud ("Mean linear mud detail", Vector) = (0.0814, 0.0296, 0.0118, 1)
        _MeanLitter ("Mean linear litter detail", Vector) = (0.3912, 0.2443, 0.1170, 1)
        _DetailStrength ("Detail Contrast Strength", Range(0, 1.5)) = 1.0
        _NormalStrength ("Normal Strength", Range(0, 2.5)) = 1.15
        _DetailNormalStrength ("Detail Normal Strength", Range(0, 2.0)) = 0.85
        _DetailFade ("Detail Fade Start, End", Vector) = (26, 74, 0, 0)
        _AmbientScale ("Ambient Scale", Range(0, 2)) = 0.95
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Albedo);        SAMPLER(sampler_Albedo);
            TEXTURE2D(_NormalMap);     SAMPLER(sampler_NormalMap);
            TEXTURE2D(_ARM);           SAMPLER(sampler_ARM);
            TEXTURE2D(_Control);       SAMPLER(sampler_Control);
            TEXTURE2D(_DetailGrass);   SAMPLER(sampler_DetailGrass);
            TEXTURE2D(_DetailGrassN);  SAMPLER(sampler_DetailGrassN);
            TEXTURE2D(_DetailGravel);  SAMPLER(sampler_DetailGravel);
            TEXTURE2D(_DetailGravelN); SAMPLER(sampler_DetailGravelN);
            TEXTURE2D(_DetailMud);     SAMPLER(sampler_DetailMud);
            TEXTURE2D(_DetailMudN);    SAMPLER(sampler_DetailMudN);
            TEXTURE2D(_DetailLitter);  SAMPLER(sampler_DetailLitter);
            TEXTURE2D(_DetailLitterN); SAMPLER(sampler_DetailLitterN);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _WorldRect;
                float4 _DetailTiles;
                float4 _MeanGrass;
                float4 _MeanGravel;
                float4 _MeanMud;
                float4 _MeanLitter;
                float4 _DetailFade;
                float _DetailStrength;
                float _NormalStrength;
                float _DetailNormalStrength;
                float _AmbientScale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float fogFactor : TEXCOORD3;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posIn = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = posIn.positionCS;
                OUT.positionWS = posIn.positionWS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = IN.uv;
                OUT.fogFactor = ComputeFogFactor(posIn.positionCS.z);
                return OUT;
            }

            float2 Rot2(float2 p, float a)
            {
                float s = sin(a), c = cos(a);
                return float2(p.x * c - p.y * s, p.x * s + p.y * c);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uvRaw = (IN.positionWS.xz - _WorldRect.xy) / _WorldRect.zw;
                // Triangle-wave mirror the baked macro rect so the apron / inner-mesh fringe never falls back to a flat
                // untextured neutral colour: every world position samples real macro ground, control, ARM and normal detail.
                float2 uvM = abs(frac(uvRaw * 0.5 + 0.5) * 2.0 - 1.0);
                uvM = clamp(uvM, 0.0025, 0.9975);

                half4 c = SAMPLE_TEXTURE2D(_Control, sampler_Control, uvM);
                half4 w = pow(max(c, 0.0), 1.35);
                float ws = w.r + w.g + w.b + w.a;
                if (ws < 0.02) { w = half4(1, 0, 0, 0); ws = 1.0; }
                w /= ws;

                half3 macroAlb = SAMPLE_TEXTURE2D(_Albedo, sampler_Albedo, uvM).rgb;
                half3 macroN = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, uvM), _NormalStrength);
                half3 arm = SAMPLE_TEXTURE2D(_ARM, sampler_ARM, uvM).rgb;

                float dist = distance(IN.positionWS, _WorldSpaceCameraPos);
                float dfade = 1.0 - saturate((dist - _DetailFade.x) / max(0.001, _DetailFade.y - _DetailFade.x));
                dfade = lerp(0.42, 1.0, dfade);

                float2 p = IN.positionWS.xz;
                float2 uG = p * _DetailTiles.x;
                float2 uV = p * _DetailTiles.y;
                float2 uM = p * _DetailTiles.z;
                float2 uL = p * _DetailTiles.w;

                // three rotated octaves per layer break the 2 m repeat without blurring the close-up detail
                half3 gA = SAMPLE_TEXTURE2D(_DetailGrass, sampler_DetailGrass, uG).rgb;
                half3 gB = SAMPLE_TEXTURE2D(_DetailGrass, sampler_DetailGrass, Rot2(uG * 0.37, 0.63) + float2(0.37, 0.19)).rgb;
                half3 gC = SAMPLE_TEXTURE2D(_DetailGrass, sampler_DetailGrass, Rot2(uG * 0.71, 1.27) + float2(0.71, 0.53)).rgb;
                half3 vA = SAMPLE_TEXTURE2D(_DetailGravel, sampler_DetailGravel, uV).rgb;
                half3 vB = SAMPLE_TEXTURE2D(_DetailGravel, sampler_DetailGravel, Rot2(uV * 0.39, 0.81) + float2(0.13, 0.47)).rgb;
                half3 vC = SAMPLE_TEXTURE2D(_DetailGravel, sampler_DetailGravel, Rot2(uV * 0.73, 1.49) + float2(0.59, 0.23)).rgb;
                half3 mA = SAMPLE_TEXTURE2D(_DetailMud, sampler_DetailMud, uM).rgb;
                half3 mB = SAMPLE_TEXTURE2D(_DetailMud, sampler_DetailMud, Rot2(uM * 0.41, 0.57) + float2(0.61, 0.23)).rgb;
                half3 mC = SAMPLE_TEXTURE2D(_DetailMud, sampler_DetailMud, Rot2(uM * 0.77, 1.33) + float2(0.17, 0.67)).rgb;
                half3 lA = SAMPLE_TEXTURE2D(_DetailLitter, sampler_DetailLitter, uL).rgb;
                half3 lB = SAMPLE_TEXTURE2D(_DetailLitter, sampler_DetailLitter, Rot2(uL * 0.35, 0.71) + float2(0.49, 0.71)).rgb;
                half3 lC = SAMPLE_TEXTURE2D(_DetailLitter, sampler_DetailLitter, Rot2(uL * 0.69, 1.41) + float2(0.23, 0.31)).rgb;

                half3 rG = (gA * 0.55 + gB * 0.27 + gC * 0.18) / _MeanGrass.rgb;
                half3 rV = (vA * 0.55 + vB * 0.27 + vC * 0.18) / _MeanGravel.rgb;
                half3 rM = (mA * 0.55 + mB * 0.27 + mC * 0.18) / _MeanMud.rgb;
                half3 rL = (lA * 0.55 + lB * 0.27 + lC * 0.18) / _MeanLitter.rgb;
                half3 detailMix = rG * w.r + rV * w.g + rM * w.b + rL * w.a;
                detailMix = clamp(detailMix, 0.32, 2.15);

                half3 albedo = macroAlb * lerp(half3(1, 1, 1), detailMix, _DetailStrength * dfade) * _BaseColor.rgb;

                // grass-only grading: richer, less lime meadow; coherent dry patches break the single flat green
                half3 grassGrade = half3(0.80, 0.99, 1.06);
                albedo *= lerp(half3(1, 1, 1), grassGrade, w.r * 0.90);
                float dryMask = 0.5 + 0.5 * sin(p.x * 0.113 + p.y * 0.071 + sin(p.y * 0.037) * 3.1);
                dryMask = smoothstep(0.52, 0.84, dryMask);
                albedo = lerp(albedo, albedo * half3(1.18, 1.02, 0.76), dryMask * w.r * 0.62);

                // broad 10-25 m tonal drift (no visible repeat period)
                float n1 = 0.5 + 0.5 * sin(p.x * 0.064 + sin(p.y * 0.049) * 2.4);
                float n2 = 0.5 + 0.5 * sin(p.y * 0.085 - p.x * 0.041 + 1.3);
                float macroVar = lerp(0.84, 1.15, n1 * 0.6 + n2 * 0.4);
                half3 tintVar = lerp(half3(1.03, 0.98, 0.92), half3(0.94, 1.05, 0.93), n2);
                albedo *= macroVar * tintVar;

                half3 dNG = SAMPLE_TEXTURE2D(_DetailGrassN, sampler_DetailGrassN, uG).xyz * 2.0 - 1.0;
                half3 dNV = SAMPLE_TEXTURE2D(_DetailGravelN, sampler_DetailGravelN, uV).xyz * 2.0 - 1.0;
                half3 dNM = SAMPLE_TEXTURE2D(_DetailMudN, sampler_DetailMudN, uM).xyz * 2.0 - 1.0;
                half3 dNL = SAMPLE_TEXTURE2D(_DetailLitterN, sampler_DetailLitterN, uL).xyz * 2.0 - 1.0;
                half3 dN = (dNG * w.r + dNV * w.g + dNM * w.b + dNL * w.a) * _DetailNormalStrength * dfade;

                half3 nTS = normalize(half3(macroN.xy + dN.xy, max(0.15, macroN.z * (0.6 + 0.4 * dN.z))));
                half3 N = normalize(IN.normalWS);
                half3 T = normalize(half3(1, 0, 0) - N * N.x + half3(1e-4, 0, 0));
                half3 B = normalize(cross(N, T));
                half3 nWS = normalize(nTS.x * T + nTS.y * B + nTS.z * N);

                half ao = lerp(1.0, saturate(arm.r), 0.85);
                half rough = saturate(arm.g);
                half wet = saturate(w.b * 1.35 - 0.08) * saturate(1.0 - arm.g * 0.3);
                rough = lerp(rough, 0.16, wet * 0.62);
                rough = lerp(rough, 0.92, 1.0 - saturate(arm.g * 1.05 + 0.08));

                Light mainLight = GetMainLight(TransformWorldToShadowCoord(IN.positionWS));
                half ndl = saturate(dot(nWS, mainLight.direction));
                half atten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;
                half3 ambient = SampleSH(nWS) * _AmbientScale + half3(0.22, 0.23, 0.205);

                half3 lit = albedo * (mainLight.color * (ndl * atten * 0.95) + ambient * ao);

                half3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));
                half3 H = normalize(mainLight.direction + V);
                half ndh = saturate(dot(nWS, H));
                half nv = saturate(dot(nWS, V));
                half fres = pow(1.0 - nv, 5.0);
                half exp = lerp(96.0, 8.0, rough);
                half specStr = lerp(0.30, 0.025, rough) * (0.55 + 0.45 * fres);
                half spec = pow(ndh, exp) * specStr * saturate(ndl * 2.0);
                lit += mainLight.color * spec * atten;

                half4 col = half4(lit, 1.0);
                col.rgb = MixFog(col.rgb, IN.fogFactor);
                return col;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };
            Varyings vert(Attributes IN) { Varyings OUT; OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz); return OUT; }
            half4 frag(Varyings IN) : SV_Target { return 0; }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}