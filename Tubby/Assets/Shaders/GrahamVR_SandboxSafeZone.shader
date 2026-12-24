// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/SandboxSafeZone"
{
    Properties
    {
        _TapeA ("Tape Colour A", Color) = (1, 0.8199999928474426, 0.05000000074505806, 1)
        _TapeB ("Tape Colour B", Color) = (0.029999999329447746, 0.029999999329447746, 0.029999999329447746, 1)
        _Tint ("Wall Tint", Color) = (1, 0.8500000238418579, 0.20000000298023224, 0.03500000014901161)
        _Stripe ("Stripe Length (m)", Float) = 1.2000000476837158
        _Speed ("Tape Speed (m/s)", Float) = 0.6000000238418579
        _Band ("Tape Height (m)", Float) = 0.44999998807907104
        _Height ("Wall Height (m)", Float) = 5
        _Near ("Fade In Distance (m)", Float) = 1.5
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            #pragma multi_compile _ FOG_EXP2
            #pragma multi_compile_instancing
            // shipped 0.0: <no keywords>
            // shipped 0.0: FOG_EXP2
            // shipped 0.0: FOG_EXP2 INSTANCING_ON
            // shipped 0.0: INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2 INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON
            #if defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 7
            #define PORT_FS 1
            #define PORT_IO 3
            #elif defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 6
            #define PORT_FS 1
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2)
            #define PORT_VS 5
            #define PORT_FS 1
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON)
            #define PORT_VS 3
            #define PORT_FS 0
            #define PORT_IO 1
            #elif defined(FOG_EXP2)
            #define PORT_VS 4
            #define PORT_FS 1
            #define PORT_IO 2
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
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
};


static float4 gl_Position;
static float4 _11;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _120;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _120 : TEXCOORD0;
};

static float4 _9;
static float4 _44;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _44 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _58 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_58.x, _58.y, _58.z, _9.w);
    float3 _67 = (-_9.xyz) + _WorldSpaceCameraPos;
    _9 = float4(_67.x, _67.y, _67.z, _9.w);
    _9.x = dot(_9.xyz, _9.xyz);
    vs_TEXCOORD1 = sqrt(_9.x);
    _9 = _44.yyyy * transpose(unity_MatrixVP)[1];
    _9 = (transpose(unity_MatrixVP)[0] * _44.xxxx) + _9;
    _9 = (transpose(unity_MatrixVP)[2] * _44.zzzz) + _9;
    gl_Position = (transpose(unity_MatrixVP)[3] * _44.wwww) + _9;
    vs_TEXCOORD0 = _120;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _120 = stage_input._120;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _11;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _155;
static uint _158;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _155 : TEXCOORD0;
};

