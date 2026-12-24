// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "Graham Company/Eyes"
{
    Properties
    {
        [Header(Eye Colors)] [HDR] _EyeWhite ("Eye White (sclera)", Color) = (0.8301886916160583, 0.7974547743797302, 0.700961172580719, 1)
        _PupilColor ("Pupil Color", Color) = (0.019999999552965164, 0.019999999552965164, 0.019999999552965164, 1)
        _OutlineStyle ("Pupil Outline Color", Color) = (0.05000000074505806, 0.05000000074505806, 0.05000000074505806, 1)
        [HDR] _EyeBack ("Eye Back / rim Color", Color) = (0, 0, 0, 1)
        [Header(Shape  relative to the camera facing point)] _PupilSize ("Pupil Size", Range(0.0010000000474974513, 2)) = 0.30000001192092896
        _PupilOutlineTEST ("Pupil Outline Width", Range(0, 2)) = 0.05999999865889549
        _EyeBackSize ("Eye Back / rim Size", Range(0, 1)) = 0.8999999761581421
        _FacingPower ("Facing Falloff (fresnel power)", Range(0.05000000074505806, 4)) = 0.6600000262260437
        [Toggle(_SOFT_EDGES)] _SoftEdges ("Soft (anti-aliased) edges", Float) = 1
        [Header(Reflection  wet eye)] _Smoothness ("Smoothness (reflection sharpness)", Range(0, 1)) = 0.8999999761581421
        _Reflectivity ("Reflection Strength", Range(0, 2)) = 0.800000011920929
        _ReflFresnel ("Reflection Edge Boost", Range(0, 1)) = 0.4000000059604645
        _ReflectionTint ("Reflection Tint", Color) = (1, 1, 1, 1)
        [Toggle(_CUSTOM_CUBE)] _UseCustomCube ("Use custom cubemap (else scene probe)", Float) = 0
        [NoScaleOffset] _ReflectionCube ("Custom Reflection Cubemap", Cube) = "" {}
        [Header(Base Lighting)] _Ambient ("Baked Ambient Amount", Range(0, 3)) = 1
        _Emission ("Self Glow (always visible)", Range(0, 8)) = 0.3499999940395355
        _GlintStrength ("Wet Glint Strength", Range(0, 2)) = 0.15000000596046448
        _GlintSharpness ("Wet Glint Sharpness", Range(1, 256)) = 90
        [Header(Near Camera Fade)] _NearFadeStart ("Near Fade Start (fully visible beyond)", Range(0, 0.5)) = 0.11999999731779099
        _NearFadeEnd ("Near Fade End (fully gone inside)", Range(0, 0.5)) = 0.03999999910593033
        [Toggle(NEAR_FADE_OFF)] _NearFadeOff ("Disable Near Camera Fade", Float) = 0
    }
    SubShader
    {
        Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
        LOD 200
        Pass
        {
            Name "FORWARD"
            Tags { "LIGHTMODE" = "FORWARDBASE" }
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
            #pragma multi_compile_instancing
            #pragma multi_compile _ FOG_EXP2
            #pragma shader_feature_local _ _SOFT_EDGES
            #pragma shader_feature_local _ _CUSTOM_CUBE
            // shipped 0.0: <no keywords>
            // shipped 0.0: FOG_EXP2
            // shipped 0.0: FOG_EXP2 _SOFT_EDGES _CUSTOM_CUBE
            // shipped 0.0: INSTANCING_ON
            // shipped 0.0: INSTANCING_ON FOG_EXP2
            // shipped 0.0: INSTANCING_ON FOG_EXP2 _SOFT_EDGES _CUSTOM_CUBE
            // shipped 0.0: INSTANCING_ON _SOFT_EDGES _CUSTOM_CUBE
            // shipped 0.0: STEREO_MULTIVIEW_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2 _SOFT_EDGES _CUSTOM_CUBE
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON FOG_EXP2 _SOFT_EDGES _CUSTOM_CUBE
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON _SOFT_EDGES _CUSTOM_CUBE
            // shipped 0.0: STEREO_MULTIVIEW_ON _SOFT_EDGES _CUSTOM_CUBE
            // shipped 0.0: _SOFT_EDGES _CUSTOM_CUBE
            #if defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON) && defined(FOG_EXP2) && defined(_SOFT_EDGES) && defined(_CUSTOM_CUBE)
            #define PORT_VS 7
            #define PORT_FS 7
            #define PORT_IO 5
            #elif defined(INSTANCING_ON) && defined(FOG_EXP2) && defined(_SOFT_EDGES) && defined(_CUSTOM_CUBE)
            #define PORT_VS 6
            #define PORT_FS 6
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(_SOFT_EDGES) && defined(_CUSTOM_CUBE)
            #define PORT_VS 3
            #define PORT_FS 7
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON) && defined(_SOFT_EDGES) && defined(_CUSTOM_CUBE)
            #define PORT_VS 5
            #define PORT_FS 3
            #define PORT_IO 4
            #elif defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON) && defined(FOG_EXP2)
            #define PORT_VS 7
            #define PORT_FS 5
            #define PORT_IO 5
            #elif defined(FOG_EXP2) && defined(_SOFT_EDGES) && defined(_CUSTOM_CUBE)
            #define PORT_VS 2
            #define PORT_FS 6
            #define PORT_IO 2
            #elif defined(INSTANCING_ON) && defined(_SOFT_EDGES) && defined(_CUSTOM_CUBE)
            #define PORT_VS 4
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(_SOFT_EDGES) && defined(_CUSTOM_CUBE)
            #define PORT_VS 1
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(INSTANCING_ON) && defined(FOG_EXP2)
            #define PORT_VS 6
            #define PORT_FS 4
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2)
            #define PORT_VS 3
            #define PORT_FS 5
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON)
            #define PORT_VS 5
            #define PORT_FS 1
            #define PORT_IO 4
            #elif defined(_SOFT_EDGES) && defined(_CUSTOM_CUBE)
            #define PORT_VS 0
            #define PORT_FS 2
            #define PORT_IO 0
            #elif defined(FOG_EXP2)
            #define PORT_VS 2
            #define PORT_FS 4
            #define PORT_IO 2
            #elif defined(INSTANCING_ON)
            #define PORT_VS 4
            #define PORT_FS 0
            #define PORT_IO 1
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
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
#elif PORT_IO == 4
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
#elif PORT_IO == 5
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
    nointerpolation uint io_TEXCOORD4 : TEXCOORD4;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
    nointerpolation uint io_TEXCOORD4 : TEXCOORD4;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
};


static float4 gl_Position;
static float4 _11;
static float3 vs_TEXCOORD0;
static float3 _96;
static float3 vs_TEXCOORD1;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _96 : NORMAL;
};

static float4 _9;
static float4 _44;
static float _118;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _44 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD0 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = _44.yyyy * transpose(unity_MatrixVP)[1];
    _9 = (transpose(unity_MatrixVP)[0] * _44.xxxx) + _9;
    _9 = (transpose(unity_MatrixVP)[2] * _44.zzzz) + _9;
    gl_Position = (transpose(unity_MatrixVP)[3] * _44.wwww) + _9;
    _9.x = dot(_96, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_96, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_96, transpose(unity_WorldToObject)[2].xyz);
    _118 = dot(_9.xyz, _9.xyz);
    _118 = rsqrt(_118);
    vs_TEXCOORD1 = _118.xxx * _9.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _96 = stage_input._96;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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
static float3 vs_TEXCOORD0;
static float3 _125;
static float3 vs_TEXCOORD1;
static uint _161;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _125 : NORMAL;
};

static float4 _9;
static float4 _43;
static int _62;
static float4 _68;
static float _146;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _43 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD0 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _62 = int(gl_ViewID) << 2;
    _68 = _43.yyyy * transpose(unity_StereoMatrixVP[uint(_62 + 1) / 4u])[uint(_62 + 1) % 4u];
    _68 = (transpose(unity_StereoMatrixVP[uint(_62) / 4u])[uint(_62) % 4u] * _43.xxxx) + _68;
    _68 = (transpose(unity_StereoMatrixVP[uint(_62 + 2) / 4u])[uint(_62 + 2) % 4u] * _43.zzzz) + _68;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_62 + 3) / 4u])[uint(_62 + 3) % 4u] * _43.wwww) + _68;
    _9.x = dot(_125, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_125, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_125, transpose(unity_WorldToObject)[2].xyz);
    _146 = dot(_9.xyz, _9.xyz);
    _146 = rsqrt(_146);
    vs_TEXCOORD1 = _146.xxx * _9.xyz;
    _161 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _125 = stage_input._125;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = _161;
    return stage_output;
}
#elif PORT_VS == 2
cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
};


