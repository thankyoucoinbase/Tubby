// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Gore Blood Field"
{
    Properties
    {
        _MainTex ("Blood Height", 2D) = "black" {}
        _GoreNoiseTex ("Noise", 2D) = "gray" {}
        _Thin ("Thin Colour", Color) = (0.48399999737739563, 0.052000001072883606, 0.06499999761581421, 1)
        _Deep ("Deep Colour", Color) = (0.296999990940094, 0.01899999938905239, 0.026000000536441803, 1)
        _Fade ("Fade", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent-10" "RenderType" = "Transparent" }
        Pass
        {
            Tags { "LIGHTMODE" = "FORWARDBASE" }
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull Off
            Offset -1, -1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            // shipped 0.0: <no keywords>
            // shipped 0.0: STEREO_MULTIVIEW_ON
            #if defined(STEREO_MULTIVIEW_ON)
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
    float2 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    nointerpolation uint io_TEXCOORD5 : TEXCOORD5;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    nointerpolation uint io_TEXCOORD5 : TEXCOORD5;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_SHBr;
    float4 unity_SHBg;
    float4 unity_SHBb;
    float4 unity_SHC;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 _LightColor0;
};


static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _156;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _156 : TEXCOORD0;
};

static float4 _9;
static float4 _44;
static float4 _62;
static float _98;
static float3 _179;
static float4 _196;
static float3 _202;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _44 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _59 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_59.x, _59.y, _59.z, _9.w);
    _62 = _44.yyyy * transpose(unity_MatrixVP)[1];
    _62 = (transpose(unity_MatrixVP)[0] * _44.xxxx) + _62;
    _62 = (transpose(unity_MatrixVP)[2] * _44.zzzz) + _62;
    gl_Position = (transpose(unity_MatrixVP)[3] * _44.wwww) + _62;
    _98 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _98 = rsqrt(_98);
    float3 _113 = _98.xxx * transpose(unity_ObjectToWorld)[0].xyz;
    _44 = float4(_113.x, _113.y, _113.z, _44.w);
    vs_TEXCOORD3.x = dot(_9.xyz, _44.xyz);
    _98 = dot(transpose(unity_ObjectToWorld)[1].xyz, transpose(unity_ObjectToWorld)[1].xyz);
    _98 = rsqrt(_98);
    float3 _141 = _98.xxx * transpose(unity_ObjectToWorld)[1].xyz;
    _44 = float4(_141.x, _141.y, _141.z, _44.w);
    vs_TEXCOORD3.y = dot(_9.xyz, _44.xyz);
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD0 = _156;
    _9.x = dot(transpose(unity_ObjectToWorld)[2].xyz, transpose(unity_ObjectToWorld)[2].xyz);
    _9.x = rsqrt(_9.x);
    float3 _175 = _9.xxx * transpose(unity_ObjectToWorld)[2].xyz;
    _9 = float4(_175.x, _175.y, _175.z, _9.w);
    _179.x = _9.y * _9.y;
    _179.x = (_9.x * _9.x) + (-_179.x);
    _196 = _9.yzzx * _9.xyzz;
    _202.x = dot(unity_SHBr, _196);
    _202.y = dot(unity_SHBg, _196);
    _202.z = dot(unity_SHBb, _196);
    _179 = (unity_SHC.xyz * _179.xxx) + _202;
    _9.w = 1.0f;
    _202.x = dot(unity_SHAr, _9);
    _202.y = dot(unity_SHAg, _9);
    _202.z = dot(unity_SHAb, _9);
    _179 += _202;
    _98 = dot(_9.xyz, _WorldSpaceLightPos0.xyz);
    _98 = clamp(_98, 0.0f, 1.0f);
    vs_TEXCOORD4 = _9.xyz;
    float3 _272 = (_LightColor0.xyz * _98.xxx) + _179;
    _9 = float4(_272.x, _272.y, _272.z, _9.w);
    float3 _279 = max(_9.xyz, 0.14000000059604644775390625f.xxx);
    _9 = float4(_279.x, _279.y, _279.z, _9.w);
    vs_TEXCOORD2 = _9.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _156 = stage_input._156;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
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
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_SHBr;
    float4 unity_SHBg;
    float4 unity_SHBb;
    float4 unity_SHC;
    float4x4 unity_ObjectToWorld;
    float4 _LightColor0;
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
static float2 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _183;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD2;
static uint _312;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _183 : TEXCOORD0;
};

