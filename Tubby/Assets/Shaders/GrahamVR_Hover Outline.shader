// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Hover Outline"
{
    Properties
    {
        _Color ("Colour", Color) = (0.16500000655651093, 0.8399999737739563, 0.9200000166893005, 1)
        _Width ("Width (m)", Range(0, 0.05000000074505806)) = 0.00800000037997961
        _Pulse ("Pulse", Range(0, 1)) = 0.3499999940395355
    }
    SubShader
    {
        Tags { "QUEUE" = "Geometry+10" "RenderType" = "Opaque" }
        Pass
        {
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
            #pragma multi_compile_instancing
            // shipped 0.0: <no keywords>
            // shipped 0.0: INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON
            #if defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON)
            #define PORT_VS 3
            #define PORT_FS 0
            #define PORT_IO 1
            #elif defined(INSTANCING_ON)
            #define PORT_VS 2
            #define PORT_FS 0
            #define PORT_IO 0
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
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4 _Time;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float _Width;
    float _Pulse;
};


static float4 gl_Position;
static float3 _12;
static float4 _89;

struct SPIRV_Cross_Input
{
    float4 _89 : POSITION;
    float3 _12 : NORMAL;
};

static float4 _9;
static float _48;
static float4 _70;

void vert_inner()
{
    _9.x = dot(_12, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_12, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_12, transpose(unity_WorldToObject)[2].xyz);
    _48 = dot(_9.xyz, _9.xyz);
    _48 = rsqrt(_48);
    float3 _60 = _48.xxx * _9.xyz;
    _9 = float4(_60.x, _60.y, _60.z, _9.w);
    _48 = _Time.y * 5.0f;
    _48 = sin(_48);
    _70.x = _Pulse * 0.5f;
    _48 = (_70.x * _48) + 1.0f;
    _48 *= _Width;
    float3 _95 = _89.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _70 = float4(_95.x, _95.y, _95.z, _70.w);
    float3 _106 = (transpose(unity_ObjectToWorld)[0].xyz * _89.xxx) + _70.xyz;
    _70 = float4(_106.x, _106.y, _106.z, _70.w);
    float3 _117 = (transpose(unity_ObjectToWorld)[2].xyz * _89.zzz) + _70.xyz;
    _70 = float4(_117.x, _117.y, _117.z, _70.w);
    float3 _129 = (transpose(unity_ObjectToWorld)[3].xyz * _89.www) + _70.xyz;
    _70 = float4(_129.x, _129.y, _129.z, _70.w);
    float3 _139 = (_9.xyz * _48.xxx) + _70.xyz;
    _9 = float4(_139.x, _139.y, _139.z, _9.w);
    _70 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _70 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _70;
    _9 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _70;
    gl_Position = _9 + transpose(unity_MatrixVP)[3];
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _89 = stage_input._89;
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
    float4 _Time;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float _Width;
    float _Pulse;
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
static float4 _84;
static uint _191;

struct SPIRV_Cross_Input
{
    float4 _84 : POSITION;
    float3 _11 : NORMAL;
};

static float3 _9;
static float _47;
static float4 _65;
static int _134;

void vert_inner()
{
    _9.x = dot(_11, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_11, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_11, transpose(unity_WorldToObject)[2].xyz);
    _47 = dot(_9, _9);
    _47 = rsqrt(_47);
    _9 = _47.xxx * _9;
    _47 = _Time.y * 5.0f;
    _47 = sin(_47);
    _65.x = _Pulse * 0.5f;
    _47 = (_65.x * _47) + 1.0f;
    _47 *= _Width;
    float3 _90 = _84.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _65 = float4(_90.x, _90.y, _90.z, _65.w);
    float3 _101 = (transpose(unity_ObjectToWorld)[0].xyz * _84.xxx) + _65.xyz;
    _65 = float4(_101.x, _101.y, _101.z, _65.w);
    float3 _112 = (transpose(unity_ObjectToWorld)[2].xyz * _84.zzz) + _65.xyz;
    _65 = float4(_112.x, _112.y, _112.z, _65.w);
    float3 _123 = (transpose(unity_ObjectToWorld)[3].xyz * _84.www) + _65.xyz;
    _65 = float4(_123.x, _123.y, _123.z, _65.w);
    _9 = (_9 * _47.xxx) + _65.xyz;
    _134 = int(gl_ViewID) << 2;
    _65 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_134 + 1) / 4u])[uint(_134 + 1) % 4u];
    _65 = (transpose(unity_StereoMatrixVP[uint(_134) / 4u])[uint(_134) % 4u] * _9.xxxx) + _65;
    _65 = (transpose(unity_StereoMatrixVP[uint(_134 + 2) / 4u])[uint(_134 + 2) % 4u] * _9.zzzz) + _65;
    gl_Position = _65 + transpose(unity_StereoMatrixVP[uint(_134 + 3) / 4u])[uint(_134 + 3) % 4u];
    _191 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _84 = stage_input._84;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _191;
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
static const int _76 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer PortVertexGlobals
{
    float4 _Time;
    float4x4 unity_MatrixVP;
    float _Width;
    float _Pulse;
};

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float3 _71;
static float4 _125;

struct SPIRV_Cross_Input
{
    float4 _125 : POSITION;
    float3 _71 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static float4 _9;
static float3 _33;
static int _56;
static float4 _69;
static float _108;
static float3 _123;

void vert_inner()
{
    _9.x = _Time.y * 5.0f;
    _9.x = sin(_9.x);
    _33.x = _Pulse * 0.5f;
    _9.x = (_33.x * _9.x) + 1.0f;
    _9.x *= _Width;
    _56 = gl_InstanceIndex + unity_BaseInstanceID;
    _56 = _56 << 3;
    _69.x = dot(_71, transpose(unity_Builtins0Array[_56 / 8].unity_WorldToObjectArray)[0].xyz);
    _69.y = dot(_71, transpose(unity_Builtins0Array[_56 / 8].unity_WorldToObjectArray)[1].xyz);
    _69.z = dot(_71, transpose(unity_Builtins0Array[_56 / 8].unity_WorldToObjectArray)[2].xyz);
    _108 = dot(_69.xyz, _69.xyz);
    _108 = rsqrt(_108);
    float3 _120 = _108.xxx * _69.xyz;
    _69 = float4(_120.x, _120.y, _120.z, _69.w);
    _123 = _125.yyy * transpose(unity_Builtins0Array[_56 / 8].unity_ObjectToWorldArray)[1].xyz;
    _123 = (transpose(unity_Builtins0Array[_56 / 8].unity_ObjectToWorldArray)[0].xyz * _125.xxx) + _123;
    _123 = (transpose(unity_Builtins0Array[_56 / 8].unity_ObjectToWorldArray)[2].xyz * _125.zzz) + _123;
    _33 = (transpose(unity_Builtins0Array[_56 / 8].unity_ObjectToWorldArray)[3].xyz * _125.www) + _123;
    float3 _170 = (_69.xyz * _9.xxx) + _33;
    _9 = float4(_170.x, _170.y, _170.z, _9.w);
    _69 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _69 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _69;
    _9 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _69;
    gl_Position = _9 + transpose(unity_MatrixVP)[3];
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _71 = stage_input._71;
    _125 = stage_input._125;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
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
static const int _76 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer PortVertexGlobals
{
    float4 _Time;
    float _Width;
    float _Pulse;
};

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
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
    float3 _UnityStereoGlobals_m1024[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float3 _70;
static float4 _124;
static uint _227;

struct SPIRV_Cross_Input
{
    float4 _124 : POSITION;
    float3 _70 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static float3 _9;
static float3 _30;
static int _53;
static float4 _68;
static float _107;
static float3 _122;
static int _170;

void vert_inner()
{
    _9.x = _Time.y * 5.0f;
    _9.x = sin(_9.x);
    _30.x = _Pulse * 0.5f;
    _9.x = (_30.x * _9.x) + 1.0f;
    _9.x *= _Width;
    _53 = gl_InstanceIndex + unity_BaseInstanceID;
    _53 = _53 << 3;
    _68.x = dot(_70, transpose(unity_Builtins0Array[_53 / 8].unity_WorldToObjectArray)[0].xyz);
    _68.y = dot(_70, transpose(unity_Builtins0Array[_53 / 8].unity_WorldToObjectArray)[1].xyz);
    _68.z = dot(_70, transpose(unity_Builtins0Array[_53 / 8].unity_WorldToObjectArray)[2].xyz);
    _107 = dot(_68.xyz, _68.xyz);
    _107 = rsqrt(_107);
    float3 _119 = _107.xxx * _68.xyz;
    _68 = float4(_119.x, _119.y, _119.z, _68.w);
    _122 = _124.yyy * transpose(unity_Builtins0Array[_53 / 8].unity_ObjectToWorldArray)[1].xyz;
    _122 = (transpose(unity_Builtins0Array[_53 / 8].unity_ObjectToWorldArray)[0].xyz * _124.xxx) + _122;
    _122 = (transpose(unity_Builtins0Array[_53 / 8].unity_ObjectToWorldArray)[2].xyz * _124.zzz) + _122;
    _30 = (transpose(unity_Builtins0Array[_53 / 8].unity_ObjectToWorldArray)[3].xyz * _124.www) + _122;
    _9 = (_68.xyz * _9.xxx) + _30;
    _170 = int(gl_ViewID) << 2;
    _68 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_170 + 1) / 4u])[uint(_170 + 1) % 4u];
    _68 = (transpose(unity_StereoMatrixVP[uint(_170) / 4u])[uint(_170) % 4u] * _9.xxxx) + _68;
    _68 = (transpose(unity_StereoMatrixVP[uint(_170 + 2) / 4u])[uint(_170 + 2) % 4u] * _9.zzzz) + _68;
    gl_Position = _68 + transpose(unity_StereoMatrixVP[uint(_170 + 3) / 4u])[uint(_170 + 3) % 4u];
    _227 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _70 = stage_input._70;
    _124 = stage_input._124;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _227;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float4 _Color;
float _Pulse;


static float4 _36;

struct SPIRV_Cross_Output
{
    float4 _36 : SV_Target0;
};

static float _8;
static float _24;

void frag_inner()
{
    _8 = _Time.y * 5.0f;
    _8 = sin(_8);
    _24 = _Pulse * 0.4000000059604644775390625f;
    _8 = (_24 * _8) + 1.0f;
    float3 _45 = _8.xxx * _Color.xyz;
    _36 = float4(_45.x, _45.y, _45.z, _36.w);
    _36.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._36 = _36;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
