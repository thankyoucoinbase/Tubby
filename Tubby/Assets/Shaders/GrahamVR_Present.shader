Shader "GrahamVR/Present"
{
    Properties
    {
        [NoScaleOffset] _MaskMap ("Mask (R ribbon, B edge, A AO)", 2D) = "black" {}
        [NoScaleOffset] _PatternTex ("Prints (R stickers, G snowflakes, B snow, A stars)", 2D) = "black" {}
        [NoScaleOffset] [Normal] _NormalMap ("Normal", 2D) = "bump" {}
        _NormalStrength ("Normal strength", Range(0, 2)) = 1
        [NoScaleOffset] [Normal] _DetailNormal ("Paper detail normal", 2D) = "bump" {}
        _DetailNormalTiling ("Paper detail tiling", Float) = 2
        _DetailNormalStrength ("Paper detail strength", Range(0, 2)) = 0.800000011920929
        [Header(Colours)] _PaperColor ("Paper", Color) = (0.699999988079071, 0.09000000357627869, 0.11999999731779099, 1)
        _RibbonColor ("Ribbon", Color) = (0.18000000715255737, 0.6800000071525574, 0.23999999463558197, 1)
        _PatternColor ("Pattern", Color) = (1, 0.75, 0.6499999761581421, 1)
        [Enum(Stickers,0,Stripes,1,Snow,2,Snowflakes,3,Plain,4,Stars,5)] _PatternType ("Pattern type", Float) = 0
        _PatternScale ("Pattern scale", Range(0.25, 4)) = 1
        _PatternStrength ("Pattern strength", Range(0, 1)) = 0.6000000238418579
        _EdgeStrength ("Edge highlight", Range(0, 1)) = 0.25
        _AOStrength ("Ambient occlusion", Range(0, 1)) = 1
        [Header(Surface)] _PaperSmoothness ("Paper smoothness", Range(0, 1)) = 0.5
        _PaperMetallic ("Paper metallic", Range(0, 1)) = 0.10000000149011612
        _RibbonSmoothness ("Ribbon smoothness", Range(0, 1)) = 0.8199999928474426
        _RibbonMetallic ("Ribbon metallic", Range(0, 1)) = 0.3499999940395355
        _PatternSmoothness ("Pattern smoothness", Range(0, 1)) = 0.8799999952316284
        _PatternMetallic ("Pattern metallic", Range(0, 1)) = 0.4000000059604645
        _ReflectionStrength ("Reflection", Range(0, 2)) = 1
        [Header(Frozen)] _Frozen ("Frozen", Range(0, 1)) = 0
        _FrostColor ("Frost colour", Color) = (0.800000011920929, 0.9100000262260437, 1, 1)
        _FrostScale ("Frost scale", Range(5, 120)) = 45
        _FrostCover ("Frost cover (extra reach; 0 = patchy)", Range(0, 1)) = 0
        [Header(Bloat)] _Bloat ("Bloat", Range(-1, 1)) = 0
        _BloatSquash ("Bloat squash", Range(0, 0.6000000238418579)) = 0.25
        _BloatBulge ("Bloat bulge", Range(0, 0.6000000238418579)) = 0.30000001192092896
        [Header(Snow)] _Snow ("Snow on top", Range(0, 1)) = 0
        _SnowColor ("Snow colour", Color) = (0.9300000071525574, 0.9599999785423279, 1, 1)
        _SnowSparkle ("Snow sparkle", Range(0, 1)) = 0.5
        [HideInInspector] _VolumeMin ("Volume Min", Vector) = (0, 0, 0, 1)
        [HideInInspector] _VolumeInvSize ("Volume Inv Size", Vector) = (1000001, 1000001, 1000001, 1)
        [Toggle(BAKERY_VOLUME)] _BAKERY_VOLUME ("Use Bakery volumes", Float) = 0
        [Toggle(BAKERY_MONOSH)] _BAKERY_MONOSH ("Bakery MonoSH lightmaps", Float) = 1
        [Toggle(BAKERY_SHNONLINEAR)] _BAKERY_SHNONLINEAR ("Bakery SH non-linear", Float) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        // Forward base, forward add and shadow caster only: the build ships no deferred or meta pass.
        #pragma surface surf Present vertex:vert fullforwardshadows addshadow exclude_path:deferred exclude_path:prepass nometa
        #pragma target 3.0
        #pragma multi_compile_instancing
        #pragma shader_feature_local BAKERY_VOLUME
        #pragma shader_feature_local BAKERY_MONOSH
        #pragma shader_feature_local BAKERY_SHNONLINEAR

        #include "UnityPBSLighting.cginc"
        // The surface analysis pass cannot parse Bakery's Texture2D/Texture3D code.
        #ifndef SHADER_TARGET_SURFACE_ANALYSIS
            #include "UnityStandardCoreForward.cginc"
            #include "Assets/Bakery/shader/Bakery.cginc"
        #endif

        sampler2D _MaskMap, _PatternTex, _NormalMap, _DetailNormal;
        half _NormalStrength, _DetailNormalTiling, _DetailNormalStrength;
        half4 _PaperColor, _RibbonColor, _PatternColor;
        half _PatternType, _PatternScale, _PatternStrength, _EdgeStrength, _AOStrength;
        half _PaperSmoothness, _PaperMetallic, _RibbonSmoothness, _RibbonMetallic, _PatternSmoothness, _PatternMetallic;
        half _ReflectionStrength;
        half _Frozen, _FrostScale, _FrostCover;
        half4 _FrostColor;
        float _Bloat, _BloatSquash, _BloatBulge;
        half _Snow, _SnowSparkle;
        half4 _SnowColor;

        struct Input
        {
            float2 uv_MaskMap;
            float3 objPos;
            float3 worldPos;
            float3 worldNormal;
            INTERNAL_DATA
        };

        // Hash without sine (Dave Hoskins), value noise on a smoothstep-weighted lattice.
        float presentHash(float3 p)
        {
            p = frac(p * 0.1031);
            p += dot(p, p.zyx + 31.32);
            return frac((p.x + p.y) * p.z);
        }

        float presentNoise(float3 p)
        {
            float3 i = floor(p);
            float3 f = frac(p);
            f = f * f * (3 - 2 * f);
            return lerp(lerp(lerp(presentHash(i), presentHash(i + float3(1, 0, 0)), f.x),
                             lerp(presentHash(i + float3(0, 1, 0)), presentHash(i + float3(1, 1, 0)), f.x), f.y),
                        lerp(lerp(presentHash(i + float3(0, 0, 1)), presentHash(i + float3(1, 0, 1)), f.x),
                             lerp(presentHash(i + float3(0, 1, 1)), presentHash(i + float3(1, 1, 1)), f.x), f.y), f.z);
        }

        // Bloat: bulge sideways and squash along the object's world-up axis; the normal takes the inverse scale.
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float shrink = max(min(_Bloat, 0) + 1, 0);
            float grow = max(_Bloat, 0);
            float bulge = grow * _BloatBulge + 1;
            float squash = 1 - grow * _BloatSquash;
            float3 up = normalize(mul((float3x3)unity_WorldToObject, float3(0, 1, 0)));
            float along = dot(v.vertex.xyz, up);
            float3 pos = ((v.vertex.xyz - up * along) * bulge + up * (along * squash)) * shrink;
            float normalAlong = dot(v.normal, up);
            v.normal = normalize(up * (normalAlong / max(squash, 0.05)) + (v.normal - up * normalAlong) / bulge);
            v.vertex.xyz = pos;
            o.objPos = pos;
        }

        // Bakery's L1 Geomerics evaluation, guarded against zero L0 and zero-length L1.
        float presentGeomerics(float L0, float3 L1, float3 n)
        {
            float3 R1 = 0.5f * L1;
            float lenR1 = length(R1);
            float q = dot(normalize(R1 + 1e-6f), n) * 0.5 + 0.5;
            float ratio = lenR1 / max(L0, 1e-5f);
            float p = 1.0f + 2.0f * ratio;
            float a = (1.0f - ratio) / (1.0f + ratio);
            return L0 * (a + (1.0f - a) * (p + 1.0f) * pow(max(q, 1e-5f), p));
        }

        float3 presentGeomericsSIMD(float3 L0, float3x3 L1s, float3 n)
        {
            float3 L0inv = 1.0f / max(L0, 1e-5f);
            float3x3 R1s = 0.5f * L1s;
            float3 lenR1s = float3(length(R1s[0]), length(R1s[1]), length(R1s[2]));
            float3 qs = float3(dot(normalize(R1s[0] + 1e-6f), n), dot(normalize(R1s[1] + 1e-6f), n),
                               dot(normalize(R1s[2] + 1e-6f), n)) * 0.5 + 0.5;
            float3 ps = 1.0f + 2.0f * lenR1s * L0inv;
            float3 as = (1.0f - lenR1s * L0inv) * rcp(1.0f + lenR1s * L0inv);
            return L0 * (as + (1.0f - as) * (ps + 1.0f) * pow(max(qs, 1e-5f), ps));
        }

        inline half4 LightingPresent(SurfaceOutputStandard s, half3 viewDir, UnityGI gi)
        {
            return LightingStandard(s, viewDir, gi);
        }

        inline void LightingPresent_GI(SurfaceOutputStandard s, UnityGIInput data, inout UnityGI gi)
        {
        #if defined(BAKERY_VOLUME) && !defined(SHADER_TARGET_SURFACE_ANALYSIS)
            bool isGlobal = _VolumeInvSize.x > 1000000; // ~inf
            float3 lpUV = (data.worldPos - (isGlobal ? _GlobalVolumeMin : _VolumeMin)) * (isGlobal ? _GlobalVolumeInvSize : _VolumeInvSize);
            float4 tex0 = _Volume0.Sample(sampler_Volume0, lpUV);
            float4 tex1 = _Volume1.Sample(sampler_Volume0, lpUV);
            float4 tex2 = _Volume2.Sample(sampler_Volume0, lpUV);
            float3 L0 = tex0.xyz;
            float3 L1x = tex1.xyz;
            float3 L1y = tex2.xyz;
            float3 L1z = float3(tex0.w, tex1.w, tex2.w);
            LightingStandard_GI(s, data, gi);
            gi.indirect.diffuse = presentGeomericsSIMD(L0, float3x3(
                float3(L1x.r, L1y.r, L1z.r),
                float3(L1x.g, L1y.g, L1z.g),
                float3(L1x.b, L1y.b, L1z.b)), s.Normal) * s.Occlusion;
        #else
            LightingStandard_GI(s, data, gi);
        #endif
        #if defined(LIGHTMAP_ON) && defined(BAKERY_MONOSH) && !defined(BAKERY_VOLUME) && !defined(SHADER_TARGET_SURFACE_ANALYSIS)
            float2 lmUV = data.lightmapUV.xy;
            float3 L0 = DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, lmUV));
            float3 nL1 = UNITY_SAMPLE_TEX2D_SAMPLER(unity_LightmapInd, unity_Lightmap, lmUV).xyz * 2 - 1;
            float3 L1x = nL1.x * L0 * 2;
            float3 L1y = nL1.y * L0 * 2;
            float3 L1z = nL1.z * L0 * 2;
            float3 n = s.Normal;
            float3 sh = L0 + n.x * L1x + n.y * L1y + n.z * L1z;
            #ifdef BAKERY_SHNONLINEAR
                float lumaSH = presentGeomerics(dot(L0, 1), float3(dot(L1x, 1), dot(L1y, 1), dot(L1z, 1)), n);
                float regularLumaSH = dot(sh, 1);
                sh *= lerp(1, lumaSH / max(regularLumaSH, 1e-5f), saturate(regularLumaSH * 16));
            #endif
            gi.indirect.diffuse = max(sh, 0.0) * s.Occlusion;
        #endif
            gi.indirect.specular *= _ReflectionStrength;
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float2 uv = IN.uv_MaskMap;
            float3 viewDir = normalize(_WorldSpaceCameraPos - IN.worldPos);
            half3 mask = tex2D(_MaskMap, uv).rba; // ribbon, edge, AO
            half4 prints = tex2D(_PatternTex, uv * _PatternScale);

            float stripeT = (uv.x + uv.y) * _PatternScale * 6;
            float stripeAA = max(fwidth(stripeT), 1e-4);
            float stripes = smoothstep(0.25 + stripeAA, 0.25 - stripeAA, abs(frac(stripeT) - 0.5));
            half pattern = _PatternType < 0.5 ? prints.r
                         : _PatternType < 1.5 ? stripes
                         : _PatternType < 2.5 ? prints.b
                         : _PatternType < 3.5 ? prints.g
                         : _PatternType > 4.5 ? prints.a : 0;

            half paper = 1 - mask.r;
            half patternAmount = paper * _PatternStrength * pattern;
            half3 albedo = lerp(lerp(_PaperColor.rgb, _PatternColor.rgb, patternAmount), _RibbonColor.rgb, mask.r);

            // Fold edges: where the vertex normal turns fast for its world-space footprint.
            float3 vertexNormal = WorldNormalVector(IN, float3(0, 0, 1));
            float objScale = length(float3(unity_ObjectToWorld[0].x, unity_ObjectToWorld[1].x, unity_ObjectToWorld[2].x));
            float edge = saturate((length(fwidth(vertexNormal)) / max(length(fwidth(IN.worldPos)), 1e-5) * objScale - 1.2) * 0.2);
            edge = max(edge, mask.g);
            albedo = lerp(albedo, saturate(albedo * 1.35 + 0.06), saturate(edge * _EdgeStrength));

            half smoothness = lerp(lerp(_PaperSmoothness, _PatternSmoothness, patternAmount), _RibbonSmoothness, mask.r);
            half metallic = lerp(lerp(_PaperMetallic, _PatternMetallic, patternAmount), _RibbonMetallic, mask.r);

            half3 n1 = UnpackNormal(tex2D(_NormalMap, uv));
            half3 detail = UnpackNormal(tex2D(_DetailNormal, uv * _DetailNormalTiling));
            float3 normal = normalize(float3(n1.xy * _NormalStrength + detail.xy * paper * _DetailNormalStrength, n1.z * detail.z));

            if (_Frozen > 0.001)
            {
                float3 fp = IN.objPos * objScale * (_FrostScale * 0.2);
                float frostNoise = presentNoise(fp) * 0.55 + presentNoise(fp * 2.3 + 17) * 0.3 + presentNoise(fp * 6.1 + 3) * 0.15;
                float reach = (edge * 1.1 + saturate((1 - mask.b) * 2) * 0.8) * (1 - 0.7 * mask.r) + _FrostCover * 1.2;
                float frostEdge = smoothstep(0.35, 0.8, reach + 0.12 + (frostNoise - 0.5) * 0.9);
                float streak = smoothstep(0.66, 0.78, presentNoise(float3(uv * float2(150, 9), 5)) * 0.7
                                                    + presentNoise(float3(uv * float2(400, 30), 9)) * 0.3);
                float cover = smoothstep(0.35, 0.6, _FrostCover * 0.5 + frostNoise) * streak * lerp(0.15, 1, mask.r) * 0.9;
                float frost = max(cover, frostEdge) * _Frozen;
                float grain = presentNoise(fp * 14);
                albedo = lerp(albedo, albedo * 0.75 + _FrostColor.rgb * 0.3, _Frozen * 0.35);
                albedo = lerp(albedo, _FrostColor.rgb * (grain * 0.24 + 0.88), frost * (grain * 0.25 + 0.75));
                smoothness = lerp(smoothness, grain * 0.35 + 0.35, frost);
                metallic = lerp(metallic, 0, frost);
                normal = normalize(lerp(normal, float3(0, 0, 1), frost * 0.6));
            }

            half occlusion = lerp(1, mask.b, _AOStrength);
            half3 emission = 0;

            if (_Snow > 0.001)
            {
                float up = normalize(lerp(vertexNormal, WorldNormalVector(IN, normal), 0.3)).y;
                float3 sp = IN.objPos * objScale;
                float drift = presentNoise(sp * 9) * 0.6 + presentNoise(sp * 31) * 0.4;
                float snowLine = (drift - 0.5) * 0.3 + (1.02 - 0.67 * _Snow);
                float snow = smoothstep(snowLine, snowLine + 0.12, up);
                float thin = 1 - saturate(_Snow * 1.6);
                float patches = presentNoise(sp * 14) * 0.55 + presentNoise(sp * 47) * 0.3 + presentNoise(sp * 150) * 0.15;
                snow *= smoothstep(thin, thin + 0.18, patches);
                float sparkle = presentHash(floor(sp * 160) + floor(viewDir * 7)) >= 0.985;
                albedo = lerp(albedo, _SnowColor.rgb * (drift * 0.08 + 0.92), snow);
                smoothness = lerp(smoothness, 0.25, snow);
                metallic = lerp(metallic, 0, snow);
                occlusion = lerp(occlusion, 1, snow * 0.7);
                normal = normalize(lerp(normal, float3(0, 0, 1), snow * 0.8));
                emission = sparkle * _SnowColor.rgb * snow * _SnowSparkle * 0.6;
            }

            o.Albedo = albedo;
            o.Normal = normal;
            o.Smoothness = smoothness;
            o.Metallic = metallic;
            o.Occlusion = occlusion;
            o.Emission = emission;
            o.Alpha = 1;
        }
        ENDCG
    }
    Fallback "Diffuse"
}
