// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Gore Lining"
{
    Properties
    {
        _Color ("Colour", Color) = (0.20000000298023224, 0.009999999776482582, 0.014999999664723873, 1)
    }
    SubShader
    {
        Tags { "QUEUE" = "Geometry+1" "RenderType" = "Opaque" }
        Pass
        {
            Tags { "LIGHTMODE" = "FORWARDBASE" }
            Blend Off
            ColorMask RGBA
            ZTest LEqual
            ZWrite On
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
    float3 io_TEXCOORD0 : TEXCOORD0;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_SHBr;
    float4 unity_SHBg;
    float4 unity_SHBb;
    float4 unity_SHC;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float4 _LightColor0;
    float4 _Color;
};


static float4 gl_Position;
static float4 _11;
static float3 _87;
static float3 _240;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _87 : NORMAL;
};

static float4 _9;
static float4 _50;
static float _110;
static float3 _124;
static float4 _141;
static float3 _151;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    _50 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _50 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _50;
    _50 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _50;
    gl_Position = (transpose(unity_MatrixVP)[3] * _9.wwww) + _50;
    _9.x = dot(_87, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_87, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_87, transpose(unity_WorldToObject)[2].xyz);
    _110 = dot(_9.xyz, _9.xyz);
    _110 = rsqrt(_110);
    _9 = _110.xxxx * _9.xyzz;
    _124.x = _9.y * _9.y;
    _124.x = (_9.x * _9.x) + (-_124.x);
    _141 = _9.ywzx * _9;
    float3 _148 = -_9.xyw;
    _9 = float4(_148.x, _148.y, _148.z, _9.w);
    _151.x = dot(unity_SHBr, _141);
    _151.y = dot(unity_SHBg, _141);
    _151.z = dot(unity_SHBb, _141);
    _124 = (unity_SHC.xyz * _124.xxx) + _151;
    _9.w = 1.0f;
    _151.x = dot(unity_SHAr, _9);
    _151.y = dot(unity_SHAg, _9);
    _151.z = dot(unity_SHAb, _9);
    _9.x = dot(_9.xyz, _WorldSpaceLightPos0.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _124 += _151;
    float3 _220 = (_LightColor0.xyz * _9.xxx) + _124;
    _9 = float4(_220.x, _220.y, _220.z, _9.w);
    float3 _227 = max(_9.xyz, 0.07999999821186065673828125f.xxx);
    _9 = float4(_227.x, _227.y, _227.z, _9.w);
    float3 _236 = _9.xyz * _Color.xyz;
    _9 = float4(_236.x, _236.y, _236.z, _9.w);
    _240 = _9.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _87 = stage_input._87;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _240;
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
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_SHBr;
    float4 unity_SHBg;
    float4 unity_SHBb;
    float4 unity_SHC;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 _LightColor0;
    float4 _Color;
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
static float3 _114;
static float3 _266;
static uint _270;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _114 : NORMAL;
};

static float4 _9;
static int _50;
static float4 _56;
static float _136;
static float3 _150;
static float4 _167;
static float3 _177;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    _50 = int(gl_ViewID) << 2;
    _56 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_50 + 1) / 4u])[uint(_50 + 1) % 4u];
    _56 = (transpose(unity_StereoMatrixVP[uint(_50) / 4u])[uint(_50) % 4u] * _9.xxxx) + _56;
    _56 = (transpose(unity_StereoMatrixVP[uint(_50 + 2) / 4u])[uint(_50 + 2) % 4u] * _9.zzzz) + _56;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_50 + 3) / 4u])[uint(_50 + 3) % 4u] * _9.wwww) + _56;
    _9.x = dot(_114, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_114, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_114, transpose(unity_WorldToObject)[2].xyz);
    _136 = dot(_9.xyz, _9.xyz);
    _136 = rsqrt(_136);
    _9 = _136.xxxx * _9.xyzz;
    _150.x = _9.y * _9.y;
    _150.x = (_9.x * _9.x) + (-_150.x);
    _167 = _9.ywzx * _9;
    float3 _174 = -_9.xyw;
    _9 = float4(_174.x, _174.y, _174.z, _9.w);
    _177.x = dot(unity_SHBr, _167);
    _177.y = dot(unity_SHBg, _167);
    _177.z = dot(unity_SHBb, _167);
    _150 = (unity_SHC.xyz * _150.xxx) + _177;
    _9.w = 1.0f;
    _177.x = dot(unity_SHAr, _9);
    _177.y = dot(unity_SHAg, _9);
    _177.z = dot(unity_SHAb, _9);
    _9.x = dot(_9.xyz, _WorldSpaceLightPos0.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _150 += _177;
    float3 _246 = (_LightColor0.xyz * _9.xxx) + _150;
    _9 = float4(_246.x, _246.y, _246.z, _9.w);
    float3 _253 = max(_9.xyz, 0.07999999821186065673828125f.xxx);
    _9 = float4(_253.x, _253.y, _253.z, _9.w);
    float3 _262 = _9.xyz * _Color.xyz;
    _9 = float4(_262.x, _262.y, _262.z, _9.w);
    _266 = _9.xyz;
    _270 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _114 = stage_input._114;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _266;
    stage_output.io_TEXCOORD1 = _270;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
static float4 _9;
static float3 _12;

struct SPIRV_Cross_Output
{
    float4 _9 : SV_Target0;
};

void frag_inner()
{
    _9 = float4(_12.x, _12.y, _12.z, _9.w);
    _9.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    _12 = stage_input.io_TEXCOORD0;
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