static float4 _9;
static float4 _42;
static int _61;
static float4 _67;
static uint _124;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _42 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _57 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_57.x, _57.y, _57.z, _9.w);
    _61 = int(gl_ViewID) << 2;
    _67 = _42.yyyy * transpose(unity_StereoMatrixVP[uint(_61 + 1) / 4u])[uint(_61 + 1) % 4u];
    _67 = (transpose(unity_StereoMatrixVP[uint(_61) / 4u])[uint(_61) % 4u] * _42.xxxx) + _67;
    _67 = (transpose(unity_StereoMatrixVP[uint(_61 + 2) / 4u])[uint(_61 + 2) % 4u] * _42.zzzz) + _67;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_61 + 3) / 4u])[uint(_61 + 3) % 4u] * _42.wwww) + _67;
    _124 = gl_ViewID;
    float3 _135 = (-_9.xyz) + unity_StereoWorldSpaceCameraPos[int(_124)];
    _9 = float4(_135.x, _135.y, _135.z, _9.w);
    _9.x = dot(_9.xyz, _9.xyz);
    vs_TEXCOORD1 = sqrt(_9.x);
    vs_TEXCOORD0 = _155;
    _158 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _155 = stage_input._155;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = _158;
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
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _153;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _153 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    float3 _87 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _75 = float4(_87.x, _87.y, _87.z, _75.w);
    float3 _100 = (-_75.xyz) + _WorldSpaceCameraPos;
    _75 = float4(_100.x, _100.y, _100.z, _75.w);
    _75.x = dot(_75.xyz, _75.xyz);
    vs_TEXCOORD1 = sqrt(_75.x);
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    vs_TEXCOORD0 = _153;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _153 = stage_input._153;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _176;
static uint _179;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _176 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float3 _77;
static int _89;
static uint _151;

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
    _26 = _68.yyyy * transpose(unity_StereoMatrixVP[uint(_89 + 1) / 4u])[uint(_89 + 1) % 4u];
    _26 = (transpose(unity_StereoMatrixVP[uint(_89) / 4u])[uint(_89) % 4u] * _68.xxxx) + _26;
    _26 = (transpose(unity_StereoMatrixVP[uint(_89 + 2) / 4u])[uint(_89 + 2) % 4u] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_89 + 3) / 4u])[uint(_89 + 3) % 4u] * _68.wwww) + _26;
    _151 = gl_ViewID;
    _77 = (-_77) + unity_StereoWorldSpaceCameraPos[int(_151)];
    _77.x = dot(_77, _77);
    vs_TEXCOORD1 = sqrt(_77.x);
    vs_TEXCOORD0 = _176;
    _179 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _176 = stage_input._176;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = _179;
    return stage_output;
}
#elif PORT_VS == 4
cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
};


static float4 gl_Position;
static float4 _11;
static float vs_TEXCOORD1;
static float vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _164;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _164 : TEXCOORD0;
};

static float4 _9;
static float4 _44;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _44 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _58 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_58.x, _58.y, _58.z, _9.w);
    float3 _67 = (-_9.xyz) + _WorldSpaceCameraPos;
    _9 = float4(_67.x, _67.y, _67.z, _9.w);
    _9.x = dot(_9.xyz, _9.xyz);
    vs_TEXCOORD1 = sqrt(_9.x);
    _9 = _44.yyyy * transpose(unity_MatrixVP)[1];
    _9 = (transpose(unity_MatrixVP)[0] * _44.xxxx) + _9;
    _9 = (transpose(unity_MatrixVP)[2] * _44.zzzz) + _9;
    _9 = (transpose(unity_MatrixVP)[3] * _44.wwww) + _9;
    gl_Position = _9;
    _9.x = _9.z / _ProjectionParams.y;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD2 = exp2(_9.x);
    vs_TEXCOORD0 = _164;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _164 = stage_input._164;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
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
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _11;
static float vs_TEXCOORD2;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _185;
static uint _188;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _185 : TEXCOORD0;
};

static float4 _9;
static float4 _42;
static int _61;
static float4 _67;
static float _125;
static uint _157;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _42 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _57 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_57.x, _57.y, _57.z, _9.w);
    _61 = int(gl_ViewID) << 2;
    _67 = _42.yyyy * transpose(unity_StereoMatrixVP[uint(_61 + 1) / 4u])[uint(_61 + 1) % 4u];
    _67 = (transpose(unity_StereoMatrixVP[uint(_61) / 4u])[uint(_61) % 4u] * _42.xxxx) + _67;
    _67 = (transpose(unity_StereoMatrixVP[uint(_61 + 2) / 4u])[uint(_61 + 2) % 4u] * _42.zzzz) + _67;
    _42 = (transpose(unity_StereoMatrixVP[uint(_61 + 3) / 4u])[uint(_61 + 3) % 4u] * _42.wwww) + _67;
    gl_Position = _42;
    _125 = _42.z / _ProjectionParams.y;
    _125 = (-_125) + 1.0f;
    _125 *= _ProjectionParams.z;
    _125 = max(_125, 0.0f);
    _125 *= unity_FogParams.x;
    _125 *= (-_125);
    vs_TEXCOORD2 = exp2(_125);
    _157 = gl_ViewID;
    float3 _168 = (-_9.xyz) + unity_StereoWorldSpaceCameraPos[int(_157)];
    _9 = float4(_168.x, _168.y, _168.z, _9.w);
    _9.x = dot(_9.xyz, _9.xyz);
    vs_TEXCOORD1 = sqrt(_9.x);
    vs_TEXCOORD0 = _185;
    _188 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _185 = stage_input._185;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = _188;
    return stage_output;
}
#elif PORT_VS == 6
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
    float4 _ProjectionParams;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float vs_TEXCOORD1;
