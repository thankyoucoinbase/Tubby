// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Graham's Ice Performance Shader"
{
    Properties
    {
        _MainTex ("Base Texture (albedo / colors)", 2D) = "white" {}
        _IceMask ("Ice Mask (white = ice, black = no ice)", 2D) = "white" {}
        _Color ("Ice Tint", Color) = (0.800000011920929, 0.8999999761581421, 1, 0.699999988079071)
        [Header(Color Map)] _ColorMap ("Color Map (RGB)", 2D) = "black" {}
        _ColorMapStrength ("Color Map Strength", Range(0, 1)) = 1
        [Toggle(_RGB_CYCLE)] _RGBCycleMode ("RGB Cycle Mode", Float) = 0
        _RGBCycleSpeed ("RGB Cycle Speed", Range(0, 2)) = 0.38999998569488525
        [Header(Surface Detail)] _NormalMap ("Normal Map", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0, 2)) = 1
        _BumpScale ("Bump Scale", Range(0, 1)) = 0.30000001192092896
        [Header(Refraction)] _RefractionStrength ("Refraction Strength", Range(0, 0.5)) = 0.10000000149011612
        _IceDepth ("Ice Depth (Fake Thickness)", Range(0, 2)) = 0.5
        _RefractionDistortion ("Distortion Amount", Range(0, 1)) = 0.30000001192092896
        [Header(Fresnel and Transparency)] _FresnelPower ("Fresnel Power", Range(0.10000000149011612, 10)) = 3
        _FresnelIntensity ("Fresnel Intensity", Range(0, 2)) = 0.800000011920929
        _FresnelColor ("Fresnel Color", Color) = (0.699999988079071, 0.8500000238418579, 1, 1)
        _Alpha ("Base Alpha", Range(0, 1)) = 0.8500000238418579
        [Header(Specular)] _Glossiness ("Smoothness", Range(0, 1)) = 0.8999999761581421
        _SpecColor ("Specular Color", Color) = (1, 1, 1, 1)
        _SpecularPower ("Specular Power", Range(1, 128)) = 64
        [Header(Internal Scattering)] _ScatterColor ("Scatter Color", Color) = (0.6000000238418579, 0.800000011920929, 1, 1)
        _ScatterStrength ("Scatter Strength", Range(0, 2)) = 0.5
        [Header(Environment)] _ReflectionCube ("Reflection Cubemap", Cube) = "" {}
        _ReflectionStrength ("Reflection Strength", Range(0, 1)) = 0.30000001192092896
        [Header(Near Camera Fade)] _NearFadeStart ("Near Fade Start (fully visible beyond)", Range(0, 0.5)) = 0.11999999731779099
        _NearFadeEnd ("Near Fade End (fully gone inside)", Range(0, 0.5)) = 0.03999999910593033
        [Toggle(NEAR_FADE_OFF)] _NearFadeOff ("Disable Near Camera Fade", Float) = 0
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
        LOD 300
        GrabPass { "_BackgroundTexture" }
        Pass
        {
            Name "ICE_MAIN"
            Tags { "LIGHTMODE" = "FORWARDBASE" "SHADOWSUPPORT" = "true" }
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            #pragma multi_compile _ FOG_EXP2
            #pragma multi_compile DIRECTIONAL
            #pragma multi_compile _ LIGHTPROBE_SH
            #pragma multi_compile _ SHADOWS_SCREEN
            #pragma multi_compile _ LIGHTMAP_ON VERTEXLIGHT_ON
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            // shipped 0.1: DIRECTIONAL
            // shipped 0.1: DIRECTIONAL LIGHTMAP_ON DIRLIGHTMAP_COMBINED
            // shipped 0.1: DIRECTIONAL LIGHTMAP_ON DIRLIGHTMAP_COMBINED SHADOWS_SCREEN
            // shipped 0.1: DIRECTIONAL LIGHTPROBE_SH
            // shipped 0.1: DIRECTIONAL LIGHTPROBE_SH LIGHTMAP_ON DIRLIGHTMAP_COMBINED
            // shipped 0.1: DIRECTIONAL LIGHTPROBE_SH LIGHTMAP_ON DIRLIGHTMAP_COMBINED SHADOWS_SCREEN
            // shipped 0.1: DIRECTIONAL LIGHTPROBE_SH SHADOWS_SCREEN
            // shipped 0.1: DIRECTIONAL LIGHTPROBE_SH SHADOWS_SCREEN VERTEXLIGHT_ON
            // shipped 0.1: DIRECTIONAL LIGHTPROBE_SH VERTEXLIGHT_ON
            // shipped 0.1: DIRECTIONAL SHADOWS_SCREEN
            // shipped 0.1: DIRECTIONAL SHADOWS_SCREEN VERTEXLIGHT_ON
            // shipped 0.1: DIRECTIONAL VERTEXLIGHT_ON
            // shipped 0.1: FOG_EXP2 DIRECTIONAL
            // shipped 0.1: FOG_EXP2 DIRECTIONAL LIGHTMAP_ON DIRLIGHTMAP_COMBINED
            // shipped 0.1: FOG_EXP2 DIRECTIONAL LIGHTMAP_ON DIRLIGHTMAP_COMBINED SHADOWS_SCREEN
            // shipped 0.1: FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH
            // shipped 0.1: FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH LIGHTMAP_ON DIRLIGHTMAP_COMBINED
            // shipped 0.1: FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH LIGHTMAP_ON DIRLIGHTMAP_COMBINED SHADOWS_SCREEN
            // shipped 0.1: FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH SHADOWS_SCREEN
            // shipped 0.1: FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH SHADOWS_SCREEN VERTEXLIGHT_ON
            // shipped 0.1: FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH VERTEXLIGHT_ON
            // shipped 0.1: FOG_EXP2 DIRECTIONAL SHADOWS_SCREEN
            // shipped 0.1: FOG_EXP2 DIRECTIONAL SHADOWS_SCREEN VERTEXLIGHT_ON
            // shipped 0.1: FOG_EXP2 DIRECTIONAL VERTEXLIGHT_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL LIGHTMAP_ON DIRLIGHTMAP_COMBINED
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL LIGHTMAP_ON DIRLIGHTMAP_COMBINED SHADOWS_SCREEN
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL LIGHTPROBE_SH
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL LIGHTPROBE_SH LIGHTMAP_ON DIRLIGHTMAP_COMBINED
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL LIGHTPROBE_SH LIGHTMAP_ON DIRLIGHTMAP_COMBINED SHADOWS_SCREEN
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL LIGHTPROBE_SH SHADOWS_SCREEN
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL LIGHTPROBE_SH SHADOWS_SCREEN VERTEXLIGHT_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL LIGHTPROBE_SH VERTEXLIGHT_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL SHADOWS_SCREEN
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL SHADOWS_SCREEN VERTEXLIGHT_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON DIRECTIONAL VERTEXLIGHT_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL LIGHTMAP_ON DIRLIGHTMAP_COMBINED
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL LIGHTMAP_ON DIRLIGHTMAP_COMBINED SHADOWS_SCREEN
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH LIGHTMAP_ON DIRLIGHTMAP_COMBINED
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH LIGHTMAP_ON DIRLIGHTMAP_COMBINED SHADOWS_SCREEN
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH SHADOWS_SCREEN
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH SHADOWS_SCREEN VERTEXLIGHT_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL LIGHTPROBE_SH VERTEXLIGHT_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL SHADOWS_SCREEN
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL SHADOWS_SCREEN VERTEXLIGHT_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON FOG_EXP2 DIRECTIONAL VERTEXLIGHT_ON
            #if defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED) && defined(SHADOWS_SCREEN)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED) && defined(SHADOWS_SCREEN)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED) && defined(SHADOWS_SCREEN)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED) && defined(SHADOWS_SCREEN)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED) && defined(SHADOWS_SCREEN)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED) && defined(SHADOWS_SCREEN)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED) && defined(SHADOWS_SCREEN)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(DIRECTIONAL) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED) && defined(SHADOWS_SCREEN)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(SHADOWS_SCREEN)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(DIRECTIONAL) && defined(LIGHTMAP_ON) && defined(DIRLIGHTMAP_COMBINED)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(SHADOWS_SCREEN)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(DIRECTIONAL)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(LIGHTPROBE_SH)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(SHADOWS_SCREEN)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(DIRECTIONAL) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(FOG_EXP2) && defined(DIRECTIONAL)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(DIRECTIONAL) && defined(LIGHTPROBE_SH)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(DIRECTIONAL) && defined(SHADOWS_SCREEN)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(DIRECTIONAL) && defined(VERTEXLIGHT_ON)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #else
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #endif
#if PORT_IO == 0
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float3 io_TEXCOORD5 : TEXCOORD5;
    float3 io_TEXCOORD6 : TEXCOORD6;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float3 io_TEXCOORD5 : TEXCOORD5;
    float3 io_TEXCOORD6 : TEXCOORD6;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float3 io_TEXCOORD5 : TEXCOORD5;
    float3 io_TEXCOORD6 : TEXCOORD6;
    float3 io_TEXCOORD7 : TEXCOORD7;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float3 io_TEXCOORD5 : TEXCOORD5;
    float3 io_TEXCOORD6 : TEXCOORD6;
    float3 io_TEXCOORD7 : TEXCOORD7;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
#ifndef SPIRV_CROSS_CONSTANT_ID_1
#define SPIRV_CROSS_CONSTANT_ID_1 0
#endif
static const int _100 = SPIRV_CROSS_CONSTANT_ID_1;

cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float4 _MainTex_ST;
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _82;
static float4 vs_TEXCOORD1;
static float3 _162;
static float4 _198;
static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD6;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD4;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _162 : NORMAL;
    float4 _198 : TANGENT;
    float2 _82 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static float4 _51;
static float _107;
static float3 _197;
static float3 _230;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    _51 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _51 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _51;
    _51 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _51;
    _45 = (transpose(unity_MatrixVP)[3] * _45.wwww) + _51;
    vs_TEXCOORD0 = (_82 * _MainTex_ST.xy) + _MainTex_ST.zw;
    float2 _97 = _45.xy * 0.5f.xx;
    _51 = float4(_97.x, _97.y, _51.z, _51.w);
    switch (_100)
    {
        case 1:
        {
            _107 = -_51.y;
            _51.y = _51.x;
            _51.x = _107;
            break;
        }
        case 2:
        {
            float2 _121 = -_51.xy;
            _51 = float4(_121.x, _121.y, _51.z, _51.w);
            break;
        }
        case 3:
        {
            _107 = _51.y;
            _51.y = -_51.x;
            _51.x = _107;
            break;
        }
        default:
        {
            break;
        }
    }
    _51.y = -_51.y;
    float2 _147 = (_45.ww * 0.5f.xx) + _51.xy;
    vs_TEXCOORD1 = float4(_147.x, _147.y, vs_TEXCOORD1.z, vs_TEXCOORD1.w);
    float3 _158 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_158.x, _158.y, _158.z, _9.w);
    _51.x = dot(_162, transpose(unity_WorldToObject)[0].xyz);
    _51.y = dot(_162, transpose(unity_WorldToObject)[1].xyz);
    _51.z = dot(_162, transpose(unity_WorldToObject)[2].xyz);
    _107 = dot(_51.xyz, _51.xyz);
    _107 = rsqrt(_107);
    float3 _193 = _107.xxx * _51.xyz;
    _51 = float4(_193.x, _193.y, _193.z, _51.w);
    _197 = _198.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _197 = (transpose(unity_ObjectToWorld)[0].xyz * _198.xxx) + _197;
    _197 = (transpose(unity_ObjectToWorld)[2].xyz * _198.zzz) + _197;
    _107 = dot(_197, _197);
    _107 = rsqrt(_107);
    _197 = _107.xxx * _197;
    _230 = _51.zxy * _197.yzx;
    _230 = (_51.yzx * _197.zxy) + (-_230);
    vs_TEXCOORD5 = _230 * _198.www;
    _230 = (-_9.xyz) + _WorldSpaceCameraPos;
    _107 = dot(_230, _230);
    _107 = rsqrt(_107);
    vs_TEXCOORD6 = _107.xxx * _230;
    gl_Position = _45;
    vs_TEXCOORD1 = float4(vs_TEXCOORD1.x, vs_TEXCOORD1.y, _45.zw.x, _45.zw.y);
    vs_TEXCOORD2 = _9.xyz;
    vs_TEXCOORD3 = _51.xyz;
    vs_TEXCOORD4 = _197;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _82 = stage_input._82;
    _162 = stage_input._162;
    _198 = stage_input._198;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    return stage_output;
}
#elif PORT_VS == 1
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_1
#define SPIRV_CROSS_CONSTANT_ID_1 0
#endif
static const int _128 = SPIRV_CROSS_CONSTANT_ID_1;

cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 _MainTex_ST;
};

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _21;
static float2 vs_TEXCOORD0;
static float2 _111;
static float4 vs_TEXCOORD1;
static float3 _190;
static float4 _223;
static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD6;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD4;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _190 : NORMAL;
    float4 _223 : TANGENT;
    float2 _111 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _50;
static float4 _56;
static float4 _97;
static float _135;
static float3 _269;
static uint _290;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _50 = _19 + transpose(unity_ObjectToWorld)[3];
    _56 = _50.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _56 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _50.xxxx) + _56;
    _56 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _50.zzzz) + _56;
    _97 = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _50.wwww) + _56;
    vs_TEXCOORD0 = (_111 * _MainTex_ST.xy) + _MainTex_ST.zw;
    float2 _125 = _97.xy * 0.5f.xx;
    _50 = float4(_125.x, _125.y, _50.z, _50.w);
    switch (_128)
    {
        case 1:
        {
            _135 = -_50.y;
            _50.y = _50.x;
            _50.x = _135;
            break;
        }
        case 2:
        {
            float2 _149 = -_50.xy;
            _50 = float4(_149.x, _149.y, _50.z, _50.w);
            break;
        }
        case 3:
        {
            _135 = _50.y;
            _50.y = -_50.x;
            _50.x = _135;
            break;
        }
        default:
        {
            break;
        }
    }
    _50.y = -_50.y;
    float2 _175 = (_97.ww * 0.5f.xx) + _50.xy;
    vs_TEXCOORD1 = float4(_175.x, _175.y, vs_TEXCOORD1.z, vs_TEXCOORD1.w);
    float3 _186 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _19 = float4(_186.x, _186.y, _186.z, _19.w);
    _50.x = dot(_190, transpose(unity_WorldToObject)[0].xyz);
    _50.y = dot(_190, transpose(unity_WorldToObject)[1].xyz);
    _50.z = dot(_190, transpose(unity_WorldToObject)[2].xyz);
    _135 = dot(_50.xyz, _50.xyz);
    _135 = rsqrt(_135);
    float3 _220 = _135.xxx * _50.xyz;
    _50 = float4(_220.x, _220.y, _220.z, _50.w);
    float3 _229 = _223.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _56 = float4(_229.x, _229.y, _229.z, _56.w);
    float3 _240 = (transpose(unity_ObjectToWorld)[0].xyz * _223.xxx) + _56.xyz;
    _56 = float4(_240.x, _240.y, _240.z, _56.w);
    float3 _251 = (transpose(unity_ObjectToWorld)[2].xyz * _223.zzz) + _56.xyz;
    _56 = float4(_251.x, _251.y, _251.z, _56.w);
    _135 = dot(_56.xyz, _56.xyz);
    _135 = rsqrt(_135);
    float3 _265 = _135.xxx * _56.xyz;
    _56 = float4(_265.x, _265.y, _265.z, _56.w);
    _269 = _50.zxy * _56.yzx;
    _269 = (_50.yzx * _56.zxy) + (-_269);
    vs_TEXCOORD5 = _269 * _223.www;
    _290 = gl_ViewID;
    _269 = (-_19.xyz) + unity_StereoWorldSpaceCameraPos[int(_290)];
    _135 = dot(_269, _269);
    _135 = rsqrt(_135);
    vs_TEXCOORD6 = _135.xxx * _269;
    gl_Position = _97;
    vs_TEXCOORD1 = float4(vs_TEXCOORD1.x, vs_TEXCOORD1.y, _97.zw.x, _97.zw.y);
    vs_TEXCOORD2 = _19.xyz;
    vs_TEXCOORD3 = _50.xyz;
    vs_TEXCOORD4 = _56.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _111 = stage_input._111;
    _190 = stage_input._190;
    _223 = stage_input._223;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    return stage_output;
}
#elif PORT_VS == 2
#ifndef SPIRV_CROSS_CONSTANT_ID_1
#define SPIRV_CROSS_CONSTANT_ID_1 0
#endif
static const int _101 = SPIRV_CROSS_CONSTANT_ID_1;

cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float4 _MainTex_ST;
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _83;
static float4 vs_TEXCOORD1;
static float3 _163;
static float4 _199;
static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD6;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD4;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _163 : NORMAL;
    float4 _199 : TANGENT;
    float2 _83 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static float4 _51;
static float _108;
static float3 _198;
static float3 _231;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    _51 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _51 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _51;
    _51 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _51;
    _45 = (transpose(unity_MatrixVP)[3] * _45.wwww) + _51;
    vs_TEXCOORD0 = (_83 * _MainTex_ST.xy) + _MainTex_ST.zw;
    float2 _98 = _45.xy * 0.5f.xx;
    _51 = float4(_98.x, _98.y, _51.z, _51.w);
    switch (_101)
    {
        case 1:
        {
            _108 = -_51.y;
            _51.y = _51.x;
            _51.x = _108;
            break;
        }
        case 2:
        {
            float2 _122 = -_51.xy;
            _51 = float4(_122.x, _122.y, _51.z, _51.w);
            break;
        }
        case 3:
        {
            _108 = _51.y;
            _51.y = -_51.x;
            _51.x = _108;
            break;
        }
        default:
        {
            break;
        }
    }
    _51.y = -_51.y;
    float2 _148 = (_45.ww * 0.5f.xx) + _51.xy;
    vs_TEXCOORD1 = float4(_148.x, _148.y, vs_TEXCOORD1.z, vs_TEXCOORD1.w);
    float3 _159 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_159.x, _159.y, _159.z, _9.w);
    _51.x = dot(_163, transpose(unity_WorldToObject)[0].xyz);
    _51.y = dot(_163, transpose(unity_WorldToObject)[1].xyz);
    _51.z = dot(_163, transpose(unity_WorldToObject)[2].xyz);
    _108 = dot(_51.xyz, _51.xyz);
    _108 = rsqrt(_108);
    float3 _194 = _108.xxx * _51.xyz;
    _51 = float4(_194.x, _194.y, _194.z, _51.w);
    _198 = _199.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _198 = (transpose(unity_ObjectToWorld)[0].xyz * _199.xxx) + _198;
    _198 = (transpose(unity_ObjectToWorld)[2].xyz * _199.zzz) + _198;
    _108 = dot(_198, _198);
    _108 = rsqrt(_108);
    _198 = _108.xxx * _198;
    _231 = _51.zxy * _198.yzx;
    _231 = (_51.yzx * _198.zxy) + (-_231);
    vs_TEXCOORD5 = _231 * _199.www;
    _231 = (-_9.xyz) + _WorldSpaceCameraPos;
    _108 = dot(_231, _231);
    _108 = rsqrt(_108);
    vs_TEXCOORD6 = _108.xxx * _231;
    _108 = _45.z / _ProjectionParams.y;
    _108 = (-_108) + 1.0f;
    _108 *= _ProjectionParams.z;
    _108 = max(_108, 0.0f);
    _108 *= unity_FogParams.x;
    _108 *= (-_108);
    vs_TEXCOORD7 = exp2(_108);
    gl_Position = _45;
    vs_TEXCOORD1 = float4(vs_TEXCOORD1.x, vs_TEXCOORD1.y, _45.zw.x, _45.zw.y);
    vs_TEXCOORD2 = _9.xyz;
    vs_TEXCOORD3 = _51.xyz;
    vs_TEXCOORD4 = _198;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _83 = stage_input._83;
    _163 = stage_input._163;
    _199 = stage_input._199;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    return stage_output;
}
#elif PORT_VS == 3
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_1
#define SPIRV_CROSS_CONSTANT_ID_1 0
#endif
static const int _129 = SPIRV_CROSS_CONSTANT_ID_1;

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_FogParams;
    float4 _MainTex_ST;
};

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _21;
static float2 vs_TEXCOORD0;
static float2 _111;
static float4 vs_TEXCOORD1;
static float3 _191;
static float4 _224;
static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD6;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD4;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _191 : NORMAL;
    float4 _224 : TANGENT;
    float2 _111 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _50;
static float4 _56;
static float4 _97;
static float _136;
static float3 _270;
static uint _291;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _50 = _19 + transpose(unity_ObjectToWorld)[3];
    _56 = _50.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _56 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _50.xxxx) + _56;
    _56 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _50.zzzz) + _56;
    _97 = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _50.wwww) + _56;
    vs_TEXCOORD0 = (_111 * _MainTex_ST.xy) + _MainTex_ST.zw;
    float2 _126 = _97.xy * 0.5f.xx;
    _50 = float4(_126.x, _126.y, _50.z, _50.w);
    switch (_129)
    {
        case 1:
        {
            _136 = -_50.y;
            _50.y = _50.x;
            _50.x = _136;
            break;
        }
        case 2:
        {
            float2 _150 = -_50.xy;
            _50 = float4(_150.x, _150.y, _50.z, _50.w);
            break;
        }
        case 3:
        {
            _136 = _50.y;
            _50.y = -_50.x;
            _50.x = _136;
            break;
        }
        default:
        {
            break;
        }
    }
    _50.y = -_50.y;
    float2 _176 = (_97.ww * 0.5f.xx) + _50.xy;
    vs_TEXCOORD1 = float4(_176.x, _176.y, vs_TEXCOORD1.z, vs_TEXCOORD1.w);
    float3 _187 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _19 = float4(_187.x, _187.y, _187.z, _19.w);
    _50.x = dot(_191, transpose(unity_WorldToObject)[0].xyz);
    _50.y = dot(_191, transpose(unity_WorldToObject)[1].xyz);
    _50.z = dot(_191, transpose(unity_WorldToObject)[2].xyz);
    _136 = dot(_50.xyz, _50.xyz);
    _136 = rsqrt(_136);
    float3 _221 = _136.xxx * _50.xyz;
    _50 = float4(_221.x, _221.y, _221.z, _50.w);
    float3 _230 = _224.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _56 = float4(_230.x, _230.y, _230.z, _56.w);
    float3 _241 = (transpose(unity_ObjectToWorld)[0].xyz * _224.xxx) + _56.xyz;
    _56 = float4(_241.x, _241.y, _241.z, _56.w);
    float3 _252 = (transpose(unity_ObjectToWorld)[2].xyz * _224.zzz) + _56.xyz;
    _56 = float4(_252.x, _252.y, _252.z, _56.w);
    _136 = dot(_56.xyz, _56.xyz);
    _136 = rsqrt(_136);
    float3 _266 = _136.xxx * _56.xyz;
    _56 = float4(_266.x, _266.y, _266.z, _56.w);
    _270 = _50.zxy * _56.yzx;
    _270 = (_50.yzx * _56.zxy) + (-_270);
    vs_TEXCOORD5 = _270 * _224.www;
    _291 = gl_ViewID;
    _270 = (-_19.xyz) + unity_StereoWorldSpaceCameraPos[int(_291)];
    _136 = dot(_270, _270);
    _136 = rsqrt(_136);
    vs_TEXCOORD6 = _136.xxx * _270;
    _136 = _97.z / _ProjectionParams.y;
    _136 = (-_136) + 1.0f;
    _136 *= _ProjectionParams.z;
    _136 = max(_136, 0.0f);
    _136 *= unity_FogParams.x;
    _136 *= (-_136);
    vs_TEXCOORD7 = exp2(_136);
    gl_Position = _97;
    vs_TEXCOORD1 = float4(vs_TEXCOORD1.x, vs_TEXCOORD1.y, _97.zw.x, _97.zw.y);
    vs_TEXCOORD2 = _19.xyz;
    vs_TEXCOORD3 = _50.xyz;
    vs_TEXCOORD4 = _56.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _111 = stage_input._111;
    _191 = stage_input._191;
    _224 = stage_input._224;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float4 _SpecColor;
