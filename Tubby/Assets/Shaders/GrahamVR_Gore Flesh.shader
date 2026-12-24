// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Gore Flesh"
{
    Properties
    {
        _MainTex ("Albedo (a = wetness)", 2D) = "white" {}
        _BumpMap ("Normal", 2D) = "bump" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _GoreNoiseTex ("Noise", 2D) = "gray" {}
        _Roughness ("Wet roughness", Range(0.019999999552965164, 1)) = 0.1599999964237213
        _Wet ("Wet shine", Range(0, 8)) = 3
        _Blood ("Blood film", Range(0, 1)) = 0.44999998807907104
        _Stain ("Blood stain (reddens pale tissue)", Range(0, 1)) = 0.8999999761581421
        _Metal ("Metallic sheen", Range(0, 2)) = 0.699999988079071
        _Spec ("Hard wet highlights", Range(0, 4)) = 1.600000023841858
        _NormalStrength ("Normal strength", Range(0, 2)) = 1
        [Toggle] _VertexPaint ("Use vertex colour paint (off for meshes whose colours mean something else)", Float) = 1
        _Bright ("Brightness", Range(0.5, 3)) = 1
        _MinLight ("Never darker than", Range(0, 0.5)) = 0.05000000074505806
        _EyeGlint ("Glint toward the eye", Range(0, 1)) = 0.05000000074505806
    }
    SubShader
    {
        Tags { "QUEUE" = "Geometry+2" "RenderType" = "Opaque" }
        Pass
        {
            Tags { "LIGHTMODE" = "FORWARDBASE" }
            Blend Off
            ColorMask RGBA
            ZTest LEqual
            ZWrite On
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            #pragma multi_compile _ BAKERY_COMPRESSED_VOLUME
            #pragma multi_compile _ FOG_EXP2
            #pragma multi_compile_instancing
            // shipped 0.0: <no keywords>
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME FOG_EXP2
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME FOG_EXP2 INSTANCING_ON
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME INSTANCING_ON
            // shipped 0.0: FOG_EXP2
            // shipped 0.0: FOG_EXP2 INSTANCING_ON
            // shipped 0.0: INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME FOG_EXP2 INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2 INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON
            #if defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 15
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 14
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2)
            #define PORT_VS 13
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME) && defined(INSTANCING_ON)
            #define PORT_VS 11
            #define PORT_FS 1
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 7
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2)
            #define PORT_VS 12
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(BAKERY_COMPRESSED_VOLUME) && defined(INSTANCING_ON)
            #define PORT_VS 10
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME)
            #define PORT_VS 9
            #define PORT_FS 1
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 6
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2)
            #define PORT_VS 5
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON)
            #define PORT_VS 3
            #define PORT_FS 1
            #define PORT_IO 1
            #elif defined(BAKERY_COMPRESSED_VOLUME)
            #define PORT_VS 8
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(FOG_EXP2)
            #define PORT_VS 4
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(INSTANCING_ON)
            #define PORT_VS 2
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 1
            #else
            #define PORT_VS 0
            #define PORT_FS 0
            #define PORT_IO 0
            #endif
#if PORT_IO == 0
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    bool io_SV_IsFrontFace : SV_IsFrontFace;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    nointerpolation uint io_TEXCOORD8 : TEXCOORD8;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    nointerpolation uint io_TEXCOORD8 : TEXCOORD8;
    bool io_SV_IsFrontFace : SV_IsFrontFace;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    float4 io_TEXCOORD8 : TEXCOORD8;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    float4 io_TEXCOORD8 : TEXCOORD8;
    bool io_SV_IsFrontFace : SV_IsFrontFace;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    float4 io_TEXCOORD8 : TEXCOORD8;
    nointerpolation uint io_TEXCOORD9 : TEXCOORD9;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    float4 io_TEXCOORD8 : TEXCOORD8;
    nointerpolation uint io_TEXCOORD9 : TEXCOORD9;
    bool io_SV_IsFrontFace : SV_IsFrontFace;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_WorldTransformParams;
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _11;
static float3 _98;
static float4 _136;
static float4 vs_TEXCOORD3;
static float4 _201;
static float4 _203;
static float2 vs_TEXCOORD0;
static float2 _216;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _98 : NORMAL;
    float4 _136 : TANGENT;
    float4 _203 : COLOR;
    float2 _216 : TEXCOORD0;
};

