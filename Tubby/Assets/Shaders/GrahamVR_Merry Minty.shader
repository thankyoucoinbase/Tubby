// Hard mint candy: Standard surface with value-noise sugar streaks seen through the surface, Voronoi sugar crystals
// (frost crust on cell edges, tilted facet normals, glints), a reflective coat, an iridescent rim and a shimmer sweep
// along object X.
Shader "GrahamVR/Merry Minty"
{
    Properties
    {
        _Color ("Candy Colour", Color) = (0.05, 0.85, 0.7, 1)
        _DeepColor ("Inner Colour", Color) = (0, 0.35, 0.38, 1)
        _InnerGlow ("Inner Glow", Range(0, 2)) = 0.6
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Strength", Range(0, 2)) = 0.25
        _Smoothness ("Smoothness", Range(0, 1)) = 0.9
        [Header(Sugar Crystals)] _CrystalDensity ("Crystal Density", Float) = 22
        _CrystalTilt ("Crystal Tilt", Range(0, 1)) = 0.45
        _FrostColor ("Frost Colour", Color) = (0.9, 1, 1, 1)
        _FrostAmount ("Frost Crust", Range(0, 1)) = 0.45
        _GlintColor ("Glint Colour", Color) = (0.85, 1, 1, 1)
        _GlintStrength ("Glint Brightness", Range(0, 20)) = 8
        _GlintSharpness ("Glint Sharpness", Range(8, 400)) = 120
        [Header(Coat)] _CoatStrength ("Coat Reflection", Range(0, 2)) = 1.1
        _FresnelPower ("Coat Fresnel Power", Range(1, 8)) = 3.5
        _IridStrength ("Iridescent Rim", Range(0, 1)) = 0.35
        [Header(Pulled Sugar Streaks)] _StreakColor ("Streak Colour", Color) = (0.75, 1, 0.95, 1)
        _StreakAmount ("Streak Strength", Range(0, 1)) = 0.35
        _StreakScale ("Streak Scale", Float) = 1.5
        _StreakDepth ("Streak Depth", Range(0, 0.5)) = 0.2
        [Header(Shimmer Sweep)] _ShimmerColor ("Shimmer Colour", Color) = (0.8, 1, 1, 1)
        _ShimmerStrength ("Shimmer Strength", Range(0, 3)) = 0.9
        _ShimmerSpeed ("Shimmer Speed", Float) = 0.35
        _ShimmerWidth ("Shimmer Width", Range(0.02, 1)) = 0.12
        _ShimmerAxisMin ("Shimmer Start (object X)", Float) = -3.5
        _ShimmerAxisMax ("Shimmer End (object X)", Float) = 1.1
    }
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }
        LOD 300

        CGPROGRAM
        #pragma surface surf Standard vertex:vert fullforwardshadows
        #pragma target 3.0

        sampler2D _BumpMap;
        half4 _Color, _DeepColor, _FrostColor, _GlintColor;
        half _InnerGlow, _BumpScale, _Smoothness, _CrystalDensity, _CrystalTilt, _FrostAmount;
        half _GlintStrength, _GlintSharpness, _CoatStrength, _FresnelPower, _IridStrength;
        half4 _StreakColor, _ShimmerColor;
        half _StreakAmount, _StreakScale, _StreakDepth;
        half _ShimmerStrength, _ShimmerSpeed, _ShimmerWidth, _ShimmerAxisMin, _ShimmerAxisMax;

        struct Input
        {
            float2 uv_BumpMap;
            float3 viewDir;
            float3 worldRefl;
            INTERNAL_DATA
            float3 objPos;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.objPos = v.vertex.xyz;
        }

        float hash13(float3 p)
        {
            return frac(sin(dot(p, float3(12.9898, 78.233, 37.719))) * 43758.5453);
        }

        float3 hash33(float3 p)
        {
            float3 q = float3(dot(p, float3(127.1, 311.7, 74.7)),
                              dot(p, float3(269.5, 183.3, 246.1)),
                              dot(p, float3(113.5, 271.9, 124.6)));
            return frac(sin(q) * 43758.5453);
        }

        float valueNoise(float3 p)
        {
            float3 i = floor(p);
            float3 f = frac(p);
            float3 u = f * f * (3.0 - 2.0 * f);
            return lerp(lerp(lerp(hash13(i), hash13(i + float3(1, 0, 0)), u.x),
                             lerp(hash13(i + float3(0, 1, 0)), hash13(i + float3(1, 1, 0)), u.x), u.y),
                        lerp(lerp(hash13(i + float3(0, 0, 1)), hash13(i + float3(1, 0, 1)), u.x),
                             lerp(hash13(i + float3(0, 1, 1)), hash13(i + float3(1, 1, 1)), u.x), u.y), u.z);
        }

        // Squared distances to the nearest and second-nearest feature point, and the nearest cell.
        void voronoi(float3 p, out float f1, out float f2, out float3 cell)
        {
            float3 i = floor(p);
            float3 f = frac(p);
            f1 = 8.0;
            f2 = 8.0;
            cell = 0;
            [unroll] for (int z = -1; z <= 1; z++)
            [unroll] for (int y = -1; y <= 1; y++)
            [unroll] for (int x = -1; x <= 1; x++)
            {
                float3 g = float3(x, y, z);
                float3 r = g + hash33(i + g) - f;
                float d = dot(r, r);
                if (d < f1) { f2 = f1; f1 = d; cell = i + g; }
                else if (d < f2) { f2 = d; }
            }
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float3 objCam = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1)).xyz;
            float3 viewObj = normalize(objCam - IN.objPos);

            // Streaks: three noise layers stepped into the candy along the view ray.
            float3 streakPos = IN.objPos * _StreakScale;
            float3 streakStep = -viewObj * _StreakDepth * _StreakScale;
            float streak = 0;
            [unroll] for (int s = 1; s <= 3; s++)
            {
                float3 q = (streakPos + streakStep * s) * float3(0.25, 3, 3) + 4.1 * s;
                streak += smoothstep(0.62, 0.8, valueNoise(q)) * (1.0 - 0.22 * s);
            }
            streak = min(streak, 1.0) * _StreakAmount;

            float f1, f2;
            float3 cell;
            voronoi(IN.objPos * _CrystalDensity, f1, f2, cell);
            float3 cellRand = hash33(cell + 3.1);

            float3 n = UnpackNormal(tex2D(_BumpMap, IN.uv_BumpMap));
            n.xy = n.xy * _BumpScale + (cellRand.xy * 2 - 1) * _CrystalTilt;
            n = normalize(n);
            o.Normal = n;

            float ndv = saturate(dot(n, normalize(IN.viewDir)));
            streak *= lerp(0.4, 1.0, ndv);

            float edge = saturate((sqrt(f2) - sqrt(f1)) * 4.0);
            float frost = (1.0 - edge) * _FrostAmount;
            float facet = lerp(0.3, 1.0, edge);

            float3 albedo = lerp(_Color.rgb, _DeepColor.rgb, ndv * 0.55);
            albedo = lerp(albedo, _StreakColor.rgb, streak);
            o.Albedo = lerp(albedo, _FrostColor.rgb, frost);
            o.Metallic = 0;
            o.Smoothness = lerp(_Smoothness, _Smoothness * 0.6, frost);

            float rim = 1.0 - ndv;
            float fresnel = pow(rim, _FresnelPower);

            half4 env = UNITY_SAMPLE_TEXCUBE_LOD(unity_SpecCube0, WorldReflectionVector(IN, o.Normal), 0);
            float3 coat = DecodeHDR(env, unity_SpecCube0_HDR) * _CoatStrength * (fresnel * 0.95 + 0.05);

            float3 glow = max(ShadeSH9(float4(0, 1, 0, 1)), 0.05) * _Color.rgb * _InnerGlow;
            float3 emission = glow * lerp(0.4, 1.0, rim * rim) + coat;

            float3 irid = 0.5 + 0.5 * cos(6.2832 * (fresnel * 2.2 + cellRand.z * 0.3 + float3(0, 0.33, 0.67)));
            emission += fresnel * lerp(1.0, irid, 0.6) * _IridStrength;

            // Glints: a random facet normal per crystal, lit by the main light and the viewer.
            float3 facetN = normalize(cellRand * 2 - 1);
            float3 lightObj = normalize(mul((float3x3)unity_WorldToObject, _WorldSpaceLightPos0.xyz));
            float3 h = normalize(lightObj + viewObj);
            float3 glint = pow(saturate(dot(facetN, h)), _GlintSharpness) * _LightColor0.rgb
                         + pow(saturate(dot(facetN, viewObj)), _GlintSharpness * 0.5) * 0.35;
            glint *= step(0.55, cellRand.y) * _GlintColor.rgb * _GlintStrength;
            emission += glint * facet;

            float along = saturate((IN.objPos.x - _ShimmerAxisMin) / (_ShimmerAxisMax - _ShimmerAxisMin));
            float sweep = frac(_Time.y * _ShimmerSpeed) * 1.6 - 0.3;
            float band = (along - sweep) / _ShimmerWidth;
            emission += exp(-band * band) * _ShimmerColor.rgb * _ShimmerStrength * lerp(0.25, 1.0, pow(rim, 1.5));

            o.Emission = emission;
        }
        ENDCG
    }
    FallBack "Standard"
}
