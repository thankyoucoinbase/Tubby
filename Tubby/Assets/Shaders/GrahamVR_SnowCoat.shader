// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/SnowCoat"
{
    Properties
    {
        _Color ("Snow", Color) = (0.949999988079071, 0.9700000286102295, 1, 1)
        _Cover ("Cover", Range(0, 1)) = 0.5
        _Scale ("Patches", Float) = 9
    }
    SubShader
    {
        Tags { "QUEUE" = "AlphaTest" "RenderType" = "TransparentCutout" }
        Pass
        {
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
    float3 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    nointerpolation uint io_TEXCOORD4 : TEXCOORD4;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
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
    float _Cover;
    float _Scale;
};


static float4 gl_Position;
static float2 _12;
static float4 _582;
static float3 _629;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float2 vs_TEXCOORD1;

struct SPIRV_Cross_Input
{
    float4 _582 : POSITION;
    float3 _629 : NORMAL;
    float2 _12 : TEXCOORD0;
};

static float4 _9;
static float4 _41;
static float2 _48;
static float4 _61;
static float4 _102;
static float _106;
static float2 _125;
static float2 _157;
static float3 _221;
static float4 _265;
static float2 _331;
static float4 _391;
static float2 _399;
static float _481;
static float _543;
static float _569;
static float _648;

void vert_inner()
{
    _9 = _12.xyxy * float4(float4(_Scale, _Scale, _Scale, _Scale));
    float2 _44 = floor(_9.zw);
    _41 = float4(_44.x, _44.y, _41.z, _41.w);
    _48 = _41.xy + 1.0f.xx;
    _48 *= float2(123.339996337890625f, 345.45001220703125f);
    _48 = frac(_48);
    float2 _65 = _48 + 34.345001220703125f.xx;
    _61 = float4(_65.x, _65.y, _61.z, _61.w);
    _61.x = dot(_48, _61.xy);
    _48 += _61.xx;
    _41.z = _48.y * _48.x;
    _61 = _41.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    float2 _94 = _41.xy * float2(123.339996337890625f, 345.45001220703125f);
    _41 = float4(_94.x, _94.y, _41.z, _41.w);
    _61 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _61 = frac(_61);
    _102 = _61 + 34.345001220703125f.xxxx;
    _106 = dot(_61.zw, _102.zw);
    _102.x = dot(_61.xy, _102.xy);
    float2 _122 = _61.xy + _102.xx;
    _61 = float4(_122.x, _122.y, _61.z, _61.w);
    _125 = _106.xx + _61.zw;
    _41.w = _125.y * _125.x;
    _41 = frac(_41);
    _61.x = _61.y * _61.x;
    _61.x = frac(_61.x);
    _48.x = (-_41.w) + _41.z;
    _157 = frac(_9.zw);
    _9 *= float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    float2 _168 = _157 * _157;
    _102 = float4(_168.x, _168.y, _102.z, _102.w);
    _157 = ((-_157) * 2.0f.xx) + 3.0f.xx;
    _157 *= _102.xy;
    _48.x = (_157.x * _48.x) + _41.w;
    float2 _194 = _41.xy + 34.345001220703125f.xx;
    _102 = float4(_194.x, _194.y, _102.z, _102.w);
    _106 = dot(_41.xy, _102.xy);
    float2 _206 = _106.xx + _41.xy;
    _41 = float4(_206.x, _206.y, _41.z, _41.w);
    _41.x = _41.y * _41.x;
    _41.x = frac(_41.x);
    _221.x = (-_41.x) + _61.x;
    _41.x = (_157.x * _221.x) + _41.x;
    _221.x = (-_41.x) + _48.x;
    _41.x = (_157.y * _221.x) + _41.x;
    _61 = floor(_9);
    _9 = frac(_9);
    _102 = _61 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _102 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _265 = _102 + 34.345001220703125f.xxxx;
    _221.x = dot(_102.xy, _265.xy);
    _48.x = dot(_102.zw, _265.zw);
    _48 = _48.xx + _102.zw;
    float2 _289 = _221.xx + _102.xy;
    _102 = float4(_289.x, _289.y, _102.z, _102.w);
    _221.x = _102.y * _102.x;
    _221.y = _48.y * _48.x;
    _102 = _61.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _102 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _265 = _102 + 34.345001220703125f.xxxx;
    _106 = dot(_102.zw, _265.zw);
    _265.x = dot(_102.xy, _265.xy);
    float2 _328 = _102.xy + _265.xx;
    _102 = float4(_328.x, _328.y, _102.z, _102.w);
    _331 = _106.xx + _102.zw;
    _221.z = _331.y * _331.x;
    _221 = frac(_221);
    _102.x = _102.y * _102.x;
    _221.x = (-_221.z) + _221.x;
    _265 = _9 * _9;
    _9 = ((-_9) * 2.0f.xxxx) + 3.0f.xxxx;
    _9 *= _265;
    _221.x = (_9.x * _221.x) + _221.z;
    _265 = _61 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _61 = _61.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _61 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _61 = frac(_61);
    _265 = frac(_265);
    _391 = _265 + 34.345001220703125f.xxxx;
    _106 = dot(_265.xy, _391.xy);
    _399.x = dot(_265.zw, _391.zw);
    _399 = _399.xx + _265.zw;
    float2 _415 = _106.xx + _265.xy;
    _265 = float4(_415.x, _415.y, _265.z, _265.w);
    _106 = _265.y * _265.x;
    _106 = frac(_106);
    _102.y = _399.y * _399.x;
    float2 _433 = frac(_102.xy);
    _102 = float4(_433.x, _433.y, _102.z, _102.w);
    _102.x = (-_106) + _102.x;
    _9.x = (_9.x * _102.x) + _106;
    _221.x = (-_9.x) + _221.x;
    _9.x = (_9.y * _221.x) + _9.x;
    _9.x *= 0.2800000011920928955078125f;
    _9.x = (_41.x * 0.60000002384185791015625f) + _9.x;
    _265 = _61 + 34.345001220703125f.xxxx;
    _481 = dot(_61.zw, _265.zw);
    _41.x = dot(_61.xy, _265.xy);
    float2 _497 = _41.xx + _61.xy;
    _41 = float4(_497.x, _497.y, _41.z, _41.w);
    float2 _504 = _481.xx + _61.zw;
    _61 = float4(_504.x, _504.y, _61.z, _61.w);
    _481 = _61.y * _61.x;
    _481 = frac(_481);
    _41.x = _41.y * _41.x;
    _41.x = frac(_41.x);
    _481 += (-_41.x);
    _481 = (_9.z * _481) + _41.x;
    _41.x = _221.y + (-_102.y);
    _543 = (_9.z * _41.x) + _102.y;
    _481 = (-_543) + _481;
    _481 = (_9.w * _481) + _543;
    _9.x = (_481 * 0.119999997317790985107421875f) + _9.x;
    _569 = _Cover * 0.0500000007450580596923828125f;
    _569 = (_569 * _9.x) + 0.006000000052154064178466796875f;
    float3 _591 = _582.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _9 = float4(_591.x, _591.y, _591.z, _9.w);
    float3 _602 = (transpose(unity_ObjectToWorld)[0].xyz * _582.xxx) + _9.xyz;
    _9 = float4(_602.x, _602.y, _602.z, _9.w);
    float3 _614 = (transpose(unity_ObjectToWorld)[2].xyz * _582.zzz) + _9.xyz;
    _9 = float4(_614.x, _614.y, _614.z, _9.w);
    float3 _625 = (transpose(unity_ObjectToWorld)[3].xyz * _582.www) + _9.xyz;
    _9 = float4(_625.x, _625.y, _625.z, _9.w);
    _41.x = dot(_629, transpose(unity_WorldToObject)[0].xyz);
    _41.y = dot(_629, transpose(unity_WorldToObject)[1].xyz);
    _41.z = dot(_629, transpose(unity_WorldToObject)[2].xyz);
    _648 = dot(_41.xyz, _41.xyz);
    _648 = rsqrt(_648);
    float3 _660 = _648.xxx * _41.xyz;
    _41 = float4(_660.x, _660.y, _660.z, _41.w);
    float3 _670 = (_41.xyz * _569.xxx) + _9.xyz;
    _9 = float4(_670.x, _670.y, _670.z, _9.w);
    vs_TEXCOORD0 = _41.xyz;
    _41 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _41 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _41;
    _41 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _41;
    vs_TEXCOORD2 = _9.xyz;
    gl_Position = _41 + transpose(unity_MatrixVP)[3];
    vs_TEXCOORD1 = _12;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _582 = stage_input._582;
    _629 = stage_input._629;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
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
    float _Cover;
    float _Scale;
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
static float2 _12;
static float4 _581;
static float3 _627;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float2 vs_TEXCOORD1;
static uint _739;

struct SPIRV_Cross_Input
{
    float4 _581 : POSITION;
    float3 _627 : NORMAL;
    float2 _12 : TEXCOORD0;
};

static float4 _9;
static float4 _40;
static float2 _47;
static float4 _60;
static float4 _101;
static float _105;
static float2 _124;
static float2 _156;
static float3 _220;
static float4 _264;
static float2 _330;
static float4 _390;
static float2 _398;
static float _480;
static float _542;
static float _568;
static float _646;
static int _676;

void vert_inner()
{
    _9 = _12.xyxy * float4(float4(_Scale, _Scale, _Scale, _Scale));
    float2 _43 = floor(_9.zw);
    _40 = float4(_43.x, _43.y, _40.z, _40.w);
    _47 = _40.xy + 1.0f.xx;
    _47 *= float2(123.339996337890625f, 345.45001220703125f);
    _47 = frac(_47);
    float2 _64 = _47 + 34.345001220703125f.xx;
    _60 = float4(_64.x, _64.y, _60.z, _60.w);
    _60.x = dot(_47, _60.xy);
    _47 += _60.xx;
    _40.z = _47.y * _47.x;
    _60 = _40.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    float2 _93 = _40.xy * float2(123.339996337890625f, 345.45001220703125f);
    _40 = float4(_93.x, _93.y, _40.z, _40.w);
    _60 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _60 = frac(_60);
    _101 = _60 + 34.345001220703125f.xxxx;
    _105 = dot(_60.zw, _101.zw);
    _101.x = dot(_60.xy, _101.xy);
    float2 _121 = _60.xy + _101.xx;
    _60 = float4(_121.x, _121.y, _60.z, _60.w);
    _124 = _105.xx + _60.zw;
    _40.w = _124.y * _124.x;
    _40 = frac(_40);
    _60.x = _60.y * _60.x;
    _60.x = frac(_60.x);
    _47.x = (-_40.w) + _40.z;
    _156 = frac(_9.zw);
    _9 *= float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    float2 _167 = _156 * _156;
    _101 = float4(_167.x, _167.y, _101.z, _101.w);
    _156 = ((-_156) * 2.0f.xx) + 3.0f.xx;
    _156 *= _101.xy;
    _47.x = (_156.x * _47.x) + _40.w;
    float2 _193 = _40.xy + 34.345001220703125f.xx;
    _101 = float4(_193.x, _193.y, _101.z, _101.w);
    _105 = dot(_40.xy, _101.xy);
    float2 _205 = _105.xx + _40.xy;
    _40 = float4(_205.x, _205.y, _40.z, _40.w);
    _40.x = _40.y * _40.x;
    _40.x = frac(_40.x);
    _220.x = (-_40.x) + _60.x;
    _40.x = (_156.x * _220.x) + _40.x;
    _220.x = (-_40.x) + _47.x;
    _40.x = (_156.y * _220.x) + _40.x;
    _60 = floor(_9);
    _9 = frac(_9);
    _101 = _60 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _101 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _101 = frac(_101);
    _264 = _101 + 34.345001220703125f.xxxx;
    _220.x = dot(_101.xy, _264.xy);
    _47.x = dot(_101.zw, _264.zw);
    _47 = _47.xx + _101.zw;
    float2 _288 = _220.xx + _101.xy;
    _101 = float4(_288.x, _288.y, _101.z, _101.w);
    _220.x = _101.y * _101.x;
    _220.y = _47.y * _47.x;
    _101 = _60.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _101 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _101 = frac(_101);
    _264 = _101 + 34.345001220703125f.xxxx;
    _105 = dot(_101.zw, _264.zw);
    _264.x = dot(_101.xy, _264.xy);
    float2 _327 = _101.xy + _264.xx;
    _101 = float4(_327.x, _327.y, _101.z, _101.w);
    _330 = _105.xx + _101.zw;
    _220.z = _330.y * _330.x;
    _220 = frac(_220);
    _101.x = _101.y * _101.x;
    _220.x = (-_220.z) + _220.x;
    _264 = _9 * _9;
    _9 = ((-_9) * 2.0f.xxxx) + 3.0f.xxxx;
    _9 *= _264;
    _220.x = (_9.x * _220.x) + _220.z;
    _264 = _60 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _60 = _60.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _60 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _60 = frac(_60);
    _264 = frac(_264);
    _390 = _264 + 34.345001220703125f.xxxx;
    _105 = dot(_264.xy, _390.xy);
    _398.x = dot(_264.zw, _390.zw);
    _398 = _398.xx + _264.zw;
    float2 _414 = _105.xx + _264.xy;
    _264 = float4(_414.x, _414.y, _264.z, _264.w);
    _105 = _264.y * _264.x;
    _105 = frac(_105);
    _101.y = _398.y * _398.x;
    float2 _432 = frac(_101.xy);
    _101 = float4(_432.x, _432.y, _101.z, _101.w);
    _101.x = (-_105) + _101.x;
    _9.x = (_9.x * _101.x) + _105;
    _220.x = (-_9.x) + _220.x;
    _9.x = (_9.y * _220.x) + _9.x;
    _9.x *= 0.2800000011920928955078125f;
    _9.x = (_40.x * 0.60000002384185791015625f) + _9.x;
    _264 = _60 + 34.345001220703125f.xxxx;
    _480 = dot(_60.zw, _264.zw);
    _40.x = dot(_60.xy, _264.xy);
    float2 _496 = _40.xx + _60.xy;
    _40 = float4(_496.x, _496.y, _40.z, _40.w);
    float2 _503 = _480.xx + _60.zw;
    _60 = float4(_503.x, _503.y, _60.z, _60.w);
    _480 = _60.y * _60.x;
    _480 = frac(_480);
    _40.x = _40.y * _40.x;
    _40.x = frac(_40.x);
    _480 += (-_40.x);
    _480 = (_9.z * _480) + _40.x;
    _40.x = _220.y + (-_101.y);
    _542 = (_9.z * _40.x) + _101.y;
    _480 = (-_542) + _480;
    _480 = (_9.w * _480) + _542;
    _9.x = (_480 * 0.119999997317790985107421875f) + _9.x;
    _568 = _Cover * 0.0500000007450580596923828125f;
    _568 = (_568 * _9.x) + 0.006000000052154064178466796875f;
    float3 _590 = _581.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _9 = float4(_590.x, _590.y, _590.z, _9.w);
    float3 _601 = (transpose(unity_ObjectToWorld)[0].xyz * _581.xxx) + _9.xyz;
    _9 = float4(_601.x, _601.y, _601.z, _9.w);
    float3 _612 = (transpose(unity_ObjectToWorld)[2].xyz * _581.zzz) + _9.xyz;
    _9 = float4(_612.x, _612.y, _612.z, _9.w);
    float3 _623 = (transpose(unity_ObjectToWorld)[3].xyz * _581.www) + _9.xyz;
    _9 = float4(_623.x, _623.y, _623.z, _9.w);
    _40.x = dot(_627, transpose(unity_WorldToObject)[0].xyz);
    _40.y = dot(_627, transpose(unity_WorldToObject)[1].xyz);
    _40.z = dot(_627, transpose(unity_WorldToObject)[2].xyz);
    _646 = dot(_40.xyz, _40.xyz);
    _646 = rsqrt(_646);
    float3 _658 = _646.xxx * _40.xyz;
    _40 = float4(_658.x, _658.y, _658.z, _40.w);
    float3 _668 = (_40.xyz * _568.xxx) + _9.xyz;
    _9 = float4(_668.x, _668.y, _668.z, _9.w);
    vs_TEXCOORD0 = _40.xyz;
    _676 = int(gl_ViewID) << 2;
    _40 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_676 + 1) / 4u])[uint(_676 + 1) % 4u];
    _40 = (transpose(unity_StereoMatrixVP[uint(_676) / 4u])[uint(_676) % 4u] * _9.xxxx) + _40;
    _40 = (transpose(unity_StereoMatrixVP[uint(_676 + 2) / 4u])[uint(_676 + 2) % 4u] * _9.zzzz) + _40;
    vs_TEXCOORD2 = _9.xyz;
    gl_Position = _40 + transpose(unity_StereoMatrixVP[uint(_676 + 3) / 4u])[uint(_676 + 3) % 4u];
    vs_TEXCOORD1 = _12;
    _739 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _581 = stage_input._581;
    _627 = stage_input._627;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = _739;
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
    float _Cover;
    float _Scale;
};


