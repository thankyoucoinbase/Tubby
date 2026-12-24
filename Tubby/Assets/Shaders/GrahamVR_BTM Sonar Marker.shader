// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/BTM Sonar Marker"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 0, 1)
        _Fade ("Fade", Range(0, 1)) = 1
        _Fill ("Fill", Range(0, 1)) = 0.25
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.200000047683716
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay+10" "RenderType" = "Transparent" }
        Pass
        {
            Blend SrcAlpha One
            ColorMask RGBA
            ZTest Always
            ZWrite Off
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
#elif PORT_IO == 1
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
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
};


static float4 gl_Position;
static float4 _12;
static float3 _90;
static float3 vs_TEXCOORD0;
static float vs_TEXCOORD2;
static float3 vs_TEXCOORD1;

struct SPIRV_Cross_Input
{
    float4 _12 : POSITION;
    float3 _90 : NORMAL;
};

static float3 _9;
static float4 _58;
static float _112;

void vert_inner()
{
    _9 = _12.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _9 = (transpose(unity_ObjectToWorld)[0].xyz * _12.xxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2].xyz * _12.zzz) + _9;
    _9 = (transpose(unity_ObjectToWorld)[3].xyz * _12.www) + _9;
    _58 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _58 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _58;
    _58 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _58;
    gl_Position = _58 + transpose(unity_MatrixVP)[3];
    _58.x = dot(_90, transpose(unity_WorldToObject)[0].xyz);
    _58.y = dot(_90, transpose(unity_WorldToObject)[1].xyz);
    _58.z = dot(_90, transpose(unity_WorldToObject)[2].xyz);
    _112 = dot(_58.xyz, _58.xyz);
    _112 = rsqrt(_112);
    vs_TEXCOORD0 = _112.xxx * _58.xyz;
    vs_TEXCOORD2 = _9.y;
    _9 = (-_9) + _WorldSpaceCameraPos;
    _112 = dot(_9, _9);
    _112 = rsqrt(_112);
    vs_TEXCOORD1 = _112.xxx * _9;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _90 = stage_input._90;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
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
static float4 _12;
static float3 _118;
static float3 vs_TEXCOORD0;
static float vs_TEXCOORD2;
static float3 vs_TEXCOORD1;
static uint _181;

struct SPIRV_Cross_Input
{
    float4 _12 : POSITION;
    float3 _118 : NORMAL;
};

static float3 _9;
static int _57;
static float4 _64;
static float _139;
static uint _159;

void vert_inner()
{
    _9 = _12.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _9 = (transpose(unity_ObjectToWorld)[0].xyz * _12.xxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2].xyz * _12.zzz) + _9;
    _9 = (transpose(unity_ObjectToWorld)[3].xyz * _12.www) + _9;
    _57 = int(gl_ViewID) << 2;
    _64 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_57 + 1) / 4u])[uint(_57 + 1) % 4u];
    _64 = (transpose(unity_StereoMatrixVP[uint(_57) / 4u])[uint(_57) % 4u] * _9.xxxx) + _64;
    _64 = (transpose(unity_StereoMatrixVP[uint(_57 + 2) / 4u])[uint(_57 + 2) % 4u] * _9.zzzz) + _64;
    gl_Position = _64 + transpose(unity_StereoMatrixVP[uint(_57 + 3) / 4u])[uint(_57 + 3) % 4u];
    _64.x = dot(_118, transpose(unity_WorldToObject)[0].xyz);
    _64.y = dot(_118, transpose(unity_WorldToObject)[1].xyz);
    _64.z = dot(_118, transpose(unity_WorldToObject)[2].xyz);
    _139 = dot(_64.xyz, _64.xyz);
    _139 = rsqrt(_139);
    vs_TEXCOORD0 = _139.xxx * _64.xyz;
    vs_TEXCOORD2 = _9.y;
    _159 = gl_ViewID;
    _9 = (-_9) + unity_StereoWorldSpaceCameraPos[int(_159)];
    _139 = dot(_9, _9);
    _139 = rsqrt(_139);
    vs_TEXCOORD1 = _139.xxx * _9;
    _181 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _118 = stage_input._118;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = _181;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float4 _Color;
float _Fade;
float _Fill;
float _RimPower;


static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float vs_TEXCOORD2;
static float4 _130;

struct SPIRV_Cross_Output
{
    float4 _130 : SV_Target0;
};

static float3 _9;
static float _27;
static float3 _34;
static float _87;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _9.x = rsqrt(_9.x);
    _9 = _9.xxx * vs_TEXCOORD0;
    _27 = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _27 = rsqrt(_27);
    _34 = _27.xxx * vs_TEXCOORD1;
    _9.x = dot(_9, _34);
    _9.x = min(abs(_9.x), 1.0f);
    _9.x = (-_9.x) + 1.0f;
    _9.x = log2(_9.x);
    _9.x *= _RimPower;
    _9.x = exp2(_9.x);
    _9.x += _Fill;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _87 = _Time.y * 6.0f;
    _87 = (vs_TEXCOORD2 * 40.0f) + (-_87);
    _87 = sin(_87);
    _87 = (_87 * 0.1500000059604644775390625f) + 0.85000002384185791015625f;
    _9.x = _87 * _9.x;
    _9.x *= _Fade;
    _9.x *= _Color.w;
    _130.w = _9.x;
    float3 _141 = _Color.xyz * 1.5f.xxx;
    _130 = float4(_141.x, _141.y, _141.z, _130.w);
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._130 = _130;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
