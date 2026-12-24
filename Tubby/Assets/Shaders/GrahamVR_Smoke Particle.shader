// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Smoke Particle"
{
    Properties
    {
        _MainTex ("Smoke sheet", 2D) = "white" {}
        _LitColor ("Lit colour (top)", Color) = (1, 1, 1, 1)
        _ShadeColor ("Shadow colour (bottom)", Color) = (0.44999998807907104, 0.4699999988079071, 0.5, 1)
        _LitTop ("Fully lit at height (world y)", Float) = 15.5
        _LitBottom ("Fully shaded at height (world y)", Float) = 10
        _Scatter ("Glow looking toward the light", Range(0, 3)) = 1.2000000476837158
        _ScatterPower ("Glow tightness", Range(1, 16)) = 4
        _LightDir ("Light comes from (world)", Vector) = (0, 1, 0, 0)
        _NearFade ("Camera fade distance (m)", Float) = 1.5
        _Occlusion ("How much it hides what's behind", Range(0, 1)) = 0.44999998807907104
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Blend One OneMinusSrcAlpha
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
    float3 io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float3 _WorldSpaceCameraPos;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 _MainTex_ST;
    float4 _LitColor;
    float4 _ShadeColor;
    float _LitTop;
    float _LitBottom;
    float _Scatter;
    float _ScatterPower;
    float _NearFade;
    float4 _LightDir;
};


static float4 gl_Position;
static float4 _11;
static float4 _156;
static float4 _163;
static float2 vs_TEXCOORD0;
static float2 _176;
static float3 vs_TEXCOORD1;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float4 _156 : COLOR;
    float2 _176 : TEXCOORD0;
};

