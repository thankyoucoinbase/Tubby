// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/SandboxGhost"
{
    Properties
    {
        _Color ("Colour", Color) = (1, 1, 1, 0.3499999940395355)
        _Rim ("Edge Glow", Range(0, 4)) = 1.600000023841858
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+10" "RenderType" = "Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull Back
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
    float io_TEXCOORD0 : TEXCOORD0;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float io_TEXCOORD0 : TEXCOORD0;
};
#elif PORT_IO == 1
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
    float3 _WorldSpaceCameraPos;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float _Rim;
};


static float4 gl_Position;
static float4 _11;
static float3 _122;
static float vs_TEXCOORD0;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _122 : NORMAL;
};

static float4 _9;
static float4 _45;
static float4 _71;
static float _106;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _59 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_59.x, _59.y, _59.z, _9.w);
    float3 _68 = (-_9.xyz) + _WorldSpaceCameraPos;
    _9 = float4(_68.x, _68.y, _68.z, _9.w);
    _71 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _71 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _71;
    _71 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _71;
    gl_Position = (transpose(unity_MatrixVP)[3] * _45.wwww) + _71;
    _106 = dot(_9.xyz, _9.xyz);
    _106 = rsqrt(_106);
    float3 _118 = _106.xxx * _9.xyz;
    _9 = float4(_118.x, _118.y, _118.z, _9.w);
    _45.x = dot(_122, transpose(unity_WorldToObject)[0].xyz);
    _45.y = dot(_122, transpose(unity_WorldToObject)[1].xyz);
    _45.z = dot(_122, transpose(unity_WorldToObject)[2].xyz);
    _106 = dot(_45.xyz, _45.xyz);
    _106 = rsqrt(_106);
    float3 _154 = _106.xxx * _45.xyz;
    _45 = float4(_154.x, _154.y, _154.z, _45.w);
    _9.x = dot(_45.xyz, _9.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _9.x;
    _9.x *= _Rim;
    vs_TEXCOORD0 = _9.x;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _122 = stage_input._122;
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
    float4x4 unity_WorldToObject;
    float _Rim;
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


static float4 gl_Position;
static float4 _11;
static float3 _156;
static float vs_TEXCOORD0;
static uint _225;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _156 : NORMAL;
};

static float4 _9;
static float4 _43;
static int _62;
static float4 _68;
static uint _125;
static float _140;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _43 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _58 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_58.x, _58.y, _58.z, _9.w);
    _62 = int(gl_ViewID) << 2;
    _68 = _43.yyyy * transpose(unity_StereoMatrixVP[uint(_62 + 1) / 4u])[uint(_62 + 1) % 4u];
    _68 = (transpose(unity_StereoMatrixVP[uint(_62) / 4u])[uint(_62) % 4u] * _43.xxxx) + _68;
    _68 = (transpose(unity_StereoMatrixVP[uint(_62 + 2) / 4u])[uint(_62 + 2) % 4u] * _43.zzzz) + _68;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_62 + 3) / 4u])[uint(_62 + 3) % 4u] * _43.wwww) + _68;
    _125 = gl_ViewID;
    float3 _136 = (-_9.xyz) + unity_StereoWorldSpaceCameraPos[int(_125)];
    _9 = float4(_136.x, _136.y, _136.z, _9.w);
    _140 = dot(_9.xyz, _9.xyz);
    _140 = rsqrt(_140);
    float3 _152 = _140.xxx * _9.xyz;
    _9 = float4(_152.x, _152.y, _152.z, _9.w);
    _43.x = dot(_156, transpose(unity_WorldToObject)[0].xyz);
    _43.y = dot(_156, transpose(unity_WorldToObject)[1].xyz);
    _43.z = dot(_156, transpose(unity_WorldToObject)[2].xyz);
    _140 = dot(_43.xyz, _43.xyz);
    _140 = rsqrt(_140);
    float3 _187 = _140.xxx * _43.xyz;
    _43 = float4(_187.x, _187.y, _187.z, _43.w);
    _9.x = dot(_43.xyz, _9.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _9.x;
    _9.x *= _Rim;
    vs_TEXCOORD0 = _9.x;
    _225 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _156 = stage_input._156;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _225;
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
    float3 _WorldSpaceCameraPos;
    float4x4 unity_MatrixVP;
    float _Rim;
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float3 _133;
static float vs_TEXCOORD0;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _133 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float3 _77;
static float3 _161;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _77 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _77 = (-_77) + _WorldSpaceCameraPos;
    _26 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _26 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _26;
    _26 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _26;
    _26.x = dot(_133, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_133, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_133, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _161.x = dot(_26.xyz, _26.xyz);
    _161.x = rsqrt(_161.x);
    float3 _176 = _161.xxx * _26.xyz;
    _26 = float4(_176.x, _176.y, _176.z, _26.w);
    _161.x = dot(_77, _77);
    _161.x = rsqrt(_161.x);
    _161 = _161.xxx * _77;
    _161.x = dot(_26.xyz, _161);
    _161.x = clamp(_161.x, 0.0f, 1.0f);
    _161.x = (-_161.x) + 1.0f;
    _161.x *= _161.x;
    _161.x *= _Rim;
    vs_TEXCOORD0 = _161.x;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _133 = stage_input._133;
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
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

cbuffer PortVertexGlobals
{
    float _Rim;
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float3 _152;
static float vs_TEXCOORD0;
static uint _255;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _152 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float3 _77;
static int _89;
static float4 _95;
static float3 _179;
static uint _198;
static float _208;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _77 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _89 = int(gl_ViewID) << 2;
    _95 = _68.yyyy * transpose(unity_StereoMatrixVP[uint(_89 + 1) / 4u])[uint(_89 + 1) % 4u];
    _95 = (transpose(unity_StereoMatrixVP[uint(_89) / 4u])[uint(_89) % 4u] * _68.xxxx) + _95;
    _95 = (transpose(unity_StereoMatrixVP[uint(_89 + 2) / 4u])[uint(_89 + 2) % 4u] * _68.zzzz) + _95;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_89 + 3) / 4u])[uint(_89 + 3) % 4u] * _68.wwww) + _95;
    _26.x = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_152, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _179.x = dot(_26.xyz, _26.xyz);
    _179.x = rsqrt(_179.x);
    float3 _194 = _179.xxx * _26.xyz;
    _26 = float4(_194.x, _194.y, _194.z, _26.w);
    _198 = gl_ViewID;
    _179 = (-_77) + unity_StereoWorldSpaceCameraPos[int(_198)];
    _208 = dot(_179, _179);
    _208 = rsqrt(_208);
    _179 = _208.xxx * _179;
    _179.x = dot(_26.xyz, _179);
    _179.x = clamp(_179.x, 0.0f, 1.0f);
    _179.x = (-_179.x) + 1.0f;
    _179.x *= _179.x;
    _179.x *= _Rim;
    vs_TEXCOORD0 = _179.x;
    _255 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _152 = stage_input._152;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _255;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Color;


static float4 _9;
static float vs_TEXCOORD0;

struct SPIRV_Cross_Output
{
    float4 _9 : SV_Target0;
};

void frag_inner()
{
    _9.w = (vs_TEXCOORD0 * 0.5f) + _Color.w;
    _9.w = clamp(_9.w, 0.0f, 1.0f);
    _9 = float4(_Color.xyz.x, _Color.xyz.y, _Color.xyz.z, _9.w);
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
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