static float4 _9;
static float4 _43;
static int _62;
static float4 _68;
static float _125;
static float3 _206;
static float4 _223;
static float3 _229;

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
    _125 = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    _125 = rsqrt(_125);
    float3 _140 = _125.xxx * transpose(unity_ObjectToWorld)[0].xyz;
    _43 = float4(_140.x, _140.y, _140.z, _43.w);
    vs_TEXCOORD3.x = dot(_9.xyz, _43.xyz);
    _125 = dot(transpose(unity_ObjectToWorld)[1].xyz, transpose(unity_ObjectToWorld)[1].xyz);
    _125 = rsqrt(_125);
    float3 _168 = _125.xxx * transpose(unity_ObjectToWorld)[1].xyz;
    _43 = float4(_168.x, _168.y, _168.z, _43.w);
    vs_TEXCOORD3.y = dot(_9.xyz, _43.xyz);
    vs_TEXCOORD1 = _9.xyz;
    vs_TEXCOORD0 = _183;
    _9.x = dot(transpose(unity_ObjectToWorld)[2].xyz, transpose(unity_ObjectToWorld)[2].xyz);
    _9.x = rsqrt(_9.x);
    float3 _202 = _9.xxx * transpose(unity_ObjectToWorld)[2].xyz;
    _9 = float4(_202.x, _202.y, _202.z, _9.w);
    _206.x = _9.y * _9.y;
    _206.x = (_9.x * _9.x) + (-_206.x);
    _223 = _9.yzzx * _9.xyzz;
    _229.x = dot(unity_SHBr, _223);
    _229.y = dot(unity_SHBg, _223);
    _229.z = dot(unity_SHBb, _223);
    _206 = (unity_SHC.xyz * _206.xxx) + _229;
    _9.w = 1.0f;
    _229.x = dot(unity_SHAr, _9);
    _229.y = dot(unity_SHAg, _9);
    _229.z = dot(unity_SHAb, _9);
    _206 += _229;
    _125 = dot(_9.xyz, _WorldSpaceLightPos0.xyz);
    _125 = clamp(_125, 0.0f, 1.0f);
    vs_TEXCOORD4 = _9.xyz;
    float3 _298 = (_LightColor0.xyz * _125.xxx) + _206;
    _9 = float4(_298.x, _298.y, _298.z, _9.w);
    float3 _305 = max(_9.xyz, 0.14000000059604644775390625f.xxx);
    _9 = float4(_305.x, _305.y, _305.z, _9.w);
    vs_TEXCOORD2 = _9.xyz;
    _312 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _183 = stage_input._183;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD5 = _312;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float4 _WorldSpaceLightPos0;
float4 unity_SpecCube0_HDR;
float4 _LightColor0;
float4 _Thin;
float4 _Deep;
float _Fade;

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
TextureCube<float4> unity_SpecCube0;
SamplerState samplerunity_SpecCube0;

static float2 vs_TEXCOORD3;
static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD2;
static float4 _395;

struct SPIRV_Cross_Output
{
    float4 _395 : SV_Target0;
};

static float4 _9;
static float3 _21;
static float4 _31;
static float _50;
static float _59;
static bool _100;
static float3 _114;
static float _130;
static bool _144;
static float4 _176;
static float3 _194;
static float _203;
static float3 _209;
static bool _226;
static float3 _232;
static float3 _244;
static float3 _269;
static float4 _376;

