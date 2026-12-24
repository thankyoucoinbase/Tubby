// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/ScreenFade"
{
    Properties
    {
        _Color ("Colour", Color) = (0, 0, 0, 1)
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay+500" "RenderType" = "Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest Always
            ZWrite Off
            Cull Off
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
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4x4 unity_MatrixVP;
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _26 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _26 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _26;
    _26 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _26;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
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
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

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
static float4 _28;
static uint _139;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static int _75;
static float4 _81;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = int(gl_ViewID) << 2;
    _81 = _68.yyyy * transpose(unity_StereoMatrixVP[uint(_75 + 1) / 4u])[uint(_75 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_75) / 4u])[uint(_75) % 4u] * _68.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_75 + 2) / 4u])[uint(_75 + 2) % 4u] * _68.zzzz) + _81;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_75 + 3) / 4u])[uint(_75 + 3) % 4u] * _68.wwww) + _81;
    _139 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _139;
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
