// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Monster Blood Soak"
{
    Properties
    {
        _GoreNoiseTex ("Noise", 2D) = "gray" {}
        _Bright ("Brightness", Range(0.5, 3)) = 1
        _MinLight ("Never darker than", Range(0, 0.5)) = 0.05000000074505806
        _EyeGlint ("Glint toward the eye", Range(0, 1)) = 0.25
        _Roughness ("Wet roughness", Range(0.019999999552965164, 1)) = 0.1599999964237213
        _Run ("How much further it runs down", Range(1, 4)) = 2.4000000953674316
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+30" "RenderType" = "Transparent" }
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
            // shipped 0.0: <no keywords>
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME FOG_EXP2
            // shipped 0.0: FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2
            #if defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2)
            #define PORT_VS 7
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2)
            #define PORT_VS 6
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME)
            #define PORT_VS 5
            #define PORT_FS 1
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2)
            #define PORT_VS 3
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(BAKERY_COMPRESSED_VOLUME)
            #define PORT_VS 4
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(FOG_EXP2)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 2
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
    float2 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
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
    float2 io_TEXCOORD0 : TEXCOORD0;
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
    float2 io_TEXCOORD0 : TEXCOORD0;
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
    float2 io_TEXCOORD0 : TEXCOORD0;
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
    float2 io_TEXCOORD0 : TEXCOORD0;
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
    float2 io_TEXCOORD0 : TEXCOORD0;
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
    float2 io_TEXCOORD0 : TEXCOORD0;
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
static float3 _98;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _251;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _98 : NORMAL;
    float2 _251 : TEXCOORD0;
};

static float4 _9;
static float4 _46;
static float4 _51;
static float _121;
static bool _145;
static float4 _201;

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
    _121 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _145 = 1.0000000116860974230803549289703e-07f < _121;
    if (_145)
    {
        float3 _159 = (_46.xyz * 0.0500000007450580596923828125f.xxx) + _9.xyz;
        _51 = float4(_159.x, _159.y, _159.z, _51.w);
        float3 _168 = _51.xyz + (-_GlobalVolumeMin);
        _51 = float4(_168.x, _168.y, _168.z, _51.w);
        float3 _175 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_175.x, _175.y, _175.z, _51.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f);
    }
    else
    {
        _201 = float4(unity_SHAr.wz.x, _201.y, _201.z, unity_SHAr.wz.y);
        _201.y = unity_SHAg.w;
        _201.z = unity_SHAb.w;
        vs_TEXCOORD3 = _201;
        _201.x = unity_SHAr.x;
        _201 = float4(_201.x, unity_SHAg.xz.x, _201.z, unity_SHAg.xz.y);
        _201.z = unity_SHAb.x;
        vs_TEXCOORD4 = _201;
        _201.x = unity_SHAr.y;
        _201.y = unity_SHAg.y;
        _201 = float4(_201.x, _201.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _201;
    }
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _46.xyz;
    vs_TEXCOORD0 = _251;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _98 = stage_input._98;
    _251 = stage_input._251;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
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
static float3 _125;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _275;
static uint _278;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _125 : NORMAL;
    float2 _275 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _57;
static float3 _114;
static float _147;
static bool _171;
static float4 _226;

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
    _147 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _171 = 1.0000000116860974230803549289703e-07f < _147;
    if (_171)
    {
        float3 _184 = (_19.xyz * 0.0500000007450580596923828125f.xxx) + _114;
        _52 = float4(_184.x, _184.y, _184.z, _52.w);
        float3 _193 = _52.xyz + (-_GlobalVolumeMin);
        _52 = float4(_193.x, _193.y, _193.z, _52.w);
        float3 _200 = _52.xyz * _GlobalVolumeInvSize;
        _52 = float4(_200.x, _200.y, _200.z, _52.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _52.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _52.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _52.xyz, 0.0f);
    }
    else
    {
        _226 = float4(unity_SHAr.wz.x, _226.y, _226.z, unity_SHAr.wz.y);
        _226.y = unity_SHAg.w;
        _226.z = unity_SHAb.w;
        vs_TEXCOORD3 = _226;
        _226.x = unity_SHAr.x;
        _226 = float4(_226.x, unity_SHAg.xz.x, _226.z, unity_SHAg.xz.y);
        _226.z = unity_SHAb.x;
        vs_TEXCOORD4 = _226;
        _226.x = unity_SHAr.y;
        _226.y = unity_SHAg.y;
        _226 = float4(_226.x, _226.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _226;
    }
    vs_TEXCOORD1 = _114;
    vs_TEXCOORD2 = _19.xyz;
    vs_TEXCOORD0 = _275;
    _278 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _125 = stage_input._125;
    _275 = stage_input._275;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = _278;
    return stage_output;
}
#elif PORT_VS == 2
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
static float3 _92;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float2 vs_TEXCOORD0;
static float2 _264;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _92 : NORMAL;
    float2 _264 : TEXCOORD0;
};

static float4 _9;
static float4 _46;
static float4 _52;
static float _116;
static bool _140;
static float3 _148;
static float4 _188;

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
    _116 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _140 = 1.0000000116860974230803549289703e-07f < _116;
    if (_140)
    {
        _148 = (_52.xyz * 0.0500000007450580596923828125f.xxx) + _9.xyz;
        _148 += (-_GlobalVolumeMin);
        _148 *= _GlobalVolumeInvSize;
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _148, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _148, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _148, 0.0f);
    }
    else
    {
        _188 = float4(unity_SHAr.wz.x, _188.y, _188.z, unity_SHAr.wz.y);
        _188.y = unity_SHAg.w;
        _188.z = unity_SHAb.w;
        vs_TEXCOORD3 = _188;
        _188.x = unity_SHAr.x;
        _188 = float4(_188.x, unity_SHAg.xz.x, _188.z, unity_SHAg.xz.y);
        _188.z = unity_SHAb.x;
        vs_TEXCOORD4 = _188;
        _188.x = unity_SHAr.y;
        _188.y = unity_SHAg.y;
        _188 = float4(_188.x, _188.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _188;
    }
    _116 = _46.z / _ProjectionParams.y;
    _116 = (-_116) + 1.0f;
    _116 *= _ProjectionParams.z;
    _116 = max(_116, 0.0f);
    _116 *= unity_FogParams.x;
    _116 *= (-_116);
    vs_TEXCOORD6 = exp2(_116);
    gl_Position = _46;
    vs_TEXCOORD0 = _264;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _52.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _92 = stage_input._92;
    _264 = stage_input._264;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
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
static float3 _120;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float2 vs_TEXCOORD0;
static float2 _300;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _310;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _120 : NORMAL;
    float2 _300 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _58;
static float4 _98;
static float _143;
static bool _167;
static float4 _224;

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
    _143 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _167 = 1.0000000116860974230803549289703e-07f < _143;
    if (_167)
    {
        float3 _181 = (_52.xyz * 0.0500000007450580596923828125f.xxx) + _19.xyz;
        _58 = float4(_181.x, _181.y, _181.z, _58.w);
        float3 _190 = _58.xyz + (-_GlobalVolumeMin);
        _58 = float4(_190.x, _190.y, _190.z, _58.w);
        float3 _197 = _58.xyz * _GlobalVolumeInvSize;
        _58 = float4(_197.x, _197.y, _197.z, _58.w);
        vs_TEXCOORD3 = _Volume0.SampleLevel(sampler_Volume0, _58.xyz, 0.0f);
        vs_TEXCOORD4 = _Volume1.SampleLevel(sampler_Volume1, _58.xyz, 0.0f);
        vs_TEXCOORD5 = _Volume2.SampleLevel(sampler_Volume2, _58.xyz, 0.0f);
    }
    else
    {
        _224 = float4(unity_SHAr.wz.x, _224.y, _224.z, unity_SHAr.wz.y);
        _224.y = unity_SHAg.w;
        _224.z = unity_SHAb.w;
        vs_TEXCOORD3 = _224;
        _224.x = unity_SHAr.x;
        _224 = float4(_224.x, unity_SHAg.xz.x, _224.z, unity_SHAg.xz.y);
        _224.z = unity_SHAb.x;
        vs_TEXCOORD4 = _224;
        _224.x = unity_SHAr.y;
        _224.y = unity_SHAg.y;
        _224 = float4(_224.x, _224.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _224;
    }
    _143 = _98.z / _ProjectionParams.y;
    _143 = (-_143) + 1.0f;
    _143 *= _ProjectionParams.z;
    _143 = max(_143, 0.0f);
    _143 *= unity_FogParams.x;
    _143 *= (-_143);
    vs_TEXCOORD6 = exp2(_143);
    gl_Position = _98;
    vs_TEXCOORD0 = _300;
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _52.xyz;
    _310 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _120 = stage_input._120;
    _300 = stage_input._300;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD7 = _310;
    return stage_output;
}
#elif PORT_VS == 4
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
static float3 _98;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _323;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _98 : NORMAL;
    float2 _323 : TEXCOORD0;
};