void frag_inner()
{
    float2 _16 = vs_TEXCOORD3 * 0.7200000286102294921875f.xx;
    _9 = float4(_16.x, _16.y, _9.z, _9.w);
    _21 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xyz;
    float3 _36 = _21.yzx + (-0.5f).xxx;
    _31 = float4(_36.x, _36.y, _36.z, _31.w);
    float2 _46 = (_31.xy * 0.00999999977648258209228515625f.xx) + vs_TEXCOORD0;
    _9 = float4(_46.x, _46.y, _9.z, _9.w);
    _50 = _MainTex.Sample(sampler_MainTex, _9.xy).x;
    _59 = _50 + (-0.0500000007450580596923828125f);
    _9.x = (_31.z * 0.100000001490116119384765625f) + _50;
    float3 _77 = _9.xxx + float3(-0.20000000298023223876953125f, -0.23999999463558197021484375f, -0.23499999940395355224609375f);
    _9 = float4(_77.x, _9.y, _77.y, _77.z);
    float3 _86 = _9.xzw * float3(28.5714321136474609375f, 3.8461539745330810546875f, 15.38461208343505859375f);
    _9 = float4(_86.x, _9.y, _86.y, _86.z);
    float3 _95 = clamp(_9.xzw, 0.0f.xxx, 1.0f.xxx);
    _9 = float4(_95.x, _9.y, _95.y, _95.z);
    _100 = _59 < 0.0f;
    if ((int(_100) * (-1)) != 0)
    {
        discard;
    }
    _114 = (_9.xzw * (-2.0f).xxx) + 3.0f.xxx;
    float3 _127 = _9.xzw * _9.xzw;
    _9 = float4(_127.x, _127.y, _127.z, _9.w);
    _130 = (_114.x * _9.x) + (-0.00999999977648258209228515625f);
    float3 _141 = _9.xyz * _114;
    _9 = float4(_141.x, _141.y, _141.z, _9.w);
    _144 = _130 < 0.0f;
    if ((int(_144) * (-1)) != 0)
    {
        discard;
    }
    _114 = (-_Thin.xyz) + _Deep.xyz;
    _114 = (_9.yyy * _114) + _Thin.xyz;
    float3 _187 = (_9.zyy * float3(0.199999988079071044921875f, 0.5f, 0.10000002384185791015625f)) + float3(0.800000011920928955078125f, 0.5f, 0.89999997615814208984375f);
    _176 = float4(_187.x, _187.y, _187.z, _176.w);
    _114 *= _176.xxx;
    _194 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _203 = dot(_194, _194);
    _203 = rsqrt(_203);
    _209 = _203.xxx * _194;
    _194 = (_194 * _203.xxx) + _WorldSpaceLightPos0.xyz;
    _203 = dot(vs_TEXCOORD4, _209);
    _226 = _203 < 0.0f;
    _203 = _226 ? (-1.0f) : 1.0f;
    _232 = _203.xxx * vs_TEXCOORD4;
    _203 = dot(-_209, _232);
    _203 += _203;
    _244 = (_232 * (-_203.xxx)) + (-_209);
    _203 = dot(_232, _209);
    _203 = clamp(_203, 0.0f, 1.0f);
    _203 = (-_203) + 1.0f;
    _31 = unity_SpecCube0.SampleLevel(samplerunity_SpecCube0, _244, 1.5f);
    _269.x = _31.w + (-1.0f);
    _269.x = (unity_SpecCube0_HDR.w * _269.x) + 1.0f;
    _269.x = log2(_269.x);
    _269.x *= unity_SpecCube0_HDR.y;
    _269.x = exp2(_269.x);
    _269.x *= unity_SpecCube0_HDR.x;
    _269 = _31.xyz * _269.xxx;
    _130 = _203 * _203;
    _130 *= _130;
    _203 = _130 * _203;
    _203 = (_203 * 0.449999988079071044921875f) + 0.02500000037252902984619140625f;
    _209 = _203.xxx * _269;
    float3 _331 = _176.yyy * _209;
    _176 = float4(_331.x, _331.y, _176.z, _331.z);
    _114 = (_114 * vs_TEXCOORD2) + _176.xyw;
    _203 = dot(_194, _194);
    _203 = rsqrt(_203);
    float3 _349 = _203.xxx * _194;
    _176 = float4(_349.x, _349.y, _176.z, _349.z);
    _203 = dot(_232, _176.xyw);
    _203 = clamp(_203, 0.0f, 1.0f);
    _203 = log2(_203);
    _203 *= 600.0f;
    _203 = exp2(_203);
    _59 = _9.y * _203;
    _9.x *= _Fade;
    _376.w = _176.z * _9.x;
    float3 _391 = (_LightColor0.xyz * _59.xxx) + _114;
    _376 = float4(_391.x, _391.y, _391.z, _376.w);
    _395 = _376;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD3 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._395 = _395;
    return stage_output;
}
#elif PORT_FS == 1
float4 _WorldSpaceLightPos0;
float4 unity_SpecCube0_HDR;
float4 _LightColor0;
float4 _Thin;
float4 _Deep;
float _Fade;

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

Texture2D<float4> _GoreNoiseTex;
SamplerState sampler_GoreNoiseTex;
Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
TextureCube<float4> unity_SpecCube0;
SamplerState samplerunity_SpecCube0;

static float2 vs_TEXCOORD3;
static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD4;
static float3 vs_TEXCOORD2;
static float4 _409;

struct SPIRV_Cross_Output
{
    float4 _409 : SV_Target0;
};

static float4 _9;
static float3 _21;
static float4 _31;
static float _50;
static float _59;
static bool _100;
static float3 _114;
static float _130;
static bool _144;
static float4 _176;
static float3 _194;
static float _218;
static float3 _224;
static bool _241;
static float3 _247;
static float3 _259;
static float3 _284;
static float4 _390;