float4 _NormalMap_ST;
float4 _Color;
float _NormalStrength;
float _RefractionStrength;
float _IceDepth;
float _RefractionDistortion;
float _FresnelPower;
float _FresnelIntensity;
float4 _FresnelColor;
float _Alpha;
float _Glossiness;
float _SpecularPower;
float4 _ScatterColor;
float _ScatterStrength;
float _ReflectionStrength;
float4 _IceMask_ST;

Texture2D<float4> _NormalMap;
SamplerState sampler_NormalMap;
Texture2D<float4> _BackgroundTexture;
SamplerState sampler_BackgroundTexture;
TextureCube<float4> _ReflectionCube;
SamplerState sampler_ReflectionCube;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _IceMask;
SamplerState sampler_IceMask;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD6;
static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;
static float4 vs_TEXCOORD1;
static float4 _634;

struct SPIRV_Cross_Output
{
    float4 _634 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _228;
static bool _249;
static float _267;
static float4 _278;
static float4 _288;
static float3 _307;
static float3 _332;
static float2 _421;
static float3 _434;
static float3 _441;
static float3 _447;
static float _456;
static float3 _493;
static float3 _542;
static float _613;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _204;
    if (_93.x)
    {
        _204 = _GrahamNearFade.yz;
    }
    else
    {
        _204 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _204.x, _204.y);
    float2 _225 = (-_175.zz) + _175.xy;
    _175 = float3(_225.x, _225.y, _175.z);
    _228 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _228;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _249 = _81.x < 0.0f;
    if ((int(_249) * (-1)) != 0)
    {
        discard;
    }
    _81 = vs_TEXCOORD6 + _WorldSpaceLightPos0.xyz;
    _267 = dot(_81, _81);
    _267 = rsqrt(_267);
    _81 = _267.xxx * _81;
    float2 _285 = vs_TEXCOORD0 * _NormalMap_ST.xy;
    _278 = float4(_285.x, _285.y, _278.z, _278.w);
    float2 _297 = _NormalMap.Sample(sampler_NormalMap, _278.xy).yw;
    _288 = float4(_297.x, _297.y, _288.z, _288.w);
    _288 = (_288.yxyx * 2.0f.xxxx) + (-1.0f).xxxx;
    _307.x = dot(_288.zw, _288.zw);
    _278 = _288 * _NormalStrength.xxxx;
    _307.x = min(_307.x, 1.0f);
    _307.x = (-_307.x) + 1.0f;
    _307.x = sqrt(_307.x);
    _332 = _278.www * vs_TEXCOORD5;
    _332 = (_278.zzz * vs_TEXCOORD4) + _332;
    _278 *= float4(_RefractionStrength, _RefractionStrength, _IceDepth, _IceDepth);
    _332 = (_307.xxx * vs_TEXCOORD3) + _332;
    _267 = dot(_332, _332);
    _267 = rsqrt(_267);
    _332 = _267.xxx * _332;
    _81.x = dot(_332, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    float2 _406 = _278.zw * 0.0199999995529651641845703125f.xx;
    _175 = float3(_406.x, _406.y, _175.z);
    float2 _417 = (_278.xy * _RefractionDistortion.xx) + _175.xy;
    _175 = float3(_417.x, _417.y, _175.z);
    _421 = vs_TEXCOORD1.xy / vs_TEXCOORD1.ww;
    float2 _431 = _175.xy + _421;
    _175 = float3(_431.x, _431.y, _175.z);
    _434 = _BackgroundTexture.Sample(sampler_BackgroundTexture, _175.xy).xyz;
    _441 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0).xyz;
    _447 = (_441 * _Color.xyz) + (-_434);
    _456 = _IceDepth * 0.300000011920928955078125f;
    _175 = (_456.xxx * _447) + _434;
    _456 = dot(vs_TEXCOORD6, -_WorldSpaceLightPos0.xyz);
    _456 = clamp(_456, 0.0f, 1.0f);
    _456 *= _456;
    _447 = _456.xxx * _ScatterColor.xyz;
    _307 = (_447 * _ScatterStrength.xxx) + _175;
    _493 = _LightColor0.xyz * _SpecColor.xyz;
    _307 = (_493 * _81.xxx) + _307;
    _81.x = dot(-vs_TEXCOORD6, _332);
    _81.x += _81.x;
    _81 = (_332 * (-_81.xxx)) + (-vs_TEXCOORD6);
    _267 = dot(vs_TEXCOORD6, _332);
    _267 = clamp(_267, 0.0f, 1.0f);
    _267 = (-_267) + 1.0f;
    _267 = log2(_267);
    _267 *= _FresnelPower;
    _267 = exp2(_267);
    _542 = _ReflectionCube.Sample(sampler_ReflectionCube, _81).xyz;
    _81 = _542 * float3(float3(_ReflectionStrength, _ReflectionStrength, _ReflectionStrength));
    _81 = (_81 * _267.xxx) + _307;
    _332 = (-_81) + _FresnelColor.xyz;
    _456 = _267 * _FresnelIntensity;
    _267 = ((-_267) * 0.300000011920928955078125f) + 1.0f;
    _267 = (_Alpha * _267) + (-1.0f);
    _81 = (_456.xxx * _332) + _81;
    _81 = (-_441) + _81;
    float2 _610 = (vs_TEXCOORD0 * _IceMask_ST.xy) + _IceMask_ST.zw;
    _332 = float3(_610.x, _610.y, _332.z);
    _613 = _IceMask.Sample(sampler_IceMask, _332.xy).x;
    float3 _625 = (_613.xxx * _81) + _441;
    _278 = float4(_625.x, _625.y, _625.z, _278.w);
    _278.w = (_613 * _267) + 1.0f;
    _634 = _278;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._634 = _634;
    return stage_output;
}
#elif PORT_FS == 1
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float4 _SpecColor;
float4 _NormalMap_ST;
float4 _Color;
float _NormalStrength;
float _RefractionStrength;
float _IceDepth;
float _RefractionDistortion;
float _FresnelPower;
float _FresnelIntensity;
float4 _FresnelColor;
float _Alpha;
float _Glossiness;
float _SpecularPower;
float4 _ScatterColor;
float _ScatterStrength;
float _ReflectionStrength;
float4 _IceMask_ST;

Texture2D<float4> _NormalMap;
SamplerState sampler_NormalMap;
Texture2D<float4> _BackgroundTexture;
SamplerState sampler_BackgroundTexture;
TextureCube<float4> _ReflectionCube;
SamplerState sampler_ReflectionCube;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _IceMask;
SamplerState sampler_IceMask;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD6;
static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;
static float4 vs_TEXCOORD1;
static float4 _648;

struct SPIRV_Cross_Output
{
    float4 _648 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _243;
static bool _264;
static float _282;
static float4 _293;
static float4 _303;
static float3 _322;
static float3 _347;
static float2 _436;
static float3 _449;
static float3 _456;
static float3 _462;
static float _471;
static float3 _508;
static float3 _557;
static float _627;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _219;
    if (_93.x)
    {
        _219 = _GrahamNearFade.yz;
    }
    else
    {
        _219 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _219.x, _219.y);
    float2 _240 = (-_175.zz) + _175.xy;
    _175 = float3(_240.x, _240.y, _175.z);
    _243 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _243;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _264 = _81.x < 0.0f;
    if ((int(_264) * (-1)) != 0)
    {
        discard;
    }
    _81 = vs_TEXCOORD6 + _WorldSpaceLightPos0.xyz;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = _282.xxx * _81;
    float2 _300 = vs_TEXCOORD0 * _NormalMap_ST.xy;
    _293 = float4(_300.x, _300.y, _293.z, _293.w);
    float2 _312 = _NormalMap.Sample(sampler_NormalMap, _293.xy).yw;
    _303 = float4(_312.x, _312.y, _303.z, _303.w);
    _303 = (_303.yxyx * 2.0f.xxxx) + (-1.0f).xxxx;
    _322.x = dot(_303.zw, _303.zw);
    _293 = _303 * _NormalStrength.xxxx;
    _322.x = min(_322.x, 1.0f);
    _322.x = (-_322.x) + 1.0f;
    _322.x = sqrt(_322.x);
    _347 = _293.www * vs_TEXCOORD5;
    _347 = (_293.zzz * vs_TEXCOORD4) + _347;
    _293 *= float4(_RefractionStrength, _RefractionStrength, _IceDepth, _IceDepth);
    _347 = (_322.xxx * vs_TEXCOORD3) + _347;
    _282 = dot(_347, _347);
    _282 = rsqrt(_282);
    _347 = _282.xxx * _347;
    _81.x = dot(_347, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    float2 _421 = _293.zw * 0.0199999995529651641845703125f.xx;
    _175 = float3(_421.x, _421.y, _175.z);
    float2 _432 = (_293.xy * _RefractionDistortion.xx) + _175.xy;
    _175 = float3(_432.x, _432.y, _175.z);
    _436 = vs_TEXCOORD1.xy / vs_TEXCOORD1.ww;
    float2 _446 = _175.xy + _436;
    _175 = float3(_446.x, _446.y, _175.z);
    _449 = _BackgroundTexture.Sample(sampler_BackgroundTexture, _175.xy).xyz;
    _456 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0).xyz;
    _462 = (_456 * _Color.xyz) + (-_449);
    _471 = _IceDepth * 0.300000011920928955078125f;
    _175 = (_471.xxx * _462) + _449;
    _471 = dot(vs_TEXCOORD6, -_WorldSpaceLightPos0.xyz);
    _471 = clamp(_471, 0.0f, 1.0f);
    _471 *= _471;
    _462 = _471.xxx * _ScatterColor.xyz;
    _322 = (_462 * _ScatterStrength.xxx) + _175;
    _508 = _LightColor0.xyz * _SpecColor.xyz;
    _322 = (_508 * _81.xxx) + _322;
    _81.x = dot(-vs_TEXCOORD6, _347);
    _81.x += _81.x;
    _81 = (_347 * (-_81.xxx)) + (-vs_TEXCOORD6);
    _282 = dot(vs_TEXCOORD6, _347);
    _282 = clamp(_282, 0.0f, 1.0f);
    _282 = (-_282) + 1.0f;
    _282 = log2(_282);
    _282 *= _FresnelPower;
    _282 = exp2(_282);
    _557 = _ReflectionCube.Sample(sampler_ReflectionCube, _81).xyz;
    _81 = _557 * float3(float3(_ReflectionStrength, _ReflectionStrength, _ReflectionStrength));
    _81 = (_81 * _282.xxx) + _322;
    _347 = (-_81) + _FresnelColor.xyz;
    _471 = _282 * _FresnelIntensity;
    _282 = ((-_282) * 0.300000011920928955078125f) + 1.0f;
    _282 = (_Alpha * _282) + (-1.0f);
    _81 = (_471.xxx * _347) + _81;
    _81 = (-_456) + _81;
    float2 _624 = (vs_TEXCOORD0 * _IceMask_ST.xy) + _IceMask_ST.zw;
    _347 = float3(_624.x, _624.y, _347.z);
    _627 = _IceMask.Sample(sampler_IceMask, _347.xy).x;
    float3 _639 = (_627.xxx * _81) + _456;
    _293 = float4(_639.x, _639.y, _639.z, _293.w);
    _293.w = (_627 * _282) + 1.0f;
    _648 = _293;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._648 = _648;
    return stage_output;
}
#elif PORT_FS == 2
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float4 _SpecColor;
float4 _NormalMap_ST;
float4 _Color;
float _NormalStrength;
float _RefractionStrength;
float _IceDepth;
float _RefractionDistortion;
float _FresnelPower;
float _FresnelIntensity;
float4 _FresnelColor;
float _Alpha;
float _Glossiness;
float _SpecularPower;
float4 _ScatterColor;
float _ScatterStrength;
float _ReflectionStrength;
float4 _IceMask_ST;