static float4 _9;
static float4 _46;
static float4 _51;
static float _121;
static bool _195;
static float4 _288;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _46 = _9 + transpose(unity_ObjectToWorld)[3];
    _51 = _46.yyyy * transpose(unity_MatrixVP)[1];
    _51 = (transpose(unity_MatrixVP)[0] * _46.xxxx) + _51;
    _51 = (transpose(unity_MatrixVP)[2] * _46.zzzz) + _51;
    gl_Position = (transpose(unity_MatrixVP)[3] * _46.wwww) + _51;
    float3 _94 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_94.x, _94.y, _94.z, _9.w);
    _46.x = dot(_98, transpose(unity_WorldToObject)[0].xyz);
    _46.y = dot(_98, transpose(unity_WorldToObject)[1].xyz);
    _46.z = dot(_98, transpose(unity_WorldToObject)[2].xyz);
    _121 = dot(_46.xyz, _46.xyz);
    _121 = rsqrt(_121);
    float3 _133 = _121.xxx * _46.xyz;
    _46 = float4(_133.x, _133.y, _133.z, _46.w);
    float3 _142 = _136.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _51 = float4(_142.x, _142.y, _142.z, _51.w);
    float3 _153 = (transpose(unity_ObjectToWorld)[0].xyz * _136.xxx) + _51.xyz;
    _51 = float4(_153.x, _153.y, _153.z, _51.w);
    float3 _164 = (transpose(unity_ObjectToWorld)[2].xyz * _136.zzz) + _51.xyz;
    _51 = float4(_164.x, _164.y, _164.z, _51.w);
    _121 = dot(_51.xyz, _51.xyz);
    _121 = rsqrt(_121);
    float3 _179 = _121.xxx * _51.xyz;
    vs_TEXCOORD3 = float4(_179.x, _179.y, _179.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _136.w * unity_WorldTransformParams.w;
    _195 = 0.5f < _VertexPaint;
    bool4 _210 = _195.xxxx;
    _201 = float4(_210.x ? _203.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _210.y ? _203.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _210.z ? _203.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _210.w ? _203.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_216 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _121 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _195 = 1.0000000116860974230803549289703e-07f < _121;
    if (_195)
    {
        float3 _247 = (_46.xyz * 0.02999999932944774627685546875f.xxx) + _9.xyz;
        _51 = float4(_247.x, _247.y, _247.z, _51.w);
        float3 _256 = _51.xyz + (-_GlobalVolumeMin);
        _51 = float4(_256.x, _256.y, _256.z, _51.w);
        float3 _263 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_263.x, _263.y, _263.z, _51.w);
        vs_TEXCOORD4 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f);
        vs_TEXCOORD6 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f);
    }
    else
    {
        _288 = float4(unity_SHAr.wz.x, _288.y, _288.z, unity_SHAr.wz.y);
        _288.y = unity_SHAg.w;
        _288.z = unity_SHAb.w;
        vs_TEXCOORD4 = _288;
        _288.x = unity_SHAr.x;
        _288 = float4(_288.x, unity_SHAg.xz.x, _288.z, unity_SHAg.xz.y);
        _288.z = unity_SHAb.x;
        vs_TEXCOORD5 = _288;
        _288.x = unity_SHAr.y;
        _288.y = unity_SHAg.y;
        _288 = float4(_288.x, _288.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _288;
    }
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _46.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _98 = stage_input._98;
    _136 = stage_input._136;
    _203 = stage_input._203;
    _216 = stage_input._216;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _201;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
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
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_WorldTransformParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _21;
static float3 _125;
static float4 _162;
static float4 vs_TEXCOORD3;
static float4 _227;
static float4 _229;
static float2 vs_TEXCOORD0;
static float2 _242;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _357;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _125 : NORMAL;
    float4 _162 : TANGENT;
    float4 _229 : COLOR;
    float2 _242 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _57;
static float3 _114;
static float _147;
static bool _221;
static float4 _313;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _52 = _19 + transpose(unity_ObjectToWorld)[3];
    _57 = _52.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _57 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _52.xxxx) + _57;
    _57 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _52.zzzz) + _57;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _52.wwww) + _57;
    _114 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _19.x = dot(_125, transpose(unity_WorldToObject)[0].xyz);
    _19.y = dot(_125, transpose(unity_WorldToObject)[1].xyz);
    _19.z = dot(_125, transpose(unity_WorldToObject)[2].xyz);
    _147 = dot(_19.xyz, _19.xyz);
    _147 = rsqrt(_147);
    float3 _159 = _147.xxx * _19.xyz;
    _19 = float4(_159.x, _159.y, _159.z, _19.w);
    float3 _168 = _162.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _52 = float4(_168.x, _168.y, _168.z, _52.w);
    float3 _179 = (transpose(unity_ObjectToWorld)[0].xyz * _162.xxx) + _52.xyz;
    _52 = float4(_179.x, _179.y, _179.z, _52.w);
    float3 _190 = (transpose(unity_ObjectToWorld)[2].xyz * _162.zzz) + _52.xyz;
    _52 = float4(_190.x, _190.y, _190.z, _52.w);
    _147 = dot(_52.xyz, _52.xyz);
    _147 = rsqrt(_147);
    float3 _205 = _147.xxx * _52.xyz;
    vs_TEXCOORD3 = float4(_205.x, _205.y, _205.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _162.w * unity_WorldTransformParams.w;
    _221 = 0.5f < _VertexPaint;
    bool4 _236 = _221.xxxx;
    _227 = float4(_236.x ? _229.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _236.y ? _229.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _236.z ? _229.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _236.w ? _229.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_242 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _147 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _221 = 1.0000000116860974230803549289703e-07f < _147;
    if (_221)
    {
        float3 _272 = (_19.xyz * 0.02999999932944774627685546875f.xxx) + _114;
        _52 = float4(_272.x, _272.y, _272.z, _52.w);
        float3 _281 = _52.xyz + (-_GlobalVolumeMin);
        _52 = float4(_281.x, _281.y, _281.z, _52.w);
        float3 _288 = _52.xyz * _GlobalVolumeInvSize;
        _52 = float4(_288.x, _288.y, _288.z, _52.w);
        vs_TEXCOORD4 = _Volume0.SampleLevel(sampler_Volume0, _52.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume1.SampleLevel(sampler_Volume1, _52.xyz, 0.0f);
        vs_TEXCOORD6 = _Volume2.SampleLevel(sampler_Volume2, _52.xyz, 0.0f);
    }
    else
    {
        _313 = float4(unity_SHAr.wz.x, _313.y, _313.z, unity_SHAr.wz.y);
        _313.y = unity_SHAg.w;
        _313.z = unity_SHAb.w;
        vs_TEXCOORD4 = _313;
        _313.x = unity_SHAr.x;
        _313 = float4(_313.x, unity_SHAg.xz.x, _313.z, unity_SHAg.xz.y);
        _313.z = unity_SHAb.x;
        vs_TEXCOORD5 = _313;
        _313.x = unity_SHAr.y;
        _313.y = unity_SHAg.y;
        _313 = float4(_313.x, _313.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _313;
    }
    vs_TEXCOORD1 = _114;
    vs_TEXCOORD2 = _19.xyz;
    _357 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _125 = stage_input._125;
    _162 = stage_input._162;
    _229 = stage_input._229;
    _242 = stage_input._242;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _227;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD8 = _357;
    return stage_output;
}
#elif PORT_VS == 2
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_WorldTransformParams;
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float3 _129;
static float4 _172;
static float4 vs_TEXCOORD3;
static float4 _242;
static float4 _244;
static float2 vs_TEXCOORD0;
static float2 _257;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _129 : NORMAL;
    float4 _172 : TANGENT;
    float4 _244 : COLOR;
    float2 _257 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _116;
static float _157;
static float _209;
static bool _237;
static float4 _328;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    _116 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26.x = dot(_129, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_129, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_129, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _157 = dot(_26.xyz, _26.xyz);
    _157 = rsqrt(_157);
    float3 _169 = _157.xxx * _26.xyz;
    _26 = float4(_169.x, _169.y, _169.z, _26.w);
    float3 _180 = _172.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _68 = float4(_180.x, _180.y, _180.z, _68.w);
    float3 _193 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _172.xxx) + _68.xyz;
    _68 = float4(_193.x, _193.y, _193.z, _68.w);
    float3 _206 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _172.zzz) + _68.xyz;
    _68 = float4(_206.x, _206.y, _206.z, _68.w);
    _209 = dot(_68.xyz, _68.xyz);
    _209 = rsqrt(_209);
    float3 _222 = _209.xxx * _68.xyz;
    vs_TEXCOORD3 = float4(_222.x, _222.y, _222.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _172.w * unity_WorldTransformParams.w;
    _237 = 0.5f < _VertexPaint;
    bool4 _251 = _237.xxxx;
    _242 = float4(_251.x ? _244.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _251.y ? _244.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _251.z ? _244.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _251.w ? _244.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_257 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _209 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _237 = 1.0000000116860974230803549289703e-07f < _209;
    if (_237)
    {
        float3 _287 = (_26.xyz * 0.02999999932944774627685546875f.xxx) + _116;
        _68 = float4(_287.x, _287.y, _287.z, _68.w);
        float3 _296 = _68.xyz + (-_GlobalVolumeMin);
        _68 = float4(_296.x, _296.y, _296.z, _68.w);
        float3 _303 = _68.xyz * _GlobalVolumeInvSize;
        _68 = float4(_303.x, _303.y, _303.z, _68.w);
        vs_TEXCOORD4 = _Volume0.SampleLevel(sampler_Volume0, _68.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume1.SampleLevel(sampler_Volume1, _68.xyz, 0.0f);
        vs_TEXCOORD6 = _Volume2.SampleLevel(sampler_Volume2, _68.xyz, 0.0f);
    }
    else
    {
        _328 = float4(unity_SHAr.wz.x, _328.y, _328.z, unity_SHAr.wz.y);
        _328.y = unity_SHAg.w;
        _328.z = unity_SHAb.w;
        vs_TEXCOORD4 = _328;
        _328.x = unity_SHAr.x;
        _328 = float4(_328.x, unity_SHAg.xz.x, _328.z, unity_SHAg.xz.y);
        _328.z = unity_SHAb.x;
        vs_TEXCOORD5 = _328;
        _328.x = unity_SHAr.y;
        _328.y = unity_SHAg.y;
        _328 = float4(_328.x, _328.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _328;
    }
    vs_TEXCOORD1 = _116;
    vs_TEXCOORD2 = _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _129 = stage_input._129;
    _172 = stage_input._172;
    _244 = stage_input._244;
    _257 = stage_input._257;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _242;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    return stage_output;
}
#elif PORT_VS == 3
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _43 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_WorldTransformParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _36;
static float3 _152;
static float4 _194;
static float4 vs_TEXCOORD3;
static float4 _268;
static float4 _270;
static float2 vs_TEXCOORD0;
static float2 _283;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _398;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _152 : NORMAL;
    float4 _194 : TANGENT;
    float4 _270 : COLOR;
    float2 _283 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _139;
static float _179;
static float _231;
static bool _262;
static float4 _354;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _20 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _34 = _36.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _36.xxxx) + _34;
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _36.zzzz) + _34;
    _74 = _34 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _81 = _74.yyyy * transpose(unity_StereoMatrixVP[uint(_20 + 1) / 4u])[uint(_20 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_20) / 4u])[uint(_20) % 4u] * _74.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_20 + 2) / 4u])[uint(_20 + 2) % 4u] * _74.zzzz) + _81;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_20 + 3) / 4u])[uint(_20 + 3) % 4u] * _74.wwww) + _81;
    _139 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _36.www) + _34.xyz;
    _34.x = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _34.y = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _34.z = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _179 = dot(_34.xyz, _34.xyz);
    _179 = rsqrt(_179);
    float3 _191 = _179.xxx * _34.xyz;
    _34 = float4(_191.x, _191.y, _191.z, _34.w);
    float3 _202 = _194.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _74 = float4(_202.x, _202.y, _202.z, _74.w);
    float3 _215 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _194.xxx) + _74.xyz;
    _74 = float4(_215.x, _215.y, _215.z, _74.w);
    float3 _228 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _194.zzz) + _74.xyz;
    _74 = float4(_228.x, _228.y, _228.z, _74.w);
    _231 = dot(_74.xyz, _74.xyz);
    _231 = rsqrt(_231);
    float3 _244 = _231.xxx * _74.xyz;
    vs_TEXCOORD3 = float4(_244.x, _244.y, _244.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _194.w * unity_WorldTransformParams.w;
    _262 = 0.5f < _VertexPaint;
    bool4 _277 = _262.xxxx;
    _268 = float4(_277.x ? _270.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _277.y ? _270.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _277.z ? _270.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _277.w ? _270.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_283 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _231 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _262 = 1.0000000116860974230803549289703e-07f < _231;
    if (_262)
    {
        float3 _313 = (_34.xyz * 0.02999999932944774627685546875f.xxx) + _139;
        _74 = float4(_313.x, _313.y, _313.z, _74.w);
        float3 _322 = _74.xyz + (-_GlobalVolumeMin);
        _74 = float4(_322.x, _322.y, _322.z, _74.w);
        float3 _329 = _74.xyz * _GlobalVolumeInvSize;
        _74 = float4(_329.x, _329.y, _329.z, _74.w);
        vs_TEXCOORD4 = _Volume0.SampleLevel(sampler_Volume0, _74.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume1.SampleLevel(sampler_Volume1, _74.xyz, 0.0f);
        vs_TEXCOORD6 = _Volume2.SampleLevel(sampler_Volume2, _74.xyz, 0.0f);
    }
    else
    {
        _354 = float4(unity_SHAr.wz.x, _354.y, _354.z, unity_SHAr.wz.y);
        _354.y = unity_SHAg.w;
        _354.z = unity_SHAb.w;
        vs_TEXCOORD4 = _354;
        _354.x = unity_SHAr.x;
        _354 = float4(_354.x, unity_SHAg.xz.x, _354.z, unity_SHAg.xz.y);
        _354.z = unity_SHAb.x;
        vs_TEXCOORD5 = _354;
        _354.x = unity_SHAr.y;
        _354.y = unity_SHAg.y;
        _354 = float4(_354.x, _354.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _354;
    }
    vs_TEXCOORD1 = _139;
    vs_TEXCOORD2 = _34.xyz;
    _398 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _152 = stage_input._152;
    _194 = stage_input._194;
    _270 = stage_input._270;
    _283 = stage_input._283;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _268;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD8 = _398;
    return stage_output;
}
#elif PORT_VS == 4
cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_WorldTransformParams;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _11;
static float3 _92;
static float4 _133;
static float4 vs_TEXCOORD3;
static float4 _188;
static float4 _190;
static float2 vs_TEXCOORD0;
static float2 _203;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _92 : NORMAL;
    float4 _133 : TANGENT;
    float4 _190 : COLOR;
    float2 _203 : TEXCOORD0;
};

static float4 _9;
static float4 _46;
static float4 _52;
static float _116;
static float3 _132;
static bool _182;
static float4 _264;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _46 = _9 + transpose(unity_ObjectToWorld)[3];
    _52 = _46.yyyy * transpose(unity_MatrixVP)[1];
    _52 = (transpose(unity_MatrixVP)[0] * _46.xxxx) + _52;
    _52 = (transpose(unity_MatrixVP)[2] * _46.zzzz) + _52;
    _46 = (transpose(unity_MatrixVP)[3] * _46.wwww) + _52;
    float3 _88 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_88.x, _88.y, _88.z, _9.w);
    _52.x = dot(_92, transpose(unity_WorldToObject)[0].xyz);
    _52.y = dot(_92, transpose(unity_WorldToObject)[1].xyz);
    _52.z = dot(_92, transpose(unity_WorldToObject)[2].xyz);
    _116 = dot(_52.xyz, _52.xyz);
    _116 = rsqrt(_116);
    float3 _128 = _116.xxx * _52.xyz;
    _52 = float4(_128.x, _128.y, _128.z, _52.w);
    _132 = _133.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _132 = (transpose(unity_ObjectToWorld)[0].xyz * _133.xxx) + _132;
    _132 = (transpose(unity_ObjectToWorld)[2].xyz * _133.zzz) + _132;
    _116 = dot(_132, _132);
    _116 = rsqrt(_116);
    float3 _166 = _116.xxx * _132;
    vs_TEXCOORD3 = float4(_166.x, _166.y, _166.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _133.w * unity_WorldTransformParams.w;
    _182 = 0.5f < _VertexPaint;
    bool4 _197 = _182.xxxx;
    _188 = float4(_197.x ? _190.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _197.y ? _190.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _197.z ? _190.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _197.w ? _190.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_203 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _116 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _182 = 1.0000000116860974230803549289703e-07f < _116;
    if (_182)
    {
        _132 = (_52.xyz * 0.02999999932944774627685546875f.xxx) + _9.xyz;
        _132 += (-_GlobalVolumeMin);
        _132 *= _GlobalVolumeInvSize;
        vs_TEXCOORD4 = _Volume0.SampleLevel(sampler_Volume0, _132, 0.0f);
        vs_TEXCOORD5 = _Volume1.SampleLevel(sampler_Volume1, _132, 0.0f);
        vs_TEXCOORD6 = _Volume2.SampleLevel(sampler_Volume2, _132, 0.0f);
    }
    else
    {
        _264 = float4(unity_SHAr.wz.x, _264.y, _264.z, unity_SHAr.wz.y);
        _264.y = unity_SHAg.w;
        _264.z = unity_SHAb.w;
        vs_TEXCOORD4 = _264;
        _264.x = unity_SHAr.x;
        _264 = float4(_264.x, unity_SHAg.xz.x, _264.z, unity_SHAg.xz.y);
        _264.z = unity_SHAb.x;
        vs_TEXCOORD5 = _264;
        _264.x = unity_SHAr.y;
        _264.y = unity_SHAg.y;
        _264 = float4(_264.x, _264.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _264;
    }
    _116 = _46.z / _ProjectionParams.y;
    _116 = (-_116) + 1.0f;
    _116 *= _ProjectionParams.z;
    _116 = max(_116, 0.0f);
    _116 *= unity_FogParams.x;
    _116 *= (-_116);
    vs_TEXCOORD7 = exp2(_116);
    gl_Position = _46;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _52.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _92 = stage_input._92;
    _133 = stage_input._133;
    _190 = stage_input._190;
    _203 = stage_input._203;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _188;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD8 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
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
    float4 _ProjectionParams;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_WorldTransformParams;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _21;
static float3 _120;
static float4 _158;
static float4 vs_TEXCOORD3;
static float4 _224;
static float4 _226;
static float2 vs_TEXCOORD0;
static float2 _239;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _388;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _120 : NORMAL;
    float4 _158 : TANGENT;
    float4 _226 : COLOR;
    float2 _239 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _58;
static float4 _98;
static float _143;
static bool _218;
static float4 _311;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _52 = _19 + transpose(unity_ObjectToWorld)[3];
    _58 = _52.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _58 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _52.xxxx) + _58;
    _58 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _52.zzzz) + _58;
    _98 = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _52.wwww) + _58;
    float3 _116 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _19 = float4(_116.x, _116.y, _116.z, _19.w);
    _52.x = dot(_120, transpose(unity_WorldToObject)[0].xyz);
    _52.y = dot(_120, transpose(unity_WorldToObject)[1].xyz);
    _52.z = dot(_120, transpose(unity_WorldToObject)[2].xyz);
    _143 = dot(_52.xyz, _52.xyz);
    _143 = rsqrt(_143);
    float3 _155 = _143.xxx * _52.xyz;
    _52 = float4(_155.x, _155.y, _155.z, _52.w);
    float3 _164 = _158.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _58 = float4(_164.x, _164.y, _164.z, _58.w);
    float3 _175 = (transpose(unity_ObjectToWorld)[0].xyz * _158.xxx) + _58.xyz;
    _58 = float4(_175.x, _175.y, _175.z, _58.w);
    float3 _186 = (transpose(unity_ObjectToWorld)[2].xyz * _158.zzz) + _58.xyz;
    _58 = float4(_186.x, _186.y, _186.z, _58.w);
    _143 = dot(_58.xyz, _58.xyz);
    _143 = rsqrt(_143);
    float3 _202 = _143.xxx * _58.xyz;
    vs_TEXCOORD3 = float4(_202.x, _202.y, _202.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _158.w * unity_WorldTransformParams.w;
    _218 = 0.5f < _VertexPaint;
    bool4 _233 = _218.xxxx;
    _224 = float4(_233.x ? _226.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _233.y ? _226.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _233.z ? _226.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _233.w ? _226.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_239 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _143 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _218 = 1.0000000116860974230803549289703e-07f < _143;
    if (_218)
    {
        float3 _270 = (_52.xyz * 0.02999999932944774627685546875f.xxx) + _19.xyz;
        _58 = float4(_270.x, _270.y, _270.z, _58.w);
        float3 _279 = _58.xyz + (-_GlobalVolumeMin);
        _58 = float4(_279.x, _279.y, _279.z, _58.w);
        float3 _286 = _58.xyz * _GlobalVolumeInvSize;
        _58 = float4(_286.x, _286.y, _286.z, _58.w);
        vs_TEXCOORD4 = _Volume0.SampleLevel(sampler_Volume0, _58.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume1.SampleLevel(sampler_Volume1, _58.xyz, 0.0f);
        vs_TEXCOORD6 = _Volume2.SampleLevel(sampler_Volume2, _58.xyz, 0.0f);
    }
    else
    {
        _311 = float4(unity_SHAr.wz.x, _311.y, _311.z, unity_SHAr.wz.y);
        _311.y = unity_SHAg.w;
        _311.z = unity_SHAb.w;
        vs_TEXCOORD4 = _311;
        _311.x = unity_SHAr.x;
        _311 = float4(_311.x, unity_SHAg.xz.x, _311.z, unity_SHAg.xz.y);
        _311.z = unity_SHAb.x;
        vs_TEXCOORD5 = _311;
        _311.x = unity_SHAr.y;
        _311.y = unity_SHAg.y;
        _311 = float4(_311.x, _311.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _311;
    }
    _143 = _98.z / _ProjectionParams.y;
    _143 = (-_143) + 1.0f;
    _143 *= _ProjectionParams.z;
    _143 = max(_143, 0.0f);
    _143 *= unity_FogParams.x;
    _143 *= (-_143);
    vs_TEXCOORD7 = exp2(_143);
    gl_Position = _98;
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _52.xyz;
    _388 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _120 = stage_input._120;
    _158 = stage_input._158;
    _226 = stage_input._226;
    _239 = stage_input._239;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _224;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD8 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD9 = _388;
    return stage_output;
}
#elif PORT_VS == 6
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_WorldTransformParams;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float3 _122;
static float4 _166;
static float4 vs_TEXCOORD3;
static float4 _239;
static float4 _241;
static float2 vs_TEXCOORD0;
static float2 _254;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _122 : NORMAL;
    float4 _166 : TANGENT;
    float4 _241 : COLOR;
    float2 _254 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _109;
static float _151;
static float _203;
static bool _233;
static float4 _324;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    _68 = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    _109 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26.x = dot(_122, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_122, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_122, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _151 = dot(_26.xyz, _26.xyz);
    _151 = rsqrt(_151);
    float3 _163 = _151.xxx * _26.xyz;
    _26 = float4(_163.x, _163.y, _163.z, _26.w);
    float3 _174 = _166.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _75 = float4(_174.x, _174.y, _174.z, _75.w);
    float3 _187 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _166.xxx) + _75.xyz;
    _75 = float4(_187.x, _187.y, _187.z, _75.w);
    float3 _200 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _166.zzz) + _75.xyz;
    _75 = float4(_200.x, _200.y, _200.z, _75.w);
    _203 = dot(_75.xyz, _75.xyz);
    _203 = rsqrt(_203);
    float3 _217 = _203.xxx * _75.xyz;
    vs_TEXCOORD3 = float4(_217.x, _217.y, _217.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _166.w * unity_WorldTransformParams.w;
    _233 = 0.5f < _VertexPaint;
    bool4 _248 = _233.xxxx;
    _239 = float4(_248.x ? _241.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _248.y ? _241.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _248.z ? _241.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _248.w ? _241.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_254 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _203 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _233 = 1.0000000116860974230803549289703e-07f < _203;
    if (_233)
    {
        float3 _283 = (_26.xyz * 0.02999999932944774627685546875f.xxx) + _109;
        _75 = float4(_283.x, _283.y, _283.z, _75.w);
        float3 _292 = _75.xyz + (-_GlobalVolumeMin);
        _75 = float4(_292.x, _292.y, _292.z, _75.w);
        float3 _299 = _75.xyz * _GlobalVolumeInvSize;
        _75 = float4(_299.x, _299.y, _299.z, _75.w);
        vs_TEXCOORD4 = _Volume0.SampleLevel(sampler_Volume0, _75.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume1.SampleLevel(sampler_Volume1, _75.xyz, 0.0f);
        vs_TEXCOORD6 = _Volume2.SampleLevel(sampler_Volume2, _75.xyz, 0.0f);
    }
    else
    {
        _324 = float4(unity_SHAr.wz.x, _324.y, _324.z, unity_SHAr.wz.y);
        _324.y = unity_SHAg.w;
        _324.z = unity_SHAb.w;
        vs_TEXCOORD4 = _324;
        _324.x = unity_SHAr.x;
        _324 = float4(_324.x, unity_SHAg.xz.x, _324.z, unity_SHAg.xz.y);
        _324.z = unity_SHAb.x;
        vs_TEXCOORD5 = _324;
        _324.x = unity_SHAr.y;
        _324.y = unity_SHAg.y;
        _324 = float4(_324.x, _324.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _324;
    }
    _203 = _68.z / _ProjectionParams.y;
    _203 = (-_203) + 1.0f;
    _203 *= _ProjectionParams.z;
    _203 = max(_203, 0.0f);
    _203 *= unity_FogParams.x;
    _203 *= (-_203);
    vs_TEXCOORD7 = exp2(_203);
    gl_Position = _68;
    vs_TEXCOORD1 = _109;
    vs_TEXCOORD2 = _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _122 = stage_input._122;
    _166 = stage_input._166;
    _241 = stage_input._241;
    _254 = stage_input._254;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _239;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD8 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    return stage_output;
}
#elif PORT_VS == 7
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _43 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_WorldTransformParams;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _36;
static float3 _145;
static float4 _188;
static float4 vs_TEXCOORD3;
static float4 _264;
static float4 _266;
static float2 vs_TEXCOORD0;
static float2 _279;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _425;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _145 : NORMAL;
    float4 _188 : TANGENT;
    float4 _266 : COLOR;
    float2 _279 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _132;
static float _173;
static float _225;
static bool _258;
static float4 _349;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _20 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _34 = _36.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _36.xxxx) + _34;
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _36.zzzz) + _34;
    _74 = _34 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _81 = _74.yyyy * transpose(unity_StereoMatrixVP[uint(_20 + 1) / 4u])[uint(_20 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_20) / 4u])[uint(_20) % 4u] * _74.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_20 + 2) / 4u])[uint(_20 + 2) % 4u] * _74.zzzz) + _81;
    _74 = (transpose(unity_StereoMatrixVP[uint(_20 + 3) / 4u])[uint(_20 + 3) % 4u] * _74.wwww) + _81;
    _132 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _36.www) + _34.xyz;
    _34.x = dot(_145, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _34.y = dot(_145, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _34.z = dot(_145, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _173 = dot(_34.xyz, _34.xyz);
    _173 = rsqrt(_173);
    float3 _185 = _173.xxx * _34.xyz;
    _34 = float4(_185.x, _185.y, _185.z, _34.w);
    float3 _196 = _188.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _81 = float4(_196.x, _196.y, _196.z, _81.w);
    float3 _209 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _188.xxx) + _81.xyz;
    _81 = float4(_209.x, _209.y, _209.z, _81.w);
    float3 _222 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _188.zzz) + _81.xyz;
    _81 = float4(_222.x, _222.y, _222.z, _81.w);
    _225 = dot(_81.xyz, _81.xyz);
    _225 = rsqrt(_225);
    float3 _239 = _225.xxx * _81.xyz;
    vs_TEXCOORD3 = float4(_239.x, _239.y, _239.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _188.w * unity_WorldTransformParams.w;
    _258 = 0.5f < _VertexPaint;
    bool4 _273 = _258.xxxx;
    _264 = float4(_273.x ? _266.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _273.y ? _266.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _273.z ? _266.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _273.w ? _266.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_279 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _225 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _258 = 1.0000000116860974230803549289703e-07f < _225;
    if (_258)
    {
        float3 _308 = (_34.xyz * 0.02999999932944774627685546875f.xxx) + _132;
        _81 = float4(_308.x, _308.y, _308.z, _81.w);
        float3 _317 = _81.xyz + (-_GlobalVolumeMin);
        _81 = float4(_317.x, _317.y, _317.z, _81.w);
        float3 _324 = _81.xyz * _GlobalVolumeInvSize;
        _81 = float4(_324.x, _324.y, _324.z, _81.w);
        vs_TEXCOORD4 = _Volume0.SampleLevel(sampler_Volume0, _81.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume1.SampleLevel(sampler_Volume1, _81.xyz, 0.0f);
        vs_TEXCOORD6 = _Volume2.SampleLevel(sampler_Volume2, _81.xyz, 0.0f);
    }
    else
    {
        _349 = float4(unity_SHAr.wz.x, _349.y, _349.z, unity_SHAr.wz.y);
        _349.y = unity_SHAg.w;
        _349.z = unity_SHAb.w;
        vs_TEXCOORD4 = _349;
        _349.x = unity_SHAr.x;
        _349 = float4(_349.x, unity_SHAg.xz.x, _349.z, unity_SHAg.xz.y);
        _349.z = unity_SHAb.x;
        vs_TEXCOORD5 = _349;
        _349.x = unity_SHAr.y;
        _349.y = unity_SHAg.y;
        _349 = float4(_349.x, _349.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _349;
    }
    _225 = _74.z / _ProjectionParams.y;
    _225 = (-_225) + 1.0f;
    _225 *= _ProjectionParams.z;
    _225 = max(_225, 0.0f);
    _225 *= unity_FogParams.x;
    _225 *= (-_225);
    vs_TEXCOORD7 = exp2(_225);
    gl_Position = _74;
    vs_TEXCOORD1 = _132;
    vs_TEXCOORD2 = _34.xyz;
    _425 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _145 = stage_input._145;
    _188 = stage_input._188;
    _266 = stage_input._266;
    _279 = stage_input._279;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _264;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD8 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD9 = _425;
    return stage_output;
}
#elif PORT_VS == 8
cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_WorldTransformParams;
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static float4 _11;
static float3 _98;
static float4 _136;
static float4 vs_TEXCOORD3;
static float4 _201;
static float4 _203;
static float2 vs_TEXCOORD0;
static float2 _216;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _98 : NORMAL;
    float4 _136 : TANGENT;
    float4 _203 : COLOR;
    float2 _216 : TEXCOORD0;
};

static float4 _9;
static float4 _46;
static float4 _51;
static float _121;
static bool _195;
static float3 _267;
static float3 _277;
static float4 _359;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _46 = _9 + transpose(unity_ObjectToWorld)[3];
    _51 = _46.yyyy * transpose(unity_MatrixVP)[1];
    _51 = (transpose(unity_MatrixVP)[0] * _46.xxxx) + _51;
    _51 = (transpose(unity_MatrixVP)[2] * _46.zzzz) + _51;
    gl_Position = (transpose(unity_MatrixVP)[3] * _46.wwww) + _51;
    float3 _94 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_94.x, _94.y, _94.z, _9.w);
    _46.x = dot(_98, transpose(unity_WorldToObject)[0].xyz);
    _46.y = dot(_98, transpose(unity_WorldToObject)[1].xyz);
    _46.z = dot(_98, transpose(unity_WorldToObject)[2].xyz);
    _121 = dot(_46.xyz, _46.xyz);
    _121 = rsqrt(_121);
    float3 _133 = _121.xxx * _46.xyz;
    _46 = float4(_133.x, _133.y, _133.z, _46.w);
    float3 _142 = _136.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _51 = float4(_142.x, _142.y, _142.z, _51.w);
    float3 _153 = (transpose(unity_ObjectToWorld)[0].xyz * _136.xxx) + _51.xyz;
    _51 = float4(_153.x, _153.y, _153.z, _51.w);
    float3 _164 = (transpose(unity_ObjectToWorld)[2].xyz * _136.zzz) + _51.xyz;
    _51 = float4(_164.x, _164.y, _164.z, _51.w);
    _121 = dot(_51.xyz, _51.xyz);
    _121 = rsqrt(_121);
    float3 _179 = _121.xxx * _51.xyz;
    vs_TEXCOORD3 = float4(_179.x, _179.y, _179.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _136.w * unity_WorldTransformParams.w;
    _195 = 0.5f < _VertexPaint;
    bool4 _210 = _195.xxxx;
    _201 = float4(_210.x ? _203.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _210.y ? _203.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _210.z ? _203.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _210.w ? _203.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_216 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _121 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _195 = 1.0000000116860974230803549289703e-07f < _121;
    if (_195)
    {
        float3 _247 = (_46.xyz * 0.02999999932944774627685546875f.xxx) + _9.xyz;
        _51 = float4(_247.x, _247.y, _247.z, _51.w);
        float3 _256 = _51.xyz + (-_GlobalVolumeMin);
        _51 = float4(_256.x, _256.y, _256.z, _51.w);
        float3 _263 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_263.x, _263.y, _263.z, _51.w);
        _267 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f).xyz;
        _277 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f).xyz;
        _277 = (_277 * 2.0f.xxx) + (-1.0f).xxx;
        _277 = _267 * _277;
        float3 _297 = _277 + _277;
        vs_TEXCOORD5 = float4(_297.x, _297.y, _297.z, vs_TEXCOORD5.w);
        _277 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f).xyz;
        _277 = (_277 * 2.0f.xxx) + (-1.0f).xxx;
        _277 = _267 * _277;
        float3 _315 = _277 + _277;
        vs_TEXCOORD6 = float4(_315.x, _315.y, _315.z, vs_TEXCOORD6.w);
        float3 _323 = _Volume3.SampleLevel(sampler_Volume3, _51.xyz, 0.0f).xyz;
        _51 = float4(_323.x, _323.y, _323.z, _51.w);
        float3 _329 = (_51.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _51 = float4(_329.x, _329.y, _329.z, _51.w);
        float3 _335 = _267 * _51.xyz;
        _51 = float4(_335.x, _335.y, _335.z, _51.w);
        float3 _342 = _51.xyz + _51.xyz;
        _51 = float4(_342.x, _342.y, _342.z, _51.w);
        vs_TEXCOORD4 = float4(_267.x, _267.y, _267.z, vs_TEXCOORD4.w);
        vs_TEXCOORD4.w = _51.x;
        vs_TEXCOORD5.w = _51.y;
        vs_TEXCOORD6.w = _51.z;
    }
    else
    {
        _359 = float4(unity_SHAr.wz.x, _359.y, _359.z, unity_SHAr.wz.y);
        _359.y = unity_SHAg.w;
        _359.z = unity_SHAb.w;
        vs_TEXCOORD4 = _359;
        _359.x = unity_SHAr.x;
        _359 = float4(_359.x, unity_SHAg.xz.x, _359.z, unity_SHAg.xz.y);
        _359.z = unity_SHAb.x;
        vs_TEXCOORD5 = _359;
        _359.x = unity_SHAr.y;
        _359.y = unity_SHAg.y;
        _359 = float4(_359.x, _359.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _359;
    }
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _46.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _98 = stage_input._98;
    _136 = stage_input._136;
    _203 = stage_input._203;
    _216 = stage_input._216;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _201;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    return stage_output;
}
#elif PORT_VS == 9
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_WorldTransformParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static float4 _21;
static float3 _125;
static float4 _162;
static float4 vs_TEXCOORD3;
static float4 _227;
static float4 _229;
static float2 vs_TEXCOORD0;
static float2 _242;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _432;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _125 : NORMAL;
    float4 _162 : TANGENT;
    float4 _229 : COLOR;
    float2 _242 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _57;
static float3 _114;
static float _147;
static bool _221;
static float3 _302;
static float4 _388;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _52 = _19 + transpose(unity_ObjectToWorld)[3];
    _57 = _52.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _57 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _52.xxxx) + _57;
    _57 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _52.zzzz) + _57;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _52.wwww) + _57;
    _114 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _19.x = dot(_125, transpose(unity_WorldToObject)[0].xyz);
    _19.y = dot(_125, transpose(unity_WorldToObject)[1].xyz);
    _19.z = dot(_125, transpose(unity_WorldToObject)[2].xyz);
    _147 = dot(_19.xyz, _19.xyz);
    _147 = rsqrt(_147);
    float3 _159 = _147.xxx * _19.xyz;
    _19 = float4(_159.x, _159.y, _159.z, _19.w);
    float3 _168 = _162.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _52 = float4(_168.x, _168.y, _168.z, _52.w);
    float3 _179 = (transpose(unity_ObjectToWorld)[0].xyz * _162.xxx) + _52.xyz;
    _52 = float4(_179.x, _179.y, _179.z, _52.w);
    float3 _190 = (transpose(unity_ObjectToWorld)[2].xyz * _162.zzz) + _52.xyz;
    _52 = float4(_190.x, _190.y, _190.z, _52.w);
    _147 = dot(_52.xyz, _52.xyz);
    _147 = rsqrt(_147);
    float3 _205 = _147.xxx * _52.xyz;
    vs_TEXCOORD3 = float4(_205.x, _205.y, _205.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _162.w * unity_WorldTransformParams.w;
    _221 = 0.5f < _VertexPaint;
    bool4 _236 = _221.xxxx;
    _227 = float4(_236.x ? _229.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _236.y ? _229.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _236.z ? _229.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _236.w ? _229.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_242 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _147 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _221 = 1.0000000116860974230803549289703e-07f < _147;
    if (_221)
    {
        float3 _272 = (_19.xyz * 0.02999999932944774627685546875f.xxx) + _114;
        _52 = float4(_272.x, _272.y, _272.z, _52.w);
        float3 _281 = _52.xyz + (-_GlobalVolumeMin);
        _52 = float4(_281.x, _281.y, _281.z, _52.w);
        float3 _288 = _52.xyz * _GlobalVolumeInvSize;
        _52 = float4(_288.x, _288.y, _288.z, _52.w);
        float3 _299 = _Volume0.SampleLevel(sampler_Volume0, _52.xyz, 0.0f).xyz;
        _57 = float4(_299.x, _299.y, _299.z, _57.w);
        _302 = _Volume1.SampleLevel(sampler_Volume1, _52.xyz, 0.0f).xyz;
        _302 = (_302 * 2.0f.xxx) + (-1.0f).xxx;
        _302 = _57.xyz * _302;
        float3 _323 = _302 + _302;
        vs_TEXCOORD5 = float4(_323.x, _323.y, _323.z, vs_TEXCOORD5.w);
        _302 = _Volume2.SampleLevel(sampler_Volume2, _52.xyz, 0.0f).xyz;
        _302 = (_302 * 2.0f.xxx) + (-1.0f).xxx;
        _302 = _57.xyz * _302;
        float3 _342 = _302 + _302;
        vs_TEXCOORD6 = float4(_342.x, _342.y, _342.z, vs_TEXCOORD6.w);
        float3 _350 = _Volume3.SampleLevel(sampler_Volume3, _52.xyz, 0.0f).xyz;
        _52 = float4(_350.x, _350.y, _350.z, _52.w);
        float3 _356 = (_52.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _52 = float4(_356.x, _356.y, _356.z, _52.w);
        float3 _363 = _57.xyz * _52.xyz;
        _52 = float4(_363.x, _363.y, _363.z, _52.w);
        float3 _370 = _52.xyz + _52.xyz;
        _52 = float4(_370.x, _370.y, _370.z, _52.w);
        vs_TEXCOORD4 = float4(_57.xyz.x, _57.xyz.y, _57.xyz.z, vs_TEXCOORD4.w);
        vs_TEXCOORD4.w = _52.x;
        vs_TEXCOORD5.w = _52.y;
        vs_TEXCOORD6.w = _52.z;
    }
    else
    {
        _388 = float4(unity_SHAr.wz.x, _388.y, _388.z, unity_SHAr.wz.y);
        _388.y = unity_SHAg.w;
        _388.z = unity_SHAb.w;
        vs_TEXCOORD4 = _388;
        _388.x = unity_SHAr.x;
        _388 = float4(_388.x, unity_SHAg.xz.x, _388.z, unity_SHAg.xz.y);
        _388.z = unity_SHAb.x;
        vs_TEXCOORD5 = _388;
        _388.x = unity_SHAr.y;
        _388.y = unity_SHAg.y;
        _388 = float4(_388.x, _388.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _388;
    }
    vs_TEXCOORD1 = _114;
    vs_TEXCOORD2 = _19.xyz;
    _432 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _125 = stage_input._125;
    _162 = stage_input._162;
    _229 = stage_input._229;
    _242 = stage_input._242;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _227;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD8 = _432;
    return stage_output;
}
#elif PORT_VS == 10
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_WorldTransformParams;
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float3 _129;
static float4 _172;
static float4 vs_TEXCOORD3;
static float4 _242;
static float4 _244;
static float2 vs_TEXCOORD0;
static float2 _257;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _129 : NORMAL;
    float4 _172 : TANGENT;
    float4 _244 : COLOR;
    float2 _257 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _116;
static float _157;
static float _209;
static bool _237;
static float3 _317;
static float4 _403;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    _116 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26.x = dot(_129, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_129, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_129, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _157 = dot(_26.xyz, _26.xyz);
    _157 = rsqrt(_157);
    float3 _169 = _157.xxx * _26.xyz;
    _26 = float4(_169.x, _169.y, _169.z, _26.w);
    float3 _180 = _172.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _68 = float4(_180.x, _180.y, _180.z, _68.w);
    float3 _193 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _172.xxx) + _68.xyz;
    _68 = float4(_193.x, _193.y, _193.z, _68.w);
    float3 _206 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _172.zzz) + _68.xyz;
    _68 = float4(_206.x, _206.y, _206.z, _68.w);
    _209 = dot(_68.xyz, _68.xyz);
    _209 = rsqrt(_209);
    float3 _222 = _209.xxx * _68.xyz;
    vs_TEXCOORD3 = float4(_222.x, _222.y, _222.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _172.w * unity_WorldTransformParams.w;
    _237 = 0.5f < _VertexPaint;
    bool4 _251 = _237.xxxx;
    _242 = float4(_251.x ? _244.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _251.y ? _244.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _251.z ? _244.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _251.w ? _244.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_257 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _209 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _237 = 1.0000000116860974230803549289703e-07f < _209;
    if (_237)
    {
        float3 _287 = (_26.xyz * 0.02999999932944774627685546875f.xxx) + _116;
        _68 = float4(_287.x, _287.y, _287.z, _68.w);
        float3 _296 = _68.xyz + (-_GlobalVolumeMin);
        _68 = float4(_296.x, _296.y, _296.z, _68.w);
        float3 _303 = _68.xyz * _GlobalVolumeInvSize;
        _68 = float4(_303.x, _303.y, _303.z, _68.w);
        float3 _314 = _Volume0.SampleLevel(sampler_Volume0, _68.xyz, 0.0f).xyz;
        _75 = float4(_314.x, _314.y, _314.z, _75.w);
        _317 = _Volume1.SampleLevel(sampler_Volume1, _68.xyz, 0.0f).xyz;
        _317 = (_317 * 2.0f.xxx) + (-1.0f).xxx;
        _317 = _75.xyz * _317;
        float3 _338 = _317 + _317;
        vs_TEXCOORD5 = float4(_338.x, _338.y, _338.z, vs_TEXCOORD5.w);
        _317 = _Volume2.SampleLevel(sampler_Volume2, _68.xyz, 0.0f).xyz;
        _317 = (_317 * 2.0f.xxx) + (-1.0f).xxx;
        _317 = _75.xyz * _317;
        float3 _357 = _317 + _317;
        vs_TEXCOORD6 = float4(_357.x, _357.y, _357.z, vs_TEXCOORD6.w);
        float3 _365 = _Volume3.SampleLevel(sampler_Volume3, _68.xyz, 0.0f).xyz;
        _68 = float4(_365.x, _365.y, _365.z, _68.w);
        float3 _371 = (_68.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _68 = float4(_371.x, _371.y, _371.z, _68.w);
        float3 _378 = _75.xyz * _68.xyz;
        _68 = float4(_378.x, _378.y, _378.z, _68.w);
        float3 _385 = _68.xyz + _68.xyz;
        _68 = float4(_385.x, _385.y, _385.z, _68.w);
        vs_TEXCOORD4 = float4(_75.xyz.x, _75.xyz.y, _75.xyz.z, vs_TEXCOORD4.w);
        vs_TEXCOORD4.w = _68.x;
        vs_TEXCOORD5.w = _68.y;
        vs_TEXCOORD6.w = _68.z;
    }
    else
    {
        _403 = float4(unity_SHAr.wz.x, _403.y, _403.z, unity_SHAr.wz.y);
        _403.y = unity_SHAg.w;
        _403.z = unity_SHAb.w;
        vs_TEXCOORD4 = _403;
        _403.x = unity_SHAr.x;
        _403 = float4(_403.x, unity_SHAg.xz.x, _403.z, unity_SHAg.xz.y);
        _403.z = unity_SHAb.x;
        vs_TEXCOORD5 = _403;
        _403.x = unity_SHAr.y;
        _403.y = unity_SHAg.y;
        _403 = float4(_403.x, _403.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _403;
    }
    vs_TEXCOORD1 = _116;
    vs_TEXCOORD2 = _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _129 = stage_input._129;
    _172 = stage_input._172;
    _244 = stage_input._244;
    _257 = stage_input._257;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _242;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    return stage_output;
}
#elif PORT_VS == 11
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _43 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_WorldTransformParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _36;
static float3 _152;
static float4 _194;
static float4 vs_TEXCOORD3;
static float4 _268;
static float4 _270;
static float2 vs_TEXCOORD0;
static float2 _283;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _473;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _152 : NORMAL;
    float4 _194 : TANGENT;
    float4 _270 : COLOR;
    float2 _283 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _139;
static float _179;
static float _231;
static bool _262;
static float3 _343;
static float4 _429;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _20 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _34 = _36.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _36.xxxx) + _34;
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _36.zzzz) + _34;
    _74 = _34 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _81 = _74.yyyy * transpose(unity_StereoMatrixVP[uint(_20 + 1) / 4u])[uint(_20 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_20) / 4u])[uint(_20) % 4u] * _74.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_20 + 2) / 4u])[uint(_20 + 2) % 4u] * _74.zzzz) + _81;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_20 + 3) / 4u])[uint(_20 + 3) % 4u] * _74.wwww) + _81;
    _139 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _36.www) + _34.xyz;
    _34.x = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _34.y = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _34.z = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _179 = dot(_34.xyz, _34.xyz);
    _179 = rsqrt(_179);
    float3 _191 = _179.xxx * _34.xyz;
    _34 = float4(_191.x, _191.y, _191.z, _34.w);
    float3 _202 = _194.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _74 = float4(_202.x, _202.y, _202.z, _74.w);
    float3 _215 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _194.xxx) + _74.xyz;
    _74 = float4(_215.x, _215.y, _215.z, _74.w);
    float3 _228 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _194.zzz) + _74.xyz;
    _74 = float4(_228.x, _228.y, _228.z, _74.w);
    _231 = dot(_74.xyz, _74.xyz);
    _231 = rsqrt(_231);
    float3 _244 = _231.xxx * _74.xyz;
    vs_TEXCOORD3 = float4(_244.x, _244.y, _244.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _194.w * unity_WorldTransformParams.w;
    _262 = 0.5f < _VertexPaint;
    bool4 _277 = _262.xxxx;
    _268 = float4(_277.x ? _270.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _277.y ? _270.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _277.z ? _270.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _277.w ? _270.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_283 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _231 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _262 = 1.0000000116860974230803549289703e-07f < _231;
    if (_262)
    {
        float3 _313 = (_34.xyz * 0.02999999932944774627685546875f.xxx) + _139;
        _74 = float4(_313.x, _313.y, _313.z, _74.w);
        float3 _322 = _74.xyz + (-_GlobalVolumeMin);
        _74 = float4(_322.x, _322.y, _322.z, _74.w);
        float3 _329 = _74.xyz * _GlobalVolumeInvSize;
        _74 = float4(_329.x, _329.y, _329.z, _74.w);
        float3 _340 = _Volume0.SampleLevel(sampler_Volume0, _74.xyz, 0.0f).xyz;
        _81 = float4(_340.x, _340.y, _340.z, _81.w);
        _343 = _Volume1.SampleLevel(sampler_Volume1, _74.xyz, 0.0f).xyz;
        _343 = (_343 * 2.0f.xxx) + (-1.0f).xxx;
        _343 = _81.xyz * _343;
        float3 _364 = _343 + _343;
        vs_TEXCOORD5 = float4(_364.x, _364.y, _364.z, vs_TEXCOORD5.w);
        _343 = _Volume2.SampleLevel(sampler_Volume2, _74.xyz, 0.0f).xyz;
        _343 = (_343 * 2.0f.xxx) + (-1.0f).xxx;
        _343 = _81.xyz * _343;
        float3 _383 = _343 + _343;
        vs_TEXCOORD6 = float4(_383.x, _383.y, _383.z, vs_TEXCOORD6.w);
        float3 _391 = _Volume3.SampleLevel(sampler_Volume3, _74.xyz, 0.0f).xyz;
        _74 = float4(_391.x, _391.y, _391.z, _74.w);
        float3 _397 = (_74.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _74 = float4(_397.x, _397.y, _397.z, _74.w);
        float3 _404 = _81.xyz * _74.xyz;
        _74 = float4(_404.x, _404.y, _404.z, _74.w);
        float3 _411 = _74.xyz + _74.xyz;
        _74 = float4(_411.x, _411.y, _411.z, _74.w);
        vs_TEXCOORD4 = float4(_81.xyz.x, _81.xyz.y, _81.xyz.z, vs_TEXCOORD4.w);
        vs_TEXCOORD4.w = _74.x;
        vs_TEXCOORD5.w = _74.y;
        vs_TEXCOORD6.w = _74.z;
    }
    else
    {
        _429 = float4(unity_SHAr.wz.x, _429.y, _429.z, unity_SHAr.wz.y);
        _429.y = unity_SHAg.w;
        _429.z = unity_SHAb.w;
        vs_TEXCOORD4 = _429;
        _429.x = unity_SHAr.x;
        _429 = float4(_429.x, unity_SHAg.xz.x, _429.z, unity_SHAg.xz.y);
        _429.z = unity_SHAb.x;
        vs_TEXCOORD5 = _429;
        _429.x = unity_SHAr.y;
        _429.y = unity_SHAg.y;
        _429 = float4(_429.x, _429.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _429;
    }
    vs_TEXCOORD1 = _139;
    vs_TEXCOORD2 = _34.xyz;
    _473 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _152 = stage_input._152;
    _194 = stage_input._194;
    _270 = stage_input._270;
    _283 = stage_input._283;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _268;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD8 = _473;
    return stage_output;
}
#elif PORT_VS == 12
cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_WorldTransformParams;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static float4 _11;
static float3 _92;
static float4 _133;
static float4 vs_TEXCOORD3;
static float4 _188;
static float4 _190;
static float2 vs_TEXCOORD0;
static float2 _203;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _92 : NORMAL;
    float4 _133 : TANGENT;
    float4 _190 : COLOR;
    float2 _203 : TEXCOORD0;
};

static float4 _9;
static float4 _46;
static float4 _52;
static float _116;
static float3 _132;
static bool _182;
static float3 _245;
static float3 _254;
static float4 _321;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _46 = _9 + transpose(unity_ObjectToWorld)[3];
    _52 = _46.yyyy * transpose(unity_MatrixVP)[1];
    _52 = (transpose(unity_MatrixVP)[0] * _46.xxxx) + _52;
    _52 = (transpose(unity_MatrixVP)[2] * _46.zzzz) + _52;
    _46 = (transpose(unity_MatrixVP)[3] * _46.wwww) + _52;
    float3 _88 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_88.x, _88.y, _88.z, _9.w);
    _52.x = dot(_92, transpose(unity_WorldToObject)[0].xyz);
    _52.y = dot(_92, transpose(unity_WorldToObject)[1].xyz);
    _52.z = dot(_92, transpose(unity_WorldToObject)[2].xyz);
    _116 = dot(_52.xyz, _52.xyz);
    _116 = rsqrt(_116);
    float3 _128 = _116.xxx * _52.xyz;
    _52 = float4(_128.x, _128.y, _128.z, _52.w);
    _132 = _133.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _132 = (transpose(unity_ObjectToWorld)[0].xyz * _133.xxx) + _132;
    _132 = (transpose(unity_ObjectToWorld)[2].xyz * _133.zzz) + _132;
    _116 = dot(_132, _132);
    _116 = rsqrt(_116);
    float3 _166 = _116.xxx * _132;
    vs_TEXCOORD3 = float4(_166.x, _166.y, _166.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _133.w * unity_WorldTransformParams.w;
    _182 = 0.5f < _VertexPaint;
    bool4 _197 = _182.xxxx;
    _188 = float4(_197.x ? _190.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _197.y ? _190.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _197.z ? _190.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _197.w ? _190.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_203 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _116 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _182 = 1.0000000116860974230803549289703e-07f < _116;
    if (_182)
    {
        _132 = (_52.xyz * 0.02999999932944774627685546875f.xxx) + _9.xyz;
        _132 += (-_GlobalVolumeMin);
        _132 *= _GlobalVolumeInvSize;
        _245 = _Volume0.SampleLevel(sampler_Volume0, _132, 0.0f).xyz;
        _254 = _Volume1.SampleLevel(sampler_Volume1, _132, 0.0f).xyz;
        _254 = (_254 * 2.0f.xxx) + (-1.0f).xxx;
        _254 = _245 * _254;
        float3 _273 = _254 + _254;
        vs_TEXCOORD5 = float4(_273.x, _273.y, _273.z, vs_TEXCOORD5.w);
        _254 = _Volume2.SampleLevel(sampler_Volume2, _132, 0.0f).xyz;
        _254 = (_254 * 2.0f.xxx) + (-1.0f).xxx;
        _254 = _245 * _254;
        float3 _290 = _254 + _254;
        vs_TEXCOORD6 = float4(_290.x, _290.y, _290.z, vs_TEXCOORD6.w);
        _132 = _Volume3.SampleLevel(sampler_Volume3, _132, 0.0f).xyz;
        _132 = (_132 * 2.0f.xxx) + (-1.0f).xxx;
        _132 = _245 * _132;
        _132 += _132;
        vs_TEXCOORD4 = float4(_245.x, _245.y, _245.z, vs_TEXCOORD4.w);
        vs_TEXCOORD4.w = _132.x;
        vs_TEXCOORD5.w = _132.y;
        vs_TEXCOORD6.w = _132.z;
    }
    else
    {
        _321 = float4(unity_SHAr.wz.x, _321.y, _321.z, unity_SHAr.wz.y);
        _321.y = unity_SHAg.w;
        _321.z = unity_SHAb.w;
        vs_TEXCOORD4 = _321;
        _321.x = unity_SHAr.x;
        _321 = float4(_321.x, unity_SHAg.xz.x, _321.z, unity_SHAg.xz.y);
        _321.z = unity_SHAb.x;
        vs_TEXCOORD5 = _321;
        _321.x = unity_SHAr.y;
        _321.y = unity_SHAg.y;
        _321 = float4(_321.x, _321.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _321;
    }
    _116 = _46.z / _ProjectionParams.y;
    _116 = (-_116) + 1.0f;
    _116 *= _ProjectionParams.z;
    _116 = max(_116, 0.0f);
    _116 *= unity_FogParams.x;
    _116 *= (-_116);
    vs_TEXCOORD7 = exp2(_116);
    gl_Position = _46;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _52.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _92 = stage_input._92;
    _133 = stage_input._133;
    _190 = stage_input._190;
    _203 = stage_input._203;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _188;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD8 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    return stage_output;
}
#elif PORT_VS == 13
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_WorldTransformParams;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static float4 _21;
static float3 _120;
static float4 _158;
static float4 vs_TEXCOORD3;
static float4 _224;
static float4 _226;
static float2 vs_TEXCOORD0;
static float2 _239;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _459;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _120 : NORMAL;
    float4 _158 : TANGENT;
    float4 _226 : COLOR;
    float2 _239 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _58;
static float4 _98;
static float _143;
static bool _218;
static float3 _290;
static float3 _300;
static float4 _382;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _52 = _19 + transpose(unity_ObjectToWorld)[3];
    _58 = _52.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _58 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _52.xxxx) + _58;
    _58 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _52.zzzz) + _58;
    _98 = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _52.wwww) + _58;
    float3 _116 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _19 = float4(_116.x, _116.y, _116.z, _19.w);
    _52.x = dot(_120, transpose(unity_WorldToObject)[0].xyz);
    _52.y = dot(_120, transpose(unity_WorldToObject)[1].xyz);
    _52.z = dot(_120, transpose(unity_WorldToObject)[2].xyz);
    _143 = dot(_52.xyz, _52.xyz);
    _143 = rsqrt(_143);
    float3 _155 = _143.xxx * _52.xyz;
    _52 = float4(_155.x, _155.y, _155.z, _52.w);
    float3 _164 = _158.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _58 = float4(_164.x, _164.y, _164.z, _58.w);
    float3 _175 = (transpose(unity_ObjectToWorld)[0].xyz * _158.xxx) + _58.xyz;
    _58 = float4(_175.x, _175.y, _175.z, _58.w);
    float3 _186 = (transpose(unity_ObjectToWorld)[2].xyz * _158.zzz) + _58.xyz;
    _58 = float4(_186.x, _186.y, _186.z, _58.w);
    _143 = dot(_58.xyz, _58.xyz);
    _143 = rsqrt(_143);
    float3 _202 = _143.xxx * _58.xyz;
    vs_TEXCOORD3 = float4(_202.x, _202.y, _202.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _158.w * unity_WorldTransformParams.w;
    _218 = 0.5f < _VertexPaint;
    bool4 _233 = _218.xxxx;
    _224 = float4(_233.x ? _226.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _233.y ? _226.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _233.z ? _226.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _233.w ? _226.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_239 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _143 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _218 = 1.0000000116860974230803549289703e-07f < _143;
    if (_218)
    {
        float3 _270 = (_52.xyz * 0.02999999932944774627685546875f.xxx) + _19.xyz;
        _58 = float4(_270.x, _270.y, _270.z, _58.w);
        float3 _279 = _58.xyz + (-_GlobalVolumeMin);
        _58 = float4(_279.x, _279.y, _279.z, _58.w);
        float3 _286 = _58.xyz * _GlobalVolumeInvSize;
        _58 = float4(_286.x, _286.y, _286.z, _58.w);
        _290 = _Volume0.SampleLevel(sampler_Volume0, _58.xyz, 0.0f).xyz;
        _300 = _Volume1.SampleLevel(sampler_Volume1, _58.xyz, 0.0f).xyz;
        _300 = (_300 * 2.0f.xxx) + (-1.0f).xxx;
        _300 = _290 * _300;
        float3 _320 = _300 + _300;
        vs_TEXCOORD5 = float4(_320.x, _320.y, _320.z, vs_TEXCOORD5.w);
        _300 = _Volume2.SampleLevel(sampler_Volume2, _58.xyz, 0.0f).xyz;
        _300 = (_300 * 2.0f.xxx) + (-1.0f).xxx;
        _300 = _290 * _300;
        float3 _338 = _300 + _300;
        vs_TEXCOORD6 = float4(_338.x, _338.y, _338.z, vs_TEXCOORD6.w);
        float3 _346 = _Volume3.SampleLevel(sampler_Volume3, _58.xyz, 0.0f).xyz;
        _58 = float4(_346.x, _346.y, _346.z, _58.w);
        float3 _352 = (_58.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _58 = float4(_352.x, _352.y, _352.z, _58.w);
        float3 _358 = _290 * _58.xyz;
        _58 = float4(_358.x, _358.y, _358.z, _58.w);
        float3 _365 = _58.xyz + _58.xyz;
        _58 = float4(_365.x, _365.y, _365.z, _58.w);
        vs_TEXCOORD4 = float4(_290.x, _290.y, _290.z, vs_TEXCOORD4.w);
        vs_TEXCOORD4.w = _58.x;
        vs_TEXCOORD5.w = _58.y;
        vs_TEXCOORD6.w = _58.z;
    }
    else
    {
        _382 = float4(unity_SHAr.wz.x, _382.y, _382.z, unity_SHAr.wz.y);
        _382.y = unity_SHAg.w;
        _382.z = unity_SHAb.w;
        vs_TEXCOORD4 = _382;
        _382.x = unity_SHAr.x;
        _382 = float4(_382.x, unity_SHAg.xz.x, _382.z, unity_SHAg.xz.y);
        _382.z = unity_SHAb.x;
        vs_TEXCOORD5 = _382;
        _382.x = unity_SHAr.y;
        _382.y = unity_SHAg.y;
        _382 = float4(_382.x, _382.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _382;
    }
    _143 = _98.z / _ProjectionParams.y;
    _143 = (-_143) + 1.0f;
    _143 *= _ProjectionParams.z;
    _143 = max(_143, 0.0f);
    _143 *= unity_FogParams.x;
    _143 *= (-_143);
    vs_TEXCOORD7 = exp2(_143);
    gl_Position = _98;
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _52.xyz;
    _459 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _120 = stage_input._120;
    _158 = stage_input._158;
    _226 = stage_input._226;
    _239 = stage_input._239;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _224;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD8 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD9 = _459;
    return stage_output;
}
#elif PORT_VS == 14
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_WorldTransformParams;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float3 _122;
static float4 _166;
static float4 vs_TEXCOORD3;
static float4 _239;
static float4 _241;
static float2 vs_TEXCOORD0;
static float2 _254;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _122 : NORMAL;
    float4 _166 : TANGENT;
    float4 _241 : COLOR;
    float2 _254 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _109;
static float _151;
static float _203;
static bool _233;
static float3 _302;
static float3 _312;
static float4 _394;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    _68 = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    _109 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26.x = dot(_122, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_122, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_122, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _151 = dot(_26.xyz, _26.xyz);
    _151 = rsqrt(_151);
    float3 _163 = _151.xxx * _26.xyz;
    _26 = float4(_163.x, _163.y, _163.z, _26.w);
    float3 _174 = _166.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _75 = float4(_174.x, _174.y, _174.z, _75.w);
    float3 _187 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _166.xxx) + _75.xyz;
    _75 = float4(_187.x, _187.y, _187.z, _75.w);
    float3 _200 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _166.zzz) + _75.xyz;
    _75 = float4(_200.x, _200.y, _200.z, _75.w);
    _203 = dot(_75.xyz, _75.xyz);
    _203 = rsqrt(_203);
    float3 _217 = _203.xxx * _75.xyz;
    vs_TEXCOORD3 = float4(_217.x, _217.y, _217.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _166.w * unity_WorldTransformParams.w;
    _233 = 0.5f < _VertexPaint;
    bool4 _248 = _233.xxxx;
    _239 = float4(_248.x ? _241.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _248.y ? _241.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _248.z ? _241.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _248.w ? _241.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_254 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _203 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _233 = 1.0000000116860974230803549289703e-07f < _203;
    if (_233)
    {
        float3 _283 = (_26.xyz * 0.02999999932944774627685546875f.xxx) + _109;
        _75 = float4(_283.x, _283.y, _283.z, _75.w);
        float3 _292 = _75.xyz + (-_GlobalVolumeMin);
        _75 = float4(_292.x, _292.y, _292.z, _75.w);
        float3 _299 = _75.xyz * _GlobalVolumeInvSize;
        _75 = float4(_299.x, _299.y, _299.z, _75.w);
        _302 = _Volume0.SampleLevel(sampler_Volume0, _75.xyz, 0.0f).xyz;
        _312 = _Volume1.SampleLevel(sampler_Volume1, _75.xyz, 0.0f).xyz;
        _312 = (_312 * 2.0f.xxx) + (-1.0f).xxx;
        _312 = _302 * _312;
        float3 _332 = _312 + _312;
        vs_TEXCOORD5 = float4(_332.x, _332.y, _332.z, vs_TEXCOORD5.w);
        _312 = _Volume2.SampleLevel(sampler_Volume2, _75.xyz, 0.0f).xyz;
        _312 = (_312 * 2.0f.xxx) + (-1.0f).xxx;
        _312 = _302 * _312;
        float3 _350 = _312 + _312;
        vs_TEXCOORD6 = float4(_350.x, _350.y, _350.z, vs_TEXCOORD6.w);
        float3 _358 = _Volume3.SampleLevel(sampler_Volume3, _75.xyz, 0.0f).xyz;
        _75 = float4(_358.x, _358.y, _358.z, _75.w);
        float3 _364 = (_75.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _75 = float4(_364.x, _364.y, _364.z, _75.w);
        float3 _370 = _302 * _75.xyz;
        _75 = float4(_370.x, _370.y, _370.z, _75.w);
        float3 _377 = _75.xyz + _75.xyz;
        _75 = float4(_377.x, _377.y, _377.z, _75.w);
        vs_TEXCOORD4 = float4(_302.x, _302.y, _302.z, vs_TEXCOORD4.w);
        vs_TEXCOORD4.w = _75.x;
        vs_TEXCOORD5.w = _75.y;
        vs_TEXCOORD6.w = _75.z;
    }
    else
    {
        _394 = float4(unity_SHAr.wz.x, _394.y, _394.z, unity_SHAr.wz.y);
        _394.y = unity_SHAg.w;
        _394.z = unity_SHAb.w;
        vs_TEXCOORD4 = _394;
        _394.x = unity_SHAr.x;
        _394 = float4(_394.x, unity_SHAg.xz.x, _394.z, unity_SHAg.xz.y);
        _394.z = unity_SHAb.x;
        vs_TEXCOORD5 = _394;
        _394.x = unity_SHAr.y;
        _394.y = unity_SHAg.y;
        _394 = float4(_394.x, _394.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _394;
    }
    _203 = _68.z / _ProjectionParams.y;
    _203 = (-_203) + 1.0f;
    _203 *= _ProjectionParams.z;
    _203 = max(_203, 0.0f);
    _203 *= unity_FogParams.x;
    _203 *= (-_203);
    vs_TEXCOORD7 = exp2(_203);
    gl_Position = _68;
    vs_TEXCOORD1 = _109;
    vs_TEXCOORD2 = _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _122 = stage_input._122;
    _166 = stage_input._166;
    _241 = stage_input._241;
    _254 = stage_input._254;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _239;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD8 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    return stage_output;
}
#elif PORT_VS == 15
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _43 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_WorldTransformParams;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float4 _MainTex_ST;
    float _VertexPaint;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _36;
static float3 _145;
static float4 _188;
static float4 vs_TEXCOORD3;
static float4 _264;
static float4 _266;
static float2 vs_TEXCOORD0;
static float2 _279;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD7;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _495;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _145 : NORMAL;
    float4 _188 : TANGENT;
    float4 _266 : COLOR;
    float2 _279 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _132;
static float _173;
static float _225;
static bool _258;
static float3 _327;
static float3 _337;
static float4 _419;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _20 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _34 = _36.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _36.xxxx) + _34;
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _36.zzzz) + _34;
    _74 = _34 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _81 = _74.yyyy * transpose(unity_StereoMatrixVP[uint(_20 + 1) / 4u])[uint(_20 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_20) / 4u])[uint(_20) % 4u] * _74.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_20 + 2) / 4u])[uint(_20 + 2) % 4u] * _74.zzzz) + _81;
    _74 = (transpose(unity_StereoMatrixVP[uint(_20 + 3) / 4u])[uint(_20 + 3) % 4u] * _74.wwww) + _81;
    _132 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _36.www) + _34.xyz;
    _34.x = dot(_145, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _34.y = dot(_145, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _34.z = dot(_145, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _173 = dot(_34.xyz, _34.xyz);
    _173 = rsqrt(_173);
    float3 _185 = _173.xxx * _34.xyz;
    _34 = float4(_185.x, _185.y, _185.z, _34.w);
    float3 _196 = _188.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _81 = float4(_196.x, _196.y, _196.z, _81.w);
    float3 _209 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _188.xxx) + _81.xyz;
    _81 = float4(_209.x, _209.y, _209.z, _81.w);
    float3 _222 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _188.zzz) + _81.xyz;
    _81 = float4(_222.x, _222.y, _222.z, _81.w);
    _225 = dot(_81.xyz, _81.xyz);
    _225 = rsqrt(_225);
    float3 _239 = _225.xxx * _81.xyz;
    vs_TEXCOORD3 = float4(_239.x, _239.y, _239.z, vs_TEXCOORD3.w);
    vs_TEXCOORD3.w = _188.w * unity_WorldTransformParams.w;
    _258 = 0.5f < _VertexPaint;
    bool4 _273 = _258.xxxx;
    _264 = float4(_273.x ? _266.x : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).x, _273.y ? _266.y : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).y, _273.z ? _266.z : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).z, _273.w ? _266.w : float4(0.039999999105930328369140625f, 0.0f, 0.0f, 0.25f).w);
    vs_TEXCOORD0 = (_279 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _225 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _258 = 1.0000000116860974230803549289703e-07f < _225;
    if (_258)
    {
        float3 _308 = (_34.xyz * 0.02999999932944774627685546875f.xxx) + _132;
        _81 = float4(_308.x, _308.y, _308.z, _81.w);
        float3 _317 = _81.xyz + (-_GlobalVolumeMin);
        _81 = float4(_317.x, _317.y, _317.z, _81.w);
        float3 _324 = _81.xyz * _GlobalVolumeInvSize;
        _81 = float4(_324.x, _324.y, _324.z, _81.w);
        _327 = _Volume0.SampleLevel(sampler_Volume0, _81.xyz, 0.0f).xyz;
        _337 = _Volume1.SampleLevel(sampler_Volume1, _81.xyz, 0.0f).xyz;
        _337 = (_337 * 2.0f.xxx) + (-1.0f).xxx;
        _337 = _327 * _337;
        float3 _357 = _337 + _337;
        vs_TEXCOORD5 = float4(_357.x, _357.y, _357.z, vs_TEXCOORD5.w);
        _337 = _Volume2.SampleLevel(sampler_Volume2, _81.xyz, 0.0f).xyz;
        _337 = (_337 * 2.0f.xxx) + (-1.0f).xxx;
        _337 = _327 * _337;
        float3 _375 = _337 + _337;
        vs_TEXCOORD6 = float4(_375.x, _375.y, _375.z, vs_TEXCOORD6.w);
        float3 _383 = _Volume3.SampleLevel(sampler_Volume3, _81.xyz, 0.0f).xyz;
        _81 = float4(_383.x, _383.y, _383.z, _81.w);
        float3 _389 = (_81.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _81 = float4(_389.x, _389.y, _389.z, _81.w);
        float3 _395 = _327 * _81.xyz;
        _81 = float4(_395.x, _395.y, _395.z, _81.w);
        float3 _402 = _81.xyz + _81.xyz;
        _81 = float4(_402.x, _402.y, _402.z, _81.w);
        vs_TEXCOORD4 = float4(_327.x, _327.y, _327.z, vs_TEXCOORD4.w);
        vs_TEXCOORD4.w = _81.x;
        vs_TEXCOORD5.w = _81.y;
        vs_TEXCOORD6.w = _81.z;
    }
    else
    {
        _419 = float4(unity_SHAr.wz.x, _419.y, _419.z, unity_SHAr.wz.y);
        _419.y = unity_SHAg.w;
        _419.z = unity_SHAb.w;
        vs_TEXCOORD4 = _419;
        _419.x = unity_SHAr.x;
        _419 = float4(_419.x, unity_SHAg.xz.x, _419.z, unity_SHAg.xz.y);
        _419.z = unity_SHAb.x;
        vs_TEXCOORD5 = _419;
        _419.x = unity_SHAr.y;
        _419.y = unity_SHAg.y;
        _419 = float4(_419.x, _419.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD6 = _419;
    }
    _225 = _74.z / _ProjectionParams.y;
    _225 = (-_225) + 1.0f;
    _225 *= _ProjectionParams.z;
    _225 = max(_225, 0.0f);
    _225 *= unity_FogParams.x;
    _225 *= (-_225);
    vs_TEXCOORD7 = exp2(_225);
    gl_Position = _74;
    vs_TEXCOORD1 = _132;
    vs_TEXCOORD2 = _34.xyz;
    _495 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _145 = stage_input._145;
    _188 = stage_input._188;
    _266 = stage_input._266;
    _279 = stage_input._279;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _264;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD8 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD7;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD9 = _495;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float4 _Color;
float _Roughness;
float _Wet;
float _Blood;
float _Stain;
float _Metal;
float _Spec;
float _NormalStrength;

Texture2D<float4> _BumpMap;
SamplerState sampler_BumpMap;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static bool gl_FrontFacing;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float2 vs_TEXCOORD0;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 _1004;
static float4 _1412;

struct SPIRV_Cross_Output
{
    float4 _1412 : SV_Target0;
};

static float4 _9;
static float2 _31;
static float2 _40;
static float _50;
static float _58;
static float4 _142;
static float2 _151;
static float3 _158;
static float3 _175;
static float3 _192;
static float _206;
static float2 _223;
static bool _228;
static float3 _232;
static float2 _279;
static float2 _287;
static float3 _372;
static float3 _377;
static float _432;
static float _438;
static float _462;
static float _468;
static float3 _501;
static float3 _515;
static float4 _520;
static float3 _534;
static bool _561;
static float3 _572;
static float3 _793;
static float3 _826;
static float3 _842;
static float3 _846;
static float3 _930;
static float4 _964;
static bool _1003;
static float _1011;
static float2 _1041;
static float _1070;

void frag_inner()
{
    _9 = (vs_TEXCOORD1.zzzz * float4(0.37000000476837158203125f, 0.61000001430511474609375f, 0.37000000476837158203125f, 0.61000001430511474609375f)) + vs_TEXCOORD1.xyxy;
    float2 _27 = _9.xy * 0.89999997615814208984375f.xx;
    _9 = float4(_27.x, _27.y, _9.z, _9.w);
    _31 = (_9.zw * 3.3299999237060546875f.xx) + 0.310000002384185791015625f.xx;
    _40 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _31).xw;
    _50 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).x;
    _58 = _40.y * 0.449999988079071044921875f;
    _31 = (_40.yx * float2(0.5f, 0.1599999964237213134765625f)) + float2(0.20000000298023223876953125f, -0.87999999523162841796875f);
    _9.x = (_50 * 0.75f) + _58;
    _58 = ((-_Blood) * 0.699999988079071044921875f) + 0.75f;
    _9.x = (-_58) + _9.x;
    _9.x += _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _58 = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _58;
    _58 = _9.x * _Roughness;
    _58 = (_58 * (-0.39999997615814208984375f)) + _Roughness;
    _58 *= _58;
    float2 _148 = max(_58.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _142 = float4(_148.x, _148.y, _142.z, _142.w);
    _151 = _142.xy * _142.xy;
    float2 _166 = (_142.xy * _142.xy) + (-1.0f).xx;
    _158 = float3(_166.x, _166.y, _158.z);
    _58 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _58 = rsqrt(_58);
    _175 = _58.xxx * vs_TEXCOORD2;
    _58 = ((gl_FrontFacing ? 4294967295u : 0u) != 0u) ? 1.0f : (-1.0f);
    _175 = _58.xxx * _175;
    _192 = _175.zxy * float3(0.829999983310699462890625f, 0.4600000083446502685546875f, 0.310000002384185791015625f);
    _192 = (_175.yzx * float3(0.4600000083446502685546875f, 0.310000002384185791015625f, 0.829999983310699462890625f)) + (-_192);
    _206 = dot(_192, _192);
    _206 = rsqrt(_206);
    _192 = _206.xxx * _192;
    _206 = dot(vs_TEXCOORD3.xyz, vs_TEXCOORD3.xyz);
    _223.x = rsqrt(_206);
    _228 = 9.9999999392252902907785028219223e-09f < _206;
    _232 = _223.xxx * vs_TEXCOORD3.xyz;
    float3 _240;
    if (_228)
    {
        _240 = _232;
    }
    else
    {
        _240 = _192;
    }
    _192 = _240;
    float _249;
    if (_228)
    {
        _249 = vs_TEXCOORD3.w;
    }
    else
    {
        _249 = 1.0f;
    }
    _206 = _249;
    _232 = _175.zxy * _192.yzx;
    _232 = (_175.yzx * _192.zxy) + (-_232);
    _232 = _206.xxx * _232;
    _232 = _58.xxx * _232;
    _279 = _BumpMap.Sample(sampler_BumpMap, vs_TEXCOORD0).yw;
    _287 = (_279.yx * 2.0f.xx) + (-1.0f).xx;
    _223 = _287 * float2(float2(_NormalStrength, _NormalStrength));
    _287.x = dot(_287, _287);
    _287.x = min(_287.x, 1.0f);
    _287.x = (-_287.x) + 1.0f;
    _287.x = sqrt(_287.x);
    _232 = _223.yyy * _232;
    _192 = (_192 * _223.xxx) + _232;
    _175 = (_175 * _287.xxx) + _192;
    _58 = dot(_175, _175);
    _58 = rsqrt(_58);
    _175 = _58.xxx * _175;
    _192 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _58 = dot(_192, _192);
    _58 = rsqrt(_58);
    _232 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _206 = dot(_232, _232);
    _206 = rsqrt(_206);
    _372 = _206.xxx * _232;
    _377 = (_192 * _58.xxx) + _372;
    _192 = _58.xxx * _192;
    _58 = dot(_377, _377);
    _58 = rsqrt(_58);
    _377 = _58.xxx * _377;
    _58 = dot(_175, _377);
    _58 = clamp(_58, 0.0f, 1.0f);
    _58 *= _58;
    _58 = (_58 * _158.x) + 1.0f;
    _58 *= _58;
    _58 = (_58 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _58 = _151.x / _58;
    _223.x = _142.x * 0.5f;
    _142.x = ((-_142.x) * 0.5f) + 1.0f;
    _432 = dot(_175, _192);
    _432 = clamp(_432, 0.0f, 1.0f);
    _438 = dot(-_175, _192);
    _438 = (_438 * 0.5f) + 0.20000000298023223876953125f;
    _438 = clamp(_438, 0.0f, 1.0f);
    _192 = _438.xxx * _LightColor0.xyz;
    _438 = (_432 * _142.x) + _223.x;
    _462 = dot(_175, _372);
    _462 = clamp(_462, 0.0f, 1.0f);
    _468 = _462 + 9.9999997473787516355514526367188e-05f;
    _468 = (_468 * _142.x) + _223.x;
    _438 = (_438 * _468) + 9.9999997473787516355514526367188e-06f;
    _438 = 0.25f / _438;
    _58 *= _438;
    _58 = _432 * _58;
    _58 *= 0.02199999988079071044921875f;
    _377 = _58.xxx * _LightColor0.xyz;
    _501.x = vs_TEXCOORD4.w;
    _501.y = vs_TEXCOORD5.w;
    _501.z = vs_TEXCOORD6.w;
    _515 = max(vs_TEXCOORD4.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _523 = _501 / _515;
    _520 = float4(_523.x, _523.y, _523.z, _520.w);
    _520.z = dot(_520.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _534 = vs_TEXCOORD5.xyz / _515;
    _520.x = dot(_534, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _534 = vs_TEXCOORD6.xyz / _515;
    _520.y = dot(_534, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _58 = dot(_520.xyz, _520.xyz);
    _58 = sqrt(_58);
    _534 = _520.xyz / _58.xxx;
    _561 = 9.9999997473787516355514526367188e-05f < _58;
    float3 _565;
    if (_561)
    {
        _565 = _534;
    }
    else
    {
        _565 = float3(0.0f, 1.0f, 0.0f);
    }
    _534 = _565;
    _572 = _520.yyy * vs_TEXCOORD6.xyz;
    float3 _584 = (_520.xxx * vs_TEXCOORD5.xyz) + _572;
    _520 = float4(_584.x, _584.y, _520.z, _584.z);
    _501 = (_520.zzz * _501) + _520.xyw;
    _501 = (_501 * 0.5f.xxx) + _515;
    _501 = max(_501, 0.0f.xxx);
    float3 _607 = (_232 * _206.xxx) + _534;
    _520 = float4(_607.x, _607.y, _607.z, _520.w);
    _58 = dot(_520.xyz, _520.xyz);
    _58 = rsqrt(_58);
    float3 _621 = _58.xxx * _520.xyz;
    _520 = float4(_621.x, _621.y, _621.z, _520.w);
    _58 = dot(_175, _520.xyz);
    _58 = clamp(_58, 0.0f, 1.0f);
    _58 *= _58;
    _58 = (_58 * _158.x) + 1.0f;
    _58 *= _58;
    _58 = (_58 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _58 = _151.x / _58;
    _151.x = dot(_175, _534);
    _151.x = clamp(_151.x, 0.0f, 1.0f);
    _158.x = dot(-_175, _534);
    _158.x = (_158.x * 0.5f) + 0.20000000298023223876953125f;
    _158.x = clamp(_158.x, 0.0f, 1.0f);
    _192 = (_501 * _158.xxx) + _192;
    _192 *= _Bright.xxx;
    _142.x = (_151.x * _142.x) + _223.x;
    _142.x = (_142.x * _468) + 9.9999997473787516355514526367188e-06f;
    _142.x = 0.25f / _142.x;
    _58 *= _142.x;
    _58 = _151.x * _58;
    _58 *= 0.02199999988079071044921875f;
    _377 = (_501 * _58.xxx) + _377;
    _58 = dot(-_372, _175);
    _58 += _58;
    _372 = (_175 * (-_58.xxx)) + (-_372);
    _501.x = vs_TEXCOORD5.x;
    _501.y = vs_TEXCOORD6.x;
    _501.z = vs_TEXCOORD4.w;
    _501 = _501.yxz * 0.5f.xxx;
    _520.x = dot(_501.yxz, _372);
    _534 = float3(vs_TEXCOORD5.yw.x, _534.y, vs_TEXCOORD5.yw.y);
    _534.y = vs_TEXCOORD6.y;
    _534 *= 0.5f.xxx;
    _520.y = dot(_534, _372);
    _572.x = vs_TEXCOORD5.z;
    _572 = float3(_572.x, vs_TEXCOORD6.zw.x, vs_TEXCOORD6.zw.y);
    _572 *= 0.5f.xxx;
    _520.z = dot(_572, _372);
    _58 = dot(_501, _501);
    _372.x = sqrt(_58);
    _58 = dot(_534, _534);
    _372.y = sqrt(_58);
    _58 = dot(_572, _572);
    _372.z = sqrt(_58);
    _793 = max(_372, 9.9999997473787516355514526367188e-06f.xxx);
    _372 /= _515;
    _372 = min(_372, 1.0f.xxx);
    float3 _805 = _520.xyz / _793;
    _520 = float4(_805.x, _805.y, _805.z, _520.w);
    float3 _811 = (_520.xyz * 0.5f.xxx) + 0.5f.xxx;
    _520 = float4(_811.x, _811.y, _811.z, _520.w);
    float3 _818 = clamp(_520.xyz, 0.0f.xxx, 1.0f.xxx);
    _520 = float4(_818.x, _818.y, _818.z, _520.w);
    float3 _823 = log2(_520.xyz);
    _520 = float4(_823.x, _823.y, _823.z, _520.w);
    _826 = (_372 * 2.0f.xxx) + 1.0f.xxx;
    float3 _834 = _520.xyz * _826;
    _520 = float4(_834.x, _834.y, _834.z, _520.w);
    float3 _839 = exp2(_520.xyz);
    _520 = float4(_839.x, _839.y, _839.z, _520.w);
    _842 = (-_372) + 1.0f.xxx;
    _846 = _372 + 1.0f.xxx;
    _372 = (_372 * 2.0f.xxx) + 2.0f.xxx;
    _842 /= _846;
    _846 = (-_842) + 1.0f.xxx;
    _372 *= _846;
    float3 _866 = (_372 * _520.xyz) + _842;
    _520 = float4(_866.x, _866.y, _866.z, _520.w);
    float3 _872 = _515 * _520.xyz;
    _520 = float4(_872.x, _872.y, _872.z, _520.w);
    _58 = (-_462) + 1.0f;
    _142.x = _462 * _462;
    _142.x = (_142.x * _158.y) + 1.0f;
    _142.x *= _142.x;
    _142.x = (_142.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _142.x = _151.y / _142.x;
    _142.x *= 0.02199999988079071044921875f;
    _142.x = min(_142.x, 6.0f);
    _287.x = _58 * _58;
    _287.x *= _287.x;
    _287.x = _58 * _287.x;
    _930.x = (_287.x * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _58 = min(_930.x, 0.2199999988079071044921875f);
    _58 *= 0.300000011920928955078125f;
    _158 = _58.xxx * _520.xyz;
    float3 _954 = _520.xyz * _Bright.xxx;
    _520 = float4(_954.x, _954.y, _954.z, _520.w);
    _158 = (_158 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _377;
    _964 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0);
    _58 = (-_964.w) + 1.0f;
    _58 = (_9.x * _58) + _964.w;
    _9.x *= 0.85000002384185791015625f;
    _58 *= _Wet;
    _151.x = _58 * _Bright;
    _158 = _151.xxx * _158;
    _158 = min(_158, 4.0f.xxx);
    _1003 = _1004.z >= 0.5f;
    _151.x = float(_1003);
    _1011 = _1004.y * 0.7799999713897705078125f;
    _846.z = _151.x * _1011;
    _846 = float3(_1004.xy.x, _1004.xy.y, _846.z);
    _846 = ((-_964.xyz) * _Color.xyz) + _846;
    _930 = _964.xyz * _Color.xyz;
    _1041 = (_964.ww * float2(0.64999997615814208984375f, 0.60000002384185791015625f)) + float2(0.3499999940395355224609375f, 0.4000000059604644775390625f);
    _377 = (_1004.www * _846) + _930;
    _151.x = (-_1004.z) + 1.0f;
    _151.x *= _Stain;
    _1070 = (_151.x * _31.y) + 1.0f;
    _31.x = _31.x;
    _31.x = clamp(_31.x, 0.0f, 1.0f);
    _846 = (_31.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    float2 _1099 = _1070.xx * _377.yz;
    _377 = float3(_377.x, _1099.x, _1099.y);
    _846 = (-_377) + _846;
    float3 _1111 = (_9.xxx * _846) + _377;
    _9 = float4(_1111.x, _9.y, _1111.y, _1111.z);
    _377.x = dot(_501.yxz, _175);
    _377.y = dot(_534, _175);
    _501.y = _534.y;
    _377.z = dot(_572, _175);
    _501.z = _572.y;
    _501 /= _793;
    _377 /= _793;
    _377 = (_377 * 0.5f.xxx) + 0.5f.xxx;
    _377 = clamp(_377, 0.0f.xxx, 1.0f.xxx);
    _377 = log2(_377);
    _377 *= _826;
    _377 = exp2(_377);
    _377 = (_372 * _377) + _842;
    _377 *= _515;
    _377 *= _Bright.xxx;
    _377 = max(_377, float3(float3(_MinLight, _MinLight, _MinLight)));
    _501 = (_501 * 0.5f.xxx) + 0.5f.xxx;
    _501 = clamp(_501, 0.0f.xxx, 1.0f.xxx);
    _501 = log2(_501);
    _501 *= _826;
    _501 = exp2(_501);
    _372 = (_372 * _501) + _842;
    _372 *= _515;
    _372 *= _Bright.xxx;
    _501 = (_LightColor0.xyz * _432.xxx) + _377;
    _377 = max(_377, 0.119999997317790985107421875f.xxx);
    _377 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _377 = _58.xxx * _377;
    _158 = (_9.xzw * _501) + _158;
    _501 = _9.xzw * _9.xzw;
    _192 *= _501;
    _158 = (_192 * 0.3499999940395355224609375f.xxx) + _158;
    float3 _1260 = (_377 * _142.xxx) + _158;
    _142 = float4(_1260.x, _142.y, _1260.y, _1260.z);
    _158 = _9.xzw * 1.5f.xxx;
    float3 _1274 = ((-_9.xzw) * 1.5f.xxx) + float3(0.5f, 0.119999997317790985107421875f, 0.100000001490116119384765625f);
    _9 = float4(_1274.x, _1274.y, _1274.z, _9.w);
    float3 _1283 = (_287.xxx * _9.xyz) + _158;
    _9 = float4(_1283.x, _1283.y, _1283.z, _9.w);
    float3 _1290 = _9.xyz * _520.xyz;
    _9 = float4(_1290.x, _1290.y, _1290.z, _9.w);
    _1070 = _1041.x * _Metal;
    float3 _1306 = (_9.xyz * _1070.xxx) + _142.xzw;
    _9 = float4(_1306.x, _1306.y, _1306.z, _9.w);
    float3 _1314 = (_232 * _206.xxx) + float3(0.0f, 0.89999997615814208984375f, 0.0f);
    _142 = float4(_1314.x, _142.y, _1314.y, _1314.z);
    _158 = (_232 * _206.xxx) + float3(0.5f, 0.300000011920928955078125f, 0.4000000059604644775390625f);
    _1070 = dot(_142.xzw, _142.xzw);
    _1070 = rsqrt(_1070);
    float3 _1334 = _1070.xxx * _142.xzw;
    _142 = float4(_1334.x, _1334.y, _1334.z, _142.w);
    _1070 = dot(_175, _142.xyz);
    _1070 = clamp(_1070, 0.0f, 1.0f);
    _1070 = log2(_1070);
    _1070 *= 120.0f;
    _1070 = exp2(_1070);
    _142.x = dot(_158, _158);
    _142.x = rsqrt(_142.x);
    float3 _1361 = _142.xxx * _158;
    _142 = float4(_1361.x, _1361.y, _1361.z, _142.w);
    _142.x = dot(_175, _142.xyz);
    _142.x = clamp(_142.x, 0.0f, 1.0f);
    _142.x = log2(_142.x);
    _142.x *= 50.0f;
    _142.x = exp2(_142.x);
    _1070 = (_142.x * 0.449999988079071044921875f) + _1070;
    _1070 *= _Spec;
    _1070 *= 3.0f;
    _1070 = _1041.y * _1070;
    float3 _1408 = (_372 * _1070.xxx) + _9.xyz;
    _9 = float4(_1408.x, _1408.y, _1408.z, _9.w);
    _1412 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _1412.w);
    _1412.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FrontFacing = stage_input.io_SV_IsFrontFace;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD7;
    _1004 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1412 = _1412;
    return stage_output;
}
#elif PORT_FS == 1
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float4 _Color;
float _Roughness;
float _Wet;
float _Blood;
float _Stain;
float _Metal;
float _Spec;
float _NormalStrength;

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

Texture2D<float4> _BumpMap;
SamplerState sampler_BumpMap;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static bool gl_FrontFacing;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float2 vs_TEXCOORD0;
static uint _363;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 _1024;
static float4 _1432;

struct SPIRV_Cross_Output
{
    float4 _1432 : SV_Target0;
};

static float4 _9;
static float2 _31;
static float2 _40;
static float _50;
static float _58;
static float4 _142;
static float2 _151;
static float3 _158;
static float3 _175;
static float3 _192;
static float _206;
static float2 _223;
static bool _228;
static float3 _232;
static float2 _279;
static float2 _287;
static uint _361;
static float3 _393;
static float3 _398;
static float _453;
static float _459;
static float _483;
static float _489;
static float3 _522;
static float3 _535;
static float4 _540;
static float3 _554;
static bool _581;
static float3 _592;
static float3 _813;
static float3 _846;
static float3 _862;
static float3 _866;
static float3 _950;
static float4 _984;
static bool _1023;
static float _1031;
static float2 _1061;
static float _1090;

void frag_inner()
{
    _9 = (vs_TEXCOORD1.zzzz * float4(0.37000000476837158203125f, 0.61000001430511474609375f, 0.37000000476837158203125f, 0.61000001430511474609375f)) + vs_TEXCOORD1.xyxy;
    float2 _27 = _9.xy * 0.89999997615814208984375f.xx;
    _9 = float4(_27.x, _27.y, _9.z, _9.w);
    _31 = (_9.zw * 3.3299999237060546875f.xx) + 0.310000002384185791015625f.xx;
    _40 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _31).xw;
    _50 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).x;
    _58 = _40.y * 0.449999988079071044921875f;
    _31 = (_40.yx * float2(0.5f, 0.1599999964237213134765625f)) + float2(0.20000000298023223876953125f, -0.87999999523162841796875f);
    _9.x = (_50 * 0.75f) + _58;
    _58 = ((-_Blood) * 0.699999988079071044921875f) + 0.75f;
    _9.x = (-_58) + _9.x;
    _9.x += _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _58 = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _58;
    _58 = _9.x * _Roughness;
    _58 = (_58 * (-0.39999997615814208984375f)) + _Roughness;
    _58 *= _58;
    float2 _148 = max(_58.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _142 = float4(_148.x, _148.y, _142.z, _142.w);
    _151 = _142.xy * _142.xy;
    float2 _166 = (_142.xy * _142.xy) + (-1.0f).xx;
    _158 = float3(_166.x, _166.y, _158.z);
    _58 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _58 = rsqrt(_58);
    _175 = _58.xxx * vs_TEXCOORD2;
    _58 = ((gl_FrontFacing ? 4294967295u : 0u) != 0u) ? 1.0f : (-1.0f);
    _175 = _58.xxx * _175;
    _192 = _175.zxy * float3(0.829999983310699462890625f, 0.4600000083446502685546875f, 0.310000002384185791015625f);
    _192 = (_175.yzx * float3(0.4600000083446502685546875f, 0.310000002384185791015625f, 0.829999983310699462890625f)) + (-_192);
    _206 = dot(_192, _192);
    _206 = rsqrt(_206);
    _192 = _206.xxx * _192;
    _206 = dot(vs_TEXCOORD3.xyz, vs_TEXCOORD3.xyz);
    _223.x = rsqrt(_206);
    _228 = 9.9999999392252902907785028219223e-09f < _206;
    _232 = _223.xxx * vs_TEXCOORD3.xyz;
    float3 _240;
    if (_228)
    {
        _240 = _232;
    }
    else
    {
        _240 = _192;
    }
    _192 = _240;
    float _249;
    if (_228)
    {
        _249 = vs_TEXCOORD3.w;
    }
    else
    {
        _249 = 1.0f;
    }
    _206 = _249;
    _232 = _175.zxy * _192.yzx;
    _232 = (_175.yzx * _192.zxy) + (-_232);
    _232 = _206.xxx * _232;
    _232 = _58.xxx * _232;
    _279 = _BumpMap.Sample(sampler_BumpMap, vs_TEXCOORD0).yw;
    _287 = (_279.yx * 2.0f.xx) + (-1.0f).xx;
    _223 = _287 * float2(float2(_NormalStrength, _NormalStrength));
    _287.x = dot(_287, _287);
    _287.x = min(_287.x, 1.0f);
    _287.x = (-_287.x) + 1.0f;
    _287.x = sqrt(_287.x);
    _232 = _223.yyy * _232;
    _192 = (_192 * _223.xxx) + _232;
    _175 = (_175 * _287.xxx) + _192;
    _58 = dot(_175, _175);
    _58 = rsqrt(_58);
    _175 = _58.xxx * _175;
    _192 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _58 = dot(_192, _192);
    _58 = rsqrt(_58);
    _361 = _363;
    _232 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_361)];
    _206 = dot(_232, _232);
    _206 = rsqrt(_206);
    _393 = _206.xxx * _232;
    _398 = (_192 * _58.xxx) + _393;
    _192 = _58.xxx * _192;
    _58 = dot(_398, _398);
    _58 = rsqrt(_58);
    _398 = _58.xxx * _398;
    _58 = dot(_175, _398);
    _58 = clamp(_58, 0.0f, 1.0f);
    _58 *= _58;
    _58 = (_58 * _158.x) + 1.0f;
    _58 *= _58;
    _58 = (_58 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _58 = _151.x / _58;
    _223.x = _142.x * 0.5f;
    _142.x = ((-_142.x) * 0.5f) + 1.0f;
    _453 = dot(_175, _192);
    _453 = clamp(_453, 0.0f, 1.0f);
    _459 = dot(-_175, _192);
    _459 = (_459 * 0.5f) + 0.20000000298023223876953125f;
    _459 = clamp(_459, 0.0f, 1.0f);
    _192 = _459.xxx * _LightColor0.xyz;
    _459 = (_453 * _142.x) + _223.x;
    _483 = dot(_175, _393);
    _483 = clamp(_483, 0.0f, 1.0f);
    _489 = _483 + 9.9999997473787516355514526367188e-05f;
    _489 = (_489 * _142.x) + _223.x;
    _459 = (_459 * _489) + 9.9999997473787516355514526367188e-06f;
    _459 = 0.25f / _459;
    _58 *= _459;
    _58 = _453 * _58;
    _58 *= 0.02199999988079071044921875f;
    _398 = _58.xxx * _LightColor0.xyz;
    _522.x = vs_TEXCOORD4.w;
    _522.y = vs_TEXCOORD5.w;
    _522.z = vs_TEXCOORD6.w;
    _535 = max(vs_TEXCOORD4.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _543 = _522 / _535;
    _540 = float4(_543.x, _543.y, _543.z, _540.w);
    _540.z = dot(_540.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _554 = vs_TEXCOORD5.xyz / _535;
    _540.x = dot(_554, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _554 = vs_TEXCOORD6.xyz / _535;
    _540.y = dot(_554, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _58 = dot(_540.xyz, _540.xyz);
    _58 = sqrt(_58);
    _554 = _540.xyz / _58.xxx;
    _581 = 9.9999997473787516355514526367188e-05f < _58;
    float3 _585;
    if (_581)
    {
        _585 = _554;
    }
    else
    {
        _585 = float3(0.0f, 1.0f, 0.0f);
    }
    _554 = _585;
    _592 = _540.yyy * vs_TEXCOORD6.xyz;
    float3 _604 = (_540.xxx * vs_TEXCOORD5.xyz) + _592;
    _540 = float4(_604.x, _604.y, _540.z, _604.z);
    _522 = (_540.zzz * _522) + _540.xyw;
    _522 = (_522 * 0.5f.xxx) + _535;
    _522 = max(_522, 0.0f.xxx);
    float3 _627 = (_232 * _206.xxx) + _554;
    _540 = float4(_627.x, _627.y, _627.z, _540.w);
    _58 = dot(_540.xyz, _540.xyz);
    _58 = rsqrt(_58);
    float3 _641 = _58.xxx * _540.xyz;
    _540 = float4(_641.x, _641.y, _641.z, _540.w);
    _58 = dot(_175, _540.xyz);
    _58 = clamp(_58, 0.0f, 1.0f);
    _58 *= _58;
    _58 = (_58 * _158.x) + 1.0f;
    _58 *= _58;
    _58 = (_58 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _58 = _151.x / _58;
    _151.x = dot(_175, _554);
    _151.x = clamp(_151.x, 0.0f, 1.0f);
    _158.x = dot(-_175, _554);
    _158.x = (_158.x * 0.5f) + 0.20000000298023223876953125f;
    _158.x = clamp(_158.x, 0.0f, 1.0f);
    _192 = (_522 * _158.xxx) + _192;
    _192 *= _Bright.xxx;
    _142.x = (_151.x * _142.x) + _223.x;
    _142.x = (_142.x * _489) + 9.9999997473787516355514526367188e-06f;
    _142.x = 0.25f / _142.x;
    _58 *= _142.x;
    _58 = _151.x * _58;
    _58 *= 0.02199999988079071044921875f;
    _398 = (_522 * _58.xxx) + _398;
    _58 = dot(-_393, _175);
    _58 += _58;
    _393 = (_175 * (-_58.xxx)) + (-_393);
    _522.x = vs_TEXCOORD5.x;
    _522.y = vs_TEXCOORD6.x;
    _522.z = vs_TEXCOORD4.w;
    _522 = _522.yxz * 0.5f.xxx;
    _540.x = dot(_522.yxz, _393);
    _554 = float3(vs_TEXCOORD5.yw.x, _554.y, vs_TEXCOORD5.yw.y);
    _554.y = vs_TEXCOORD6.y;
    _554 *= 0.5f.xxx;
    _540.y = dot(_554, _393);
    _592.x = vs_TEXCOORD5.z;
    _592 = float3(_592.x, vs_TEXCOORD6.zw.x, vs_TEXCOORD6.zw.y);
    _592 *= 0.5f.xxx;
    _540.z = dot(_592, _393);
    _58 = dot(_522, _522);
    _393.x = sqrt(_58);
    _58 = dot(_554, _554);
    _393.y = sqrt(_58);
    _58 = dot(_592, _592);
    _393.z = sqrt(_58);
    _813 = max(_393, 9.9999997473787516355514526367188e-06f.xxx);
    _393 /= _535;
    _393 = min(_393, 1.0f.xxx);
    float3 _825 = _540.xyz / _813;
    _540 = float4(_825.x, _825.y, _825.z, _540.w);
    float3 _831 = (_540.xyz * 0.5f.xxx) + 0.5f.xxx;
    _540 = float4(_831.x, _831.y, _831.z, _540.w);
    float3 _838 = clamp(_540.xyz, 0.0f.xxx, 1.0f.xxx);
    _540 = float4(_838.x, _838.y, _838.z, _540.w);
    float3 _843 = log2(_540.xyz);
    _540 = float4(_843.x, _843.y, _843.z, _540.w);
    _846 = (_393 * 2.0f.xxx) + 1.0f.xxx;
    float3 _854 = _540.xyz * _846;
    _540 = float4(_854.x, _854.y, _854.z, _540.w);
    float3 _859 = exp2(_540.xyz);
    _540 = float4(_859.x, _859.y, _859.z, _540.w);
    _862 = (-_393) + 1.0f.xxx;
    _866 = _393 + 1.0f.xxx;
    _393 = (_393 * 2.0f.xxx) + 2.0f.xxx;
    _862 /= _866;
    _866 = (-_862) + 1.0f.xxx;
    _393 *= _866;
    float3 _886 = (_393 * _540.xyz) + _862;
    _540 = float4(_886.x, _886.y, _886.z, _540.w);
    float3 _892 = _535 * _540.xyz;
    _540 = float4(_892.x, _892.y, _892.z, _540.w);
    _58 = (-_483) + 1.0f;
    _142.x = _483 * _483;
    _142.x = (_142.x * _158.y) + 1.0f;
    _142.x *= _142.x;
    _142.x = (_142.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _142.x = _151.y / _142.x;
    _142.x *= 0.02199999988079071044921875f;
    _142.x = min(_142.x, 6.0f);
    _287.x = _58 * _58;
    _287.x *= _287.x;
    _287.x = _58 * _287.x;
    _950.x = (_287.x * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _58 = min(_950.x, 0.2199999988079071044921875f);
    _58 *= 0.300000011920928955078125f;
    _158 = _58.xxx * _540.xyz;
    float3 _974 = _540.xyz * _Bright.xxx;
    _540 = float4(_974.x, _974.y, _974.z, _540.w);
    _158 = (_158 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _398;
    _984 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0);
    _58 = (-_984.w) + 1.0f;
    _58 = (_9.x * _58) + _984.w;
    _9.x *= 0.85000002384185791015625f;
    _58 *= _Wet;
    _151.x = _58 * _Bright;
    _158 = _151.xxx * _158;
    _158 = min(_158, 4.0f.xxx);
    _1023 = _1024.z >= 0.5f;
    _151.x = float(_1023);
    _1031 = _1024.y * 0.7799999713897705078125f;
    _866.z = _151.x * _1031;
    _866 = float3(_1024.xy.x, _1024.xy.y, _866.z);
    _866 = ((-_984.xyz) * _Color.xyz) + _866;
    _950 = _984.xyz * _Color.xyz;
    _1061 = (_984.ww * float2(0.64999997615814208984375f, 0.60000002384185791015625f)) + float2(0.3499999940395355224609375f, 0.4000000059604644775390625f);
    _398 = (_1024.www * _866) + _950;
    _151.x = (-_1024.z) + 1.0f;
    _151.x *= _Stain;
    _1090 = (_151.x * _31.y) + 1.0f;
    _31.x = _31.x;
    _31.x = clamp(_31.x, 0.0f, 1.0f);
    _866 = (_31.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    float2 _1119 = _1090.xx * _398.yz;
    _398 = float3(_398.x, _1119.x, _1119.y);
    _866 = (-_398) + _866;
    float3 _1131 = (_9.xxx * _866) + _398;
    _9 = float4(_1131.x, _9.y, _1131.y, _1131.z);
    _398.x = dot(_522.yxz, _175);
    _398.y = dot(_554, _175);
    _522.y = _554.y;
    _398.z = dot(_592, _175);
    _522.z = _592.y;
    _522 /= _813;
    _398 /= _813;
    _398 = (_398 * 0.5f.xxx) + 0.5f.xxx;
    _398 = clamp(_398, 0.0f.xxx, 1.0f.xxx);
    _398 = log2(_398);
    _398 *= _846;
    _398 = exp2(_398);
    _398 = (_393 * _398) + _862;
    _398 *= _535;
    _398 *= _Bright.xxx;
    _398 = max(_398, float3(float3(_MinLight, _MinLight, _MinLight)));
    _522 = (_522 * 0.5f.xxx) + 0.5f.xxx;
    _522 = clamp(_522, 0.0f.xxx, 1.0f.xxx);
    _522 = log2(_522);
    _522 *= _846;
    _522 = exp2(_522);
    _393 = (_393 * _522) + _862;
    _393 *= _535;
    _393 *= _Bright.xxx;
    _522 = (_LightColor0.xyz * _453.xxx) + _398;
    _398 = max(_398, 0.119999997317790985107421875f.xxx);
    _398 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _398 = _58.xxx * _398;
    _158 = (_9.xzw * _522) + _158;
    _522 = _9.xzw * _9.xzw;
    _192 *= _522;
    _158 = (_192 * 0.3499999940395355224609375f.xxx) + _158;
    float3 _1280 = (_398 * _142.xxx) + _158;
    _142 = float4(_1280.x, _142.y, _1280.y, _1280.z);
    _158 = _9.xzw * 1.5f.xxx;
    float3 _1294 = ((-_9.xzw) * 1.5f.xxx) + float3(0.5f, 0.119999997317790985107421875f, 0.100000001490116119384765625f);
    _9 = float4(_1294.x, _1294.y, _1294.z, _9.w);
    float3 _1303 = (_287.xxx * _9.xyz) + _158;
    _9 = float4(_1303.x, _1303.y, _1303.z, _9.w);
    float3 _1310 = _9.xyz * _540.xyz;
    _9 = float4(_1310.x, _1310.y, _1310.z, _9.w);
    _1090 = _1061.x * _Metal;
    float3 _1326 = (_9.xyz * _1090.xxx) + _142.xzw;
    _9 = float4(_1326.x, _1326.y, _1326.z, _9.w);
    float3 _1334 = (_232 * _206.xxx) + float3(0.0f, 0.89999997615814208984375f, 0.0f);
    _142 = float4(_1334.x, _142.y, _1334.y, _1334.z);
    _158 = (_232 * _206.xxx) + float3(0.5f, 0.300000011920928955078125f, 0.4000000059604644775390625f);
    _1090 = dot(_142.xzw, _142.xzw);
    _1090 = rsqrt(_1090);
    float3 _1354 = _1090.xxx * _142.xzw;
    _142 = float4(_1354.x, _1354.y, _1354.z, _142.w);
    _1090 = dot(_175, _142.xyz);
    _1090 = clamp(_1090, 0.0f, 1.0f);
    _1090 = log2(_1090);
    _1090 *= 120.0f;
    _1090 = exp2(_1090);
    _142.x = dot(_158, _158);
    _142.x = rsqrt(_142.x);
    float3 _1381 = _142.xxx * _158;
    _142 = float4(_1381.x, _1381.y, _1381.z, _142.w);
    _142.x = dot(_175, _142.xyz);
    _142.x = clamp(_142.x, 0.0f, 1.0f);
    _142.x = log2(_142.x);
    _142.x *= 50.0f;
    _142.x = exp2(_142.x);
    _1090 = (_142.x * 0.449999988079071044921875f) + _1090;
    _1090 *= _Spec;
    _1090 *= 3.0f;
    _1090 = _1061.y * _1090;
    float3 _1428 = (_393 * _1090.xxx) + _9.xyz;
    _9 = float4(_1428.x, _1428.y, _1428.z, _9.w);
    _1432 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _1432.w);
    _1432.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FrontFacing = stage_input.io_SV_IsFrontFace;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    _363 = stage_input.io_TEXCOORD8;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD7;
    _1024 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1432 = _1432;
    return stage_output;
}
#elif PORT_FS == 2
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float4 _Color;
float _Roughness;
float _Wet;
float _Blood;
float _Stain;
float _Metal;
float _Spec;
float _NormalStrength;

Texture2D<float4> _BumpMap;
SamplerState sampler_BumpMap;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static bool gl_FrontFacing;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float2 vs_TEXCOORD0;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 _1004;
static float vs_TEXCOORD7;
static float4 _1437;

struct SPIRV_Cross_Output
{
    float4 _1437 : SV_Target0;
};

static float4 _9;
static float2 _31;
static float2 _40;
static float _50;
static float _58;
static float4 _142;
static float2 _151;
static float3 _158;
static float3 _175;
static float3 _192;
static float _206;
static float2 _223;
static bool _228;
static float3 _232;
static float2 _279;
static float2 _287;
static float3 _372;
static float3 _377;
static float _432;
static float _438;
static float _462;
static float _468;
static float3 _501;
static float3 _515;
static float4 _520;
static float3 _534;
static bool _561;
static float3 _572;
static float3 _793;
static float3 _826;
static float3 _842;
static float3 _846;
static float3 _930;
static float4 _964;
static bool _1003;
static float _1011;
static float2 _1041;
static float _1070;

void frag_inner()
{
    _9 = (vs_TEXCOORD1.zzzz * float4(0.37000000476837158203125f, 0.61000001430511474609375f, 0.37000000476837158203125f, 0.61000001430511474609375f)) + vs_TEXCOORD1.xyxy;
    float2 _27 = _9.xy * 0.89999997615814208984375f.xx;
    _9 = float4(_27.x, _27.y, _9.z, _9.w);
    _31 = (_9.zw * 3.3299999237060546875f.xx) + 0.310000002384185791015625f.xx;
    _40 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _31).xw;
    _50 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).x;
    _58 = _40.y * 0.449999988079071044921875f;
    _31 = (_40.yx * float2(0.5f, 0.1599999964237213134765625f)) + float2(0.20000000298023223876953125f, -0.87999999523162841796875f);
    _9.x = (_50 * 0.75f) + _58;
    _58 = ((-_Blood) * 0.699999988079071044921875f) + 0.75f;
    _9.x = (-_58) + _9.x;
    _9.x += _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _58 = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _58;
    _58 = _9.x * _Roughness;
    _58 = (_58 * (-0.39999997615814208984375f)) + _Roughness;
    _58 *= _58;
    float2 _148 = max(_58.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _142 = float4(_148.x, _148.y, _142.z, _142.w);
    _151 = _142.xy * _142.xy;
    float2 _166 = (_142.xy * _142.xy) + (-1.0f).xx;
    _158 = float3(_166.x, _166.y, _158.z);
    _58 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _58 = rsqrt(_58);
    _175 = _58.xxx * vs_TEXCOORD2;
    _58 = ((gl_FrontFacing ? 4294967295u : 0u) != 0u) ? 1.0f : (-1.0f);
    _175 = _58.xxx * _175;
    _192 = _175.zxy * float3(0.829999983310699462890625f, 0.4600000083446502685546875f, 0.310000002384185791015625f);
    _192 = (_175.yzx * float3(0.4600000083446502685546875f, 0.310000002384185791015625f, 0.829999983310699462890625f)) + (-_192);
    _206 = dot(_192, _192);
    _206 = rsqrt(_206);
    _192 = _206.xxx * _192;
    _206 = dot(vs_TEXCOORD3.xyz, vs_TEXCOORD3.xyz);
    _223.x = rsqrt(_206);
    _228 = 9.9999999392252902907785028219223e-09f < _206;
    _232 = _223.xxx * vs_TEXCOORD3.xyz;
    float3 _240;
    if (_228)
    {
        _240 = _232;
    }
    else
    {
        _240 = _192;
    }
    _192 = _240;
    float _249;
    if (_228)
    {
        _249 = vs_TEXCOORD3.w;
    }
    else
    {
        _249 = 1.0f;
    }
    _206 = _249;
    _232 = _175.zxy * _192.yzx;
    _232 = (_175.yzx * _192.zxy) + (-_232);
    _232 = _206.xxx * _232;
    _232 = _58.xxx * _232;
    _279 = _BumpMap.Sample(sampler_BumpMap, vs_TEXCOORD0).yw;
    _287 = (_279.yx * 2.0f.xx) + (-1.0f).xx;
    _223 = _287 * float2(float2(_NormalStrength, _NormalStrength));
    _287.x = dot(_287, _287);
    _287.x = min(_287.x, 1.0f);
    _287.x = (-_287.x) + 1.0f;
    _287.x = sqrt(_287.x);
    _232 = _223.yyy * _232;
    _192 = (_192 * _223.xxx) + _232;
    _175 = (_175 * _287.xxx) + _192;
    _58 = dot(_175, _175);
    _58 = rsqrt(_58);
    _175 = _58.xxx * _175;
    _192 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _58 = dot(_192, _192);
    _58 = rsqrt(_58);
    _232 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _206 = dot(_232, _232);
    _206 = rsqrt(_206);
    _372 = _206.xxx * _232;
    _377 = (_192 * _58.xxx) + _372;
    _192 = _58.xxx * _192;
    _58 = dot(_377, _377);
    _58 = rsqrt(_58);
    _377 = _58.xxx * _377;
    _58 = dot(_175, _377);
    _58 = clamp(_58, 0.0f, 1.0f);
    _58 *= _58;
    _58 = (_58 * _158.x) + 1.0f;
    _58 *= _58;
    _58 = (_58 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _58 = _151.x / _58;
    _223.x = _142.x * 0.5f;
    _142.x = ((-_142.x) * 0.5f) + 1.0f;
    _432 = dot(_175, _192);
    _432 = clamp(_432, 0.0f, 1.0f);
    _438 = dot(-_175, _192);
    _438 = (_438 * 0.5f) + 0.20000000298023223876953125f;
    _438 = clamp(_438, 0.0f, 1.0f);
    _192 = _438.xxx * _LightColor0.xyz;
    _438 = (_432 * _142.x) + _223.x;
    _462 = dot(_175, _372);
    _462 = clamp(_462, 0.0f, 1.0f);
    _468 = _462 + 9.9999997473787516355514526367188e-05f;
    _468 = (_468 * _142.x) + _223.x;
    _438 = (_438 * _468) + 9.9999997473787516355514526367188e-06f;
    _438 = 0.25f / _438;
    _58 *= _438;
    _58 = _432 * _58;
    _58 *= 0.02199999988079071044921875f;
    _377 = _58.xxx * _LightColor0.xyz;
    _501.x = vs_TEXCOORD4.w;
    _501.y = vs_TEXCOORD5.w;
    _501.z = vs_TEXCOORD6.w;
    _515 = max(vs_TEXCOORD4.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _523 = _501 / _515;
    _520 = float4(_523.x, _523.y, _523.z, _520.w);
    _520.z = dot(_520.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _534 = vs_TEXCOORD5.xyz / _515;
    _520.x = dot(_534, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _534 = vs_TEXCOORD6.xyz / _515;
    _520.y = dot(_534, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _58 = dot(_520.xyz, _520.xyz);
    _58 = sqrt(_58);
    _534 = _520.xyz / _58.xxx;
    _561 = 9.9999997473787516355514526367188e-05f < _58;
    float3 _565;
    if (_561)
    {
        _565 = _534;
    }
    else
    {
        _565 = float3(0.0f, 1.0f, 0.0f);
    }
    _534 = _565;
    _572 = _520.yyy * vs_TEXCOORD6.xyz;
    float3 _584 = (_520.xxx * vs_TEXCOORD5.xyz) + _572;
    _520 = float4(_584.x, _584.y, _520.z, _584.z);
    _501 = (_520.zzz * _501) + _520.xyw;
    _501 = (_501 * 0.5f.xxx) + _515;
    _501 = max(_501, 0.0f.xxx);
    float3 _607 = (_232 * _206.xxx) + _534;
    _520 = float4(_607.x, _607.y, _607.z, _520.w);
    _58 = dot(_520.xyz, _520.xyz);
    _58 = rsqrt(_58);
    float3 _621 = _58.xxx * _520.xyz;
    _520 = float4(_621.x, _621.y, _621.z, _520.w);
    _58 = dot(_175, _520.xyz);
    _58 = clamp(_58, 0.0f, 1.0f);
    _58 *= _58;
    _58 = (_58 * _158.x) + 1.0f;
    _58 *= _58;
    _58 = (_58 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _58 = _151.x / _58;
    _151.x = dot(_175, _534);
    _151.x = clamp(_151.x, 0.0f, 1.0f);
    _158.x = dot(-_175, _534);
    _158.x = (_158.x * 0.5f) + 0.20000000298023223876953125f;
    _158.x = clamp(_158.x, 0.0f, 1.0f);
    _192 = (_501 * _158.xxx) + _192;
    _192 *= _Bright.xxx;
    _142.x = (_151.x * _142.x) + _223.x;
    _142.x = (_142.x * _468) + 9.9999997473787516355514526367188e-06f;
    _142.x = 0.25f / _142.x;
    _58 *= _142.x;
    _58 = _151.x * _58;
    _58 *= 0.02199999988079071044921875f;
    _377 = (_501 * _58.xxx) + _377;
    _58 = dot(-_372, _175);
    _58 += _58;
    _372 = (_175 * (-_58.xxx)) + (-_372);
    _501.x = vs_TEXCOORD5.x;
    _501.y = vs_TEXCOORD6.x;
    _501.z = vs_TEXCOORD4.w;
    _501 = _501.yxz * 0.5f.xxx;
    _520.x = dot(_501.yxz, _372);
    _534 = float3(vs_TEXCOORD5.yw.x, _534.y, vs_TEXCOORD5.yw.y);
    _534.y = vs_TEXCOORD6.y;
    _534 *= 0.5f.xxx;
    _520.y = dot(_534, _372);
    _572.x = vs_TEXCOORD5.z;
    _572 = float3(_572.x, vs_TEXCOORD6.zw.x, vs_TEXCOORD6.zw.y);
    _572 *= 0.5f.xxx;
    _520.z = dot(_572, _372);
    _58 = dot(_501, _501);
    _372.x = sqrt(_58);
    _58 = dot(_534, _534);
    _372.y = sqrt(_58);
    _58 = dot(_572, _572);
    _372.z = sqrt(_58);
    _793 = max(_372, 9.9999997473787516355514526367188e-06f.xxx);
    _372 /= _515;
    _372 = min(_372, 1.0f.xxx);
    float3 _805 = _520.xyz / _793;
    _520 = float4(_805.x, _805.y, _805.z, _520.w);
    float3 _811 = (_520.xyz * 0.5f.xxx) + 0.5f.xxx;
    _520 = float4(_811.x, _811.y, _811.z, _520.w);
    float3 _818 = clamp(_520.xyz, 0.0f.xxx, 1.0f.xxx);
    _520 = float4(_818.x, _818.y, _818.z, _520.w);
    float3 _823 = log2(_520.xyz);
    _520 = float4(_823.x, _823.y, _823.z, _520.w);
    _826 = (_372 * 2.0f.xxx) + 1.0f.xxx;
    float3 _834 = _520.xyz * _826;
    _520 = float4(_834.x, _834.y, _834.z, _520.w);
    float3 _839 = exp2(_520.xyz);
    _520 = float4(_839.x, _839.y, _839.z, _520.w);
    _842 = (-_372) + 1.0f.xxx;
    _846 = _372 + 1.0f.xxx;
    _372 = (_372 * 2.0f.xxx) + 2.0f.xxx;
    _842 /= _846;
    _846 = (-_842) + 1.0f.xxx;
    _372 *= _846;
    float3 _866 = (_372 * _520.xyz) + _842;
    _520 = float4(_866.x, _866.y, _866.z, _520.w);
    float3 _872 = _515 * _520.xyz;
    _520 = float4(_872.x, _872.y, _872.z, _520.w);
    _58 = (-_462) + 1.0f;
    _142.x = _462 * _462;
    _142.x = (_142.x * _158.y) + 1.0f;
    _142.x *= _142.x;
    _142.x = (_142.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _142.x = _151.y / _142.x;
    _142.x *= 0.02199999988079071044921875f;
    _142.x = min(_142.x, 6.0f);
    _287.x = _58 * _58;
    _287.x *= _287.x;
    _287.x = _58 * _287.x;
    _930.x = (_287.x * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _58 = min(_930.x, 0.2199999988079071044921875f);
    _58 *= 0.300000011920928955078125f;
    _158 = _58.xxx * _520.xyz;
    float3 _954 = _520.xyz * _Bright.xxx;
    _520 = float4(_954.x, _954.y, _954.z, _520.w);
    _158 = (_158 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _377;
    _964 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0);
    _58 = (-_964.w) + 1.0f;
    _58 = (_9.x * _58) + _964.w;
    _9.x *= 0.85000002384185791015625f;
    _58 *= _Wet;
    _151.x = _58 * _Bright;
    _158 = _151.xxx * _158;
    _158 = min(_158, 4.0f.xxx);
    _1003 = _1004.z >= 0.5f;
    _151.x = float(_1003);
    _1011 = _1004.y * 0.7799999713897705078125f;
    _846.z = _151.x * _1011;
    _846 = float3(_1004.xy.x, _1004.xy.y, _846.z);
    _846 = ((-_964.xyz) * _Color.xyz) + _846;
    _930 = _964.xyz * _Color.xyz;
    _1041 = (_964.ww * float2(0.64999997615814208984375f, 0.60000002384185791015625f)) + float2(0.3499999940395355224609375f, 0.4000000059604644775390625f);
    _377 = (_1004.www * _846) + _930;
    _151.x = (-_1004.z) + 1.0f;
    _151.x *= _Stain;
    _1070 = (_151.x * _31.y) + 1.0f;
    _31.x = _31.x;
    _31.x = clamp(_31.x, 0.0f, 1.0f);
    _846 = (_31.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    float2 _1099 = _1070.xx * _377.yz;
    _377 = float3(_377.x, _1099.x, _1099.y);
    _846 = (-_377) + _846;
    float3 _1111 = (_9.xxx * _846) + _377;
    _9 = float4(_1111.x, _9.y, _1111.y, _1111.z);
    _377.x = dot(_501.yxz, _175);
    _377.y = dot(_534, _175);
    _501.y = _534.y;
    _377.z = dot(_572, _175);
    _501.z = _572.y;
    _501 /= _793;
    _377 /= _793;
    _377 = (_377 * 0.5f.xxx) + 0.5f.xxx;
    _377 = clamp(_377, 0.0f.xxx, 1.0f.xxx);
    _377 = log2(_377);
    _377 *= _826;
    _377 = exp2(_377);
    _377 = (_372 * _377) + _842;
    _377 *= _515;
    _377 *= _Bright.xxx;
    _377 = max(_377, float3(float3(_MinLight, _MinLight, _MinLight)));
    _501 = (_501 * 0.5f.xxx) + 0.5f.xxx;
    _501 = clamp(_501, 0.0f.xxx, 1.0f.xxx);
    _501 = log2(_501);
    _501 *= _826;
    _501 = exp2(_501);
    _372 = (_372 * _501) + _842;
    _372 *= _515;
    _372 *= _Bright.xxx;
    _501 = (_LightColor0.xyz * _432.xxx) + _377;
    _377 = max(_377, 0.119999997317790985107421875f.xxx);
    _377 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _377 = _58.xxx * _377;
    _158 = (_9.xzw * _501) + _158;
    _501 = _9.xzw * _9.xzw;
    _192 *= _501;
    _158 = (_192 * 0.3499999940395355224609375f.xxx) + _158;
    float3 _1260 = (_377 * _142.xxx) + _158;
    _142 = float4(_1260.x, _142.y, _1260.y, _1260.z);
    _158 = _9.xzw * 1.5f.xxx;
    float3 _1274 = ((-_9.xzw) * 1.5f.xxx) + float3(0.5f, 0.119999997317790985107421875f, 0.100000001490116119384765625f);
    _9 = float4(_1274.x, _1274.y, _1274.z, _9.w);
    float3 _1283 = (_287.xxx * _9.xyz) + _158;
    _9 = float4(_1283.x, _1283.y, _1283.z, _9.w);
    float3 _1290 = _9.xyz * _520.xyz;
    _9 = float4(_1290.x, _1290.y, _1290.z, _9.w);
    _1070 = _1041.x * _Metal;
    float3 _1306 = (_9.xyz * _1070.xxx) + _142.xzw;
    _9 = float4(_1306.x, _1306.y, _1306.z, _9.w);
    float3 _1314 = (_232 * _206.xxx) + float3(0.0f, 0.89999997615814208984375f, 0.0f);
    _142 = float4(_1314.x, _142.y, _1314.y, _1314.z);
    _158 = (_232 * _206.xxx) + float3(0.5f, 0.300000011920928955078125f, 0.4000000059604644775390625f);
    _1070 = dot(_142.xzw, _142.xzw);
    _1070 = rsqrt(_1070);
    float3 _1334 = _1070.xxx * _142.xzw;
    _142 = float4(_1334.x, _1334.y, _1334.z, _142.w);
    _1070 = dot(_175, _142.xyz);
    _1070 = clamp(_1070, 0.0f, 1.0f);
    _1070 = log2(_1070);
    _1070 *= 120.0f;
    _1070 = exp2(_1070);
    _142.x = dot(_158, _158);
    _142.x = rsqrt(_142.x);
    float3 _1361 = _142.xxx * _158;
    _142 = float4(_1361.x, _1361.y, _1361.z, _142.w);
    _142.x = dot(_175, _142.xyz);
    _142.x = clamp(_142.x, 0.0f, 1.0f);
    _142.x = log2(_142.x);
    _142.x *= 50.0f;
    _142.x = exp2(_142.x);
    _1070 = (_142.x * 0.449999988079071044921875f) + _1070;
    _1070 *= _Spec;
    _1070 *= 3.0f;
    _1070 = _1041.y * _1070;
    float3 _1408 = (_372 * _1070.xxx) + _9.xyz;
    _9 = float4(_1408.x, _1408.y, _1408.z, _9.w);
    float3 _1418 = _9.xyz + (-unity_FogColor.xyz);
    _9 = float4(_1418.x, _1418.y, _1418.z, _9.w);
    _1070 = vs_TEXCOORD7;
    _1070 = clamp(_1070, 0.0f, 1.0f);
    float3 _1433 = (_1070.xxx * _9.xyz) + unity_FogColor.xyz;
    _9 = float4(_1433.x, _1433.y, _1433.z, _9.w);
    _1437 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _1437.w);
    _1437.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FrontFacing = stage_input.io_SV_IsFrontFace;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD8;
    _1004 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD7 = stage_input.io_TEXCOORD2;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1437 = _1437;
    return stage_output;
}
#elif PORT_FS == 3
float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float4 _Color;
float _Roughness;
float _Wet;
float _Blood;
float _Stain;
float _Metal;
float _Spec;
float _NormalStrength;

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

Texture2D<float4> _BumpMap;
SamplerState sampler_BumpMap;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static bool gl_FrontFacing;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float2 vs_TEXCOORD0;
static uint _363;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD6;
static float4 _1024;
static float vs_TEXCOORD7;
static float4 _1457;

struct SPIRV_Cross_Output
{
    float4 _1457 : SV_Target0;
};

static float4 _9;
static float2 _31;
static float2 _40;
static float _50;
static float _58;
static float4 _142;
static float2 _151;
static float3 _158;
static float3 _175;
static float3 _192;
static float _206;
static float2 _223;
static bool _228;
static float3 _232;
static float2 _279;
static float2 _287;
static uint _361;
static float3 _394;
static float3 _399;
static float _454;
static float _460;
static float _484;
static float _490;
static float3 _523;
static float3 _536;
static float4 _541;
static float3 _555;
static bool _582;
static float3 _593;
static float3 _814;
static float3 _847;
static float3 _863;
static float3 _867;
static float3 _951;
static float4 _985;
static bool _1023;
static float _1031;
static float2 _1061;
static float _1090;

void frag_inner()
{
    _9 = (vs_TEXCOORD1.zzzz * float4(0.37000000476837158203125f, 0.61000001430511474609375f, 0.37000000476837158203125f, 0.61000001430511474609375f)) + vs_TEXCOORD1.xyxy;
    float2 _27 = _9.xy * 0.89999997615814208984375f.xx;
    _9 = float4(_27.x, _27.y, _9.z, _9.w);
    _31 = (_9.zw * 3.3299999237060546875f.xx) + 0.310000002384185791015625f.xx;
    _40 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _31).xw;
    _50 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).x;
    _58 = _40.y * 0.449999988079071044921875f;
    _31 = (_40.yx * float2(0.5f, 0.1599999964237213134765625f)) + float2(0.20000000298023223876953125f, -0.87999999523162841796875f);
    _9.x = (_50 * 0.75f) + _58;
    _58 = ((-_Blood) * 0.699999988079071044921875f) + 0.75f;
    _9.x = (-_58) + _9.x;
    _9.x += _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _58 = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _58;
    _58 = _9.x * _Roughness;
    _58 = (_58 * (-0.39999997615814208984375f)) + _Roughness;
    _58 *= _58;
    float2 _148 = max(_58.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _142 = float4(_148.x, _148.y, _142.z, _142.w);
    _151 = _142.xy * _142.xy;
    float2 _166 = (_142.xy * _142.xy) + (-1.0f).xx;
    _158 = float3(_166.x, _166.y, _158.z);
    _58 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _58 = rsqrt(_58);
    _175 = _58.xxx * vs_TEXCOORD2;
    _58 = ((gl_FrontFacing ? 4294967295u : 0u) != 0u) ? 1.0f : (-1.0f);
    _175 = _58.xxx * _175;
    _192 = _175.zxy * float3(0.829999983310699462890625f, 0.4600000083446502685546875f, 0.310000002384185791015625f);
    _192 = (_175.yzx * float3(0.4600000083446502685546875f, 0.310000002384185791015625f, 0.829999983310699462890625f)) + (-_192);
    _206 = dot(_192, _192);
    _206 = rsqrt(_206);
    _192 = _206.xxx * _192;
    _206 = dot(vs_TEXCOORD3.xyz, vs_TEXCOORD3.xyz);
    _223.x = rsqrt(_206);
    _228 = 9.9999999392252902907785028219223e-09f < _206;
    _232 = _223.xxx * vs_TEXCOORD3.xyz;
    float3 _240;
    if (_228)
    {
        _240 = _232;
    }
    else
    {
        _240 = _192;
    }
    _192 = _240;
    float _249;
    if (_228)
    {
        _249 = vs_TEXCOORD3.w;
    }
    else
    {
        _249 = 1.0f;
    }
    _206 = _249;
    _232 = _175.zxy * _192.yzx;
    _232 = (_175.yzx * _192.zxy) + (-_232);
    _232 = _206.xxx * _232;
    _232 = _58.xxx * _232;
    _279 = _BumpMap.Sample(sampler_BumpMap, vs_TEXCOORD0).yw;
    _287 = (_279.yx * 2.0f.xx) + (-1.0f).xx;
    _223 = _287 * float2(float2(_NormalStrength, _NormalStrength));
    _287.x = dot(_287, _287);
    _287.x = min(_287.x, 1.0f);
    _287.x = (-_287.x) + 1.0f;
    _287.x = sqrt(_287.x);
    _232 = _223.yyy * _232;
    _192 = (_192 * _223.xxx) + _232;
    _175 = (_175 * _287.xxx) + _192;
    _58 = dot(_175, _175);
    _58 = rsqrt(_58);
    _175 = _58.xxx * _175;
    _192 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _58 = dot(_192, _192);
    _58 = rsqrt(_58);
    _361 = _363;
    _232 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_361)];
    _206 = dot(_232, _232);
    _206 = rsqrt(_206);
    _394 = _206.xxx * _232;
    _399 = (_192 * _58.xxx) + _394;
    _192 = _58.xxx * _192;
    _58 = dot(_399, _399);
    _58 = rsqrt(_58);
    _399 = _58.xxx * _399;
    _58 = dot(_175, _399);
    _58 = clamp(_58, 0.0f, 1.0f);
    _58 *= _58;
    _58 = (_58 * _158.x) + 1.0f;
    _58 *= _58;
    _58 = (_58 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _58 = _151.x / _58;
    _223.x = _142.x * 0.5f;
    _142.x = ((-_142.x) * 0.5f) + 1.0f;
    _454 = dot(_175, _192);
    _454 = clamp(_454, 0.0f, 1.0f);
    _460 = dot(-_175, _192);
    _460 = (_460 * 0.5f) + 0.20000000298023223876953125f;
    _460 = clamp(_460, 0.0f, 1.0f);
    _192 = _460.xxx * _LightColor0.xyz;
    _460 = (_454 * _142.x) + _223.x;
    _484 = dot(_175, _394);
    _484 = clamp(_484, 0.0f, 1.0f);
    _490 = _484 + 9.9999997473787516355514526367188e-05f;
    _490 = (_490 * _142.x) + _223.x;
    _460 = (_460 * _490) + 9.9999997473787516355514526367188e-06f;
    _460 = 0.25f / _460;
    _58 *= _460;
    _58 = _454 * _58;
    _58 *= 0.02199999988079071044921875f;
    _399 = _58.xxx * _LightColor0.xyz;
    _523.x = vs_TEXCOORD4.w;
    _523.y = vs_TEXCOORD5.w;
    _523.z = vs_TEXCOORD6.w;
    _536 = max(vs_TEXCOORD4.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _544 = _523 / _536;
    _541 = float4(_544.x, _544.y, _544.z, _541.w);
    _541.z = dot(_541.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _555 = vs_TEXCOORD5.xyz / _536;
    _541.x = dot(_555, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _555 = vs_TEXCOORD6.xyz / _536;
    _541.y = dot(_555, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _58 = dot(_541.xyz, _541.xyz);
    _58 = sqrt(_58);
    _555 = _541.xyz / _58.xxx;
    _582 = 9.9999997473787516355514526367188e-05f < _58;
    float3 _586;
    if (_582)
    {
        _586 = _555;
    }
    else
    {
        _586 = float3(0.0f, 1.0f, 0.0f);
    }
    _555 = _586;
    _593 = _541.yyy * vs_TEXCOORD6.xyz;
    float3 _605 = (_541.xxx * vs_TEXCOORD5.xyz) + _593;
    _541 = float4(_605.x, _605.y, _541.z, _605.z);
    _523 = (_541.zzz * _523) + _541.xyw;
    _523 = (_523 * 0.5f.xxx) + _536;
    _523 = max(_523, 0.0f.xxx);
    float3 _628 = (_232 * _206.xxx) + _555;
    _541 = float4(_628.x, _628.y, _628.z, _541.w);
    _58 = dot(_541.xyz, _541.xyz);
    _58 = rsqrt(_58);
    float3 _642 = _58.xxx * _541.xyz;
    _541 = float4(_642.x, _642.y, _642.z, _541.w);
    _58 = dot(_175, _541.xyz);
    _58 = clamp(_58, 0.0f, 1.0f);
    _58 *= _58;
    _58 = (_58 * _158.x) + 1.0f;
    _58 *= _58;
    _58 = (_58 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _58 = _151.x / _58;
    _151.x = dot(_175, _555);
    _151.x = clamp(_151.x, 0.0f, 1.0f);
    _158.x = dot(-_175, _555);
    _158.x = (_158.x * 0.5f) + 0.20000000298023223876953125f;
    _158.x = clamp(_158.x, 0.0f, 1.0f);
    _192 = (_523 * _158.xxx) + _192;
    _192 *= _Bright.xxx;
    _142.x = (_151.x * _142.x) + _223.x;
    _142.x = (_142.x * _490) + 9.9999997473787516355514526367188e-06f;
    _142.x = 0.25f / _142.x;
    _58 *= _142.x;
    _58 = _151.x * _58;
    _58 *= 0.02199999988079071044921875f;
    _399 = (_523 * _58.xxx) + _399;
    _58 = dot(-_394, _175);
    _58 += _58;
    _394 = (_175 * (-_58.xxx)) + (-_394);
    _523.x = vs_TEXCOORD5.x;
    _523.y = vs_TEXCOORD6.x;
    _523.z = vs_TEXCOORD4.w;
    _523 = _523.yxz * 0.5f.xxx;
    _541.x = dot(_523.yxz, _394);
    _555 = float3(vs_TEXCOORD5.yw.x, _555.y, vs_TEXCOORD5.yw.y);
    _555.y = vs_TEXCOORD6.y;
    _555 *= 0.5f.xxx;
    _541.y = dot(_555, _394);
    _593.x = vs_TEXCOORD5.z;
    _593 = float3(_593.x, vs_TEXCOORD6.zw.x, vs_TEXCOORD6.zw.y);
    _593 *= 0.5f.xxx;
    _541.z = dot(_593, _394);
    _58 = dot(_523, _523);
    _394.x = sqrt(_58);
    _58 = dot(_555, _555);
    _394.y = sqrt(_58);
    _58 = dot(_593, _593);
    _394.z = sqrt(_58);
    _814 = max(_394, 9.9999997473787516355514526367188e-06f.xxx);
    _394 /= _536;
    _394 = min(_394, 1.0f.xxx);
    float3 _826 = _541.xyz / _814;
    _541 = float4(_826.x, _826.y, _826.z, _541.w);
    float3 _832 = (_541.xyz * 0.5f.xxx) + 0.5f.xxx;
    _541 = float4(_832.x, _832.y, _832.z, _541.w);
    float3 _839 = clamp(_541.xyz, 0.0f.xxx, 1.0f.xxx);
    _541 = float4(_839.x, _839.y, _839.z, _541.w);
    float3 _844 = log2(_541.xyz);
    _541 = float4(_844.x, _844.y, _844.z, _541.w);
    _847 = (_394 * 2.0f.xxx) + 1.0f.xxx;
    float3 _855 = _541.xyz * _847;
    _541 = float4(_855.x, _855.y, _855.z, _541.w);
    float3 _860 = exp2(_541.xyz);
    _541 = float4(_860.x, _860.y, _860.z, _541.w);
    _863 = (-_394) + 1.0f.xxx;
    _867 = _394 + 1.0f.xxx;
    _394 = (_394 * 2.0f.xxx) + 2.0f.xxx;
    _863 /= _867;
    _867 = (-_863) + 1.0f.xxx;
    _394 *= _867;
    float3 _887 = (_394 * _541.xyz) + _863;
    _541 = float4(_887.x, _887.y, _887.z, _541.w);
    float3 _893 = _536 * _541.xyz;
    _541 = float4(_893.x, _893.y, _893.z, _541.w);
    _58 = (-_484) + 1.0f;
    _142.x = _484 * _484;
    _142.x = (_142.x * _158.y) + 1.0f;
    _142.x *= _142.x;
    _142.x = (_142.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _142.x = _151.y / _142.x;
    _142.x *= 0.02199999988079071044921875f;
    _142.x = min(_142.x, 6.0f);
    _287.x = _58 * _58;
    _287.x *= _287.x;
    _287.x = _58 * _287.x;
    _951.x = (_287.x * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _58 = min(_951.x, 0.2199999988079071044921875f);
    _58 *= 0.300000011920928955078125f;
    _158 = _58.xxx * _541.xyz;
    float3 _975 = _541.xyz * _Bright.xxx;
    _541 = float4(_975.x, _975.y, _975.z, _541.w);
    _158 = (_158 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _399;
    _985 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0);
    _58 = (-_985.w) + 1.0f;
    _58 = (_9.x * _58) + _985.w;
    _9.x *= 0.85000002384185791015625f;
    _58 *= _Wet;
    _151.x = _58 * _Bright;
    _158 = _151.xxx * _158;
    _158 = min(_158, 4.0f.xxx);
    _1023 = _1024.z >= 0.5f;
    _151.x = float(_1023);
    _1031 = _1024.y * 0.7799999713897705078125f;
    _867.z = _151.x * _1031;
    _867 = float3(_1024.xy.x, _1024.xy.y, _867.z);
    _867 = ((-_985.xyz) * _Color.xyz) + _867;
    _951 = _985.xyz * _Color.xyz;
    _1061 = (_985.ww * float2(0.64999997615814208984375f, 0.60000002384185791015625f)) + float2(0.3499999940395355224609375f, 0.4000000059604644775390625f);
    _399 = (_1024.www * _867) + _951;
    _151.x = (-_1024.z) + 1.0f;
    _151.x *= _Stain;
    _1090 = (_151.x * _31.y) + 1.0f;
    _31.x = _31.x;
    _31.x = clamp(_31.x, 0.0f, 1.0f);
    _867 = (_31.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    float2 _1119 = _1090.xx * _399.yz;
    _399 = float3(_399.x, _1119.x, _1119.y);
    _867 = (-_399) + _867;
    float3 _1131 = (_9.xxx * _867) + _399;
    _9 = float4(_1131.x, _9.y, _1131.y, _1131.z);
    _399.x = dot(_523.yxz, _175);
    _399.y = dot(_555, _175);
    _523.y = _555.y;
    _399.z = dot(_593, _175);
    _523.z = _593.y;
    _523 /= _814;
    _399 /= _814;
    _399 = (_399 * 0.5f.xxx) + 0.5f.xxx;
    _399 = clamp(_399, 0.0f.xxx, 1.0f.xxx);
    _399 = log2(_399);
    _399 *= _847;
    _399 = exp2(_399);
    _399 = (_394 * _399) + _863;
    _399 *= _536;
    _399 *= _Bright.xxx;
    _399 = max(_399, float3(float3(_MinLight, _MinLight, _MinLight)));
    _523 = (_523 * 0.5f.xxx) + 0.5f.xxx;
    _523 = clamp(_523, 0.0f.xxx, 1.0f.xxx);
    _523 = log2(_523);
    _523 *= _847;
    _523 = exp2(_523);
    _394 = (_394 * _523) + _863;
    _394 *= _536;
    _394 *= _Bright.xxx;
    _523 = (_LightColor0.xyz * _454.xxx) + _399;
    _399 = max(_399, 0.119999997317790985107421875f.xxx);
    _399 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _399 = _58.xxx * _399;
    _158 = (_9.xzw * _523) + _158;
    _523 = _9.xzw * _9.xzw;
    _192 *= _523;
    _158 = (_192 * 0.3499999940395355224609375f.xxx) + _158;
    float3 _1280 = (_399 * _142.xxx) + _158;
    _142 = float4(_1280.x, _142.y, _1280.y, _1280.z);
    _158 = _9.xzw * 1.5f.xxx;
    float3 _1294 = ((-_9.xzw) * 1.5f.xxx) + float3(0.5f, 0.119999997317790985107421875f, 0.100000001490116119384765625f);
    _9 = float4(_1294.x, _1294.y, _1294.z, _9.w);
    float3 _1303 = (_287.xxx * _9.xyz) + _158;
    _9 = float4(_1303.x, _1303.y, _1303.z, _9.w);
    float3 _1310 = _9.xyz * _541.xyz;
    _9 = float4(_1310.x, _1310.y, _1310.z, _9.w);
    _1090 = _1061.x * _Metal;
    float3 _1326 = (_9.xyz * _1090.xxx) + _142.xzw;
    _9 = float4(_1326.x, _1326.y, _1326.z, _9.w);
    float3 _1334 = (_232 * _206.xxx) + float3(0.0f, 0.89999997615814208984375f, 0.0f);
    _142 = float4(_1334.x, _142.y, _1334.y, _1334.z);
    _158 = (_232 * _206.xxx) + float3(0.5f, 0.300000011920928955078125f, 0.4000000059604644775390625f);
    _1090 = dot(_142.xzw, _142.xzw);
    _1090 = rsqrt(_1090);
    float3 _1354 = _1090.xxx * _142.xzw;
    _142 = float4(_1354.x, _1354.y, _1354.z, _142.w);
    _1090 = dot(_175, _142.xyz);
    _1090 = clamp(_1090, 0.0f, 1.0f);
    _1090 = log2(_1090);
    _1090 *= 120.0f;
    _1090 = exp2(_1090);
    _142.x = dot(_158, _158);
    _142.x = rsqrt(_142.x);
    float3 _1381 = _142.xxx * _158;
    _142 = float4(_1381.x, _1381.y, _1381.z, _142.w);
    _142.x = dot(_175, _142.xyz);
    _142.x = clamp(_142.x, 0.0f, 1.0f);
    _142.x = log2(_142.x);
    _142.x *= 50.0f;
    _142.x = exp2(_142.x);
    _1090 = (_142.x * 0.449999988079071044921875f) + _1090;
    _1090 *= _Spec;
    _1090 *= 3.0f;
    _1090 = _1061.y * _1090;
    float3 _1428 = (_394 * _1090.xxx) + _9.xyz;
    _9 = float4(_1428.x, _1428.y, _1428.z, _9.w);
    float3 _1438 = _9.xyz + (-unity_FogColor.xyz);
    _9 = float4(_1438.x, _1438.y, _1438.z, _9.w);
    _1090 = vs_TEXCOORD7;
    _1090 = clamp(_1090, 0.0f, 1.0f);
    float3 _1453 = (_1090.xxx * _9.xyz) + unity_FogColor.xyz;
    _9 = float4(_1453.x, _1453.y, _1453.z, _9.w);
    _1457 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _1457.w);
    _1457.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FrontFacing = stage_input.io_SV_IsFrontFace;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    _363 = stage_input.io_TEXCOORD9;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD8;
    _1024 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD7 = stage_input.io_TEXCOORD2;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1457 = _1457;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