static float4 gl_Position;
static float2 _12;
static float4 _582;
static float3 _630;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float vs_TEXCOORD3;
static float2 vs_TEXCOORD1;

struct SPIRV_Cross_Input
{
    float4 _582 : POSITION;
    float3 _630 : NORMAL;
    float2 _12 : TEXCOORD0;
};

static float4 _9;
static float4 _41;
static float2 _48;
static float4 _61;
static float4 _102;
static float _106;
static float2 _125;
static float2 _157;
static float3 _221;
static float4 _265;
static float2 _331;
static float4 _391;
static float2 _399;
static float _481;
static float _543;
static float _569;
static float _649;

void vert_inner()
{
    _9 = _12.xyxy * float4(float4(_Scale, _Scale, _Scale, _Scale));
    float2 _44 = floor(_9.zw);
    _41 = float4(_44.x, _44.y, _41.z, _41.w);
    _48 = _41.xy + 1.0f.xx;
    _48 *= float2(123.339996337890625f, 345.45001220703125f);
    _48 = frac(_48);
    float2 _65 = _48 + 34.345001220703125f.xx;
    _61 = float4(_65.x, _65.y, _61.z, _61.w);
    _61.x = dot(_48, _61.xy);
    _48 += _61.xx;
    _41.z = _48.y * _48.x;
    _61 = _41.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    float2 _94 = _41.xy * float2(123.339996337890625f, 345.45001220703125f);
    _41 = float4(_94.x, _94.y, _41.z, _41.w);
    _61 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _61 = frac(_61);
    _102 = _61 + 34.345001220703125f.xxxx;
    _106 = dot(_61.zw, _102.zw);
    _102.x = dot(_61.xy, _102.xy);
    float2 _122 = _61.xy + _102.xx;
    _61 = float4(_122.x, _122.y, _61.z, _61.w);
    _125 = _106.xx + _61.zw;
    _41.w = _125.y * _125.x;
    _41 = frac(_41);
    _61.x = _61.y * _61.x;
    _61.x = frac(_61.x);
    _48.x = (-_41.w) + _41.z;
    _157 = frac(_9.zw);
    _9 *= float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    float2 _168 = _157 * _157;
    _102 = float4(_168.x, _168.y, _102.z, _102.w);
    _157 = ((-_157) * 2.0f.xx) + 3.0f.xx;
    _157 *= _102.xy;
    _48.x = (_157.x * _48.x) + _41.w;
    float2 _194 = _41.xy + 34.345001220703125f.xx;
    _102 = float4(_194.x, _194.y, _102.z, _102.w);
    _106 = dot(_41.xy, _102.xy);
    float2 _206 = _106.xx + _41.xy;
    _41 = float4(_206.x, _206.y, _41.z, _41.w);
    _41.x = _41.y * _41.x;
    _41.x = frac(_41.x);
    _221.x = (-_41.x) + _61.x;
    _41.x = (_157.x * _221.x) + _41.x;
    _221.x = (-_41.x) + _48.x;
    _41.x = (_157.y * _221.x) + _41.x;
    _61 = floor(_9);
    _9 = frac(_9);
    _102 = _61 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _102 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _265 = _102 + 34.345001220703125f.xxxx;
    _221.x = dot(_102.xy, _265.xy);
    _48.x = dot(_102.zw, _265.zw);
    _48 = _48.xx + _102.zw;
    float2 _289 = _221.xx + _102.xy;
    _102 = float4(_289.x, _289.y, _102.z, _102.w);
    _221.x = _102.y * _102.x;
    _221.y = _48.y * _48.x;
    _102 = _61.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _102 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _265 = _102 + 34.345001220703125f.xxxx;
    _106 = dot(_102.zw, _265.zw);
    _265.x = dot(_102.xy, _265.xy);
    float2 _328 = _102.xy + _265.xx;
    _102 = float4(_328.x, _328.y, _102.z, _102.w);
    _331 = _106.xx + _102.zw;
    _221.z = _331.y * _331.x;
    _221 = frac(_221);
    _102.x = _102.y * _102.x;
    _221.x = (-_221.z) + _221.x;
    _265 = _9 * _9;
    _9 = ((-_9) * 2.0f.xxxx) + 3.0f.xxxx;
    _9 *= _265;
    _221.x = (_9.x * _221.x) + _221.z;
    _265 = _61 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _61 = _61.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _61 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _61 = frac(_61);
    _265 = frac(_265);
    _391 = _265 + 34.345001220703125f.xxxx;
    _106 = dot(_265.xy, _391.xy);
    _399.x = dot(_265.zw, _391.zw);
    _399 = _399.xx + _265.zw;
    float2 _415 = _106.xx + _265.xy;
    _265 = float4(_415.x, _415.y, _265.z, _265.w);
    _106 = _265.y * _265.x;
    _106 = frac(_106);
    _102.y = _399.y * _399.x;
    float2 _433 = frac(_102.xy);
    _102 = float4(_433.x, _433.y, _102.z, _102.w);
    _102.x = (-_106) + _102.x;
    _9.x = (_9.x * _102.x) + _106;
    _221.x = (-_9.x) + _221.x;
    _9.x = (_9.y * _221.x) + _9.x;
    _9.x *= 0.2800000011920928955078125f;
    _9.x = (_41.x * 0.60000002384185791015625f) + _9.x;
    _265 = _61 + 34.345001220703125f.xxxx;
    _481 = dot(_61.zw, _265.zw);
    _41.x = dot(_61.xy, _265.xy);
    float2 _497 = _41.xx + _61.xy;
    _41 = float4(_497.x, _497.y, _41.z, _41.w);
    float2 _504 = _481.xx + _61.zw;
    _61 = float4(_504.x, _504.y, _61.z, _61.w);
    _481 = _61.y * _61.x;
    _481 = frac(_481);
    _41.x = _41.y * _41.x;
    _41.x = frac(_41.x);
    _481 += (-_41.x);
    _481 = (_9.z * _481) + _41.x;
    _41.x = _221.y + (-_102.y);
    _543 = (_9.z * _41.x) + _102.y;
    _481 = (-_543) + _481;
    _481 = (_9.w * _481) + _543;
    _9.x = (_481 * 0.119999997317790985107421875f) + _9.x;
    _569 = _Cover * 0.0500000007450580596923828125f;
    _569 = (_569 * _9.x) + 0.006000000052154064178466796875f;
    float3 _590 = _582.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _9 = float4(_590.x, _590.y, _590.z, _9.w);
    float3 _602 = (transpose(unity_ObjectToWorld)[0].xyz * _582.xxx) + _9.xyz;
    _9 = float4(_602.x, _602.y, _602.z, _9.w);
    float3 _614 = (transpose(unity_ObjectToWorld)[2].xyz * _582.zzz) + _9.xyz;
    _9 = float4(_614.x, _614.y, _614.z, _9.w);
    float3 _626 = (transpose(unity_ObjectToWorld)[3].xyz * _582.www) + _9.xyz;
    _9 = float4(_626.x, _626.y, _626.z, _9.w);
    _41.x = dot(_630, transpose(unity_WorldToObject)[0].xyz);
    _41.y = dot(_630, transpose(unity_WorldToObject)[1].xyz);
    _41.z = dot(_630, transpose(unity_WorldToObject)[2].xyz);
    _649 = dot(_41.xyz, _41.xyz);
    _649 = rsqrt(_649);
    float3 _661 = _649.xxx * _41.xyz;
    _41 = float4(_661.x, _661.y, _661.z, _41.w);
    float3 _671 = (_41.xyz * _569.xxx) + _9.xyz;
    _9 = float4(_671.x, _671.y, _671.z, _9.w);
    vs_TEXCOORD0 = _41.xyz;
    _41 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _41 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _41;
    _41 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _41;
    vs_TEXCOORD2 = _9.xyz;
    _9 = _41 + transpose(unity_MatrixVP)[3];
    gl_Position = _9;
    _9.x = _9.z / _ProjectionParams.y;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD3 = exp2(_9.x);
    vs_TEXCOORD1 = _12;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _582 = stage_input._582;
    _630 = stage_input._630;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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
    float _Cover;
    float _Scale;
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
static float2 _12;
static float4 _581;
static float3 _629;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float vs_TEXCOORD3;
static float2 vs_TEXCOORD1;
static uint _781;

struct SPIRV_Cross_Input
{
    float4 _581 : POSITION;
    float3 _629 : NORMAL;
    float2 _12 : TEXCOORD0;
};

static float4 _9;
static float4 _40;
static float2 _47;
static float4 _60;
static float4 _101;
static float _105;
static float2 _124;
static float2 _156;
static float3 _220;
static float4 _264;
static float2 _330;
static float4 _390;
static float2 _398;
static float _480;
static float _542;
static float _568;
static float _648;
static int _678;

void vert_inner()
{
    _9 = _12.xyxy * float4(float4(_Scale, _Scale, _Scale, _Scale));
    float2 _43 = floor(_9.zw);
    _40 = float4(_43.x, _43.y, _40.z, _40.w);
    _47 = _40.xy + 1.0f.xx;
    _47 *= float2(123.339996337890625f, 345.45001220703125f);
    _47 = frac(_47);
    float2 _64 = _47 + 34.345001220703125f.xx;
    _60 = float4(_64.x, _64.y, _60.z, _60.w);
    _60.x = dot(_47, _60.xy);
    _47 += _60.xx;
    _40.z = _47.y * _47.x;
    _60 = _40.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    float2 _93 = _40.xy * float2(123.339996337890625f, 345.45001220703125f);
    _40 = float4(_93.x, _93.y, _40.z, _40.w);
    _60 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _60 = frac(_60);
    _101 = _60 + 34.345001220703125f.xxxx;
    _105 = dot(_60.zw, _101.zw);
    _101.x = dot(_60.xy, _101.xy);
    float2 _121 = _60.xy + _101.xx;
    _60 = float4(_121.x, _121.y, _60.z, _60.w);
    _124 = _105.xx + _60.zw;
    _40.w = _124.y * _124.x;
    _40 = frac(_40);
    _60.x = _60.y * _60.x;
    _60.x = frac(_60.x);
    _47.x = (-_40.w) + _40.z;
    _156 = frac(_9.zw);
    _9 *= float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    float2 _167 = _156 * _156;
    _101 = float4(_167.x, _167.y, _101.z, _101.w);
    _156 = ((-_156) * 2.0f.xx) + 3.0f.xx;
    _156 *= _101.xy;
    _47.x = (_156.x * _47.x) + _40.w;
    float2 _193 = _40.xy + 34.345001220703125f.xx;
    _101 = float4(_193.x, _193.y, _101.z, _101.w);
    _105 = dot(_40.xy, _101.xy);
    float2 _205 = _105.xx + _40.xy;
    _40 = float4(_205.x, _205.y, _40.z, _40.w);
    _40.x = _40.y * _40.x;
    _40.x = frac(_40.x);
    _220.x = (-_40.x) + _60.x;
    _40.x = (_156.x * _220.x) + _40.x;
    _220.x = (-_40.x) + _47.x;
    _40.x = (_156.y * _220.x) + _40.x;
    _60 = floor(_9);
    _9 = frac(_9);
    _101 = _60 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _101 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _101 = frac(_101);
    _264 = _101 + 34.345001220703125f.xxxx;
    _220.x = dot(_101.xy, _264.xy);
    _47.x = dot(_101.zw, _264.zw);
    _47 = _47.xx + _101.zw;
    float2 _288 = _220.xx + _101.xy;
    _101 = float4(_288.x, _288.y, _101.z, _101.w);
    _220.x = _101.y * _101.x;
    _220.y = _47.y * _47.x;
    _101 = _60.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _101 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _101 = frac(_101);
    _264 = _101 + 34.345001220703125f.xxxx;
    _105 = dot(_101.zw, _264.zw);
    _264.x = dot(_101.xy, _264.xy);
    float2 _327 = _101.xy + _264.xx;
    _101 = float4(_327.x, _327.y, _101.z, _101.w);
    _330 = _105.xx + _101.zw;
    _220.z = _330.y * _330.x;
    _220 = frac(_220);
    _101.x = _101.y * _101.x;
    _220.x = (-_220.z) + _220.x;
    _264 = _9 * _9;
    _9 = ((-_9) * 2.0f.xxxx) + 3.0f.xxxx;
    _9 *= _264;
    _220.x = (_9.x * _220.x) + _220.z;
    _264 = _60 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _60 = _60.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _60 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _60 = frac(_60);
    _264 = frac(_264);
    _390 = _264 + 34.345001220703125f.xxxx;
    _105 = dot(_264.xy, _390.xy);
    _398.x = dot(_264.zw, _390.zw);
    _398 = _398.xx + _264.zw;
    float2 _414 = _105.xx + _264.xy;
    _264 = float4(_414.x, _414.y, _264.z, _264.w);
    _105 = _264.y * _264.x;
    _105 = frac(_105);
    _101.y = _398.y * _398.x;
    float2 _432 = frac(_101.xy);
    _101 = float4(_432.x, _432.y, _101.z, _101.w);
    _101.x = (-_105) + _101.x;
    _9.x = (_9.x * _101.x) + _105;
    _220.x = (-_9.x) + _220.x;
    _9.x = (_9.y * _220.x) + _9.x;
    _9.x *= 0.2800000011920928955078125f;
    _9.x = (_40.x * 0.60000002384185791015625f) + _9.x;
    _264 = _60 + 34.345001220703125f.xxxx;
    _480 = dot(_60.zw, _264.zw);
    _40.x = dot(_60.xy, _264.xy);
    float2 _496 = _40.xx + _60.xy;
    _40 = float4(_496.x, _496.y, _40.z, _40.w);
    float2 _503 = _480.xx + _60.zw;
    _60 = float4(_503.x, _503.y, _60.z, _60.w);
    _480 = _60.y * _60.x;
    _480 = frac(_480);
    _40.x = _40.y * _40.x;
    _40.x = frac(_40.x);
    _480 += (-_40.x);
    _480 = (_9.z * _480) + _40.x;
    _40.x = _220.y + (-_101.y);
    _542 = (_9.z * _40.x) + _101.y;
    _480 = (-_542) + _480;
    _480 = (_9.w * _480) + _542;
    _9.x = (_480 * 0.119999997317790985107421875f) + _9.x;
    _568 = _Cover * 0.0500000007450580596923828125f;
    _568 = (_568 * _9.x) + 0.006000000052154064178466796875f;
    float3 _589 = _581.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _9 = float4(_589.x, _589.y, _589.z, _9.w);
    float3 _601 = (transpose(unity_ObjectToWorld)[0].xyz * _581.xxx) + _9.xyz;
    _9 = float4(_601.x, _601.y, _601.z, _9.w);
    float3 _613 = (transpose(unity_ObjectToWorld)[2].xyz * _581.zzz) + _9.xyz;
    _9 = float4(_613.x, _613.y, _613.z, _9.w);
    float3 _625 = (transpose(unity_ObjectToWorld)[3].xyz * _581.www) + _9.xyz;
    _9 = float4(_625.x, _625.y, _625.z, _9.w);
    _40.x = dot(_629, transpose(unity_WorldToObject)[0].xyz);
    _40.y = dot(_629, transpose(unity_WorldToObject)[1].xyz);
    _40.z = dot(_629, transpose(unity_WorldToObject)[2].xyz);
    _648 = dot(_40.xyz, _40.xyz);
    _648 = rsqrt(_648);
    float3 _660 = _648.xxx * _40.xyz;
    _40 = float4(_660.x, _660.y, _660.z, _40.w);
    float3 _670 = (_40.xyz * _568.xxx) + _9.xyz;
    _9 = float4(_670.x, _670.y, _670.z, _9.w);
    vs_TEXCOORD0 = _40.xyz;
    _678 = int(gl_ViewID) << 2;
    _40 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_678 + 1) / 4u])[uint(_678 + 1) % 4u];
    _40 = (transpose(unity_StereoMatrixVP[uint(_678) / 4u])[uint(_678) % 4u] * _9.xxxx) + _40;
    _40 = (transpose(unity_StereoMatrixVP[uint(_678 + 2) / 4u])[uint(_678 + 2) % 4u] * _9.zzzz) + _40;
    vs_TEXCOORD2 = _9.xyz;
    _9 = _40 + transpose(unity_StereoMatrixVP[uint(_678 + 3) / 4u])[uint(_678 + 3) % 4u];
    gl_Position = _9;
    _9.x = _9.z / _ProjectionParams.y;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _ProjectionParams.z;
    _9.x = max(_9.x, 0.0f);
    _9.x *= unity_FogParams.x;
    _9.x *= (-_9.x);
    vs_TEXCOORD3 = exp2(_9.x);
    vs_TEXCOORD1 = _12;
    _781 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _581 = stage_input._581;
    _629 = stage_input._629;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = _781;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 _Color;