static float vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _196;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _196 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    float3 _87 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _75 = float4(_87.x, _87.y, _87.z, _75.w);
    float3 _100 = (-_75.xyz) + _WorldSpaceCameraPos;
    _75 = float4(_100.x, _100.y, _100.z, _75.w);
    _75.x = dot(_75.xyz, _75.xyz);
    vs_TEXCOORD1 = sqrt(_75.x);
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    _75 = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    gl_Position = _75;
    _75.x = _75.z / _ProjectionParams.y;
    _75.x = (-_75.x) + 1.0f;
    _75.x *= _ProjectionParams.z;
    _75.x = max(_75.x, 0.0f);
    _75.x *= unity_FogParams.x;
    _75.x *= (-_75.x);
    vs_TEXCOORD2 = exp2(_75.x);
    vs_TEXCOORD0 = _196;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _196 = stage_input._196;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    return stage_output;
}
#elif PORT_VS == 7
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
    float4 _ProjectionParams;
    float4 unity_FogParams;
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float vs_TEXCOORD2;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _209;
static uint _212;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _209 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float3 _77;
static int _89;
static float _152;
static uint _187;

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
    _26 = _68.yyyy * transpose(unity_StereoMatrixVP[uint(_89 + 1) / 4u])[uint(_89 + 1) % 4u];
    _26 = (transpose(unity_StereoMatrixVP[uint(_89) / 4u])[uint(_89) % 4u] * _68.xxxx) + _26;
    _26 = (transpose(unity_StereoMatrixVP[uint(_89 + 2) / 4u])[uint(_89 + 2) % 4u] * _68.zzzz) + _26;
    _26 = (transpose(unity_StereoMatrixVP[uint(_89 + 3) / 4u])[uint(_89 + 3) % 4u] * _68.wwww) + _26;
    gl_Position = _26;
    _152 = _26.z / _ProjectionParams.y;
    _152 = (-_152) + 1.0f;
    _152 *= _ProjectionParams.z;
    _152 = max(_152, 0.0f);
    _152 *= unity_FogParams.x;
    _152 *= (-_152);
    vs_TEXCOORD2 = exp2(_152);
    _187 = gl_ViewID;
    _77 = (-_77) + unity_StereoWorldSpaceCameraPos[int(_187)];
    _77.x = dot(_77, _77);
    vs_TEXCOORD1 = sqrt(_77.x);
    vs_TEXCOORD0 = _209;
    _212 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _209 = stage_input._209;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = _212;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float4 _TapeA;
float4 _TapeB;
float4 _Tint;
float _Stripe;
float _Speed;
float _Band;
float _Height;
float _Near;


static float2 vs_TEXCOORD0;
static float vs_TEXCOORD1;
static float4 _401;

struct SPIRV_Cross_Output
{
    float4 _401 : SV_Target0;
};

static float4 _9;
static float3 _54;
static float _59;
static float _84;
static float2 _102;
static bool _257;
static float _262;
static float _299;
static float4 _320;

