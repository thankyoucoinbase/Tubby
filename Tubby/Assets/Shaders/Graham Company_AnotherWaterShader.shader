// Shader Graph (Built-In target, Lit, transparent premultiplied) water: two scrolling world-XZ normal maps, refracted
// opaque-scene colour, depth-based foam and edge fade, lit with the built-in Standard BRDF the way the Built-In
// target's passes do it.
Shader "Graham Company/AnotherWaterShader"
{
    Properties
    {
        Color_b652c64b9b0a4826a707c0a44589e11a ("Color", Color) = (1, 1, 1, 0)
        [NoScaleOffset] [Normal] Texture2D_7eff4c63afa4499d8c396efd4bf4baf6 ("Normal Map", 2D) = "bump" {}
        Vector1_111ba7498ad845238fd3e47c4cb15527 ("Normal Strength", Float) = 1
        Vector4_4e6871ac5d8d4359a7b8fc49a33734d7 ("Normal UV", Vector) = (1, 1, 0.1, 0)
        Vector4_27a9db8b824d495cb6e7c00f41c35a26 ("Normal UV2", Vector) = (1, 1, 0, 0)
        Vector1_a3f9d782a4564d519f9a84c642042f9c ("Smoothness", Range(0, 1)) = 0.99
        Vector1_2e7dbfe7e8f34beb9c6b0da88594d623 ("Metallic", Range(0, 1)) = 0.4
        Vector1_feb9bfde02b642f5b50f3b07a3116a7f ("Refraction", Float) = 0.1
        Vector1_022990783bf54baca63d2ac233351e87 ("Foam Depth", Float) = 1
        [NoScaleOffset] Texture2D_e33b1165196f44738292e9c56922108c ("Foam Texture", 2D) = "white" {}
        Color_27229410196545d28f4d3dd222f1e72e ("Foam Color", Color) = (1, 1, 1, 0)
        Vector4_3a21fc081f344589a414937003b43a34 ("Foam UV", Vector) = (0.1, 0.1, 0.1, 0)
        Vector1_172420c9dbf54cd3b1d2bbfc58080584 ("Foam Power", Float) = 2
        Vector1_b859d9ac731e452eae119e07a5a28e8f ("Depth Fade", Float) = 0.1
        [HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
        [HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
    }

    HLSLINCLUDE
    // The Shader Graph Built-In target renders multiview variants with mono matrices and no eye index; keep that
    #undef STEREO_MULTIVIEW_ON
    // Real constant buffers, as the Shader Graph Built-In target declares them
    #define UNITY_ENABLE_CBUFFER 1
    #define _SURFACE_TYPE_TRANSPARENT 1
    #define _ALPHAPREMULTIPLY_ON 1
    #include "UnityCG.cginc"
    #include "Lighting.cginc"
    #include "UnityPBSLighting.cginc"
    #include "AutoLight.cginc"

    CBUFFER_START(UnityPerMaterial)
        float4 Color_b652c64b9b0a4826a707c0a44589e11a;
        float4 Texture2D_7eff4c63afa4499d8c396efd4bf4baf6_TexelSize;
        float Vector1_111ba7498ad845238fd3e47c4cb15527;
        float4 Vector4_4e6871ac5d8d4359a7b8fc49a33734d7;
        float4 Vector4_27a9db8b824d495cb6e7c00f41c35a26;
        float Vector1_a3f9d782a4564d519f9a84c642042f9c;
        float Vector1_2e7dbfe7e8f34beb9c6b0da88594d623;
        float Vector1_feb9bfde02b642f5b50f3b07a3116a7f;
        float Vector1_022990783bf54baca63d2ac233351e87;
        float4 Texture2D_e33b1165196f44738292e9c56922108c_TexelSize;
        float4 Color_27229410196545d28f4d3dd222f1e72e;
        float4 Vector4_3a21fc081f344589a414937003b43a34;
        float Vector1_172420c9dbf54cd3b1d2bbfc58080584;
        float Vector1_b859d9ac731e452eae119e07a5a28e8f;
    CBUFFER_END

    #define _Color      Color_b652c64b9b0a4826a707c0a44589e11a
    #define _NormalMap  Texture2D_7eff4c63afa4499d8c396efd4bf4baf6
    #define _NormalStrength Vector1_111ba7498ad845238fd3e47c4cb15527
    #define _NormalUV   Vector4_4e6871ac5d8d4359a7b8fc49a33734d7
    #define _NormalUV2  Vector4_27a9db8b824d495cb6e7c00f41c35a26
    #define _Smoothness Vector1_a3f9d782a4564d519f9a84c642042f9c
    #define _Metallic   Vector1_2e7dbfe7e8f34beb9c6b0da88594d623
    #define _Refraction Vector1_feb9bfde02b642f5b50f3b07a3116a7f
    #define _FoamDepth  Vector1_022990783bf54baca63d2ac233351e87
    #define _FoamTex    Texture2D_e33b1165196f44738292e9c56922108c
    #define _FoamColor  Color_27229410196545d28f4d3dd222f1e72e
    #define _FoamUV     Vector4_3a21fc081f344589a414937003b43a34
    #define _FoamPower  Vector1_172420c9dbf54cd3b1d2bbfc58080584
    #define _DepthFade  Vector1_b859d9ac731e452eae119e07a5a28e8f

    UNITY_DECLARE_TEX2D(_NormalMap);
    UNITY_DECLARE_TEX2D(_FoamTex);
    UNITY_DECLARE_TEX2D(_CameraDepthTexture);
    UNITY_DECLARE_TEX2D(_CameraOpaqueTexture);

    // Varyings in the Built-In target's packed order.
    struct v2f
    {
        float4 pos : SV_POSITION;
    #if defined(LIGHTMAP_ON)
        float2 lightmapUV : TEXCOORD0;
    #else
        half3 sh : TEXCOORD0;
    #endif
        float4 tangentWS : TEXCOORD1;
        float4 fogCoord : TEXCOORD2;        // x: fog
        float4 _ShadowCoord : TEXCOORD3;
        float3 positionWS : TEXCOORD4;
        float3 normalWS : TEXCOORD5;
        UNITY_VERTEX_INPUT_INSTANCE_ID
        UNITY_VERTEX_OUTPUT_STEREO
    };

    float3 SampleNormal(float2 uv, float strength)
    {
        float3 n = UnpackNormal(UNITY_SAMPLE_TEX2D(_NormalMap, uv));
        return float3(n.xy * strength, lerp(1, n.z, saturate(strength)));
    }

    float SceneEyeDepth(float2 uv)
    {
        float raw = UNITY_SAMPLE_TEX2D(_CameraDepthTexture, UnityStereoTransformScreenSpaceTex(uv)).r;
        if (unity_OrthoParams.w == 1.0)
        {
        #if UNITY_REVERSED_Z
            raw = 1.0 - raw;
        #endif
            return lerp(_ProjectionParams.y, _ProjectionParams.z, raw);
        }
        return LinearEyeDepth(raw);
    }

    // The graph: refracted scene colour tinted by Color, foam where the scene is close behind the surface, alpha
    // fading in with depth. Fills the Standard surface (normal in world space).
    SurfaceOutputStandard WaterSurface(v2f i)
    {
        float3 positionWS = i.positionWS;
        float2 pixel = float2(i.pos.x, (_ProjectionParams.x < 0) ? (_ScreenParams.y - i.pos.y) : i.pos.y);
        float2 screenUV = pixel / _ScreenParams.xy;
        screenUV.y = 1.0 - screenUV.y;
        float surfaceDepth = mul(UNITY_MATRIX_VP, float4(positionWS, 1)).w;

        float3 n1 = SampleNormal(positionWS.xz * _NormalUV.xy + _Time.y * _NormalUV.zw, _NormalStrength);
        float3 n2 = SampleNormal(positionWS.xz * _NormalUV2.xy + _Time.y * _NormalUV2.zw, _NormalStrength);
        float3 normalTS = n1 + n2;
        normalTS = float3(normalTS.xy, n1.z * n2.z);
        normalTS *= rsqrt(max(dot(normalTS, normalTS), 1.175494351e-38));

        // Refract only where the refracted point lies behind the surface.
        float2 offset = normalTS.xy * _Refraction;
        float refract = surfaceDepth >= SceneEyeDepth(screenUV + offset) ? 0.0 : 1.0;
        float2 uv = screenUV + offset * refract;

        float3 scene = UNITY_SAMPLE_TEX2D(_CameraOpaqueTexture, UnityStereoTransformScreenSpaceTex(uv)).rgb * _Color.rgb;
        float depth = SceneEyeDepth(uv) - surfaceDepth;
        float foamTex = UNITY_SAMPLE_TEX2D(_FoamTex, positionWS.xz * _FoamUV.xy + _Time.y * _FoamUV.zw).r;
        float foam = pow(foamTex, _FoamPower) * (1.0 - saturate(depth / _FoamDepth));

        float crossSign = (i.tangentWS.w > 0.0 ? 1.0 : -1.0) * (unity_WorldTransformParams.w >= 0.0 ? 1.0 : -1.0);
        float3 bitangent = crossSign * cross(i.normalWS, i.tangentWS.xyz);
        float3 normalWS = mul(normalTS, float3x3(i.tangentWS.xyz, bitangent, i.normalWS));

        SurfaceOutputStandard o = (SurfaceOutputStandard)0;
        o.Albedo = lerp(scene, _FoamColor.rgb, foam);
        o.Normal = normalize(normalWS);
        o.Metallic = saturate(_Metallic);
        o.Smoothness = saturate(_Smoothness);
        o.Occlusion = 1;
        o.Alpha = saturate(depth / _DepthFade);
        return o;
    }

    v2f VertCommon(appdata_full v)
    {
        v2f o;
        UNITY_SETUP_INSTANCE_ID(v);
        UNITY_INITIALIZE_OUTPUT(v2f, o);
        UNITY_TRANSFER_INSTANCE_ID(v, o);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        o.pos = UnityObjectToClipPos(v.vertex);
        o.positionWS = mul(unity_ObjectToWorld, v.vertex).xyz;
        o.normalWS = UnityObjectToWorldNormal(v.normal);
        float3 tangentWS = mul((float3x3)unity_ObjectToWorld, v.tangent.xyz);
        o.tangentWS = float4(tangentWS * rsqrt(max(dot(tangentWS, tangentWS), 1.175494351e-38)), v.tangent.w);
        return o;
    }

    UnityGI WaterGI(v2f i, SurfaceOutputStandard o, float3 worldViewDir, half atten)
    {
        UnityGI gi;
        UNITY_INITIALIZE_OUTPUT(UnityGI, gi);
        gi.indirect.diffuse = 0;
        gi.indirect.specular = 0;
        gi.light.color = _LightColor0.rgb;
        gi.light.dir = _WorldSpaceLightPos0.xyz;
        UnityGIInput giInput;
        UNITY_INITIALIZE_OUTPUT(UnityGIInput, giInput);
        giInput.light = gi.light;
        giInput.worldPos = i.positionWS;
        giInput.worldViewDir = worldViewDir;
        giInput.atten = atten;
    #if defined(LIGHTMAP_ON)
        giInput.lightmapUV = float4(i.lightmapUV, 0, 0);
    #else
        giInput.lightmapUV = 0.0;
    #endif
    #if UNITY_SHOULD_SAMPLE_SH && !UNITY_SAMPLE_FULL_SH_PER_PIXEL && !defined(LIGHTMAP_ON)
        giInput.ambient = i.sh;
    #else
        giInput.ambient.rgb = 0.0;
    #endif
        giInput.probeHDR[0] = unity_SpecCube0_HDR;
        giInput.probeHDR[1] = unity_SpecCube1_HDR;
    #if defined(UNITY_SPECCUBE_BLENDING) || defined(UNITY_SPECCUBE_BOX_PROJECTION)
        giInput.boxMin[0] = unity_SpecCube0_BoxMin;
    #endif
    #ifdef UNITY_SPECCUBE_BOX_PROJECTION
        giInput.boxMax[0] = unity_SpecCube0_BoxMax;
        giInput.probePosition[0] = unity_SpecCube0_ProbePosition;
        giInput.boxMax[1] = unity_SpecCube1_BoxMax;
        giInput.boxMin[1] = unity_SpecCube1_BoxMin;
        giInput.probePosition[1] = unity_SpecCube1_ProbePosition;
    #endif
        LightingStandard_GI(o, giInput, gi);
        return gi;
    }
    ENDHLSL

    SubShader
    {
        Tags { "BuiltInMaterialType" = "Lit" "Queue" = "Transparent" "RenderType" = "Transparent" "ShaderGraphShader" = "true" "ShaderGraphTargetId" = "BuiltInLitSubTarget" }

        Pass
        {
            Name "BuiltIn Forward"
            Tags { "LightMode" = "ForwardBase" "SHADOWSUPPORT" = "true" }
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            ZTest LEqual
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile_fwdbase
            #pragma multi_compile _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS _ADDITIONAL_OFF
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _SHADOWS_SOFT
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma vertex vert
            #pragma fragment frag

            v2f vert(appdata_full v)
            {
                v2f o = VertCommon(v);
            #ifdef LIGHTMAP_ON
                o.lightmapUV = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
            #else
                #if UNITY_SHOULD_SAMPLE_SH && !UNITY_SAMPLE_FULL_SH_PER_PIXEL
                o.sh = 0;
                #ifdef VERTEXLIGHT_ON
                o.sh += Shade4PointLights(unity_4LightPosX0, unity_4LightPosY0, unity_4LightPosZ0,
                    unity_LightColor[0].rgb, unity_LightColor[1].rgb, unity_LightColor[2].rgb, unity_LightColor[3].rgb,
                    unity_4LightAtten0, o.positionWS, o.normalWS);
                #endif
                o.sh = ShadeSHPerVertex(o.normalWS, o.sh);
                #endif
            #endif
                UNITY_TRANSFER_LIGHTING(o, v.texcoord1.xy);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                SurfaceOutputStandard o = WaterSurface(i);
                float3 worldViewDir = normalize(UnityWorldSpaceViewDir(i.positionWS));
                UNITY_LIGHT_ATTENUATION(atten, i, i.positionWS)
                UnityGI gi = WaterGI(i, o, worldViewDir, atten);
                half4 c = LightingStandard(o, worldViewDir, gi);
                c.rgb += o.Emission;
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDHLSL
        }

        Pass
        {
            Name "BuiltIn ForwardAdd"
            Tags { "LightMode" = "ForwardAdd" "SHADOWSUPPORT" = "true" }
            Blend SrcAlpha One
            ColorMask RGB
            ZTest LEqual
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile_fwdadd_fullshadows
            #pragma multi_compile _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS _ADDITIONAL_OFF
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _SHADOWS_SOFT
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma vertex vert
            #pragma fragment frag
            #define UNITY_PASS_FORWARDADD

            v2f vert(appdata_full v)
            {
                v2f o = VertCommon(v);
                // Light-space position rides in fogCoord.yzw, as the Built-In target packs it.
            #if defined(POINT) || defined(SPOT) || defined(POINT_COOKIE)
                o.fogCoord.yzw = mul(unity_WorldToLight, float4(o.positionWS, 1)).xyz;
            #elif defined(DIRECTIONAL_COOKIE)
                o.fogCoord.yzw = float3(mul(unity_WorldToLight, float4(o.positionWS, 1)).xy, 1);
            #endif
                UNITY_TRANSFER_SHADOW(o, v.texcoord1.xy);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                SurfaceOutputStandard o = WaterSurface(i);
            #ifndef USING_DIRECTIONAL_LIGHT
                fixed3 lightDir = normalize(UnityWorldSpaceLightDir(i.positionWS));
            #else
                fixed3 lightDir = _WorldSpaceLightPos0.xyz;
            #endif
                float3 worldViewDir = normalize(UnityWorldSpaceViewDir(i.positionWS));
                UNITY_LIGHT_ATTENUATION(atten, i, i.positionWS)
                UnityGI gi;
                UNITY_INITIALIZE_OUTPUT(UnityGI, gi);
                gi.indirect.diffuse = 0;
                gi.indirect.specular = 0;
                gi.light.color = _LightColor0.rgb * atten;
                gi.light.dir = lightDir;
                // The add pass blends SrcAlpha One, so its colour is not premultiplied by alpha
                half oneMinusReflectivity;
                half3 specColor;
                o.Albedo = DiffuseAndSpecularFromMetallic(o.Albedo, o.Metallic, specColor, oneMinusReflectivity);
                half4 c = UNITY_BRDF_PBS(o.Albedo, specColor, oneMinusReflectivity, o.Smoothness, o.Normal, worldViewDir, gi.light, gi.indirect);
                c.a = o.Alpha;
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDHLSL
        }

        Pass
        {
            Name "BuiltIn Deferred"
            Tags { "LightMode" = "Deferred" }
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            ZTest LEqual
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 4.5
            #pragma multi_compile_instancing
            #pragma multi_compile_prepassfinal
            #pragma skip_variants FOG_LINEAR FOG_EXP FOG_EXP2
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _SHADOWS_SOFT
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ _MIXED_LIGHTING_SUBTRACTIVE
            #pragma multi_compile _ _GBUFFER_NORMALS_OCT
            #pragma vertex vert
            #pragma fragment frag

            v2f vert(appdata_full v)
            {
                v2f o = VertCommon(v);
            #ifdef LIGHTMAP_ON
                o.lightmapUV = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
            #elif UNITY_SHOULD_SAMPLE_SH && !UNITY_SAMPLE_FULL_SH_PER_PIXEL
                o.sh = ShadeSHPerVertex(o.normalWS, 0);
            #endif
                return o;
            }

            void frag(v2f i,
                out half4 outGBuffer0 : SV_Target0,
                out half4 outGBuffer1 : SV_Target1,
                out half4 outGBuffer2 : SV_Target2,
                out half4 outEmission : SV_Target3
            #if defined(SHADOWS_SHADOWMASK) && (UNITY_ALLOWED_MRT_COUNT > 4)
                , out half4 outShadowMask : SV_Target4
            #endif
                )
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                SurfaceOutputStandard o = WaterSurface(i);
                float3 worldViewDir = normalize(UnityWorldSpaceViewDir(i.positionWS));
                UnityGI gi;
                UNITY_INITIALIZE_OUTPUT(UnityGI, gi);
                gi.indirect.diffuse = 0;
                gi.indirect.specular = 0;
                gi.light.color = 0;
                gi.light.dir = half3(0, 1, 0);
                UnityGIInput giInput;
                UNITY_INITIALIZE_OUTPUT(UnityGIInput, giInput);
                giInput.light = gi.light;
                giInput.worldPos = i.positionWS;
                giInput.worldViewDir = worldViewDir;
                giInput.atten = 1;
            #if defined(LIGHTMAP_ON)
                giInput.lightmapUV = float4(i.lightmapUV, 0, 0);
            #else
                giInput.lightmapUV = 0.0;
            #endif
            #if UNITY_SHOULD_SAMPLE_SH && !UNITY_SAMPLE_FULL_SH_PER_PIXEL && !defined(LIGHTMAP_ON)
                giInput.ambient = i.sh;
            #else
                giInput.ambient.rgb = 0.0;
            #endif
                giInput.probeHDR[0] = unity_SpecCube0_HDR;
                giInput.probeHDR[1] = unity_SpecCube1_HDR;
            #if defined(UNITY_SPECCUBE_BLENDING) || defined(UNITY_SPECCUBE_BOX_PROJECTION)
                giInput.boxMin[0] = unity_SpecCube0_BoxMin;
            #endif
            #ifdef UNITY_SPECCUBE_BOX_PROJECTION
                giInput.boxMax[0] = unity_SpecCube0_BoxMax;
                giInput.probePosition[0] = unity_SpecCube0_ProbePosition;
                giInput.boxMax[1] = unity_SpecCube1_BoxMax;
                giInput.boxMin[1] = unity_SpecCube1_BoxMin;
                giInput.probePosition[1] = unity_SpecCube1_ProbePosition;
            #endif
                LightingStandard_GI(o, giInput, gi);
                outEmission = LightingStandard_Deferred(o, worldViewDir, gi, outGBuffer0, outGBuffer1, outGBuffer2);
            #if defined(SHADOWS_SHADOWMASK) && (UNITY_ALLOWED_MRT_COUNT > 4)
                outShadowMask = UnityGetRawBakedOcclusions(i.lightmapUV, i.positionWS);
            #endif
            #ifndef UNITY_HDR_ON
                outEmission.rgb = exp2(-outEmission.rgb);
            #endif
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" "SHADOWSUPPORT" = "true" }
            Blend One OneMinusSrcAlpha
            ColorMask 0
            ZTest LEqual
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma multi_compile_shadowcaster
            #pragma multi_compile _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma vertex vert
            #pragma fragment frag

            struct v2f_shadow
            {
                V2F_SHADOW_CASTER;
                float3 positionWS : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f_shadow vert(appdata_full v)
            {
                v2f_shadow o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f_shadow, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = mul(unity_ObjectToWorld, v.vertex).xyz;
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }

            half4 frag(v2f_shadow i) : SV_Target
            {
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDHLSL
        }
    }
    CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
    FallBack "Hidden/Shader Graph/FallbackError"
}
