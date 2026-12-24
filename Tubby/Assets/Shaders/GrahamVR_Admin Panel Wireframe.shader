// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Admin Panel Wireframe"
{
    Properties
    {
        _ColorA ("Palette A", Color) = (1, 0.25, 0.800000011920929, 1)
        _ColorB ("Palette B", Color) = (0.20000000298023224, 0.8999999761581421, 1, 1)
        _ColorC ("Palette C", Color) = (0.6000000238418579, 0.30000001192092896, 1, 1)
        _Rainbow ("Rainbow (1) or Palette (0)", Range(0, 1)) = 1
        _Speed ("Colour Speed", Float) = 0.3499999940395355
        _Spread ("Colour Bands per Meter", Float) = 1.2000000476837158
        _Shimmer ("Per-Triangle Shimmer", Range(0, 1)) = 0.20000000298023224
        _Lines ("Lines", Range(0, 1)) = 1
        _LineWidth ("Line Width (pixels)", Range(0.5, 6)) = 1.5
        _Intensity ("Line Brightness", Range(0, 4)) = 1.600000023841858
        _Glow ("Glow", Range(0, 3)) = 0.8999999761581421
        _GlowWidth ("Glow Width (pixels)", Range(0.5, 20)) = 5
        _HotCore ("White-Hot Core", Range(0, 1)) = 0.3499999940395355
        _Rim ("Rim Glow", Range(0, 3)) = 0.3499999940395355
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.5
        _Inflate ("Inflate (meters)", Range(0, 0.019999999552965164)) = 0.0020000000949949026
        _Fade ("Fade", Range(0, 1)) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+20" "RenderType" = "Transparent" }
        Pass
        {
            Blend One One
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull [_Cull]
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
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    nointerpolation uint io_TEXCOORD4 : TEXCOORD4;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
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
    float _Inflate;
};


static float4 gl_Position;
static float4 _12;
static float3 _60;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD1;
static float4 _156;
static float3 vs_TEXCOORD0;
static float vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _12 : POSITION;
    float3 _60 : NORMAL;
    float4 _156 : COLOR;
};

static float3 _9;
static float4 _58;
static float _83;
static float4 _155;

void vert_inner()
{
    _9 = _12.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _9 = (transpose(unity_ObjectToWorld)[0].xyz * _12.xxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2].xyz * _12.zzz) + _9;
    _9 = (transpose(unity_ObjectToWorld)[3].xyz * _12.www) + _9;
    _58.x = dot(_60, transpose(unity_WorldToObject)[0].xyz);
    _58.y = dot(_60, transpose(unity_WorldToObject)[1].xyz);
    _58.z = dot(_60, transpose(unity_WorldToObject)[2].xyz);
    _83 = dot(_58.xyz, _58.xyz);
    _83 = rsqrt(_83);
    float3 _95 = _83.xxx * _58.xyz;
    _58 = float4(_95.x, _95.y, _95.z, _58.w);
    _83 = dot(_58.xyz, _58.xyz);
    _83 = sqrt(_83);
    _83 = max(_83, 9.9999997473787516355514526367188e-05f);
    _83 = _Inflate / _83;
    _9 = (_58.xyz * _83.xxx) + _9;
    vs_TEXCOORD2 = _58.xyz;
    _58 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _58 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _58;
    _58 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _58;
    vs_TEXCOORD1 = _9;
    gl_Position = _58 + transpose(unity_MatrixVP)[3];
    _155 = _156;
    vs_TEXCOORD0 = _155.xyz;
    vs_TEXCOORD3 = _155.w;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _60 = stage_input._60;
    _156 = stage_input._156;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD3;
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
    float _Inflate;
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
static float3 _59;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD1;
static float4 _183;
static uint _186;
static float3 vs_TEXCOORD0;
static float vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _12 : POSITION;
    float3 _59 : NORMAL;
    float4 _183 : COLOR;
};