Texture2D<float4> _NormalMap;
SamplerState sampler_NormalMap;
Texture2D<float4> _BackgroundTexture;
SamplerState sampler_BackgroundTexture;
TextureCube<float4> _ReflectionCube;
SamplerState sampler_ReflectionCube;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _IceMask;
SamplerState sampler_IceMask;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD6;
static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;
static float4 vs_TEXCOORD1;
static float vs_TEXCOORD7;
static float4 _653;

struct SPIRV_Cross_Output
{
    float4 _653 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _228;
static bool _249;
static float _267;
static float4 _278;
static float4 _288;
static float3 _307;
static float3 _332;
static float2 _421;
static float3 _434;
static float3 _441;
static float3 _447;
static float _456;
static float3 _493;
static float3 _542;
static float _614;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _204;
    if (_93.x)
    {
        _204 = _GrahamNearFade.yz;
    }
    else
    {
        _204 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _204.x, _204.y);
    float2 _225 = (-_175.zz) + _175.xy;
    _175 = float3(_225.x, _225.y, _175.z);
    _228 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _228;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _249 = _81.x < 0.0f;
    if ((int(_249) * (-1)) != 0)
    {
        discard;
    }
    _81 = vs_TEXCOORD6 + _WorldSpaceLightPos0.xyz;
    _267 = dot(_81, _81);
    _267 = rsqrt(_267);
    _81 = _267.xxx * _81;
    float2 _285 = vs_TEXCOORD0 * _NormalMap_ST.xy;
    _278 = float4(_285.x, _285.y, _278.z, _278.w);
    float2 _297 = _NormalMap.Sample(sampler_NormalMap, _278.xy).yw;
    _288 = float4(_297.x, _297.y, _288.z, _288.w);
    _288 = (_288.yxyx * 2.0f.xxxx) + (-1.0f).xxxx;
    _307.x = dot(_288.zw, _288.zw);
    _278 = _288 * _NormalStrength.xxxx;
    _307.x = min(_307.x, 1.0f);
    _307.x = (-_307.x) + 1.0f;
    _307.x = sqrt(_307.x);
    _332 = _278.www * vs_TEXCOORD5;
    _332 = (_278.zzz * vs_TEXCOORD4) + _332;
    _278 *= float4(_RefractionStrength, _RefractionStrength, _IceDepth, _IceDepth);
    _332 = (_307.xxx * vs_TEXCOORD3) + _332;
    _267 = dot(_332, _332);
    _267 = rsqrt(_267);
    _332 = _267.xxx * _332;
    _81.x = dot(_332, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    float2 _406 = _278.zw * 0.0199999995529651641845703125f.xx;
    _175 = float3(_406.x, _406.y, _175.z);
    float2 _417 = (_278.xy * _RefractionDistortion.xx) + _175.xy;
    _175 = float3(_417.x, _417.y, _175.z);
    _421 = vs_TEXCOORD1.xy / vs_TEXCOORD1.ww;
    float2 _431 = _175.xy + _421;
    _175 = float3(_431.x, _431.y, _175.z);
    _434 = _BackgroundTexture.Sample(sampler_BackgroundTexture, _175.xy).xyz;
    _441 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0).xyz;
    _447 = (_441 * _Color.xyz) + (-_434);
    _456 = _IceDepth * 0.300000011920928955078125f;
    _175 = (_456.xxx * _447) + _434;
    _456 = dot(vs_TEXCOORD6, -_WorldSpaceLightPos0.xyz);
    _456 = clamp(_456, 0.0f, 1.0f);
    _456 *= _456;
    _447 = _456.xxx * _ScatterColor.xyz;
    _307 = (_447 * _ScatterStrength.xxx) + _175;
    _493 = _LightColor0.xyz * _SpecColor.xyz;
    _307 = (_493 * _81.xxx) + _307;
    _81.x = dot(-vs_TEXCOORD6, _332);
    _81.x += _81.x;
    _81 = (_332 * (-_81.xxx)) + (-vs_TEXCOORD6);
    _267 = dot(vs_TEXCOORD6, _332);
    _267 = clamp(_267, 0.0f, 1.0f);
    _267 = (-_267) + 1.0f;
    _267 = log2(_267);
    _267 *= _FresnelPower;
    _267 = exp2(_267);
    _542 = _ReflectionCube.Sample(sampler_ReflectionCube, _81).xyz;
    _81 = _542 * float3(float3(_ReflectionStrength, _ReflectionStrength, _ReflectionStrength));
    _81 = (_81 * _267.xxx) + _307;
    _332 = (-_81) + _FresnelColor.xyz;
    _456 = _267 * _FresnelIntensity;
    _267 = ((-_267) * 0.300000011920928955078125f) + 1.0f;
    _267 = (_Alpha * _267) + (-1.0f);
    _81 = (_456.xxx * _332) + _81;
    _81 = (-_441) + _81;
    float2 _611 = (vs_TEXCOORD0 * _IceMask_ST.xy) + _IceMask_ST.zw;
    _332 = float3(_611.x, _611.y, _332.z);
    _614 = _IceMask.Sample(sampler_IceMask, _332.xy).x;
    _81 = (_614.xxx * _81) + _441;
    _278.w = (_614 * _267) + 1.0f;
    _81 += (-unity_FogColor.xyz);
    _267 = vs_TEXCOORD7;
    _267 = clamp(_267, 0.0f, 1.0f);
    float3 _649 = (_267.xxx * _81) + unity_FogColor.xyz;
    _278 = float4(_649.x, _649.y, _649.z, _278.w);
    _653 = _278;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD7 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._653 = _653;
    return stage_output;
}
#elif PORT_FS == 3
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float4 _SpecColor;
float4 _NormalMap_ST;
float4 _Color;
float _NormalStrength;
float _RefractionStrength;
float _IceDepth;
float _RefractionDistortion;
float _FresnelPower;
float _FresnelIntensity;
float4 _FresnelColor;
float _Alpha;
float _Glossiness;
float _SpecularPower;
float4 _ScatterColor;
float _ScatterStrength;
float _ReflectionStrength;
float4 _IceMask_ST;

Texture2D<float4> _NormalMap;
SamplerState sampler_NormalMap;
Texture2D<float4> _BackgroundTexture;
SamplerState sampler_BackgroundTexture;
TextureCube<float4> _ReflectionCube;
SamplerState sampler_ReflectionCube;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _IceMask;
SamplerState sampler_IceMask;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD6;
static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;
static float4 vs_TEXCOORD1;
static float vs_TEXCOORD7;
static float4 _667;