void frag_inner()
{
    _9.x = abs(vs_TEXCOORD0.y) + vs_TEXCOORD0.x;
    _9.x = (_Time.y * _Speed) + _9.x;
    _9.x /= _Stripe;
    _9.x = frac(_9.x);
    _54.x = ddx_coarse(_9.x);
    _59 = ddy_coarse(_9.x);
    _54.x = abs(_59) + abs(_54.x);
    _59 = _54.x * 1.5f;
    _59 = 1.0f / _59;
    _59 *= _9.x;
    _59 = clamp(_59, 0.0f, 1.0f);
    _84 = (_59 * (-2.0f)) + 3.0f;
    _59 *= _59;
    _59 *= _84;
    _84 = (_54.x * 1.5f) + 0.5f;
    _102 = ((-_54.xx) * 1.5f.xx) + float2(0.5f, 1.0f);
    _54.x = _84 + (-_102.x);
    _54.x = 1.0f / _54.x;
    float2 _124 = _9.xx + (-_102);
    _9 = float4(_124.x, _9.y, _9.z, _124.y);
    _102.x = (-_102.y) + 1.0f;
    _102.x = 1.0f / _102.x;
    _84 = _9.w * _102.x;
    _84 = clamp(_84, 0.0f, 1.0f);
    _9.x = _54.x * _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _54.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _54.x;
    _54.x = (_84 * (-2.0f)) + 3.0f;
    _84 *= _84;
    _54.x = ((-_54.x) * _84) + 1.0f;
    _9.x = (_9.x * _54.x) + (-_59);
    _9.x += 1.0f;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _54 = _TapeA.xyz + (-_TapeB.xyz);
    float3 _220 = (_9.xxx * _54) + _TapeB.xyz;
    _9 = float4(_220.x, _220.y, _220.z, _9.w);
    float3 _230 = _9.xyz + (-_Tint.xyz);
    _9 = float4(_230.x, _230.y, _230.z, _9.w);
    _84 = _Band + (-0.00999999977648258209228515625f);
    _84 = (-_84) + vs_TEXCOORD0.y;
    _84 *= 50.0f;
    _84 = clamp(_84, 0.0f, 1.0f);
    _102.x = (_84 * (-2.0f)) + 3.0f;
    _84 *= _84;
    _257 = (-9.9999997473787516355514526367188e-05f) >= vs_TEXCOORD0.y;
    _262 = float(_257);
    _84 = ((-_102.x) * _84) + _262;
    _102.x = (-_Band) + _Height;
    _102.x += (-0.00999999977648258209228515625f);
    _102.x = (-_102.x) + vs_TEXCOORD0.y;
    _102.x *= 50.0f;
    _102.x = clamp(_102.x, 0.0f, 1.0f);
    _299 = (_102.x * (-2.0f)) + 3.0f;
    _102.x *= _102.x;
    _84 = (_299 * _102.x) + _84;
    _84 += 1.0f;
    _84 = clamp(_84, 0.0f, 1.0f);
    float3 _329 = (_84.xxx * _9.xyz) + _Tint.xyz;
    _320 = float4(_329.x, _329.y, _329.z, _320.w);
    _9.x = vs_TEXCOORD1 / _Near;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _54.x = (-_9.x) + 1.0f;
    _9.x = (_262 * _54.x) + _9.x;
    _54.x = vs_TEXCOORD0.y / _Height;
    _54.x = clamp(_54.x, 0.0f, 1.0f);
    _54.x = ((-_54.x) * 0.60000002384185791015625f) + 1.0f;
    _59 = _54.x * _Tint.w;
    _54.x = ((-_Tint.w) * _54.x) + 0.920000016689300537109375f;
    _54.x = (_84 * _54.x) + _59;
    _320.w = _9.x * _54.x;
    _401 = _320;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._401 = _401;
    return stage_output;
}
#elif PORT_FS == 1
float4 _Time;
float4 unity_FogColor;
float4 _TapeA;
float4 _TapeB;
float4 _Tint;
float _Stripe;
float _Speed;
float _Band;
float _Height;
float _Near;


static float2 vs_TEXCOORD0;
static float vs_TEXCOORD2;
static float vs_TEXCOORD1;
static float4 _429;

struct SPIRV_Cross_Output
{
    float4 _429 : SV_Target0;
};

static float4 _9;
static float3 _54;
static float _59;
static float _84;
static float2 _102;
static bool _257;
static float _262;
static float _299;
static float4 _348;

