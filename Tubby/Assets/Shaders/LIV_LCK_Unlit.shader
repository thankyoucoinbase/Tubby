// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "LIV/LCK/Unlit"
{
    Properties
    {
        _Color ("Main Color", Color) = (1, 1, 1, 1)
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
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            #pragma multi_compile _ FOG_EXP2
            // shipped 0.0: <no keywords>
            // shipped 0.0: FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2
            #if defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2)
            #define PORT_VS 3
            #define PORT_FS 1
            #define PORT_IO 3
            #elif defined(FOG_EXP2)
            #define PORT_VS 2
            #define PORT_FS 1
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON)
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
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    nointerpolation uint io_TEXCOORD0 : TEXCOORD0;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    nointerpolation uint io_TEXCOORD0 : TEXCOORD0;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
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
static float4 _11;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
};

static float4 _9;
static float4 _48;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    _48 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _48 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _48;
    _48 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _48;
    gl_Position = (transpose(unity_MatrixVP)[3] * _9.wwww) + _48;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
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
static float4 _11;
static uint _112;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
};

static float4 _9;
static int _48;
static float4 _54;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    _48 = int(gl_ViewID) << 2;
    _54 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_48 + 1) / 4u])[uint(_48 + 1) % 4u];
    _54 = (transpose(unity_StereoMatrixVP[uint(_48) / 4u])[uint(_48) % 4u] * _9.xxxx) + _54;
    _54 = (transpose(unity_StereoMatrixVP[uint(_48 + 2) / 4u])[uint(_48 + 2) % 4u] * _9.zzzz) + _54;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_48 + 3) / 4u])[uint(_48 + 3) % 4u] * _9.wwww) + _54;
    _112 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _112;
    return stage_output;
}
#elif PORT_VS == 2
cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
};


static float4 gl_Position;
static float4 _11;
static float vs_TEXCOORD0;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
};

static float4 _9;
static float4 _48;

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
    gl_Position = _9;
    _9.x = _9.z / _ProjectionParams.y;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD0 = exp2(_9.x);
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
#elif PORT_VS == 3
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4 unity_FogParams;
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
static float4 _11;
static float vs_TEXCOORD0;
static uint _157;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
};

static float4 _9;
static int _48;
static float4 _54;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    _48 = int(gl_ViewID) << 2;
    _54 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_48 + 1) / 4u])[uint(_48 + 1) % 4u];
    _54 = (transpose(unity_StereoMatrixVP[uint(_48) / 4u])[uint(_48) % 4u] * _9.xxxx) + _54;
    _54 = (transpose(unity_StereoMatrixVP[uint(_48 + 2) / 4u])[uint(_48 + 2) % 4u] * _9.zzzz) + _54;
    _9 = (transpose(unity_StereoMatrixVP[uint(_48 + 3) / 4u])[uint(_48 + 3) % 4u] * _9.wwww) + _54;
    gl_Position = _9;
    _9.x = _9.z / _ProjectionParams.y;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD0 = exp2(_9.x);
    _157 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _157;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Color;


static float4 _9;

struct SPIRV_Cross_Output
{
    float4 _9 : SV_Target0;
};

void frag_inner()
{
    _9 = float4(_Color.xyz.x, _Color.xyz.y, _Color.xyz.z, _9.w);
    _9.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._9 = _9;
    return stage_output;
}
#elif PORT_FS == 1
float4 unity_FogColor;
float4 _Color;


static float vs_TEXCOORD0;
static float4 _49;

struct SPIRV_Cross_Output
{
    float4 _49 : SV_Target0;
};

static float3 _9;
static float3 _23;

void frag_inner()
{
    _9.x = vs_TEXCOORD0;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _23 = (-unity_FogColor.xyz) + _Color.xyz;
    _9 = (_9.xxx * _23) + unity_FogColor.xyz;
    _49 = float4(_9.x, _9.y, _9.z, _49.w);
    _49.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._49 = _49;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