struct SPIRV_Cross_Output
{
    float4 _667 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _243;
static bool _264;
static float _282;
static float4 _293;
static float4 _303;
static float3 _322;
static float3 _347;
static float2 _436;
static float3 _449;
static float3 _456;
static float3 _462;
static float _471;
static float3 _508;
static float3 _557;
static float _628;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _219;
    if (_93.x)
    {
        _219 = _GrahamNearFade.yz;
    }
    else
    {
        _219 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _219.x, _219.y);
    float2 _240 = (-_175.zz) + _175.xy;
    _175 = float3(_240.x, _240.y, _175.z);
    _243 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _243;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _264 = _81.x < 0.0f;
    if ((int(_264) * (-1)) != 0)
    {
        discard;
    }
    _81 = vs_TEXCOORD6 + _WorldSpaceLightPos0.xyz;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = _282.xxx * _81;
    float2 _300 = vs_TEXCOORD0 * _NormalMap_ST.xy;
    _293 = float4(_300.x, _300.y, _293.z, _293.w);
    float2 _312 = _NormalMap.Sample(sampler_NormalMap, _293.xy).yw;
    _303 = float4(_312.x, _312.y, _303.z, _303.w);
    _303 = (_303.yxyx * 2.0f.xxxx) + (-1.0f).xxxx;
    _322.x = dot(_303.zw, _303.zw);
    _293 = _303 * _NormalStrength.xxxx;
    _322.x = min(_322.x, 1.0f);
    _322.x = (-_322.x) + 1.0f;
    _322.x = sqrt(_322.x);
    _347 = _293.www * vs_TEXCOORD5;
    _347 = (_293.zzz * vs_TEXCOORD4) + _347;
    _293 *= float4(_RefractionStrength, _RefractionStrength, _IceDepth, _IceDepth);
    _347 = (_322.xxx * vs_TEXCOORD3) + _347;
    _282 = dot(_347, _347);
    _282 = rsqrt(_282);
    _347 = _282.xxx * _347;
    _81.x = dot(_347, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    float2 _421 = _293.zw * 0.0199999995529651641845703125f.xx;
    _175 = float3(_421.x, _421.y, _175.z);
    float2 _432 = (_293.xy * _RefractionDistortion.xx) + _175.xy;
    _175 = float3(_432.x, _432.y, _175.z);
    _436 = vs_TEXCOORD1.xy / vs_TEXCOORD1.ww;
    float2 _446 = _175.xy + _436;
    _175 = float3(_446.x, _446.y, _175.z);
    _449 = _BackgroundTexture.Sample(sampler_BackgroundTexture, _175.xy).xyz;
    _456 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0).xyz;
    _462 = (_456 * _Color.xyz) + (-_449);
    _471 = _IceDepth * 0.300000011920928955078125f;
    _175 = (_471.xxx * _462) + _449;
    _471 = dot(vs_TEXCOORD6, -_WorldSpaceLightPos0.xyz);
    _471 = clamp(_471, 0.0f, 1.0f);
    _471 *= _471;
    _462 = _471.xxx * _ScatterColor.xyz;
    _322 = (_462 * _ScatterStrength.xxx) + _175;
    _508 = _LightColor0.xyz * _SpecColor.xyz;
    _322 = (_508 * _81.xxx) + _322;
    _81.x = dot(-vs_TEXCOORD6, _347);
    _81.x += _81.x;
    _81 = (_347 * (-_81.xxx)) + (-vs_TEXCOORD6);
    _282 = dot(vs_TEXCOORD6, _347);
    _282 = clamp(_282, 0.0f, 1.0f);
    _282 = (-_282) + 1.0f;
    _282 = log2(_282);
    _282 *= _FresnelPower;
    _282 = exp2(_282);
    _557 = _ReflectionCube.Sample(sampler_ReflectionCube, _81).xyz;
    _81 = _557 * float3(float3(_ReflectionStrength, _ReflectionStrength, _ReflectionStrength));
    _81 = (_81 * _282.xxx) + _322;
    _347 = (-_81) + _FresnelColor.xyz;
    _471 = _282 * _FresnelIntensity;
    _282 = ((-_282) * 0.300000011920928955078125f) + 1.0f;
    _282 = (_Alpha * _282) + (-1.0f);
    _81 = (_471.xxx * _347) + _81;
    _81 = (-_456) + _81;
    float2 _625 = (vs_TEXCOORD0 * _IceMask_ST.xy) + _IceMask_ST.zw;
    _347 = float3(_625.x, _625.y, _347.z);
    _628 = _IceMask.Sample(sampler_IceMask, _347.xy).x;
    _81 = (_628.xxx * _81) + _456;
    _293.w = (_628 * _282) + 1.0f;
    _81 += (-unity_FogColor.xyz);
    _282 = vs_TEXCOORD7;
    _282 = clamp(_282, 0.0f, 1.0f);
    float3 _663 = (_282.xxx * _81) + unity_FogColor.xyz;
    _293 = float4(_663.x, _663.y, _663.z, _293.w);
    _667 = _293;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD7 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._667 = _667;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
        Pass
        {
            Name "ICE_ADDITIVE"
            Tags { "LIGHTMODE" = "FORWARDADD" "SHADOWSUPPORT" = "true" }
            Blend One One
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            #pragma multi_compile _ SHADOWS_SCREEN SHADOWS_SOFT
            #pragma multi_compile _ DIRECTIONAL SPOT DIRECTIONAL_COOKIE SHADOWS_CUBE
            #pragma multi_compile _ POINT POINT_COOKIE SHADOWS_DEPTH
            // shipped 0.2: DIRECTIONAL
            // shipped 0.2: DIRECTIONAL SHADOWS_SCREEN
            // shipped 0.2: DIRECTIONAL_COOKIE
            // shipped 0.2: POINT
            // shipped 0.2: POINT SHADOWS_CUBE
            // shipped 0.2: POINT SHADOWS_SOFT SHADOWS_CUBE
            // shipped 0.2: POINT_COOKIE
            // shipped 0.2: POINT_COOKIE SHADOWS_CUBE
            // shipped 0.2: POINT_COOKIE SHADOWS_SOFT SHADOWS_CUBE
            // shipped 0.2: SHADOWS_SCREEN DIRECTIONAL_COOKIE
            // shipped 0.2: SPOT
            // shipped 0.2: SPOT SHADOWS_DEPTH
            // shipped 0.2: SPOT SHADOWS_DEPTH SHADOWS_SOFT
            // shipped 0.2: STEREO_MULTIVIEW_ON DIRECTIONAL
            // shipped 0.2: STEREO_MULTIVIEW_ON DIRECTIONAL SHADOWS_SCREEN
            // shipped 0.2: STEREO_MULTIVIEW_ON DIRECTIONAL_COOKIE
            // shipped 0.2: STEREO_MULTIVIEW_ON POINT
            // shipped 0.2: STEREO_MULTIVIEW_ON POINT SHADOWS_CUBE
            // shipped 0.2: STEREO_MULTIVIEW_ON POINT SHADOWS_SOFT SHADOWS_CUBE
            // shipped 0.2: STEREO_MULTIVIEW_ON POINT_COOKIE
            // shipped 0.2: STEREO_MULTIVIEW_ON POINT_COOKIE SHADOWS_CUBE
            // shipped 0.2: STEREO_MULTIVIEW_ON POINT_COOKIE SHADOWS_SOFT SHADOWS_CUBE
            // shipped 0.2: STEREO_MULTIVIEW_ON SHADOWS_SCREEN DIRECTIONAL_COOKIE
            // shipped 0.2: STEREO_MULTIVIEW_ON SPOT
            // shipped 0.2: STEREO_MULTIVIEW_ON SPOT SHADOWS_DEPTH
            // shipped 0.2: STEREO_MULTIVIEW_ON SPOT SHADOWS_DEPTH SHADOWS_SOFT
            #if defined(STEREO_MULTIVIEW_ON) && defined(POINT) && defined(SHADOWS_SOFT) && defined(SHADOWS_CUBE)
            #define PORT_VS 5
            #define PORT_FS 13
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(POINT_COOKIE) && defined(SHADOWS_SOFT) && defined(SHADOWS_CUBE)
            #define PORT_VS 5
            #define PORT_FS 13
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(SPOT) && defined(SHADOWS_DEPTH) && defined(SHADOWS_SOFT)
            #define PORT_VS 3
            #define PORT_FS 7
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL) && defined(SHADOWS_SCREEN)
            #define PORT_VS 3
            #define PORT_FS 9
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(SHADOWS_SCREEN) && defined(DIRECTIONAL_COOKIE)
            #define PORT_VS 3
            #define PORT_FS 9
            #define PORT_IO 1
            #elif defined(POINT) && defined(SHADOWS_SOFT) && defined(SHADOWS_CUBE)
            #define PORT_VS 4
            #define PORT_FS 12
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(POINT) && defined(SHADOWS_CUBE)
            #define PORT_VS 5
            #define PORT_FS 11
            #define PORT_IO 2
            #elif defined(POINT_COOKIE) && defined(SHADOWS_SOFT) && defined(SHADOWS_CUBE)
            #define PORT_VS 4
            #define PORT_FS 12
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(POINT_COOKIE) && defined(SHADOWS_CUBE)
            #define PORT_VS 5
            #define PORT_FS 11
            #define PORT_IO 2
            #elif defined(SPOT) && defined(SHADOWS_DEPTH) && defined(SHADOWS_SOFT)
            #define PORT_VS 2
            #define PORT_FS 6
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(SPOT) && defined(SHADOWS_DEPTH)
            #define PORT_VS 3
            #define PORT_FS 5
            #define PORT_IO 1
            #elif defined(DIRECTIONAL) && defined(SHADOWS_SCREEN)
            #define PORT_VS 2
            #define PORT_FS 8
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL)
            #define PORT_VS 1
            #define PORT_FS 3
            #define PORT_IO 0
            #elif defined(SHADOWS_SCREEN) && defined(DIRECTIONAL_COOKIE)
            #define PORT_VS 2
            #define PORT_FS 8
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(DIRECTIONAL_COOKIE)
            #define PORT_VS 1
            #define PORT_FS 3
            #define PORT_IO 0
            #elif defined(POINT) && defined(SHADOWS_CUBE)
            #define PORT_VS 4
            #define PORT_FS 10
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(POINT)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(POINT_COOKIE) && defined(SHADOWS_CUBE)
            #define PORT_VS 4
            #define PORT_FS 10
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(POINT_COOKIE)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(SPOT) && defined(SHADOWS_DEPTH)
            #define PORT_VS 2
            #define PORT_FS 4
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(SPOT)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
            #elif defined(DIRECTIONAL_COOKIE)
            #define PORT_VS 0
            #define PORT_FS 2
            #define PORT_IO 0
            #elif defined(POINT)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(POINT_COOKIE)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(SPOT)
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #else
            #define PORT_VS 0
            #define PORT_FS 2
            #define PORT_IO 0
            #endif
#if PORT_IO == 0
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float2 io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float2 io_TEXCOORD3 : TEXCOORD3;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float2 io_TEXCOORD4 : TEXCOORD4;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float2 io_TEXCOORD4 : TEXCOORD4;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float2 io_TEXCOORD4 : TEXCOORD4;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float2 io_TEXCOORD4 : TEXCOORD4;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float4 _NormalMap_ST;
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _100;
static float3 _112;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _112 : NORMAL;
    float2 _100 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static float4 _62;
static float _134;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _59 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_59.x, _59.y, _59.z, _9.w);
    _62 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _62 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _62;
    _62 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _62;
    gl_Position = (transpose(unity_MatrixVP)[3] * _45.wwww) + _62;
    vs_TEXCOORD0 = (_100 * _NormalMap_ST.xy) + _NormalMap_ST.zw;
    _45.x = dot(_112, transpose(unity_WorldToObject)[0].xyz);
    _45.y = dot(_112, transpose(unity_WorldToObject)[1].xyz);
    _45.z = dot(_112, transpose(unity_WorldToObject)[2].xyz);
    _134 = dot(_45.xyz, _45.xyz);
    _134 = rsqrt(_134);
    vs_TEXCOORD1 = _134.xxx * _45.xyz;
    vs_TEXCOORD2 = _9.xyz;
    float3 _158 = (-_9.xyz) + _WorldSpaceCameraPos;
    _9 = float4(_158.x, _158.y, _158.z, _9.w);
    _134 = dot(_9.xyz, _9.xyz);
    _134 = rsqrt(_134);
    vs_TEXCOORD3 = _134.xxx * _9.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _100 = stage_input._100;
    _112 = stage_input._112;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 1
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 _NormalMap_ST;
};

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _128;
static float3 _139;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _139 : NORMAL;
    float2 _128 : TEXCOORD0;
};

static float4 _9;
static float4 _43;
static int _62;
static float4 _68;
static float _160;
static uint _179;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _43 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _58 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_58.x, _58.y, _58.z, _9.w);
    _62 = int(gl_ViewID) << 2;
    _68 = _43.yyyy * transpose(unity_StereoMatrixVP[uint(_62 + 1) / 4u])[uint(_62 + 1) % 4u];
    _68 = (transpose(unity_StereoMatrixVP[uint(_62) / 4u])[uint(_62) % 4u] * _43.xxxx) + _68;
    _68 = (transpose(unity_StereoMatrixVP[uint(_62 + 2) / 4u])[uint(_62 + 2) % 4u] * _43.zzzz) + _68;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_62 + 3) / 4u])[uint(_62 + 3) % 4u] * _43.wwww) + _68;
    vs_TEXCOORD0 = (_128 * _NormalMap_ST.xy) + _NormalMap_ST.zw;
    _43.x = dot(_139, transpose(unity_WorldToObject)[0].xyz);
    _43.y = dot(_139, transpose(unity_WorldToObject)[1].xyz);
    _43.z = dot(_139, transpose(unity_WorldToObject)[2].xyz);
    _160 = dot(_43.xyz, _43.xyz);
    _160 = rsqrt(_160);
    vs_TEXCOORD1 = _160.xxx * _43.xyz;
    vs_TEXCOORD2 = _9.xyz;
    _179 = gl_ViewID;
    float3 _190 = (-_9.xyz) + unity_StereoWorldSpaceCameraPos[int(_179)];
    _9 = float4(_190.x, _190.y, _190.z, _9.w);
    _160 = dot(_9.xyz, _9.xyz);
    _160 = rsqrt(_160);
    vs_TEXCOORD3 = _160.xxx * _9.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _128 = stage_input._128;
    _139 = stage_input._139;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 2
cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4x4 unity_WorldToShadow[4];
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float4 _NormalMap_ST;
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _92;
static float3 _104;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _104 : NORMAL;
    float2 _92 : TEXCOORD0;
};

