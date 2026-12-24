// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/HollowWall"
{
    Properties
    {
        _SkyTex ("Sky Cubemap", Cube) = "" {}
        _SkyIntensity ("SkyIntensity", Range(0, 5)) = 1
        _Size ("Size", Float) = 1
        _T ("Time", Float) = 1
        _Distortion ("Distortion", Range(-50, 50)) = 0
        _GroundTex ("Ground Texture", 2D) = "white" {}
        _GroundY ("Ground Y (world)", Float) = 0
        _GroundScale ("Ground Scale (tiling)", Float) = 0.10000000149011612
        _GroundTint ("Ground Tint (RGBA)", Color) = (1, 1, 1, 1)
        _GroundFadeDist ("Ground Fade Distance", Float) = 100
        [Header(Rain)] _RainAmount ("Rain Amount", Range(0, 1)) = 1
        [Header(Snow)] _SnowAmount ("Snow Amount", Range(0, 1)) = 1
        _SnowColor ("Snow Colour", Color) = (0.7799999713897705, 0.8600000143051147, 1, 1)
        _SnowBright ("Flake Brightness", Range(0, 2)) = 0.6000000238418579
        _SnowHazeColor ("Haze Colour", Color) = (0.20000000298023224, 0.25999999046325684, 0.4000000059604645, 1)
        _SnowDensity ("Snow Density", Range(0, 1)) = 0.1599999964237213
        _SnowCell ("Flake Spacing (metres)", Range(0.5, 6)) = 2.4000000953674316
        _SnowFlakeSize ("Flake Size (metres)", Range(0.019999999552965164, 0.5)) = 0.10000000149011612
        _SnowSpeed ("Fall Speed (m/s)", Range(0, 6)) = 1.7999999523162842
        _SnowWind ("Wind (sideways drift)", Range(-2, 2)) = 0.15000000596046448
        _SnowWobble ("Flutter", Range(0, 1)) = 0.5
        _SnowHaze ("Haze on horizon", Range(0, 1)) = 0.25
        _SnowCenter ("Snow Centre (world, middle of the map)", Vector) = (70.5, 0, 6.75, 0)
        _SnowNear ("Nearest Snow Ring Radius (outside the wall)", Float) = 45
        _SnowRingStep ("Ring Spacing (metres)", Float) = 25
        _SnowFadeDist ("Snow Fade Distance", Float) = 160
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
            #define PORT_FS 3
            #define PORT_IO 1
            #elif defined(FOG_EXP2)
            #define PORT_VS 2
            #define PORT_FS 2
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON)
            #define PORT_VS 1
            #define PORT_FS 1
            #define PORT_IO 0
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
    float3 io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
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
static float2 vs_TEXCOORD0;
static float2 _11;
static float4 _17;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _17 : POSITION;
    float2 _11 : TEXCOORD0;
};

static float4 _15;
static float4 _49;

void vert_inner()
{
    vs_TEXCOORD0 = _11;
    _15 = _17.yyyy * transpose(unity_ObjectToWorld)[1];
    _15 = (transpose(unity_ObjectToWorld)[0] * _17.xxxx) + _15;
    _15 = (transpose(unity_ObjectToWorld)[2] * _17.zzzz) + _15;
    _49 = _15 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD2 = (transpose(unity_ObjectToWorld)[3].xyz * _17.www) + _15.xyz;
    _15 = _49.yyyy * transpose(unity_MatrixVP)[1];
    _15 = (transpose(unity_MatrixVP)[0] * _49.xxxx) + _15;
    _15 = (transpose(unity_MatrixVP)[2] * _49.zzzz) + _15;
    gl_Position = (transpose(unity_MatrixVP)[3] * _49.wwww) + _15;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _17 = stage_input._17;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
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
    float4x4 unity_StereoCameraToWorld[2];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float2 vs_TEXCOORD0;
static float2 _11;
static float4 _17;
static float3 vs_TEXCOORD2;

struct SPIRV_Cross_Input
{
    float4 _17 : POSITION;
    float2 _11 : TEXCOORD0;
};

static float4 _15;
static float4 _48;
static int _67;
static float4 _73;

void vert_inner()
{
    vs_TEXCOORD0 = _11;
    _15 = _17.yyyy * transpose(unity_ObjectToWorld)[1];
    _15 = (transpose(unity_ObjectToWorld)[0] * _17.xxxx) + _15;
    _15 = (transpose(unity_ObjectToWorld)[2] * _17.zzzz) + _15;
    _48 = _15 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD2 = (transpose(unity_ObjectToWorld)[3].xyz * _17.www) + _15.xyz;
    _67 = int(gl_ViewID) << 2;
    _73 = _48.yyyy * transpose(unity_StereoMatrixVP[uint(_67 + 1) / 4u])[uint(_67 + 1) % 4u];
    _73 = (transpose(unity_StereoMatrixVP[uint(_67) / 4u])[uint(_67) % 4u] * _48.xxxx) + _73;
    _73 = (transpose(unity_StereoMatrixVP[uint(_67 + 2) / 4u])[uint(_67 + 2) % 4u] * _48.zzzz) + _73;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_67 + 3) / 4u])[uint(_67 + 3) % 4u] * _48.wwww) + _73;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _17 = stage_input._17;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    return stage_output;
}
#elif PORT_VS == 2
cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
};


static float4 gl_Position;
static float4 _11;
static float3 vs_TEXCOORD2;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _144;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _144 : TEXCOORD0;
};

static float4 _9;
static float4 _43;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _43 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD2 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = _43.yyyy * transpose(unity_MatrixVP)[1];
    _9 = (transpose(unity_MatrixVP)[0] * _43.xxxx) + _9;
    _9 = (transpose(unity_MatrixVP)[2] * _43.zzzz) + _9;
    _9 = (transpose(unity_MatrixVP)[3] * _43.wwww) + _9;
    _43.x = _9.z / _ProjectionParams.y;
    gl_Position = _9;
    _9.x = (-_43.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD1 = exp2(_9.x);
    vs_TEXCOORD0 = _144;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _144 = stage_input._144;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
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
    float4x4 unity_StereoCameraToWorld[2];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _11;
static float3 vs_TEXCOORD2;
static float vs_TEXCOORD1;
static float2 vs_TEXCOORD0;
static float2 _172;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _172 : TEXCOORD0;
};

