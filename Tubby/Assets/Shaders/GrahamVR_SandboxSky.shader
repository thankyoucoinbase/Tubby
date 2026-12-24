// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/SandboxSky"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Sky (equirect, no sun)", 2D) = "grey" {}
        [NoScaleOffset] _StarTex ("Stars (equirect)", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "PreviewType" = "Skybox" "QUEUE" = "Background" "RenderType" = "Background" }
        Pass
        {
            Blend Off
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
    float3 io_TEXCOORD0 : TEXCOORD0;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    nointerpolation uint io_TEXCOORD1 : TEXCOORD1;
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
static float3 vs_TEXCOORD0;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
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
    vs_TEXCOORD0 = _11.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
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
static float3 vs_TEXCOORD0;
static uint _116;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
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
    vs_TEXCOORD0 = _11.xyz;
    _116 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _116;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 unity_FogColor;
float3 _GVRSkySunDir;
float3 _GVRSkySunRight;
float3 _GVRSkySunUp;
float4 _GVRSkySunColor;
float3 _GVRSkyMoonDir;
float4 _GVRSkyMoonColor;
float3 _GVRSkyTint;
float3 _GVRSkyHorizonGlow;
float _GVRSkyStars;
float _GVRSkyExposure;

Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _StarTex;
SamplerState sampler_StarTex;

static float3 vs_TEXCOORD0;
static float4 _918;

struct SPIRV_Cross_Output
{
    float4 _918 : SV_Target0;
};

static float3 _9;
static float3 _23;
static float4 _30;
static float _40;
static float2 _63;
static bool _97;
static bool2 _133;
static float _156;
static float3 _205;
static float3 _212;
static float _239;
static float3 _268;
static float3 _297;
static float _308;
static float4 _326;
static float4 _432;
static bool _453;
static float _470;
static float _478;
static bool _536;
static float _777;
static float _787;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _9.x = rsqrt(_9.x);
    _23 = _9.xxx * vs_TEXCOORD0;
    _30.x = min(abs(_23.x), abs(_23.z));
    _40 = max(abs(_23.x), abs(_23.z));
    _40 = 1.0f / _40;
    _30.x = _40 * _30.x;
    _40 = _30.x * _30.x;
    _63.x = (_40 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
    _63.x = (_40 * _63.x) + 0.1801410019397735595703125f;
    _63.x = (_40 * _63.x) + (-0.33029949665069580078125f);
    _40 = (_40 * _63.x) + 0.999866008758544921875f;
    _63.x = _40 * _30.x;
    _97 = abs(_23.x) < abs(_23.z);
    _63.x = (_63.x * (-2.0f)) + 1.57079637050628662109375f;
    float _114;
    if (_97)
    {
        _114 = _63.x;
    }
    else
    {
        _114 = 0.0f;
    }
    _63.x = _114;
    _30.x = (_30.x * _40) + _63.x;
    float4 _138 = -_23.xyxx;
    _133 = bool4(_23.xyxx.x < _138.x, _23.xyxx.y < _138.y, _23.xyxx.z < _138.z, _23.xyxx.w < _138.w).xy;
    _40 = _133.x ? (-3.1415927410125732421875f) : 0.0f;
    _30.x = _40 + _30.x;
    _40 = min(_23.x, _23.z);
    _156 = max(_23.x, _23.z);
    _133.x = _40 < (-_40);
    _97 = _156 >= (-_156);
    _133.x = _97 && _133.x;
    float _178;
    if (_133.x)
    {
        _178 = -_30.x;
    }
    else
    {
        _178 = _30.x;
    }
    _30.x = _178;
    _30.x = ((-_30.x) * 0.15915493667125701904296875f) + 0.5f;
    _156 = (-abs(_23.y)) + 1.0f;
    _156 = sqrt(_156);
    _205.x = abs(_23.y) * (-7.21347522735595703125f);
    _212.x = (abs(_23.y) * (-0.0187292993068695068359375f)) + 0.074261002242565155029296875f;
    _212.x = (_212.x * abs(_23.y)) + (-0.212114393711090087890625f);
    _212.x = (_212.x * abs(_23.y)) + 1.570728778839111328125f;
    _239 = _156 * _212.x;
    _239 = (_239 * (-2.0f)) + 3.1415927410125732421875f;
    _63.x = _133.y ? _239 : 0.0f;
    _63.x = (_212.x * _156) + _63.x;
    _30.y = ((-_63.x) * 0.3183098733425140380859375f) + 1.0f;
    _268 = _MainTex.SampleLevel(sampler_MainTex, _30.xy, 0.0f).xyz;
    _63.x = dot(_23, _GVRSkySunDir);
    _156 = _63.x;
    _156 = clamp(_156, 0.0f, 1.0f);
    _205.x = exp2(_205.x);
    _297 = _205.xxx * _GVRSkyHorizonGlow;
    _205.x = _156 * _156;
    _308 = (_205.x * 0.699999988079071044921875f) + 0.300000011920928955078125f;
    _297 = _308.xxx * _297;
    _297 = (_268 * _GVRSkyTint) + _297;
    _326.x = dot(_268, 0.333000004291534423828125f.xxx);
    _268 = _StarTex.SampleLevel(sampler_StarTex, _30.xy, 0.0f).xyz;
    _212 = _268 * float3(float3(_GVRSkyStars, _GVRSkyStars, _GVRSkyStars));
    float2 _362 = ((-_326.xx) * float2(2.2000000476837158203125f, 1.2000000476837158203125f)) + 1.2999999523162841796875f.xx;
    _326 = float4(_362.x, _362.y, _326.z, _326.w);
    float2 _369 = clamp(_326.xy, 0.0f.xx, 1.0f.xx);
    _326 = float4(_369.x, _369.y, _326.z, _326.w);
    _212 = (_212 * _326.xxx) + _297;
    _30.x = _156 * _205.x;
    _40 = log2(_156);
    float2 _390 = _40.xx * float2(22.0f, 260.0f);
    _297 = float3(_390.x, _390.y, _297.z);
    float2 _395 = exp2(_297.xy);
    _297 = float3(_395.x, _395.y, _297.z);
    _40 = _63.x + (-0.9998199939727783203125f);
    _40 *= 8334.4345703125f;
    _40 = clamp(_40, 0.0f, 1.0f);
    _205.x = (_40 * (-2.0f)) + 3.0f;
    _40 *= _40;
    _40 *= _205.x;
    _30.x *= _GVRSkySunColor.w;
    _30.x *= 0.2599999904632568359375f;
    float3 _443 = (_GVRSkySunColor.xyz * float3(0.89999997615814208984375f, 0.939999997615814208984375f, 1.0f)) + (-_212);
    _432 = float4(_443.x, _443.y, _443.z, _432.w);
    _205 = (_30.xxx * _432.xyz) + _212;
    _453 = 0.550000011920928955078125f < _156;
    if (_453)
    {
        float3 _467 = ((-_GVRSkySunDir) * _63.xxx) + _23;
        _30 = float4(_467.x, _30.y, _467.y, _467.z);
        _470 = dot(_30.xzw, _30.xzw);
        _470 = sqrt(_470);
        _478 = dot(_30.xzw, _GVRSkySunUp);
        _30.x = dot(_30.xzw, _GVRSkySunRight);
        _63.x = min(abs(_30.x), abs(_478));
        _156 = max(abs(_30.x), abs(_478));
        _156 = 1.0f / _156;
        _63.x = _156 * _63.x;
        _156 = _63.x * _63.x;
        _308 = (_156 * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
        _308 = (_156 * _308) + 0.1801410019397735595703125f;
        _308 = (_156 * _308) + (-0.33029949665069580078125f);
        _156 = (_156 * _308) + 0.999866008758544921875f;
        _308 = _156 * _63.x;
        _536 = abs(_30.x) < abs(_478);
        _308 = (_308 * (-2.0f)) + 1.57079637050628662109375f;
        _308 = _536 ? _308 : 0.0f;
        _63.x = (_63.x * _156) + _308;
        _97 = _30.x < (-_30.x);
        _156 = _97 ? (-3.1415927410125732421875f) : 0.0f;
        _63.x = _156 + _63.x;
        _156 = min(_30.x, _478);
        _30.x = max(_30.x, _478);
        _97 = _156 < (-_156);
        _453 = _30.x >= (-_30.x);
        _453 = _453 && _97;
        float _592;
        if (_453)
        {
            _592 = -_63.x;
        }
        else
        {
            _592 = _63.x;
        }
        _30.x = _592;
        _63.x = _30.x * 4.0f;
        _63.x = cos(_63.x);
        _63.x = log2(abs(_63.x));
        _63.x *= 90.0f;
        _63.x = exp2(_63.x);
        _432 = _470.xxxx * float4(-6.636396884918212890625f, -12.26290798187255859375f, -21.6404247283935546875f, 33.33333587646484375f);
        float3 _636 = exp2(_432.xyz);
        _432 = float4(_636.x, _636.y, _636.z, _432.w);
        float2 _647 = (_30.xx * float2(7.0f, 13.0f)) + float2(0.60000002384185791015625f, 1.2999999523162841796875f);
        _30 = float4(_647.x, _30.y, _30.z, _647.y);
        float2 _652 = cos(_30.xw);
        _30 = float4(_652.x, _30.y, _30.z, _652.y);
        float2 _658 = log2(abs(_30.xw));
        _30 = float4(_658.x, _30.y, _30.z, _658.y);
        float2 _666 = _30.xw * float2(60.0f, 30.0f);
        _30 = float4(_666.x, _30.y, _30.z, _666.y);
        float2 _671 = exp2(_30.xw);
        _30 = float4(_671.x, _30.y, _30.z, _671.y);
        float2 _678 = _432.yz * _30.xw;
        _30 = float4(_678.x, _30.y, _30.z, _678.y);
        _30.x *= 0.800000011920928955078125f;
        _30.x = (_63.x * _432.x) + _30.x;
        _30.x = (_30.w * 0.60000002384185791015625f) + _30.x;
        _63.x = min(_432.w, 1.0f);
        _156 = (_63.x * (-2.0f)) + 3.0f;
        _63.x *= _63.x;
        _63.x *= _156;
        _30.x = _63.x * _30.x;
    }
    else
    {
        _30.x = 0.0f;
    }
    float3 _735 = _GVRSkySunColor.www * _GVRSkySunColor.xyz;
    _326 = float4(_735.x, _326.y, _735.y, _735.z);
    _63 = _297.xy * float2(0.1599999964237213134765625f, 0.75f);
    _63.x = _63.y + _63.x;
    _40 = (_40 * 2.2000000476837158203125f) + _63.x;
    _30.x = (_30.x * 0.4199999868869781494140625f) + _40;
    float3 _768 = (_326.xzw * _30.xxx) + _205;
    _30 = float4(_768.x, _768.y, _768.z, _30.w);
    _23.x = dot(_23, _GVRSkyMoonDir);
    _777 = _23.x + (-0.99954998493194580078125f);
    _777 *= 5882.6142578125f;
    _777 = clamp(_777, 0.0f, 1.0f);
    _787 = (_777 * (-2.0f)) + 3.0f;
    _777 *= _777;
    _777 *= _787;
    _23.x = _23.x;
    _23.x = clamp(_23.x, 0.0f, 1.0f);
    _23.x = log2(_23.x);
    float2 _813 = _23.xx * float2(180.0f, 12.0f);
    _23 = float3(_813.x, _23.y, _813.y);
    float2 _818 = exp2(_23.xz);
    _23 = float3(_818.x, _23.y, _818.y);
    float2 _826 = _23.xz * float2(0.3499999940395355224609375f, 0.0599999986588954925537109375f);
    _23 = float3(_826.x, _23.y, _826.y);
    _23.x = _23.z + _23.x;
    _205 = _GVRSkyMoonColor.www * _GVRSkyMoonColor.xyz;
    _23.x = (_777 * _326.y) + _23.x;
    _23 = (_205 * _23.xxx) + _30.xyz;
    float3 _863 = _23 * _GVRSkyExposure.xxx;
    _30 = float4(_863.x, _863.y, _863.z, _30.w);
    _9.x = (vs_TEXCOORD0.y * _9.x) + (-0.02999999932944774627685546875f);
    _9.x *= (-20.0000019073486328125f);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _156 = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x *= _156;
    _23 = ((-_23) * _GVRSkyExposure.xxx) + unity_FogColor.xyz;
    _9 = (_9.xxx * _23) + _30.xyz;
    _918 = float4(_9.x, _9.y, _9.z, _918.w);
    _918.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._918 = _918;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
