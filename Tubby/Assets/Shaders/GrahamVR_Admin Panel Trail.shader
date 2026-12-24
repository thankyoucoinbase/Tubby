// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Admin Panel Trail"
{
    Properties
    {
        _ColorA ("Palette A", Color) = (1, 0.25, 0.800000011920929, 1)
        _ColorB ("Palette B", Color) = (0.20000000298023224, 0.8999999761581421, 1, 1)
        _ColorC ("Palette C", Color) = (0.6000000238418579, 0.30000001192092896, 1, 1)
        _Rainbow ("Rainbow (1) or Palette (0)", Range(0, 1)) = 1
        _Speed ("Colour Speed", Float) = 0.3499999940395355
        _Bands ("Colour Bands Along Trail", Float) = 1.5
        _Intensity ("Brightness", Range(0, 4)) = 1.399999976158142
        _HotCore ("White-Hot Core", Range(0, 1)) = 0.30000001192092896
        _Softness ("Edge Softness", Range(0.05000000074505806, 1)) = 0.6000000238418579
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+30" "RenderType" = "Transparent" }
        Pass
        {
            Blend One One
            ColorMask RGBA
            ZTest LEqual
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
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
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
static float4 _82;
static float4 _83;
static float2 vs_TEXCOORD0;
static float2 _89;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float4 _83 : COLOR;
    float2 _89 : TEXCOORD0;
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
    _82 = _83;
    vs_TEXCOORD0 = _89;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _83 = stage_input._83;
    _89 = stage_input._89;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _82;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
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
static float4 _111;
static float4 _112;
static float2 vs_TEXCOORD0;
static float2 _118;
static uint _121;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float4 _112 : COLOR;
    float2 _118 : TEXCOORD0;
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
    _111 = _112;
    vs_TEXCOORD0 = _118;
    _121 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _112 = stage_input._112;
    _118 = stage_input._118;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _111;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = _121;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float4 _ColorA;
float4 _ColorB;
float4 _ColorC;
float _Rainbow;
float _Speed;
float _Bands;
float _Intensity;
float _HotCore;
float _Softness;


static float2 vs_TEXCOORD0;
static float4 _213;
static float4 _246;

struct SPIRV_Cross_Output
{
    float4 _246 : SV_Target0;
};

static float4 _9;
static float _42;
static float3 _88;
static float2 _94;
static float3 _105;
static float3 _125;
static float _179;

void frag_inner()
{
    _9.x = _Time.y * _Speed;
    _9.x = (vs_TEXCOORD0.x * _Bands) + (-_9.x);
    _42 = frac(_9.x);
    float3 _53 = _9.xxx + float3(0.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
    _9 = float4(_53.x, _9.y, _53.y, _53.z);
    float3 _58 = frac(_9.xzw);
    _9 = float4(_58.x, _9.y, _58.y, _58.z);
    float3 _68 = (_9.xzw * 6.0f.xxx) + (-3.0f).xxx;
    _9 = float4(_68.x, _9.y, _68.y, _68.z);
    float3 _76 = abs(_9.xzw) + (-1.0f).xxx;
    _9 = float4(_76.x, _9.y, _76.y, _76.z);
    float3 _84 = clamp(_9.xzw, 0.0f.xxx, 1.0f.xxx);
    _9 = float4(_84.x, _9.y, _84.y, _84.z);
    _88.x = _42 * 3.0f;
    _94 = (_42.xx * 3.0f.xx) + float2(-1.0f, -2.0f);
    _42 = min(_88.x, 1.0f);
    _105 = (-_ColorA.xyz) + _ColorB.xyz;
    _105 = (_42.xxx * _105) + _ColorA.xyz;
    _125 = (-_105) + _ColorC.xyz;
    _94.x = _94.x;
    _94.x = clamp(_94.x, 0.0f, 1.0f);
    _42 = max(_94.y, 0.0f);
    _88 = (_94.xxx * _125) + _105;
    _105 = (-_88) + _ColorA.xyz;
    _88 = (_42.xxx * _105) + _88;
    float3 _165 = _9.xzw + (-_88);
    _9 = float4(_165.x, _165.y, _165.z, _9.w);
    float3 _176 = (_Rainbow.xxx * _9.xyz) + _88;
    _9 = float4(_176.x, _176.y, _176.z, _9.w);
    _179 = (vs_TEXCOORD0.y * 2.0f) + (-1.0f);
    _179 = (-abs(_179)) + 1.0f;
    _88.x = 1.0f / _Softness;
    _179 *= _88.x;
    _179 = clamp(_179, 0.0f, 1.0f);
    _88.x = (_179 * (-2.0f)) + 3.0f;
    _179 *= _179;
    _179 *= _88.x;
    _179 *= _213.w;
    float3 _222 = _179.xxx * _9.xyz;
    _9 = float4(_222.x, _222.y, _222.z, _9.w);
    _179 *= _179;
    _179 *= _HotCore;
    float3 _242 = (_9.xyz * _Intensity.xxx) + _179.xxx;
    _9 = float4(_242.x, _242.y, _242.z, _9.w);
    _246 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _246.w);
    _246.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    _213 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._246 = _246;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
