// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Admin Panel UI"
{
    Properties
    {
        _MainTex ("Font Atlas (SDF)", 2D) = "white" {}
        [NoScaleOffset] _LogoTex ("Logo", 2D) = "white" {}
        _TextWeight ("Text Weight", Range(-0.10000000149011612, 0.15000000596046448)) = 0.019999999552965164
        _TextSoftness ("Text Edge Softness", Range(0.5, 2)) = 1
        _Fade ("Fade", Range(0, 1)) = 1
        _Brightness ("Brightness", Range(0.25, 4)) = 1
        _Lift ("Dark Lift (below 1 brightens dark colours more)", Range(0.30000001192092896, 1.5)) = 1
        _ParticleRect ("Particle Rect (x, y, w, h)", Vector) = (-200, -150, 400, 300)
        _ParticleSpeed ("Particle Speed", Float) = 1
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
        [Enum(Off, 0, On, 1)] _ZWrite ("ZWrite", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent+100" "RenderType" = "Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest [_ZTest]
            ZWrite [_ZWrite]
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
    float4 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float4 io_TEXCOORD1 : TEXCOORD1;
    float4 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4 _Time;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float _Fade;
    float _Brightness;
    float _Lift;
    float4 _ParticleRect;
    float _ParticleSpeed;
};


static float4 gl_Position;
static float4 _11;
static float4 _156;
static float4 _263;
static float4 _268;
static float4 vs_TEXCOORD0;
static float4 vs_TEXCOORD1;
static float4 _311;

struct SPIRV_Cross_Input
{
    float4 _156 : POSITION;
    float4 _263 : COLOR;
    float4 _11 : TEXCOORD0;
    float4 _311 : TEXCOORD1;
};

static float4 _9;
static float _24;
static float3 _43;
static float4 _71;
static bool2 _122;
static float4 _188;
static float3 _276;

void vert_inner()
{
    _9.x = (_11.w * 0.5f) + 0.4000000059604644775390625f;
    _24 = _Time.y * _ParticleSpeed;
    _43 = _11.www * float3(7.309999942779541015625f, 40.0f, 25.0f);
    _9.x = (_24 * _9.x) + _43.y;
    _9.x = sin(_9.x);
    _9.x = (_9.x * 0.014999999664723873138427734375f) + _11.x;
    _71.x = frac(_9.x);
    _9.x = frac(_43.x);
    _9.x = (_9.x * 0.0199999995529651641845703125f) + 0.01200000010430812835693359375f;
    _9.x = (_24 * _9.x) + _11.y;
    _71.y = frac(_9.x);
    float2 _111 = (_ParticleRect.zw * _71.xy) + _ParticleRect.xy;
    _9 = float4(_111.x, _9.y, _111.y, _9.w);
    _9.w = _71.y * 3.1415927410125732421875f;
    _122.x = _11.z >= 1.5f;
    _122.y = 2.5f >= _11.z;
    _43.x = float(_122.x);
    _43.y = float(_122.y);
    _43.x = _43.y * _43.x;
    float2 _159 = (_43.xx * _9.xz) + _156.xy;
    _9 = float4(_159.x, _9.y, _159.y, _9.w);
    _71 = _9.zzzz * transpose(unity_ObjectToWorld)[1];
    _71 = (transpose(unity_ObjectToWorld)[0] * _9.xxxx) + _71;
    _71 = (transpose(unity_ObjectToWorld)[2] * _156.zzzz) + _71;
    _71 += transpose(unity_ObjectToWorld)[3];
    _188 = _71.yyyy * transpose(unity_MatrixVP)[1];
    _188 = (transpose(unity_MatrixVP)[0] * _71.xxxx) + _188;
    _188 = (transpose(unity_MatrixVP)[2] * _71.zzzz) + _188;
    gl_Position = (transpose(unity_MatrixVP)[3] * _71.wwww) + _188;
    _9.x = _11.w + 0.89999997615814208984375f;
    _9.x = (_24 * _9.x) + _43.z;
    float2 _236 = sin(_9.xw);
    _9 = float4(_236.x, _9.y, _9.z, _236.y);
    _9.x = (_9.x * 0.3499999940395355224609375f) + 0.64999997615814208984375f;
    _9.x = (_9.w * _9.x) + (-1.0f);
    _9.x = (_43.x * _9.x) + 1.0f;
    _9.x *= _263.w;
    _268.w = _9.x * _Fade;
    _276 = max(_263.xyz, 9.9999997473787516355514526367188e-05f.xxx);
    _276 = log2(_276);
    _276 *= _Lift.xxx;
    _276 = exp2(_276);
    float3 _305 = _276 * float3(float3(_Brightness, _Brightness, _Brightness));
    _268 = float4(_305.x, _305.y, _305.z, _268.w);
    vs_TEXCOORD0 = _11;
    vs_TEXCOORD1 = _311;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _156 = stage_input._156;
    _263 = stage_input._263;
    _311 = stage_input._311;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _268;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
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
    float4 _Time;
    float4x4 unity_ObjectToWorld;
    float _Fade;
    float _Brightness;
    float _Lift;
    float4 _ParticleRect;
    float _ParticleSpeed;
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
static float4 _155;
static float4 _290;
static float4 _295;
static float4 vs_TEXCOORD0;
static float4 vs_TEXCOORD1;
static float4 _337;
static uint _340;

struct SPIRV_Cross_Input
{
    float4 _155 : POSITION;
    float4 _290 : COLOR;
    float4 _11 : TEXCOORD0;
    float4 _337 : TEXCOORD1;
};

static float4 _9;
static float _24;
static float3 _42;
static float4 _70;
static bool2 _121;
static int _188;
static float4 _194;
static float3 _303;

void vert_inner()
{
    _9.x = (_11.w * 0.5f) + 0.4000000059604644775390625f;
    _24 = _Time.y * _ParticleSpeed;
    _42 = _11.www * float3(7.309999942779541015625f, 40.0f, 25.0f);
    _9.x = (_24 * _9.x) + _42.y;
    _9.x = sin(_9.x);
    _9.x = (_9.x * 0.014999999664723873138427734375f) + _11.x;
    _70.x = frac(_9.x);
    _9.x = frac(_42.x);
    _9.x = (_9.x * 0.0199999995529651641845703125f) + 0.01200000010430812835693359375f;
    _9.x = (_24 * _9.x) + _11.y;
    _70.y = frac(_9.x);
    float2 _110 = (_ParticleRect.zw * _70.xy) + _ParticleRect.xy;
    _9 = float4(_110.x, _9.y, _110.y, _9.w);
    _9.w = _70.y * 3.1415927410125732421875f;
    _121.x = _11.z >= 1.5f;
    _121.y = 2.5f >= _11.z;
    _42.x = float(_121.x);
    _42.y = float(_121.y);
    _42.x = _42.y * _42.x;
    float2 _158 = (_42.xx * _9.xz) + _155.xy;
    _9 = float4(_158.x, _9.y, _158.y, _9.w);
    _70 = _9.zzzz * transpose(unity_ObjectToWorld)[1];
    _70 = (transpose(unity_ObjectToWorld)[0] * _9.xxxx) + _70;
    _70 = (transpose(unity_ObjectToWorld)[2] * _155.zzzz) + _70;
    _70 += transpose(unity_ObjectToWorld)[3];
    _188 = int(gl_ViewID) << 2;
    _194 = _70.yyyy * transpose(unity_StereoMatrixVP[uint(_188 + 1) / 4u])[uint(_188 + 1) % 4u];
    _194 = (transpose(unity_StereoMatrixVP[uint(_188) / 4u])[uint(_188) % 4u] * _70.xxxx) + _194;
    _194 = (transpose(unity_StereoMatrixVP[uint(_188 + 2) / 4u])[uint(_188 + 2) % 4u] * _70.zzzz) + _194;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_188 + 3) / 4u])[uint(_188 + 3) % 4u] * _70.wwww) + _194;
    _9.x = _11.w + 0.89999997615814208984375f;
    _9.x = (_24 * _9.x) + _42.z;
    float2 _263 = sin(_9.xw);
    _9 = float4(_263.x, _9.y, _9.z, _263.y);
    _9.x = (_9.x * 0.3499999940395355224609375f) + 0.64999997615814208984375f;
    _9.x = (_9.w * _9.x) + (-1.0f);
    _9.x = (_42.x * _9.x) + 1.0f;
    _9.x *= _290.w;
    _295.w = _9.x * _Fade;
    _303 = max(_290.xyz, 9.9999997473787516355514526367188e-05f.xxx);
    _303 = log2(_303);
    _303 *= _Lift.xxx;
    _303 = exp2(_303);
    float3 _331 = _303 * float3(float3(_Brightness, _Brightness, _Brightness));
    _295 = float4(_331.x, _331.y, _331.z, _295.w);
    vs_TEXCOORD0 = _11;
    vs_TEXCOORD1 = _337;
    _340 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _155 = stage_input._155;
    _290 = stage_input._290;
    _337 = stage_input._337;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _295;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = _340;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float _TextWeight;
