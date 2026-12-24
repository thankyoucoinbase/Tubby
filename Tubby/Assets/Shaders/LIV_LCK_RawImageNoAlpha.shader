// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "LIV/LCK/RawImageNoAlpha"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 100
        Pass
        {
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
            // shipped 0.0: <no keywords>
            // shipped 0.0: STEREO_MULTIVIEW_ON
            #if defined(STEREO_MULTIVIEW_ON)
            #define PORT_VS 1
            #define PORT_FS 0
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
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
};


static float4 gl_Position;
static float2 vs_TEXCOORD0;
static float2 _11;
static float4 _17;

struct SPIRV_Cross_Input
{
    float4 _17 : POSITION;
    float2 _11 : TEXCOORD0;
};

static float4 _15;
static float4 _54;

void vert_inner()
{
    vs_TEXCOORD0 = _11;
    _15 = _17.yyyy * transpose(unity_ObjectToWorld)[1];
    _15 = (transpose(unity_ObjectToWorld)[0] * _17.xxxx) + _15;
    _15 = (transpose(unity_ObjectToWorld)[2] * _17.zzzz) + _15;
    _15 += transpose(unity_ObjectToWorld)[3];
    _54 = _15.yyyy * transpose(unity_MatrixVP)[1];
    _54 = (transpose(unity_MatrixVP)[0] * _15.xxxx) + _54;
    _54 = (transpose(unity_MatrixVP)[2] * _15.zzzz) + _54;
    gl_Position = (transpose(unity_MatrixVP)[3] * _15.wwww) + _54;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _17 = stage_input._17;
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
static float2 vs_TEXCOORD0;
static float2 _11;
static float4 _17;
static uint _118;

struct SPIRV_Cross_Input
{
    float4 _17 : POSITION;
    float2 _11 : TEXCOORD0;
};

static float4 _15;
static int _54;
static float4 _60;

void vert_inner()
{
    vs_TEXCOORD0 = _11;
    _15 = _17.yyyy * transpose(unity_ObjectToWorld)[1];
    _15 = (transpose(unity_ObjectToWorld)[0] * _17.xxxx) + _15;
    _15 = (transpose(unity_ObjectToWorld)[2] * _17.zzzz) + _15;
    _15 += transpose(unity_ObjectToWorld)[3];
    _54 = int(gl_ViewID) << 2;
    _60 = _15.yyyy * transpose(unity_StereoMatrixVP[uint(_54 + 1) / 4u])[uint(_54 + 1) % 4u];
    _60 = (transpose(unity_StereoMatrixVP[uint(_54) / 4u])[uint(_54) % 4u] * _15.xxxx) + _60;
    _60 = (transpose(unity_StereoMatrixVP[uint(_54 + 2) / 4u])[uint(_54 + 2) % 4u] * _15.zzzz) + _60;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_54 + 3) / 4u])[uint(_54 + 3) % 4u] * _15.wwww) + _60;
    _118 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _17 = stage_input._17;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _118;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

static float2 vs_TEXCOORD0;
static float4 _23;

struct SPIRV_Cross_Output
{
    float4 _23 : SV_Target0;
};

static float3 _9;

void frag_inner()
{
    _9 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0).xyz;
    _23 = float4(_9.x, _9.y, _9.z, _23.w);
    _23.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._23 = _23;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