static float3 _9;
static float4 _57;
static float _82;
static int _124;
static float4 _182;

void vert_inner()
{
    _9 = _12.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _9 = (transpose(unity_ObjectToWorld)[0].xyz * _12.xxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2].xyz * _12.zzz) + _9;
    _9 = (transpose(unity_ObjectToWorld)[3].xyz * _12.www) + _9;
    _57.x = dot(_59, transpose(unity_WorldToObject)[0].xyz);
    _57.y = dot(_59, transpose(unity_WorldToObject)[1].xyz);
    _57.z = dot(_59, transpose(unity_WorldToObject)[2].xyz);
    _82 = dot(_57.xyz, _57.xyz);
    _82 = rsqrt(_82);
    float3 _94 = _82.xxx * _57.xyz;
    _57 = float4(_94.x, _94.y, _94.z, _57.w);
    _82 = dot(_57.xyz, _57.xyz);
    _82 = sqrt(_82);
    _82 = max(_82, 9.9999997473787516355514526367188e-05f);
    _82 = _Inflate / _82;
    _9 = (_57.xyz * _82.xxx) + _9;
    vs_TEXCOORD2 = _57.xyz;
    _124 = int(gl_ViewID) << 2;
    _57 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_124 + 1) / 4u])[uint(_124 + 1) % 4u];
    _57 = (transpose(unity_StereoMatrixVP[uint(_124) / 4u])[uint(_124) % 4u] * _9.xxxx) + _57;
    _57 = (transpose(unity_StereoMatrixVP[uint(_124 + 2) / 4u])[uint(_124 + 2) % 4u] * _9.zzzz) + _57;
    vs_TEXCOORD1 = _9;
    gl_Position = _57 + transpose(unity_StereoMatrixVP[uint(_124 + 3) / 4u])[uint(_124 + 3) % 4u];
    _182 = _183;
    _186 = gl_ViewID;
    vs_TEXCOORD0 = _182.xyz;
    vs_TEXCOORD3 = _182.w;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _12 = stage_input._12;
    _59 = stage_input._59;
    _183 = stage_input._183;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD4 = _186;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD3;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float3 _WorldSpaceCameraPos;
float4 _ColorA;
float4 _ColorB;
float4 _ColorC;
float _Rainbow;
float _Speed;
float _Spread;
float _Shimmer;
float _Lines;
float _LineWidth;
float _Intensity;
float _Glow;
float _GlowWidth;
float _HotCore;
float _Rim;
float _RimPower;
float _Fade;


static float3 vs_TEXCOORD1;
static float vs_TEXCOORD3;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD0;
static float4 _373;

struct SPIRV_Cross_Output
{
    float4 _373 : SV_Target0;
};

static float4 _9;
static float _41;
static float3 _101;
static float2 _108;
static float3 _119;
static float3 _139;
static float _200;
static float _273;

