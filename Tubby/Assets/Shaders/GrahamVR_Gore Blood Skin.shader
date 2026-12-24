// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Gore Blood Skin"
{
    Properties
    {
        _GoreNoiseTex ("Noise", 2D) = "gray" {}
        _Roughness ("Wet roughness", Range(0.019999999552965164, 1)) = 0.20000000298023224
        _Bright ("Brightness", Range(0.5, 3)) = 1
        _MinLight ("Never darker than", Range(0, 0.5)) = 0.05000000074505806
        _EyeGlint ("Glint toward the eye", Range(0, 1)) = 0.25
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
float4 _BloodSpots[3];

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1131;

struct SPIRV_Cross_Output
{
    float4 _1131 : SV_Target0;
};

static float3 _9;
static float4 _30;
static bool _50;
static float _57;
static bool _106;
static float _137;
static float2 _148;
static float3 _154;
static float _249;
static float4 _284;
static float3 _300;
static float3 _309;
static float3 _340;
static float3 _348;
static float3 _364;
static float3 _374;
static float3 _387;
static float3 _403;
static float3 _419;
static float3 _438;
static float3 _444;
static float4 _448;
static float3 _517;
static float3 _534;
static bool _548;
static float3 _566;
static float _617;
static float3 _624;
static float _673;
static float _680;
static float2 _689;
static float2 _696;
static float2 _704;
static float _739;
static float _745;
static float _940;
static float3 _1071;
static int _1146;

void frag_inner()
{
    _9.x = -1.0f;
    float _85;
    for (int _17 = 0; _17 < 3; _17++)
    {
        float3 _46 = vs_TEXCOORD1 + (-_BloodSpots[_17].xyz);
        _30 = float4(_46.x, _46.y, _46.z, _30.w);
        _50 = 0.001000000047497451305389404296875f < _BloodSpots[_17].w;
        _57 = dot(_30.xyz, _30.xyz);
        _30.x = _BloodSpots[_17].w * _BloodSpots[_17].w;
        _57 /= _30.x;
        _57 = (-_57) + 1.0f;
        _57 = max(_57, _9.x);
        if (_50)
        {
            _85 = _57;
        }
        else
        {
            _85 = _9.x;
        }
        _9.x = _85;
    }
    float2 _103 = _9.xx + float2(0.60000002384185791015625f, 0.5f);
    _9 = float3(_9.x, _103.x, _103.y);
    _106 = _9.y < 0.0f;
    if ((int(_106) * (-1)) != 0)
    {
        discard;
    }
    _30 = (vs_TEXCOORD0.zzxx * float4(0.430000007152557373046875f, 0.709999978542327880859375f, 0.310000002384185791015625f, 0.569999992847442626953125f)) + vs_TEXCOORD0.xyzy;
    _30 *= float4(2.2999999523162841796875f, 2.2999999523162841796875f, 9.0f, 9.0f);
    _137 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _30.xy).x;
    _148 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _30.zw).xw;
    _154.x = _137 + (-0.5f);
    _9.x = (_154.x * 0.89999997615814208984375f) + _9.x;
    float2 _171 = _148.yx + float2(-0.5f, -0.7799999713897705078125f);
    _154 = float3(_171.x, _154.y, _171.y);
    _30.x = _154.z * 24.9999866485595703125f;
    _9.x = (_154.x * 0.3499999940395355224609375f) + _9.x;
    float2 _193 = _9.xx + float2(-0.119999997317790985107421875f, -0.300000011920928955078125f);
    _9 = float3(_193.x, _193.y, _9.z);
    _9 *= float3(12.49999904632568359375f, 1.6666667461395263671875f, 1.66666662693023681640625f);
    _9 = clamp(_9, 0.0f.xxx, 1.0f.xxx);
    float2 _213 = (_9.xy * (-2.0f).xx) + 3.0f.xx;
    _30 = float4(_30.x, _213.x, _213.y, _30.w);
    _30.x = _30.x;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    _57 = (_30.x * (-2.0f)) + 3.0f;
    _30.x *= _30.x;
    _57 *= _30.x;
    _30.x = (_9.z * (-2.0f)) + 3.0f;
    _9 *= _9;
    _9 *= _30.yzx;
    _249 = _9.z * _57;
    _9.x = max(_249, _9.x);
    _249 = _9.x + (-0.00999999977648258209228515625f);
    _50 = _249 < 0.0f;
    if ((int(_50) * (-1)) != 0)
    {
        discard;
    }
    _249 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _249 = rsqrt(_249);
    float3 _281 = _249.xxx * vs_TEXCOORD2;
    _30 = float4(_281.x, _281.y, _281.z, _30.w);
    float3 _290 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _284 = float4(_290.x, _290.y, _290.z, _284.w);
    _249 = dot(_284.xyz, _284.xyz);
    _249 = rsqrt(_249);
    _300 = _249.xxx * _284.xyz;
    _57 = min(_9.y, 1.0f);
    _309 = (_57.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _309 += _309;
    _154.x = _9.y * _Roughness;
    _154.x = (_154.x * (-0.39999997615814208984375f)) + _Roughness;
    _340 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _348.x = vs_TEXCOORD4.x;
    _348.y = vs_TEXCOORD5.x;
    _348.z = vs_TEXCOORD3.w;
    _348 *= 0.5f.xxx;
    _364 = float3(vs_TEXCOORD4.yw.x, _364.y, vs_TEXCOORD4.yw.y);
    _364.y = vs_TEXCOORD5.y;
    _364 *= 0.5f.xxx;
    _374.x = vs_TEXCOORD4.z;
    _374 = float3(_374.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _374 *= 0.5f.xxx;
    _57 = dot(_348, _348);
    _387.x = sqrt(_57);
    _57 = dot(_364, _364);
    _387.y = sqrt(_57);
    _57 = dot(_374, _374);
    _387.z = sqrt(_57);
    _403.x = dot(_348, _30.xyz);
    _403.y = dot(_364, _30.xyz);
    _403.z = dot(_374, _30.xyz);
    _419 = max(_387, 9.9999997473787516355514526367188e-06f.xxx);
    _403 /= _419;
    _403 = (_403 * 0.5f.xxx) + 0.5f.xxx;
    _403 = clamp(_403, 0.0f.xxx, 1.0f.xxx);
    _387 /= _340;
    _387 = min(_387, 1.0f.xxx);
    _438 = (_387 * 2.0f.xxx) + 1.0f.xxx;
    _444 = (-_387) + 1.0f.xxx;
    float3 _450 = _387 + 1.0f.xxx;
    _448 = float4(_450.x, _450.y, _450.z, _448.w);
    _444 /= _448.xyz;
    float3 _459 = (-_444) + 1.0f.xxx;
    _448 = float4(_459.x, _459.y, _459.z, _448.w);
    _387 = (_387 * 2.0f.xxx) + 2.0f.xxx;
    _387 *= _448.xyz;
    _403 = log2(_403);
    _403 *= _438;
    _403 = exp2(_403);
    _403 = (_387 * _403) + _444;
    _403 = _340 * _403;
    _403 *= _Bright.xxx;
    _403 = max(_403, float3(float3(_MinLight, _MinLight, _MinLight)));
    float3 _506 = vs_TEXCOORD4.xyz / _340;
    _448 = float4(_506.x, _506.y, _506.z, _448.w);
    _448.x = dot(_448.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _517 = vs_TEXCOORD5.xyz / _340;
    _448.y = dot(_517, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _517.x = vs_TEXCOORD3.w;
    _517.y = vs_TEXCOORD4.w;
    _517.z = vs_TEXCOORD5.w;
    _534 = _517 / _340;
    _448.z = dot(_534, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _57 = dot(_448.xyz, _448.xyz);
    _57 = sqrt(_57);
    _548 = 9.9999997473787516355514526367188e-05f < _57;
    _534 = _448.xyz / _57.xxx;
    float3 _559;
    if (_548)
    {
        _559 = _534;
    }
    else
    {
        _559 = float3(0.0f, 1.0f, 0.0f);
    }
    _534 = _559;
    _566 = _448.yyy * vs_TEXCOORD5.xyz;
    float3 _578 = (_448.xxx * vs_TEXCOORD4.xyz) + _566;
    _448 = float4(_578.x, _578.y, _448.z, _578.z);
    float3 _587 = (_448.zzz * _517) + _448.xyw;
    _448 = float4(_587.x, _587.y, _587.z, _448.w);
    float3 _594 = (_448.xyz * 0.5f.xxx) + _340;
    _448 = float4(_594.x, _594.y, _594.z, _448.w);
    float3 _600 = max(_448.xyz, 0.0f.xxx);
    _448 = float4(_600.x, _600.y, _600.z, _448.w);
    _517 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _57 = dot(_517, _517);
    _57 = rsqrt(_57);
    _566 = _57.xxx * _517;
    _617 = dot(_30.xyz, _566);
    _617 = clamp(_617, 0.0f, 1.0f);
    _624 = (_LightColor0.xyz * _617.xxx) + _403;
    float3 _640 = (_284.xyz * _249.xxx) + _534;
    _284 = float4(_640.x, _640.y, _640.z, _284.w);
    _249 = dot(_284.xyz, _284.xyz);
    _249 = rsqrt(_249);
    float3 _654 = _249.xxx * _284.xyz;
    _284 = float4(_654.x, _654.y, _654.z, _284.w);
    _249 = dot(_30.xyz, _284.xyz);
    _249 = clamp(_249, 0.0f, 1.0f);
    _284.x = dot(_30.xyz, _534);
    _284.x = clamp(_284.x, 0.0f, 1.0f);
    _673 = dot(_30.xyz, _300);
    _673 = clamp(_673, 0.0f, 1.0f);
    _680 = _673 + 9.9999997473787516355514526367188e-05f;
    _154.x *= _154.x;
    _689 = max(_154.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _696 = _689 * _689;
    _154.x = _249 * _249;
    _704 = (_689 * _689) + (-1.0f).xx;
    _154.x = (_154.x * _704.x) + 1.0f;
    _154.x *= _154.x;
    _154.x = (_154.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _154.x = _696.x / _154.x;
    _249 = _689.x * 0.5f;
    _739 = ((-_689.x) * 0.5f) + 1.0f;
    _745 = (_284.x * _739) + _249;
    _680 = (_680 * _739) + _249;
    _745 = (_745 * _680) + 9.9999997473787516355514526367188e-06f;
    _745 = 0.25f / _745;
    _154.x *= _745;
    _154.x = _284.x * _154.x;
    _517 = (_517 * _57.xxx) + _300;
    _57 = dot(_517, _517);
    _57 = rsqrt(_57);
    _517 = _57.xxx * _517;
    _57 = dot(_30.xyz, _517);
    _57 = clamp(_57, 0.0f, 1.0f);
    _57 *= _57;
    _57 = (_57 * _704.x) + 1.0f;
    _57 *= _57;
    _57 = (_57 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _57 = _696.x / _57;
    _249 = (_617 * _739) + _249;
    _249 = (_249 * _680) + 9.9999997473787516355514526367188e-06f;
    _249 = 0.25f / _249;
    _249 *= _57;
    _154.y = _617 * _249;
    float2 _836 = _154.xy * 0.02199999988079071044921875f.xx;
    _154 = float3(_836.x, _836.y, _154.z);
    float3 _844 = _154.yyy * _LightColor0.xyz;
    _284 = float4(_844.x, _284.y, _844.y, _844.z);
    _154 = (_448.xyz * _154.xxx) + _284.xzw;
    _617 = dot(-_300, _30.xyz);
    _617 += _617;
    float3 _871 = (_30.xyz * (-_617.xxx)) + (-_300);
    _284 = float4(_871.x, _284.y, _871.y, _871.z);
    _300.x = dot(_348, _284.xzw);
    _300.y = dot(_364, _284.xzw);
    _300.z = dot(_374, _284.xzw);
    float3 _891 = _300 / _419;
    _284 = float4(_891.x, _284.y, _891.y, _891.z);
    float3 _897 = (_284.xzw * 0.5f.xxx) + 0.5f.xxx;
    _284 = float4(_897.x, _284.y, _897.y, _897.z);
    float3 _904 = clamp(_284.xzw, 0.0f.xxx, 1.0f.xxx);
    _284 = float4(_904.x, _284.y, _904.y, _904.z);
    float3 _909 = log2(_284.xzw);
    _284 = float4(_909.x, _284.y, _909.y, _909.z);
    float3 _915 = _284.xzw * _438;
    _284 = float4(_915.x, _284.y, _915.y, _915.z);
    float3 _920 = exp2(_284.xzw);
    _284 = float4(_920.x, _284.y, _920.y, _920.z);
    float3 _928 = (_387 * _284.xzw) + _444;
    _284 = float4(_928.x, _284.y, _928.y, _928.z);
    float3 _934 = _284.xzw * _340;
    _284 = float4(_934.x, _284.y, _934.y, _934.z);
    _617 = (-_673) + 1.0f;
    _940 = _617 * _617;
    _940 *= _940;
    _940 = _617 * _940;
    _940 = (_940 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _617 = min(_940, 0.2199999988079071044921875f);
    _617 *= 0.300000011920928955078125f;
    float3 _964 = _617.xxx * _284.xzw;
    _284 = float4(_964.x, _284.y, _964.y, _964.z);
    _154 = (_284.xzw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _154;
    _617 = _Bright * 3.0f;
    _154 *= _617.xxx;
    _154 = min(_154, 4.0f.xxx);
    _154 = (_309 * _624) + _154;
    _617 = dot(-_30.xyz, _534);
    _617 = (_617 * 0.5f) + 0.20000000298023223876953125f;
    _617 = clamp(_617, 0.0f, 1.0f);
    _30.x = dot(-_30.xyz, _566);
    _30.x = (_30.x * 0.5f) + 0.20000000298023223876953125f;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    float3 _1021 = _30.xxx * _LightColor0.xyz;
    _30 = float4(_1021.x, _1021.y, _1021.z, _30.w);
    float3 _1031 = (_448.xyz * _617.xxx) + _30.xyz;
    _30 = float4(_1031.x, _1031.y, _1031.z, _30.w);
    float3 _1039 = _30.xyz * _Bright.xxx;
    _30 = float4(_1039.x, _1039.y, _1039.z, _30.w);
    float3 _1044 = _309 * _309;
    _284 = float4(_1044.x, _284.y, _1044.y, _1044.z);
    float3 _1051 = _30.xyz * _284.xzw;
    _30 = float4(_1051.x, _1051.y, _1051.z, _30.w);
    _154 = (_30.xyz * 0.3499999940395355224609375f.xxx) + _154;
    _30.x = _673 * _673;
    _30.x = (_30.x * _704.y) + 1.0f;
    _1071 = max(_403, 0.119999997317790985107421875f.xxx);
    float3 _1088 = _1071 * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _30 = float4(_30.x, _1088.x, _1088.y, _1088.z);
    _30.x *= _30.x;
    _30.x = (_30.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _30.x = _696.y / _30.x;
    _30 *= float4(0.02199999988079071044921875f, 3.0f, 3.0f, 3.0f);
    _30.x = min(_30.x, 6.0f);
    float3 _1122 = (_30.yzw * _30.xxx) + _154;
    _30 = float4(_1122.x, _1122.y, _1122.z, _30.w);
    _30.w = _9.x * 0.939999997615814208984375f;
    _1131 = _30;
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
    stage_output._1131 = _1131;
    return stage_output;
}
#elif PORT_FS == 1
float4 _WorldSpaceLightPos0;
float4 _LightColor0;
float _Bright;
float _MinLight;
float _EyeGlint;
float _Roughness;
float4 _BloodSpots[3];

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
static float3 vs_TEXCOORD2;
static uint _287;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float4 _1152;

struct SPIRV_Cross_Output
{
    float4 _1152 : SV_Target0;
};

static float3 _9;
static float4 _30;
static bool _50;
static float _57;
static bool _106;
static float _137;
static float2 _148;
static float3 _154;
static float _249;
static uint _285;
static float4 _289;
static float3 _322;
static float3 _331;
static float3 _362;
static float3 _370;
static float3 _386;
static float3 _396;
static float3 _409;
static float3 _425;
static float3 _441;
static float3 _460;
static float3 _466;
static float4 _470;
static float3 _539;
static float3 _556;
static bool _570;
static float3 _588;
static float _639;
static float3 _646;
static float _694;
static float _701;
static float2 _710;
static float2 _717;
static float2 _725;
static float _760;
static float _766;
static float _961;
static float3 _1092;
static int _1167;

void frag_inner()
{
    _9.x = -1.0f;
    float _85;
    for (int _17 = 0; _17 < 3; _17++)
    {
        float3 _46 = vs_TEXCOORD1 + (-_BloodSpots[_17].xyz);
        _30 = float4(_46.x, _46.y, _46.z, _30.w);
        _50 = 0.001000000047497451305389404296875f < _BloodSpots[_17].w;
        _57 = dot(_30.xyz, _30.xyz);
        _30.x = _BloodSpots[_17].w * _BloodSpots[_17].w;
        _57 /= _30.x;
        _57 = (-_57) + 1.0f;
        _57 = max(_57, _9.x);
        if (_50)
        {
            _85 = _57;
        }
        else
        {
            _85 = _9.x;
        }
        _9.x = _85;
    }
    float2 _103 = _9.xx + float2(0.60000002384185791015625f, 0.5f);
    _9 = float3(_9.x, _103.x, _103.y);
    _106 = _9.y < 0.0f;
    if ((int(_106) * (-1)) != 0)
    {
        discard;
    }
    _30 = (vs_TEXCOORD0.zzxx * float4(0.430000007152557373046875f, 0.709999978542327880859375f, 0.310000002384185791015625f, 0.569999992847442626953125f)) + vs_TEXCOORD0.xyzy;
    _30 *= float4(2.2999999523162841796875f, 2.2999999523162841796875f, 9.0f, 9.0f);
    _137 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _30.xy).x;
    _148 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _30.zw).xw;
    _154.x = _137 + (-0.5f);
    _9.x = (_154.x * 0.89999997615814208984375f) + _9.x;
    float2 _171 = _148.yx + float2(-0.5f, -0.7799999713897705078125f);
    _154 = float3(_171.x, _154.y, _171.y);
    _30.x = _154.z * 24.9999866485595703125f;
    _9.x = (_154.x * 0.3499999940395355224609375f) + _9.x;
    float2 _193 = _9.xx + float2(-0.119999997317790985107421875f, -0.300000011920928955078125f);
    _9 = float3(_193.x, _193.y, _9.z);
    _9 *= float3(12.49999904632568359375f, 1.6666667461395263671875f, 1.66666662693023681640625f);
    _9 = clamp(_9, 0.0f.xxx, 1.0f.xxx);
    float2 _213 = (_9.xy * (-2.0f).xx) + 3.0f.xx;
    _30 = float4(_30.x, _213.x, _213.y, _30.w);
    _30.x = _30.x;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    _57 = (_30.x * (-2.0f)) + 3.0f;
    _30.x *= _30.x;
    _57 *= _30.x;
    _30.x = (_9.z * (-2.0f)) + 3.0f;
    _9 *= _9;
    _9 *= _30.yzx;
    _249 = _9.z * _57;
    _9.x = max(_249, _9.x);
    _249 = _9.x + (-0.00999999977648258209228515625f);
    _50 = _249 < 0.0f;
    if ((int(_50) * (-1)) != 0)
    {
        discard;
    }
    _249 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _249 = rsqrt(_249);
    float3 _281 = _249.xxx * vs_TEXCOORD2;
    _30 = float4(_281.x, _281.y, _281.z, _30.w);
    _285 = _287;
    float3 _312 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_285)];
    _289 = float4(_312.x, _312.y, _312.z, _289.w);
    _249 = dot(_289.xyz, _289.xyz);
    _249 = rsqrt(_249);
    _322 = _249.xxx * _289.xyz;
    _57 = min(_9.y, 1.0f);
    _331 = (_57.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _331 += _331;
    _154.x = _9.y * _Roughness;
    _154.x = (_154.x * (-0.39999997615814208984375f)) + _Roughness;
    _362 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _370.x = vs_TEXCOORD4.x;
    _370.y = vs_TEXCOORD5.x;
    _370.z = vs_TEXCOORD3.w;
    _370 *= 0.5f.xxx;
    _386 = float3(vs_TEXCOORD4.yw.x, _386.y, vs_TEXCOORD4.yw.y);
    _386.y = vs_TEXCOORD5.y;
    _386 *= 0.5f.xxx;
    _396.x = vs_TEXCOORD4.z;
    _396 = float3(_396.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _396 *= 0.5f.xxx;
    _57 = dot(_370, _370);
    _409.x = sqrt(_57);
    _57 = dot(_386, _386);
    _409.y = sqrt(_57);
    _57 = dot(_396, _396);
    _409.z = sqrt(_57);
    _425.x = dot(_370, _30.xyz);
    _425.y = dot(_386, _30.xyz);
    _425.z = dot(_396, _30.xyz);
    _441 = max(_409, 9.9999997473787516355514526367188e-06f.xxx);
    _425 /= _441;
    _425 = (_425 * 0.5f.xxx) + 0.5f.xxx;
    _425 = clamp(_425, 0.0f.xxx, 1.0f.xxx);
    _409 /= _362;
    _409 = min(_409, 1.0f.xxx);
    _460 = (_409 * 2.0f.xxx) + 1.0f.xxx;
    _466 = (-_409) + 1.0f.xxx;
    float3 _472 = _409 + 1.0f.xxx;
    _470 = float4(_472.x, _472.y, _472.z, _470.w);
    _466 /= _470.xyz;
    float3 _481 = (-_466) + 1.0f.xxx;
    _470 = float4(_481.x, _481.y, _481.z, _470.w);
    _409 = (_409 * 2.0f.xxx) + 2.0f.xxx;
    _409 *= _470.xyz;
    _425 = log2(_425);
    _425 *= _460;
    _425 = exp2(_425);
    _425 = (_409 * _425) + _466;
    _425 = _362 * _425;
    _425 *= _Bright.xxx;
    _425 = max(_425, float3(float3(_MinLight, _MinLight, _MinLight)));
    float3 _528 = vs_TEXCOORD4.xyz / _362;
    _470 = float4(_528.x, _528.y, _528.z, _470.w);
    _470.x = dot(_470.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _539 = vs_TEXCOORD5.xyz / _362;
    _470.y = dot(_539, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _539.x = vs_TEXCOORD3.w;
    _539.y = vs_TEXCOORD4.w;
    _539.z = vs_TEXCOORD5.w;
    _556 = _539 / _362;
    _470.z = dot(_556, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _57 = dot(_470.xyz, _470.xyz);
    _57 = sqrt(_57);
    _570 = 9.9999997473787516355514526367188e-05f < _57;
    _556 = _470.xyz / _57.xxx;
    float3 _581;
    if (_570)
    {
        _581 = _556;
    }
    else
    {
        _581 = float3(0.0f, 1.0f, 0.0f);
    }
    _556 = _581;
    _588 = _470.yyy * vs_TEXCOORD5.xyz;
    float3 _600 = (_470.xxx * vs_TEXCOORD4.xyz) + _588;
    _470 = float4(_600.x, _600.y, _470.z, _600.z);
    float3 _609 = (_470.zzz * _539) + _470.xyw;
    _470 = float4(_609.x, _609.y, _609.z, _470.w);
    float3 _616 = (_470.xyz * 0.5f.xxx) + _362;
    _470 = float4(_616.x, _616.y, _616.z, _470.w);
    float3 _622 = max(_470.xyz, 0.0f.xxx);
    _470 = float4(_622.x, _622.y, _622.z, _470.w);
    _539 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _57 = dot(_539, _539);
    _57 = rsqrt(_57);
    _588 = _57.xxx * _539;
    _639 = dot(_30.xyz, _588);
    _639 = clamp(_639, 0.0f, 1.0f);
    _646 = (_LightColor0.xyz * _639.xxx) + _425;
    float3 _661 = (_289.xyz * _249.xxx) + _556;
    _289 = float4(_661.x, _661.y, _661.z, _289.w);
    _249 = dot(_289.xyz, _289.xyz);
    _249 = rsqrt(_249);
    float3 _675 = _249.xxx * _289.xyz;
    _289 = float4(_675.x, _675.y, _675.z, _289.w);
    _249 = dot(_30.xyz, _289.xyz);
    _249 = clamp(_249, 0.0f, 1.0f);
    _289.x = dot(_30.xyz, _556);
    _289.x = clamp(_289.x, 0.0f, 1.0f);
    _694 = dot(_30.xyz, _322);
    _694 = clamp(_694, 0.0f, 1.0f);
    _701 = _694 + 9.9999997473787516355514526367188e-05f;
    _154.x *= _154.x;
    _710 = max(_154.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _717 = _710 * _710;
    _154.x = _249 * _249;
    _725 = (_710 * _710) + (-1.0f).xx;
    _154.x = (_154.x * _725.x) + 1.0f;
    _154.x *= _154.x;
    _154.x = (_154.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _154.x = _717.x / _154.x;
    _249 = _710.x * 0.5f;
    _760 = ((-_710.x) * 0.5f) + 1.0f;
    _766 = (_289.x * _760) + _249;
    _701 = (_701 * _760) + _249;
    _766 = (_766 * _701) + 9.9999997473787516355514526367188e-06f;
    _766 = 0.25f / _766;
    _154.x *= _766;
    _154.x = _289.x * _154.x;
    _539 = (_539 * _57.xxx) + _322;
    _57 = dot(_539, _539);
    _57 = rsqrt(_57);
    _539 = _57.xxx * _539;
    _57 = dot(_30.xyz, _539);
    _57 = clamp(_57, 0.0f, 1.0f);
    _57 *= _57;
    _57 = (_57 * _725.x) + 1.0f;
    _57 *= _57;
    _57 = (_57 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _57 = _717.x / _57;
    _249 = (_639 * _760) + _249;
    _249 = (_249 * _701) + 9.9999997473787516355514526367188e-06f;
    _249 = 0.25f / _249;
    _249 *= _57;
    _154.y = _639 * _249;
    float2 _857 = _154.xy * 0.02199999988079071044921875f.xx;
    _154 = float3(_857.x, _857.y, _154.z);
    float3 _865 = _154.yyy * _LightColor0.xyz;
    _289 = float4(_865.x, _289.y, _865.y, _865.z);
    _154 = (_470.xyz * _154.xxx) + _289.xzw;
    _639 = dot(-_322, _30.xyz);
    _639 += _639;
    float3 _892 = (_30.xyz * (-_639.xxx)) + (-_322);
    _289 = float4(_892.x, _289.y, _892.y, _892.z);
    _322.x = dot(_370, _289.xzw);
    _322.y = dot(_386, _289.xzw);
    _322.z = dot(_396, _289.xzw);
    float3 _912 = _322 / _441;
    _289 = float4(_912.x, _289.y, _912.y, _912.z);
    float3 _918 = (_289.xzw * 0.5f.xxx) + 0.5f.xxx;
    _289 = float4(_918.x, _289.y, _918.y, _918.z);
    float3 _925 = clamp(_289.xzw, 0.0f.xxx, 1.0f.xxx);
    _289 = float4(_925.x, _289.y, _925.y, _925.z);
    float3 _930 = log2(_289.xzw);
    _289 = float4(_930.x, _289.y, _930.y, _930.z);
    float3 _936 = _289.xzw * _460;
    _289 = float4(_936.x, _289.y, _936.y, _936.z);
    float3 _941 = exp2(_289.xzw);
    _289 = float4(_941.x, _289.y, _941.y, _941.z);
    float3 _949 = (_409 * _289.xzw) + _466;
    _289 = float4(_949.x, _289.y, _949.y, _949.z);
    float3 _955 = _289.xzw * _362;
    _289 = float4(_955.x, _289.y, _955.y, _955.z);
    _639 = (-_694) + 1.0f;
    _961 = _639 * _639;
    _961 *= _961;
    _961 = _639 * _961;
    _961 = (_961 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _639 = min(_961, 0.2199999988079071044921875f);
    _639 *= 0.300000011920928955078125f;
    float3 _985 = _639.xxx * _289.xzw;
    _289 = float4(_985.x, _289.y, _985.y, _985.z);
    _154 = (_289.xzw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _154;
    _639 = _Bright * 3.0f;
    _154 *= _639.xxx;
    _154 = min(_154, 4.0f.xxx);
    _154 = (_331 * _646) + _154;
    _639 = dot(-_30.xyz, _556);
    _639 = (_639 * 0.5f) + 0.20000000298023223876953125f;
    _639 = clamp(_639, 0.0f, 1.0f);
    _30.x = dot(-_30.xyz, _588);
    _30.x = (_30.x * 0.5f) + 0.20000000298023223876953125f;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    float3 _1042 = _30.xxx * _LightColor0.xyz;
    _30 = float4(_1042.x, _1042.y, _1042.z, _30.w);
    float3 _1052 = (_470.xyz * _639.xxx) + _30.xyz;
    _30 = float4(_1052.x, _1052.y, _1052.z, _30.w);
    float3 _1060 = _30.xyz * _Bright.xxx;
    _30 = float4(_1060.x, _1060.y, _1060.z, _30.w);
    float3 _1065 = _331 * _331;
    _289 = float4(_1065.x, _289.y, _1065.y, _1065.z);
    float3 _1072 = _30.xyz * _289.xzw;
    _30 = float4(_1072.x, _1072.y, _1072.z, _30.w);
    _154 = (_30.xyz * 0.3499999940395355224609375f.xxx) + _154;
    _30.x = _694 * _694;
    _30.x = (_30.x * _725.y) + 1.0f;
    _1092 = max(_425, 0.119999997317790985107421875f.xxx);
    float3 _1109 = _1092 * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _30 = float4(_30.x, _1109.x, _1109.y, _1109.z);
    _30.x *= _30.x;
    _30.x = (_30.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _30.x = _717.y / _30.x;
    _30 *= float4(0.02199999988079071044921875f, 3.0f, 3.0f, 3.0f);
    _30.x = min(_30.x, 6.0f);
    float3 _1143 = (_30.yzw * _30.xxx) + _154;
    _30 = float4(_1143.x, _1143.y, _1143.z, _30.w);
    _30.w = _9.x * 0.939999997615814208984375f;
    _1152 = _30;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    _287 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD5;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1152 = _1152;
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
float4 _BloodSpots[3];

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;

static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1153;

struct SPIRV_Cross_Output
{
    float4 _1153 : SV_Target0;
};

static float3 _9;
static float4 _30;
static bool _50;
static float _57;
static bool _106;
static float _137;
static float2 _148;
static float3 _154;
static float _249;
static float4 _284;
static float3 _300;
static float3 _309;
static float3 _340;
static float3 _348;
static float3 _364;
static float3 _374;
static float3 _387;
static float3 _403;
static float3 _419;
static float3 _438;
static float3 _444;
static float4 _448;
static float3 _518;
static float3 _535;
static bool _549;
static float3 _567;
static float _618;
static float3 _625;
static float _673;
static float _680;
static float2 _689;
static float2 _696;
static float2 _704;
static float _739;
static float _745;
static float _940;
static float3 _1071;
static int _1168;

void frag_inner()
{
    _9.x = -1.0f;
    float _85;
    for (int _17 = 0; _17 < 3; _17++)
    {
        float3 _46 = vs_TEXCOORD1 + (-_BloodSpots[_17].xyz);
        _30 = float4(_46.x, _46.y, _46.z, _30.w);
        _50 = 0.001000000047497451305389404296875f < _BloodSpots[_17].w;
        _57 = dot(_30.xyz, _30.xyz);
        _30.x = _BloodSpots[_17].w * _BloodSpots[_17].w;
        _57 /= _30.x;
        _57 = (-_57) + 1.0f;
        _57 = max(_57, _9.x);
        if (_50)
        {
            _85 = _57;
        }
        else
        {
            _85 = _9.x;
        }
        _9.x = _85;
    }
    float2 _103 = _9.xx + float2(0.60000002384185791015625f, 0.5f);
    _9 = float3(_9.x, _103.x, _103.y);
    _106 = _9.y < 0.0f;
    if ((int(_106) * (-1)) != 0)
    {
        discard;
    }
    _30 = (vs_TEXCOORD0.zzxx * float4(0.430000007152557373046875f, 0.709999978542327880859375f, 0.310000002384185791015625f, 0.569999992847442626953125f)) + vs_TEXCOORD0.xyzy;
    _30 *= float4(2.2999999523162841796875f, 2.2999999523162841796875f, 9.0f, 9.0f);
    _137 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _30.xy).x;
    _148 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _30.zw).xw;
    _154.x = _137 + (-0.5f);
    _9.x = (_154.x * 0.89999997615814208984375f) + _9.x;
    float2 _171 = _148.yx + float2(-0.5f, -0.7799999713897705078125f);
    _154 = float3(_171.x, _154.y, _171.y);
    _30.x = _154.z * 24.9999866485595703125f;
    _9.x = (_154.x * 0.3499999940395355224609375f) + _9.x;
    float2 _193 = _9.xx + float2(-0.119999997317790985107421875f, -0.300000011920928955078125f);
    _9 = float3(_193.x, _193.y, _9.z);
    _9 *= float3(12.49999904632568359375f, 1.6666667461395263671875f, 1.66666662693023681640625f);
    _9 = clamp(_9, 0.0f.xxx, 1.0f.xxx);
    float2 _213 = (_9.xy * (-2.0f).xx) + 3.0f.xx;
    _30 = float4(_30.x, _213.x, _213.y, _30.w);
    _30.x = _30.x;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    _57 = (_30.x * (-2.0f)) + 3.0f;
    _30.x *= _30.x;
    _57 *= _30.x;
    _30.x = (_9.z * (-2.0f)) + 3.0f;
    _9 *= _9;
    _9 *= _30.yzx;
    _249 = _9.z * _57;
    _9.x = max(_249, _9.x);
    _249 = _9.x + (-0.00999999977648258209228515625f);
    _50 = _249 < 0.0f;
    if ((int(_50) * (-1)) != 0)
    {
        discard;
    }
    _249 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _249 = rsqrt(_249);
    float3 _281 = _249.xxx * vs_TEXCOORD2;
    _30 = float4(_281.x, _281.y, _281.z, _30.w);
    float3 _290 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _284 = float4(_290.x, _290.y, _290.z, _284.w);
    _249 = dot(_284.xyz, _284.xyz);
    _249 = rsqrt(_249);
    _300 = _249.xxx * _284.xyz;
    _57 = min(_9.y, 1.0f);
    _309 = (_57.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _309 += _309;
    _154.x = _9.y * _Roughness;
    _154.x = (_154.x * (-0.39999997615814208984375f)) + _Roughness;
    _340 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _348.x = vs_TEXCOORD4.x;
    _348.y = vs_TEXCOORD5.x;
    _348.z = vs_TEXCOORD3.w;
    _348 *= 0.5f.xxx;
    _364 = float3(vs_TEXCOORD4.yw.x, _364.y, vs_TEXCOORD4.yw.y);
    _364.y = vs_TEXCOORD5.y;
    _364 *= 0.5f.xxx;
    _374.x = vs_TEXCOORD4.z;
    _374 = float3(_374.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _374 *= 0.5f.xxx;
    _57 = dot(_348, _348);
    _387.x = sqrt(_57);
    _57 = dot(_364, _364);
    _387.y = sqrt(_57);
    _57 = dot(_374, _374);
    _387.z = sqrt(_57);
    _403.x = dot(_348, _30.xyz);
    _403.y = dot(_364, _30.xyz);
    _403.z = dot(_374, _30.xyz);
    _419 = max(_387, 9.9999997473787516355514526367188e-06f.xxx);
    _403 /= _419;
    _403 = (_403 * 0.5f.xxx) + 0.5f.xxx;
    _403 = clamp(_403, 0.0f.xxx, 1.0f.xxx);
    _387 /= _340;
    _387 = min(_387, 1.0f.xxx);
    _438 = (_387 * 2.0f.xxx) + 1.0f.xxx;
    _444 = (-_387) + 1.0f.xxx;
    float3 _450 = _387 + 1.0f.xxx;
    _448 = float4(_450.x, _450.y, _450.z, _448.w);
    _444 /= _448.xyz;
    float3 _459 = (-_444) + 1.0f.xxx;
    _448 = float4(_459.x, _459.y, _459.z, _448.w);
    _387 = (_387 * 2.0f.xxx) + 2.0f.xxx;
    _387 *= _448.xyz;
    _403 = log2(_403);
    _403 *= _438;
    _403 = exp2(_403);
    _403 = (_387 * _403) + _444;
    _403 = _340 * _403;
    _403 *= _Bright.xxx;
    _403 = max(_403, float3(float3(_MinLight, _MinLight, _MinLight)));
    float3 _507 = vs_TEXCOORD4.xyz / _340;
    _448 = float4(_507.x, _507.y, _507.z, _448.w);
    _448.x = dot(_448.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _518 = vs_TEXCOORD5.xyz / _340;
    _448.y = dot(_518, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _518.x = vs_TEXCOORD3.w;
    _518.y = vs_TEXCOORD4.w;
    _518.z = vs_TEXCOORD5.w;
    _535 = _518 / _340;
    _448.z = dot(_535, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _57 = dot(_448.xyz, _448.xyz);
    _57 = sqrt(_57);
    _549 = 9.9999997473787516355514526367188e-05f < _57;
    _535 = _448.xyz / _57.xxx;
    float3 _560;
    if (_549)
    {
        _560 = _535;
    }
    else
    {
        _560 = float3(0.0f, 1.0f, 0.0f);
    }
    _535 = _560;
    _567 = _448.yyy * vs_TEXCOORD5.xyz;
    float3 _579 = (_448.xxx * vs_TEXCOORD4.xyz) + _567;
    _448 = float4(_579.x, _579.y, _448.z, _579.z);
    float3 _588 = (_448.zzz * _518) + _448.xyw;
    _448 = float4(_588.x, _588.y, _588.z, _448.w);
    float3 _595 = (_448.xyz * 0.5f.xxx) + _340;
    _448 = float4(_595.x, _595.y, _595.z, _448.w);
    float3 _601 = max(_448.xyz, 0.0f.xxx);
    _448 = float4(_601.x, _601.y, _601.z, _448.w);
    _518 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _57 = dot(_518, _518);
    _57 = rsqrt(_57);
    _567 = _57.xxx * _518;
    _618 = dot(_30.xyz, _567);
    _618 = clamp(_618, 0.0f, 1.0f);
    _625 = (_LightColor0.xyz * _618.xxx) + _403;
    float3 _640 = (_284.xyz * _249.xxx) + _535;
    _284 = float4(_640.x, _640.y, _640.z, _284.w);
    _249 = dot(_284.xyz, _284.xyz);
    _249 = rsqrt(_249);
    float3 _654 = _249.xxx * _284.xyz;
    _284 = float4(_654.x, _654.y, _654.z, _284.w);
    _249 = dot(_30.xyz, _284.xyz);
    _249 = clamp(_249, 0.0f, 1.0f);
    _284.x = dot(_30.xyz, _535);
    _284.x = clamp(_284.x, 0.0f, 1.0f);
    _673 = dot(_30.xyz, _300);
    _673 = clamp(_673, 0.0f, 1.0f);
    _680 = _673 + 9.9999997473787516355514526367188e-05f;
    _154.x *= _154.x;
    _689 = max(_154.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _696 = _689 * _689;
    _154.x = _249 * _249;
    _704 = (_689 * _689) + (-1.0f).xx;
    _154.x = (_154.x * _704.x) + 1.0f;
    _154.x *= _154.x;
    _154.x = (_154.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _154.x = _696.x / _154.x;
    _249 = _689.x * 0.5f;
    _739 = ((-_689.x) * 0.5f) + 1.0f;
    _745 = (_284.x * _739) + _249;
    _680 = (_680 * _739) + _249;
    _745 = (_745 * _680) + 9.9999997473787516355514526367188e-06f;
    _745 = 0.25f / _745;
    _154.x *= _745;
    _154.x = _284.x * _154.x;
    _518 = (_518 * _57.xxx) + _300;
    _57 = dot(_518, _518);
    _57 = rsqrt(_57);
    _518 = _57.xxx * _518;
    _57 = dot(_30.xyz, _518);
    _57 = clamp(_57, 0.0f, 1.0f);
    _57 *= _57;
    _57 = (_57 * _704.x) + 1.0f;
    _57 *= _57;
    _57 = (_57 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _57 = _696.x / _57;
    _249 = (_618 * _739) + _249;
    _249 = (_249 * _680) + 9.9999997473787516355514526367188e-06f;
    _249 = 0.25f / _249;
    _249 *= _57;
    _154.y = _618 * _249;
    float2 _836 = _154.xy * 0.02199999988079071044921875f.xx;
    _154 = float3(_836.x, _836.y, _154.z);
    float3 _844 = _154.yyy * _LightColor0.xyz;
    _284 = float4(_844.x, _284.y, _844.y, _844.z);
    _154 = (_448.xyz * _154.xxx) + _284.xzw;
    _618 = dot(-_300, _30.xyz);
    _618 += _618;
    float3 _871 = (_30.xyz * (-_618.xxx)) + (-_300);
    _284 = float4(_871.x, _284.y, _871.y, _871.z);
    _300.x = dot(_348, _284.xzw);
    _300.y = dot(_364, _284.xzw);
    _300.z = dot(_374, _284.xzw);
    float3 _891 = _300 / _419;
    _284 = float4(_891.x, _284.y, _891.y, _891.z);
    float3 _897 = (_284.xzw * 0.5f.xxx) + 0.5f.xxx;
    _284 = float4(_897.x, _284.y, _897.y, _897.z);
    float3 _904 = clamp(_284.xzw, 0.0f.xxx, 1.0f.xxx);
    _284 = float4(_904.x, _284.y, _904.y, _904.z);
    float3 _909 = log2(_284.xzw);
    _284 = float4(_909.x, _284.y, _909.y, _909.z);
    float3 _915 = _284.xzw * _438;
    _284 = float4(_915.x, _284.y, _915.y, _915.z);
    float3 _920 = exp2(_284.xzw);
    _284 = float4(_920.x, _284.y, _920.y, _920.z);
    float3 _928 = (_387 * _284.xzw) + _444;
    _284 = float4(_928.x, _284.y, _928.y, _928.z);
    float3 _934 = _284.xzw * _340;
    _284 = float4(_934.x, _284.y, _934.y, _934.z);
    _618 = (-_673) + 1.0f;
    _940 = _618 * _618;
    _940 *= _940;
    _940 = _618 * _940;
    _940 = (_940 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _618 = min(_940, 0.2199999988079071044921875f);
    _618 *= 0.300000011920928955078125f;
    float3 _964 = _618.xxx * _284.xzw;
    _284 = float4(_964.x, _284.y, _964.y, _964.z);
    _154 = (_284.xzw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _154;
    _618 = _Bright * 3.0f;
    _154 *= _618.xxx;
    _154 = min(_154, 4.0f.xxx);
    _154 = (_309 * _625) + _154;
    _618 = dot(-_30.xyz, _535);
    _618 = (_618 * 0.5f) + 0.20000000298023223876953125f;
    _618 = clamp(_618, 0.0f, 1.0f);
    _30.x = dot(-_30.xyz, _567);
    _30.x = (_30.x * 0.5f) + 0.20000000298023223876953125f;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    float3 _1021 = _30.xxx * _LightColor0.xyz;
    _30 = float4(_1021.x, _1021.y, _1021.z, _30.w);
    float3 _1031 = (_448.xyz * _618.xxx) + _30.xyz;
    _30 = float4(_1031.x, _1031.y, _1031.z, _30.w);
    float3 _1039 = _30.xyz * _Bright.xxx;
    _30 = float4(_1039.x, _1039.y, _1039.z, _30.w);
    float3 _1044 = _309 * _309;
    _284 = float4(_1044.x, _284.y, _1044.y, _1044.z);
    float3 _1051 = _30.xyz * _284.xzw;
    _30 = float4(_1051.x, _1051.y, _1051.z, _30.w);
    _154 = (_30.xyz * 0.3499999940395355224609375f.xxx) + _154;
    _30.x = _673 * _673;
    _30.x = (_30.x * _704.y) + 1.0f;
    _1071 = max(_403, 0.119999997317790985107421875f.xxx);
    float3 _1088 = _1071 * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _30 = float4(_30.x, _1088.x, _1088.y, _1088.z);
    _30.x *= _30.x;
    _30.x = (_30.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _30.x = _696.y / _30.x;
    _30 *= float4(0.02199999988079071044921875f, 3.0f, 3.0f, 3.0f);
    _30.x = min(_30.x, 6.0f);
    _154 = (_30.yzw * _30.xxx) + _154;
    _30.w = _9.x * 0.939999997615814208984375f;
    _9.x = vs_TEXCOORD6;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _154 += (-unity_FogColor.xyz);
    float3 _1149 = (_9.xxx * _154) + unity_FogColor.xyz;
    _30 = float4(_1149.x, _1149.y, _1149.z, _30.w);
    _1153 = _30;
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
    stage_output._1153 = _1153;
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
float4 _BloodSpots[3];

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
static float3 vs_TEXCOORD2;
static uint _287;
static float4 vs_TEXCOORD3;
static float4 vs_TEXCOORD4;
static float4 vs_TEXCOORD5;
static float vs_TEXCOORD6;
static float4 _1174;

struct SPIRV_Cross_Output
{
    float4 _1174 : SV_Target0;
};

static float3 _9;
static float4 _30;
static bool _50;
static float _57;
static bool _106;
static float _137;
static float2 _148;
static float3 _154;
static float _249;
static uint _285;
static float4 _289;
static float3 _322;
static float3 _331;
static float3 _362;
static float3 _370;
static float3 _386;
static float3 _396;
static float3 _409;
static float3 _425;
static float3 _441;
static float3 _460;
static float3 _466;
static float4 _470;
static float3 _539;
static float3 _556;
static bool _570;
static float3 _588;
static float _639;
static float3 _646;
static float _695;
static float _702;
static float2 _711;
static float2 _718;
static float2 _726;
static float _761;
static float _767;
static float _962;
static float3 _1093;
static int _1189;

void frag_inner()
{
    _9.x = -1.0f;
    float _85;
    for (int _17 = 0; _17 < 3; _17++)
    {
        float3 _46 = vs_TEXCOORD1 + (-_BloodSpots[_17].xyz);
        _30 = float4(_46.x, _46.y, _46.z, _30.w);
        _50 = 0.001000000047497451305389404296875f < _BloodSpots[_17].w;
        _57 = dot(_30.xyz, _30.xyz);
        _30.x = _BloodSpots[_17].w * _BloodSpots[_17].w;
        _57 /= _30.x;
        _57 = (-_57) + 1.0f;
        _57 = max(_57, _9.x);
        if (_50)
        {
            _85 = _57;
        }
        else
        {
            _85 = _9.x;
        }
        _9.x = _85;
    }
    float2 _103 = _9.xx + float2(0.60000002384185791015625f, 0.5f);
    _9 = float3(_9.x, _103.x, _103.y);
    _106 = _9.y < 0.0f;
    if ((int(_106) * (-1)) != 0)
    {
        discard;
    }
    _30 = (vs_TEXCOORD0.zzxx * float4(0.430000007152557373046875f, 0.709999978542327880859375f, 0.310000002384185791015625f, 0.569999992847442626953125f)) + vs_TEXCOORD0.xyzy;
    _30 *= float4(2.2999999523162841796875f, 2.2999999523162841796875f, 9.0f, 9.0f);
    _137 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _30.xy).x;
    _148 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _30.zw).xw;
    _154.x = _137 + (-0.5f);
    _9.x = (_154.x * 0.89999997615814208984375f) + _9.x;
    float2 _171 = _148.yx + float2(-0.5f, -0.7799999713897705078125f);
    _154 = float3(_171.x, _154.y, _171.y);
    _30.x = _154.z * 24.9999866485595703125f;
    _9.x = (_154.x * 0.3499999940395355224609375f) + _9.x;
    float2 _193 = _9.xx + float2(-0.119999997317790985107421875f, -0.300000011920928955078125f);
    _9 = float3(_193.x, _193.y, _9.z);
    _9 *= float3(12.49999904632568359375f, 1.6666667461395263671875f, 1.66666662693023681640625f);
    _9 = clamp(_9, 0.0f.xxx, 1.0f.xxx);
    float2 _213 = (_9.xy * (-2.0f).xx) + 3.0f.xx;
    _30 = float4(_30.x, _213.x, _213.y, _30.w);
    _30.x = _30.x;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    _57 = (_30.x * (-2.0f)) + 3.0f;
    _30.x *= _30.x;
    _57 *= _30.x;
    _30.x = (_9.z * (-2.0f)) + 3.0f;
    _9 *= _9;
    _9 *= _30.yzx;
    _249 = _9.z * _57;
    _9.x = max(_249, _9.x);
    _249 = _9.x + (-0.00999999977648258209228515625f);
    _50 = _249 < 0.0f;
    if ((int(_50) * (-1)) != 0)
    {
        discard;
    }
    _249 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _249 = rsqrt(_249);
    float3 _281 = _249.xxx * vs_TEXCOORD2;
    _30 = float4(_281.x, _281.y, _281.z, _30.w);
    _285 = _287;
    float3 _312 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[int(_285)];
    _289 = float4(_312.x, _312.y, _312.z, _289.w);
    _249 = dot(_289.xyz, _289.xyz);
    _249 = rsqrt(_249);
    _322 = _249.xxx * _289.xyz;
    _57 = min(_9.y, 1.0f);
    _331 = (_57.xxx * float3(-0.14000000059604644775390625f, -0.0055000004358589649200439453125f, -0.00449999980628490447998046875f)) + float3(0.20000000298023223876953125f, 0.00850000046193599700927734375f, 0.0074999998323619365692138671875f);
    _331 += _331;
    _154.x = _9.y * _Roughness;
    _154.x = (_154.x * (-0.39999997615814208984375f)) + _Roughness;
    _362 = max(vs_TEXCOORD3.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _370.x = vs_TEXCOORD4.x;
    _370.y = vs_TEXCOORD5.x;
    _370.z = vs_TEXCOORD3.w;
    _370 *= 0.5f.xxx;
    _386 = float3(vs_TEXCOORD4.yw.x, _386.y, vs_TEXCOORD4.yw.y);
    _386.y = vs_TEXCOORD5.y;
    _386 *= 0.5f.xxx;
    _396.x = vs_TEXCOORD4.z;
    _396 = float3(_396.x, vs_TEXCOORD5.zw.x, vs_TEXCOORD5.zw.y);
    _396 *= 0.5f.xxx;
    _57 = dot(_370, _370);
    _409.x = sqrt(_57);
    _57 = dot(_386, _386);
    _409.y = sqrt(_57);
    _57 = dot(_396, _396);
    _409.z = sqrt(_57);
    _425.x = dot(_370, _30.xyz);
    _425.y = dot(_386, _30.xyz);
    _425.z = dot(_396, _30.xyz);
    _441 = max(_409, 9.9999997473787516355514526367188e-06f.xxx);
    _425 /= _441;
    _425 = (_425 * 0.5f.xxx) + 0.5f.xxx;
    _425 = clamp(_425, 0.0f.xxx, 1.0f.xxx);
    _409 /= _362;
    _409 = min(_409, 1.0f.xxx);
    _460 = (_409 * 2.0f.xxx) + 1.0f.xxx;
    _466 = (-_409) + 1.0f.xxx;
    float3 _472 = _409 + 1.0f.xxx;
    _470 = float4(_472.x, _472.y, _472.z, _470.w);
    _466 /= _470.xyz;
    float3 _481 = (-_466) + 1.0f.xxx;
    _470 = float4(_481.x, _481.y, _481.z, _470.w);
    _409 = (_409 * 2.0f.xxx) + 2.0f.xxx;
    _409 *= _470.xyz;
    _425 = log2(_425);
    _425 *= _460;
    _425 = exp2(_425);
    _425 = (_409 * _425) + _466;
    _425 = _362 * _425;
    _425 *= _Bright.xxx;
    _425 = max(_425, float3(float3(_MinLight, _MinLight, _MinLight)));
    float3 _528 = vs_TEXCOORD4.xyz / _362;
    _470 = float4(_528.x, _528.y, _528.z, _470.w);
    _470.x = dot(_470.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _539 = vs_TEXCOORD5.xyz / _362;
    _470.y = dot(_539, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _539.x = vs_TEXCOORD3.w;
    _539.y = vs_TEXCOORD4.w;
    _539.z = vs_TEXCOORD5.w;
    _556 = _539 / _362;
    _470.z = dot(_556, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _57 = dot(_470.xyz, _470.xyz);
    _57 = sqrt(_57);
    _570 = 9.9999997473787516355514526367188e-05f < _57;
    _556 = _470.xyz / _57.xxx;
    float3 _581;
    if (_570)
    {
        _581 = _556;
    }
    else
    {
        _581 = float3(0.0f, 1.0f, 0.0f);
    }
    _556 = _581;
    _588 = _470.yyy * vs_TEXCOORD5.xyz;
    float3 _600 = (_470.xxx * vs_TEXCOORD4.xyz) + _588;
    _470 = float4(_600.x, _600.y, _470.z, _600.z);
    float3 _609 = (_470.zzz * _539) + _470.xyw;
    _470 = float4(_609.x, _609.y, _609.z, _470.w);
    float3 _616 = (_470.xyz * 0.5f.xxx) + _362;
    _470 = float4(_616.x, _616.y, _616.z, _470.w);
    float3 _622 = max(_470.xyz, 0.0f.xxx);
    _470 = float4(_622.x, _622.y, _622.z, _470.w);
    _539 = _WorldSpaceLightPos0.xyz + float3(0.0f, 9.9999997473787516355514526367188e-05f, 0.0f);
    _57 = dot(_539, _539);
    _57 = rsqrt(_57);
    _588 = _57.xxx * _539;
    _639 = dot(_30.xyz, _588);
    _639 = clamp(_639, 0.0f, 1.0f);
    _646 = (_LightColor0.xyz * _639.xxx) + _425;
    float3 _662 = (_289.xyz * _249.xxx) + _556;
    _289 = float4(_662.x, _662.y, _662.z, _289.w);
    _249 = dot(_289.xyz, _289.xyz);
    _249 = rsqrt(_249);
    float3 _676 = _249.xxx * _289.xyz;
    _289 = float4(_676.x, _676.y, _676.z, _289.w);
    _249 = dot(_30.xyz, _289.xyz);
    _249 = clamp(_249, 0.0f, 1.0f);
    _289.x = dot(_30.xyz, _556);
    _289.x = clamp(_289.x, 0.0f, 1.0f);
    _695 = dot(_30.xyz, _322);
    _695 = clamp(_695, 0.0f, 1.0f);
    _702 = _695 + 9.9999997473787516355514526367188e-05f;
    _154.x *= _154.x;
    _711 = max(_154.xx, float2(0.00200000009499490261077880859375f, 0.0199999995529651641845703125f));
    _718 = _711 * _711;
    _154.x = _249 * _249;
    _726 = (_711 * _711) + (-1.0f).xx;
    _154.x = (_154.x * _726.x) + 1.0f;
    _154.x *= _154.x;
    _154.x = (_154.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _154.x = _718.x / _154.x;
    _249 = _711.x * 0.5f;
    _761 = ((-_711.x) * 0.5f) + 1.0f;
    _767 = (_289.x * _761) + _249;
    _702 = (_702 * _761) + _249;
    _767 = (_767 * _702) + 9.9999997473787516355514526367188e-06f;
    _767 = 0.25f / _767;
    _154.x *= _767;
    _154.x = _289.x * _154.x;
    _539 = (_539 * _57.xxx) + _322;
    _57 = dot(_539, _539);
    _57 = rsqrt(_57);
    _539 = _57.xxx * _539;
    _57 = dot(_30.xyz, _539);
    _57 = clamp(_57, 0.0f, 1.0f);
    _57 *= _57;
    _57 = (_57 * _726.x) + 1.0f;
    _57 *= _57;
    _57 = (_57 * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _57 = _718.x / _57;
    _249 = (_639 * _761) + _249;
    _249 = (_249 * _702) + 9.9999997473787516355514526367188e-06f;
    _249 = 0.25f / _249;
    _249 *= _57;
    _154.y = _639 * _249;
    float2 _858 = _154.xy * 0.02199999988079071044921875f.xx;
    _154 = float3(_858.x, _858.y, _154.z);
    float3 _866 = _154.yyy * _LightColor0.xyz;
    _289 = float4(_866.x, _289.y, _866.y, _866.z);
    _154 = (_470.xyz * _154.xxx) + _289.xzw;
    _639 = dot(-_322, _30.xyz);
    _639 += _639;
    float3 _893 = (_30.xyz * (-_639.xxx)) + (-_322);
    _289 = float4(_893.x, _289.y, _893.y, _893.z);
    _322.x = dot(_370, _289.xzw);
    _322.y = dot(_386, _289.xzw);
    _322.z = dot(_396, _289.xzw);
    float3 _913 = _322 / _441;
    _289 = float4(_913.x, _289.y, _913.y, _913.z);
    float3 _919 = (_289.xzw * 0.5f.xxx) + 0.5f.xxx;
    _289 = float4(_919.x, _289.y, _919.y, _919.z);
    float3 _926 = clamp(_289.xzw, 0.0f.xxx, 1.0f.xxx);
    _289 = float4(_926.x, _289.y, _926.y, _926.z);
    float3 _931 = log2(_289.xzw);
    _289 = float4(_931.x, _289.y, _931.y, _931.z);
    float3 _937 = _289.xzw * _460;
    _289 = float4(_937.x, _289.y, _937.y, _937.z);
    float3 _942 = exp2(_289.xzw);
    _289 = float4(_942.x, _289.y, _942.y, _942.z);
    float3 _950 = (_409 * _289.xzw) + _466;
    _289 = float4(_950.x, _289.y, _950.y, _950.z);
    float3 _956 = _289.xzw * _362;
    _289 = float4(_956.x, _289.y, _956.y, _956.z);
    _639 = (-_695) + 1.0f;
    _962 = _639 * _639;
    _962 *= _962;
    _962 = _639 * _962;
    _962 = (_962 * 0.977999985218048095703125f) + 0.02199999988079071044921875f;
    _639 = min(_962, 0.2199999988079071044921875f);
    _639 *= 0.300000011920928955078125f;
    float3 _986 = _639.xxx * _289.xzw;
    _289 = float4(_986.x, _289.y, _986.y, _986.z);
    _154 = (_289.xzw * float3(1.0f, 0.14000000059604644775390625f, 0.119999997317790985107421875f)) + _154;
    _639 = _Bright * 3.0f;
    _154 *= _639.xxx;
    _154 = min(_154, 4.0f.xxx);
    _154 = (_331 * _646) + _154;
    _639 = dot(-_30.xyz, _556);
    _639 = (_639 * 0.5f) + 0.20000000298023223876953125f;
    _639 = clamp(_639, 0.0f, 1.0f);
    _30.x = dot(-_30.xyz, _588);
    _30.x = (_30.x * 0.5f) + 0.20000000298023223876953125f;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    float3 _1043 = _30.xxx * _LightColor0.xyz;
    _30 = float4(_1043.x, _1043.y, _1043.z, _30.w);
    float3 _1053 = (_470.xyz * _639.xxx) + _30.xyz;
    _30 = float4(_1053.x, _1053.y, _1053.z, _30.w);
    float3 _1061 = _30.xyz * _Bright.xxx;
    _30 = float4(_1061.x, _1061.y, _1061.z, _30.w);
    float3 _1066 = _331 * _331;
    _289 = float4(_1066.x, _289.y, _1066.y, _1066.z);
    float3 _1073 = _30.xyz * _289.xzw;
    _30 = float4(_1073.x, _1073.y, _1073.z, _30.w);
    _154 = (_30.xyz * 0.3499999940395355224609375f.xxx) + _154;
    _30.x = _695 * _695;
    _30.x = (_30.x * _726.y) + 1.0f;
    _1093 = max(_425, 0.119999997317790985107421875f.xxx);
    float3 _1110 = _1093 * float3(float3(_EyeGlint, _EyeGlint, _EyeGlint));
    _30 = float4(_30.x, _1110.x, _1110.y, _1110.z);
    _30.x *= _30.x;
    _30.x = (_30.x * 3.1415927410125732421875f) + 1.0000000116860974230803549289703e-07f;
    _30.x = _718.y / _30.x;
    _30 *= float4(0.02199999988079071044921875f, 3.0f, 3.0f, 3.0f);
    _30.x = min(_30.x, 6.0f);
    _154 = (_30.yzw * _30.xxx) + _154;
    _30.w = _9.x * 0.939999997615814208984375f;
    _9.x = vs_TEXCOORD6;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _154 += (-unity_FogColor.xyz);
    float3 _1170 = (_9.xxx * _154) + unity_FogColor.xyz;
    _30 = float4(_1170.x, _1170.y, _1170.z, _30.w);
    _1174 = _30;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    _287 = stage_input.io_TEXCOORD7;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD5;
    vs_TEXCOORD5 = stage_input.io_TEXCOORD6;
    vs_TEXCOORD6 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1174 = _1174;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
