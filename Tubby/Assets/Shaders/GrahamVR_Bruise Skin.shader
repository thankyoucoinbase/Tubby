// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Bruise Skin"
{
    Properties
    {
        _GoreNoiseTex ("Noise", 2D) = "gray" {}
        _Bright ("Brightness", Range(0.5, 3)) = 1
        _MinLight ("Never darker than", Range(0, 0.5)) = 0.05000000074505806
        _EyeGlint ("Glint toward the eye", Range(0, 1)) = 0.30000001192092896
        _Roughness ("Wet roughness", Range(0.019999999552965164, 1)) = 0.14000000059604645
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
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float2 io_TEXCOORD5 : TEXCOORD5;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float2 io_TEXCOORD5 : TEXCOORD5;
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
    nointerpolation uint io_TEXCOORD5 : TEXCOORD5;
    float2 io_TEXCOORD6 : TEXCOORD6;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    nointerpolation uint io_TEXCOORD5 : TEXCOORD5;
    float2 io_TEXCOORD6 : TEXCOORD6;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float2 io_TEXCOORD6 : TEXCOORD6;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float2 io_TEXCOORD6 : TEXCOORD6;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    nointerpolation uint io_TEXCOORD6 : TEXCOORD6;
    float2 io_TEXCOORD7 : TEXCOORD7;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float4 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    nointerpolation uint io_TEXCOORD6 : TEXCOORD6;
    float2 io_TEXCOORD7 : TEXCOORD7;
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
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD0;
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
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = _278;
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
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD0;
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
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD6 = _310;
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
    stage_output.io_TEXCOORD3 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD0;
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
    stage_output.io_TEXCOORD3 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD5 = _354;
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
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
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
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD6 = _381;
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
float _SlapCount;
float4 _SlapP[10];
float4 _SlapS[10];
float4 _SlapD[10];
float4 _SlapA[10];

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1925;

struct SPIRV_Cross_Output
{
    float4 _1925 : SV_Target0;
};

static float3 _9;
static float _27;
static float3 _29;
static float _31;
static int _34;
static bool _44;
static float _52;
static float4 _75;
static float3 _101;
static float3 _120;
static bool _150;
static int _176;
static float2 _184;
static float3 _195;
static float3 _204;
static float3 _222;
static float _239;
static float4 _252;
static float2 _395;
static float _516;
static float _542;
static float _587;
static float _615;
static float _632;
static bool _693;
static bool _760;
static float _784;
static float _790;
static float _806;
static bool _839;
static float _928;
static bool _977;
static float3 _1093;
static float3 _1116;
static float3 _1130;
static float3 _1149;
static float3 _1155;
static float3 _1159;
static float4 _1228;
static bool _1235;
static float3 _1241;
static float3 _1256;
static float3 _1279;
static float4 _1323;
static float3 _1338;
static float3 _1355;
static bool _1369;
static float3 _1386;
static float3 _1442;
static float _1487;
static float2 _1501;
static float2 _1513;
static float _1551;
static float _1557;
static float _1722;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _9.x = rsqrt(_9.x);
    _9 = _9.xxx * vs_TEXCOORD2;
    _27 = 0.0f;
    _29.x = 0.0f;
    _31 = 0.0f;
    _34 = 0;
    float _892;
    while (true)
    {
        _44 = _34 >= 10;
        if (_44)
        {
            break;
        }
        _52 = float(_34);
        _44 = _52 >= _SlapCount;
        if (_44)
        {
            break;
        }
        float3 _85 = vs_TEXCOORD1 + (-_SlapP[_34].xyz);
        _75 = float4(_85.x, _85.y, _85.z, _75.w);
        _52 = max(9.9999997473787516355514526367188e-05f, _SlapP[_34].w);
        float3 _98 = _75.xyz / _52.xxx;
        _75 = float4(_98.x, _98.y, _98.z, _75.w);
        _101.x = dot(_75.xyz, _SlapS[_34].xyz);
        _101.y = dot(_75.xyz, _SlapD[_34].xyz);
        _120 = _SlapS[_34].zxy * _SlapD[_34].yzx;
        _120 = (_SlapS[_34].yzx * _SlapD[_34].zxy) + (-_120);
        _52 = dot(_75.xyz, _120);
        _44 = 1.60000002384185791015625f < abs(_52);
        _150 = 3.2000000476837158203125f < abs(_101.x);
        _44 = _44 || _150;
        _150 = _101.y < (-3.0f);
        _44 = _44 || _150;
        _150 = 7.0f < _101.y;
        _44 = _44 || _150;
        if (_44)
        {
            _176 = _34 + 1;
            _34 = _176;
            continue;
        }
        _184 = (_101.xy * 0.12999999523162841796875f.xx) + _SlapS[_34].ww;
        _195 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _184, 0.0f).xyz;
        _204 = float3(3.099999904632568359375f, 78.1999969482421875f, 7.69999980926513671875f) * _SlapS[_34].www;
        _184 = (_101.xy * 0.4699999988079071044921875f.xx) + _204.xx;
        _222 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _184, 0.0f).xyz;
        _52 = dot(_75.xyz, _75.xyz);
        _52 = sqrt(_52);
        _75 = _195.xyyz + (-0.5f).xxxx;
        _239 = _75.z * 1.10000002384185791015625f;
        _75.x = (_75.x * 1.5f) + _52;
        _252 = _222.yxzx + (-0.5f).xxxx;
        _75.x = (_252.x * 0.5f) + _75.x;
        _75.x += (-0.5f);
        _75.x *= 0.71428573131561279296875f;
        _75.x = clamp(_75.x, 0.0f, 1.0f);
        _184.x = (_75.x * (-2.0f)) + 3.0f;
        _75.x *= _75.x;
        _75.x = ((-_184.x) * _75.x) + 1.0f;
        _75.x *= _SlapA[_34].x;
        _184.x = (_SlapD[_34].w * 0.3499999940395355224609375f) + 0.64999997615814208984375f;
        _75.x *= _184.x;
        _27 = max(_27, _75.x);
        _75.x = (_252.y * 0.89999997615814208984375f) + _52;
        _75.x += (-0.100000001490116119384765625f);
        _75.x *= 0.95238101482391357421875f;
        _75.x = clamp(_75.x, 0.0f, 1.0f);
        _184.x = (_75.x * (-2.0f)) + 3.0f;
        _75.x *= _75.x;
        _75.x = ((-_184.x) * _75.x) + 1.0f;
        _75.x *= _SlapA[_34].x;
        _29.x = max(_29.x, _75.x);
        _75.x = (_75.y * 0.699999988079071044921875f) + _101.y;
        _75.x = (_252.z * 0.119999997317790985107421875f) + abs(_75.x);
        _395.x = ((-_SlapD[_34].w) * 0.3499999940395355224609375f) + abs(_101.x);
        _395.x += (-0.20000000298023223876953125f);
        _395.x = clamp(_395.x, 0.0f, 1.0f);
        _75.x = (_395.x * 1.5f) + _75.x;
        _75.x += (-0.0500000007450580596923828125f);
        _75.x *= 6.666666507720947265625f;
        _75.x = clamp(_75.x, 0.0f, 1.0f);
        _395.x = (_75.x * (-2.0f)) + 3.0f;
        _75.x *= _75.x;
        _75.x = ((-_395.x) * _75.x) + 1.0f;
        _395.x = _52 * 0.3448275625705718994140625f;
        _52 = (_52 * 0.949999988079071044921875f) + _239;
        _52 = (_252.w * 0.800000011920928955078125f) + _52;
        _239 = 1.0f + (-_SlapD[_34].w);
        _52 = (_239 * 0.180000007152557373046875f) + _52;
        _52 += (-0.300000011920928955078125f);
        _52 *= 3.8461539745330810546875f;
        _52 = clamp(_52, 0.0f, 1.0f);
        _239 = (_52 * (-2.0f)) + 3.0f;
        _52 *= _52;
        _52 = ((-_239) * _52) + 1.0f;
        _239 = (_252.x * 0.1599999964237213134765625f) + _101.x;
        _239 *= 3.400000095367431640625f;
        _184.x = floor(_239);
        _239 = frac(_239);
        _239 += (-0.5f);
        _516 = _184.x * 0.294117629528045654296875f;
        _184.x = (_184.x * 12.9899997711181640625f) + _204.y;
        _184.x = sin(_184.x);
        _184.x *= 43758.5f;
        _184.x = frac(_184.x);
        _542 = _184.x * 57.310001373291015625f;
        _542 = frac(_542);
        _184.x *= _184.x;
        _184.x = (_184.x * 5.19999980926513671875f) + 0.60000002384185791015625f;
        _184.x *= _SlapD[_34].w;
        _184.x *= _SlapA[_34].y;
        _516 = (-abs(_516)) + 1.5f;
        _516 = clamp(_516, 0.0f, 1.0f);
        _252.x = _516 * _184.x;
        _587 = (_542 * 0.13999998569488525390625f) + 0.100000001490116119384765625f;
        _252.x = max(_252.x, 0.00999999977648258209228515625f);
        _252.x = _101.y / _252.x;
        _252.x = clamp(_252.x, 0.0f, 1.0f);
        _252.x = ((-_252.x) * 0.449999988079071044921875f) + 1.0f;
        _615 = ((-_184.x) * _516) + _101.y;
        _615 += 0.119999997317790985107421875f;
        _615 = abs(_615) * 4.545454502105712890625f;
        _615 = min(_615, 1.0f);
        _632 = (_615 * (-2.0f)) + 3.0f;
        _615 *= _615;
        _615 = ((-_632) * _615) + 1.0f;
        _615 *= 0.100000001490116119384765625f;
        _252.x = (_587 * _252.x) + _615;
        _587 = _252.x * 0.300000011920928955078125f;
        _615 = _542 + (-0.5f);
        _239 = (_615 * 0.4000000059604644775390625f) + _239;
        _239 = ((-_252.x) * 0.699999988079071044921875f) + abs(_239);
        _252.x = 1.0f / _587;
        _239 *= _252.x;
        _239 = clamp(_239, 0.0f, 1.0f);
        _252.x = (_239 * (-2.0f)) + 3.0f;
        _239 *= _239;
        _239 = ((-_252.x) * _239) + 1.0f;
        _693 = _101.y >= 0.0f;
        _252.x = float(_693);
        _239 *= _252.x;
        _252.x = (_184.x * _516) + (-0.0599999986588954925537109375f);
        _184.x = (_184.x * _516) + (-_252.x);
        _516 = _101.y + (-_252.x);
        _184.x = 1.0f / _184.x;
        _184.x *= _516;
        _184.x = clamp(_184.x, 0.0f, 1.0f);
        _516 = (_184.x * (-2.0f)) + 3.0f;
        _184.x *= _184.x;
        _184.x = ((-_516) * _184.x) + 1.0f;
        _239 *= _184.x;
        _760 = _542 >= 0.3499999940395355224609375f;
        _184.x = float(_760);
        _395.y = _239 * _184.x;
        _395.x = min(_395.x, 1.0f);
        float2 _781 = (_101.xy * 0.300000011920928955078125f.xx) + _204.zz;
        _101 = float3(_781.x, _781.y, _101.z);
        _784 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _101.xy, 0.0f).x;
        _790 = _395.x * _395.x;
        _101.x = ((-_790) * 0.300000011920928955078125f) + _784;
        _101.x += (-0.0599999986588954925537109375f);
        _806 = (_75.w * 0.300000011920928955078125f) + _101.x;
        _806 = (_SlapD[_34].w * 0.039999999105930328369140625f) + _806;
        _806 += (-0.60000002384185791015625f);
        _806 *= 25.0000247955322265625f;
        _806 = clamp(_806, 0.0f, 1.0f);
        _101.x = (_806 * (-2.0f)) + 3.0f;
        _806 *= _806;
        _806 *= _101.x;
        _839 = 0.9900000095367431640625f >= _395.x;
        _395.x = float(_839);
        _395.x *= _806;
        _150 = 0.5f < _SlapA[_34].w;
        _101.x = dot(_9, _120);
        _101.x = abs(_101.x) + (-0.25f);
        _101.x *= 3.3333332538604736328125f;
        _101.x = clamp(_101.x, 0.0f, 1.0f);
        _790 = (_101.x * (-2.0f)) + 3.0f;
        _101.x *= _101.x;
        _101.x *= _790;
        if (_150)
        {
            _892 = _101.x;
        }
        else
        {
            _892 = 1.0f;
        }
        _806 = _892;
        _52 = max(_52, _75.x);
        float2 _907 = _395.yx * float2(0.85000002384185791015625f, 0.60000002384185791015625f);
        _75 = float4(_907.x, _907.y, _75.z, _75.w);
        _75.x = max(_75.y, _75.x);
        _52 = max(_52, _75.x);
        _52 *= _806;
        _31 = max(_52, _31);
        _34++;
    }
    _928 = _27 * 0.86000001430511474609375f;
    _29.z = _31 + (-0.119999997317790985107421875f);
    float2 _940 = _29.xz * float2(0.85000002384185791015625f, 5.5555553436279296875f);
    _29 = float3(_940.x, _29.y, _940.y);
    float2 _947 = clamp(_29.xz, 0.0f.xx, 1.0f.xx);
    _29 = float3(_947.x, _29.y, _947.y);
    _75.x = (_29.z * (-2.0f)) + 3.0f;
    _52 = _29.z * _29.z;
    _52 *= _75.x;
    _75.x = max(_928, _52);
    _75.x = min(_75.x, 1.0f);
    _75.x += (-0.0199999995529651641845703125f);
    _977 = _75.x < 0.0f;
    if ((int(_977) * (-1)) != 0)
    {
        discard;
    }
    _75.x = _27 + (-0.119999997317790985107421875f);
    _75.x *= 3.333333492279052734375f;
    _75.x = clamp(_75.x, 0.0f, 1.0f);
    _395.x = (_75.x * (-2.0f)) + 3.0f;
    _75.x *= _75.x;
    _75.x *= _395.x;
    float3 _1027 = (_75.xxx * float3(-0.0099999904632568359375f, -0.085000000894069671630859375f, 0.04500000178813934326171875f)) + float3(0.1599999964237213134765625f, 0.100000001490116119384765625f, 0.02999999932944774627685546875f);
    _75 = float4(_1027.x, _1027.y, _1027.z, _75.w);
    _101 = (-_75.xyz) + float3(0.0350000001490116119384765625f, 0.006000000052154064178466796875f, 0.0350000001490116119384765625f);
    float3 _1043 = (_29.xxx * _101) + _75.xyz;
    _75 = float4(_1043.x, _1043.y, _1043.z, _75.w);
    _101 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _120.x = vs_TEXCOORD4.x;
    _120.y = vs_TEXCOORD5.x;
    _120.z = vs_TEXCOORD3.w;
    _120 *= 0.5f.xxx;
    _252 = float4(vs_TEXCOORD4.yw.x, _252.y, vs_TEXCOORD4.yw.y, _252.w);
    _252.y = vs_TEXCOORD5.y;
    float3 _1077 = _252.xyz * 0.5f.xxx;
    _252 = float4(_1077.x, _1077.y, _1077.z, _252.w);
    _204.x = vs_TEXCOORD4.z;
    _204 = float3(_204.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _204 *= 0.5f.xxx;
    _29.x = dot(_120, _120);
    _1093.x = sqrt(_29.x);
    _29.x = dot(_252.xyz, _252.xyz);
    _1093.y = sqrt(_29.x);
    _29.x = dot(_204, _204);
    _1093.z = sqrt(_29.x);
    _1116.x = dot(_120, _9);
    _1116.y = dot(_252.xyz, _9);
    _1116.z = dot(_204, _9);
    _1130 = max(_1093, 9.9999997473787516355514526367188e-06f.xxx);
    _1116 /= _1130;
    _1116 = (_1116 * 0.5f.xxx) + 0.5f.xxx;
    _1116 = clamp(_1116, 0.0f.xxx, 1.0f.xxx);
    _1093 /= _101;
    _1093 = min(_1093, 1.0f.xxx);
    _1149 = (_1093 * 2.0f.xxx) + 1.0f.xxx;
    _1155 = (-_1093) + 1.0f.xxx;
    _1159 = _1093 + 1.0f.xxx;
    _1155 /= _1159;
    _1159 = (-_1155) + 1.0f.xxx;
    _1093 = (_1093 * 2.0f.xxx) + 2.0f.xxx;
    _1093 *= _1159;
    _1116 = log2(_1116);
    _1116 *= _1149;
    _1116 = exp2(_1116);
    _1116 = (_1093 * _1116) + _1155;
    _1116 = _101 * _1116;
    _29.x = dot(_9, _WorldSpaceLightPos0.xyz);
    _29.x = clamp(_29.x, 0.0f, 1.0f);
    _1159 = (_LightColor0.xyz * _29.xxx) + _1116;
    _1159 = max(_1159, float3(float3(_MinLight, _MinLight, _MinLight)));
    _1159 *= _Bright.xxx;
    float3 _1232 = _75.xyz * _1159;
    _1228 = float4(_1232.x, _1232.y, _1232.z, _1228.w);
    _1235 = 0.0f < _52;
    if (_1235)
    {
        _1241 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
        _29.x = dot(_1241, _1241);
        _29.x = rsqrt(_29.x);
        _1256 = _29.xxx * _1241;
        _31 += (-0.25f);
        _31 *= 1.4285714626312255859375f;
        _31 = clamp(_31, 0.0f, 1.0f);
        _806 = (_31 * (-2.0f)) + 3.0f;
        _31 *= _31;
        _31 *= _806;
        _806 = min(_31, 1.0f);
        _1279 = (_806.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
        _806 = _Roughness + _Roughness;
        _31 = (_31 * (-_Roughness)) + _806;
        _1116 *= _Bright.xxx;
        _1116 = max(_1116, float3(float3(_MinLight, _MinLight, _MinLight)));
        float3 _1327 = vs_TEXCOORD4.xyz / _101;
        _1323 = float4(_1327.x, _1327.y, _1327.z, _1323.w);
        _1323.x = dot(_1323.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _1338 = vs_TEXCOORD5.xyz / _101;
        _1323.y = dot(_1338, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _1338.x = vs_TEXCOORD3.w;
        _1338.y = vs_TEXCOORD4.w;
        _1338.z = vs_TEXCOORD5.w;
        _1355 = _1338 / _101;
        _1323.z = dot(_1355, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _806 = dot(_1323.xyz, _1323.xyz);
        _806 = sqrt(_806);
        _1369 = 9.9999997473787516355514526367188e-05f < _806;
        _1355 = _1323.xyz / _806.xxx;
        float3 _1379;
        if (_1369)
        {
            _1379 = _1355;
        }
        else
        {
            _1379 = float3(0.0f, 1.0f, 0.0f);
        }
        _1355 = _1379;
        _1386 = _1323.yyy * vs_TEXCOORD5.xyz;
        float3 _1398 = (_1323.xxx * vs_TEXCOORD4.xyz) + _1386;
        _1323 = float4(_1398.x, _1398.y, _1323.z, _1398.z);
        float3 _1407 = (_1323.zzz * _1338) + _1323.xyw;
        _1323 = float4(_1407.x, _1407.y, _1407.z, _1323.w);
        float3 _1414 = (_1323.xyz * 0.5f.xxx) + _101;
        _1323 = float4(_1414.x, _1414.y, _1414.z, _1323.w);
        float3 _1420 = max(_1323.xyz, 0.0f.xxx);
        _1323 = float4(_1420.x, _1420.y, _1420.z, _1323.w);
        _1338 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
        _806 = dot(_1338, _1338);
        _806 = rsqrt(_806);
        _1386 = _806.xxx * _1338;
        _516 = dot(_9, _1386);
        _516 = clamp(_516, 0.0f, 1.0f);
        _1442 = (_LightColor0.xyz * _516.xxx) + _1116;
        _1241 = (_1241 * _29.xxx) + _1355;
        _29.x = dot(_1241, _1241);
        _29.x = rsqrt(_29.x);
        _1241 = _29.xxx * _1241;
        _29.x = dot(_9, _1241);
        _29.x = clamp(_29.x, 0.0f, 1.0f);
        _542 = dot(_9, _1355);
        _542 = clamp(_542, 0.0f, 1.0f);
        _632 = dot(_9, _1256);
        _632 = clamp(_632, 0.0f, 1.0f);
        _1487 = _632 + 9.9999997473787516355514526367188e-05f;
        _31 *= _31;
        float2 _1498 = max(_31.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
        _1241 = float3(_1498.x, _1498.y, _1241.z);
        _1501 = _1241.xy * _1241.xy;
        _29.x *= _29.x;
        _1513 = (_1241.xy * _1241.xy) + (-1.0f).xx;
        _29.x = (_29.x * _1513.x) + 1.0f;
        _29.x *= _29.x;
        _29.x = (_29.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _29.x = _1501.x / _29.x;
        _31 = _1241.x * 0.5f;
        _1551 = ((-_1241.x) * 0.5f) + 1.0f;
        _1557 = (_542 * _1551) + _31;
        _1487 = (_1487 * _1551) + _31;
        _1557 = (_1557 * _1487) + 9.9999997473787516355514526367188e-06f;
        _1557 = 0.25f / _1557;
        _29.x *= _1557;
        _29.x = _542 * _29.x;
        _1338 = (_1338 * _806.xxx) + _1256;
        _806 = dot(_1338, _1338);
        _806 = rsqrt(_806);
        _1338 = _806.xxx * _1338;
        _806 = dot(_9, _1338);
        _806 = clamp(_806, 0.0f, 1.0f);
        _806 *= _806;
        _806 = (_806 * _1513.x) + 1.0f;
        _806 *= _806;
        _806 = (_806 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _806 = _1501.x / _806;
        _31 = (_516 * _1551) + _31;
        _31 = (_31 * _1487) + 9.9999997473787516355514526367188e-06f;
        _31 = 0.25f / _31;
        _31 *= _806;
        _29.y = _516 * _31;
        float2 _1645 = _29.xy * 0.02199999988079071044921875f.xx;
        _29 = float3(_1645.x, _1645.y, _29.z);
        _1241 = _29.yyy * _LightColor0.xyz;
        _1241 = (_1323.xyz * _29.xxx) + _1241;
        _29.x = dot(-_1256, _9);
        _29.x += _29.x;
        _1256 = (_9 * (-_29.xxx)) + (-_1256);
        _120.x = dot(_120, _1256);
        _120.y = dot(_252.xyz, _1256);
        _120.z = dot(_204, _1256);
        _120 /= _1130;
        _120 = (_120 * 0.5f.xxx) + 0.5f.xxx;
        _120 = clamp(_120, 0.0f.xxx, 1.0f.xxx);
        _120 = log2(_120);
        _120 *= _1149;
        _120 = exp2(_120);
        _120 = (_1093 * _120) + _1155;
        _101 *= _120;
        _29.x = (-_632) + 1.0f;
        _1722 = _29.x * _29.x;
        _1722 *= _1722;
        _1722 = _29.x * _1722;
        _1722 = (_1722 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
        _29.x = min(_1722, 0.2199999988079071044921875f);
        _29.x *= 0.300000011920928955078125f;
        _101 = _29.xxx * _101;
        _101 = (_101 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _1241;
        _29.x = _Bright * 2.5f;
        _101 = _29.xxx * _101;
        _101 = min(_101, 4.0f.xxx);
        _101 = (_1279 * _1442) + _101;
        _29.x = dot(-_9, _1355);
        _29.x = (_29.x * 0.5f) + 0.20000000298023223876953125f;
        _29.x = clamp(_29.x, 0.0f, 1.0f);
        _9.x = dot(-_9, _1386);
        _9.x = (_9.x * 0.5f) + 0.20000000298023223876953125f;
        _9.x = clamp(_9.x, 0.0f, 1.0f);
        _9 = _9.xxx * _LightColor0.xyz;
        _9 = (_1323.xyz * _29.xxx) + _9;
        _9 *= _Bright.xxx;
        _120 = _1279 * _1279;
        _9 *= _120;
        _9 = (_9 * 0.3499999940395355224609375f.xxx) + _101;
        _29.x = _632 * _632;
        _29.x = (_29.x * _1513.y) + 1.0f;
        _101 = max(_1116, 0.119999997317790985107421875f.xxx);
        _101 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
        _101 *= 2.5f.xxx;
        _29.x *= _29.x;
        _29.x = (_29.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _29.x = _1501.y / _29.x;
        _29.x *= 0.02199999988079071044921875f;
        _29.x = min(_29.x, 6.0f);
        _9 = (_101 * _29.xxx) + _9;
        _9 = ((-_75.xyz) * _1159) + _9;
        float3 _1908 = (_52.xxx * _9) + _1228.xyz;
        _1228 = float4(_1908.x, _1908.y, _1908.z, _1228.w);
    }
    _9.x = ((-_27) * 0.86000001430511474609375f) + 0.959999978542327880859375f;
    _1228.w = (_52 * _9.x) + _928;
    _1925 = _1228;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD4;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1925 = _1925;
    return stage_output;
}
#elif PORT_FS == 1
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;
float _SlapCount;
float4 _SlapP[10];
float4 _SlapS[10];
float4 _SlapD[10];
float4 _SlapA[10];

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

static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static uint _1243;
static float4 _1945;

struct SPIRV_Cross_Output
{
    float4 _1945 : SV_Target0;
};

static float3 _9;
static float _27;
static float3 _29;
static float _31;
static int _34;
static bool _44;
static float _52;
static float4 _75;
static float3 _101;
static float3 _121;
static bool _151;
static int _177;
static float2 _185;
static float3 _196;
static float3 _205;
static float3 _223;
static float _240;
static float4 _253;
static float2 _395;
static float _516;
static float _542;
static float _587;
static float _615;
static float _632;
static bool _693;
static bool _760;
static float _784;
static float _790;
static float _806;
static bool _839;
static float _928;
static bool _977;
static float3 _1093;
static float3 _1116;
static float3 _1130;
static float3 _1149;
static float3 _1155;
static float3 _1159;
static float4 _1227;
static bool _1234;
static uint _1241;
static float3 _1245;
static float3 _1276;
static float3 _1299;
static float4 _1343;
static float3 _1358;
static float3 _1375;
static bool _1389;
static float3 _1406;
static float3 _1462;
static float _1507;
static float2 _1521;
static float2 _1533;
static float _1571;
static float _1577;
static float _1742;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _9.x = rsqrt(_9.x);
    _9 = _9.xxx * vs_TEXCOORD2;
    _27 = 0.0f;
    _29.x = 0.0f;
    _31 = 0.0f;
    _34 = 0;
    float _892;
    while (true)
    {
        _44 = _34 >= 10;
        if (_44)
        {
            break;
        }
        _52 = float(_34);
        _44 = _52 >= _SlapCount;
        if (_44)
        {
            break;
        }
        float3 _85 = vs_TEXCOORD1 + (-_SlapP[_34].xyz);
        _75 = float4(_85.x, _85.y, _85.z, _75.w);
        _52 = max(9.9999997473787516355514526367188e-05f, _SlapP[_34].w);
        float3 _98 = _75.xyz / _52.xxx;
        _75 = float4(_98.x, _98.y, _98.z, _75.w);
        _101.x = dot(_75.xyz, _SlapS[_34].xyz);
        _101.y = dot(_75.xyz, _SlapD[_34].xyz);
        _121 = _SlapS[_34].zxy * _SlapD[_34].yzx;
        _121 = (_SlapS[_34].yzx * _SlapD[_34].zxy) + (-_121);
        _52 = dot(_75.xyz, _121);
        _44 = 1.60000002384185791015625f < abs(_52);
        _151 = 3.2000000476837158203125f < abs(_101.x);
        _44 = _44 || _151;
        _151 = _101.y < (-3.0f);
        _44 = _44 || _151;
        _151 = 7.0f < _101.y;
        _44 = _44 || _151;
        if (_44)
        {
            _177 = _34 + 1;
            _34 = _177;
            continue;
        }
        _185 = (_101.xy * 0.12999999523162841796875f.xx) + _SlapS[_34].ww;
        _196 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _185, 0.0f).xyz;
        _205 = float3(3.099999904632568359375f, 78.1999969482421875f, 7.69999980926513671875f) * _SlapS[_34].www;
        _185 = (_101.xy * 0.4699999988079071044921875f.xx) + _205.xx;
        _223 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _185, 0.0f).xyz;
        _52 = dot(_75.xyz, _75.xyz);
        _52 = sqrt(_52);
        _75 = _196.xyyz + (-0.5f).xxxx;
        _240 = _75.z * 1.10000002384185791015625f;
        _75.x = (_75.x * 1.5f) + _52;
        _253 = _223.yxzx + (-0.5f).xxxx;
        _75.x = (_253.x * 0.5f) + _75.x;
        _75.x += (-0.5f);
        _75.x *= 0.71428573131561279296875f;
        _75.x = clamp(_75.x, 0.0f, 1.0f);
        _185.x = (_75.x * (-2.0f)) + 3.0f;
        _75.x *= _75.x;
        _75.x = ((-_185.x) * _75.x) + 1.0f;
        _75.x *= _SlapA[_34].x;
        _185.x = (_SlapD[_34].w * 0.3499999940395355224609375f) + 0.64999997615814208984375f;
        _75.x *= _185.x;
        _27 = max(_27, _75.x);
        _75.x = (_253.y * 0.89999997615814208984375f) + _52;
        _75.x += (-0.100000001490116119384765625f);
        _75.x *= 0.95238101482391357421875f;
        _75.x = clamp(_75.x, 0.0f, 1.0f);
        _185.x = (_75.x * (-2.0f)) + 3.0f;
        _75.x *= _75.x;
        _75.x = ((-_185.x) * _75.x) + 1.0f;
        _75.x *= _SlapA[_34].x;
        _29.x = max(_29.x, _75.x);
        _75.x = (_75.y * 0.699999988079071044921875f) + _101.y;
        _75.x = (_253.z * 0.119999997317790985107421875f) + abs(_75.x);
        _395.x = ((-_SlapD[_34].w) * 0.3499999940395355224609375f) + abs(_101.x);
        _395.x += (-0.20000000298023223876953125f);
        _395.x = clamp(_395.x, 0.0f, 1.0f);
        _75.x = (_395.x * 1.5f) + _75.x;
        _75.x += (-0.0500000007450580596923828125f);
        _75.x *= 6.666666507720947265625f;
        _75.x = clamp(_75.x, 0.0f, 1.0f);
        _395.x = (_75.x * (-2.0f)) + 3.0f;
        _75.x *= _75.x;
        _75.x = ((-_395.x) * _75.x) + 1.0f;
        _395.x = _52 * 0.3448275625705718994140625f;
        _52 = (_52 * 0.949999988079071044921875f) + _240;
        _52 = (_253.w * 0.800000011920928955078125f) + _52;
        _240 = 1.0f + (-_SlapD[_34].w);
        _52 = (_240 * 0.180000007152557373046875f) + _52;
        _52 += (-0.300000011920928955078125f);
        _52 *= 3.8461539745330810546875f;
        _52 = clamp(_52, 0.0f, 1.0f);
        _240 = (_52 * (-2.0f)) + 3.0f;
        _52 *= _52;
        _52 = ((-_240) * _52) + 1.0f;
        _240 = (_253.x * 0.1599999964237213134765625f) + _101.x;
        _240 *= 3.400000095367431640625f;
        _185.x = floor(_240);
        _240 = frac(_240);
        _240 += (-0.5f);
        _516 = _185.x * 0.294117629528045654296875f;
        _185.x = (_185.x * 12.9899997711181640625f) + _205.y;
        _185.x = sin(_185.x);
        _185.x *= 43758.5f;
        _185.x = frac(_185.x);
        _542 = _185.x * 57.310001373291015625f;
        _542 = frac(_542);
        _185.x *= _185.x;
        _185.x = (_185.x * 5.19999980926513671875f) + 0.60000002384185791015625f;
        _185.x *= _SlapD[_34].w;
        _185.x *= _SlapA[_34].y;
        _516 = (-abs(_516)) + 1.5f;
        _516 = clamp(_516, 0.0f, 1.0f);
        _253.x = _516 * _185.x;
        _587 = (_542 * 0.13999998569488525390625f) + 0.100000001490116119384765625f;
        _253.x = max(_253.x, 0.00999999977648258209228515625f);
        _253.x = _101.y / _253.x;
        _253.x = clamp(_253.x, 0.0f, 1.0f);
        _253.x = ((-_253.x) * 0.449999988079071044921875f) + 1.0f;
        _615 = ((-_185.x) * _516) + _101.y;
        _615 += 0.119999997317790985107421875f;
        _615 = abs(_615) * 4.545454502105712890625f;
        _615 = min(_615, 1.0f);
        _632 = (_615 * (-2.0f)) + 3.0f;
        _615 *= _615;
        _615 = ((-_632) * _615) + 1.0f;
        _615 *= 0.100000001490116119384765625f;
        _253.x = (_587 * _253.x) + _615;
        _587 = _253.x * 0.300000011920928955078125f;
        _615 = _542 + (-0.5f);
        _240 = (_615 * 0.4000000059604644775390625f) + _240;
        _240 = ((-_253.x) * 0.699999988079071044921875f) + abs(_240);
        _253.x = 1.0f / _587;
        _240 *= _253.x;
        _240 = clamp(_240, 0.0f, 1.0f);
        _253.x = (_240 * (-2.0f)) + 3.0f;
        _240 *= _240;
        _240 = ((-_253.x) * _240) + 1.0f;
        _693 = _101.y >= 0.0f;
        _253.x = float(_693);
        _240 *= _253.x;
        _253.x = (_185.x * _516) + (-0.0599999986588954925537109375f);
        _185.x = (_185.x * _516) + (-_253.x);
        _516 = _101.y + (-_253.x);
        _185.x = 1.0f / _185.x;
        _185.x *= _516;
        _185.x = clamp(_185.x, 0.0f, 1.0f);
        _516 = (_185.x * (-2.0f)) + 3.0f;
        _185.x *= _185.x;
        _185.x = ((-_516) * _185.x) + 1.0f;
        _240 *= _185.x;
        _760 = _542 >= 0.3499999940395355224609375f;
        _185.x = float(_760);
        _395.y = _240 * _185.x;
        _395.x = min(_395.x, 1.0f);
        float2 _781 = (_101.xy * 0.300000011920928955078125f.xx) + _205.zz;
        _101 = float3(_781.x, _781.y, _101.z);
        _784 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _101.xy, 0.0f).x;
        _790 = _395.x * _395.x;
        _101.x = ((-_790) * 0.300000011920928955078125f) + _784;
        _101.x += (-0.0599999986588954925537109375f);
        _806 = (_75.w * 0.300000011920928955078125f) + _101.x;
        _806 = (_SlapD[_34].w * 0.039999999105930328369140625f) + _806;
        _806 += (-0.60000002384185791015625f);
        _806 *= 25.0000247955322265625f;
        _806 = clamp(_806, 0.0f, 1.0f);
        _101.x = (_806 * (-2.0f)) + 3.0f;
        _806 *= _806;
        _806 *= _101.x;
        _839 = 0.9900000095367431640625f >= _395.x;
        _395.x = float(_839);
        _395.x *= _806;
        _151 = 0.5f < _SlapA[_34].w;
        _101.x = dot(_9, _121);
        _101.x = abs(_101.x) + (-0.25f);
        _101.x *= 3.3333332538604736328125f;
        _101.x = clamp(_101.x, 0.0f, 1.0f);
        _790 = (_101.x * (-2.0f)) + 3.0f;
        _101.x *= _101.x;
        _101.x *= _790;
        if (_151)
        {
            _892 = _101.x;
        }
        else
        {
            _892 = 1.0f;
        }
        _806 = _892;
        _52 = max(_52, _75.x);
        float2 _907 = _395.yx * float2(0.85000002384185791015625f, 0.60000002384185791015625f);
        _75 = float4(_907.x, _907.y, _75.z, _75.w);
        _75.x = max(_75.y, _75.x);
        _52 = max(_52, _75.x);
        _52 *= _806;
        _31 = max(_52, _31);
        _34++;
    }
    _928 = _27 * 0.86000001430511474609375f;
    _29.z = _31 + (-0.119999997317790985107421875f);
    float2 _940 = _29.xz * float2(0.85000002384185791015625f, 5.5555553436279296875f);
    _29 = float3(_940.x, _29.y, _940.y);
    float2 _947 = clamp(_29.xz, 0.0f.xx, 1.0f.xx);
    _29 = float3(_947.x, _29.y, _947.y);
    _75.x = (_29.z * (-2.0f)) + 3.0f;
    _52 = _29.z * _29.z;
    _52 *= _75.x;
    _75.x = max(_928, _52);
    _75.x = min(_75.x, 1.0f);
    _75.x += (-0.0199999995529651641845703125f);
    _977 = _75.x < 0.0f;
    if ((int(_977) * (-1)) != 0)
    {
        discard;
    }
    _75.x = _27 + (-0.119999997317790985107421875f);
    _75.x *= 3.333333492279052734375f;
    _75.x = clamp(_75.x, 0.0f, 1.0f);
    _395.x = (_75.x * (-2.0f)) + 3.0f;
    _75.x *= _75.x;
    _75.x *= _395.x;
    float3 _1027 = (_75.xxx * float3(-0.0099999904632568359375f, -0.085000000894069671630859375f, 0.04500000178813934326171875f)) + float3(0.1599999964237213134765625f, 0.100000001490116119384765625f, 0.02999999932944774627685546875f);
    _75 = float4(_1027.x, _1027.y, _1027.z, _75.w);
    _101 = (-_75.xyz) + float3(0.0350000001490116119384765625f, 0.006000000052154064178466796875f, 0.0350000001490116119384765625f);
    float3 _1043 = (_29.xxx * _101) + _75.xyz;
    _75 = float4(_1043.x, _1043.y, _1043.z, _75.w);
    _101 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _121.x = vs_TEXCOORD4.x;
    _121.y = vs_TEXCOORD5.x;
    _121.z = vs_TEXCOORD3.w;
    _121 *= 0.5f.xxx;
    _253 = float4(vs_TEXCOORD4.yw.x, _253.y, vs_TEXCOORD4.yw.y, _253.w);
    _253.y = vs_TEXCOORD5.y;
    float3 _1077 = _253.xyz * 0.5f.xxx;
    _253 = float4(_1077.x, _1077.y, _1077.z, _253.w);
    _205.x = vs_TEXCOORD4.z;
    _205 = float3(_205.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _205 *= 0.5f.xxx;
    _29.x = dot(_121, _121);
    _1093.x = sqrt(_29.x);
    _29.x = dot(_253.xyz, _253.xyz);
    _1093.y = sqrt(_29.x);
    _29.x = dot(_205, _205);
    _1093.z = sqrt(_29.x);
    _1116.x = dot(_121, _9);
    _1116.y = dot(_253.xyz, _9);
    _1116.z = dot(_205, _9);
    _1130 = max(_1093, 9.9999997473787516355514526367188e-06f.xxx);
    _1116 /= _1130;
    _1116 = (_1116 * 0.5f.xxx) + 0.5f.xxx;
    _1116 = clamp(_1116, 0.0f.xxx, 1.0f.xxx);
    _1093 /= _101;
    _1093 = min(_1093, 1.0f.xxx);
    _1149 = (_1093 * 2.0f.xxx) + 1.0f.xxx;
    _1155 = (-_1093) + 1.0f.xxx;
    _1159 = _1093 + 1.0f.xxx;
    _1155 /= _1159;
    _1159 = (-_1155) + 1.0f.xxx;
    _1093 = (_1093 * 2.0f.xxx) + 2.0f.xxx;
    _1093 *= _1159;
    _1116 = log2(_1116);
    _1116 *= _1149;
    _1116 = exp2(_1116);
    _1116 = (_1093 * _1116) + _1155;
    _1116 = _101 * _1116;
    _29.x = dot(_9, _WorldSpaceLightPos0.xyz);
    _29.x = clamp(_29.x, 0.0f, 1.0f);
    _1159 = (_LightColor0.xyz * _29.xxx) + _1116;
    _1159 = max(_1159, float3(float3(_MinLight, _MinLight, _MinLight)));
    _1159 *= _Bright.xxx;
    float3 _1231 = _75.xyz * _1159;
    _1227 = float4(_1231.x, _1231.y, _1231.z, _1227.w);
    _1234 = 0.0f < _52;
    if (_1234)
    {
        _1241 = _1243;
        _1245 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_1241)];
        _29.x = dot(_1245, _1245);
        _29.x = rsqrt(_29.x);
        _1276 = _29.xxx * _1245;
        _31 += (-0.25f);
        _31 *= 1.4285714626312255859375f;
        _31 = clamp(_31, 0.0f, 1.0f);
        _806 = (_31 * (-2.0f)) + 3.0f;
        _31 *= _31;
        _31 *= _806;
        _806 = min(_31, 1.0f);
        _1299 = (_806.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
        _806 = _Roughness + _Roughness;
        _31 = (_31 * (-_Roughness)) + _806;
        _1116 *= _Bright.xxx;
        _1116 = max(_1116, float3(float3(_MinLight, _MinLight, _MinLight)));
        float3 _1347 = vs_TEXCOORD4.xyz / _101;
        _1343 = float4(_1347.x, _1347.y, _1347.z, _1343.w);
        _1343.x = dot(_1343.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _1358 = vs_TEXCOORD5.xyz / _101;
        _1343.y = dot(_1358, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _1358.x = vs_TEXCOORD3.w;
        _1358.y = vs_TEXCOORD4.w;
        _1358.z = vs_TEXCOORD5.w;
        _1375 = _1358 / _101;
        _1343.z = dot(_1375, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _806 = dot(_1343.xyz, _1343.xyz);
        _806 = sqrt(_806);
        _1389 = 9.9999997473787516355514526367188e-05f < _806;
        _1375 = _1343.xyz / _806.xxx;
        float3 _1399;
        if (_1389)
        {
            _1399 = _1375;
        }
        else
        {
            _1399 = float3(0.0f, 1.0f, 0.0f);
        }
        _1375 = _1399;
        _1406 = _1343.yyy * vs_TEXCOORD5.xyz;
        float3 _1418 = (_1343.xxx * vs_TEXCOORD4.xyz) + _1406;
        _1343 = float4(_1418.x, _1418.y, _1343.z, _1418.z);
        float3 _1427 = (_1343.zzz * _1358) + _1343.xyw;
        _1343 = float4(_1427.x, _1427.y, _1427.z, _1343.w);
        float3 _1434 = (_1343.xyz * 0.5f.xxx) + _101;
        _1343 = float4(_1434.x, _1434.y, _1434.z, _1343.w);
        float3 _1440 = max(_1343.xyz, 0.0f.xxx);
        _1343 = float4(_1440.x, _1440.y, _1440.z, _1343.w);
        _1358 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
        _806 = dot(_1358, _1358);
        _806 = rsqrt(_806);
        _1406 = _806.xxx * _1358;
        _516 = dot(_9, _1406);
        _516 = clamp(_516, 0.0f, 1.0f);
        _1462 = (_LightColor0.xyz * _516.xxx) + _1116;
        _1245 = (_1245 * _29.xxx) + _1375;
        _29.x = dot(_1245, _1245);
        _29.x = rsqrt(_29.x);
        _1245 = _29.xxx * _1245;
        _29.x = dot(_9, _1245);
        _29.x = clamp(_29.x, 0.0f, 1.0f);
        _542 = dot(_9, _1375);
        _542 = clamp(_542, 0.0f, 1.0f);
        _632 = dot(_9, _1276);
        _632 = clamp(_632, 0.0f, 1.0f);
        _1507 = _632 + 9.9999997473787516355514526367188e-05f;
        _31 *= _31;
        float2 _1518 = max(_31.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
        _1245 = float3(_1518.x, _1518.y, _1245.z);
        _1521 = _1245.xy * _1245.xy;
        _29.x *= _29.x;
        _1533 = (_1245.xy * _1245.xy) + (-1.0f).xx;
        _29.x = (_29.x * _1533.x) + 1.0f;
        _29.x *= _29.x;
        _29.x = (_29.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _29.x = _1521.x / _29.x;
        _31 = _1245.x * 0.5f;
        _1571 = ((-_1245.x) * 0.5f) + 1.0f;
        _1577 = (_542 * _1571) + _31;
        _1507 = (_1507 * _1571) + _31;
        _1577 = (_1577 * _1507) + 9.9999997473787516355514526367188e-06f;
        _1577 = 0.25f / _1577;
        _29.x *= _1577;
        _29.x = _542 * _29.x;
        _1358 = (_1358 * _806.xxx) + _1276;
        _806 = dot(_1358, _1358);
        _806 = rsqrt(_806);
        _1358 = _806.xxx * _1358;
        _806 = dot(_9, _1358);
        _806 = clamp(_806, 0.0f, 1.0f);
        _806 *= _806;
        _806 = (_806 * _1533.x) + 1.0f;
        _806 *= _806;
        _806 = (_806 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _806 = _1521.x / _806;
        _31 = (_516 * _1571) + _31;
        _31 = (_31 * _1507) + 9.9999997473787516355514526367188e-06f;
        _31 = 0.25f / _31;
        _31 *= _806;
        _29.y = _516 * _31;
        float2 _1665 = _29.xy * 0.02199999988079071044921875f.xx;
        _29 = float3(_1665.x, _1665.y, _29.z);
        _1245 = _29.yyy * _LightColor0.xyz;
        _1245 = (_1343.xyz * _29.xxx) + _1245;
        _29.x = dot(-_1276, _9);
        _29.x += _29.x;
        _1276 = (_9 * (-_29.xxx)) + (-_1276);
        _121.x = dot(_121, _1276);
        _121.y = dot(_253.xyz, _1276);
        _121.z = dot(_205, _1276);
        _121 /= _1130;
        _121 = (_121 * 0.5f.xxx) + 0.5f.xxx;
        _121 = clamp(_121, 0.0f.xxx, 1.0f.xxx);
        _121 = log2(_121);
        _121 *= _1149;
        _121 = exp2(_121);
        _121 = (_1093 * _121) + _1155;
        _101 *= _121;
        _29.x = (-_632) + 1.0f;
        _1742 = _29.x * _29.x;
        _1742 *= _1742;
        _1742 = _29.x * _1742;
        _1742 = (_1742 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
        _29.x = min(_1742, 0.2199999988079071044921875f);
        _29.x *= 0.300000011920928955078125f;
        _101 = _29.xxx * _101;
        _101 = (_101 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _1245;
        _29.x = _Bright * 2.5f;
        _101 = _29.xxx * _101;
        _101 = min(_101, 4.0f.xxx);
        _101 = (_1299 * _1462) + _101;
        _29.x = dot(-_9, _1375);
        _29.x = (_29.x * 0.5f) + 0.20000000298023223876953125f;
        _29.x = clamp(_29.x, 0.0f, 1.0f);
        _9.x = dot(-_9, _1406);
        _9.x = (_9.x * 0.5f) + 0.20000000298023223876953125f;
        _9.x = clamp(_9.x, 0.0f, 1.0f);
        _9 = _9.xxx * _LightColor0.xyz;
        _9 = (_1343.xyz * _29.xxx) + _9;
        _9 *= _Bright.xxx;
        _121 = _1299 * _1299;
        _9 *= _121;
        _9 = (_9 * 0.3499999940395355224609375f.xxx) + _101;
        _29.x = _632 * _632;
        _29.x = (_29.x * _1533.y) + 1.0f;
        _101 = max(_1116, 0.119999997317790985107421875f.xxx);
        _101 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
        _101 *= 2.5f.xxx;
        _29.x *= _29.x;
        _29.x = (_29.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _29.x = _1521.y / _29.x;
        _29.x *= 0.02199999988079071044921875f;
        _29.x = min(_29.x, 6.0f);
        _9 = (_101 * _29.xxx) + _9;
        _9 = ((-_75.xyz) * _1159) + _9;
        float3 _1928 = (_52.xxx * _9) + _1227.xyz;
        _1227 = float4(_1928.x, _1928.y, _1928.z, _1227.w);
    }
    _9.x = ((-_27) * 0.86000001430511474609375f) + 0.959999978542327880859375f;
    _1227.w = (_52 * _9.x) + _928;
    _1945 = _1227;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD4;
    _1243 = stage_input.io_TEXCOORD5;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1945 = _1945;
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
float _SlapCount;
float4 _SlapP[10];
float4 _SlapS[10];
float4 _SlapD[10];
float4 _SlapA[10];

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1978;

struct SPIRV_Cross_Output
{
    float4 _1978 : SV_Target0;
};

static float4 _9;
static float _30;
static float3 _33;
static float _35;
static int _38;
static bool _48;
static float _56;
static float4 _77;
static float3 _103;
static float3 _122;
static bool _152;
static int _178;
static float2 _186;
static float3 _197;
static float3 _206;
static float3 _224;
static float _241;
static float4 _254;
static float2 _397;
static float _518;
static float _544;
static float _589;
static float _617;
static float _634;
static bool _695;
static bool _762;
static float _786;
static float _792;
static float _808;
static bool _841;
static float _931;
static bool _980;
static float3 _1096;
static float3 _1119;
static float3 _1136;
static float3 _1155;
static float3 _1161;
static float3 _1165;
static float3 _1235;
static bool _1240;
static float3 _1246;
static float3 _1261;
static float3 _1284;
static float4 _1328;
static float3 _1343;
static float3 _1360;
static bool _1374;
static float3 _1391;
static float3 _1448;
static float _1496;
static float2 _1510;
static float2 _1522;
static float _1560;
static float _1566;
static float _1734;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _9.x = rsqrt(_9.x);
    float3 _27 = _9.xxx * vs_TEXCOORD2;
    _9 = float4(_27.x, _27.y, _27.z, _9.w);
    _30 = 0.0f;
    _33.x = 0.0f;
    _35 = 0.0f;
    _38 = 0;
    float _895;
    while (true)
    {
        _48 = _38 >= 10;
        if (_48)
        {
            break;
        }
        _56 = float(_38);
        _48 = _56 >= _SlapCount;
        if (_48)
        {
            break;
        }
        float3 _87 = vs_TEXCOORD1 + (-_SlapP[_38].xyz);
        _77 = float4(_87.x, _87.y, _87.z, _77.w);
        _56 = max(9.9999997473787516355514526367188e-05f, _SlapP[_38].w);
        float3 _100 = _77.xyz / _56.xxx;
        _77 = float4(_100.x, _100.y, _100.z, _77.w);
        _103.x = dot(_77.xyz, _SlapS[_38].xyz);
        _103.y = dot(_77.xyz, _SlapD[_38].xyz);
        _122 = _SlapS[_38].zxy * _SlapD[_38].yzx;
        _122 = (_SlapS[_38].yzx * _SlapD[_38].zxy) + (-_122);
        _56 = dot(_77.xyz, _122);
        _48 = 1.60000002384185791015625f < abs(_56);
        _152 = 3.2000000476837158203125f < abs(_103.x);
        _48 = _48 || _152;
        _152 = _103.y < (-3.0f);
        _48 = _48 || _152;
        _152 = 7.0f < _103.y;
        _48 = _48 || _152;
        if (_48)
        {
            _178 = _38 + 1;
            _38 = _178;
            continue;
        }
        _186 = (_103.xy * 0.12999999523162841796875f.xx) + _SlapS[_38].ww;
        _197 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _186, 0.0f).xyz;
        _206 = float3(3.099999904632568359375f, 78.1999969482421875f, 7.69999980926513671875f) * _SlapS[_38].www;
        _186 = (_103.xy * 0.4699999988079071044921875f.xx) + _206.xx;
        _224 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _186, 0.0f).xyz;
        _56 = dot(_77.xyz, _77.xyz);
        _56 = sqrt(_56);
        _77 = _197.xyyz + (-0.5f).xxxx;
        _241 = _77.z * 1.10000002384185791015625f;
        _77.x = (_77.x * 1.5f) + _56;
        _254 = _224.yxzx + (-0.5f).xxxx;
        _77.x = (_254.x * 0.5f) + _77.x;
        _77.x += (-0.5f);
        _77.x *= 0.71428573131561279296875f;
        _77.x = clamp(_77.x, 0.0f, 1.0f);
        _186.x = (_77.x * (-2.0f)) + 3.0f;
        _77.x *= _77.x;
        _77.x = ((-_186.x) * _77.x) + 1.0f;
        _77.x *= _SlapA[_38].x;
        _186.x = (_SlapD[_38].w * 0.3499999940395355224609375f) + 0.64999997615814208984375f;
        _77.x *= _186.x;
        _30 = max(_30, _77.x);
        _77.x = (_254.y * 0.89999997615814208984375f) + _56;
        _77.x += (-0.100000001490116119384765625f);
        _77.x *= 0.95238101482391357421875f;
        _77.x = clamp(_77.x, 0.0f, 1.0f);
        _186.x = (_77.x * (-2.0f)) + 3.0f;
        _77.x *= _77.x;
        _77.x = ((-_186.x) * _77.x) + 1.0f;
        _77.x *= _SlapA[_38].x;
        _33.x = max(_33.x, _77.x);
        _77.x = (_77.y * 0.699999988079071044921875f) + _103.y;
        _77.x = (_254.z * 0.119999997317790985107421875f) + abs(_77.x);
        _397.x = ((-_SlapD[_38].w) * 0.3499999940395355224609375f) + abs(_103.x);
        _397.x += (-0.20000000298023223876953125f);
        _397.x = clamp(_397.x, 0.0f, 1.0f);
        _77.x = (_397.x * 1.5f) + _77.x;
        _77.x += (-0.0500000007450580596923828125f);
        _77.x *= 6.666666507720947265625f;
        _77.x = clamp(_77.x, 0.0f, 1.0f);
        _397.x = (_77.x * (-2.0f)) + 3.0f;
        _77.x *= _77.x;
        _77.x = ((-_397.x) * _77.x) + 1.0f;
        _397.x = _56 * 0.3448275625705718994140625f;
        _56 = (_56 * 0.949999988079071044921875f) + _241;
        _56 = (_254.w * 0.800000011920928955078125f) + _56;
        _241 = 1.0f + (-_SlapD[_38].w);
        _56 = (_241 * 0.180000007152557373046875f) + _56;
        _56 += (-0.300000011920928955078125f);
        _56 *= 3.8461539745330810546875f;
        _56 = clamp(_56, 0.0f, 1.0f);
        _241 = (_56 * (-2.0f)) + 3.0f;
        _56 *= _56;
        _56 = ((-_241) * _56) + 1.0f;
        _241 = (_254.x * 0.1599999964237213134765625f) + _103.x;
        _241 *= 3.400000095367431640625f;
        _186.x = floor(_241);
        _241 = frac(_241);
        _241 += (-0.5f);
        _518 = _186.x * 0.294117629528045654296875f;
        _186.x = (_186.x * 12.9899997711181640625f) + _206.y;
        _186.x = sin(_186.x);
        _186.x *= 43758.5f;
        _186.x = frac(_186.x);
        _544 = _186.x * 57.310001373291015625f;
        _544 = frac(_544);
        _186.x *= _186.x;
        _186.x = (_186.x * 5.19999980926513671875f) + 0.60000002384185791015625f;
        _186.x *= _SlapD[_38].w;
        _186.x *= _SlapA[_38].y;
        _518 = (-abs(_518)) + 1.5f;
        _518 = clamp(_518, 0.0f, 1.0f);
        _254.x = _518 * _186.x;
        _589 = (_544 * 0.13999998569488525390625f) + 0.100000001490116119384765625f;
        _254.x = max(_254.x, 0.00999999977648258209228515625f);
        _254.x = _103.y / _254.x;
        _254.x = clamp(_254.x, 0.0f, 1.0f);
        _254.x = ((-_254.x) * 0.449999988079071044921875f) + 1.0f;
        _617 = ((-_186.x) * _518) + _103.y;
        _617 += 0.119999997317790985107421875f;
        _617 = abs(_617) * 4.545454502105712890625f;
        _617 = min(_617, 1.0f);
        _634 = (_617 * (-2.0f)) + 3.0f;
        _617 *= _617;
        _617 = ((-_634) * _617) + 1.0f;
        _617 *= 0.100000001490116119384765625f;
        _254.x = (_589 * _254.x) + _617;
        _589 = _254.x * 0.300000011920928955078125f;
        _617 = _544 + (-0.5f);
        _241 = (_617 * 0.4000000059604644775390625f) + _241;
        _241 = ((-_254.x) * 0.699999988079071044921875f) + abs(_241);
        _254.x = 1.0f / _589;
        _241 *= _254.x;
        _241 = clamp(_241, 0.0f, 1.0f);
        _254.x = (_241 * (-2.0f)) + 3.0f;
        _241 *= _241;
        _241 = ((-_254.x) * _241) + 1.0f;
        _695 = _103.y >= 0.0f;
        _254.x = float(_695);
        _241 *= _254.x;
        _254.x = (_186.x * _518) + (-0.0599999986588954925537109375f);
        _186.x = (_186.x * _518) + (-_254.x);
        _518 = _103.y + (-_254.x);
        _186.x = 1.0f / _186.x;
        _186.x *= _518;
        _186.x = clamp(_186.x, 0.0f, 1.0f);
        _518 = (_186.x * (-2.0f)) + 3.0f;
        _186.x *= _186.x;
        _186.x = ((-_518) * _186.x) + 1.0f;
        _241 *= _186.x;
        _762 = _544 >= 0.3499999940395355224609375f;
        _186.x = float(_762);
        _397.y = _241 * _186.x;
        _397.x = min(_397.x, 1.0f);
        float2 _783 = (_103.xy * 0.300000011920928955078125f.xx) + _206.zz;
        _103 = float3(_783.x, _783.y, _103.z);
        _786 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _103.xy, 0.0f).x;
        _792 = _397.x * _397.x;
        _103.x = ((-_792) * 0.300000011920928955078125f) + _786;
        _103.x += (-0.0599999986588954925537109375f);
        _808 = (_77.w * 0.300000011920928955078125f) + _103.x;
        _808 = (_SlapD[_38].w * 0.039999999105930328369140625f) + _808;
        _808 += (-0.60000002384185791015625f);
        _808 *= 25.0000247955322265625f;
        _808 = clamp(_808, 0.0f, 1.0f);
        _103.x = (_808 * (-2.0f)) + 3.0f;
        _808 *= _808;
        _808 *= _103.x;
        _841 = 0.9900000095367431640625f >= _397.x;
        _397.x = float(_841);
        _397.x *= _808;
        _152 = 0.5f < _SlapA[_38].w;
        _103.x = dot(_9.xyz, _122);
        _103.x = abs(_103.x) + (-0.25f);
        _103.x *= 3.3333332538604736328125f;
        _103.x = clamp(_103.x, 0.0f, 1.0f);
        _792 = (_103.x * (-2.0f)) + 3.0f;
        _103.x *= _103.x;
        _103.x *= _792;
        if (_152)
        {
            _895 = _103.x;
        }
        else
        {
            _895 = 1.0f;
        }
        _808 = _895;
        _56 = max(_56, _77.x);
        float2 _910 = _397.yx * float2(0.85000002384185791015625f, 0.60000002384185791015625f);
        _77 = float4(_910.x, _910.y, _77.z, _77.w);
        _77.x = max(_77.y, _77.x);
        _56 = max(_56, _77.x);
        _56 *= _808;
        _35 = max(_56, _35);
        _38++;
    }
    _931 = _30 * 0.86000001430511474609375f;
    _33.z = _35 + (-0.119999997317790985107421875f);
    float2 _943 = _33.xz * float2(0.85000002384185791015625f, 5.5555553436279296875f);
    _33 = float3(_943.x, _33.y, _943.y);
    float2 _950 = clamp(_33.xz, 0.0f.xx, 1.0f.xx);
    _33 = float3(_950.x, _33.y, _950.y);
    _77.x = (_33.z * (-2.0f)) + 3.0f;
    _56 = _33.z * _33.z;
    _56 *= _77.x;
    _77.x = max(_931, _56);
    _77.x = min(_77.x, 1.0f);
    _77.x += (-0.0199999995529651641845703125f);
    _980 = _77.x < 0.0f;
    if ((int(_980) * (-1)) != 0)
    {
        discard;
    }
    _77.x = _30 + (-0.119999997317790985107421875f);
    _77.x *= 3.333333492279052734375f;
    _77.x = clamp(_77.x, 0.0f, 1.0f);
    _397.x = (_77.x * (-2.0f)) + 3.0f;
    _77.x *= _77.x;
    _77.x *= _397.x;
    float3 _1030 = (_77.xxx * float3(-0.0099999904632568359375f, -0.085000000894069671630859375f, 0.04500000178813934326171875f)) + float3(0.1599999964237213134765625f, 0.100000001490116119384765625f, 0.02999999932944774627685546875f);
    _77 = float4(_1030.x, _1030.y, _1030.z, _77.w);
    _103 = (-_77.xyz) + float3(0.0350000001490116119384765625f, 0.006000000052154064178466796875f, 0.0350000001490116119384765625f);
    float3 _1046 = (_33.xxx * _103) + _77.xyz;
    _77 = float4(_1046.x, _1046.y, _1046.z, _77.w);
    _103 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _122.x = vs_TEXCOORD4.x;
    _122.y = vs_TEXCOORD5.x;
    _122.z = vs_TEXCOORD3.w;
    _122 *= 0.5f.xxx;
    _254 = float4(vs_TEXCOORD4.yw.x, _254.y, vs_TEXCOORD4.yw.y, _254.w);
    _254.y = vs_TEXCOORD5.y;
    float3 _1080 = _254.xyz * 0.5f.xxx;
    _254 = float4(_1080.x, _1080.y, _1080.z, _254.w);
    _206.x = vs_TEXCOORD4.z;
    _206 = float3(_206.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _206 *= 0.5f.xxx;
    _33.x = dot(_122, _122);
    _1096.x = sqrt(_33.x);
    _33.x = dot(_254.xyz, _254.xyz);
    _1096.y = sqrt(_33.x);
    _33.x = dot(_206, _206);
    _1096.z = sqrt(_33.x);
    _1119.x = dot(_122, _9.xyz);
    _1119.y = dot(_254.xyz, _9.xyz);
    _1119.z = dot(_206, _9.xyz);
    _1136 = max(_1096, 9.9999997473787516355514526367188e-06f.xxx);
    _1119 /= _1136;
    _1119 = (_1119 * 0.5f.xxx) + 0.5f.xxx;
    _1119 = clamp(_1119, 0.0f.xxx, 1.0f.xxx);
    _1096 /= _103;
    _1096 = min(_1096, 1.0f.xxx);
    _1155 = (_1096 * 2.0f.xxx) + 1.0f.xxx;
    _1161 = (-_1096) + 1.0f.xxx;
    _1165 = _1096 + 1.0f.xxx;
    _1161 /= _1165;
    _1165 = (-_1161) + 1.0f.xxx;
    _1096 = (_1096 * 2.0f.xxx) + 2.0f.xxx;
    _1096 *= _1165;
    _1119 = log2(_1119);
    _1119 *= _1155;
    _1119 = exp2(_1119);
    _1119 = (_1096 * _1119) + _1161;
    _1119 = _103 * _1119;
    _33.x = dot(_9.xyz, _WorldSpaceLightPos0.xyz);
    _33.x = clamp(_33.x, 0.0f, 1.0f);
    _1165 = (_LightColor0.xyz * _33.xxx) + _1119;
    _1165 = max(_1165, float3(float3(_MinLight, _MinLight, _MinLight)));
    _1165 *= _Bright.xxx;
    _1235 = _77.xyz * _1165;
    _1240 = 0.0f < _56;
    if (_1240)
    {
        _1246 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
        _33.x = dot(_1246, _1246);
        _33.x = rsqrt(_33.x);
        _1261 = _33.xxx * _1246;
        _35 += (-0.25f);
        _35 *= 1.4285714626312255859375f;
        _35 = clamp(_35, 0.0f, 1.0f);
        _808 = (_35 * (-2.0f)) + 3.0f;
        _35 *= _35;
        _35 *= _808;
        _808 = min(_35, 1.0f);
        _1284 = (_808.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
        _808 = _Roughness + _Roughness;
        _35 = (_35 * (-_Roughness)) + _808;
        _1119 *= _Bright.xxx;
        _1119 = max(_1119, float3(float3(_MinLight, _MinLight, _MinLight)));
        float3 _1332 = vs_TEXCOORD4.xyz / _103;
        _1328 = float4(_1332.x, _1332.y, _1332.z, _1328.w);
        _1328.x = dot(_1328.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _1343 = vs_TEXCOORD5.xyz / _103;
        _1328.y = dot(_1343, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _1343.x = vs_TEXCOORD3.w;
        _1343.y = vs_TEXCOORD4.w;
        _1343.z = vs_TEXCOORD5.w;
        _1360 = _1343 / _103;
        _1328.z = dot(_1360, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _808 = dot(_1328.xyz, _1328.xyz);
        _808 = sqrt(_808);
        _1374 = 9.9999997473787516355514526367188e-05f < _808;
        _1360 = _1328.xyz / _808.xxx;
        float3 _1384;
        if (_1374)
        {
            _1384 = _1360;
        }
        else
        {
            _1384 = float3(0.0f, 1.0f, 0.0f);
        }
        _1360 = _1384;
        _1391 = _1328.yyy * vs_TEXCOORD5.xyz;
        float3 _1403 = (_1328.xxx * vs_TEXCOORD4.xyz) + _1391;
        _1328 = float4(_1403.x, _1403.y, _1328.z, _1403.z);
        float3 _1412 = (_1328.zzz * _1343) + _1328.xyw;
        _1328 = float4(_1412.x, _1412.y, _1412.z, _1328.w);
        float3 _1419 = (_1328.xyz * 0.5f.xxx) + _103;
        _1328 = float4(_1419.x, _1419.y, _1419.z, _1328.w);
        float3 _1425 = max(_1328.xyz, 0.0f.xxx);
        _1328 = float4(_1425.x, _1425.y, _1425.z, _1328.w);
        _1343 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
        _808 = dot(_1343, _1343);
        _808 = rsqrt(_808);
        _1391 = _808.xxx * _1343;
        _518 = dot(_9.xyz, _1391);
        _518 = clamp(_518, 0.0f, 1.0f);
        _1448 = (_LightColor0.xyz * _518.xxx) + _1119;
        _1246 = (_1246 * _33.xxx) + _1360;
        _33.x = dot(_1246, _1246);
        _33.x = rsqrt(_33.x);
        _1246 = _33.xxx * _1246;
        _33.x = dot(_9.xyz, _1246);
        _33.x = clamp(_33.x, 0.0f, 1.0f);
        _544 = dot(_9.xyz, _1360);
        _544 = clamp(_544, 0.0f, 1.0f);
        _634 = dot(_9.xyz, _1261);
        _634 = clamp(_634, 0.0f, 1.0f);
        _1496 = _634 + 9.9999997473787516355514526367188e-05f;
        _35 *= _35;
        float2 _1507 = max(_35.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
        _1246 = float3(_1507.x, _1507.y, _1246.z);
        _1510 = _1246.xy * _1246.xy;
        _33.x *= _33.x;
        _1522 = (_1246.xy * _1246.xy) + (-1.0f).xx;
        _33.x = (_33.x * _1522.x) + 1.0f;
        _33.x *= _33.x;
        _33.x = (_33.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _33.x = _1510.x / _33.x;
        _35 = _1246.x * 0.5f;
        _1560 = ((-_1246.x) * 0.5f) + 1.0f;
        _1566 = (_544 * _1560) + _35;
        _1496 = (_1496 * _1560) + _35;
        _1566 = (_1566 * _1496) + 9.9999997473787516355514526367188e-06f;
        _1566 = 0.25f / _1566;
        _33.x *= _1566;
        _33.x = _544 * _33.x;
        _1343 = (_1343 * _808.xxx) + _1261;
        _808 = dot(_1343, _1343);
        _808 = rsqrt(_808);
        _1343 = _808.xxx * _1343;
        _808 = dot(_9.xyz, _1343);
        _808 = clamp(_808, 0.0f, 1.0f);
        _808 *= _808;
        _808 = (_808 * _1522.x) + 1.0f;
        _808 *= _808;
        _808 = (_808 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _808 = _1510.x / _808;
        _35 = (_518 * _1560) + _35;
        _35 = (_35 * _1496) + 9.9999997473787516355514526367188e-06f;
        _35 = 0.25f / _35;
        _35 *= _808;
        _33.y = _518 * _35;
        float2 _1655 = _33.xy * 0.02199999988079071044921875f.xx;
        _33 = float3(_1655.x, _1655.y, _33.z);
        _1246 = _33.yyy * _LightColor0.xyz;
        _1246 = (_1328.xyz * _33.xxx) + _1246;
        _33.x = dot(-_1261, _9.xyz);
        _33.x += _33.x;
        _1261 = (_9.xyz * (-_33.xxx)) + (-_1261);
        _122.x = dot(_122, _1261);
        _122.y = dot(_254.xyz, _1261);
        _122.z = dot(_206, _1261);
        _122 /= _1136;
        _122 = (_122 * 0.5f.xxx) + 0.5f.xxx;
        _122 = clamp(_122, 0.0f.xxx, 1.0f.xxx);
        _122 = log2(_122);
        _122 *= _1155;
        _122 = exp2(_122);
        _122 = (_1096 * _122) + _1161;
        _103 *= _122;
        _33.x = (-_634) + 1.0f;
        _1734 = _33.x * _33.x;
        _1734 *= _1734;
        _1734 = _33.x * _1734;
        _1734 = (_1734 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
        _33.x = min(_1734, 0.2199999988079071044921875f);
        _33.x *= 0.300000011920928955078125f;
        _103 = _33.xxx * _103;
        _103 = (_103 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _1246;
        _33.x = _Bright * 2.5f;
        _103 = _33.xxx * _103;
        _103 = min(_103, 4.0f.xxx);
        _103 = (_1284 * _1448) + _103;
        _33.x = dot(-_9.xyz, _1360);
        _33.x = (_33.x * 0.5f) + 0.20000000298023223876953125f;
        _33.x = clamp(_33.x, 0.0f, 1.0f);
        _9.x = dot(-_9.xyz, _1391);
        _9.x = (_9.x * 0.5f) + 0.20000000298023223876953125f;
        _9.x = clamp(_9.x, 0.0f, 1.0f);
        float3 _1822 = _9.xxx * _LightColor0.xyz;
        _9 = float4(_1822.x, _1822.y, _1822.z, _9.w);
        float3 _1832 = (_1328.xyz * _33.xxx) + _9.xyz;
        _9 = float4(_1832.x, _1832.y, _1832.z, _9.w);
        float3 _1840 = _9.xyz * _Bright.xxx;
        _9 = float4(_1840.x, _1840.y, _1840.z, _9.w);
        _122 = _1284 * _1284;
        float3 _1849 = _9.xyz * _122;
        _9 = float4(_1849.x, _1849.y, _1849.z, _9.w);
        float3 _1857 = (_9.xyz * 0.3499999940395355224609375f.xxx) + _103;
        _9 = float4(_1857.x, _1857.y, _1857.z, _9.w);
        _33.x = _634 * _634;
        _33.x = (_33.x * _1522.y) + 1.0f;
        _103 = max(_1119, 0.119999997317790985107421875f.xxx);
        _103 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
        _103 *= 2.5f.xxx;
        _33.x *= _33.x;
        _33.x = (_33.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _33.x = _1510.y / _33.x;
        _33.x *= 0.02199999988079071044921875f;
        _33.x = min(_33.x, 6.0f);
        float3 _1923 = (_103 * _33.xxx) + _9.xyz;
        _9 = float4(_1923.x, _1923.y, _1923.z, _9.w);
        float3 _1933 = ((-_77.xyz) * _1165) + _9.xyz;
        _9 = float4(_1933.x, _1933.y, _1933.z, _9.w);
        _1235 = (_56.xxx * _9.xyz) + _1235;
    }
    _9.x = ((-_30) * 0.86000001430511474609375f) + 0.959999978542327880859375f;
    _9.w = (_56 * _9.x) + _931;
    _30 = vs_TEXCOORD6;
    _30 = clamp(_30, 0.0f, 1.0f);
    _33 = _1235 + (-unity_FogColor.xyz);
    float3 _1974 = (_30.xxx * _33) + unity_FogColor.xyz;
    _9 = float4(_1974.x, _1974.y, _1974.z, _9.w);
    _1978 = _9;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1978 = _1978;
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
float _SlapCount;
float4 _SlapP[10];
float4 _SlapS[10];
float4 _SlapD[10];
float4 _SlapA[10];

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

static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD1;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static uint _1249;
static float vs_TEXCOORD6;
static float4 _1998;

struct SPIRV_Cross_Output
{
    float4 _1998 : SV_Target0;
};

static float4 _9;
static float _30;
static float3 _33;
static float _35;
static int _38;
static bool _48;
static float _56;
static float4 _77;
static float3 _103;
static float3 _122;
static bool _152;
static int _178;
static float2 _186;
static float3 _197;
static float3 _206;
static float3 _224;
static float _241;
static float4 _254;
static float2 _397;
static float _518;
static float _544;
static float _589;
static float _617;
static float _634;
static bool _695;
static bool _762;
static float _786;
static float _792;
static float _808;
static bool _841;
static float _931;
static bool _980;
static float3 _1096;
static float3 _1119;
static float3 _1136;
static float3 _1155;
static float3 _1161;
static float3 _1165;
static float3 _1235;
static bool _1240;
static uint _1247;
static float3 _1251;
static float3 _1282;
static float3 _1305;
static float4 _1349;
static float3 _1364;
static float3 _1381;
static bool _1395;
static float3 _1412;
static float3 _1469;
static float _1517;
static float2 _1531;
static float2 _1543;
static float _1581;
static float _1587;
static float _1755;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _9.x = rsqrt(_9.x);
    float3 _27 = _9.xxx * vs_TEXCOORD2;
    _9 = float4(_27.x, _27.y, _27.z, _9.w);
    _30 = 0.0f;
    _33.x = 0.0f;
    _35 = 0.0f;
    _38 = 0;
    float _895;
    while (true)
    {
        _48 = _38 >= 10;
        if (_48)
        {
            break;
        }
        _56 = float(_38);
        _48 = _56 >= _SlapCount;
        if (_48)
        {
            break;
        }
        float3 _87 = vs_TEXCOORD1 + (-_SlapP[_38].xyz);
        _77 = float4(_87.x, _87.y, _87.z, _77.w);
        _56 = max(9.9999997473787516355514526367188e-05f, _SlapP[_38].w);
        float3 _100 = _77.xyz / _56.xxx;
        _77 = float4(_100.x, _100.y, _100.z, _77.w);
        _103.x = dot(_77.xyz, _SlapS[_38].xyz);
        _103.y = dot(_77.xyz, _SlapD[_38].xyz);
        _122 = _SlapS[_38].zxy * _SlapD[_38].yzx;
        _122 = (_SlapS[_38].yzx * _SlapD[_38].zxy) + (-_122);
        _56 = dot(_77.xyz, _122);
        _48 = 1.60000002384185791015625f < abs(_56);
        _152 = 3.2000000476837158203125f < abs(_103.x);
        _48 = _48 || _152;
        _152 = _103.y < (-3.0f);
        _48 = _48 || _152;
        _152 = 7.0f < _103.y;
        _48 = _48 || _152;
        if (_48)
        {
            _178 = _38 + 1;
            _38 = _178;
            continue;
        }
        _186 = (_103.xy * 0.12999999523162841796875f.xx) + _SlapS[_38].ww;
        _197 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _186, 0.0f).xyz;
        _206 = float3(3.099999904632568359375f, 78.1999969482421875f, 7.69999980926513671875f) * _SlapS[_38].www;
        _186 = (_103.xy * 0.4699999988079071044921875f.xx) + _206.xx;
        _224 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _186, 0.0f).xyz;
        _56 = dot(_77.xyz, _77.xyz);
        _56 = sqrt(_56);
        _77 = _197.xyyz + (-0.5f).xxxx;
        _241 = _77.z * 1.10000002384185791015625f;
        _77.x = (_77.x * 1.5f) + _56;
        _254 = _224.yxzx + (-0.5f).xxxx;
        _77.x = (_254.x * 0.5f) + _77.x;
        _77.x += (-0.5f);
        _77.x *= 0.71428573131561279296875f;
        _77.x = clamp(_77.x, 0.0f, 1.0f);
        _186.x = (_77.x * (-2.0f)) + 3.0f;
        _77.x *= _77.x;
        _77.x = ((-_186.x) * _77.x) + 1.0f;
        _77.x *= _SlapA[_38].x;
        _186.x = (_SlapD[_38].w * 0.3499999940395355224609375f) + 0.64999997615814208984375f;
        _77.x *= _186.x;
        _30 = max(_30, _77.x);
        _77.x = (_254.y * 0.89999997615814208984375f) + _56;
        _77.x += (-0.100000001490116119384765625f);
        _77.x *= 0.95238101482391357421875f;
        _77.x = clamp(_77.x, 0.0f, 1.0f);
        _186.x = (_77.x * (-2.0f)) + 3.0f;
        _77.x *= _77.x;
        _77.x = ((-_186.x) * _77.x) + 1.0f;
        _77.x *= _SlapA[_38].x;
        _33.x = max(_33.x, _77.x);
        _77.x = (_77.y * 0.699999988079071044921875f) + _103.y;
        _77.x = (_254.z * 0.119999997317790985107421875f) + abs(_77.x);
        _397.x = ((-_SlapD[_38].w) * 0.3499999940395355224609375f) + abs(_103.x);
        _397.x += (-0.20000000298023223876953125f);
        _397.x = clamp(_397.x, 0.0f, 1.0f);
        _77.x = (_397.x * 1.5f) + _77.x;
        _77.x += (-0.0500000007450580596923828125f);
        _77.x *= 6.666666507720947265625f;
        _77.x = clamp(_77.x, 0.0f, 1.0f);
        _397.x = (_77.x * (-2.0f)) + 3.0f;
        _77.x *= _77.x;
        _77.x = ((-_397.x) * _77.x) + 1.0f;
        _397.x = _56 * 0.3448275625705718994140625f;
        _56 = (_56 * 0.949999988079071044921875f) + _241;
        _56 = (_254.w * 0.800000011920928955078125f) + _56;
        _241 = 1.0f + (-_SlapD[_38].w);
        _56 = (_241 * 0.180000007152557373046875f) + _56;
        _56 += (-0.300000011920928955078125f);
        _56 *= 3.8461539745330810546875f;
        _56 = clamp(_56, 0.0f, 1.0f);
        _241 = (_56 * (-2.0f)) + 3.0f;
        _56 *= _56;
        _56 = ((-_241) * _56) + 1.0f;
        _241 = (_254.x * 0.1599999964237213134765625f) + _103.x;
        _241 *= 3.400000095367431640625f;
        _186.x = floor(_241);
        _241 = frac(_241);
        _241 += (-0.5f);
        _518 = _186.x * 0.294117629528045654296875f;
        _186.x = (_186.x * 12.9899997711181640625f) + _206.y;
        _186.x = sin(_186.x);
        _186.x *= 43758.5f;
        _186.x = frac(_186.x);
        _544 = _186.x * 57.310001373291015625f;
        _544 = frac(_544);
        _186.x *= _186.x;
        _186.x = (_186.x * 5.19999980926513671875f) + 0.60000002384185791015625f;
        _186.x *= _SlapD[_38].w;
        _186.x *= _SlapA[_38].y;
        _518 = (-abs(_518)) + 1.5f;
        _518 = clamp(_518, 0.0f, 1.0f);
        _254.x = _518 * _186.x;
        _589 = (_544 * 0.13999998569488525390625f) + 0.100000001490116119384765625f;
        _254.x = max(_254.x, 0.00999999977648258209228515625f);
        _254.x = _103.y / _254.x;
        _254.x = clamp(_254.x, 0.0f, 1.0f);
        _254.x = ((-_254.x) * 0.449999988079071044921875f) + 1.0f;
        _617 = ((-_186.x) * _518) + _103.y;
        _617 += 0.119999997317790985107421875f;
        _617 = abs(_617) * 4.545454502105712890625f;
        _617 = min(_617, 1.0f);
        _634 = (_617 * (-2.0f)) + 3.0f;
        _617 *= _617;
        _617 = ((-_634) * _617) + 1.0f;
        _617 *= 0.100000001490116119384765625f;
        _254.x = (_589 * _254.x) + _617;
        _589 = _254.x * 0.300000011920928955078125f;
        _617 = _544 + (-0.5f);
        _241 = (_617 * 0.4000000059604644775390625f) + _241;
        _241 = ((-_254.x) * 0.699999988079071044921875f) + abs(_241);
        _254.x = 1.0f / _589;
        _241 *= _254.x;
        _241 = clamp(_241, 0.0f, 1.0f);
        _254.x = (_241 * (-2.0f)) + 3.0f;
        _241 *= _241;
        _241 = ((-_254.x) * _241) + 1.0f;
        _695 = _103.y >= 0.0f;
        _254.x = float(_695);
        _241 *= _254.x;
        _254.x = (_186.x * _518) + (-0.0599999986588954925537109375f);
        _186.x = (_186.x * _518) + (-_254.x);
        _518 = _103.y + (-_254.x);
        _186.x = 1.0f / _186.x;
        _186.x *= _518;
        _186.x = clamp(_186.x, 0.0f, 1.0f);
        _518 = (_186.x * (-2.0f)) + 3.0f;
        _186.x *= _186.x;
        _186.x = ((-_518) * _186.x) + 1.0f;
        _241 *= _186.x;
        _762 = _544 >= 0.3499999940395355224609375f;
        _186.x = float(_762);
        _397.y = _241 * _186.x;
        _397.x = min(_397.x, 1.0f);
        float2 _783 = (_103.xy * 0.300000011920928955078125f.xx) + _206.zz;
        _103 = float3(_783.x, _783.y, _103.z);
        _786 = _GoreNoiseTex.SampleLevel(sampler_GoreNoiseTex, _103.xy, 0.0f).x;
        _792 = _397.x * _397.x;
        _103.x = ((-_792) * 0.300000011920928955078125f) + _786;
        _103.x += (-0.0599999986588954925537109375f);
        _808 = (_77.w * 0.300000011920928955078125f) + _103.x;
        _808 = (_SlapD[_38].w * 0.039999999105930328369140625f) + _808;
        _808 += (-0.60000002384185791015625f);
        _808 *= 25.0000247955322265625f;
        _808 = clamp(_808, 0.0f, 1.0f);
        _103.x = (_808 * (-2.0f)) + 3.0f;
        _808 *= _808;
        _808 *= _103.x;
        _841 = 0.9900000095367431640625f >= _397.x;
        _397.x = float(_841);
        _397.x *= _808;
        _152 = 0.5f < _SlapA[_38].w;
        _103.x = dot(_9.xyz, _122);
        _103.x = abs(_103.x) + (-0.25f);
        _103.x *= 3.3333332538604736328125f;
        _103.x = clamp(_103.x, 0.0f, 1.0f);
        _792 = (_103.x * (-2.0f)) + 3.0f;
        _103.x *= _103.x;
        _103.x *= _792;
        if (_152)
        {
            _895 = _103.x;
        }
        else
        {
            _895 = 1.0f;
        }
        _808 = _895;
        _56 = max(_56, _77.x);
        float2 _910 = _397.yx * float2(0.85000002384185791015625f, 0.60000002384185791015625f);
        _77 = float4(_910.x, _910.y, _77.z, _77.w);
        _77.x = max(_77.y, _77.x);
        _56 = max(_56, _77.x);
        _56 *= _808;
        _35 = max(_56, _35);
        _38++;
    }
    _931 = _30 * 0.86000001430511474609375f;
    _33.z = _35 + (-0.119999997317790985107421875f);
    float2 _943 = _33.xz * float2(0.85000002384185791015625f, 5.5555553436279296875f);
    _33 = float3(_943.x, _33.y, _943.y);
    float2 _950 = clamp(_33.xz, 0.0f.xx, 1.0f.xx);
    _33 = float3(_950.x, _33.y, _950.y);
    _77.x = (_33.z * (-2.0f)) + 3.0f;
    _56 = _33.z * _33.z;
    _56 *= _77.x;
    _77.x = max(_931, _56);
    _77.x = min(_77.x, 1.0f);
    _77.x += (-0.0199999995529651641845703125f);
    _980 = _77.x < 0.0f;
    if ((int(_980) * (-1)) != 0)
    {
        discard;
    }
    _77.x = _30 + (-0.119999997317790985107421875f);
    _77.x *= 3.333333492279052734375f;
    _77.x = clamp(_77.x, 0.0f, 1.0f);
    _397.x = (_77.x * (-2.0f)) + 3.0f;
    _77.x *= _77.x;
    _77.x *= _397.x;
    float3 _1030 = (_77.xxx * float3(-0.0099999904632568359375f, -0.085000000894069671630859375f, 0.04500000178813934326171875f)) + float3(0.1599999964237213134765625f, 0.100000001490116119384765625f, 0.02999999932944774627685546875f);
    _77 = float4(_1030.x, _1030.y, _1030.z, _77.w);
    _103 = (-_77.xyz) + float3(0.0350000001490116119384765625f, 0.006000000052154064178466796875f, 0.0350000001490116119384765625f);
    float3 _1046 = (_33.xxx * _103) + _77.xyz;
    _77 = float4(_1046.x, _1046.y, _1046.z, _77.w);
    _103 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _122.x = vs_TEXCOORD4.x;
    _122.y = vs_TEXCOORD5.x;
    _122.z = vs_TEXCOORD3.w;
    _122 *= 0.5f.xxx;
    _254 = float4(vs_TEXCOORD4.yw.x, _254.y, vs_TEXCOORD4.yw.y, _254.w);
    _254.y = vs_TEXCOORD5.y;
    float3 _1080 = _254.xyz * 0.5f.xxx;
    _254 = float4(_1080.x, _1080.y, _1080.z, _254.w);
    _206.x = vs_TEXCOORD4.z;
    _206 = float3(_206.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _206 *= 0.5f.xxx;
    _33.x = dot(_122, _122);
    _1096.x = sqrt(_33.x);
    _33.x = dot(_254.xyz, _254.xyz);
    _1096.y = sqrt(_33.x);
    _33.x = dot(_206, _206);
    _1096.z = sqrt(_33.x);
    _1119.x = dot(_122, _9.xyz);
    _1119.y = dot(_254.xyz, _9.xyz);
    _1119.z = dot(_206, _9.xyz);
    _1136 = max(_1096, 9.9999997473787516355514526367188e-06f.xxx);
    _1119 /= _1136;
    _1119 = (_1119 * 0.5f.xxx) + 0.5f.xxx;
    _1119 = clamp(_1119, 0.0f.xxx, 1.0f.xxx);
    _1096 /= _103;
    _1096 = min(_1096, 1.0f.xxx);
    _1155 = (_1096 * 2.0f.xxx) + 1.0f.xxx;
    _1161 = (-_1096) + 1.0f.xxx;
    _1165 = _1096 + 1.0f.xxx;
    _1161 /= _1165;
    _1165 = (-_1161) + 1.0f.xxx;
    _1096 = (_1096 * 2.0f.xxx) + 2.0f.xxx;
    _1096 *= _1165;
    _1119 = log2(_1119);
    _1119 *= _1155;
    _1119 = exp2(_1119);
    _1119 = (_1096 * _1119) + _1161;
    _1119 = _103 * _1119;
    _33.x = dot(_9.xyz, _WorldSpaceLightPos0.xyz);
    _33.x = clamp(_33.x, 0.0f, 1.0f);
    _1165 = (_LightColor0.xyz * _33.xxx) + _1119;
    _1165 = max(_1165, float3(float3(_MinLight, _MinLight, _MinLight)));
    _1165 *= _Bright.xxx;
    _1235 = _77.xyz * _1165;
    _1240 = 0.0f < _56;
    if (_1240)
    {
        _1247 = _1249;
        _1251 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_1247)];
        _33.x = dot(_1251, _1251);
        _33.x = rsqrt(_33.x);
        _1282 = _33.xxx * _1251;
        _35 += (-0.25f);
        _35 *= 1.4285714626312255859375f;
        _35 = clamp(_35, 0.0f, 1.0f);
        _808 = (_35 * (-2.0f)) + 3.0f;
        _35 *= _35;
        _35 *= _808;
        _808 = min(_35, 1.0f);
        _1305 = (_808.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
        _808 = _Roughness + _Roughness;
        _35 = (_35 * (-_Roughness)) + _808;
        _1119 *= _Bright.xxx;
        _1119 = max(_1119, float3(float3(_MinLight, _MinLight, _MinLight)));
        float3 _1353 = vs_TEXCOORD4.xyz / _103;
        _1349 = float4(_1353.x, _1353.y, _1353.z, _1349.w);
        _1349.x = dot(_1349.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _1364 = vs_TEXCOORD5.xyz / _103;
        _1349.y = dot(_1364, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _1364.x = vs_TEXCOORD3.w;
        _1364.y = vs_TEXCOORD4.w;
        _1364.z = vs_TEXCOORD5.w;
        _1381 = _1364 / _103;
        _1349.z = dot(_1381, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
        _808 = dot(_1349.xyz, _1349.xyz);
        _808 = sqrt(_808);
        _1395 = 9.9999997473787516355514526367188e-05f < _808;
        _1381 = _1349.xyz / _808.xxx;
        float3 _1405;
        if (_1395)
        {
            _1405 = _1381;
        }
        else
        {
            _1405 = float3(0.0f, 1.0f, 0.0f);
        }
        _1381 = _1405;
        _1412 = _1349.yyy * vs_TEXCOORD5.xyz;
        float3 _1424 = (_1349.xxx * vs_TEXCOORD4.xyz) + _1412;
        _1349 = float4(_1424.x, _1424.y, _1349.z, _1424.z);
        float3 _1433 = (_1349.zzz * _1364) + _1349.xyw;
        _1349 = float4(_1433.x, _1433.y, _1433.z, _1349.w);
        float3 _1440 = (_1349.xyz * 0.5f.xxx) + _103;
        _1349 = float4(_1440.x, _1440.y, _1440.z, _1349.w);
        float3 _1446 = max(_1349.xyz, 0.0f.xxx);
        _1349 = float4(_1446.x, _1446.y, _1446.z, _1349.w);
        _1364 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
        _808 = dot(_1364, _1364);
        _808 = rsqrt(_808);
        _1412 = _808.xxx * _1364;
        _518 = dot(_9.xyz, _1412);
        _518 = clamp(_518, 0.0f, 1.0f);
        _1469 = (_LightColor0.xyz * _518.xxx) + _1119;
        _1251 = (_1251 * _33.xxx) + _1381;
        _33.x = dot(_1251, _1251);
        _33.x = rsqrt(_33.x);
        _1251 = _33.xxx * _1251;
        _33.x = dot(_9.xyz, _1251);
        _33.x = clamp(_33.x, 0.0f, 1.0f);
        _544 = dot(_9.xyz, _1381);
        _544 = clamp(_544, 0.0f, 1.0f);
        _634 = dot(_9.xyz, _1282);
        _634 = clamp(_634, 0.0f, 1.0f);
        _1517 = _634 + 9.9999997473787516355514526367188e-05f;
        _35 *= _35;
        float2 _1528 = max(_35.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
        _1251 = float3(_1528.x, _1528.y, _1251.z);
        _1531 = _1251.xy * _1251.xy;
        _33.x *= _33.x;
        _1543 = (_1251.xy * _1251.xy) + (-1.0f).xx;
        _33.x = (_33.x * _1543.x) + 1.0f;
        _33.x *= _33.x;
        _33.x = (_33.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _33.x = _1531.x / _33.x;
        _35 = _1251.x * 0.5f;
        _1581 = ((-_1251.x) * 0.5f) + 1.0f;
        _1587 = (_544 * _1581) + _35;
        _1517 = (_1517 * _1581) + _35;
        _1587 = (_1587 * _1517) + 9.9999997473787516355514526367188e-06f;
        _1587 = 0.25f / _1587;
        _33.x *= _1587;
        _33.x = _544 * _33.x;
        _1364 = (_1364 * _808.xxx) + _1282;
        _808 = dot(_1364, _1364);
        _808 = rsqrt(_808);
        _1364 = _808.xxx * _1364;
        _808 = dot(_9.xyz, _1364);
        _808 = clamp(_808, 0.0f, 1.0f);
        _808 *= _808;
        _808 = (_808 * _1543.x) + 1.0f;
        _808 *= _808;
        _808 = (_808 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _808 = _1531.x / _808;
        _35 = (_518 * _1581) + _35;
        _35 = (_35 * _1517) + 9.9999997473787516355514526367188e-06f;
        _35 = 0.25f / _35;
        _35 *= _808;
        _33.y = _518 * _35;
        float2 _1676 = _33.xy * 0.02199999988079071044921875f.xx;
        _33 = float3(_1676.x, _1676.y, _33.z);
        _1251 = _33.yyy * _LightColor0.xyz;
        _1251 = (_1349.xyz * _33.xxx) + _1251;
        _33.x = dot(-_1282, _9.xyz);
        _33.x += _33.x;
        _1282 = (_9.xyz * (-_33.xxx)) + (-_1282);
        _122.x = dot(_122, _1282);
        _122.y = dot(_254.xyz, _1282);
        _122.z = dot(_206, _1282);
        _122 /= _1136;
        _122 = (_122 * 0.5f.xxx) + 0.5f.xxx;
        _122 = clamp(_122, 0.0f.xxx, 1.0f.xxx);
        _122 = log2(_122);
        _122 *= _1155;
        _122 = exp2(_122);
        _122 = (_1096 * _122) + _1161;
        _103 *= _122;
        _33.x = (-_634) + 1.0f;
        _1755 = _33.x * _33.x;
        _1755 *= _1755;
        _1755 = _33.x * _1755;
        _1755 = (_1755 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
        _33.x = min(_1755, 0.2199999988079071044921875f);
        _33.x *= 0.300000011920928955078125f;
        _103 = _33.xxx * _103;
        _103 = (_103 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _1251;
        _33.x = _Bright * 2.5f;
        _103 = _33.xxx * _103;
        _103 = min(_103, 4.0f.xxx);
        _103 = (_1305 * _1469) + _103;
        _33.x = dot(-_9.xyz, _1381);
        _33.x = (_33.x * 0.5f) + 0.20000000298023223876953125f;
        _33.x = clamp(_33.x, 0.0f, 1.0f);
        _9.x = dot(-_9.xyz, _1412);
        _9.x = (_9.x * 0.5f) + 0.20000000298023223876953125f;
        _9.x = clamp(_9.x, 0.0f, 1.0f);
        float3 _1843 = _9.xxx * _LightColor0.xyz;
        _9 = float4(_1843.x, _1843.y, _1843.z, _9.w);
        float3 _1853 = (_1349.xyz * _33.xxx) + _9.xyz;
        _9 = float4(_1853.x, _1853.y, _1853.z, _9.w);
        float3 _1861 = _9.xyz * _Bright.xxx;
        _9 = float4(_1861.x, _1861.y, _1861.z, _9.w);
        _122 = _1305 * _1305;
        float3 _1870 = _9.xyz * _122;
        _9 = float4(_1870.x, _1870.y, _1870.z, _9.w);
        float3 _1878 = (_9.xyz * 0.3499999940395355224609375f.xxx) + _103;
        _9 = float4(_1878.x, _1878.y, _1878.z, _9.w);
        _33.x = _634 * _634;
        _33.x = (_33.x * _1543.y) + 1.0f;
        _103 = max(_1119, 0.119999997317790985107421875f.xxx);
        _103 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
        _103 *= 2.5f.xxx;
        _33.x *= _33.x;
        _33.x = (_33.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
        _33.x = _1531.y / _33.x;
        _33.x *= 0.02199999988079071044921875f;
        _33.x = min(_33.x, 6.0f);
        float3 _1944 = (_103 * _33.xxx) + _9.xyz;
        _9 = float4(_1944.x, _1944.y, _1944.z, _9.w);
        float3 _1954 = ((-_77.xyz) * _1165) + _9.xyz;
        _9 = float4(_1954.x, _1954.y, _1954.z, _9.w);
        _1235 = (_56.xxx * _9.xyz) + _1235;
    }
    _9.x = ((-_30) * 0.86000001430511474609375f) + 0.959999978542327880859375f;
    _9.w = (_56 * _9.x) + _931;
    _30 = vs_TEXCOORD6;
    _30 = clamp(_30, 0.0f, 1.0f);
    _33 = _1235 + (-unity_FogColor.xyz);
    float3 _1994 = (_30.xxx * _33) + unity_FogColor.xyz;
    _9 = float4(_1994.x, _1994.y, _1994.z, _9.w);
    _1998 = _9;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    _1249 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1998 = _1998;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