void frag_inner()
{
    _9.x = vs_TEXCOORD1.y * _Spread;
    _9.x = (_Time.y * _Speed) + _9.x;
    _41 = vs_TEXCOORD3 * _Shimmer;
    _9.x = (_41 * _Lines) + _9.x;
    _41 = frac(_9.x);
    float3 _66 = _9.xxx + float3(0.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
    _9 = float4(_66.x, _9.y, _66.y, _66.z);
    float3 _71 = frac(_9.xzw);
    _9 = float4(_71.x, _9.y, _71.y, _71.z);
    float3 _81 = (_9.xzw * 6.0f.xxx) + (-3.0f).xxx;
    _9 = float4(_81.x, _9.y, _81.y, _81.z);
    float3 _89 = abs(_9.xzw) + (-1.0f).xxx;
    _9 = float4(_89.x, _9.y, _89.y, _89.z);
    float3 _97 = clamp(_9.xzw, 0.0f.xxx, 1.0f.xxx);
    _9 = float4(_97.x, _9.y, _97.y, _97.z);
    _101.x = _41 * 3.0f;
    _108 = (_41.xx * 3.0f.xx) + float2(-1.0f, -2.0f);
    _41 = min(_101.x, 1.0f);
    _119 = (-_ColorA.xyz) + _ColorB.xyz;
    _119 = (_41.xxx * _119) + _ColorA.xyz;
    _139 = (-_119) + _ColorC.xyz;
    _108.x = _108.x;
    _108.x = clamp(_108.x, 0.0f, 1.0f);
    _41 = max(_108.y, 0.0f);
    _101 = (_108.xxx * _139) + _119;
    _119 = (-_101) + _ColorA.xyz;
    _101 = (_41.xxx * _119) + _101;
    float3 _179 = _9.xzw + (-_101);
    _9 = float4(_179.x, _179.y, _179.z, _9.w);
    float3 _190 = (_Rainbow.xxx * _9.xyz) + _101;
    _9 = float4(_190.x, _190.y, _190.z, _9.w);
    _101 = (-vs_TEXCOORD1) + _WorldSpaceCameraPos;
    _200 = dot(_101, _101);
    _200 = rsqrt(_200);
    _101 = _200.xxx * _101;
    _200 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _200 = rsqrt(_200);
    _119 = _200.xxx * vs_TEXCOORD2;
    _200 = dot(_119, _101);
    _200 = min(abs(_200), 1.0f);
    _200 = (-_200) + 1.0f;
    _200 = log2(_200);
    _200 *= _RimPower;
    _200 = exp2(_200);
    _200 *= _Rim;
    _101 = ddx_coarse(vs_TEXCOORD0);
    _119 = ddy_coarse(vs_TEXCOORD0);
    _101 = abs(_101) + abs(_119);
    _101 = max(_101, 9.9999997473787516355514526367188e-06f.xxx);
    _101 = vs_TEXCOORD0 / _101;
    _108.x = min(_101.z, _101.y);
    _101.x = min(_108.x, _101.x);
    _273 = max(_GlowWidth, 0.100000001490116119384765625f);
    _108.x = (-_101.x) / _273;
    _108.x *= 1.44269502162933349609375f;
    _108.x = exp2(_108.x);
    _108.x *= _Glow;
    _273 = (_LineWidth * 0.5f) + 0.5f;
    _101.x = (-_101.x) + _273;
    _101.x = clamp(_101.x, 0.0f, 1.0f);
    _108.x = (_101.x * _Intensity) + _108.x;
    _101.x *= _HotCore;
    _101.x *= _Intensity;
    _101.x *= _Lines;
    _200 = (_108.x * _Lines) + _200;
    float3 _360 = (_9.xyz * _200.xxx) + _101.xxx;
    _9 = float4(_360.x, _360.y, _360.z, _9.w);
    float3 _369 = _9.xyz * _Fade.xxx;
    _9 = float4(_369.x, _369.y, _369.z, _9.w);
    _373 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _373.w);
    _373.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._373 = _373;
    return stage_output;
}
#elif PORT_FS == 1
float4 _Time;
float4 _ColorA;
float4 _ColorB;
float4 _ColorC;
float _Rainbow;
float _Speed;
float _Spread;
float _Shimmer;
float _Lines;
float _LineWidth;
float _Intensity;
float _Glow;
float _GlowWidth;
float _HotCore;
float _Rim;
float _RimPower;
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


static float3 vs_TEXCOORD1;
static float vs_TEXCOORD3;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD0;
static float4 _386;

struct SPIRV_Cross_Output
{
    float4 _386 : SV_Target0;
};

static float4 _9;
static float _41;
static float3 _101;
static float2 _108;
static float3 _119;
static float3 _139;
static float _214;
static float _286;