static float4 _9;
static float4 _46;
static float4 _51;
static float _121;
static bool _145;
static float3 _179;
static float3 _190;
static float4 _274;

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
    _121 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _145 = 1.0000000116860974230803549289703e-07f < _121;
    if (_145)
    {
        float3 _159 = (_46.xyz * 0.0500000007450580596923828125f.xxx) + _9.xyz;
        _51 = float4(_159.x, _159.y, _159.z, _51.w);
        float3 _168 = _51.xyz + (-_GlobalVolumeMin);
        _51 = float4(_168.x, _168.y, _168.z, _51.w);
        float3 _175 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_175.x, _175.y, _175.z, _51.w);
        _179 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f).xyz;
        _190 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f).xyz;
        _190 = (_190 * 2.0f.xxx) + (-1.0f).xxx;
        _190 = _179 * _190;
        float3 _210 = _190 + _190;
        vs_TEXCOORD4 = float4(_210.x, _210.y, _210.z, vs_TEXCOORD4.w);
        _190 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f).xyz;
        _190 = (_190 * 2.0f.xxx) + (-1.0f).xxx;
        _190 = _179 * _190;
        float3 _228 = _190 + _190;
        vs_TEXCOORD5 = float4(_228.x, _228.y, _228.z, vs_TEXCOORD5.w);
        float3 _236 = _Volume3.SampleLevel(sampler_Volume3, _51.xyz, 0.0f).xyz;
        _51 = float4(_236.x, _236.y, _236.z, _51.w);
        float3 _242 = (_51.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _51 = float4(_242.x, _242.y, _242.z, _51.w);
        float3 _248 = _179 * _51.xyz;
        _51 = float4(_248.x, _248.y, _248.z, _51.w);
        float3 _255 = _51.xyz + _51.xyz;
        _51 = float4(_255.x, _255.y, _255.z, _51.w);
        vs_TEXCOORD3 = float4(_179.x, _179.y, _179.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _51.x;
        vs_TEXCOORD4.w = _51.y;
        vs_TEXCOORD5.w = _51.z;
    }
    else
    {
        _274 = float4(unity_SHAr.wz.x, _274.y, _274.z, unity_SHAr.wz.y);
        _274.y = unity_SHAg.w;
        _274.z = unity_SHAb.w;
        vs_TEXCOORD3 = _274;
        _274.x = unity_SHAr.x;
        _274 = float4(_274.x, unity_SHAg.xz.x, _274.z, unity_SHAg.xz.y);
        _274.z = unity_SHAb.x;
        vs_TEXCOORD4 = _274;
        _274.x = unity_SHAr.y;
        _274.y = unity_SHAg.y;
        _274 = float4(_274.x, _274.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _274;
    }
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _46.xyz;
    vs_TEXCOORD0 = _323;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _98 = stage_input._98;
    _323 = stage_input._323;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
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
static float3 _125;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _351;
static uint _354;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _125 : NORMAL;
    float2 _351 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _57;
static float3 _114;
static float _147;
static bool _171;
static float3 _215;
static float4 _303;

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
    _147 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _171 = 1.0000000116860974230803549289703e-07f < _147;
    if (_171)
    {
        float3 _184 = (_19.xyz * 0.0500000007450580596923828125f.xxx) + _114;
        _52 = float4(_184.x, _184.y, _184.z, _52.w);
        float3 _193 = _52.xyz + (-_GlobalVolumeMin);
        _52 = float4(_193.x, _193.y, _193.z, _52.w);
        float3 _200 = _52.xyz * _GlobalVolumeInvSize;
        _52 = float4(_200.x, _200.y, _200.z, _52.w);
        float3 _212 = _Volume0.SampleLevel(sampler_Volume0, _52.xyz, 0.0f).xyz;
        _57 = float4(_212.x, _212.y, _212.z, _57.w);
        _215 = _Volume1.SampleLevel(sampler_Volume1, _52.xyz, 0.0f).xyz;
        _215 = (_215 * 2.0f.xxx) + (-1.0f).xxx;
        _215 = _57.xyz * _215;
        float3 _236 = _215 + _215;
        vs_TEXCOORD4 = float4(_236.x, _236.y, _236.z, vs_TEXCOORD4.w);
        _215 = _Volume2.SampleLevel(sampler_Volume2, _52.xyz, 0.0f).xyz;
        _215 = (_215 * 2.0f.xxx) + (-1.0f).xxx;
        _215 = _57.xyz * _215;
        float3 _255 = _215 + _215;
        vs_TEXCOORD5 = float4(_255.x, _255.y, _255.z, vs_TEXCOORD5.w);
        float3 _263 = _Volume3.SampleLevel(sampler_Volume3, _52.xyz, 0.0f).xyz;
        _52 = float4(_263.x, _263.y, _263.z, _52.w);
        float3 _269 = (_52.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _52 = float4(_269.x, _269.y, _269.z, _52.w);
        float3 _276 = _57.xyz * _52.xyz;
        _52 = float4(_276.x, _276.y, _276.z, _52.w);
        float3 _283 = _52.xyz + _52.xyz;
        _52 = float4(_283.x, _283.y, _283.z, _52.w);
        vs_TEXCOORD3 = float4(_57.xyz.x, _57.xyz.y, _57.xyz.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _52.x;
        vs_TEXCOORD4.w = _52.y;
        vs_TEXCOORD5.w = _52.z;
    }
    else
    {
        _303 = float4(unity_SHAr.wz.x, _303.y, _303.z, unity_SHAr.wz.y);
        _303.y = unity_SHAg.w;
        _303.z = unity_SHAb.w;
        vs_TEXCOORD3 = _303;
        _303.x = unity_SHAr.x;
        _303 = float4(_303.x, unity_SHAg.xz.x, _303.z, unity_SHAg.xz.y);
        _303.z = unity_SHAb.x;
        vs_TEXCOORD4 = _303;
        _303.x = unity_SHAr.y;
        _303.y = unity_SHAg.y;
        _303 = float4(_303.x, _303.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _303;
    }
    vs_TEXCOORD1 = _114;
    vs_TEXCOORD2 = _19.xyz;
    vs_TEXCOORD0 = _351;
    _354 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _125 = stage_input._125;
    _351 = stage_input._351;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD6 = _354;
    return stage_output;
}
#elif PORT_VS == 6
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
static float3 _92;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float vs_TEXCOORD6;
static float2 vs_TEXCOORD0;
static float2 _321;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _92 : NORMAL;
    float2 _321 : TEXCOORD0;
};

static float4 _9;
static float4 _46;
static float4 _52;
static float _116;
static bool _140;
static float3 _148;
static float3 _167;
static float3 _177;
static float4 _247;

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
    _116 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _140 = 1.0000000116860974230803549289703e-07f < _116;
    if (_140)
    {
        _148 = (_52.xyz * 0.0500000007450580596923828125f.xxx) + _9.xyz;
        _148 += (-_GlobalVolumeMin);
        _148 *= _GlobalVolumeInvSize;
        _167 = _Volume0.SampleLevel(sampler_Volume0, _148, 0.0f).xyz;
        _177 = _Volume1.SampleLevel(sampler_Volume1, _148, 0.0f).xyz;
        _177 = (_177 * 2.0f.xxx) + (-1.0f).xxx;
        _177 = _167 * _177;
        float3 _197 = _177 + _177;
        vs_TEXCOORD4 = float4(_197.x, _197.y, _197.z, vs_TEXCOORD4.w);
        _177 = _Volume2.SampleLevel(sampler_Volume2, _148, 0.0f).xyz;
        _177 = (_177 * 2.0f.xxx) + (-1.0f).xxx;
        _177 = _167 * _177;
        float3 _214 = _177 + _177;
        vs_TEXCOORD5 = float4(_214.x, _214.y, _214.z, vs_TEXCOORD5.w);
        _148 = _Volume3.SampleLevel(sampler_Volume3, _148, 0.0f).xyz;
        _148 = (_148 * 2.0f.xxx) + (-1.0f).xxx;
        _148 = _167 * _148;
        _148 += _148;
        vs_TEXCOORD3 = float4(_167.x, _167.y, _167.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _148.x;
        vs_TEXCOORD4.w = _148.y;
        vs_TEXCOORD5.w = _148.z;
    }
    else
    {
        _247 = float4(unity_SHAr.wz.x, _247.y, _247.z, unity_SHAr.wz.y);
        _247.y = unity_SHAg.w;
        _247.z = unity_SHAb.w;
        vs_TEXCOORD3 = _247;
        _247.x = unity_SHAr.x;
        _247 = float4(_247.x, unity_SHAg.xz.x, _247.z, unity_SHAg.xz.y);
        _247.z = unity_SHAb.x;
        vs_TEXCOORD4 = _247;
        _247.x = unity_SHAr.y;
        _247.y = unity_SHAg.y;
        _247 = float4(_247.x, _247.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _247;
    }
    _116 = _46.z / _ProjectionParams.y;
    _116 = (-_116) + 1.0f;
    _116 *= _ProjectionParams.z;
    _116 = max(_116, 0.0f);
    _116 *= unity_FogParams.x;
    _116 *= (-_116);
    vs_TEXCOORD6 = exp2(_116);
    gl_Position = _46;
    vs_TEXCOORD0 = _321;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _52.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _92 = stage_input._92;
    _321 = stage_input._321;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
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
static float3 _120;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 vs_TEXCOORD3;
static float vs_TEXCOORD6;
static float2 vs_TEXCOORD0;
static float2 _371;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _381;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _120 : NORMAL;
    float2 _371 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _52;
static float4 _58;
static float4 _98;
static float _143;
static bool _167;
static float3 _201;
static float3 _212;
static float4 _297;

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
    _143 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _167 = 1.0000000116860974230803549289703e-07f < _143;
    if (_167)
    {
        float3 _181 = (_52.xyz * 0.0500000007450580596923828125f.xxx) + _19.xyz;
        _58 = float4(_181.x, _181.y, _181.z, _58.w);
        float3 _190 = _58.xyz + (-_GlobalVolumeMin);
        _58 = float4(_190.x, _190.y, _190.z, _58.w);
        float3 _197 = _58.xyz * _GlobalVolumeInvSize;
        _58 = float4(_197.x, _197.y, _197.z, _58.w);
        _201 = _Volume0.SampleLevel(sampler_Volume0, _58.xyz, 0.0f).xyz;
        _212 = _Volume1.SampleLevel(sampler_Volume1, _58.xyz, 0.0f).xyz;
        _212 = (_212 * 2.0f.xxx) + (-1.0f).xxx;
        _212 = _201 * _212;
        float3 _233 = _212 + _212;
        vs_TEXCOORD4 = float4(_233.x, _233.y, _233.z, vs_TEXCOORD4.w);
        _212 = _Volume2.SampleLevel(sampler_Volume2, _58.xyz, 0.0f).xyz;
        _212 = (_212 * 2.0f.xxx) + (-1.0f).xxx;
        _212 = _201 * _212;
        float3 _251 = _212 + _212;
        vs_TEXCOORD5 = float4(_251.x, _251.y, _251.z, vs_TEXCOORD5.w);
        float3 _259 = _Volume3.SampleLevel(sampler_Volume3, _58.xyz, 0.0f).xyz;
        _58 = float4(_259.x, _259.y, _259.z, _58.w);
        float3 _265 = (_58.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _58 = float4(_265.x, _265.y, _265.z, _58.w);
        float3 _271 = _201 * _58.xyz;
        _58 = float4(_271.x, _271.y, _271.z, _58.w);
        float3 _278 = _58.xyz + _58.xyz;
        _58 = float4(_278.x, _278.y, _278.z, _58.w);
        vs_TEXCOORD3 = float4(_201.x, _201.y, _201.z, vs_TEXCOORD3.w);
        vs_TEXCOORD3.w = _58.x;
        vs_TEXCOORD4.w = _58.y;
        vs_TEXCOORD5.w = _58.z;
    }
    else
    {
        _297 = float4(unity_SHAr.wz.x, _297.y, _297.z, unity_SHAr.wz.y);
        _297.y = unity_SHAg.w;
        _297.z = unity_SHAb.w;
        vs_TEXCOORD3 = _297;
        _297.x = unity_SHAr.x;
        _297 = float4(_297.x, unity_SHAg.xz.x, _297.z, unity_SHAg.xz.y);
        _297.z = unity_SHAb.x;
        vs_TEXCOORD4 = _297;
        _297.x = unity_SHAr.y;
        _297.y = unity_SHAg.y;
        _297 = float4(_297.x, _297.y, unity_SHAb.yz.x, unity_SHAb.yz.y);
        vs_TEXCOORD5 = _297;
    }
    _143 = _98.z / _ProjectionParams.y;
    _143 = (-_143) + 1.0f;
    _143 *= _ProjectionParams.z;
    _143 = max(_143, 0.0f);
    _143 *= unity_FogParams.x;
    _143 *= (-_143);
    vs_TEXCOORD6 = exp2(_143);
    gl_Position = _98;
    vs_TEXCOORD0 = _371;
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _52.xyz;
    _381 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _120 = stage_input._120;
    _371 = stage_input._371;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD7 = _381;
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
float _Roughness;
float _Run;
float4 _SoakP[16];

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1208;

struct SPIRV_Cross_Output
{
    float4 _1208 : SV_Target0;
};

static float3 _9;
static float3 _19;
static float2 _33;
static float3 _72;
static float4 _90;
static bool _110;
static float4 _114;
static float3 _123;
static bool _141;
static float _145;
static float _151;
static float _216;
static bool _258;
static float3 _303;
static float4 _321;
static float3 _359;
static float3 _367;
static float3 _384;
static float3 _394;
static float3 _408;
static float3 _429;
static float3 _445;
static float3 _464;
static float3 _470;
static float4 _474;
static float3 _544;
static float3 _561;
static float3 _595;
static float3 _655;
static float _710;
static float _717;
static float2 _726;
static float2 _733;
static float2 _743;
static float _785;
static float _1010;
static bool _1222;
static int _1224;

void frag_inner()
{
    float2 _16 = vs_TEXCOORD0 * 2.2999999523162841796875f.xx;
    _9 = float3(_16.x, _16.y, _9.z);
    float2 _29 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xw;
    _19 = float3(_29.x, _29.y, _19.z);
    _33 = (vs_TEXCOORD0 * float2(9.0f, 3.0f)) + 0.37000000476837158203125f.xx;
    _19.z = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _33).w;
    _9 = _19 + (-0.5f).xxx;
    float2 _60 = _9.xy * float2(0.89999997615814208984375f, 0.300000011920928955078125f);
    _9 = float3(_60.x, _60.y, _9.z);
    _9.x = (_9.z * 0.3499999940395355224609375f) + _9.x;
    _72.y = 0.0f;
    float _131;
    float _236;
    for (int _78 = 0; _78 < 16; _78++)
    {
        float3 _106 = vs_TEXCOORD1 + (-_SoakP[_78].xyz);
        _90 = float4(_106.x, _106.y, _106.z, _90.w);
        _110 = _90.y < 0.0f;
        _114.x = _90.y / _Run;
        _123.x = _90.y * 1.5f;
        if (_110)
        {
            _131 = _114.x;
        }
        else
        {
            _131 = _123.x;
        }
        _114.y = _131;
        _141 = _114.y < 0.0f;
        _145 = max(9.9999997473787516355514526367188e-05f, _SoakP[_78].w);
        _151 = (-_114.y) / _145;
        _151 = clamp(_151, 0.0f, 1.0f);
        _151 = (_151 * 0.60000002384185791015625f) + 1.0f;
        _123.x = _141 ? _151 : 1.0f;
        float2 _172 = _123.xx * _90.xz;
        _114 = float4(_172.x, _114.y, _172.y, _114.w);
        _90.x = dot(_114.xyz, _114.xyz);
        _90.x = sqrt(_90.x);
        _90.x /= _145;
        _90.x = (_9.x * 0.550000011920928955078125f) + _90.x;
        _141 = 9.9999997473787516355514526367188e-05f < _SoakP[_78].w;
        _90.x += (-0.3499999940395355224609375f);
        _90.x *= 1.53846156597137451171875f;
        _90.x = clamp(_90.x, 0.0f, 1.0f);
        _216 = (_90.x * (-2.0f)) + 3.0f;
        _90.x *= _90.x;
        _90.x = ((-_216) * _90.x) + 1.0f;
        if (_141)
        {
            _236 = _90.x;
        }
        else
        {
            _236 = 0.0f;
        }
        _90.x = _236;
        _72.y = max(_72.y, _90.x);
    }
    _9.x = _72.y + (-0.0199999995529651641845703125f);
    _258 = _9.x < 0.0f;
    if ((int(_258) * (-1)) != 0)
    {
        discard;
    }
    _9.x = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _9.x = rsqrt(_9.x);
    float3 _282 = _9.xxx * vs_TEXCOORD2;
    _90 = float4(_282.x, _282.y, _282.z, _90.w);
    float3 _290 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _114 = float4(_290.x, _290.y, _290.z, _114.w);
    _9.x = dot(_114.xyz, _114.xyz);
    _9.x = rsqrt(_9.x);
    _303 = _9.xxx * _114.xyz;
    _72.x = (_72.y * 1.25f) + _9.y;
    _72.x = clamp(_72.x, 0.0f, 1.0f);
    _321 = (_72.xxxx * float4(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f, 0.150000035762786865234375f)) + float4(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f, 0.819999992847442626953125f);
    _72.x *= _Roughness;
    float2 _348 = _72.xy * float2(-1.2000000476837158203125f, 1.60000002384185791015625f);
    _72 = float3(_348.x, _72.y, _348.y);
    _72.x = (_Roughness * 2.2000000476837158203125f) + _72.x;
    _359 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _367.x = vs_TEXCOORD4.x;
    _367.y = vs_TEXCOORD5.x;
    _367.z = vs_TEXCOORD3.w;
    _367 *= 0.5f.xxx;
    _384 = float3(vs_TEXCOORD4.yw.x, _384.y, vs_TEXCOORD4.yw.y);
    _384.y = vs_TEXCOORD5.y;
    _384 *= 0.5f.xxx;
    _394.x = vs_TEXCOORD4.z;
    _394 = float3(_394.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _394 *= 0.5f.xxx;
    _33.x = dot(_367, _367);
    _408.x = sqrt(_33.x);
    _33.x = dot(_384, _384);
    _408.y = sqrt(_33.x);
    _33.x = dot(_394, _394);
    _408.z = sqrt(_33.x);
    _429.x = dot(_367, _90.xyz);
    _429.y = dot(_384, _90.xyz);
    _429.z = dot(_394, _90.xyz);
    _445 = max(_408, 9.9999997473787516355514526367188e-06f.xxx);
    _429 /= _445;
    _429 = (_429 * 0.5f.xxx) + 0.5f.xxx;
    _429 = clamp(_429, 0.0f.xxx, 1.0f.xxx);
    _408 /= _359;
    _408 = min(_408, 1.0f.xxx);
    _464 = (_408 * 2.0f.xxx) + 1.0f.xxx;
    _470 = (-_408) + 1.0f.xxx;
    float3 _476 = _408 + 1.0f.xxx;
    _474 = float4(_476.x, _476.y, _476.z, _474.w);
    _470 /= _474.xyz;
    float3 _485 = (-_470) + 1.0f.xxx;
    _474 = float4(_485.x, _485.y, _485.z, _474.w);
    _408 = (_408 * 2.0f.xxx) + 2.0f.xxx;
    _408 *= _474.xyz;
    _429 = log2(_429);
    _429 *= _464;
    _429 = exp2(_429);
    _429 = (_408 * _429) + _470;
    _429 = _359 * _429;
    _429 *= _Bright.xxx;
    _429 = max(_429, float3(float3(_MinLight, _MinLight, _MinLight)));
    float3 _533 = vs_TEXCOORD4.xyz / _359;
    _474 = float4(_533.x, _533.y, _533.z, _474.w);
    _474.x = dot(_474.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _544 = vs_TEXCOORD5.xyz / _359;
    _474.y = dot(_544, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _544.x = vs_TEXCOORD3.w;
    _544.y = vs_TEXCOORD4.w;
    _544.z = vs_TEXCOORD5.w;
    _561 = _544 / _359;
    _474.z = dot(_561, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _33.x = dot(_474.xyz, _474.xyz);
    _33.x = sqrt(_33.x);
    _110 = 9.9999997473787516355514526367188e-05f < _33.x;
    _561 = _474.xyz / _33.xxx;
    float3 _588;
    if (_110)
    {
        _588 = _561;
    }
    else
    {
        _588 = float3(0.0f, 1.0f, 0.0f);
    }
    _561 = _588;
    _595 = _474.yyy * vs_TEXCOORD5.xyz;
    float3 _607 = (_474.xxx * vs_TEXCOORD4.xyz) + _595;
    _474 = float4(_607.x, _607.y, _474.z, _607.z);
    float3 _616 = (_474.zzz * _544) + _474.xyw;
    _474 = float4(_616.x, _616.y, _616.z, _474.w);
    float3 _623 = (_474.xyz * 0.5f.xxx) + _359;
    _474 = float4(_623.x, _623.y, _623.z, _474.w);
    float3 _629 = max(_474.xyz, 0.0f.xxx);
    _474 = float4(_629.x, _629.y, _629.z, _474.w);
    _544 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _33.x = dot(_544, _544);
    _33.x = rsqrt(_33.x);
    _595 = _33.xxx * _544;
    _145 = dot(_90.xyz, _595);
    _145 = clamp(_145, 0.0f, 1.0f);
    _655 = (_LightColor0.xyz * _145.xxx) + _429;
    float3 _671 = (_114.xyz * _9.xxx) + _561;
    _114 = float4(_671.x, _671.y, _671.z, _114.w);
    _9.x = dot(_114.xyz, _114.xyz);
    _9.x = rsqrt(_9.x);
    float3 _688 = _9.xxx * _114.xyz;
    _114 = float4(_688.x, _688.y, _688.z, _114.w);
    _9.x = dot(_90.xyz, _114.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _114.x = dot(_90.xyz, _561);
    _114.x = clamp(_114.x, 0.0f, 1.0f);
    _710 = dot(_90.xyz, _303);
    _710 = clamp(_710, 0.0f, 1.0f);
    _717 = _710 + 9.9999997473787516355514526367188e-05f;
    _72.x *= _72.x;
    _726 = max(_72.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _733 = _726 * _726;
    _9.x *= _9.x;
    _743 = (_726 * _726) + (-1.0f).xx;
    _9.x = (_9.x * _743.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = (_9.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _9.x = _733.x / _9.x;
    _72.x = _726.x * 0.5f;
    _151 = ((-_726.x) * 0.5f) + 1.0f;
    _785 = (_114.x * _151) + _72.x;
    _717 = (_717 * _151) + _72.x;
    _785 = (_785 * _717) + 9.9999997473787516355514526367188e-06f;
    _785 = 0.25f / _785;
    _9.x *= _785;
    _9.x = _114.x * _9.x;
    _544 = (_544 * _33.xxx) + _303;
    _33.x = dot(_544, _544);
    _33.x = rsqrt(_33.x);
    _544 = _33.xxx * _544;
    _33.x = dot(_90.xyz, _544);
    _33.x = clamp(_33.x, 0.0f, 1.0f);
    _33.x *= _33.x;
    _33.x = (_33.x * _743.x) + 1.0f;
    _33.x *= _33.x;
    _33.x = (_33.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _33.x = _733.x / _33.x;
    _72.x = (_145 * _151) + _72.x;
    _72.x = (_72.x * _717) + 9.9999997473787516355514526367188e-06f;
    _72.x = 0.25f / _72.x;
    _72.x *= _33.x;
    _9.y = _145 * _72.x;
    float2 _906 = _9.xy * 0.02199999988079071044921875f.xx;
    _9 = float3(_906.x, _906.y, _9.z);
    float3 _914 = _9.yyy * _LightColor0.xyz;
    _114 = float4(_914.x, _114.y, _914.y, _914.z);
    _9 = (_474.xyz * _9.xxx) + _114.xzw;
    _145 = dot(-_303, _90.xyz);
    _145 += _145;
    float3 _941 = (_90.xyz * (-_145.xxx)) + (-_303);
    _114 = float4(_941.x, _114.y, _941.y, _941.z);
    _303.x = dot(_367, _114.xzw);
    _303.y = dot(_384, _114.xzw);
    _303.z = dot(_394, _114.xzw);
    float3 _961 = _303 / _445;
    _114 = float4(_961.x, _114.y, _961.y, _961.z);
    float3 _967 = (_114.xzw * 0.5f.xxx) + 0.5f.xxx;
    _114 = float4(_967.x, _114.y, _967.y, _967.z);
    float3 _974 = clamp(_114.xzw, 0.0f.xxx, 1.0f.xxx);
    _114 = float4(_974.x, _114.y, _974.y, _974.z);
    float3 _979 = log2(_114.xzw);
    _114 = float4(_979.x, _114.y, _979.y, _979.z);
    float3 _985 = _114.xzw * _464;
    _114 = float4(_985.x, _114.y, _985.y, _985.z);
    float3 _990 = exp2(_114.xzw);
    _114 = float4(_990.x, _114.y, _990.y, _990.z);
    float3 _998 = (_408 * _114.xzw) + _470;
    _114 = float4(_998.x, _114.y, _998.y, _998.z);
    float3 _1004 = _114.xzw * _359;
    _114 = float4(_1004.x, _114.y, _1004.y, _1004.z);
    _145 = (-_710) + 1.0f;
    _1010 = _145 * _145;
    _1010 *= _1010;
    _1010 = _145 * _1010;
    _1010 = (_1010 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _145 = min(_1010, 0.2199999988079071044921875f);
    _145 *= 0.300000011920928955078125f;
    float3 _1033 = _145.xxx * _114.xzw;
    _114 = float4(_1033.x, _114.y, _1033.y, _1033.z);
    _9 = (_114.xzw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _9;
    _145 = _Bright * 2.5f;
    _9 *= _145.xxx;
    _9 = min(_9, 4.0f.xxx);
    _9 = (_321.xyz * _655) + _9;
    _145 = dot(-_90.xyz, _561);
    _145 = (_145 * 0.5f) + 0.20000000298023223876953125f;
    _145 = clamp(_145, 0.0f, 1.0f);
    _90.x = dot(-_90.xyz, _595);
    _90.x = (_90.x * 0.5f) + 0.20000000298023223876953125f;
    _90.x = clamp(_90.x, 0.0f, 1.0f);
    float3 _1092 = _90.xxx * _LightColor0.xyz;
    _90 = float4(_1092.x, _1092.y, _1092.z, _90.w);
    float3 _1102 = (_474.xyz * _145.xxx) + _90.xyz;
    _90 = float4(_1102.x, _1102.y, _1102.z, _90.w);
    float3 _1110 = _90.xyz * _Bright.xxx;
    _90 = float4(_1110.x, _1110.y, _1110.z, _90.w);
    float3 _1117 = _321.xyz * _321.xyz;
    _114 = float4(_1117.x, _114.y, _1117.y, _1117.z);
    float3 _1124 = _90.xyz * _114.xzw;
    _90 = float4(_1124.x, _1124.y, _1124.z, _90.w);
    _9 = (_90.xyz * 0.3499999940395355224609375f.xxx) + _9;
    _90.x = _710 * _710;
    _90.x = (_90.x * _743.y) + 1.0f;
    _123 = max(_429, 0.119999997317790985107421875f.xxx);
    float3 _1160 = _123 * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _90 = float4(_90.x, _1160.x, _1160.y, _1160.z);
    _90.x *= _90.x;
    _90.x = (_90.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _90.x = _733.y / _90.x;
    _90 *= float4(0.02199999988079071044921875f, 2.5f, 2.5f, 2.5f);
    _90.x = min(_90.x, 6.0f);
    float3 _1194 = (_90.yzw * _90.xxx) + _9;
    _90 = float4(_1194.x, _1194.y, _1194.z, _90.w);
    _9.x = min(_72.z, 1.0f);
    _90.w = _321.w * _9.x;
    _1208 = _90;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1208 = _1208;
    return stage_output;
}
#elif PORT_FS == 1
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;
float _Run;
float4 _SoakP[16];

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

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _288;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1229;

struct SPIRV_Cross_Output
{
    float4 _1229 : SV_Target0;
};

static float3 _9;
static float3 _19;
static float2 _33;
static float3 _72;
static float4 _90;
static bool _110;
static float4 _114;
static float3 _123;
static bool _141;
static float _145;
static float _151;
static float _216;
static bool _258;
static uint _286;
static float3 _325;
static float4 _343;
static float3 _381;
static float3 _389;
static float3 _406;
static float3 _416;
static float3 _430;
static float3 _451;
static float3 _467;
static float3 _486;
static float3 _492;
static float4 _496;
static float3 _566;
static float3 _583;
static float3 _617;
static float3 _677;
static float _731;
static float _738;
static float2 _747;
static float2 _754;
static float2 _764;
static float _806;
static float _1031;
static bool _1243;
static int _1245;

void frag_inner()
{
    float2 _16 = vs_TEXCOORD0 * 2.2999999523162841796875f.xx;
    _9 = float3(_16.x, _16.y, _9.z);
    float2 _29 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xw;
    _19 = float3(_29.x, _29.y, _19.z);
    _33 = (vs_TEXCOORD0 * float2(9.0f, 3.0f)) + 0.37000000476837158203125f.xx;
    _19.z = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _33).w;
    _9 = _19 + (-0.5f).xxx;
    float2 _60 = _9.xy * float2(0.89999997615814208984375f, 0.300000011920928955078125f);
    _9 = float3(_60.x, _60.y, _9.z);
    _9.x = (_9.z * 0.3499999940395355224609375f) + _9.x;
    _72.y = 0.0f;
    float _131;
    float _236;
    for (int _78 = 0; _78 < 16; _78++)
    {
        float3 _106 = vs_TEXCOORD1 + (-_SoakP[_78].xyz);
        _90 = float4(_106.x, _106.y, _106.z, _90.w);
        _110 = _90.y < 0.0f;
        _114.x = _90.y / _Run;
        _123.x = _90.y * 1.5f;
        if (_110)
        {
            _131 = _114.x;
        }
        else
        {
            _131 = _123.x;
        }
        _114.y = _131;
        _141 = _114.y < 0.0f;
        _145 = max(9.9999997473787516355514526367188e-05f, _SoakP[_78].w);
        _151 = (-_114.y) / _145;
        _151 = clamp(_151, 0.0f, 1.0f);
        _151 = (_151 * 0.60000002384185791015625f) + 1.0f;
        _123.x = _141 ? _151 : 1.0f;
        float2 _172 = _123.xx * _90.xz;
        _114 = float4(_172.x, _114.y, _172.y, _114.w);
        _90.x = dot(_114.xyz, _114.xyz);
        _90.x = sqrt(_90.x);
        _90.x /= _145;
        _90.x = (_9.x * 0.550000011920928955078125f) + _90.x;
        _141 = 9.9999997473787516355514526367188e-05f < _SoakP[_78].w;
        _90.x += (-0.3499999940395355224609375f);
        _90.x *= 1.53846156597137451171875f;
        _90.x = clamp(_90.x, 0.0f, 1.0f);
        _216 = (_90.x * (-2.0f)) + 3.0f;
        _90.x *= _90.x;
        _90.x = ((-_216) * _90.x) + 1.0f;
        if (_141)
        {
            _236 = _90.x;
        }
        else
        {
            _236 = 0.0f;
        }
        _90.x = _236;
        _72.y = max(_72.y, _90.x);
    }
    _9.x = _72.y + (-0.0199999995529651641845703125f);
    _258 = _9.x < 0.0f;
    if ((int(_258) * (-1)) != 0)
    {
        discard;
    }
    _9.x = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _9.x = rsqrt(_9.x);
    float3 _282 = _9.xxx * vs_TEXCOORD2;
    _90 = float4(_282.x, _282.y, _282.z, _90.w);
    _286 = _288;
    float3 _312 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_286)];
    _114 = float4(_312.x, _312.y, _312.z, _114.w);
    _9.x = dot(_114.xyz, _114.xyz);
    _9.x = rsqrt(_9.x);
    _325 = _9.xxx * _114.xyz;
    _72.x = (_72.y * 1.25f) + _9.y;
    _72.x = clamp(_72.x, 0.0f, 1.0f);
    _343 = (_72.xxxx * float4(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f, 0.150000035762786865234375f)) + float4(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f, 0.819999992847442626953125f);
    _72.x *= _Roughness;
    float2 _370 = _72.xy * float2(-1.2000000476837158203125f, 1.60000002384185791015625f);
    _72 = float3(_370.x, _72.y, _370.y);
    _72.x = (_Roughness * 2.2000000476837158203125f) + _72.x;
    _381 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _389.x = vs_TEXCOORD4.x;
    _389.y = vs_TEXCOORD5.x;
    _389.z = vs_TEXCOORD3.w;
    _389 *= 0.5f.xxx;
    _406 = float3(vs_TEXCOORD4.yw.x, _406.y, vs_TEXCOORD4.yw.y);
    _406.y = vs_TEXCOORD5.y;
    _406 *= 0.5f.xxx;
    _416.x = vs_TEXCOORD4.z;
    _416 = float3(_416.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _416 *= 0.5f.xxx;
    _33.x = dot(_389, _389);
    _430.x = sqrt(_33.x);
    _33.x = dot(_406, _406);
    _430.y = sqrt(_33.x);
    _33.x = dot(_416, _416);
    _430.z = sqrt(_33.x);
    _451.x = dot(_389, _90.xyz);
    _451.y = dot(_406, _90.xyz);
    _451.z = dot(_416, _90.xyz);
    _467 = max(_430, 9.9999997473787516355514526367188e-06f.xxx);
    _451 /= _467;
    _451 = (_451 * 0.5f.xxx) + 0.5f.xxx;
    _451 = clamp(_451, 0.0f.xxx, 1.0f.xxx);
    _430 /= _381;
    _430 = min(_430, 1.0f.xxx);
    _486 = (_430 * 2.0f.xxx) + 1.0f.xxx;
    _492 = (-_430) + 1.0f.xxx;
    float3 _498 = _430 + 1.0f.xxx;
    _496 = float4(_498.x, _498.y, _498.z, _496.w);
    _492 /= _496.xyz;
    float3 _507 = (-_492) + 1.0f.xxx;
    _496 = float4(_507.x, _507.y, _507.z, _496.w);
    _430 = (_430 * 2.0f.xxx) + 2.0f.xxx;
    _430 *= _496.xyz;
    _451 = log2(_451);
    _451 *= _486;
    _451 = exp2(_451);
    _451 = (_430 * _451) + _492;
    _451 = _381 * _451;
    _451 *= _Bright.xxx;
    _451 = max(_451, float3(float3(_MinLight, _MinLight, _MinLight)));
    float3 _555 = vs_TEXCOORD4.xyz / _381;
    _496 = float4(_555.x, _555.y, _555.z, _496.w);
    _496.x = dot(_496.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _566 = vs_TEXCOORD5.xyz / _381;
    _496.y = dot(_566, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _566.x = vs_TEXCOORD3.w;
    _566.y = vs_TEXCOORD4.w;
    _566.z = vs_TEXCOORD5.w;
    _583 = _566 / _381;
    _496.z = dot(_583, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _33.x = dot(_496.xyz, _496.xyz);
    _33.x = sqrt(_33.x);
    _110 = 9.9999997473787516355514526367188e-05f < _33.x;
    _583 = _496.xyz / _33.xxx;
    float3 _610;
    if (_110)
    {
        _610 = _583;
    }
    else
    {
        _610 = float3(0.0f, 1.0f, 0.0f);
    }
    _583 = _610;
    _617 = _496.yyy * vs_TEXCOORD5.xyz;
    float3 _629 = (_496.xxx * vs_TEXCOORD4.xyz) + _617;
    _496 = float4(_629.x, _629.y, _496.z, _629.z);
    float3 _638 = (_496.zzz * _566) + _496.xyw;
    _496 = float4(_638.x, _638.y, _638.z, _496.w);
    float3 _645 = (_496.xyz * 0.5f.xxx) + _381;
    _496 = float4(_645.x, _645.y, _645.z, _496.w);
    float3 _651 = max(_496.xyz, 0.0f.xxx);
    _496 = float4(_651.x, _651.y, _651.z, _496.w);
    _566 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _33.x = dot(_566, _566);
    _33.x = rsqrt(_33.x);
    _617 = _33.xxx * _566;
    _145 = dot(_90.xyz, _617);
    _145 = clamp(_145, 0.0f, 1.0f);
    _677 = (_LightColor0.xyz * _145.xxx) + _451;
    float3 _692 = (_114.xyz * _9.xxx) + _583;
    _114 = float4(_692.x, _692.y, _692.z, _114.w);
    _9.x = dot(_114.xyz, _114.xyz);
    _9.x = rsqrt(_9.x);
    float3 _709 = _9.xxx * _114.xyz;
    _114 = float4(_709.x, _709.y, _709.z, _114.w);
    _9.x = dot(_90.xyz, _114.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _114.x = dot(_90.xyz, _583);
    _114.x = clamp(_114.x, 0.0f, 1.0f);
    _731 = dot(_90.xyz, _325);
    _731 = clamp(_731, 0.0f, 1.0f);
    _738 = _731 + 9.9999997473787516355514526367188e-05f;
    _72.x *= _72.x;
    _747 = max(_72.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _754 = _747 * _747;
    _9.x *= _9.x;
    _764 = (_747 * _747) + (-1.0f).xx;
    _9.x = (_9.x * _764.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = (_9.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _9.x = _754.x / _9.x;
    _72.x = _747.x * 0.5f;
    _151 = ((-_747.x) * 0.5f) + 1.0f;
    _806 = (_114.x * _151) + _72.x;
    _738 = (_738 * _151) + _72.x;
    _806 = (_806 * _738) + 9.9999997473787516355514526367188e-06f;
    _806 = 0.25f / _806;
    _9.x *= _806;
    _9.x = _114.x * _9.x;
    _566 = (_566 * _33.xxx) + _325;
    _33.x = dot(_566, _566);
    _33.x = rsqrt(_33.x);
    _566 = _33.xxx * _566;
    _33.x = dot(_90.xyz, _566);
    _33.x = clamp(_33.x, 0.0f, 1.0f);
    _33.x *= _33.x;
    _33.x = (_33.x * _764.x) + 1.0f;
    _33.x *= _33.x;
    _33.x = (_33.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _33.x = _754.x / _33.x;
    _72.x = (_145 * _151) + _72.x;
    _72.x = (_72.x * _738) + 9.9999997473787516355514526367188e-06f;
    _72.x = 0.25f / _72.x;
    _72.x *= _33.x;
    _9.y = _145 * _72.x;
    float2 _927 = _9.xy * 0.02199999988079071044921875f.xx;
    _9 = float3(_927.x, _927.y, _9.z);
    float3 _935 = _9.yyy * _LightColor0.xyz;
    _114 = float4(_935.x, _114.y, _935.y, _935.z);
    _9 = (_496.xyz * _9.xxx) + _114.xzw;
    _145 = dot(-_325, _90.xyz);
    _145 += _145;
    float3 _962 = (_90.xyz * (-_145.xxx)) + (-_325);
    _114 = float4(_962.x, _114.y, _962.y, _962.z);
    _325.x = dot(_389, _114.xzw);
    _325.y = dot(_406, _114.xzw);
    _325.z = dot(_416, _114.xzw);
    float3 _982 = _325 / _467;
    _114 = float4(_982.x, _114.y, _982.y, _982.z);
    float3 _988 = (_114.xzw * 0.5f.xxx) + 0.5f.xxx;
    _114 = float4(_988.x, _114.y, _988.y, _988.z);
    float3 _995 = clamp(_114.xzw, 0.0f.xxx, 1.0f.xxx);
    _114 = float4(_995.x, _114.y, _995.y, _995.z);
    float3 _1000 = log2(_114.xzw);
    _114 = float4(_1000.x, _114.y, _1000.y, _1000.z);
    float3 _1006 = _114.xzw * _486;
    _114 = float4(_1006.x, _114.y, _1006.y, _1006.z);
    float3 _1011 = exp2(_114.xzw);
    _114 = float4(_1011.x, _114.y, _1011.y, _1011.z);
    float3 _1019 = (_430 * _114.xzw) + _492;
    _114 = float4(_1019.x, _114.y, _1019.y, _1019.z);
    float3 _1025 = _114.xzw * _381;
    _114 = float4(_1025.x, _114.y, _1025.y, _1025.z);
    _145 = (-_731) + 1.0f;
    _1031 = _145 * _145;
    _1031 *= _1031;
    _1031 = _145 * _1031;
    _1031 = (_1031 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _145 = min(_1031, 0.2199999988079071044921875f);
    _145 *= 0.300000011920928955078125f;
    float3 _1054 = _145.xxx * _114.xzw;
    _114 = float4(_1054.x, _114.y, _1054.y, _1054.z);
    _9 = (_114.xzw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _9;
    _145 = _Bright * 2.5f;
    _9 *= _145.xxx;
    _9 = min(_9, 4.0f.xxx);
    _9 = (_343.xyz * _677) + _9;
    _145 = dot(-_90.xyz, _583);
    _145 = (_145 * 0.5f) + 0.20000000298023223876953125f;
    _145 = clamp(_145, 0.0f, 1.0f);
    _90.x = dot(-_90.xyz, _617);
    _90.x = (_90.x * 0.5f) + 0.20000000298023223876953125f;
    _90.x = clamp(_90.x, 0.0f, 1.0f);
    float3 _1113 = _90.xxx * _LightColor0.xyz;
    _90 = float4(_1113.x, _1113.y, _1113.z, _90.w);
    float3 _1123 = (_496.xyz * _145.xxx) + _90.xyz;
    _90 = float4(_1123.x, _1123.y, _1123.z, _90.w);
    float3 _1131 = _90.xyz * _Bright.xxx;
    _90 = float4(_1131.x, _1131.y, _1131.z, _90.w);
    float3 _1138 = _343.xyz * _343.xyz;
    _114 = float4(_1138.x, _114.y, _1138.y, _1138.z);
    float3 _1145 = _90.xyz * _114.xzw;
    _90 = float4(_1145.x, _1145.y, _1145.z, _90.w);
    _9 = (_90.xyz * 0.3499999940395355224609375f.xxx) + _9;
    _90.x = _731 * _731;
    _90.x = (_90.x * _764.y) + 1.0f;
    _123 = max(_451, 0.119999997317790985107421875f.xxx);
    float3 _1181 = _123 * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _90 = float4(_90.x, _1181.x, _1181.y, _1181.z);
    _90.x *= _90.x;
    _90.x = (_90.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _90.x = _754.y / _90.x;
    _90 *= float4(0.02199999988079071044921875f, 2.5f, 2.5f, 2.5f);
    _90.x = min(_90.x, 6.0f);
    float3 _1215 = (_90.yzw * _90.xxx) + _9;
    _90 = float4(_1215.x, _1215.y, _1215.z, _90.w);
    _9.x = min(_72.z, 1.0f);
    _90.w = _343.w * _9.x;
    _1229 = _90;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    _288 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1229 = _1229;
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
float _Roughness;
float _Run;
float4 _SoakP[16];

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1246;

struct SPIRV_Cross_Output
{
    float4 _1246 : SV_Target0;
};

static float4 _9;
static float3 _21;
static float2 _34;
static float2 _75;
static float4 _92;
static bool _112;
static float4 _116;
static float3 _125;
static bool _143;
static float _147;
static float _153;
static float _218;
static bool _260;
static float3 _305;
static float4 _323;
static float3 _360;
static float3 _368;
static float3 _385;
static float3 _395;
static float3 _409;
static float3 _430;
static float3 _446;
static float3 _465;
static float3 _471;
static float4 _475;
static float3 _545;
static float3 _562;
static float3 _596;
static float3 _656;
static float _711;
static float _718;
static float2 _727;
static float2 _734;
static float2 _744;
static float _786;
static float _1013;
static float _1219;
static bool _1260;
static int _1262;

void frag_inner()
{
    float2 _16 = vs_TEXCOORD0 * 2.2999999523162841796875f.xx;
    _9 = float4(_16.x, _16.y, _9.z, _9.w);
    float2 _30 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xw;
    _21 = float3(_30.x, _30.y, _21.z);
    _34 = (vs_TEXCOORD0 * float2(9.0f, 3.0f)) + 0.37000000476837158203125f.xx;
    _21.z = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _34).w;
    float3 _55 = _21 + (-0.5f).xxx;
    _9 = float4(_55.x, _55.y, _55.z, _9.w);
    float2 _63 = _9.xy * float2(0.89999997615814208984375f, 0.300000011920928955078125f);
    _9 = float4(_63.x, _63.y, _9.z, _9.w);
    _9.x = (_9.z * 0.3499999940395355224609375f) + _9.x;
    _75.y = 0.0f;
    float _133;
    float _238;
    for (int _81 = 0; _81 < 16; _81++)
    {
        float3 _108 = vs_TEXCOORD1 + (-_SoakP[_81].xyz);
        _92 = float4(_108.x, _108.y, _108.z, _92.w);
        _112 = _92.y < 0.0f;
        _116.x = _92.y / _Run;
        _125.x = _92.y * 1.5f;
        if (_112)
        {
            _133 = _116.x;
        }
        else
        {
            _133 = _125.x;
        }
        _116.y = _133;
        _143 = _116.y < 0.0f;
        _147 = max(9.9999997473787516355514526367188e-05f, _SoakP[_81].w);
        _153 = (-_116.y) / _147;
        _153 = clamp(_153, 0.0f, 1.0f);
        _153 = (_153 * 0.60000002384185791015625f) + 1.0f;
        _125.x = _143 ? _153 : 1.0f;
        float2 _174 = _125.xx * _92.xz;
        _116 = float4(_174.x, _116.y, _174.y, _116.w);
        _92.x = dot(_116.xyz, _116.xyz);
        _92.x = sqrt(_92.x);
        _92.x /= _147;
        _92.x = (_9.x * 0.550000011920928955078125f) + _92.x;
        _143 = 9.9999997473787516355514526367188e-05f < _SoakP[_81].w;
        _92.x += (-0.3499999940395355224609375f);
        _92.x *= 1.53846156597137451171875f;
        _92.x = clamp(_92.x, 0.0f, 1.0f);
        _218 = (_92.x * (-2.0f)) + 3.0f;
        _92.x *= _92.x;
        _92.x = ((-_218) * _92.x) + 1.0f;
        if (_143)
        {
            _238 = _92.x;
        }
        else
        {
            _238 = 0.0f;
        }
        _92.x = _238;
        _75.y = max(_75.y, _92.x);
    }
    _9.x = _75.y + (-0.0199999995529651641845703125f);
    _260 = _9.x < 0.0f;
    if ((int(_260) * (-1)) != 0)
    {
        discard;
    }
    _9.x = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _9.x = rsqrt(_9.x);
    float3 _284 = _9.xxx * vs_TEXCOORD2;
    _92 = float4(_284.x, _284.y, _284.z, _92.w);
    float3 _292 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _116 = float4(_292.x, _292.y, _292.z, _116.w);
    _9.x = dot(_116.xyz, _116.xyz);
    _9.x = rsqrt(_9.x);
    _305 = _9.xxx * _116.xyz;
    _75.x = (_75.y * 1.25f) + _9.y;
    _75.x = clamp(_75.x, 0.0f, 1.0f);
    _323 = (_75.xxxx * float4(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f, 0.150000035762786865234375f)) + float4(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f, 0.819999992847442626953125f);
    _75.x *= _Roughness;
    float2 _349 = _75 * float2(-1.2000000476837158203125f, 1.60000002384185791015625f);
    _9 = float4(_9.x, _349.x, _9.z, _349.y);
    _75.x = (_Roughness * 2.2000000476837158203125f) + _9.y;
    _360 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _368.x = vs_TEXCOORD4.x;
    _368.y = vs_TEXCOORD5.x;
    _368.z = vs_TEXCOORD3.w;
    _368 *= 0.5f.xxx;
    _385 = float3(vs_TEXCOORD4.yw.x, _385.y, vs_TEXCOORD4.yw.y);
    _385.y = vs_TEXCOORD5.y;
    _385 *= 0.5f.xxx;
    _395.x = vs_TEXCOORD4.z;
    _395 = float3(_395.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _395 *= 0.5f.xxx;
    _34.x = dot(_368, _368);
    _409.x = sqrt(_34.x);
    _34.x = dot(_385, _385);
    _409.y = sqrt(_34.x);
    _34.x = dot(_395, _395);
    _409.z = sqrt(_34.x);
    _430.x = dot(_368, _92.xyz);
    _430.y = dot(_385, _92.xyz);
    _430.z = dot(_395, _92.xyz);
    _446 = max(_409, 9.9999997473787516355514526367188e-06f.xxx);
    _430 /= _446;
    _430 = (_430 * 0.5f.xxx) + 0.5f.xxx;
    _430 = clamp(_430, 0.0f.xxx, 1.0f.xxx);
    _409 /= _360;
    _409 = min(_409, 1.0f.xxx);
    _465 = (_409 * 2.0f.xxx) + 1.0f.xxx;
    _471 = (-_409) + 1.0f.xxx;
    float3 _477 = _409 + 1.0f.xxx;
    _475 = float4(_477.x, _477.y, _477.z, _475.w);
    _471 /= _475.xyz;
    float3 _486 = (-_471) + 1.0f.xxx;
    _475 = float4(_486.x, _486.y, _486.z, _475.w);
    _409 = (_409 * 2.0f.xxx) + 2.0f.xxx;
    _409 *= _475.xyz;
    _430 = log2(_430);
    _430 *= _465;
    _430 = exp2(_430);
    _430 = (_409 * _430) + _471;
    _430 = _360 * _430;
    _430 *= _Bright.xxx;
    _430 = max(_430, float3(float3(_MinLight, _MinLight, _MinLight)));
    float3 _534 = vs_TEXCOORD4.xyz / _360;
    _475 = float4(_534.x, _534.y, _534.z, _475.w);
    _475.x = dot(_475.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _545 = vs_TEXCOORD5.xyz / _360;
    _475.y = dot(_545, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _545.x = vs_TEXCOORD3.w;
    _545.y = vs_TEXCOORD4.w;
    _545.z = vs_TEXCOORD5.w;
    _562 = _545 / _360;
    _475.z = dot(_562, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _34.x = dot(_475.xyz, _475.xyz);
    _34.x = sqrt(_34.x);
    _112 = 9.9999997473787516355514526367188e-05f < _34.x;
    _562 = _475.xyz / _34.xxx;
    float3 _589;
    if (_112)
    {
        _589 = _562;
    }
    else
    {
        _589 = float3(0.0f, 1.0f, 0.0f);
    }
    _562 = _589;
    _596 = _475.yyy * vs_TEXCOORD5.xyz;
    float3 _608 = (_475.xxx * vs_TEXCOORD4.xyz) + _596;
    _475 = float4(_608.x, _608.y, _475.z, _608.z);
    float3 _617 = (_475.zzz * _545) + _475.xyw;
    _475 = float4(_617.x, _617.y, _617.z, _475.w);
    float3 _624 = (_475.xyz * 0.5f.xxx) + _360;
    _475 = float4(_624.x, _624.y, _624.z, _475.w);
    float3 _630 = max(_475.xyz, 0.0f.xxx);
    _475 = float4(_630.x, _630.y, _630.z, _475.w);
    _545 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _34.x = dot(_545, _545);
    _34.x = rsqrt(_34.x);
    _596 = _34.xxx * _545;
    _147 = dot(_92.xyz, _596);
    _147 = clamp(_147, 0.0f, 1.0f);
    _656 = (_LightColor0.xyz * _147.xxx) + _430;
    float3 _672 = (_116.xyz * _9.xxx) + _562;
    _116 = float4(_672.x, _672.y, _672.z, _116.w);
    _9.x = dot(_116.xyz, _116.xyz);
    _9.x = rsqrt(_9.x);
    float3 _689 = _9.xxx * _116.xyz;
    _116 = float4(_689.x, _689.y, _689.z, _116.w);
    _9.x = dot(_92.xyz, _116.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _116.x = dot(_92.xyz, _562);
    _116.x = clamp(_116.x, 0.0f, 1.0f);
    _711 = dot(_92.xyz, _305);
    _711 = clamp(_711, 0.0f, 1.0f);
    _718 = _711 + 9.9999997473787516355514526367188e-05f;
    _75.x *= _75.x;
    _727 = max(_75.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _734 = _727 * _727;
    _9.x *= _9.x;
    _744 = (_727 * _727) + (-1.0f).xx;
    _9.x = (_9.x * _744.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = (_9.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _9.x = _734.x / _9.x;
    _75.x = _727.x * 0.5f;
    _153 = ((-_727.x) * 0.5f) + 1.0f;
    _786 = (_116.x * _153) + _75.x;
    _718 = (_718 * _153) + _75.x;
    _786 = (_786 * _718) + 9.9999997473787516355514526367188e-06f;
    _786 = 0.25f / _786;
    _9.x *= _786;
    _9.x = _116.x * _9.x;
    _545 = (_545 * _34.xxx) + _305;
    _34.x = dot(_545, _545);
    _34.x = rsqrt(_34.x);
    _545 = _34.xxx * _545;
    _34.x = dot(_92.xyz, _545);
    _34.x = clamp(_34.x, 0.0f, 1.0f);
    _34.x *= _34.x;
    _34.x = (_34.x * _744.x) + 1.0f;
    _34.x *= _34.x;
    _34.x = (_34.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _34.x = _734.x / _34.x;
    _75.x = (_147 * _153) + _75.x;
    _75.x = (_75.x * _718) + 9.9999997473787516355514526367188e-06f;
    _75.x = 0.25f / _75.x;
    _75.x *= _34.x;
    _9.y = _147 * _75.x;
    float2 _907 = _9.xy * 0.02199999988079071044921875f.xx;
    _9 = float4(_907.x, _907.y, _9.z, _9.w);
    float3 _915 = _9.yyy * _LightColor0.xyz;
    _116 = float4(_915.x, _116.y, _915.y, _915.z);
    float3 _925 = (_475.xyz * _9.xxx) + _116.xzw;
    _9 = float4(_925.x, _925.y, _925.z, _9.w);
    _147 = dot(-_305, _92.xyz);
    _147 += _147;
    float3 _944 = (_92.xyz * (-_147.xxx)) + (-_305);
    _116 = float4(_944.x, _116.y, _944.y, _944.z);
    _305.x = dot(_368, _116.xzw);
    _305.y = dot(_385, _116.xzw);
    _305.z = dot(_395, _116.xzw);
    float3 _964 = _305 / _446;
    _116 = float4(_964.x, _116.y, _964.y, _964.z);
    float3 _970 = (_116.xzw * 0.5f.xxx) + 0.5f.xxx;
    _116 = float4(_970.x, _116.y, _970.y, _970.z);
    float3 _977 = clamp(_116.xzw, 0.0f.xxx, 1.0f.xxx);
    _116 = float4(_977.x, _116.y, _977.y, _977.z);
    float3 _982 = log2(_116.xzw);
    _116 = float4(_982.x, _116.y, _982.y, _982.z);
    float3 _988 = _116.xzw * _465;
    _116 = float4(_988.x, _116.y, _988.y, _988.z);
    float3 _993 = exp2(_116.xzw);
    _116 = float4(_993.x, _116.y, _993.y, _993.z);
    float3 _1001 = (_409 * _116.xzw) + _471;
    _116 = float4(_1001.x, _116.y, _1001.y, _1001.z);
    float3 _1007 = _116.xzw * _360;
    _116 = float4(_1007.x, _116.y, _1007.y, _1007.z);
    _147 = (-_711) + 1.0f;
    _1013 = _147 * _147;
    _1013 *= _1013;
    _1013 = _147 * _1013;
    _1013 = (_1013 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _147 = min(_1013, 0.2199999988079071044921875f);
    _147 *= 0.300000011920928955078125f;
    float3 _1036 = _147.xxx * _116.xzw;
    _116 = float4(_1036.x, _116.y, _1036.y, _1036.z);
    float3 _1047 = (_116.xzw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _9.xyz;
    _9 = float4(_1047.x, _1047.y, _1047.z, _9.w);
    _147 = _Bright * 2.5f;
    float3 _1058 = _9.xyz * _147.xxx;
    _9 = float4(_1058.x, _1058.y, _1058.z, _9.w);
    _9 = min(_9, float4(4.0f, 4.0f, 4.0f, 1.0f));
    float3 _1071 = (_323.xyz * _656) + _9.xyz;
    _9 = float4(_1071.x, _1071.y, _1071.z, _9.w);
    _147 = dot(-_92.xyz, _562);
    _147 = (_147 * 0.5f) + 0.20000000298023223876953125f;
    _147 = clamp(_147, 0.0f, 1.0f);
    _92.x = dot(-_92.xyz, _596);
    _92.x = (_92.x * 0.5f) + 0.20000000298023223876953125f;
    _92.x = clamp(_92.x, 0.0f, 1.0f);
    float3 _1104 = _92.xxx * _LightColor0.xyz;
    _92 = float4(_1104.x, _1104.y, _1104.z, _92.w);
    float3 _1114 = (_475.xyz * _147.xxx) + _92.xyz;
    _92 = float4(_1114.x, _1114.y, _1114.z, _92.w);
    float3 _1122 = _92.xyz * _Bright.xxx;
    _92 = float4(_1122.x, _1122.y, _1122.z, _92.w);
    float3 _1129 = _323.xyz * _323.xyz;
    _116 = float4(_1129.x, _116.y, _1129.y, _1129.z);
    float3 _1136 = _92.xyz * _116.xzw;
    _92 = float4(_1136.x, _1136.y, _1136.z, _92.w);
    float3 _1145 = (_92.xyz * 0.3499999940395355224609375f.xxx) + _9.xyz;
    _9 = float4(_1145.x, _1145.y, _1145.z, _9.w);
    _92.x = _711 * _711;
    _92.x = (_92.x * _744.y) + 1.0f;
    _125 = max(_430, 0.119999997317790985107421875f.xxx);
    float3 _1175 = _125 * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _92 = float4(_92.x, _1175.x, _1175.y, _1175.z);
    _92.x *= _92.x;
    _92.x = (_92.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _92.x = _734.y / _92.x;
    _92 *= float4(0.02199999988079071044921875f, 2.5f, 2.5f, 2.5f);
    _92.x = min(_92.x, 6.0f);
    float3 _1210 = (_92.yzw * _92.xxx) + _9.xyz;
    _9 = float4(_1210.x, _1210.y, _1210.z, _9.w);
    _92.w = _323.w * _9.w;
    _1219 = vs_TEXCOORD6;
    _1219 = clamp(_1219, 0.0f, 1.0f);
    float3 _1231 = _9.xyz + (-unity_FogColor.xyz);
    _9 = float4(_1231.x, _1231.y, _1231.z, _9.w);
    float3 _1242 = (_1219.xxx * _9.xyz) + unity_FogColor.xyz;
    _92 = float4(_1242.x, _1242.y, _1242.z, _92.w);
    _1246 = _92;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1246 = _1246;
    return stage_output;
}
#elif PORT_FS == 3
float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;
float _Run;
float4 _SoakP[16];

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

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _290;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1266;

struct SPIRV_Cross_Output
{
    float4 _1266 : SV_Target0;
};

static float4 _9;
static float3 _21;
static float2 _34;
static float2 _75;
static float4 _92;
static bool _112;
static float4 _116;
static float3 _125;
static bool _143;
static float _147;
static float _153;
static float _218;
static bool _260;
static uint _288;
static float3 _326;
static float4 _344;
static float3 _381;
static float3 _389;
static float3 _406;
static float3 _416;
static float3 _430;
static float3 _451;
static float3 _467;
static float3 _486;
static float3 _492;
static float4 _496;
static float3 _566;
static float3 _583;
static float3 _617;
static float3 _677;
static float _732;
static float _739;
static float2 _748;
static float2 _755;
static float2 _765;
static float _807;
static float _1034;
static float _1240;
static bool _1280;
static int _1282;

void frag_inner()
{
    float2 _16 = vs_TEXCOORD0 * 2.2999999523162841796875f.xx;
    _9 = float4(_16.x, _16.y, _9.z, _9.w);
    float2 _30 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xw;
    _21 = float3(_30.x, _30.y, _21.z);
    _34 = (vs_TEXCOORD0 * float2(9.0f, 3.0f)) + 0.37000000476837158203125f.xx;
    _21.z = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _34).w;
    float3 _55 = _21 + (-0.5f).xxx;
    _9 = float4(_55.x, _55.y, _55.z, _9.w);
    float2 _63 = _9.xy * float2(0.89999997615814208984375f, 0.300000011920928955078125f);
    _9 = float4(_63.x, _63.y, _9.z, _9.w);
    _9.x = (_9.z * 0.3499999940395355224609375f) + _9.x;
    _75.y = 0.0f;
    float _133;
    float _238;
    for (int _81 = 0; _81 < 16; _81++)
    {
        float3 _108 = vs_TEXCOORD1 + (-_SoakP[_81].xyz);
        _92 = float4(_108.x, _108.y, _108.z, _92.w);
        _112 = _92.y < 0.0f;
        _116.x = _92.y / _Run;
        _125.x = _92.y * 1.5f;
        if (_112)
        {
            _133 = _116.x;
        }
        else
        {
            _133 = _125.x;
        }
        _116.y = _133;
        _143 = _116.y < 0.0f;
        _147 = max(9.9999997473787516355514526367188e-05f, _SoakP[_81].w);
        _153 = (-_116.y) / _147;
        _153 = clamp(_153, 0.0f, 1.0f);
        _153 = (_153 * 0.60000002384185791015625f) + 1.0f;
        _125.x = _143 ? _153 : 1.0f;
        float2 _174 = _125.xx * _92.xz;
        _116 = float4(_174.x, _116.y, _174.y, _116.w);
        _92.x = dot(_116.xyz, _116.xyz);
        _92.x = sqrt(_92.x);
        _92.x /= _147;
        _92.x = (_9.x * 0.550000011920928955078125f) + _92.x;
        _143 = 9.9999997473787516355514526367188e-05f < _SoakP[_81].w;
        _92.x += (-0.3499999940395355224609375f);
        _92.x *= 1.53846156597137451171875f;
        _92.x = clamp(_92.x, 0.0f, 1.0f);
        _218 = (_92.x * (-2.0f)) + 3.0f;
        _92.x *= _92.x;
        _92.x = ((-_218) * _92.x) + 1.0f;
        if (_143)
        {
            _238 = _92.x;
        }
        else
        {
            _238 = 0.0f;
        }
        _92.x = _238;
        _75.y = max(_75.y, _92.x);
    }
    _9.x = _75.y + (-0.0199999995529651641845703125f);
    _260 = _9.x < 0.0f;
    if ((int(_260) * (-1)) != 0)
    {
        discard;
    }
    _9.x = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _9.x = rsqrt(_9.x);
    float3 _284 = _9.xxx * vs_TEXCOORD2;
    _92 = float4(_284.x, _284.y, _284.z, _92.w);
    _288 = _290;
    float3 _313 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_288)];
    _116 = float4(_313.x, _313.y, _313.z, _116.w);
    _9.x = dot(_116.xyz, _116.xyz);
    _9.x = rsqrt(_9.x);
    _326 = _9.xxx * _116.xyz;
    _75.x = (_75.y * 1.25f) + _9.y;
    _75.x = clamp(_75.x, 0.0f, 1.0f);
    _344 = (_75.xxxx * float4(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f, 0.150000035762786865234375f)) + float4(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f, 0.819999992847442626953125f);
    _75.x *= _Roughness;
    float2 _370 = _75 * float2(-1.2000000476837158203125f, 1.60000002384185791015625f);
    _9 = float4(_9.x, _370.x, _9.z, _370.y);
    _75.x = (_Roughness * 2.2000000476837158203125f) + _9.y;
    _381 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _389.x = vs_TEXCOORD4.x;
    _389.y = vs_TEXCOORD5.x;
    _389.z = vs_TEXCOORD3.w;
    _389 *= 0.5f.xxx;
    _406 = float3(vs_TEXCOORD4.yw.x, _406.y, vs_TEXCOORD4.yw.y);
    _406.y = vs_TEXCOORD5.y;
    _406 *= 0.5f.xxx;
    _416.x = vs_TEXCOORD4.z;
    _416 = float3(_416.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _416 *= 0.5f.xxx;
    _34.x = dot(_389, _389);
    _430.x = sqrt(_34.x);
    _34.x = dot(_406, _406);
    _430.y = sqrt(_34.x);
    _34.x = dot(_416, _416);
    _430.z = sqrt(_34.x);
    _451.x = dot(_389, _92.xyz);
    _451.y = dot(_406, _92.xyz);
    _451.z = dot(_416, _92.xyz);
    _467 = max(_430, 9.9999997473787516355514526367188e-06f.xxx);
    _451 /= _467;
    _451 = (_451 * 0.5f.xxx) + 0.5f.xxx;
    _451 = clamp(_451, 0.0f.xxx, 1.0f.xxx);
    _430 /= _381;
    _430 = min(_430, 1.0f.xxx);
    _486 = (_430 * 2.0f.xxx) + 1.0f.xxx;
    _492 = (-_430) + 1.0f.xxx;
    float3 _498 = _430 + 1.0f.xxx;
    _496 = float4(_498.x, _498.y, _498.z, _496.w);
    _492 /= _496.xyz;
    float3 _507 = (-_492) + 1.0f.xxx;
    _496 = float4(_507.x, _507.y, _507.z, _496.w);
    _430 = (_430 * 2.0f.xxx) + 2.0f.xxx;
    _430 *= _496.xyz;
    _451 = log2(_451);
    _451 *= _486;
    _451 = exp2(_451);
    _451 = (_430 * _451) + _492;
    _451 = _381 * _451;
    _451 *= _Bright.xxx;
    _451 = max(_451, float3(float3(_MinLight, _MinLight, _MinLight)));
    float3 _555 = vs_TEXCOORD4.xyz / _381;
    _496 = float4(_555.x, _555.y, _555.z, _496.w);
    _496.x = dot(_496.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _566 = vs_TEXCOORD5.xyz / _381;
    _496.y = dot(_566, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _566.x = vs_TEXCOORD3.w;
    _566.y = vs_TEXCOORD4.w;
    _566.z = vs_TEXCOORD5.w;
    _583 = _566 / _381;
    _496.z = dot(_583, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _34.x = dot(_496.xyz, _496.xyz);
    _34.x = sqrt(_34.x);
    _112 = 9.9999997473787516355514526367188e-05f < _34.x;
    _583 = _496.xyz / _34.xxx;
    float3 _610;
    if (_112)
    {
        _610 = _583;
    }
    else
    {
        _610 = float3(0.0f, 1.0f, 0.0f);
    }
    _583 = _610;
    _617 = _496.yyy * vs_TEXCOORD5.xyz;
    float3 _629 = (_496.xxx * vs_TEXCOORD4.xyz) + _617;
    _496 = float4(_629.x, _629.y, _496.z, _629.z);
    float3 _638 = (_496.zzz * _566) + _496.xyw;
    _496 = float4(_638.x, _638.y, _638.z, _496.w);
    float3 _645 = (_496.xyz * 0.5f.xxx) + _381;
    _496 = float4(_645.x, _645.y, _645.z, _496.w);
    float3 _651 = max(_496.xyz, 0.0f.xxx);
    _496 = float4(_651.x, _651.y, _651.z, _496.w);
    _566 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _34.x = dot(_566, _566);
    _34.x = rsqrt(_34.x);
    _617 = _34.xxx * _566;
    _147 = dot(_92.xyz, _617);
    _147 = clamp(_147, 0.0f, 1.0f);
    _677 = (_LightColor0.xyz * _147.xxx) + _451;
    float3 _693 = (_116.xyz * _9.xxx) + _583;
    _116 = float4(_693.x, _693.y, _693.z, _116.w);
    _9.x = dot(_116.xyz, _116.xyz);
    _9.x = rsqrt(_9.x);
    float3 _710 = _9.xxx * _116.xyz;
    _116 = float4(_710.x, _710.y, _710.z, _116.w);
    _9.x = dot(_92.xyz, _116.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _116.x = dot(_92.xyz, _583);
    _116.x = clamp(_116.x, 0.0f, 1.0f);
    _732 = dot(_92.xyz, _326);
    _732 = clamp(_732, 0.0f, 1.0f);
    _739 = _732 + 9.9999997473787516355514526367188e-05f;
    _75.x *= _75.x;
    _748 = max(_75.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _755 = _748 * _748;
    _9.x *= _9.x;
    _765 = (_748 * _748) + (-1.0f).xx;
    _9.x = (_9.x * _765.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = (_9.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _9.x = _755.x / _9.x;
    _75.x = _748.x * 0.5f;
    _153 = ((-_748.x) * 0.5f) + 1.0f;
    _807 = (_116.x * _153) + _75.x;
    _739 = (_739 * _153) + _75.x;
    _807 = (_807 * _739) + 9.9999997473787516355514526367188e-06f;
    _807 = 0.25f / _807;
    _9.x *= _807;
    _9.x = _116.x * _9.x;
    _566 = (_566 * _34.xxx) + _326;
    _34.x = dot(_566, _566);
    _34.x = rsqrt(_34.x);
    _566 = _34.xxx * _566;
    _34.x = dot(_92.xyz, _566);
    _34.x = clamp(_34.x, 0.0f, 1.0f);
    _34.x *= _34.x;
    _34.x = (_34.x * _765.x) + 1.0f;
    _34.x *= _34.x;
    _34.x = (_34.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _34.x = _755.x / _34.x;
    _75.x = (_147 * _153) + _75.x;
    _75.x = (_75.x * _739) + 9.9999997473787516355514526367188e-06f;
    _75.x = 0.25f / _75.x;
    _75.x *= _34.x;
    _9.y = _147 * _75.x;
    float2 _928 = _9.xy * 0.02199999988079071044921875f.xx;
    _9 = float4(_928.x, _928.y, _9.z, _9.w);
    float3 _936 = _9.yyy * _LightColor0.xyz;
    _116 = float4(_936.x, _116.y, _936.y, _936.z);
    float3 _946 = (_496.xyz * _9.xxx) + _116.xzw;
    _9 = float4(_946.x, _946.y, _946.z, _9.w);
    _147 = dot(-_326, _92.xyz);
    _147 += _147;
    float3 _965 = (_92.xyz * (-_147.xxx)) + (-_326);
    _116 = float4(_965.x, _116.y, _965.y, _965.z);
    _326.x = dot(_389, _116.xzw);
    _326.y = dot(_406, _116.xzw);
    _326.z = dot(_416, _116.xzw);
    float3 _985 = _326 / _467;
    _116 = float4(_985.x, _116.y, _985.y, _985.z);
    float3 _991 = (_116.xzw * 0.5f.xxx) + 0.5f.xxx;
    _116 = float4(_991.x, _116.y, _991.y, _991.z);
    float3 _998 = clamp(_116.xzw, 0.0f.xxx, 1.0f.xxx);
    _116 = float4(_998.x, _116.y, _998.y, _998.z);
    float3 _1003 = log2(_116.xzw);
    _116 = float4(_1003.x, _116.y, _1003.y, _1003.z);
    float3 _1009 = _116.xzw * _486;
    _116 = float4(_1009.x, _116.y, _1009.y, _1009.z);
    float3 _1014 = exp2(_116.xzw);
    _116 = float4(_1014.x, _116.y, _1014.y, _1014.z);
    float3 _1022 = (_430 * _116.xzw) + _492;
    _116 = float4(_1022.x, _116.y, _1022.y, _1022.z);
    float3 _1028 = _116.xzw * _381;
    _116 = float4(_1028.x, _116.y, _1028.y, _1028.z);
    _147 = (-_732) + 1.0f;
    _1034 = _147 * _147;
    _1034 *= _1034;
    _1034 = _147 * _1034;
    _1034 = (_1034 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _147 = min(_1034, 0.2199999988079071044921875f);
    _147 *= 0.300000011920928955078125f;
    float3 _1057 = _147.xxx * _116.xzw;
    _116 = float4(_1057.x, _116.y, _1057.y, _1057.z);
    float3 _1068 = (_116.xzw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _9.xyz;
    _9 = float4(_1068.x, _1068.y, _1068.z, _9.w);
    _147 = _Bright * 2.5f;
    float3 _1079 = _9.xyz * _147.xxx;
    _9 = float4(_1079.x, _1079.y, _1079.z, _9.w);
    _9 = min(_9, float4(4.0f, 4.0f, 4.0f, 1.0f));
    float3 _1092 = (_344.xyz * _677) + _9.xyz;
    _9 = float4(_1092.x, _1092.y, _1092.z, _9.w);
    _147 = dot(-_92.xyz, _583);
    _147 = (_147 * 0.5f) + 0.20000000298023223876953125f;
    _147 = clamp(_147, 0.0f, 1.0f);
    _92.x = dot(-_92.xyz, _617);
    _92.x = (_92.x * 0.5f) + 0.20000000298023223876953125f;
    _92.x = clamp(_92.x, 0.0f, 1.0f);
    float3 _1125 = _92.xxx * _LightColor0.xyz;
    _92 = float4(_1125.x, _1125.y, _1125.z, _92.w);
    float3 _1135 = (_496.xyz * _147.xxx) + _92.xyz;
    _92 = float4(_1135.x, _1135.y, _1135.z, _92.w);
    float3 _1143 = _92.xyz * _Bright.xxx;
    _92 = float4(_1143.x, _1143.y, _1143.z, _92.w);
    float3 _1150 = _344.xyz * _344.xyz;
    _116 = float4(_1150.x, _116.y, _1150.y, _1150.z);
    float3 _1157 = _92.xyz * _116.xzw;
    _92 = float4(_1157.x, _1157.y, _1157.z, _92.w);
    float3 _1166 = (_92.xyz * 0.3499999940395355224609375f.xxx) + _9.xyz;
    _9 = float4(_1166.x, _1166.y, _1166.z, _9.w);
    _92.x = _732 * _732;
    _92.x = (_92.x * _765.y) + 1.0f;
    _125 = max(_451, 0.119999997317790985107421875f.xxx);
    float3 _1196 = _125 * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _92 = float4(_92.x, _1196.x, _1196.y, _1196.z);
    _92.x *= _92.x;
    _92.x = (_92.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _92.x = _755.y / _92.x;
    _92 *= float4(0.02199999988079071044921875f, 2.5f, 2.5f, 2.5f);
    _92.x = min(_92.x, 6.0f);
    float3 _1231 = (_92.yzw * _92.xxx) + _9.xyz;
    _9 = float4(_1231.x, _1231.y, _1231.z, _9.w);
    _92.w = _344.w * _9.w;
    _1240 = vs_TEXCOORD6;
    _1240 = clamp(_1240, 0.0f, 1.0f);
    float3 _1251 = _9.xyz + (-unity_FogColor.xyz);
    _9 = float4(_1251.x, _1251.y, _1251.z, _9.w);
    float3 _1262 = (_1240.xxx * _9.xyz) + unity_FogColor.xyz;
    _92 = float4(_1262.x, _1262.y, _1262.z, _92.w);
    _1266 = _92;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    _290 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1266 = _1266;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