static float4 _9;
static float4 _44;
static float4 _61;
static float _105;
static float _125;
static float _277;
static float3 _282;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _44 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _58 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_58.x, _58.y, _58.z, _9.w);
    _61 = _44.yyyy * transpose(unity_MatrixVP)[1];
    _61 = (transpose(unity_MatrixVP)[0] * _44.xxxx) + _61;
    _61 = (transpose(unity_MatrixVP)[2] * _44.zzzz) + _61;
    gl_Position = (transpose(unity_MatrixVP)[3] * _44.wwww) + _61;
    float3 _101 = (-_9.xyz) + _WorldSpaceCameraPos;
    _9 = float4(_101.x, _9.y, _101.y, _101.z);
    _105 = _9.y + (-_LitBottom);
    _44.x = dot(_9.xzw, _9.xzw);
    _44.x = sqrt(_44.x);
    _125 = ((-_NearFade) * 0.300000011920928955078125f) + _44.x;
    float3 _140 = (-_9.xzw) / _44.xxx;
    _9 = float4(_140.x, _9.y, _140.y, _140.z);
    _44.x = _125 / _NearFade;
    _44.x = clamp(_44.x, 0.0f, 1.0f);
    _44.x *= _156.w;
    _163.w = _44.x;
    _163 = float4(_156.xyz.x, _156.xyz.y, _156.xyz.z, _163.w);
    vs_TEXCOORD0 = (_176 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _44.x = dot(_LightDir.xyz, _LightDir.xyz);
    _44.x = rsqrt(_44.x);
    float3 _204 = _44.xxx * _LightDir.xyz;
    _44 = float4(_204.x, _204.y, _204.z, _44.w);
    _9.x = dot(_9.xzw, _44.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x = log2(_9.x);
    _9.x *= _ScatterPower;
    _9.x = exp2(_9.x);
    float3 _238 = _9.xxx * _LitColor.xyz;
    _9 = float4(_238.x, _9.y, _238.y, _238.z);
    float3 _255 = _9.xzw * float3(float3(_Scatter, _Scatter, _Scatter));
    _9 = float4(_255.x, _9.y, _255.y, _255.z);
    _44.x = (-_LitBottom) + _LitTop;
    _44.x = max(_44.x, 0.00999999977648258209228515625f);
    _105 /= _44.x;
    _105 = clamp(_105, 0.0f, 1.0f);
    _277 = _105 * _105;
    _282.x = ((-_105) * 2.0f) + 3.0f;
    _277 = _282.x * _277;
    _282 = _LitColor.xyz + (-_ShadeColor.xyz);
    _282 = (_277.xxx * _282) + _ShadeColor.xyz;
    _277 = (_277 * 0.60000002384185791015625f) + 0.4000000059604644775390625f;
    float3 _322 = (_9.xzw * _277.xxx) + _282;
    _9 = float4(_322.x, _322.y, _322.z, _9.w);
    vs_TEXCOORD1 = _9.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _156 = stage_input._156;
    _176 = stage_input._176;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _163;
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
    float4x4 unity_ObjectToWorld;
    float4 _MainTex_ST;
    float4 _LitColor;
    float4 _ShadeColor;
    float _LitTop;
    float _LitBottom;
    float _Scatter;
    float _ScatterPower;
    float _NearFade;
    float4 _LightDir;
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
static float4 _189;
static float4 _196;
static float2 vs_TEXCOORD0;
static float2 _209;
static float3 vs_TEXCOORD1;
static uint _361;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float4 _189 : COLOR;
    float2 _209 : TEXCOORD0;
};

static float4 _9;
static float4 _42;
static int _61;
static float4 _67;
static uint _124;
static float _139;
static float _159;
static float _309;
static float3 _314;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _42 = _9 + transpose(unity_ObjectToWorld)[3];
    float3 _57 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_57.x, _57.y, _57.z, _9.w);
    _61 = int(gl_ViewID) << 2;
    _67 = _42.yyyy * transpose(unity_StereoMatrixVP[uint(_61 + 1) / 4u])[uint(_61 + 1) % 4u];
    _67 = (transpose(unity_StereoMatrixVP[uint(_61) / 4u])[uint(_61) % 4u] * _42.xxxx) + _67;
    _67 = (transpose(unity_StereoMatrixVP[uint(_61 + 2) / 4u])[uint(_61 + 2) % 4u] * _42.zzzz) + _67;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_61 + 3) / 4u])[uint(_61 + 3) % 4u] * _42.wwww) + _67;
    _124 = gl_ViewID;
    float3 _135 = (-_9.xyz) + unity_StereoWorldSpaceCameraPos[int(_124)];
    _9 = float4(_135.x, _9.y, _135.y, _135.z);
    _139 = _9.y + (-_LitBottom);
    _42.x = dot(_9.xzw, _9.xzw);
    _42.x = sqrt(_42.x);
    _159 = ((-_NearFade) * 0.300000011920928955078125f) + _42.x;
    float3 _173 = (-_9.xzw) / _42.xxx;
    _9 = float4(_173.x, _9.y, _173.y, _173.z);
    _42.x = _159 / _NearFade;
    _42.x = clamp(_42.x, 0.0f, 1.0f);
    _42.x *= _189.w;
    _196.w = _42.x;
    _196 = float4(_189.xyz.x, _189.xyz.y, _189.xyz.z, _196.w);
    vs_TEXCOORD0 = (_209 * _MainTex_ST.xy) + _MainTex_ST.zw;
    _42.x = dot(_LightDir.xyz, _LightDir.xyz);
    _42.x = rsqrt(_42.x);
    float3 _237 = _42.xxx * _LightDir.xyz;
    _42 = float4(_237.x, _237.y, _237.z, _42.w);
    _9.x = dot(_9.xzw, _42.xyz);
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x = log2(_9.x);
    _9.x *= _ScatterPower;
    _9.x = exp2(_9.x);
    float3 _270 = _9.xxx * _LitColor.xyz;
    _9 = float4(_270.x, _9.y, _270.y, _270.z);
    float3 _287 = _9.xzw * float3(float3(_Scatter, _Scatter, _Scatter));
    _9 = float4(_287.x, _9.y, _287.y, _287.z);
    _42.x = (-_LitBottom) + _LitTop;
    _42.x = max(_42.x, 0.00999999977648258209228515625f);
    _139 /= _42.x;
    _139 = clamp(_139, 0.0f, 1.0f);
    _309 = _139 * _139;
    _314.x = ((-_139) * 2.0f) + 3.0f;
    _309 = _314.x * _309;
    _314 = _LitColor.xyz + (-_ShadeColor.xyz);
    _314 = (_309.xxx * _314) + _ShadeColor.xyz;
    _309 = (_309 * 0.60000002384185791015625f) + 0.4000000059604644775390625f;
    float3 _353 = (_9.xzw * _309.xxx) + _314;
    _9 = float4(_353.x, _353.y, _353.z, _9.w);
    vs_TEXCOORD1 = _9.xyz;
    _361 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _189 = stage_input._189;
    _209 = stage_input._209;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _196;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = _361;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float _Occlusion;

Texture2D<float4> _MainTex;
SamplerState sampler_MainTex;

static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _36;
static float4 _46;

struct SPIRV_Cross_Output
{
    float4 _46 : SV_Target0;
};

static float4 _9;
static float3 _22;
static float _30;
static float _53;

void frag_inner()
{
    _9 = _MainTex.Sample(sampler_MainTex, vs_TEXCOORD0);
    _22 = _9.xyz * vs_TEXCOORD1;
    _30 = _9.w * _36.w;
    _22 *= _36.xyz;
    float3 _50 = _30.xxx * _22;
    _46 = float4(_50.x, _50.y, _50.z, _46.w);
    _53 = _30 * _Occlusion;
    _46.w = _53;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    _36 = stage_input.io_TEXCOORD0;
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