static float4 _9;
static float4 _47;
static float4 _53;
static float _126;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _47 = _9 + transpose(unity_ObjectToWorld)[3];
    _53 = _47.yyyy * transpose(unity_MatrixVP)[1];
    _53 = (transpose(unity_MatrixVP)[0] * _47.xxxx) + _53;
    _53 = (transpose(unity_MatrixVP)[2] * _47.zzzz) + _53;
    gl_Position = (transpose(unity_MatrixVP)[3] * _47.wwww) + _53;
    vs_TEXCOORD0 = (_92 * _NormalMap_ST.xy) + _NormalMap_ST.zw;
    _47.x = dot(_104, transpose(unity_WorldToObject)[0].xyz);
    _47.y = dot(_104, transpose(unity_WorldToObject)[1].xyz);
    _47.z = dot(_104, transpose(unity_WorldToObject)[2].xyz);
    _126 = dot(_47.xyz, _47.xyz);
    _126 = rsqrt(_126);
    vs_TEXCOORD1 = _126.xxx * _47.xyz;
    float3 _149 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _47 = float4(_149.x, _149.y, _149.z, _47.w);
    _9 = (transpose(unity_ObjectToWorld)[3] * _11.wwww) + _9;
    vs_TEXCOORD2 = _47.xyz;
    float3 _168 = (-_47.xyz) + _WorldSpaceCameraPos;
    _47 = float4(_168.x, _168.y, _168.z, _47.w);
    _126 = dot(_47.xyz, _47.xyz);
    _126 = rsqrt(_126);
    vs_TEXCOORD3 = _126.xxx * _47.xyz;
    _47 = _9.yyyy * transpose(unity_WorldToShadow[0])[1];
    _47 = (transpose(unity_WorldToShadow[0])[0] * _9.xxxx) + _47;
    _47 = (transpose(unity_WorldToShadow[0])[2] * _9.zzzz) + _47;
    vs_TEXCOORD4 = (transpose(unity_WorldToShadow[0])[3] * _9.wwww) + _47;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _92 = stage_input._92;
    _104 = stage_input._104;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD4;
    return stage_output;
}
#elif PORT_VS == 3
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

cbuffer PortVertexGlobals
{
    float4x4 unity_WorldToShadow[4];
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 _NormalMap_ST;
};

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _119;
static float3 _130;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _130 : NORMAL;
    float2 _119 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static int _52;
static float4 _58;
static float _151;
static uint _188;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    _52 = int(gl_ViewID) << 2;
    _58 = _45.yyyy * transpose(unity_StereoMatrixVP[uint(_52 + 1) / 4u])[uint(_52 + 1) % 4u];
    _58 = (transpose(unity_StereoMatrixVP[uint(_52) / 4u])[uint(_52) % 4u] * _45.xxxx) + _58;
    _58 = (transpose(unity_StereoMatrixVP[uint(_52 + 2) / 4u])[uint(_52 + 2) % 4u] * _45.zzzz) + _58;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_52 + 3) / 4u])[uint(_52 + 3) % 4u] * _45.wwww) + _58;
    vs_TEXCOORD0 = (_119 * _NormalMap_ST.xy) + _NormalMap_ST.zw;
    _45.x = dot(_130, transpose(unity_WorldToObject)[0].xyz);
    _45.y = dot(_130, transpose(unity_WorldToObject)[1].xyz);
    _45.z = dot(_130, transpose(unity_WorldToObject)[2].xyz);
    _151 = dot(_45.xyz, _45.xyz);
    _151 = rsqrt(_151);
    vs_TEXCOORD1 = _151.xxx * _45.xyz;
    float3 _174 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _45 = float4(_174.x, _174.y, _174.z, _45.w);
    _9 = (transpose(unity_ObjectToWorld)[3] * _11.wwww) + _9;
    vs_TEXCOORD2 = _45.xyz;
    _188 = gl_ViewID;
    float3 _199 = (-_45.xyz) + unity_StereoWorldSpaceCameraPos[int(_188)];
    _45 = float4(_199.x, _199.y, _199.z, _45.w);
    _151 = dot(_45.xyz, _45.xyz);
    _151 = rsqrt(_151);
    vs_TEXCOORD3 = _151.xxx * _45.xyz;
    _45 = _9.yyyy * transpose(unity_WorldToShadow[0])[1];
    _45 = (transpose(unity_WorldToShadow[0])[0] * _9.xxxx) + _45;
    _45 = (transpose(unity_WorldToShadow[0])[2] * _9.zzzz) + _45;
    vs_TEXCOORD4 = (transpose(unity_WorldToShadow[0])[3] * _9.wwww) + _45;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _119 = stage_input._119;
    _130 = stage_input._130;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD4;
    return stage_output;
}
#elif PORT_VS == 4
cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4 _LightPositionRange;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float4 _NormalMap_ST;
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _101;
static float3 _113;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _113 : NORMAL;
    float2 _101 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static float4 _62;
static float _135;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _59 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_59.x, _59.y, _59.z, _9.w);
    _62 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _62 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _62;
    _62 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _62;
    gl_Position = (transpose(unity_MatrixVP)[3] * _45.wwww) + _62;
    vs_TEXCOORD0 = (_101 * _NormalMap_ST.xy) + _NormalMap_ST.zw;
    _45.x = dot(_113, transpose(unity_WorldToObject)[0].xyz);
    _45.y = dot(_113, transpose(unity_WorldToObject)[1].xyz);
    _45.z = dot(_113, transpose(unity_WorldToObject)[2].xyz);
    _135 = dot(_45.xyz, _45.xyz);
    _135 = rsqrt(_135);
    vs_TEXCOORD1 = _135.xxx * _45.xyz;
    vs_TEXCOORD2 = _9.xyz;
    float3 _159 = (-_9.xyz) + _WorldSpaceCameraPos;
    _45 = float4(_159.x, _159.y, _159.z, _45.w);
    vs_TEXCOORD4 = _9.xyz + (-_LightPositionRange.xyz);
    _9.x = dot(_45.xyz, _45.xyz);
    _9.x = rsqrt(_9.x);
    vs_TEXCOORD3 = _9.xxx * _45.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _101 = stage_input._101;
    _113 = stage_input._113;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 5
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

cbuffer PortVertexGlobals
{
    float4 _LightPositionRange;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 _NormalMap_ST;
};

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _128;
static float3 _139;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _139 : NORMAL;
    float2 _128 : TEXCOORD0;
};

static float4 _9;
static float4 _43;
static int _62;
static float4 _68;
static float _160;
static uint _179;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _43 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _58 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_58.x, _58.y, _58.z, _9.w);
    _62 = int(gl_ViewID) << 2;
    _68 = _43.yyyy * transpose(unity_StereoMatrixVP[uint(_62 + 1) / 4u])[uint(_62 + 1) % 4u];
    _68 = (transpose(unity_StereoMatrixVP[uint(_62) / 4u])[uint(_62) % 4u] * _43.xxxx) + _68;
    _68 = (transpose(unity_StereoMatrixVP[uint(_62 + 2) / 4u])[uint(_62 + 2) % 4u] * _43.zzzz) + _68;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_62 + 3) / 4u])[uint(_62 + 3) % 4u] * _43.wwww) + _68;
    vs_TEXCOORD0 = (_128 * _NormalMap_ST.xy) + _NormalMap_ST.zw;
    _43.x = dot(_139, transpose(unity_WorldToObject)[0].xyz);
    _43.y = dot(_139, transpose(unity_WorldToObject)[1].xyz);
    _43.z = dot(_139, transpose(unity_WorldToObject)[2].xyz);
    _160 = dot(_43.xyz, _43.xyz);
    _160 = rsqrt(_160);
    vs_TEXCOORD1 = _160.xxx * _43.xyz;
    vs_TEXCOORD2 = _9.xyz;
    _179 = gl_ViewID;
    float3 _190 = (-_9.xyz) + unity_StereoWorldSpaceCameraPos[int(_179)];
    _43 = float4(_190.x, _190.y, _190.z, _43.w);
    vs_TEXCOORD4 = _9.xyz + (-_LightPositionRange.xyz);
    _9.x = dot(_43.xyz, _43.xyz);
    _9.x = rsqrt(_9.x);
    vs_TEXCOORD3 = _9.xxx * _43.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _128 = stage_input._128;
    _139 = stage_input._139;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;


static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _328;

struct SPIRV_Cross_Output
{
    float4 _328 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _228;
static bool _249;
static float _267;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _204;
    if (_93.x)
    {
        _204 = _GrahamNearFade.yz;
    }
    else
    {
        _204 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _204.x, _204.y);
    float2 _225 = (-_175.zz) + _175.xy;
    _175 = float3(_225.x, _225.y, _175.z);
    _228 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _228;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _249 = _81.x < 0.0f;
    if ((int(_249) * (-1)) != 0)
    {
        discard;
    }
    _81 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _267 = dot(_81, _81);
    _267 = rsqrt(_267);
    _81 = (_81 * _267.xxx) + vs_TEXCOORD3;
    _267 = dot(_81, _81);
    _267 = rsqrt(_267);
    _81 = _267.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    _81 = _81.xxx * _LightColor0.xyz;
    _81 *= 0.5f.xxx;
    _328 = float4(_81.x, _81.y, _81.z, _328.w);
    _328.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._328 = _328;
    return stage_output;
}
#elif PORT_FS == 1
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;


static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _343;

struct SPIRV_Cross_Output
{
    float4 _343 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _243;
static bool _264;
static float _282;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _219;
    if (_93.x)
    {
        _219 = _GrahamNearFade.yz;
    }
    else
    {
        _219 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _219.x, _219.y);
    float2 _240 = (-_175.zz) + _175.xy;
    _175 = float3(_240.x, _240.y, _175.z);
    _243 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _243;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _264 = _81.x < 0.0f;
    if ((int(_264) * (-1)) != 0)
    {
        discard;
    }
    _81 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = (_81 * _282.xxx) + vs_TEXCOORD3;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = _282.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    _81 = _81.xxx * _LightColor0.xyz;
    _81 *= 0.5f.xxx;
    _343 = float4(_81.x, _81.y, _81.z, _343.w);
    _343.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._343 = _343;
    return stage_output;
}
#elif PORT_FS == 2
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;


static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _331;

