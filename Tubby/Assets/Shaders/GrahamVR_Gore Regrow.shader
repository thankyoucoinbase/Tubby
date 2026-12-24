// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Gore Regrow"
{
    Properties
    {
        _GoreNoiseTex ("Noise", 2D) = "gray" {}
        _Bright ("Brightness", Range(0.5, 3)) = 1
        _MinLight ("Never darker than", Range(0, 0.5)) = 0.05000000074505806
        _EyeGlint ("Glint toward the eye", Range(0, 1)) = 0.25
        [HDR] _HealColor ("Healing glow", Color) = (0.25, 1, 0.5, 1)
        _Glow ("Glow strength", Range(0, 8)) = 3
        _Roughness ("Wet roughness", Range(0.019999999552965164, 1)) = 0.20000000298023224
        _Opacity ("New flesh opacity (lower = the bone shows through)", Range(0, 1)) = 0.44999998807907104
        _Soften ("Glow colour softness (0 = full colour)", Range(0, 1)) = 0.44999998807907104
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+31" "RenderType" = "Transparent" }
        Pass
        {
            Tags { "LIGHTMODE" = "FORWARDBASE" }
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull Back
            Offset -1, -1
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
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    nointerpolation uint io_TEXCOORD6 : TEXCOORD6;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    nointerpolation uint io_TEXCOORD6 : TEXCOORD6;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    nointerpolation uint io_TEXCOORD7 : TEXCOORD7;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    nointerpolation uint io_TEXCOORD7 : TEXCOORD7;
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
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _11;
static float3 vs_TEXCOORD0;
static float3 _116;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _116 : NORMAL;
};

static float4 _9;
static float4 _46;
static float4 _51;
static float _98;
static bool _161;
static float4 _217;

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
    _98 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _98 = sqrt(_98);
    vs_TEXCOORD0 = _98.xxx * _11.xyz;
    _46.x = dot(_116, transpose(unity_WorldToObject)[0].xyz);
    _46.y = dot(_116, transpose(unity_WorldToObject)[1].xyz);
    _46.z = dot(_116, transpose(unity_WorldToObject)[2].xyz);
    _98 = dot(_46.xyz, _46.xyz);
    _98 = rsqrt(_98);
    float3 _149 = _98.xxx * _46.xyz;
    _46 = float4(_149.x, _149.y, _149.z, _46.w);
    _98 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _161 = 1.0000000116860974230803549289703e-07f < _98;
    if (_161)
    {
        float3 _175 = (_46.xyz * 0.0500000007450580596923828125f.xxx) + _9.xyz;
        _51 = float4(_175.x, _175.y, _175.z, _51.w);
        float3 _184 = _51.xyz + (-_GlobalVolumeMin);
        _51 = float4(_184.x, _184.y, _184.z, _51.w);
        float3 _191 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_191.x, _191.y, _191.z, _51.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f);
    }
    else
    {
        _217 = float4(unity_SHAr.wz.x, _217.y, _217.z, unity_SHAr.wz.y);
        _217.y = unity_SHAg.w;
        _217.z = unity_SHAb.w;
        vs_TEXCOORD3 = _217;
        _217.x = unity_SHAr.x;
        _217 = float4(_217.x, unity_SHAg.xz.x, _217.z, unity_SHAg.xz.y);
        _217.z = unity_SHAb.x;
        vs_TEXCOORD4 = _217;
        _217.x = unity_SHAr.y;
        _217.y = unity_SHAg.y;
        _217 = float4(_217.x, _217.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _217;
    }
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _46.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _116 = stage_input._116;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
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
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _143;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _288;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _143 : NORMAL;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _57;
static float3 _114;
static float _125;
static bool _187;
static float4 _242;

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
    _125 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _125 = sqrt(_125);
    vs_TEXCOORD0 = _125.xxx * _21.xyz;
    _19.x = dot(_143, transpose(unity_WorldToObject)[0].xyz);
    _19.y = dot(_143, transpose(unity_WorldToObject)[1].xyz);
    _19.z = dot(_143, transpose(unity_WorldToObject)[2].xyz);
    _125 = dot(_19.xyz, _19.xyz);
    _125 = rsqrt(_125);
    float3 _175 = _125.xxx * _19.xyz;
    _19 = float4(_175.x, _175.y, _175.z, _19.w);
    _125 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _187 = 1.0000000116860974230803549289703e-07f < _125;
    if (_187)
    {
        float3 _200 = (_19.xyz * 0.0500000007450580596923828125f.xxx) + _114;
        _52 = float4(_200.x, _200.y, _200.z, _52.w);
        float3 _209 = _52.xyz + (-_GlobalVolumeMin);
        _52 = float4(_209.x, _209.y, _209.z, _52.w);
        float3 _216 = _52.xyz * _GlobalVolumeInvSize;
        _52 = float4(_216.x, _216.y, _216.z, _52.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _52.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _52.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _52.xyz, 0.0f);
    }
    else
    {
        _242 = float4(unity_SHAr.wz.x, _242.y, _242.z, unity_SHAr.wz.y);
        _242.y = unity_SHAg.w;
        _242.z = unity_SHAb.w;
        vs_TEXCOORD3 = _242;
        _242.x = unity_SHAr.x;
        _242 = float4(_242.x, unity_SHAg.xz.x, _242.z, unity_SHAg.xz.y);
        _242.z = unity_SHAb.x;
        vs_TEXCOORD4 = _242;
        _242.x = unity_SHAr.y;
        _242.y = unity_SHAg.y;
        _242 = float4(_242.x, _242.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _242;
    }
    vs_TEXCOORD1 = _114;
    vs_TEXCOORD2 = _19.xyz;
    _288 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _143 = stage_input._143;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD6 = _288;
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
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _153;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _153 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _115;
static float _179;
static bool _203;
static float4 _258;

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
    _115 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _26.x = sqrt(_26.x);
    vs_TEXCOORD0 = _26.xxx * _28.xyz;
    _26.x = dot(_153, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_153, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_153, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _179 = dot(_26.xyz, _26.xyz);
    _179 = rsqrt(_179);
    float3 _191 = _179.xxx * _26.xyz;
    _26 = float4(_191.x, _191.y, _191.z, _26.w);
    _179 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _203 = 1.0000000116860974230803549289703e-07f < _179;
    if (_203)
    {
        float3 _216 = (_26.xyz * 0.0500000007450580596923828125f.xxx) + _115;
        _68 = float4(_216.x, _216.y, _216.z, _68.w);
        float3 _225 = _68.xyz + (-_GlobalVolumeMin);
        _68 = float4(_225.x, _225.y, _225.z, _68.w);
        float3 _232 = _68.xyz * _GlobalVolumeInvSize;
        _68 = float4(_232.x, _232.y, _232.z, _68.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _68.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _68.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _68.xyz, 0.0f);
    }
    else
    {
        _258 = float4(unity_SHAr.wz.x, _258.y, _258.z, unity_SHAr.wz.y);
        _258.y = unity_SHAg.w;
        _258.z = unity_SHAb.w;
        vs_TEXCOORD3 = _258;
        _258.x = unity_SHAr.x;
        _258 = float4(_258.x, unity_SHAg.xz.x, _258.z, unity_SHAg.xz.y);
        _258.z = unity_SHAb.x;
        vs_TEXCOORD4 = _258;
        _258.x = unity_SHAr.y;
        _258.y = unity_SHAg.y;
        _258 = float4(_258.x, _258.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _258;
    }
    vs_TEXCOORD1 = _115;
    vs_TEXCOORD2 = _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _153 = stage_input._153;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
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
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _177;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _329;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _177 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _139;
static float _202;
static bool _229;
static float4 _283;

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
    _34.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _34.x = sqrt(_34.x);
    vs_TEXCOORD0 = _34.xxx * _36.xyz;
    _34.x = dot(_177, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _34.y = dot(_177, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _34.z = dot(_177, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _202 = dot(_34.xyz, _34.xyz);
    _202 = rsqrt(_202);
    float3 _214 = _202.xxx * _34.xyz;
    _34 = float4(_214.x, _214.y, _214.z, _34.w);
    _202 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _229 = 1.0000000116860974230803549289703e-07f < _202;
    if (_229)
    {
        float3 _242 = (_34.xyz * 0.0500000007450580596923828125f.xxx) + _139;
        _74 = float4(_242.x, _242.y, _242.z, _74.w);
        float3 _250 = _74.xyz + (-_GlobalVolumeMin);
        _74 = float4(_250.x, _250.y, _250.z, _74.w);
        float3 _257 = _74.xyz * _GlobalVolumeInvSize;
        _74 = float4(_257.x, _257.y, _257.z, _74.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _74.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _74.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _74.xyz, 0.0f);
    }
    else
    {
        _283 = float4(unity_SHAr.wz.x, _283.y, _283.z, unity_SHAr.wz.y);
        _283.y = unity_SHAg.w;
        _283.z = unity_SHAb.w;
        vs_TEXCOORD3 = _283;
        _283.x = unity_SHAr.x;
        _283 = float4(_283.x, unity_SHAg.xz.x, _283.z, unity_SHAg.xz.y);
        _283.z = unity_SHAb.x;
        vs_TEXCOORD4 = _283;
        _283.x = unity_SHAr.y;
        _283.y = unity_SHAg.y;
        _283 = float4(_283.x, _283.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _283;
    }
    vs_TEXCOORD1 = _139;
    vs_TEXCOORD2 = _34.xyz;
    _329 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _177 = stage_input._177;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD6 = _329;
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
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _11;
static float3 vs_TEXCOORD0;
static float3 _110;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _110 : NORMAL;
};

static float4 _9;
static float4 _46;
static float4 _52;
static float _92;
static bool _156;
static float3 _164;
static float4 _204;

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
    _92 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _92 = sqrt(_92);
    vs_TEXCOORD0 = _92.xxx * _11.xyz;
    _52.x = dot(_110, transpose(unity_WorldToObject)[0].xyz);
    _52.y = dot(_110, transpose(unity_WorldToObject)[1].xyz);
    _52.z = dot(_110, transpose(unity_WorldToObject)[2].xyz);
    _92 = dot(_52.xyz, _52.xyz);
    _92 = rsqrt(_92);
    float3 _144 = _92.xxx * _52.xyz;
    _52 = float4(_144.x, _144.y, _144.z, _52.w);
    _92 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _156 = 1.0000000116860974230803549289703e-07f < _92;
    if (_156)
    {
        _164 = (_52.xyz * 0.0500000007450580596923828125f.xxx) + _9.xyz;
        _164 += (-_GlobalVolumeMin);
        _164 *= _GlobalVolumeInvSize;
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _164, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _164, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _164, 0.0f);
    }
    else
    {
        _204 = float4(unity_SHAr.wz.x, _204.y, _204.z, unity_SHAr.wz.y);
        _204.y = unity_SHAg.w;
        _204.z = unity_SHAb.w;
        vs_TEXCOORD3 = _204;
        _204.x = unity_SHAr.x;
        _204 = float4(_204.x, unity_SHAg.xz.x, _204.z, unity_SHAg.xz.y);
        _204.z = unity_SHAb.x;
        vs_TEXCOORD4 = _204;
        _204.x = unity_SHAr.y;
        _204.y = unity_SHAg.y;
        _204 = float4(_204.x, _204.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _204;
    }
    _92 = _46.z / _ProjectionParams.y;
    _92 = (-_92) + 1.0f;
    _92 *= _ProjectionParams.z;
    _92 = max(_92, 0.0f);
    _92 *= unity_FogParams.x;
    _92 *= (-_92);
    vs_TEXCOORD6 = exp2(_92);
    gl_Position = _46;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _52.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _110 = stage_input._110;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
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
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _138;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _320;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _138 : NORMAL;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _58;
static float4 _98;
static float _120;
static bool _183;
static float4 _240;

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
    _120 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _120 = sqrt(_120);
    vs_TEXCOORD0 = _120.xxx * _21.xyz;
    _52.x = dot(_138, transpose(unity_WorldToObject)[0].xyz);
    _52.y = dot(_138, transpose(unity_WorldToObject)[1].xyz);
    _52.z = dot(_138, transpose(unity_WorldToObject)[2].xyz);
    _120 = dot(_52.xyz, _52.xyz);
    _120 = rsqrt(_120);
    float3 _171 = _120.xxx * _52.xyz;
    _52 = float4(_171.x, _171.y, _171.z, _52.w);
    _120 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _183 = 1.0000000116860974230803549289703e-07f < _120;
    if (_183)
    {
        float3 _197 = (_52.xyz * 0.0500000007450580596923828125f.xxx) + _19.xyz;
        _58 = float4(_197.x, _197.y, _197.z, _58.w);
        float3 _206 = _58.xyz + (-_GlobalVolumeMin);
        _58 = float4(_206.x, _206.y, _206.z, _58.w);
        float3 _213 = _58.xyz * _GlobalVolumeInvSize;
        _58 = float4(_213.x, _213.y, _213.z, _58.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _58.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _58.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _58.xyz, 0.0f);
    }
    else
    {
        _240 = float4(unity_SHAr.wz.x, _240.y, _240.z, unity_SHAr.wz.y);
        _240.y = unity_SHAg.w;
        _240.z = unity_SHAb.w;
        vs_TEXCOORD3 = _240;
        _240.x = unity_SHAr.x;
        _240 = float4(_240.x, unity_SHAg.xz.x, _240.z, unity_SHAg.xz.y);
        _240.z = unity_SHAb.x;
        vs_TEXCOORD4 = _240;
        _240.x = unity_SHAr.y;
        _240.y = unity_SHAg.y;
        _240 = float4(_240.x, _240.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _240;
    }
    _120 = _98.z / _ProjectionParams.y;
    _120 = (-_120) + 1.0f;
    _120 *= _ProjectionParams.z;
    _120 = max(_120, 0.0f);
    _120 *= unity_FogParams.x;
    _120 *= (-_120);
    vs_TEXCOORD6 = exp2(_120);
    gl_Position = _98;
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _52.xyz;
    _320 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _138 = stage_input._138;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD7 = _320;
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
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _147;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _147 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _109;
static float _174;
static bool _198;
static float4 _254;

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
    _26.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _26.x = sqrt(_26.x);
    vs_TEXCOORD0 = _26.xxx * _28.xyz;
    _26.x = dot(_147, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_147, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_147, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _174 = dot(_26.xyz, _26.xyz);
    _174 = rsqrt(_174);
    float3 _186 = _174.xxx * _26.xyz;
    _26 = float4(_186.x, _186.y, _186.z, _26.w);
    _174 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _198 = 1.0000000116860974230803549289703e-07f < _174;
    if (_198)
    {
        float3 _211 = (_26.xyz * 0.0500000007450580596923828125f.xxx) + _109;
        _75 = float4(_211.x, _211.y, _211.z, _75.w);
        float3 _220 = _75.xyz + (-_GlobalVolumeMin);
        _75 = float4(_220.x, _220.y, _220.z, _75.w);
        float3 _227 = _75.xyz * _GlobalVolumeInvSize;
        _75 = float4(_227.x, _227.y, _227.z, _75.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _75.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _75.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _75.xyz, 0.0f);
    }
    else
    {
        _254 = float4(unity_SHAr.wz.x, _254.y, _254.z, unity_SHAr.wz.y);
        _254.y = unity_SHAg.w;
        _254.z = unity_SHAb.w;
        vs_TEXCOORD3 = _254;
        _254.x = unity_SHAr.x;
        _254 = float4(_254.x, unity_SHAg.xz.x, _254.z, unity_SHAg.xz.y);
        _254.z = unity_SHAb.x;
        vs_TEXCOORD4 = _254;
        _254.x = unity_SHAr.y;
        _254.y = unity_SHAg.y;
        _254 = float4(_254.x, _254.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _254;
    }
    _174 = _68.z / _ProjectionParams.y;
    _174 = (-_174) + 1.0f;
    _174 *= _ProjectionParams.z;
    _174 = max(_174, 0.0f);
    _174 *= unity_FogParams.x;
    _174 *= (-_174);
    vs_TEXCOORD6 = exp2(_174);
    gl_Position = _68;
    vs_TEXCOORD1 = _109;
    vs_TEXCOORD2 = _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _147 = stage_input._147;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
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
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _170;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _358;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _170 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _132;
static float _196;
static bool _223;
static float4 _279;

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
    _34.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _34.x = sqrt(_34.x);
    vs_TEXCOORD0 = _34.xxx * _36.xyz;
    _34.x = dot(_170, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _34.y = dot(_170, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _34.z = dot(_170, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _196 = dot(_34.xyz, _34.xyz);
    _196 = rsqrt(_196);
    float3 _208 = _196.xxx * _34.xyz;
    _34 = float4(_208.x, _208.y, _208.z, _34.w);
    _196 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _223 = 1.0000000116860974230803549289703e-07f < _196;
    if (_223)
    {
        float3 _236 = (_34.xyz * 0.0500000007450580596923828125f.xxx) + _132;
        _81 = float4(_236.x, _236.y, _236.z, _81.w);
        float3 _245 = _81.xyz + (-_GlobalVolumeMin);
        _81 = float4(_245.x, _245.y, _245.z, _81.w);
        float3 _252 = _81.xyz * _GlobalVolumeInvSize;
        _81 = float4(_252.x, _252.y, _252.z, _81.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _81.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _81.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _81.xyz, 0.0f);
    }
    else
    {
        _279 = float4(unity_SHAr.wz.x, _279.y, _279.z, unity_SHAr.wz.y);
        _279.y = unity_SHAg.w;
        _279.z = unity_SHAb.w;
        vs_TEXCOORD3 = _279;
        _279.x = unity_SHAr.x;
        _279 = float4(_279.x, unity_SHAg.xz.x, _279.z, unity_SHAg.xz.y);
        _279.z = unity_SHAb.x;
        vs_TEXCOORD4 = _279;
        _279.x = unity_SHAr.y;
        _279.y = unity_SHAg.y;
        _279 = float4(_279.x, _279.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _279;
    }
    _196 = _74.z / _ProjectionParams.y;
    _196 = (-_196) + 1.0f;
    _196 *= _ProjectionParams.z;
    _196 = max(_196, 0.0f);
    _196 *= unity_FogParams.x;
    _196 *= (-_196);
    vs_TEXCOORD6 = exp2(_196);
    gl_Position = _74;
    vs_TEXCOORD1 = _132;
    vs_TEXCOORD2 = _34.xyz;
    _358 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _170 = stage_input._170;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD7 = _358;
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
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _116;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _116 : NORMAL;
};

static float4 _9;
static float4 _46;
static float4 _51;
static float _98;
static bool _161;
static float3 _195;
static float3 _206;
static float4 _290;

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
    _98 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _98 = sqrt(_98);
    vs_TEXCOORD0 = _98.xxx * _11.xyz;
    _46.x = dot(_116, transpose(unity_WorldToObject)[0].xyz);
    _46.y = dot(_116, transpose(unity_WorldToObject)[1].xyz);
    _46.z = dot(_116, transpose(unity_WorldToObject)[2].xyz);
    _98 = dot(_46.xyz, _46.xyz);
    _98 = rsqrt(_98);
    float3 _149 = _98.xxx * _46.xyz;
    _46 = float4(_149.x, _149.y, _149.z, _46.w);
    _98 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _161 = 1.0000000116860974230803549289703e-07f < _98;
    if (_161)
    {
        float3 _175 = (_46.xyz * 0.0500000007450580596923828125f.xxx) + _9.xyz;
        _51 = float4(_175.x, _175.y, _175.z, _51.w);
        float3 _184 = _51.xyz + (-_GlobalVolumeMin);
        _51 = float4(_184.x, _184.y, _184.z, _51.w);
        float3 _191 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_191.x, _191.y, _191.z, _51.w);
        _195 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f).xyz;
        _206 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f).xyz;
        _206 = (_206 * 2.0f.xxx) + (-1.0f).xxx;
        _206 = _195 * _206;
        float3 _226 = _206 + _206;
        vs_TEXCOORD4 = float4(_226.x, _226.y, _226.z, vs_TEXCOORD4.w);
        _206 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f).xyz;
        _206 = (_206 * 2.0f.xxx) + (-1.0f).xxx;
        _206 = _195 * _206;
        float3 _244 = _206 + _206;
        vs_TEXCOORD5 = float4(_244.x, _244.y, _244.z, vs_TEXCOORD5.w);
        float3 _252 = _Volume3.SampleLevel(sampler_Volume3, _51.xyz, 0.0f).xyz;
        _51 = float4(_252.x, _252.y, _252.z, _51.w);
        float3 _258 = (_51.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _51 = float4(_258.x, _258.y, _258.z, _51.w);
        float3 _264 = _195 * _51.xyz;
        _51 = float4(_264.x, _264.y, _264.z, _51.w);
        float3 _271 = _51.xyz + _51.xyz;
        _51 = float4(_271.x, _271.y, _271.z, _51.w);
        vs_TEXCOORD3 = float4(_195.x, _195.y, _195.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _51.x;
        vs_TEXCOORD4.w = _51.y;
        vs_TEXCOORD5.w = _51.z;
    }
    else
    {
        _290 = float4(unity_SHAr.wz.x, _290.y, _290.z, unity_SHAr.wz.y);
        _290.y = unity_SHAg.w;
        _290.z = unity_SHAb.w;
        vs_TEXCOORD3 = _290;
        _290.x = unity_SHAr.x;
        _290 = float4(_290.x, unity_SHAg.xz.x, _290.z, unity_SHAg.xz.y);
        _290.z = unity_SHAb.x;
        vs_TEXCOORD4 = _290;
        _290.x = unity_SHAr.y;
        _290.y = unity_SHAg.y;
        _290 = float4(_290.x, _290.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _290;
    }
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _46.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _116 = stage_input._116;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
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
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _143;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _364;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _143 : NORMAL;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _57;
static float3 _114;
static float _125;
static bool _187;
static float3 _231;
static float4 _319;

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
    _125 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _125 = sqrt(_125);
    vs_TEXCOORD0 = _125.xxx * _21.xyz;
    _19.x = dot(_143, transpose(unity_WorldToObject)[0].xyz);
    _19.y = dot(_143, transpose(unity_WorldToObject)[1].xyz);
    _19.z = dot(_143, transpose(unity_WorldToObject)[2].xyz);
    _125 = dot(_19.xyz, _19.xyz);
    _125 = rsqrt(_125);
    float3 _175 = _125.xxx * _19.xyz;
    _19 = float4(_175.x, _175.y, _175.z, _19.w);
    _125 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _187 = 1.0000000116860974230803549289703e-07f < _125;
    if (_187)
    {
        float3 _200 = (_19.xyz * 0.0500000007450580596923828125f.xxx) + _114;
        _52 = float4(_200.x, _200.y, _200.z, _52.w);
        float3 _209 = _52.xyz + (-_GlobalVolumeMin);
        _52 = float4(_209.x, _209.y, _209.z, _52.w);
        float3 _216 = _52.xyz * _GlobalVolumeInvSize;
        _52 = float4(_216.x, _216.y, _216.z, _52.w);
        float3 _228 = _Volume0.SampleLevel(sampler_Volume0, _52.xyz, 0.0f).xyz;
        _57 = float4(_228.x, _228.y, _228.z, _57.w);
        _231 = _Volume1.SampleLevel(sampler_Volume1, _52.xyz, 0.0f).xyz;
        _231 = (_231 * 2.0f.xxx) + (-1.0f).xxx;
        _231 = _57.xyz * _231;
        float3 _252 = _231 + _231;
        vs_TEXCOORD4 = float4(_252.x, _252.y, _252.z, vs_TEXCOORD4.w);
        _231 = _Volume2.SampleLevel(sampler_Volume2, _52.xyz, 0.0f).xyz;
        _231 = (_231 * 2.0f.xxx) + (-1.0f).xxx;
        _231 = _57.xyz * _231;
        float3 _271 = _231 + _231;
        vs_TEXCOORD5 = float4(_271.x, _271.y, _271.z, vs_TEXCOORD5.w);
        float3 _279 = _Volume3.SampleLevel(sampler_Volume3, _52.xyz, 0.0f).xyz;
        _52 = float4(_279.x, _279.y, _279.z, _52.w);
        float3 _285 = (_52.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _52 = float4(_285.x, _285.y, _285.z, _52.w);
        float3 _292 = _57.xyz * _52.xyz;
        _52 = float4(_292.x, _292.y, _292.z, _52.w);
        float3 _299 = _52.xyz + _52.xyz;
        _52 = float4(_299.x, _299.y, _299.z, _52.w);
        vs_TEXCOORD3 = float4(_57.xyz.x, _57.xyz.y, _57.xyz.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _52.x;
        vs_TEXCOORD4.w = _52.y;
        vs_TEXCOORD5.w = _52.z;
    }
    else
    {
        _319 = float4(unity_SHAr.wz.x, _319.y, _319.z, unity_SHAr.wz.y);
        _319.y = unity_SHAg.w;
        _319.z = unity_SHAb.w;
        vs_TEXCOORD3 = _319;
        _319.x = unity_SHAr.x;
        _319 = float4(_319.x, unity_SHAg.xz.x, _319.z, unity_SHAg.xz.y);
        _319.z = unity_SHAb.x;
        vs_TEXCOORD4 = _319;
        _319.x = unity_SHAr.y;
        _319.y = unity_SHAg.y;
        _319 = float4(_319.x, _319.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _319;
    }
    vs_TEXCOORD1 = _114;
    vs_TEXCOORD2 = _19.xyz;
    _364 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _143 = stage_input._143;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD6 = _364;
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
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _153;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _153 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _115;
static float _179;
static bool _203;
static float3 _247;
static float4 _335;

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
    _115 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _26.x = sqrt(_26.x);
    vs_TEXCOORD0 = _26.xxx * _28.xyz;
    _26.x = dot(_153, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_153, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_153, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _179 = dot(_26.xyz, _26.xyz);
    _179 = rsqrt(_179);
    float3 _191 = _179.xxx * _26.xyz;
    _26 = float4(_191.x, _191.y, _191.z, _26.w);
    _179 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _203 = 1.0000000116860974230803549289703e-07f < _179;
    if (_203)
    {
        float3 _216 = (_26.xyz * 0.0500000007450580596923828125f.xxx) + _115;
        _68 = float4(_216.x, _216.y, _216.z, _68.w);
        float3 _225 = _68.xyz + (-_GlobalVolumeMin);
        _68 = float4(_225.x, _225.y, _225.z, _68.w);
        float3 _232 = _68.xyz * _GlobalVolumeInvSize;
        _68 = float4(_232.x, _232.y, _232.z, _68.w);
        float3 _244 = _Volume0.SampleLevel(sampler_Volume0, _68.xyz, 0.0f).xyz;
        _75 = float4(_244.x, _244.y, _244.z, _75.w);
        _247 = _Volume1.SampleLevel(sampler_Volume1, _68.xyz, 0.0f).xyz;
        _247 = (_247 * 2.0f.xxx) + (-1.0f).xxx;
        _247 = _75.xyz * _247;
        float3 _268 = _247 + _247;
        vs_TEXCOORD4 = float4(_268.x, _268.y, _268.z, vs_TEXCOORD4.w);
        _247 = _Volume2.SampleLevel(sampler_Volume2, _68.xyz, 0.0f).xyz;
        _247 = (_247 * 2.0f.xxx) + (-1.0f).xxx;
        _247 = _75.xyz * _247;
        float3 _287 = _247 + _247;
        vs_TEXCOORD5 = float4(_287.x, _287.y, _287.z, vs_TEXCOORD5.w);
        float3 _295 = _Volume3.SampleLevel(sampler_Volume3, _68.xyz, 0.0f).xyz;
        _68 = float4(_295.x, _295.y, _295.z, _68.w);
        float3 _301 = (_68.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _68 = float4(_301.x, _301.y, _301.z, _68.w);
        float3 _308 = _75.xyz * _68.xyz;
        _68 = float4(_308.x, _308.y, _308.z, _68.w);
        float3 _315 = _68.xyz + _68.xyz;
        _68 = float4(_315.x, _315.y, _315.z, _68.w);
        vs_TEXCOORD3 = float4(_75.xyz.x, _75.xyz.y, _75.xyz.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _68.x;
        vs_TEXCOORD4.w = _68.y;
        vs_TEXCOORD5.w = _68.z;
    }
    else
    {
        _335 = float4(unity_SHAr.wz.x, _335.y, _335.z, unity_SHAr.wz.y);
        _335.y = unity_SHAg.w;
        _335.z = unity_SHAb.w;
        vs_TEXCOORD3 = _335;
        _335.x = unity_SHAr.x;
        _335 = float4(_335.x, unity_SHAg.xz.x, _335.z, unity_SHAg.xz.y);
        _335.z = unity_SHAb.x;
        vs_TEXCOORD4 = _335;
        _335.x = unity_SHAr.y;
        _335.y = unity_SHAg.y;
        _335 = float4(_335.x, _335.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _335;
    }
    vs_TEXCOORD1 = _115;
    vs_TEXCOORD2 = _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _153 = stage_input._153;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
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
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _177;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _405;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _177 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _139;
static float _202;
static bool _229;
static float3 _272;
static float4 _360;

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
    _34.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _34.x = sqrt(_34.x);
    vs_TEXCOORD0 = _34.xxx * _36.xyz;
    _34.x = dot(_177, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _34.y = dot(_177, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _34.z = dot(_177, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _202 = dot(_34.xyz, _34.xyz);
    _202 = rsqrt(_202);
    float3 _214 = _202.xxx * _34.xyz;
    _34 = float4(_214.x, _214.y, _214.z, _34.w);
    _202 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _229 = 1.0000000116860974230803549289703e-07f < _202;
    if (_229)
    {
        float3 _242 = (_34.xyz * 0.0500000007450580596923828125f.xxx) + _139;
        _74 = float4(_242.x, _242.y, _242.z, _74.w);
        float3 _250 = _74.xyz + (-_GlobalVolumeMin);
        _74 = float4(_250.x, _250.y, _250.z, _74.w);
        float3 _257 = _74.xyz * _GlobalVolumeInvSize;
        _74 = float4(_257.x, _257.y, _257.z, _74.w);
        float3 _269 = _Volume0.SampleLevel(sampler_Volume0, _74.xyz, 0.0f).xyz;
        _81 = float4(_269.x, _269.y, _269.z, _81.w);
        _272 = _Volume1.SampleLevel(sampler_Volume1, _74.xyz, 0.0f).xyz;
        _272 = (_272 * 2.0f.xxx) + (-1.0f).xxx;
        _272 = _81.xyz * _272;
        float3 _293 = _272 + _272;
        vs_TEXCOORD4 = float4(_293.x, _293.y, _293.z, vs_TEXCOORD4.w);
        _272 = _Volume2.SampleLevel(sampler_Volume2, _74.xyz, 0.0f).xyz;
        _272 = (_272 * 2.0f.xxx) + (-1.0f).xxx;
        _272 = _81.xyz * _272;
        float3 _312 = _272 + _272;
        vs_TEXCOORD5 = float4(_312.x, _312.y, _312.z, vs_TEXCOORD5.w);
        float3 _320 = _Volume3.SampleLevel(sampler_Volume3, _74.xyz, 0.0f).xyz;
        _74 = float4(_320.x, _320.y, _320.z, _74.w);
        float3 _326 = (_74.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _74 = float4(_326.x, _326.y, _326.z, _74.w);
        float3 _333 = _81.xyz * _74.xyz;
        _74 = float4(_333.x, _333.y, _333.z, _74.w);
        float3 _340 = _74.xyz + _74.xyz;
        _74 = float4(_340.x, _340.y, _340.z, _74.w);
        vs_TEXCOORD3 = float4(_81.xyz.x, _81.xyz.y, _81.xyz.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _74.x;
        vs_TEXCOORD4.w = _74.y;
        vs_TEXCOORD5.w = _74.z;
    }
    else
    {
        _360 = float4(unity_SHAr.wz.x, _360.y, _360.z, unity_SHAr.wz.y);
        _360.y = unity_SHAg.w;
        _360.z = unity_SHAb.w;
        vs_TEXCOORD3 = _360;
        _360.x = unity_SHAr.x;
        _360 = float4(_360.x, unity_SHAg.xz.x, _360.z, unity_SHAg.xz.y);
        _360.z = unity_SHAb.x;
        vs_TEXCOORD4 = _360;
        _360.x = unity_SHAr.y;
        _360.y = unity_SHAg.y;
        _360 = float4(_360.x, _360.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _360;
    }
    vs_TEXCOORD1 = _139;
    vs_TEXCOORD2 = _34.xyz;
    _405 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _177 = stage_input._177;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD6 = _405;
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
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _110;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _110 : NORMAL;
};

static float4 _9;
static float4 _46;
static float4 _52;
static float _92;
static bool _156;
static float3 _164;
static float3 _183;
static float3 _193;
static float4 _263;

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
    _92 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _92 = sqrt(_92);
    vs_TEXCOORD0 = _92.xxx * _11.xyz;
    _52.x = dot(_110, transpose(unity_WorldToObject)[0].xyz);
    _52.y = dot(_110, transpose(unity_WorldToObject)[1].xyz);
    _52.z = dot(_110, transpose(unity_WorldToObject)[2].xyz);
    _92 = dot(_52.xyz, _52.xyz);
    _92 = rsqrt(_92);
    float3 _144 = _92.xxx * _52.xyz;
    _52 = float4(_144.x, _144.y, _144.z, _52.w);
    _92 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _156 = 1.0000000116860974230803549289703e-07f < _92;
    if (_156)
    {
        _164 = (_52.xyz * 0.0500000007450580596923828125f.xxx) + _9.xyz;
        _164 += (-_GlobalVolumeMin);
        _164 *= _GlobalVolumeInvSize;
        _183 = _Volume0.SampleLevel(sampler_Volume0, _164, 0.0f).xyz;
        _193 = _Volume1.SampleLevel(sampler_Volume1, _164, 0.0f).xyz;
        _193 = (_193 * 2.0f.xxx) + (-1.0f).xxx;
        _193 = _183 * _193;
        float3 _213 = _193 + _193;
        vs_TEXCOORD4 = float4(_213.x, _213.y, _213.z, vs_TEXCOORD4.w);
        _193 = _Volume2.SampleLevel(sampler_Volume2, _164, 0.0f).xyz;
        _193 = (_193 * 2.0f.xxx) + (-1.0f).xxx;
        _193 = _183 * _193;
        float3 _230 = _193 + _193;
        vs_TEXCOORD5 = float4(_230.x, _230.y, _230.z, vs_TEXCOORD5.w);
        _164 = _Volume3.SampleLevel(sampler_Volume3, _164, 0.0f).xyz;
        _164 = (_164 * 2.0f.xxx) + (-1.0f).xxx;
        _164 = _183 * _164;
        _164 += _164;
        vs_TEXCOORD3 = float4(_183.x, _183.y, _183.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _164.x;
        vs_TEXCOORD4.w = _164.y;
        vs_TEXCOORD5.w = _164.z;
    }
    else
    {
        _263 = float4(unity_SHAr.wz.x, _263.y, _263.z, unity_SHAr.wz.y);
        _263.y = unity_SHAg.w;
        _263.z = unity_SHAb.w;
        vs_TEXCOORD3 = _263;
        _263.x = unity_SHAr.x;
        _263 = float4(_263.x, unity_SHAg.xz.x, _263.z, unity_SHAg.xz.y);
        _263.z = unity_SHAb.x;
        vs_TEXCOORD4 = _263;
        _263.x = unity_SHAr.y;
        _263.y = unity_SHAg.y;
        _263 = float4(_263.x, _263.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _263;
    }
    _92 = _46.z / _ProjectionParams.y;
    _92 = (-_92) + 1.0f;
    _92 *= _ProjectionParams.z;
    _92 = max(_92, 0.0f);
    _92 *= unity_FogParams.x;
    _92 *= (-_92);
    vs_TEXCOORD6 = exp2(_92);
    gl_Position = _46;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _52.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _110 = stage_input._110;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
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
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _138;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _391;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _138 : NORMAL;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _58;
static float4 _98;
static float _120;
static bool _183;
static float3 _217;
static float3 _228;
static float4 _313;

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
    _120 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _120 = sqrt(_120);
    vs_TEXCOORD0 = _120.xxx * _21.xyz;
    _52.x = dot(_138, transpose(unity_WorldToObject)[0].xyz);
    _52.y = dot(_138, transpose(unity_WorldToObject)[1].xyz);
    _52.z = dot(_138, transpose(unity_WorldToObject)[2].xyz);
    _120 = dot(_52.xyz, _52.xyz);
    _120 = rsqrt(_120);
    float3 _171 = _120.xxx * _52.xyz;
    _52 = float4(_171.x, _171.y, _171.z, _52.w);
    _120 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _183 = 1.0000000116860974230803549289703e-07f < _120;
    if (_183)
    {
        float3 _197 = (_52.xyz * 0.0500000007450580596923828125f.xxx) + _19.xyz;
        _58 = float4(_197.x, _197.y, _197.z, _58.w);
        float3 _206 = _58.xyz + (-_GlobalVolumeMin);
        _58 = float4(_206.x, _206.y, _206.z, _58.w);
        float3 _213 = _58.xyz * _GlobalVolumeInvSize;
        _58 = float4(_213.x, _213.y, _213.z, _58.w);
        _217 = _Volume0.SampleLevel(sampler_Volume0, _58.xyz, 0.0f).xyz;
        _228 = _Volume1.SampleLevel(sampler_Volume1, _58.xyz, 0.0f).xyz;
        _228 = (_228 * 2.0f.xxx) + (-1.0f).xxx;
        _228 = _217 * _228;
        float3 _249 = _228 + _228;
        vs_TEXCOORD4 = float4(_249.x, _249.y, _249.z, vs_TEXCOORD4.w);
        _228 = _Volume2.SampleLevel(sampler_Volume2, _58.xyz, 0.0f).xyz;
        _228 = (_228 * 2.0f.xxx) + (-1.0f).xxx;
        _228 = _217 * _228;
        float3 _267 = _228 + _228;
        vs_TEXCOORD5 = float4(_267.x, _267.y, _267.z, vs_TEXCOORD5.w);
        float3 _275 = _Volume3.SampleLevel(sampler_Volume3, _58.xyz, 0.0f).xyz;
        _58 = float4(_275.x, _275.y, _275.z, _58.w);
        float3 _281 = (_58.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _58 = float4(_281.x, _281.y, _281.z, _58.w);
        float3 _287 = _217 * _58.xyz;
        _58 = float4(_287.x, _287.y, _287.z, _58.w);
        float3 _294 = _58.xyz + _58.xyz;
        _58 = float4(_294.x, _294.y, _294.z, _58.w);
        vs_TEXCOORD3 = float4(_217.x, _217.y, _217.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _58.x;
        vs_TEXCOORD4.w = _58.y;
        vs_TEXCOORD5.w = _58.z;
    }
    else
    {
        _313 = float4(unity_SHAr.wz.x, _313.y, _313.z, unity_SHAr.wz.y);
        _313.y = unity_SHAg.w;
        _313.z = unity_SHAb.w;
        vs_TEXCOORD3 = _313;
        _313.x = unity_SHAr.x;
        _313 = float4(_313.x, unity_SHAg.xz.x, _313.z, unity_SHAg.xz.y);
        _313.z = unity_SHAb.x;
        vs_TEXCOORD4 = _313;
        _313.x = unity_SHAr.y;
        _313.y = unity_SHAg.y;
        _313 = float4(_313.x, _313.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _313;
    }
    _120 = _98.z / _ProjectionParams.y;
    _120 = (-_120) + 1.0f;
    _120 *= _ProjectionParams.z;
    _120 = max(_120, 0.0f);
    _120 *= unity_FogParams.x;
    _120 *= (-_120);
    vs_TEXCOORD6 = exp2(_120);
    gl_Position = _98;
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _52.xyz;
    _391 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _138 = stage_input._138;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD7 = _391;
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
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _147;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _147 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _109;
static float _174;
static bool _198;
static float3 _230;
static float3 _241;
static float4 _326;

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
    _26.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _26.x = sqrt(_26.x);
    vs_TEXCOORD0 = _26.xxx * _28.xyz;
    _26.x = dot(_147, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_147, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_147, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _174 = dot(_26.xyz, _26.xyz);
    _174 = rsqrt(_174);
    float3 _186 = _174.xxx * _26.xyz;
    _26 = float4(_186.x, _186.y, _186.z, _26.w);
    _174 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _198 = 1.0000000116860974230803549289703e-07f < _174;
    if (_198)
    {
        float3 _211 = (_26.xyz * 0.0500000007450580596923828125f.xxx) + _109;
        _75 = float4(_211.x, _211.y, _211.z, _75.w);
        float3 _220 = _75.xyz + (-_GlobalVolumeMin);
        _75 = float4(_220.x, _220.y, _220.z, _75.w);
        float3 _227 = _75.xyz * _GlobalVolumeInvSize;
        _75 = float4(_227.x, _227.y, _227.z, _75.w);
        _230 = _Volume0.SampleLevel(sampler_Volume0, _75.xyz, 0.0f).xyz;
        _241 = _Volume1.SampleLevel(sampler_Volume1, _75.xyz, 0.0f).xyz;
        _241 = (_241 * 2.0f.xxx) + (-1.0f).xxx;
        _241 = _230 * _241;
        float3 _262 = _241 + _241;
        vs_TEXCOORD4 = float4(_262.x, _262.y, _262.z, vs_TEXCOORD4.w);
        _241 = _Volume2.SampleLevel(sampler_Volume2, _75.xyz, 0.0f).xyz;
        _241 = (_241 * 2.0f.xxx) + (-1.0f).xxx;
        _241 = _230 * _241;
        float3 _280 = _241 + _241;
        vs_TEXCOORD5 = float4(_280.x, _280.y, _280.z, vs_TEXCOORD5.w);
        float3 _288 = _Volume3.SampleLevel(sampler_Volume3, _75.xyz, 0.0f).xyz;
        _75 = float4(_288.x, _288.y, _288.z, _75.w);
        float3 _294 = (_75.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _75 = float4(_294.x, _294.y, _294.z, _75.w);
        float3 _300 = _230 * _75.xyz;
        _75 = float4(_300.x, _300.y, _300.z, _75.w);
        float3 _307 = _75.xyz + _75.xyz;
        _75 = float4(_307.x, _307.y, _307.z, _75.w);
        vs_TEXCOORD3 = float4(_230.x, _230.y, _230.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _75.x;
        vs_TEXCOORD4.w = _75.y;
        vs_TEXCOORD5.w = _75.z;
    }
    else
    {
        _326 = float4(unity_SHAr.wz.x, _326.y, _326.z, unity_SHAr.wz.y);
        _326.y = unity_SHAg.w;
        _326.z = unity_SHAb.w;
        vs_TEXCOORD3 = _326;
        _326.x = unity_SHAr.x;
        _326 = float4(_326.x, unity_SHAg.xz.x, _326.z, unity_SHAg.xz.y);
        _326.z = unity_SHAb.x;
        vs_TEXCOORD4 = _326;
        _326.x = unity_SHAr.y;
        _326.y = unity_SHAg.y;
        _326 = float4(_326.x, _326.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _326;
    }
    _174 = _68.z / _ProjectionParams.y;
    _174 = (-_174) + 1.0f;
    _174 *= _ProjectionParams.z;
    _174 = max(_174, 0.0f);
    _174 *= unity_FogParams.x;
    _174 *= (-_174);
    vs_TEXCOORD6 = exp2(_174);
    gl_Position = _68;
    vs_TEXCOORD1 = _109;
    vs_TEXCOORD2 = _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _147 = stage_input._147;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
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
    float4 unity_FogParams;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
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
static float3 vs_TEXCOORD0;
static float3 _170;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _428;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _170 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _132;
static float _196;
static bool _223;
static float3 _255;
static float3 _266;
static float4 _351;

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
    _34.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _34.x = sqrt(_34.x);
    vs_TEXCOORD0 = _34.xxx * _36.xyz;
    _34.x = dot(_170, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _34.y = dot(_170, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _34.z = dot(_170, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _196 = dot(_34.xyz, _34.xyz);
    _196 = rsqrt(_196);
    float3 _208 = _196.xxx * _34.xyz;
    _34 = float4(_208.x, _208.y, _208.z, _34.w);
    _196 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _223 = 1.0000000116860974230803549289703e-07f < _196;
    if (_223)
    {
        float3 _236 = (_34.xyz * 0.0500000007450580596923828125f.xxx) + _132;
        _81 = float4(_236.x, _236.y, _236.z, _81.w);
        float3 _245 = _81.xyz + (-_GlobalVolumeMin);
        _81 = float4(_245.x, _245.y, _245.z, _81.w);
        float3 _252 = _81.xyz * _GlobalVolumeInvSize;
        _81 = float4(_252.x, _252.y, _252.z, _81.w);
        _255 = _Volume0.SampleLevel(sampler_Volume0, _81.xyz, 0.0f).xyz;
        _266 = _Volume1.SampleLevel(sampler_Volume1, _81.xyz, 0.0f).xyz;
        _266 = (_266 * 2.0f.xxx) + (-1.0f).xxx;
        _266 = _255 * _266;
        float3 _287 = _266 + _266;
        vs_TEXCOORD4 = float4(_287.x, _287.y, _287.z, vs_TEXCOORD4.w);
        _266 = _Volume2.SampleLevel(sampler_Volume2, _81.xyz, 0.0f).xyz;
        _266 = (_266 * 2.0f.xxx) + (-1.0f).xxx;
        _266 = _255 * _266;
        float3 _305 = _266 + _266;
        vs_TEXCOORD5 = float4(_305.x, _305.y, _305.z, vs_TEXCOORD5.w);
        float3 _313 = _Volume3.SampleLevel(sampler_Volume3, _81.xyz, 0.0f).xyz;
        _81 = float4(_313.x, _313.y, _313.z, _81.w);
        float3 _319 = (_81.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _81 = float4(_319.x, _319.y, _319.z, _81.w);
        float3 _325 = _255 * _81.xyz;
        _81 = float4(_325.x, _325.y, _325.z, _81.w);
        float3 _332 = _81.xyz + _81.xyz;
        _81 = float4(_332.x, _332.y, _332.z, _81.w);
        vs_TEXCOORD3 = float4(_255.x, _255.y, _255.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _81.x;
        vs_TEXCOORD4.w = _81.y;
        vs_TEXCOORD5.w = _81.z;
    }
    else
    {
        _351 = float4(unity_SHAr.wz.x, _351.y, _351.z, unity_SHAr.wz.y);
        _351.y = unity_SHAg.w;
        _351.z = unity_SHAb.w;
        vs_TEXCOORD3 = _351;
        _351.x = unity_SHAr.x;
        _351 = float4(_351.x, unity_SHAg.xz.x, _351.z, unity_SHAg.xz.y);
        _351.z = unity_SHAb.x;
        vs_TEXCOORD4 = _351;
        _351.x = unity_SHAr.y;
        _351.y = unity_SHAg.y;
        _351 = float4(_351.x, _351.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _351;
    }
    _196 = _74.z / _ProjectionParams.y;
    _196 = (-_196) + 1.0f;
    _196 *= _ProjectionParams.z;
    _196 = max(_196, 0.0f);
    _196 *= unity_FogParams.x;
    _196 *= (-_196);
    vs_TEXCOORD6 = exp2(_196);
    gl_Position = _74;
    vs_TEXCOORD1 = _132;
    vs_TEXCOORD2 = _34.xyz;
    _428 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _170 = stage_input._170;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD7 = _428;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;
float _Glow;
float _Opacity;
float _Soften;
float4 _HealColor;
float4 _RegrowA;
float4 _RegrowM;
float4 _RegrowB;
float _RegrowHeal;
float _RegrowDense;

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1480;

struct SPIRV_Cross_Output
{
    float4 _1480 : SV_Target0;
};

static float4 _9;
static float4 _27;
static float _48;
static float2 _61;
static float4 _115;
static float _126;
static float3 _147;
static bool _169;
static float2 _196;
static float _207;
static bool _213;
static bool _227;
static float2 _335;
static float2 _345;
static float3 _470;
static float3 _479;
static float3 _491;
static float _498;
static float3 _504;
static float3 _509;
static float3 _535;
static float _565;
static float _576;
static float _603;
static float _610;
static float _616;
static float3 _648;
static float3 _664;
static float4 _669;
static float3 _683;
static float3 _721;
static float _1088;

void frag_inner()
{
    float3 _24 = vs_TEXCOORD1 + (-_RegrowM.xyz);
    _9 = float4(_24.x, _24.y, _24.z, _9.w);
    float3 _36 = (-_RegrowM.xyz) + _RegrowB.xyz;
    _27 = float4(_36.x, _36.y, _36.z, _27.w);
    _9.x = dot(_9.xyz, _27.xyz);
    _48 = dot(_27.xyz, _27.xyz);
    _48 = sqrt(_48);
    _48 = max(_48, 9.9999997473787516355514526367188e-05f);
    _61.x = _48 * _48;
    _9.x /= _61.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    float3 _86 = (_27.xyz * _9.xxx) + _RegrowM.xyz;
    _27 = float4(_86.x, _86.y, _86.z, _27.w);
    float3 _93 = (-_27.xyz) + vs_TEXCOORD1;
    _27 = float4(_93.x, _93.y, _93.z, _27.w);
    _61.x = dot(_27.xyz, _27.xyz);
    _61.x = sqrt(_61.x);
    float3 _112 = vs_TEXCOORD1 + (-_RegrowA.xyz);
    _27 = float4(_112.x, _112.y, _112.z, _27.w);
    float3 _123 = (-_RegrowA.xyz) + _RegrowM.xyz;
    _115 = float4(_123.x, _123.y, _123.z, _115.w);
    _126 = dot(_27.xyz, _115.xyz);
    _27.x = dot(_115.xyz, _115.xyz);
    _27.x = sqrt(_27.x);
    _27.x = max(_27.x, 9.9999997473787516355514526367188e-05f);
    _147.x = _27.x * _27.x;
    _126 /= _147.x;
    _147.x = _126;
    _147.x = clamp(_147.x, 0.0f, 1.0f);
    _126 += 0.02999999932944774627685546875f;
    _169 = _126 < 0.0f;
    float3 _180 = (_115.xyz * _147.xxx) + _RegrowA.xyz;
    _115 = float4(_180.x, _180.y, _180.z, _115.w);
    _147.x = _27.x * _147.x;
    float3 _193 = (-_115.xyz) + vs_TEXCOORD1;
    _115 = float4(_193.x, _193.y, _193.z, _115.w);
    _196.x = dot(_115.xyz, _115.xyz);
    _196.x = sqrt(_196.x);
    _207 = min(_61.x, _196.x);
    _213 = _61.x >= _196.x;
    _196.x = (-_207) + _RegrowB.w;
    _227 = _196.x < 0.0f;
    if ((int(_227) * (-1)) != 0)
    {
        discard;
    }
    _169 = _169 && _213;
    if ((int(_169) * (-1)) != 0)
    {
        discard;
    }
    _9.x = (_9.x * _48) + _27.x;
    _48 += _27.x;
    float _265;
    if (_213)
    {
        _265 = _147.x;
    }
    else
    {
        _265 = _9.x;
    }
    _9.x = _265;
    _9.x /= _48;
    _48 = (_RegrowHeal * 1.400000095367431640625f) + (-0.20000000298023223876953125f);
    _48 = (-_48) + _9.x;
    _9.x *= 22.0f;
    _9.x = (_Time.y * 7.0f) + (-_9.x);
    _9.x = sin(_9.x);
    _9.x = (_9.x * 0.449999988079071044921875f) + 0.550000011920928955078125f;
    _27 = (vs_TEXCOORD0.zzxx * float4(0.430000007152557373046875f, 0.709999978542327880859375f, 0.310000002384185791015625f, 0.569999992847442626953125f)) + vs_TEXCOORD0.xyzy;
    _27 *= float4(0.300000011920928955078125f, 0.300000011920928955078125f, 1.10000002384185791015625f, 1.10000002384185791015625f);
    _335 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _27.xy).xw;
    _345 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _27.zw).xw;
    float3 _356 = _335.xxx + float3(-0.5f, -0.477999985218048095703125f, -0.5f);
    _115 = float4(_356.x, _356.y, _356.z, _115.w);
    _61.x = _335.y * 0.3499999940395355224609375f;
    _61.x = (_345.x * 0.64999997615814208984375f) + _61.x;
    _126 = _345.y + (-0.5f);
    _48 = (_115.x * 0.14000000059604644775390625f) + _48;
    float2 _385 = _115.yz * 45.4545135498046875f.xx;
    _27 = float4(_385.x, _385.y, _27.z, _27.w);
    _27 = float4(_27.xy.x, _27.xy.y, _27.z, _27.w);
    float2 _396 = clamp(_27.xy, 0.0f.xx, 1.0f.xx);
    _27 = float4(_396.x, _396.y, _27.z, _27.w);
    _48 = (_126 * 0.039999999105930328369140625f) + _48;
    _126 = _48 + 0.0900000035762786865234375f;
    _169 = _126 < 0.0f;
    if ((int(_169) * (-1)) != 0)
    {
        discard;
    }
    _126 = _61.x * _Roughness;
    float3 _433 = (_61.xxx * float3(0.420000016689300537109375f, 0.0419999994337558746337890625f, 0.035000003874301910400390625f)) + float3(0.20000000298023223876953125f, 0.008000000379979610443115234375f, 0.00999999977648258209228515625f);
    _115 = float4(_433.x, _433.y, _433.z, _115.w);
    float3 _440 = _115.xyz * 1.7000000476837158203125f.xxx;
    _115 = float4(_440.x, _440.y, _440.z, _115.w);
    _61.x = _126 * (-0.60000002384185791015625f);
    _61.x = (_Roughness * 1.60000002384185791015625f) + _61.x;
    _61.x *= _61.x;
    _61 = max(_61.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _196 = _61 * _61;
    float2 _476 = (_61 * _61) + (-1.0f).xx;
    _470 = float3(_476.x, _476.y, _470.z);
    _479 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _126 = dot(_479, _479);
    _126 = rsqrt(_126);
    _491 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _498 = dot(_491, _491);
    _498 = rsqrt(_498);
    _504 = _498.xxx * _491;
    _509 = (_479 * _126.xxx) + _504;
    _479 = _126.xxx * _479;
    _126 = dot(_509, _509);
    _126 = rsqrt(_126);
    _509 = _126.xxx * _509;
    _126 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _126 = rsqrt(_126);
    _535 = _126.xxx * vs_TEXCOORD2;
    _126 = dot(_535, _509);
    _126 = clamp(_126, 0.0f, 1.0f);
    _126 *= _126;
    _126 = (_126 * _470.x) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.x / _126;
    _565 = _61.x * 0.5f;
    _61.x = ((-_61.x) * 0.5f) + 1.0f;
    _576 = dot(_535, _479);
    _576 = clamp(_576, 0.0f, 1.0f);
    _479.x = dot(-_535, _479);
    _479.x = (_479.x * 0.5f) + 0.20000000298023223876953125f;
    _479.x = clamp(_479.x, 0.0f, 1.0f);
    _479 = _479.xxx * _LightColor0.xyz;
    _603 = (_576 * _61.x) + _565;
    _610 = dot(_535, _504);
    _610 = clamp(_610, 0.0f, 1.0f);
    _616 = _610 + 9.9999997473787516355514526367188e-05f;
    _616 = (_616 * _61.x) + _565;
    _603 = (_603 * _616) + 9.9999997473787516355514526367188e-06f;
    _603 = 0.25f / _603;
    _126 *= _603;
    _126 = _576 * _126;
    _126 *= 0.02199999988079071044921875f;
    _509 = _126.xxx * _LightColor0.xyz;
    _648.x = vs_TEXCOORD3.w;
    _648.y = vs_TEXCOORD4.w;
    _648.z = vs_TEXCOORD5.w;
    _664 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _672 = _648 / _664;
    _669 = float4(_672.x, _672.y, _672.z, _669.w);
    _669.z = dot(_669.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _683 = vs_TEXCOORD4.xyz / _664;
    _669.x = dot(_683, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _683 = vs_TEXCOORD5.xyz / _664;
    _669.y = dot(_683, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _126 = dot(_669.xyz, _669.xyz);
    _126 = sqrt(_126);
    _683 = _669.xyz / _126.xxx;
    _169 = 9.9999997473787516355514526367188e-05f < _126;
    float3 _714;
    if (_169)
    {
        _714 = _683;
    }
    else
    {
        _714 = float3(0.0f, 1.0f, 0.0f);
    }
    _683 = _714;
    _721 = _669.yyy * vs_TEXCOORD5.xyz;
    float3 _733 = (_669.xxx * vs_TEXCOORD4.xyz) + _721;
    _669 = float4(_733.x, _733.y, _669.z, _733.z);
    _648 = (_669.zzz * _648) + _669.xyw;
    _648 = (_648 * 0.5f.xxx) + _664;
    _648 = max(_648, 0.0f.xxx);
    _491 = (_491 * _498.xxx) + _683;
    _126 = dot(_491, _491);
    _126 = rsqrt(_126);
    _491 = _126.xxx * _491;
    _126 = dot(_535, _491);
    _126 = clamp(_126, 0.0f, 1.0f);
    _126 *= _126;
    _126 = (_126 * _470.x) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.x / _126;
    _196.x = dot(_535, _683);
    _196.x = clamp(_196.x, 0.0f, 1.0f);
    _498 = dot(-_535, _683);
    _498 = (_498 * 0.5f) + 0.20000000298023223876953125f;
    _498 = clamp(_498, 0.0f, 1.0f);
    _479 = (_648 * _498.xxx) + _479;
    _479 *= _Bright.xxx;
    _61.x = (_196.x * _61.x) + _565;
    _61.x = (_61.x * _616) + 9.9999997473787516355514526367188e-06f;
    _61.x = 0.25f / _61.x;
    _61.x *= _126;
    _61.x = _196.x * _61.x;
    _61.x *= 0.02199999988079071044921875f;
    _491 = (_648 * _61.xxx) + _509;
    _61.x = dot(-_504, _535);
    _61.x += _61.x;
    _504 = (_535 * (-_61.xxx)) + (-_504);
    _509.x = vs_TEXCOORD4.x;
    _509.y = vs_TEXCOORD5.x;
    _509.z = vs_TEXCOORD3.w;
    _509 *= 0.5f.xxx;
    _648.x = dot(_509, _504);
    _669 = float4(vs_TEXCOORD4.yw.x, _669.y, vs_TEXCOORD4.yw.y, _669.w);
    _669.y = vs_TEXCOORD5.y;
    float3 _900 = _669.xyz * 0.5f.xxx;
    _669 = float4(_900.x, _900.y, _900.z, _669.w);
    _648.y = dot(_669.xyz, _504);
    _683.x = vs_TEXCOORD4.z;
    _683 = float3(_683.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _683 *= 0.5f.xxx;
    _648.z = dot(_683, _504);
    _61.x = dot(_509, _509);
    _504.x = dot(_509, _535);
    _509.x = sqrt(_61.x);
    _61.x = dot(_669.xyz, _669.xyz);
    _504.y = dot(_669.xyz, _535);
    _504.z = dot(_683, _535);
    _61.y = dot(_683, _683);
    float2 _953 = sqrt(_61);
    _509 = float3(_509.x, _953.x, _953.y);
    _535 = max(_509, 9.9999997473787516355514526367188e-06f.xxx);
    _509 /= _664;
    _509 = min(_509, 1.0f.xxx);
    _648 /= _535;
    _504 /= _535;
    _504 = (_504 * 0.5f.xxx) + 0.5f.xxx;
    _504 = clamp(_504, 0.0f.xxx, 1.0f.xxx);
    _504 = log2(_504);
    _535 = (_648 * 0.5f.xxx) + 0.5f.xxx;
    _535 = clamp(_535, 0.0f.xxx, 1.0f.xxx);
    _535 = log2(_535);
    _648 = (_509 * 2.0f.xxx) + 1.0f.xxx;
    _535 *= _648;
    _504 *= _648;
    _504 = exp2(_504);
    _535 = exp2(_535);
    _648 = (-_509) + 1.0f.xxx;
    float3 _1007 = _509 + 1.0f.xxx;
    _669 = float4(_1007.x, _1007.y, _1007.z, _669.w);
    _509 = (_509 * 2.0f.xxx) + 2.0f.xxx;
    _648 /= _669.xyz;
    float3 _1019 = (-_648) + 1.0f.xxx;
    _669 = float4(_1019.x, _1019.y, _1019.z, _669.w);
    _509 *= _669.xyz;
    _535 = (_509 * _535) + _648;
    _504 = (_509 * _504) + _648;
    _504 *= _664;
    _509 = _535 * _664;
    _504 *= _Bright.xxx;
    _504 = max(_504, float3(float3(_MinLight, _MinLight, _MinLight)));
    _61.x = (-_610) + 1.0f;
    _126 = _610 * _610;
    _126 = (_126 * _470.y) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.y / _126;
    _126 *= 0.02199999988079071044921875f;
    _126 = min(_126, 6.0f);
    _1088 = _61.x * _61.x;
    _1088 *= _1088;
    _1088 = _61.x * _1088;
    _1088 = (_1088 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _196.x = min(_1088, 0.2199999988079071044921875f);
    _196.x *= 0.300000011920928955078125f;
    _470 = _196.xxx * _509;
    _470 = (_470 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _491;
    _196.x = _Bright * 3.0f;
    _470 = _196.xxx * _470;
    _470 = min(_470, 4.0f.xxx);
    _491 = (_LightColor0.xyz * _576.xxx) + _504;
    _504 = max(_504, 0.119999997317790985107421875f.xxx);
    _504 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _504 *= 3.0f.xxx;
    _470 = (_115.xyz * _491) + _470;
    float3 _1174 = _115.xyz * _115.xyz;
    _115 = float4(_1174.x, _1174.y, _1174.z, _115.w);
    float3 _1180 = _479 * _115.xyz;
    _115 = float4(_1180.x, _1180.y, _1180.z, _115.w);
    float3 _1188 = (_115.xyz * 0.3499999940395355224609375f.xxx) + _470;
    _115 = float4(_1188.x, _1188.y, _1188.z, _115.w);
    float3 _1197 = (_504 * _126.xxx) + _115.xyz;
    _115 = float4(_1197.x, _1197.y, _1197.z, _115.w);
    _126 = _48 * 83.33333587646484375f;
    _126 = clamp(_126, 0.0f, 1.0f);
    _48 = abs(_48) * 11.111110687255859375f;
    _9.y = min(_48, 1.0f);
    _196.x = (_126 * (-2.0f)) + 3.0f;
    _126 *= _126;
    _9.w = _126 * _196.x;
    _196 = (_27.xy * (-2.0f).xx) + 3.0f.xx;
    float2 _1235 = _27.xy * _27.xy;
    _27 = float4(_1235.x, _1235.y, _27.z, _27.w);
    _27.x *= _196.x;
    _147.x = ((-_196.y) * _27.y) + 1.0f;
    _27.x = _147.x * _27.x;
    _9.x *= _27.x;
    _147.x = _61.x * _61.x;
    _61.x *= _147.x;
    _147.x = _61.x * 0.070000000298023223876953125f;
    _9.x = (_9.x * 0.5f) + _147.x;
    _147.x = (_9.y * (-2.0f)) + 3.0f;
    float2 _1297 = _9.xy * _9.wy;
    _9 = float4(_1297.x, _1297.y, _9.z, _9.w);
    _48 = ((-_147.x) * _9.y) + 1.0f;
    _147.x = _48 * _48;
    _9.x = (_147.x * 1.2999999523162841796875f) + _9.x;
    _196.x = dot(_HealColor.xyz, float3(0.300000011920928955078125f, 0.589999973773956298828125f, 0.10999999940395355224609375f));
    _470 = (_196.xxx * 1.14999997615814208984375f.xxx) + (-_HealColor.xyz);
    _470 = (float3(float3(_Soften, _Soften, _Soften)) * _470) + _HealColor.xyz;
    _479 = _470 * float3(float3(_Glow, _Glow, _Glow));
    _479 = _9.xxx * _479;
    float3 _1380 = (_115.xyz * _9.www) + _479;
    _115 = float4(_1380.x, _1380.y, _1380.z, _115.w);
    _479 = (-_470) + 1.0f.xxx;
    _470 = (_479 * 0.60000002384185791015625f.xxx) + _470;
    _470 *= float3(float3(_Glow, _Glow, _Glow));
    _9.x = _147.x * _147.x;
    _9.x *= _147.x;
    _147 = _9.xxx * _470;
    float3 _1427 = (_147 * 0.800000011920928955078125f.xxx) + _115.xyz;
    _115 = float4(_1427.x, _1427.y, _1427.z, _115.w);
    _9.x = (-_Opacity) + 1.0f;
    _9.x = (_RegrowDense * _9.x) + _Opacity;
    _9.x = (_61.x * 0.449999988079071044921875f) + _9.x;
    _9.x = (_27.x * 0.3499999940395355224609375f) + _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x *= _9.w;
    _9.x = max(_48, _9.x);
    _115.w = min(_9.x, 1.0f);
    _1480 = _115;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1480 = _1480;
    return stage_output;
}
#elif PORT_FS == 1
float4 _Time;
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;
float _Glow;
float _Opacity;
float _Soften;
float4 _HealColor;
float4 _RegrowA;
float4 _RegrowM;
float4 _RegrowB;
float _RegrowHeal;
float _RegrowDense;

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

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD0;
static uint _475;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1492;

struct SPIRV_Cross_Output
{
    float4 _1492 : SV_Target0;
};

static float4 _9;
static float4 _27;
static float _48;
static float2 _61;
static float4 _115;
static float _126;
static float3 _147;
static bool _169;
static float2 _196;
static float _207;
static bool _213;
static bool _227;
static float2 _335;
static float2 _345;
static float3 _463;
static uint _473;
static float3 _477;
static float3 _507;
static float3 _512;
static float _518;
static float3 _524;
static float3 _550;
static float _580;
static float _591;
static float _597;
static float _620;
static float _626;
static float3 _661;
static float3 _676;
static float4 _681;
static float3 _695;
static bool _722;
static float3 _734;
static float _1101;

void frag_inner()
{
    float3 _24 = vs_TEXCOORD1 + (-_RegrowM.xyz);
    _9 = float4(_24.x, _24.y, _24.z, _9.w);
    float3 _36 = (-_RegrowM.xyz) + _RegrowB.xyz;
    _27 = float4(_36.x, _36.y, _36.z, _27.w);
    _9.x = dot(_9.xyz, _27.xyz);
    _48 = dot(_27.xyz, _27.xyz);
    _48 = sqrt(_48);
    _48 = max(_48, 9.9999997473787516355514526367188e-05f);
    _61.x = _48 * _48;
    _9.x /= _61.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    float3 _86 = (_27.xyz * _9.xxx) + _RegrowM.xyz;
    _27 = float4(_86.x, _86.y, _86.z, _27.w);
    float3 _93 = (-_27.xyz) + vs_TEXCOORD1;
    _27 = float4(_93.x, _93.y, _93.z, _27.w);
    _61.x = dot(_27.xyz, _27.xyz);
    _61.x = sqrt(_61.x);
    float3 _112 = vs_TEXCOORD1 + (-_RegrowA.xyz);
    _27 = float4(_112.x, _112.y, _112.z, _27.w);
    float3 _123 = (-_RegrowA.xyz) + _RegrowM.xyz;
    _115 = float4(_123.x, _123.y, _123.z, _115.w);
    _126 = dot(_27.xyz, _115.xyz);
    _27.x = dot(_115.xyz, _115.xyz);
    _27.x = sqrt(_27.x);
    _27.x = max(_27.x, 9.9999997473787516355514526367188e-05f);
    _147.x = _27.x * _27.x;
    _126 /= _147.x;
    _147.x = _126;
    _147.x = clamp(_147.x, 0.0f, 1.0f);
    _126 += 0.02999999932944774627685546875f;
    _169 = _126 < 0.0f;
    float3 _180 = (_115.xyz * _147.xxx) + _RegrowA.xyz;
    _115 = float4(_180.x, _180.y, _180.z, _115.w);
    _147.x = _27.x * _147.x;
    float3 _193 = (-_115.xyz) + vs_TEXCOORD1;
    _115 = float4(_193.x, _193.y, _193.z, _115.w);
    _196.x = dot(_115.xyz, _115.xyz);
    _196.x = sqrt(_196.x);
    _207 = min(_61.x, _196.x);
    _213 = _61.x >= _196.x;
    _196.x = (-_207) + _RegrowB.w;
    _227 = _196.x < 0.0f;
    if ((int(_227) * (-1)) != 0)
    {
        discard;
    }
    _169 = _169 && _213;
    if ((int(_169) * (-1)) != 0)
    {
        discard;
    }
    _9.x = (_9.x * _48) + _27.x;
    _48 += _27.x;
    float _265;
    if (_213)
    {
        _265 = _147.x;
    }
    else
    {
        _265 = _9.x;
    }
    _9.x = _265;
    _9.x /= _48;
    _48 = (_RegrowHeal * 1.400000095367431640625f) + (-0.20000000298023223876953125f);
    _48 = (-_48) + _9.x;
    _9.x *= 22.0f;
    _9.x = (_Time.y * 7.0f) + (-_9.x);
    _9.x = sin(_9.x);
    _9.x = (_9.x * 0.449999988079071044921875f) + 0.550000011920928955078125f;
    _27 = (vs_TEXCOORD0.zzxx * float4(0.430000007152557373046875f, 0.709999978542327880859375f, 0.310000002384185791015625f, 0.569999992847442626953125f)) + vs_TEXCOORD0.xyzy;
    _27 *= float4(0.300000011920928955078125f, 0.300000011920928955078125f, 1.10000002384185791015625f, 1.10000002384185791015625f);
    _335 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _27.xy).xw;
    _345 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _27.zw).xw;
    float3 _356 = _335.xxx + float3(-0.5f, -0.477999985218048095703125f, -0.5f);
    _115 = float4(_356.x, _356.y, _356.z, _115.w);
    _61.x = _335.y * 0.3499999940395355224609375f;
    _61.x = (_345.x * 0.64999997615814208984375f) + _61.x;
    _126 = _345.y + (-0.5f);
    _48 = (_115.x * 0.14000000059604644775390625f) + _48;
    float2 _385 = _115.yz * 45.4545135498046875f.xx;
    _27 = float4(_385.x, _385.y, _27.z, _27.w);
    _27 = float4(_27.xy.x, _27.xy.y, _27.z, _27.w);
    float2 _396 = clamp(_27.xy, 0.0f.xx, 1.0f.xx);
    _27 = float4(_396.x, _396.y, _27.z, _27.w);
    _48 = (_126 * 0.039999999105930328369140625f) + _48;
    _126 = _48 + 0.0900000035762786865234375f;
    _169 = _126 < 0.0f;
    if ((int(_169) * (-1)) != 0)
    {
        discard;
    }
    _126 = _61.x * _Roughness;
    float3 _433 = (_61.xxx * float3(0.420000016689300537109375f, 0.0419999994337558746337890625f, 0.035000003874301910400390625f)) + float3(0.20000000298023223876953125f, 0.008000000379979610443115234375f, 0.00999999977648258209228515625f);
    _115 = float4(_433.x, _433.y, _433.z, _115.w);
    _61.x = _126 * (-0.60000002384185791015625f);
    _61.x = (_Roughness * 1.60000002384185791015625f) + _61.x;
    _61.x *= _61.x;
    _61 = max(_61.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _196 = _61 * _61;
    float2 _469 = (_61 * _61) + (-1.0f).xx;
    _463 = float3(_469.x, _469.y, _463.z);
    _473 = _475;
    _477 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_473)];
    _126 = dot(_477, _477);
    _126 = rsqrt(_126);
    _507 = _126.xxx * _477;
    _512 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _518 = dot(_512, _512);
    _518 = rsqrt(_518);
    _524 = (_512 * _518.xxx) + _507;
    _512 = _518.xxx * _512;
    _518 = dot(_524, _524);
    _518 = rsqrt(_518);
    _524 = _518.xxx * _524;
    _518 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _518 = rsqrt(_518);
    _550 = _518.xxx * vs_TEXCOORD2;
    _518 = dot(_550, _524);
    _518 = clamp(_518, 0.0f, 1.0f);
    _518 *= _518;
    _518 = (_518 * _463.x) + 1.0f;
    _518 *= _518;
    _518 = (_518 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _518 = _196.x / _518;
    _580 = _61.x * 0.5f;
    _61.x = ((-_61.x) * 0.5f) + 1.0f;
    _591 = dot(_550, _512);
    _591 = clamp(_591, 0.0f, 1.0f);
    _597 = dot(-_550, _512);
    _597 = (_597 * 0.5f) + 0.20000000298023223876953125f;
    _597 = clamp(_597, 0.0f, 1.0f);
    _512 = _597.xxx * _LightColor0.xyz;
    _597 = (_591 * _61.x) + _580;
    _620 = dot(_550, _507);
    _620 = clamp(_620, 0.0f, 1.0f);
    _626 = _620 + 9.9999997473787516355514526367188e-05f;
    _626 = (_626 * _61.x) + _580;
    _597 = (_597 * _626) + 9.9999997473787516355514526367188e-06f;
    _597 = 0.25f / _597;
    _518 *= _597;
    _115.w = _591 * _518;
    _115 *= float4(1.7000000476837158203125f, 1.7000000476837158203125f, 1.7000000476837158203125f, 0.02199999988079071044921875f);
    _524 = _115.www * _LightColor0.xyz;
    _661.x = vs_TEXCOORD3.w;
    _661.y = vs_TEXCOORD4.w;
    _661.z = vs_TEXCOORD5.w;
    _676 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _684 = _661 / _676;
    _681 = float4(_684.x, _684.y, _684.z, _681.w);
    _681.z = dot(_681.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _695 = vs_TEXCOORD4.xyz / _676;
    _681.x = dot(_695, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _695 = vs_TEXCOORD5.xyz / _676;
    _681.y = dot(_695, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _518 = dot(_681.xyz, _681.xyz);
    _518 = sqrt(_518);
    _695 = _681.xyz / _518.xxx;
    _722 = 9.9999997473787516355514526367188e-05f < _518;
    float3 _727;
    if (_722)
    {
        _727 = _695;
    }
    else
    {
        _727 = float3(0.0f, 1.0f, 0.0f);
    }
    _695 = _727;
    _734 = _681.yyy * vs_TEXCOORD5.xyz;
    float3 _746 = (_681.xxx * vs_TEXCOORD4.xyz) + _734;
    _681 = float4(_746.x, _746.y, _681.z, _746.z);
    _661 = (_681.zzz * _661) + _681.xyw;
    _661 = (_661 * 0.5f.xxx) + _676;
    _661 = max(_661, 0.0f.xxx);
    _477 = (_477 * _126.xxx) + _695;
    _126 = dot(_477, _477);
    _126 = rsqrt(_126);
    _477 = _126.xxx * _477;
    _126 = dot(_550, _477);
    _126 = clamp(_126, 0.0f, 1.0f);
    _126 *= _126;
    _126 = (_126 * _463.x) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.x / _126;
    _196.x = dot(_550, _695);
    _196.x = clamp(_196.x, 0.0f, 1.0f);
    _518 = dot(-_550, _695);
    _518 = (_518 * 0.5f) + 0.20000000298023223876953125f;
    _518 = clamp(_518, 0.0f, 1.0f);
    _477 = (_661 * _518.xxx) + _512;
    _477 *= _Bright.xxx;
    _61.x = (_196.x * _61.x) + _580;
    _61.x = (_61.x * _626) + 9.9999997473787516355514526367188e-06f;
    _61.x = 0.25f / _61.x;
    _61.x *= _126;
    _61.x = _196.x * _61.x;
    _61.x *= 0.02199999988079071044921875f;
    _512 = (_661 * _61.xxx) + _524;
    _61.x = dot(-_507, _550);
    _61.x += _61.x;
    _507 = (_550 * (-_61.xxx)) + (-_507);
    _524.x = vs_TEXCOORD4.x;
    _524.y = vs_TEXCOORD5.x;
    _524.z = vs_TEXCOORD3.w;
    _524 *= 0.5f.xxx;
    _661.x = dot(_524, _507);
    _681 = float4(vs_TEXCOORD4.yw.x, _681.y, vs_TEXCOORD4.yw.y, _681.w);
    _681.y = vs_TEXCOORD5.y;
    float3 _913 = _681.xyz * 0.5f.xxx;
    _681 = float4(_913.x, _913.y, _913.z, _681.w);
    _661.y = dot(_681.xyz, _507);
    _695.x = vs_TEXCOORD4.z;
    _695 = float3(_695.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _695 *= 0.5f.xxx;
    _661.z = dot(_695, _507);
    _61.x = dot(_524, _524);
    _507.x = dot(_524, _550);
    _524.x = sqrt(_61.x);
    _61.x = dot(_681.xyz, _681.xyz);
    _507.y = dot(_681.xyz, _550);
    _507.z = dot(_695, _550);
    _61.y = dot(_695, _695);
    float2 _966 = sqrt(_61);
    _524 = float3(_524.x, _966.x, _966.y);
    _550 = max(_524, 9.9999997473787516355514526367188e-06f.xxx);
    _524 /= _676;
    _524 = min(_524, 1.0f.xxx);
    _661 /= _550;
    _507 /= _550;
    _507 = (_507 * 0.5f.xxx) + 0.5f.xxx;
    _507 = clamp(_507, 0.0f.xxx, 1.0f.xxx);
    _507 = log2(_507);
    _550 = (_661 * 0.5f.xxx) + 0.5f.xxx;
    _550 = clamp(_550, 0.0f.xxx, 1.0f.xxx);
    _550 = log2(_550);
    _661 = (_524 * 2.0f.xxx) + 1.0f.xxx;
    _550 *= _661;
    _507 *= _661;
    _507 = exp2(_507);
    _550 = exp2(_550);
    _661 = (-_524) + 1.0f.xxx;
    float3 _1020 = _524 + 1.0f.xxx;
    _681 = float4(_1020.x, _1020.y, _1020.z, _681.w);
    _524 = (_524 * 2.0f.xxx) + 2.0f.xxx;
    _661 /= _681.xyz;
    float3 _1032 = (-_661) + 1.0f.xxx;
    _681 = float4(_1032.x, _1032.y, _1032.z, _681.w);
    _524 *= _681.xyz;
    _550 = (_524 * _550) + _661;
    _507 = (_524 * _507) + _661;
    _507 *= _676;
    _524 = _550 * _676;
    _507 *= _Bright.xxx;
    _507 = max(_507, float3(float3(_MinLight, _MinLight, _MinLight)));
    _61.x = (-_620) + 1.0f;
    _126 = _620 * _620;
    _126 = (_126 * _463.y) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.y / _126;
    _126 *= 0.02199999988079071044921875f;
    _126 = min(_126, 6.0f);
    _1101 = _61.x * _61.x;
    _1101 *= _1101;
    _1101 = _61.x * _1101;
    _1101 = (_1101 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _196.x = min(_1101, 0.2199999988079071044921875f);
    _196.x *= 0.300000011920928955078125f;
    _463 = _196.xxx * _524;
    _463 = (_463 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _512;
    _196.x = _Bright * 3.0f;
    _463 = _196.xxx * _463;
    _463 = min(_463, 4.0f.xxx);
    _512 = (_LightColor0.xyz * _591.xxx) + _507;
    _507 = max(_507, 0.119999997317790985107421875f.xxx);
    _507 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _507 *= 3.0f.xxx;
    _463 = (_115.xyz * _512) + _463;
    float3 _1187 = _115.xyz * _115.xyz;
    _115 = float4(_1187.x, _1187.y, _1187.z, _115.w);
    float3 _1193 = _477 * _115.xyz;
    _115 = float4(_1193.x, _1193.y, _1193.z, _115.w);
    float3 _1201 = (_115.xyz * 0.3499999940395355224609375f.xxx) + _463;
    _115 = float4(_1201.x, _1201.y, _1201.z, _115.w);
    float3 _1210 = (_507 * _126.xxx) + _115.xyz;
    _115 = float4(_1210.x, _1210.y, _1210.z, _115.w);
    _126 = _48 * 83.33333587646484375f;
    _126 = clamp(_126, 0.0f, 1.0f);
    _48 = abs(_48) * 11.111110687255859375f;
    _9.y = min(_48, 1.0f);
    _196.x = (_126 * (-2.0f)) + 3.0f;
    _126 *= _126;
    _9.w = _126 * _196.x;
    _196 = (_27.xy * (-2.0f).xx) + 3.0f.xx;
    float2 _1248 = _27.xy * _27.xy;
    _27 = float4(_1248.x, _1248.y, _27.z, _27.w);
    _27.x *= _196.x;
    _147.x = ((-_196.y) * _27.y) + 1.0f;
    _27.x = _147.x * _27.x;
    _9.x *= _27.x;
    _147.x = _61.x * _61.x;
    _61.x *= _147.x;
    _147.x = _61.x * 0.070000000298023223876953125f;
    _9.x = (_9.x * 0.5f) + _147.x;
    _147.x = (_9.y * (-2.0f)) + 3.0f;
    float2 _1310 = _9.xy * _9.wy;
    _9 = float4(_1310.x, _1310.y, _9.z, _9.w);
    _48 = ((-_147.x) * _9.y) + 1.0f;
    _147.x = _48 * _48;
    _9.x = (_147.x * 1.2999999523162841796875f) + _9.x;
    _196.x = dot(_HealColor.xyz, float3(0.300000011920928955078125f, 0.589999973773956298828125f, 0.10999999940395355224609375f));
    _463 = (_196.xxx * 1.14999997615814208984375f.xxx) + (-_HealColor.xyz);
    _463 = (float3(float3(_Soften, _Soften, _Soften)) * _463) + _HealColor.xyz;
    _477 = _463 * float3(float3(_Glow, _Glow, _Glow));
    _477 = _9.xxx * _477;
    float3 _1393 = (_115.xyz * _9.www) + _477;
    _115 = float4(_1393.x, _1393.y, _1393.z, _115.w);
    _477 = (-_463) + 1.0f.xxx;
    _463 = (_477 * 0.60000002384185791015625f.xxx) + _463;
    _463 *= float3(float3(_Glow, _Glow, _Glow));
    _9.x = _147.x * _147.x;
    _9.x *= _147.x;
    _147 = _9.xxx * _463;
    float3 _1440 = (_147 * 0.800000011920928955078125f.xxx) + _115.xyz;
    _115 = float4(_1440.x, _1440.y, _1440.z, _115.w);
    _9.x = (-_Opacity) + 1.0f;
    _9.x = (_RegrowDense * _9.x) + _Opacity;
    _9.x = (_61.x * 0.449999988079071044921875f) + _9.x;
    _9.x = (_27.x * 0.3499999940395355224609375f) + _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x *= _9.w;
    _9.x = max(_48, _9.x);
    _115.w = min(_9.x, 1.0f);
    _1492 = _115;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    _475 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1492 = _1492;
    return stage_output;
}
#elif PORT_FS == 2
float4 _Time;
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;
float _Glow;
float _Opacity;
float _Soften;
float4 _HealColor;
float4 _RegrowA;
float4 _RegrowM;
float4 _RegrowB;
float _RegrowHeal;
float _RegrowDense;

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1502;

struct SPIRV_Cross_Output
{
    float4 _1502 : SV_Target0;
};

static float4 _9;
static float4 _27;
static float _48;
static float2 _61;
static float4 _115;
static float _126;
static float3 _147;
static bool _169;
static float2 _196;
static float _207;
static bool _213;
static bool _227;
static float2 _335;
static float2 _345;
static float3 _470;
static float3 _479;
static float3 _491;
static float _498;
static float3 _504;
static float3 _509;
static float3 _535;
static float _565;
static float _576;
static float _603;
static float _610;
static float _616;
static float3 _648;
static float3 _664;
static float4 _669;
static float3 _683;
static float3 _721;
static float _1088;

void frag_inner()
{
    float3 _24 = vs_TEXCOORD1 + (-_RegrowM.xyz);
    _9 = float4(_24.x, _24.y, _24.z, _9.w);
    float3 _36 = (-_RegrowM.xyz) + _RegrowB.xyz;
    _27 = float4(_36.x, _36.y, _36.z, _27.w);
    _9.x = dot(_9.xyz, _27.xyz);
    _48 = dot(_27.xyz, _27.xyz);
    _48 = sqrt(_48);
    _48 = max(_48, 9.9999997473787516355514526367188e-05f);
    _61.x = _48 * _48;
    _9.x /= _61.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    float3 _86 = (_27.xyz * _9.xxx) + _RegrowM.xyz;
    _27 = float4(_86.x, _86.y, _86.z, _27.w);
    float3 _93 = (-_27.xyz) + vs_TEXCOORD1;
    _27 = float4(_93.x, _93.y, _93.z, _27.w);
    _61.x = dot(_27.xyz, _27.xyz);
    _61.x = sqrt(_61.x);
    float3 _112 = vs_TEXCOORD1 + (-_RegrowA.xyz);
    _27 = float4(_112.x, _112.y, _112.z, _27.w);
    float3 _123 = (-_RegrowA.xyz) + _RegrowM.xyz;
    _115 = float4(_123.x, _123.y, _123.z, _115.w);
    _126 = dot(_27.xyz, _115.xyz);
    _27.x = dot(_115.xyz, _115.xyz);
    _27.x = sqrt(_27.x);
    _27.x = max(_27.x, 9.9999997473787516355514526367188e-05f);
    _147.x = _27.x * _27.x;
    _126 /= _147.x;
    _147.x = _126;
    _147.x = clamp(_147.x, 0.0f, 1.0f);
    _126 += 0.02999999932944774627685546875f;
    _169 = _126 < 0.0f;
    float3 _180 = (_115.xyz * _147.xxx) + _RegrowA.xyz;
    _115 = float4(_180.x, _180.y, _180.z, _115.w);
    _147.x = _27.x * _147.x;
    float3 _193 = (-_115.xyz) + vs_TEXCOORD1;
    _115 = float4(_193.x, _193.y, _193.z, _115.w);
    _196.x = dot(_115.xyz, _115.xyz);
    _196.x = sqrt(_196.x);
    _207 = min(_61.x, _196.x);
    _213 = _61.x >= _196.x;
    _196.x = (-_207) + _RegrowB.w;
    _227 = _196.x < 0.0f;
    if ((int(_227) * (-1)) != 0)
    {
        discard;
    }
    _169 = _169 && _213;
    if ((int(_169) * (-1)) != 0)
    {
        discard;
    }
    _9.x = (_9.x * _48) + _27.x;
    _48 += _27.x;
    float _265;
    if (_213)
    {
        _265 = _147.x;
    }
    else
    {
        _265 = _9.x;
    }
    _9.x = _265;
    _9.x /= _48;
    _48 = (_RegrowHeal * 1.400000095367431640625f) + (-0.20000000298023223876953125f);
    _48 = (-_48) + _9.x;
    _9.x *= 22.0f;
    _9.x = (_Time.y * 7.0f) + (-_9.x);
    _9.x = sin(_9.x);
    _9.x = (_9.x * 0.449999988079071044921875f) + 0.550000011920928955078125f;
    _27 = (vs_TEXCOORD0.zzxx * float4(0.430000007152557373046875f, 0.709999978542327880859375f, 0.310000002384185791015625f, 0.569999992847442626953125f)) + vs_TEXCOORD0.xyzy;
    _27 *= float4(0.300000011920928955078125f, 0.300000011920928955078125f, 1.10000002384185791015625f, 1.10000002384185791015625f);
    _335 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _27.xy).xw;
    _345 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _27.zw).xw;
    float3 _356 = _335.xxx + float3(-0.5f, -0.477999985218048095703125f, -0.5f);
    _115 = float4(_356.x, _356.y, _356.z, _115.w);
    _61.x = _335.y * 0.3499999940395355224609375f;
    _61.x = (_345.x * 0.64999997615814208984375f) + _61.x;
    _126 = _345.y + (-0.5f);
    _48 = (_115.x * 0.14000000059604644775390625f) + _48;
    float2 _385 = _115.yz * 45.4545135498046875f.xx;
    _27 = float4(_385.x, _385.y, _27.z, _27.w);
    _27 = float4(_27.xy.x, _27.xy.y, _27.z, _27.w);
    float2 _396 = clamp(_27.xy, 0.0f.xx, 1.0f.xx);
    _27 = float4(_396.x, _396.y, _27.z, _27.w);
    _48 = (_126 * 0.039999999105930328369140625f) + _48;
    _126 = _48 + 0.0900000035762786865234375f;
    _169 = _126 < 0.0f;
    if ((int(_169) * (-1)) != 0)
    {
        discard;
    }
    _126 = _61.x * _Roughness;
    float3 _433 = (_61.xxx * float3(0.420000016689300537109375f, 0.0419999994337558746337890625f, 0.035000003874301910400390625f)) + float3(0.20000000298023223876953125f, 0.008000000379979610443115234375f, 0.00999999977648258209228515625f);
    _115 = float4(_433.x, _433.y, _433.z, _115.w);
    float3 _440 = _115.xyz * 1.7000000476837158203125f.xxx;
    _115 = float4(_440.x, _440.y, _440.z, _115.w);
    _61.x = _126 * (-0.60000002384185791015625f);
    _61.x = (_Roughness * 1.60000002384185791015625f) + _61.x;
    _61.x *= _61.x;
    _61 = max(_61.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _196 = _61 * _61;
    float2 _476 = (_61 * _61) + (-1.0f).xx;
    _470 = float3(_476.x, _476.y, _470.z);
    _479 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _126 = dot(_479, _479);
    _126 = rsqrt(_126);
    _491 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _498 = dot(_491, _491);
    _498 = rsqrt(_498);
    _504 = _498.xxx * _491;
    _509 = (_479 * _126.xxx) + _504;
    _479 = _126.xxx * _479;
    _126 = dot(_509, _509);
    _126 = rsqrt(_126);
    _509 = _126.xxx * _509;
    _126 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _126 = rsqrt(_126);
    _535 = _126.xxx * vs_TEXCOORD2;
    _126 = dot(_535, _509);
    _126 = clamp(_126, 0.0f, 1.0f);
    _126 *= _126;
    _126 = (_126 * _470.x) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.x / _126;
    _565 = _61.x * 0.5f;
    _61.x = ((-_61.x) * 0.5f) + 1.0f;
    _576 = dot(_535, _479);
    _576 = clamp(_576, 0.0f, 1.0f);
    _479.x = dot(-_535, _479);
    _479.x = (_479.x * 0.5f) + 0.20000000298023223876953125f;
    _479.x = clamp(_479.x, 0.0f, 1.0f);
    _479 = _479.xxx * _LightColor0.xyz;
    _603 = (_576 * _61.x) + _565;
    _610 = dot(_535, _504);
    _610 = clamp(_610, 0.0f, 1.0f);
    _616 = _610 + 9.9999997473787516355514526367188e-05f;
    _616 = (_616 * _61.x) + _565;
    _603 = (_603 * _616) + 9.9999997473787516355514526367188e-06f;
    _603 = 0.25f / _603;
    _126 *= _603;
    _126 = _576 * _126;
    _126 *= 0.02199999988079071044921875f;
    _509 = _126.xxx * _LightColor0.xyz;
    _648.x = vs_TEXCOORD3.w;
    _648.y = vs_TEXCOORD4.w;
    _648.z = vs_TEXCOORD5.w;
    _664 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _672 = _648 / _664;
    _669 = float4(_672.x, _672.y, _672.z, _669.w);
    _669.z = dot(_669.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _683 = vs_TEXCOORD4.xyz / _664;
    _669.x = dot(_683, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _683 = vs_TEXCOORD5.xyz / _664;
    _669.y = dot(_683, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _126 = dot(_669.xyz, _669.xyz);
    _126 = sqrt(_126);
    _683 = _669.xyz / _126.xxx;
    _169 = 9.9999997473787516355514526367188e-05f < _126;
    float3 _714;
    if (_169)
    {
        _714 = _683;
    }
    else
    {
        _714 = float3(0.0f, 1.0f, 0.0f);
    }
    _683 = _714;
    _721 = _669.yyy * vs_TEXCOORD5.xyz;
    float3 _733 = (_669.xxx * vs_TEXCOORD4.xyz) + _721;
    _669 = float4(_733.x, _733.y, _669.z, _733.z);
    _648 = (_669.zzz * _648) + _669.xyw;
    _648 = (_648 * 0.5f.xxx) + _664;
    _648 = max(_648, 0.0f.xxx);
    _491 = (_491 * _498.xxx) + _683;
    _126 = dot(_491, _491);
    _126 = rsqrt(_126);
    _491 = _126.xxx * _491;
    _126 = dot(_535, _491);
    _126 = clamp(_126, 0.0f, 1.0f);
    _126 *= _126;
    _126 = (_126 * _470.x) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.x / _126;
    _196.x = dot(_535, _683);
    _196.x = clamp(_196.x, 0.0f, 1.0f);
    _498 = dot(-_535, _683);
    _498 = (_498 * 0.5f) + 0.20000000298023223876953125f;
    _498 = clamp(_498, 0.0f, 1.0f);
    _479 = (_648 * _498.xxx) + _479;
    _479 *= _Bright.xxx;
    _61.x = (_196.x * _61.x) + _565;
    _61.x = (_61.x * _616) + 9.9999997473787516355514526367188e-06f;
    _61.x = 0.25f / _61.x;
    _61.x *= _126;
    _61.x = _196.x * _61.x;
    _61.x *= 0.02199999988079071044921875f;
    _491 = (_648 * _61.xxx) + _509;
    _61.x = dot(-_504, _535);
    _61.x += _61.x;
    _504 = (_535 * (-_61.xxx)) + (-_504);
    _509.x = vs_TEXCOORD4.x;
    _509.y = vs_TEXCOORD5.x;
    _509.z = vs_TEXCOORD3.w;
    _509 *= 0.5f.xxx;
    _648.x = dot(_509, _504);
    _669 = float4(vs_TEXCOORD4.yw.x, _669.y, vs_TEXCOORD4.yw.y, _669.w);
    _669.y = vs_TEXCOORD5.y;
    float3 _900 = _669.xyz * 0.5f.xxx;
    _669 = float4(_900.x, _900.y, _900.z, _669.w);
    _648.y = dot(_669.xyz, _504);
    _683.x = vs_TEXCOORD4.z;
    _683 = float3(_683.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _683 *= 0.5f.xxx;
    _648.z = dot(_683, _504);
    _61.x = dot(_509, _509);
    _504.x = dot(_509, _535);
    _509.x = sqrt(_61.x);
    _61.x = dot(_669.xyz, _669.xyz);
    _504.y = dot(_669.xyz, _535);
    _504.z = dot(_683, _535);
    _61.y = dot(_683, _683);
    float2 _953 = sqrt(_61);
    _509 = float3(_509.x, _953.x, _953.y);
    _535 = max(_509, 9.9999997473787516355514526367188e-06f.xxx);
    _509 /= _664;
    _509 = min(_509, 1.0f.xxx);
    _648 /= _535;
    _504 /= _535;
    _504 = (_504 * 0.5f.xxx) + 0.5f.xxx;
    _504 = clamp(_504, 0.0f.xxx, 1.0f.xxx);
    _504 = log2(_504);
    _535 = (_648 * 0.5f.xxx) + 0.5f.xxx;
    _535 = clamp(_535, 0.0f.xxx, 1.0f.xxx);
    _535 = log2(_535);
    _648 = (_509 * 2.0f.xxx) + 1.0f.xxx;
    _535 *= _648;
    _504 *= _648;
    _504 = exp2(_504);
    _535 = exp2(_535);
    _648 = (-_509) + 1.0f.xxx;
    float3 _1007 = _509 + 1.0f.xxx;
    _669 = float4(_1007.x, _1007.y, _1007.z, _669.w);
    _509 = (_509 * 2.0f.xxx) + 2.0f.xxx;
    _648 /= _669.xyz;
    float3 _1019 = (-_648) + 1.0f.xxx;
    _669 = float4(_1019.x, _1019.y, _1019.z, _669.w);
    _509 *= _669.xyz;
    _535 = (_509 * _535) + _648;
    _504 = (_509 * _504) + _648;
    _504 *= _664;
    _509 = _535 * _664;
    _504 *= _Bright.xxx;
    _504 = max(_504, float3(float3(_MinLight, _MinLight, _MinLight)));
    _61.x = (-_610) + 1.0f;
    _126 = _610 * _610;
    _126 = (_126 * _470.y) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.y / _126;
    _126 *= 0.02199999988079071044921875f;
    _126 = min(_126, 6.0f);
    _1088 = _61.x * _61.x;
    _1088 *= _1088;
    _1088 = _61.x * _1088;
    _1088 = (_1088 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _196.x = min(_1088, 0.2199999988079071044921875f);
    _196.x *= 0.300000011920928955078125f;
    _470 = _196.xxx * _509;
    _470 = (_470 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _491;
    _196.x = _Bright * 3.0f;
    _470 = _196.xxx * _470;
    _470 = min(_470, 4.0f.xxx);
    _491 = (_LightColor0.xyz * _576.xxx) + _504;
    _504 = max(_504, 0.119999997317790985107421875f.xxx);
    _504 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _504 *= 3.0f.xxx;
    _470 = (_115.xyz * _491) + _470;
    float3 _1174 = _115.xyz * _115.xyz;
    _115 = float4(_1174.x, _1174.y, _1174.z, _115.w);
    float3 _1180 = _479 * _115.xyz;
    _115 = float4(_1180.x, _1180.y, _1180.z, _115.w);
    float3 _1188 = (_115.xyz * 0.3499999940395355224609375f.xxx) + _470;
    _115 = float4(_1188.x, _1188.y, _1188.z, _115.w);
    float3 _1197 = (_504 * _126.xxx) + _115.xyz;
    _115 = float4(_1197.x, _1197.y, _1197.z, _115.w);
    _126 = _48 * 83.33333587646484375f;
    _126 = clamp(_126, 0.0f, 1.0f);
    _48 = abs(_48) * 11.111110687255859375f;
    _9.y = min(_48, 1.0f);
    _196.x = (_126 * (-2.0f)) + 3.0f;
    _126 *= _126;
    _9.w = _126 * _196.x;
    _196 = (_27.xy * (-2.0f).xx) + 3.0f.xx;
    float2 _1235 = _27.xy * _27.xy;
    _27 = float4(_1235.x, _1235.y, _27.z, _27.w);
    _27.x *= _196.x;
    _147.x = ((-_196.y) * _27.y) + 1.0f;
    _27.x = _147.x * _27.x;
    _9.x *= _27.x;
    _147.x = _61.x * _61.x;
    _61.x *= _147.x;
    _147.x = _61.x * 0.070000000298023223876953125f;
    _9.x = (_9.x * 0.5f) + _147.x;
    _147.x = (_9.y * (-2.0f)) + 3.0f;
    float2 _1297 = _9.xy * _9.wy;
    _9 = float4(_1297.x, _1297.y, _9.z, _9.w);
    _48 = ((-_147.x) * _9.y) + 1.0f;
    _147.x = _48 * _48;
    _9.x = (_147.x * 1.2999999523162841796875f) + _9.x;
    _196.x = dot(_HealColor.xyz, float3(0.300000011920928955078125f, 0.589999973773956298828125f, 0.10999999940395355224609375f));
    _470 = (_196.xxx * 1.14999997615814208984375f.xxx) + (-_HealColor.xyz);
    _470 = (float3(float3(_Soften, _Soften, _Soften)) * _470) + _HealColor.xyz;
    _479 = _470 * float3(float3(_Glow, _Glow, _Glow));
    _479 = _9.xxx * _479;
    float3 _1380 = (_115.xyz * _9.www) + _479;
    _115 = float4(_1380.x, _1380.y, _1380.z, _115.w);
    _479 = (-_470) + 1.0f.xxx;
    _470 = (_479 * 0.60000002384185791015625f.xxx) + _470;
    _470 *= float3(float3(_Glow, _Glow, _Glow));
    _9.x = _147.x * _147.x;
    _9.x *= _147.x;
    _147 = _9.xxx * _470;
    _147 = (_147 * 0.800000011920928955078125f.xxx) + _115.xyz;
    _147 += (-unity_FogColor.xyz);
    _9.x = vs_TEXCOORD6;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    float3 _1449 = (_9.xxx * _147) + unity_FogColor.xyz;
    _115 = float4(_1449.x, _1449.y, _1449.z, _115.w);
    _9.x = (-_Opacity) + 1.0f;
    _9.x = (_RegrowDense * _9.x) + _Opacity;
    _9.x = (_61.x * 0.449999988079071044921875f) + _9.x;
    _9.x = (_27.x * 0.3499999940395355224609375f) + _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x *= _9.w;
    _9.x = max(_48, _9.x);
    _115.w = min(_9.x, 1.0f);
    _1502 = _115;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1502 = _1502;
    return stage_output;
}
#elif PORT_FS == 3
float4 _Time;
float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;
float _Glow;
float _Opacity;
float _Soften;
float4 _HealColor;
float4 _RegrowA;
float4 _RegrowM;
float4 _RegrowB;
float _RegrowHeal;
float _RegrowDense;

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

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD0;
static uint _475;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1514;

struct SPIRV_Cross_Output
{
    float4 _1514 : SV_Target0;
};

static float4 _9;
static float4 _27;
static float _48;
static float2 _61;
static float4 _115;
static float _126;
static float3 _147;
static bool _169;
static float2 _196;
static float _207;
static bool _213;
static bool _227;
static float2 _335;
static float2 _345;
static float3 _463;
static uint _473;
static float3 _477;
static float3 _507;
static float3 _512;
static float _518;
static float3 _524;
static float3 _550;
static float _580;
static float _591;
static float _597;
static float _620;
static float _626;
static float3 _661;
static float3 _676;
static float4 _681;
static float3 _695;
static bool _722;
static float3 _734;
static float _1101;

void frag_inner()
{
    float3 _24 = vs_TEXCOORD1 + (-_RegrowM.xyz);
    _9 = float4(_24.x, _24.y, _24.z, _9.w);
    float3 _36 = (-_RegrowM.xyz) + _RegrowB.xyz;
    _27 = float4(_36.x, _36.y, _36.z, _27.w);
    _9.x = dot(_9.xyz, _27.xyz);
    _48 = dot(_27.xyz, _27.xyz);
    _48 = sqrt(_48);
    _48 = max(_48, 9.9999997473787516355514526367188e-05f);
    _61.x = _48 * _48;
    _9.x /= _61.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    float3 _86 = (_27.xyz * _9.xxx) + _RegrowM.xyz;
    _27 = float4(_86.x, _86.y, _86.z, _27.w);
    float3 _93 = (-_27.xyz) + vs_TEXCOORD1;
    _27 = float4(_93.x, _93.y, _93.z, _27.w);
    _61.x = dot(_27.xyz, _27.xyz);
    _61.x = sqrt(_61.x);
    float3 _112 = vs_TEXCOORD1 + (-_RegrowA.xyz);
    _27 = float4(_112.x, _112.y, _112.z, _27.w);
    float3 _123 = (-_RegrowA.xyz) + _RegrowM.xyz;
    _115 = float4(_123.x, _123.y, _123.z, _115.w);
    _126 = dot(_27.xyz, _115.xyz);
    _27.x = dot(_115.xyz, _115.xyz);
    _27.x = sqrt(_27.x);
    _27.x = max(_27.x, 9.9999997473787516355514526367188e-05f);
    _147.x = _27.x * _27.x;
    _126 /= _147.x;
    _147.x = _126;
    _147.x = clamp(_147.x, 0.0f, 1.0f);
    _126 += 0.02999999932944774627685546875f;
    _169 = _126 < 0.0f;
    float3 _180 = (_115.xyz * _147.xxx) + _RegrowA.xyz;
    _115 = float4(_180.x, _180.y, _180.z, _115.w);
    _147.x = _27.x * _147.x;
    float3 _193 = (-_115.xyz) + vs_TEXCOORD1;
    _115 = float4(_193.x, _193.y, _193.z, _115.w);
    _196.x = dot(_115.xyz, _115.xyz);
    _196.x = sqrt(_196.x);
    _207 = min(_61.x, _196.x);
    _213 = _61.x >= _196.x;
    _196.x = (-_207) + _RegrowB.w;
    _227 = _196.x < 0.0f;
    if ((int(_227) * (-1)) != 0)
    {
        discard;
    }
    _169 = _169 && _213;
    if ((int(_169) * (-1)) != 0)
    {
        discard;
    }
    _9.x = (_9.x * _48) + _27.x;
    _48 += _27.x;
    float _265;
    if (_213)
    {
        _265 = _147.x;
    }
    else
    {
        _265 = _9.x;
    }
    _9.x = _265;
    _9.x /= _48;
    _48 = (_RegrowHeal * 1.400000095367431640625f) + (-0.20000000298023223876953125f);
    _48 = (-_48) + _9.x;
    _9.x *= 22.0f;
    _9.x = (_Time.y * 7.0f) + (-_9.x);
    _9.x = sin(_9.x);
    _9.x = (_9.x * 0.449999988079071044921875f) + 0.550000011920928955078125f;
    _27 = (vs_TEXCOORD0.zzxx * float4(0.430000007152557373046875f, 0.709999978542327880859375f, 0.310000002384185791015625f, 0.569999992847442626953125f)) + vs_TEXCOORD0.xyzy;
    _27 *= float4(0.300000011920928955078125f, 0.300000011920928955078125f, 1.10000002384185791015625f, 1.10000002384185791015625f);
    _335 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _27.xy).xw;
    _345 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _27.zw).xw;
    float3 _356 = _335.xxx + float3(-0.5f, -0.477999985218048095703125f, -0.5f);
    _115 = float4(_356.x, _356.y, _356.z, _115.w);
    _61.x = _335.y * 0.3499999940395355224609375f;
    _61.x = (_345.x * 0.64999997615814208984375f) + _61.x;
    _126 = _345.y + (-0.5f);
    _48 = (_115.x * 0.14000000059604644775390625f) + _48;
    float2 _385 = _115.yz * 45.4545135498046875f.xx;
    _27 = float4(_385.x, _385.y, _27.z, _27.w);
    _27 = float4(_27.xy.x, _27.xy.y, _27.z, _27.w);
    float2 _396 = clamp(_27.xy, 0.0f.xx, 1.0f.xx);
    _27 = float4(_396.x, _396.y, _27.z, _27.w);
    _48 = (_126 * 0.039999999105930328369140625f) + _48;
    _126 = _48 + 0.0900000035762786865234375f;
    _169 = _126 < 0.0f;
    if ((int(_169) * (-1)) != 0)
    {
        discard;
    }
    _126 = _61.x * _Roughness;
    float3 _433 = (_61.xxx * float3(0.420000016689300537109375f, 0.0419999994337558746337890625f, 0.035000003874301910400390625f)) + float3(0.20000000298023223876953125f, 0.008000000379979610443115234375f, 0.00999999977648258209228515625f);
    _115 = float4(_433.x, _433.y, _433.z, _115.w);
    _61.x = _126 * (-0.60000002384185791015625f);
    _61.x = (_Roughness * 1.60000002384185791015625f) + _61.x;
    _61.x *= _61.x;
    _61 = max(_61.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _196 = _61 * _61;
    float2 _469 = (_61 * _61) + (-1.0f).xx;
    _463 = float3(_469.x, _469.y, _463.z);
    _473 = _475;
    _477 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_473)];
    _126 = dot(_477, _477);
    _126 = rsqrt(_126);
    _507 = _126.xxx * _477;
    _512 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _518 = dot(_512, _512);
    _518 = rsqrt(_518);
    _524 = (_512 * _518.xxx) + _507;
    _512 = _518.xxx * _512;
    _518 = dot(_524, _524);
    _518 = rsqrt(_518);
    _524 = _518.xxx * _524;
    _518 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _518 = rsqrt(_518);
    _550 = _518.xxx * vs_TEXCOORD2;
    _518 = dot(_550, _524);
    _518 = clamp(_518, 0.0f, 1.0f);
    _518 *= _518;
    _518 = (_518 * _463.x) + 1.0f;
    _518 *= _518;
    _518 = (_518 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _518 = _196.x / _518;
    _580 = _61.x * 0.5f;
    _61.x = ((-_61.x) * 0.5f) + 1.0f;
    _591 = dot(_550, _512);
    _591 = clamp(_591, 0.0f, 1.0f);
    _597 = dot(-_550, _512);
    _597 = (_597 * 0.5f) + 0.20000000298023223876953125f;
    _597 = clamp(_597, 0.0f, 1.0f);
    _512 = _597.xxx * _LightColor0.xyz;
    _597 = (_591 * _61.x) + _580;
    _620 = dot(_550, _507);
    _620 = clamp(_620, 0.0f, 1.0f);
    _626 = _620 + 9.9999997473787516355514526367188e-05f;
    _626 = (_626 * _61.x) + _580;
    _597 = (_597 * _626) + 9.9999997473787516355514526367188e-06f;
    _597 = 0.25f / _597;
    _518 *= _597;
    _115.w = _591 * _518;
    _115 *= float4(1.7000000476837158203125f, 1.7000000476837158203125f, 1.7000000476837158203125f, 0.02199999988079071044921875f);
    _524 = _115.www * _LightColor0.xyz;
    _661.x = vs_TEXCOORD3.w;
    _661.y = vs_TEXCOORD4.w;
    _661.z = vs_TEXCOORD5.w;
    _676 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _684 = _661 / _676;
    _681 = float4(_684.x, _684.y, _684.z, _681.w);
    _681.z = dot(_681.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _695 = vs_TEXCOORD4.xyz / _676;
    _681.x = dot(_695, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _695 = vs_TEXCOORD5.xyz / _676;
    _681.y = dot(_695, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _518 = dot(_681.xyz, _681.xyz);
    _518 = sqrt(_518);
    _695 = _681.xyz / _518.xxx;
    _722 = 9.9999997473787516355514526367188e-05f < _518;
    float3 _727;
    if (_722)
    {
        _727 = _695;
    }
    else
    {
        _727 = float3(0.0f, 1.0f, 0.0f);
    }
    _695 = _727;
    _734 = _681.yyy * vs_TEXCOORD5.xyz;
    float3 _746 = (_681.xxx * vs_TEXCOORD4.xyz) + _734;
    _681 = float4(_746.x, _746.y, _681.z, _746.z);
    _661 = (_681.zzz * _661) + _681.xyw;
    _661 = (_661 * 0.5f.xxx) + _676;
    _661 = max(_661, 0.0f.xxx);
    _477 = (_477 * _126.xxx) + _695;
    _126 = dot(_477, _477);
    _126 = rsqrt(_126);
    _477 = _126.xxx * _477;
    _126 = dot(_550, _477);
    _126 = clamp(_126, 0.0f, 1.0f);
    _126 *= _126;
    _126 = (_126 * _463.x) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.x / _126;
    _196.x = dot(_550, _695);
    _196.x = clamp(_196.x, 0.0f, 1.0f);
    _518 = dot(-_550, _695);
    _518 = (_518 * 0.5f) + 0.20000000298023223876953125f;
    _518 = clamp(_518, 0.0f, 1.0f);
    _477 = (_661 * _518.xxx) + _512;
    _477 *= _Bright.xxx;
    _61.x = (_196.x * _61.x) + _580;
    _61.x = (_61.x * _626) + 9.9999997473787516355514526367188e-06f;
    _61.x = 0.25f / _61.x;
    _61.x *= _126;
    _61.x = _196.x * _61.x;
    _61.x *= 0.02199999988079071044921875f;
    _512 = (_661 * _61.xxx) + _524;
    _61.x = dot(-_507, _550);
    _61.x += _61.x;
    _507 = (_550 * (-_61.xxx)) + (-_507);
    _524.x = vs_TEXCOORD4.x;
    _524.y = vs_TEXCOORD5.x;
    _524.z = vs_TEXCOORD3.w;
    _524 *= 0.5f.xxx;
    _661.x = dot(_524, _507);
    _681 = float4(vs_TEXCOORD4.yw.x, _681.y, vs_TEXCOORD4.yw.y, _681.w);
    _681.y = vs_TEXCOORD5.y;
    float3 _913 = _681.xyz * 0.5f.xxx;
    _681 = float4(_913.x, _913.y, _913.z, _681.w);
    _661.y = dot(_681.xyz, _507);
    _695.x = vs_TEXCOORD4.z;
    _695 = float3(_695.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _695 *= 0.5f.xxx;
    _661.z = dot(_695, _507);
    _61.x = dot(_524, _524);
    _507.x = dot(_524, _550);
    _524.x = sqrt(_61.x);
    _61.x = dot(_681.xyz, _681.xyz);
    _507.y = dot(_681.xyz, _550);
    _507.z = dot(_695, _550);
    _61.y = dot(_695, _695);
    float2 _966 = sqrt(_61);
    _524 = float3(_524.x, _966.x, _966.y);
    _550 = max(_524, 9.9999997473787516355514526367188e-06f.xxx);
    _524 /= _676;
    _524 = min(_524, 1.0f.xxx);
    _661 /= _550;
    _507 /= _550;
    _507 = (_507 * 0.5f.xxx) + 0.5f.xxx;
    _507 = clamp(_507, 0.0f.xxx, 1.0f.xxx);
    _507 = log2(_507);
    _550 = (_661 * 0.5f.xxx) + 0.5f.xxx;
    _550 = clamp(_550, 0.0f.xxx, 1.0f.xxx);
    _550 = log2(_550);
    _661 = (_524 * 2.0f.xxx) + 1.0f.xxx;
    _550 *= _661;
    _507 *= _661;
    _507 = exp2(_507);
    _550 = exp2(_550);
    _661 = (-_524) + 1.0f.xxx;
    float3 _1020 = _524 + 1.0f.xxx;
    _681 = float4(_1020.x, _1020.y, _1020.z, _681.w);
    _524 = (_524 * 2.0f.xxx) + 2.0f.xxx;
    _661 /= _681.xyz;
    float3 _1032 = (-_661) + 1.0f.xxx;
    _681 = float4(_1032.x, _1032.y, _1032.z, _681.w);
    _524 *= _681.xyz;
    _550 = (_524 * _550) + _661;
    _507 = (_524 * _507) + _661;
    _507 *= _676;
    _524 = _550 * _676;
    _507 *= _Bright.xxx;
    _507 = max(_507, float3(float3(_MinLight, _MinLight, _MinLight)));
    _61.x = (-_620) + 1.0f;
    _126 = _620 * _620;
    _126 = (_126 * _463.y) + 1.0f;
    _126 *= _126;
    _126 = (_126 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _126 = _196.y / _126;
    _126 *= 0.02199999988079071044921875f;
    _126 = min(_126, 6.0f);
    _1101 = _61.x * _61.x;
    _1101 *= _1101;
    _1101 = _61.x * _1101;
    _1101 = (_1101 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _196.x = min(_1101, 0.2199999988079071044921875f);
    _196.x *= 0.300000011920928955078125f;
    _463 = _196.xxx * _524;
    _463 = (_463 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _512;
    _196.x = _Bright * 3.0f;
    _463 = _196.xxx * _463;
    _463 = min(_463, 4.0f.xxx);
    _512 = (_LightColor0.xyz * _591.xxx) + _507;
    _507 = max(_507, 0.119999997317790985107421875f.xxx);
    _507 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _507 *= 3.0f.xxx;
    _463 = (_115.xyz * _512) + _463;
    float3 _1187 = _115.xyz * _115.xyz;
    _115 = float4(_1187.x, _1187.y, _1187.z, _115.w);
    float3 _1193 = _477 * _115.xyz;
    _115 = float4(_1193.x, _1193.y, _1193.z, _115.w);
    float3 _1201 = (_115.xyz * 0.3499999940395355224609375f.xxx) + _463;
    _115 = float4(_1201.x, _1201.y, _1201.z, _115.w);
    float3 _1210 = (_507 * _126.xxx) + _115.xyz;
    _115 = float4(_1210.x, _1210.y, _1210.z, _115.w);
    _126 = _48 * 83.33333587646484375f;
    _126 = clamp(_126, 0.0f, 1.0f);
    _48 = abs(_48) * 11.111110687255859375f;
    _9.y = min(_48, 1.0f);
    _196.x = (_126 * (-2.0f)) + 3.0f;
    _126 *= _126;
    _9.w = _126 * _196.x;
    _196 = (_27.xy * (-2.0f).xx) + 3.0f.xx;
    float2 _1248 = _27.xy * _27.xy;
    _27 = float4(_1248.x, _1248.y, _27.z, _27.w);
    _27.x *= _196.x;
    _147.x = ((-_196.y) * _27.y) + 1.0f;
    _27.x = _147.x * _27.x;
    _9.x *= _27.x;
    _147.x = _61.x * _61.x;
    _61.x *= _147.x;
    _147.x = _61.x * 0.070000000298023223876953125f;
    _9.x = (_9.x * 0.5f) + _147.x;
    _147.x = (_9.y * (-2.0f)) + 3.0f;
    float2 _1310 = _9.xy * _9.wy;
    _9 = float4(_1310.x, _1310.y, _9.z, _9.w);
    _48 = ((-_147.x) * _9.y) + 1.0f;
    _147.x = _48 * _48;
    _9.x = (_147.x * 1.2999999523162841796875f) + _9.x;
    _196.x = dot(_HealColor.xyz, float3(0.300000011920928955078125f, 0.589999973773956298828125f, 0.10999999940395355224609375f));
    _463 = (_196.xxx * 1.14999997615814208984375f.xxx) + (-_HealColor.xyz);
    _463 = (float3(float3(_Soften, _Soften, _Soften)) * _463) + _HealColor.xyz;
    _477 = _463 * float3(float3(_Glow, _Glow, _Glow));
    _477 = _9.xxx * _477;
    float3 _1392 = (_115.xyz * _9.www) + _477;
    _115 = float4(_1392.x, _1392.y, _1392.z, _115.w);
    _477 = (-_463) + 1.0f.xxx;
    _463 = (_477 * 0.60000002384185791015625f.xxx) + _463;
    _463 *= float3(float3(_Glow, _Glow, _Glow));
    _9.x = _147.x * _147.x;
    _9.x *= _147.x;
    _147 = _9.xxx * _463;
    _147 = (_147 * 0.800000011920928955078125f.xxx) + _115.xyz;
    _147 += (-unity_FogColor.xyz);
    _9.x = vs_TEXCOORD6;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    float3 _1461 = (_9.xxx * _147) + unity_FogColor.xyz;
    _115 = float4(_1461.x, _1461.y, _1461.z, _115.w);
    _9.x = (-_Opacity) + 1.0f;
    _9.x = (_RegrowDense * _9.x) + _Opacity;
    _9.x = (_61.x * 0.449999988079071044921875f) + _9.x;
    _9.x = (_27.x * 0.3499999940395355224609375f) + _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x *= _9.w;
    _9.x = max(_48, _9.x);
    _115.w = min(_9.x, 1.0f);
    _1514 = _115;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    _475 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1514 = _1514;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
