// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/DeathGrey"
{
    Properties
    {
        _Amount ("Amount", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay" "RenderType" = "Transparent" }
        GrabPass { "_GrahamDeathGrab" }
        Pass
        {
            Blend Off
            ColorMask RGBA
            ZTest Always
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            // shipped 0.1: <no keywords>
            // shipped 0.1: STEREO_MULTIVIEW_ON
            #if defined(STEREO_MULTIVIEW_ON)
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
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
#ifndef SPIRV_CROSS_CONSTANT_ID_1
#define SPIRV_CROSS_CONSTANT_ID_1 0
#endif
static const int _83 = SPIRV_CROSS_CONSTANT_ID_1;

cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
};


static float4 gl_Position;
static float4 _11;
static float4 vs_TEXCOORD0;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
};

static float4 _9;
static float4 _48;
static float2 _90;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    _48 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _48 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _48;
    _48 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _48;
    _9 = (transpose(unity_MatrixVP)[3] * _9.wwww) + _48;
    float2 _80 = _9.xy * 0.5f.xx;
    _48 = float4(_80.x, _80.y, _48.z, _48.w);
    switch (_83)
    {
        case 1:
        {
            _90.y = -_48.y;
            _90.x = _48.x;
            _48 = float4(_90.yx.x, _90.yx.y, _48.z, _48.w);
            break;
        }
        case 2:
        {
            float2 _108 = -_48.xy;
            _48 = float4(_108.x, _108.y, _48.z, _48.w);
            break;
        }
        case 3:
        {
            _90.y = _48.y;
            _90.x = -_48.x;
            _48 = float4(_90.yx.x, _90.yx.y, _48.z, _48.w);
            break;
        }
        default:
        {
            break;
        }
    }
    _48.y = -_48.y;
    float2 _137 = (_9.ww * 0.5f.xx) + _48.xy;
    vs_TEXCOORD0 = float4(_137.x, _137.y, vs_TEXCOORD0.z, vs_TEXCOORD0.w);
    gl_Position = _9;
    vs_TEXCOORD0 = float4(vs_TEXCOORD0.x, vs_TEXCOORD0.y, _9.zw.x, _9.zw.y);
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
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
static const int _113 = SPIRV_CROSS_CONSTANT_ID_1;

cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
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
    float3 _UnityStereoGlobals_m1024[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _21;
static float4 vs_TEXCOORD0;
static uint _181;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
};

static int _8;
static float4 _19;
static float4 _54;
static float4 _95;
static float2 _120;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _19 += transpose(unity_ObjectToWorld)[3];
    _54 = _19.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _54 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _19.xxxx) + _54;
    _54 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _19.zzzz) + _54;
    _95 = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _19.wwww) + _54;
    float2 _110 = _95.xy * 0.5f.xx;
    _19 = float4(_110.x, _110.y, _19.z, _19.w);
    switch (_113)
    {
        case 1:
        {
            _120.y = -_19.y;
            _120.x = _19.x;
            _19 = float4(_120.yx.x, _120.yx.y, _19.z, _19.w);
            break;
        }
        case 2:
        {
            float2 _138 = -_19.xy;
            _19 = float4(_138.x, _138.y, _19.z, _19.w);
            break;
        }
        case 3:
        {
            _120.y = _19.y;
            _120.x = -_19.x;
            _19 = float4(_120.yx.x, _120.yx.y, _19.z, _19.w);
            break;
        }
        default:
        {
            break;
        }
    }
    _19.y = -_19.y;
    float2 _167 = (_95.ww * 0.5f.xx) + _19.xy;
    vs_TEXCOORD0 = float4(_167.x, _167.y, vs_TEXCOORD0.z, vs_TEXCOORD0.w);
    gl_Position = _95;
    vs_TEXCOORD0 = float4(vs_TEXCOORD0.x, vs_TEXCOORD0.y, _95.zw.x, _95.zw.y);
    _181 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _181;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float _Amount;

Texture2D<float4> _GrahamDeathGrab;
SamplerState sampler_GrahamDeathGrab;

static float4 vs_TEXCOORD0;
static float4 _86;

struct SPIRV_Cross_Output
{
    float4 _86 : SV_Target0;
};

static float3 _9;
static float3 _30;
static float _52;
static float _58;

void frag_inner()
{
    float2 _18 = vs_TEXCOORD0.xy / vs_TEXCOORD0.ww;
    _9 = float3(_18.x, _18.y, _9.z);
    _9 = _GrahamDeathGrab.Sample(sampler_GrahamDeathGrab, _9.xy).xyz;
    _30.x = dot(_9, float3(0.36000001430511474609375f, 0.519999980926513671875f, 0.119999997317790985107421875f));
    _30.x *= 1.25f;
    _30.x = clamp(_30.x, 0.0f, 1.0f);
    _52 = _30.x * _30.x;
    _58 = ((-_30.x) * 2.0f) + 3.0f;
    _52 = (_52 * _58) + (-_30.x);
    _30.x = (_52 * 0.75f) + _30.x;
    _30 = (-_9) + _30.xxx;
    float3 _99 = (_Amount.xxx * _30) + _9;
    _86 = float4(_99.x, _99.y, _99.z, _86.w);
    _86.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._86 = _86;
    return stage_output;
}
#elif PORT_FS == 1
float _Amount;

Texture2DArray<float4> _GrahamDeathGrab;
SamplerState sampler_GrahamDeathGrab;

static float4 vs_TEXCOORD0;
static uint _23;
static float4 _92;

struct SPIRV_Cross_Output
{
    float4 _92 : SV_Target0;
};

static float3 _9;
static float3 _29;
static float3 _38;
static float _58;
static float _64;

void frag_inner()
{
    float2 _18 = vs_TEXCOORD0.xy / vs_TEXCOORD0.ww;
    _9 = float3(_18.x, _18.y, _9.z);
    _9.z = float(_23);
    _29 = _GrahamDeathGrab.Sample(sampler_GrahamDeathGrab, _9).xyz;
    _38.x = dot(_29, float3(0.36000001430511474609375f, 0.519999980926513671875f, 0.119999997317790985107421875f));
    _38.x *= 1.25f;
    _38.x = clamp(_38.x, 0.0f, 1.0f);
    _58 = _38.x * _38.x;
    _64 = ((-_38.x) * 2.0f) + 3.0f;
    _58 = (_58 * _64) + (-_38.x);
    _38.x = (_58 * 0.75f) + _38.x;
    _38 = (-_29) + _38.xxx;
    float3 _105 = (_Amount.xxx * _38) + _29;
    _92 = float4(_105.x, _105.y, _105.z, _92.w);
    _92.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    _23 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._92 = _92;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