static float4 gl_Position;
static float4 _11;
static float3 vs_TEXCOORD0;
static float vs_TEXCOORD2;
static float3 _143;
static float3 vs_TEXCOORD1;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _143 : NORMAL;
};

static float4 _9;
static float4 _44;
static float _162;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _44 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD0 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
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
    _9.x = dot(_143, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_143, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_143, transpose(unity_WorldToObject)[2].xyz);
    _162 = dot(_9.xyz, _9.xyz);
    _162 = rsqrt(_162);
    vs_TEXCOORD1 = _162.xxx * _9.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _143 = stage_input._143;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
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
    float4x4 unity_WorldToObject;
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
static float3 vs_TEXCOORD0;
static float vs_TEXCOORD2;
static float3 _170;
static float3 vs_TEXCOORD1;
static uint _204;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _170 : NORMAL;
};

static float4 _9;
static float4 _43;
static int _62;
static float4 _68;
static float _189;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _43 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD0 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _62 = int(gl_ViewID) << 2;
    _68 = _43.yyyy * transpose(unity_StereoMatrixVP[uint(_62 + 1) / 4u])[uint(_62 + 1) % 4u];
    _68 = (transpose(unity_StereoMatrixVP[uint(_62) / 4u])[uint(_62) % 4u] * _43.xxxx) + _68;
    _68 = (transpose(unity_StereoMatrixVP[uint(_62 + 2) / 4u])[uint(_62 + 2) % 4u] * _43.zzzz) + _68;
    _9 = (transpose(unity_StereoMatrixVP[uint(_62 + 3) / 4u])[uint(_62 + 3) % 4u] * _43.wwww) + _68;
    gl_Position = _9;
    _9.x = _9.z / _ProjectionParams.y;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD2 = exp2(_9.x);
    _9.x = dot(_170, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_170, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_170, transpose(unity_WorldToObject)[2].xyz);
    _189 = dot(_9.xyz, _9.xyz);
    _189 = rsqrt(_189);
    vs_TEXCOORD1 = _189.xxx * _9.xyz;
    _204 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _170 = stage_input._170;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = _204;
    return stage_output;
}
#elif PORT_VS == 4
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
static float3 vs_TEXCOORD0;
static float3 _127;
static float3 vs_TEXCOORD1;
static uint _170;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _127 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float _155;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    vs_TEXCOORD0 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _26 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _26;
    _26 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _26;
    _26.x = dot(_127, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_127, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_127, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _155 = dot(_26.xyz, _26.xyz);
    _155 = rsqrt(_155);
    vs_TEXCOORD1 = _155.xxx * _26.xyz;
    _170 = 0u;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _127 = stage_input._127;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = _170;
    return stage_output;
}
#elif PORT_VS == 5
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
static float3 vs_TEXCOORD0;
static float3 _151;
static float3 vs_TEXCOORD1;
static uint _193;
static uint _194;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _151 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static int _89;
static float _178;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    vs_TEXCOORD0 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _89 = int(gl_ViewID) << 2;
    _26 = _68.yyyy * transpose(unity_StereoMatrixVP[uint(_89 + 1) / 4u])[uint(_89 + 1) % 4u];
    _26 = (transpose(unity_StereoMatrixVP[uint(_89) / 4u])[uint(_89) % 4u] * _68.xxxx) + _26;
    _26 = (transpose(unity_StereoMatrixVP[uint(_89 + 2) / 4u])[uint(_89 + 2) % 4u] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_89 + 3) / 4u])[uint(_89 + 3) % 4u] * _68.wwww) + _26;
    _26.x = dot(_151, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_151, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_151, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _178 = dot(_26.xyz, _26.xyz);
    _178 = rsqrt(_178);
    vs_TEXCOORD1 = _178.xxx * _26.xyz;
    _193 = 0u;
    _194 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _151 = stage_input._151;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = _193;
    stage_output.io_TEXCOORD2 = _194;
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
    float4 _ProjectionParams;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float3 vs_TEXCOORD0;
static float vs_TEXCOORD2;
static float3 _161;
static float3 vs_TEXCOORD1;
static uint _201;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _161 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float _128;
static float _186;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    vs_TEXCOORD0 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _26 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _26;
    _26 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _26;
    _26 = (transpose(unity_MatrixVP)[3] * _68.wwww) + _26;
    gl_Position = _26;
    _128 = _26.z / _ProjectionParams.y;
    _128 = (-_128) + 1.0f;
    _128 *= _ProjectionParams.z;
    _128 = max(_128, 0.0f);
    _128 *= unity_FogParams.x;
    _128 *= (-_128);
    vs_TEXCOORD2 = exp2(_128);
    _26.x = dot(_161, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_161, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_161, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _186 = dot(_26.xyz, _26.xyz);
    _186 = rsqrt(_186);
    vs_TEXCOORD1 = _186.xxx * _26.xyz;
    _201 = 0u;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _161 = stage_input._161;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = _201;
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
static float3 vs_TEXCOORD0;
static float vs_TEXCOORD2;
static float3 _187;
static float3 vs_TEXCOORD1;
static uint _227;
static uint _228;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _187 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static int _89;
static float _152;
static float _212;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    vs_TEXCOORD0 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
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
    _26.x = dot(_187, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_187, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_187, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _212 = dot(_26.xyz, _26.xyz);
    _212 = rsqrt(_212);
    vs_TEXCOORD1 = _212.xxx * _26.xyz;
    _227 = 0u;
    _228 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _187 = stage_input._187;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = _227;
    stage_output.io_TEXCOORD3 = _228;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 unity_SpecCube0_HDR;
float4 _EyeWhite;
float4 _PupilColor;
float4 _OutlineStyle;
float4 _EyeBack;
float _PupilSize;
float _PupilOutlineTEST;
float _EyeBackSize;
float _FacingPower;
float _Smoothness;
float _Reflectivity;
float _ReflFresnel;
float4 _ReflectionTint;
float _Ambient;
float _Emission;
float _GlintStrength;
float _GlintSharpness;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;

TextureCube<float4> unity_SpecCube0;
SamplerState samplerunity_SpecCube0;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _648;

struct SPIRV_Cross_Output
{
    float4 _648 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static bool _175;
static float2 _186;
static float3 _217;
static float _226;
static float _230;
static float _235;
static bool _257;
static float4 _279;
static float4 _286;
static float4 _303;
static float3 _309;
static float3 _379;
static float3 _399;
static bool _521;
static bool2 _525;
static float3 _559;
static float3 _576;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = 0.5f < _GrahamNearFade.x;
    float2 _189;
    if (_175)
    {
        _189 = _GrahamNearFade.yz;
    }
    else
    {
        _189 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _186 = _189;
    _186.x = (-_186.y) + _186.x;
    _186.x = max(_186.x, 9.9999997473787516355514526367188e-05f);
    _217 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
    _226 = dot(_217, _217);
    _230 = sqrt(_226);
    _226 = rsqrt(_226);
    _235 = (-_186.y) + _230;
    _186.x = _235 / _186.x;
    _186.x = clamp(_186.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _186.x;
    _257 = _81.x < 0.0f;
    if ((int(_257) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _81.x = rsqrt(_81.x);
    float3 _283 = _81.xxx * vs_TEXCOORD1;
    _279 = float4(_283.x, _283.y, _283.z, _279.w);
    _286.x = _279.y * _279.y;
    _286.x = (_279.x * _279.x) + (-_286.x);
    _303 = _279.yzzx * _279.xyzz;
    _309.x = dot(unity_SHBr, _303);
    _309.y = dot(unity_SHBg, _303);
    _309.z = dot(unity_SHBb, _303);
    float3 _333 = (unity_SHC.xyz * _286.xxx) + _309;
    _286 = float4(_333.x, _333.y, _333.z, _286.w);
    _279.w = 1.0f;
    _303.x = dot(unity_SHAr, _279);
    _303.y = dot(unity_SHAg, _279);
    _303.z = dot(unity_SHAb, _279);
    float3 _356 = _286.xyz + _303.xyz;
    _286 = float4(_356.x, _356.y, _356.z, _286.w);
    _81 = (_286.xyz * _Ambient.xxx) + float3(float3(_Emission, _Emission, _Emission));
    _379 = _226.xxx * _217;
    _217 = (_217 * _226.xxx) + float3(0.0f, 0.550000011920928955078125f, 0.25f);
    _226 = dot(-_379, _279.xyz);
    _226 += _226;
    _399 = (_279.xyz * (-_226.xxx)) + (-_379);
    _226 = dot(_279.xyz, _379);
    _226 = clamp(_226, 0.0f, 1.0f);
    _226 = (-_226) + 1.0f;
    _230 = _Smoothness;
    _230 = clamp(_230, 0.0f, 1.0f);
    _230 = (-_230) + 1.0f;
    _230 *= 6.0f;
    _286 = unity_SpecCube0.SampleLevel(samplerunity_SpecCube0, _399, _230);
    _303.x = _286.w + (-1.0f);
    _303.x = (unity_SpecCube0_HDR.w * _303.x) + 1.0f;
    _303.x = log2(_303.x);
    _303.x *= unity_SpecCube0_HDR.y;
    _303.x = exp2(_303.x);
    _303.x *= unity_SpecCube0_HDR.x;
    float3 _472 = _286.xyz * _303.xxx;
    _303 = float4(_472.x, _472.y, _472.z, _303.w);
    float3 _481 = _303.xyz * _ReflectionTint.xyz;
    _303 = float4(_481.x, _481.y, _481.z, _303.w);
    _230 = _226 * _226;
    _230 = (_226 * _230) + (-1.0f);
    _226 = log2(_226);
    _226 *= _FacingPower;
    _226 = exp2(_226);
    _230 = (_ReflFresnel * _230) + 1.0f;
    _230 *= _Reflectivity;
    _379 = _230.xxx * _303.xyz;
    _230 = _PupilOutlineTEST + _PupilSize;
    _521 = _226 >= _230;
    float4 _527 = _226.xxxx;
    float4 _536 = float4(_PupilSize, _EyeBackSize, _PupilSize, _PupilSize);
    _525 = bool4(_527.x >= _536.x, _527.y >= _536.y, _527.z >= _536.z, _527.w >= _536.w).xy;
    _226 = _521 ? 0.0f : 1.0f;
    bool2 _546 = _525.x.xx;
    float2 _547 = float2(_546.x ? float2(0.0f, -0.0f).x : float2(1.0f, -1.0f).x, _546.y ? float2(0.0f, -0.0f).y : float2(1.0f, -1.0f).y);
    _399 = float3(_547.x, _399.y, _547.y);
    _230 = float(_525.y);
    _226 += _399.z;
    _226 = max(_226, 0.0f);
    _559 = (-_EyeWhite.xyz) + _EyeBack.xyz;
    _559 = (_230.xxx * _559) + _EyeWhite.xyz;
    _576 = (-_559) + _OutlineStyle.xyz;
    _559 = (_226.xxx * _576) + _559;
    _576 = (-_559) + _PupilColor.xyz;
    _399 = (_399.xxx * _576) + _559;
    _81 = (_399 * _81) + _379;
    _226 = dot(_217, _217);
    _226 = rsqrt(_226);
    _217 = _226.xxx * _217;
    _226 = dot(_279.xyz, _217);
    _226 = clamp(_226, 0.0f, 1.0f);
    _226 = log2(_226);
    _226 *= _GlintSharpness;
    _226 = exp2(_226);
    _81 = (_226.xxx * float3(float3(_GlintStrength, _GlintStrength, _GlintStrength))) + _81;
    _648 = float4(_81.x, _81.y, _81.z, _648.w);
    _648.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._648 = _648;
    return stage_output;
}
#elif PORT_FS == 1
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 unity_SpecCube0_HDR;
float4 _EyeWhite;
float4 _PupilColor;
float4 _OutlineStyle;
float4 _EyeBack;
float _PupilSize;
float _PupilOutlineTEST;
float _EyeBackSize;
float _FacingPower;
float _Smoothness;
float _Reflectivity;
float _ReflFresnel;
float4 _ReflectionTint;
float _Ambient;
float _Emission;
float _GlintStrength;
float _GlintSharpness;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;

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

TextureCube<float4> unity_SpecCube0;
SamplerState samplerunity_SpecCube0;

static float4 gl_FragCoord;
static uint _221;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _713;

struct SPIRV_Cross_Output
{
    float4 _713 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static bool _175;
static float3 _185;
static uint _219;
static float4 _224;
static float _252;
static float _258;
static float _263;
static bool _285;
static float3 _314;
static float _343;
static float3 _352;
static float4 _376;
static float3 _386;
static float3 _472;
static float3 _498;
static float3 _541;
static bool2 _572;
static float3 _589;
static float3 _612;
static float3 _629;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = 0.5f < _GrahamNearFade.x;
    float2 _188;
    if (_175)
    {
        _188 = _GrahamNearFade.yz;
    }
    else
    {
        _188 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _185 = float3(_188.x, _188.y, _185.z);
    _185.x = (-_185.y) + _185.x;
    _185.x = max(_185.x, 9.9999997473787516355514526367188e-05f);
    _219 = _221;
    float3 _249 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[int(_219)];
    _224 = float4(_249.x, _249.y, _249.z, _224.w);
    _252 = dot(_224.xyz, _224.xyz);
    _258 = sqrt(_252);
    _252 = rsqrt(_252);
    _263 = (-_185.y) + _258;
    _185.x = _263 / _185.x;
    _185.x = clamp(_185.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _185.x;
    _285 = _81.x < 0.0f;
    if ((int(_285) * (-1)) != 0)
    {
        discard;
    }
    _81.x = _Smoothness;
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + 1.0f;
    _81.x *= 6.0f;
    _314 = _252.xxx * _224.xyz;
    _185 = (_224.xyz * _252.xxx) + float3(0.0f, 0.550000011920928955078125f, 0.25f);
    _224.x = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _224.x = rsqrt(_224.x);
    float3 _340 = _224.xxx * vs_TEXCOORD1;
    _224 = float4(_340.x, _340.y, _340.z, _224.w);
    _343 = dot(-_314, _224.xyz);
    _343 += _343;
    _352 = (_224.xyz * (-_343.xxx)) + (-_314);
    _314.x = dot(_224.xyz, _314);
    _314.x = clamp(_314.x, 0.0f, 1.0f);
    _314.x = (-_314.x) + 1.0f;
    _376 = unity_SpecCube0.SampleLevel(samplerunity_SpecCube0, _352, _81.x);
    _386.x = _376.w + (-1.0f);
    _386.x = (unity_SpecCube0_HDR.w * _386.x) + 1.0f;
    _386.x = log2(_386.x);
    _386.x *= unity_SpecCube0_HDR.y;
    _386.x = exp2(_386.x);
    _386.x *= unity_SpecCube0_HDR.x;
    _386 = _376.xyz * _386.xxx;
    _386 *= _ReflectionTint.xyz;
    _81.x = _314.x * _314.x;
    _81.x = (_314.x * _81.x) + (-1.0f);
    _314.x = log2(_314.x);
    _314.x *= _FacingPower;
    _314.x = exp2(_314.x);
    _81.x = (_ReflFresnel * _81.x) + 1.0f;
    _81.x *= _Reflectivity;
    _472 = _81.xxx * _386;
    _386.x = _224.y * _224.y;
    _386.x = (_224.x * _224.x) + (-_386.x);
    _376 = _224.yzzx * _224.xyzz;
    _498.x = dot(unity_SHBr, _376);
    _498.y = dot(unity_SHBg, _376);
    _498.z = dot(unity_SHBb, _376);
    _386 = (unity_SHC.xyz * _386.xxx) + _498;
    _224.w = 1.0f;
    _498.x = dot(unity_SHAr, _224);
    _498.y = dot(unity_SHAg, _224);
    _498.z = dot(unity_SHAb, _224);
    _386 += _498;
    _541 = (_386 * _Ambient.xxx) + float3(float3(_Emission, _Emission, _Emission));
    _81.x = _PupilOutlineTEST + _PupilSize;
    _285 = _314.x >= _81.x;
    float4 _583 = float4(_PupilSize, _EyeBackSize, _PupilSize, _PupilSize);
    _572 = bool4(_314.xxxx.x >= _583.x, _314.xxxx.y >= _583.y, _314.xxxx.z >= _583.z, _314.xxxx.w >= _583.w).xy;
    _81.x = _285 ? 0.0f : 1.0f;
    bool2 _595 = _572.x.xx;
    float2 _596 = float2(_595.x ? float2(0.0f, -0.0f).x : float2(1.0f, -1.0f).x, _595.y ? float2(0.0f, -0.0f).y : float2(1.0f, -1.0f).y);
    _589 = float3(_596.x, _589.y, _596.y);
    _258 = float(_572.y);
    _81.x += _589.z;
    _81.x = max(_81.x, 0.0f);
    _612 = (-_EyeWhite.xyz) + _EyeBack.xyz;
    _612 = (_258.xxx * _612) + _EyeWhite.xyz;
    _629 = (-_612) + _OutlineStyle.xyz;
    _612 = (_81.xxx * _629) + _612;
    _629 = (-_612) + _PupilColor.xyz;
    _589 = (_589.xxx * _629) + _612;
    _314 = (_589 * _541) + _472;
    _81.x = dot(_185, _185);
    _81.x = rsqrt(_81.x);
    _81 = _81.xxx * _185;
    _81.x = dot(_224.xyz, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _GlintSharpness;
    _81.x = exp2(_81.x);
    _81 = (_81.xxx * float3(float3(_GlintStrength, _GlintStrength, _GlintStrength))) + _314;
    _713 = float4(_81.x, _81.y, _81.z, _713.w);
    _713.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    _221 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._713 = _713;
    return stage_output;
}
#elif PORT_FS == 2
float3 _WorldSpaceCameraPos;
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 _EyeWhite;
float4 _PupilColor;
float4 _OutlineStyle;
float4 _EyeBack;
float _PupilSize;
float _PupilOutlineTEST;
float _EyeBackSize;
float _FacingPower;
float _Smoothness;
float _Reflectivity;
float _ReflFresnel;
float4 _ReflectionTint;
float _Ambient;
float _Emission;
float _GlintStrength;
float _GlintSharpness;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;

TextureCube<float4> _ReflectionCube;
SamplerState sampler_ReflectionCube;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _699;

struct SPIRV_Cross_Output
{
    float4 _699 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static bool _175;
static float2 _186;
static float3 _217;
static float _226;
static float _230;
static float _235;
static bool _257;
static float4 _279;
static float3 _286;
static float4 _303;
static float3 _309;
static float3 _373;
static float _402;
static float _405;
static float3 _420;
static float2 _473;
static float3 _561;
static float3 _613;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = 0.5f < _GrahamNearFade.x;
    float2 _189;
    if (_175)
    {
        _189 = _GrahamNearFade.yz;
    }
    else
    {
        _189 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _186 = _189;
    _186.x = (-_186.y) + _186.x;
    _186.x = max(_186.x, 9.9999997473787516355514526367188e-05f);
    _217 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
    _226 = dot(_217, _217);
    _230 = sqrt(_226);
    _226 = rsqrt(_226);
    _235 = (-_186.y) + _230;
    _186.x = _235 / _186.x;
    _186.x = clamp(_186.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _186.x;
    _257 = _81.x < 0.0f;
    if ((int(_257) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _81.x = rsqrt(_81.x);
    float3 _283 = _81.xxx * vs_TEXCOORD1;
    _279 = float4(_283.x, _283.y, _283.z, _279.w);
    _286.x = _279.y * _279.y;
    _286.x = (_279.x * _279.x) + (-_286.x);
    _303 = _279.yzzx * _279.xyzz;
    _309.x = dot(unity_SHBr, _303);
    _309.y = dot(unity_SHBg, _303);
    _309.z = dot(unity_SHBb, _303);
    _286 = (unity_SHC.xyz * _286.xxx) + _309;
    _279.w = 1.0f;
    _303.x = dot(unity_SHAr, _279);
    _303.y = dot(unity_SHAg, _279);
    _303.z = dot(unity_SHAb, _279);
    _286 += _303.xyz;
    _81 = (_286 * _Ambient.xxx) + float3(float3(_Emission, _Emission, _Emission));
    _373 = _226.xxx * _217;
    _217 = (_217 * _226.xxx) + float3(0.0f, 0.550000011920928955078125f, 0.25f);
    _226 = dot(_279.xyz, _373);
    _226 = clamp(_226, 0.0f, 1.0f);
    _226 = (-_226) + 1.0f;
    _230 = log2(_226);
    _230 *= _FacingPower;
    _230 = exp2(_230);
    _402 = ddx_coarse(_230);
    _405 = ddy_coarse(_230);
    _402 = abs(_402) + abs(_405);
    _402 = max(_402, 9.9999997473787516355514526367188e-05f);
    _405 = _PupilOutlineTEST + _PupilSize;
    _420.x = _402 + _405;
    _405 = (-_402) + _405;
    _420.x = (-_405) + _420.x;
    _405 = _230 + (-_405);
    _420.x = 1.0f / _420.x;
    _405 *= _420.x;
    _405 = clamp(_405, 0.0f, 1.0f);
    _420.x = (_405 * (-2.0f)) + 3.0f;
    _405 *= _405;
    _405 = ((-_420.x) * _405) + 1.0f;
    float2 _470 = _402.xx + float2(_PupilSize, _EyeBackSize);
    _420 = float3(_470.x, _470.y, _420.z);
    _473 = (-_402.xx) + float2(_PupilSize, _EyeBackSize);
    float2 _487 = (-_473) + _420.xy;
    _420 = float3(_487.x, _487.y, _420.z);
    _473 = _230.xx + (-_473);
    float2 _498 = 1.0f.xx / _420.xy;
    _420 = float3(_498.x, _498.y, _420.z);
    float2 _504 = _420.xy * _473;
    _420 = float3(_504.x, _504.y, _420.z);
    float2 _511 = clamp(_420.xy, 0.0f.xx, 1.0f.xx);
    _420 = float3(_511.x, _511.y, _420.z);
    _473 = (_420.xy * (-2.0f).xx) + 3.0f.xx;
    float2 _524 = _420.xy * _420.xy;
    _420 = float3(_524.x, _524.y, _420.z);
    _230 = ((-_473.x) * _420.x) + 1.0f;
    _402 = _420.y * _473.y;
    _405 = (-_230) + _405;
    _405 = clamp(_405, 0.0f, 1.0f);
    _420 = (-_EyeWhite.xyz) + _EyeBack.xyz;
    _420 = (_402.xxx * _420) + _EyeWhite.xyz;
    _561 = (-_420) + _OutlineStyle.xyz;
    _420 = (_405.xxx * _561) + _420;
    _561 = (-_420) + _PupilColor.xyz;
    _420 = (_230.xxx * _561) + _420;
    _230 = dot(-_373, _279.xyz);
    _230 += _230;
    _373 = (_279.xyz * (-_230.xxx)) + (-_373);
    _230 = _Smoothness;
    _230 = clamp(_230, 0.0f, 1.0f);
    _230 = (-_230) + 1.0f;
    _230 *= 6.0f;
    _613 = _ReflectionCube.SampleLevel(sampler_ReflectionCube, _373, _230).xyz;
    _286 = _613 * _ReflectionTint.xyz;
    _230 = _226 * _226;
    _226 = (_226 * _230) + (-1.0f);
    _226 = (_ReflFresnel * _226) + 1.0f;
    _226 *= _Reflectivity;
    _373 = _226.xxx * _286;
    _81 = (_420 * _81) + _373;
    _226 = dot(_217, _217);
    _226 = rsqrt(_226);
    _217 = _226.xxx * _217;
    _226 = dot(_279.xyz, _217);
    _226 = clamp(_226, 0.0f, 1.0f);
    _226 = log2(_226);
    _226 *= _GlintSharpness;
    _226 = exp2(_226);
    _81 = (_226.xxx * float3(float3(_GlintStrength, _GlintStrength, _GlintStrength))) + _81;
    _699 = float4(_81.x, _81.y, _81.z, _699.w);
    _699.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._699 = _699;
    return stage_output;
}
#elif PORT_FS == 3
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 _EyeWhite;
float4 _PupilColor;
float4 _OutlineStyle;
float4 _EyeBack;
float _PupilSize;
float _PupilOutlineTEST;
float _EyeBackSize;
float _FacingPower;
float _Smoothness;
float _Reflectivity;
float _ReflFresnel;
float4 _ReflectionTint;
float _Ambient;
float _Emission;
float _GlintStrength;
float _GlintSharpness;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;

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

TextureCube<float4> _ReflectionCube;
SamplerState sampler_ReflectionCube;

static float4 gl_FragCoord;
static uint _220;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _719;

struct SPIRV_Cross_Output
{
    float4 _719 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static bool _175;
static float2 _186;
static uint _218;
static float3 _222;
static float _248;
static float _252;
static float _257;
static bool _279;
static float4 _301;
static float3 _308;
static float4 _325;
static float3 _331;
static float3 _394;
static float _423;
static float _426;
static float3 _441;
static float2 _494;
static float3 _582;
static float3 _633;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = 0.5f < _GrahamNearFade.x;
    float2 _189;
    if (_175)
    {
        _189 = _GrahamNearFade.yz;
    }
    else
    {
        _189 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _186 = _189;
    _186.x = (-_186.y) + _186.x;
    _186.x = max(_186.x, 9.9999997473787516355514526367188e-05f);
    _218 = _220;
    _222 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[int(_218)];
    _248 = dot(_222, _222);
    _252 = sqrt(_248);
    _248 = rsqrt(_248);
    _257 = (-_186.y) + _252;
    _186.x = _257 / _186.x;
    _186.x = clamp(_186.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _186.x;
    _279 = _81.x < 0.0f;
    if ((int(_279) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _81.x = rsqrt(_81.x);
    float3 _305 = _81.xxx * vs_TEXCOORD1;
    _301 = float4(_305.x, _305.y, _305.z, _301.w);
    _308.x = _301.y * _301.y;
    _308.x = (_301.x * _301.x) + (-_308.x);
    _325 = _301.yzzx * _301.xyzz;
    _331.x = dot(unity_SHBr, _325);
    _331.y = dot(unity_SHBg, _325);
    _331.z = dot(unity_SHBb, _325);
    _308 = (unity_SHC.xyz * _308.xxx) + _331;
    _301.w = 1.0f;
    _325.x = dot(unity_SHAr, _301);
    _325.y = dot(unity_SHAg, _301);
    _325.z = dot(unity_SHAb, _301);
    _308 += _325.xyz;
    _81 = (_308 * _Ambient.xxx) + float3(float3(_Emission, _Emission, _Emission));
    _394 = _248.xxx * _222;
    _222 = (_222 * _248.xxx) + float3(0.0f, 0.550000011920928955078125f, 0.25f);
    _248 = dot(_301.xyz, _394);
    _248 = clamp(_248, 0.0f, 1.0f);
    _248 = (-_248) + 1.0f;
    _252 = log2(_248);
    _252 *= _FacingPower;
    _252 = exp2(_252);
    _423 = ddx_coarse(_252);
    _426 = ddy_coarse(_252);
    _423 = abs(_423) + abs(_426);
    _423 = max(_423, 9.9999997473787516355514526367188e-05f);
    _426 = _PupilOutlineTEST + _PupilSize;
    _441.x = _423 + _426;
    _426 = (-_423) + _426;
    _441.x = (-_426) + _441.x;
    _426 = _252 + (-_426);
    _441.x = 1.0f / _441.x;
    _426 *= _441.x;
    _426 = clamp(_426, 0.0f, 1.0f);
    _441.x = (_426 * (-2.0f)) + 3.0f;
    _426 *= _426;
    _426 = ((-_441.x) * _426) + 1.0f;
    float2 _491 = _423.xx + float2(_PupilSize, _EyeBackSize);
    _441 = float3(_491.x, _491.y, _441.z);
    _494 = (-_423.xx) + float2(_PupilSize, _EyeBackSize);
    float2 _508 = (-_494) + _441.xy;
    _441 = float3(_508.x, _508.y, _441.z);
    _494 = _252.xx + (-_494);
    float2 _519 = 1.0f.xx / _441.xy;
    _441 = float3(_519.x, _519.y, _441.z);
    float2 _525 = _441.xy * _494;
    _441 = float3(_525.x, _525.y, _441.z);
    float2 _532 = clamp(_441.xy, 0.0f.xx, 1.0f.xx);
    _441 = float3(_532.x, _532.y, _441.z);
    _494 = (_441.xy * (-2.0f).xx) + 3.0f.xx;
    float2 _545 = _441.xy * _441.xy;
    _441 = float3(_545.x, _545.y, _441.z);
    _252 = ((-_494.x) * _441.x) + 1.0f;
    _423 = _441.y * _494.y;
    _426 = (-_252) + _426;
    _426 = clamp(_426, 0.0f, 1.0f);
    _441 = (-_EyeWhite.xyz) + _EyeBack.xyz;
    _441 = (_423.xxx * _441) + _EyeWhite.xyz;
    _582 = (-_441) + _OutlineStyle.xyz;
    _441 = (_426.xxx * _582) + _441;
    _582 = (-_441) + _PupilColor.xyz;
    _441 = (_252.xxx * _582) + _441;
    _252 = dot(-_394, _301.xyz);
    _252 += _252;
    _394 = (_301.xyz * (-_252.xxx)) + (-_394);
    _252 = _Smoothness;
    _252 = clamp(_252, 0.0f, 1.0f);
    _252 = (-_252) + 1.0f;
    _252 *= 6.0f;
    _633 = _ReflectionCube.SampleLevel(sampler_ReflectionCube, _394, _252).xyz;
    _308 = _633 * _ReflectionTint.xyz;
    _252 = _248 * _248;
    _248 = (_248 * _252) + (-1.0f);
    _248 = (_ReflFresnel * _248) + 1.0f;
    _248 *= _Reflectivity;
    _394 = _248.xxx * _308;
    _81 = (_441 * _81) + _394;
    _248 = dot(_222, _222);
    _248 = rsqrt(_248);
    _222 = _248.xxx * _222;
    _248 = dot(_301.xyz, _222);
    _248 = clamp(_248, 0.0f, 1.0f);
    _248 = log2(_248);
    _248 *= _GlintSharpness;
    _248 = exp2(_248);
    _81 = (_248.xxx * float3(float3(_GlintStrength, _GlintStrength, _GlintStrength))) + _81;
    _719 = float4(_81.x, _81.y, _81.z, _719.w);
    _719.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    _220 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._719 = _719;
    return stage_output;
}
#elif PORT_FS == 4
float3 _WorldSpaceCameraPos;
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 unity_FogColor;
float4 unity_SpecCube0_HDR;
float4 _EyeWhite;
float4 _PupilColor;
float4 _OutlineStyle;
float4 _EyeBack;
float _PupilSize;
float _PupilOutlineTEST;
float _EyeBackSize;
float _FacingPower;
float _Smoothness;
float _Reflectivity;
float _ReflFresnel;
float4 _ReflectionTint;
float _Ambient;
float _Emission;
float _GlintStrength;
float _GlintSharpness;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;

TextureCube<float4> unity_SpecCube0;
SamplerState samplerunity_SpecCube0;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float vs_TEXCOORD2;
static float4 _667;

struct SPIRV_Cross_Output
{
    float4 _667 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static bool _175;
static float2 _186;
static float3 _217;
static float _226;
static float _230;
static float _235;
static bool _257;
static float4 _279;
static float4 _286;
static float4 _303;
static float3 _309;
static float3 _379;
static float3 _399;
static bool _521;
static bool2 _525;
static float3 _560;
static float3 _577;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = 0.5f < _GrahamNearFade.x;
    float2 _189;
    if (_175)
    {
        _189 = _GrahamNearFade.yz;
    }
    else
    {
        _189 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _186 = _189;
    _186.x = (-_186.y) + _186.x;
    _186.x = max(_186.x, 9.9999997473787516355514526367188e-05f);
    _217 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
    _226 = dot(_217, _217);
    _230 = sqrt(_226);
    _226 = rsqrt(_226);
    _235 = (-_186.y) + _230;
    _186.x = _235 / _186.x;
    _186.x = clamp(_186.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _186.x;
    _257 = _81.x < 0.0f;
    if ((int(_257) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _81.x = rsqrt(_81.x);
    float3 _283 = _81.xxx * vs_TEXCOORD1;
    _279 = float4(_283.x, _283.y, _283.z, _279.w);
    _286.x = _279.y * _279.y;
    _286.x = (_279.x * _279.x) + (-_286.x);
    _303 = _279.yzzx * _279.xyzz;
    _309.x = dot(unity_SHBr, _303);
    _309.y = dot(unity_SHBg, _303);
    _309.z = dot(unity_SHBb, _303);
    float3 _333 = (unity_SHC.xyz * _286.xxx) + _309;
    _286 = float4(_333.x, _333.y, _333.z, _286.w);
    _279.w = 1.0f;
    _303.x = dot(unity_SHAr, _279);
    _303.y = dot(unity_SHAg, _279);
    _303.z = dot(unity_SHAb, _279);
    float3 _356 = _286.xyz + _303.xyz;
    _286 = float4(_356.x, _356.y, _356.z, _286.w);
    _81 = (_286.xyz * _Ambient.xxx) + float3(float3(_Emission, _Emission, _Emission));
    _379 = _226.xxx * _217;
    _217 = (_217 * _226.xxx) + float3(0.0f, 0.550000011920928955078125f, 0.25f);
    _226 = dot(-_379, _279.xyz);
    _226 += _226;
    _399 = (_279.xyz * (-_226.xxx)) + (-_379);
    _226 = dot(_279.xyz, _379);
    _226 = clamp(_226, 0.0f, 1.0f);
    _226 = (-_226) + 1.0f;
    _230 = _Smoothness;
    _230 = clamp(_230, 0.0f, 1.0f);
    _230 = (-_230) + 1.0f;
    _230 *= 6.0f;
    _286 = unity_SpecCube0.SampleLevel(samplerunity_SpecCube0, _399, _230);
    _303.x = _286.w + (-1.0f);
    _303.x = (unity_SpecCube0_HDR.w * _303.x) + 1.0f;
    _303.x = log2(_303.x);
    _303.x *= unity_SpecCube0_HDR.y;
    _303.x = exp2(_303.x);
    _303.x *= unity_SpecCube0_HDR.x;
    float3 _472 = _286.xyz * _303.xxx;
    _303 = float4(_472.x, _472.y, _472.z, _303.w);
    float3 _481 = _303.xyz * _ReflectionTint.xyz;
    _303 = float4(_481.x, _481.y, _481.z, _303.w);
    _230 = _226 * _226;
    _230 = (_226 * _230) + (-1.0f);
    _226 = log2(_226);
    _226 *= _FacingPower;
    _226 = exp2(_226);
    _230 = (_ReflFresnel * _230) + 1.0f;
    _230 *= _Reflectivity;
    _379 = _230.xxx * _303.xyz;
    _230 = _PupilOutlineTEST + _PupilSize;
    _521 = _226 >= _230;
    float4 _527 = _226.xxxx;
    float4 _537 = float4(_PupilSize, _EyeBackSize, _PupilSize, _PupilSize);
    _525 = bool4(_527.x >= _537.x, _527.y >= _537.y, _527.z >= _537.z, _527.w >= _537.w).xy;
    _226 = _521 ? 0.0f : 1.0f;
    bool2 _547 = _525.x.xx;
    float2 _548 = float2(_547.x ? float2(0.0f, -0.0f).x : float2(1.0f, -1.0f).x, _547.y ? float2(0.0f, -0.0f).y : float2(1.0f, -1.0f).y);
    _399 = float3(_548.x, _399.y, _548.y);
    _230 = float(_525.y);
    _226 += _399.z;
    _226 = max(_226, 0.0f);
    _560 = (-_EyeWhite.xyz) + _EyeBack.xyz;
    _560 = (_230.xxx * _560) + _EyeWhite.xyz;
    _577 = (-_560) + _OutlineStyle.xyz;
    _560 = (_226.xxx * _577) + _560;
    _577 = (-_560) + _PupilColor.xyz;
    _399 = (_399.xxx * _577) + _560;
    _81 = (_399 * _81) + _379;
    _226 = dot(_217, _217);
    _226 = rsqrt(_226);
    _217 = _226.xxx * _217;
    _226 = dot(_279.xyz, _217);
    _226 = clamp(_226, 0.0f, 1.0f);
    _226 = log2(_226);
    _226 *= _GlintSharpness;
    _226 = exp2(_226);
    _81 = (_226.xxx * float3(float3(_GlintStrength, _GlintStrength, _GlintStrength))) + _81;
    _81 += (-unity_FogColor.xyz);
    _226 = vs_TEXCOORD2;
    _226 = clamp(_226, 0.0f, 1.0f);
    _81 = (_226.xxx * _81) + unity_FogColor.xyz;
    _667 = float4(_81.x, _81.y, _81.z, _667.w);
    _667.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._667 = _667;
    return stage_output;
}
#elif PORT_FS == 5
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 unity_FogColor;
float4 unity_SpecCube0_HDR;
float4 _EyeWhite;
float4 _PupilColor;
float4 _OutlineStyle;
float4 _EyeBack;
float _PupilSize;
float _PupilOutlineTEST;
float _EyeBackSize;
float _FacingPower;
float _Smoothness;
float _Reflectivity;
float _ReflFresnel;
float4 _ReflectionTint;
float _Ambient;
float _Emission;
float _GlintStrength;
float _GlintSharpness;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;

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

TextureCube<float4> unity_SpecCube0;
SamplerState samplerunity_SpecCube0;

static float4 gl_FragCoord;
static uint _221;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float vs_TEXCOORD2;
static float4 _732;

struct SPIRV_Cross_Output
{
    float4 _732 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static bool _175;
static float3 _185;
static uint _219;
static float4 _224;
static float _252;
static float _258;
static float _263;
static bool _285;
static float3 _314;
static float _343;
static float3 _352;
static float4 _376;
static float3 _386;
static float3 _473;
static float3 _499;
static float3 _542;
static bool2 _573;
static float3 _590;
static float3 _613;
static float3 _630;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = 0.5f < _GrahamNearFade.x;
    float2 _188;
    if (_175)
    {
        _188 = _GrahamNearFade.yz;
    }
    else
    {
        _188 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _185 = float3(_188.x, _188.y, _185.z);
    _185.x = (-_185.y) + _185.x;
    _185.x = max(_185.x, 9.9999997473787516355514526367188e-05f);
    _219 = _221;
    float3 _249 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[int(_219)];
    _224 = float4(_249.x, _249.y, _249.z, _224.w);
    _252 = dot(_224.xyz, _224.xyz);
    _258 = sqrt(_252);
    _252 = rsqrt(_252);
    _263 = (-_185.y) + _258;
    _185.x = _263 / _185.x;
    _185.x = clamp(_185.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _185.x;
    _285 = _81.x < 0.0f;
    if ((int(_285) * (-1)) != 0)
    {
        discard;
    }
    _81.x = _Smoothness;
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + 1.0f;
    _81.x *= 6.0f;
    _314 = _252.xxx * _224.xyz;
    _185 = (_224.xyz * _252.xxx) + float3(0.0f, 0.550000011920928955078125f, 0.25f);
    _224.x = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _224.x = rsqrt(_224.x);
    float3 _340 = _224.xxx * vs_TEXCOORD1;
    _224 = float4(_340.x, _340.y, _340.z, _224.w);
    _343 = dot(-_314, _224.xyz);
    _343 += _343;
    _352 = (_224.xyz * (-_343.xxx)) + (-_314);
    _314.x = dot(_224.xyz, _314);
    _314.x = clamp(_314.x, 0.0f, 1.0f);
    _314.x = (-_314.x) + 1.0f;
    _376 = unity_SpecCube0.SampleLevel(samplerunity_SpecCube0, _352, _81.x);
    _386.x = _376.w + (-1.0f);
    _386.x = (unity_SpecCube0_HDR.w * _386.x) + 1.0f;
    _386.x = log2(_386.x);
    _386.x *= unity_SpecCube0_HDR.y;
    _386.x = exp2(_386.x);
    _386.x *= unity_SpecCube0_HDR.x;
    _386 = _376.xyz * _386.xxx;
    _386 *= _ReflectionTint.xyz;
    _81.x = _314.x * _314.x;
    _81.x = (_314.x * _81.x) + (-1.0f);
    _314.x = log2(_314.x);
    _314.x *= _FacingPower;
    _314.x = exp2(_314.x);
    _81.x = (_ReflFresnel * _81.x) + 1.0f;
    _81.x *= _Reflectivity;
    _473 = _81.xxx * _386;
    _386.x = _224.y * _224.y;
    _386.x = (_224.x * _224.x) + (-_386.x);
    _376 = _224.yzzx * _224.xyzz;
    _499.x = dot(unity_SHBr, _376);
    _499.y = dot(unity_SHBg, _376);
    _499.z = dot(unity_SHBb, _376);
    _386 = (unity_SHC.xyz * _386.xxx) + _499;
    _224.w = 1.0f;
    _499.x = dot(unity_SHAr, _224);
    _499.y = dot(unity_SHAg, _224);
    _499.z = dot(unity_SHAb, _224);
    _386 += _499;
    _542 = (_386 * _Ambient.xxx) + float3(float3(_Emission, _Emission, _Emission));
    _81.x = _PupilOutlineTEST + _PupilSize;
    _285 = _314.x >= _81.x;
    float4 _584 = float4(_PupilSize, _EyeBackSize, _PupilSize, _PupilSize);
    _573 = bool4(_314.xxxx.x >= _584.x, _314.xxxx.y >= _584.y, _314.xxxx.z >= _584.z, _314.xxxx.w >= _584.w).xy;
    _81.x = _285 ? 0.0f : 1.0f;
    bool2 _596 = _573.x.xx;
    float2 _597 = float2(_596.x ? float2(0.0f, -0.0f).x : float2(1.0f, -1.0f).x, _596.y ? float2(0.0f, -0.0f).y : float2(1.0f, -1.0f).y);
    _590 = float3(_597.x, _590.y, _597.y);
    _258 = float(_573.y);
    _81.x += _590.z;
    _81.x = max(_81.x, 0.0f);
    _613 = (-_EyeWhite.xyz) + _EyeBack.xyz;
    _613 = (_258.xxx * _613) + _EyeWhite.xyz;
    _630 = (-_613) + _OutlineStyle.xyz;
    _613 = (_81.xxx * _630) + _613;
    _630 = (-_613) + _PupilColor.xyz;
    _590 = (_590.xxx * _630) + _613;
    _314 = (_590 * _542) + _473;
    _81.x = dot(_185, _185);
    _81.x = rsqrt(_81.x);
    _81 = _81.xxx * _185;
    _81.x = dot(_224.xyz, _81);
    _81.x = clamp(_81.x, 0.0f, 1.0f);
    _81.x = log2(_81.x);
    _81.x *= _GlintSharpness;
    _81.x = exp2(_81.x);
    _81 = (_81.xxx * float3(float3(_GlintStrength, _GlintStrength, _GlintStrength))) + _314;
    _81 += (-unity_FogColor.xyz);
    _252 = vs_TEXCOORD2;
    _252 = clamp(_252, 0.0f, 1.0f);
    _81 = (_252.xxx * _81) + unity_FogColor.xyz;
    _732 = float4(_81.x, _81.y, _81.z, _732.w);
    _732.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    _221 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._732 = _732;
    return stage_output;
}
#elif PORT_FS == 6
float3 _WorldSpaceCameraPos;
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 unity_FogColor;
float4 _EyeWhite;
float4 _PupilColor;
float4 _OutlineStyle;
float4 _EyeBack;
float _PupilSize;
float _PupilOutlineTEST;
float _EyeBackSize;
float _FacingPower;
float _Smoothness;
float _Reflectivity;
float _ReflFresnel;
float4 _ReflectionTint;
float _Ambient;
float _Emission;
float _GlintStrength;
float _GlintSharpness;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;

TextureCube<float4> _ReflectionCube;
SamplerState sampler_ReflectionCube;

static float4 gl_FragCoord;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float vs_TEXCOORD2;
static float4 _718;

struct SPIRV_Cross_Output
{
    float4 _718 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static bool _175;
static float2 _186;
static float3 _217;
static float _226;
static float _230;
static float _235;
static bool _257;
static float4 _279;
static float3 _286;
static float4 _303;
static float3 _309;
static float3 _373;
static float _403;
static float _406;
static float3 _421;
static float2 _474;
static float3 _562;
static float3 _614;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = 0.5f < _GrahamNearFade.x;
    float2 _189;
    if (_175)
    {
        _189 = _GrahamNearFade.yz;
    }
    else
    {
        _189 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _186 = _189;
    _186.x = (-_186.y) + _186.x;
    _186.x = max(_186.x, 9.9999997473787516355514526367188e-05f);
    _217 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
    _226 = dot(_217, _217);
    _230 = sqrt(_226);
    _226 = rsqrt(_226);
    _235 = (-_186.y) + _230;
    _186.x = _235 / _186.x;
    _186.x = clamp(_186.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _186.x;
    _257 = _81.x < 0.0f;
    if ((int(_257) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _81.x = rsqrt(_81.x);
    float3 _283 = _81.xxx * vs_TEXCOORD1;
    _279 = float4(_283.x, _283.y, _283.z, _279.w);
    _286.x = _279.y * _279.y;
    _286.x = (_279.x * _279.x) + (-_286.x);
    _303 = _279.yzzx * _279.xyzz;
    _309.x = dot(unity_SHBr, _303);
    _309.y = dot(unity_SHBg, _303);
    _309.z = dot(unity_SHBb, _303);
    _286 = (unity_SHC.xyz * _286.xxx) + _309;
    _279.w = 1.0f;
    _303.x = dot(unity_SHAr, _279);
    _303.y = dot(unity_SHAg, _279);
    _303.z = dot(unity_SHAb, _279);
    _286 += _303.xyz;
    _81 = (_286 * _Ambient.xxx) + float3(float3(_Emission, _Emission, _Emission));
    _373 = _226.xxx * _217;
    _217 = (_217 * _226.xxx) + float3(0.0f, 0.550000011920928955078125f, 0.25f);
    _226 = dot(_279.xyz, _373);
    _226 = clamp(_226, 0.0f, 1.0f);
    _226 = (-_226) + 1.0f;
    _230 = log2(_226);
    _230 *= _FacingPower;
    _230 = exp2(_230);
    _403 = ddx_coarse(_230);
    _406 = ddy_coarse(_230);
    _403 = abs(_403) + abs(_406);
    _403 = max(_403, 9.9999997473787516355514526367188e-05f);
    _406 = _PupilOutlineTEST + _PupilSize;
    _421.x = _403 + _406;
    _406 = (-_403) + _406;
    _421.x = (-_406) + _421.x;
    _406 = _230 + (-_406);
    _421.x = 1.0f / _421.x;
    _406 *= _421.x;
    _406 = clamp(_406, 0.0f, 1.0f);
    _421.x = (_406 * (-2.0f)) + 3.0f;
    _406 *= _406;
    _406 = ((-_421.x) * _406) + 1.0f;
    float2 _471 = _403.xx + float2(_PupilSize, _EyeBackSize);
    _421 = float3(_471.x, _471.y, _421.z);
    _474 = (-_403.xx) + float2(_PupilSize, _EyeBackSize);
    float2 _488 = (-_474) + _421.xy;
    _421 = float3(_488.x, _488.y, _421.z);
    _474 = _230.xx + (-_474);
    float2 _499 = 1.0f.xx / _421.xy;
    _421 = float3(_499.x, _499.y, _421.z);
    float2 _505 = _421.xy * _474;
    _421 = float3(_505.x, _505.y, _421.z);
    float2 _512 = clamp(_421.xy, 0.0f.xx, 1.0f.xx);
    _421 = float3(_512.x, _512.y, _421.z);
    _474 = (_421.xy * (-2.0f).xx) + 3.0f.xx;
    float2 _525 = _421.xy * _421.xy;
    _421 = float3(_525.x, _525.y, _421.z);
    _230 = ((-_474.x) * _421.x) + 1.0f;
    _403 = _421.y * _474.y;
    _406 = (-_230) + _406;
    _406 = clamp(_406, 0.0f, 1.0f);
    _421 = (-_EyeWhite.xyz) + _EyeBack.xyz;
    _421 = (_403.xxx * _421) + _EyeWhite.xyz;
    _562 = (-_421) + _OutlineStyle.xyz;
    _421 = (_406.xxx * _562) + _421;
    _562 = (-_421) + _PupilColor.xyz;
    _421 = (_230.xxx * _562) + _421;
    _230 = dot(-_373, _279.xyz);
    _230 += _230;
    _373 = (_279.xyz * (-_230.xxx)) + (-_373);
    _230 = _Smoothness;
    _230 = clamp(_230, 0.0f, 1.0f);
    _230 = (-_230) + 1.0f;
    _230 *= 6.0f;
    _614 = _ReflectionCube.SampleLevel(sampler_ReflectionCube, _373, _230).xyz;
    _286 = _614 * _ReflectionTint.xyz;
    _230 = _226 * _226;
    _226 = (_226 * _230) + (-1.0f);
    _226 = (_ReflFresnel * _226) + 1.0f;
    _226 *= _Reflectivity;
    _373 = _226.xxx * _286;
    _81 = (_421 * _81) + _373;
    _226 = dot(_217, _217);
    _226 = rsqrt(_226);
    _217 = _226.xxx * _217;
    _226 = dot(_279.xyz, _217);
    _226 = clamp(_226, 0.0f, 1.0f);
    _226 = log2(_226);
    _226 *= _GlintSharpness;
    _226 = exp2(_226);
    _81 = (_226.xxx * float3(float3(_GlintStrength, _GlintStrength, _GlintStrength))) + _81;
    _81 += (-unity_FogColor.xyz);
    _226 = vs_TEXCOORD2;
    _226 = clamp(_226, 0.0f, 1.0f);
    _81 = (_226.xxx * _81) + unity_FogColor.xyz;
    _718 = float4(_81.x, _81.y, _81.z, _718.w);
    _718.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._718 = _718;
    return stage_output;
}
#elif PORT_FS == 7
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 unity_FogColor;
float4 _EyeWhite;
float4 _PupilColor;
float4 _OutlineStyle;
float4 _EyeBack;
float _PupilSize;
float _PupilOutlineTEST;
float _EyeBackSize;
float _FacingPower;
float _Smoothness;
float _Reflectivity;
float _ReflFresnel;
float4 _ReflectionTint;
float _Ambient;
float _Emission;
float _GlintStrength;
float _GlintSharpness;
float _NearFadeStart;
float _NearFadeEnd;
float4 _GrahamNearFade;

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

TextureCube<float4> _ReflectionCube;
SamplerState sampler_ReflectionCube;

static float4 gl_FragCoord;
static uint _220;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float vs_TEXCOORD2;
static float4 _738;

struct SPIRV_Cross_Output
{
    float4 _738 : SV_Target0;
};

static float4 _29[16];
static float3 _81;
static bool2 _93;
static int2 _149;
static int _154;
static bool _175;
static float2 _186;
static uint _218;
static float3 _222;
static float _248;
static float _252;
static float _257;
static bool _279;
static float4 _301;
static float3 _308;
static float4 _325;
static float3 _331;
static float3 _394;
static float _423;
static float _426;
static float3 _441;
static float2 _494;
static float3 _582;
static float3 _634;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _29[0].x = 0.0f;
    _29[1].x = 8.0f;
    _29[2].x = 2.0f;
    _29[3].x = 10.0f;
    _29[4].x = 12.0f;
    _29[5].x = 4.0f;
    _29[6].x = 14.0f;
    _29[7].x = 6.0f;
    _29[8].x = 3.0f;
    _29[9].x = 11.0f;
    _29[10].x = 1.0f;
    _29[11].x = 9.0f;
    _29[12].x = 15.0f;
    _29[13].x = 7.0f;
    _29[14].x = 13.0f;
    _29[15].x = 5.0f;
    float2 _87 = _9.xy * 0.25f.xx;
    _81 = float3(_87.x, _87.y, _81.z);
    float4 _98 = -_81.xyxy;
    _93 = bool4(_81.xyxy.x >= _98.x, _81.xyxy.y >= _98.y, _81.xyxy.z >= _98.z, _81.xyxy.w >= _98.w).xy;
    float2 _105 = frac(abs(_81.xy));
    _81 = float3(_105.x, _105.y, _81.z);
    float3 _109 = _81;
    float _115;
    if (_93.x)
    {
        _115 = _81.x;
    }
    else
    {
        _115 = -_81.x;
    }
    _109.x = _115;
    float _129;
    if (_93.y)
    {
        _129 = _81.y;
    }
    else
    {
        _129 = -_81.y;
    }
    _109.y = _129;
    _81 = _109;
    float2 _144 = _81.xy * 4.0f.xx;
    _81 = float3(_144.x, _144.y, _81.z);
    _149 = int2(_81.xy);
    _154 = _149.y << 2;
    _149.x += _154;
    _81.x = _29[_149.x].x;
    _81.x = (_81.x * 0.0625f) + 0.03125f;
    _175 = 0.5f < _GrahamNearFade.x;
    float2 _189;
    if (_175)
    {
        _189 = _GrahamNearFade.yz;
    }
    else
    {
        _189 = float2(_NearFadeStart, _NearFadeEnd);
    }
    _186 = _189;
    _186.x = (-_186.y) + _186.x;
    _186.x = max(_186.x, 9.9999997473787516355514526367188e-05f);
    _218 = _220;
    _222 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[int(_218)];
    _248 = dot(_222, _222);
    _252 = sqrt(_248);
    _248 = rsqrt(_248);
    _257 = (-_186.y) + _252;
    _186.x = _257 / _186.x;
    _186.x = clamp(_186.x, 0.0f, 1.0f);
    _81.x = (-_81.x) + _186.x;
    _279 = _81.x < 0.0f;
    if ((int(_279) * (-1)) != 0)
    {
        discard;
    }
    _81.x = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _81.x = rsqrt(_81.x);
    float3 _305 = _81.xxx * vs_TEXCOORD1;
    _301 = float4(_305.x, _305.y, _305.z, _301.w);
    _308.x = _301.y * _301.y;
    _308.x = (_301.x * _301.x) + (-_308.x);
    _325 = _301.yzzx * _301.xyzz;
    _331.x = dot(unity_SHBr, _325);
    _331.y = dot(unity_SHBg, _325);
    _331.z = dot(unity_SHBb, _325);
    _308 = (unity_SHC.xyz * _308.xxx) + _331;
    _301.w = 1.0f;
    _325.x = dot(unity_SHAr, _301);
    _325.y = dot(unity_SHAg, _301);
    _325.z = dot(unity_SHAb, _301);
    _308 += _325.xyz;
    _81 = (_308 * _Ambient.xxx) + float3(float3(_Emission, _Emission, _Emission));
    _394 = _248.xxx * _222;
    _222 = (_222 * _248.xxx) + float3(0.0f, 0.550000011920928955078125f, 0.25f);
    _248 = dot(_301.xyz, _394);
    _248 = clamp(_248, 0.0f, 1.0f);
    _248 = (-_248) + 1.0f;
    _252 = log2(_248);
    _252 *= _FacingPower;
    _252 = exp2(_252);
    _423 = ddx_coarse(_252);
    _426 = ddy_coarse(_252);
    _423 = abs(_423) + abs(_426);
    _423 = max(_423, 9.9999997473787516355514526367188e-05f);
    _426 = _PupilOutlineTEST + _PupilSize;
    _441.x = _423 + _426;
    _426 = (-_423) + _426;
    _441.x = (-_426) + _441.x;
    _426 = _252 + (-_426);
    _441.x = 1.0f / _441.x;
    _426 *= _441.x;
    _426 = clamp(_426, 0.0f, 1.0f);
    _441.x = (_426 * (-2.0f)) + 3.0f;
    _426 *= _426;
    _426 = ((-_441.x) * _426) + 1.0f;
    float2 _491 = _423.xx + float2(_PupilSize, _EyeBackSize);
    _441 = float3(_491.x, _491.y, _441.z);
    _494 = (-_423.xx) + float2(_PupilSize, _EyeBackSize);
    float2 _508 = (-_494) + _441.xy;
    _441 = float3(_508.x, _508.y, _441.z);
    _494 = _252.xx + (-_494);
    float2 _519 = 1.0f.xx / _441.xy;
    _441 = float3(_519.x, _519.y, _441.z);
    float2 _525 = _441.xy * _494;
    _441 = float3(_525.x, _525.y, _441.z);
    float2 _532 = clamp(_441.xy, 0.0f.xx, 1.0f.xx);
    _441 = float3(_532.x, _532.y, _441.z);
    _494 = (_441.xy * (-2.0f).xx) + 3.0f.xx;
    float2 _545 = _441.xy * _441.xy;
    _441 = float3(_545.x, _545.y, _441.z);
    _252 = ((-_494.x) * _441.x) + 1.0f;
    _423 = _441.y * _494.y;
    _426 = (-_252) + _426;
    _426 = clamp(_426, 0.0f, 1.0f);
    _441 = (-_EyeWhite.xyz) + _EyeBack.xyz;
    _441 = (_423.xxx * _441) + _EyeWhite.xyz;
    _582 = (-_441) + _OutlineStyle.xyz;
    _441 = (_426.xxx * _582) + _441;
    _582 = (-_441) + _PupilColor.xyz;
    _441 = (_252.xxx * _582) + _441;
    _252 = dot(-_394, _301.xyz);
    _252 += _252;
    _394 = (_301.xyz * (-_252.xxx)) + (-_394);
    _252 = _Smoothness;
    _252 = clamp(_252, 0.0f, 1.0f);
    _252 = (-_252) + 1.0f;
    _252 *= 6.0f;
    _634 = _ReflectionCube.SampleLevel(sampler_ReflectionCube, _394, _252).xyz;
    _308 = _634 * _ReflectionTint.xyz;
    _252 = _248 * _248;
    _248 = (_248 * _252) + (-1.0f);
    _248 = (_ReflFresnel * _248) + 1.0f;
    _248 *= _Reflectivity;
    _394 = _248.xxx * _308;
    _81 = (_441 * _81) + _394;
    _248 = dot(_222, _222);
    _248 = rsqrt(_248);
    _222 = _248.xxx * _222;
    _248 = dot(_301.xyz, _222);
    _248 = clamp(_248, 0.0f, 1.0f);
    _248 = log2(_248);
    _248 *= _GlintSharpness;
    _248 = exp2(_248);
    _81 = (_248.xxx * float3(float3(_GlintStrength, _GlintStrength, _GlintStrength))) + _81;
    _81 += (-unity_FogColor.xyz);
    _248 = vs_TEXCOORD2;
    _248 = clamp(_248, 0.0f, 1.0f);
    _81 = (_248.xxx * _81) + unity_FogColor.xyz;
    _738 = float4(_81.x, _81.y, _81.z, _738.w);
    _738.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    _220 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._738 = _738;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
    // Fallback "Unlit/Color": not in this project
}