void frag_inner()
{
    _9.x = vs_TEXCOORD1.y * _Spread;
    _9.x = (_Time.y * _Speed) + _9.x;
    _41 = vs_TEXCOORD3 * _Shimmer;
    _9.x = (_41 * _Lines) + _9.x;
    _41 = frac(_9.x);
    float3 _66 = _9.xxx + float3(0.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
    _9 = float4(_66.x, _9.y, _66.y, _66.z);
    float3 _71 = frac(_9.xzw);
    _9 = float4(_71.x, _9.y, _71.y, _71.z);
    float3 _81 = (_9.xzw * 6.0f.xxx) + (-3.0f).xxx;
    _9 = float4(_81.x, _9.y, _81.y, _81.z);
    float3 _89 = abs(_9.xzw) + (-1.0f).xxx;
    _9 = float4(_89.x, _9.y, _89.y, _89.z);
    float3 _97 = clamp(_9.xzw, 0.0f.xxx, 1.0f.xxx);
    _9 = float4(_97.x, _9.y, _97.y, _97.z);
    _101.x = _41 * 3.0f;
    _108 = (_41.xx * 3.0f.xx) + float2(-1.0f, -2.0f);
    _41 = min(_101.x, 1.0f);
    _119 = (-_ColorA.xyz) + _ColorB.xyz;
    _119 = (_41.xxx * _119) + _ColorA.xyz;
    _139 = (-_119) + _ColorC.xyz;
    _108.x = _108.x;
    _108.x = clamp(_108.x, 0.0f, 1.0f);
    _41 = max(_108.y, 0.0f);
    _101 = (_108.xxx * _139) + _119;
    _119 = (-_101) + _ColorA.xyz;
    _101 = (_41.xxx * _119) + _101;
    float3 _179 = _9.xzw + (-_101);
    _9 = float4(_179.x, _179.y, _179.z, _9.w);
    float3 _190 = (_Rainbow.xxx * _9.xyz) + _101;
    _9 = float4(_190.x, _190.y, _190.z, _9.w);
    _101 = (-vs_TEXCOORD1) + unity_StereoWorldSpaceCameraPos[0];
    _214 = dot(_101, _101);
    _214 = rsqrt(_214);
    _101 = _214.xxx * _101;
    _214 = dot(vs_TEXCOORD2, vs_TEXCOORD2);
    _214 = rsqrt(_214);
    _119 = _214.xxx * vs_TEXCOORD2;
    _214 = dot(_119, _101);
    _214 = min(abs(_214), 1.0f);
    _214 = (-_214) + 1.0f;
    _214 = log2(_214);
    _214 *= _RimPower;
    _214 = exp2(_214);
    _214 *= _Rim;
    _101 = ddx_coarse(vs_TEXCOORD0);
    _119 = ddy_coarse(vs_TEXCOORD0);
    _101 = abs(_101) + abs(_119);
    _101 = max(_101, 9.9999997473787516355514526367188e-06f.xxx);
    _101 = vs_TEXCOORD0 / _101;
    _108.x = min(_101.z, _101.y);
    _101.x = min(_108.x, _101.x);
    _286 = max(_GlowWidth, 0.100000001490116119384765625f);
    _108.x = (-_101.x) / _286;
    _108.x *= 1.44269502162933349609375f;
    _108.x = exp2(_108.x);
    _108.x *= _Glow;
    _286 = (_LineWidth * 0.5f) + 0.5f;
    _101.x = (-_101.x) + _286;
    _101.x = clamp(_101.x, 0.0f, 1.0f);
    _108.x = (_101.x * _Intensity) + _108.x;
    _101.x *= _HotCore;
    _101.x *= _Intensity;
    _101.x *= _Lines;
    _214 = (_108.x * _Lines) + _214;
    float3 _373 = (_9.xyz * _214.xxx) + _101.xxx;
    _9 = float4(_373.x, _373.y, _373.z, _9.w);
    float3 _382 = _9.xyz * _Fade.xxx;
    _9 = float4(_382.x, _382.y, _382.z, _9.w);
    _386 = float4(_9.xyz.x, _9.xyz.y, _9.xyz.z, _386.w);
    _386.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._386 = _386;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
