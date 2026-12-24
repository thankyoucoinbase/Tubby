// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Gore Strand"
{
    Properties
    {
        _GoreNoiseTex ("Noise", 2D) = "gray" {}
        _Roughness ("Wet roughness", Range(0.019999999552965164, 1)) = 0.14000000059604645
        _Bright ("Brightness", Range(0.5, 3)) = 1
        _MinLight ("Never darker than", Range(0, 0.5)) = 0.05000000074505806
        _EyeGlint ("Glint toward the eye", Range(0, 1)) = 0.03999999910593033
    }
    SubShader
    {
        Tags { "QUEUE" = "Geometry+20" "RenderType" = "Opaque" }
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
    float4 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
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
    float4 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float4 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    nointerpolation uint io_TEXCOORD7 : TEXCOORD7;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    nointerpolation uint io_TEXCOORD8 : TEXCOORD8;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    float4 io_TEXCOORD5 : TEXCOORD5;
    float4 io_TEXCOORD6 : TEXCOORD6;
    float4 io_TEXCOORD7 : TEXCOORD7;
    nointerpolation uint io_TEXCOORD8 : TEXCOORD8;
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
static float4 _241;
static float4 _242;
static float3 vs_TEXCOORD0;
static float3 _246;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _98 : NORMAL;
    float4 _242 : COLOR;
    float3 _246 : TEXCOORD0;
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
    _241 = _242;
    vs_TEXCOORD0 = _246;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _46.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _98 = stage_input._98;
    _242 = stage_input._242;
    _246 = stage_input._246;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD0 = _241;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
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
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
};

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4x4 unity_StereoCameraProjection[2];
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
static float4 _266;
static float4 _267;
static float3 vs_TEXCOORD0;
static float3 _271;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _279;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _125 : NORMAL;
    float4 _267 : COLOR;
    float3 _271 : TEXCOORD0;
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
    _266 = _267;
    vs_TEXCOORD0 = _271;
    vs_TEXCOORD1 = _114;
    vs_TEXCOORD2 = _19.xyz;
    _279 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _125 = stage_input._125;
    _267 = stage_input._267;
    _271 = stage_input._271;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD0 = _266;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD7 = _279;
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
static float4 _261;
static float4 _262;
static float3 vs_TEXCOORD0;
static float3 _266;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _92 : NORMAL;
    float4 _262 : COLOR;
    float3 _266 : TEXCOORD0;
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
    _261 = _262;
    vs_TEXCOORD0 = _266;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _52.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _92 = stage_input._92;
    _262 = stage_input._262;
    _266 = stage_input._266;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = _261;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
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
    float4x4 unity_StereoCameraProjection[2];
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
static float4 _297;
static float4 _298;
static float3 vs_TEXCOORD0;
static float3 _302;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _311;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _120 : NORMAL;
    float4 _298 : COLOR;
    float3 _302 : TEXCOORD0;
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
    _297 = _298;
    vs_TEXCOORD0 = _302;
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _52.xyz;
    _311 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _120 = stage_input._120;
    _298 = stage_input._298;
    _302 = stage_input._302;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = _297;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD8 = _311;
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
static float4 _313;
static float4 _314;
static float3 vs_TEXCOORD0;
static float3 _318;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _98 : NORMAL;
    float4 _314 : COLOR;
    float3 _318 : TEXCOORD0;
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
    _313 = _314;
    vs_TEXCOORD0 = _318;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _46.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _98 = stage_input._98;
    _314 = stage_input._314;
    _318 = stage_input._318;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _313;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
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
    float4x4 unity_StereoCameraProjection[2];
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
static float4 _342;
static float4 _343;
static float3 vs_TEXCOORD0;
static float3 _347;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _355;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _125 : NORMAL;
    float4 _343 : COLOR;
    float3 _347 : TEXCOORD0;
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
    _342 = _343;
    vs_TEXCOORD0 = _347;
    vs_TEXCOORD1 = _114;
    vs_TEXCOORD2 = _19.xyz;
    _355 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _125 = stage_input._125;
    _343 = stage_input._343;
    _347 = stage_input._347;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD0 = _342;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD7 = _355;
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
static float4 _318;
static float4 _319;
static float3 vs_TEXCOORD0;
static float3 _323;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _92 : NORMAL;
    float4 _319 : COLOR;
    float3 _323 : TEXCOORD0;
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
    _318 = _319;
    vs_TEXCOORD0 = _323;
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD2 = _52.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _92 = stage_input._92;
    _319 = stage_input._319;
    _323 = stage_input._323;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = _318;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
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
    float4x4 unity_StereoCameraProjection[2];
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
static float4 _368;
static float4 _369;
static float3 vs_TEXCOORD0;
static float3 _373;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static uint _382;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float3 _120 : NORMAL;
    float4 _369 : COLOR;
    float3 _373 : TEXCOORD0;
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
    _368 = _369;
    vs_TEXCOORD0 = _373;
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _52.xyz;
    _382 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _120 = stage_input._120;
    _369 = stage_input._369;
    _373 = stage_input._373;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD6 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD7 = vs_TEXCOORD5;
    stage_output.io_TEXCOORD5 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD6;
    stage_output.io_TEXCOORD0 = _368;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD8 = _382;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float4 _ScreenParams;
float4x4 unity_CameraProjection;
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 _417;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1308;

struct SPIRV_Cross_Output
{
    float4 _1308 : SV_Target0;
};

static float3 _9;
static float _23;
static float3 _41;
static float _50;
static float _54;
static float4 _92;
static float _112;
static float _123;
static float3 _136;
static float _155;
static float3 _208;
static float3 _211;
static float4 _229;
static float3 _235;
static int _263;
static int _270;
static bool _295;
static bool3 _311;
static bool _325;
static float _451;
static float2 _477;
static float _532;
static float2 _571;
static float3 _614;
static float3 _627;
static float4 _632;
static float3 _646;
static bool _676;
static float3 _688;
static float _1110;
static float _1158;

void frag_inner()
{
    _9.x = vs_TEXCOORD0.z + vs_TEXCOORD0.z;
    _23 = _ScreenParams.y * abs(transpose(unity_CameraProjection)[1].y);
    _41 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _50 = dot(_41, _41);
    _54 = sqrt(_50);
    _50 = rsqrt(_50);
    _54 += _54;
    _23 = _54 / _23;
    _23 = max(_23, 9.9999999747524270787835121154785e-07f);
    _9.x /= _23;
    _9.x = ((-_9.x) * 0.20000000298023223876953125f) + 1.39999997615814208984375f;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _23 = (-_9.x) + 1.0f;
    float2 _101 = (vs_TEXCOORD0.yx * float2(28.0f, 1.0f)) + float2(1.7000000476837158203125f, 0.0f);
    _92 = float4(_101.x, _101.y, _92.z, _92.w);
    float2 _109 = _92.xy * float2(0.015625f, 0.0234375f);
    _92 = float4(_109.x, _109.y, _92.z, _92.w);
    _112 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _92.xy).w;
    _123 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _123 = rsqrt(_123);
    float3 _133 = _123.xxx * vs_TEXCOORD2;
    _92 = float4(_133.x, _133.y, _133.z, _92.w);
    _136 = _50.xxx * _41;
    _123 = dot(_92.xyz, _136);
    _123 = clamp(_123, 0.0f, 1.0f);
    _123 += (-0.100000001490116119384765625f);
    _123 *= 3.125f;
    _123 = clamp(_123, 0.0f, 1.0f);
    _155 = (_123 * (-2.0f)) + 3.0f;
    _123 *= _123;
    _123 *= _155;
    _54 = _112 * _123;
    _54 *= 0.0010999999940395355224609375f;
    _23 *= _54;
    _54 = ddy_coarse(_23);
    _23 = ddx_coarse(_23);
    _155 = _9.x + _9.x;
    float3 _191 = (_136 * _155.xxx) + _92.xyz;
    _92 = float4(_191.x, _191.y, _191.z, _92.w);
    _155 = dot(_92.xyz, _92.xyz);
    _155 = rsqrt(_155);
    float3 _205 = _155.xxx * _92.xyz;
    _92 = float4(_205.x, _205.y, _205.z, _92.w);
    _208 = ddx_coarse(vs_TEXCOORD1);
    _211 = _92.zxy * _208.yzx;
    _211 = (_92.yzx * _208.zxy) + (-_211);
    _211 = _54.xxx * _211;
    float3 _232 = ddy_coarse(vs_TEXCOORD1.zxy);
    _229 = float4(_232.x, _232.y, _232.z, _229.w);
    _235 = _92.yzx * _229.xyz;
    float3 _248 = (_229.zxy * _92.zxy) + (-_235);
    _229 = float4(_248.x, _248.y, _248.z, _229.w);
    _211 = (_23.xxx * _229.xyz) + _211;
    _23 = dot(_208, _229.xyz);
    _263 = int((0.0f < _23) ? 4294967295u : 0u);
    _270 = int((_23 < 0.0f) ? 4294967295u : 0u);
    _263 = (-_263) + _270;
    _54 = float(_263);
    _208 = _211 * _54.xxx;
    _208 = (abs(_23.xxx) * _92.xyz) + (-_208);
    _295 = abs(_23) >= 9.9999999600419720025001879548654e-13f;
    _54 = dot(_208, _208);
    _54 = rsqrt(_54);
    _208 = _54.xxx * _208;
    _311 = bool3(!isnan(_208.x), !isnan(_208.y), !isnan(_208.z));
    _325 = _311.y && _311.x;
    _325 = _311.z && _325;
    float3 _337;
    if (_325)
    {
        _337 = _208;
    }
    else
    {
        _337 = _92.xyz;
    }
    _208 = _337;
    float3 _346;
    if (_295)
    {
        _346 = _208;
    }
    else
    {
        _346 = _92.xyz;
    }
    _92 = float4(_346.x, _346.y, _346.z, _92.w);
    _208 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _23 = dot(_208, _208);
    _23 = rsqrt(_23);
    _211 = (_208 * _23.xxx) + _136;
    _208 = _23.xxx * _208;
    _23 = dot(_211, _211);
    _23 = rsqrt(_23);
    _211 = _23.xxx * _211;
    _23 = dot(_92.xyz, _211);
    _23 = clamp(_23, 0.0f, 1.0f);
    _23 *= _23;
    float2 _402 = vs_TEXCOORD0.xy * float2(0.203125f, 0.09375f);
    _211 = float3(_402.x, _402.y, _211.z);
    _112 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _211.xy).w;
    _54 = _112 + (-0.5f);
    _54 = (_54 * 0.5f) + _417.w;
    _54 = clamp(_54, 0.0f, 1.0f);
    _54 += (-0.25f);
    _54 += _54;
    _54 = clamp(_54, 0.0f, 1.0f);
    _155 = (_54 * (-2.0f)) + 3.0f;
    _54 *= _54;
    _54 *= _155;
    _155 = _54 * _Roughness;
    _155 = (_155 * (-0.300000011920928955078125f)) + _Roughness;
    _451 = (-_155) + 0.5f;
    _9.x = (_9.x * _451) + _155;
    _9.x *= _9.x;
    float2 _473 = max(_9.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _211 = float3(_473.x, _473.y, _211.z);
    _477 = (_211.xy * _211.xy) + (-1.0f).xx;
    _9.x = (_23 * _477.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = (_9.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    float2 _509 = _211.xy * _211.xy;
    _229 = float4(_509.x, _509.y, _229.z, _229.w);
    _9.x = _229.x / _9.x;
    _23 = _211.x * 0.5f;
    _155 = ((-_211.x) * 0.5f) + 1.0f;
    _451 = dot(_92.xyz, _136);
    _451 = clamp(_451, 0.0f, 1.0f);
    _532 = _451 + 9.9999997473787516355514526367188e-05f;
    _532 = (_532 * _155) + _23;
    _211.x = dot(_92.xyz, _208);
    _211.x = clamp(_211.x, 0.0f, 1.0f);
    _208.x = dot(-_92.xyz, _208);
    _208.x = (_208.x * 0.5f) + 0.20000000298023223876953125f;
    _208.x = clamp(_208.x, 0.0f, 1.0f);
    _208 = _208.xxx * _LightColor0.xyz;
    _571.x = (_211.x * _155) + _23;
    _571.x = (_571.x * _532) + 9.9999997473787516355514526367188e-06f;
    _571.x = 0.25f / _571.x;
    _9.x *= _571.x;
    _9.x = _211.x * _9.x;
    _9.x *= 0.02199999988079071044921875f;
    _235 = _9.xxx * _LightColor0.xyz;
    _614.x = vs_TEXCOORD3.w;
    _614.y = vs_TEXCOORD4.w;
    _614.z = vs_TEXCOORD5.w;
    _627 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _635 = _614 / _627;
    _632 = float4(_635.x, _635.y, _635.z, _632.w);
    _632.z = dot(_632.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _646 = vs_TEXCOORD4.xyz / _627;
    _632.x = dot(_646, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _646 = vs_TEXCOORD5.xyz / _627;
    _632.y = dot(_646, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _9.x = dot(_632.xyz, _632.xyz);
    _9.x = sqrt(_9.x);
    _646 = _632.xyz / _9.xxx;
    _676 = 9.9999997473787516355514526367188e-05f < _9.x;
    float3 _681;
    if (_676)
    {
        _681 = _646;
    }
    else
    {
        _681 = float3(0.0f, 1.0f, 0.0f);
    }
    _646 = _681;
    _688 = _632.yyy * vs_TEXCOORD5.xyz;
    float3 _700 = (_632.xxx * vs_TEXCOORD4.xyz) + _688;
    _632 = float4(_700.x, _700.y, _632.z, _700.z);
    _614 = (_632.zzz * _614) + _632.xyw;
    _614 = (_614 * 0.5f.xxx) + _627;
    _614 = max(_614, 0.0f.xxx);
    _41 = (_41 * _50.xxx) + _646;
    _9.x = dot(_41, _41);
    _9.x = rsqrt(_9.x);
    _41 = _9.xxx * _41;
    _9.x = dot(_92.xyz, _41);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x *= _9.x;
    _9.x = (_9.x * _477.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = (_9.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _9.x = _229.x / _9.x;
    _50 = dot(_92.xyz, _646);
    _50 = clamp(_50, 0.0f, 1.0f);
    _41.x = dot(-_92.xyz, _646);
    _41.x = (_41.x * 0.5f) + 0.20000000298023223876953125f;
    _41.x = clamp(_41.x, 0.0f, 1.0f);
    _41 = (_614 * _41.xxx) + _208;
    _41 *= _Bright.xxx;
    _23 = (_50 * _155) + _23;
    _23 = (_23 * _532) + 9.9999997473787516355514526367188e-06f;
    _23 = 0.25f / _23;
    _9.x = _23 * _9.x;
    _9.x = _50 * _9.x;
    _9.x *= 0.02199999988079071044921875f;
    _9 = (_614 * _9.xxx) + _235;
    _155 = dot(-_136, _92.xyz);
    _155 += _155;
    _136 = (_92.xyz * (-_155.xxx)) + (-_136);
    _208.x = vs_TEXCOORD4.x;
    _208.y = vs_TEXCOORD5.x;
    _208.z = vs_TEXCOORD3.w;
    _208 *= 0.5f.xxx;
    _235.x = dot(_208, _136);
    _614 = float3(vs_TEXCOORD4.yw.x, _614.y, vs_TEXCOORD4.yw.y);
    _614.y = vs_TEXCOORD5.y;
    float3 _879 = _614 * 0.5f.xxx;
    _229 = float4(_879.x, _229.y, _879.y, _879.z);
    _235.y = dot(_229.xzw, _136);
    _614.x = vs_TEXCOORD4.z;
    _614 = float3(_614.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _614 *= 0.5f.xxx;
    _235.z = dot(_614, _136);
    _155 = dot(_208, _208);
    _136.x = dot(_208, _92.xyz);
    _208.x = sqrt(_155);
    _92.w = dot(_229.xzw, _229.xzw);
    _136.y = dot(_229.xzw, _92.xyz);
    _136.z = dot(_614, _92.xyz);
    _92.x = dot(_614, _614);
    float2 _934 = sqrt(_92.wx);
    _208 = float3(_208.x, _934.x, _934.y);
    float3 _938 = max(_208, 9.9999997473787516355514526367188e-06f.xxx);
    _92 = float4(_938.x, _938.y, _938.z, _92.w);
    _208 /= _627;
    _208 = min(_208, 1.0f.xxx);
    float3 _950 = _235 / _92.xyz;
    _229 = float4(_950.x, _229.y, _950.y, _950.z);
    float3 _956 = _136 / _92.xyz;
    _92 = float4(_956.x, _956.y, _956.z, _92.w);
    float3 _962 = (_92.xyz * 0.5f.xxx) + 0.5f.xxx;
    _92 = float4(_962.x, _962.y, _962.z, _92.w);
    float3 _969 = clamp(_92.xyz, 0.0f.xxx, 1.0f.xxx);
    _92 = float4(_969.x, _969.y, _969.z, _92.w);
    float3 _974 = log2(_92.xyz);
    _92 = float4(_974.x, _974.y, _974.z, _92.w);
    _136 = (_229.xzw * 0.5f.xxx) + 0.5f.xxx;
    _136 = clamp(_136, 0.0f.xxx, 1.0f.xxx);
    _136 = log2(_136);
    float3 _991 = (_208 * 2.0f.xxx) + 1.0f.xxx;
    _229 = float4(_991.x, _229.y, _991.y, _991.z);
    _136 *= _229.xzw;
    float3 _1002 = _92.xyz * _229.xzw;
    _92 = float4(_1002.x, _1002.y, _1002.z, _92.w);
    float3 _1007 = exp2(_92.xyz);
    _92 = float4(_1007.x, _1007.y, _1007.z, _92.w);
    _136 = exp2(_136);
    float3 _1014 = (-_208) + 1.0f.xxx;
    _229 = float4(_1014.x, _229.y, _1014.y, _1014.z);
    _235 = _208 + 1.0f.xxx;
    _208 = (_208 * 2.0f.xxx) + 2.0f.xxx;
    float3 _1025 = _229.xzw / _235;
    _229 = float4(_1025.x, _229.y, _1025.y, _1025.z);
    _235 = (-_229.xzw) + 1.0f.xxx;
    _208 *= _235;
    _136 = (_208 * _136) + _229.xzw;
    float3 _1047 = (_208 * _92.xyz) + _229.xzw;
    _92 = float4(_1047.x, _1047.y, _1047.z, _92.w);
    float3 _1053 = _92.xyz * _627;
    _92 = float4(_1053.x, _1053.y, _1053.z, _92.w);
    _136 *= _627;
    float3 _1064 = _92.xyz * _Bright.xxx;
    _92 = float4(_1064.x, _1064.y, _1064.z, _92.w);
    float3 _1081 = max(_92.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _92 = float4(_1081.x, _1081.y, _1081.z, _92.w);
    _155 = (-_451) + 1.0f;
    _451 *= _451;
    _451 = (_451 * _477.y) + 1.0f;
    _451 *= _451;
    _451 = (_451 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _451 = _229.y / _451;
    _451 *= 0.02199999988079071044921875f;
    _451 = min(_451, 6.0f);
    _1110 = _155 * _155;
    _1110 *= _1110;
    _1110 = _155 * _1110;
    _1110 = (_1110 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _155 = min(_1110, 0.2199999988079071044921875f);
    _155 *= 0.300000011920928955078125f;
    _136 = _155.xxx * _136;
    _9 = (_136 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _9;
    _9 *= _Bright.xxx;
    _9 = min(_9, 4.0f.xxx);
    float2 _1155 = vs_TEXCOORD0.yx * float2(0.28125f, 0.109375f);
    _136 = float3(_1155.x, _1155.y, _136.z);
    _1158 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _136.xy).x;
    _155 = _1158 + (-0.5f);
    _155 = (_123 * _155) + 0.5f;
    float2 _1178 = (_155.xx * float2(0.4000000059604644775390625f, 0.319999992847442626953125f)) + float2(0.20000000298023223876953125f, 0.7799999713897705078125f);
    _136 = float3(_1178.x, _1178.y, _136.z);
    _208 = _136.yyy * _417.xyz;
    _136.x = _136.x;
    _136.x = clamp(_136.x, 0.0f, 1.0f);
    _136 = (_136.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _571 = (vs_TEXCOORD0.yx * float2(46.0f, 1.0f)) + float2(3.099999904632568359375f, 0.0f);
    _571 *= float2(0.015625f, 0.484375f);
    _1158 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _571).x;
    _155 = _1158 + (-0.5f);
    _123 = (_123 * _155) + 0.5f;
    _571 = (_123.xx * float2(0.20000000298023223876953125f, 0.4000000059604644775390625f)) + float2(0.89999997615814208984375f, 0.800000011920928955078125f);
    _208 *= _571.xxx;
    _136 = (_136 * _571.yyy) + (-_208);
    _136 = (_54.xxx * _136) + _208;
    _208 = (_LightColor0.xyz * _211.xxx) + _92.xyz;
    float3 _1263 = max(_92.xyz, 0.119999997317790985107421875f.xxx);
    _92 = float4(_1263.x, _1263.y, _1263.z, _92.w);
    float3 _1280 = _92.xyz * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _92 = float4(_1280.x, _1280.y, _1280.z, _92.w);
    _9 = (_136 * _208) + _9;
    _136 *= _136;
    _41 *= _136;
    _9 = (_41 * 0.3499999940395355224609375f.xxx) + _9;
    _9 = (_92.xyz * _451.xxx) + _9;
    _1308 = float4(_9.x, _9.y, _9.z, _1308.w);
    _1308.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    _417 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1308 = _1308;
    return stage_output;
}
#elif PORT_FS == 1
float4 _ScreenParams;
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4x4 unity_StereoCameraProjection[2];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static uint _11;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float4 _465;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1338;

struct SPIRV_Cross_Output
{
    float4 _1338 : SV_Target0;
};

static int _8;
static float3 _19;
static uint _56;
static float3 _58;
static float _70;
static float3 _74;
static float2 _132;
static float _146;
static float _156;
static float3 _163;
static float3 _168;
static float _186;
static float3 _241;
static float3 _244;
static float4 _263;
static float3 _269;
static int _297;
static int _305;
static bool _331;
static bool3 _351;
static bool _365;
static float _516;
static float2 _541;
static float _597;
static float3 _634;
static float3 _678;
static float3 _691;
static float4 _696;
static float3 _710;
static bool _740;
static float3 _752;
static float _788;
static float _844;
static float _1139;
static float _1187;
static float3 _1210;

void frag_inner()
{
    _8 = int(_11) << 2;
    _19.x = _ScreenParams.y * abs(transpose(unity_StereoCameraProjection[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u].y);
    _56 = _11;
    _58 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_56)];
    _70 = dot(_58, _58);
    _74.x = sqrt(_70);
    _70 = rsqrt(_70);
    _74.x += _74.x;
    _19.x = _74.x / _19.x;
    _19.x = max(_19.x, 9.9999999747524270787835121154785e-07f);
    _74.x = vs_TEXCOORD0.z + vs_TEXCOORD0.z;
    _19.x = _74.x / _19.x;
    _19.x = ((-_19.x) * 0.20000000298023223876953125f) + 1.39999997615814208984375f;
    _19.x = clamp(_19.x, 0.0f, 1.0f);
    _74.x = (-_19.x) + 1.0f;
    _132 = (vs_TEXCOORD0.yx * float2(28.0f, 1.0f)) + float2(1.7000000476837158203125f, 0.0f);
    _132 *= float2(0.015625f, 0.0234375f);
    _146 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _132).w;
    _156 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _156 = rsqrt(_156);
    _163 = _156.xxx * vs_TEXCOORD2;
    _168 = _58 * _70.xxx;
    _156 = dot(_163, _168);
    _156 = clamp(_156, 0.0f, 1.0f);
    _156 += (-0.100000001490116119384765625f);
    _156 *= 3.125f;
    _156 = clamp(_156, 0.0f, 1.0f);
    _186 = (_156 * (-2.0f)) + 3.0f;
    _156 *= _156;
    _156 *= _186;
    _132.x = _156 * _146;
    _132.x *= 0.0010999999940395355224609375f;
    _74.x *= _132.x;
    _132.x = ddy_coarse(_74.x);
    _74.x = ddx_coarse(_74.x);
    _186 = _19.x + _19.x;
    _163 = (_168 * _186.xxx) + _163;
    _186 = dot(_163, _163);
    _186 = rsqrt(_186);
    _163 = _186.xxx * _163;
    _241 = ddx_coarse(vs_TEXCOORD1);
    _244 = _163.zxy * _241.yzx;
    _244 = (_163.yzx * _241.zxy) + (-_244);
    _244 = _132.xxx * _244;
    float3 _266 = ddy_coarse(vs_TEXCOORD1.zxy);
    _263 = float4(_266.x, _266.y, _266.z, _263.w);
    _269 = _163.yzx * _263.xyz;
    float3 _282 = (_263.zxy * _163.zxy) + (-_269);
    _263 = float4(_282.x, _282.y, _282.z, _263.w);
    _244 = (_74.xxx * _263.xyz) + _244;
    _74.x = dot(_241, _263.xyz);
    _297 = int((0.0f < _74.x) ? 4294967295u : 0u);
    _305 = int((_74.x < 0.0f) ? 4294967295u : 0u);
    _297 = (-_297) + _305;
    _132.x = float(_297);
    _241 = _244 * _132.xxx;
    _241 = (abs(_74.xxx) * _163) + (-_241);
    _331 = abs(_74.x) >= 9.9999999600419720025001879548654e-13f;
    _132.x = dot(_241, _241);
    _132.x = rsqrt(_132.x);
    _241 = _132.xxx * _241;
    _351 = bool3(!isnan(_241.x), !isnan(_241.y), !isnan(_241.z));
    _365 = _351.y && _351.x;
    _365 = _351.z && _365;
    float3 _377;
    if (_365)
    {
        _377 = _241;
    }
    else
    {
        _377 = _163;
    }
    _241 = _377;
    float3 _385;
    if (_331)
    {
        _385 = _241;
    }
    else
    {
        _385 = _163;
    }
    _163 = _385;
    _241 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _74.x = dot(_241, _241);
    _74.x = rsqrt(_74.x);
    _244 = (_241 * _74.xxx) + _168;
    _241 = _74.xxx * _241;
    _74.x = dot(_244, _244);
    _74.x = rsqrt(_74.x);
    _244 = _74.xxx * _244;
    _74.x = dot(_163, _244);
    _74.x = clamp(_74.x, 0.0f, 1.0f);
    _74.x *= _74.x;
    float2 _448 = vs_TEXCOORD0.xy * float2(0.203125f, 0.09375f);
    _244 = float3(_448.x, _448.y, _244.z);
    _146 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _244.xy).w;
    _132.x = _146 + (-0.5f);
    _132.x = (_132.x * 0.5f) + _465.w;
    _132.x = clamp(_132.x, 0.0f, 1.0f);
    _132.x += (-0.25f);
    _132.x += _132.x;
    _132.x = clamp(_132.x, 0.0f, 1.0f);
    _186 = (_132.x * (-2.0f)) + 3.0f;
    _132.x *= _132.x;
    _132.x *= _186;
    _186 = _132.x * _Roughness;
    _186 = (_186 * (-0.300000011920928955078125f)) + _Roughness;
    _516 = (-_186) + 0.5f;
    _19.x = (_19.x * _516) + _186;
    _19.x *= _19.x;
    float2 _538 = max(_19.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _244 = float3(_538.x, _538.y, _244.z);
    _541 = (_244.xy * _244.xy) + (-1.0f).xx;
    _19.x = (_74.x * _541.x) + 1.0f;
    _19.x *= _19.x;
    _19.x = (_19.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    float2 _574 = _244.xy * _244.xy;
    _263 = float4(_574.x, _574.y, _263.z, _263.w);
    _19.x = _263.x / _19.x;
    _74.x = _244.x * 0.5f;
    _186 = ((-_244.x) * 0.5f) + 1.0f;
    _516 = dot(_163, _168);
    _516 = clamp(_516, 0.0f, 1.0f);
    _597 = _516 + 9.9999997473787516355514526367188e-05f;
    _597 = (_597 * _186) + _74.x;
    _244.x = dot(_163, _241);
    _244.x = clamp(_244.x, 0.0f, 1.0f);
    _241.x = dot(-_163, _241);
    _241.x = (_241.x * 0.5f) + 0.20000000298023223876953125f;
    _241.x = clamp(_241.x, 0.0f, 1.0f);
    _241 = _241.xxx * _LightColor0.xyz;
    _634.x = (_244.x * _186) + _74.x;
    _634.x = (_634.x * _597) + 9.9999997473787516355514526367188e-06f;
    _634.x = 0.25f / _634.x;
    _19.x *= _634.x;
    _19.x = _244.x * _19.x;
    _19.x *= 0.02199999988079071044921875f;
    _269 = _19.xxx * _LightColor0.xyz;
    _678.x = vs_TEXCOORD3.w;
    _678.y = vs_TEXCOORD4.w;
    _678.z = vs_TEXCOORD5.w;
    _691 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _699 = _678 / _691;
    _696 = float4(_699.x, _699.y, _699.z, _696.w);
    _696.z = dot(_696.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _710 = vs_TEXCOORD4.xyz / _691;
    _696.x = dot(_710, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _710 = vs_TEXCOORD5.xyz / _691;
    _696.y = dot(_710, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _19.x = dot(_696.xyz, _696.xyz);
    _19.x = sqrt(_19.x);
    _710 = _696.xyz / _19.xxx;
    _740 = 9.9999997473787516355514526367188e-05f < _19.x;
    float3 _745;
    if (_740)
    {
        _745 = _710;
    }
    else
    {
        _745 = float3(0.0f, 1.0f, 0.0f);
    }
    _710 = _745;
    _752 = _696.yyy * vs_TEXCOORD5.xyz;
    float3 _764 = (_696.xxx * vs_TEXCOORD4.xyz) + _752;
    _696 = float4(_764.x, _764.y, _696.z, _764.z);
    _678 = (_696.zzz * _678) + _696.xyw;
    _678 = (_678 * 0.5f.xxx) + _691;
    _678 = max(_678, 0.0f.xxx);
    _19 = (_58 * _70.xxx) + _710;
    _788 = dot(_19, _19);
    _788 = rsqrt(_788);
    _19 = _788.xxx * _19;
    _19.x = dot(_163, _19);
    _19.x = clamp(_19.x, 0.0f, 1.0f);
    _19.x *= _19.x;
    _19.x = (_19.x * _541.x) + 1.0f;
    _19.x *= _19.x;
    _19.x = (_19.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _19.x = _263.x / _19.x;
    _58.x = dot(_163, _710);
    _58.x = clamp(_58.x, 0.0f, 1.0f);
    _844 = dot(-_163, _710);
    _844 = (_844 * 0.5f) + 0.20000000298023223876953125f;
    _844 = clamp(_844, 0.0f, 1.0f);
    _241 = (_678 * _844.xxx) + _241;
    _241 *= _Bright.xxx;
    _844 = (_58.x * _186) + _74.x;
    _844 = (_844 * _597) + 9.9999997473787516355514526367188e-06f;
    _844 = 0.25f / _844;
    _19.x = _844 * _19.x;
    _19.x = _58.x * _19.x;
    _19.x *= 0.02199999988079071044921875f;
    _19 = (_678 * _19.xxx) + _269;
    _788 = dot(-_168, _163);
    _788 += _788;
    _168 = (_163 * (-_788.xxx)) + (-_168);
    _269.x = vs_TEXCOORD4.x;
    _269.y = vs_TEXCOORD5.x;
    _269.z = vs_TEXCOORD3.w;
    float3 _925 = _269 * 0.5f.xxx;
    _263 = float4(_925.x, _263.y, _925.y, _925.z);
    _269.x = dot(_263.xzw, _168);
    _678 = float3(vs_TEXCOORD4.yw.x, _678.y, vs_TEXCOORD4.yw.y);
    _678.y = vs_TEXCOORD5.y;
    _678 *= 0.5f.xxx;
    _269.y = dot(_678, _168);
    _696.x = vs_TEXCOORD4.z;
    _696 = float4(_696.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y, _696.w);
    float3 _955 = _696.xyz * 0.5f.xxx;
    _696 = float4(_955.x, _955.y, _955.z, _696.w);
    _269.z = dot(_696.xyz, _168);
    _788 = dot(_263.xzw, _263.xzw);
    _168.x = dot(_263.xzw, _163);
    _710.x = sqrt(_788);
    _788 = dot(_678, _678);
    _168.y = dot(_678, _163);
    _168.z = dot(_696.xyz, _163);
    _70 = dot(_696.xyz, _696.xyz);
    _710.z = sqrt(_70);
    _710.y = sqrt(_788);
    _163 = max(_710, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _1003 = _710 / _691;
    _263 = float4(_1003.x, _263.y, _1003.y, _1003.z);
    float3 _1009 = min(_263.xzw, 1.0f.xxx);
    _263 = float4(_1009.x, _263.y, _1009.y, _1009.z);
    _269 /= _163;
    _163 = _168 / _163;
    _163 = (_163 * 0.5f.xxx) + 0.5f.xxx;
    _163 = clamp(_163, 0.0f.xxx, 1.0f.xxx);
    _163 = log2(_163);
    _168 = (_269 * 0.5f.xxx) + 0.5f.xxx;
    _168 = clamp(_168, 0.0f.xxx, 1.0f.xxx);
    _168 = log2(_168);
    _269 = (_263.xzw * 2.0f.xxx) + 1.0f.xxx;
    _168 *= _269;
    _163 *= _269;
    _163 = exp2(_163);
    _168 = exp2(_168);
    _269 = (-_263.xzw) + 1.0f.xxx;
    _678 = _263.xzw + 1.0f.xxx;
    float3 _1062 = (_263.xzw * 2.0f.xxx) + 2.0f.xxx;
    _263 = float4(_1062.x, _263.y, _1062.y, _1062.z);
    _269 /= _678;
    _678 = (-_269) + 1.0f.xxx;
    float3 _1074 = _263.xzw * _678;
    _263 = float4(_1074.x, _263.y, _1074.y, _1074.z);
    _168 = (_263.xzw * _168) + _269;
    _163 = (_263.xzw * _163) + _269;
    _163 *= _691;
    _168 *= _691;
    _163 *= _Bright.xxx;
    _163 = max(_163, float3(float3(_MinLight, _MinLight, _MinLight)));
    _788 = (-_516) + 1.0f;
    _70 = _516 * _516;
    _70 = (_70 * _541.y) + 1.0f;
    _70 *= _70;
    _70 = (_70 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _70 = _263.y / _70;
    _70 *= 0.02199999988079071044921875f;
    _70 = min(_70, 6.0f);
    _1139 = _788 * _788;
    _1139 *= _1139;
    _1139 = _788 * _1139;
    _1139 = (_1139 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _788 = min(_1139, 0.2199999988079071044921875f);
    _788 *= 0.300000011920928955078125f;
    _168 = _788.xxx * _168;
    _19 = (_168 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _19;
    _19 *= _Bright.xxx;
    _19 = min(_19, 4.0f.xxx);
    float2 _1184 = vs_TEXCOORD0.yx * float2(0.28125f, 0.109375f);
    _168 = float3(_1184.x, _1184.y, _168.z);
    _1187 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _168.xy).x;
    _788 = _1187 + (-0.5f);
    _788 = (_156 * _788) + 0.5f;
    float2 _1207 = (_788.xx * float2(0.4000000059604644775390625f, 0.319999992847442626953125f)) + float2(0.20000000298023223876953125f, 0.7799999713897705078125f);
    _168 = float3(_1207.x, _1207.y, _168.z);
    _1210 = _168.yyy * _465.xyz;
    _168.x = _168.x;
    _168.x = clamp(_168.x, 0.0f, 1.0f);
    _634 = (_168.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    float2 _1241 = (vs_TEXCOORD0.yx * float2(46.0f, 1.0f)) + float2(3.099999904632568359375f, 0.0f);
    _263 = float4(_1241.x, _1241.y, _263.z, _263.w);
    float2 _1248 = _263.xy * float2(0.015625f, 0.484375f);
    _263 = float4(_1248.x, _1248.y, _263.z, _263.w);
    _1187 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _263.xy).x;
    _788 = _1187 + (-0.5f);
    _788 = (_156 * _788) + 0.5f;
    float2 _1269 = (_788.xx * float2(0.20000000298023223876953125f, 0.4000000059604644775390625f)) + float2(0.89999997615814208984375f, 0.800000011920928955078125f);
    _74 = float3(_1269.x, _74.y, _1269.y);
    _168 = _74.xxx * _1210;
    _634 = (_634 * _74.zzz) + (-_168);
    _74 = (_132.xxx * _634) + _168;
    _168 = (_LightColor0.xyz * _244.xxx) + _163;
    _163 = max(_163, 0.119999997317790985107421875f.xxx);
    _163 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _19 = (_74 * _168) + _19;
    _74 *= _74;
    _74 = _241 * _74;
    _19 = (_74 * 0.3499999940395355224609375f.xxx) + _19;
    _19 = (_163 * _70.xxx) + _19;
    _1338 = float4(_19.x, _19.y, _19.z, _1338.w);
    _1338.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    _11 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    _465 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1338 = _1338;
    return stage_output;
}
#elif PORT_FS == 2
float3 _WorldSpaceCameraPos;
float4 _ScreenParams;
float4x4 unity_CameraProjection;
float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 _417;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1327;

struct SPIRV_Cross_Output
{
    float4 _1327 : SV_Target0;
};

static float3 _9;
static float _23;
static float3 _41;
static float _50;
static float _54;
static float4 _92;
static float _112;
static float _123;
static float3 _136;
static float _155;
static float3 _208;
static float3 _211;
static float4 _229;
static float3 _235;
static int _263;
static int _270;
static bool _295;
static bool3 _311;
static bool _325;
static float _451;
static float2 _477;
static float _532;
static float2 _571;
static float3 _614;
static float3 _627;
static float4 _632;
static float3 _646;
static bool _676;
static float3 _688;
static float _1110;
static float _1158;

void frag_inner()
{
    _9.x = vs_TEXCOORD0.z + vs_TEXCOORD0.z;
    _23 = _ScreenParams.y * abs(transpose(unity_CameraProjection)[1].y);
    _41 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _50 = dot(_41, _41);
    _54 = sqrt(_50);
    _50 = rsqrt(_50);
    _54 += _54;
    _23 = _54 / _23;
    _23 = max(_23, 9.9999999747524270787835121154785e-07f);
    _9.x /= _23;
    _9.x = ((-_9.x) * 0.20000000298023223876953125f) + 1.39999997615814208984375f;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _23 = (-_9.x) + 1.0f;
    float2 _101 = (vs_TEXCOORD0.yx * float2(28.0f, 1.0f)) + float2(1.7000000476837158203125f, 0.0f);
    _92 = float4(_101.x, _101.y, _92.z, _92.w);
    float2 _109 = _92.xy * float2(0.015625f, 0.0234375f);
    _92 = float4(_109.x, _109.y, _92.z, _92.w);
    _112 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _92.xy).w;
    _123 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _123 = rsqrt(_123);
    float3 _133 = _123.xxx * vs_TEXCOORD2;
    _92 = float4(_133.x, _133.y, _133.z, _92.w);
    _136 = _50.xxx * _41;
    _123 = dot(_92.xyz, _136);
    _123 = clamp(_123, 0.0f, 1.0f);
    _123 += (-0.100000001490116119384765625f);
    _123 *= 3.125f;
    _123 = clamp(_123, 0.0f, 1.0f);
    _155 = (_123 * (-2.0f)) + 3.0f;
    _123 *= _123;
    _123 *= _155;
    _54 = _112 * _123;
    _54 *= 0.0010999999940395355224609375f;
    _23 *= _54;
    _54 = ddy_coarse(_23);
    _23 = ddx_coarse(_23);
    _155 = _9.x + _9.x;
    float3 _191 = (_136 * _155.xxx) + _92.xyz;
    _92 = float4(_191.x, _191.y, _191.z, _92.w);
    _155 = dot(_92.xyz, _92.xyz);
    _155 = rsqrt(_155);
    float3 _205 = _155.xxx * _92.xyz;
    _92 = float4(_205.x, _205.y, _205.z, _92.w);
    _208 = ddx_coarse(vs_TEXCOORD1);
    _211 = _92.zxy * _208.yzx;
    _211 = (_92.yzx * _208.zxy) + (-_211);
    _211 = _54.xxx * _211;
    float3 _232 = ddy_coarse(vs_TEXCOORD1.zxy);
    _229 = float4(_232.x, _232.y, _232.z, _229.w);
    _235 = _92.yzx * _229.xyz;
    float3 _248 = (_229.zxy * _92.zxy) + (-_235);
    _229 = float4(_248.x, _248.y, _248.z, _229.w);
    _211 = (_23.xxx * _229.xyz) + _211;
    _23 = dot(_208, _229.xyz);
    _263 = int((0.0f < _23) ? 4294967295u : 0u);
    _270 = int((_23 < 0.0f) ? 4294967295u : 0u);
    _263 = (-_263) + _270;
    _54 = float(_263);
    _208 = _211 * _54.xxx;
    _208 = (abs(_23.xxx) * _92.xyz) + (-_208);
    _295 = abs(_23) >= 9.9999999600419720025001879548654e-13f;
    _54 = dot(_208, _208);
    _54 = rsqrt(_54);
    _208 = _54.xxx * _208;
    _311 = bool3(!isnan(_208.x), !isnan(_208.y), !isnan(_208.z));
    _325 = _311.y && _311.x;
    _325 = _311.z && _325;
    float3 _337;
    if (_325)
    {
        _337 = _208;
    }
    else
    {
        _337 = _92.xyz;
    }
    _208 = _337;
    float3 _346;
    if (_295)
    {
        _346 = _208;
    }
    else
    {
        _346 = _92.xyz;
    }
    _92 = float4(_346.x, _346.y, _346.z, _92.w);
    _208 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _23 = dot(_208, _208);
    _23 = rsqrt(_23);
    _211 = (_208 * _23.xxx) + _136;
    _208 = _23.xxx * _208;
    _23 = dot(_211, _211);
    _23 = rsqrt(_23);
    _211 = _23.xxx * _211;
    _23 = dot(_92.xyz, _211);
    _23 = clamp(_23, 0.0f, 1.0f);
    _23 *= _23;
    float2 _402 = vs_TEXCOORD0.xy * float2(0.203125f, 0.09375f);
    _211 = float3(_402.x, _402.y, _211.z);
    _112 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _211.xy).w;
    _54 = _112 + (-0.5f);
    _54 = (_54 * 0.5f) + _417.w;
    _54 = clamp(_54, 0.0f, 1.0f);
    _54 += (-0.25f);
    _54 += _54;
    _54 = clamp(_54, 0.0f, 1.0f);
    _155 = (_54 * (-2.0f)) + 3.0f;
    _54 *= _54;
    _54 *= _155;
    _155 = _54 * _Roughness;
    _155 = (_155 * (-0.300000011920928955078125f)) + _Roughness;
    _451 = (-_155) + 0.5f;
    _9.x = (_9.x * _451) + _155;
    _9.x *= _9.x;
    float2 _473 = max(_9.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _211 = float3(_473.x, _473.y, _211.z);
    _477 = (_211.xy * _211.xy) + (-1.0f).xx;
    _9.x = (_23 * _477.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = (_9.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    float2 _509 = _211.xy * _211.xy;
    _229 = float4(_509.x, _509.y, _229.z, _229.w);
    _9.x = _229.x / _9.x;
    _23 = _211.x * 0.5f;
    _155 = ((-_211.x) * 0.5f) + 1.0f;
    _451 = dot(_92.xyz, _136);
    _451 = clamp(_451, 0.0f, 1.0f);
    _532 = _451 + 9.9999997473787516355514526367188e-05f;
    _532 = (_532 * _155) + _23;
    _211.x = dot(_92.xyz, _208);
    _211.x = clamp(_211.x, 0.0f, 1.0f);
    _208.x = dot(-_92.xyz, _208);
    _208.x = (_208.x * 0.5f) + 0.20000000298023223876953125f;
    _208.x = clamp(_208.x, 0.0f, 1.0f);
    _208 = _208.xxx * _LightColor0.xyz;
    _571.x = (_211.x * _155) + _23;
    _571.x = (_571.x * _532) + 9.9999997473787516355514526367188e-06f;
    _571.x = 0.25f / _571.x;
    _9.x *= _571.x;
    _9.x = _211.x * _9.x;
    _9.x *= 0.02199999988079071044921875f;
    _235 = _9.xxx * _LightColor0.xyz;
    _614.x = vs_TEXCOORD3.w;
    _614.y = vs_TEXCOORD4.w;
    _614.z = vs_TEXCOORD5.w;
    _627 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _635 = _614 / _627;
    _632 = float4(_635.x, _635.y, _635.z, _632.w);
    _632.z = dot(_632.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _646 = vs_TEXCOORD4.xyz / _627;
    _632.x = dot(_646, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _646 = vs_TEXCOORD5.xyz / _627;
    _632.y = dot(_646, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _9.x = dot(_632.xyz, _632.xyz);
    _9.x = sqrt(_9.x);
    _646 = _632.xyz / _9.xxx;
    _676 = 9.9999997473787516355514526367188e-05f < _9.x;
    float3 _681;
    if (_676)
    {
        _681 = _646;
    }
    else
    {
        _681 = float3(0.0f, 1.0f, 0.0f);
    }
    _646 = _681;
    _688 = _632.yyy * vs_TEXCOORD5.xyz;
    float3 _700 = (_632.xxx * vs_TEXCOORD4.xyz) + _688;
    _632 = float4(_700.x, _700.y, _632.z, _700.z);
    _614 = (_632.zzz * _614) + _632.xyw;
    _614 = (_614 * 0.5f.xxx) + _627;
    _614 = max(_614, 0.0f.xxx);
    _41 = (_41 * _50.xxx) + _646;
    _9.x = dot(_41, _41);
    _9.x = rsqrt(_9.x);
    _41 = _9.xxx * _41;
    _9.x = dot(_92.xyz, _41);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x *= _9.x;
    _9.x = (_9.x * _477.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = (_9.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _9.x = _229.x / _9.x;
    _50 = dot(_92.xyz, _646);
    _50 = clamp(_50, 0.0f, 1.0f);
    _41.x = dot(-_92.xyz, _646);
    _41.x = (_41.x * 0.5f) + 0.20000000298023223876953125f;
    _41.x = clamp(_41.x, 0.0f, 1.0f);
    _41 = (_614 * _41.xxx) + _208;
    _41 *= _Bright.xxx;
    _23 = (_50 * _155) + _23;
    _23 = (_23 * _532) + 9.9999997473787516355514526367188e-06f;
    _23 = 0.25f / _23;
    _9.x = _23 * _9.x;
    _9.x = _50 * _9.x;
    _9.x *= 0.02199999988079071044921875f;
    _9 = (_614 * _9.xxx) + _235;
    _155 = dot(-_136, _92.xyz);
    _155 += _155;
    _136 = (_92.xyz * (-_155.xxx)) + (-_136);
    _208.x = vs_TEXCOORD4.x;
    _208.y = vs_TEXCOORD5.x;
    _208.z = vs_TEXCOORD3.w;
    _208 *= 0.5f.xxx;
    _235.x = dot(_208, _136);
    _614 = float3(vs_TEXCOORD4.yw.x, _614.y, vs_TEXCOORD4.yw.y);
    _614.y = vs_TEXCOORD5.y;
    float3 _879 = _614 * 0.5f.xxx;
    _229 = float4(_879.x, _229.y, _879.y, _879.z);
    _235.y = dot(_229.xzw, _136);
    _614.x = vs_TEXCOORD4.z;
    _614 = float3(_614.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _614 *= 0.5f.xxx;
    _235.z = dot(_614, _136);
    _155 = dot(_208, _208);
    _136.x = dot(_208, _92.xyz);
    _208.x = sqrt(_155);
    _92.w = dot(_229.xzw, _229.xzw);
    _136.y = dot(_229.xzw, _92.xyz);
    _136.z = dot(_614, _92.xyz);
    _92.x = dot(_614, _614);
    float2 _934 = sqrt(_92.wx);
    _208 = float3(_208.x, _934.x, _934.y);
    float3 _938 = max(_208, 9.9999997473787516355514526367188e-06f.xxx);
    _92 = float4(_938.x, _938.y, _938.z, _92.w);
    _208 /= _627;
    _208 = min(_208, 1.0f.xxx);
    float3 _950 = _235 / _92.xyz;
    _229 = float4(_950.x, _229.y, _950.y, _950.z);
    float3 _956 = _136 / _92.xyz;
    _92 = float4(_956.x, _956.y, _956.z, _92.w);
    float3 _962 = (_92.xyz * 0.5f.xxx) + 0.5f.xxx;
    _92 = float4(_962.x, _962.y, _962.z, _92.w);
    float3 _969 = clamp(_92.xyz, 0.0f.xxx, 1.0f.xxx);
    _92 = float4(_969.x, _969.y, _969.z, _92.w);
    float3 _974 = log2(_92.xyz);
    _92 = float4(_974.x, _974.y, _974.z, _92.w);
    _136 = (_229.xzw * 0.5f.xxx) + 0.5f.xxx;
    _136 = clamp(_136, 0.0f.xxx, 1.0f.xxx);
    _136 = log2(_136);
    float3 _991 = (_208 * 2.0f.xxx) + 1.0f.xxx;
    _229 = float4(_991.x, _229.y, _991.y, _991.z);
    _136 *= _229.xzw;
    float3 _1002 = _92.xyz * _229.xzw;
    _92 = float4(_1002.x, _1002.y, _1002.z, _92.w);
    float3 _1007 = exp2(_92.xyz);
    _92 = float4(_1007.x, _1007.y, _1007.z, _92.w);
    _136 = exp2(_136);
    float3 _1014 = (-_208) + 1.0f.xxx;
    _229 = float4(_1014.x, _229.y, _1014.y, _1014.z);
    _235 = _208 + 1.0f.xxx;
    _208 = (_208 * 2.0f.xxx) + 2.0f.xxx;
    float3 _1025 = _229.xzw / _235;
    _229 = float4(_1025.x, _229.y, _1025.y, _1025.z);
    _235 = (-_229.xzw) + 1.0f.xxx;
    _208 *= _235;
    _136 = (_208 * _136) + _229.xzw;
    float3 _1047 = (_208 * _92.xyz) + _229.xzw;
    _92 = float4(_1047.x, _1047.y, _1047.z, _92.w);
    float3 _1053 = _92.xyz * _627;
    _92 = float4(_1053.x, _1053.y, _1053.z, _92.w);
    _136 *= _627;
    float3 _1064 = _92.xyz * _Bright.xxx;
    _92 = float4(_1064.x, _1064.y, _1064.z, _92.w);
    float3 _1081 = max(_92.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _92 = float4(_1081.x, _1081.y, _1081.z, _92.w);
    _155 = (-_451) + 1.0f;
    _451 *= _451;
    _451 = (_451 * _477.y) + 1.0f;
    _451 *= _451;
    _451 = (_451 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _451 = _229.y / _451;
    _451 *= 0.02199999988079071044921875f;
    _451 = min(_451, 6.0f);
    _1110 = _155 * _155;
    _1110 *= _1110;
    _1110 = _155 * _1110;
    _1110 = (_1110 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _155 = min(_1110, 0.2199999988079071044921875f);
    _155 *= 0.300000011920928955078125f;
    _136 = _155.xxx * _136;
    _9 = (_136 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _9;
    _9 *= _Bright.xxx;
    _9 = min(_9, 4.0f.xxx);
    float2 _1155 = vs_TEXCOORD0.yx * float2(0.28125f, 0.109375f);
    _136 = float3(_1155.x, _1155.y, _136.z);
    _1158 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _136.xy).x;
    _155 = _1158 + (-0.5f);
    _155 = (_123 * _155) + 0.5f;
    float2 _1178 = (_155.xx * float2(0.4000000059604644775390625f, 0.319999992847442626953125f)) + float2(0.20000000298023223876953125f, 0.7799999713897705078125f);
    _136 = float3(_1178.x, _1178.y, _136.z);
    _208 = _136.yyy * _417.xyz;
    _136.x = _136.x;
    _136.x = clamp(_136.x, 0.0f, 1.0f);
    _136 = (_136.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _571 = (vs_TEXCOORD0.yx * float2(46.0f, 1.0f)) + float2(3.099999904632568359375f, 0.0f);
    _571 *= float2(0.015625f, 0.484375f);
    _1158 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _571).x;
    _155 = _1158 + (-0.5f);
    _123 = (_123 * _155) + 0.5f;
    _571 = (_123.xx * float2(0.20000000298023223876953125f, 0.4000000059604644775390625f)) + float2(0.89999997615814208984375f, 0.800000011920928955078125f);
    _208 *= _571.xxx;
    _136 = (_136 * _571.yyy) + (-_208);
    _136 = (_54.xxx * _136) + _208;
    _208 = (_LightColor0.xyz * _211.xxx) + _92.xyz;
    float3 _1263 = max(_92.xyz, 0.119999997317790985107421875f.xxx);
    _92 = float4(_1263.x, _1263.y, _1263.z, _92.w);
    float3 _1280 = _92.xyz * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _92 = float4(_1280.x, _1280.y, _1280.z, _92.w);
    _9 = (_136 * _208) + _9;
    _136 *= _136;
    _41 *= _136;
    _9 = (_41 * 0.3499999940395355224609375f.xxx) + _9;
    _9 = (_92.xyz * _451.xxx) + _9;
    _9 += (-unity_FogColor.xyz);
    _54 = vs_TEXCOORD6;
    _54 = clamp(_54, 0.0f, 1.0f);
    _9 = (_54.xxx * _9) + unity_FogColor.xyz;
    _1327 = float4(_9.x, _9.y, _9.z, _1327.w);
    _1327.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD4;
    _417 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD2;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1327 = _1327;
    return stage_output;
}
#elif PORT_FS == 3
float4 _ScreenParams;
float4 _WorldSpaceLightPos0;
float4 unity_FogColor;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4x4 unity_StereoCameraProjection[2];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static uint _11;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float4 _465;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1357;

struct SPIRV_Cross_Output
{
    float4 _1357 : SV_Target0;
};

static int _8;
static float3 _19;
static uint _56;
static float3 _58;
static float _70;
static float3 _74;
static float2 _132;
static float _146;
static float _156;
static float3 _163;
static float3 _168;
static float _186;
static float3 _241;
static float3 _244;
static float4 _263;
static float3 _269;
static int _297;
static int _305;
static bool _331;
static bool3 _351;
static bool _365;
static float _516;
static float2 _541;
static float _597;
static float3 _635;
static float3 _679;
static float3 _692;
static float4 _697;
static float3 _711;
static bool _741;
static float3 _753;
static float _789;
static float _845;
static float _1140;
static float _1188;
static float3 _1211;

void frag_inner()
{
    _8 = int(_11) << 2;
    _19.x = _ScreenParams.y * abs(transpose(unity_StereoCameraProjection[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u].y);
    _56 = _11;
    _58 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_56)];
    _70 = dot(_58, _58);
    _74.x = sqrt(_70);
    _70 = rsqrt(_70);
    _74.x += _74.x;
    _19.x = _74.x / _19.x;
    _19.x = max(_19.x, 9.9999999747524270787835121154785e-07f);
    _74.x = vs_TEXCOORD0.z + vs_TEXCOORD0.z;
    _19.x = _74.x / _19.x;
    _19.x = ((-_19.x) * 0.20000000298023223876953125f) + 1.39999997615814208984375f;
    _19.x = clamp(_19.x, 0.0f, 1.0f);
    _74.x = (-_19.x) + 1.0f;
    _132 = (vs_TEXCOORD0.yx * float2(28.0f, 1.0f)) + float2(1.7000000476837158203125f, 0.0f);
    _132 *= float2(0.015625f, 0.0234375f);
    _146 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _132).w;
    _156 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _156 = rsqrt(_156);
    _163 = _156.xxx * vs_TEXCOORD2;
    _168 = _58 * _70.xxx;
    _156 = dot(_163, _168);
    _156 = clamp(_156, 0.0f, 1.0f);
    _156 += (-0.100000001490116119384765625f);
    _156 *= 3.125f;
    _156 = clamp(_156, 0.0f, 1.0f);
    _186 = (_156 * (-2.0f)) + 3.0f;
    _156 *= _156;
    _156 *= _186;
    _132.x = _156 * _146;
    _132.x *= 0.0010999999940395355224609375f;
    _74.x *= _132.x;
    _132.x = ddy_coarse(_74.x);
    _74.x = ddx_coarse(_74.x);
    _186 = _19.x + _19.x;
    _163 = (_168 * _186.xxx) + _163;
    _186 = dot(_163, _163);
    _186 = rsqrt(_186);
    _163 = _186.xxx * _163;
    _241 = ddx_coarse(vs_TEXCOORD1);
    _244 = _163.zxy * _241.yzx;
    _244 = (_163.yzx * _241.zxy) + (-_244);
    _244 = _132.xxx * _244;
    float3 _266 = ddy_coarse(vs_TEXCOORD1.zxy);
    _263 = float4(_266.x, _266.y, _266.z, _263.w);
    _269 = _163.yzx * _263.xyz;
    float3 _282 = (_263.zxy * _163.zxy) + (-_269);
    _263 = float4(_282.x, _282.y, _282.z, _263.w);
    _244 = (_74.xxx * _263.xyz) + _244;
    _74.x = dot(_241, _263.xyz);
    _297 = int((0.0f < _74.x) ? 4294967295u : 0u);
    _305 = int((_74.x < 0.0f) ? 4294967295u : 0u);
    _297 = (-_297) + _305;
    _132.x = float(_297);
    _241 = _244 * _132.xxx;
    _241 = (abs(_74.xxx) * _163) + (-_241);
    _331 = abs(_74.x) >= 9.9999999600419720025001879548654e-13f;
    _132.x = dot(_241, _241);
    _132.x = rsqrt(_132.x);
    _241 = _132.xxx * _241;
    _351 = bool3(!isnan(_241.x), !isnan(_241.y), !isnan(_241.z));
    _365 = _351.y && _351.x;
    _365 = _351.z && _365;
    float3 _377;
    if (_365)
    {
        _377 = _241;
    }
    else
    {
        _377 = _163;
    }
    _241 = _377;
    float3 _385;
    if (_331)
    {
        _385 = _241;
    }
    else
    {
        _385 = _163;
    }
    _163 = _385;
    _241 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _74.x = dot(_241, _241);
    _74.x = rsqrt(_74.x);
    _244 = (_241 * _74.xxx) + _168;
    _241 = _74.xxx * _241;
    _74.x = dot(_244, _244);
    _74.x = rsqrt(_74.x);
    _244 = _74.xxx * _244;
    _74.x = dot(_163, _244);
    _74.x = clamp(_74.x, 0.0f, 1.0f);
    _74.x *= _74.x;
    float2 _448 = vs_TEXCOORD0.xy * float2(0.203125f, 0.09375f);
    _244 = float3(_448.x, _448.y, _244.z);
    _146 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _244.xy).w;
    _132.x = _146 + (-0.5f);
    _132.x = (_132.x * 0.5f) + _465.w;
    _132.x = clamp(_132.x, 0.0f, 1.0f);
    _132.x += (-0.25f);
    _132.x += _132.x;
    _132.x = clamp(_132.x, 0.0f, 1.0f);
    _186 = (_132.x * (-2.0f)) + 3.0f;
    _132.x *= _132.x;
    _132.x *= _186;
    _186 = _132.x * _Roughness;
    _186 = (_186 * (-0.300000011920928955078125f)) + _Roughness;
    _516 = (-_186) + 0.5f;
    _19.x = (_19.x * _516) + _186;
    _19.x *= _19.x;
    float2 _538 = max(_19.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _244 = float3(_538.x, _538.y, _244.z);
    _541 = (_244.xy * _244.xy) + (-1.0f).xx;
    _19.x = (_74.x * _541.x) + 1.0f;
    _19.x *= _19.x;
    _19.x = (_19.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    float2 _574 = _244.xy * _244.xy;
    _263 = float4(_574.x, _574.y, _263.z, _263.w);
    _19.x = _263.x / _19.x;
    _74.x = _244.x * 0.5f;
    _186 = ((-_244.x) * 0.5f) + 1.0f;
    _516 = dot(_163, _168);
    _516 = clamp(_516, 0.0f, 1.0f);
    _597 = _516 + 9.9999997473787516355514526367188e-05f;
    _597 = (_597 * _186) + _74.x;
    _244.x = dot(_163, _241);
    _244.x = clamp(_244.x, 0.0f, 1.0f);
    _241.x = dot(-_163, _241);
    _241.x = (_241.x * 0.5f) + 0.20000000298023223876953125f;
    _241.x = clamp(_241.x, 0.0f, 1.0f);
    _241 = _241.xxx * _LightColor0.xyz;
    _635.x = (_244.x * _186) + _74.x;
    _635.x = (_635.x * _597) + 9.9999997473787516355514526367188e-06f;
    _635.x = 0.25f / _635.x;
    _19.x *= _635.x;
    _19.x = _244.x * _19.x;
    _19.x *= 0.02199999988079071044921875f;
    _269 = _19.xxx * _LightColor0.xyz;
    _679.x = vs_TEXCOORD3.w;
    _679.y = vs_TEXCOORD4.w;
    _679.z = vs_TEXCOORD5.w;
    _692 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _700 = _679 / _692;
    _697 = float4(_700.x, _700.y, _700.z, _697.w);
    _697.z = dot(_697.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _711 = vs_TEXCOORD4.xyz / _692;
    _697.x = dot(_711, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _711 = vs_TEXCOORD5.xyz / _692;
    _697.y = dot(_711, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _19.x = dot(_697.xyz, _697.xyz);
    _19.x = sqrt(_19.x);
    _711 = _697.xyz / _19.xxx;
    _741 = 9.9999997473787516355514526367188e-05f < _19.x;
    float3 _746;
    if (_741)
    {
        _746 = _711;
    }
    else
    {
        _746 = float3(0.0f, 1.0f, 0.0f);
    }
    _711 = _746;
    _753 = _697.yyy * vs_TEXCOORD5.xyz;
    float3 _765 = (_697.xxx * vs_TEXCOORD4.xyz) + _753;
    _697 = float4(_765.x, _765.y, _697.z, _765.z);
    _679 = (_697.zzz * _679) + _697.xyw;
    _679 = (_679 * 0.5f.xxx) + _692;
    _679 = max(_679, 0.0f.xxx);
    _19 = (_58 * _70.xxx) + _711;
    _789 = dot(_19, _19);
    _789 = rsqrt(_789);
    _19 = _789.xxx * _19;
    _19.x = dot(_163, _19);
    _19.x = clamp(_19.x, 0.0f, 1.0f);
    _19.x *= _19.x;
    _19.x = (_19.x * _541.x) + 1.0f;
    _19.x *= _19.x;
    _19.x = (_19.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _19.x = _263.x / _19.x;
    _58.x = dot(_163, _711);
    _58.x = clamp(_58.x, 0.0f, 1.0f);
    _845 = dot(-_163, _711);
    _845 = (_845 * 0.5f) + 0.20000000298023223876953125f;
    _845 = clamp(_845, 0.0f, 1.0f);
    _241 = (_679 * _845.xxx) + _241;
    _241 *= _Bright.xxx;
    _845 = (_58.x * _186) + _74.x;
    _845 = (_845 * _597) + 9.9999997473787516355514526367188e-06f;
    _845 = 0.25f / _845;
    _19.x = _845 * _19.x;
    _19.x = _58.x * _19.x;
    _19.x *= 0.02199999988079071044921875f;
    _19 = (_679 * _19.xxx) + _269;
    _789 = dot(-_168, _163);
    _789 += _789;
    _168 = (_163 * (-_789.xxx)) + (-_168);
    _269.x = vs_TEXCOORD4.x;
    _269.y = vs_TEXCOORD5.x;
    _269.z = vs_TEXCOORD3.w;
    float3 _925 = _269 * 0.5f.xxx;
    _263 = float4(_925.x, _263.y, _925.y, _925.z);
    _269.x = dot(_263.xzw, _168);
    _679 = float3(vs_TEXCOORD4.yw.x, _679.y, vs_TEXCOORD4.yw.y);
    _679.y = vs_TEXCOORD5.y;
    _679 *= 0.5f.xxx;
    _269.y = dot(_679, _168);
    _697.x = vs_TEXCOORD4.z;
    _697 = float4(_697.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y, _697.w);
    float3 _955 = _697.xyz * 0.5f.xxx;
    _697 = float4(_955.x, _955.y, _955.z, _697.w);
    _269.z = dot(_697.xyz, _168);
    _789 = dot(_263.xzw, _263.xzw);
    _168.x = dot(_263.xzw, _163);
    _711.x = sqrt(_789);
    _789 = dot(_679, _679);
    _168.y = dot(_679, _163);
    _168.z = dot(_697.xyz, _163);
    _70 = dot(_697.xyz, _697.xyz);
    _711.z = sqrt(_70);
    _711.y = sqrt(_789);
    _163 = max(_711, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _1003 = _711 / _692;
    _263 = float4(_1003.x, _263.y, _1003.y, _1003.z);
    float3 _1009 = min(_263.xzw, 1.0f.xxx);
    _263 = float4(_1009.x, _263.y, _1009.y, _1009.z);
    _269 /= _163;
    _163 = _168 / _163;
    _163 = (_163 * 0.5f.xxx) + 0.5f.xxx;
    _163 = clamp(_163, 0.0f.xxx, 1.0f.xxx);
    _163 = log2(_163);
    _168 = (_269 * 0.5f.xxx) + 0.5f.xxx;
    _168 = clamp(_168, 0.0f.xxx, 1.0f.xxx);
    _168 = log2(_168);
    _269 = (_263.xzw * 2.0f.xxx) + 1.0f.xxx;
    _168 *= _269;
    _163 *= _269;
    _163 = exp2(_163);
    _168 = exp2(_168);
    _269 = (-_263.xzw) + 1.0f.xxx;
    _679 = _263.xzw + 1.0f.xxx;
    float3 _1062 = (_263.xzw * 2.0f.xxx) + 2.0f.xxx;
    _263 = float4(_1062.x, _263.y, _1062.y, _1062.z);
    _269 /= _679;
    _679 = (-_269) + 1.0f.xxx;
    float3 _1074 = _263.xzw * _679;
    _263 = float4(_1074.x, _263.y, _1074.y, _1074.z);
    _168 = (_263.xzw * _168) + _269;
    _163 = (_263.xzw * _163) + _269;
    _163 *= _692;
    _168 *= _692;
    _163 *= _Bright.xxx;
    _163 = max(_163, float3(float3(_MinLight, _MinLight, _MinLight)));
    _789 = (-_516) + 1.0f;
    _70 = _516 * _516;
    _70 = (_70 * _541.y) + 1.0f;
    _70 *= _70;
    _70 = (_70 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _70 = _263.y / _70;
    _70 *= 0.02199999988079071044921875f;
    _70 = min(_70, 6.0f);
    _1140 = _789 * _789;
    _1140 *= _1140;
    _1140 = _789 * _1140;
    _1140 = (_1140 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _789 = min(_1140, 0.2199999988079071044921875f);
    _789 *= 0.300000011920928955078125f;
    _168 = _789.xxx * _168;
    _19 = (_168 * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _19;
    _19 *= _Bright.xxx;
    _19 = min(_19, 4.0f.xxx);
    float2 _1185 = vs_TEXCOORD0.yx * float2(0.28125f, 0.109375f);
    _168 = float3(_1185.x, _1185.y, _168.z);
    _1188 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _168.xy).x;
    _789 = _1188 + (-0.5f);
    _789 = (_156 * _789) + 0.5f;
    float2 _1208 = (_789.xx * float2(0.4000000059604644775390625f, 0.319999992847442626953125f)) + float2(0.20000000298023223876953125f, 0.7799999713897705078125f);
    _168 = float3(_1208.x, _1208.y, _168.z);
    _1211 = _168.yyy * _465.xyz;
    _168.x = _168.x;
    _168.x = clamp(_168.x, 0.0f, 1.0f);
    _635 = (_168.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    float2 _1242 = (vs_TEXCOORD0.yx * float2(46.0f, 1.0f)) + float2(3.099999904632568359375f, 0.0f);
    _263 = float4(_1242.x, _1242.y, _263.z, _263.w);
    float2 _1249 = _263.xy * float2(0.015625f, 0.484375f);
    _263 = float4(_1249.x, _1249.y, _263.z, _263.w);
    _1188 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _263.xy).x;
    _789 = _1188 + (-0.5f);
    _789 = (_156 * _789) + 0.5f;
    float2 _1270 = (_789.xx * float2(0.20000000298023223876953125f, 0.4000000059604644775390625f)) + float2(0.89999997615814208984375f, 0.800000011920928955078125f);
    _74 = float3(_1270.x, _74.y, _1270.y);
    _168 = _74.xxx * _1211;
    _635 = (_635 * _74.zzz) + (-_168);
    _74 = (_132.xxx * _635) + _168;
    _168 = (_LightColor0.xyz * _244.xxx) + _163;
    _163 = max(_163, 0.119999997317790985107421875f.xxx);
    _163 *= float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _19 = (_74 * _168) + _19;
    _74 *= _74;
    _74 = _241 * _74;
    _19 = (_74 * 0.3499999940395355224609375f.xxx) + _19;
    _19 = (_163 * _70.xxx) + _19;
    _19 += (-unity_FogColor.xyz);
    _789 = vs_TEXCOORD6;
    _789 = clamp(_789, 0.0f, 1.0f);
    _19 = (_789.xxx * _19) + unity_FogColor.xyz;
    _1357 = float4(_19.x, _19.y, _19.z, _1357.w);
    _1357.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    _11 = stage_input.io_TEXCOORD8;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD4;
    _465 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD2;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1357 = _1357;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
