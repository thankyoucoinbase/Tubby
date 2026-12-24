// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Gore Regrow Bone"
{
    Properties
    {
        _GoreNoiseTex ("Noise", 2D) = "gray" {}
        _Bright ("Brightness", Range(0.5, 3)) = 1
        _MinLight ("Never darker than", Range(0, 0.5)) = 0.05000000074505806
        _EyeGlint ("Glint toward the eye", Range(0, 1)) = 0.25
        _Color ("Bone", Color) = (0.800000011920929, 0.7400000095367432, 0.6000000238418579, 1)
        _EndColor ("Spongy ends", Color) = (0.6600000262260437, 0.550000011920929, 0.36000001430511475, 1)
        _Cartilage ("Cartilage", Color) = (0.7799999713897705, 0.800000011920929, 0.7799999713897705, 1)
        [HDR] _HealColor ("Healing glow", Color) = (0.25, 1, 0.5, 1)
        _Glow ("Glow strength", Range(0, 8)) = 1.2000000476837158
        _BoneGrown ("Grown", Range(0.3400000035762787, 1)) = 1
    }
    SubShader
    {
        Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
        Pass
        {
            Tags { "LIGHTMODE" = "FORWARDBASE" }
            Blend Off
            ColorMask RGBA
            ZTest LEqual
            ZWrite On
            Cull Back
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
    float4 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float3 io_TEXCOORD5 : TEXCOORD5;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float3 io_TEXCOORD5 : TEXCOORD5;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float3 io_TEXCOORD5 : TEXCOORD5;
    nointerpolation uint io_TEXCOORD6 : TEXCOORD6;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float3 io_TEXCOORD5 : TEXCOORD5;
    nointerpolation uint io_TEXCOORD6 : TEXCOORD6;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float3 io_TEXCOORD6 : TEXCOORD6;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float3 io_TEXCOORD6 : TEXCOORD6;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float3 io_TEXCOORD6 : TEXCOORD6;
    nointerpolation uint io_TEXCOORD7 : TEXCOORD7;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float3 io_TEXCOORD6 : TEXCOORD6;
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
    float _BoneGrown;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _36;
static float3 _178;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _320;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _178 : NORMAL;
    float2 _320 : TEXCOORD0;
};

static float3 _9;
static float _34;
static bool _51;
static bool _56;
static float4 _62;
static float _75;
static float4 _127;
static float4 _132;
static float _199;
static bool _229;
static float4 _274;

void vert_inner()
{
    _9.x = max(_BoneGrown, 0.3400000035762786865234375f);
    _9.x = min(_9.x, 1.0f);
    _34 = _36.y + (-0.17000000178813934326171875f);
    _34 *= 1.515151500701904296875f;
    _34 = clamp(_34, 0.0f, 1.0f);
    _51 = 0.17000000178813934326171875f >= _36.y;
    _56 = _36.y >= 0.829999983310699462890625f;
    _62.x = (-_9.x) + 1.0f;
    _62.x = (-_62.x) + _36.y;
    _75 = _9.x + (-0.3400000035762786865234375f);
    _34 = (_34 * _75) + 0.17000000178813934326171875f;
    float _86;
    if (_56)
    {
        _86 = _62.x;
    }
    else
    {
        _86 = _34;
    }
    _34 = _86;
    float _95;
    if (_51)
    {
        _95 = _36.y;
    }
    else
    {
        _95 = _34;
    }
    _34 = _95;
    _62 = _34.xxxx * transpose(unity_ObjectToWorld)[1];
    _62 = (transpose(unity_ObjectToWorld)[0] * _36.xxxx) + _62;
    _62 = (transpose(unity_ObjectToWorld)[2] * _36.zzzz) + _62;
    _127 = _62 + transpose(unity_ObjectToWorld)[3];
    _132 = _127.yyyy * transpose(unity_MatrixVP)[1];
    _132 = (transpose(unity_MatrixVP)[0] * _127.xxxx) + _132;
    _132 = (transpose(unity_MatrixVP)[2] * _127.zzzz) + _132;
    gl_Position = (transpose(unity_MatrixVP)[3] * _127.wwww) + _132;
    float3 _174 = (transpose(unity_ObjectToWorld)[3].xyz * _36.www) + _62.xyz;
    _62 = float4(_174.x, _174.y, _174.z, _62.w);
    _127.x = dot(_178, transpose(unity_WorldToObject)[0].xyz);
    _127.y = dot(_178, transpose(unity_WorldToObject)[1].xyz);
    _127.z = dot(_178, transpose(unity_WorldToObject)[2].xyz);
    _199 = dot(_127.xyz, _127.xyz);
    _199 = rsqrt(_199);
    float3 _211 = _199.xxx * _127.xyz;
    _127 = float4(_211.x, _211.y, _211.z, _127.w);
    vs_TEXCOORD5.z = _34 / _9.x;
    _9.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _229 = 1.0000000116860974230803549289703e-07f < _9.x;
    if (_229)
    {
        _9 = (_127.xyz * 0.0500000007450580596923828125f.xxx) + _62.xyz;
        _9 += (-_GlobalVolumeMin);
        _9 *= _GlobalVolumeInvSize;
        vs_TEXCOORD2 = _Volume0.SampleLevel(sampler_Volume0, _9, 0.0f);
        vs_TEXCOORD3 = _Volume1.SampleLevel(sampler_Volume1, _9, 0.0f);
        vs_TEXCOORD4 = _Volume2.SampleLevel(sampler_Volume2, _9, 0.0f);
    }
    else
    {
        _274 = float4(unity_SHAr.wz.x, _274.y, _274.z, unity_SHAr.wz.y);
        _274.y = unity_SHAg.w;
        _274.z = unity_SHAb.w;
        vs_TEXCOORD2 = _274;
        _274.x = unity_SHAr.x;
        _274 = float4(_274.x, unity_SHAg.xz.x, _274.z, unity_SHAg.xz.y);
        _274.z = unity_SHAb.x;
        vs_TEXCOORD3 = _274;
        _274.x = unity_SHAr.y;
        _274.y = unity_SHAg.y;
        _274 = float4(_274.x, _274.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _274;
    }
    vs_TEXCOORD0 = _62.xyz;
    vs_TEXCOORD1 = _127.xyz;
    vs_TEXCOORD5 = float3(_320.x, _320.y, vs_TEXCOORD5.z);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _36 = stage_input._36;
    _178 = stage_input._178;
    _320 = stage_input._320;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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
    float _BoneGrown;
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
static float4 _35;
static float3 _205;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _346;
static uint _351;

struct SPIRV_Cross_Input
{
    float4 _35 : POSITION;
    float3 _205 : NORMAL;
    float2 _346 : TEXCOORD0;
};

static float3 _9;
static float _33;
static bool _50;
static bool _55;
static float4 _61;
static float _74;
static int _103;
static float4 _133;
static float4 _138;
static float _225;
static bool _255;
static float4 _300;

void vert_inner()
{
    _9.x = max(_BoneGrown, 0.3400000035762786865234375f);
    _9.x = min(_9.x, 1.0f);
    _33 = _35.y + (-0.17000000178813934326171875f);
    _33 *= 1.515151500701904296875f;
    _33 = clamp(_33, 0.0f, 1.0f);
    _50 = 0.17000000178813934326171875f >= _35.y;
    _55 = _35.y >= 0.829999983310699462890625f;
    _61.x = (-_9.x) + 1.0f;
    _61.x = (-_61.x) + _35.y;
    _74 = _9.x + (-0.3400000035762786865234375f);
    _33 = (_33 * _74) + 0.17000000178813934326171875f;
    float _85;
    if (_55)
    {
        _85 = _61.x;
    }
    else
    {
        _85 = _33;
    }
    _33 = _85;
    float _94;
    if (_50)
    {
        _94 = _35.y;
    }
    else
    {
        _94 = _33;
    }
    _33 = _94;
    _103 = int(gl_ViewID) << 2;
    _61 = _33.xxxx * transpose(unity_ObjectToWorld)[1];
    _61 = (transpose(unity_ObjectToWorld)[0] * _35.xxxx) + _61;
    _61 = (transpose(unity_ObjectToWorld)[2] * _35.zzzz) + _61;
    _133 = _61 + transpose(unity_ObjectToWorld)[3];
    _138 = _133.yyyy * transpose(unity_StereoMatrixVP[uint(_103 + 1) / 4u])[uint(_103 + 1) % 4u];
    _138 = (transpose(unity_StereoMatrixVP[uint(_103) / 4u])[uint(_103) % 4u] * _133.xxxx) + _138;
    _138 = (transpose(unity_StereoMatrixVP[uint(_103 + 2) / 4u])[uint(_103 + 2) % 4u] * _133.zzzz) + _138;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_103 + 3) / 4u])[uint(_103 + 3) % 4u] * _133.wwww) + _138;
    float3 _201 = (transpose(unity_ObjectToWorld)[3].xyz * _35.www) + _61.xyz;
    _61 = float4(_201.x, _201.y, _201.z, _61.w);
    _133.x = dot(_205, transpose(unity_WorldToObject)[0].xyz);
    _133.y = dot(_205, transpose(unity_WorldToObject)[1].xyz);
    _133.z = dot(_205, transpose(unity_WorldToObject)[2].xyz);
    _225 = dot(_133.xyz, _133.xyz);
    _225 = rsqrt(_225);
    float3 _237 = _225.xxx * _133.xyz;
    _133 = float4(_237.x, _237.y, _237.z, _133.w);
    vs_TEXCOORD5.z = _33 / _9.x;
    _9.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _255 = 1.0000000116860974230803549289703e-07f < _9.x;
    if (_255)
    {
        _9 = (_133.xyz * 0.0500000007450580596923828125f.xxx) + _61.xyz;
        _9 += (-_GlobalVolumeMin);
        _9 *= _GlobalVolumeInvSize;
        vs_TEXCOORD2 = _Volume0.SampleLevel(sampler_Volume0, _9, 0.0f);
        vs_TEXCOORD3 = _Volume1.SampleLevel(sampler_Volume1, _9, 0.0f);
        vs_TEXCOORD4 = _Volume2.SampleLevel(sampler_Volume2, _9, 0.0f);
    }
    else
    {
        _300 = float4(unity_SHAr.wz.x, _300.y, _300.z, unity_SHAr.wz.y);
        _300.y = unity_SHAg.w;
        _300.z = unity_SHAb.w;
        vs_TEXCOORD2 = _300;
        _300.x = unity_SHAr.x;
        _300 = float4(_300.x, unity_SHAg.xz.x, _300.z, unity_SHAg.xz.y);
        _300.z = unity_SHAb.x;
        vs_TEXCOORD3 = _300;
        _300.x = unity_SHAr.y;
        _300.y = unity_SHAg.y;
        _300 = float4(_300.x, _300.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _300;
    }
    vs_TEXCOORD0 = _61.xyz;
    vs_TEXCOORD1 = _133.xyz;
    vs_TEXCOORD5 = float3(_346.x, _346.y, vs_TEXCOORD5.z);
    _351 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _35 = stage_input._35;
    _205 = stage_input._205;
    _346 = stage_input._346;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD6 = _351;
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
static const int _108 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _BoneGrown;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _42;
static float3 _194;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _345;

struct SPIRV_Cross_Input
{
    float4 _42 : POSITION;
    float3 _194 : NORMAL;
    float2 _345 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float _22;
static float _40;
static bool _57;
static bool _62;
static float _67;
static float _76;
static float4 _102;
static float4 _140;
static float4 _147;
static float3 _222;
static bool _254;
static float4 _299;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _22 = max(_BoneGrown, 0.3400000035762786865234375f);
    _22 = min(_22, 1.0f);
    _40 = _42.y + (-0.17000000178813934326171875f);
    _40 *= 1.515151500701904296875f;
    _40 = clamp(_40, 0.0f, 1.0f);
    _57 = 0.17000000178813934326171875f >= _42.y;
    _62 = _42.y >= 0.829999983310699462890625f;
    _67 = (-_22) + 1.0f;
    _67 = (-_67) + _42.y;
    _76 = _22 + (-0.3400000035762786865234375f);
    _40 = (_40 * _76) + 0.17000000178813934326171875f;
    _40 = _62 ? _67 : _40;
    float _90;
    if (_57)
    {
        _90 = _42.y;
    }
    else
    {
        _90 = _40;
    }
    _40 = _90;
    _8 = _8 << 3;
    _102 = _40.xxxx * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _102 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _42.xxxx) + _102;
    _102 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _42.zzzz) + _102;
    _140 = _102 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _147 = _140.yyyy * transpose(unity_MatrixVP)[1];
    _147 = (transpose(unity_MatrixVP)[0] * _140.xxxx) + _147;
    _147 = (transpose(unity_MatrixVP)[2] * _140.zzzz) + _147;
    gl_Position = (transpose(unity_MatrixVP)[3] * _140.wwww) + _147;
    float3 _190 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _42.www) + _102.xyz;
    _102 = float4(_190.x, _190.y, _190.z, _102.w);
    _140.x = dot(_194, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _140.y = dot(_194, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _140.z = dot(_194, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _222.x = dot(_140.xyz, _140.xyz);
    _222.x = rsqrt(_222.x);
    float3 _237 = _222.xxx * _140.xyz;
    _140 = float4(_237.x, _237.y, _237.z, _140.w);
    vs_TEXCOORD5.z = _40 / _22;
    _222.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _254 = 1.0000000116860974230803549289703e-07f < _222.x;
    if (_254)
    {
        _222 = (_140.xyz * 0.0500000007450580596923828125f.xxx) + _102.xyz;
        _222 += (-_GlobalVolumeMin);
        _222 *= _GlobalVolumeInvSize;
        vs_TEXCOORD2 = _Volume0.SampleLevel(sampler_Volume0, _222, 0.0f);
        vs_TEXCOORD3 = _Volume1.SampleLevel(sampler_Volume1, _222, 0.0f);
        vs_TEXCOORD4 = _Volume2.SampleLevel(sampler_Volume2, _222, 0.0f);
    }
    else
    {
        _299 = float4(unity_SHAr.wz.x, _299.y, _299.z, unity_SHAr.wz.y);
        _299.y = unity_SHAg.w;
        _299.z = unity_SHAb.w;
        vs_TEXCOORD2 = _299;
        _299.x = unity_SHAr.x;
        _299 = float4(_299.x, unity_SHAg.xz.x, _299.z, unity_SHAg.xz.y);
        _299.z = unity_SHAb.x;
        vs_TEXCOORD3 = _299;
        _299.x = unity_SHAr.y;
        _299.y = unity_SHAg.y;
        _299 = float4(_299.x, _299.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _299;
    }
    vs_TEXCOORD0 = _102.xyz;
    vs_TEXCOORD1 = _140.xyz;
    vs_TEXCOORD5 = float3(_345.x, _345.y, vs_TEXCOORD5.z);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _42 = stage_input._42;
    _194 = stage_input._194;
    _345 = stage_input._345;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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
static const int _114 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _BoneGrown;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _39;
static float3 _221;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _370;
static uint _375;

struct SPIRV_Cross_Input
{
    float4 _39 : POSITION;
    float3 _221 : NORMAL;
    float2 _370 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float _22;
static float _37;
static bool _55;
static bool _60;
static float _65;
static float _74;
static int _96;
static float4 _107;
static float4 _145;
static float4 _152;
static float3 _248;
static bool _280;
static float4 _324;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _22 = max(_BoneGrown, 0.3400000035762786865234375f);
    _22 = min(_22, 1.0f);
    _37 = _39.y + (-0.17000000178813934326171875f);
    _37 *= 1.515151500701904296875f;
    _37 = clamp(_37, 0.0f, 1.0f);
    _55 = 0.17000000178813934326171875f >= _39.y;
    _60 = _39.y >= 0.829999983310699462890625f;
    _65 = (-_22) + 1.0f;
    _65 = (-_65) + _39.y;
    _74 = _22 + (-0.3400000035762786865234375f);
    _37 = (_37 * _74) + 0.17000000178813934326171875f;
    _37 = _60 ? _65 : _37;
    float _88;
    if (_55)
    {
        _88 = _39.y;
    }
    else
    {
        _88 = _37;
    }
    _37 = _88;
    _96 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _107 = _37.xxxx * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _107 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _39.xxxx) + _107;
    _107 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _39.zzzz) + _107;
    _145 = _107 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _152 = _145.yyyy * transpose(unity_StereoMatrixVP[uint(_96 + 1) / 4u])[uint(_96 + 1) % 4u];
    _152 = (transpose(unity_StereoMatrixVP[uint(_96) / 4u])[uint(_96) % 4u] * _145.xxxx) + _152;
    _152 = (transpose(unity_StereoMatrixVP[uint(_96 + 2) / 4u])[uint(_96 + 2) % 4u] * _145.zzzz) + _152;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_96 + 3) / 4u])[uint(_96 + 3) % 4u] * _145.wwww) + _152;
    float3 _217 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _39.www) + _107.xyz;
    _107 = float4(_217.x, _217.y, _217.z, _107.w);
    _145.x = dot(_221, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _145.y = dot(_221, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _145.z = dot(_221, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _248.x = dot(_145.xyz, _145.xyz);
    _248.x = rsqrt(_248.x);
    float3 _263 = _248.xxx * _145.xyz;
    _145 = float4(_263.x, _263.y, _263.z, _145.w);
    vs_TEXCOORD5.z = _37 / _22;
    _248.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _280 = 1.0000000116860974230803549289703e-07f < _248.x;
    if (_280)
    {
        _248 = (_145.xyz * 0.0500000007450580596923828125f.xxx) + _107.xyz;
        _248 += (-_GlobalVolumeMin);
        _248 *= _GlobalVolumeInvSize;
        vs_TEXCOORD2 = _Volume0.SampleLevel(sampler_Volume0, _248, 0.0f);
        vs_TEXCOORD3 = _Volume1.SampleLevel(sampler_Volume1, _248, 0.0f);
        vs_TEXCOORD4 = _Volume2.SampleLevel(sampler_Volume2, _248, 0.0f);
    }
    else
    {
        _324 = float4(unity_SHAr.wz.x, _324.y, _324.z, unity_SHAr.wz.y);
        _324.y = unity_SHAg.w;
        _324.z = unity_SHAb.w;
        vs_TEXCOORD2 = _324;
        _324.x = unity_SHAr.x;
        _324 = float4(_324.x, unity_SHAg.xz.x, _324.z, unity_SHAg.xz.y);
        _324.z = unity_SHAb.x;
        vs_TEXCOORD3 = _324;
        _324.x = unity_SHAr.y;
        _324.y = unity_SHAg.y;
        _324 = float4(_324.x, _324.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _324;
    }
    vs_TEXCOORD0 = _107.xyz;
    vs_TEXCOORD1 = _145.xyz;
    vs_TEXCOORD5 = float3(_370.x, _370.y, vs_TEXCOORD5.z);
    _375 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _39 = stage_input._39;
    _221 = stage_input._221;
    _370 = stage_input._370;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD6 = _375;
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
    float _BoneGrown;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _36;
static float3 _173;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _349;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _173 : NORMAL;
    float2 _349 : TEXCOORD0;
};

static float3 _9;
static float _34;
static bool _51;
static bool _56;
static float4 _62;
static float _75;
static float4 _127;
static float4 _133;
static float _194;
static bool _224;
static float4 _270;
static float _309;

void vert_inner()
{
    _9.x = max(_BoneGrown, 0.3400000035762786865234375f);
    _9.x = min(_9.x, 1.0f);
    _34 = _36.y + (-0.17000000178813934326171875f);
    _34 *= 1.515151500701904296875f;
    _34 = clamp(_34, 0.0f, 1.0f);
    _51 = 0.17000000178813934326171875f >= _36.y;
    _56 = _36.y >= 0.829999983310699462890625f;
    _62.x = (-_9.x) + 1.0f;
    _62.x = (-_62.x) + _36.y;
    _75 = _9.x + (-0.3400000035762786865234375f);
    _34 = (_34 * _75) + 0.17000000178813934326171875f;
    float _86;
    if (_56)
    {
        _86 = _62.x;
    }
    else
    {
        _86 = _34;
    }
    _34 = _86;
    float _95;
    if (_51)
    {
        _95 = _36.y;
    }
    else
    {
        _95 = _34;
    }
    _34 = _95;
    _62 = _34.xxxx * transpose(unity_ObjectToWorld)[1];
    _62 = (transpose(unity_ObjectToWorld)[0] * _36.xxxx) + _62;
    _62 = (transpose(unity_ObjectToWorld)[2] * _36.zzzz) + _62;
    _127 = _62 + transpose(unity_ObjectToWorld)[3];
    _133 = _127.yyyy * transpose(unity_MatrixVP)[1];
    _133 = (transpose(unity_MatrixVP)[0] * _127.xxxx) + _133;
    _133 = (transpose(unity_MatrixVP)[2] * _127.zzzz) + _133;
    _127 = (transpose(unity_MatrixVP)[3] * _127.wwww) + _133;
    float3 _169 = (transpose(unity_ObjectToWorld)[3].xyz * _36.www) + _62.xyz;
    _62 = float4(_169.x, _169.y, _169.z, _62.w);
    _133.x = dot(_173, transpose(unity_WorldToObject)[0].xyz);
    _133.y = dot(_173, transpose(unity_WorldToObject)[1].xyz);
    _133.z = dot(_173, transpose(unity_WorldToObject)[2].xyz);
    _194 = dot(_133.xyz, _133.xyz);
    _194 = rsqrt(_194);
    float3 _206 = _194.xxx * _133.xyz;
    _133 = float4(_206.x, _206.y, _206.z, _133.w);
    vs_TEXCOORD5.z = _34 / _9.x;
    _9.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _224 = 1.0000000116860974230803549289703e-07f < _9.x;
    if (_224)
    {
        _9 = (_133.xyz * 0.0500000007450580596923828125f.xxx) + _62.xyz;
        _9 += (-_GlobalVolumeMin);
        _9 *= _GlobalVolumeInvSize;
        vs_TEXCOORD2 = _Volume0.SampleLevel(sampler_Volume0, _9, 0.0f);
        vs_TEXCOORD3 = _Volume1.SampleLevel(sampler_Volume1, _9, 0.0f);
        vs_TEXCOORD4 = _Volume2.SampleLevel(sampler_Volume2, _9, 0.0f);
    }
    else
    {
        _270 = float4(unity_SHAr.wz.x, _270.y, _270.z, unity_SHAr.wz.y);
        _270.y = unity_SHAg.w;
        _270.z = unity_SHAb.w;
        vs_TEXCOORD2 = _270;
        _270.x = unity_SHAr.x;
        _270 = float4(_270.x, unity_SHAg.xz.x, _270.z, unity_SHAg.xz.y);
        _270.z = unity_SHAb.x;
        vs_TEXCOORD3 = _270;
        _270.x = unity_SHAr.y;
        _270.y = unity_SHAg.y;
        _270 = float4(_270.x, _270.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _270;
    }
    _309 = _127.z / _ProjectionParams.y;
    _309 = (-_309) + 1.0f;
    _309 *= _ProjectionParams.z;
    _309 = max(_309, 0.0f);
    _309 *= unity_FogParams.x;
    _309 *= (-_309);
    vs_TEXCOORD6 = exp2(_309);
    gl_Position = _127;
    vs_TEXCOORD0 = _62.xyz;
    vs_TEXCOORD1 = _133.xyz;
    vs_TEXCOORD5 = float3(_349.x, _349.y, vs_TEXCOORD5.z);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _36 = stage_input._36;
    _173 = stage_input._173;
    _349 = stage_input._349;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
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
    float _BoneGrown;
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
static float4 _35;
static float3 _200;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _375;
static uint _380;

struct SPIRV_Cross_Input
{
    float4 _35 : POSITION;
    float3 _200 : NORMAL;
    float2 _375 : TEXCOORD0;
};

static float3 _9;
static float _33;
static bool _50;
static bool _55;
static float4 _61;
static float _74;
static int _103;
static float4 _133;
static float4 _139;
static float _220;
static bool _250;
static float4 _296;
static float _335;

void vert_inner()
{
    _9.x = max(_BoneGrown, 0.3400000035762786865234375f);
    _9.x = min(_9.x, 1.0f);
    _33 = _35.y + (-0.17000000178813934326171875f);
    _33 *= 1.515151500701904296875f;
    _33 = clamp(_33, 0.0f, 1.0f);
    _50 = 0.17000000178813934326171875f >= _35.y;
    _55 = _35.y >= 0.829999983310699462890625f;
    _61.x = (-_9.x) + 1.0f;
    _61.x = (-_61.x) + _35.y;
    _74 = _9.x + (-0.3400000035762786865234375f);
    _33 = (_33 * _74) + 0.17000000178813934326171875f;
    float _85;
    if (_55)
    {
        _85 = _61.x;
    }
    else
    {
        _85 = _33;
    }
    _33 = _85;
    float _94;
    if (_50)
    {
        _94 = _35.y;
    }
    else
    {
        _94 = _33;
    }
    _33 = _94;
    _103 = int(gl_ViewID) << 2;
    _61 = _33.xxxx * transpose(unity_ObjectToWorld)[1];
    _61 = (transpose(unity_ObjectToWorld)[0] * _35.xxxx) + _61;
    _61 = (transpose(unity_ObjectToWorld)[2] * _35.zzzz) + _61;
    _133 = _61 + transpose(unity_ObjectToWorld)[3];
    _139 = _133.yyyy * transpose(unity_StereoMatrixVP[uint(_103 + 1) / 4u])[uint(_103 + 1) % 4u];
    _139 = (transpose(unity_StereoMatrixVP[uint(_103) / 4u])[uint(_103) % 4u] * _133.xxxx) + _139;
    _139 = (transpose(unity_StereoMatrixVP[uint(_103 + 2) / 4u])[uint(_103 + 2) % 4u] * _133.zzzz) + _139;
    _133 = (transpose(unity_StereoMatrixVP[uint(_103 + 3) / 4u])[uint(_103 + 3) % 4u] * _133.wwww) + _139;
    float3 _196 = (transpose(unity_ObjectToWorld)[3].xyz * _35.www) + _61.xyz;
    _61 = float4(_196.x, _196.y, _196.z, _61.w);
    _139.x = dot(_200, transpose(unity_WorldToObject)[0].xyz);
    _139.y = dot(_200, transpose(unity_WorldToObject)[1].xyz);
    _139.z = dot(_200, transpose(unity_WorldToObject)[2].xyz);
    _220 = dot(_139.xyz, _139.xyz);
    _220 = rsqrt(_220);
    float3 _232 = _220.xxx * _139.xyz;
    _139 = float4(_232.x, _232.y, _232.z, _139.w);
    vs_TEXCOORD5.z = _33 / _9.x;
    _9.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _250 = 1.0000000116860974230803549289703e-07f < _9.x;
    if (_250)
    {
        _9 = (_139.xyz * 0.0500000007450580596923828125f.xxx) + _61.xyz;
        _9 += (-_GlobalVolumeMin);
        _9 *= _GlobalVolumeInvSize;
        vs_TEXCOORD2 = _Volume0.SampleLevel(sampler_Volume0, _9, 0.0f);
        vs_TEXCOORD3 = _Volume1.SampleLevel(sampler_Volume1, _9, 0.0f);
        vs_TEXCOORD4 = _Volume2.SampleLevel(sampler_Volume2, _9, 0.0f);
    }
    else
    {
        _296 = float4(unity_SHAr.wz.x, _296.y, _296.z, unity_SHAr.wz.y);
        _296.y = unity_SHAg.w;
        _296.z = unity_SHAb.w;
        vs_TEXCOORD2 = _296;
        _296.x = unity_SHAr.x;
        _296 = float4(_296.x, unity_SHAg.xz.x, _296.z, unity_SHAg.xz.y);
        _296.z = unity_SHAb.x;
        vs_TEXCOORD3 = _296;
        _296.x = unity_SHAr.y;
        _296.y = unity_SHAg.y;
        _296 = float4(_296.x, _296.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _296;
    }
    _335 = _133.z / _ProjectionParams.y;
    _335 = (-_335) + 1.0f;
    _335 *= _ProjectionParams.z;
    _335 = max(_335, 0.0f);
    _335 *= unity_FogParams.x;
    _335 *= (-_335);
    vs_TEXCOORD6 = exp2(_335);
    gl_Position = _133;
    vs_TEXCOORD0 = _61.xyz;
    vs_TEXCOORD1 = _139.xyz;
    vs_TEXCOORD5 = float3(_375.x, _375.y, vs_TEXCOORD5.z);
    _380 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _35 = stage_input._35;
    _200 = stage_input._200;
    _375 = stage_input._375;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD7 = _380;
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
static const int _108 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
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
    float _BoneGrown;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _42;
static float3 _188;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _373;

struct SPIRV_Cross_Input
{
    float4 _42 : POSITION;
    float3 _188 : NORMAL;
    float2 _373 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float _22;
static float _40;
static bool _57;
static bool _62;
static float _67;
static float _76;
static float4 _102;
static float4 _139;
static float4 _146;
static float3 _216;
static bool _248;
static float4 _294;
static float _333;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _22 = max(_BoneGrown, 0.3400000035762786865234375f);
    _22 = min(_22, 1.0f);
    _40 = _42.y + (-0.17000000178813934326171875f);
    _40 *= 1.515151500701904296875f;
    _40 = clamp(_40, 0.0f, 1.0f);
    _57 = 0.17000000178813934326171875f >= _42.y;
    _62 = _42.y >= 0.829999983310699462890625f;
    _67 = (-_22) + 1.0f;
    _67 = (-_67) + _42.y;
    _76 = _22 + (-0.3400000035762786865234375f);
    _40 = (_40 * _76) + 0.17000000178813934326171875f;
    _40 = _62 ? _67 : _40;
    float _90;
    if (_57)
    {
        _90 = _42.y;
    }
    else
    {
        _90 = _40;
    }
    _40 = _90;
    _8 = _8 << 3;
    _102 = _40.xxxx * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _102 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _42.xxxx) + _102;
    _102 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _42.zzzz) + _102;
    _139 = _102 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _146 = _139.yyyy * transpose(unity_MatrixVP)[1];
    _146 = (transpose(unity_MatrixVP)[0] * _139.xxxx) + _146;
    _146 = (transpose(unity_MatrixVP)[2] * _139.zzzz) + _146;
    _139 = (transpose(unity_MatrixVP)[3] * _139.wwww) + _146;
    float3 _184 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _42.www) + _102.xyz;
    _102 = float4(_184.x, _184.y, _184.z, _102.w);
    _146.x = dot(_188, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _146.y = dot(_188, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _146.z = dot(_188, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _216.x = dot(_146.xyz, _146.xyz);
    _216.x = rsqrt(_216.x);
    float3 _231 = _216.xxx * _146.xyz;
    _146 = float4(_231.x, _231.y, _231.z, _146.w);
    vs_TEXCOORD5.z = _40 / _22;
    _216.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _248 = 1.0000000116860974230803549289703e-07f < _216.x;
    if (_248)
    {
        _216 = (_146.xyz * 0.0500000007450580596923828125f.xxx) + _102.xyz;
        _216 += (-_GlobalVolumeMin);
        _216 *= _GlobalVolumeInvSize;
        vs_TEXCOORD2 = _Volume0.SampleLevel(sampler_Volume0, _216, 0.0f);
        vs_TEXCOORD3 = _Volume1.SampleLevel(sampler_Volume1, _216, 0.0f);
        vs_TEXCOORD4 = _Volume2.SampleLevel(sampler_Volume2, _216, 0.0f);
    }
    else
    {
        _294 = float4(unity_SHAr.wz.x, _294.y, _294.z, unity_SHAr.wz.y);
        _294.y = unity_SHAg.w;
        _294.z = unity_SHAb.w;
        vs_TEXCOORD2 = _294;
        _294.x = unity_SHAr.x;
        _294 = float4(_294.x, unity_SHAg.xz.x, _294.z, unity_SHAg.xz.y);
        _294.z = unity_SHAb.x;
        vs_TEXCOORD3 = _294;
        _294.x = unity_SHAr.y;
        _294.y = unity_SHAg.y;
        _294 = float4(_294.x, _294.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _294;
    }
    _333 = _139.z / _ProjectionParams.y;
    _333 = (-_333) + 1.0f;
    _333 *= _ProjectionParams.z;
    _333 = max(_333, 0.0f);
    _333 *= unity_FogParams.x;
    _333 *= (-_333);
    vs_TEXCOORD6 = exp2(_333);
    gl_Position = _139;
    vs_TEXCOORD0 = _102.xyz;
    vs_TEXCOORD1 = _146.xyz;
    vs_TEXCOORD5 = float3(_373.x, _373.y, vs_TEXCOORD5.z);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _42 = stage_input._42;
    _188 = stage_input._188;
    _373 = stage_input._373;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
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
static const int _114 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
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
    float _BoneGrown;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _39;
static float3 _215;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _399;
static uint _404;

struct SPIRV_Cross_Input
{
    float4 _39 : POSITION;
    float3 _215 : NORMAL;
    float2 _399 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float _22;
static float _37;
static bool _55;
static bool _60;
static float _65;
static float _74;
static int _96;
static float4 _107;
static float4 _145;
static float4 _152;
static float3 _242;
static bool _274;
static float4 _320;
static float _359;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _22 = max(_BoneGrown, 0.3400000035762786865234375f);
    _22 = min(_22, 1.0f);
    _37 = _39.y + (-0.17000000178813934326171875f);
    _37 *= 1.515151500701904296875f;
    _37 = clamp(_37, 0.0f, 1.0f);
    _55 = 0.17000000178813934326171875f >= _39.y;
    _60 = _39.y >= 0.829999983310699462890625f;
    _65 = (-_22) + 1.0f;
    _65 = (-_65) + _39.y;
    _74 = _22 + (-0.3400000035762786865234375f);
    _37 = (_37 * _74) + 0.17000000178813934326171875f;
    _37 = _60 ? _65 : _37;
    float _88;
    if (_55)
    {
        _88 = _39.y;
    }
    else
    {
        _88 = _37;
    }
    _37 = _88;
    _96 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _107 = _37.xxxx * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _107 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _39.xxxx) + _107;
    _107 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _39.zzzz) + _107;
    _145 = _107 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _152 = _145.yyyy * transpose(unity_StereoMatrixVP[uint(_96 + 1) / 4u])[uint(_96 + 1) % 4u];
    _152 = (transpose(unity_StereoMatrixVP[uint(_96) / 4u])[uint(_96) % 4u] * _145.xxxx) + _152;
    _152 = (transpose(unity_StereoMatrixVP[uint(_96 + 2) / 4u])[uint(_96 + 2) % 4u] * _145.zzzz) + _152;
    _145 = (transpose(unity_StereoMatrixVP[uint(_96 + 3) / 4u])[uint(_96 + 3) % 4u] * _145.wwww) + _152;
    float3 _211 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _39.www) + _107.xyz;
    _107 = float4(_211.x, _211.y, _211.z, _107.w);
    _152.x = dot(_215, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _152.y = dot(_215, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _152.z = dot(_215, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _242.x = dot(_152.xyz, _152.xyz);
    _242.x = rsqrt(_242.x);
    float3 _257 = _242.xxx * _152.xyz;
    _152 = float4(_257.x, _257.y, _257.z, _152.w);
    vs_TEXCOORD5.z = _37 / _22;
    _242.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _274 = 1.0000000116860974230803549289703e-07f < _242.x;
    if (_274)
    {
        _242 = (_152.xyz * 0.0500000007450580596923828125f.xxx) + _107.xyz;
        _242 += (-_GlobalVolumeMin);
        _242 *= _GlobalVolumeInvSize;
        vs_TEXCOORD2 = _Volume0.SampleLevel(sampler_Volume0, _242, 0.0f);
        vs_TEXCOORD3 = _Volume1.SampleLevel(sampler_Volume1, _242, 0.0f);
        vs_TEXCOORD4 = _Volume2.SampleLevel(sampler_Volume2, _242, 0.0f);
    }
    else
    {
        _320 = float4(unity_SHAr.wz.x, _320.y, _320.z, unity_SHAr.wz.y);
        _320.y = unity_SHAg.w;
        _320.z = unity_SHAb.w;
        vs_TEXCOORD2 = _320;
        _320.x = unity_SHAr.x;
        _320 = float4(_320.x, unity_SHAg.xz.x, _320.z, unity_SHAg.xz.y);
        _320.z = unity_SHAb.x;
        vs_TEXCOORD3 = _320;
        _320.x = unity_SHAr.y;
        _320.y = unity_SHAg.y;
        _320 = float4(_320.x, _320.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _320;
    }
    _359 = _145.z / _ProjectionParams.y;
    _359 = (-_359) + 1.0f;
    _359 *= _ProjectionParams.z;
    _359 = max(_359, 0.0f);
    _359 *= unity_FogParams.x;
    _359 *= (-_359);
    vs_TEXCOORD6 = exp2(_359);
    gl_Position = _145;
    vs_TEXCOORD0 = _107.xyz;
    vs_TEXCOORD1 = _152.xyz;
    vs_TEXCOORD5 = float3(_399.x, _399.y, vs_TEXCOORD5.z);
    _404 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _39 = stage_input._39;
    _215 = stage_input._215;
    _399 = stage_input._399;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD7 = _404;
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
    float _BoneGrown;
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
static float4 _36;
static float3 _178;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD2;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _382;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _178 : NORMAL;
    float2 _382 : TEXCOORD0;
};

static float3 _9;
static float _34;
static bool _51;
static bool _56;
static float4 _62;
static float _75;
static float4 _127;
static float4 _132;
static float _199;
static bool _229;
static float3 _265;
static float4 _337;

void vert_inner()
{
    _9.x = max(_BoneGrown, 0.3400000035762786865234375f);
    _9.x = min(_9.x, 1.0f);
    _34 = _36.y + (-0.17000000178813934326171875f);
    _34 *= 1.515151500701904296875f;
    _34 = clamp(_34, 0.0f, 1.0f);
    _51 = 0.17000000178813934326171875f >= _36.y;
    _56 = _36.y >= 0.829999983310699462890625f;
    _62.x = (-_9.x) + 1.0f;
    _62.x = (-_62.x) + _36.y;
    _75 = _9.x + (-0.3400000035762786865234375f);
    _34 = (_34 * _75) + 0.17000000178813934326171875f;
    float _86;
    if (_56)
    {
        _86 = _62.x;
    }
    else
    {
        _86 = _34;
    }
    _34 = _86;
    float _95;
    if (_51)
    {
        _95 = _36.y;
    }
    else
    {
        _95 = _34;
    }
    _34 = _95;
    _62 = _34.xxxx * transpose(unity_ObjectToWorld)[1];
    _62 = (transpose(unity_ObjectToWorld)[0] * _36.xxxx) + _62;
    _62 = (transpose(unity_ObjectToWorld)[2] * _36.zzzz) + _62;
    _127 = _62 + transpose(unity_ObjectToWorld)[3];
    _132 = _127.yyyy * transpose(unity_MatrixVP)[1];
    _132 = (transpose(unity_MatrixVP)[0] * _127.xxxx) + _132;
    _132 = (transpose(unity_MatrixVP)[2] * _127.zzzz) + _132;
    gl_Position = (transpose(unity_MatrixVP)[3] * _127.wwww) + _132;
    float3 _174 = (transpose(unity_ObjectToWorld)[3].xyz * _36.www) + _62.xyz;
    _62 = float4(_174.x, _174.y, _174.z, _62.w);
    _127.x = dot(_178, transpose(unity_WorldToObject)[0].xyz);
    _127.y = dot(_178, transpose(unity_WorldToObject)[1].xyz);
    _127.z = dot(_178, transpose(unity_WorldToObject)[2].xyz);
    _199 = dot(_127.xyz, _127.xyz);
    _199 = rsqrt(_199);
    float3 _211 = _199.xxx * _127.xyz;
    _127 = float4(_211.x, _211.y, _211.z, _127.w);
    vs_TEXCOORD5.z = _34 / _9.x;
    _9.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _229 = 1.0000000116860974230803549289703e-07f < _9.x;
    if (_229)
    {
        _9 = (_127.xyz * 0.0500000007450580596923828125f.xxx) + _62.xyz;
        _9 += (-_GlobalVolumeMin);
        _9 *= _GlobalVolumeInvSize;
        float3 _262 = _Volume0.SampleLevel(sampler_Volume0, _9, 0.0f).xyz;
        _132 = float4(_262.x, _262.y, _262.z, _132.w);
        _265 = _Volume1.SampleLevel(sampler_Volume1, _9, 0.0f).xyz;
        _265 = (_265 * 2.0f.xxx) + (-1.0f).xxx;
        _265 = _132.xyz * _265;
        float3 _285 = _265 + _265;
        vs_TEXCOORD3 = float4(_285.x, _285.y, _285.z, vs_TEXCOORD3.w);
        _265 = _Volume2.SampleLevel(sampler_Volume2, _9, 0.0f).xyz;
        _265 = (_265 * 2.0f.xxx) + (-1.0f).xxx;
        _265 = _132.xyz * _265;
        float3 _303 = _265 + _265;
        vs_TEXCOORD4 = float4(_303.x, _303.y, _303.z, vs_TEXCOORD4.w);
        _9 = _Volume3.SampleLevel(sampler_Volume3, _9, 0.0f).xyz;
        _9 = (_9 * 2.0f.xxx) + (-1.0f).xxx;
        _9 = _132.xyz * _9;
        _9 += _9;
        vs_TEXCOORD2 = float4(_132.xyz.x, _132.xyz.y, _132.xyz.z, vs_TEXCOORD2.w);
        vs_TEXCOORD2.w = _9.x;
        vs_TEXCOORD3.w = _9.y;
        vs_TEXCOORD4.w = _9.z;
    }
    else
    {
        _337 = float4(unity_SHAr.wz.x, _337.y, _337.z, unity_SHAr.wz.y);
        _337.y = unity_SHAg.w;
        _337.z = unity_SHAb.w;
        vs_TEXCOORD2 = _337;
        _337.x = unity_SHAr.x;
        _337 = float4(_337.x, unity_SHAg.xz.x, _337.z, unity_SHAg.xz.y);
        _337.z = unity_SHAb.x;
        vs_TEXCOORD3 = _337;
        _337.x = unity_SHAr.y;
        _337.y = unity_SHAg.y;
        _337 = float4(_337.x, _337.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _337;
    }
    vs_TEXCOORD0 = _62.xyz;
    vs_TEXCOORD1 = _127.xyz;
    vs_TEXCOORD5 = float3(_382.x, _382.y, vs_TEXCOORD5.z);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _36 = stage_input._36;
    _178 = stage_input._178;
    _382 = stage_input._382;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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
    float _BoneGrown;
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
static float4 _35;
static float3 _205;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD2;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _408;
static uint _413;

struct SPIRV_Cross_Input
{
    float4 _35 : POSITION;
    float3 _205 : NORMAL;
    float2 _408 : TEXCOORD0;
};

static float3 _9;
static float _33;
static bool _50;
static bool _55;
static float4 _61;
static float _74;
static int _103;
static float4 _133;
static float4 _138;
static float _225;
static bool _255;
static float3 _291;
static float4 _363;

void vert_inner()
{
    _9.x = max(_BoneGrown, 0.3400000035762786865234375f);
    _9.x = min(_9.x, 1.0f);
    _33 = _35.y + (-0.17000000178813934326171875f);
    _33 *= 1.515151500701904296875f;
    _33 = clamp(_33, 0.0f, 1.0f);
    _50 = 0.17000000178813934326171875f >= _35.y;
    _55 = _35.y >= 0.829999983310699462890625f;
    _61.x = (-_9.x) + 1.0f;
    _61.x = (-_61.x) + _35.y;
    _74 = _9.x + (-0.3400000035762786865234375f);
    _33 = (_33 * _74) + 0.17000000178813934326171875f;
    float _85;
    if (_55)
    {
        _85 = _61.x;
    }
    else
    {
        _85 = _33;
    }
    _33 = _85;
    float _94;
    if (_50)
    {
        _94 = _35.y;
    }
    else
    {
        _94 = _33;
    }
    _33 = _94;
    _103 = int(gl_ViewID) << 2;
    _61 = _33.xxxx * transpose(unity_ObjectToWorld)[1];
    _61 = (transpose(unity_ObjectToWorld)[0] * _35.xxxx) + _61;
    _61 = (transpose(unity_ObjectToWorld)[2] * _35.zzzz) + _61;
    _133 = _61 + transpose(unity_ObjectToWorld)[3];
    _138 = _133.yyyy * transpose(unity_StereoMatrixVP[uint(_103 + 1) / 4u])[uint(_103 + 1) % 4u];
    _138 = (transpose(unity_StereoMatrixVP[uint(_103) / 4u])[uint(_103) % 4u] * _133.xxxx) + _138;
    _138 = (transpose(unity_StereoMatrixVP[uint(_103 + 2) / 4u])[uint(_103 + 2) % 4u] * _133.zzzz) + _138;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_103 + 3) / 4u])[uint(_103 + 3) % 4u] * _133.wwww) + _138;
    float3 _201 = (transpose(unity_ObjectToWorld)[3].xyz * _35.www) + _61.xyz;
    _61 = float4(_201.x, _201.y, _201.z, _61.w);
    _133.x = dot(_205, transpose(unity_WorldToObject)[0].xyz);
    _133.y = dot(_205, transpose(unity_WorldToObject)[1].xyz);
    _133.z = dot(_205, transpose(unity_WorldToObject)[2].xyz);
    _225 = dot(_133.xyz, _133.xyz);
    _225 = rsqrt(_225);
    float3 _237 = _225.xxx * _133.xyz;
    _133 = float4(_237.x, _237.y, _237.z, _133.w);
    vs_TEXCOORD5.z = _33 / _9.x;
    _9.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _255 = 1.0000000116860974230803549289703e-07f < _9.x;
    if (_255)
    {
        _9 = (_133.xyz * 0.0500000007450580596923828125f.xxx) + _61.xyz;
        _9 += (-_GlobalVolumeMin);
        _9 *= _GlobalVolumeInvSize;
        float3 _288 = _Volume0.SampleLevel(sampler_Volume0, _9, 0.0f).xyz;
        _138 = float4(_288.x, _288.y, _288.z, _138.w);
        _291 = _Volume1.SampleLevel(sampler_Volume1, _9, 0.0f).xyz;
        _291 = (_291 * 2.0f.xxx) + (-1.0f).xxx;
        _291 = _138.xyz * _291;
        float3 _311 = _291 + _291;
        vs_TEXCOORD3 = float4(_311.x, _311.y, _311.z, vs_TEXCOORD3.w);
        _291 = _Volume2.SampleLevel(sampler_Volume2, _9, 0.0f).xyz;
        _291 = (_291 * 2.0f.xxx) + (-1.0f).xxx;
        _291 = _138.xyz * _291;
        float3 _329 = _291 + _291;
        vs_TEXCOORD4 = float4(_329.x, _329.y, _329.z, vs_TEXCOORD4.w);
        _9 = _Volume3.SampleLevel(sampler_Volume3, _9, 0.0f).xyz;
        _9 = (_9 * 2.0f.xxx) + (-1.0f).xxx;
        _9 = _138.xyz * _9;
        _9 += _9;
        vs_TEXCOORD2 = float4(_138.xyz.x, _138.xyz.y, _138.xyz.z, vs_TEXCOORD2.w);
        vs_TEXCOORD2.w = _9.x;
        vs_TEXCOORD3.w = _9.y;
        vs_TEXCOORD4.w = _9.z;
    }
    else
    {
        _363 = float4(unity_SHAr.wz.x, _363.y, _363.z, unity_SHAr.wz.y);
        _363.y = unity_SHAg.w;
        _363.z = unity_SHAb.w;
        vs_TEXCOORD2 = _363;
        _363.x = unity_SHAr.x;
        _363 = float4(_363.x, unity_SHAg.xz.x, _363.z, unity_SHAg.xz.y);
        _363.z = unity_SHAb.x;
        vs_TEXCOORD3 = _363;
        _363.x = unity_SHAr.y;
        _363.y = unity_SHAg.y;
        _363 = float4(_363.x, _363.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _363;
    }
    vs_TEXCOORD0 = _61.xyz;
    vs_TEXCOORD1 = _133.xyz;
    vs_TEXCOORD5 = float3(_408.x, _408.y, vs_TEXCOORD5.z);
    _413 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _35 = stage_input._35;
    _205 = stage_input._205;
    _408 = stage_input._408;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD6 = _413;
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
static const int _108 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_MatrixVP;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _BoneGrown;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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
static float4 _42;
static float3 _194;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD2;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _407;

struct SPIRV_Cross_Input
{
    float4 _42 : POSITION;
    float3 _194 : NORMAL;
    float2 _407 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float _22;
static float _40;
static bool _57;
static bool _62;
static float _67;
static float _76;
static float4 _102;
static float4 _140;
static float4 _147;
static float3 _222;
static bool _254;
static float3 _290;
static float4 _362;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _22 = max(_BoneGrown, 0.3400000035762786865234375f);
    _22 = min(_22, 1.0f);
    _40 = _42.y + (-0.17000000178813934326171875f);
    _40 *= 1.515151500701904296875f;
    _40 = clamp(_40, 0.0f, 1.0f);
    _57 = 0.17000000178813934326171875f >= _42.y;
    _62 = _42.y >= 0.829999983310699462890625f;
    _67 = (-_22) + 1.0f;
    _67 = (-_67) + _42.y;
    _76 = _22 + (-0.3400000035762786865234375f);
    _40 = (_40 * _76) + 0.17000000178813934326171875f;
    _40 = _62 ? _67 : _40;
    float _90;
    if (_57)
    {
        _90 = _42.y;
    }
    else
    {
        _90 = _40;
    }
    _40 = _90;
    _8 = _8 << 3;
    _102 = _40.xxxx * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _102 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _42.xxxx) + _102;
    _102 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _42.zzzz) + _102;
    _140 = _102 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _147 = _140.yyyy * transpose(unity_MatrixVP)[1];
    _147 = (transpose(unity_MatrixVP)[0] * _140.xxxx) + _147;
    _147 = (transpose(unity_MatrixVP)[2] * _140.zzzz) + _147;
    gl_Position = (transpose(unity_MatrixVP)[3] * _140.wwww) + _147;
    float3 _190 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _42.www) + _102.xyz;
    _102 = float4(_190.x, _190.y, _190.z, _102.w);
    _140.x = dot(_194, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _140.y = dot(_194, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _140.z = dot(_194, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _222.x = dot(_140.xyz, _140.xyz);
    _222.x = rsqrt(_222.x);
    float3 _237 = _222.xxx * _140.xyz;
    _140 = float4(_237.x, _237.y, _237.z, _140.w);
    vs_TEXCOORD5.z = _40 / _22;
    _222.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _254 = 1.0000000116860974230803549289703e-07f < _222.x;
    if (_254)
    {
        _222 = (_140.xyz * 0.0500000007450580596923828125f.xxx) + _102.xyz;
        _222 += (-_GlobalVolumeMin);
        _222 *= _GlobalVolumeInvSize;
        float3 _287 = _Volume0.SampleLevel(sampler_Volume0, _222, 0.0f).xyz;
        _147 = float4(_287.x, _287.y, _287.z, _147.w);
        _290 = _Volume1.SampleLevel(sampler_Volume1, _222, 0.0f).xyz;
        _290 = (_290 * 2.0f.xxx) + (-1.0f).xxx;
        _290 = _147.xyz * _290;
        float3 _310 = _290 + _290;
        vs_TEXCOORD3 = float4(_310.x, _310.y, _310.z, vs_TEXCOORD3.w);
        _290 = _Volume2.SampleLevel(sampler_Volume2, _222, 0.0f).xyz;
        _290 = (_290 * 2.0f.xxx) + (-1.0f).xxx;
        _290 = _147.xyz * _290;
        float3 _328 = _290 + _290;
        vs_TEXCOORD4 = float4(_328.x, _328.y, _328.z, vs_TEXCOORD4.w);
        _222 = _Volume3.SampleLevel(sampler_Volume3, _222, 0.0f).xyz;
        _222 = (_222 * 2.0f.xxx) + (-1.0f).xxx;
        _222 = _147.xyz * _222;
        _222 += _222;
        vs_TEXCOORD2 = float4(_147.xyz.x, _147.xyz.y, _147.xyz.z, vs_TEXCOORD2.w);
        vs_TEXCOORD2.w = _222.x;
        vs_TEXCOORD3.w = _222.y;
        vs_TEXCOORD4.w = _222.z;
    }
    else
    {
        _362 = float4(unity_SHAr.wz.x, _362.y, _362.z, unity_SHAr.wz.y);
        _362.y = unity_SHAg.w;
        _362.z = unity_SHAb.w;
        vs_TEXCOORD2 = _362;
        _362.x = unity_SHAr.x;
        _362 = float4(_362.x, unity_SHAg.xz.x, _362.z, unity_SHAg.xz.y);
        _362.z = unity_SHAb.x;
        vs_TEXCOORD3 = _362;
        _362.x = unity_SHAr.y;
        _362.y = unity_SHAg.y;
        _362 = float4(_362.x, _362.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _362;
    }
    vs_TEXCOORD0 = _102.xyz;
    vs_TEXCOORD1 = _140.xyz;
    vs_TEXCOORD5 = float3(_407.x, _407.y, vs_TEXCOORD5.z);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _42 = stage_input._42;
    _194 = stage_input._194;
    _407 = stage_input._407;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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
static const int _114 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer PortVertexGlobals
{
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _BoneGrown;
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
static float4 _39;
static float3 _221;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD2;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _432;
static uint _437;

struct SPIRV_Cross_Input
{
    float4 _39 : POSITION;
    float3 _221 : NORMAL;
    float2 _432 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float _22;
static float _37;
static bool _55;
static bool _60;
static float _65;
static float _74;
static int _96;
static float4 _107;
static float4 _145;
static float4 _152;
static float3 _248;
static bool _280;
static float3 _315;
static float4 _387;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _22 = max(_BoneGrown, 0.3400000035762786865234375f);
    _22 = min(_22, 1.0f);
    _37 = _39.y + (-0.17000000178813934326171875f);
    _37 *= 1.515151500701904296875f;
    _37 = clamp(_37, 0.0f, 1.0f);
    _55 = 0.17000000178813934326171875f >= _39.y;
    _60 = _39.y >= 0.829999983310699462890625f;
    _65 = (-_22) + 1.0f;
    _65 = (-_65) + _39.y;
    _74 = _22 + (-0.3400000035762786865234375f);
    _37 = (_37 * _74) + 0.17000000178813934326171875f;
    _37 = _60 ? _65 : _37;
    float _88;
    if (_55)
    {
        _88 = _39.y;
    }
    else
    {
        _88 = _37;
    }
    _37 = _88;
    _96 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _107 = _37.xxxx * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _107 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _39.xxxx) + _107;
    _107 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _39.zzzz) + _107;
    _145 = _107 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _152 = _145.yyyy * transpose(unity_StereoMatrixVP[uint(_96 + 1) / 4u])[uint(_96 + 1) % 4u];
    _152 = (transpose(unity_StereoMatrixVP[uint(_96) / 4u])[uint(_96) % 4u] * _145.xxxx) + _152;
    _152 = (transpose(unity_StereoMatrixVP[uint(_96 + 2) / 4u])[uint(_96 + 2) % 4u] * _145.zzzz) + _152;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_96 + 3) / 4u])[uint(_96 + 3) % 4u] * _145.wwww) + _152;
    float3 _217 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _39.www) + _107.xyz;
    _107 = float4(_217.x, _217.y, _217.z, _107.w);
    _145.x = dot(_221, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _145.y = dot(_221, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _145.z = dot(_221, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _248.x = dot(_145.xyz, _145.xyz);
    _248.x = rsqrt(_248.x);
    float3 _263 = _248.xxx * _145.xyz;
    _145 = float4(_263.x, _263.y, _263.z, _145.w);
    vs_TEXCOORD5.z = _37 / _22;
    _248.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _280 = 1.0000000116860974230803549289703e-07f < _248.x;
    if (_280)
    {
        _248 = (_145.xyz * 0.0500000007450580596923828125f.xxx) + _107.xyz;
        _248 += (-_GlobalVolumeMin);
        _248 *= _GlobalVolumeInvSize;
        float3 _312 = _Volume0.SampleLevel(sampler_Volume0, _248, 0.0f).xyz;
        _152 = float4(_312.x, _312.y, _312.z, _152.w);
        _315 = _Volume1.SampleLevel(sampler_Volume1, _248, 0.0f).xyz;
        _315 = (_315 * 2.0f.xxx) + (-1.0f).xxx;
        _315 = _152.xyz * _315;
        float3 _335 = _315 + _315;
        vs_TEXCOORD3 = float4(_335.x, _335.y, _335.z, vs_TEXCOORD3.w);
        _315 = _Volume2.SampleLevel(sampler_Volume2, _248, 0.0f).xyz;
        _315 = (_315 * 2.0f.xxx) + (-1.0f).xxx;
        _315 = _152.xyz * _315;
        float3 _353 = _315 + _315;
        vs_TEXCOORD4 = float4(_353.x, _353.y, _353.z, vs_TEXCOORD4.w);
        _248 = _Volume3.SampleLevel(sampler_Volume3, _248, 0.0f).xyz;
        _248 = (_248 * 2.0f.xxx) + (-1.0f).xxx;
        _248 = _152.xyz * _248;
        _248 += _248;
        vs_TEXCOORD2 = float4(_152.xyz.x, _152.xyz.y, _152.xyz.z, vs_TEXCOORD2.w);
        vs_TEXCOORD2.w = _248.x;
        vs_TEXCOORD3.w = _248.y;
        vs_TEXCOORD4.w = _248.z;
    }
    else
    {
        _387 = float4(unity_SHAr.wz.x, _387.y, _387.z, unity_SHAr.wz.y);
        _387.y = unity_SHAg.w;
        _387.z = unity_SHAb.w;
        vs_TEXCOORD2 = _387;
        _387.x = unity_SHAr.x;
        _387 = float4(_387.x, unity_SHAg.xz.x, _387.z, unity_SHAg.xz.y);
        _387.z = unity_SHAb.x;
        vs_TEXCOORD3 = _387;
        _387.x = unity_SHAr.y;
        _387.y = unity_SHAg.y;
        _387 = float4(_387.x, _387.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _387;
    }
    vs_TEXCOORD0 = _107.xyz;
    vs_TEXCOORD1 = _145.xyz;
    vs_TEXCOORD5 = float3(_432.x, _432.y, vs_TEXCOORD5.z);
    _437 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _39 = stage_input._39;
    _221 = stage_input._221;
    _432 = stage_input._432;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD6 = _437;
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
    float _BoneGrown;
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
static float4 _36;
static float3 _173;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD2;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _406;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float3 _173 : NORMAL;
    float2 _406 : TEXCOORD0;
};

static float3 _9;
static float _34;
static bool _51;
static bool _56;
static float4 _62;
static float _75;
static float4 _127;
static float4 _133;
static float _194;
static bool _224;
static float3 _250;
static float3 _259;
static float4 _328;
static float _366;

void vert_inner()
{
    _9.x = max(_BoneGrown, 0.3400000035762786865234375f);
    _9.x = min(_9.x, 1.0f);
    _34 = _36.y + (-0.17000000178813934326171875f);
    _34 *= 1.515151500701904296875f;
    _34 = clamp(_34, 0.0f, 1.0f);
    _51 = 0.17000000178813934326171875f >= _36.y;
    _56 = _36.y >= 0.829999983310699462890625f;
    _62.x = (-_9.x) + 1.0f;
    _62.x = (-_62.x) + _36.y;
    _75 = _9.x + (-0.3400000035762786865234375f);
    _34 = (_34 * _75) + 0.17000000178813934326171875f;
    float _86;
    if (_56)
    {
        _86 = _62.x;
    }
    else
    {
        _86 = _34;
    }
    _34 = _86;
    float _95;
    if (_51)
    {
        _95 = _36.y;
    }
    else
    {
        _95 = _34;
    }
    _34 = _95;
    _62 = _34.xxxx * transpose(unity_ObjectToWorld)[1];
    _62 = (transpose(unity_ObjectToWorld)[0] * _36.xxxx) + _62;
    _62 = (transpose(unity_ObjectToWorld)[2] * _36.zzzz) + _62;
    _127 = _62 + transpose(unity_ObjectToWorld)[3];
    _133 = _127.yyyy * transpose(unity_MatrixVP)[1];
    _133 = (transpose(unity_MatrixVP)[0] * _127.xxxx) + _133;
    _133 = (transpose(unity_MatrixVP)[2] * _127.zzzz) + _133;
    _127 = (transpose(unity_MatrixVP)[3] * _127.wwww) + _133;
    float3 _169 = (transpose(unity_ObjectToWorld)[3].xyz * _36.www) + _62.xyz;
    _62 = float4(_169.x, _169.y, _169.z, _62.w);
    _133.x = dot(_173, transpose(unity_WorldToObject)[0].xyz);
    _133.y = dot(_173, transpose(unity_WorldToObject)[1].xyz);
    _133.z = dot(_173, transpose(unity_WorldToObject)[2].xyz);
    _194 = dot(_133.xyz, _133.xyz);
    _194 = rsqrt(_194);
    float3 _206 = _194.xxx * _133.xyz;
    _133 = float4(_206.x, _206.y, _206.z, _133.w);
    vs_TEXCOORD5.z = _34 / _9.x;
    _9.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _224 = 1.0000000116860974230803549289703e-07f < _9.x;
    if (_224)
    {
        _9 = (_133.xyz * 0.0500000007450580596923828125f.xxx) + _62.xyz;
        _9 += (-_GlobalVolumeMin);
        _9 *= _GlobalVolumeInvSize;
        _250 = _Volume0.SampleLevel(sampler_Volume0, _9, 0.0f).xyz;
        _259 = _Volume1.SampleLevel(sampler_Volume1, _9, 0.0f).xyz;
        _259 = (_259 * 2.0f.xxx) + (-1.0f).xxx;
        _259 = _250 * _259;
        float3 _279 = _259 + _259;
        vs_TEXCOORD3 = float4(_279.x, _279.y, _279.z, vs_TEXCOORD3.w);
        _259 = _Volume2.SampleLevel(sampler_Volume2, _9, 0.0f).xyz;
        _259 = (_259 * 2.0f.xxx) + (-1.0f).xxx;
        _259 = _250 * _259;
        float3 _296 = _259 + _259;
        vs_TEXCOORD4 = float4(_296.x, _296.y, _296.z, vs_TEXCOORD4.w);
        _9 = _Volume3.SampleLevel(sampler_Volume3, _9, 0.0f).xyz;
        _9 = (_9 * 2.0f.xxx) + (-1.0f).xxx;
        _9 = _250 * _9;
        _9 += _9;
        vs_TEXCOORD2 = float4(_250.x, _250.y, _250.z, vs_TEXCOORD2.w);
        vs_TEXCOORD2.w = _9.x;
        vs_TEXCOORD3.w = _9.y;
        vs_TEXCOORD4.w = _9.z;
    }
    else
    {
        _328 = float4(unity_SHAr.wz.x, _328.y, _328.z, unity_SHAr.wz.y);
        _328.y = unity_SHAg.w;
        _328.z = unity_SHAb.w;
        vs_TEXCOORD2 = _328;
        _328.x = unity_SHAr.x;
        _328 = float4(_328.x, unity_SHAg.xz.x, _328.z, unity_SHAg.xz.y);
        _328.z = unity_SHAb.x;
        vs_TEXCOORD3 = _328;
        _328.x = unity_SHAr.y;
        _328.y = unity_SHAg.y;
        _328 = float4(_328.x, _328.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _328;
    }
    _366 = _127.z / _ProjectionParams.y;
    _366 = (-_366) + 1.0f;
    _366 *= _ProjectionParams.z;
    _366 = max(_366, 0.0f);
    _366 *= unity_FogParams.x;
    _366 *= (-_366);
    vs_TEXCOORD6 = exp2(_366);
    gl_Position = _127;
    vs_TEXCOORD0 = _62.xyz;
    vs_TEXCOORD1 = _133.xyz;
    vs_TEXCOORD5 = float3(_406.x, _406.y, vs_TEXCOORD5.z);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _36 = stage_input._36;
    _173 = stage_input._173;
    _406 = stage_input._406;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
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
    float _BoneGrown;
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
static float4 _35;
static float3 _200;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD2;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _432;
static uint _437;

struct SPIRV_Cross_Input
{
    float4 _35 : POSITION;
    float3 _200 : NORMAL;
    float2 _432 : TEXCOORD0;
};

static float3 _9;
static float _33;
static bool _50;
static bool _55;
static float4 _61;
static float _74;
static int _103;
static float4 _133;
static float4 _139;
static float _220;
static bool _250;
static float3 _276;
static float3 _285;
static float4 _354;
static float _392;

void vert_inner()
{
    _9.x = max(_BoneGrown, 0.3400000035762786865234375f);
    _9.x = min(_9.x, 1.0f);
    _33 = _35.y + (-0.17000000178813934326171875f);
    _33 *= 1.515151500701904296875f;
    _33 = clamp(_33, 0.0f, 1.0f);
    _50 = 0.17000000178813934326171875f >= _35.y;
    _55 = _35.y >= 0.829999983310699462890625f;
    _61.x = (-_9.x) + 1.0f;
    _61.x = (-_61.x) + _35.y;
    _74 = _9.x + (-0.3400000035762786865234375f);
    _33 = (_33 * _74) + 0.17000000178813934326171875f;
    float _85;
    if (_55)
    {
        _85 = _61.x;
    }
    else
    {
        _85 = _33;
    }
    _33 = _85;
    float _94;
    if (_50)
    {
        _94 = _35.y;
    }
    else
    {
        _94 = _33;
    }
    _33 = _94;
    _103 = int(gl_ViewID) << 2;
    _61 = _33.xxxx * transpose(unity_ObjectToWorld)[1];
    _61 = (transpose(unity_ObjectToWorld)[0] * _35.xxxx) + _61;
    _61 = (transpose(unity_ObjectToWorld)[2] * _35.zzzz) + _61;
    _133 = _61 + transpose(unity_ObjectToWorld)[3];
    _139 = _133.yyyy * transpose(unity_StereoMatrixVP[uint(_103 + 1) / 4u])[uint(_103 + 1) % 4u];
    _139 = (transpose(unity_StereoMatrixVP[uint(_103) / 4u])[uint(_103) % 4u] * _133.xxxx) + _139;
    _139 = (transpose(unity_StereoMatrixVP[uint(_103 + 2) / 4u])[uint(_103 + 2) % 4u] * _133.zzzz) + _139;
    _133 = (transpose(unity_StereoMatrixVP[uint(_103 + 3) / 4u])[uint(_103 + 3) % 4u] * _133.wwww) + _139;
    float3 _196 = (transpose(unity_ObjectToWorld)[3].xyz * _35.www) + _61.xyz;
    _61 = float4(_196.x, _196.y, _196.z, _61.w);
    _139.x = dot(_200, transpose(unity_WorldToObject)[0].xyz);
    _139.y = dot(_200, transpose(unity_WorldToObject)[1].xyz);
    _139.z = dot(_200, transpose(unity_WorldToObject)[2].xyz);
    _220 = dot(_139.xyz, _139.xyz);
    _220 = rsqrt(_220);
    float3 _232 = _220.xxx * _139.xyz;
    _139 = float4(_232.x, _232.y, _232.z, _139.w);
    vs_TEXCOORD5.z = _33 / _9.x;
    _9.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _250 = 1.0000000116860974230803549289703e-07f < _9.x;
    if (_250)
    {
        _9 = (_139.xyz * 0.0500000007450580596923828125f.xxx) + _61.xyz;
        _9 += (-_GlobalVolumeMin);
        _9 *= _GlobalVolumeInvSize;
        _276 = _Volume0.SampleLevel(sampler_Volume0, _9, 0.0f).xyz;
        _285 = _Volume1.SampleLevel(sampler_Volume1, _9, 0.0f).xyz;
        _285 = (_285 * 2.0f.xxx) + (-1.0f).xxx;
        _285 = _276 * _285;
        float3 _305 = _285 + _285;
        vs_TEXCOORD3 = float4(_305.x, _305.y, _305.z, vs_TEXCOORD3.w);
        _285 = _Volume2.SampleLevel(sampler_Volume2, _9, 0.0f).xyz;
        _285 = (_285 * 2.0f.xxx) + (-1.0f).xxx;
        _285 = _276 * _285;
        float3 _322 = _285 + _285;
        vs_TEXCOORD4 = float4(_322.x, _322.y, _322.z, vs_TEXCOORD4.w);
        _9 = _Volume3.SampleLevel(sampler_Volume3, _9, 0.0f).xyz;
        _9 = (_9 * 2.0f.xxx) + (-1.0f).xxx;
        _9 = _276 * _9;
        _9 += _9;
        vs_TEXCOORD2 = float4(_276.x, _276.y, _276.z, vs_TEXCOORD2.w);
        vs_TEXCOORD2.w = _9.x;
        vs_TEXCOORD3.w = _9.y;
        vs_TEXCOORD4.w = _9.z;
    }
    else
    {
        _354 = float4(unity_SHAr.wz.x, _354.y, _354.z, unity_SHAr.wz.y);
        _354.y = unity_SHAg.w;
        _354.z = unity_SHAb.w;
        vs_TEXCOORD2 = _354;
        _354.x = unity_SHAr.x;
        _354 = float4(_354.x, unity_SHAg.xz.x, _354.z, unity_SHAg.xz.y);
        _354.z = unity_SHAb.x;
        vs_TEXCOORD3 = _354;
        _354.x = unity_SHAr.y;
        _354.y = unity_SHAg.y;
        _354 = float4(_354.x, _354.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _354;
    }
    _392 = _133.z / _ProjectionParams.y;
    _392 = (-_392) + 1.0f;
    _392 *= _ProjectionParams.z;
    _392 = max(_392, 0.0f);
    _392 *= unity_FogParams.x;
    _392 *= (-_392);
    vs_TEXCOORD6 = exp2(_392);
    gl_Position = _133;
    vs_TEXCOORD0 = _61.xyz;
    vs_TEXCOORD1 = _139.xyz;
    vs_TEXCOORD5 = float3(_432.x, _432.y, vs_TEXCOORD5.z);
    _437 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _35 = stage_input._35;
    _200 = stage_input._200;
    _432 = stage_input._432;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD7 = _437;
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
static const int _108 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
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
    float _BoneGrown;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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
static float4 _42;
static float3 _188;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD2;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _430;

struct SPIRV_Cross_Input
{
    float4 _42 : POSITION;
    float3 _188 : NORMAL;
    float2 _430 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float _22;
static float _40;
static bool _57;
static bool _62;
static float _67;
static float _76;
static float4 _102;
static float4 _139;
static float4 _146;
static float3 _216;
static bool _248;
static float3 _274;
static float3 _283;
static float4 _352;
static float _390;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _22 = max(_BoneGrown, 0.3400000035762786865234375f);
    _22 = min(_22, 1.0f);
    _40 = _42.y + (-0.17000000178813934326171875f);
    _40 *= 1.515151500701904296875f;
    _40 = clamp(_40, 0.0f, 1.0f);
    _57 = 0.17000000178813934326171875f >= _42.y;
    _62 = _42.y >= 0.829999983310699462890625f;
    _67 = (-_22) + 1.0f;
    _67 = (-_67) + _42.y;
    _76 = _22 + (-0.3400000035762786865234375f);
    _40 = (_40 * _76) + 0.17000000178813934326171875f;
    _40 = _62 ? _67 : _40;
    float _90;
    if (_57)
    {
        _90 = _42.y;
    }
    else
    {
        _90 = _40;
    }
    _40 = _90;
    _8 = _8 << 3;
    _102 = _40.xxxx * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _102 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _42.xxxx) + _102;
    _102 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _42.zzzz) + _102;
    _139 = _102 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _146 = _139.yyyy * transpose(unity_MatrixVP)[1];
    _146 = (transpose(unity_MatrixVP)[0] * _139.xxxx) + _146;
    _146 = (transpose(unity_MatrixVP)[2] * _139.zzzz) + _146;
    _139 = (transpose(unity_MatrixVP)[3] * _139.wwww) + _146;
    float3 _184 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _42.www) + _102.xyz;
    _102 = float4(_184.x, _184.y, _184.z, _102.w);
    _146.x = dot(_188, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _146.y = dot(_188, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _146.z = dot(_188, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _216.x = dot(_146.xyz, _146.xyz);
    _216.x = rsqrt(_216.x);
    float3 _231 = _216.xxx * _146.xyz;
    _146 = float4(_231.x, _231.y, _231.z, _146.w);
    vs_TEXCOORD5.z = _40 / _22;
    _216.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _248 = 1.0000000116860974230803549289703e-07f < _216.x;
    if (_248)
    {
        _216 = (_146.xyz * 0.0500000007450580596923828125f.xxx) + _102.xyz;
        _216 += (-_GlobalVolumeMin);
        _216 *= _GlobalVolumeInvSize;
        _274 = _Volume0.SampleLevel(sampler_Volume0, _216, 0.0f).xyz;
        _283 = _Volume1.SampleLevel(sampler_Volume1, _216, 0.0f).xyz;
        _283 = (_283 * 2.0f.xxx) + (-1.0f).xxx;
        _283 = _274 * _283;
        float3 _303 = _283 + _283;
        vs_TEXCOORD3 = float4(_303.x, _303.y, _303.z, vs_TEXCOORD3.w);
        _283 = _Volume2.SampleLevel(sampler_Volume2, _216, 0.0f).xyz;
        _283 = (_283 * 2.0f.xxx) + (-1.0f).xxx;
        _283 = _274 * _283;
        float3 _320 = _283 + _283;
        vs_TEXCOORD4 = float4(_320.x, _320.y, _320.z, vs_TEXCOORD4.w);
        _216 = _Volume3.SampleLevel(sampler_Volume3, _216, 0.0f).xyz;
        _216 = (_216 * 2.0f.xxx) + (-1.0f).xxx;
        _216 = _274 * _216;
        _216 += _216;
        vs_TEXCOORD2 = float4(_274.x, _274.y, _274.z, vs_TEXCOORD2.w);
        vs_TEXCOORD2.w = _216.x;
        vs_TEXCOORD3.w = _216.y;
        vs_TEXCOORD4.w = _216.z;
    }
    else
    {
        _352 = float4(unity_SHAr.wz.x, _352.y, _352.z, unity_SHAr.wz.y);
        _352.y = unity_SHAg.w;
        _352.z = unity_SHAb.w;
        vs_TEXCOORD2 = _352;
        _352.x = unity_SHAr.x;
        _352 = float4(_352.x, unity_SHAg.xz.x, _352.z, unity_SHAg.xz.y);
        _352.z = unity_SHAb.x;
        vs_TEXCOORD3 = _352;
        _352.x = unity_SHAr.y;
        _352.y = unity_SHAg.y;
        _352 = float4(_352.x, _352.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _352;
    }
    _390 = _139.z / _ProjectionParams.y;
    _390 = (-_390) + 1.0f;
    _390 *= _ProjectionParams.z;
    _390 = max(_390, 0.0f);
    _390 *= unity_FogParams.x;
    _390 *= (-_390);
    vs_TEXCOORD6 = exp2(_390);
    gl_Position = _139;
    vs_TEXCOORD0 = _102.xyz;
    vs_TEXCOORD1 = _146.xyz;
    vs_TEXCOORD5 = float3(_430.x, _430.y, vs_TEXCOORD5.z);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _42 = stage_input._42;
    _188 = stage_input._188;
    _430 = stage_input._430;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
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
static const int _114 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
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
    float _BoneGrown;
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
static float4 _39;
static float3 _215;
static float3 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD2;
static float vs_TEXCOORD6;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float2 _456;
static uint _461;

struct SPIRV_Cross_Input
{
    float4 _39 : POSITION;
    float3 _215 : NORMAL;
    float2 _456 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float _22;
static float _37;
static bool _55;
static bool _60;
static float _65;
static float _74;
static int _96;
static float4 _107;
static float4 _145;
static float4 _152;
static float3 _242;
static bool _274;
static float3 _300;
static float3 _309;
static float4 _378;
static float _416;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _22 = max(_BoneGrown, 0.3400000035762786865234375f);
    _22 = min(_22, 1.0f);
    _37 = _39.y + (-0.17000000178813934326171875f);
    _37 *= 1.515151500701904296875f;
    _37 = clamp(_37, 0.0f, 1.0f);
    _55 = 0.17000000178813934326171875f >= _39.y;
    _60 = _39.y >= 0.829999983310699462890625f;
    _65 = (-_22) + 1.0f;
    _65 = (-_65) + _39.y;
    _74 = _22 + (-0.3400000035762786865234375f);
    _37 = (_37 * _74) + 0.17000000178813934326171875f;
    _37 = _60 ? _65 : _37;
    float _88;
    if (_55)
    {
        _88 = _39.y;
    }
    else
    {
        _88 = _37;
    }
    _37 = _88;
    _96 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _107 = _37.xxxx * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _107 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _39.xxxx) + _107;
    _107 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _39.zzzz) + _107;
    _145 = _107 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _152 = _145.yyyy * transpose(unity_StereoMatrixVP[uint(_96 + 1) / 4u])[uint(_96 + 1) % 4u];
    _152 = (transpose(unity_StereoMatrixVP[uint(_96) / 4u])[uint(_96) % 4u] * _145.xxxx) + _152;
    _152 = (transpose(unity_StereoMatrixVP[uint(_96 + 2) / 4u])[uint(_96 + 2) % 4u] * _145.zzzz) + _152;
    _145 = (transpose(unity_StereoMatrixVP[uint(_96 + 3) / 4u])[uint(_96 + 3) % 4u] * _145.wwww) + _152;
    float3 _211 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _39.www) + _107.xyz;
    _107 = float4(_211.x, _211.y, _211.z, _107.w);
    _152.x = dot(_215, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _152.y = dot(_215, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _152.z = dot(_215, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _242.x = dot(_152.xyz, _152.xyz);
    _242.x = rsqrt(_242.x);
    float3 _257 = _242.xxx * _152.xyz;
    _152 = float4(_257.x, _257.y, _257.z, _152.w);
    vs_TEXCOORD5.z = _37 / _22;
    _242.x = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _274 = 1.0000000116860974230803549289703e-07f < _242.x;
    if (_274)
    {
        _242 = (_152.xyz * 0.0500000007450580596923828125f.xxx) + _107.xyz;
        _242 += (-_GlobalVolumeMin);
        _242 *= _GlobalVolumeInvSize;
        _300 = _Volume0.SampleLevel(sampler_Volume0, _242, 0.0f).xyz;
        _309 = _Volume1.SampleLevel(sampler_Volume1, _242, 0.0f).xyz;
        _309 = (_309 * 2.0f.xxx) + (-1.0f).xxx;
        _309 = _300 * _309;
        float3 _329 = _309 + _309;
        vs_TEXCOORD3 = float4(_329.x, _329.y, _329.z, vs_TEXCOORD3.w);
        _309 = _Volume2.SampleLevel(sampler_Volume2, _242, 0.0f).xyz;
        _309 = (_309 * 2.0f.xxx) + (-1.0f).xxx;
        _309 = _300 * _309;
        float3 _346 = _309 + _309;
        vs_TEXCOORD4 = float4(_346.x, _346.y, _346.z, vs_TEXCOORD4.w);
        _242 = _Volume3.SampleLevel(sampler_Volume3, _242, 0.0f).xyz;
        _242 = (_242 * 2.0f.xxx) + (-1.0f).xxx;
        _242 = _300 * _242;
        _242 += _242;
        vs_TEXCOORD2 = float4(_300.x, _300.y, _300.z, vs_TEXCOORD2.w);
        vs_TEXCOORD2.w = _242.x;
        vs_TEXCOORD3.w = _242.y;
        vs_TEXCOORD4.w = _242.z;
    }
    else
    {
        _378 = float4(unity_SHAr.wz.x, _378.y, _378.z, unity_SHAr.wz.y);
        _378.y = unity_SHAg.w;
        _378.z = unity_SHAb.w;
        vs_TEXCOORD2 = _378;
        _378.x = unity_SHAr.x;
        _378 = float4(_378.x, unity_SHAg.xz.x, _378.z, unity_SHAg.xz.y);
        _378.z = unity_SHAb.x;
        vs_TEXCOORD3 = _378;
        _378.x = unity_SHAr.y;
        _378.y = unity_SHAg.y;
        _378 = float4(_378.x, _378.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD4 = _378;
    }
    _416 = _145.z / _ProjectionParams.y;
    _416 = (-_416) + 1.0f;
    _416 *= _ProjectionParams.z;
    _416 = max(_416, 0.0f);
    _416 *= unity_FogParams.x;
    _416 *= (-_416);
    vs_TEXCOORD6 = exp2(_416);
    gl_Position = _145;
    vs_TEXCOORD0 = _107.xyz;
    vs_TEXCOORD1 = _152.xyz;
    vs_TEXCOORD5 = float3(_456.x, _456.y, vs_TEXCOORD5.z);
    _461 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _39 = stage_input._39;
    _215 = stage_input._215;
    _456 = stage_input._456;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD7 = _461;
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
float4 _Color;
float4 _EndColor;
float4 _Cartilage;
float4 _HealColor;
float _Glow;
float _BoneGrown;

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 _1355;

struct SPIRV_Cross_Output
{
    float4 _1355 : SV_Target0;
};

static float4 _9;
static float4 _25;
static float4 _34;
static float3 _80;
static float2 _109;
static float3 _122;
static float3 _135;
static float _155;
static float4 _235;
static float4 _253;
static float _428;
static float _509;
static float2 _549;
static float3 _581;
static float3 _595;
static float3 _600;
static float3 _630;
static float _660;
static float _670;
static float _677;
static float _703;
static float _709;
static float3 _740;
static float3 _755;
static float4 _760;
static float3 _774;
static bool _803;
static float3 _815;
static float _1167;
static float _1181;
static bool _1300;

void frag_inner()
{
    float2 _22 = (vs_TEXCOORD5.xy * float2(0.2199999988079071044921875f, 0.300000011920928955078125f)) + 0.37000000476837158203125f.xx;
    _9 = float4(_22.x, _22.y, _9.z, _9.w);
    _25 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy);
    float2 _40 = _25.xx + float2(-0.550000011920928955078125f, -0.5f);
    _34 = float4(_40.x, _40.y, _34.z, _34.w);
    _9.x = _34.x * 4.0f;
    _34.x = (_34.y * 0.2199999988079071044921875f) + vs_TEXCOORD5.z;
    _34.x *= 2.94117641448974609375f;
    _34.x = clamp(_34.x, 0.0f, 1.0f);
    _9.x = _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _80.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _25.x = _9.x * _80.x;
    float2 _105 = vs_TEXCOORD5.xy * float2(0.89999997615814208984375f, 0.0500000007450580596923828125f);
    _80 = float3(_105.x, _105.y, _80.z);
    _109 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _80.xy).xw;
    _80.x = (_109.x * 0.20000000298023223876953125f) + 0.86000001430511474609375f;
    _122 = _80.xxx * _Color.xyz;
    float2 _144 = (_25.yw * float2(0.1599999964237213134765625f, 0.100000001490116119384765625f)) + float2(0.89999997615814208984375f, 0.920000016689300537109375f);
    _135 = float3(_144.x, _135.y, _144.y);
    float2 _152 = _25.xz * float2(0.60000002384185791015625f, 0.25f);
    _9 = float4(_152.x, _9.y, _152.y, _9.w);
    _155 = (_109.y * 0.75f) + _9.z;
    _155 += (-0.579999983310699462890625f);
    _155 *= 7.1428546905517578125f;
    _155 = clamp(_155, 0.0f, 1.0f);
    _80 = _135.xxx * _122;
    _122 = _9.xxx * _80;
    _80 = (_122 * float3(-0.069999992847442626953125f, -0.13999998569488525390625f, -0.300000011920928955078125f)) + _80;
    float2 _195 = (vs_TEXCOORD5.xy * float2(1.60000002384185791015625f, 2.400000095367431640625f)) + 0.10999999940395355224609375f.xx;
    _9 = float4(_195.x, _195.y, _9.z, _9.w);
    float2 _202 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xy;
    _25 = float4(_202.x, _202.y, _25.z, _25.w);
    _135.x = (_25.y * 0.300000011920928955078125f) + 0.800000011920928955078125f;
    _9.x = _25.x + (-0.62000000476837158203125f);
    _9.x *= 8.33333301544189453125f;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _122 = (_EndColor.xyz * _135.xxx) + (-_80);
    _235 = vs_TEXCOORD5.yyyy + float4(-0.07999999821186065673828125f, -0.800000011920928955078125f, -0.014999999664723873138427734375f, -0.954999983310699462890625f);
    _235 *= float4(8.33333301544189453125f, 8.33333301544189453125f, 33.333332061767578125f, 33.3332977294921875f);
    _235 = clamp(_235, 0.0f.xxxx, 1.0f.xxxx);
    _253 = (_235 * (-2.0f).xxxx) + 3.0f.xxxx;
    _235 *= _235;
    float2 _269 = ((-_253.xz) * _235.xz) + 1.0f.xx;
    _235 = float4(_269.x, _235.y, _269.y, _235.w);
    float2 _279 = (_253.yw * _235.yw) + _235.xz;
    _235 = float4(_279.x, _279.y, _235.z, _235.w);
    _135.x = _235.x * 0.75f;
    _80 = (_135.xxx * _122) + _80;
    _135.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _135.x;
    _9.x = _235.x * _9.x;
    _9.x *= 0.800000011920928955078125f;
    _122 = _9.xxx * _80;
    _80 = (_122 * float3(-0.58000004291534423828125f, -0.7599999904632568359375f, -0.84000003337860107421875f)) + _80;
    float3 _340 = (_Cartilage.xyz * _135.zzz) + (-_80);
    _9 = float4(_340.x, _340.y, _9.z, _340.z);
    float3 _349 = (_235.yyy * _9.xyw) + _80;
    _9 = float4(_349.x, _349.y, _9.z, _349.z);
    _80.x = (_34.x * (-2.0f)) + 3.0f;
    _34.x *= _34.x;
    _34.x = ((-_80.x) * _34.x) + 1.0f;
    _80.x = (_155 * (-2.0f)) + 3.0f;
    _155 *= _155;
    _155 *= _80.x;
    float2 _387 = vs_TEXCOORD5.zz + float2(-0.1500000059604644775390625f, -0.7200000286102294921875f);
    _80 = float3(_387.x, _387.y, _80.z);
    float2 _395 = _80.xy * float2(1.111111164093017578125f, 3.5714290142059326171875f);
    _80 = float3(_395.x, _395.y, _80.z);
    float2 _402 = clamp(_80.xy, 0.0f.xx, 1.0f.xx);
    _80 = float3(_402.x, _402.y, _80.z);
    float2 _410 = (_80.xy * (-2.0f).xx) + 3.0f.xx;
    _122 = float3(_410.x, _410.y, _122.z);
    float2 _417 = _80.xy * _80.xy;
    _80 = float3(_417.x, _417.y, _80.z);
    _80.x = ((-_122.x) * _80.x) + 1.0f;
    _428 = _80.y * _122.y;
    _155 *= _80.x;
    _80.x = (_155 * 0.5f) + _34.x;
    _80.x = clamp(_80.x, 0.0f, 1.0f);
    _155 *= 0.89999997615814208984375f;
    _155 = max(_155, _34.x);
    _155 = clamp(_155, 0.0f, 1.0f);
    float3 _467 = (_80.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _34 = float4(_467.x, _467.y, _34.z, _467.z);
    float3 _478 = (_34.xyw * 2.0f.xxx) + (-_9.xyw);
    _34 = float4(_478.x, _478.y, _34.z, _478.z);
    _122.x = _155 * 0.930000007152557373046875f;
    float3 _492 = (_122.xxx * _34.xyw) + _9.xyw;
    _9 = float4(_492.x, _492.y, _9.z, _492.z);
    _34.x = (_155 * 1.7999999523162841796875f) + 1.2000000476837158203125f;
    _80.x = _34.x * _Bright;
    _509 = (_235.x * 0.2000000178813934326171875f) + 0.4199999868869781494140625f;
    _122.x = (-_509) + 0.1599999964237213134765625f;
    _509 = (_235.y * _122.x) + _509;
    _122.x = (-_509) + 0.14000000059604644775390625f;
    _155 = (_155 * _122.x) + _509;
    _155 *= _155;
    float2 _546 = max(_155.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _122 = float3(_546.x, _546.y, _122.z);
    _549 = _122.xy * _122.xy;
    float2 _562 = (_122.xy * _122.xy) + (-1.0f).xx;
    _235 = float4(_562.x, _562.y, _235.z, _235.w);
    float3 _571 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _253 = float4(_571.x, _571.y, _571.z, _253.w);
    _155 = dot(_253.xyz, _253.xyz);
    _155 = rsqrt(_155);
    _581 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
    _509 = dot(_581, _581);
    _509 = rsqrt(_509);
    _595 = _509.xxx * _581;
    _600 = (_253.xyz * _155.xxx) + _595;
    float3 _612 = _155.xxx * _253.xyz;
    _253 = float4(_612.x, _612.y, _612.z, _253.w);
    _155 = dot(_600, _600);
    _155 = rsqrt(_155);
    _600 = _155.xxx * _600;
    _155 = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _155 = rsqrt(_155);
    _630 = _155.xxx * vs_TEXCOORD1;
    _155 = dot(_630, _600);
    _155 = clamp(_155, 0.0f, 1.0f);
    _155 *= _155;
    _155 = (_155 * _235.x) + 1.0f;
    _155 *= _155;
    _155 = (_155 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _155 = _549.x / _155;
    _660 = _122.x * 0.5f;
    _122.x = ((-_122.x) * 0.5f) + 1.0f;
    _670 = dot(_630, _253.xyz);
    _670 = clamp(_670, 0.0f, 1.0f);
    _677 = dot(-_630, _253.xyz);
    _677 = (_677 * 0.5f) + 0.20000000298023223876953125f;
    _677 = clamp(_677, 0.0f, 1.0f);
    float3 _694 = _677.xxx * _LightColor0.xyz;
    _253 = float4(_694.x, _694.y, _694.z, _253.w);
    _677 = (_670 * _122.x) + _660;
    _703 = dot(_630, _595);
    _703 = clamp(_703, 0.0f, 1.0f);
    _709 = _703 + 9.9999997473787516355514526367188e-05f;
    _709 = (_709 * _122.x) + _660;
    _677 = (_677 * _709) + 9.9999997473787516355514526367188e-06f;
    _677 = 0.25f / _677;
    _155 *= _677;
    _155 = _670 * _155;
    _155 *= 0.02199999988079071044921875f;
    _600 = _155.xxx * _LightColor0.xyz;
    _740.x = vs_TEXCOORD2.w;
    _740.y = vs_TEXCOORD3.w;
    _740.z = vs_TEXCOORD4.w;
    _755 = max(vs_TEXCOORD2.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _763 = _740 / _755;
    _760 = float4(_763.x, _763.y, _763.z, _760.w);
    _760.z = dot(_760.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _774 = vs_TEXCOORD3.xyz / _755;
    _760.x = dot(_774, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _774 = vs_TEXCOORD4.xyz / _755;
    _760.y = dot(_774, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _155 = dot(_760.xyz, _760.xyz);
    _155 = sqrt(_155);
    _774 = _760.xyz / _155.xxx;
    _803 = 9.9999997473787516355514526367188e-05f < _155;
    float3 _808;
    if (_803)
    {
        _808 = _774;
    }
    else
    {
        _808 = float3(0.0f, 1.0f, 0.0f);
    }
    _774 = _808;
    _815 = _760.yyy * vs_TEXCOORD4.xyz;
    float3 _827 = (_760.xxx * vs_TEXCOORD3.xyz) + _815;
    _760 = float4(_827.x, _827.y, _760.z, _827.z);
    _740 = (_760.zzz * _740) + _760.xyw;
    _740 = (_740 * 0.5f.xxx) + _755;
    _740 = max(_740, 0.0f.xxx);
    _581 = (_581 * _509.xxx) + _774;
    _155 = dot(_581, _581);
    _155 = rsqrt(_155);
    _581 = _155.xxx * _581;
    _155 = dot(_630, _581);
    _155 = clamp(_155, 0.0f, 1.0f);
    _155 *= _155;
    _155 = (_155 * _235.x) + 1.0f;
    _155 *= _155;
    _155 = (_155 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _155 = _549.x / _155;
    _509 = dot(_630, _774);
    _509 = clamp(_509, 0.0f, 1.0f);
    _549.x = dot(-_630, _774);
    _549.x = (_549.x * 0.5f) + 0.20000000298023223876953125f;
    _549.x = clamp(_549.x, 0.0f, 1.0f);
    float3 _908 = (_740 * _549.xxx) + _253.xyz;
    _253 = float4(_908.x, _908.y, _908.z, _253.w);
    float3 _916 = _253.xyz * _Bright.xxx;
    _253 = float4(_916.x, _916.y, _916.z, _253.w);
    _122.x = (_509 * _122.x) + _660;
    _122.x = (_122.x * _709) + 9.9999997473787516355514526367188e-06f;
    _122.x = 0.25f / _122.x;
    _155 *= _122.x;
    _155 = _509 * _155;
    _155 *= 0.02199999988079071044921875f;
    _122 = (_740 * _155.xxx) + _600;
    _155 = dot(-_595, _630);
    _155 += _155;
    _581 = (_630 * (-_155.xxx)) + (-_595);
    _595.x = vs_TEXCOORD3.x;
    _595.y = vs_TEXCOORD4.x;
    _595.z = vs_TEXCOORD2.w;
    _595 *= 0.5f.xxx;
    _600.x = dot(_595, _581);
    _740 = float3(vs_TEXCOORD3.yw.x, _740.y, vs_TEXCOORD3.yw.y);
    _740.y = vs_TEXCOORD4.y;
    _740 *= 0.5f.xxx;
    _600.y = dot(_740, _581);
    _760.x = vs_TEXCOORD3.z;
    _760 = float4(_760.x, vs_TEXCOORD4.zw.x, vs_TEXCOORD4.zw.y, _760.w);
    float3 _1003 = _760.xyz * 0.5f.xxx;
    _760 = float4(_1003.x, _1003.y, _1003.z, _760.w);
    _600.z = dot(_760.xyz, _581);
    _155 = dot(_595, _595);
    _581.x = dot(_595, _630);
    _595.x = sqrt(_155);
    _155 = dot(_740, _740);
    _581.y = dot(_740, _630);
    _581.z = dot(_760.xyz, _630);
    _509 = dot(_760.xyz, _760.xyz);
    _595.z = sqrt(_509);
    _595.y = sqrt(_155);
    _630 = max(_595, 9.9999997473787516355514526367188e-06f.xxx);
    _595 /= _755;
    _595 = min(_595, 1.0f.xxx);
    _600 /= _630;
    _581 /= _630;
    _581 = (_581 * 0.5f.xxx) + 0.5f.xxx;
    _581 = clamp(_581, 0.0f.xxx, 1.0f.xxx);
    _581 = log2(_581);
    _600 = (_600 * 0.5f.xxx) + 0.5f.xxx;
    _600 = clamp(_600, 0.0f.xxx, 1.0f.xxx);
    _600 = log2(_600);
    _630 = (_595 * 2.0f.xxx) + 1.0f.xxx;
    _600 *= _630;
    _581 *= _630;
    _581 = exp2(_581);
    _600 = exp2(_600);
    _630 = (-_595) + 1.0f.xxx;
    _740 = _595 + 1.0f.xxx;
    _595 = (_595 * 2.0f.xxx) + 2.0f.xxx;
    _630 /= _740;
    _740 = (-_630) + 1.0f.xxx;
    _595 *= _740;
    _600 = (_595 * _600) + _630;
    _581 = (_595 * _581) + _630;
    _581 *= _755;
    _595 = _600 * _755;
    _581 *= _Bright.xxx;
    _581 = max(_581, float3(float3(_MinLight, _MinLight, _MinLight)));
    _155 = (-_703) + 1.0f;
    _509 = _703 * _703;
    _509 = (_509 * _235.y) + 1.0f;
    _509 *= _509;
    _509 = (_509 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _509 = _549.y / _509;
    _509 *= 0.02199999988079071044921875f;
    _509 = min(_509, 6.0f);
    _1167 = _155 * _155;
    _1167 *= _1167;
    _1167 = _155 * _1167;
    _1167 = (_1167 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _1181 = min(_1167, 0.2199999988079071044921875f);
    _1181 *= 0.300000011920928955078125f;
    float3 _1189 = _1181.xxx * _595;
    _235 = float4(_1189.x, _1189.y, _235.z, _1189.z);
    _122 = (_235.xyw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _122;
    _122 = _80.xxx * _122;
    _122 = min(_122, 4.0f.xxx);
    float3 _1213 = (_LightColor0.xyz * _670.xxx) + _581;
    _235 = float4(_1213.x, _1213.y, _1213.z, _235.w);
    _581 = max(_581, 0.119999997317790985107421875f.xxx);
    _581 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _581 = _34.xxx * _581;
    _122 = (_9.xyw * _235.xyz) + _122;
    float3 _1248 = _9.xyw * _9.xyw;
    _9 = float4(_1248.x, _1248.y, _9.z, _1248.z);
    float3 _1255 = _253.xyz * _9.xyw;
    _9 = float4(_1255.x, _1255.y, _9.z, _1255.z);
    float3 _1264 = (_9.xyw * 0.3499999940395355224609375f.xxx) + _122;
    _9 = float4(_1264.x, _1264.y, _9.z, _1264.z);
    float3 _1273 = (_581 * _509.xxx) + _9.xyw;
    _9 = float4(_1273.x, _1273.y, _9.z, _1273.z);
    _34.x = vs_TEXCOORD5.z * 9.0f;
    _34.x = (_Time.y * 6.0f) + (-_34.x);
    _34.x = sin(_34.x);
    _34.x = (_34.x * 0.4000000059604644775390625f) + 0.60000002384185791015625f;
    _1300 = 0.99500000476837158203125f >= _BoneGrown;
    _80.x = float(_1300);
    _80.x *= _428;
    _428 = _155 * _155;
    _155 *= _428;
    _428 = _155 * 0.0599999986588954925537109375f;
    _155 = (_155 * 0.60000002384185791015625f) + 0.3499999940395355224609375f;
    _155 = (_80.x * _155) + _428;
    _80 = _HealColor.xyz * _Glow.xxx;
    _80 = _155.xxx * _80;
    float3 _1351 = (_80 * _34.xxx) + _9.xyw;
    _9 = float4(_1351.x, _1351.y, _1351.z, _9.w);
    _1355 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _1355.w);
    _1355.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1355 = _1355;
    return stage_output;
}
#elif PORT_FS == 1
float4 _Time;
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float4 _Color;
float4 _EndColor;
float4 _Cartilage;
float4 _HealColor;
float _Glow;
float _BoneGrown;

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

static float3 vs_TEXCOORD5;
static uint _568;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 _1376;

struct SPIRV_Cross_Output
{
    float4 _1376 : SV_Target0;
};

static float4 _9;
static float4 _25;
static float4 _34;
static float3 _80;
static float2 _109;
static float3 _122;
static float3 _135;
static float _155;
static float4 _235;
static float4 _253;
static float _428;
static float _509;
static float2 _549;
static uint _566;
static float3 _602;
static float3 _608;
static float3 _621;
static float3 _647;
static float _677;
static float _687;
static float _693;
static float _716;
static float _722;
static float3 _753;
static float3 _768;
static float4 _773;
static float3 _787;
static bool _816;
static float3 _828;
static float _1188;
static float _1202;
static bool _1321;

void frag_inner()
{
    float2 _22 = (vs_TEXCOORD5.xy * float2(0.2199999988079071044921875f, 0.300000011920928955078125f)) + 0.37000000476837158203125f.xx;
    _9 = float4(_22.x, _22.y, _9.z, _9.w);
    _25 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy);
    float2 _40 = _25.xx + float2(-0.550000011920928955078125f, -0.5f);
    _34 = float4(_40.x, _40.y, _34.z, _34.w);
    _9.x = _34.x * 4.0f;
    _34.x = (_34.y * 0.2199999988079071044921875f) + vs_TEXCOORD5.z;
    _34.x *= 2.94117641448974609375f;
    _34.x = clamp(_34.x, 0.0f, 1.0f);
    _9.x = _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _80.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _25.x = _9.x * _80.x;
    float2 _105 = vs_TEXCOORD5.xy * float2(0.89999997615814208984375f, 0.0500000007450580596923828125f);
    _80 = float3(_105.x, _105.y, _80.z);
    _109 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _80.xy).xw;
    _80.x = (_109.x * 0.20000000298023223876953125f) + 0.86000001430511474609375f;
    _122 = _80.xxx * _Color.xyz;
    float2 _144 = (_25.yw * float2(0.1599999964237213134765625f, 0.100000001490116119384765625f)) + float2(0.89999997615814208984375f, 0.920000016689300537109375f);
    _135 = float3(_144.x, _135.y, _144.y);
    float2 _152 = _25.xz * float2(0.60000002384185791015625f, 0.25f);
    _9 = float4(_152.x, _9.y, _152.y, _9.w);
    _155 = (_109.y * 0.75f) + _9.z;
    _155 += (-0.579999983310699462890625f);
    _155 *= 7.1428546905517578125f;
    _155 = clamp(_155, 0.0f, 1.0f);
    _80 = _135.xxx * _122;
    _122 = _9.xxx * _80;
    _80 = (_122 * float3(-0.069999992847442626953125f, -0.13999998569488525390625f, -0.300000011920928955078125f)) + _80;
    float2 _195 = (vs_TEXCOORD5.xy * float2(1.60000002384185791015625f, 2.400000095367431640625f)) + 0.10999999940395355224609375f.xx;
    _9 = float4(_195.x, _195.y, _9.z, _9.w);
    float2 _202 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xy;
    _25 = float4(_202.x, _202.y, _25.z, _25.w);
    _135.x = (_25.y * 0.300000011920928955078125f) + 0.800000011920928955078125f;
    _9.x = _25.x + (-0.62000000476837158203125f);
    _9.x *= 8.33333301544189453125f;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _122 = (_EndColor.xyz * _135.xxx) + (-_80);
    _235 = vs_TEXCOORD5.yyyy + float4(-0.07999999821186065673828125f, -0.800000011920928955078125f, -0.014999999664723873138427734375f, -0.954999983310699462890625f);
    _235 *= float4(8.33333301544189453125f, 8.33333301544189453125f, 33.333332061767578125f, 33.3332977294921875f);
    _235 = clamp(_235, 0.0f.xxxx, 1.0f.xxxx);
    _253 = (_235 * (-2.0f).xxxx) + 3.0f.xxxx;
    _235 *= _235;
    float2 _269 = ((-_253.xz) * _235.xz) + 1.0f.xx;
    _235 = float4(_269.x, _235.y, _269.y, _235.w);
    float2 _279 = (_253.yw * _235.yw) + _235.xz;
    _235 = float4(_279.x, _279.y, _235.z, _235.w);
    _135.x = _235.x * 0.75f;
    _80 = (_135.xxx * _122) + _80;
    _135.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _135.x;
    _9.x = _235.x * _9.x;
    _9.x *= 0.800000011920928955078125f;
    _122 = _9.xxx * _80;
    _80 = (_122 * float3(-0.58000004291534423828125f, -0.7599999904632568359375f, -0.84000003337860107421875f)) + _80;
    float3 _340 = (_Cartilage.xyz * _135.zzz) + (-_80);
    _9 = float4(_340.x, _340.y, _9.z, _340.z);
    float3 _349 = (_235.yyy * _9.xyw) + _80;
    _9 = float4(_349.x, _349.y, _9.z, _349.z);
    _80.x = (_34.x * (-2.0f)) + 3.0f;
    _34.x *= _34.x;
    _34.x = ((-_80.x) * _34.x) + 1.0f;
    _80.x = (_155 * (-2.0f)) + 3.0f;
    _155 *= _155;
    _155 *= _80.x;
    float2 _387 = vs_TEXCOORD5.zz + float2(-0.1500000059604644775390625f, -0.7200000286102294921875f);
    _80 = float3(_387.x, _387.y, _80.z);
    float2 _395 = _80.xy * float2(1.111111164093017578125f, 3.5714290142059326171875f);
    _80 = float3(_395.x, _395.y, _80.z);
    float2 _402 = clamp(_80.xy, 0.0f.xx, 1.0f.xx);
    _80 = float3(_402.x, _402.y, _80.z);
    float2 _410 = (_80.xy * (-2.0f).xx) + 3.0f.xx;
    _122 = float3(_410.x, _410.y, _122.z);
    float2 _417 = _80.xy * _80.xy;
    _80 = float3(_417.x, _417.y, _80.z);
    _80.x = ((-_122.x) * _80.x) + 1.0f;
    _428 = _80.y * _122.y;
    _155 *= _80.x;
    _80.x = (_155 * 0.5f) + _34.x;
    _80.x = clamp(_80.x, 0.0f, 1.0f);
    _155 *= 0.89999997615814208984375f;
    _155 = max(_155, _34.x);
    _155 = clamp(_155, 0.0f, 1.0f);
    float3 _467 = (_80.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _34 = float4(_467.x, _467.y, _34.z, _467.z);
    float3 _478 = (_34.xyw * 2.0f.xxx) + (-_9.xyw);
    _34 = float4(_478.x, _478.y, _34.z, _478.z);
    _122.x = _155 * 0.930000007152557373046875f;
    float3 _492 = (_122.xxx * _34.xyw) + _9.xyw;
    _9 = float4(_492.x, _492.y, _9.z, _492.z);
    _34.x = (_155 * 1.7999999523162841796875f) + 1.2000000476837158203125f;
    _80.x = _34.x * _Bright;
    _509 = (_235.x * 0.2000000178813934326171875f) + 0.4199999868869781494140625f;
    _122.x = (-_509) + 0.1599999964237213134765625f;
    _509 = (_235.y * _122.x) + _509;
    _122.x = (-_509) + 0.14000000059604644775390625f;
    _155 = (_155 * _122.x) + _509;
    _155 *= _155;
    float2 _546 = max(_155.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _122 = float3(_546.x, _546.y, _122.z);
    _549 = _122.xy * _122.xy;
    float2 _562 = (_122.xy * _122.xy) + (-1.0f).xx;
    _235 = float4(_562.x, _562.y, _235.z, _235.w);
    _566 = _568;
    float3 _592 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[int(_566)];
    _253 = float4(_592.x, _592.y, _592.z, _253.w);
    _155 = dot(_253.xyz, _253.xyz);
    _155 = rsqrt(_155);
    _602 = _155.xxx * _253.xyz;
    _608 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _509 = dot(_608, _608);
    _509 = rsqrt(_509);
    _621 = (_608 * _509.xxx) + _602;
    _608 = _509.xxx * _608;
    _509 = dot(_621, _621);
    _509 = rsqrt(_509);
    _621 = _509.xxx * _621;
    _509 = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _509 = rsqrt(_509);
    _647 = _509.xxx * vs_TEXCOORD1;
    _509 = dot(_647, _621);
    _509 = clamp(_509, 0.0f, 1.0f);
    _509 *= _509;
    _509 = (_509 * _235.x) + 1.0f;
    _509 *= _509;
    _509 = (_509 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _509 = _549.x / _509;
    _677 = _122.x * 0.5f;
    _122.x = ((-_122.x) * 0.5f) + 1.0f;
    _687 = dot(_647, _608);
    _687 = clamp(_687, 0.0f, 1.0f);
    _693 = dot(-_647, _608);
    _693 = (_693 * 0.5f) + 0.20000000298023223876953125f;
    _693 = clamp(_693, 0.0f, 1.0f);
    _608 = _693.xxx * _LightColor0.xyz;
    _693 = (_687 * _122.x) + _677;
    _716 = dot(_647, _602);
    _716 = clamp(_716, 0.0f, 1.0f);
    _722 = _716 + 9.9999997473787516355514526367188e-05f;
    _722 = (_722 * _122.x) + _677;
    _693 = (_693 * _722) + 9.9999997473787516355514526367188e-06f;
    _693 = 0.25f / _693;
    _509 *= _693;
    _509 = _687 * _509;
    _509 *= 0.02199999988079071044921875f;
    _621 = _509.xxx * _LightColor0.xyz;
    _753.x = vs_TEXCOORD2.w;
    _753.y = vs_TEXCOORD3.w;
    _753.z = vs_TEXCOORD4.w;
    _768 = max(vs_TEXCOORD2.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _776 = _753 / _768;
    _773 = float4(_776.x, _776.y, _776.z, _773.w);
    _773.z = dot(_773.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _787 = vs_TEXCOORD3.xyz / _768;
    _773.x = dot(_787, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _787 = vs_TEXCOORD4.xyz / _768;
    _773.y = dot(_787, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _509 = dot(_773.xyz, _773.xyz);
    _509 = sqrt(_509);
    _787 = _773.xyz / _509.xxx;
    _816 = 9.9999997473787516355514526367188e-05f < _509;
    float3 _821;
    if (_816)
    {
        _821 = _787;
    }
    else
    {
        _821 = float3(0.0f, 1.0f, 0.0f);
    }
    _787 = _821;
    _828 = _773.yyy * vs_TEXCOORD4.xyz;
    float3 _840 = (_773.xxx * vs_TEXCOORD3.xyz) + _828;
    _773 = float4(_840.x, _840.y, _773.z, _840.z);
    _753 = (_773.zzz * _753) + _773.xyw;
    _753 = (_753 * 0.5f.xxx) + _768;
    _753 = max(_753, 0.0f.xxx);
    float3 _864 = (_253.xyz * _155.xxx) + _787;
    _253 = float4(_864.x, _864.y, _864.z, _253.w);
    _155 = dot(_253.xyz, _253.xyz);
    _155 = rsqrt(_155);
    float3 _878 = _155.xxx * _253.xyz;
    _253 = float4(_878.x, _878.y, _878.z, _253.w);
    _155 = dot(_647, _253.xyz);
    _155 = clamp(_155, 0.0f, 1.0f);
    _155 *= _155;
    _155 = (_155 * _235.x) + 1.0f;
    _155 *= _155;
    _155 = (_155 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _155 = _549.x / _155;
    _509 = dot(_647, _787);
    _509 = clamp(_509, 0.0f, 1.0f);
    _549.x = dot(-_647, _787);
    _549.x = (_549.x * 0.5f) + 0.20000000298023223876953125f;
    _549.x = clamp(_549.x, 0.0f, 1.0f);
    float3 _929 = (_753 * _549.xxx) + _608;
    _253 = float4(_929.x, _929.y, _929.z, _253.w);
    float3 _937 = _253.xyz * _Bright.xxx;
    _253 = float4(_937.x, _937.y, _937.z, _253.w);
    _122.x = (_509 * _122.x) + _677;
    _122.x = (_122.x * _722) + 9.9999997473787516355514526367188e-06f;
    _122.x = 0.25f / _122.x;
    _155 *= _122.x;
    _155 = _509 * _155;
    _155 *= 0.02199999988079071044921875f;
    _122 = (_753 * _155.xxx) + _621;
    _155 = dot(-_602, _647);
    _155 += _155;
    _602 = (_647 * (-_155.xxx)) + (-_602);
    _608.x = vs_TEXCOORD3.x;
    _608.y = vs_TEXCOORD4.x;
    _608.z = vs_TEXCOORD2.w;
    _608 *= 0.5f.xxx;
    _621.x = dot(_608, _602);
    _753 = float3(vs_TEXCOORD3.yw.x, _753.y, vs_TEXCOORD3.yw.y);
    _753.y = vs_TEXCOORD4.y;
    _753 *= 0.5f.xxx;
    _621.y = dot(_753, _602);
    _773.x = vs_TEXCOORD3.z;
    _773 = float4(_773.x, vs_TEXCOORD4.zw.x, vs_TEXCOORD4.zw.y, _773.w);
    float3 _1024 = _773.xyz * 0.5f.xxx;
    _773 = float4(_1024.x, _1024.y, _1024.z, _773.w);
    _621.z = dot(_773.xyz, _602);
    _155 = dot(_608, _608);
    _602.x = dot(_608, _647);
    _608.x = sqrt(_155);
    _155 = dot(_753, _753);
    _602.y = dot(_753, _647);
    _602.z = dot(_773.xyz, _647);
    _509 = dot(_773.xyz, _773.xyz);
    _608.z = sqrt(_509);
    _608.y = sqrt(_155);
    _647 = max(_608, 9.9999997473787516355514526367188e-06f.xxx);
    _608 /= _768;
    _608 = min(_608, 1.0f.xxx);
    _621 /= _647;
    _602 /= _647;
    _602 = (_602 * 0.5f.xxx) + 0.5f.xxx;
    _602 = clamp(_602, 0.0f.xxx, 1.0f.xxx);
    _602 = log2(_602);
    _621 = (_621 * 0.5f.xxx) + 0.5f.xxx;
    _621 = clamp(_621, 0.0f.xxx, 1.0f.xxx);
    _621 = log2(_621);
    _647 = (_608 * 2.0f.xxx) + 1.0f.xxx;
    _621 *= _647;
    _602 *= _647;
    _602 = exp2(_602);
    _621 = exp2(_621);
    _647 = (-_608) + 1.0f.xxx;
    _753 = _608 + 1.0f.xxx;
    _608 = (_608 * 2.0f.xxx) + 2.0f.xxx;
    _647 /= _753;
    _753 = (-_647) + 1.0f.xxx;
    _608 *= _753;
    _621 = (_608 * _621) + _647;
    _602 = (_608 * _602) + _647;
    _602 *= _768;
    _608 = _621 * _768;
    _602 *= _Bright.xxx;
    _602 = max(_602, float3(float3(_MinLight, _MinLight, _MinLight)));
    _155 = (-_716) + 1.0f;
    _509 = _716 * _716;
    _509 = (_509 * _235.y) + 1.0f;
    _509 *= _509;
    _509 = (_509 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _509 = _549.y / _509;
    _509 *= 0.02199999988079071044921875f;
    _509 = min(_509, 6.0f);
    _1188 = _155 * _155;
    _1188 *= _1188;
    _1188 = _155 * _1188;
    _1188 = (_1188 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _1202 = min(_1188, 0.2199999988079071044921875f);
    _1202 *= 0.300000011920928955078125f;
    float3 _1210 = _1202.xxx * _608;
    _235 = float4(_1210.x, _1210.y, _235.z, _1210.z);
    _122 = (_235.xyw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _122;
    _122 = _80.xxx * _122;
    _122 = min(_122, 4.0f.xxx);
    float3 _1234 = (_LightColor0.xyz * _687.xxx) + _602;
    _235 = float4(_1234.x, _1234.y, _1234.z, _235.w);
    _602 = max(_602, 0.119999997317790985107421875f.xxx);
    _602 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _602 = _34.xxx * _602;
    _122 = (_9.xyw * _235.xyz) + _122;
    float3 _1269 = _9.xyw * _9.xyw;
    _9 = float4(_1269.x, _1269.y, _9.z, _1269.z);
    float3 _1276 = _253.xyz * _9.xyw;
    _9 = float4(_1276.x, _1276.y, _9.z, _1276.z);
    float3 _1285 = (_9.xyw * 0.3499999940395355224609375f.xxx) + _122;
    _9 = float4(_1285.x, _1285.y, _9.z, _1285.z);
    float3 _1294 = (_602 * _509.xxx) + _9.xyw;
    _9 = float4(_1294.x, _1294.y, _9.z, _1294.z);
    _34.x = vs_TEXCOORD5.z * 9.0f;
    _34.x = (_Time.y * 6.0f) + (-_34.x);
    _34.x = sin(_34.x);
    _34.x = (_34.x * 0.4000000059604644775390625f) + 0.60000002384185791015625f;
    _1321 = 0.99500000476837158203125f >= _BoneGrown;
    _80.x = float(_1321);
    _80.x *= _428;
    _428 = _155 * _155;
    _155 *= _428;
    _428 = _155 * 0.0599999986588954925537109375f;
    _155 = (_155 * 0.60000002384185791015625f) + 0.3499999940395355224609375f;
    _155 = (_80.x * _155) + _428;
    _80 = _HealColor.xyz * _Glow.xxx;
    _80 = _155.xxx * _80;
    float3 _1372 = (_80 * _34.xxx) + _9.xyw;
    _9 = float4(_1372.x, _1372.y, _1372.z, _9.w);
    _1376 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _1376.w);
    _1376.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    _568 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1376 = _1376;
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
float4 _Color;
float4 _EndColor;
float4 _Cartilage;
float4 _HealColor;
float _Glow;
float _BoneGrown;

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD5;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD6;
static float4 _1381;

struct SPIRV_Cross_Output
{
    float4 _1381 : SV_Target0;
};

static float4 _9;
static float4 _25;
static float4 _34;
static float3 _80;
static float2 _109;
static float3 _122;
static float3 _135;
static float _155;
static float4 _235;
static float4 _253;
static float _428;
static float _509;
static float2 _549;
static float3 _581;
static float3 _595;
static float3 _600;
static float3 _630;
static float _660;
static float _670;
static float _677;
static float _703;
static float _709;
static float3 _740;
static float3 _755;
static float4 _760;
static float3 _774;
static bool _803;
static float3 _815;
static float _1167;
static float _1181;
static bool _1300;
static float _1364;

void frag_inner()
{
    float2 _22 = (vs_TEXCOORD5.xy * float2(0.2199999988079071044921875f, 0.300000011920928955078125f)) + 0.37000000476837158203125f.xx;
    _9 = float4(_22.x, _22.y, _9.z, _9.w);
    _25 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy);
    float2 _40 = _25.xx + float2(-0.550000011920928955078125f, -0.5f);
    _34 = float4(_40.x, _40.y, _34.z, _34.w);
    _9.x = _34.x * 4.0f;
    _34.x = (_34.y * 0.2199999988079071044921875f) + vs_TEXCOORD5.z;
    _34.x *= 2.94117641448974609375f;
    _34.x = clamp(_34.x, 0.0f, 1.0f);
    _9.x = _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _80.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _25.x = _9.x * _80.x;
    float2 _105 = vs_TEXCOORD5.xy * float2(0.89999997615814208984375f, 0.0500000007450580596923828125f);
    _80 = float3(_105.x, _105.y, _80.z);
    _109 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _80.xy).xw;
    _80.x = (_109.x * 0.20000000298023223876953125f) + 0.86000001430511474609375f;
    _122 = _80.xxx * _Color.xyz;
    float2 _144 = (_25.yw * float2(0.1599999964237213134765625f, 0.100000001490116119384765625f)) + float2(0.89999997615814208984375f, 0.920000016689300537109375f);
    _135 = float3(_144.x, _135.y, _144.y);
    float2 _152 = _25.xz * float2(0.60000002384185791015625f, 0.25f);
    _9 = float4(_152.x, _9.y, _152.y, _9.w);
    _155 = (_109.y * 0.75f) + _9.z;
    _155 += (-0.579999983310699462890625f);
    _155 *= 7.1428546905517578125f;
    _155 = clamp(_155, 0.0f, 1.0f);
    _80 = _135.xxx * _122;
    _122 = _9.xxx * _80;
    _80 = (_122 * float3(-0.069999992847442626953125f, -0.13999998569488525390625f, -0.300000011920928955078125f)) + _80;
    float2 _195 = (vs_TEXCOORD5.xy * float2(1.60000002384185791015625f, 2.400000095367431640625f)) + 0.10999999940395355224609375f.xx;
    _9 = float4(_195.x, _195.y, _9.z, _9.w);
    float2 _202 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xy;
    _25 = float4(_202.x, _202.y, _25.z, _25.w);
    _135.x = (_25.y * 0.300000011920928955078125f) + 0.800000011920928955078125f;
    _9.x = _25.x + (-0.62000000476837158203125f);
    _9.x *= 8.33333301544189453125f;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _122 = (_EndColor.xyz * _135.xxx) + (-_80);
    _235 = vs_TEXCOORD5.yyyy + float4(-0.07999999821186065673828125f, -0.800000011920928955078125f, -0.014999999664723873138427734375f, -0.954999983310699462890625f);
    _235 *= float4(8.33333301544189453125f, 8.33333301544189453125f, 33.333332061767578125f, 33.3332977294921875f);
    _235 = clamp(_235, 0.0f.xxxx, 1.0f.xxxx);
    _253 = (_235 * (-2.0f).xxxx) + 3.0f.xxxx;
    _235 *= _235;
    float2 _269 = ((-_253.xz) * _235.xz) + 1.0f.xx;
    _235 = float4(_269.x, _235.y, _269.y, _235.w);
    float2 _279 = (_253.yw * _235.yw) + _235.xz;
    _235 = float4(_279.x, _279.y, _235.z, _235.w);
    _135.x = _235.x * 0.75f;
    _80 = (_135.xxx * _122) + _80;
    _135.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _135.x;
    _9.x = _235.x * _9.x;
    _9.x *= 0.800000011920928955078125f;
    _122 = _9.xxx * _80;
    _80 = (_122 * float3(-0.58000004291534423828125f, -0.7599999904632568359375f, -0.84000003337860107421875f)) + _80;
    float3 _340 = (_Cartilage.xyz * _135.zzz) + (-_80);
    _9 = float4(_340.x, _340.y, _9.z, _340.z);
    float3 _349 = (_235.yyy * _9.xyw) + _80;
    _9 = float4(_349.x, _349.y, _9.z, _349.z);
    _80.x = (_34.x * (-2.0f)) + 3.0f;
    _34.x *= _34.x;
    _34.x = ((-_80.x) * _34.x) + 1.0f;
    _80.x = (_155 * (-2.0f)) + 3.0f;
    _155 *= _155;
    _155 *= _80.x;
    float2 _387 = vs_TEXCOORD5.zz + float2(-0.1500000059604644775390625f, -0.7200000286102294921875f);
    _80 = float3(_387.x, _387.y, _80.z);
    float2 _395 = _80.xy * float2(1.111111164093017578125f, 3.5714290142059326171875f);
    _80 = float3(_395.x, _395.y, _80.z);
    float2 _402 = clamp(_80.xy, 0.0f.xx, 1.0f.xx);
    _80 = float3(_402.x, _402.y, _80.z);
    float2 _410 = (_80.xy * (-2.0f).xx) + 3.0f.xx;
    _122 = float3(_410.x, _410.y, _122.z);
    float2 _417 = _80.xy * _80.xy;
    _80 = float3(_417.x, _417.y, _80.z);
    _80.x = ((-_122.x) * _80.x) + 1.0f;
    _428 = _80.y * _122.y;
    _155 *= _80.x;
    _80.x = (_155 * 0.5f) + _34.x;
    _80.x = clamp(_80.x, 0.0f, 1.0f);
    _155 *= 0.89999997615814208984375f;
    _155 = max(_155, _34.x);
    _155 = clamp(_155, 0.0f, 1.0f);
    float3 _467 = (_80.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _34 = float4(_467.x, _467.y, _34.z, _467.z);
    float3 _478 = (_34.xyw * 2.0f.xxx) + (-_9.xyw);
    _34 = float4(_478.x, _478.y, _34.z, _478.z);
    _122.x = _155 * 0.930000007152557373046875f;
    float3 _492 = (_122.xxx * _34.xyw) + _9.xyw;
    _9 = float4(_492.x, _492.y, _9.z, _492.z);
    _34.x = (_155 * 1.7999999523162841796875f) + 1.2000000476837158203125f;
    _80.x = _34.x * _Bright;
    _509 = (_235.x * 0.2000000178813934326171875f) + 0.4199999868869781494140625f;
    _122.x = (-_509) + 0.1599999964237213134765625f;
    _509 = (_235.y * _122.x) + _509;
    _122.x = (-_509) + 0.14000000059604644775390625f;
    _155 = (_155 * _122.x) + _509;
    _155 *= _155;
    float2 _546 = max(_155.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _122 = float3(_546.x, _546.y, _122.z);
    _549 = _122.xy * _122.xy;
    float2 _562 = (_122.xy * _122.xy) + (-1.0f).xx;
    _235 = float4(_562.x, _562.y, _235.z, _235.w);
    float3 _571 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _253 = float4(_571.x, _571.y, _571.z, _253.w);
    _155 = dot(_253.xyz, _253.xyz);
    _155 = rsqrt(_155);
    _581 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
    _509 = dot(_581, _581);
    _509 = rsqrt(_509);
    _595 = _509.xxx * _581;
    _600 = (_253.xyz * _155.xxx) + _595;
    float3 _612 = _155.xxx * _253.xyz;
    _253 = float4(_612.x, _612.y, _612.z, _253.w);
    _155 = dot(_600, _600);
    _155 = rsqrt(_155);
    _600 = _155.xxx * _600;
    _155 = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _155 = rsqrt(_155);
    _630 = _155.xxx * vs_TEXCOORD1;
    _155 = dot(_630, _600);
    _155 = clamp(_155, 0.0f, 1.0f);
    _155 *= _155;
    _155 = (_155 * _235.x) + 1.0f;
    _155 *= _155;
    _155 = (_155 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _155 = _549.x / _155;
    _660 = _122.x * 0.5f;
    _122.x = ((-_122.x) * 0.5f) + 1.0f;
    _670 = dot(_630, _253.xyz);
    _670 = clamp(_670, 0.0f, 1.0f);
    _677 = dot(-_630, _253.xyz);
    _677 = (_677 * 0.5f) + 0.20000000298023223876953125f;
    _677 = clamp(_677, 0.0f, 1.0f);
    float3 _694 = _677.xxx * _LightColor0.xyz;
    _253 = float4(_694.x, _694.y, _694.z, _253.w);
    _677 = (_670 * _122.x) + _660;
    _703 = dot(_630, _595);
    _703 = clamp(_703, 0.0f, 1.0f);
    _709 = _703 + 9.9999997473787516355514526367188e-05f;
    _709 = (_709 * _122.x) + _660;
    _677 = (_677 * _709) + 9.9999997473787516355514526367188e-06f;
    _677 = 0.25f / _677;
    _155 *= _677;
    _155 = _670 * _155;
    _155 *= 0.02199999988079071044921875f;
    _600 = _155.xxx * _LightColor0.xyz;
    _740.x = vs_TEXCOORD2.w;
    _740.y = vs_TEXCOORD3.w;
    _740.z = vs_TEXCOORD4.w;
    _755 = max(vs_TEXCOORD2.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _763 = _740 / _755;
    _760 = float4(_763.x, _763.y, _763.z, _760.w);
    _760.z = dot(_760.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _774 = vs_TEXCOORD3.xyz / _755;
    _760.x = dot(_774, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _774 = vs_TEXCOORD4.xyz / _755;
    _760.y = dot(_774, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _155 = dot(_760.xyz, _760.xyz);
    _155 = sqrt(_155);
    _774 = _760.xyz / _155.xxx;
    _803 = 9.9999997473787516355514526367188e-05f < _155;
    float3 _808;
    if (_803)
    {
        _808 = _774;
    }
    else
    {
        _808 = float3(0.0f, 1.0f, 0.0f);
    }
    _774 = _808;
    _815 = _760.yyy * vs_TEXCOORD4.xyz;
    float3 _827 = (_760.xxx * vs_TEXCOORD3.xyz) + _815;
    _760 = float4(_827.x, _827.y, _760.z, _827.z);
    _740 = (_760.zzz * _740) + _760.xyw;
    _740 = (_740 * 0.5f.xxx) + _755;
    _740 = max(_740, 0.0f.xxx);
    _581 = (_581 * _509.xxx) + _774;
    _155 = dot(_581, _581);
    _155 = rsqrt(_155);
    _581 = _155.xxx * _581;
    _155 = dot(_630, _581);
    _155 = clamp(_155, 0.0f, 1.0f);
    _155 *= _155;
    _155 = (_155 * _235.x) + 1.0f;
    _155 *= _155;
    _155 = (_155 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _155 = _549.x / _155;
    _509 = dot(_630, _774);
    _509 = clamp(_509, 0.0f, 1.0f);
    _549.x = dot(-_630, _774);
    _549.x = (_549.x * 0.5f) + 0.20000000298023223876953125f;
    _549.x = clamp(_549.x, 0.0f, 1.0f);
    float3 _908 = (_740 * _549.xxx) + _253.xyz;
    _253 = float4(_908.x, _908.y, _908.z, _253.w);
    float3 _916 = _253.xyz * _Bright.xxx;
    _253 = float4(_916.x, _916.y, _916.z, _253.w);
    _122.x = (_509 * _122.x) + _660;
    _122.x = (_122.x * _709) + 9.9999997473787516355514526367188e-06f;
    _122.x = 0.25f / _122.x;
    _155 *= _122.x;
    _155 = _509 * _155;
    _155 *= 0.02199999988079071044921875f;
    _122 = (_740 * _155.xxx) + _600;
    _155 = dot(-_595, _630);
    _155 += _155;
    _581 = (_630 * (-_155.xxx)) + (-_595);
    _595.x = vs_TEXCOORD3.x;
    _595.y = vs_TEXCOORD4.x;
    _595.z = vs_TEXCOORD2.w;
    _595 *= 0.5f.xxx;
    _600.x = dot(_595, _581);
    _740 = float3(vs_TEXCOORD3.yw.x, _740.y, vs_TEXCOORD3.yw.y);
    _740.y = vs_TEXCOORD4.y;
    _740 *= 0.5f.xxx;
    _600.y = dot(_740, _581);
    _760.x = vs_TEXCOORD3.z;
    _760 = float4(_760.x, vs_TEXCOORD4.zw.x, vs_TEXCOORD4.zw.y, _760.w);
    float3 _1003 = _760.xyz * 0.5f.xxx;
    _760 = float4(_1003.x, _1003.y, _1003.z, _760.w);
    _600.z = dot(_760.xyz, _581);
    _155 = dot(_595, _595);
    _581.x = dot(_595, _630);
    _595.x = sqrt(_155);
    _155 = dot(_740, _740);
    _581.y = dot(_740, _630);
    _581.z = dot(_760.xyz, _630);
    _509 = dot(_760.xyz, _760.xyz);
    _595.z = sqrt(_509);
    _595.y = sqrt(_155);
    _630 = max(_595, 9.9999997473787516355514526367188e-06f.xxx);
    _595 /= _755;
    _595 = min(_595, 1.0f.xxx);
    _600 /= _630;
    _581 /= _630;
    _581 = (_581 * 0.5f.xxx) + 0.5f.xxx;
    _581 = clamp(_581, 0.0f.xxx, 1.0f.xxx);
    _581 = log2(_581);
    _600 = (_600 * 0.5f.xxx) + 0.5f.xxx;
    _600 = clamp(_600, 0.0f.xxx, 1.0f.xxx);
    _600 = log2(_600);
    _630 = (_595 * 2.0f.xxx) + 1.0f.xxx;
    _600 *= _630;
    _581 *= _630;
    _581 = exp2(_581);
    _600 = exp2(_600);
    _630 = (-_595) + 1.0f.xxx;
    _740 = _595 + 1.0f.xxx;
    _595 = (_595 * 2.0f.xxx) + 2.0f.xxx;
    _630 /= _740;
    _740 = (-_630) + 1.0f.xxx;
    _595 *= _740;
    _600 = (_595 * _600) + _630;
    _581 = (_595 * _581) + _630;
    _581 *= _755;
    _595 = _600 * _755;
    _581 *= _Bright.xxx;
    _581 = max(_581, float3(float3(_MinLight, _MinLight, _MinLight)));
    _155 = (-_703) + 1.0f;
    _509 = _703 * _703;
    _509 = (_509 * _235.y) + 1.0f;
    _509 *= _509;
    _509 = (_509 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _509 = _549.y / _509;
    _509 *= 0.02199999988079071044921875f;
    _509 = min(_509, 6.0f);
    _1167 = _155 * _155;
    _1167 *= _1167;
    _1167 = _155 * _1167;
    _1167 = (_1167 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _1181 = min(_1167, 0.2199999988079071044921875f);
    _1181 *= 0.300000011920928955078125f;
    float3 _1189 = _1181.xxx * _595;
    _235 = float4(_1189.x, _1189.y, _235.z, _1189.z);
    _122 = (_235.xyw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _122;
    _122 = _80.xxx * _122;
    _122 = min(_122, 4.0f.xxx);
    float3 _1213 = (_LightColor0.xyz * _670.xxx) + _581;
    _235 = float4(_1213.x, _1213.y, _1213.z, _235.w);
    _581 = max(_581, 0.119999997317790985107421875f.xxx);
    _581 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _581 = _34.xxx * _581;
    _122 = (_9.xyw * _235.xyz) + _122;
    float3 _1248 = _9.xyw * _9.xyw;
    _9 = float4(_1248.x, _1248.y, _9.z, _1248.z);
    float3 _1255 = _253.xyz * _9.xyw;
    _9 = float4(_1255.x, _1255.y, _9.z, _1255.z);
    float3 _1264 = (_9.xyw * 0.3499999940395355224609375f.xxx) + _122;
    _9 = float4(_1264.x, _1264.y, _9.z, _1264.z);
    float3 _1273 = (_581 * _509.xxx) + _9.xyw;
    _9 = float4(_1273.x, _1273.y, _9.z, _1273.z);
    _34.x = vs_TEXCOORD5.z * 9.0f;
    _34.x = (_Time.y * 6.0f) + (-_34.x);
    _34.x = sin(_34.x);
    _34.x = (_34.x * 0.4000000059604644775390625f) + 0.60000002384185791015625f;
    _1300 = 0.99500000476837158203125f >= _BoneGrown;
    _80.x = float(_1300);
    _80.x *= _428;
    _428 = _155 * _155;
    _155 *= _428;
    _428 = _155 * 0.0599999986588954925537109375f;
    _155 = (_155 * 0.60000002384185791015625f) + 0.3499999940395355224609375f;
    _155 = (_80.x * _155) + _428;
    _80 = _HealColor.xyz * _Glow.xxx;
    _80 = _155.xxx * _80;
    float3 _1351 = (_80 * _34.xxx) + _9.xyw;
    _9 = float4(_1351.x, _1351.y, _1351.z, _9.w);
    float3 _1361 = _9.xyz + (-unity_FogColor.xyz);
    _9 = float4(_1361.x, _1361.y, _1361.z, _9.w);
    _1364 = vs_TEXCOORD6;
    _1364 = clamp(_1364, 0.0f, 1.0f);
    float3 _1377 = (_1364.xxx * _9.xyz) + unity_FogColor.xyz;
    _9 = float4(_1377.x, _1377.y, _1377.z, _9.w);
    _1381 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _1381.w);
    _1381.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1381 = _1381;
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
float4 _Color;
float4 _EndColor;
float4 _Cartilage;
float4 _HealColor;
float _Glow;
float _BoneGrown;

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

static float3 vs_TEXCOORD5;
static uint _568;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float vs_TEXCOORD6;
static float4 _1402;

struct SPIRV_Cross_Output
{
    float4 _1402 : SV_Target0;
};

static float4 _9;
static float4 _25;
static float4 _34;
static float3 _80;
static float2 _109;
static float3 _122;
static float3 _135;
static float _155;
static float4 _235;
static float4 _253;
static float _428;
static float _509;
static float2 _549;
static uint _566;
static float3 _602;
static float3 _608;
static float3 _621;
static float3 _647;
static float _677;
static float _687;
static float _693;
static float _716;
static float _722;
static float3 _753;
static float3 _768;
static float4 _773;
static float3 _787;
static bool _816;
static float3 _828;
static float _1188;
static float _1202;
static bool _1321;
static float _1385;

void frag_inner()
{
    float2 _22 = (vs_TEXCOORD5.xy * float2(0.2199999988079071044921875f, 0.300000011920928955078125f)) + 0.37000000476837158203125f.xx;
    _9 = float4(_22.x, _22.y, _9.z, _9.w);
    _25 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy);
    float2 _40 = _25.xx + float2(-0.550000011920928955078125f, -0.5f);
    _34 = float4(_40.x, _40.y, _34.z, _34.w);
    _9.x = _34.x * 4.0f;
    _34.x = (_34.y * 0.2199999988079071044921875f) + vs_TEXCOORD5.z;
    _34.x *= 2.94117641448974609375f;
    _34.x = clamp(_34.x, 0.0f, 1.0f);
    _9.x = _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _80.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _25.x = _9.x * _80.x;
    float2 _105 = vs_TEXCOORD5.xy * float2(0.89999997615814208984375f, 0.0500000007450580596923828125f);
    _80 = float3(_105.x, _105.y, _80.z);
    _109 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _80.xy).xw;
    _80.x = (_109.x * 0.20000000298023223876953125f) + 0.86000001430511474609375f;
    _122 = _80.xxx * _Color.xyz;
    float2 _144 = (_25.yw * float2(0.1599999964237213134765625f, 0.100000001490116119384765625f)) + float2(0.89999997615814208984375f, 0.920000016689300537109375f);
    _135 = float3(_144.x, _135.y, _144.y);
    float2 _152 = _25.xz * float2(0.60000002384185791015625f, 0.25f);
    _9 = float4(_152.x, _9.y, _152.y, _9.w);
    _155 = (_109.y * 0.75f) + _9.z;
    _155 += (-0.579999983310699462890625f);
    _155 *= 7.1428546905517578125f;
    _155 = clamp(_155, 0.0f, 1.0f);
    _80 = _135.xxx * _122;
    _122 = _9.xxx * _80;
    _80 = (_122 * float3(-0.069999992847442626953125f, -0.13999998569488525390625f, -0.300000011920928955078125f)) + _80;
    float2 _195 = (vs_TEXCOORD5.xy * float2(1.60000002384185791015625f, 2.400000095367431640625f)) + 0.10999999940395355224609375f.xx;
    _9 = float4(_195.x, _195.y, _9.z, _9.w);
    float2 _202 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xy;
    _25 = float4(_202.x, _202.y, _25.z, _25.w);
    _135.x = (_25.y * 0.300000011920928955078125f) + 0.800000011920928955078125f;
    _9.x = _25.x + (-0.62000000476837158203125f);
    _9.x *= 8.33333301544189453125f;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _122 = (_EndColor.xyz * _135.xxx) + (-_80);
    _235 = vs_TEXCOORD5.yyyy + float4(-0.07999999821186065673828125f, -0.800000011920928955078125f, -0.014999999664723873138427734375f, -0.954999983310699462890625f);
    _235 *= float4(8.33333301544189453125f, 8.33333301544189453125f, 33.333332061767578125f, 33.3332977294921875f);
    _235 = clamp(_235, 0.0f.xxxx, 1.0f.xxxx);
    _253 = (_235 * (-2.0f).xxxx) + 3.0f.xxxx;
    _235 *= _235;
    float2 _269 = ((-_253.xz) * _235.xz) + 1.0f.xx;
    _235 = float4(_269.x, _235.y, _269.y, _235.w);
    float2 _279 = (_253.yw * _235.yw) + _235.xz;
    _235 = float4(_279.x, _279.y, _235.z, _235.w);
    _135.x = _235.x * 0.75f;
    _80 = (_135.xxx * _122) + _80;
    _135.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _135.x;
    _9.x = _235.x * _9.x;
    _9.x *= 0.800000011920928955078125f;
    _122 = _9.xxx * _80;
    _80 = (_122 * float3(-0.58000004291534423828125f, -0.7599999904632568359375f, -0.84000003337860107421875f)) + _80;
    float3 _340 = (_Cartilage.xyz * _135.zzz) + (-_80);
    _9 = float4(_340.x, _340.y, _9.z, _340.z);
    float3 _349 = (_235.yyy * _9.xyw) + _80;
    _9 = float4(_349.x, _349.y, _9.z, _349.z);
    _80.x = (_34.x * (-2.0f)) + 3.0f;
    _34.x *= _34.x;
    _34.x = ((-_80.x) * _34.x) + 1.0f;
    _80.x = (_155 * (-2.0f)) + 3.0f;
    _155 *= _155;
    _155 *= _80.x;
    float2 _387 = vs_TEXCOORD5.zz + float2(-0.1500000059604644775390625f, -0.7200000286102294921875f);
    _80 = float3(_387.x, _387.y, _80.z);
    float2 _395 = _80.xy * float2(1.111111164093017578125f, 3.5714290142059326171875f);
    _80 = float3(_395.x, _395.y, _80.z);
    float2 _402 = clamp(_80.xy, 0.0f.xx, 1.0f.xx);
    _80 = float3(_402.x, _402.y, _80.z);
    float2 _410 = (_80.xy * (-2.0f).xx) + 3.0f.xx;
    _122 = float3(_410.x, _410.y, _122.z);
    float2 _417 = _80.xy * _80.xy;
    _80 = float3(_417.x, _417.y, _80.z);
    _80.x = ((-_122.x) * _80.x) + 1.0f;
    _428 = _80.y * _122.y;
    _155 *= _80.x;
    _80.x = (_155 * 0.5f) + _34.x;
    _80.x = clamp(_80.x, 0.0f, 1.0f);
    _155 *= 0.89999997615814208984375f;
    _155 = max(_155, _34.x);
    _155 = clamp(_155, 0.0f, 1.0f);
    float3 _467 = (_80.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _34 = float4(_467.x, _467.y, _34.z, _467.z);
    float3 _478 = (_34.xyw * 2.0f.xxx) + (-_9.xyw);
    _34 = float4(_478.x, _478.y, _34.z, _478.z);
    _122.x = _155 * 0.930000007152557373046875f;
    float3 _492 = (_122.xxx * _34.xyw) + _9.xyw;
    _9 = float4(_492.x, _492.y, _9.z, _492.z);
    _34.x = (_155 * 1.7999999523162841796875f) + 1.2000000476837158203125f;
    _80.x = _34.x * _Bright;
    _509 = (_235.x * 0.2000000178813934326171875f) + 0.4199999868869781494140625f;
    _122.x = (-_509) + 0.1599999964237213134765625f;
    _509 = (_235.y * _122.x) + _509;
    _122.x = (-_509) + 0.14000000059604644775390625f;
    _155 = (_155 * _122.x) + _509;
    _155 *= _155;
    float2 _546 = max(_155.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _122 = float3(_546.x, _546.y, _122.z);
    _549 = _122.xy * _122.xy;
    float2 _562 = (_122.xy * _122.xy) + (-1.0f).xx;
    _235 = float4(_562.x, _562.y, _235.z, _235.w);
    _566 = _568;
    float3 _592 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[int(_566)];
    _253 = float4(_592.x, _592.y, _592.z, _253.w);
    _155 = dot(_253.xyz, _253.xyz);
    _155 = rsqrt(_155);
    _602 = _155.xxx * _253.xyz;
    _608 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _509 = dot(_608, _608);
    _509 = rsqrt(_509);
    _621 = (_608 * _509.xxx) + _602;
    _608 = _509.xxx * _608;
    _509 = dot(_621, _621);
    _509 = rsqrt(_509);
    _621 = _509.xxx * _621;
    _509 = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _509 = rsqrt(_509);
    _647 = _509.xxx * vs_TEXCOORD1;
    _509 = dot(_647, _621);
    _509 = clamp(_509, 0.0f, 1.0f);
    _509 *= _509;
    _509 = (_509 * _235.x) + 1.0f;
    _509 *= _509;
    _509 = (_509 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _509 = _549.x / _509;
    _677 = _122.x * 0.5f;
    _122.x = ((-_122.x) * 0.5f) + 1.0f;
    _687 = dot(_647, _608);
    _687 = clamp(_687, 0.0f, 1.0f);
    _693 = dot(-_647, _608);
    _693 = (_693 * 0.5f) + 0.20000000298023223876953125f;
    _693 = clamp(_693, 0.0f, 1.0f);
    _608 = _693.xxx * _LightColor0.xyz;
    _693 = (_687 * _122.x) + _677;
    _716 = dot(_647, _602);
    _716 = clamp(_716, 0.0f, 1.0f);
    _722 = _716 + 9.9999997473787516355514526367188e-05f;
    _722 = (_722 * _122.x) + _677;
    _693 = (_693 * _722) + 9.9999997473787516355514526367188e-06f;
    _693 = 0.25f / _693;
    _509 *= _693;
    _509 = _687 * _509;
    _509 *= 0.02199999988079071044921875f;
    _621 = _509.xxx * _LightColor0.xyz;
    _753.x = vs_TEXCOORD2.w;
    _753.y = vs_TEXCOORD3.w;
    _753.z = vs_TEXCOORD4.w;
    _768 = max(vs_TEXCOORD2.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _776 = _753 / _768;
    _773 = float4(_776.x, _776.y, _776.z, _773.w);
    _773.z = dot(_773.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _787 = vs_TEXCOORD3.xyz / _768;
    _773.x = dot(_787, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _787 = vs_TEXCOORD4.xyz / _768;
    _773.y = dot(_787, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _509 = dot(_773.xyz, _773.xyz);
    _509 = sqrt(_509);
    _787 = _773.xyz / _509.xxx;
    _816 = 9.9999997473787516355514526367188e-05f < _509;
    float3 _821;
    if (_816)
    {
        _821 = _787;
    }
    else
    {
        _821 = float3(0.0f, 1.0f, 0.0f);
    }
    _787 = _821;
    _828 = _773.yyy * vs_TEXCOORD4.xyz;
    float3 _840 = (_773.xxx * vs_TEXCOORD3.xyz) + _828;
    _773 = float4(_840.x, _840.y, _773.z, _840.z);
    _753 = (_773.zzz * _753) + _773.xyw;
    _753 = (_753 * 0.5f.xxx) + _768;
    _753 = max(_753, 0.0f.xxx);
    float3 _864 = (_253.xyz * _155.xxx) + _787;
    _253 = float4(_864.x, _864.y, _864.z, _253.w);
    _155 = dot(_253.xyz, _253.xyz);
    _155 = rsqrt(_155);
    float3 _878 = _155.xxx * _253.xyz;
    _253 = float4(_878.x, _878.y, _878.z, _253.w);
    _155 = dot(_647, _253.xyz);
    _155 = clamp(_155, 0.0f, 1.0f);
    _155 *= _155;
    _155 = (_155 * _235.x) + 1.0f;
    _155 *= _155;
    _155 = (_155 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _155 = _549.x / _155;
    _509 = dot(_647, _787);
    _509 = clamp(_509, 0.0f, 1.0f);
    _549.x = dot(-_647, _787);
    _549.x = (_549.x * 0.5f) + 0.20000000298023223876953125f;
    _549.x = clamp(_549.x, 0.0f, 1.0f);
    float3 _929 = (_753 * _549.xxx) + _608;
    _253 = float4(_929.x, _929.y, _929.z, _253.w);
    float3 _937 = _253.xyz * _Bright.xxx;
    _253 = float4(_937.x, _937.y, _937.z, _253.w);
    _122.x = (_509 * _122.x) + _677;
    _122.x = (_122.x * _722) + 9.9999997473787516355514526367188e-06f;
    _122.x = 0.25f / _122.x;
    _155 *= _122.x;
    _155 = _509 * _155;
    _155 *= 0.02199999988079071044921875f;
    _122 = (_753 * _155.xxx) + _621;
    _155 = dot(-_602, _647);
    _155 += _155;
    _602 = (_647 * (-_155.xxx)) + (-_602);
    _608.x = vs_TEXCOORD3.x;
    _608.y = vs_TEXCOORD4.x;
    _608.z = vs_TEXCOORD2.w;
    _608 *= 0.5f.xxx;
    _621.x = dot(_608, _602);
    _753 = float3(vs_TEXCOORD3.yw.x, _753.y, vs_TEXCOORD3.yw.y);
    _753.y = vs_TEXCOORD4.y;
    _753 *= 0.5f.xxx;
    _621.y = dot(_753, _602);
    _773.x = vs_TEXCOORD3.z;
    _773 = float4(_773.x, vs_TEXCOORD4.zw.x, vs_TEXCOORD4.zw.y, _773.w);
    float3 _1024 = _773.xyz * 0.5f.xxx;
    _773 = float4(_1024.x, _1024.y, _1024.z, _773.w);
    _621.z = dot(_773.xyz, _602);
    _155 = dot(_608, _608);
    _602.x = dot(_608, _647);
    _608.x = sqrt(_155);
    _155 = dot(_753, _753);
    _602.y = dot(_753, _647);
    _602.z = dot(_773.xyz, _647);
    _509 = dot(_773.xyz, _773.xyz);
    _608.z = sqrt(_509);
    _608.y = sqrt(_155);
    _647 = max(_608, 9.9999997473787516355514526367188e-06f.xxx);
    _608 /= _768;
    _608 = min(_608, 1.0f.xxx);
    _621 /= _647;
    _602 /= _647;
    _602 = (_602 * 0.5f.xxx) + 0.5f.xxx;
    _602 = clamp(_602, 0.0f.xxx, 1.0f.xxx);
    _602 = log2(_602);
    _621 = (_621 * 0.5f.xxx) + 0.5f.xxx;
    _621 = clamp(_621, 0.0f.xxx, 1.0f.xxx);
    _621 = log2(_621);
    _647 = (_608 * 2.0f.xxx) + 1.0f.xxx;
    _621 *= _647;
    _602 *= _647;
    _602 = exp2(_602);
    _621 = exp2(_621);
    _647 = (-_608) + 1.0f.xxx;
    _753 = _608 + 1.0f.xxx;
    _608 = (_608 * 2.0f.xxx) + 2.0f.xxx;
    _647 /= _753;
    _753 = (-_647) + 1.0f.xxx;
    _608 *= _753;
    _621 = (_608 * _621) + _647;
    _602 = (_608 * _602) + _647;
    _602 *= _768;
    _608 = _621 * _768;
    _602 *= _Bright.xxx;
    _602 = max(_602, float3(float3(_MinLight, _MinLight, _MinLight)));
    _155 = (-_716) + 1.0f;
    _509 = _716 * _716;
    _509 = (_509 * _235.y) + 1.0f;
    _509 *= _509;
    _509 = (_509 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _509 = _549.y / _509;
    _509 *= 0.02199999988079071044921875f;
    _509 = min(_509, 6.0f);
    _1188 = _155 * _155;
    _1188 *= _1188;
    _1188 = _155 * _1188;
    _1188 = (_1188 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _1202 = min(_1188, 0.2199999988079071044921875f);
    _1202 *= 0.300000011920928955078125f;
    float3 _1210 = _1202.xxx * _608;
    _235 = float4(_1210.x, _1210.y, _235.z, _1210.z);
    _122 = (_235.xyw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _122;
    _122 = _80.xxx * _122;
    _122 = min(_122, 4.0f.xxx);
    float3 _1234 = (_LightColor0.xyz * _687.xxx) + _602;
    _235 = float4(_1234.x, _1234.y, _1234.z, _235.w);
    _602 = max(_602, 0.119999997317790985107421875f.xxx);
    _602 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _602 = _34.xxx * _602;
    _122 = (_9.xyw * _235.xyz) + _122;
    float3 _1269 = _9.xyw * _9.xyw;
    _9 = float4(_1269.x, _1269.y, _9.z, _1269.z);
    float3 _1276 = _253.xyz * _9.xyw;
    _9 = float4(_1276.x, _1276.y, _9.z, _1276.z);
    float3 _1285 = (_9.xyw * 0.3499999940395355224609375f.xxx) + _122;
    _9 = float4(_1285.x, _1285.y, _9.z, _1285.z);
    float3 _1294 = (_602 * _509.xxx) + _9.xyw;
    _9 = float4(_1294.x, _1294.y, _9.z, _1294.z);
    _34.x = vs_TEXCOORD5.z * 9.0f;
    _34.x = (_Time.y * 6.0f) + (-_34.x);
    _34.x = sin(_34.x);
    _34.x = (_34.x * 0.4000000059604644775390625f) + 0.60000002384185791015625f;
    _1321 = 0.99500000476837158203125f >= _BoneGrown;
    _80.x = float(_1321);
    _80.x *= _428;
    _428 = _155 * _155;
    _155 *= _428;
    _428 = _155 * 0.0599999986588954925537109375f;
    _155 = (_155 * 0.60000002384185791015625f) + 0.3499999940395355224609375f;
    _155 = (_80.x * _155) + _428;
    _80 = _HealColor.xyz * _Glow.xxx;
    _80 = _155.xxx * _80;
    float3 _1372 = (_80 * _34.xxx) + _9.xyw;
    _9 = float4(_1372.x, _1372.y, _1372.z, _9.w);
    float3 _1382 = _9.xyz + (-unity_FogColor.xyz);
    _9 = float4(_1382.x, _1382.y, _1382.z, _9.w);
    _1385 = vs_TEXCOORD6;
    _1385 = clamp(_1385, 0.0f, 1.0f);
    float3 _1398 = (_1385.xxx * _9.xyz) + unity_FogColor.xyz;
    _9 = float4(_1398.x, _1398.y, _1398.z, _9.w);
    _1402 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _1402.w);
    _1402.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    _568 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1402 = _1402;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