struct SPIRV_Cross_Output
{
    float4 _331 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _228;
static bool _249;
static float _282;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _204;
    if (_93.x)
    {
        _204 = _GrahamNearFade.yz;
    }
    else
    {
        _204 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _204.x, _204.y);
    float2 _225 = (-_175.zz) + _175.xy;
    _175 = float3(_225.x, _225.y, _175.z);
    _228 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _228;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _249 = _81.x < 0.0f;
    if ((int(_249) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(_WorldSpaceLightPos0.xyz, _WorldSpaceLightPos0.xyz);
    _81.x = rsqrt(_81.x);
    _81 = (_WorldSpaceLightPos0.xyz * _81.xxx) + vs_TEXCOORD3;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = _282.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    _81 = _81.xxx * _LightColor0.xyz;
    _81 *= 0.5f.xxx;
    _331 = float4(_81.x, _81.y, _81.z, _331.w);
    _331.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._331 = _331;
    return stage_output;
}
#elif PORT_FS == 3
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;


static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _346;

struct SPIRV_Cross_Output
{
    float4 _346 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _243;
static bool _264;
static float _297;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _219;
    if (_93.x)
    {
        _219 = _GrahamNearFade.yz;
    }
    else
    {
        _219 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _219.x, _219.y);
    float2 _240 = (-_175.zz) + _175.xy;
    _175 = float3(_240.x, _240.y, _175.z);
    _243 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _243;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _264 = _81.x < 0.0f;
    if ((int(_264) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(_WorldSpaceLightPos0.xyz, _WorldSpaceLightPos0.xyz);
    _81.x = rsqrt(_81.x);
    _81 = (_WorldSpaceLightPos0.xyz * _81.xxx) + vs_TEXCOORD3;
    _297 = dot(_81, _81);
    _297 = rsqrt(_297);
    _81 = _297.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    _81 = _81.xxx * _LightColor0.xyz;
    _81 *= 0.5f.xxx;
    _346 = float4(_81.x, _81.y, _81.z, _346.w);
    _346.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._346 = _346;
    return stage_output;
}
#elif PORT_FS == 4
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;

Texture2D<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD4;
static float4 _368;

struct SPIRV_Cross_Output
{
    float4 _368 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _228;
static bool _249;
static float _267;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _204;
    if (_93.x)
    {
        _204 = _GrahamNearFade.yz;
    }
    else
    {
        _204 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _204.x, _204.y);
    float2 _225 = (-_175.zz) + _175.xy;
    _175 = float3(_225.x, _225.y, _175.z);
    _228 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _228;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _249 = _81.x < 0.0f;
    if ((int(_249) * (-1)) != 0)
    {
        discard;
    }
    _81 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _267 = dot(_81, _81);
    _267 = rsqrt(_267);
    _81 = (_81 * _267.xxx) + vs_TEXCOORD3;
    _267 = dot(_81, _81);
    _267 = rsqrt(_267);
    _81 = _267.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    _175 = vs_TEXCOORD4.xyz / vs_TEXCOORD4.www;
    float3 _324 = float3(_175.xy, _175.z);
    _175.x = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _324.xy, _324.z);
    _228 = (-_LightShadowData.x) + 1.0f;
    _175.x = (_175.x * _228) + _LightShadowData.x;
    _175 = _175.xxx * _LightColor0.xyz;
    _81 = _81.xxx * _175;
    _81 *= 0.5f.xxx;
    _368 = float4(_81.x, _81.y, _81.z, _368.w);
    _368.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._368 = _368;
    return stage_output;
}
#elif PORT_FS == 5
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;

Texture2D<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD4;
static float4 _382;

struct SPIRV_Cross_Output
{
    float4 _382 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _243;
static bool _264;
static float _282;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _219;
    if (_93.x)
    {
        _219 = _GrahamNearFade.yz;
    }
    else
    {
        _219 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _219.x, _219.y);
    float2 _240 = (-_175.zz) + _175.xy;
    _175 = float3(_240.x, _240.y, _175.z);
    _243 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _243;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _264 = _81.x < 0.0f;
    if ((int(_264) * (-1)) != 0)
    {
        discard;
    }
    _81 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = (_81 * _282.xxx) + vs_TEXCOORD3;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = _282.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    _175 = vs_TEXCOORD4.xyz / vs_TEXCOORD4.www;
    float3 _339 = float3(_175.xy, _175.z);
    _175.x = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _339.xy, _339.z);
    _243 = (-_LightShadowData.x) + 1.0f;
    _175.x = (_175.x * _243) + _LightShadowData.x;
    _175 = _175.xxx * _LightColor0.xyz;
    _81 = _81.xxx * _175;
    _81 *= 0.5f.xxx;
    _382 = float4(_81.x, _81.y, _81.z, _382.w);
    _382.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._382 = _382;
    return stage_output;
}
#elif PORT_FS == 6
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float4 _ShadowOffsets[4];
float _SpecularPower;
float _Glossiness;

Texture2D<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _442;

struct SPIRV_Cross_Output
{
    float4 _442 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _230;
static bool _251;
static float4 _270;
static float3 _296;
static float _383;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _206;
    if (_93.x)
    {
        _206 = _GrahamNearFade.yz;
    }
    else
    {
        _206 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _206.x, _206.y);
    float2 _227 = (-_175.zz) + _175.xy;
    _175 = float3(_227.x, _227.y, _175.z);
    _230 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _230;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _251 = _81.x < 0.0f;
    if ((int(_251) * (-1)) != 0)
    {
        discard;
    }
    _81 = vs_TEXCOORD4.xyz / vs_TEXCOORD4.www;
    float3 _275 = _81 + _ShadowOffsets[0].xyz;
    _270 = float4(_275.x, _275.y, _275.z, _270.w);
    float3 _278 = float3(_270.xy, _270.z);
    _270.x = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _278.xy, _278.z);
    _296 = _81 + _ShadowOffsets[1].xyz;
    float3 _302 = float3(_296.xy, _296.z);
    _270.y = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _302.xy, _302.z);
    _296 = _81 + _ShadowOffsets[2].xyz;
    _81 += _ShadowOffsets[3].xyz;
    float3 _325 = float3(_81.xy, _81.z);
    _270.w = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _325.xy, _325.z);
    float3 _338 = float3(_296.xy, _296.z);
    _270.z = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _338.xy, _338.z);
    _81.x = dot(_270, 0.25f.xxxx);
    _175.x = (-_LightShadowData.x) + 1.0f;
    _81.x = (_81.x * _175.x) + _LightShadowData.x;
    _81 = _81.xxx * _LightColor0.xyz;
    float3 _380 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _270 = float4(_380.x, _380.y, _380.z, _270.w);
    _383 = dot(_270.xyz, _270.xyz);
    _383 = rsqrt(_383);
    float3 _398 = (_270.xyz * _383.xxx) + vs_TEXCOORD3;
    _270 = float4(_398.x, _398.y, _398.z, _270.w);
    _383 = dot(_270.xyz, _270.xyz);
    _383 = rsqrt(_383);
    float3 _412 = _383.xxx * _270.xyz;
    _270 = float4(_412.x, _412.y, _412.z, _270.w);
    _383 = dot(vs_TEXCOORD1, _270.xyz);
    _383 = clamp(_383, 0.0f, 1.0f);
    _383 = log2(_383);
    _383 *= _SpecularPower;
    _383 = exp2(_383);
    _383 *= _Glossiness;
    _81 = _383.xxx * _81;
    _81 *= 0.5f.xxx;
    _442 = float4(_81.x, _81.y, _81.z, _442.w);
    _442.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._442 = _442;
    return stage_output;
}
#elif PORT_FS == 7
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float4 _ShadowOffsets[4];
float _SpecularPower;
float _Glossiness;

Texture2D<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _456;

struct SPIRV_Cross_Output
{
    float4 _456 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _245;
static bool _266;
static float4 _285;
static float3 _310;
static float _397;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _221;
    if (_93.x)
    {
        _221 = _GrahamNearFade.yz;
    }
    else
    {
        _221 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _221.x, _221.y);
    float2 _242 = (-_175.zz) + _175.xy;
    _175 = float3(_242.x, _242.y, _175.z);
    _245 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _245;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _266 = _81.x < 0.0f;
    if ((int(_266) * (-1)) != 0)
    {
        discard;
    }
    _81 = vs_TEXCOORD4.xyz / vs_TEXCOORD4.www;
    float3 _290 = _81 + _ShadowOffsets[0].xyz;
    _285 = float4(_290.x, _290.y, _290.z, _285.w);
    float3 _293 = float3(_285.xy, _285.z);
    _285.x = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _293.xy, _293.z);
    _310 = _81 + _ShadowOffsets[1].xyz;
    float3 _316 = float3(_310.xy, _310.z);
    _285.y = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _316.xy, _316.z);
    _310 = _81 + _ShadowOffsets[2].xyz;
    _81 += _ShadowOffsets[3].xyz;
    float3 _339 = float3(_81.xy, _81.z);
    _285.w = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _339.xy, _339.z);
    float3 _352 = float3(_310.xy, _310.z);
    _285.z = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _352.xy, _352.z);
    _81.x = dot(_285, 0.25f.xxxx);
    _175.x = (-_LightShadowData.x) + 1.0f;
    _81.x = (_81.x * _175.x) + _LightShadowData.x;
    _81 = _81.xxx * _LightColor0.xyz;
    float3 _394 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _285 = float4(_394.x, _394.y, _394.z, _285.w);
    _397 = dot(_285.xyz, _285.xyz);
    _397 = rsqrt(_397);
    float3 _412 = (_285.xyz * _397.xxx) + vs_TEXCOORD3;
    _285 = float4(_412.x, _412.y, _412.z, _285.w);
    _397 = dot(_285.xyz, _285.xyz);
    _397 = rsqrt(_397);
    float3 _426 = _397.xxx * _285.xyz;
    _285 = float4(_426.x, _426.y, _426.z, _285.w);
    _397 = dot(vs_TEXCOORD1, _285.xyz);
    _397 = clamp(_397, 0.0f, 1.0f);
    _397 = log2(_397);
    _397 *= _SpecularPower;
    _397 = exp2(_397);
    _397 *= _Glossiness;
    _81 = _397.xxx * _81;
    _81 *= 0.5f.xxx;
    _456 = float4(_81.x, _81.y, _81.z, _456.w);
    _456.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._456 = _456;
    return stage_output;
}
#elif PORT_FS == 8
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;

Texture2D<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD4;
static float4 _366;

