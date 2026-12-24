// Bakery Standard (Assets/Bakery/shader/BakeryStandard.shader) with Tubby's fur effects added in TubbyFur.cginc:
// colour map tint, corruption, nebula, New Year, cubemap, Christmas and frozen looks, the dead/gore overlay and the
// dithered near-camera fade.
Shader "Graham Company/Tubby Fur"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _MainTex ("Albedo", 2D) = "white" {}
        _ColorMap ("Color Map (RGB)", 2D) = "white" {}
        _ColorMapStrength ("Color Map Strength", Range(0, 1)) = 1
        [Toggle] _isRGB ("RGB Cycle Mode", Float) = 0
        _RGBSpeed ("RGB Cycle Speed", Range(0.10000000149011612, 10)) = 1
        [Toggle(CORRUPTION_ON)] _CorruptionOn ("Corruption Effect", Float) = 0
        _CorruptionAmount ("Corruption Amount", Range(0, 1)) = 0
        _CorruptionColor ("Corruption Color", Color) = (1, 0, 0, 1)
        _CorruptionRedStrength ("Corruption Red Strength", Range(0, 5)) = 3
        _CorruptionBlackStrength ("Corruption Black Strength", Range(0, 1)) = 1
        _CorruptionEdgeWidth ("Corruption Edge Width", Range(0, 0.30000001192092896)) = 0.05000000074505806
        _CorruptionDirection ("Corruption Direction (XYZ)", Vector) = (0, 1, 0, 0)
        [Toggle(NEBULA_ON)] _NebulaOn ("Nebula Effect", Float) = 0
        _NebulaAmount ("Nebula Amount (1 = all fur)", Range(0, 1)) = 1
        _SpaceColor ("Space", Color) = (0.014999999664723873, 0.009999999776482582, 0.05000000074505806, 1)
        [HDR] _NebulaA ("Cloud Colour", Color) = (0.550000011920929, 0.11999999731779099, 0.8999999761581421, 1)
        [HDR] _NebulaB ("Second Cloud Colour", Color) = (0.10000000149011612, 0.550000011920929, 1, 1)
        _NebulaScale ("Cloud Detail", Range(0.5, 15)) = 6
        _NebulaDrift ("Cloud Drift Speed", Range(0, 0.20000000298023224)) = 0.019999999552965164
        _StarDensity ("Stars", Range(10, 400)) = 170
        _StarBrightness ("Star Brightness", Range(0, 6)) = 3
        _Twinkle ("Twinkle Speed", Range(0, 6)) = 2
        _NebulaTint ("Player Colour Tint", Range(0, 1)) = 0.3499999940395355
        _NebulaBrightness ("Brightness", Range(0.20000000298023224, 3)) = 1
        _NebulaFurDetail ("Fur Detail Showing Through", Range(0, 1)) = 0.3499999940395355
        [HDR] _NebulaRim ("Edge Glow", Color) = (0.30000001192092896, 0.20000000298023224, 0.6499999761581421, 1)
        _NebulaRimPower ("Edge Glow Width", Range(0.5, 8)) = 3
        [Toggle(NEWYEAR_ON)] _NewYearOn ("New Year Effect", Float) = 0
        _NYBase ("Suit Colour", Color) = (0.00800000037997961, 0.014999999664723873, 0.07000000029802322, 1)
        _NYBaseGlow ("Suit Self-Glow", Range(0, 2)) = 0.5
        _NYFurDetail ("Fur Detail Showing Through", Range(0, 1)) = 0.3499999940395355
        [HDR] _NYRim ("Edge Glow", Color) = (0.10000000149011612, 0.15000000596046448, 0.44999998807907104, 1)
        [HDR] _NYColorA ("Firework Colour 1", Color) = (1, 0.9599999785423279, 0.8500000238418579, 1)
        [HDR] _NYColorB ("Firework Colour 2", Color) = (1, 1, 1, 1)
        [HDR] _NYColorC ("Firework Colour 3", Color) = (1, 0.8999999761581421, 0.6000000238418579, 1)
        [HDR] _NYColorD ("Firework Colour 4", Color) = (0.8500000238418579, 0.9300000071525574, 1, 1)
        _NYBurstScale ("Firework Spacing (higher = smaller, more bursts)", Range(2, 14)) = 9
        _NYBurstSpeed ("Firework Speed", Range(0.10000000149011612, 2)) = 0.44999998807907104
        _NYBurstBrightness ("Firework Brightness", Range(0, 6)) = 2.5
        _NYPlayerTint ("Use Player Colour For Fireworks", Range(0, 1)) = 0
        [HDR] _NYSparkle ("Sparkle Colour", Color) = (1, 0.9700000286102295, 0.8799999952316284, 1)
        _NYSparkleDensity ("Sparkle Size (higher = smaller)", Range(20, 200)) = 70
        _NYSparkleAmount ("Sparkle Amount", Range(0, 0.6000000238418579)) = 0.14000000059604645
        _NYSparkleBrightness ("Sparkle Brightness", Range(0, 6)) = 2.5
        [NoScaleOffset] _NYClearMap ("Firework Seam Clearance Map", 2D) = "white" {}
        [Toggle(CUBEREFL_ON)] _CubeReflOn ("Cubemap Reflection", Float) = 0
        [NoScaleOffset] _Cubemap ("Cubemap", Cube) = "" {}
        _CubeAmount ("Reflection Amount", Range(0, 1)) = 1
        _CubeSmoothness ("Smoothness (1 = mirror, 0 = blurry)", Range(0, 1)) = 0.5
        _CubeExposure ("Exposure (stops, 0 = as is)", Range(-4, 4)) = 0
        _CubePlayerTint ("Player Colour Tint", Range(0, 1)) = 0.5
        [HDR] _FresnelCol ("Fresnel Colour", Color) = (1, 0.8500000238418579, 0, 1)
        _FresnelPower ("Fresnel Power (higher = thinner edge)", Range(0.10000000149011612, 10)) = 3
        [Toggle] _FresnelRGB ("RGB Fresnel (cycles the fresnel colour)", Float) = 0
        [Toggle(SNOW_ON)] _SnowOn ("Snow", Float) = 0
        _SnowAmount ("Snow Amount (how far down the sides it settles)", Range(0, 1)) = 0.699999988079071
        [HDR] _SnowColor ("Snow Colour", Color) = (0.8600000143051147, 0.9100000262260437, 1, 1)
        _SnowNoise ("Lumpiness (edge roughness)", Range(0, 2)) = 0.8999999761581421
        _SnowScale ("Lump Size (higher = smaller lumps)", Range(1, 20)) = 6
        _SnowGlow ("Snow Self-Glow (keeps it white in dark rooms)", Range(0, 1)) = 0.5
        _SnowGlint ("Glitter", Range(0, 4)) = 0.6000000238418579
        _SnowFlakes ("Falling Flakes Brightness (0 = none)", Range(0, 4)) = 1.399999976158142
        _SnowSpeed ("Falling Speed", Range(0, 3)) = 0.699999988079071
        [Toggle(XMAS_ON)] _XmasOn ("Christmas Candy Cane", Float) = 0
        [HDR] _XmasColorA ("Stripe Colour 1", Color) = (0.8500000238418579, 0.03999999910593033, 0.05999999865889549, 1)
        [HDR] _XmasColorB ("Stripe Colour 2", Color) = (0.949999988079071, 0.949999988079071, 0.9300000071525574, 1)
        _XmasStripes ("Stripe Count (stripes per metre)", Range(2, 30)) = 9
        _XmasShine ("Candy Gloss", Range(0, 1)) = 0.75
        [HDR] _XmasLight1 ("Light Colour 1", Color) = (1, 0.10000000149011612, 0.10000000149011612, 1)
        [HDR] _XmasLight2 ("Light Colour 2", Color) = (0.10000000149011612, 1, 0.20000000298023224, 1)
        [HDR] _XmasLight3 ("Light Colour 3", Color) = (1, 0.75, 0.15000000596046448, 1)
        [HDR] _XmasLight4 ("Light Colour 4", Color) = (0.20000000298023224, 0.44999998807907104, 1, 1)
        _XmasLightAmount ("Lights (how many bulbs)", Range(0, 1)) = 0.30000001192092896
        _XmasLightSize ("Bulb Size", Range(0.05000000074505806, 0.4000000059604645)) = 0.2800000011920929
        _XmasLightBright ("Light Brightness", Range(0, 6)) = 3.5
        _XmasTwinkle ("Twinkle Speed", Range(0, 4)) = 1.2000000476837158
        [Toggle(FROZEN_ON)] _FrozenOn ("Frozen (Ice)", Float) = 0
        _IceAmount ("Ice Amount (coverage)", Range(0, 1)) = 1
        _IceClarity ("Skin Showing Through", Range(0, 1)) = 0.3499999940395355
        _IceTint ("Ice Tint (the skin's colour)", Color) = (0.32499998807907104, 0.6899999976158142, 1, 1)
        [NoScaleOffset] _IceCracksTex ("Cracks (Ice Cracks)", 2D) = "black" {}
        [NoScaleOffset] _IceNormalTex ("Ice Surface (Ice Normal)", 2D) = "bump" {}
        _IceCracksScale ("Cracks Tiling (higher = smaller)", Range(0.20000000298023224, 12)) = 5
        _IceCracksDepth ("Cracks Depth (metres into the ice)", Range(0, 0.30000001192092896)) = 0.05999999865889549
        _IceSamples ("Depth Samples", Range(4, 24)) = 16
        _IceCracksBlur ("Deep Cracks Blur (texture LOD)", Range(0, 6)) = 2
        _IceCracksSurface ("Surface Cracks Intensity", Range(0, 12)) = 6
        _IceCracksDeep ("Deep Cracks Intensity", Range(0, 24)) = 8
        _IceBaseBright ("Ice Body Brightness", Range(0, 1)) = 0.20000000298023224
        _IceCracksBright ("Cracks Brightness (overall)", Range(0, 4)) = 1
        [HDR] _IceCracksTint ("Cracks Colour", Color) = (1, 1, 1, 1)
        _IceNormalStrength ("Ice Surface Detail", Range(0, 2)) = 1
        _IceSmoothness ("Ice Gloss", Range(0, 1)) = 0.949999988079071
        [HDR] _IceFresnelCol ("Edge Glow", Color) = (0.20000000298023224, 0.30000001192092896, 0.4000000059604645, 1)
        _IceFresnelPower ("Edge Glow Width (higher = thinner)", Range(0.5, 8)) = 3
        _IceSparkle ("Sparkle", Range(0, 4)) = 0.10000000149011612
        _IceFrostColor ("Frost Colour", Color) = (0.8799999952316284, 0.9399999976158142, 1, 1)
        _IceFrostAmount ("Frost Crust (how far down it settles)", Range(0, 1)) = 0
        _IceFrostScale ("Frost Lump Size (higher = smaller)", Range(1, 20)) = 7
        _IceGlow ("Ice Self-Glow (keeps it readable in dark rooms)", Range(0, 1)) = 0.30000001192092896
        [Toggle] _isDead ("Is Dead", Float) = 0
        _DeadOverlay ("Dead Overlay (RGB colour, A coverage)", 2D) = "black" {}
        _DeadAmount ("Dead Amount", Range(0, 1)) = 1
        _NearFadeStart ("Near Fade Start (fully visible beyond)", Range(0, 0.5)) = 0.11999999731779099
        _NearFadeEnd ("Near Fade End (fully gone inside)", Range(0, 0.5)) = 0.03999999910593033
        [Toggle(NEAR_FADE_OFF)] _NearFadeOff ("Disable Near Camera Fade", Float) = 0
        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
        _Glossiness ("Smoothness", Range(0, 1)) = 0.5
        _GlossMapScale ("Smoothness Scale", Range(0, 1)) = 1
        [Enum(Metallic Alpha,0,Albedo Alpha,1)] _SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
        [Gamma] _Metallic ("Metallic", Range(0, 1)) = 0
        _MetallicGlossMap ("Metallic", 2D) = "white" {}
        [ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
        [ToggleOff] _GlossyReflections ("Glossy Reflections", Float) = 1
        _BumpScale ("Scale", Float) = 1
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _Parallax ("Height Scale", Range(0.004999999888241291, 0.07999999821186066)) = 0.019999999552965164
        _ParallaxMap ("Height Map", 2D) = "black" {}
        _OcclusionStrength ("Strength", Range(0, 1)) = 1
        _OcclusionMap ("Occlusion", 2D) = "white" {}
        _EmissionColor ("Color", Color) = (0, 0, 0, 1)
        _EmissionMap ("Emission", 2D) = "white" {}
        _DetailMask ("Detail Mask", 2D) = "white" {}
        _DetailAlbedoMap ("Detail Albedo x2", 2D) = "grey" {}
        _DetailNormalMapScale ("Scale", Float) = 1
        _DetailNormalMap ("Normal Map", 2D) = "bump" {}
        [Enum(UV0,0,UV1,1)] _UVSec ("UV Set for secondary textures", Float) = 0
        [HideInInspector] _Mode ("__mode", Float) = 0
        [HideInInspector] _SrcBlend ("__src", Float) = 1
        [HideInInspector] _DstBlend ("__dst", Float) = 0
        [HideInInspector] _ZWrite ("__zw", Float) = 1
        _Volume0 ("Volume0", 3D) = "black" {}
        _Volume1 ("Volume1", 3D) = "black" {}
        _Volume2 ("Volume2", 3D) = "black" {}
        _VolumeMask ("Volume Mask", 3D) = "white" {}
        _VolumeMin ("Volume min", Vector) = (0, 0, 0, 1)
        _VolumeInvSize ("Volume Inv Size", Vector) = (1000001, 1000001, 1000001, 1)
        [HideInInspector] _BAKERY_2SIDED ("__2s", Float) = 2
        [Toggle(BAKERY_2SIDEDON)] _BAKERY_2SIDEDON ("Double-sided", Float) = 0
        [Toggle(BAKERY_VERTEXLM)] _BAKERY_VERTEXLM ("Enable vertex LM", Float) = 0
        [Toggle(BAKERY_VERTEXLMDIR)] _BAKERY_VERTEXLMDIR ("Enable directional vertex LM", Float) = 0
        [Toggle(BAKERY_VERTEXLMSH)] _BAKERY_VERTEXLMSH ("Enable SH vertex LM", Float) = 0
        [Toggle(BAKERY_VERTEXLMMASK)] _BAKERY_VERTEXLMMASK ("Enable shadowmask vertex LM", Float) = 0
        [Toggle(BAKERY_SH)] _BAKERY_SH ("Enable SH", Float) = 0
        [Toggle(BAKERY_SHNONLINEAR)] _BAKERY_SHNONLINEAR ("SH non-linear mode", Float) = 1
        [Toggle(BAKERY_RNM)] _BAKERY_RNM ("Enable RNM", Float) = 0
        [Toggle(BAKERY_MONOSH)] _BAKERY_MONOSH ("Enable MonoSH", Float) = 0
        [Toggle(BAKERY_LMSPEC)] _BAKERY_LMSPEC ("Enable Lightmap Specular", Float) = 0
        [Toggle(BAKERY_LMSPECOCCLUSION)] _BAKERY_LMSPECOCCLUSION ("Use Lightmap Specular as Reflection Occlusion", Float) = 0
        [Toggle(BAKERY_BICUBIC)] _BAKERY_BICUBIC ("Enable Bicubic Filter", Float) = 0
        [Toggle(BAKERY_PROBESHNONLINEAR)] _BAKERY_PROBESHNONLINEAR ("Use non-linear SH for light probes", Float) = 0
        [Toggle(BAKERY_VOLUME)] _BAKERY_VOLUME ("Use volumes", Float) = 0
        [Toggle(BAKERY_VOLROTATION)] _BAKERY_VOLROTATION ("Support volume rotation", Float) = 0
    }

    CGINCLUDE
        #define UNITY_SETUP_BRDF_INPUT MetallicSetup
    ENDCG

    SubShader
    {
        Tags { "RenderType"="Opaque" "PerformanceChecks"="False" }
        LOD 300

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }

            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_BAKERY_2SIDED]

            CGPROGRAM
            #pragma target 3.0

            #pragma shader_feature _NORMALMAP
            #pragma shader_feature _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
            #pragma shader_feature _EMISSION
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma shader_feature ___ _DETAIL_MULX2
            #pragma shader_feature _ _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature _ _SPECULARHIGHLIGHTS_OFF
            #pragma shader_feature _ _GLOSSYREFLECTIONS_OFF
            #pragma shader_feature _PARALLAXMAP

            #pragma shader_feature BAKERY_VERTEXLM
            #pragma shader_feature BAKERY_VERTEXLMDIR
            #pragma shader_feature BAKERY_VERTEXLMSH
            #pragma shader_feature BAKERY_VERTEXLMMASK
            #pragma shader_feature BAKERY_SH
            #pragma shader_feature BAKERY_MONOSH
            #pragma shader_feature BAKERY_SHNONLINEAR
            #pragma shader_feature BAKERY_RNM
            #pragma shader_feature BAKERY_LMSPEC
            #pragma shader_feature BAKERY_LMSPECOCCLUSION
            #pragma shader_feature BAKERY_BICUBIC
            #pragma shader_feature BAKERY_PROBESHNONLINEAR
            #pragma shader_feature BAKERY_VOLUME
            #pragma shader_feature BAKERY_VOLROTATION

            #pragma shader_feature CORRUPTION_ON
            #pragma shader_feature NEBULA_ON
            #pragma shader_feature NEWYEAR_ON
            #pragma shader_feature CUBEREFL_ON
            #pragma shader_feature SNOW_ON        // no shipped program was built with it: no snow code to restore
            #pragma shader_feature XMAS_ON
            #pragma shader_feature FROZEN_ON
            #pragma shader_feature NEAR_FADE_OFF

            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma multi_compile _ BAKERY_COMPRESSED_VOLUME

            #pragma vertex bakeryVertForwardBase
            #pragma fragment bakeryFragForwardBase

            #include "TubbyFurObject.cginc"
            #include "UnityStandardCoreForward.cginc"
            #include "TubbyFur.cginc"
            #include "Assets/Bakery/shader/Bakery.cginc"

            ENDCG
        }

        Pass
        {
            Name "FORWARD_DELTA"
            Tags { "LightMode" = "ForwardAdd" }
            Blend [_SrcBlend] One
            Fog { Color (0,0,0,0) }
            ZWrite Off
            ZTest LEqual

            CGPROGRAM
            #pragma target 3.0

            #pragma shader_feature _NORMALMAP
            #pragma shader_feature _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma shader_feature _ _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature _ _SPECULARHIGHLIGHTS_OFF
            #pragma shader_feature ___ _DETAIL_MULX2
            #pragma shader_feature _PARALLAXMAP

            #pragma shader_feature CORRUPTION_ON
            #pragma shader_feature NEBULA_ON
            #pragma shader_feature NEWYEAR_ON
            #pragma shader_feature CUBEREFL_ON
            #pragma shader_feature SNOW_ON        // no shipped program was built with it: no snow code to restore
            #pragma shader_feature XMAS_ON
            #pragma shader_feature FROZEN_ON
            #pragma shader_feature NEAR_FADE_OFF

            #pragma multi_compile_fwdadd_fullshadows
            #pragma multi_compile_fog

            #pragma vertex bakeryVertForwardAdd
            #pragma fragment bakeryFragForwardAdd

            #include "TubbyFurObject.cginc"
            #include "UnityStandardCoreForward.cginc"
            #include "TubbyFur.cginc"
            #include "Assets/Bakery/shader/Bakery.cginc"

            ENDCG
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On ZTest LEqual

            CGPROGRAM
            #pragma target 3.0

            #pragma shader_feature _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma shader_feature _PARALLAXMAP
            #pragma multi_compile_shadowcaster
            #pragma multi_compile_instancing

            #pragma vertex vertShadowCaster
            #pragma fragment fragShadowCaster

            #include "UnityStandardShadow.cginc"

            ENDCG
        }

        // Plain Bakery deferred: the fur effects are forward only.
        Pass
        {
            Name "DEFERRED"
            Tags { "LightMode" = "Deferred" }

            Cull [_BAKERY_2SIDED]

            CGPROGRAM
            #pragma target 3.0
            #pragma exclude_renderers nomrt

            #pragma shader_feature _NORMALMAP
            #pragma shader_feature _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
            #pragma shader_feature _EMISSION
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma shader_feature _ _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature _ _SPECULARHIGHLIGHTS_OFF
            #pragma shader_feature ___ _DETAIL_MULX2
            #pragma shader_feature _PARALLAXMAP

            #pragma shader_feature BAKERY_VERTEXLM
            #pragma shader_feature BAKERY_VERTEXLMDIR
            #pragma shader_feature BAKERY_VERTEXLMSH
            #pragma shader_feature BAKERY_VERTEXLMMASK
            #pragma shader_feature BAKERY_SH
            #pragma shader_feature BAKERY_MONOSH
            #pragma shader_feature BAKERY_SHNONLINEAR
            #pragma shader_feature BAKERY_RNM
            #pragma shader_feature BAKERY_LMSPEC
            #pragma shader_feature BAKERY_LMSPECOCCLUSION
            #pragma shader_feature BAKERY_BICUBIC
            #pragma shader_feature BAKERY_PROBESHNONLINEAR
            #pragma shader_feature BAKERY_VOLUME
            #pragma shader_feature BAKERY_VOLROTATION

            #pragma shader_feature CORRUPTION_ON

            #pragma multi_compile_prepassfinal
            #pragma multi_compile_instancing
            #pragma multi_compile _ BAKERY_COMPRESSED_VOLUME

            #pragma vertex bakeryVertDeferred
            #pragma fragment bakeryFragDeferred

            #include "UnityStandardCore.cginc"
            #include "Assets/Bakery/shader/Bakery.cginc"

            ENDCG
        }

        Pass
        {
            Name "META"
            Tags { "LightMode"="Meta" }

            Cull Off

            CGPROGRAM
            #pragma vertex vert_meta
            #pragma fragment frag_meta

            #pragma shader_feature _EMISSION
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma shader_feature _ _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature ___ _DETAIL_MULX2
            #pragma shader_feature EDITOR_VISUALIZATION

            #include "UnityStandardMeta.cginc"
            ENDCG
        }
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "PerformanceChecks"="False" }
        LOD 150

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }

            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_BAKERY_2SIDED]

            CGPROGRAM
            #pragma target 2.0

            #pragma shader_feature _NORMALMAP
            #pragma shader_feature _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
            #pragma shader_feature _EMISSION
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma shader_feature _ _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature _ _SPECULARHIGHLIGHTS_OFF
            #pragma shader_feature _ _GLOSSYREFLECTIONS_OFF

            #pragma shader_feature CORRUPTION_ON
            #pragma shader_feature NEBULA_ON
            #pragma shader_feature NEWYEAR_ON
            #pragma shader_feature CUBEREFL_ON

            #pragma skip_variants SHADOWS_SOFT DIRLIGHTMAP_COMBINED

            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog

            #pragma vertex bakeryVertForwardBase
            #pragma fragment bakeryFragForwardBase

            #define TUBBY_FUR_LITE 1
            #include "TubbyFurObject.cginc"
            #include "UnityStandardCoreForward.cginc"
            #include "TubbyFur.cginc"
            #include "Assets/Bakery/shader/Bakery.cginc"

            ENDCG
        }

        Pass
        {
            Name "FORWARD_DELTA"
            Tags { "LightMode" = "ForwardAdd" }
            Blend [_SrcBlend] One
            Fog { Color (0,0,0,0) }
            ZWrite Off
            ZTest LEqual

            CGPROGRAM
            #pragma target 2.0

            #pragma shader_feature _NORMALMAP
            #pragma shader_feature _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma shader_feature _ _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature _ _SPECULARHIGHLIGHTS_OFF
            #pragma shader_feature ___ _DETAIL_MULX2

            #pragma shader_feature CORRUPTION_ON
            #pragma shader_feature NEBULA_ON
            #pragma shader_feature NEWYEAR_ON
            #pragma shader_feature CUBEREFL_ON

            #pragma skip_variants SHADOWS_SOFT

            #pragma multi_compile_fwdadd_fullshadows
            #pragma multi_compile_fog

            #pragma vertex bakeryVertForwardAdd
            #pragma fragment bakeryFragForwardAdd

            #define TUBBY_FUR_LITE 1
            #include "TubbyFurObject.cginc"
            #include "UnityStandardCoreForward.cginc"
            #include "TubbyFur.cginc"
            #include "Assets/Bakery/shader/Bakery.cginc"

            ENDCG
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On ZTest LEqual

            CGPROGRAM
            #pragma target 2.0

            #pragma shader_feature _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma skip_variants SHADOWS_SOFT
            #pragma multi_compile_shadowcaster

            #pragma vertex vertShadowCaster
            #pragma fragment fragShadowCaster

            #include "UnityStandardShadow.cginc"

            ENDCG
        }

        Pass
        {
            Name "META"
            Tags { "LightMode"="Meta" }

            Cull Off

            CGPROGRAM
            #pragma vertex vert_meta
            #pragma fragment frag_meta

            #pragma shader_feature _EMISSION
            #pragma shader_feature _METALLICGLOSSMAP
            #pragma shader_feature _ _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature ___ _DETAIL_MULX2
            #pragma shader_feature EDITOR_VISUALIZATION

            #include "UnityStandardMeta.cginc"
            ENDCG
        }
    }

    FallBack "VertexLit"
}
