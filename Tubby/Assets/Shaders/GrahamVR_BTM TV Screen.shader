// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/BTM TV Screen"
{
    Properties
    {
        _MainTex ("Feed", 2D) = "black" {}
        _Static ("Static", Range(0, 1)) = 1
        _Brightness ("Brightness", Range(0, 2)) = 1.0499999523162842
        _Scanlines ("Scanline Count", Float) = 220
        _ScanStrength ("Scanline Strength", Range(0, 1)) = 0.2199999988079071
        _Fringe ("Colour Fringe", Range(0, 0.009999999776482582)) = 0.0024999999441206455
        _Vignette ("Vignette", Range(0, 2)) = 0.8999999761581421
    }
    SubShader
    {
        Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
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
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 _MainTex_ST;
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _86;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _86 : TEXCOORD0;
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
    vs_TEXCOORD0 = (_86 * _MainTex_ST.xy) + _MainTex_ST.zw;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _86 = stage_input._86;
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
    float4 _MainTex_ST;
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
static float2 vs_TEXCOORD0;
static float2 _115;
static uint _126;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _115 : TEXCOORD0;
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
    vs_TEXCOORD0 = (_115 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _126 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _115 = stage_input._115;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _126;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float _Static;
float _Brightness;
float _Scanlines;
float _ScanStrength;
float _Fringe;
float _Vignette;

Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

static float2 vs_TEXCOORD0;
static float4 _452;

struct SPIRV_Cross_Output
{
    float4 _452 : SV_Target0;
};

static float4 _9;
static float _26;
static float4 _32;
static float4 _42;
static float4 _87;
static float _102;
static float _130;
static bool _152;
static float2 _199;
static float _214;
static bool _224;
static float3 _272;
static float _304;

void frag_inner()
{
    _9 = _Time.yyyy * float4(24.0f, 3.0f, 1.2999999523162841796875f, 7.309999942779541015625f);
    _26 = frac(_9.w);
    float2 _39 = _26.xx * float2(97.3000030517578125f, 57.09999847412109375f);
    _32 = float4(_39.x, _39.y, _32.z, _32.w);
    float3 _52 = vs_TEXCOORD0.yxy * float3(180.0f, 320.0f, 200.0f);
    _42 = float4(_52.x, _52.y, _52.z, _42.w);
    float3 _57 = floor(_42.xyz);
    _42 = float4(_57.x, _57.y, _57.z, _42.w);
    float2 _67 = (_42.yz * 0.731000006198883056640625f.xx) + _32.xy;
    _32 = float4(_67.x, _67.y, _32.z, _32.w);
    _26 = dot(_32.xy, float2(12.98980045318603515625f, 78.233001708984375f));
    _26 = sin(_26);
    _26 *= 43758.546875f;
    _26 = frac(_26);
    _32.w = _42.x;
    _87 = _Time.yyyy * float4(30.0f, 12.0f, 0.119999997317790985107421875f, 50.0f);
    float3 _99 = floor(_87.xyw);
    _32 = float4(_99.x, _99.y, _99.z, _32.w);
    _102 = (vs_TEXCOORD0.y * 0.60000002384185791015625f) + (-_87.z);
    _102 = frac(_102);
    _102 += (-0.5f);
    _102 = (-abs(_102)) + 0.07999999821186065673828125f;
    _102 *= 12.5f;
    _102 = max(_102, 0.0f);
    _130 = dot(_32.wx, float2(12.98980045318603515625f, 78.233001708984375f));
    _87.x = dot(_32.wy, float2(12.98980045318603515625f, 78.233001708984375f));
    _87.x = sin(_87.x);
    _87.x *= 43758.546875f;
    _87.x = frac(_87.x);
    _152 = _87.x >= 0.98500001430511474609375f;
    _87.x = _152 ? 0.60000002384185791015625f : 0.0f;
    _130 = sin(_130);
    _130 *= 43758.546875f;
    _130 = frac(_130);
    _130 *= 0.25f;
    _26 = (_26 * 0.85000002384185791015625f) + _130;
    _26 = _87.x + _26;
    _26 = min(_26, 1.0f);
    float2 _183 = floor(_9.xy);
    _87 = float4(_183.x, _183.y, _87.z, _87.w);
    _42.w = _87.x;
    _9.y = dot(_42.xw, float2(12.98980045318603515625f, 78.233001708984375f));
    float2 _195 = sin(_9.zy);
    _9 = float4(_195.x, _195.y, _9.z, _9.w);
    _199.x = _9.y * 43758.546875f;
    _199.x = frac(_199.x);
    _199.x += (-0.5f);
    _87.z = 7.0f;
    _214 = dot(_87.yz, float2(12.98980045318603515625f, 78.233001708984375f));
    _214 = sin(_214);
    _214 *= 43758.546875f;
    _214 = frac(_214);
    _224 = 0.930000007152557373046875f < _214;
    _199.y = _224 ? 0.01200000010430812835693359375f : 0.0f;
    _199 *= _Static.xx;
    _199.x = (_199.x * 0.02999999932944774627685546875f) + _199.y;
    _87.x = _199.x + vs_TEXCOORD0.x;
    _199.x = _Static * 0.0199999995529651641845703125f;
    _9.x = (_199.x * _9.x) + vs_TEXCOORD0.y;
    _87.y = frac(_9.x);
    _272.y = _MainTex.Sample(sampler_MainTex, _87.xy).y;
    _32.x = _Fringe;
    _32.y = 0.0f;
    _32.w = 3.0f;
    float2 _293 = _32.xy + _87.xy;
    _42 = float4(_293.x, _42.y, _293.y, _42.w);
    float2 _301 = (-_32.xy) + _87.xy;
    _32 = float4(_301.x, _301.y, _32.z, _32.w);
    _304 = dot(_32.zw, float2(12.98980045318603515625f, 78.233001708984375f));
    _304 = sin(_304);
    _304 *= 43758.546875f;
    _304 = frac(_304);
    _304 = (_304 * 0.02999999932944774627685546875f) + 0.9700000286102294921875f;
    _272.z = _MainTex.Sample(sampler_MainTex, _32.xy).z;
    _272.x = _MainTex.Sample(sampler_MainTex, _42.xz).x;
    float3 _337 = (_26.xxx * 0.89999997615814208984375f.xxx) + (-_272);
    _32 = float4(_337.x, _337.y, _32.z, _337.z);
    float3 _347 = (_Static.xxx * _32.xyw) + _272;
    _9 = float4(_347.x, _347.y, _347.z, _9.w);
    _26 = (_102 * (-2.0f)) + 3.0f;
    _32.x = _102 * _102;
    _26 *= _32.x;
    float3 _369 = (_26.xxx * 0.0599999986588954925537109375f.xxx) + _9.xyz;
    _9 = float4(_369.x, _369.y, _369.z, _9.w);
    _26 = vs_TEXCOORD0.y * _Scanlines;
    _26 *= 6.28318023681640625f;
    _26 = sin(_26);
    _26 = (_26 * 0.5f) + 0.5f;
    _26 = ((-_ScanStrength) * _26) + 1.0f;
    float3 _398 = _26.xxx * _9.xyz;
    _9 = float4(_398.x, _398.y, _398.z, _9.w);
    float3 _405 = _304.xxx * _9.xyz;
    _9 = float4(_405.x, _405.y, _405.z, _9.w);
    float2 _410 = vs_TEXCOORD0 + (-0.5f).xx;
    _32 = float4(_410.x, _410.y, _32.z, _32.w);
    _26 = dot(_32.xy, _32.xy);
    _26 = ((-_26) * _Vignette) + 1.0f;
    _26 = clamp(_26, 0.0f, 1.0f);
    float3 _431 = _26.xxx * _9.xyz;
    _9 = float4(_431.x, _431.y, _431.z, _9.w);
    float3 _448 = _9.xyz * float3(float3(_Brightness, _Brightness, _Brightness));
    _9 = float4(_448.x, _448.y, _448.z, _9.w);
    _452 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _452.w);
    _452.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._452 = _452;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
    // Fallback "Unlit/Texture": not in this project
}
