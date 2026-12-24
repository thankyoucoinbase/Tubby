// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Christmas Glow"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 4)) = 0.8999999761581421
        _Falloff ("Falloff", Range(0.5, 6)) = 2.4000000953674316
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+10" "RenderType" = "Transparent" }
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
    float2 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 glstate_matrix_projection;
    float4x4 unity_MatrixV;
};


static float4 gl_Position;
static float4 _11;
static float2 _120;
static float2 _153;
static float2 vs_TEXCOORD0;
static float4 _200;
static float4 _201;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _153 : TEXCOORD0;
    float2 _120 : TEXCOORD1;
    float4 _201 : COLOR;
};

static float4 _9;
static float4 _49;
static float _93;
static float2 _116;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    float3 _56 = _9.yyy * transpose(unity_MatrixV)[1].xyz;
    _49 = float4(_56.x, _56.y, _56.z, _49.w);
    float3 _67 = (transpose(unity_MatrixV)[0].xyz * _9.xxx) + _49.xyz;
    _49 = float4(_67.x, _67.y, _67.z, _49.w);
    float3 _78 = (transpose(unity_MatrixV)[2].xyz * _9.zzz) + _49.xyz;
    _9 = float4(_78.x, _78.y, _78.z, _9.w);
    float3 _89 = (transpose(unity_MatrixV)[3].xyz * _9.www) + _9.xyz;
    _9 = float4(_89.x, _89.y, _89.z, _9.w);
    _93 = dot(_9.xyz, _9.xyz);
    _93 = sqrt(_93);
    _49.x = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _49.x = sqrt(_49.x);
    _116.x = _49.x * _120.x;
    _116.x = ((-_116.x) * 0.60000002384185791015625f) + _93;
    _93 = max(_93, 9.9999997473787516355514526367188e-05f);
    _116.x = max(_116.x, 0.0500000007450580596923828125f);
    _93 = _116.x / _93;
    float3 _150 = _93.xxx * _9.xyz;
    _9 = float4(_150.x, _150.y, _150.z, _9.w);
    _116 = _153 * _120.xx;
    float2 _164 = (_116 * _49.xx) + _9.xy;
    _9 = float4(_164.x, _164.y, _9.z, _9.w);
    _49 = _9.yyyy * transpose(glstate_matrix_projection)[1];
    _49 = (transpose(glstate_matrix_projection)[0] * _9.xxxx) + _49;
    _9 = (transpose(glstate_matrix_projection)[2] * _9.zzzz) + _49;
    gl_Position = _9 + transpose(glstate_matrix_projection)[3];
    vs_TEXCOORD0 = _153;
    _200 = _201;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _120 = stage_input._120;
    _153 = stage_input._153;
    _201 = stage_input._201;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _200;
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
    float4x4 unity_StereoMatrixP[2];
    float4x4 unity_StereoMatrixV[2];
    float4 _UnityStereoGlobals_m256[8];
    float4 _UnityStereoGlobals_m384[8];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 _UnityStereoGlobals_m1024[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float2 _40;
static float4 _49;
static float2 _183;
static float2 vs_TEXCOORD0;
static float4 _238;
static float4 _239;
static uint _242;

struct SPIRV_Cross_Input
{
    float4 _49 : POSITION;
    float2 _183 : TEXCOORD0;
    float2 _40 : TEXCOORD1;
    float4 _239 : COLOR;
};

static float2 _9;
static float3 _36;
static float4 _47;
static int _77;
static float4 _83;
static float _147;

void vert_inner()
{
    _9.x = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _9.x = sqrt(_9.x);
    _36.x = _9.x * _40.x;
    _47 = _49.yyyy * transpose(unity_ObjectToWorld)[1];
    _47 = (transpose(unity_ObjectToWorld)[0] * _49.xxxx) + _47;
    _47 = (transpose(unity_ObjectToWorld)[2] * _49.zzzz) + _47;
    _47 += transpose(unity_ObjectToWorld)[3];
    _77 = int(gl_ViewID) << 2;
    float3 _106 = _47.yyy * transpose(unity_StereoMatrixV[uint(_77 + 1) / 4u])[uint(_77 + 1) % 4u].xyz;
    _83 = float4(_106.x, _106.y, _106.z, _83.w);
    float3 _118 = (transpose(unity_StereoMatrixV[uint(_77) / 4u])[uint(_77) % 4u].xyz * _47.xxx) + _83.xyz;
    _83 = float4(_118.x, _118.y, _118.z, _83.w);
    float3 _131 = (transpose(unity_StereoMatrixV[uint(_77 + 2) / 4u])[uint(_77 + 2) % 4u].xyz * _47.zzz) + _83.xyz;
    _47 = float4(_131.x, _131.y, _131.z, _47.w);
    float3 _144 = (transpose(unity_StereoMatrixV[uint(_77 + 3) / 4u])[uint(_77 + 3) % 4u].xyz * _47.www) + _47.xyz;
    _47 = float4(_144.x, _144.y, _144.z, _47.w);
    _147 = dot(_47.xyz, _47.xyz);
    _147 = sqrt(_147);
    _36.x = ((-_36.x) * 0.60000002384185791015625f) + _147;
    _147 = max(_147, 9.9999997473787516355514526367188e-05f);
    _36.x = max(_36.x, 0.0500000007450580596923828125f);
    _36.x /= _147;
    float3 _180 = _36.xxx * _47.xyz;
    _47 = float4(_180.x, _180.y, _180.z, _47.w);
    float2 _187 = _183 * _40.xx;
    _36 = float3(_187.x, _36.y, _187.y);
    _9 = (_36.xz * _9.xx) + _47.xy;
    _83 = _9.yyyy * transpose(unity_StereoMatrixP[uint(_77 + 1) / 4u])[uint(_77 + 1) % 4u];
    _83 = (transpose(unity_StereoMatrixP[uint(_77) / 4u])[uint(_77) % 4u] * _9.xxxx) + _83;
    _47 = (transpose(unity_StereoMatrixP[uint(_77 + 2) / 4u])[uint(_77 + 2) % 4u] * _47.zzzz) + _83;
    gl_Position = _47 + transpose(unity_StereoMatrixP[uint(_77 + 3) / 4u])[uint(_77 + 3) % 4u];
    vs_TEXCOORD0 = _183;
    _238 = _239;
    _242 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _40 = stage_input._40;
    _49 = stage_input._49;
    _183 = stage_input._183;
    _239 = stage_input._239;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _238;
    stage_output.io_TEXCOORD2 = _242;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float _Intensity;
float _Falloff;


static float2 vs_TEXCOORD0;
static float4 _46;
static float4 _51;

struct SPIRV_Cross_Output
{
    float4 _46 : SV_Target0;
};

static float _8;
static float _24;

void frag_inner()
{
    _8 = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _8 = sqrt(_8);
    _8 = (-_8) + 1.0f;
    _8 = max(_8, 0.0f);
    _24 = log2(_8);
    _24 *= _Falloff;
    _24 = exp2(_24);
    _24 *= _Intensity;
    float3 _54 = _24.xxx * _51.xyz;
    _46 = float4(_54.x, _54.y, _54.z, _46.w);
    _46.w = 0.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    _51 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._46 = _46;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