float _Cover;
float _Scale;
float3 _GlobalVolumeMin;
float3 _GlobalVolumeInvSize;

Texture3D<float4> _Volume0;
Texture3D<float4> _Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume0;

static float3 vs_TEXCOORD0;
static float2 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float4 _1824;

struct SPIRV_Cross_Output
{
    float4 _1824 : SV_Target0;
};

static float4 _9;
static float3 _25;
static float4 _34;
static float2 _62;
static float4 _66;
static float2 _72;
static float4 _102;
static float4 _135;
static float _139;
static float _280;
static float4 _300;
static float4 _308;
static float _526;
static float _585;
static float _594;
static float _599;
static bool _619;
static float4 _699;
static float4 _815;
static float4 _819;
static float4 _824;
static float4 _839;
static float4 _861;
static float4 _869;
static float3 _1132;
static float _1611;
static float4 _1617;
static bool _1624;
static float4 _1649;
static float4 _1663;
static float4 _1671;
static float4 _1729;
static float3 _1758;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _9.x = rsqrt(_9.x);
    _25.x = _9.x * vs_TEXCOORD0.y;
    _34 = vs_TEXCOORD1.xyxy * float4(float4(_Scale, _Scale, _Scale, _Scale));
    _62 = floor(_34.zw);
    float2 _69 = frac(_34.zw);
    _66 = float4(_69.x, _69.y, _66.z, _66.w);
    _72 = _66.xy * _66.xy;
    float2 _86 = ((-_66.xy) * 2.0f.xx) + 3.0f.xx;
    _66 = float4(_86.x, _86.y, _66.z, _66.w);
    float2 _92 = _66.xy * _72;
    _66 = float4(_92.x, _92.y, _66.z, _66.w);
    _72 = _62 * float2(123.339996337890625f, 345.45001220703125f);
    _72 = frac(_72);
    float2 _106 = _72 + 34.345001220703125f.xx;
    _102 = float4(_106.x, _106.y, _102.z, _102.w);
    _102.x = dot(_72, _102.xy);
    _72 += _102.xx;
    _72.x = _72.y * _72.x;
    _102 = _62.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _102 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _135 = _102 + 34.345001220703125f.xxxx;
    _139 = dot(_102.xy, _135.xy);
    float2 _149 = _139.xx + _102.xy;
    _102 = float4(_149.x, _149.y, _102.z, _102.w);
    _72.y = _102.y * _102.x;
    _72 = frac(_72);
    _139 = (-_72.x) + _72.y;
    _72.x = (_66.x * _139) + _72.x;
    _139 = dot(_102.zw, _135.zw);
    float2 _183 = _139.xx + _102.zw;
    _102 = float4(_183.x, _183.y, _102.z, _102.w);
    _139 = _102.y * _102.x;
    _139 = frac(_139);
    _62 += 1.0f.xx;
    _62 *= float2(123.339996337890625f, 345.45001220703125f);
    _62 = frac(_62);
    float2 _201 = _62 + 34.345001220703125f.xx;
    _102 = float4(_201.x, _201.y, _102.z, _102.w);
    _102.x = dot(_62, _102.xy);
    _62 += _102.xx;
    _62.x = _62.y * _62.x;
    _62.x = frac(_62.x);
    _62.x = (-_139) + _62.x;
    _62.x = (_66.x * _62.x) + _139;
    _62.x = (-_72.x) + _62.x;
    _62.x = (_66.y * _62.x) + _72.x;
    _34 *= float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    _66 = floor(_34);
    _34 = frac(_34);
    _102 = _34 * _34;
    _34 = ((-_34) * 2.0f.xxxx) + 3.0f.xxxx;
    _34 *= _102;
    _102 = _66 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _135 = _102 + 34.345001220703125f.xxxx;
    _280 = dot(_102.xy, _135.xy);
    float2 _290 = _280.xx + _102.xy;
    _102 = float4(_290.x, _290.y, _102.z, _102.w);
    _280 = _102.y * _102.x;
    _280 = frac(_280);
    _300 = _66.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _300 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _300 = frac(_300);
    _308 = _300 + 34.345001220703125f.xxxx;
    _102.x = dot(_300.xy, _308.xy);
    float2 _321 = _102.xx + _300.xy;
    _102 = float4(_321.x, _321.y, _102.z, _102.w);
    _102.x = _102.y * _102.x;
    _102.x = frac(_102.x);
    _102.x = (-_280) + _102.x;
    _280 = (_34.x * _102.x) + _280;
    _102.x = dot(_300.zw, _308.zw);
    float2 _357 = _102.xx + _300.zw;
    _102 = float4(_357.x, _357.y, _102.z, _102.w);
    _102.x = _102.y * _102.x;
    _102.x = frac(_102.x);
    _300 = _66 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _300 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _300 = frac(_300);
    _308 = _300 + 34.345001220703125f.xxxx;
    _66.x = dot(_300.xy, _308.xy);
    float2 _389 = _66.xx + _300.xy;
    _66 = float4(_389.x, _389.y, _66.z, _66.w);
    _66.x = _66.y * _66.x;
    _66.x = frac(_66.x);
    _66.x = (-_102.x) + _66.x;
    _34.x = (_34.x * _66.x) + _102.x;
    _34.x = (-_280) + _34.x;
    _280 = (_34.y * _34.x) + _280;
    _280 *= 0.2800000011920928955078125f;
    _62.x = (_62.x * 0.60000002384185791015625f) + _280;
    _280 = dot(_102.zw, _135.zw);
    float2 _450 = _280.xx + _102.zw;
    _34 = float4(_450.x, _450.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _34.x = dot(_300.zw, _308.zw);
    float2 _470 = _34.xx + _300.zw;
    _34 = float4(_470.x, _470.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_34.z * _34.x) + _280;
    _66 = _66.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _66 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _66 = frac(_66);
    _102 = _66 + 34.345001220703125f.xxxx;
    _34.x = dot(_66.xy, _102.xy);
    float2 _517 = _34.xx + _66.xy;
    _34 = float4(_517.x, _517.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _526 = dot(_66.zw, _102.zw);
    float2 _536 = _526.xx + _66.zw;
    _66 = float4(_536.x, _536.y, _66.z, _66.w);
    _34.y = _66.y * _66.x;
    float2 _547 = frac(_34.xy);
    _34 = float4(_547.x, _547.y, _34.z, _34.w);
    _526 = (-_34.x) + _34.y;
    _34.x = (_34.z * _526) + _34.x;
    _34.x = (-_280) + _34.x;
    _280 = (_34.w * _34.x) + _280;
    _62.x = (_280 * 0.119999997317790985107421875f) + _62.x;
    _585 = ((-_Cover) * 0.920000016689300537109375f) + 1.0299999713897705078125f;
    _594 = _25.x * 0.2199999988079071044921875f;
    _599 = (-_Cover) + 1.0f;
    _585 = ((-_594) * _599) + _585;
    _585 = ((-_585) * 0.800000011920928955078125f) + _62.x;
    _619 = _585 < 0.0f;
    if ((int(_619) * (-1)) != 0)
    {
        discard;
    }
    _34 = vs_TEXCOORD1.xyxy + float4(0.0040000001899898052215576171875f, 0.0f, 0.0f, 0.0040000001899898052215576171875f);
    _34 *= float4(float4(_Scale, _Scale, _Scale, _Scale));
    _66 = floor(_34);
    _102 = frac(_34);
    _135 = _102 * _102;
    _102 = ((-_102) * 2.0f.xxxx) + 3.0f.xxxx;
    _102 *= _135;
    _135 = _66 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _135 = frac(_135);
    _300 = _135 + 34.345001220703125f.xxxx;
    _25.x = dot(_135.xy, _300.xy);
    float2 _683 = _25.xx + _135.xy;
    _25 = float3(_683.x, _25.y, _683.y);
    _25.x = _25.z * _25.x;
    _308 = _66.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _308 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _308 = frac(_308);
    _699 = _308 + 34.345001220703125f.xxxx;
    _280 = dot(_308.xy, _699.xy);
    float2 _711 = _280.xx + _308.xy;
    _135 = float4(_711.x, _711.y, _135.z, _135.w);
    _25.z = _135.y * _135.x;
    float2 _722 = frac(_25.xz);
    _25 = float3(_722.x, _25.y, _722.y);
    _280 = (-_25.x) + _25.z;
    _25.x = (_102.x * _280) + _25.x;
    _280 = dot(_308.zw, _699.zw);
    float2 _748 = _280.xx + _308.zw;
    _135 = float4(_748.x, _748.y, _135.z, _135.w);
    _280 = _135.y * _135.x;
    _280 = frac(_280);
    _308 = _66 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _308 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _308 = frac(_308);
    _699 = _308 + 34.345001220703125f.xxxx;
    _66.x = dot(_308.xy, _699.xy);
    float2 _776 = _66.xx + _308.xy;
    _66 = float4(_776.x, _776.y, _66.z, _66.w);
    _66.x = _66.y * _66.x;
    _66.x = frac(_66.x);
    _66.x = (-_280) + _66.x;
    _280 = (_102.x * _66.x) + _280;
    _280 = (-_25.x) + _280;
    _25.x = (_102.y * _280) + _25.x;
    _815 = _34.xyxy * float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    _819 = floor(_815);
    _815 = frac(_815);
    _824 = _815 * _815;
    _815 = ((-_815) * 2.0f.xxxx) + 3.0f.xxxx;
    _815 *= _824;
    _824 = _819 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _824 = frac(_824);
    _839 = _824 + 34.345001220703125f.xxxx;
    _280 = dot(_824.xy, _839.xy);
    float2 _851 = _280.xx + _824.xy;
    _34 = float4(_851.x, _851.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _861 = _819.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _861 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _861 = frac(_861);
    _869 = _861 + 34.345001220703125f.xxxx;
    _34.x = dot(_861.xy, _869.xy);
    float2 _882 = _34.xx + _861.xy;
    _34 = float4(_882.x, _882.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_815.x * _34.x) + _280;
    _34.x = dot(_861.zw, _869.zw);
    float2 _918 = _34.xx + _861.zw;
    _34 = float4(_918.x, _918.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _861 = _819 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _861 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _861 = frac(_861);
    _869 = _861 + 34.345001220703125f.xxxx;
    _526 = dot(_861.xy, _869.xy);
    float2 _944 = _526.xx + _861.xy;
    _66 = float4(_944.x, _944.y, _66.z, _66.w);
    _34.y = _66.y * _66.x;
    float2 _955 = frac(_34.xy);
    _34 = float4(_955.x, _955.y, _34.z, _34.w);
    _526 = (-_34.x) + _34.y;
    _34.x = (_815.x * _526) + _34.x;
    _34.x = (-_280) + _34.x;
    _280 = (_815.y * _34.x) + _280;
    _280 *= 0.2800000011920928955078125f;
    _25.x = (_25.x * 0.60000002384185791015625f) + _280;
    _280 = dot(_824.zw, _839.zw);
    float2 _1002 = _280.xx + _824.zw;
    _34 = float4(_1002.x, _1002.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _34.x = dot(_861.zw, _869.zw);
    float2 _1022 = _34.xx + _861.zw;
    _34 = float4(_1022.x, _1022.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_815.z * _34.x) + _280;
    _819 = _819.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _819 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _819 = frac(_819);
    _824 = _819 + 34.345001220703125f.xxxx;
    _34.x = dot(_819.xy, _824.xy);
    float2 _1067 = _34.xx + _819.xy;
    _34 = float4(_1067.x, _1067.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _526 = dot(_819.zw, _824.zw);
    float2 _1085 = _526.xx + _819.zw;
    _66 = float4(_1085.x, _1085.y, _66.z, _66.w);
    _34.y = _66.y * _66.x;
    float2 _1096 = frac(_34.xy);
    _34 = float4(_1096.x, _1096.y, _34.z, _34.w);
    _526 = (-_34.x) + _34.y;
    _34.x = (_815.z * _526) + _34.x;
    _34.x = (-_280) + _34.x;
    _280 = (_815.w * _34.x) + _280;
    _25.x = (_280 * 0.119999997317790985107421875f) + _25.x;
    _1132.x = (-_62.x) + _25.x;
    _25.x = dot(_135.zw, _300.zw);
    float2 _1150 = _25.xx + _135.zw;
    _25 = float3(_1150.x, _25.y, _1150.y);
    _25.x = _25.z * _25.x;
    _280 = dot(_308.zw, _699.zw);
    float2 _1168 = _280.xx + _308.zw;
    _34 = float4(_1168.x, _1168.y, _34.z, _34.w);
    _25.z = _34.y * _34.x;
    float2 _1179 = frac(_25.xz);
    _25 = float3(_1179.x, _25.y, _1179.y);
    _280 = (-_25.x) + _25.z;
    _25.x = (_102.z * _280) + _25.x;
    _66 = _66.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _66 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _66 = frac(_66);
    _135 = _66 + 34.345001220703125f.xxxx;
    _280 = dot(_66.xy, _135.xy);
    float2 _1214 = _280.xx + _66.xy;
    _34 = float4(_1214.x, _1214.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _34.x = dot(_66.zw, _135.zw);
    float2 _1234 = _34.xx + _66.zw;
    _34 = float4(_1234.x, _1234.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_102.z * _34.x) + _280;
    _280 = (-_25.x) + _280;
    _25.x = (_102.w * _280) + _25.x;
    _34 = _34.zwzw * float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    _66 = floor(_34);
    _34 = frac(_34);
    _102 = _34 * _34;
    _34 = ((-_34) * 2.0f.xxxx) + 3.0f.xxxx;
    _34 *= _102;
    _102 = _66 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _135 = _102 + 34.345001220703125f.xxxx;
    _280 = dot(_102.xy, _135.xy);
    float2 _1305 = _280.xx + _102.xy;
    _102 = float4(_1305.x, _1305.y, _102.z, _102.w);
    _280 = _102.y * _102.x;
    _280 = frac(_280);
    _300 = _66.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _300 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _300 = frac(_300);
    _308 = _300 + 34.345001220703125f.xxxx;
    _102.x = dot(_300.xy, _308.xy);
    float2 _1334 = _102.xx + _300.xy;
    _102 = float4(_1334.x, _1334.y, _102.z, _102.w);
    _102.x = _102.y * _102.x;
    _102.x = frac(_102.x);
    _102.x = (-_280) + _102.x;
    _280 = (_34.x * _102.x) + _280;
    _102.x = dot(_300.zw, _308.zw);
    float2 _1370 = _102.xx + _300.zw;
    _102 = float4(_1370.x, _1370.y, _102.z, _102.w);
    _102.x = _102.y * _102.x;
    _102.x = frac(_102.x);
    _300 = _66 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _300 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _300 = frac(_300);
    _308 = _300 + 34.345001220703125f.xxxx;
    _66.x = dot(_300.xy, _308.xy);
    float2 _1401 = _66.xx + _300.xy;
    _66 = float4(_1401.x, _1401.y, _66.z, _66.w);
    _66.x = _66.y * _66.x;
    _66.x = frac(_66.x);
    _66.x = (-_102.x) + _66.x;
    _34.x = (_34.x * _66.x) + _102.x;
    _34.x = (-_280) + _34.x;
    _280 = (_34.y * _34.x) + _280;
    _280 *= 0.2800000011920928955078125f;
    _25.x = (_25.x * 0.60000002384185791015625f) + _280;
    _280 = dot(_102.zw, _135.zw);
    float2 _1460 = _280.xx + _102.zw;
    _34 = float4(_1460.x, _1460.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _34.x = dot(_300.zw, _308.zw);
    float2 _1480 = _34.xx + _300.zw;
    _34 = float4(_1480.x, _1480.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_34.z * _34.x) + _280;
    _66 = _66.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _66 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _66 = frac(_66);
    _102 = _66 + 34.345001220703125f.xxxx;
    _34.x = dot(_66.xy, _102.xy);
    float2 _1525 = _34.xx + _66.xy;
    _34 = float4(_1525.x, _1525.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _526 = dot(_66.zw, _102.zw);
    float2 _1543 = _526.xx + _66.zw;
    _66 = float4(_1543.x, _1543.y, _66.z, _66.w);
    _34.y = _66.y * _66.x;
    float2 _1554 = frac(_34.xy);
    _34 = float4(_1554.x, _1554.y, _34.z, _34.w);
    _526 = (-_34.x) + _34.y;
    _34.x = (_34.z * _526) + _34.x;
    _34.x = (-_280) + _34.x;
    _280 = (_34.w * _34.x) + _280;
    _25.x = (_280 * 0.119999997317790985107421875f) + _25.x;
    _1132.z = (-_62.x) + _25.x;
    float2 _1601 = _1132.xz * 5.0f.xx;
    _1132 = float3(_1601.x, _1132.y, _1601.y);
    _1132.y = 0.0f;
    _1132 = (vs_TEXCOORD0 * _9.xxx) + _1132;
    _1611 = dot(_1132, _1132);
    _1611 = rsqrt(_1611);
    float3 _1621 = _1611.xxx * _1132;
    _1617 = float4(_1621.x, _1621.y, _1621.z, _1617.w);
    _1624 = 0.0f < _GlobalVolumeInvSize.x;
    if (_1624)
    {
        float3 _1639 = vs_TEXCOORD2 + (-_GlobalVolumeMin);
        _9 = float4(_1639.x, _1639.y, _9.z, _1639.z);
        float3 _1646 = _9.xyw * _GlobalVolumeInvSize;
        _9 = float4(_1646.x, _1646.y, _9.z, _1646.z);
        _1649 = _Volume0.Sample(sampler_Volume0, _9.xyw);
        _1663 = _Volume1.Sample(sampler_Volume0, _9.xyw);
        _1671 = _Volume2.Sample(sampler_Volume0, _9.xyw).xywz;
        float3 _1684 = _1617.yyy * _1671.xyw;
        _9 = float4(_1684.x, _1684.y, _9.z, _1684.z);
        float3 _1694 = (_1663.xyz * _1617.xxx) + _9.xyw;
        _9 = float4(_1694.x, _1694.y, _9.z, _1694.z);
        _1671.x = _1649.w;
        _1671.y = _1663.w;
        float3 _1710 = (_1671.xyz * _1617.zzz) + _9.xyw;
        _9 = float4(_1710.x, _1710.y, _9.z, _1710.z);
        float3 _1720 = (_9.xyw * 0.64999997615814208984375f.xxx) + _1649.xyz;
        _9 = float4(_1720.x, _1720.y, _9.z, _1720.z);
        float3 _1726 = max(_9.xyw, 0.0f.xxx);
        _9 = float4(_1726.x, _1726.y, _9.z, _1726.z);
        _1729 = float4(_9.xyw.x, _9.xyw.y, _1729.z, _9.xyw.z);
    }
    else
    {
        _1617.w = 1.0f;
        _1132.x = dot(unity_SHAr, _1617);
        _1132.y = dot(unity_SHAg, _1617);
        _1132.z = dot(unity_SHAb, _1617);
        _1649 = _1617.yzzx * _1617.xyzz;
        _1758.x = dot(unity_SHBr, _1649);
        _1758.y = dot(unity_SHBg, _1649);
        _1758.z = dot(unity_SHBb, _1649);
        _1611 = _1617.y * _1617.y;
        _1611 = (_1617.x * _1617.x) + (-_1611);
        _1758 = (unity_SHC.xyz * _1611.xxx) + _1758;
        _1132 += _1758;
        float3 _1803 = max(_1132, 0.0f.xxx);
        _1729 = float4(_1803.x, _1803.y, _1729.z, _1803.z);
    }
    _1132 = min(_1729.xyw, 1.10000002384185791015625f.xxx);
    _1132 *= _Color.xyz;
    _1611 = (_62.x * 0.180000007152557373046875f) + 0.819999992847442626953125f;
    float3 _1828 = _1611.xxx * _1132;
    _1824 = float4(_1828.x, _1828.y, _1828.z, _1824.w);
    _1824.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1824 = _1824;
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
float4 unity_FogColor;
float4 _Color;
float _Cover;
float _Scale;
float3 _GlobalVolumeMin;
float3 _GlobalVolumeInvSize;

Texture3D<float4> _Volume0;
Texture3D<float4> _Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume0;

static float3 vs_TEXCOORD0;
static float2 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float vs_TEXCOORD3;
static float4 _1852;

struct SPIRV_Cross_Output
{
    float4 _1852 : SV_Target0;
};

static float4 _9;
static float3 _25;
static float4 _34;
static float2 _62;
static float4 _66;
static float2 _72;
static float4 _102;
static float4 _135;
static float _139;
static float _280;
static float4 _300;
static float4 _308;
static float _526;
static float _585;
static float _594;
static float _599;
static bool _619;
static float4 _699;
static float4 _815;
static float4 _819;
static float4 _824;
static float4 _839;
static float4 _861;
static float4 _869;
static float3 _1132;
static float _1611;
static float4 _1617;
static bool _1624;
static float4 _1649;
static float4 _1663;
static float4 _1671;
static float4 _1729;
static float3 _1758;
static float3 _1830;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _9.x = rsqrt(_9.x);
    _25.x = _9.x * vs_TEXCOORD0.y;
    _34 = vs_TEXCOORD1.xyxy * float4(float4(_Scale, _Scale, _Scale, _Scale));
    _62 = floor(_34.zw);
    float2 _69 = frac(_34.zw);
    _66 = float4(_69.x, _69.y, _66.z, _66.w);
    _72 = _66.xy * _66.xy;
    float2 _86 = ((-_66.xy) * 2.0f.xx) + 3.0f.xx;
    _66 = float4(_86.x, _86.y, _66.z, _66.w);
    float2 _92 = _66.xy * _72;
    _66 = float4(_92.x, _92.y, _66.z, _66.w);
    _72 = _62 * float2(123.339996337890625f, 345.45001220703125f);
    _72 = frac(_72);
    float2 _106 = _72 + 34.345001220703125f.xx;
    _102 = float4(_106.x, _106.y, _102.z, _102.w);
    _102.x = dot(_72, _102.xy);
    _72 += _102.xx;
    _72.x = _72.y * _72.x;
    _102 = _62.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _102 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _135 = _102 + 34.345001220703125f.xxxx;
    _139 = dot(_102.xy, _135.xy);
    float2 _149 = _139.xx + _102.xy;
    _102 = float4(_149.x, _149.y, _102.z, _102.w);
    _72.y = _102.y * _102.x;
    _72 = frac(_72);
    _139 = (-_72.x) + _72.y;
    _72.x = (_66.x * _139) + _72.x;
    _139 = dot(_102.zw, _135.zw);
    float2 _183 = _139.xx + _102.zw;
    _102 = float4(_183.x, _183.y, _102.z, _102.w);
    _139 = _102.y * _102.x;
    _139 = frac(_139);
    _62 += 1.0f.xx;
    _62 *= float2(123.339996337890625f, 345.45001220703125f);
    _62 = frac(_62);
    float2 _201 = _62 + 34.345001220703125f.xx;
    _102 = float4(_201.x, _201.y, _102.z, _102.w);
    _102.x = dot(_62, _102.xy);
    _62 += _102.xx;
    _62.x = _62.y * _62.x;
    _62.x = frac(_62.x);
    _62.x = (-_139) + _62.x;
    _62.x = (_66.x * _62.x) + _139;
    _62.x = (-_72.x) + _62.x;
    _62.x = (_66.y * _62.x) + _72.x;
    _34 *= float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    _66 = floor(_34);
    _34 = frac(_34);
    _102 = _34 * _34;
    _34 = ((-_34) * 2.0f.xxxx) + 3.0f.xxxx;
    _34 *= _102;
    _102 = _66 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _135 = _102 + 34.345001220703125f.xxxx;
    _280 = dot(_102.xy, _135.xy);
    float2 _290 = _280.xx + _102.xy;
    _102 = float4(_290.x, _290.y, _102.z, _102.w);
    _280 = _102.y * _102.x;
    _280 = frac(_280);
    _300 = _66.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _300 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _300 = frac(_300);
    _308 = _300 + 34.345001220703125f.xxxx;
    _102.x = dot(_300.xy, _308.xy);
    float2 _321 = _102.xx + _300.xy;
    _102 = float4(_321.x, _321.y, _102.z, _102.w);
    _102.x = _102.y * _102.x;
    _102.x = frac(_102.x);
    _102.x = (-_280) + _102.x;
    _280 = (_34.x * _102.x) + _280;
    _102.x = dot(_300.zw, _308.zw);
    float2 _357 = _102.xx + _300.zw;
    _102 = float4(_357.x, _357.y, _102.z, _102.w);
    _102.x = _102.y * _102.x;
    _102.x = frac(_102.x);
    _300 = _66 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _300 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _300 = frac(_300);
    _308 = _300 + 34.345001220703125f.xxxx;
    _66.x = dot(_300.xy, _308.xy);
    float2 _389 = _66.xx + _300.xy;
    _66 = float4(_389.x, _389.y, _66.z, _66.w);
    _66.x = _66.y * _66.x;
    _66.x = frac(_66.x);
    _66.x = (-_102.x) + _66.x;
    _34.x = (_34.x * _66.x) + _102.x;
    _34.x = (-_280) + _34.x;
    _280 = (_34.y * _34.x) + _280;
    _280 *= 0.2800000011920928955078125f;
    _62.x = (_62.x * 0.60000002384185791015625f) + _280;
    _280 = dot(_102.zw, _135.zw);
    float2 _450 = _280.xx + _102.zw;
    _34 = float4(_450.x, _450.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _34.x = dot(_300.zw, _308.zw);
    float2 _470 = _34.xx + _300.zw;
    _34 = float4(_470.x, _470.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_34.z * _34.x) + _280;
    _66 = _66.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _66 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _66 = frac(_66);
    _102 = _66 + 34.345001220703125f.xxxx;
    _34.x = dot(_66.xy, _102.xy);
    float2 _517 = _34.xx + _66.xy;
    _34 = float4(_517.x, _517.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _526 = dot(_66.zw, _102.zw);
    float2 _536 = _526.xx + _66.zw;
    _66 = float4(_536.x, _536.y, _66.z, _66.w);
    _34.y = _66.y * _66.x;
    float2 _547 = frac(_34.xy);
    _34 = float4(_547.x, _547.y, _34.z, _34.w);
    _526 = (-_34.x) + _34.y;
    _34.x = (_34.z * _526) + _34.x;
    _34.x = (-_280) + _34.x;
    _280 = (_34.w * _34.x) + _280;
    _62.x = (_280 * 0.119999997317790985107421875f) + _62.x;
    _585 = ((-_Cover) * 0.920000016689300537109375f) + 1.0299999713897705078125f;
    _594 = _25.x * 0.2199999988079071044921875f;
    _599 = (-_Cover) + 1.0f;
    _585 = ((-_594) * _599) + _585;
    _585 = ((-_585) * 0.800000011920928955078125f) + _62.x;
    _619 = _585 < 0.0f;
    if ((int(_619) * (-1)) != 0)
    {
        discard;
    }
    _34 = vs_TEXCOORD1.xyxy + float4(0.0040000001899898052215576171875f, 0.0f, 0.0f, 0.0040000001899898052215576171875f);
    _34 *= float4(float4(_Scale, _Scale, _Scale, _Scale));
    _66 = floor(_34);
    _102 = frac(_34);
    _135 = _102 * _102;
    _102 = ((-_102) * 2.0f.xxxx) + 3.0f.xxxx;
    _102 *= _135;
    _135 = _66 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _135 = frac(_135);
    _300 = _135 + 34.345001220703125f.xxxx;
    _25.x = dot(_135.xy, _300.xy);
    float2 _683 = _25.xx + _135.xy;
    _25 = float3(_683.x, _25.y, _683.y);
    _25.x = _25.z * _25.x;
    _308 = _66.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _308 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _308 = frac(_308);
    _699 = _308 + 34.345001220703125f.xxxx;
    _280 = dot(_308.xy, _699.xy);
    float2 _711 = _280.xx + _308.xy;
    _135 = float4(_711.x, _711.y, _135.z, _135.w);
    _25.z = _135.y * _135.x;
    float2 _722 = frac(_25.xz);
    _25 = float3(_722.x, _25.y, _722.y);
    _280 = (-_25.x) + _25.z;
    _25.x = (_102.x * _280) + _25.x;
    _280 = dot(_308.zw, _699.zw);
    float2 _748 = _280.xx + _308.zw;
    _135 = float4(_748.x, _748.y, _135.z, _135.w);
    _280 = _135.y * _135.x;
    _280 = frac(_280);
    _308 = _66 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _308 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _308 = frac(_308);
    _699 = _308 + 34.345001220703125f.xxxx;
    _66.x = dot(_308.xy, _699.xy);
    float2 _776 = _66.xx + _308.xy;
    _66 = float4(_776.x, _776.y, _66.z, _66.w);
    _66.x = _66.y * _66.x;
    _66.x = frac(_66.x);
    _66.x = (-_280) + _66.x;
    _280 = (_102.x * _66.x) + _280;
    _280 = (-_25.x) + _280;
    _25.x = (_102.y * _280) + _25.x;
    _815 = _34.xyxy * float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    _819 = floor(_815);
    _815 = frac(_815);
    _824 = _815 * _815;
    _815 = ((-_815) * 2.0f.xxxx) + 3.0f.xxxx;
    _815 *= _824;
    _824 = _819 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _824 = frac(_824);
    _839 = _824 + 34.345001220703125f.xxxx;
    _280 = dot(_824.xy, _839.xy);
    float2 _851 = _280.xx + _824.xy;
    _34 = float4(_851.x, _851.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _861 = _819.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _861 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _861 = frac(_861);
    _869 = _861 + 34.345001220703125f.xxxx;
    _34.x = dot(_861.xy, _869.xy);
    float2 _882 = _34.xx + _861.xy;
    _34 = float4(_882.x, _882.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_815.x * _34.x) + _280;
    _34.x = dot(_861.zw, _869.zw);
    float2 _918 = _34.xx + _861.zw;
    _34 = float4(_918.x, _918.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _861 = _819 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _861 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _861 = frac(_861);
    _869 = _861 + 34.345001220703125f.xxxx;
    _526 = dot(_861.xy, _869.xy);
    float2 _944 = _526.xx + _861.xy;
    _66 = float4(_944.x, _944.y, _66.z, _66.w);
    _34.y = _66.y * _66.x;
    float2 _955 = frac(_34.xy);
    _34 = float4(_955.x, _955.y, _34.z, _34.w);
    _526 = (-_34.x) + _34.y;
    _34.x = (_815.x * _526) + _34.x;
    _34.x = (-_280) + _34.x;
    _280 = (_815.y * _34.x) + _280;
    _280 *= 0.2800000011920928955078125f;
    _25.x = (_25.x * 0.60000002384185791015625f) + _280;
    _280 = dot(_824.zw, _839.zw);
    float2 _1002 = _280.xx + _824.zw;
    _34 = float4(_1002.x, _1002.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _34.x = dot(_861.zw, _869.zw);
    float2 _1022 = _34.xx + _861.zw;
    _34 = float4(_1022.x, _1022.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_815.z * _34.x) + _280;
    _819 = _819.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _819 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _819 = frac(_819);
    _824 = _819 + 34.345001220703125f.xxxx;
    _34.x = dot(_819.xy, _824.xy);
    float2 _1067 = _34.xx + _819.xy;
    _34 = float4(_1067.x, _1067.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _526 = dot(_819.zw, _824.zw);
    float2 _1085 = _526.xx + _819.zw;
    _66 = float4(_1085.x, _1085.y, _66.z, _66.w);
    _34.y = _66.y * _66.x;
    float2 _1096 = frac(_34.xy);
    _34 = float4(_1096.x, _1096.y, _34.z, _34.w);
    _526 = (-_34.x) + _34.y;
    _34.x = (_815.z * _526) + _34.x;
    _34.x = (-_280) + _34.x;
    _280 = (_815.w * _34.x) + _280;
    _25.x = (_280 * 0.119999997317790985107421875f) + _25.x;
    _1132.x = (-_62.x) + _25.x;
    _25.x = dot(_135.zw, _300.zw);
    float2 _1150 = _25.xx + _135.zw;
    _25 = float3(_1150.x, _25.y, _1150.y);
    _25.x = _25.z * _25.x;
    _280 = dot(_308.zw, _699.zw);
    float2 _1168 = _280.xx + _308.zw;
    _34 = float4(_1168.x, _1168.y, _34.z, _34.w);
    _25.z = _34.y * _34.x;
    float2 _1179 = frac(_25.xz);
    _25 = float3(_1179.x, _25.y, _1179.y);
    _280 = (-_25.x) + _25.z;
    _25.x = (_102.z * _280) + _25.x;
    _66 = _66.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _66 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _66 = frac(_66);
    _135 = _66 + 34.345001220703125f.xxxx;
    _280 = dot(_66.xy, _135.xy);
    float2 _1214 = _280.xx + _66.xy;
    _34 = float4(_1214.x, _1214.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _34.x = dot(_66.zw, _135.zw);
    float2 _1234 = _34.xx + _66.zw;
    _34 = float4(_1234.x, _1234.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_102.z * _34.x) + _280;
    _280 = (-_25.x) + _280;
    _25.x = (_102.w * _280) + _25.x;
    _34 = _34.zwzw * float4(3.099999904632568359375f, 3.099999904632568359375f, 9.69999980926513671875f, 9.69999980926513671875f);
    _66 = floor(_34);
    _34 = frac(_34);
    _102 = _34 * _34;
    _34 = ((-_34) * 2.0f.xxxx) + 3.0f.xxxx;
    _34 *= _102;
    _102 = _66 * float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _102 = frac(_102);
    _135 = _102 + 34.345001220703125f.xxxx;
    _280 = dot(_102.xy, _135.xy);
    float2 _1305 = _280.xx + _102.xy;
    _102 = float4(_1305.x, _1305.y, _102.z, _102.w);
    _280 = _102.y * _102.x;
    _280 = frac(_280);
    _300 = _66.xyxy + float4(1.0f, 0.0f, 0.0f, 1.0f);
    _300 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _300 = frac(_300);
    _308 = _300 + 34.345001220703125f.xxxx;
    _102.x = dot(_300.xy, _308.xy);
    float2 _1334 = _102.xx + _300.xy;
    _102 = float4(_1334.x, _1334.y, _102.z, _102.w);
    _102.x = _102.y * _102.x;
    _102.x = frac(_102.x);
    _102.x = (-_280) + _102.x;
    _280 = (_34.x * _102.x) + _280;
    _102.x = dot(_300.zw, _308.zw);
    float2 _1370 = _102.xx + _300.zw;
    _102 = float4(_1370.x, _1370.y, _102.z, _102.w);
    _102.x = _102.y * _102.x;
    _102.x = frac(_102.x);
    _300 = _66 + float4(1.0f, 1.0f, 1.0f, 0.0f);
    _300 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _300 = frac(_300);
    _308 = _300 + 34.345001220703125f.xxxx;
    _66.x = dot(_300.xy, _308.xy);
    float2 _1401 = _66.xx + _300.xy;
    _66 = float4(_1401.x, _1401.y, _66.z, _66.w);
    _66.x = _66.y * _66.x;
    _66.x = frac(_66.x);
    _66.x = (-_102.x) + _66.x;
    _34.x = (_34.x * _66.x) + _102.x;
    _34.x = (-_280) + _34.x;
    _280 = (_34.y * _34.x) + _280;
    _280 *= 0.2800000011920928955078125f;
    _25.x = (_25.x * 0.60000002384185791015625f) + _280;
    _280 = dot(_102.zw, _135.zw);
    float2 _1460 = _280.xx + _102.zw;
    _34 = float4(_1460.x, _1460.y, _34.z, _34.w);
    _280 = _34.y * _34.x;
    _280 = frac(_280);
    _34.x = dot(_300.zw, _308.zw);
    float2 _1480 = _34.xx + _300.zw;
    _34 = float4(_1480.x, _1480.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _34.x = frac(_34.x);
    _34.x = (-_280) + _34.x;
    _280 = (_34.z * _34.x) + _280;
    _66 = _66.zwzw + float4(0.0f, 1.0f, 1.0f, 1.0f);
    _66 *= float4(123.339996337890625f, 345.45001220703125f, 123.339996337890625f, 345.45001220703125f);
    _66 = frac(_66);
    _102 = _66 + 34.345001220703125f.xxxx;
    _34.x = dot(_66.xy, _102.xy);
    float2 _1525 = _34.xx + _66.xy;
    _34 = float4(_1525.x, _1525.y, _34.z, _34.w);
    _34.x = _34.y * _34.x;
    _526 = dot(_66.zw, _102.zw);
    float2 _1543 = _526.xx + _66.zw;
    _66 = float4(_1543.x, _1543.y, _66.z, _66.w);
    _34.y = _66.y * _66.x;
    float2 _1554 = frac(_34.xy);
    _34 = float4(_1554.x, _1554.y, _34.z, _34.w);
    _526 = (-_34.x) + _34.y;
    _34.x = (_34.z * _526) + _34.x;
    _34.x = (-_280) + _34.x;
    _280 = (_34.w * _34.x) + _280;
    _25.x = (_280 * 0.119999997317790985107421875f) + _25.x;
    _1132.z = (-_62.x) + _25.x;
    float2 _1601 = _1132.xz * 5.0f.xx;
    _1132 = float3(_1601.x, _1132.y, _1601.y);
    _1132.y = 0.0f;
    _1132 = (vs_TEXCOORD0 * _9.xxx) + _1132;
    _1611 = dot(_1132, _1132);
    _1611 = rsqrt(_1611);
    float3 _1621 = _1611.xxx * _1132;
    _1617 = float4(_1621.x, _1621.y, _1621.z, _1617.w);
    _1624 = 0.0f < _GlobalVolumeInvSize.x;
    if (_1624)
    {
        float3 _1639 = vs_TEXCOORD2 + (-_GlobalVolumeMin);
        _9 = float4(_1639.x, _1639.y, _9.z, _1639.z);
        float3 _1646 = _9.xyw * _GlobalVolumeInvSize;
        _9 = float4(_1646.x, _1646.y, _9.z, _1646.z);
        _1649 = _Volume0.Sample(sampler_Volume0, _9.xyw);
        _1663 = _Volume1.Sample(sampler_Volume0, _9.xyw);
        _1671 = _Volume2.Sample(sampler_Volume0, _9.xyw).xywz;
        float3 _1684 = _1617.yyy * _1671.xyw;
        _9 = float4(_1684.x, _1684.y, _9.z, _1684.z);
        float3 _1694 = (_1663.xyz * _1617.xxx) + _9.xyw;
        _9 = float4(_1694.x, _1694.y, _9.z, _1694.z);
        _1671.x = _1649.w;
        _1671.y = _1663.w;
        float3 _1710 = (_1671.xyz * _1617.zzz) + _9.xyw;
        _9 = float4(_1710.x, _1710.y, _9.z, _1710.z);
        float3 _1720 = (_9.xyw * 0.64999997615814208984375f.xxx) + _1649.xyz;
        _9 = float4(_1720.x, _1720.y, _9.z, _1720.z);
        float3 _1726 = max(_9.xyw, 0.0f.xxx);
        _9 = float4(_1726.x, _1726.y, _9.z, _1726.z);
        _1729 = float4(_9.xyw.x, _9.xyw.y, _1729.z, _9.xyw.z);
    }
    else
    {
        _1617.w = 1.0f;
        _1132.x = dot(unity_SHAr, _1617);
        _1132.y = dot(unity_SHAg, _1617);
        _1132.z = dot(unity_SHAb, _1617);
        _1649 = _1617.yzzx * _1617.xyzz;
        _1758.x = dot(unity_SHBr, _1649);
        _1758.y = dot(unity_SHBg, _1649);
        _1758.z = dot(unity_SHBb, _1649);
        _1611 = _1617.y * _1617.y;
        _1611 = (_1617.x * _1617.x) + (-_1611);
        _1758 = (unity_SHC.xyz * _1611.xxx) + _1758;
        _1132 += _1758;
        float3 _1803 = max(_1132, 0.0f.xxx);
        _1729 = float4(_1803.x, _1803.y, _1729.z, _1803.z);
    }
    _1132 = min(_1729.xyw, 1.10000002384185791015625f.xxx);
    _1132 *= _Color.xyz;
    _1611 = (_62.x * 0.180000007152557373046875f) + 0.819999992847442626953125f;
    _102.x = vs_TEXCOORD3;
    _102.x = clamp(_102.x, 0.0f, 1.0f);
    _1830 = (_1132 * _1611.xxx) + (-unity_FogColor.xyz);
    float3 _1848 = (_102.xxx * _1830) + unity_FogColor.xyz;
    _102 = float4(_1848.x, _1848.y, _1848.z, _102.w);
    _1852 = float4(_102.xyz.x, _102.xyz.y, _102.xyz.z, _1852.w);
    _1852.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD2;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._1852 = _1852;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
