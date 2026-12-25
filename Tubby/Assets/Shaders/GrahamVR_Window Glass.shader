// Fluted window glass: refracts and blurs the grab pass, frost, dust, cracks around script-set impacts and a frosted
// growing edge while the pane respawns. Ambient comes from light probes, or from a Bakery volume (BAKERY_VOLUME)
// through Bakery.cginc's volume textures; both sides of the pane are lit (back side at 35%).
Shader "GrahamVR/Window Glass"
{
    Properties
    {
        [Header(Fluted Glass)] _PatternTex ("Pattern (Imprint)", 2D) = "white" {}
        [Normal] _NormalMap ("Fluted Normal Map", 2D) = "bump" {}
        _PatternSize ("Pattern Size In Metres (x, y)", Vector) = (0.8999999761581421, 0.44999998807907104, 0, 0)
        _PatternStrength ("Pattern Strength", Range(0, 1)) = 0.3499999940395355
        _NormalStrength ("Bump Strength", Range(0, 2)) = 1
        _RefractionStrength ("Refraction Strength", Range(0, 0.10000000149011612)) = 0.02500000037252903
        _BlurStrength ("Blur Strength", Range(0, 10)) = 3
        [Header(Glass)] _Tint ("Body Tint", Color) = (0.949999988079071, 0.9700000286102295, 0.949999988079071, 1)
        _Transparency ("Transparency", Range(0, 1)) = 0.8999999761581421
        _MilkyColor ("Frost Colour", Color) = (0.8600000143051147, 0.8600000143051147, 0.8500000238418579, 1)
        _EdgeTint ("Edge Colour (pane sides)", Color) = (0.3199999928474426, 0.550000011920929, 0.44999998807907104, 1)
        _ReflectionStrength ("Reflection Strength", Range(0, 2)) = 1
        _Smoothness ("Smoothness", Range(0, 1)) = 0.8999999761581421
        _Specular ("Light Highlight Strength", Range(0, 4)) = 1.2000000476837158
        [Header(Privacy VIP)] [Toggle(GLASS_PRIVACY)] _GLASS_PRIVACY ("Privacy Glass (can't see in)", Float) = 0
        _PrivacyBlur ("Privacy Blur", Range(0, 40)) = 18
        _PrivacyFrost ("Privacy Frost", Range(0, 1)) = 0.3199999928474426
        _PrivacySmear ("Privacy Sideways Smear", Range(0.20000000298023224, 3)) = 1.7000000476837158
        [Header(Dirt)] _Dirt ("Dust and Smears", Range(0, 1)) = 0.25
        _DirtColor ("Dust Colour", Color) = (0.6200000047683716, 0.6000000238418579, 0.550000011920929, 1)
        _DirtScale ("Dirt Scale (per metre)", Float) = 1.2999999523162842
        [Header(Cracks)] _CrackColor ("Crack Colour", Color) = (0.949999988079071, 0.949999988079071, 0.9399999976158142, 1)
        _CrackWidth ("Crack Width (mm)", Range(0.20000000298023224, 4)) = 1.100000023841858
        _CrackOpacity ("Crack Opacity", Range(0, 1)) = 0.800000011920929
        _CrackGlint ("Crack Glint", Range(0, 3)) = 1.399999976158142
        _CrackRefraction ("Crack Refraction", Range(0, 0.05000000074505806)) = 0.012000000104308128
        _RadialCount ("Radial Cracks", Range(5, 24)) = 13
        _CrackLight ("Crack Minimum Light", Range(0, 1)) = 0.3499999940395355
        [Header(Lighting)] [Toggle(BAKERY_VOLUME)] _BAKERY_VOLUME ("Use Bakery Volume", Float) = 1
        _VolumeLighting ("Volume Lighting Strength", Range(0, 2)) = 1
        _ReflectionVolumeTint ("Reflections Take The Baked Light Colour", Range(0, 1)) = 0.699999988079071
        [HideInInspector] _VolumeMin ("Volume min", Vector) = (0, 0, 0, 0)
        [HideInInspector] _VolumeInvSize ("Volume Inv Size", Vector) = (1000001, 1000001, 1000001, 0)
        [Header(Respawn)] _RespawnFrost ("Growing Edge Frost", Range(0, 3)) = 1.2000000476837158
        [HideInInspector] _Respawn ("Respawn", Range(0, 1)) = 1
        [HideInInspector] _PaneSize ("Pane Size (m)", Vector) = (2, 2, 0, 0)
    }
    SubShader
    {
        Tags { "IgnoreProjector" = "True" "Queue" = "Transparent" "RenderType" = "Transparent" }
        LOD 200

        GrabPass { "_GrahamGlassGrab" }

        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma shader_feature_local BAKERY_VOLUME
            #pragma shader_feature_local GLASS_PRIVACY
            // Editor 6000.0.72 fails this pass with "top-level params outside of cbuffers" when the display
            // pre-transform cbuffer is declared; Quest eye textures are never pre-rotated, so leave it out.
            #undef UNITY_PRETRANSFORM_TO_DISPLAY_ORIENTATION

            #include "UnityStandardCoreForward.cginc"
            #include "Assets/Bakery/shader/Bakery.cginc"

            sampler2D _PatternTex;
            sampler2D _NormalMap;
            UNITY_DECLARE_SCREENSPACE_TEXTURE(_GrahamGlassGrab);
            float4 _GrahamGlassGrab_TexelSize;
            float4 _PatternSize;
            half _PatternStrength;
            half _NormalStrength;
            half _RefractionStrength;
            half _BlurStrength;
            half4 _Tint;
            half _Transparency;
            half4 _MilkyColor;
            half4 _EdgeTint;
            half _ReflectionStrength;
            half _Smoothness;
            half _Specular;
            half _PrivacyBlur;
            half _PrivacyFrost;
            half _PrivacySmear;
            half _Dirt;
            half4 _DirtColor;
            half _DirtScale;
            half4 _CrackColor;
            half _CrackWidth;
            half _CrackOpacity;
            half _CrackGlint;
            half _CrackRefraction;
            half _RadialCount;
            half _CrackLight;
            half _VolumeLighting;
            half _ReflectionVolumeTint;
            half _RespawnFrost;
            half _Respawn;
            float4 _PaneSize;
            // Set by script: xy = hit point on the pane (metres), z = crack radius (0 = none), w = random seed.
            float4 _Impacts[8];
            float _ImpactCount;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;   // r = pane side faces
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 grabPos : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                float3 normal : TEXCOORD3;
                float3 axisX : TEXCOORD4;
                float3 axisY : TEXCOORD5;
                half edge : TEXCOORD6;
                UNITY_FOG_COORDS(7)
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.grabPos = ComputeGrabScreenPos(o.pos);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.axisX = UnityObjectToWorldDir(float3(1, 0, 0));
                o.axisY = UnityObjectToWorldDir(float3(0, 1, 0));
                o.uv = v.uv;
                o.edge = v.color.r;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float wgHash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float wgHash1(float x)
            {
                return frac(sin(x * 127.1) * 43758.5453);
            }

            float wgNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(wgHash(i), wgHash(i + float2(1, 0)), f.x),
                            lerp(wgHash(i + float2(0, 1)), wgHash(i + float2(1, 1)), f.x), f.y);
            }

            float wgFbm(float2 p)
            {
                return wgNoise(p) * 0.5 + wgNoise(p * 2.03 + 17.1) * 0.25;
            }

            // One impact: radial spokes with branches, concentric rings, a crushed centre, the glint phase of the
            // nearest crack and a refraction push. m = point on the pane in metres.
            void wgImpact(float4 imp, float2 m, float crackWidth, float grain, float glintPhase,
                          out float crack, out float crush, out float glint, out float refr)
            {
                crack = 0;
                crush = 0;
                glint = 0;
                refr = 0;
                float2 d = m - imp.xy;
                float r = length(d);
                if (r > imp.z || imp.z <= 0)
                    return;

                float t = r / imp.z;
                float spokes = floor(wgHash1(imp.w) * 5 + _RadialCount);
                float around = atan2(d.y, d.x) * UNITY_INV_TWO_PI + 0.5;
                float jitter = (wgFbm(float2(r * 9, imp.w * 7)) - 0.5) * 0.55 + (wgNoise(float2(r * 40, imp.w)) - 0.5) * 0.08;
                float w = crackWidth * (1.6 - 1.15 * t);

                float s = around * spokes + wgHash1(imp.w + 3.1) + jitter;
                float spoke = floor(s + 0.5);
                float spokeLen = (wgHash1(spoke * 1.37 + imp.w) * 0.55 + 0.45) * imp.z;
                float offR = r * ((frac(s + 0.5) - 0.5) / spokes);
                float arc = offR * UNITY_TWO_PI;
                float inside = step(r, spokeLen);
                float lines = (1 - smoothstep(w * 0.5, w, abs(arc))) * inside;

                float s2 = jitter * 1.7 + (spokes * around * 2 + wgHash1(imp.w + 9.7));
                float arc2 = r * (abs(frac(s2 + 0.5) - 0.5) / (spokes * 2)) * UNITY_TWO_PI;
                float branch = step(0.62, wgHash1(floor(s2 + 0.5) * 3.11 + imp.w)) * step(r, spokeLen * 0.75) * step(imp.z * 0.18, r);
                lines = max(branch * (1 - smoothstep(w * 0.3, w * 0.7, arc2)), lines);

                float rc = log2(max(r, 1e-4) / (imp.z * 0.07)) / log2(1.75) + wgHash1(floor(s) * 2.3 + imp.w) * 0.7;
                float ring = floor(rc + 0.5);
                float ringDist = r * abs(frac(rc + 0.5) - 0.5);
                float rings = step(0.35, wgHash1(floor(s) * 5.1 + ring * 1.9 + imp.w)) * step(t, 0.78) * step(0.5, rc);
                rings *= 1 - smoothstep(w * 0.35, w * 0.8, ringDist * log(1.75));

                crush = grain * (1 - smoothstep(imp.z * 0.036, imp.z * 0.06, r));
                float glintSeed = wgHash1(spoke * 7.7 + ring * 3.3 + imp.w);
                glint = pow(max(sin(glintSeed * 40 + glintPhase), 0), 3);
                float falloff = (1 - smoothstep(0, w * 6, abs(arc))) * inside;
                refr = (1 - t) * (glintSeed - 0.5) + sign(offR) * falloff * (wgHash1(spoke + imp.w) - 0.5) * 2;
                crack = max(max(rings, lines), 0);
            }

            half4 frag(v2f i, half facing : VFACE) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 normal = normalize(i.normal) * (facing > 0 ? 1 : -1);
                float2 m = i.uv * _PaneSize.xy;
                float2 patternUV = m / max(_PatternSize.xy, 0.01);

                half3 bump = UnpackNormal(tex2D(_NormalMap, patternUV));
                bump.xy *= _NormalStrength;
                bump = lerp(bump, half3(0, 0, 1), i.edge);
                float3 n = normalize(bump.x * i.axisX + bump.y * i.axisY + bump.z * normal);
                half pattern = tex2D(_PatternTex, patternUV).r;

                float crackWidth = _CrackWidth * 0.001;
                float grain = wgNoise(m * 900) * 0.45 + 0.55;
                float glintPhase = dot(viewDir, float3(9, 13, 7));
                float crackMask = 0;
                float crushMask = 0;
                float refrSum = 0;
                float glint = 0;
                int impactCount = (int)_ImpactCount;
                for (int k = 0; k < 8; k++)
                {
                    if (k >= impactCount)
                        break;
                    float c, cr, g, rf;
                    wgImpact(_Impacts[k], m, crackWidth, grain, glintPhase, c, cr, g, rf);
                    if (c > crackMask)
                        glint = g;
                    crackMask = max(crackMask, c);
                    crushMask = max(crushMask, cr);
                    refrSum += rf;
                }

                float2 grabUV = i.grabPos.xy / i.grabPos.w + (bump.xy * _RefractionStrength + float2(refrSum, refrSum * 0.6) * _CrackRefraction);
            #ifdef GLASS_PRIVACY
                half2 blurScale = lerp(half2(0.6, 0.75), half2(1.4, 1.35), 1 - pattern);
                float2 st = (blurScale.x * _BlurStrength * (crushMask * 3 + 1) + _PrivacyBlur) * _GrahamGlassGrab_TexelSize.xy * blurScale.y;
                float spin = wgHash(m * 157.3) * UNITY_TWO_PI;
                half3 grab = 0;
                for (int tap = 0; tap < 12; tap++)
                {
                    float a = spin + tap * (UNITY_TWO_PI / 12);
                    float radius = 0.3 + 0.7 * frac(tap * 0.618034);
                    grab += UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV + float2(cos(a) * _PrivacySmear, sin(a)) * st * (radius * float2(1, 0.6))).rgb;
                }
                grab /= 12;
                half opacity = saturate(1 - _Transparency + _PrivacyFrost);
            #else
                float2 st = lerp(0.6, 1.4, 1 - pattern) * _BlurStrength * (crushMask * 3 + 1) * _GrahamGlassGrab_TexelSize.xy;
                half3 grab = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV).rgb * 0.2
                           + (UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV + float2(st.x, 0)).rgb + UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV - float2(st.x, 0)).rgb) * 0.15
                           + (UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV + float2(st.x * 2, 0)).rgb + UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV - float2(st.x * 2, 0)).rgb) * 0.1
                           + (UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV + float2(0, st.y)).rgb + UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV - float2(0, st.y)).rgb) * 0.075
                           + (UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV + st).rgb + UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrahamGlassGrab, grabUV - st).rgb) * 0.075;
                half opacity = 1 - _Transparency;
            #endif

                float2 dirtM = m * _DirtScale;
                float dirt = saturate((wgFbm(dirtM * 3) * 0.6 + wgFbm(dirtM * float2(6, 0.7)) * 0.4 - 0.45) * 2.2 + saturate(1 - i.uv.y * 2.2) * 0.35) * _Dirt;
                half rough = saturate(dirt * 0.45 + (1 - _Smoothness));

            #ifdef BAKERY_VOLUME
                bool isGlobal = _VolumeInvSize.x > 1000000; // ~inf: no local volume, use the global one
                float3 lpUV = (i.worldPos - (isGlobal ? _GlobalVolumeMin : _VolumeMin)) * (isGlobal ? _GlobalVolumeInvSize : _VolumeInvSize);
                half4 tex0 = _Volume0.Sample(sampler_Volume0, lpUV);
                half4 tex1 = _Volume1.Sample(sampler_Volume0, lpUV);
                half4 tex2 = _Volume2.Sample(sampler_Volume0, lpUV);
                half3 l1 = tex1.xyz * normal.x + tex2.xyz * normal.y + half3(tex0.w, tex1.w, tex2.w) * normal.z;
                half3 ambient = max(tex0.xyz + l1, 0) * _VolumeLighting + max(tex0.xyz - l1, 0) * _VolumeLighting * 0.35;
            #else
                half3 ambient = max(ShadeSH9(half4(normal, 1)), 0) + max(ShadeSH9(half4(-normal, 1)), 0) * 0.35;
            #endif

                half3 env = DecodeHDR(UNITY_SAMPLE_TEXCUBE_LOD(unity_SpecCube0, reflect(-viewDir, n), rough * 6), unity_SpecCube0_HDR) * _ReflectionStrength;
                half3 lumaW = half3(0.2126, 0.7152, 0.0722);
                half3 ambientHue = ambient / max(dot(ambient, lumaW), 0.001);
                env = lerp(env, dot(env, lumaW) * ambientHue, _ReflectionVolumeTint);

                float3 halfDir = normalize(normalize(_WorldSpaceLightPos0.xyz) + viewDir);
                half smooth = 1 - rough;
                half spec = smooth * (pow(saturate(dot(n, halfDir)), lerp(16, 900, smooth)) * _Specular);
                half fresnel = lerp(0.043, 1, pow(1 - min(abs(dot(n, viewDir)), 1), 5));

                half3 body = grab * _Tint.rgb;
                body = lerp(body, body * lerp(0.75, 1.15, pattern), _PatternStrength);
                half3 milky = ambient * _MilkyColor.rgb;
                body = lerp(body, _MilkyColor.rgb * ambient, opacity);
                body = lerp(body, _EdgeTint.rgb * (ambient + 0.1) + grab * 0.15, i.edge * 0.85);
                half3 col = lerp(body, _DirtColor.rgb * ambient, dirt * 0.5);

                half3 crackCol = _CrackColor.rgb * max(ambient * 1.4, _CrackLight) + env * 0.4;
                col = lerp(col, crackCol * (glint * _CrackGlint + 0.55) + glint * (spec * _LightColor0.rgb * 2), crackMask * _CrackOpacity);
                half3 crushCol = max(ambient * 1.6, _CrackLight) * _CrackColor.rgb;
                col = lerp(col, crushCol * (wgNoise(m * 400) * 0.4 + 0.7), crushMask * 0.92);
                col = lerp(col, env, fresnel);
                col += _LightColor0.rgb * spec;

                half alpha = 1;
                if (_Respawn < 0.999)
                {
                    float2 toEdge = min(_PaneSize.xy - i.uv * _PaneSize.xy, m);
                    float edgeDist = min(toEdge.x, toEdge.y);
                    edgeDist += (wgNoise(m * 22) - 0.5) * 0.07;
                    edgeDist += (wgNoise(m * 90) - 0.5) * 0.015;
                    float growFront = _Respawn * (min(_PaneSize.x, _PaneSize.y) * 0.5 + 0.1);
                    float grown = smoothstep(growFront - 0.012, growFront, edgeDist);
                    float frostBand = smoothstep(growFront - 0.06, growFront, edgeDist) * (1 - grown);
                    col = lerp(col, env * 0.3 + milky * 1.6, saturate(frostBand * _RespawnFrost));
                    alpha = 1 - grown;
                }
                UNITY_APPLY_FOG(i.fogCoord, col);
                return half4(col, alpha);
            }
            ENDCG
        }
    }
}
