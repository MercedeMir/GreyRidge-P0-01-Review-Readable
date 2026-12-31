// GreyRidge R6-ART-REWORK-06-STAGE21 : GroundV9 layered terrain material
// 6 ground layers (grass / dry grass / bare soil / gravel / forest litter / road dirt)
// + masks: road dust halo, roadside ditch, scorch, litter, yard, damp mud, bare, dry.
// World-space, noise-warped, multi-scale sampling breaks the visible tiling stripes of V8.1.
Shader "GreyRidge/GroundV9"
{
    Properties
    {
        _BaseColor ("Tint", Color) = (1,1,1,1)
        _GroundMask ("Ground Mask (R road halo, G ditch, B scorch, A litter)", 2D) = "black" {}
        _ZoneMask ("Zone Mask (R yard, G wet, B bare, A dry)", 2D) = "black" {}
        _NoiseTex ("Noise RGBA", 2D) = "gray" {}
        _GrassTex ("Grass Albedo", 2D) = "white" {}
        _GrassNormal ("Grass Normal", 2D) = "bump" {}
        _DryTex ("Dry Grass Albedo", 2D) = "white" {}
        _SoilTex ("Soil Albedo", 2D) = "white" {}
        _SoilNormal ("Soil Normal", 2D) = "bump" {}
        _GravelTex ("Gravel Albedo", 2D) = "white" {}
        _RoadTex ("Road Albedo", 2D) = "white" {}
        _LitterTex ("Litter Albedo", 2D) = "white" {}
        _Tiles ("Tiles per m (X grass, Y soil, Z gravel, W road)", Vector) = (0.34, 0.27, 0.42, 0.24)
        _NormalStrength ("Normal Strength", Range(0, 3)) = 0.55
        _AmbientScale ("Ambient Scale", Range(0, 2)) = 0.95
        _WorldMin ("World X0, Z0, SizeX, SizeZ", Vector) = (-60, -52, 240, 184)
        _LayerStrength ("Layer Strength (halo, ditch, scorch, litter)", Vector) = (0.9, 1.5, 1.25, 1.1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_GroundMask);      SAMPLER(sampler_GroundMask);
            TEXTURE2D(_ZoneMask);        SAMPLER(sampler_ZoneMask);
            TEXTURE2D(_NoiseTex);        SAMPLER(sampler_NoiseTex);
            TEXTURE2D(_GrassTex);        SAMPLER(sampler_GrassTex);
            TEXTURE2D(_GrassNormal);     SAMPLER(sampler_GrassNormal);
            TEXTURE2D(_DryTex);          SAMPLER(sampler_DryTex);
            TEXTURE2D(_SoilTex);         SAMPLER(sampler_SoilTex);
            TEXTURE2D(_SoilNormal);      SAMPLER(sampler_SoilNormal);
            TEXTURE2D(_GravelTex);       SAMPLER(sampler_GravelTex);
            TEXTURE2D(_RoadTex);         SAMPLER(sampler_RoadTex);
            TEXTURE2D(_LitterTex);       SAMPLER(sampler_LitterTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _Tiles;
                float4 _WorldMin;
                float4 _LayerStrength;
                float _NormalStrength;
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

            half3 S(half3 c) { return c; }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 p = IN.positionWS.xz;
                half4 gm = SAMPLE_TEXTURE2D(_GroundMask, sampler_GroundMask, IN.uv);
                half4 zm = SAMPLE_TEXTURE2D(_ZoneMask, sampler_ZoneMask, IN.uv);

                // three noise scales (world-space, texture is tileable)
                half4 nA = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, p * 0.043 + 0.13);   // ~23 m features
                half4 nB = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, p * 0.121 + 0.47);   // ~8 m
                half4 nC = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, p * 0.372 + 0.71);   // ~2.7 m

                float2 wA = (nA.rg - 0.5);
                float2 wB = (nB.rg - 0.5);
                float2 wC = (nC.rg - 0.5);

                // ---------- albedo layers (warped UVs, two scales each) ----------
                float2 uvG1 = p * _Tiles.x + wA * 1.9;
                float2 uvG2 = float2(p.x * 0.78 - p.y * 0.62, p.x * 0.62 + p.y * 0.78) * _Tiles.x * 0.57 + wB * 2.4 + 0.37;
                half3 cGrass = lerp(SAMPLE_TEXTURE2D(_GrassTex, sampler_GrassTex, uvG1).rgb,
                                    SAMPLE_TEXTURE2D(_GrassTex, sampler_GrassTex, uvG2).rgb, 0.5);
                // low-frequency meadow colour drift: cool olive <-> sun-bleached straw-green (never saturated)
                half drift = saturate(0.5 + (nA.r - 0.5) * 1.9 + (nB.a - 0.5) * 0.7);
                cGrass *= lerp(half3(0.90, 0.98, 0.90), half3(1.24, 1.16, 0.92), drift);

                float2 uvD1 = p * 0.31 + wB * 1.6 + 0.11;
                half3 cDry = SAMPLE_TEXTURE2D(_DryTex, sampler_DryTex, uvD1).rgb;
                cDry *= lerp(half3(0.86, 0.86, 0.84), half3(1.10, 1.06, 0.98), nB.r) * 1.10;

                float2 uvS1 = p * _Tiles.y + wA * 1.7 + 0.53;
                float2 uvS2 = float2(p.x * 0.64 + p.y * 0.77, -p.x * 0.77 + p.y * 0.64) * _Tiles.y * 0.49 + wC * 1.5;
                half3 cSoil = lerp(SAMPLE_TEXTURE2D(_SoilTex, sampler_SoilTex, uvS1).rgb,
                                   SAMPLE_TEXTURE2D(_SoilTex, sampler_SoilTex, uvS2).rgb, 0.45);
                cSoil *= lerp(half3(0.86, 0.82, 0.76), half3(1.08, 1.04, 0.96), nB.g);

                float2 uvV1 = p * _Tiles.z + wA * 1.4 + 0.29;
                half3 cGravel = SAMPLE_TEXTURE2D(_GravelTex, sampler_GravelTex, uvV1).rgb;
                cGravel *= lerp(half3(0.86, 0.84, 0.80), half3(1.06, 1.04, 1.00), nB.b);

                float2 uvR1 = p * _Tiles.w + wA * 1.2 + 0.41;
                half3 cRoad = SAMPLE_TEXTURE2D(_RoadTex, sampler_RoadTex, uvR1).rgb;
                cRoad *= lerp(half3(0.90, 0.86, 0.80), half3(1.10, 1.04, 0.94), nB.r);

                float2 uvL1 = p * 0.44 + wB * 1.3 + 0.19;
                half3 cLitter = SAMPLE_TEXTURE2D(_LitterTex, sampler_LitterTex, uvL1).rgb;
                cLitter *= lerp(half3(0.80, 0.80, 0.80), half3(1.14, 1.08, 1.00), nA.g) * 1.30;

                // ---------- layer weights ----------
                half aDry    = saturate((zm.a - 0.42) * 1.55 + (nB.r - 0.5) * 0.60);
                half aSoil   = saturate(zm.b * 1.25 + (nC.g - 0.5) * 0.35);
                half aYard   = saturate(zm.r * 1.10 + (nC.b - 0.5) * 0.30);
                half aLitter = saturate(gm.a * _LayerStrength.w * (0.70 + 0.55 * nC.r));
                half aWet    = saturate(zm.g * 1.15 * (0.65 + 0.6 * nC.g));
                half aScorch = saturate(gm.b * _LayerStrength.z * (0.70 + 0.55 * nB.g));
                half aDitch  = saturate(gm.g * _LayerStrength.y * (0.75 + 0.45 * nC.r));
                half aHalo   = saturate(gm.r * _LayerStrength.x * (0.80 + 0.40 * nC.g));

                half3 col = lerp(cGrass, cDry, aDry);
                col = lerp(col, cSoil, aSoil);
                col = lerp(col, cGravel, aYard);
                col = lerp(col, cLitter, aLitter);
                // damp mud: dark soil with a cooler brown cast
                half3 cWet = cSoil * half3(0.52, 0.56, 0.58);
                col = lerp(col, cWet, aWet);
                // scorch: charred earth
                half3 cScorch = cSoil * half3(0.26, 0.23, 0.21);
                col = lerp(col, cScorch, aScorch);
                // ditch: wet dark silt lining
                half3 cDitch = cSoil * half3(0.34, 0.35, 0.34);
                col = lerp(col, cDitch, aDitch);
                // road dust halo: compacted earth fading out into grass
                col = lerp(col, lerp(cSoil, cRoad, 0.5) * 0.98, aHalo);

                col *= _BaseColor.rgb;

                // ---------- normal ----------
                half3 nG = UnpackNormalScale(SAMPLE_TEXTURE2D(_GrassNormal, sampler_GrassNormal, uvG1), _NormalStrength);
                half3 nG2 = UnpackNormalScale(SAMPLE_TEXTURE2D(_GrassNormal, sampler_GrassNormal, uvG2), _NormalStrength);
                half3 nS = UnpackNormalScale(SAMPLE_TEXTURE2D(_SoilNormal, sampler_SoilNormal, uvS1), _NormalStrength * 1.25);
                half3 nMix = lerp(lerp(nG, nG2, 0.5), nS, saturate(aSoil + aWet + aScorch * 0.6 + aDitch + aHalo * 0.5));
                nMix = normalize(nMix + half3(0, 0, 0.35));

                half3 N = normalize(IN.normalWS);
                half3 T = normalize(half3(1, 0, 0) - N * N.x + half3(1e-4, 0, 0));
                half3 B = normalize(cross(N, T));
                half3 nWS = normalize(nMix.x * T + nMix.y * B + nMix.z * N);

                Light mainLight = GetMainLight(TransformWorldToShadowCoord(IN.positionWS));
                half ndl = saturate(dot(nWS, mainLight.direction));
                half atten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;
                half3 ambient = SampleSH(half3(0, 1, 0)) * _AmbientScale;

                half3 lit = col * (mainLight.color * (ndl * atten * 0.95) + ambient);

                // damp mud / ditch: slightly stronger rough sheen only where wet
                half3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));
                half3 H = normalize(mainLight.direction + V);
                half spec = pow(saturate(dot(nWS, H)), 22.0) * (0.02 + 0.10 * saturate(aWet + aDitch * 0.8));
                lit += mainLight.color * spec * atten;

                half4 outc = half4(lit, 1.0);
                outc.rgb = MixFog(outc.rgb, IN.fogFactor);
                return outc;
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