float _TextSoftness;

Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;
Texture2D<float4> _LogoTex;
SamplerState sampler_LogoTex;

static float4 vs_TEXCOORD0;
static float4 vs_TEXCOORD1;
static float4 _520;
static float4 _540;

struct SPIRV_Cross_Output
{
    float4 _540 : SV_Target0;
};

static float4 _9;
static float2 _31;
static float2 _51;
static bool4 _147;
static float4 _157;
static float _187;
static bool4 _263;
static float4 _269;
static float _322;
static float _343;
static float4 _515;

void frag_inner()
{
    float2 _20 = abs(vs_TEXCOORD0.xy) + (-vs_TEXCOORD1.xy);
    _9 = float4(_20.x, _20.y, _9.z, _9.w);
    float2 _27 = _9.xy + vs_TEXCOORD0.ww;
    _9 = float4(_27.x, _27.y, _9.z, _9.w);
    _31 = max(_9.xy, 0.0f.xx);
    _9.x = max(_9.y, _9.x);
    _9.x = min(_9.x, 0.0f);
    _51.x = dot(_31, _31);
    _51.x = sqrt(_51.x);
    _9.x += _51.x;
    _9.x += (-vs_TEXCOORD0.w);
    _51.x = ddx_coarse(_9.x);
    _31.x = ddy_coarse(_9.x);
    _51.x = abs(_31.x) + abs(_51.x);
    _51.x = max(_51.x, 9.9999997473787516355514526367188e-05f);
    _31.x = _9.x + vs_TEXCOORD1.z;
    _31.x /= _51.x;
    _51.x = _9.x / _51.x;
    _51.x = (-_51.x) + 0.5f;
    _51.x = clamp(_51.x, 0.0f, 1.0f);
    _31.x += 0.5f;
    _31.x = clamp(_31.x, 0.0f, 1.0f);
    _31.x = (_51.x * _31.x) + (-_51.x);
    bool2 _154 = bool4(vs_TEXCOORD1.zwzz.x >= float4(0.001000000047497451305389404296875f, 0.001000000047497451305389404296875f, 0.0f, 0.0f).x, vs_TEXCOORD1.zwzz.y >= float4(0.001000000047497451305389404296875f, 0.001000000047497451305389404296875f, 0.0f, 0.0f).y, vs_TEXCOORD1.zwzz.z >= float4(0.001000000047497451305389404296875f, 0.001000000047497451305389404296875f, 0.0f, 0.0f).z, vs_TEXCOORD1.zwzz.w >= float4(0.001000000047497451305389404296875f, 0.001000000047497451305389404296875f, 0.0f, 0.0f).w).xy;
    _147 = bool4(_154.x, _154.y, _147.z, _147.w);
    _157.x = float(_147.x);
    _157.y = float(_147.y);
    _51.x = (_157.x * _31.x) + _51.x;
    _9.z = max(vs_TEXCOORD1.w, 9.9999997473787516355514526367188e-05f);
    float2 _184 = _9.zz + _9.xz;
    _9 = float4(_184.x, _9.y, _9.z, _184.y);
    _187 = 1.0f / _9.w;
    _9.x = _187 * _9.x;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _187 = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x = ((-_187) * _9.x) + 1.0f;
    _9.x = (-_51.x) + _9.x;
    _9.x = (_157.y * _9.x) + _51.x;
    _9.x += (-1.0f);
    bool3 _248 = bool4(float4(1.5f, 0.0f, 3.5f, 4.5f).x >= vs_TEXCOORD0.zzzz.x, float4(1.5f, 0.0f, 3.5f, 4.5f).y >= vs_TEXCOORD0.zzzz.y, float4(1.5f, 0.0f, 3.5f, 4.5f).z >= vs_TEXCOORD0.zzzz.z, float4(1.5f, 0.0f, 3.5f, 4.5f).w >= vs_TEXCOORD0.zzzz.w).xzw;
    _147 = bool4(_248.x, _147.y, _248.y, _248.z);
    _157.x = float(_147.x);
    _157.z = float(_147.z);
    _157.w = float(_147.w);
    _263 = bool4(vs_TEXCOORD0.zzzz.x >= float4(0.5f, 4.5f, 2.5f, 3.5f).x, vs_TEXCOORD0.zzzz.y >= float4(0.5f, 4.5f, 2.5f, 3.5f).y, vs_TEXCOORD0.zzzz.z >= float4(0.5f, 4.5f, 2.5f, 3.5f).z, vs_TEXCOORD0.zzzz.w >= float4(0.5f, 4.5f, 2.5f, 3.5f).w);
    _269.x = float(_263.x);
    _269.y = float(_263.y);
    _269.z = float(_263.z);
    _269.w = float(_263.w);
    _51.x = (_269.z * _157.z) + _269.y;
    float2 _299 = _157.xw * _269.xw;
    _157 = float4(_299.x, _157.y, _299.y, _157.w);
    _9.x = (_51.x * _9.x) + 1.0f;
    _51.x = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0.xy).w;
    _187 = ddx_coarse(_51.x);
    _322 = ddy_coarse(_51.x);
    _187 = abs(_187) + abs(_322);
    _187 *= _TextSoftness;
    _187 = max(_187, 9.9999997473787516355514526367188e-05f);
    _343 = (-_TextWeight) + 0.5f;
    _322 = _343 + (-vs_TEXCOORD0.w);
    _269.x = _187 + _322;
    _187 = (-_187) + _322;
    _322 = (-_187) + _269.x;
    _51.x = (-_187) + _51.x;
    _187 = 1.0f / _322;
    _51.x = _187 * _51.x;
    _51.x = clamp(_51.x, 0.0f, 1.0f);
    _187 = (_51.x * (-2.0f)) + 3.0f;
    _51.x *= _51.x;
    _51.x = (_187 * _51.x) + (-1.0f);
    _51.x = (_157.x * _51.x) + 1.0f;
    _9.x *= _51.x;
    _51.x = min(vs_TEXCOORD0.w, vs_TEXCOORD0.y);
    _51.x = min(_51.x, vs_TEXCOORD0.x);
    _187 = ddx_coarse(_51.x);
    _157.x = ddy_coarse(_51.x);
    _187 = abs(_187) + abs(_157.x);
    _187 = max(_187, 9.9999997473787516355514526367188e-05f);
    _187 = _51.x / _187;
    _51.x /= _9.z;
    _51.x = clamp(_51.x, 0.0f, 1.0f);
    _31.x = _187 + 0.5f;
    _31.x = clamp(_31.x, 0.0f, 1.0f);
    _51.x = (-_31.x) + _51.x;
    _51.x = (_157.y * _51.x) + _31.x;
    _51.x += (-1.0f);
    _51.x = (_157.z * _51.x) + 1.0f;
    _9.x = _51.x * _9.x;
    _51 = vs_TEXCOORD1.xy + vs_TEXCOORD1.xy;
    _51 = max(_51, 9.9999997473787516355514526367188e-05f.xx);
    float2 _505 = vs_TEXCOORD0.xy * float2(1.0f, -1.0f);
    _157 = float4(_505.x, _505.y, _157.z, _157.w);
    _51 = _157.xy / _51;
    _51 += 0.5f.xx;
    _515 = _LogoTex.Sample(sampler_LogoTex, _51);
    _157 = (_520 * _515) + (-_520);
    _157 = (_269.yyyy * _157) + _520;
    _157.w = _9.x * _157.w;
    _540 = _157;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    _520 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._540 = _540;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