void frag_inner()
{
    float2 _16 = vs_TEXCOORD3 * 0.7200000286102294921875f.xx;
    _9 = float4(_16.x, _16.y, _9.z, _9.w);
    _21 = _GoreNoiseTex.Sample(sampler_GoreNoiseTex, _9.xy).xyz;
    float3 _36 = _21.yzx + (-0.5f).xxx;
    _31 = float4(_36.x, _36.y, _36.z, _31.w);
    float2 _46 = (_31.xy * 0.00999999977648258209228515625f.xx) + vs_TEXCOORD0;
    _9 = float4(_46.x, _46.y, _9.z, _9.w);
    _50 = _MainTex.Sample(sampler_MainTex, _9.xy).x;
    _59 = _50 + (-0.0500000007450580596923828125f);
    _9.x = (_31.z * 0.100000001490116119384765625f) + _50;
    float3 _77 = _9.xxx + float3(-0.20000000298023223876953125f, -0.23999999463558197021484375f, -0.23499999940395355224609375f);
    _9 = float4(_77.x, _9.y, _77.y, _77.z);
    float3 _86 = _9.xzw * float3(28.5714321136474609375f, 3.8461539745330810546875f, 15.38461208343505859375f);
    _9 = float4(_86.x, _9.y, _86.y, _86.z);
    float3 _95 = clamp(_9.xzw, 0.0f.xxx, 1.0f.xxx);
    _9 = float4(_95.x, _9.y, _95.y, _95.z);
    _100 = _59 < 0.0f;
    if ((int(_100) * (-1)) != 0)
    {
        discard;
    }
    _114 = (_9.xzw * (-2.0f).xxx) + 3.0f.xxx;
    float3 _127 = _9.xzw * _9.xzw;
    _9 = float4(_127.x, _127.y, _127.z, _9.w);
    _130 = (_114.x * _9.x) + (-0.00999999977648258209228515625f);
    float3 _141 = _9.xyz * _114;
    _9 = float4(_141.x, _141.y, _141.z, _9.w);
    _144 = _130 < 0.0f;
    if ((int(_144) * (-1)) != 0)
    {
        discard;
    }
    _114 = (-_Thin.xyz) + _Deep.xyz;
    _114 = (_9.yyy * _114) + _Thin.xyz;
    float3 _187 = (_9.zyy * float3(0.199999988079071044921875f, 0.5f, 0.10000002384185791015625f)) + float3(0.800000011920928955078125f, 0.5f, 0.89999997615814208984375f);
    _176 = float4(_187.x, _187.y, _187.z, _176.w);
    _114 *= _176.xxx;
    _194 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[0];
    _218 = dot(_194, _194);
    _218 = rsqrt(_218);
    _224 = _218.xxx * _194;
    _194 = (_194 * _218.xxx) + _WorldSpaceLightPos0.xyz;
    _218 = dot(vs_TEXCOORD4, _224);
    _241 = _218 < 0.0f;
    _218 = _241 ? (-1.0f) : 1.0f;
    _247 = _218.xxx * vs_TEXCOORD4;
    _218 = dot(-_224, _247);
    _218 += _218;
    _259 = (_247 * (-_218.xxx)) + (-_224);
    _218 = dot(_247, _224);
    _218 = clamp(_218, 0.0f, 1.0f);
    _218 = (-_218) + 1.0f;
    _31 = unity_SpecCube0.SampleLevel(samplerunity_SpecCube0, _259, 1.5f);
    _284.x = _31.w + (-1.0f);
    _284.x = (unity_SpecCube0_HDR.w * _284.x) + 1.0f;
    _284.x = log2(_284.x);
    _284.x *= unity_SpecCube0_HDR.y;
    _284.x = exp2(_284.x);
    _284.x *= unity_SpecCube0_HDR.x;
    _284 = _31.xyz * _284.xxx;
    _130 = _218 * _218;
    _130 *= _130;
    _218 = _130 * _218;
    _218 = (_218 * 0.449999988079071044921875f) + 0.02500000037252902984619140625f;
    _224 = _218.xxx * _284;
    float3 _345 = _176.yyy * _224;
    _176 = float4(_345.x, _345.y, _176.z, _345.z);
    _114 = (_114 * vs_TEXCOORD2) + _176.xyw;
    _218 = dot(_194, _194);
    _218 = rsqrt(_218);
    float3 _363 = _218.xxx * _194;
    _176 = float4(_363.x, _363.y, _176.z, _363.z);
    _218 = dot(_247, _176.xyw);
    _218 = clamp(_218, 0.0f, 1.0f);
    _218 = log2(_218);
    _218 *= 600.0f;
    _218 = exp2(_218);
    _59 = _9.y * _218;
    _9.x *= _Fade;
    _390.w = _176.z * _9.x;
    float3 _405 = (_LightColor0.xyz * _59.xxx) + _114;
    _390 = float4(_405.x, _405.y, _405.z, _390.w);
    _409 = _390;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD3 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._409 = _409;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