void frag_inner()
{
    _9.x = abs(vs_TEXCOORD0.y) + vs_TEXCOORD0.x;
    _9.x = (_Time.y * _Speed) + _9.x;
    _9.x /= _Stripe;
    _9.x = frac(_9.x);
    _54.x = ddx_coarse(_9.x);
    _59 = ddy_coarse(_9.x);
    _54.x = abs(_59) + abs(_54.x);
    _59 = _54.x * 1.5f;
    _59 = 1.0f / _59;
    _59 *= _9.x;
    _59 = clamp(_59, 0.0f, 1.0f);
    _84 = (_59 * (-2.0f)) + 3.0f;
    _59 *= _59;
    _59 *= _84;
    _84 = (_54.x * 1.5f) + 0.5f;
    _102 = ((-_54.xx) * 1.5f.xx) + float2(0.5f, 1.0f);
    _54.x = _84 + (-_102.x);
    _54.x = 1.0f / _54.x;
    float2 _124 = _9.xx + (-_102);
    _9 = float4(_124.x, _9.y, _9.z, _124.y);
    _102.x = (-_102.y) + 1.0f;
    _102.x = 1.0f / _102.x;
    _84 = _9.w * _102.x;
    _84 = clamp(_84, 0.0f, 1.0f);
    _9.x = _54.x * _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _54.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _54.x;
    _54.x = (_84 * (-2.0f)) + 3.0f;
    _84 *= _84;
    _54.x = ((-_54.x) * _84) + 1.0f;
    _9.x = (_9.x * _54.x) + (-_59);
    _9.x += 1.0f;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _54 = _TapeA.xyz + (-_TapeB.xyz);
    float3 _220 = (_9.xxx * _54) + _TapeB.xyz;
    _9 = float4(_220.x, _220.y, _220.z, _9.w);
    float3 _230 = _9.xyz + (-_Tint.xyz);
    _9 = float4(_230.x, _230.y, _230.z, _9.w);
    _84 = _Band + (-0.00999999977648258209228515625f);
    _84 = (-_84) + vs_TEXCOORD0.y;
    _84 *= 50.0f;
    _84 = clamp(_84, 0.0f, 1.0f);
    _102.x = (_84 * (-2.0f)) + 3.0f;
    _84 *= _84;
    _257 = (-9.9999997473787516355514526367188e-05f) >= vs_TEXCOORD0.y;
    _262 = float(_257);
    _84 = ((-_102.x) * _84) + _262;
    _102.x = (-_Band) + _Height;
    _102.x += (-0.00999999977648258209228515625f);
    _102.x = (-_102.x) + vs_TEXCOORD0.y;
    _102.x *= 50.0f;
    _102.x = clamp(_102.x, 0.0f, 1.0f);
    _299 = (_102.x * (-2.0f)) + 3.0f;
    _102.x *= _102.x;
    _84 = (_299 * _102.x) + _84;
    _84 += 1.0f;
    _84 = clamp(_84, 0.0f, 1.0f);
    float3 _328 = (_84.xxx * _9.xyz) + _Tint.xyz;
    _9 = float4(_328.x, _328.y, _328.z, _9.w);
    float3 _338 = _9.xyz + (-unity_FogColor.xyz);
    _9 = float4(_338.x, _338.y, _338.z, _9.w);
    _102.x = vs_TEXCOORD2;
    _102.x = clamp(_102.x, 0.0f, 1.0f);
    float3 _357 = (_102.xxx * _9.xyz) + unity_FogColor.xyz;
    _348 = float4(_357.x, _357.y, _357.z, _348.w);
    _9.x = vs_TEXCOORD1 / _Near;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _54.x = (-_9.x) + 1.0f;
    _9.x = (_262 * _54.x) + _9.x;
    _54.x = vs_TEXCOORD0.y / _Height;
    _54.x = clamp(_54.x, 0.0f, 1.0f);
    _54.x = ((-_54.x) * 0.60000002384185791015625f) + 1.0f;
    _59 = _54.x * _Tint.w;
    _54.x = ((-_Tint.w) * _54.x) + 0.920000016689300537109375f;
    _54.x = (_84 * _54.x) + _59;
    _348.w = _9.x * _54.x;
    _429 = _348;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._429 = _429;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
