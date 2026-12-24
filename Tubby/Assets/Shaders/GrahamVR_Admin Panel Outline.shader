// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Admin Panel Outline"
{
    Properties
    {
        _Color ("Color", Color) = (0.699999988079071, 0.5, 1, 0.8999999761581421)
        _Width ("Width (meters)", Range(0, 0.05000000074505806)) = 0.012000000104308128
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 8
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+50" "RenderType" = "Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest [_ZTest]
            ZWrite Off
            Cull Front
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
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float _Width;
};


static float4 gl_Position;
static float3 _12;
static float4 _65;

struct SPIRV_Cross_Input
{
    float4 _65 : POSITION;
    float3 _12 : NORMAL;
};

static float4 _9;
static float _48;
static float4 _63;

void vert_inner()
{
    _9.x = dot(_12, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_12, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_12, transpose(unity_WorldToObject)[2].xyz);
    _48 = dot(_9.xyz, _9.xyz);
    _48 = rsqrt(_48);
    float3 _60 = _48.xxx * _9.xyz;
    _9 = float4(_60.x, _60.y, _60.z, _9.w);
    float3 _71 = _65.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _63 = float4(_71.x, _71.y, _71.z, _63.w);
    float3 _82 = (transpose(unity_ObjectToWorld)[0].xyz * _65.xxx) + _63.xyz;
    _63 = float4(_82.x, _82.y, _82.z, _63.w);
    float3 _93 = (transpose(unity_ObjectToWorld)[2].xyz * _65.zzz) + _63.xyz;
    _63 = float4(_93.x, _93.y, _93.z, _63.w);
    float3 _105 = (transpose(unity_ObjectToWorld)[3].xyz * _65.www) + _63.xyz;
    _63 = float4(_105.x, _105.y, _105.z, _63.w);
    float3 _117 = (_9.xyz * _Width.xxx) + _63.xyz;
    _9 = float4(_117.x, _117.y, _117.z, _9.w);
    _63 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _63 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _63;
    _9 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _63;
    gl_Position = _9 + transpose(unity_MatrixVP)[3];
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _65 = stage_input._65;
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
    float4x4 unity_WorldToObject;
    float _Width;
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
static float3 _11;
static float4 _60;
static uint _170;

struct SPIRV_Cross_Input
{
    float4 _60 : POSITION;
    float3 _11 : NORMAL;
};

static float3 _9;
static float _47;
static float4 _58;
static int _113;

void vert_inner()
{
    _9.x = dot(_11, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_11, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_11, transpose(unity_WorldToObject)[2].xyz);
    _47 = dot(_9, _9);
    _47 = rsqrt(_47);
    _9 = _47.xxx * _9;
    float3 _66 = _60.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _58 = float4(_66.x, _66.y, _66.z, _58.w);
    float3 _77 = (transpose(unity_ObjectToWorld)[0].xyz * _60.xxx) + _58.xyz;
    _58 = float4(_77.x, _77.y, _77.z, _58.w);
    float3 _88 = (transpose(unity_ObjectToWorld)[2].xyz * _60.zzz) + _58.xyz;
    _58 = float4(_88.x, _88.y, _88.z, _58.w);
    float3 _100 = (transpose(unity_ObjectToWorld)[3].xyz * _60.www) + _58.xyz;
    _58 = float4(_100.x, _100.y, _100.z, _58.w);
    _9 = (_9 * _Width.xxx) + _58.xyz;
    _113 = int(gl_ViewID) << 2;
    _58 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_113 + 1) / 4u])[uint(_113 + 1) % 4u];
    _58 = (transpose(unity_StereoMatrixVP[uint(_113) / 4u])[uint(_113) % 4u] * _9.xxxx) + _58;
    _58 = (transpose(unity_StereoMatrixVP[uint(_113 + 2) / 4u])[uint(_113 + 2) % 4u] * _9.zzzz) + _58;
    gl_Position = _58 + transpose(unity_StereoMatrixVP[uint(_113 + 3) / 4u])[uint(_113 + 3) % 4u];
    _170 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _60 = stage_input._60;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _170;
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
    _9 = _Color;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._9 = _9;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