static float4 _9;
static float4 _42;
static int _61;
static float4 _67;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _42 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD2 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _61 = int(gl_ViewID) << 2;
    _67 = _42.yyyy * transpose(unity_StereoMatrixVP[uint(_61 + 1) / 4u])[uint(_61 + 1) % 4u];
    _67 = (transpose(unity_StereoMatrixVP[uint(_61) / 4u])[uint(_61) % 4u] * _42.xxxx) + _67;
    _67 = (transpose(unity_StereoMatrixVP[uint(_61 + 2) / 4u])[uint(_61 + 2) % 4u] * _42.zzzz) + _67;
    _9 = (transpose(unity_StereoMatrixVP[uint(_61 + 3) / 4u])[uint(_61 + 3) % 4u] * _42.wwww) + _67;
    _42.x = _9.z / _ProjectionParams.y;
    gl_Position = _9;
    _9.x = (-_42.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD1 = exp2(_9.x);
    vs_TEXCOORD0 = _172;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _172 = stage_input._172;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float3 _WorldSpaceCameraPos;
float4x4 unity_CameraToWorld;
float _Size;
float _T;
float _Distortion;
float _SkyIntensity;
float _GroundY;
float _GroundScale;
float4 _GroundTint;
float _GroundFadeDist;
float _RainAmount;
float _SnowAmount;
float _SnowDensity;
float _SnowCell;
float _SnowNear;
float _SnowRingStep;
float _SnowFadeDist;
float _SnowFlakeSize;
float _SnowSpeed;
float _SnowWind;
float _SnowWobble;
float _SnowHaze;
float4 _SnowColor;
float4 _SnowCenter;
float4 _SnowHazeColor;
float _SnowBright;
float _GW_RainOff;
float _GW_SnowOff;

TextureCube<float4> _SkyTex;
SamplerState sampler_SkyTex;
Texture2D<float4> _GroundTex;
SamplerState sampler_GroundTex;

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float4 _2680;

struct SPIRV_Cross_Output
{
    float4 _2680 : SV_Target0;
};

static float4 _9;
static bool _37;
static float4 _92;
static float3 _107;
static float3 _113;
static float _134;
static float _174;
static float _203;
static float _283;
static float4 _308;
static float _408;
static float2 _502;
static float4 _576;
static float4 _628;
static float4 _653;
static bool _703;
static bool _709;
static float4 _831;
static float3 _919;
static bool _949;
static float _956;
static float4 _961;
static bool _990;
static bool _1009;
static float _1024;
static float3 _1031;
static bool _1047;
static float3 _1082;
static float _1091;
static float _1111;
static bool _1136;
static bool _1158;
static bool _1184;
static float _1216;
static float _1235;
static float4 _1264;
static float3 _1306;
static bool _1596;
static bool _1625;
static float3 _1662;
static float _1687;
static bool _1713;
static bool _1735;
static float3 _1873;
static float _2098;
static bool _2137;
static bool _2189;
static bool _2308;
static bool _2313;
static float _2340;
static float _2356;

void frag_inner()
{
    _9.x = _Time.y + _T;
    _9.x *= 0.0001388888922519981861114501953125f;
    _37 = _9.x >= (-_9.x);
    _9.x = frac(abs(_9.x));
    float _51;
    if (_37)
    {
        _51 = _9.x;
    }
    else
    {
        _51 = -_9.x;
    }
    _9.x = _51;
    float2 _70 = vs_TEXCOORD0 * _Size.xx;
    _9 = float4(_9.x, _70.x, _70.y, _9.w);
    float3 _79 = _9.xyx * float3(7200.0f, 2.0f, 1800.0f);
    _9 = float4(_79.x, _79.y, _9.z, _79.z);
    _9.z = (_9.z * 1.0f) + _9.w;
    float3 _95 = frac(_9.yzz);
    _92 = float4(_95.x, _95.y, _95.z, _92.w);
    float3 _103 = _92.xyz + float3(-0.5f, -0.5f, -1.0f);
    _92 = float4(_103.x, _103.y, _103.z, _92.w);
    float2 _110 = floor(_9.yz);
    _107 = float3(_110.x, _110.y, _107.z);
    float2 _119 = _107.xy * float2(123.339996337890625f, 345.45001220703125f);
    _113 = float3(_119.x, _119.y, _113.z);
    float2 _124 = frac(_113.xy);
    _113 = float3(_124.x, _124.y, _113.z);
    float2 _131 = _113.xy + 34.345001220703125f.xx;
    _107 = float3(_131.x, _131.y, _107.z);
    _134 = dot(_113.xy, _107.xy);
    float2 _144 = _134.xx + _113.xy;
    _113 = float3(_144.x, _144.y, _113.z);
    _113.x = _113.y * _113.x;
    _113.x = frac(_113.x);
    _9.x = (_113.x * 6.283100128173828125f) + _9.x;
    _113.x += (-0.5f);
    _113.x *= 0.800000011920928955078125f;
    _174 = (-abs(_113.x)) + 0.4000000059604644775390625f;
    float2 _186 = vs_TEXCOORD0.yy * float2(30.0f, 10.0f);
    _107 = float3(_186.x, _186.y, _107.z);
    float2 _191 = sin(_107.xy);
    _107 = float3(_191.x, _191.y, _107.z);
    _174 *= _107.x;
    _134 = _107.y * _107.y;
    _203 = _134 * _134;
    _134 *= _203;
    _174 = _134 * _174;
    _107.x = (_174 * 0.449999988079071044921875f) + _113.x;
    _113.x = sin(_9.x);
    _113.x = (_113.x * 0.5f) + _9.x;
    _113.x = sin(-_113.x);
    _174 = _92.x + (-_107.x);
    _174 *= _174;
    _107.y = (_113.x * 0.449999988079071044921875f) + (-_174);
    float2 _258 = _92.xy + (-_107.xy);
    _113 = float3(_258.x, _258.y, _113.z);
    float2 _264 = _113.xy * float2(0.5f, 1.0f);
    _113 = float3(_264.x, _113.y, _264.y);
    _203 = dot(_113.xz, _113.xz);
    _203 = sqrt(_203);
    _203 += (-0.0500000007450580596923828125f);
    _203 *= (-49.999996185302734375f);
    _203 = clamp(_203, 0.0f, 1.0f);
    _283 = (_203 * (-2.0f)) + 3.0f;
    _203 *= _203;
    _203 *= _283;
    _107.z = _9.x * 0.25f;
    float2 _305 = _92.xy + (-_107.xz);
    _92 = float4(_305.x, _305.y, _92.z, _92.w);
    float2 _313 = _92.xy * float2(0.5f, 8.0f);
    _308 = float4(_313.x, _313.y, _308.z, _308.w);
    _9.x = frac(_308.y);
    _9.x += (-0.5f);
    _308.z = _9.x * 0.125f;
    _9.x = dot(_308.xz, _308.xz);
    _9.x = sqrt(_9.x);
    _9.x += (-0.02999999932944774627685546875f);
    _9.x *= (-50.0f);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _92.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _92.x;
    _174 = (_113.y * 1.0f) + 0.0500000007450580596923828125f;
    _174 *= 10.0f;
    _174 = clamp(_174, 0.0f, 1.0f);
    _92.x = (_174 * (-2.0f)) + 3.0f;
    _174 *= _174;
    _174 *= _92.x;
    _92.x = _107.y + (-0.5f);
    _92.x = 1.0f / _92.x;
    _92.x *= _92.z;
    _92.x = min(_92.x, 1.0f);
    _408 = (_92.x * (-2.0f)) + 3.0f;
    _92.x *= _92.x;
    _92.x *= _408;
    _174 *= _92.x;
    _9.x = _174 * _9.x;
    _92.x = abs(_113.x) + (-0.0500000007450580596923828125f);
    _92.x *= (-99.9999847412109375f);
    _92.x = clamp(_92.x, 0.0f, 1.0f);
    _408 = (_92.x * (-2.0f)) + 3.0f;
    _92.x *= _92.x;
    _92.x *= _408;
    _174 *= _92.x;
    float2 _472 = float2(_GW_RainOff, _GW_SnowOff);
    _92 = float4(_472.x, _472.y, _92.z, _92.w);
    float2 _479 = clamp(_92.xy, 0.0f.xx, 1.0f.xx);
    _92 = float4(_479.x, _479.y, _92.z, _92.w);
    float2 _486 = (-_92.xy) + 1.0f.xx;
    _92 = float4(_486.x, _486.y, _92.z, _92.w);
    float2 _498 = _92.xy * float2(_RainAmount, _SnowAmount);
    _92 = float4(_498.x, _498.y, _92.z, _92.w);
    _502.x = _92.x * _203;
    _9.x *= _92.x;
    float2 _518 = _308.xz * _9.xx;
    _107 = float3(_518.x, _518.y, _107.z);
    float2 _528 = (_502.xx * _113.xz) + _107.xy;
    _113 = float3(_528.x, _113.y, _528.y);
    _107 = vs_TEXCOORD2 + (-_WorldSpaceCameraPos);
    _502.x = dot(_107, _107);
    _502.x = rsqrt(_502.x);
    _107 = _502.xxx * _107;
    _502.x = _Distortion * 0.5f;
    _308.x = _113.x * transpose(unity_CameraToWorld)[0].x;
    _308.y = _113.x * transpose(unity_CameraToWorld)[1].x;
    _308.z = _113.x * transpose(unity_CameraToWorld)[2].x;
    _576.x = _113.z * transpose(unity_CameraToWorld)[0].y;
    _576.y = _113.z * transpose(unity_CameraToWorld)[1].y;
    _576.z = _113.z * transpose(unity_CameraToWorld)[2].y;
    float3 _599 = _308.xyz + _576.xyz;
    _308 = float4(_599.x, _599.y, _599.z, _308.w);
    float3 _608 = (_308.xyz * _502.xxx) + _107;
    _308 = float4(_608.x, _608.y, _608.z, _308.w);
    _113.x = dot(_308.xyz, _308.xyz);
    _113.x = rsqrt(_113.x);
    float3 _625 = _113.xxx * _308.xyz;
    _308 = float4(_625.x, _625.y, _625.z, _308.w);
    _628 = _SkyTex.Sample(sampler_SkyTex, _107);
    _576 = _628 * float4(float4(_SkyIntensity, _SkyIntensity, _SkyIntensity, _SkyIntensity));
    _653 = _SkyTex.Sample(sampler_SkyTex, _308.xyz);
    _9.x = (_203 * _92.x) + _9.x;
    _9.x = (_174 * _92.x) + _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _308 = (_653 * float4(float4(_SkyIntensity, _SkyIntensity, _SkyIntensity, _SkyIntensity))) + (-_576);
    _9 = (_9.xxxx * _308) + _576;
    _703 = 9.9999997473787516355514526367188e-06f < abs(_107.y);
    _709 = _107.y < 0.0f;
    _703 = _709 && _703;
    if (_703)
    {
        _92.x = (-_WorldSpaceCameraPos.y) + _GroundY;
        _92.x /= _107.y;
        _709 = 9.9999997473787516355514526367188e-05f < _92.x;
        if (_709)
        {
            _502 = (_107.xz * _92.xx) + _WorldSpaceCameraPos.xz;
            _502 *= float2(float2(_GroundScale, _GroundScale));
            _653 = _GroundTex.Sample(sampler_GroundTex, _502);
            _308 = _653 * _GroundTint;
            _709 = 0.001000000047497451305389404296875f < _GroundFadeDist;
            _92.x /= _GroundFadeDist;
            _92.x = (-_92.x) + 1.0f;
            _92.x = clamp(_92.x, 0.0f, 1.0f);
            float _794;
            if (_709)
            {
                _794 = _92.x;
            }
            else
            {
                _794 = 1.0f;
            }
            _92.x = _794;
            _653 = _308;
        }
        else
        {
            _92.x = 0.0f;
            _653.x = 0.0f;
            _653.y = 0.0f;
            _653.z = 0.0f;
            _653.w = 0.0f;
        }
    }
    else
    {
        _92.x = 0.0f;
        _653.x = 0.0f;
        _653.y = 0.0f;
        _653.z = 0.0f;
        _653.w = 0.0f;
    }
    _308 = (-_9) + _653;
    _9 = (_92.xxxx * _308) + _9;
    _703 = 0.001000000047497451305389404296875f < _92.y;
    if (_703)
    {
        float3 _835 = _SkyTex.Sample(sampler_SkyTex, float3(0.0f, 1.0f, 0.0f)).xyz;
        _831 = float4(_835.x, _831.y, _835.y, _835.z);
        float3 _851 = _831.xzw * float3(float3(_SkyIntensity, _SkyIntensity, _SkyIntensity));
        _92 = float4(_851.x, _92.y, _851.y, _851.z);
        float3 _862 = _SnowColor.xyz * _SnowBright.xxx;
        _576 = float4(_862.x, _862.y, _862.z, _576.w);
        _92.x = dot(_92.xzw, float3(0.300000011920928955078125f, 0.589999973773956298828125f, 0.10999999940395355224609375f));
        _92.x += _92.x;
        _92.x = clamp(_92.x, 0.0f, 1.0f);
        _92.x = (_92.x * 0.4000000059604644775390625f) + 0.60000002384185791015625f;
        _502.x = _92.y * _SnowHaze;
        _203 = abs(_107.y) * 3.3333332538604736328125f;
        _203 = min(_203, 1.0f);
        _283 = (_203 * (-2.0f)) + 3.0f;
        _203 *= _203;
        _203 = ((-_283) * _203) + 1.0f;
        _502.x = _203 * _502.x;
        _919 = (-_9.xyz) + _SnowHazeColor.xyz;
        _919 = (_502.xxx * _919) + _9.xyz;
        _502 = _WorldSpaceCameraPos.xz + (-_SnowCenter.xz);
        _283 = dot(_107.xz, _107.xz);
        _949 = _283 >= 9.9999999747524270787835121154785e-07f;
        if (_949)
        {
            _956 = dot(_502, _107.xz);
            _961.x = dot(_502, _502);
            _961.x = ((-_SnowNear) * _SnowNear) + _961.x;
            _961.x = _283 * _961.x;
            _961.x = (_956 * _956) + (-_961.x);
            _990 = _961.x >= 0.0f;
            if (_990)
            {
                _961.x = sqrt(_961.x);
                _956 = (-_956) + _961.x;
                _956 /= _283;
                _1009 = 0.0f < _956;
                if (_1009)
                {
                    float3 _1021 = (_107 * _956.xxx) + _WorldSpaceCameraPos;
                    _961 = float4(_1021.x, _1021.y, _1021.z, _961.w);
                    _1024 = _961.y + (-_GroundY);
                    _1031.x = _SnowFlakeSize * 3.0f;
                    _1031.x = max(_1031.x, 0.0500000007450580596923828125f);
                    _1024 /= _1031.x;
                    _1024 = clamp(_1024, 0.0f, 1.0f);
                    _1047 = 0.0f < _1024;
                    if (_1047)
                    {
                        _1031.x = _SnowNear * 6.283185482025146484375f;
                        _1031.x /= _SnowCell;
                        _1031.x = round(_1031.x);
                        _1031.x = max(_1031.x, 1.0f);
                        float2 _1079 = _961.zx + (-_SnowCenter.zx);
                        _961 = float4(_1079.x, _961.y, _1079.y, _961.w);
                        _1082.x = min(abs(_961.z), abs(_961.x));
                        _1091 = max(abs(_961.z), abs(_961.x));
                        _1091 = 1.0f / _1091;
                        _1082.x = _1091 * _1082.x;
                        _1091 = _1082.x * _1082.x;
                        _1111 = (_1091 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1111 = (_1091 * _1111) + 0.1801410019397735595703125f;
                        _1111 = (_1091 * _1111) + (-0.33029949665069580078125f);
                        _1091 = (_1091 * _1111) + 0.999866008758544921875f;
                        _1111 = _1091 * _1082.x;
                        _1136 = abs(_961.z) < abs(_961.x);
                        _1111 = (_1111 * (-2.0f)) + 1.57079637050628662109375f;
                        _1111 = _1136 ? _1111 : 0.0f;
                        _1082.x = (_1082.x * _1091) + _1111;
                        _1158 = _961.z < (-_961.z);
                        _1091 = _1158 ? (-3.1415927410125732421875f) : 0.0f;
                        _1082.x = _1091 + _1082.x;
                        _1091 = min(_961.z, _961.x);
                        _961.x = max(_961.z, _961.x);
                        _1184 = _1091 < (-_1091);
                        _1009 = _961.x >= (-_961.x);
                        _1009 = _1009 && _1184;
                        float _1199;
                        if (_1009)
                        {
                            _1199 = -_1082.x;
                        }
                        else
                        {
                            _1199 = _1082.x;
                        }
                        _961.x = _1199;
                        _961.x = _1031.x * _961.x;
                        _1216 = _961.y / _SnowCell;
                        float2 _1232 = _Time.yy * float2(_SnowSpeed, _SnowWind);
                        _1082 = float3(_1232.x, _1232.y, _1082.z);
                        _1235 = _1082.x / _SnowCell;
                        _961.y = _1235 + _1216;
                        _1235 = _1082.y * _SnowSpeed;
                        _1235 /= _SnowCell;
                        _961.x = (_961.x * 0.15915493667125701904296875f) + _1235;
                        _1235 = floor(_961.x);
                        _1264.z = floor(_961.y);
                        _1082.x = _1235 / _1031.x;
                        _1082.x = floor(_1082.x);
                        _1264.x = ((-_1031.x) * _1082.x) + _1235;
                        float2 _1289 = frac(_961.xy);
                        _1031 = float3(_1289.x, _1289.y, _1031.z);
                        float3 _1298 = _1264.xzx * float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _961 = float4(_1298.x, _1298.y, _1298.z, _961.w);
                        float3 _1303 = frac(_961.xyz);
                        _961 = float4(_1303.x, _1303.y, _1303.z, _961.w);
                        _1306 = _961.yzx + 33.3300018310546875f.xxx;
                        _1091 = dot(_961.zyx, _1306);
                        float3 _1320 = _961.xyz + _1091.xxx;
                        _961 = float4(_1320.x, _1320.y, _1320.z, _961.w);
                        _1306 = _961.yxx + _961.zzy;
                        float3 _1331 = _961.xyz * _1306;
                        _961 = float4(_1331.x, _1331.y, _1331.z, _961.w);
                        float3 _1336 = frac(_961.xyz);
                        _961 = float4(_1336.x, _1336.y, _1336.z, _961.w);
                        _1184 = _SnowDensity >= _961.z;
                        _308 = _1264.zxzx + 3.099999904632568359375f.xxxx;
                        _308 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _308 = frac(_308);
                        float3 _1357 = _308.wzx + 33.3300018310546875f.xxx;
                        _1264 = float4(_1357.x, _1357.y, _1357.z, _1264.w);
                        _1091 = dot(_308.zwx, _1264.xyz);
                        _308 += _1091.xxxx;
                        _1264 = _308.wxxx + _308.zzwz;
                        _308 *= _1264;
                        _308 = frac(_308);
                        float2 _1385 = (_961.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _1264 = float4(_1264.x, _1385.x, _1385.y, _1264.w);
                        _961.x = _308.x * 6.283100128173828125f;
                        _1306 = (_308.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _961.x = (_Time.y * _1306.x) + _961.x;
                        _961.x = sin(_961.x);
                        _961.x *= _SnowWobble;
                        _1264.x = (_961.x * 0.1500000059604644775390625f) + _1264.y;
                        _961.x = _1306.y * _SnowFlakeSize;
                        _1216 = _956 * 0.00179999996908009052276611328125f;
                        _961.y = max(_1216, _961.x);
                        _1091 = _961.y / _SnowCell;
                        float2 _1451 = _961.xy * _961.xy;
                        _961 = float4(_1451.x, _1451.y, _961.z, _961.w);
                        _961.x /= _961.y;
                        _961.x = min(_961.x, 1.0f);
                        float2 _1469 = _1031.xy + (-_1264.xz);
                        _1031 = float3(_1469.x, _1469.y, _1031.z);
                        _1216 = dot(_1031.xy, _1031.xy);
                        _1216 = sqrt(_1216);
                        _1031.x = _1091 * (-0.75f);
                        _1216 = (-_1091) + _1216;
                        _1031.x = 1.0f / _1031.x;
                        _1216 *= _1031.x;
                        _1216 = clamp(_1216, 0.0f, 1.0f);
                        _1031.x = (_1216 * (-2.0f)) + 3.0f;
                        _1216 *= _1216;
                        _1216 *= _1031.x;
                        _961.x *= _1216;
                        _961.x = _1024 * _961.x;
                        _961.x = _1306.z * _961.x;
                        float _1525;
                        if (_1184)
                        {
                            _1525 = _961.x;
                        }
                        else
                        {
                            _1525 = 0.0f;
                        }
                        _961.x = _1525;
                    }
                    else
                    {
                        _961.x = 0.0f;
                    }
                }
                else
                {
                    _956 = 0.0f;
                    _961.x = 0.0f;
                }
            }
            else
            {
                _956 = 0.0f;
                _961.x = 0.0f;
            }
        }
        else
        {
            _956 = 0.0f;
            _961.x = 0.0f;
        }
        _956 /= _SnowFadeDist;
        _956 = (-_956) + 1.0f;
        _956 = clamp(_956, 0.0f, 1.0f);
        if (_949)
        {
            _1216 = _SnowRingStep + _SnowNear;
            _1235 = dot(_502, _107.xz);
            _1024 = dot(_502, _502);
            _1024 = ((-_1216) * _1216) + _1024;
            _1024 = _283 * _1024;
            _1024 = (_1235 * _1235) + (-_1024);
            _1047 = _1024 >= 0.0f;
            if (_1047)
            {
                _1024 = sqrt(_1024);
                _1235 = _1024 + (-_1235);
                _1235 /= _283;
                _1596 = 0.0f < _1235;
                if (_1596)
                {
                    _1031 = (_107 * _1235.xxx) + _WorldSpaceCameraPos;
                    _1024 = _1031.y + (-_GroundY);
                    _1111 = _SnowFlakeSize * 3.0f;
                    _1111 = max(_1111, 0.0500000007450580596923828125f);
                    _1024 /= _1111;
                    _1024 = clamp(_1024, 0.0f, 1.0f);
                    _1625 = 0.0f < _1024;
                    if (_1625)
                    {
                        _1111 = _Time.y + 13.1000003814697265625f;
                        _1216 *= 6.283185482025146484375f;
                        _1216 /= _SnowCell;
                        _1216 = round(_1216);
                        _1216 = max(_1216, 1.0f);
                        float2 _1651 = _1031.zx + (-_SnowCenter.zx);
                        _1031 = float3(_1651.x, _1031.y, _1651.y);
                        _1264.x = min(abs(_1031.z), abs(_1031.x));
                        _1662.x = max(abs(_1031.z), abs(_1031.x));
                        _1662.x = 1.0f / _1662.x;
                        _1264.x = _1662.x * _1264.x;
                        _1662.x = _1264.x * _1264.x;
                        _1687 = (_1662.x * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1687 = (_1662.x * _1687) + 0.1801410019397735595703125f;
                        _1687 = (_1662.x * _1687) + (-0.33029949665069580078125f);
                        _1662.x = (_1662.x * _1687) + 0.999866008758544921875f;
                        _1687 = _1662.x * _1264.x;
                        _1713 = abs(_1031.z) < abs(_1031.x);
                        _1687 = (_1687 * (-2.0f)) + 1.57079637050628662109375f;
                        _1687 = _1713 ? _1687 : 0.0f;
                        _1264.x = (_1264.x * _1662.x) + _1687;
                        _1735 = _1031.z < (-_1031.z);
                        _1662.x = _1735 ? (-3.1415927410125732421875f) : 0.0f;
                        _1264.x = _1662.x + _1264.x;
                        _1662.x = min(_1031.z, _1031.x);
                        _1031.x = max(_1031.z, _1031.x);
                        _1158 = _1662.x < (-_1662.x);
                        _1047 = _1031.x >= (-_1031.x);
                        _1047 = _1047 && _1158;
                        float _1779;
                        if (_1047)
                        {
                            _1779 = -_1264.x;
                        }
                        else
                        {
                            _1779 = _1264.x;
                        }
                        _1031.x = _1779;
                        _1031.x = _1216 * _1031.x;
                        _1082.x = _1031.y / _SnowCell;
                        float2 _1808 = _1111.xx * float2(_SnowSpeed, _SnowWind);
                        _1264 = float4(_1808.x, _1808.y, _1264.z, _1264.w);
                        _1091 = _1264.x / _SnowCell;
                        _1031.y = _1091 + _1082.x;
                        _1091 = _1264.y * _SnowSpeed;
                        _1091 /= _SnowCell;
                        _1031.x = (_1031.x * 0.15915493667125701904296875f) + _1091;
                        _1091 = floor(_1031.x);
                        _1264.z = floor(_1031.y);
                        _1662.x = _1091 / _1216;
                        _1662.x = floor(_1662.x);
                        _1264.x = ((-_1216) * _1662.x) + _1091;
                        float2 _1861 = frac(_1031.xy);
                        _1306 = float3(_1861.x, _1861.y, _1306.z);
                        _1031 = _1264.xzx + 17.1299991607666015625f.xxx;
                        _1031 *= float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _1031 = frac(_1031);
                        _1873 = _1031.yzx + 33.3300018310546875f.xxx;
                        _1216 = dot(_1031.zyx, _1873);
                        _1031 = _1216.xxx + _1031;
                        _1873 = _1031.yxx + _1031.zzy;
                        _1031 *= _1873;
                        _1031 = frac(_1031);
                        _990 = _SnowDensity >= _1031.z;
                        _308 = _1264.zxzx + 8.799999237060546875f.xxxx;
                        _308 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _308 = frac(_308);
                        float3 _1911 = _308.wzx + 33.3300018310546875f.xxx;
                        _1264 = float4(_1911.x, _1911.y, _1911.z, _1264.w);
                        _1091 = dot(_308.zwx, _1264.xyz);
                        _308 += _1091.xxxx;
                        _1264 = _308.wxxx + _308.zzwz;
                        _308 *= _1264;
                        _308 = frac(_308);
                        float2 _1936 = (_1031.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _1031 = float3(_1031.x, _1936.x, _1936.y);
                        _1264.x = _308.x * 6.283100128173828125f;
                        _1662 = (_308.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _1111 = (_1111 * _1662.x) + _1264.x;
                        _1111 = sin(_1111);
                        _1111 *= _SnowWobble;
                        _1031.x = (_1111 * 0.1500000059604644775390625f) + _1031.y;
                        _1082.x = _1662.y * _SnowFlakeSize;
                        _1111 = _1235 * 0.00179999996908009052276611328125f;
                        _1082.z = max(_1111, _1082.x);
                        _1264.x = _1082.z / _SnowCell;
                        float2 _1989 = _1082.xz * _1082.xz;
                        _1082 = float3(_1989.x, _1082.y, _1989.y);
                        _1082.x /= _1082.z;
                        _1082.x = min(_1082.x, 1.0f);
                        float2 _2007 = (-_1031.xz) + _1306.xy;
                        _1031 = float3(_2007.x, _1031.y, _2007.y);
                        _1031.x = dot(_1031.xz, _1031.xz);
                        _1031.x = sqrt(_1031.x);
                        _1091 = _1264.x * (-0.75f);
                        _1031.x = (-_1264.x) + _1031.x;
                        _1091 = 1.0f / _1091;
                        _1031.x = _1091 * _1031.x;
                        _1031.x = clamp(_1031.x, 0.0f, 1.0f);
                        _1091 = (_1031.x * (-2.0f)) + 3.0f;
                        _1031.x *= _1031.x;
                        _1031.x *= _1091;
                        _1031.x = _1082.x * _1031.x;
                        _1024 *= _1031.x;
                        _1024 = _1662.z * _1024;
                        _1216 = _990 ? _1024 : 0.0f;
                    }
                    else
                    {
                        _1216 = 0.0f;
                    }
                }
                else
                {
                    _1216 = 0.0f;
                    _1235 = 0.0f;
                }
            }
            else
            {
                _1216 = 0.0f;
                _1235 = 0.0f;
            }
        }
        else
        {
            _1216 = 0.0f;
            _1235 = 0.0f;
        }
        _1235 /= _SnowFadeDist;
        _1235 = (-_1235) + 1.0f;
        _1235 = clamp(_1235, 0.0f, 1.0f);
        _1216 = _1235 * _1216;
        _956 = (_961.x * _956) + _1216;
        if (_949)
        {
            _2098 = (_SnowRingStep * 2.0f) + _SnowNear;
            _961.x = dot(_502, _107.xz);
            _502.x = dot(_502, _502);
            _502.x = ((-_2098) * _2098) + _502.x;
            _502.x *= _283;
            _502.x = (_961.x * _961.x) + (-_502.x);
            _2137 = _502.x >= 0.0f;
            if (_2137)
            {
                _502.x = sqrt(_502.x);
                _502.x += (-_961.x);
                _502.x /= _283;
                _2137 = 0.0f < _502.x;
                if (_2137)
                {
                    _107 = (_107 * _502.xxx) + _WorldSpaceCameraPos;
                    _203 = _107.y + (-_GroundY);
                    _283 = _SnowFlakeSize * 3.0f;
                    _283 = max(_283, 0.0500000007450580596923828125f);
                    _203 /= _283;
                    _203 = clamp(_203, 0.0f, 1.0f);
                    _2189 = 0.0f < _203;
                    if (_2189)
                    {
                        _283 = _Time.y + 26.200000762939453125f;
                        _2098 *= 6.283185482025146484375f;
                        _2098 /= _SnowCell;
                        _2098 = round(_2098);
                        _2098 = max(_2098, 1.0f);
                        float2 _2215 = _107.zx + (-_SnowCenter.zx);
                        _107 = float3(_2215.x, _107.y, _2215.y);
                        _961.x = min(abs(_107.z), abs(_107.x));
                        _1216 = max(abs(_107.z), abs(_107.x));
                        _1216 = 1.0f / _1216;
                        _961.x = _1216 * _961.x;
                        _1216 = _961.x * _961.x;
                        _1235 = (_1216 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1235 = (_1216 * _1235) + 0.1801410019397735595703125f;
                        _1235 = (_1216 * _1235) + (-0.33029949665069580078125f);
                        _1216 = (_1216 * _1235) + 0.999866008758544921875f;
                        _1235 = _1216 * _961.x;
                        _1596 = abs(_107.z) < abs(_107.x);
                        _1235 = (_1235 * (-2.0f)) + 1.57079637050628662109375f;
                        _1235 = _1596 ? _1235 : 0.0f;
                        _961.x = (_961.x * _1216) + _1235;
                        _990 = _107.z < (-_107.z);
                        _1216 = _990 ? (-3.1415927410125732421875f) : 0.0f;
                        _961.x = _1216 + _961.x;
                        _1216 = min(_107.z, _107.x);
                        _107.x = max(_107.z, _107.x);
                        _2308 = _1216 < (-_1216);
                        _2313 = _107.x >= (-_107.x);
                        _2313 = _2313 && _2308;
                        float _2324;
                        if (_2313)
                        {
                            _2324 = -_961.x;
                        }
                        else
                        {
                            _2324 = _961.x;
                        }
                        _107.x = _2324;
                        _107.x = _2098 * _107.x;
                        _2340 = _107.y / _SnowCell;
                        float2 _2353 = _283.xx * float2(_SnowSpeed, _SnowWind);
                        _961 = float4(_2353.x, _2353.y, _961.z, _961.w);
                        _2356 = _961.x / _SnowCell;
                        _107.y = _2356 + _2340;
                        _2356 = _961.y * _SnowSpeed;
                        _2356 /= _SnowCell;
                        _107.x = (_107.x * 0.15915493667125701904296875f) + _2356;
                        _2356 = floor(_107.x);
                        _961.z = floor(_107.y);
                        _1216 = _2356 / _2098;
                        _1216 = floor(_1216);
                        _961.x = ((-_2098) * _1216) + _2356;
                        float2 _2402 = frac(_107.xy);
                        _1031 = float3(_2402.x, _2402.y, _1031.z);
                        _107 = _961.xzx + 34.259998321533203125f.xxx;
                        _107 *= float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _107 = frac(_107);
                        float3 _2416 = _107.yzx + 33.3300018310546875f.xxx;
                        _1264 = float4(_2416.x, _2416.y, _2416.z, _1264.w);
                        _2098 = dot(_107.zyx, _1264.xyz);
                        _107 += _2098.xxx;
                        float3 _2432 = _107.yxx + _107.zzy;
                        _1264 = float4(_2432.x, _2432.y, _2432.z, _1264.w);
                        _107 *= _1264.xyz;
                        _107 = frac(_107);
                        _2308 = _SnowDensity >= _107.z;
                        _308 = _961.zxzx + 14.5f.xxxx;
                        _308 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _308 = frac(_308);
                        float3 _2457 = _308.wzx + 33.3300018310546875f.xxx;
                        _961 = float4(_2457.x, _2457.y, _2457.z, _961.w);
                        _2098 = dot(_308.zwx, _961.xyz);
                        _308 += _2098.xxxx;
                        _961 = _308.wxxx + _308.zzwz;
                        _308 *= _961;
                        _308 = frac(_308);
                        float2 _2482 = (_107.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _961 = float4(_961.x, _2482.x, _2482.y, _961.w);
                        _107.x = _308.x * 6.283100128173828125f;
                        float3 _2492 = (_308.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _1264 = float4(_2492.x, _2492.y, _2492.z, _1264.w);
                        _107.x = (_283 * _1264.x) + _107.x;
                        _107.x = sin(_107.x);
                        _107.x *= _SnowWobble;
                        _961.x = (_107.x * 0.1500000059604644775390625f) + _961.y;
                        _107.x = _1264.y * _SnowFlakeSize;
                        _2340 = _502.x * 0.00179999996908009052276611328125f;
                        _107.y = max(_2340, _107.x);
                        _283 = _107.y / _SnowCell;
                        float2 _2543 = _107.xy * _107.xy;
                        _107 = float3(_2543.x, _2543.y, _107.z);
                        _107.x /= _107.y;
                        _107.x = min(_107.x, 1.0f);
                        float2 _2561 = (-_961.xz) + _1031.xy;
                        _961 = float4(_2561.x, _2561.y, _961.z, _961.w);
                        _2340 = dot(_961.xy, _961.xy);
                        _2340 = sqrt(_2340);
                        _2098 = _283 * (-0.75f);
                        _2340 = (-_283) + _2340;
                        _283 = 1.0f / _2098;
                        _2340 = _283 * _2340;
                        _2340 = clamp(_2340, 0.0f, 1.0f);
                        _283 = (_2340 * (-2.0f)) + 3.0f;
                        _2340 *= _2340;
                        _2340 *= _283;
                        _107.x *= _2340;
                        _203 *= _107.x;
                        _203 = _1264.z * _203;
                        _203 = _2308 ? _203 : 0.0f;
                    }
                    else
                    {
                        _203 = 0.0f;
                    }
                }
                else
                {
                    _502.x = 0.0f;
                    _203 = 0.0f;
                }
            }
            else
            {
                _502.x = 0.0f;
                _203 = 0.0f;
            }
        }
        else
        {
            _502.x = 0.0f;
            _203 = 0.0f;
        }
        _502.x /= _SnowFadeDist;
        _502.x = (-_502.x) + 1.0f;
        _502.x = clamp(_502.x, 0.0f, 1.0f);
        _502.x = (_203 * _502.x) + _956;
        _502.x = min(_502.x, 1.0f);
        _408 = _92.y * _502.x;
        _408 *= _SnowColor.w;
        float3 _2658 = (_576.xyz * _92.xxx) + (-_919);
        _92 = float4(_2658.x, _92.y, _2658.y, _2658.z);
        float3 _2667 = (_408.xxx * _92.xzw) + _919;
        _92 = float4(_2667.x, _2667.y, _2667.z, _92.w);
        _831 = float4(_92.xyz.x, _92.xyz.y, _92.xyz.z, _831.w);
    }
    else
    {
        _831 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _831.w);
    }
    _2680 = float4(_831.xyz.x, _831.xyz.y, _831.xyz.z, _2680.w);
    _2680.w = _9.w;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._2680 = _2680;
    return stage_output;
}
#elif PORT_FS == 1
float4 _Time;
float _Size;
float _T;
float _Distortion;
float _SkyIntensity;
float _GroundY;
float _GroundScale;
float4 _GroundTint;
float _GroundFadeDist;
float _RainAmount;
float _SnowAmount;
float _SnowDensity;
float _SnowCell;
float _SnowNear;
float _SnowRingStep;
float _SnowFadeDist;
float _SnowFlakeSize;
float _SnowSpeed;
float _SnowWind;
float _SnowWobble;
float _SnowHaze;
float4 _SnowColor;
float4 _SnowCenter;
float4 _SnowHazeColor;
float _SnowBright;
float _GW_RainOff;
float _GW_SnowOff;

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4x4 unity_StereoCameraToWorld[2];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

TextureCube<float4> _SkyTex;
SamplerState sampler_SkyTex;
Texture2D<float4> _GroundTex;
SamplerState sampler_GroundTex;

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float4 _2690;

struct SPIRV_Cross_Output
{
    float4 _2690 : SV_Target0;
};

static float4 _9;
static bool _34;
static float4 _90;
static float3 _105;
static float3 _111;
static float _132;
static float _172;
static float _201;
static float _281;
static float4 _306;
static float _406;
static float2 _500;
static float4 _588;
static float4 _640;
static float4 _665;
static bool _715;
static bool _721;
static float4 _841;
static float3 _929;
static bool _959;
static float _966;
static float4 _971;
static bool _1000;
static bool _1019;
static float _1034;
static float3 _1041;
static bool _1057;
static float3 _1092;
static float _1101;
static float _1121;
static bool _1146;
static bool _1168;
static bool _1194;
static float _1226;
static float _1245;
static float4 _1274;
static float3 _1316;
static bool _1606;
static bool _1635;
static float3 _1672;
static float _1697;
static bool _1723;
static bool _1745;
static float3 _1883;
static float _2108;
static bool _2147;
static bool _2199;
static bool _2318;
static bool _2323;
static float _2350;
static float _2366;

void frag_inner()
{
    _9.x = _Time.y + _T;
    _9.x *= 0.0001388888922519981861114501953125f;
    _34 = _9.x >= (-_9.x);
    _9.x = frac(abs(_9.x));
    float _48;
    if (_34)
    {
        _48 = _9.x;
    }
    else
    {
        _48 = -_9.x;
    }
    _9.x = _48;
    float2 _67 = vs_TEXCOORD0 * _Size.xx;
    _9 = float4(_9.x, _67.x, _67.y, _9.w);
    float3 _77 = _9.xyx * float3(7200.0f, 2.0f, 1800.0f);
    _9 = float4(_77.x, _77.y, _9.z, _77.z);
    _9.z = (_9.z * 1.0f) + _9.w;
    float3 _93 = frac(_9.yzz);
    _90 = float4(_93.x, _93.y, _93.z, _90.w);
    float3 _101 = _90.xyz + float3(-0.5f, -0.5f, -1.0f);
    _90 = float4(_101.x, _101.y, _101.z, _90.w);
    float2 _108 = floor(_9.yz);
    _105 = float3(_108.x, _108.y, _105.z);
    float2 _117 = _105.xy * float2(123.339996337890625f, 345.45001220703125f);
    _111 = float3(_117.x, _117.y, _111.z);
    float2 _122 = frac(_111.xy);
    _111 = float3(_122.x, _122.y, _111.z);
    float2 _129 = _111.xy + 34.345001220703125f.xx;
    _105 = float3(_129.x, _129.y, _105.z);
    _132 = dot(_111.xy, _105.xy);
    float2 _142 = _132.xx + _111.xy;
    _111 = float3(_142.x, _142.y, _111.z);
    _111.x = _111.y * _111.x;
    _111.x = frac(_111.x);
    _9.x = (_111.x * 6.283100128173828125f) + _9.x;
    _111.x += (-0.5f);
    _111.x *= 0.800000011920928955078125f;
    _172 = (-abs(_111.x)) + 0.4000000059604644775390625f;
    float2 _184 = vs_TEXCOORD0.yy * float2(30.0f, 10.0f);
    _105 = float3(_184.x, _184.y, _105.z);
    float2 _189 = sin(_105.xy);
    _105 = float3(_189.x, _189.y, _105.z);
    _172 *= _105.x;
    _132 = _105.y * _105.y;
    _201 = _132 * _132;
    _132 *= _201;
    _172 = _132 * _172;
    _105.x = (_172 * 0.449999988079071044921875f) + _111.x;
    _111.x = sin(_9.x);
    _111.x = (_111.x * 0.5f) + _9.x;
    _111.x = sin(-_111.x);
    _172 = _90.x + (-_105.x);
    _172 *= _172;
    _105.y = (_111.x * 0.449999988079071044921875f) + (-_172);
    float2 _256 = _90.xy + (-_105.xy);
    _111 = float3(_256.x, _256.y, _111.z);
    float2 _262 = _111.xy * float2(0.5f, 1.0f);
    _111 = float3(_262.x, _111.y, _262.y);
    _201 = dot(_111.xz, _111.xz);
    _201 = sqrt(_201);
    _201 += (-0.0500000007450580596923828125f);
    _201 *= (-49.999996185302734375f);
    _201 = clamp(_201, 0.0f, 1.0f);
    _281 = (_201 * (-2.0f)) + 3.0f;
    _201 *= _201;
    _201 *= _281;
    _105.z = _9.x * 0.25f;
    float2 _303 = _90.xy + (-_105.xz);
    _90 = float4(_303.x, _303.y, _90.z, _90.w);
    float2 _311 = _90.xy * float2(0.5f, 8.0f);
    _306 = float4(_311.x, _311.y, _306.z, _306.w);
    _9.x = frac(_306.y);
    _9.x += (-0.5f);
    _306.z = _9.x * 0.125f;
    _9.x = dot(_306.xz, _306.xz);
    _9.x = sqrt(_9.x);
    _9.x += (-0.02999999932944774627685546875f);
    _9.x *= (-50.0f);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _90.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _90.x;
    _172 = (_111.y * 1.0f) + 0.0500000007450580596923828125f;
    _172 *= 10.0f;
    _172 = clamp(_172, 0.0f, 1.0f);
    _90.x = (_172 * (-2.0f)) + 3.0f;
    _172 *= _172;
    _172 *= _90.x;
    _90.x = _105.y + (-0.5f);
    _90.x = 1.0f / _90.x;
    _90.x *= _90.z;
    _90.x = min(_90.x, 1.0f);
    _406 = (_90.x * (-2.0f)) + 3.0f;
    _90.x *= _90.x;
    _90.x *= _406;
    _172 *= _90.x;
    _9.x = _172 * _9.x;
    _90.x = abs(_111.x) + (-0.0500000007450580596923828125f);
    _90.x *= (-99.9999847412109375f);
    _90.x = clamp(_90.x, 0.0f, 1.0f);
    _406 = (_90.x * (-2.0f)) + 3.0f;
    _90.x *= _90.x;
    _90.x *= _406;
    _172 *= _90.x;
    float2 _470 = float2(_GW_RainOff, _GW_SnowOff);
    _90 = float4(_470.x, _470.y, _90.z, _90.w);
    float2 _477 = clamp(_90.xy, 0.0f.xx, 1.0f.xx);
    _90 = float4(_477.x, _477.y, _90.z, _90.w);
    float2 _484 = (-_90.xy) + 1.0f.xx;
    _90 = float4(_484.x, _484.y, _90.z, _90.w);
    float2 _496 = _90.xy * float2(_RainAmount, _SnowAmount);
    _90 = float4(_496.x, _496.y, _90.z, _90.w);
    _500.x = _90.x * _201;
    _9.x *= _90.x;
    float2 _516 = _306.xz * _9.xx;
    _105 = float3(_516.x, _516.y, _105.z);
    float2 _526 = (_500.xx * _111.xz) + _105.xy;
    _111 = float3(_526.x, _111.y, _526.y);
    _105 = vs_TEXCOORD2 + (-unity_StereoWorldSpaceCameraPos[0]);
    _500.x = dot(_105, _105);
    _500.x = rsqrt(_500.x);
    _105 = _500.xxx * _105;
    _500.x = _Distortion * 0.5f;
    _306.x = _111.x * transpose(unity_StereoCameraToWorld[0])[0].x;
    _306.y = _111.x * transpose(unity_StereoCameraToWorld[0])[1].x;
    _306.z = _111.x * transpose(unity_StereoCameraToWorld[0])[2].x;
    _588.x = _111.z * transpose(unity_StereoCameraToWorld[0])[0].y;
    _588.y = _111.z * transpose(unity_StereoCameraToWorld[0])[1].y;
    _588.z = _111.z * transpose(unity_StereoCameraToWorld[0])[2].y;
    float3 _611 = _306.xyz + _588.xyz;
    _306 = float4(_611.x, _611.y, _611.z, _306.w);
    float3 _620 = (_306.xyz * _500.xxx) + _105;
    _306 = float4(_620.x, _620.y, _620.z, _306.w);
    _111.x = dot(_306.xyz, _306.xyz);
    _111.x = rsqrt(_111.x);
    float3 _637 = _111.xxx * _306.xyz;
    _306 = float4(_637.x, _637.y, _637.z, _306.w);
    _640 = _SkyTex.Sample(sampler_SkyTex, _105);
    _588 = _640 * float4(float4(_SkyIntensity, _SkyIntensity, _SkyIntensity, _SkyIntensity));
    _665 = _SkyTex.Sample(sampler_SkyTex, _306.xyz);
    _9.x = (_201 * _90.x) + _9.x;
    _9.x = (_172 * _90.x) + _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _306 = (_665 * float4(float4(_SkyIntensity, _SkyIntensity, _SkyIntensity, _SkyIntensity))) + (-_588);
    _9 = (_9.xxxx * _306) + _588;
    _715 = 9.9999997473787516355514526367188e-06f < abs(_105.y);
    _721 = _105.y < 0.0f;
    _715 = _721 && _715;
    if (_715)
    {
        _90.x = _GroundY + (-unity_StereoWorldSpaceCameraPos[0].y);
        _90.x /= _105.y;
        _721 = 9.9999997473787516355514526367188e-05f < _90.x;
        if (_721)
        {
            _500 = (_105.xz * _90.xx) + unity_StereoWorldSpaceCameraPos[0].xz;
            _500 *= float2(float2(_GroundScale, _GroundScale));
            _665 = _GroundTex.Sample(sampler_GroundTex, _500);
            _306 = _665 * _GroundTint;
            _721 = 0.001000000047497451305389404296875f < _GroundFadeDist;
            _90.x /= _GroundFadeDist;
            _90.x = (-_90.x) + 1.0f;
            _90.x = clamp(_90.x, 0.0f, 1.0f);
            float _804;
            if (_721)
            {
                _804 = _90.x;
            }
            else
            {
                _804 = 1.0f;
            }
            _90.x = _804;
            _665 = _306;
        }
        else
        {
            _90.x = 0.0f;
            _665.x = 0.0f;
            _665.y = 0.0f;
            _665.z = 0.0f;
            _665.w = 0.0f;
        }
    }
    else
    {
        _90.x = 0.0f;
        _665.x = 0.0f;
        _665.y = 0.0f;
        _665.z = 0.0f;
        _665.w = 0.0f;
    }
    _306 = (-_9) + _665;
    _9 = (_90.xxxx * _306) + _9;
    _715 = 0.001000000047497451305389404296875f < _90.y;
    if (_715)
    {
        float3 _845 = _SkyTex.Sample(sampler_SkyTex, float3(0.0f, 1.0f, 0.0f)).xyz;
        _841 = float4(_845.x, _841.y, _845.y, _845.z);
        float3 _861 = _841.xzw * float3(float3(_SkyIntensity, _SkyIntensity, _SkyIntensity));
        _90 = float4(_861.x, _90.y, _861.y, _861.z);
        float3 _872 = _SnowColor.xyz * _SnowBright.xxx;
        _588 = float4(_872.x, _872.y, _872.z, _588.w);
        _90.x = dot(_90.xzw, float3(0.300000011920928955078125f, 0.589999973773956298828125f, 0.10999999940395355224609375f));
        _90.x += _90.x;
        _90.x = clamp(_90.x, 0.0f, 1.0f);
        _90.x = (_90.x * 0.4000000059604644775390625f) + 0.60000002384185791015625f;
        _500.x = _90.y * _SnowHaze;
        _201 = abs(_105.y) * 3.3333332538604736328125f;
        _201 = min(_201, 1.0f);
        _281 = (_201 * (-2.0f)) + 3.0f;
        _201 *= _201;
        _201 = ((-_281) * _201) + 1.0f;
        _500.x = _201 * _500.x;
        _929 = (-_9.xyz) + _SnowHazeColor.xyz;
        _929 = (_500.xxx * _929) + _9.xyz;
        _500 = (-_SnowCenter.xz) + unity_StereoWorldSpaceCameraPos[0].xz;
        _281 = dot(_105.xz, _105.xz);
        _959 = _281 >= 9.9999999747524270787835121154785e-07f;
        if (_959)
        {
            _966 = dot(_500, _105.xz);
            _971.x = dot(_500, _500);
            _971.x = ((-_SnowNear) * _SnowNear) + _971.x;
            _971.x = _281 * _971.x;
            _971.x = (_966 * _966) + (-_971.x);
            _1000 = _971.x >= 0.0f;
            if (_1000)
            {
                _971.x = sqrt(_971.x);
                _966 = (-_966) + _971.x;
                _966 /= _281;
                _1019 = 0.0f < _966;
                if (_1019)
                {
                    float3 _1031 = (_105 * _966.xxx) + unity_StereoWorldSpaceCameraPos[0];
                    _971 = float4(_1031.x, _1031.y, _1031.z, _971.w);
                    _1034 = _971.y + (-_GroundY);
                    _1041.x = _SnowFlakeSize * 3.0f;
                    _1041.x = max(_1041.x, 0.0500000007450580596923828125f);
                    _1034 /= _1041.x;
                    _1034 = clamp(_1034, 0.0f, 1.0f);
                    _1057 = 0.0f < _1034;
                    if (_1057)
                    {
                        _1041.x = _SnowNear * 6.283185482025146484375f;
                        _1041.x /= _SnowCell;
                        _1041.x = round(_1041.x);
                        _1041.x = max(_1041.x, 1.0f);
                        float2 _1089 = _971.zx + (-_SnowCenter.zx);
                        _971 = float4(_1089.x, _971.y, _1089.y, _971.w);
                        _1092.x = min(abs(_971.z), abs(_971.x));
                        _1101 = max(abs(_971.z), abs(_971.x));
                        _1101 = 1.0f / _1101;
                        _1092.x = _1101 * _1092.x;
                        _1101 = _1092.x * _1092.x;
                        _1121 = (_1101 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1121 = (_1101 * _1121) + 0.1801410019397735595703125f;
                        _1121 = (_1101 * _1121) + (-0.33029949665069580078125f);
                        _1101 = (_1101 * _1121) + 0.999866008758544921875f;
                        _1121 = _1101 * _1092.x;
                        _1146 = abs(_971.z) < abs(_971.x);
                        _1121 = (_1121 * (-2.0f)) + 1.57079637050628662109375f;
                        _1121 = _1146 ? _1121 : 0.0f;
                        _1092.x = (_1092.x * _1101) + _1121;
                        _1168 = _971.z < (-_971.z);
                        _1101 = _1168 ? (-3.1415927410125732421875f) : 0.0f;
                        _1092.x = _1101 + _1092.x;
                        _1101 = min(_971.z, _971.x);
                        _971.x = max(_971.z, _971.x);
                        _1194 = _1101 < (-_1101);
                        _1019 = _971.x >= (-_971.x);
                        _1019 = _1019 && _1194;
                        float _1209;
                        if (_1019)
                        {
                            _1209 = -_1092.x;
                        }
                        else
                        {
                            _1209 = _1092.x;
                        }
                        _971.x = _1209;
                        _971.x = _1041.x * _971.x;
                        _1226 = _971.y / _SnowCell;
                        float2 _1242 = _Time.yy * float2(_SnowSpeed, _SnowWind);
                        _1092 = float3(_1242.x, _1242.y, _1092.z);
                        _1245 = _1092.x / _SnowCell;
                        _971.y = _1245 + _1226;
                        _1245 = _1092.y * _SnowSpeed;
                        _1245 /= _SnowCell;
                        _971.x = (_971.x * 0.15915493667125701904296875f) + _1245;
                        _1245 = floor(_971.x);
                        _1274.z = floor(_971.y);
                        _1092.x = _1245 / _1041.x;
                        _1092.x = floor(_1092.x);
                        _1274.x = ((-_1041.x) * _1092.x) + _1245;
                        float2 _1299 = frac(_971.xy);
                        _1041 = float3(_1299.x, _1299.y, _1041.z);
                        float3 _1308 = _1274.xzx * float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _971 = float4(_1308.x, _1308.y, _1308.z, _971.w);
                        float3 _1313 = frac(_971.xyz);
                        _971 = float4(_1313.x, _1313.y, _1313.z, _971.w);
                        _1316 = _971.yzx + 33.3300018310546875f.xxx;
                        _1101 = dot(_971.zyx, _1316);
                        float3 _1330 = _971.xyz + _1101.xxx;
                        _971 = float4(_1330.x, _1330.y, _1330.z, _971.w);
                        _1316 = _971.yxx + _971.zzy;
                        float3 _1341 = _971.xyz * _1316;
                        _971 = float4(_1341.x, _1341.y, _1341.z, _971.w);
                        float3 _1346 = frac(_971.xyz);
                        _971 = float4(_1346.x, _1346.y, _1346.z, _971.w);
                        _1194 = _SnowDensity >= _971.z;
                        _306 = _1274.zxzx + 3.099999904632568359375f.xxxx;
                        _306 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _306 = frac(_306);
                        float3 _1367 = _306.wzx + 33.3300018310546875f.xxx;
                        _1274 = float4(_1367.x, _1367.y, _1367.z, _1274.w);
                        _1101 = dot(_306.zwx, _1274.xyz);
                        _306 += _1101.xxxx;
                        _1274 = _306.wxxx + _306.zzwz;
                        _306 *= _1274;
                        _306 = frac(_306);
                        float2 _1395 = (_971.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _1274 = float4(_1274.x, _1395.x, _1395.y, _1274.w);
                        _971.x = _306.x * 6.283100128173828125f;
                        _1316 = (_306.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _971.x = (_Time.y * _1316.x) + _971.x;
                        _971.x = sin(_971.x);
                        _971.x *= _SnowWobble;
                        _1274.x = (_971.x * 0.1500000059604644775390625f) + _1274.y;
                        _971.x = _1316.y * _SnowFlakeSize;
                        _1226 = _966 * 0.00179999996908009052276611328125f;
                        _971.y = max(_1226, _971.x);
                        _1101 = _971.y / _SnowCell;
                        float2 _1461 = _971.xy * _971.xy;
                        _971 = float4(_1461.x, _1461.y, _971.z, _971.w);
                        _971.x /= _971.y;
                        _971.x = min(_971.x, 1.0f);
                        float2 _1479 = _1041.xy + (-_1274.xz);
                        _1041 = float3(_1479.x, _1479.y, _1041.z);
                        _1226 = dot(_1041.xy, _1041.xy);
                        _1226 = sqrt(_1226);
                        _1041.x = _1101 * (-0.75f);
                        _1226 = (-_1101) + _1226;
                        _1041.x = 1.0f / _1041.x;
                        _1226 *= _1041.x;
                        _1226 = clamp(_1226, 0.0f, 1.0f);
                        _1041.x = (_1226 * (-2.0f)) + 3.0f;
                        _1226 *= _1226;
                        _1226 *= _1041.x;
                        _971.x *= _1226;
                        _971.x = _1034 * _971.x;
                        _971.x = _1316.z * _971.x;
                        float _1535;
                        if (_1194)
                        {
                            _1535 = _971.x;
                        }
                        else
                        {
                            _1535 = 0.0f;
                        }
                        _971.x = _1535;
                    }
                    else
                    {
                        _971.x = 0.0f;
                    }
                }
                else
                {
                    _966 = 0.0f;
                    _971.x = 0.0f;
                }
            }
            else
            {
                _966 = 0.0f;
                _971.x = 0.0f;
            }
        }
        else
        {
            _966 = 0.0f;
            _971.x = 0.0f;
        }
        _966 /= _SnowFadeDist;
        _966 = (-_966) + 1.0f;
        _966 = clamp(_966, 0.0f, 1.0f);
        if (_959)
        {
            _1226 = _SnowRingStep + _SnowNear;
            _1245 = dot(_500, _105.xz);
            _1034 = dot(_500, _500);
            _1034 = ((-_1226) * _1226) + _1034;
            _1034 = _281 * _1034;
            _1034 = (_1245 * _1245) + (-_1034);
            _1057 = _1034 >= 0.0f;
            if (_1057)
            {
                _1034 = sqrt(_1034);
                _1245 = _1034 + (-_1245);
                _1245 /= _281;
                _1606 = 0.0f < _1245;
                if (_1606)
                {
                    _1041 = (_105 * _1245.xxx) + unity_StereoWorldSpaceCameraPos[0];
                    _1034 = _1041.y + (-_GroundY);
                    _1121 = _SnowFlakeSize * 3.0f;
                    _1121 = max(_1121, 0.0500000007450580596923828125f);
                    _1034 /= _1121;
                    _1034 = clamp(_1034, 0.0f, 1.0f);
                    _1635 = 0.0f < _1034;
                    if (_1635)
                    {
                        _1121 = _Time.y + 13.1000003814697265625f;
                        _1226 *= 6.283185482025146484375f;
                        _1226 /= _SnowCell;
                        _1226 = round(_1226);
                        _1226 = max(_1226, 1.0f);
                        float2 _1661 = _1041.zx + (-_SnowCenter.zx);
                        _1041 = float3(_1661.x, _1041.y, _1661.y);
                        _1274.x = min(abs(_1041.z), abs(_1041.x));
                        _1672.x = max(abs(_1041.z), abs(_1041.x));
                        _1672.x = 1.0f / _1672.x;
                        _1274.x = _1672.x * _1274.x;
                        _1672.x = _1274.x * _1274.x;
                        _1697 = (_1672.x * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1697 = (_1672.x * _1697) + 0.1801410019397735595703125f;
                        _1697 = (_1672.x * _1697) + (-0.33029949665069580078125f);
                        _1672.x = (_1672.x * _1697) + 0.999866008758544921875f;
                        _1697 = _1672.x * _1274.x;
                        _1723 = abs(_1041.z) < abs(_1041.x);
                        _1697 = (_1697 * (-2.0f)) + 1.57079637050628662109375f;
                        _1697 = _1723 ? _1697 : 0.0f;
                        _1274.x = (_1274.x * _1672.x) + _1697;
                        _1745 = _1041.z < (-_1041.z);
                        _1672.x = _1745 ? (-3.1415927410125732421875f) : 0.0f;
                        _1274.x = _1672.x + _1274.x;
                        _1672.x = min(_1041.z, _1041.x);
                        _1041.x = max(_1041.z, _1041.x);
                        _1168 = _1672.x < (-_1672.x);
                        _1057 = _1041.x >= (-_1041.x);
                        _1057 = _1057 && _1168;
                        float _1789;
                        if (_1057)
                        {
                            _1789 = -_1274.x;
                        }
                        else
                        {
                            _1789 = _1274.x;
                        }
                        _1041.x = _1789;
                        _1041.x = _1226 * _1041.x;
                        _1092.x = _1041.y / _SnowCell;
                        float2 _1818 = _1121.xx * float2(_SnowSpeed, _SnowWind);
                        _1274 = float4(_1818.x, _1818.y, _1274.z, _1274.w);
                        _1101 = _1274.x / _SnowCell;
                        _1041.y = _1101 + _1092.x;
                        _1101 = _1274.y * _SnowSpeed;
                        _1101 /= _SnowCell;
                        _1041.x = (_1041.x * 0.15915493667125701904296875f) + _1101;
                        _1101 = floor(_1041.x);
                        _1274.z = floor(_1041.y);
                        _1672.x = _1101 / _1226;
                        _1672.x = floor(_1672.x);
                        _1274.x = ((-_1226) * _1672.x) + _1101;
                        float2 _1871 = frac(_1041.xy);
                        _1316 = float3(_1871.x, _1871.y, _1316.z);
                        _1041 = _1274.xzx + 17.1299991607666015625f.xxx;
                        _1041 *= float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _1041 = frac(_1041);
                        _1883 = _1041.yzx + 33.3300018310546875f.xxx;
                        _1226 = dot(_1041.zyx, _1883);
                        _1041 = _1226.xxx + _1041;
                        _1883 = _1041.yxx + _1041.zzy;
                        _1041 *= _1883;
                        _1041 = frac(_1041);
                        _1000 = _SnowDensity >= _1041.z;
                        _306 = _1274.zxzx + 8.799999237060546875f.xxxx;
                        _306 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _306 = frac(_306);
                        float3 _1921 = _306.wzx + 33.3300018310546875f.xxx;
                        _1274 = float4(_1921.x, _1921.y, _1921.z, _1274.w);
                        _1101 = dot(_306.zwx, _1274.xyz);
                        _306 += _1101.xxxx;
                        _1274 = _306.wxxx + _306.zzwz;
                        _306 *= _1274;
                        _306 = frac(_306);
                        float2 _1946 = (_1041.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _1041 = float3(_1041.x, _1946.x, _1946.y);
                        _1274.x = _306.x * 6.283100128173828125f;
                        _1672 = (_306.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _1121 = (_1121 * _1672.x) + _1274.x;
                        _1121 = sin(_1121);
                        _1121 *= _SnowWobble;
                        _1041.x = (_1121 * 0.1500000059604644775390625f) + _1041.y;
                        _1092.x = _1672.y * _SnowFlakeSize;
                        _1121 = _1245 * 0.00179999996908009052276611328125f;
                        _1092.z = max(_1121, _1092.x);
                        _1274.x = _1092.z / _SnowCell;
                        float2 _1999 = _1092.xz * _1092.xz;
                        _1092 = float3(_1999.x, _1092.y, _1999.y);
                        _1092.x /= _1092.z;
                        _1092.x = min(_1092.x, 1.0f);
                        float2 _2017 = (-_1041.xz) + _1316.xy;
                        _1041 = float3(_2017.x, _1041.y, _2017.y);
                        _1041.x = dot(_1041.xz, _1041.xz);
                        _1041.x = sqrt(_1041.x);
                        _1101 = _1274.x * (-0.75f);
                        _1041.x = (-_1274.x) + _1041.x;
                        _1101 = 1.0f / _1101;
                        _1041.x = _1101 * _1041.x;
                        _1041.x = clamp(_1041.x, 0.0f, 1.0f);
                        _1101 = (_1041.x * (-2.0f)) + 3.0f;
                        _1041.x *= _1041.x;
                        _1041.x *= _1101;
                        _1041.x = _1092.x * _1041.x;
                        _1034 *= _1041.x;
                        _1034 = _1672.z * _1034;
                        _1226 = _1000 ? _1034 : 0.0f;
                    }
                    else
                    {
                        _1226 = 0.0f;
                    }
                }
                else
                {
                    _1226 = 0.0f;
                    _1245 = 0.0f;
                }
            }
            else
            {
                _1226 = 0.0f;
                _1245 = 0.0f;
            }
        }
        else
        {
            _1226 = 0.0f;
            _1245 = 0.0f;
        }
        _1245 /= _SnowFadeDist;
        _1245 = (-_1245) + 1.0f;
        _1245 = clamp(_1245, 0.0f, 1.0f);
        _1226 = _1245 * _1226;
        _966 = (_971.x * _966) + _1226;
        if (_959)
        {
            _2108 = (_SnowRingStep * 2.0f) + _SnowNear;
            _971.x = dot(_500, _105.xz);
            _500.x = dot(_500, _500);
            _500.x = ((-_2108) * _2108) + _500.x;
            _500.x *= _281;
            _500.x = (_971.x * _971.x) + (-_500.x);
            _2147 = _500.x >= 0.0f;
            if (_2147)
            {
                _500.x = sqrt(_500.x);
                _500.x += (-_971.x);
                _500.x /= _281;
                _2147 = 0.0f < _500.x;
                if (_2147)
                {
                    _105 = (_105 * _500.xxx) + unity_StereoWorldSpaceCameraPos[0];
                    _201 = _105.y + (-_GroundY);
                    _281 = _SnowFlakeSize * 3.0f;
                    _281 = max(_281, 0.0500000007450580596923828125f);
                    _201 /= _281;
                    _201 = clamp(_201, 0.0f, 1.0f);
                    _2199 = 0.0f < _201;
                    if (_2199)
                    {
                        _281 = _Time.y + 26.200000762939453125f;
                        _2108 *= 6.283185482025146484375f;
                        _2108 /= _SnowCell;
                        _2108 = round(_2108);
                        _2108 = max(_2108, 1.0f);
                        float2 _2225 = _105.zx + (-_SnowCenter.zx);
                        _105 = float3(_2225.x, _105.y, _2225.y);
                        _971.x = min(abs(_105.z), abs(_105.x));
                        _1226 = max(abs(_105.z), abs(_105.x));
                        _1226 = 1.0f / _1226;
                        _971.x = _1226 * _971.x;
                        _1226 = _971.x * _971.x;
                        _1245 = (_1226 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1245 = (_1226 * _1245) + 0.1801410019397735595703125f;
                        _1245 = (_1226 * _1245) + (-0.33029949665069580078125f);
                        _1226 = (_1226 * _1245) + 0.999866008758544921875f;
                        _1245 = _1226 * _971.x;
                        _1606 = abs(_105.z) < abs(_105.x);
                        _1245 = (_1245 * (-2.0f)) + 1.57079637050628662109375f;
                        _1245 = _1606 ? _1245 : 0.0f;
                        _971.x = (_971.x * _1226) + _1245;
                        _1000 = _105.z < (-_105.z);
                        _1226 = _1000 ? (-3.1415927410125732421875f) : 0.0f;
                        _971.x = _1226 + _971.x;
                        _1226 = min(_105.z, _105.x);
                        _105.x = max(_105.z, _105.x);
                        _2318 = _1226 < (-_1226);
                        _2323 = _105.x >= (-_105.x);
                        _2323 = _2323 && _2318;
                        float _2334;
                        if (_2323)
                        {
                            _2334 = -_971.x;
                        }
                        else
                        {
                            _2334 = _971.x;
                        }
                        _105.x = _2334;
                        _105.x = _2108 * _105.x;
                        _2350 = _105.y / _SnowCell;
                        float2 _2363 = _281.xx * float2(_SnowSpeed, _SnowWind);
                        _971 = float4(_2363.x, _2363.y, _971.z, _971.w);
                        _2366 = _971.x / _SnowCell;
                        _105.y = _2366 + _2350;
                        _2366 = _971.y * _SnowSpeed;
                        _2366 /= _SnowCell;
                        _105.x = (_105.x * 0.15915493667125701904296875f) + _2366;
                        _2366 = floor(_105.x);
                        _971.z = floor(_105.y);
                        _1226 = _2366 / _2108;
                        _1226 = floor(_1226);
                        _971.x = ((-_2108) * _1226) + _2366;
                        float2 _2412 = frac(_105.xy);
                        _1041 = float3(_2412.x, _2412.y, _1041.z);
                        _105 = _971.xzx + 34.259998321533203125f.xxx;
                        _105 *= float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _105 = frac(_105);
                        float3 _2426 = _105.yzx + 33.3300018310546875f.xxx;
                        _1274 = float4(_2426.x, _2426.y, _2426.z, _1274.w);
                        _2108 = dot(_105.zyx, _1274.xyz);
                        _105 += _2108.xxx;
                        float3 _2442 = _105.yxx + _105.zzy;
                        _1274 = float4(_2442.x, _2442.y, _2442.z, _1274.w);
                        _105 *= _1274.xyz;
                        _105 = frac(_105);
                        _2318 = _SnowDensity >= _105.z;
                        _306 = _971.zxzx + 14.5f.xxxx;
                        _306 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _306 = frac(_306);
                        float3 _2467 = _306.wzx + 33.3300018310546875f.xxx;
                        _971 = float4(_2467.x, _2467.y, _2467.z, _971.w);
                        _2108 = dot(_306.zwx, _971.xyz);
                        _306 += _2108.xxxx;
                        _971 = _306.wxxx + _306.zzwz;
                        _306 *= _971;
                        _306 = frac(_306);
                        float2 _2492 = (_105.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _971 = float4(_971.x, _2492.x, _2492.y, _971.w);
                        _105.x = _306.x * 6.283100128173828125f;
                        float3 _2502 = (_306.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _1274 = float4(_2502.x, _2502.y, _2502.z, _1274.w);
                        _105.x = (_281 * _1274.x) + _105.x;
                        _105.x = sin(_105.x);
                        _105.x *= _SnowWobble;
                        _971.x = (_105.x * 0.1500000059604644775390625f) + _971.y;
                        _105.x = _1274.y * _SnowFlakeSize;
                        _2350 = _500.x * 0.00179999996908009052276611328125f;
                        _105.y = max(_2350, _105.x);
                        _281 = _105.y / _SnowCell;
                        float2 _2553 = _105.xy * _105.xy;
                        _105 = float3(_2553.x, _2553.y, _105.z);
                        _105.x /= _105.y;
                        _105.x = min(_105.x, 1.0f);
                        float2 _2571 = (-_971.xz) + _1041.xy;
                        _971 = float4(_2571.x, _2571.y, _971.z, _971.w);
                        _2350 = dot(_971.xy, _971.xy);
                        _2350 = sqrt(_2350);
                        _2108 = _281 * (-0.75f);
                        _2350 = (-_281) + _2350;
                        _281 = 1.0f / _2108;
                        _2350 = _281 * _2350;
                        _2350 = clamp(_2350, 0.0f, 1.0f);
                        _281 = (_2350 * (-2.0f)) + 3.0f;
                        _2350 *= _2350;
                        _2350 *= _281;
                        _105.x *= _2350;
                        _201 *= _105.x;
                        _201 = _1274.z * _201;
                        _201 = _2318 ? _201 : 0.0f;
                    }
                    else
                    {
                        _201 = 0.0f;
                    }
                }
                else
                {
                    _500.x = 0.0f;
                    _201 = 0.0f;
                }
            }
            else
            {
                _500.x = 0.0f;
                _201 = 0.0f;
            }
        }
        else
        {
            _500.x = 0.0f;
            _201 = 0.0f;
        }
        _500.x /= _SnowFadeDist;
        _500.x = (-_500.x) + 1.0f;
        _500.x = clamp(_500.x, 0.0f, 1.0f);
        _500.x = (_201 * _500.x) + _966;
        _500.x = min(_500.x, 1.0f);
        _406 = _90.y * _500.x;
        _406 *= _SnowColor.w;
        float3 _2668 = (_588.xyz * _90.xxx) + (-_929);
        _90 = float4(_2668.x, _90.y, _2668.y, _2668.z);
        float3 _2677 = (_406.xxx * _90.xzw) + _929;
        _90 = float4(_2677.x, _2677.y, _2677.z, _90.w);
        _841 = float4(_90.xyz.x, _90.xyz.y, _90.xyz.z, _841.w);
    }
    else
    {
        _841 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _841.w);
    }
    _2690 = float4(_841.xyz.x, _841.xyz.y, _841.xyz.z, _2690.w);
    _2690.w = _9.w;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._2690 = _2690;
    return stage_output;
}
#elif PORT_FS == 2
float4 _Time;
float3 _WorldSpaceCameraPos;
float4x4 unity_CameraToWorld;
float4 unity_FogColor;
float _Size;
float _T;
float _Distortion;
float _SkyIntensity;
float _GroundY;
float _GroundScale;
float4 _GroundTint;
float _GroundFadeDist;
float _RainAmount;
float _SnowAmount;
float _SnowDensity;
float _SnowCell;
float _SnowNear;
float _SnowRingStep;
float _SnowFadeDist;
float _SnowFlakeSize;
float _SnowSpeed;
float _SnowWind;
float _SnowWobble;
float _SnowHaze;
float4 _SnowColor;
float4 _SnowCenter;
float4 _SnowHazeColor;
float _SnowBright;
float _GW_RainOff;
float _GW_SnowOff;

TextureCube<float4> _SkyTex;
SamplerState sampler_SkyTex;
Texture2D<float4> _GroundTex;
SamplerState sampler_GroundTex;

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float vs_TEXCOORD1;
static float4 _2726;

struct SPIRV_Cross_Output
{
    float4 _2726 : SV_Target0;
};

static float4 _9;
static bool _37;
static float4 _92;
static float3 _107;
static float3 _113;
static float _134;
static float _174;
static float _203;
static float _283;
static float4 _308;
static float _408;
static float2 _502;
static float4 _576;
static float4 _628;
static float4 _653;
static bool _703;
static bool _709;
static float4 _831;
static float3 _919;
static bool _949;
static float _956;
static float4 _961;
static bool _990;
static bool _1009;
static float _1024;
static float3 _1031;
static bool _1047;
static float3 _1082;
static float _1091;
static float _1111;
static bool _1136;
static bool _1158;
static bool _1184;
static float _1216;
static float _1235;
static float4 _1264;
static float3 _1306;
static bool _1596;
static bool _1625;
static float3 _1662;
static float _1687;
static bool _1713;
static bool _1735;
static float3 _1873;
static float _2098;
static bool _2137;
static bool _2189;
static bool _2308;
static bool _2313;
static float3 _2340;
static float _2357;

void frag_inner()
{
    _9.x = _Time.y + _T;
    _9.x *= 0.0001388888922519981861114501953125f;
    _37 = _9.x >= (-_9.x);
    _9.x = frac(abs(_9.x));
    float _51;
    if (_37)
    {
        _51 = _9.x;
    }
    else
    {
        _51 = -_9.x;
    }
    _9.x = _51;
    float2 _70 = vs_TEXCOORD0 * _Size.xx;
    _9 = float4(_9.x, _70.x, _70.y, _9.w);
    float3 _79 = _9.xyx * float3(7200.0f, 2.0f, 1800.0f);
    _9 = float4(_79.x, _79.y, _9.z, _79.z);
    _9.z = (_9.z * 1.0f) + _9.w;
    float3 _95 = frac(_9.yzz);
    _92 = float4(_95.x, _95.y, _95.z, _92.w);
    float3 _103 = _92.xyz + float3(-0.5f, -0.5f, -1.0f);
    _92 = float4(_103.x, _103.y, _103.z, _92.w);
    float2 _110 = floor(_9.yz);
    _107 = float3(_110.x, _110.y, _107.z);
    float2 _119 = _107.xy * float2(123.339996337890625f, 345.45001220703125f);
    _113 = float3(_119.x, _119.y, _113.z);
    float2 _124 = frac(_113.xy);
    _113 = float3(_124.x, _124.y, _113.z);
    float2 _131 = _113.xy + 34.345001220703125f.xx;
    _107 = float3(_131.x, _131.y, _107.z);
    _134 = dot(_113.xy, _107.xy);
    float2 _144 = _134.xx + _113.xy;
    _113 = float3(_144.x, _144.y, _113.z);
    _113.x = _113.y * _113.x;
    _113.x = frac(_113.x);
    _9.x = (_113.x * 6.283100128173828125f) + _9.x;
    _113.x += (-0.5f);
    _113.x *= 0.800000011920928955078125f;
    _174 = (-abs(_113.x)) + 0.4000000059604644775390625f;
    float2 _186 = vs_TEXCOORD0.yy * float2(30.0f, 10.0f);
    _107 = float3(_186.x, _186.y, _107.z);
    float2 _191 = sin(_107.xy);
    _107 = float3(_191.x, _191.y, _107.z);
    _174 *= _107.x;
    _134 = _107.y * _107.y;
    _203 = _134 * _134;
    _134 *= _203;
    _174 = _134 * _174;
    _107.x = (_174 * 0.449999988079071044921875f) + _113.x;
    _113.x = sin(_9.x);
    _113.x = (_113.x * 0.5f) + _9.x;
    _113.x = sin(-_113.x);
    _174 = _92.x + (-_107.x);
    _174 *= _174;
    _107.y = (_113.x * 0.449999988079071044921875f) + (-_174);
    float2 _258 = _92.xy + (-_107.xy);
    _113 = float3(_258.x, _258.y, _113.z);
    float2 _264 = _113.xy * float2(0.5f, 1.0f);
    _113 = float3(_264.x, _113.y, _264.y);
    _203 = dot(_113.xz, _113.xz);
    _203 = sqrt(_203);
    _203 += (-0.0500000007450580596923828125f);
    _203 *= (-49.999996185302734375f);
    _203 = clamp(_203, 0.0f, 1.0f);
    _283 = (_203 * (-2.0f)) + 3.0f;
    _203 *= _203;
    _203 *= _283;
    _107.z = _9.x * 0.25f;
    float2 _305 = _92.xy + (-_107.xz);
    _92 = float4(_305.x, _305.y, _92.z, _92.w);
    float2 _313 = _92.xy * float2(0.5f, 8.0f);
    _308 = float4(_313.x, _313.y, _308.z, _308.w);
    _9.x = frac(_308.y);
    _9.x += (-0.5f);
    _308.z = _9.x * 0.125f;
    _9.x = dot(_308.xz, _308.xz);
    _9.x = sqrt(_9.x);
    _9.x += (-0.02999999932944774627685546875f);
    _9.x *= (-50.0f);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _92.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _92.x;
    _174 = (_113.y * 1.0f) + 0.0500000007450580596923828125f;
    _174 *= 10.0f;
    _174 = clamp(_174, 0.0f, 1.0f);
    _92.x = (_174 * (-2.0f)) + 3.0f;
    _174 *= _174;
    _174 *= _92.x;
    _92.x = _107.y + (-0.5f);
    _92.x = 1.0f / _92.x;
    _92.x *= _92.z;
    _92.x = min(_92.x, 1.0f);
    _408 = (_92.x * (-2.0f)) + 3.0f;
    _92.x *= _92.x;
    _92.x *= _408;
    _174 *= _92.x;
    _9.x = _174 * _9.x;
    _92.x = abs(_113.x) + (-0.0500000007450580596923828125f);
    _92.x *= (-99.9999847412109375f);
    _92.x = clamp(_92.x, 0.0f, 1.0f);
    _408 = (_92.x * (-2.0f)) + 3.0f;
    _92.x *= _92.x;
    _92.x *= _408;
    _174 *= _92.x;
    float2 _472 = float2(_GW_RainOff, _GW_SnowOff);
    _92 = float4(_472.x, _472.y, _92.z, _92.w);
    float2 _479 = clamp(_92.xy, 0.0f.xx, 1.0f.xx);
    _92 = float4(_479.x, _479.y, _92.z, _92.w);
    float2 _486 = (-_92.xy) + 1.0f.xx;
    _92 = float4(_486.x, _486.y, _92.z, _92.w);
    float2 _498 = _92.xy * float2(_RainAmount, _SnowAmount);
    _92 = float4(_498.x, _498.y, _92.z, _92.w);
    _502.x = _92.x * _203;
    _9.x *= _92.x;
    float2 _518 = _308.xz * _9.xx;
    _107 = float3(_518.x, _518.y, _107.z);
    float2 _528 = (_502.xx * _113.xz) + _107.xy;
    _113 = float3(_528.x, _113.y, _528.y);
    _107 = vs_TEXCOORD2 + (-_WorldSpaceCameraPos);
    _502.x = dot(_107, _107);
    _502.x = rsqrt(_502.x);
    _107 = _502.xxx * _107;
    _502.x = _Distortion * 0.5f;
    _308.x = _113.x * transpose(unity_CameraToWorld)[0].x;
    _308.y = _113.x * transpose(unity_CameraToWorld)[1].x;
    _308.z = _113.x * transpose(unity_CameraToWorld)[2].x;
    _576.x = _113.z * transpose(unity_CameraToWorld)[0].y;
    _576.y = _113.z * transpose(unity_CameraToWorld)[1].y;
    _576.z = _113.z * transpose(unity_CameraToWorld)[2].y;
    float3 _599 = _308.xyz + _576.xyz;
    _308 = float4(_599.x, _599.y, _599.z, _308.w);
    float3 _608 = (_308.xyz * _502.xxx) + _107;
    _308 = float4(_608.x, _608.y, _608.z, _308.w);
    _113.x = dot(_308.xyz, _308.xyz);
    _113.x = rsqrt(_113.x);
    float3 _625 = _113.xxx * _308.xyz;
    _308 = float4(_625.x, _625.y, _625.z, _308.w);
    _628 = _SkyTex.Sample(sampler_SkyTex, _107);
    _576 = _628 * float4(float4(_SkyIntensity, _SkyIntensity, _SkyIntensity, _SkyIntensity));
    _653 = _SkyTex.Sample(sampler_SkyTex, _308.xyz);
    _9.x = (_203 * _92.x) + _9.x;
    _9.x = (_174 * _92.x) + _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _308 = (_653 * float4(float4(_SkyIntensity, _SkyIntensity, _SkyIntensity, _SkyIntensity))) + (-_576);
    _9 = (_9.xxxx * _308) + _576;
    _703 = 9.9999997473787516355514526367188e-06f < abs(_107.y);
    _709 = _107.y < 0.0f;
    _703 = _709 && _703;
    if (_703)
    {
        _92.x = (-_WorldSpaceCameraPos.y) + _GroundY;
        _92.x /= _107.y;
        _709 = 9.9999997473787516355514526367188e-05f < _92.x;
        if (_709)
        {
            _502 = (_107.xz * _92.xx) + _WorldSpaceCameraPos.xz;
            _502 *= float2(float2(_GroundScale, _GroundScale));
            _653 = _GroundTex.Sample(sampler_GroundTex, _502);
            _308 = _653 * _GroundTint;
            _709 = 0.001000000047497451305389404296875f < _GroundFadeDist;
            _92.x /= _GroundFadeDist;
            _92.x = (-_92.x) + 1.0f;
            _92.x = clamp(_92.x, 0.0f, 1.0f);
            float _794;
            if (_709)
            {
                _794 = _92.x;
            }
            else
            {
                _794 = 1.0f;
            }
            _92.x = _794;
            _653 = _308;
        }
        else
        {
            _92.x = 0.0f;
            _653.x = 0.0f;
            _653.y = 0.0f;
            _653.z = 0.0f;
            _653.w = 0.0f;
        }
    }
    else
    {
        _92.x = 0.0f;
        _653.x = 0.0f;
        _653.y = 0.0f;
        _653.z = 0.0f;
        _653.w = 0.0f;
    }
    _308 = (-_9) + _653;
    _9 = (_92.xxxx * _308) + _9;
    _703 = 0.001000000047497451305389404296875f < _92.y;
    if (_703)
    {
        float3 _835 = _SkyTex.Sample(sampler_SkyTex, float3(0.0f, 1.0f, 0.0f)).xyz;
        _831 = float4(_835.x, _831.y, _835.y, _835.z);
        float3 _851 = _831.xzw * float3(float3(_SkyIntensity, _SkyIntensity, _SkyIntensity));
        _92 = float4(_851.x, _92.y, _851.y, _851.z);
        float3 _862 = _SnowColor.xyz * _SnowBright.xxx;
        _576 = float4(_862.x, _862.y, _862.z, _576.w);
        _92.x = dot(_92.xzw, float3(0.300000011920928955078125f, 0.589999973773956298828125f, 0.10999999940395355224609375f));
        _92.x += _92.x;
        _92.x = clamp(_92.x, 0.0f, 1.0f);
        _92.x = (_92.x * 0.4000000059604644775390625f) + 0.60000002384185791015625f;
        _502.x = _92.y * _SnowHaze;
        _203 = abs(_107.y) * 3.3333332538604736328125f;
        _203 = min(_203, 1.0f);
        _283 = (_203 * (-2.0f)) + 3.0f;
        _203 *= _203;
        _203 = ((-_283) * _203) + 1.0f;
        _502.x = _203 * _502.x;
        _919 = (-_9.xyz) + _SnowHazeColor.xyz;
        _919 = (_502.xxx * _919) + _9.xyz;
        _502 = _WorldSpaceCameraPos.xz + (-_SnowCenter.xz);
        _283 = dot(_107.xz, _107.xz);
        _949 = _283 >= 9.9999999747524270787835121154785e-07f;
        if (_949)
        {
            _956 = dot(_502, _107.xz);
            _961.x = dot(_502, _502);
            _961.x = ((-_SnowNear) * _SnowNear) + _961.x;
            _961.x = _283 * _961.x;
            _961.x = (_956 * _956) + (-_961.x);
            _990 = _961.x >= 0.0f;
            if (_990)
            {
                _961.x = sqrt(_961.x);
                _956 = (-_956) + _961.x;
                _956 /= _283;
                _1009 = 0.0f < _956;
                if (_1009)
                {
                    float3 _1021 = (_107 * _956.xxx) + _WorldSpaceCameraPos;
                    _961 = float4(_1021.x, _1021.y, _1021.z, _961.w);
                    _1024 = _961.y + (-_GroundY);
                    _1031.x = _SnowFlakeSize * 3.0f;
                    _1031.x = max(_1031.x, 0.0500000007450580596923828125f);
                    _1024 /= _1031.x;
                    _1024 = clamp(_1024, 0.0f, 1.0f);
                    _1047 = 0.0f < _1024;
                    if (_1047)
                    {
                        _1031.x = _SnowNear * 6.283185482025146484375f;
                        _1031.x /= _SnowCell;
                        _1031.x = round(_1031.x);
                        _1031.x = max(_1031.x, 1.0f);
                        float2 _1079 = _961.zx + (-_SnowCenter.zx);
                        _961 = float4(_1079.x, _961.y, _1079.y, _961.w);
                        _1082.x = min(abs(_961.z), abs(_961.x));
                        _1091 = max(abs(_961.z), abs(_961.x));
                        _1091 = 1.0f / _1091;
                        _1082.x = _1091 * _1082.x;
                        _1091 = _1082.x * _1082.x;
                        _1111 = (_1091 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1111 = (_1091 * _1111) + 0.1801410019397735595703125f;
                        _1111 = (_1091 * _1111) + (-0.33029949665069580078125f);
                        _1091 = (_1091 * _1111) + 0.999866008758544921875f;
                        _1111 = _1091 * _1082.x;
                        _1136 = abs(_961.z) < abs(_961.x);
                        _1111 = (_1111 * (-2.0f)) + 1.57079637050628662109375f;
                        _1111 = _1136 ? _1111 : 0.0f;
                        _1082.x = (_1082.x * _1091) + _1111;
                        _1158 = _961.z < (-_961.z);
                        _1091 = _1158 ? (-3.1415927410125732421875f) : 0.0f;
                        _1082.x = _1091 + _1082.x;
                        _1091 = min(_961.z, _961.x);
                        _961.x = max(_961.z, _961.x);
                        _1184 = _1091 < (-_1091);
                        _1009 = _961.x >= (-_961.x);
                        _1009 = _1009 && _1184;
                        float _1199;
                        if (_1009)
                        {
                            _1199 = -_1082.x;
                        }
                        else
                        {
                            _1199 = _1082.x;
                        }
                        _961.x = _1199;
                        _961.x = _1031.x * _961.x;
                        _1216 = _961.y / _SnowCell;
                        float2 _1232 = _Time.yy * float2(_SnowSpeed, _SnowWind);
                        _1082 = float3(_1232.x, _1232.y, _1082.z);
                        _1235 = _1082.x / _SnowCell;
                        _961.y = _1235 + _1216;
                        _1235 = _1082.y * _SnowSpeed;
                        _1235 /= _SnowCell;
                        _961.x = (_961.x * 0.15915493667125701904296875f) + _1235;
                        _1235 = floor(_961.x);
                        _1264.z = floor(_961.y);
                        _1082.x = _1235 / _1031.x;
                        _1082.x = floor(_1082.x);
                        _1264.x = ((-_1031.x) * _1082.x) + _1235;
                        float2 _1289 = frac(_961.xy);
                        _1031 = float3(_1289.x, _1289.y, _1031.z);
                        float3 _1298 = _1264.xzx * float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _961 = float4(_1298.x, _1298.y, _1298.z, _961.w);
                        float3 _1303 = frac(_961.xyz);
                        _961 = float4(_1303.x, _1303.y, _1303.z, _961.w);
                        _1306 = _961.yzx + 33.3300018310546875f.xxx;
                        _1091 = dot(_961.zyx, _1306);
                        float3 _1320 = _961.xyz + _1091.xxx;
                        _961 = float4(_1320.x, _1320.y, _1320.z, _961.w);
                        _1306 = _961.yxx + _961.zzy;
                        float3 _1331 = _961.xyz * _1306;
                        _961 = float4(_1331.x, _1331.y, _1331.z, _961.w);
                        float3 _1336 = frac(_961.xyz);
                        _961 = float4(_1336.x, _1336.y, _1336.z, _961.w);
                        _1184 = _SnowDensity >= _961.z;
                        _308 = _1264.zxzx + 3.099999904632568359375f.xxxx;
                        _308 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _308 = frac(_308);
                        float3 _1357 = _308.wzx + 33.3300018310546875f.xxx;
                        _1264 = float4(_1357.x, _1357.y, _1357.z, _1264.w);
                        _1091 = dot(_308.zwx, _1264.xyz);
                        _308 += _1091.xxxx;
                        _1264 = _308.wxxx + _308.zzwz;
                        _308 *= _1264;
                        _308 = frac(_308);
                        float2 _1385 = (_961.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _1264 = float4(_1264.x, _1385.x, _1385.y, _1264.w);
                        _961.x = _308.x * 6.283100128173828125f;
                        _1306 = (_308.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _961.x = (_Time.y * _1306.x) + _961.x;
                        _961.x = sin(_961.x);
                        _961.x *= _SnowWobble;
                        _1264.x = (_961.x * 0.1500000059604644775390625f) + _1264.y;
                        _961.x = _1306.y * _SnowFlakeSize;
                        _1216 = _956 * 0.00179999996908009052276611328125f;
                        _961.y = max(_1216, _961.x);
                        _1091 = _961.y / _SnowCell;
                        float2 _1451 = _961.xy * _961.xy;
                        _961 = float4(_1451.x, _1451.y, _961.z, _961.w);
                        _961.x /= _961.y;
                        _961.x = min(_961.x, 1.0f);
                        float2 _1469 = _1031.xy + (-_1264.xz);
                        _1031 = float3(_1469.x, _1469.y, _1031.z);
                        _1216 = dot(_1031.xy, _1031.xy);
                        _1216 = sqrt(_1216);
                        _1031.x = _1091 * (-0.75f);
                        _1216 = (-_1091) + _1216;
                        _1031.x = 1.0f / _1031.x;
                        _1216 *= _1031.x;
                        _1216 = clamp(_1216, 0.0f, 1.0f);
                        _1031.x = (_1216 * (-2.0f)) + 3.0f;
                        _1216 *= _1216;
                        _1216 *= _1031.x;
                        _961.x *= _1216;
                        _961.x = _1024 * _961.x;
                        _961.x = _1306.z * _961.x;
                        float _1525;
                        if (_1184)
                        {
                            _1525 = _961.x;
                        }
                        else
                        {
                            _1525 = 0.0f;
                        }
                        _961.x = _1525;
                    }
                    else
                    {
                        _961.x = 0.0f;
                    }
                }
                else
                {
                    _956 = 0.0f;
                    _961.x = 0.0f;
                }
            }
            else
            {
                _956 = 0.0f;
                _961.x = 0.0f;
            }
        }
        else
        {
            _956 = 0.0f;
            _961.x = 0.0f;
        }
        _956 /= _SnowFadeDist;
        _956 = (-_956) + 1.0f;
        _956 = clamp(_956, 0.0f, 1.0f);
        if (_949)
        {
            _1216 = _SnowRingStep + _SnowNear;
            _1235 = dot(_502, _107.xz);
            _1024 = dot(_502, _502);
            _1024 = ((-_1216) * _1216) + _1024;
            _1024 = _283 * _1024;
            _1024 = (_1235 * _1235) + (-_1024);
            _1047 = _1024 >= 0.0f;
            if (_1047)
            {
                _1024 = sqrt(_1024);
                _1235 = _1024 + (-_1235);
                _1235 /= _283;
                _1596 = 0.0f < _1235;
                if (_1596)
                {
                    _1031 = (_107 * _1235.xxx) + _WorldSpaceCameraPos;
                    _1024 = _1031.y + (-_GroundY);
                    _1111 = _SnowFlakeSize * 3.0f;
                    _1111 = max(_1111, 0.0500000007450580596923828125f);
                    _1024 /= _1111;
                    _1024 = clamp(_1024, 0.0f, 1.0f);
                    _1625 = 0.0f < _1024;
                    if (_1625)
                    {
                        _1111 = _Time.y + 13.1000003814697265625f;
                        _1216 *= 6.283185482025146484375f;
                        _1216 /= _SnowCell;
                        _1216 = round(_1216);
                        _1216 = max(_1216, 1.0f);
                        float2 _1651 = _1031.zx + (-_SnowCenter.zx);
                        _1031 = float3(_1651.x, _1031.y, _1651.y);
                        _1264.x = min(abs(_1031.z), abs(_1031.x));
                        _1662.x = max(abs(_1031.z), abs(_1031.x));
                        _1662.x = 1.0f / _1662.x;
                        _1264.x = _1662.x * _1264.x;
                        _1662.x = _1264.x * _1264.x;
                        _1687 = (_1662.x * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1687 = (_1662.x * _1687) + 0.1801410019397735595703125f;
                        _1687 = (_1662.x * _1687) + (-0.33029949665069580078125f);
                        _1662.x = (_1662.x * _1687) + 0.999866008758544921875f;
                        _1687 = _1662.x * _1264.x;
                        _1713 = abs(_1031.z) < abs(_1031.x);
                        _1687 = (_1687 * (-2.0f)) + 1.57079637050628662109375f;
                        _1687 = _1713 ? _1687 : 0.0f;
                        _1264.x = (_1264.x * _1662.x) + _1687;
                        _1735 = _1031.z < (-_1031.z);
                        _1662.x = _1735 ? (-3.1415927410125732421875f) : 0.0f;
                        _1264.x = _1662.x + _1264.x;
                        _1662.x = min(_1031.z, _1031.x);
                        _1031.x = max(_1031.z, _1031.x);
                        _1158 = _1662.x < (-_1662.x);
                        _1047 = _1031.x >= (-_1031.x);
                        _1047 = _1047 && _1158;
                        float _1779;
                        if (_1047)
                        {
                            _1779 = -_1264.x;
                        }
                        else
                        {
                            _1779 = _1264.x;
                        }
                        _1031.x = _1779;
                        _1031.x = _1216 * _1031.x;
                        _1082.x = _1031.y / _SnowCell;
                        float2 _1808 = _1111.xx * float2(_SnowSpeed, _SnowWind);
                        _1264 = float4(_1808.x, _1808.y, _1264.z, _1264.w);
                        _1091 = _1264.x / _SnowCell;
                        _1031.y = _1091 + _1082.x;
                        _1091 = _1264.y * _SnowSpeed;
                        _1091 /= _SnowCell;
                        _1031.x = (_1031.x * 0.15915493667125701904296875f) + _1091;
                        _1091 = floor(_1031.x);
                        _1264.z = floor(_1031.y);
                        _1662.x = _1091 / _1216;
                        _1662.x = floor(_1662.x);
                        _1264.x = ((-_1216) * _1662.x) + _1091;
                        float2 _1861 = frac(_1031.xy);
                        _1306 = float3(_1861.x, _1861.y, _1306.z);
                        _1031 = _1264.xzx + 17.1299991607666015625f.xxx;
                        _1031 *= float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _1031 = frac(_1031);
                        _1873 = _1031.yzx + 33.3300018310546875f.xxx;
                        _1216 = dot(_1031.zyx, _1873);
                        _1031 = _1216.xxx + _1031;
                        _1873 = _1031.yxx + _1031.zzy;
                        _1031 *= _1873;
                        _1031 = frac(_1031);
                        _990 = _SnowDensity >= _1031.z;
                        _308 = _1264.zxzx + 8.799999237060546875f.xxxx;
                        _308 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _308 = frac(_308);
                        float3 _1911 = _308.wzx + 33.3300018310546875f.xxx;
                        _1264 = float4(_1911.x, _1911.y, _1911.z, _1264.w);
                        _1091 = dot(_308.zwx, _1264.xyz);
                        _308 += _1091.xxxx;
                        _1264 = _308.wxxx + _308.zzwz;
                        _308 *= _1264;
                        _308 = frac(_308);
                        float2 _1936 = (_1031.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _1031 = float3(_1031.x, _1936.x, _1936.y);
                        _1264.x = _308.x * 6.283100128173828125f;
                        _1662 = (_308.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _1111 = (_1111 * _1662.x) + _1264.x;
                        _1111 = sin(_1111);
                        _1111 *= _SnowWobble;
                        _1031.x = (_1111 * 0.1500000059604644775390625f) + _1031.y;
                        _1082.x = _1662.y * _SnowFlakeSize;
                        _1111 = _1235 * 0.00179999996908009052276611328125f;
                        _1082.z = max(_1111, _1082.x);
                        _1264.x = _1082.z / _SnowCell;
                        float2 _1989 = _1082.xz * _1082.xz;
                        _1082 = float3(_1989.x, _1082.y, _1989.y);
                        _1082.x /= _1082.z;
                        _1082.x = min(_1082.x, 1.0f);
                        float2 _2007 = (-_1031.xz) + _1306.xy;
                        _1031 = float3(_2007.x, _1031.y, _2007.y);
                        _1031.x = dot(_1031.xz, _1031.xz);
                        _1031.x = sqrt(_1031.x);
                        _1091 = _1264.x * (-0.75f);
                        _1031.x = (-_1264.x) + _1031.x;
                        _1091 = 1.0f / _1091;
                        _1031.x = _1091 * _1031.x;
                        _1031.x = clamp(_1031.x, 0.0f, 1.0f);
                        _1091 = (_1031.x * (-2.0f)) + 3.0f;
                        _1031.x *= _1031.x;
                        _1031.x *= _1091;
                        _1031.x = _1082.x * _1031.x;
                        _1024 *= _1031.x;
                        _1024 = _1662.z * _1024;
                        _1216 = _990 ? _1024 : 0.0f;
                    }
                    else
                    {
                        _1216 = 0.0f;
                    }
                }
                else
                {
                    _1216 = 0.0f;
                    _1235 = 0.0f;
                }
            }
            else
            {
                _1216 = 0.0f;
                _1235 = 0.0f;
            }
        }
        else
        {
            _1216 = 0.0f;
            _1235 = 0.0f;
        }
        _1235 /= _SnowFadeDist;
        _1235 = (-_1235) + 1.0f;
        _1235 = clamp(_1235, 0.0f, 1.0f);
        _1216 = _1235 * _1216;
        _956 = (_961.x * _956) + _1216;
        if (_949)
        {
            _2098 = (_SnowRingStep * 2.0f) + _SnowNear;
            _961.x = dot(_502, _107.xz);
            _502.x = dot(_502, _502);
            _502.x = ((-_2098) * _2098) + _502.x;
            _502.x *= _283;
            _502.x = (_961.x * _961.x) + (-_502.x);
            _2137 = _502.x >= 0.0f;
            if (_2137)
            {
                _502.x = sqrt(_502.x);
                _502.x += (-_961.x);
                _502.x /= _283;
                _2137 = 0.0f < _502.x;
                if (_2137)
                {
                    _107 = (_107 * _502.xxx) + _WorldSpaceCameraPos;
                    _203 = _107.y + (-_GroundY);
                    _283 = _SnowFlakeSize * 3.0f;
                    _283 = max(_283, 0.0500000007450580596923828125f);
                    _203 /= _283;
                    _203 = clamp(_203, 0.0f, 1.0f);
                    _2189 = 0.0f < _203;
                    if (_2189)
                    {
                        _283 = _Time.y + 26.200000762939453125f;
                        _2098 *= 6.283185482025146484375f;
                        _2098 /= _SnowCell;
                        _2098 = round(_2098);
                        _2098 = max(_2098, 1.0f);
                        float2 _2215 = _107.zx + (-_SnowCenter.zx);
                        _107 = float3(_2215.x, _107.y, _2215.y);
                        _961.x = min(abs(_107.z), abs(_107.x));
                        _1216 = max(abs(_107.z), abs(_107.x));
                        _1216 = 1.0f / _1216;
                        _961.x = _1216 * _961.x;
                        _1216 = _961.x * _961.x;
                        _1235 = (_1216 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1235 = (_1216 * _1235) + 0.1801410019397735595703125f;
                        _1235 = (_1216 * _1235) + (-0.33029949665069580078125f);
                        _1216 = (_1216 * _1235) + 0.999866008758544921875f;
                        _1235 = _1216 * _961.x;
                        _1596 = abs(_107.z) < abs(_107.x);
                        _1235 = (_1235 * (-2.0f)) + 1.57079637050628662109375f;
                        _1235 = _1596 ? _1235 : 0.0f;
                        _961.x = (_961.x * _1216) + _1235;
                        _990 = _107.z < (-_107.z);
                        _1216 = _990 ? (-3.1415927410125732421875f) : 0.0f;
                        _961.x = _1216 + _961.x;
                        _1216 = min(_107.z, _107.x);
                        _107.x = max(_107.z, _107.x);
                        _2308 = _1216 < (-_1216);
                        _2313 = _107.x >= (-_107.x);
                        _2313 = _2313 && _2308;
                        float _2324;
                        if (_2313)
                        {
                            _2324 = -_961.x;
                        }
                        else
                        {
                            _2324 = _961.x;
                        }
                        _107.x = _2324;
                        _107.x = _2098 * _107.x;
                        _2340.x = _107.y / _SnowCell;
                        float2 _2354 = _283.xx * float2(_SnowSpeed, _SnowWind);
                        _961 = float4(_2354.x, _2354.y, _961.z, _961.w);
                        _2357 = _961.x / _SnowCell;
                        _107.y = _2357 + _2340.x;
                        _2357 = _961.y * _SnowSpeed;
                        _2357 /= _SnowCell;
                        _107.x = (_107.x * 0.15915493667125701904296875f) + _2357;
                        _2357 = floor(_107.x);
                        _961.z = floor(_107.y);
                        _1216 = _2357 / _2098;
                        _1216 = floor(_1216);
                        _961.x = ((-_2098) * _1216) + _2357;
                        float2 _2404 = frac(_107.xy);
                        _1031 = float3(_2404.x, _2404.y, _1031.z);
                        _107 = _961.xzx + 34.259998321533203125f.xxx;
                        _107 *= float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _107 = frac(_107);
                        float3 _2418 = _107.yzx + 33.3300018310546875f.xxx;
                        _1264 = float4(_2418.x, _2418.y, _2418.z, _1264.w);
                        _2098 = dot(_107.zyx, _1264.xyz);
                        _107 += _2098.xxx;
                        float3 _2434 = _107.yxx + _107.zzy;
                        _1264 = float4(_2434.x, _2434.y, _2434.z, _1264.w);
                        _107 *= _1264.xyz;
                        _107 = frac(_107);
                        _2308 = _SnowDensity >= _107.z;
                        _308 = _961.zxzx + 14.5f.xxxx;
                        _308 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _308 = frac(_308);
                        float3 _2459 = _308.wzx + 33.3300018310546875f.xxx;
                        _961 = float4(_2459.x, _2459.y, _2459.z, _961.w);
                        _2098 = dot(_308.zwx, _961.xyz);
                        _308 += _2098.xxxx;
                        _961 = _308.wxxx + _308.zzwz;
                        _308 *= _961;
                        _308 = frac(_308);
                        float2 _2484 = (_107.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _961 = float4(_961.x, _2484.x, _2484.y, _961.w);
                        _107.x = _308.x * 6.283100128173828125f;
                        float3 _2494 = (_308.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _1264 = float4(_2494.x, _2494.y, _2494.z, _1264.w);
                        _107.x = (_283 * _1264.x) + _107.x;
                        _107.x = sin(_107.x);
                        _107.x *= _SnowWobble;
                        _961.x = (_107.x * 0.1500000059604644775390625f) + _961.y;
                        _107.x = _1264.y * _SnowFlakeSize;
                        _2340.x = _502.x * 0.00179999996908009052276611328125f;
                        _107.y = max(_2340.x, _107.x);
                        _283 = _107.y / _SnowCell;
                        float2 _2547 = _107.xy * _107.xy;
                        _107 = float3(_2547.x, _2547.y, _107.z);
                        _107.x /= _107.y;
                        _107.x = min(_107.x, 1.0f);
                        float2 _2565 = (-_961.xz) + _1031.xy;
                        _961 = float4(_2565.x, _2565.y, _961.z, _961.w);
                        _2340.x = dot(_961.xy, _961.xy);
                        _2340.x = sqrt(_2340.x);
                        _2098 = _283 * (-0.75f);
                        _2340.x = (-_283) + _2340.x;
                        _283 = 1.0f / _2098;
                        _2340.x = _283 * _2340.x;
                        _2340.x = clamp(_2340.x, 0.0f, 1.0f);
                        _283 = (_2340.x * (-2.0f)) + 3.0f;
                        _2340.x *= _2340.x;
                        _2340.x *= _283;
                        _107.x *= _2340.x;
                        _203 *= _107.x;
                        _203 = _1264.z * _203;
                        _203 = _2308 ? _203 : 0.0f;
                    }
                    else
                    {
                        _203 = 0.0f;
                    }
                }
                else
                {
                    _502.x = 0.0f;
                    _203 = 0.0f;
                }
            }
            else
            {
                _502.x = 0.0f;
                _203 = 0.0f;
            }
        }
        else
        {
            _502.x = 0.0f;
            _203 = 0.0f;
        }
        _502.x /= _SnowFadeDist;
        _502.x = (-_502.x) + 1.0f;
        _502.x = clamp(_502.x, 0.0f, 1.0f);
        _502.x = (_203 * _502.x) + _956;
        _502.x = min(_502.x, 1.0f);
        _408 = _92.y * _502.x;
        _408 *= _SnowColor.w;
        float3 _2678 = (_576.xyz * _92.xxx) + (-_919);
        _92 = float4(_2678.x, _92.y, _2678.y, _2678.z);
        float3 _2687 = (_408.xxx * _92.xzw) + _919;
        _92 = float4(_2687.x, _2687.y, _2687.z, _92.w);
        _831 = float4(_92.xyz.x, _92.xyz.y, _92.xyz.z, _831.w);
    }
    else
    {
        _831 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _831.w);
    }
    _107.x = vs_TEXCOORD1;
    _107.x = clamp(_107.x, 0.0f, 1.0f);
    _2340 = _831.xyz + (-unity_FogColor.xyz);
    float3 _2722 = (_107.xxx * _2340) + unity_FogColor.xyz;
    _9 = float4(_2722.x, _2722.y, _2722.z, _9.w);
    _2726 = _9;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._2726 = _2726;
    return stage_output;
}
#elif PORT_FS == 3
float4 _Time;
float4 unity_FogColor;
float _Size;
float _T;
float _Distortion;
float _SkyIntensity;
float _GroundY;
float _GroundScale;
float4 _GroundTint;
float _GroundFadeDist;
float _RainAmount;
float _SnowAmount;
float _SnowDensity;
float _SnowCell;
float _SnowNear;
float _SnowRingStep;
float _SnowFadeDist;
float _SnowFlakeSize;
float _SnowSpeed;
float _SnowWind;
float _SnowWobble;
float _SnowHaze;
float4 _SnowColor;
float4 _SnowCenter;
float4 _SnowHazeColor;
float _SnowBright;
float _GW_RainOff;
float _GW_SnowOff;

cbuffer UnityStereoGlobals
{
    float4 _UnityStereoGlobals_m0[8];
    float4 _UnityStereoGlobals_m128[8];
    float4 _UnityStereoGlobals_m256[8];
    float4x4 unity_StereoMatrixVP[2];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4x4 unity_StereoCameraToWorld[2];
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};

TextureCube<float4> _SkyTex;
SamplerState sampler_SkyTex;
Texture2D<float4> _GroundTex;
SamplerState sampler_GroundTex;

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float vs_TEXCOORD1;
static float4 _2736;

struct SPIRV_Cross_Output
{
    float4 _2736 : SV_Target0;
};

static float4 _9;
static bool _34;
static float4 _90;
static float3 _105;
static float3 _111;
static float _132;
static float _172;
static float _201;
static float _281;
static float4 _306;
static float _406;
static float2 _500;
static float4 _589;
static float4 _641;
static float4 _666;
static bool _716;
static bool _722;
static float4 _842;
static float3 _930;
static bool _960;
static float _967;
static float4 _972;
static bool _1001;
static bool _1020;
static float _1035;
static float3 _1042;
static bool _1058;
static float3 _1093;
static float _1102;
static float _1122;
static bool _1147;
static bool _1169;
static bool _1195;
static float _1227;
static float _1246;
static float4 _1275;
static float3 _1317;
static bool _1607;
static bool _1636;
static float3 _1673;
static float _1698;
static bool _1724;
static bool _1746;
static float3 _1884;
static float _2109;
static bool _2148;
static bool _2200;
static bool _2319;
static bool _2324;
static float3 _2351;
static float _2368;

void frag_inner()
{
    _9.x = _Time.y + _T;
    _9.x *= 0.0001388888922519981861114501953125f;
    _34 = _9.x >= (-_9.x);
    _9.x = frac(abs(_9.x));
    float _48;
    if (_34)
    {
        _48 = _9.x;
    }
    else
    {
        _48 = -_9.x;
    }
    _9.x = _48;
    float2 _67 = vs_TEXCOORD0 * _Size.xx;
    _9 = float4(_9.x, _67.x, _67.y, _9.w);
    float3 _77 = _9.xyx * float3(7200.0f, 2.0f, 1800.0f);
    _9 = float4(_77.x, _77.y, _9.z, _77.z);
    _9.z = (_9.z * 1.0f) + _9.w;
    float3 _93 = frac(_9.yzz);
    _90 = float4(_93.x, _93.y, _93.z, _90.w);
    float3 _101 = _90.xyz + float3(-0.5f, -0.5f, -1.0f);
    _90 = float4(_101.x, _101.y, _101.z, _90.w);
    float2 _108 = floor(_9.yz);
    _105 = float3(_108.x, _108.y, _105.z);
    float2 _117 = _105.xy * float2(123.339996337890625f, 345.45001220703125f);
    _111 = float3(_117.x, _117.y, _111.z);
    float2 _122 = frac(_111.xy);
    _111 = float3(_122.x, _122.y, _111.z);
    float2 _129 = _111.xy + 34.345001220703125f.xx;
    _105 = float3(_129.x, _129.y, _105.z);
    _132 = dot(_111.xy, _105.xy);
    float2 _142 = _132.xx + _111.xy;
    _111 = float3(_142.x, _142.y, _111.z);
    _111.x = _111.y * _111.x;
    _111.x = frac(_111.x);
    _9.x = (_111.x * 6.283100128173828125f) + _9.x;
    _111.x += (-0.5f);
    _111.x *= 0.800000011920928955078125f;
    _172 = (-abs(_111.x)) + 0.4000000059604644775390625f;
    float2 _184 = vs_TEXCOORD0.yy * float2(30.0f, 10.0f);
    _105 = float3(_184.x, _184.y, _105.z);
    float2 _189 = sin(_105.xy);
    _105 = float3(_189.x, _189.y, _105.z);
    _172 *= _105.x;
    _132 = _105.y * _105.y;
    _201 = _132 * _132;
    _132 *= _201;
    _172 = _132 * _172;
    _105.x = (_172 * 0.449999988079071044921875f) + _111.x;
    _111.x = sin(_9.x);
    _111.x = (_111.x * 0.5f) + _9.x;
    _111.x = sin(-_111.x);
    _172 = _90.x + (-_105.x);
    _172 *= _172;
    _105.y = (_111.x * 0.449999988079071044921875f) + (-_172);
    float2 _256 = _90.xy + (-_105.xy);
    _111 = float3(_256.x, _256.y, _111.z);
    float2 _262 = _111.xy * float2(0.5f, 1.0f);
    _111 = float3(_262.x, _111.y, _262.y);
    _201 = dot(_111.xz, _111.xz);
    _201 = sqrt(_201);
    _201 += (-0.0500000007450580596923828125f);
    _201 *= (-49.999996185302734375f);
    _201 = clamp(_201, 0.0f, 1.0f);
    _281 = (_201 * (-2.0f)) + 3.0f;
    _201 *= _201;
    _201 *= _281;
    _105.z = _9.x * 0.25f;
    float2 _303 = _90.xy + (-_105.xz);
    _90 = float4(_303.x, _303.y, _90.z, _90.w);
    float2 _311 = _90.xy * float2(0.5f, 8.0f);
    _306 = float4(_311.x, _311.y, _306.z, _306.w);
    _9.x = frac(_306.y);
    _9.x += (-0.5f);
    _306.z = _9.x * 0.125f;
    _9.x = dot(_306.xz, _306.xz);
    _9.x = sqrt(_9.x);
    _9.x += (-0.02999999932944774627685546875f);
    _9.x *= (-50.0f);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _90.x = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _90.x;
    _172 = (_111.y * 1.0f) + 0.0500000007450580596923828125f;
    _172 *= 10.0f;
    _172 = clamp(_172, 0.0f, 1.0f);
    _90.x = (_172 * (-2.0f)) + 3.0f;
    _172 *= _172;
    _172 *= _90.x;
    _90.x = _105.y + (-0.5f);
    _90.x = 1.0f / _90.x;
    _90.x *= _90.z;
    _90.x = min(_90.x, 1.0f);
    _406 = (_90.x * (-2.0f)) + 3.0f;
    _90.x *= _90.x;
    _90.x *= _406;
    _172 *= _90.x;
    _9.x = _172 * _9.x;
    _90.x = abs(_111.x) + (-0.0500000007450580596923828125f);
    _90.x *= (-99.9999847412109375f);
    _90.x = clamp(_90.x, 0.0f, 1.0f);
    _406 = (_90.x * (-2.0f)) + 3.0f;
    _90.x *= _90.x;
    _90.x *= _406;
    _172 *= _90.x;
    float2 _470 = float2(_GW_RainOff, _GW_SnowOff);
    _90 = float4(_470.x, _470.y, _90.z, _90.w);
    float2 _477 = clamp(_90.xy, 0.0f.xx, 1.0f.xx);
    _90 = float4(_477.x, _477.y, _90.z, _90.w);
    float2 _484 = (-_90.xy) + 1.0f.xx;
    _90 = float4(_484.x, _484.y, _90.z, _90.w);
    float2 _496 = _90.xy * float2(_RainAmount, _SnowAmount);
    _90 = float4(_496.x, _496.y, _90.z, _90.w);
    _500.x = _90.x * _201;
    _9.x *= _90.x;
    float2 _516 = _306.xz * _9.xx;
    _105 = float3(_516.x, _516.y, _105.z);
    float2 _526 = (_500.xx * _111.xz) + _105.xy;
    _111 = float3(_526.x, _111.y, _526.y);
    _105 = vs_TEXCOORD2 + (-unity_StereoWorldSpaceCameraPos[0]);
    _500.x = dot(_105, _105);
    _500.x = rsqrt(_500.x);
    _105 = _500.xxx * _105;
    _500.x = _Distortion * 0.5f;
    _306.x = _111.x * transpose(unity_StereoCameraToWorld[0])[0].x;
    _306.y = _111.x * transpose(unity_StereoCameraToWorld[0])[1].x;
    _306.z = _111.x * transpose(unity_StereoCameraToWorld[0])[2].x;
    _589.x = _111.z * transpose(unity_StereoCameraToWorld[0])[0].y;
    _589.y = _111.z * transpose(unity_StereoCameraToWorld[0])[1].y;
    _589.z = _111.z * transpose(unity_StereoCameraToWorld[0])[2].y;
    float3 _612 = _306.xyz + _589.xyz;
    _306 = float4(_612.x, _612.y, _612.z, _306.w);
    float3 _621 = (_306.xyz * _500.xxx) + _105;
    _306 = float4(_621.x, _621.y, _621.z, _306.w);
    _111.x = dot(_306.xyz, _306.xyz);
    _111.x = rsqrt(_111.x);
    float3 _638 = _111.xxx * _306.xyz;
    _306 = float4(_638.x, _638.y, _638.z, _306.w);
    _641 = _SkyTex.Sample(sampler_SkyTex, _105);
    _589 = _641 * float4(float4(_SkyIntensity, _SkyIntensity, _SkyIntensity, _SkyIntensity));
    _666 = _SkyTex.Sample(sampler_SkyTex, _306.xyz);
    _9.x = (_201 * _90.x) + _9.x;
    _9.x = (_172 * _90.x) + _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _306 = (_666 * float4(float4(_SkyIntensity, _SkyIntensity, _SkyIntensity, _SkyIntensity))) + (-_589);
    _9 = (_9.xxxx * _306) + _589;
    _716 = 9.9999997473787516355514526367188e-06f < abs(_105.y);
    _722 = _105.y < 0.0f;
    _716 = _722 && _716;
    if (_716)
    {
        _90.x = _GroundY + (-unity_StereoWorldSpaceCameraPos[0].y);
        _90.x /= _105.y;
        _722 = 9.9999997473787516355514526367188e-05f < _90.x;
        if (_722)
        {
            _500 = (_105.xz * _90.xx) + unity_StereoWorldSpaceCameraPos[0].xz;
            _500 *= float2(float2(_GroundScale, _GroundScale));
            _666 = _GroundTex.Sample(sampler_GroundTex, _500);
            _306 = _666 * _GroundTint;
            _722 = 0.001000000047497451305389404296875f < _GroundFadeDist;
            _90.x /= _GroundFadeDist;
            _90.x = (-_90.x) + 1.0f;
            _90.x = clamp(_90.x, 0.0f, 1.0f);
            float _805;
            if (_722)
            {
                _805 = _90.x;
            }
            else
            {
                _805 = 1.0f;
            }
            _90.x = _805;
            _666 = _306;
        }
        else
        {
            _90.x = 0.0f;
            _666.x = 0.0f;
            _666.y = 0.0f;
            _666.z = 0.0f;
            _666.w = 0.0f;
        }
    }
    else
    {
        _90.x = 0.0f;
        _666.x = 0.0f;
        _666.y = 0.0f;
        _666.z = 0.0f;
        _666.w = 0.0f;
    }
    _306 = (-_9) + _666;
    _9 = (_90.xxxx * _306) + _9;
    _716 = 0.001000000047497451305389404296875f < _90.y;
    if (_716)
    {
        float3 _846 = _SkyTex.Sample(sampler_SkyTex, float3(0.0f, 1.0f, 0.0f)).xyz;
        _842 = float4(_846.x, _842.y, _846.y, _846.z);
        float3 _862 = _842.xzw * float3(float3(_SkyIntensity, _SkyIntensity, _SkyIntensity));
        _90 = float4(_862.x, _90.y, _862.y, _862.z);
        float3 _873 = _SnowColor.xyz * _SnowBright.xxx;
        _589 = float4(_873.x, _873.y, _873.z, _589.w);
        _90.x = dot(_90.xzw, float3(0.300000011920928955078125f, 0.589999973773956298828125f, 0.10999999940395355224609375f));
        _90.x += _90.x;
        _90.x = clamp(_90.x, 0.0f, 1.0f);
        _90.x = (_90.x * 0.4000000059604644775390625f) + 0.60000002384185791015625f;
        _500.x = _90.y * _SnowHaze;
        _201 = abs(_105.y) * 3.3333332538604736328125f;
        _201 = min(_201, 1.0f);
        _281 = (_201 * (-2.0f)) + 3.0f;
        _201 *= _201;
        _201 = ((-_281) * _201) + 1.0f;
        _500.x = _201 * _500.x;
        _930 = (-_9.xyz) + _SnowHazeColor.xyz;
        _930 = (_500.xxx * _930) + _9.xyz;
        _500 = (-_SnowCenter.xz) + unity_StereoWorldSpaceCameraPos[0].xz;
        _281 = dot(_105.xz, _105.xz);
        _960 = _281 >= 9.9999999747524270787835121154785e-07f;
        if (_960)
        {
            _967 = dot(_500, _105.xz);
            _972.x = dot(_500, _500);
            _972.x = ((-_SnowNear) * _SnowNear) + _972.x;
            _972.x = _281 * _972.x;
            _972.x = (_967 * _967) + (-_972.x);
            _1001 = _972.x >= 0.0f;
            if (_1001)
            {
                _972.x = sqrt(_972.x);
                _967 = (-_967) + _972.x;
                _967 /= _281;
                _1020 = 0.0f < _967;
                if (_1020)
                {
                    float3 _1032 = (_105 * _967.xxx) + unity_StereoWorldSpaceCameraPos[0];
                    _972 = float4(_1032.x, _1032.y, _1032.z, _972.w);
                    _1035 = _972.y + (-_GroundY);
                    _1042.x = _SnowFlakeSize * 3.0f;
                    _1042.x = max(_1042.x, 0.0500000007450580596923828125f);
                    _1035 /= _1042.x;
                    _1035 = clamp(_1035, 0.0f, 1.0f);
                    _1058 = 0.0f < _1035;
                    if (_1058)
                    {
                        _1042.x = _SnowNear * 6.283185482025146484375f;
                        _1042.x /= _SnowCell;
                        _1042.x = round(_1042.x);
                        _1042.x = max(_1042.x, 1.0f);
                        float2 _1090 = _972.zx + (-_SnowCenter.zx);
                        _972 = float4(_1090.x, _972.y, _1090.y, _972.w);
                        _1093.x = min(abs(_972.z), abs(_972.x));
                        _1102 = max(abs(_972.z), abs(_972.x));
                        _1102 = 1.0f / _1102;
                        _1093.x = _1102 * _1093.x;
                        _1102 = _1093.x * _1093.x;
                        _1122 = (_1102 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1122 = (_1102 * _1122) + 0.1801410019397735595703125f;
                        _1122 = (_1102 * _1122) + (-0.33029949665069580078125f);
                        _1102 = (_1102 * _1122) + 0.999866008758544921875f;
                        _1122 = _1102 * _1093.x;
                        _1147 = abs(_972.z) < abs(_972.x);
                        _1122 = (_1122 * (-2.0f)) + 1.57079637050628662109375f;
                        _1122 = _1147 ? _1122 : 0.0f;
                        _1093.x = (_1093.x * _1102) + _1122;
                        _1169 = _972.z < (-_972.z);
                        _1102 = _1169 ? (-3.1415927410125732421875f) : 0.0f;
                        _1093.x = _1102 + _1093.x;
                        _1102 = min(_972.z, _972.x);
                        _972.x = max(_972.z, _972.x);
                        _1195 = _1102 < (-_1102);
                        _1020 = _972.x >= (-_972.x);
                        _1020 = _1020 && _1195;
                        float _1210;
                        if (_1020)
                        {
                            _1210 = -_1093.x;
                        }
                        else
                        {
                            _1210 = _1093.x;
                        }
                        _972.x = _1210;
                        _972.x = _1042.x * _972.x;
                        _1227 = _972.y / _SnowCell;
                        float2 _1243 = _Time.yy * float2(_SnowSpeed, _SnowWind);
                        _1093 = float3(_1243.x, _1243.y, _1093.z);
                        _1246 = _1093.x / _SnowCell;
                        _972.y = _1246 + _1227;
                        _1246 = _1093.y * _SnowSpeed;
                        _1246 /= _SnowCell;
                        _972.x = (_972.x * 0.15915493667125701904296875f) + _1246;
                        _1246 = floor(_972.x);
                        _1275.z = floor(_972.y);
                        _1093.x = _1246 / _1042.x;
                        _1093.x = floor(_1093.x);
                        _1275.x = ((-_1042.x) * _1093.x) + _1246;
                        float2 _1300 = frac(_972.xy);
                        _1042 = float3(_1300.x, _1300.y, _1042.z);
                        float3 _1309 = _1275.xzx * float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _972 = float4(_1309.x, _1309.y, _1309.z, _972.w);
                        float3 _1314 = frac(_972.xyz);
                        _972 = float4(_1314.x, _1314.y, _1314.z, _972.w);
                        _1317 = _972.yzx + 33.3300018310546875f.xxx;
                        _1102 = dot(_972.zyx, _1317);
                        float3 _1331 = _972.xyz + _1102.xxx;
                        _972 = float4(_1331.x, _1331.y, _1331.z, _972.w);
                        _1317 = _972.yxx + _972.zzy;
                        float3 _1342 = _972.xyz * _1317;
                        _972 = float4(_1342.x, _1342.y, _1342.z, _972.w);
                        float3 _1347 = frac(_972.xyz);
                        _972 = float4(_1347.x, _1347.y, _1347.z, _972.w);
                        _1195 = _SnowDensity >= _972.z;
                        _306 = _1275.zxzx + 3.099999904632568359375f.xxxx;
                        _306 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _306 = frac(_306);
                        float3 _1368 = _306.wzx + 33.3300018310546875f.xxx;
                        _1275 = float4(_1368.x, _1368.y, _1368.z, _1275.w);
                        _1102 = dot(_306.zwx, _1275.xyz);
                        _306 += _1102.xxxx;
                        _1275 = _306.wxxx + _306.zzwz;
                        _306 *= _1275;
                        _306 = frac(_306);
                        float2 _1396 = (_972.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _1275 = float4(_1275.x, _1396.x, _1396.y, _1275.w);
                        _972.x = _306.x * 6.283100128173828125f;
                        _1317 = (_306.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _972.x = (_Time.y * _1317.x) + _972.x;
                        _972.x = sin(_972.x);
                        _972.x *= _SnowWobble;
                        _1275.x = (_972.x * 0.1500000059604644775390625f) + _1275.y;
                        _972.x = _1317.y * _SnowFlakeSize;
                        _1227 = _967 * 0.00179999996908009052276611328125f;
                        _972.y = max(_1227, _972.x);
                        _1102 = _972.y / _SnowCell;
                        float2 _1462 = _972.xy * _972.xy;
                        _972 = float4(_1462.x, _1462.y, _972.z, _972.w);
                        _972.x /= _972.y;
                        _972.x = min(_972.x, 1.0f);
                        float2 _1480 = _1042.xy + (-_1275.xz);
                        _1042 = float3(_1480.x, _1480.y, _1042.z);
                        _1227 = dot(_1042.xy, _1042.xy);
                        _1227 = sqrt(_1227);
                        _1042.x = _1102 * (-0.75f);
                        _1227 = (-_1102) + _1227;
                        _1042.x = 1.0f / _1042.x;
                        _1227 *= _1042.x;
                        _1227 = clamp(_1227, 0.0f, 1.0f);
                        _1042.x = (_1227 * (-2.0f)) + 3.0f;
                        _1227 *= _1227;
                        _1227 *= _1042.x;
                        _972.x *= _1227;
                        _972.x = _1035 * _972.x;
                        _972.x = _1317.z * _972.x;
                        float _1536;
                        if (_1195)
                        {
                            _1536 = _972.x;
                        }
                        else
                        {
                            _1536 = 0.0f;
                        }
                        _972.x = _1536;
                    }
                    else
                    {
                        _972.x = 0.0f;
                    }
                }
                else
                {
                    _967 = 0.0f;
                    _972.x = 0.0f;
                }
            }
            else
            {
                _967 = 0.0f;
                _972.x = 0.0f;
            }
        }
        else
        {
            _967 = 0.0f;
            _972.x = 0.0f;
        }
        _967 /= _SnowFadeDist;
        _967 = (-_967) + 1.0f;
        _967 = clamp(_967, 0.0f, 1.0f);
        if (_960)
        {
            _1227 = _SnowRingStep + _SnowNear;
            _1246 = dot(_500, _105.xz);
            _1035 = dot(_500, _500);
            _1035 = ((-_1227) * _1227) + _1035;
            _1035 = _281 * _1035;
            _1035 = (_1246 * _1246) + (-_1035);
            _1058 = _1035 >= 0.0f;
            if (_1058)
            {
                _1035 = sqrt(_1035);
                _1246 = _1035 + (-_1246);
                _1246 /= _281;
                _1607 = 0.0f < _1246;
                if (_1607)
                {
                    _1042 = (_105 * _1246.xxx) + unity_StereoWorldSpaceCameraPos[0];
                    _1035 = _1042.y + (-_GroundY);
                    _1122 = _SnowFlakeSize * 3.0f;
                    _1122 = max(_1122, 0.0500000007450580596923828125f);
                    _1035 /= _1122;
                    _1035 = clamp(_1035, 0.0f, 1.0f);
                    _1636 = 0.0f < _1035;
                    if (_1636)
                    {
                        _1122 = _Time.y + 13.1000003814697265625f;
                        _1227 *= 6.283185482025146484375f;
                        _1227 /= _SnowCell;
                        _1227 = round(_1227);
                        _1227 = max(_1227, 1.0f);
                        float2 _1662 = _1042.zx + (-_SnowCenter.zx);
                        _1042 = float3(_1662.x, _1042.y, _1662.y);
                        _1275.x = min(abs(_1042.z), abs(_1042.x));
                        _1673.x = max(abs(_1042.z), abs(_1042.x));
                        _1673.x = 1.0f / _1673.x;
                        _1275.x = _1673.x * _1275.x;
                        _1673.x = _1275.x * _1275.x;
                        _1698 = (_1673.x * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1698 = (_1673.x * _1698) + 0.1801410019397735595703125f;
                        _1698 = (_1673.x * _1698) + (-0.33029949665069580078125f);
                        _1673.x = (_1673.x * _1698) + 0.999866008758544921875f;
                        _1698 = _1673.x * _1275.x;
                        _1724 = abs(_1042.z) < abs(_1042.x);
                        _1698 = (_1698 * (-2.0f)) + 1.57079637050628662109375f;
                        _1698 = _1724 ? _1698 : 0.0f;
                        _1275.x = (_1275.x * _1673.x) + _1698;
                        _1746 = _1042.z < (-_1042.z);
                        _1673.x = _1746 ? (-3.1415927410125732421875f) : 0.0f;
                        _1275.x = _1673.x + _1275.x;
                        _1673.x = min(_1042.z, _1042.x);
                        _1042.x = max(_1042.z, _1042.x);
                        _1169 = _1673.x < (-_1673.x);
                        _1058 = _1042.x >= (-_1042.x);
                        _1058 = _1058 && _1169;
                        float _1790;
                        if (_1058)
                        {
                            _1790 = -_1275.x;
                        }
                        else
                        {
                            _1790 = _1275.x;
                        }
                        _1042.x = _1790;
                        _1042.x = _1227 * _1042.x;
                        _1093.x = _1042.y / _SnowCell;
                        float2 _1819 = _1122.xx * float2(_SnowSpeed, _SnowWind);
                        _1275 = float4(_1819.x, _1819.y, _1275.z, _1275.w);
                        _1102 = _1275.x / _SnowCell;
                        _1042.y = _1102 + _1093.x;
                        _1102 = _1275.y * _SnowSpeed;
                        _1102 /= _SnowCell;
                        _1042.x = (_1042.x * 0.15915493667125701904296875f) + _1102;
                        _1102 = floor(_1042.x);
                        _1275.z = floor(_1042.y);
                        _1673.x = _1102 / _1227;
                        _1673.x = floor(_1673.x);
                        _1275.x = ((-_1227) * _1673.x) + _1102;
                        float2 _1872 = frac(_1042.xy);
                        _1317 = float3(_1872.x, _1872.y, _1317.z);
                        _1042 = _1275.xzx + 17.1299991607666015625f.xxx;
                        _1042 *= float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _1042 = frac(_1042);
                        _1884 = _1042.yzx + 33.3300018310546875f.xxx;
                        _1227 = dot(_1042.zyx, _1884);
                        _1042 = _1227.xxx + _1042;
                        _1884 = _1042.yxx + _1042.zzy;
                        _1042 *= _1884;
                        _1042 = frac(_1042);
                        _1001 = _SnowDensity >= _1042.z;
                        _306 = _1275.zxzx + 8.799999237060546875f.xxxx;
                        _306 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _306 = frac(_306);
                        float3 _1922 = _306.wzx + 33.3300018310546875f.xxx;
                        _1275 = float4(_1922.x, _1922.y, _1922.z, _1275.w);
                        _1102 = dot(_306.zwx, _1275.xyz);
                        _306 += _1102.xxxx;
                        _1275 = _306.wxxx + _306.zzwz;
                        _306 *= _1275;
                        _306 = frac(_306);
                        float2 _1947 = (_1042.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _1042 = float3(_1042.x, _1947.x, _1947.y);
                        _1275.x = _306.x * 6.283100128173828125f;
                        _1673 = (_306.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _1122 = (_1122 * _1673.x) + _1275.x;
                        _1122 = sin(_1122);
                        _1122 *= _SnowWobble;
                        _1042.x = (_1122 * 0.1500000059604644775390625f) + _1042.y;
                        _1093.x = _1673.y * _SnowFlakeSize;
                        _1122 = _1246 * 0.00179999996908009052276611328125f;
                        _1093.z = max(_1122, _1093.x);
                        _1275.x = _1093.z / _SnowCell;
                        float2 _2000 = _1093.xz * _1093.xz;
                        _1093 = float3(_2000.x, _1093.y, _2000.y);
                        _1093.x /= _1093.z;
                        _1093.x = min(_1093.x, 1.0f);
                        float2 _2018 = (-_1042.xz) + _1317.xy;
                        _1042 = float3(_2018.x, _1042.y, _2018.y);
                        _1042.x = dot(_1042.xz, _1042.xz);
                        _1042.x = sqrt(_1042.x);
                        _1102 = _1275.x * (-0.75f);
                        _1042.x = (-_1275.x) + _1042.x;
                        _1102 = 1.0f / _1102;
                        _1042.x = _1102 * _1042.x;
                        _1042.x = clamp(_1042.x, 0.0f, 1.0f);
                        _1102 = (_1042.x * (-2.0f)) + 3.0f;
                        _1042.x *= _1042.x;
                        _1042.x *= _1102;
                        _1042.x = _1093.x * _1042.x;
                        _1035 *= _1042.x;
                        _1035 = _1673.z * _1035;
                        _1227 = _1001 ? _1035 : 0.0f;
                    }
                    else
                    {
                        _1227 = 0.0f;
                    }
                }
                else
                {
                    _1227 = 0.0f;
                    _1246 = 0.0f;
                }
            }
            else
            {
                _1227 = 0.0f;
                _1246 = 0.0f;
            }
        }
        else
        {
            _1227 = 0.0f;
            _1246 = 0.0f;
        }
        _1246 /= _SnowFadeDist;
        _1246 = (-_1246) + 1.0f;
        _1246 = clamp(_1246, 0.0f, 1.0f);
        _1227 = _1246 * _1227;
        _967 = (_972.x * _967) + _1227;
        if (_960)
        {
            _2109 = (_SnowRingStep * 2.0f) + _SnowNear;
            _972.x = dot(_500, _105.xz);
            _500.x = dot(_500, _500);
            _500.x = ((-_2109) * _2109) + _500.x;
            _500.x *= _281;
            _500.x = (_972.x * _972.x) + (-_500.x);
            _2148 = _500.x >= 0.0f;
            if (_2148)
            {
                _500.x = sqrt(_500.x);
                _500.x += (-_972.x);
                _500.x /= _281;
                _2148 = 0.0f < _500.x;
                if (_2148)
                {
                    _105 = (_105 * _500.xxx) + unity_StereoWorldSpaceCameraPos[0];
                    _201 = _105.y + (-_GroundY);
                    _281 = _SnowFlakeSize * 3.0f;
                    _281 = max(_281, 0.0500000007450580596923828125f);
                    _201 /= _281;
                    _201 = clamp(_201, 0.0f, 1.0f);
                    _2200 = 0.0f < _201;
                    if (_2200)
                    {
                        _281 = _Time.y + 26.200000762939453125f;
                        _2109 *= 6.283185482025146484375f;
                        _2109 /= _SnowCell;
                        _2109 = round(_2109);
                        _2109 = max(_2109, 1.0f);
                        float2 _2226 = _105.zx + (-_SnowCenter.zx);
                        _105 = float3(_2226.x, _105.y, _2226.y);
                        _972.x = min(abs(_105.z), abs(_105.x));
                        _1227 = max(abs(_105.z), abs(_105.x));
                        _1227 = 1.0f / _1227;
                        _972.x = _1227 * _972.x;
                        _1227 = _972.x * _972.x;
                        _1246 = (_1227 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
                        _1246 = (_1227 * _1246) + 0.1801410019397735595703125f;
                        _1246 = (_1227 * _1246) + (-0.33029949665069580078125f);
                        _1227 = (_1227 * _1246) + 0.999866008758544921875f;
                        _1246 = _1227 * _972.x;
                        _1607 = abs(_105.z) < abs(_105.x);
                        _1246 = (_1246 * (-2.0f)) + 1.57079637050628662109375f;
                        _1246 = _1607 ? _1246 : 0.0f;
                        _972.x = (_972.x * _1227) + _1246;
                        _1001 = _105.z < (-_105.z);
                        _1227 = _1001 ? (-3.1415927410125732421875f) : 0.0f;
                        _972.x = _1227 + _972.x;
                        _1227 = min(_105.z, _105.x);
                        _105.x = max(_105.z, _105.x);
                        _2319 = _1227 < (-_1227);
                        _2324 = _105.x >= (-_105.x);
                        _2324 = _2324 && _2319;
                        float _2335;
                        if (_2324)
                        {
                            _2335 = -_972.x;
                        }
                        else
                        {
                            _2335 = _972.x;
                        }
                        _105.x = _2335;
                        _105.x = _2109 * _105.x;
                        _2351.x = _105.y / _SnowCell;
                        float2 _2365 = _281.xx * float2(_SnowSpeed, _SnowWind);
                        _972 = float4(_2365.x, _2365.y, _972.z, _972.w);
                        _2368 = _972.x / _SnowCell;
                        _105.y = _2368 + _2351.x;
                        _2368 = _972.y * _SnowSpeed;
                        _2368 /= _SnowCell;
                        _105.x = (_105.x * 0.15915493667125701904296875f) + _2368;
                        _2368 = floor(_105.x);
                        _972.z = floor(_105.y);
                        _1227 = _2368 / _2109;
                        _1227 = floor(_1227);
                        _972.x = ((-_2109) * _1227) + _2368;
                        float2 _2415 = frac(_105.xy);
                        _1042 = float3(_2415.x, _2415.y, _1042.z);
                        _105 = _972.xzx + 34.259998321533203125f.xxx;
                        _105 *= float3(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f);
                        _105 = frac(_105);
                        float3 _2429 = _105.yzx + 33.3300018310546875f.xxx;
                        _1275 = float4(_2429.x, _2429.y, _2429.z, _1275.w);
                        _2109 = dot(_105.zyx, _1275.xyz);
                        _105 += _2109.xxx;
                        float3 _2445 = _105.yxx + _105.zzy;
                        _1275 = float4(_2445.x, _2445.y, _2445.z, _1275.w);
                        _105 *= _1275.xyz;
                        _105 = frac(_105);
                        _2319 = _SnowDensity >= _105.z;
                        _306 = _972.zxzx + 14.5f.xxxx;
                        _306 *= float4(0.097300000488758087158203125f, 0.10300000011920928955078125f, 0.103100001811981201171875f, 0.10300000011920928955078125f);
                        _306 = frac(_306);
                        float3 _2470 = _306.wzx + 33.3300018310546875f.xxx;
                        _972 = float4(_2470.x, _2470.y, _2470.z, _972.w);
                        _2109 = dot(_306.zwx, _972.xyz);
                        _306 += _2109.xxxx;
                        _972 = _306.wxxx + _306.zzwz;
                        _306 *= _972;
                        _306 = frac(_306);
                        float2 _2495 = (_105.xy * 0.60000002384185791015625f.xx) + 0.20000000298023223876953125f.xx;
                        _972 = float4(_972.x, _2495.x, _2495.y, _972.w);
                        _105.x = _306.x * 6.283100128173828125f;
                        float3 _2505 = (_306.yzw * float3(1.2000000476837158203125f, 0.800000011920928955078125f, 0.4000000059604644775390625f)) + float3(0.699999988079071044921875f, 0.60000002384185791015625f, 0.60000002384185791015625f);
                        _1275 = float4(_2505.x, _2505.y, _2505.z, _1275.w);
                        _105.x = (_281 * _1275.x) + _105.x;
                        _105.x = sin(_105.x);
                        _105.x *= _SnowWobble;
                        _972.x = (_105.x * 0.1500000059604644775390625f) + _972.y;
                        _105.x = _1275.y * _SnowFlakeSize;
                        _2351.x = _500.x * 0.00179999996908009052276611328125f;
                        _105.y = max(_2351.x, _105.x);
                        _281 = _105.y / _SnowCell;
                        float2 _2558 = _105.xy * _105.xy;
                        _105 = float3(_2558.x, _2558.y, _105.z);
                        _105.x /= _105.y;
                        _105.x = min(_105.x, 1.0f);
                        float2 _2576 = (-_972.xz) + _1042.xy;
                        _972 = float4(_2576.x, _2576.y, _972.z, _972.w);
                        _2351.x = dot(_972.xy, _972.xy);
                        _2351.x = sqrt(_2351.x);
                        _2109 = _281 * (-0.75f);
                        _2351.x = (-_281) + _2351.x;
                        _281 = 1.0f / _2109;
                        _2351.x = _281 * _2351.x;
                        _2351.x = clamp(_2351.x, 0.0f, 1.0f);
                        _281 = (_2351.x * (-2.0f)) + 3.0f;
                        _2351.x *= _2351.x;
                        _2351.x *= _281;
                        _105.x *= _2351.x;
                        _201 *= _105.x;
                        _201 = _1275.z * _201;
                        _201 = _2319 ? _201 : 0.0f;
                    }
                    else
                    {
                        _201 = 0.0f;
                    }
                }
                else
                {
                    _500.x = 0.0f;
                    _201 = 0.0f;
                }
            }
            else
            {
                _500.x = 0.0f;
                _201 = 0.0f;
            }
        }
        else
        {
            _500.x = 0.0f;
            _201 = 0.0f;
        }
        _500.x /= _SnowFadeDist;
        _500.x = (-_500.x) + 1.0f;
        _500.x = clamp(_500.x, 0.0f, 1.0f);
        _500.x = (_201 * _500.x) + _967;
        _500.x = min(_500.x, 1.0f);
        _406 = _90.y * _500.x;
        _406 *= _SnowColor.w;
        float3 _2689 = (_589.xyz * _90.xxx) + (-_930);
        _90 = float4(_2689.x, _90.y, _2689.y, _2689.z);
        float3 _2698 = (_406.xxx * _90.xzw) + _930;
        _90 = float4(_2698.x, _2698.y, _2698.z, _90.w);
        _842 = float4(_90.xyz.x, _90.xyz.y, _90.xyz.z, _842.w);
    }
    else
    {
        _842 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _842.w);
    }
    _105.x = vs_TEXCOORD1;
    _105.x = clamp(_105.x, 0.0f, 1.0f);
    _2351 = _842.xyz + (-unity_FogColor.xyz);
    float3 _2732 = (_105.xxx * _2351) + unity_FogColor.xyz;
    _9 = float4(_2732.x, _2732.y, _2732.z, _9.w);
    _2736 = _9;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._2736 = _2736;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