struct SPIRV_Cross_Output
{
    float4 _366 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _228;
static bool _249;
static float _282;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _204;
    if (_93.x)
    {
        _204 = _GrahamNearFade.yz;
    }
    else
    {
        _204 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _204.x, _204.y);
    float2 _225 = (-_175.zz) + _175.xy;
    _175 = float3(_225.x, _225.y, _175.z);
    _228 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _228;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _249 = _81.x < 0.0f;
    if ((int(_249) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(_WorldSpaceLightPos0.xyz, _WorldSpaceLightPos0.xyz);
    _81.x = rsqrt(_81.x);
    _81 = (_WorldSpaceLightPos0.xyz * _81.xxx) + vs_TEXCOORD3;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = _282.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    float3 _321 = float3(vs_TEXCOORD4.xy, vs_TEXCOORD4.z);
    _175.x = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _321.xy, _321.z);
    _228 = (-_LightShadowData.x) + 1.0f;
    _175.x = (_175.x * _228) + _LightShadowData.x;
    _175 = _175.xxx * _LightColor0.xyz;
    _81 = _81.xxx * _175;
    _81 *= 0.5f.xxx;
    _366 = float4(_81.x, _81.y, _81.z, _366.w);
    _366.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._366 = _366;
    return stage_output;
}
#elif PORT_FS == 9
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;

Texture2D<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD4;
static float4 _380;

struct SPIRV_Cross_Output
{
    float4 _380 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _243;
static bool _264;
static float _297;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _219;
    if (_93.x)
    {
        _219 = _GrahamNearFade.yz;
    }
    else
    {
        _219 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _219.x, _219.y);
    float2 _240 = (-_175.zz) + _175.xy;
    _175 = float3(_240.x, _240.y, _175.z);
    _243 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _243;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _264 = _81.x < 0.0f;
    if ((int(_264) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(_WorldSpaceLightPos0.xyz, _WorldSpaceLightPos0.xyz);
    _81.x = rsqrt(_81.x);
    _81 = (_WorldSpaceLightPos0.xyz * _81.xxx) + vs_TEXCOORD3;
    _297 = dot(_81, _81);
    _297 = rsqrt(_297);
    _81 = _297.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    float3 _336 = float3(vs_TEXCOORD4.xy, vs_TEXCOORD4.z);
    _175.x = _ShadowMapTexture.SampleCmpLevelZero(sampler_ShadowMapTexture, _336.xy, _336.z);
    _243 = (-_LightShadowData.x) + 1.0f;
    _175.x = (_175.x * _243) + _LightShadowData.x;
    _175 = _175.xxx * _LightColor0.xyz;
    _81 = _81.xxx * _175;
    _81 *= 0.5f.xxx;
    _380 = float4(_81.x, _81.y, _81.z, _380.w);
    _380.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._380 = _380;
    return stage_output;
}
#elif PORT_FS == 10
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 _LightProjectionParams;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;

TextureCube<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD4;
static float4 _414;

struct SPIRV_Cross_Output
{
    float4 _414 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _228;
static bool _249;
static float _267;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _204;
    if (_93.x)
    {
        _204 = _GrahamNearFade.yz;
    }
    else
    {
        _204 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _204.x, _204.y);
    float2 _225 = (-_175.zz) + _175.xy;
    _175 = float3(_225.x, _225.y, _175.z);
    _228 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _228;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _249 = _81.x < 0.0f;
    if ((int(_249) * (-1)) != 0)
    {
        discard;
    }
    _81 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _267 = dot(_81, _81);
    _267 = rsqrt(_267);
    _81 = (_81 * _267.xxx) + vs_TEXCOORD3;
    _267 = dot(_81, _81);
    _267 = rsqrt(_267);
    _81 = _267.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    _175.x = max(abs(vs_TEXCOORD4.y), abs(vs_TEXCOORD4.x));
    _175.x = max(_175.x, abs(vs_TEXCOORD4.z));
    _175.x += (-_LightProjectionParams.z);
    _175.x = max(_175.x, 9.9999997473787516355514526367188e-06f);
    _175.x *= _LightProjectionParams.w;
    _175.x = _LightProjectionParams.y / _175.x;
    _175.x += (-_LightProjectionParams.x);
    _175.x = (-_175.x) + 1.0f;
    float4 _371 = float4(vs_TEXCOORD4, _175.x);
    _175.x = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _371.xyz, _371.w);
    _228 = (-_LightShadowData.x) + 1.0f;
    _175.x = (_175.x * _228) + _LightShadowData.x;
    _175 = _175.xxx * _LightColor0.xyz;
    _81 = _81.xxx * _175;
    _81 *= 0.5f.xxx;
    _414 = float4(_81.x, _81.y, _81.z, _414.w);
    _414.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._414 = _414;
    return stage_output;
}
#elif PORT_FS == 11
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float4 _LightProjectionParams;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;

TextureCube<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD4;
static float4 _428;

struct SPIRV_Cross_Output
{
    float4 _428 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _243;
static bool _264;
static float _282;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _219;
    if (_93.x)
    {
        _219 = _GrahamNearFade.yz;
    }
    else
    {
        _219 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _219.x, _219.y);
    float2 _240 = (-_175.zz) + _175.xy;
    _175 = float3(_240.x, _240.y, _175.z);
    _243 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _243;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _264 = _81.x < 0.0f;
    if ((int(_264) * (-1)) != 0)
    {
        discard;
    }
    _81 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = (_81 * _282.xxx) + vs_TEXCOORD3;
    _282 = dot(_81, _81);
    _282 = rsqrt(_282);
    _81 = _282.xxx * _81;
    _81.x = dot(vs_TEXCOORD1, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _SpecularPower;
    _81.x = exp2(_81.x);
    _81.x *= _Glossiness;
    _175.x = max(abs(vs_TEXCOORD4.y), abs(vs_TEXCOORD4.x));
    _175.x = max(_175.x, abs(vs_TEXCOORD4.z));
    _175.x += (-_LightProjectionParams.z);
    _175.x = max(_175.x, 9.9999997473787516355514526367188e-06f);
    _175.x *= _LightProjectionParams.w;
    _175.x = _LightProjectionParams.y / _175.x;
    _175.x += (-_LightProjectionParams.x);
    _175.x = (-_175.x) + 1.0f;
    float4 _385 = float4(vs_TEXCOORD4, _175.x);
    _175.x = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _385.xyz, _385.w);
    _243 = (-_LightShadowData.x) + 1.0f;
    _175.x = (_175.x * _243) + _LightShadowData.x;
    _175 = _175.xxx * _LightColor0.xyz;
    _81 = _81.xxx * _175;
    _81 *= 0.5f.xxx;
    _428 = float4(_81.x, _81.y, _81.z, _428.w);
    _428.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._428 = _428;
    return stage_output;
}
#elif PORT_FS == 12
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 _LightProjectionParams;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;

TextureCube<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _477;

struct SPIRV_Cross_Output
{
    float4 _477 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _228;
static bool _249;
static float4 _327;
static float _418;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _204;
    if (_93.x)
    {
        _204 = _GrahamNearFade.yz;
    }
    else
    {
        _204 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _204.x, _204.y);
    float2 _225 = (-_175.zz) + _175.xy;
    _175 = float3(_225.x, _225.y, _175.z);
    _228 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _228;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _249 = _81.x < 0.0f;
    if ((int(_249) * (-1)) != 0)
    {
        discard;
    }
    _81.x = max(abs(vs_TEXCOORD4.y), abs(vs_TEXCOORD4.x));
    _81.x = max(_81.x, abs(vs_TEXCOORD4.z));
    _81.x += (-_LightProjectionParams.z);
    _81.x = max(_81.x, 9.9999997473787516355514526367188e-06f);
    _81.x *= _LightProjectionParams.w;
    _81.x = _LightProjectionParams.y / _81.x;
    _81.x += (-_LightProjectionParams.x);
    _81.x = (-_81.x) + 1.0f;
    _175 = vs_TEXCOORD4 + 0.0078125f.xxx;
    float4 _318 = float4(_175, _81.x);
    _327.x = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _318.xyz, _318.w);
    _175 = vs_TEXCOORD4 + float3(-0.0078125f, -0.0078125f, 0.0078125f);
    float4 _341 = float4(_175, _81.x);
    _327.y = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _341.xyz, _341.w);
    _175 = vs_TEXCOORD4 + float3(-0.0078125f, 0.0078125f, -0.0078125f);
    float4 _357 = float4(_175, _81.x);
    _327.z = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _357.xyz, _357.w);
    _175 = vs_TEXCOORD4 + float3(0.0078125f, -0.0078125f, -0.0078125f);
    float4 _373 = float4(_175, _81.x);
    _327.w = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _373.xyz, _373.w);
    _81.x = dot(_327, 0.25f.xxxx);
    _175.x = (-_LightShadowData.x) + 1.0f;
    _81.x = (_81.x * _175.x) + _LightShadowData.x;
    _81 = _81.xxx * _LightColor0.xyz;
    float3 _415 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _327 = float4(_415.x, _415.y, _415.z, _327.w);
    _418 = dot(_327.xyz, _327.xyz);
    _418 = rsqrt(_418);
    float3 _433 = (_327.xyz * _418.xxx) + vs_TEXCOORD3;
    _327 = float4(_433.x, _433.y, _433.z, _327.w);
    _418 = dot(_327.xyz, _327.xyz);
    _418 = rsqrt(_418);
    float3 _447 = _418.xxx * _327.xyz;
    _327 = float4(_447.x, _447.y, _447.z, _327.w);
    _418 = dot(vs_TEXCOORD1, _327.xyz);
    _418 = clamp(_418, 0.0f, 1.0f);
    _418 = log2(_418);
    _418 *= _SpecularPower;
    _418 = exp2(_418);
    _418 *= _Glossiness;
    _81 = _418.xxx * _81;
    _81 *= 0.5f.xxx;
    _477 = float4(_81.x, _81.y, _81.z, _477.w);
    _477.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._477 = _477;
    return stage_output;
}
#elif PORT_FS == 13
cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

float4 _WorldSpaceLightPos0;
float4 _LightProjectionParams;
float4 _LightShadowData;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;
float4 _LightColor0;
float _SpecularPower;
float _Glossiness;

TextureCube<float4> _ShadowMapTexture;
SamplerComparisonState sampler_ShadowMapTexture;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _491;

struct SPIRV_Cross_Output
{
    float4 _491 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static float3 _175;
static float _243;
static bool _264;
static float4 _341;
static float _432;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _175.x = dot(_175, _175);
    _175.x = sqrt(_175.x);
    _93.x = 0.5f < _GrahamNearFade.x;
    float2 _219;
    if (_93.x)
    {
        _219 = _GrahamNearFade.yz;
    }
    else
    {
        _219 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _175 = float3(_175.x, _219.x, _219.y);
    float2 _240 = (-_175.zz) + _175.xy;
    _175 = float3(_240.x, _240.y, _175.z);
    _243 = max(_175.y, 9.9999997473787516355514526367188e-05f);
    _175.x /= _243;
    _175.x = clamp(_175.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _175.x;
    _264 = _81.x < 0.0f;
    if ((int(_264) * (-1)) != 0)
    {
        discard;
    }
    _81.x = max(abs(vs_TEXCOORD4.y), abs(vs_TEXCOORD4.x));
    _81.x = max(_81.x, abs(vs_TEXCOORD4.z));
    _81.x += (-_LightProjectionParams.z);
    _81.x = max(_81.x, 9.9999997473787516355514526367188e-06f);
    _81.x *= _LightProjectionParams.w;
    _81.x = _LightProjectionParams.y / _81.x;
    _81.x += (-_LightProjectionParams.x);
    _81.x = (-_81.x) + 1.0f;
    _175 = vs_TEXCOORD4 + 0.0078125f.xxx;
    float4 _332 = float4(_175, _81.x);
    _341.x = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _332.xyz, _332.w);
    _175 = vs_TEXCOORD4 + float3(-0.0078125f, -0.0078125f, 0.0078125f);
    float4 _355 = float4(_175, _81.x);
    _341.y = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _355.xyz, _355.w);
    _175 = vs_TEXCOORD4 + float3(-0.0078125f, 0.0078125f, -0.0078125f);
    float4 _371 = float4(_175, _81.x);
    _341.z = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _371.xyz, _371.w);
    _175 = vs_TEXCOORD4 + float3(0.0078125f, -0.0078125f, -0.0078125f);
    float4 _387 = float4(_175, _81.x);
    _341.w = _ShadowMapTexture.SampleCmp(sampler_ShadowMapTexture, _387.xyz, _387.w);
    _81.x = dot(_341, 0.25f.xxxx);
    _175.x = (-_LightShadowData.x) + 1.0f;
    _81.x = (_81.x * _175.x) + _LightShadowData.x;
    _81 = _81.xxx * _LightColor0.xyz;
    float3 _429 = (-vs_TEXCOORD2) + _WorldSpaceLightPos0.xyz;
    _341 = float4(_429.x, _429.y, _429.z, _341.w);
    _432 = dot(_341.xyz, _341.xyz);
    _432 = rsqrt(_432);
    float3 _447 = (_341.xyz * _432.xxx) + vs_TEXCOORD3;
    _341 = float4(_447.x, _447.y, _447.z, _341.w);
    _432 = dot(_341.xyz, _341.xyz);
    _432 = rsqrt(_432);
    float3 _461 = _432.xxx * _341.xyz;
    _341 = float4(_461.x, _461.y, _461.z, _341.w);
    _432 = dot(vs_TEXCOORD1, _341.xyz);
    _432 = clamp(_432, 0.0f, 1.0f);
    _432 = log2(_432);
    _432 *= _SpecularPower;
    _432 = exp2(_432);
    _432 *= _Glossiness;
    _81 = _432.xxx * _81;
    _81 *= 0.5f.xxx;
    _491 = float4(_81.x, _81.y, _81.z, _491.w);
    _491.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._491 = _491;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
    // Fallback "Mobile/Transparent/VertexLit": not in this project
}
