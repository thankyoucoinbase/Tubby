// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "Unlit/LIVLogo"
{
    Properties
    {
        _Texture ("Texture", 2D) = "white" {}
        _Color1 ("Color", Color) = (1, 1, 1, 1)
        _Color2 ("Color", Color) = (1, 1, 1, 1)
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
#elif PORT_IO == 2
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
#elif PORT_IO == 3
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
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 _Texture_ST;
};


static float4 gl_Position;
static float2 vs_TEXCOORD0;
static float2 _11;
static float4 _35;

struct SPIRV_Cross_Input
{
    float4 _35 : POSITION;
    float2 _11 : TEXCOORD0;
};

static float4 _33;
static float4 _62;

void vert_inner()
{
    vs_TEXCOORD0 = (_11 * _Texture_ST.xy) + _Texture_ST.zw;
    _33 = _35.yyyy * transpose(unity_ObjectToWorld)[1];
    _33 = (transpose(unity_ObjectToWorld)[0] * _35.xxxx) + _33;
    _33 = (transpose(unity_ObjectToWorld)[2] * _35.zzzz) + _33;
    _33 += transpose(unity_ObjectToWorld)[3];
    _62 = _33.yyyy * transpose(unity_MatrixVP)[1];
    _62 = (transpose(unity_MatrixVP)[0] * _33.xxxx) + _62;
    _62 = (transpose(unity_MatrixVP)[2] * _33.zzzz) + _62;
    gl_Position = (transpose(unity_MatrixVP)[3] * _33.wwww) + _62;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _35 = stage_input._35;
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
    float4 _Texture_ST;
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
static float4 _34;
static uint _126;

struct SPIRV_Cross_Input
{
    float4 _34 : POSITION;
    float2 _11 : TEXCOORD0;
};

static float4 _32;
static int _62;
static float4 _68;

void vert_inner()
{
    vs_TEXCOORD0 = (_11 * _Texture_ST.xy) + _Texture_ST.zw;
    _32 = _34.yyyy * transpose(unity_ObjectToWorld)[1];
    _32 = (transpose(unity_ObjectToWorld)[0] * _34.xxxx) + _32;
    _32 = (transpose(unity_ObjectToWorld)[2] * _34.zzzz) + _32;
    _32 += transpose(unity_ObjectToWorld)[3];
    _62 = int(gl_ViewID) << 2;
    _68 = _32.yyyy * transpose(unity_StereoMatrixVP[uint(_62 + 1) / 4u])[uint(_62 + 1) % 4u];
    _68 = (transpose(unity_StereoMatrixVP[uint(_62) / 4u])[uint(_62) % 4u] * _32.xxxx) + _68;
    _68 = (transpose(unity_StereoMatrixVP[uint(_62 + 2) / 4u])[uint(_62 + 2) % 4u] * _32.zzzz) + _68;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_62 + 3) / 4u])[uint(_62 + 3) % 4u] * _32.wwww) + _68;
    _126 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _34 = stage_input._34;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _126;
    return stage_output;
}
#elif PORT_VS == 2
cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float4 _Texture_ST;
};


static float4 gl_Position;
static float4 _11;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _132;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _132 : TEXCOORD0;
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
    _48.x = _9.z / _ProjectionParams.y;
    gl_Position = _9;
    _9.x = (-_48.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD1 = exp2(_9.x);
    vs_TEXCOORD0 = (_132 * _Texture_ST.xy) + _Texture_ST.zw;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _132 = stage_input._132;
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

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4 unity_FogParams;
    float4 _Texture_ST;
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
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _159;
static uint _170;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _159 : TEXCOORD0;
};

static float4 _9;
static int _48;
static float4 _54;
static float _105;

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
    _105 = _9.z / _ProjectionParams.y;
    gl_Position = _9;
    _9.x = (-_105) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD1 = exp2(_9.x);
    vs_TEXCOORD0 = (_159 * _Texture_ST.xy) + _Texture_ST.zw;
    _170 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _159 = stage_input._159;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = _170;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Color1;
float4 _Color2;

Texture2D<float4> _Texture;
SamplerState sampler_Texture;

static float2 vs_TEXCOORD0;
static float4 _47;

struct SPIRV_Cross_Output
{
    float4 _47 : SV_Target0;
};

static float _8;
static float4 _24;
static float4 _38;

void frag_inner()
{
    _8 = _Texture.Sample(sampler_Texture, vs_TEXCOORD0).x;
    _24 = (-_Color1) + _Color2;
    _38 = (_8.xxxx * _24) + _Color1;
    _47 = _38;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._47 = _47;
    return stage_output;
}
#elif PORT_FS == 1
float4 unity_FogColor;
float4 _Color1;
float4 _Color2;

Texture2D<float4> _Texture;
SamplerState sampler_Texture;

static float2 vs_TEXCOORD0;
static float vs_TEXCOORD1;
static float4 _77;

struct SPIRV_Cross_Output
{
    float4 _77 : SV_Target0;
};

static float _8;
static float4 _24;
static float4 _38;
static float _57;

void frag_inner()
{
    _8 = _Texture.Sample(sampler_Texture, vs_TEXCOORD0).x;
    _24 = (-_Color1) + _Color2;
    _38 = (_8.xxxx * _24) + _Color1;
    float3 _54 = _38.xyz + (-unity_FogColor.xyz);
    _24 = float4(_54.x, _54.y, _54.z, _24.w);
    _57 = vs_TEXCOORD1;
    _57 = clamp(_57, 0.0f, 1.0f);
    float3 _73 = (_57.xxx * _24.xyz) + unity_FogColor.xyz;
    _38 = float4(_73.x, _73.y, _73.z, _38.w);
    _77 = _38;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._77 = _77;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
