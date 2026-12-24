// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Gore Blood Drop"
{
    Properties
    {
        _Bright ("Brightness", Range(0.5, 3)) = 1
        _MinLight ("Never darker than", Range(0, 0.5)) = 0.10000000149011612
        _EyeGlint ("Highlight", Range(0, 2)) = 0.699999988079071
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "AlphaTest" "RenderType" = "TransparentCutout" }
        Pass
        {
            Tags { "LIGHTMODE" = "FORWARDBASE" }
            Blend Off
            ColorMask RGBA
            ZTest LEqual
            ZWrite On
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            #pragma multi_compile _ BAKERY_COMPRESSED_VOLUME
            #pragma multi_compile _ FOG_EXP2
            #pragma multi_compile_instancing
            // shipped 0.0: <no keywords>
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME FOG_EXP2
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME FOG_EXP2 INSTANCING_ON
            // shipped 0.0: BAKERY_COMPRESSED_VOLUME INSTANCING_ON
            // shipped 0.0: FOG_EXP2
            // shipped 0.0: FOG_EXP2 INSTANCING_ON
            // shipped 0.0: INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME FOG_EXP2 INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON BAKERY_COMPRESSED_VOLUME INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2
            // shipped 0.0: STEREO_MULTIVIEW_ON FOG_EXP2 INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON
            #if defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 15
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 14
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2)
            #define PORT_VS 13
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME) && defined(INSTANCING_ON)
            #define PORT_VS 11
            #define PORT_FS 1
            #define PORT_IO 1
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 7
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(BAKERY_COMPRESSED_VOLUME) && defined(FOG_EXP2)
            #define PORT_VS 12
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(BAKERY_COMPRESSED_VOLUME) && defined(INSTANCING_ON)
            #define PORT_VS 10
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON) && defined(BAKERY_COMPRESSED_VOLUME)
            #define PORT_VS 9
            #define PORT_FS 1
            #define PORT_IO 1
            #elif defined(FOG_EXP2) && defined(INSTANCING_ON)
            #define PORT_VS 6
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(STEREO_MULTIVIEW_ON) && defined(FOG_EXP2)
            #define PORT_VS 5
            #define PORT_FS 3
            #define PORT_IO 3
            #elif defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON)
            #define PORT_VS 3
            #define PORT_FS 1
            #define PORT_IO 1
            #elif defined(BAKERY_COMPRESSED_VOLUME)
            #define PORT_VS 8
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(FOG_EXP2)
            #define PORT_VS 4
            #define PORT_FS 2
            #define PORT_IO 2
            #elif defined(INSTANCING_ON)
            #define PORT_VS 2
            #define PORT_FS 0
            #define PORT_IO 0
            #elif defined(STEREO_MULTIVIEW_ON)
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
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    nointerpolation uint io_TEXCOORD4 : TEXCOORD4;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    nointerpolation uint io_TEXCOORD4 : TEXCOORD4;
};
#elif PORT_IO == 2
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
};
#elif PORT_IO == 3
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    float3 io_TEXCOORD3 : TEXCOORD3;
    float3 io_TEXCOORD4 : TEXCOORD4;
    nointerpolation uint io_TEXCOORD5 : TEXCOORD5;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float io_TEXCOORD1 : TEXCOORD1;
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
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _90;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _90 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static float4 _51;
static float _110;
static bool _120;
static float4 _152;
static float3 _204;
static float4 _210;
static float3 _225;
static bool _253;
static float3 _271;
static float _317;
static float3 _510;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    _51 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _51 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _51;
    _51 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _51;
    gl_Position = (transpose(unity_MatrixVP)[3] * _45.wwww) + _51;
    vs_TEXCOORD0 = (_90 * 2.0f.xx) + (-1.0f).xx;
    float3 _106 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_106.x, _106.y, _106.z, _9.w);
    _110 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _120 = 1.0000000116860974230803549289703e-07f < _110;
    if (_120)
    {
        float3 _133 = _9.xyz + (-_GlobalVolumeMin);
        _45 = float4(_133.x, _133.y, _133.z, _45.w);
        float3 _140 = _45.xyz * _GlobalVolumeInvSize;
        _45 = float4(_140.x, _140.y, _140.z, _45.w);
        _51 = _Volume0.SampleLevel(sampler_Volume0, _45.xyz, 0.0f);
        _152 = _Volume1.SampleLevel(sampler_Volume1, _45.xyz, 0.0f).yxwz;
        _45 = _Volume2.SampleLevel(sampler_Volume2, _45.xyz, 0.0f).xzwy;
    }
    else
    {
        _51.y = unity_SHAg.w;
        _51.z = unity_SHAb.w;
        _51 = float4(unity_SHAr.wz.x, _51.y, _51.z, unity_SHAr.wz.y);
        _152 = float4(unity_SHAg.xz.x, _152.y, unity_SHAg.xz.y, _152.w);
        _152.y = unity_SHAr.x;
        _152.w = unity_SHAb.x;
        _45 = float4(_45.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _45.w);
        _45.x = unity_SHAr.y;
        _45.w = unity_SHAg.y;
    }
    _204 = max(_51.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _214 = _152.yxw / _204;
    _210 = float4(_214.x, _214.y, _214.z, _210.w);
    _210.x = dot(_210.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _225 = _45.xwy / _204;
    _210.y = dot(_225, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _51.x = _152.z;
    _51.y = _45.z;
    _225 = _51.wxy / _204;
    _210.z = dot(_225, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _110 = dot(_210.xyz, _210.xyz);
    _110 = sqrt(_110);
    _253 = 9.9999997473787516355514526367188e-05f < _110;
    _225 = _210.xyz / _110.xxx;
    float3 _264;
    if (_253)
    {
        _264 = _225;
    }
    else
    {
        _264 = float3(0.0f, 1.0f, 0.0f);
    }
    _225 = _264;
    _271 = _45.xwy * _210.yyy;
    float3 _283 = (_210.xxx * _152.yxw) + _271;
    _210 = float4(_283.x, _283.y, _210.z, _283.z);
    float3 _293 = (_210.zzz * _51.wxy) + _210.xyw;
    _210 = float4(_293.x, _293.y, _293.z, _210.w);
    float3 _302 = (_210.xyz * 0.5f.xxx) + _204;
    _210 = float4(_302.x, _302.y, _302.z, _210.w);
    float3 _308 = max(_210.xyz, 0.0f.xxx);
    _210 = float4(_308.x, _308.y, _308.z, _210.w);
    _110 = dot(_210.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _110 += 0.0500000007450580596923828125f;
    _317 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _328 = _317.xxx * _WorldSpaceLightPos0.xyz;
    _210 = float4(_328.x, _328.y, _328.z, _210.w);
    float3 _337 = (_225 * _110.xxx) + _210.xyz;
    _210 = float4(_337.x, _337.y, _337.z, _210.w);
    float3 _344 = _210.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _210 = float4(_344.x, _344.y, _344.z, _210.w);
    _110 = dot(_210.xyz, _210.xyz);
    _110 = rsqrt(_110);
    float3 _358 = _110.xxx * _210.xyz;
    _210 = float4(_358.x, _358.y, _358.z, _210.w);
    _51.x = _152.y;
    _51.y = _45.x;
    float3 _369 = _51.xyw * 0.5f.xxx;
    _51 = float4(_369.x, _369.y, _369.z, _51.w);
    _152.y = _45.w;
    float3 _377 = _152.xyz * 0.5f.xxx;
    _152 = float4(_377.x, _377.y, _377.z, _152.w);
    _45.x = _152.w;
    float3 _385 = _45.xzy * 0.5f.xxx;
    _45 = float4(_385.x, _385.y, _385.z, _45.w);
    _110 = dot(_51.xyz, _51.xyz);
    _225.x = sqrt(_110);
    _110 = dot(_152.xyz, _152.xyz);
    _225.y = sqrt(_110);
    _110 = dot(_45.xyz, _45.xyz);
    _225.z = sqrt(_110);
    float3 _413 = max(_225, 9.9999997473787516355514526367188e-06f.xxx);
    _51 = float4(_413.x, _51.y, _413.y, _413.z);
    _45.x = _51.y;
    _45.y = _152.y;
    float3 _426 = _45.xyz / _51.xzw;
    _45 = float4(_426.x, _426.y, _426.z, _45.w);
    float3 _432 = (_45.xyz * 0.5f.xxx) + 0.5f.xxx;
    _45 = float4(_432.x, _432.y, _432.z, _45.w);
    float3 _439 = clamp(_45.xyz, 0.0f.xxx, 1.0f.xxx);
    _45 = float4(_439.x, _439.y, _439.z, _45.w);
    float3 _444 = _225 / _204;
    _51 = float4(_444.x, _444.y, _444.z, _51.w);
    float3 _449 = min(_51.xyz, 1.0f.xxx);
    _51 = float4(_449.x, _449.y, _449.z, _51.w);
    float3 _456 = (_51.xyz * 2.0f.xxx) + 1.0f.xxx;
    _152 = float4(_456.x, _456.y, _456.z, _152.w);
    _225 = (-_51.xyz) + 1.0f.xxx;
    _271 = _51.xyz + 1.0f.xxx;
    _225 /= _271;
    _271 = (-_225) + 1.0f.xxx;
    float3 _475 = (_51.xyz * 2.0f.xxx) + 2.0f.xxx;
    _51 = float4(_475.x, _475.y, _475.z, _51.w);
    float3 _481 = _51.xyz * _271;
    _51 = float4(_481.x, _481.y, _481.z, _51.w);
    float3 _486 = log2(_45.xyz);
    _45 = float4(_486.x, _486.y, _486.z, _45.w);
    float3 _493 = _45.xyz * _152.xyz;
    _45 = float4(_493.x, _493.y, _493.z, _45.w);
    float3 _498 = exp2(_45.xyz);
    _45 = float4(_498.x, _498.y, _498.z, _45.w);
    float3 _507 = (_51.xyz * _45.xyz) + _225;
    _45 = float4(_507.x, _507.y, _507.z, _45.w);
    _510 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _522 = (_204 * _45.xyz) + _510;
    _45 = float4(_522.x, _522.y, _522.z, _45.w);
    float3 _531 = _45.xyz * _Bright.xxx;
    _45 = float4(_531.x, _531.y, _531.z, _45.w);
    float3 _548 = max(_45.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _45 = float4(_548.x, _548.y, _548.z, _45.w);
    float3 _553 = min(_45.xyz, 2.0f.xxx);
    _45 = float4(_553.x, _553.y, _553.z, _45.w);
    vs_TEXCOORD1 = _45.xyz;
    vs_TEXCOORD2 = _9.xyz;
    vs_TEXCOORD3 = _210.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _90 = stage_input._90;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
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
    float4x4 unity_ObjectToWorld;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _21;
static float2 vs_TEXCOORD0;
static float2 _117;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static uint _589;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float2 _117 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _51;
static float4 _57;
static float3 _126;
static float _137;
static bool _147;
static float3 _227;
static float4 _233;
static float3 _248;
static bool _276;
static float3 _294;
static float _340;
static float3 _533;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _51 = _19 + transpose(unity_ObjectToWorld)[3];
    _57 = _51.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _57 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _51.xxxx) + _57;
    _57 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _51.zzzz) + _57;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _51.wwww) + _57;
    vs_TEXCOORD0 = (_117 * 2.0f.xx) + (-1.0f).xx;
    _126 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _137 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _147 = 1.0000000116860974230803549289703e-07f < _137;
    if (_147)
    {
        float3 _159 = _126 + (-_GlobalVolumeMin);
        _19 = float4(_159.x, _159.y, _159.z, _19.w);
        float3 _166 = _19.xyz * _GlobalVolumeInvSize;
        _19 = float4(_166.x, _166.y, _166.z, _19.w);
        _51 = _Volume0.SampleLevel(sampler_Volume0, _19.xyz, 0.0f);
        _57 = _Volume1.SampleLevel(sampler_Volume1, _19.xyz, 0.0f).yxwz;
        _19 = _Volume2.SampleLevel(sampler_Volume2, _19.xyz, 0.0f).xzwy;
    }
    else
    {
        _51.y = unity_SHAg.w;
        _51.z = unity_SHAb.w;
        _51 = float4(unity_SHAr.wz.x, _51.y, _51.z, unity_SHAr.wz.y);
        _57 = float4(unity_SHAg.xz.x, _57.y, unity_SHAg.xz.y, _57.w);
        _57.y = unity_SHAr.x;
        _57.w = unity_SHAb.x;
        _19 = float4(_19.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _19.w);
        _19.x = unity_SHAr.y;
        _19.w = unity_SHAg.y;
    }
    _227 = max(_51.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _237 = _57.yxw / _227;
    _233 = float4(_237.x, _237.y, _237.z, _233.w);
    _233.x = dot(_233.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _248 = _19.xwy / _227;
    _233.y = dot(_248, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _51.x = _57.z;
    _51.y = _19.z;
    _248 = _51.wxy / _227;
    _233.z = dot(_248, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _137 = dot(_233.xyz, _233.xyz);
    _137 = sqrt(_137);
    _276 = 9.9999997473787516355514526367188e-05f < _137;
    _248 = _233.xyz / _137.xxx;
    float3 _287;
    if (_276)
    {
        _287 = _248;
    }
    else
    {
        _287 = float3(0.0f, 1.0f, 0.0f);
    }
    _248 = _287;
    _294 = _19.xwy * _233.yyy;
    float3 _306 = (_233.xxx * _57.yxw) + _294;
    _233 = float4(_306.x, _306.y, _233.z, _306.z);
    float3 _316 = (_233.zzz * _51.wxy) + _233.xyw;
    _233 = float4(_316.x, _316.y, _316.z, _233.w);
    float3 _325 = (_233.xyz * 0.5f.xxx) + _227;
    _233 = float4(_325.x, _325.y, _325.z, _233.w);
    float3 _331 = max(_233.xyz, 0.0f.xxx);
    _233 = float4(_331.x, _331.y, _331.z, _233.w);
    _137 = dot(_233.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _137 += 0.0500000007450580596923828125f;
    _340 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _351 = _340.xxx * _WorldSpaceLightPos0.xyz;
    _233 = float4(_351.x, _351.y, _351.z, _233.w);
    float3 _360 = (_248 * _137.xxx) + _233.xyz;
    _233 = float4(_360.x, _360.y, _360.z, _233.w);
    float3 _367 = _233.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _233 = float4(_367.x, _367.y, _367.z, _233.w);
    _137 = dot(_233.xyz, _233.xyz);
    _137 = rsqrt(_137);
    float3 _381 = _137.xxx * _233.xyz;
    _233 = float4(_381.x, _381.y, _381.z, _233.w);
    _51.x = _57.y;
    _51.y = _19.x;
    float3 _392 = _51.xyw * 0.5f.xxx;
    _51 = float4(_392.x, _392.y, _392.z, _51.w);
    _57.y = _19.w;
    float3 _400 = _57.xyz * 0.5f.xxx;
    _57 = float4(_400.x, _400.y, _400.z, _57.w);
    _19.x = _57.w;
    float3 _408 = _19.xzy * 0.5f.xxx;
    _19 = float4(_408.x, _408.y, _408.z, _19.w);
    _137 = dot(_51.xyz, _51.xyz);
    _248.x = sqrt(_137);
    _137 = dot(_57.xyz, _57.xyz);
    _248.y = sqrt(_137);
    _137 = dot(_19.xyz, _19.xyz);
    _248.z = sqrt(_137);
    float3 _436 = max(_248, 9.9999997473787516355514526367188e-06f.xxx);
    _51 = float4(_436.x, _51.y, _436.y, _436.z);
    _19.x = _51.y;
    _19.y = _57.y;
    float3 _449 = _19.xyz / _51.xzw;
    _19 = float4(_449.x, _449.y, _449.z, _19.w);
    float3 _455 = (_19.xyz * 0.5f.xxx) + 0.5f.xxx;
    _19 = float4(_455.x, _455.y, _455.z, _19.w);
    float3 _462 = clamp(_19.xyz, 0.0f.xxx, 1.0f.xxx);
    _19 = float4(_462.x, _462.y, _462.z, _19.w);
    float3 _467 = _248 / _227;
    _51 = float4(_467.x, _467.y, _467.z, _51.w);
    float3 _472 = min(_51.xyz, 1.0f.xxx);
    _51 = float4(_472.x, _472.y, _472.z, _51.w);
    float3 _479 = (_51.xyz * 2.0f.xxx) + 1.0f.xxx;
    _57 = float4(_479.x, _479.y, _479.z, _57.w);
    _248 = (-_51.xyz) + 1.0f.xxx;
    _294 = _51.xyz + 1.0f.xxx;
    _248 /= _294;
    _294 = (-_248) + 1.0f.xxx;
    float3 _498 = (_51.xyz * 2.0f.xxx) + 2.0f.xxx;
    _51 = float4(_498.x, _498.y, _498.z, _51.w);
    float3 _504 = _51.xyz * _294;
    _51 = float4(_504.x, _504.y, _504.z, _51.w);
    float3 _509 = log2(_19.xyz);
    _19 = float4(_509.x, _509.y, _509.z, _19.w);
    float3 _516 = _19.xyz * _57.xyz;
    _19 = float4(_516.x, _516.y, _516.z, _19.w);
    float3 _521 = exp2(_19.xyz);
    _19 = float4(_521.x, _521.y, _521.z, _19.w);
    float3 _530 = (_51.xyz * _19.xyz) + _248;
    _19 = float4(_530.x, _530.y, _530.z, _19.w);
    _533 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _545 = (_227 * _19.xyz) + _533;
    _19 = float4(_545.x, _545.y, _545.z, _19.w);
    float3 _554 = _19.xyz * _Bright.xxx;
    _19 = float4(_554.x, _554.y, _554.z, _19.w);
    float3 _571 = max(_19.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _19 = float4(_571.x, _571.y, _571.z, _19.w);
    float3 _576 = min(_19.xyz, 2.0f.xxx);
    _19 = float4(_576.x, _576.y, _576.z, _19.w);
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _126;
    vs_TEXCOORD3 = _233.xyz;
    _589 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _117 = stage_input._117;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = _589;
    return stage_output;
}
#elif PORT_VS == 2
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_MatrixVP;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float2 vs_TEXCOORD0;
static float2 _119;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _119 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _128;
static float _141;
static bool _151;
static float3 _232;
static float4 _238;
static float3 _253;
static bool _281;
static float3 _299;
static float _345;
static float3 _538;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    vs_TEXCOORD0 = (_119 * 2.0f.xx) + (-1.0f).xx;
    _128 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _141 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _151 = 1.0000000116860974230803549289703e-07f < _141;
    if (_151)
    {
        float3 _163 = _128 + (-_GlobalVolumeMin);
        _26 = float4(_163.x, _163.y, _163.z, _26.w);
        float3 _170 = _26.xyz * _GlobalVolumeInvSize;
        _26 = float4(_170.x, _170.y, _170.z, _26.w);
        _68 = _Volume0.SampleLevel(sampler_Volume0, _26.xyz, 0.0f);
        _75 = _Volume1.SampleLevel(sampler_Volume1, _26.xyz, 0.0f).yxwz;
        _26 = _Volume2.SampleLevel(sampler_Volume2, _26.xyz, 0.0f).xzwy;
    }
    else
    {
        _68.y = unity_SHAg.w;
        _68.z = unity_SHAb.w;
        _68 = float4(unity_SHAr.wz.x, _68.y, _68.z, unity_SHAr.wz.y);
        _75 = float4(unity_SHAg.xz.x, _75.y, unity_SHAg.xz.y, _75.w);
        _75.y = unity_SHAr.x;
        _75.w = unity_SHAb.x;
        _26 = float4(_26.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _26.w);
        _26.x = unity_SHAr.y;
        _26.w = unity_SHAg.y;
    }
    _232 = max(_68.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _242 = _75.yxw / _232;
    _238 = float4(_242.x, _242.y, _242.z, _238.w);
    _238.x = dot(_238.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _253 = _26.xwy / _232;
    _238.y = dot(_253, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _68.x = _75.z;
    _68.y = _26.z;
    _253 = _68.wxy / _232;
    _238.z = dot(_253, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _141 = dot(_238.xyz, _238.xyz);
    _141 = sqrt(_141);
    _281 = 9.9999997473787516355514526367188e-05f < _141;
    _253 = _238.xyz / _141.xxx;
    float3 _292;
    if (_281)
    {
        _292 = _253;
    }
    else
    {
        _292 = float3(0.0f, 1.0f, 0.0f);
    }
    _253 = _292;
    _299 = _26.xwy * _238.yyy;
    float3 _311 = (_238.xxx * _75.yxw) + _299;
    _238 = float4(_311.x, _311.y, _238.z, _311.z);
    float3 _321 = (_238.zzz * _68.wxy) + _238.xyw;
    _238 = float4(_321.x, _321.y, _321.z, _238.w);
    float3 _330 = (_238.xyz * 0.5f.xxx) + _232;
    _238 = float4(_330.x, _330.y, _330.z, _238.w);
    float3 _336 = max(_238.xyz, 0.0f.xxx);
    _238 = float4(_336.x, _336.y, _336.z, _238.w);
    _141 = dot(_238.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _141 += 0.0500000007450580596923828125f;
    _345 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _356 = _345.xxx * _WorldSpaceLightPos0.xyz;
    _238 = float4(_356.x, _356.y, _356.z, _238.w);
    float3 _365 = (_253 * _141.xxx) + _238.xyz;
    _238 = float4(_365.x, _365.y, _365.z, _238.w);
    float3 _372 = _238.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _238 = float4(_372.x, _372.y, _372.z, _238.w);
    _141 = dot(_238.xyz, _238.xyz);
    _141 = rsqrt(_141);
    float3 _386 = _141.xxx * _238.xyz;
    _238 = float4(_386.x, _386.y, _386.z, _238.w);
    _68.x = _75.y;
    _68.y = _26.x;
    float3 _397 = _68.xyw * 0.5f.xxx;
    _68 = float4(_397.x, _397.y, _397.z, _68.w);
    _75.y = _26.w;
    float3 _405 = _75.xyz * 0.5f.xxx;
    _75 = float4(_405.x, _405.y, _405.z, _75.w);
    _26.x = _75.w;
    float3 _413 = _26.xzy * 0.5f.xxx;
    _26 = float4(_413.x, _413.y, _413.z, _26.w);
    _141 = dot(_68.xyz, _68.xyz);
    _253.x = sqrt(_141);
    _141 = dot(_75.xyz, _75.xyz);
    _253.y = sqrt(_141);
    _141 = dot(_26.xyz, _26.xyz);
    _253.z = sqrt(_141);
    float3 _441 = max(_253, 9.9999997473787516355514526367188e-06f.xxx);
    _68 = float4(_441.x, _68.y, _441.y, _441.z);
    _26.x = _68.y;
    _26.y = _75.y;
    float3 _454 = _26.xyz / _68.xzw;
    _26 = float4(_454.x, _454.y, _454.z, _26.w);
    float3 _460 = (_26.xyz * 0.5f.xxx) + 0.5f.xxx;
    _26 = float4(_460.x, _460.y, _460.z, _26.w);
    float3 _467 = clamp(_26.xyz, 0.0f.xxx, 1.0f.xxx);
    _26 = float4(_467.x, _467.y, _467.z, _26.w);
    float3 _472 = _253 / _232;
    _68 = float4(_472.x, _472.y, _472.z, _68.w);
    float3 _477 = min(_68.xyz, 1.0f.xxx);
    _68 = float4(_477.x, _477.y, _477.z, _68.w);
    float3 _484 = (_68.xyz * 2.0f.xxx) + 1.0f.xxx;
    _75 = float4(_484.x, _484.y, _484.z, _75.w);
    _253 = (-_68.xyz) + 1.0f.xxx;
    _299 = _68.xyz + 1.0f.xxx;
    _253 /= _299;
    _299 = (-_253) + 1.0f.xxx;
    float3 _503 = (_68.xyz * 2.0f.xxx) + 2.0f.xxx;
    _68 = float4(_503.x, _503.y, _503.z, _68.w);
    float3 _509 = _68.xyz * _299;
    _68 = float4(_509.x, _509.y, _509.z, _68.w);
    float3 _514 = log2(_26.xyz);
    _26 = float4(_514.x, _514.y, _514.z, _26.w);
    float3 _521 = _26.xyz * _75.xyz;
    _26 = float4(_521.x, _521.y, _521.z, _26.w);
    float3 _526 = exp2(_26.xyz);
    _26 = float4(_526.x, _526.y, _526.z, _26.w);
    float3 _535 = (_68.xyz * _26.xyz) + _253;
    _26 = float4(_535.x, _535.y, _535.z, _26.w);
    _538 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _550 = (_232 * _26.xyz) + _538;
    _26 = float4(_550.x, _550.y, _550.z, _26.w);
    float3 _558 = _26.xyz * _Bright.xxx;
    _26 = float4(_558.x, _558.y, _558.z, _26.w);
    float3 _575 = max(_26.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _26 = float4(_575.x, _575.y, _575.z, _26.w);
    float3 _580 = min(_26.xyz, 2.0f.xxx);
    _26 = float4(_580.x, _580.y, _580.z, _26.w);
    vs_TEXCOORD1 = _26.xyz;
    vs_TEXCOORD2 = _128;
    vs_TEXCOORD3 = _238.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _119 = stage_input._119;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 3
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _43 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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

cbuffer PortVertexGlobals
{
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _36;
static float2 vs_TEXCOORD0;
static float2 _142;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static uint _618;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float2 _142 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _151;
static float _164;
static bool _177;
static float3 _257;
static float4 _263;
static float3 _278;
static bool _306;
static float3 _324;
static float _370;
static float3 _563;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _20 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _34 = _36.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _36.xxxx) + _34;
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _36.zzzz) + _34;
    _74 = _34 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _81 = _74.yyyy * transpose(unity_StereoMatrixVP[uint(_20 + 1) / 4u])[uint(_20 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_20) / 4u])[uint(_20) % 4u] * _74.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_20 + 2) / 4u])[uint(_20 + 2) % 4u] * _74.zzzz) + _81;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_20 + 3) / 4u])[uint(_20 + 3) % 4u] * _74.wwww) + _81;
    vs_TEXCOORD0 = (_142 * 2.0f.xx) + (-1.0f).xx;
    _151 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _36.www) + _34.xyz;
    _164 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _177 = 1.0000000116860974230803549289703e-07f < _164;
    if (_177)
    {
        float3 _189 = _151 + (-_GlobalVolumeMin);
        _34 = float4(_189.x, _189.y, _189.z, _34.w);
        float3 _196 = _34.xyz * _GlobalVolumeInvSize;
        _34 = float4(_196.x, _196.y, _196.z, _34.w);
        _74 = _Volume0.SampleLevel(sampler_Volume0, _34.xyz, 0.0f);
        _81 = _Volume1.SampleLevel(sampler_Volume1, _34.xyz, 0.0f).yxwz;
        _34 = _Volume2.SampleLevel(sampler_Volume2, _34.xyz, 0.0f).xzwy;
    }
    else
    {
        _74.y = unity_SHAg.w;
        _74.z = unity_SHAb.w;
        _74 = float4(unity_SHAr.wz.x, _74.y, _74.z, unity_SHAr.wz.y);
        _81 = float4(unity_SHAg.xz.x, _81.y, unity_SHAg.xz.y, _81.w);
        _81.y = unity_SHAr.x;
        _81.w = unity_SHAb.x;
        _34 = float4(_34.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _34.w);
        _34.x = unity_SHAr.y;
        _34.w = unity_SHAg.y;
    }
    _257 = max(_74.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _267 = _81.yxw / _257;
    _263 = float4(_267.x, _267.y, _267.z, _263.w);
    _263.x = dot(_263.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _278 = _34.xwy / _257;
    _263.y = dot(_278, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _74.x = _81.z;
    _74.y = _34.z;
    _278 = _74.wxy / _257;
    _263.z = dot(_278, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _164 = dot(_263.xyz, _263.xyz);
    _164 = sqrt(_164);
    _306 = 9.9999997473787516355514526367188e-05f < _164;
    _278 = _263.xyz / _164.xxx;
    float3 _317;
    if (_306)
    {
        _317 = _278;
    }
    else
    {
        _317 = float3(0.0f, 1.0f, 0.0f);
    }
    _278 = _317;
    _324 = _34.xwy * _263.yyy;
    float3 _336 = (_263.xxx * _81.yxw) + _324;
    _263 = float4(_336.x, _336.y, _263.z, _336.z);
    float3 _346 = (_263.zzz * _74.wxy) + _263.xyw;
    _263 = float4(_346.x, _346.y, _346.z, _263.w);
    float3 _355 = (_263.xyz * 0.5f.xxx) + _257;
    _263 = float4(_355.x, _355.y, _355.z, _263.w);
    float3 _361 = max(_263.xyz, 0.0f.xxx);
    _263 = float4(_361.x, _361.y, _361.z, _263.w);
    _164 = dot(_263.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _164 += 0.0500000007450580596923828125f;
    _370 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _381 = _370.xxx * _WorldSpaceLightPos0.xyz;
    _263 = float4(_381.x, _381.y, _381.z, _263.w);
    float3 _390 = (_278 * _164.xxx) + _263.xyz;
    _263 = float4(_390.x, _390.y, _390.z, _263.w);
    float3 _397 = _263.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _263 = float4(_397.x, _397.y, _397.z, _263.w);
    _164 = dot(_263.xyz, _263.xyz);
    _164 = rsqrt(_164);
    float3 _411 = _164.xxx * _263.xyz;
    _263 = float4(_411.x, _411.y, _411.z, _263.w);
    _74.x = _81.y;
    _74.y = _34.x;
    float3 _422 = _74.xyw * 0.5f.xxx;
    _74 = float4(_422.x, _422.y, _422.z, _74.w);
    _81.y = _34.w;
    float3 _430 = _81.xyz * 0.5f.xxx;
    _81 = float4(_430.x, _430.y, _430.z, _81.w);
    _34.x = _81.w;
    float3 _438 = _34.xzy * 0.5f.xxx;
    _34 = float4(_438.x, _438.y, _438.z, _34.w);
    _164 = dot(_74.xyz, _74.xyz);
    _278.x = sqrt(_164);
    _164 = dot(_81.xyz, _81.xyz);
    _278.y = sqrt(_164);
    _164 = dot(_34.xyz, _34.xyz);
    _278.z = sqrt(_164);
    float3 _466 = max(_278, 9.9999997473787516355514526367188e-06f.xxx);
    _74 = float4(_466.x, _74.y, _466.y, _466.z);
    _34.x = _74.y;
    _34.y = _81.y;
    float3 _479 = _34.xyz / _74.xzw;
    _34 = float4(_479.x, _479.y, _479.z, _34.w);
    float3 _485 = (_34.xyz * 0.5f.xxx) + 0.5f.xxx;
    _34 = float4(_485.x, _485.y, _485.z, _34.w);
    float3 _492 = clamp(_34.xyz, 0.0f.xxx, 1.0f.xxx);
    _34 = float4(_492.x, _492.y, _492.z, _34.w);
    float3 _497 = _278 / _257;
    _74 = float4(_497.x, _497.y, _497.z, _74.w);
    float3 _502 = min(_74.xyz, 1.0f.xxx);
    _74 = float4(_502.x, _502.y, _502.z, _74.w);
    float3 _509 = (_74.xyz * 2.0f.xxx) + 1.0f.xxx;
    _81 = float4(_509.x, _509.y, _509.z, _81.w);
    _278 = (-_74.xyz) + 1.0f.xxx;
    _324 = _74.xyz + 1.0f.xxx;
    _278 /= _324;
    _324 = (-_278) + 1.0f.xxx;
    float3 _528 = (_74.xyz * 2.0f.xxx) + 2.0f.xxx;
    _74 = float4(_528.x, _528.y, _528.z, _74.w);
    float3 _534 = _74.xyz * _324;
    _74 = float4(_534.x, _534.y, _534.z, _74.w);
    float3 _539 = log2(_34.xyz);
    _34 = float4(_539.x, _539.y, _539.z, _34.w);
    float3 _546 = _34.xyz * _81.xyz;
    _34 = float4(_546.x, _546.y, _546.z, _34.w);
    float3 _551 = exp2(_34.xyz);
    _34 = float4(_551.x, _551.y, _551.z, _34.w);
    float3 _560 = (_74.xyz * _34.xyz) + _278;
    _34 = float4(_560.x, _560.y, _560.z, _34.w);
    _563 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _575 = (_257 * _34.xyz) + _563;
    _34 = float4(_575.x, _575.y, _575.z, _34.w);
    float3 _584 = _34.xyz * _Bright.xxx;
    _34 = float4(_584.x, _584.y, _584.z, _34.w);
    float3 _600 = max(_34.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _34 = float4(_600.x, _600.y, _600.z, _34.w);
    float3 _605 = min(_34.xyz, 2.0f.xxx);
    _34 = float4(_605.x, _605.y, _605.z, _34.w);
    vs_TEXCOORD1 = _34.xyz;
    vs_TEXCOORD2 = _151;
    vs_TEXCOORD3 = _263.xyz;
    _618 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _142 = stage_input._142;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = _618;
    return stage_output;
}
#elif PORT_VS == 4
cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _83;
static float vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _83 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static float4 _51;
static float _103;
static bool _113;
static float4 _136;
static float4 _146;
static float3 _200;
static float4 _206;
static float3 _221;
static bool _249;
static float3 _267;
static float _313;
static float3 _506;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    _51 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _51 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _51;
    _51 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _51;
    _45 = (transpose(unity_MatrixVP)[3] * _45.wwww) + _51;
    vs_TEXCOORD0 = (_83 * 2.0f.xx) + (-1.0f).xx;
    float3 _99 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_99.x, _99.y, _99.z, _9.w);
    _103 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _113 = 1.0000000116860974230803549289703e-07f < _103;
    if (_113)
    {
        float3 _126 = _9.xyz + (-_GlobalVolumeMin);
        _51 = float4(_126.x, _126.y, _126.z, _51.w);
        float3 _133 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_133.x, _133.y, _133.z, _51.w);
        _136 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f);
        _146 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f).yxwz;
        _51 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f).xzwy;
    }
    else
    {
        _136.y = unity_SHAg.w;
        _136.z = unity_SHAb.w;
        _136 = float4(unity_SHAr.wz.x, _136.y, _136.z, unity_SHAr.wz.y);
        _146 = float4(unity_SHAg.xz.x, _146.y, unity_SHAg.xz.y, _146.w);
        _146.y = unity_SHAr.x;
        _146.w = unity_SHAb.x;
        _51 = float4(_51.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _51.w);
        _51.x = unity_SHAr.y;
        _51.w = unity_SHAg.y;
    }
    _200 = max(_136.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _210 = _146.yxw / _200;
    _206 = float4(_210.x, _210.y, _210.z, _206.w);
    _206.x = dot(_206.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _221 = _51.xwy / _200;
    _206.y = dot(_221, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _136.x = _146.z;
    _136.y = _51.z;
    _221 = _136.wxy / _200;
    _206.z = dot(_221, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _103 = dot(_206.xyz, _206.xyz);
    _103 = sqrt(_103);
    _249 = 9.9999997473787516355514526367188e-05f < _103;
    _221 = _206.xyz / _103.xxx;
    float3 _260;
    if (_249)
    {
        _260 = _221;
    }
    else
    {
        _260 = float3(0.0f, 1.0f, 0.0f);
    }
    _221 = _260;
    _267 = _51.xwy * _206.yyy;
    float3 _279 = (_206.xxx * _146.yxw) + _267;
    _206 = float4(_279.x, _279.y, _206.z, _279.z);
    float3 _289 = (_206.zzz * _136.wxy) + _206.xyw;
    _206 = float4(_289.x, _289.y, _289.z, _206.w);
    float3 _298 = (_206.xyz * 0.5f.xxx) + _200;
    _206 = float4(_298.x, _298.y, _298.z, _206.w);
    float3 _304 = max(_206.xyz, 0.0f.xxx);
    _206 = float4(_304.x, _304.y, _304.z, _206.w);
    _103 = dot(_206.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _103 += 0.0500000007450580596923828125f;
    _313 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _324 = _313.xxx * _WorldSpaceLightPos0.xyz;
    _206 = float4(_324.x, _324.y, _324.z, _206.w);
    float3 _333 = (_221 * _103.xxx) + _206.xyz;
    _206 = float4(_333.x, _333.y, _333.z, _206.w);
    float3 _340 = _206.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _206 = float4(_340.x, _340.y, _340.z, _206.w);
    _103 = dot(_206.xyz, _206.xyz);
    _103 = rsqrt(_103);
    float3 _354 = _103.xxx * _206.xyz;
    _206 = float4(_354.x, _354.y, _354.z, _206.w);
    _136.x = _146.y;
    _136.y = _51.x;
    float3 _365 = _136.xyw * 0.5f.xxx;
    _136 = float4(_365.x, _365.y, _365.z, _136.w);
    _146.y = _51.w;
    float3 _373 = _146.xyz * 0.5f.xxx;
    _146 = float4(_373.x, _373.y, _373.z, _146.w);
    _51.x = _146.w;
    float3 _381 = _51.xzy * 0.5f.xxx;
    _51 = float4(_381.x, _381.y, _381.z, _51.w);
    _103 = dot(_136.xyz, _136.xyz);
    _221.x = sqrt(_103);
    _103 = dot(_146.xyz, _146.xyz);
    _221.y = sqrt(_103);
    _103 = dot(_51.xyz, _51.xyz);
    _221.z = sqrt(_103);
    float3 _409 = max(_221, 9.9999997473787516355514526367188e-06f.xxx);
    _136 = float4(_409.x, _136.y, _409.y, _409.z);
    _51.x = _136.y;
    _51.y = _146.y;
    float3 _422 = _51.xyz / _136.xzw;
    _51 = float4(_422.x, _422.y, _422.z, _51.w);
    float3 _428 = (_51.xyz * 0.5f.xxx) + 0.5f.xxx;
    _51 = float4(_428.x, _428.y, _428.z, _51.w);
    float3 _435 = clamp(_51.xyz, 0.0f.xxx, 1.0f.xxx);
    _51 = float4(_435.x, _435.y, _435.z, _51.w);
    float3 _440 = _221 / _200;
    _136 = float4(_440.x, _440.y, _440.z, _136.w);
    float3 _445 = min(_136.xyz, 1.0f.xxx);
    _136 = float4(_445.x, _445.y, _445.z, _136.w);
    float3 _452 = (_136.xyz * 2.0f.xxx) + 1.0f.xxx;
    _146 = float4(_452.x, _452.y, _452.z, _146.w);
    _221 = (-_136.xyz) + 1.0f.xxx;
    _267 = _136.xyz + 1.0f.xxx;
    _221 /= _267;
    _267 = (-_221) + 1.0f.xxx;
    float3 _471 = (_136.xyz * 2.0f.xxx) + 2.0f.xxx;
    _136 = float4(_471.x, _471.y, _471.z, _136.w);
    float3 _477 = _136.xyz * _267;
    _136 = float4(_477.x, _477.y, _477.z, _136.w);
    float3 _482 = log2(_51.xyz);
    _51 = float4(_482.x, _482.y, _482.z, _51.w);
    float3 _489 = _51.xyz * _146.xyz;
    _51 = float4(_489.x, _489.y, _489.z, _51.w);
    float3 _494 = exp2(_51.xyz);
    _51 = float4(_494.x, _494.y, _494.z, _51.w);
    float3 _503 = (_136.xyz * _51.xyz) + _221;
    _51 = float4(_503.x, _503.y, _503.z, _51.w);
    _506 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _518 = (_200 * _51.xyz) + _506;
    _51 = float4(_518.x, _518.y, _518.z, _51.w);
    float3 _527 = _51.xyz * _Bright.xxx;
    _51 = float4(_527.x, _527.y, _527.z, _51.w);
    float3 _544 = max(_51.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _51 = float4(_544.x, _544.y, _544.z, _51.w);
    float3 _549 = min(_51.xyz, 2.0f.xxx);
    _51 = float4(_549.x, _549.y, _549.z, _51.w);
    _103 = _45.z / _ProjectionParams.y;
    _103 = (-_103) + 1.0f;
    _103 *= _ProjectionParams.z;
    _103 = max(_103, 0.0f);
    _103 *= unity_FogParams.x;
    _103 *= (-_103);
    vs_TEXCOORD4 = exp2(_103);
    gl_Position = _45;
    vs_TEXCOORD1 = _51.xyz;
    vs_TEXCOORD2 = _9.xyz;
    vs_TEXCOORD3 = _206.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _83 = stage_input._83;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 5
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4 unity_FogParams;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static float4 _21;
static float2 vs_TEXCOORD0;
static float2 _111;
static float vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static uint _623;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float2 _111 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _51;
static float4 _57;
static float4 _97;
static float _131;
static bool _141;
static float4 _173;
static float3 _226;
static float4 _232;
static float3 _247;
static bool _275;
static float3 _293;
static float _339;
static float3 _532;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _51 = _19 + transpose(unity_ObjectToWorld)[3];
    _57 = _51.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _57 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _51.xxxx) + _57;
    _57 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _51.zzzz) + _57;
    _97 = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _51.wwww) + _57;
    vs_TEXCOORD0 = (_111 * 2.0f.xx) + (-1.0f).xx;
    float3 _127 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _19 = float4(_127.x, _127.y, _127.z, _19.w);
    _131 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _141 = 1.0000000116860974230803549289703e-07f < _131;
    if (_141)
    {
        float3 _154 = _19.xyz + (-_GlobalVolumeMin);
        _51 = float4(_154.x, _154.y, _154.z, _51.w);
        float3 _161 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_161.x, _161.y, _161.z, _51.w);
        _57 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f);
        _173 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f).yxwz;
        _51 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f).xzwy;
    }
    else
    {
        _57.y = unity_SHAg.w;
        _57.z = unity_SHAb.w;
        _57 = float4(unity_SHAr.wz.x, _57.y, _57.z, unity_SHAr.wz.y);
        _173 = float4(unity_SHAg.xz.x, _173.y, unity_SHAg.xz.y, _173.w);
        _173.y = unity_SHAr.x;
        _173.w = unity_SHAb.x;
        _51 = float4(_51.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _51.w);
        _51.x = unity_SHAr.y;
        _51.w = unity_SHAg.y;
    }
    _226 = max(_57.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _236 = _173.yxw / _226;
    _232 = float4(_236.x, _236.y, _236.z, _232.w);
    _232.x = dot(_232.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _247 = _51.xwy / _226;
    _232.y = dot(_247, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _57.x = _173.z;
    _57.y = _51.z;
    _247 = _57.wxy / _226;
    _232.z = dot(_247, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _131 = dot(_232.xyz, _232.xyz);
    _131 = sqrt(_131);
    _275 = 9.9999997473787516355514526367188e-05f < _131;
    _247 = _232.xyz / _131.xxx;
    float3 _286;
    if (_275)
    {
        _286 = _247;
    }
    else
    {
        _286 = float3(0.0f, 1.0f, 0.0f);
    }
    _247 = _286;
    _293 = _51.xwy * _232.yyy;
    float3 _305 = (_232.xxx * _173.yxw) + _293;
    _232 = float4(_305.x, _305.y, _232.z, _305.z);
    float3 _315 = (_232.zzz * _57.wxy) + _232.xyw;
    _232 = float4(_315.x, _315.y, _315.z, _232.w);
    float3 _324 = (_232.xyz * 0.5f.xxx) + _226;
    _232 = float4(_324.x, _324.y, _324.z, _232.w);
    float3 _330 = max(_232.xyz, 0.0f.xxx);
    _232 = float4(_330.x, _330.y, _330.z, _232.w);
    _131 = dot(_232.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _131 += 0.0500000007450580596923828125f;
    _339 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _350 = _339.xxx * _WorldSpaceLightPos0.xyz;
    _232 = float4(_350.x, _350.y, _350.z, _232.w);
    float3 _359 = (_247 * _131.xxx) + _232.xyz;
    _232 = float4(_359.x, _359.y, _359.z, _232.w);
    float3 _366 = _232.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _232 = float4(_366.x, _366.y, _366.z, _232.w);
    _131 = dot(_232.xyz, _232.xyz);
    _131 = rsqrt(_131);
    float3 _380 = _131.xxx * _232.xyz;
    _232 = float4(_380.x, _380.y, _380.z, _232.w);
    _57.x = _173.y;
    _57.y = _51.x;
    float3 _391 = _57.xyw * 0.5f.xxx;
    _57 = float4(_391.x, _391.y, _391.z, _57.w);
    _173.y = _51.w;
    float3 _399 = _173.xyz * 0.5f.xxx;
    _173 = float4(_399.x, _399.y, _399.z, _173.w);
    _51.x = _173.w;
    float3 _407 = _51.xzy * 0.5f.xxx;
    _51 = float4(_407.x, _407.y, _407.z, _51.w);
    _131 = dot(_57.xyz, _57.xyz);
    _247.x = sqrt(_131);
    _131 = dot(_173.xyz, _173.xyz);
    _247.y = sqrt(_131);
    _131 = dot(_51.xyz, _51.xyz);
    _247.z = sqrt(_131);
    float3 _435 = max(_247, 9.9999997473787516355514526367188e-06f.xxx);
    _57 = float4(_435.x, _57.y, _435.y, _435.z);
    _51.x = _57.y;
    _51.y = _173.y;
    float3 _448 = _51.xyz / _57.xzw;
    _51 = float4(_448.x, _448.y, _448.z, _51.w);
    float3 _454 = (_51.xyz * 0.5f.xxx) + 0.5f.xxx;
    _51 = float4(_454.x, _454.y, _454.z, _51.w);
    float3 _461 = clamp(_51.xyz, 0.0f.xxx, 1.0f.xxx);
    _51 = float4(_461.x, _461.y, _461.z, _51.w);
    float3 _466 = _247 / _226;
    _57 = float4(_466.x, _466.y, _466.z, _57.w);
    float3 _471 = min(_57.xyz, 1.0f.xxx);
    _57 = float4(_471.x, _471.y, _471.z, _57.w);
    float3 _478 = (_57.xyz * 2.0f.xxx) + 1.0f.xxx;
    _173 = float4(_478.x, _478.y, _478.z, _173.w);
    _247 = (-_57.xyz) + 1.0f.xxx;
    _293 = _57.xyz + 1.0f.xxx;
    _247 /= _293;
    _293 = (-_247) + 1.0f.xxx;
    float3 _497 = (_57.xyz * 2.0f.xxx) + 2.0f.xxx;
    _57 = float4(_497.x, _497.y, _497.z, _57.w);
    float3 _503 = _57.xyz * _293;
    _57 = float4(_503.x, _503.y, _503.z, _57.w);
    float3 _508 = log2(_51.xyz);
    _51 = float4(_508.x, _508.y, _508.z, _51.w);
    float3 _515 = _51.xyz * _173.xyz;
    _51 = float4(_515.x, _515.y, _515.z, _51.w);
    float3 _520 = exp2(_51.xyz);
    _51 = float4(_520.x, _520.y, _520.z, _51.w);
    float3 _529 = (_57.xyz * _51.xyz) + _247;
    _51 = float4(_529.x, _529.y, _529.z, _51.w);
    _532 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _544 = (_226 * _51.xyz) + _532;
    _51 = float4(_544.x, _544.y, _544.z, _51.w);
    float3 _553 = _51.xyz * _Bright.xxx;
    _51 = float4(_553.x, _553.y, _553.z, _51.w);
    float3 _570 = max(_51.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _51 = float4(_570.x, _570.y, _570.z, _51.w);
    float3 _575 = min(_51.xyz, 2.0f.xxx);
    _51 = float4(_575.x, _575.y, _575.z, _51.w);
    _131 = _97.z / _ProjectionParams.y;
    _131 = (-_131) + 1.0f;
    _131 *= _ProjectionParams.z;
    _131 = max(_131, 0.0f);
    _131 *= unity_FogParams.x;
    _131 *= (-_131);
    vs_TEXCOORD4 = exp2(_131);
    gl_Position = _97;
    vs_TEXCOORD1 = _51.xyz;
    vs_TEXCOORD2 = _19.xyz;
    vs_TEXCOORD3 = _232.xyz;
    _623 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _111 = stage_input._111;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = _623;
    return stage_output;
}
#elif PORT_VS == 6
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float2 vs_TEXCOORD0;
static float2 _112;
static float vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _112 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _121;
static float _134;
static bool _144;
static float4 _174;
static float3 _227;
static float4 _233;
static float3 _248;
static bool _276;
static float3 _294;
static float _340;
static float3 _533;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    _68 = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    vs_TEXCOORD0 = (_112 * 2.0f.xx) + (-1.0f).xx;
    _121 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _134 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _144 = 1.0000000116860974230803549289703e-07f < _134;
    if (_144)
    {
        float3 _155 = _121 + (-_GlobalVolumeMin);
        _26 = float4(_155.x, _155.y, _155.z, _26.w);
        float3 _162 = _26.xyz * _GlobalVolumeInvSize;
        _26 = float4(_162.x, _162.y, _162.z, _26.w);
        _75 = _Volume0.SampleLevel(sampler_Volume0, _26.xyz, 0.0f);
        _174 = _Volume1.SampleLevel(sampler_Volume1, _26.xyz, 0.0f).yxwz;
        _26 = _Volume2.SampleLevel(sampler_Volume2, _26.xyz, 0.0f).xzwy;
    }
    else
    {
        _75.y = unity_SHAg.w;
        _75.z = unity_SHAb.w;
        _75 = float4(unity_SHAr.wz.x, _75.y, _75.z, unity_SHAr.wz.y);
        _174 = float4(unity_SHAg.xz.x, _174.y, unity_SHAg.xz.y, _174.w);
        _174.y = unity_SHAr.x;
        _174.w = unity_SHAb.x;
        _26 = float4(_26.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _26.w);
        _26.x = unity_SHAr.y;
        _26.w = unity_SHAg.y;
    }
    _227 = max(_75.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _237 = _174.yxw / _227;
    _233 = float4(_237.x, _237.y, _237.z, _233.w);
    _233.x = dot(_233.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _248 = _26.xwy / _227;
    _233.y = dot(_248, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _75.x = _174.z;
    _75.y = _26.z;
    _248 = _75.wxy / _227;
    _233.z = dot(_248, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _134 = dot(_233.xyz, _233.xyz);
    _134 = sqrt(_134);
    _276 = 9.9999997473787516355514526367188e-05f < _134;
    _248 = _233.xyz / _134.xxx;
    float3 _287;
    if (_276)
    {
        _287 = _248;
    }
    else
    {
        _287 = float3(0.0f, 1.0f, 0.0f);
    }
    _248 = _287;
    _294 = _26.xwy * _233.yyy;
    float3 _306 = (_233.xxx * _174.yxw) + _294;
    _233 = float4(_306.x, _306.y, _233.z, _306.z);
    float3 _316 = (_233.zzz * _75.wxy) + _233.xyw;
    _233 = float4(_316.x, _316.y, _316.z, _233.w);
    float3 _325 = (_233.xyz * 0.5f.xxx) + _227;
    _233 = float4(_325.x, _325.y, _325.z, _233.w);
    float3 _331 = max(_233.xyz, 0.0f.xxx);
    _233 = float4(_331.x, _331.y, _331.z, _233.w);
    _134 = dot(_233.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _134 += 0.0500000007450580596923828125f;
    _340 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _351 = _340.xxx * _WorldSpaceLightPos0.xyz;
    _233 = float4(_351.x, _351.y, _351.z, _233.w);
    float3 _360 = (_248 * _134.xxx) + _233.xyz;
    _233 = float4(_360.x, _360.y, _360.z, _233.w);
    float3 _367 = _233.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _233 = float4(_367.x, _367.y, _367.z, _233.w);
    _134 = dot(_233.xyz, _233.xyz);
    _134 = rsqrt(_134);
    float3 _381 = _134.xxx * _233.xyz;
    _233 = float4(_381.x, _381.y, _381.z, _233.w);
    _75.x = _174.y;
    _75.y = _26.x;
    float3 _392 = _75.xyw * 0.5f.xxx;
    _75 = float4(_392.x, _392.y, _392.z, _75.w);
    _174.y = _26.w;
    float3 _400 = _174.xyz * 0.5f.xxx;
    _174 = float4(_400.x, _400.y, _400.z, _174.w);
    _26.x = _174.w;
    float3 _408 = _26.xzy * 0.5f.xxx;
    _26 = float4(_408.x, _408.y, _408.z, _26.w);
    _134 = dot(_75.xyz, _75.xyz);
    _248.x = sqrt(_134);
    _134 = dot(_174.xyz, _174.xyz);
    _248.y = sqrt(_134);
    _134 = dot(_26.xyz, _26.xyz);
    _248.z = sqrt(_134);
    float3 _436 = max(_248, 9.9999997473787516355514526367188e-06f.xxx);
    _75 = float4(_436.x, _75.y, _436.y, _436.z);
    _26.x = _75.y;
    _26.y = _174.y;
    float3 _449 = _26.xyz / _75.xzw;
    _26 = float4(_449.x, _449.y, _449.z, _26.w);
    float3 _455 = (_26.xyz * 0.5f.xxx) + 0.5f.xxx;
    _26 = float4(_455.x, _455.y, _455.z, _26.w);
    float3 _462 = clamp(_26.xyz, 0.0f.xxx, 1.0f.xxx);
    _26 = float4(_462.x, _462.y, _462.z, _26.w);
    float3 _467 = _248 / _227;
    _75 = float4(_467.x, _467.y, _467.z, _75.w);
    float3 _472 = min(_75.xyz, 1.0f.xxx);
    _75 = float4(_472.x, _472.y, _472.z, _75.w);
    float3 _479 = (_75.xyz * 2.0f.xxx) + 1.0f.xxx;
    _174 = float4(_479.x, _479.y, _479.z, _174.w);
    _248 = (-_75.xyz) + 1.0f.xxx;
    _294 = _75.xyz + 1.0f.xxx;
    _248 /= _294;
    _294 = (-_248) + 1.0f.xxx;
    float3 _498 = (_75.xyz * 2.0f.xxx) + 2.0f.xxx;
    _75 = float4(_498.x, _498.y, _498.z, _75.w);
    float3 _504 = _75.xyz * _294;
    _75 = float4(_504.x, _504.y, _504.z, _75.w);
    float3 _509 = log2(_26.xyz);
    _26 = float4(_509.x, _509.y, _509.z, _26.w);
    float3 _516 = _26.xyz * _174.xyz;
    _26 = float4(_516.x, _516.y, _516.z, _26.w);
    float3 _521 = exp2(_26.xyz);
    _26 = float4(_521.x, _521.y, _521.z, _26.w);
    float3 _530 = (_75.xyz * _26.xyz) + _248;
    _26 = float4(_530.x, _530.y, _530.z, _26.w);
    _533 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _545 = (_227 * _26.xyz) + _533;
    _26 = float4(_545.x, _545.y, _545.z, _26.w);
    float3 _554 = _26.xyz * _Bright.xxx;
    _26 = float4(_554.x, _554.y, _554.z, _26.w);
    float3 _571 = max(_26.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _26 = float4(_571.x, _571.y, _571.z, _26.w);
    float3 _576 = min(_26.xyz, 2.0f.xxx);
    _26 = float4(_576.x, _576.y, _576.z, _26.w);
    _134 = _68.z / _ProjectionParams.y;
    _134 = (-_134) + 1.0f;
    _134 *= _ProjectionParams.z;
    _134 = max(_134, 0.0f);
    _134 *= unity_FogParams.x;
    _134 *= (-_134);
    vs_TEXCOORD4 = exp2(_134);
    gl_Position = _68;
    vs_TEXCOORD1 = _26.xyz;
    vs_TEXCOORD2 = _121;
    vs_TEXCOORD3 = _233.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _112 = stage_input._112;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 7
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _43 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_FogParams;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _36;
static float2 vs_TEXCOORD0;
static float2 _135;
static float vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static uint _648;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float2 _135 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _144;
static float _157;
static bool _169;
static float4 _200;
static float3 _252;
static float4 _258;
static float3 _273;
static bool _301;
static float3 _319;
static float _365;
static float3 _558;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _20 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _34 = _36.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _36.xxxx) + _34;
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _36.zzzz) + _34;
    _74 = _34 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _81 = _74.yyyy * transpose(unity_StereoMatrixVP[uint(_20 + 1) / 4u])[uint(_20 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_20) / 4u])[uint(_20) % 4u] * _74.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_20 + 2) / 4u])[uint(_20 + 2) % 4u] * _74.zzzz) + _81;
    _74 = (transpose(unity_StereoMatrixVP[uint(_20 + 3) / 4u])[uint(_20 + 3) % 4u] * _74.wwww) + _81;
    vs_TEXCOORD0 = (_135 * 2.0f.xx) + (-1.0f).xx;
    _144 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _36.www) + _34.xyz;
    _157 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _169 = 1.0000000116860974230803549289703e-07f < _157;
    if (_169)
    {
        float3 _181 = _144 + (-_GlobalVolumeMin);
        _34 = float4(_181.x, _181.y, _181.z, _34.w);
        float3 _188 = _34.xyz * _GlobalVolumeInvSize;
        _34 = float4(_188.x, _188.y, _188.z, _34.w);
        _81 = _Volume0.SampleLevel(sampler_Volume0, _34.xyz, 0.0f);
        _200 = _Volume1.SampleLevel(sampler_Volume1, _34.xyz, 0.0f).yxwz;
        _34 = _Volume2.SampleLevel(sampler_Volume2, _34.xyz, 0.0f).xzwy;
    }
    else
    {
        _81.y = unity_SHAg.w;
        _81.z = unity_SHAb.w;
        _81 = float4(unity_SHAr.wz.x, _81.y, _81.z, unity_SHAr.wz.y);
        _200 = float4(unity_SHAg.xz.x, _200.y, unity_SHAg.xz.y, _200.w);
        _200.y = unity_SHAr.x;
        _200.w = unity_SHAb.x;
        _34 = float4(_34.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _34.w);
        _34.x = unity_SHAr.y;
        _34.w = unity_SHAg.y;
    }
    _252 = max(_81.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _262 = _200.yxw / _252;
    _258 = float4(_262.x, _262.y, _262.z, _258.w);
    _258.x = dot(_258.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _273 = _34.xwy / _252;
    _258.y = dot(_273, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _81.x = _200.z;
    _81.y = _34.z;
    _273 = _81.wxy / _252;
    _258.z = dot(_273, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _157 = dot(_258.xyz, _258.xyz);
    _157 = sqrt(_157);
    _301 = 9.9999997473787516355514526367188e-05f < _157;
    _273 = _258.xyz / _157.xxx;
    float3 _312;
    if (_301)
    {
        _312 = _273;
    }
    else
    {
        _312 = float3(0.0f, 1.0f, 0.0f);
    }
    _273 = _312;
    _319 = _34.xwy * _258.yyy;
    float3 _331 = (_258.xxx * _200.yxw) + _319;
    _258 = float4(_331.x, _331.y, _258.z, _331.z);
    float3 _341 = (_258.zzz * _81.wxy) + _258.xyw;
    _258 = float4(_341.x, _341.y, _341.z, _258.w);
    float3 _350 = (_258.xyz * 0.5f.xxx) + _252;
    _258 = float4(_350.x, _350.y, _350.z, _258.w);
    float3 _356 = max(_258.xyz, 0.0f.xxx);
    _258 = float4(_356.x, _356.y, _356.z, _258.w);
    _157 = dot(_258.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _157 += 0.0500000007450580596923828125f;
    _365 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _376 = _365.xxx * _WorldSpaceLightPos0.xyz;
    _258 = float4(_376.x, _376.y, _376.z, _258.w);
    float3 _385 = (_273 * _157.xxx) + _258.xyz;
    _258 = float4(_385.x, _385.y, _385.z, _258.w);
    float3 _392 = _258.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _258 = float4(_392.x, _392.y, _392.z, _258.w);
    _157 = dot(_258.xyz, _258.xyz);
    _157 = rsqrt(_157);
    float3 _406 = _157.xxx * _258.xyz;
    _258 = float4(_406.x, _406.y, _406.z, _258.w);
    _81.x = _200.y;
    _81.y = _34.x;
    float3 _417 = _81.xyw * 0.5f.xxx;
    _81 = float4(_417.x, _417.y, _417.z, _81.w);
    _200.y = _34.w;
    float3 _425 = _200.xyz * 0.5f.xxx;
    _200 = float4(_425.x, _425.y, _425.z, _200.w);
    _34.x = _200.w;
    float3 _433 = _34.xzy * 0.5f.xxx;
    _34 = float4(_433.x, _433.y, _433.z, _34.w);
    _157 = dot(_81.xyz, _81.xyz);
    _273.x = sqrt(_157);
    _157 = dot(_200.xyz, _200.xyz);
    _273.y = sqrt(_157);
    _157 = dot(_34.xyz, _34.xyz);
    _273.z = sqrt(_157);
    float3 _461 = max(_273, 9.9999997473787516355514526367188e-06f.xxx);
    _81 = float4(_461.x, _81.y, _461.y, _461.z);
    _34.x = _81.y;
    _34.y = _200.y;
    float3 _474 = _34.xyz / _81.xzw;
    _34 = float4(_474.x, _474.y, _474.z, _34.w);
    float3 _480 = (_34.xyz * 0.5f.xxx) + 0.5f.xxx;
    _34 = float4(_480.x, _480.y, _480.z, _34.w);
    float3 _487 = clamp(_34.xyz, 0.0f.xxx, 1.0f.xxx);
    _34 = float4(_487.x, _487.y, _487.z, _34.w);
    float3 _492 = _273 / _252;
    _81 = float4(_492.x, _492.y, _492.z, _81.w);
    float3 _497 = min(_81.xyz, 1.0f.xxx);
    _81 = float4(_497.x, _497.y, _497.z, _81.w);
    float3 _504 = (_81.xyz * 2.0f.xxx) + 1.0f.xxx;
    _200 = float4(_504.x, _504.y, _504.z, _200.w);
    _273 = (-_81.xyz) + 1.0f.xxx;
    _319 = _81.xyz + 1.0f.xxx;
    _273 /= _319;
    _319 = (-_273) + 1.0f.xxx;
    float3 _523 = (_81.xyz * 2.0f.xxx) + 2.0f.xxx;
    _81 = float4(_523.x, _523.y, _523.z, _81.w);
    float3 _529 = _81.xyz * _319;
    _81 = float4(_529.x, _529.y, _529.z, _81.w);
    float3 _534 = log2(_34.xyz);
    _34 = float4(_534.x, _534.y, _534.z, _34.w);
    float3 _541 = _34.xyz * _200.xyz;
    _34 = float4(_541.x, _541.y, _541.z, _34.w);
    float3 _546 = exp2(_34.xyz);
    _34 = float4(_546.x, _546.y, _546.z, _34.w);
    float3 _555 = (_81.xyz * _34.xyz) + _273;
    _34 = float4(_555.x, _555.y, _555.z, _34.w);
    _558 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _570 = (_252 * _34.xyz) + _558;
    _34 = float4(_570.x, _570.y, _570.z, _34.w);
    float3 _579 = _34.xyz * _Bright.xxx;
    _34 = float4(_579.x, _579.y, _579.z, _34.w);
    float3 _596 = max(_34.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _34 = float4(_596.x, _596.y, _596.z, _34.w);
    float3 _601 = min(_34.xyz, 2.0f.xxx);
    _34 = float4(_601.x, _601.y, _601.z, _34.w);
    _157 = _74.z / _ProjectionParams.y;
    _157 = (-_157) + 1.0f;
    _157 *= _ProjectionParams.z;
    _157 = max(_157, 0.0f);
    _157 *= unity_FogParams.x;
    _157 *= (-_157);
    vs_TEXCOORD4 = exp2(_157);
    gl_Position = _74;
    vs_TEXCOORD1 = _34.xyz;
    vs_TEXCOORD2 = _144;
    vs_TEXCOORD3 = _258.xyz;
    _648 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _135 = stage_input._135;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = _648;
    return stage_output;
}
#elif PORT_VS == 8
cbuffer PortVertexGlobals
{
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _90;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _90 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static float4 _51;
static float _110;
static bool _120;
static float4 _155;
static float4 _186;
static float4 _295;
static float3 _312;
static bool _342;
static float3 _360;
static float _407;
static float3 _600;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    _51 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _51 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _51;
    _51 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _51;
    gl_Position = (transpose(unity_MatrixVP)[3] * _45.wwww) + _51;
    vs_TEXCOORD0 = (_90 * 2.0f.xx) + (-1.0f).xx;
    float3 _106 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_106.x, _106.y, _106.z, _9.w);
    _110 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _120 = 1.0000000116860974230803549289703e-07f < _110;
    if (_120)
    {
        float3 _133 = _9.xyz + (-_GlobalVolumeMin);
        _45 = float4(_133.x, _133.y, _133.z, _45.w);
        float3 _140 = _45.xyz * _GlobalVolumeInvSize;
        _45 = float4(_140.x, _140.y, _140.z, _45.w);
        float3 _152 = _Volume0.SampleLevel(sampler_Volume0, _45.xyz, 0.0f).xyz;
        _51 = float4(_152.x, _152.y, _152.z, _51.w);
        float3 _161 = _Volume1.SampleLevel(sampler_Volume1, _45.xyz, 0.0f).xyz;
        _155 = float4(_161.x, _161.y, _161.z, _155.w);
        float3 _169 = (_155.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _155 = float4(_169.x, _169.y, _169.z, _155.w);
        float3 _176 = _51.xyz * _155.xyz;
        _155 = float4(_176.x, _176.y, _176.z, _155.w);
        float3 _183 = _155.yxz + _155.yxz;
        _155 = float4(_183.x, _183.y, _155.z, _183.z);
        float3 _192 = _Volume2.SampleLevel(sampler_Volume2, _45.xyz, 0.0f).xyz;
        _186 = float4(_192.x, _192.y, _192.z, _186.w);
        float3 _198 = (_186.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _186 = float4(_198.x, _198.y, _198.z, _186.w);
        float3 _205 = _51.xyz * _186.xyz;
        _186 = float4(_205.x, _205.y, _205.z, _186.w);
        float3 _212 = _186.xzy + _186.xzy;
        _186 = float4(_212.x, _212.y, _186.z, _212.z);
        float3 _220 = _Volume3.SampleLevel(sampler_Volume3, _45.xyz, 0.0f).xyz;
        _45 = float4(_220.x, _220.y, _220.z, _45.w);
        float3 _226 = (_45.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _45 = float4(_226.x, _226.y, _226.z, _45.w);
        float3 _233 = _51.xyz * _45.xyz;
        _45 = float4(_233.x, _233.y, _233.z, _45.w);
        float3 _240 = _45.yzx + _45.yzx;
        _45 = float4(_240.x, _240.y, _240.z, _45.w);
        _155.z = _45.x;
        _186.z = _45.y;
    }
    else
    {
        _51.x = unity_SHAr.w;
        _51.y = unity_SHAg.w;
        _51.z = unity_SHAb.w;
        _45.z = unity_SHAr.z;
        _155 = float4(unity_SHAg.xz.x, _155.y, unity_SHAg.xz.y, _155.w);
        _155.y = unity_SHAr.x;
        _155.w = unity_SHAb.x;
        _186 = float4(_186.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _186.w);
        _186.x = unity_SHAr.y;
        _186.w = unity_SHAg.y;
    }
    float3 _292 = max(_51.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _51 = float4(_292.x, _292.y, _292.z, _51.w);
    float3 _300 = _155.yxw / _51.xyz;
    _295 = float4(_300.x, _300.y, _300.z, _295.w);
    _295.x = dot(_295.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _312 = _186.xwy / _51.xyz;
    _295.y = dot(_312, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _45.x = _155.z;
    _45.y = _186.z;
    _312 = _45.zxy / _51.xyz;
    _295.z = dot(_312, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _110 = dot(_295.xyz, _295.xyz);
    _110 = sqrt(_110);
    _342 = 9.9999997473787516355514526367188e-05f < _110;
    _312 = _295.xyz / _110.xxx;
    float3 _353;
    if (_342)
    {
        _353 = _312;
    }
    else
    {
        _353 = float3(0.0f, 1.0f, 0.0f);
    }
    _312 = _353;
    _360 = _186.xwy * _295.yyy;
    float3 _372 = (_295.xxx * _155.yxw) + _360;
    _295 = float4(_372.x, _372.y, _295.z, _372.z);
    float3 _382 = (_295.zzz * _45.zxy) + _295.xyw;
    _295 = float4(_382.x, _382.y, _382.z, _295.w);
    float3 _392 = (_295.xyz * 0.5f.xxx) + _51.xyz;
    _295 = float4(_392.x, _392.y, _392.z, _295.w);
    float3 _398 = max(_295.xyz, 0.0f.xxx);
    _295 = float4(_398.x, _398.y, _398.z, _295.w);
    _110 = dot(_295.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _110 += 0.0500000007450580596923828125f;
    _407 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _418 = _407.xxx * _WorldSpaceLightPos0.xyz;
    _295 = float4(_418.x, _418.y, _418.z, _295.w);
    float3 _427 = (_312 * _110.xxx) + _295.xyz;
    _295 = float4(_427.x, _427.y, _427.z, _295.w);
    float3 _434 = _295.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _295 = float4(_434.x, _434.y, _434.z, _295.w);
    _110 = dot(_295.xyz, _295.xyz);
    _110 = rsqrt(_110);
    float3 _448 = _110.xxx * _295.xyz;
    _295 = float4(_448.x, _448.y, _448.z, _295.w);
    _45.x = _155.y;
    _45.y = _186.x;
    float3 _459 = _45.xyz * 0.5f.xxx;
    _45 = float4(_459.x, _459.y, _459.z, _45.w);
    _155.y = _186.w;
    float3 _467 = _155.xyz * 0.5f.xxx;
    _155 = float4(_467.x, _467.y, _467.z, _155.w);
    _186.x = _155.w;
    float3 _475 = _186.xzy * 0.5f.xxx;
    _186 = float4(_475.x, _475.y, _475.z, _186.w);
    _110 = dot(_45.xyz, _45.xyz);
    _312.x = sqrt(_110);
    _110 = dot(_155.xyz, _155.xyz);
    _312.y = sqrt(_110);
    _110 = dot(_186.xyz, _186.xyz);
    _312.z = sqrt(_110);
    float3 _503 = max(_312, 9.9999997473787516355514526367188e-06f.xxx);
    _45 = float4(_503.x, _45.y, _503.y, _503.z);
    _186.x = _45.y;
    _186.y = _155.y;
    float3 _516 = _186.xyz / _45.xzw;
    _45 = float4(_516.x, _516.y, _516.z, _45.w);
    float3 _522 = (_45.xyz * 0.5f.xxx) + 0.5f.xxx;
    _45 = float4(_522.x, _522.y, _522.z, _45.w);
    float3 _529 = clamp(_45.xyz, 0.0f.xxx, 1.0f.xxx);
    _45 = float4(_529.x, _529.y, _529.z, _45.w);
    float3 _535 = _312 / _51.xyz;
    _155 = float4(_535.x, _535.y, _535.z, _155.w);
    float3 _540 = min(_155.xyz, 1.0f.xxx);
    _155 = float4(_540.x, _540.y, _540.z, _155.w);
    float3 _546 = (_155.xyz * 2.0f.xxx) + 1.0f.xxx;
    _186 = float4(_546.x, _546.y, _546.z, _186.w);
    _312 = (-_155.xyz) + 1.0f.xxx;
    _360 = _155.xyz + 1.0f.xxx;
    _312 /= _360;
    _360 = (-_312) + 1.0f.xxx;
    float3 _565 = (_155.xyz * 2.0f.xxx) + 2.0f.xxx;
    _155 = float4(_565.x, _565.y, _565.z, _155.w);
    float3 _571 = _155.xyz * _360;
    _155 = float4(_571.x, _571.y, _571.z, _155.w);
    float3 _576 = log2(_45.xyz);
    _45 = float4(_576.x, _576.y, _576.z, _45.w);
    float3 _583 = _45.xyz * _186.xyz;
    _45 = float4(_583.x, _583.y, _583.z, _45.w);
    float3 _588 = exp2(_45.xyz);
    _45 = float4(_588.x, _588.y, _588.z, _45.w);
    float3 _597 = (_155.xyz * _45.xyz) + _312;
    _45 = float4(_597.x, _597.y, _597.z, _45.w);
    _600 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _613 = (_51.xyz * _45.xyz) + _600;
    _45 = float4(_613.x, _613.y, _613.z, _45.w);
    float3 _622 = _45.xyz * _Bright.xxx;
    _45 = float4(_622.x, _622.y, _622.z, _45.w);
    float3 _639 = max(_45.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _45 = float4(_639.x, _639.y, _639.z, _45.w);
    float3 _644 = min(_45.xyz, 2.0f.xxx);
    _45 = float4(_644.x, _644.y, _644.z, _45.w);
    vs_TEXCOORD1 = _45.xyz;
    vs_TEXCOORD2 = _9.xyz;
    vs_TEXCOORD3 = _295.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _90 = stage_input._90;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 9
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
    float4x4 unity_ObjectToWorld;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static float4 _21;
static float2 vs_TEXCOORD0;
static float2 _117;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static uint _680;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float2 _117 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _51;
static float4 _57;
static float3 _126;
static float _137;
static bool _147;
static float4 _211;
static float4 _319;
static float3 _335;
static bool _365;
static float3 _383;
static float _430;
static float3 _623;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _51 = _19 + transpose(unity_ObjectToWorld)[3];
    _57 = _51.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _57 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _51.xxxx) + _57;
    _57 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _51.zzzz) + _57;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _51.wwww) + _57;
    vs_TEXCOORD0 = (_117 * 2.0f.xx) + (-1.0f).xx;
    _126 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _137 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _147 = 1.0000000116860974230803549289703e-07f < _137;
    if (_147)
    {
        float3 _159 = _126 + (-_GlobalVolumeMin);
        _19 = float4(_159.x, _159.y, _159.z, _19.w);
        float3 _166 = _19.xyz * _GlobalVolumeInvSize;
        _19 = float4(_166.x, _166.y, _166.z, _19.w);
        float3 _178 = _Volume0.SampleLevel(sampler_Volume0, _19.xyz, 0.0f).xyz;
        _51 = float4(_178.x, _178.y, _178.z, _51.w);
        float3 _186 = _Volume1.SampleLevel(sampler_Volume1, _19.xyz, 0.0f).xyz;
        _57 = float4(_186.x, _186.y, _186.z, _57.w);
        float3 _194 = (_57.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _57 = float4(_194.x, _194.y, _194.z, _57.w);
        float3 _201 = _51.xyz * _57.xyz;
        _57 = float4(_201.x, _201.y, _201.z, _57.w);
        float3 _208 = _57.yxz + _57.yxz;
        _57 = float4(_208.x, _208.y, _57.z, _208.z);
        float3 _217 = _Volume2.SampleLevel(sampler_Volume2, _19.xyz, 0.0f).xyz;
        _211 = float4(_217.x, _217.y, _217.z, _211.w);
        float3 _223 = (_211.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _211 = float4(_223.x, _223.y, _223.z, _211.w);
        float3 _230 = _51.xyz * _211.xyz;
        _211 = float4(_230.x, _230.y, _230.z, _211.w);
        float3 _237 = _211.xzy + _211.xzy;
        _211 = float4(_237.x, _237.y, _211.z, _237.z);
        float3 _245 = _Volume3.SampleLevel(sampler_Volume3, _19.xyz, 0.0f).xyz;
        _19 = float4(_245.x, _245.y, _245.z, _19.w);
        float3 _251 = (_19.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _19 = float4(_251.x, _251.y, _251.z, _19.w);
        float3 _258 = _51.xyz * _19.xyz;
        _19 = float4(_258.x, _258.y, _258.z, _19.w);
        float3 _265 = _19.yzx + _19.yzx;
        _19 = float4(_265.x, _265.y, _265.z, _19.w);
        _57.z = _19.x;
        _211.z = _19.y;
    }
    else
    {
        _51.x = unity_SHAr.w;
        _51.y = unity_SHAg.w;
        _51.z = unity_SHAb.w;
        _19.z = unity_SHAr.z;
        _57 = float4(unity_SHAg.xz.x, _57.y, unity_SHAg.xz.y, _57.w);
        _57.y = unity_SHAr.x;
        _57.w = unity_SHAb.x;
        _211 = float4(_211.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _211.w);
        _211.x = unity_SHAr.y;
        _211.w = unity_SHAg.y;
    }
    float3 _316 = max(_51.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _51 = float4(_316.x, _316.y, _316.z, _51.w);
    float3 _324 = _57.yxw / _51.xyz;
    _319 = float4(_324.x, _324.y, _324.z, _319.w);
    _319.x = dot(_319.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _335 = _211.xwy / _51.xyz;
    _319.y = dot(_335, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _19.x = _57.z;
    _19.y = _211.z;
    _335 = _19.zxy / _51.xyz;
    _319.z = dot(_335, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _137 = dot(_319.xyz, _319.xyz);
    _137 = sqrt(_137);
    _365 = 9.9999997473787516355514526367188e-05f < _137;
    _335 = _319.xyz / _137.xxx;
    float3 _376;
    if (_365)
    {
        _376 = _335;
    }
    else
    {
        _376 = float3(0.0f, 1.0f, 0.0f);
    }
    _335 = _376;
    _383 = _211.xwy * _319.yyy;
    float3 _395 = (_319.xxx * _57.yxw) + _383;
    _319 = float4(_395.x, _395.y, _319.z, _395.z);
    float3 _405 = (_319.zzz * _19.zxy) + _319.xyw;
    _319 = float4(_405.x, _405.y, _405.z, _319.w);
    float3 _415 = (_319.xyz * 0.5f.xxx) + _51.xyz;
    _319 = float4(_415.x, _415.y, _415.z, _319.w);
    float3 _421 = max(_319.xyz, 0.0f.xxx);
    _319 = float4(_421.x, _421.y, _421.z, _319.w);
    _137 = dot(_319.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _137 += 0.0500000007450580596923828125f;
    _430 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _441 = _430.xxx * _WorldSpaceLightPos0.xyz;
    _319 = float4(_441.x, _441.y, _441.z, _319.w);
    float3 _450 = (_335 * _137.xxx) + _319.xyz;
    _319 = float4(_450.x, _450.y, _450.z, _319.w);
    float3 _457 = _319.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _319 = float4(_457.x, _457.y, _457.z, _319.w);
    _137 = dot(_319.xyz, _319.xyz);
    _137 = rsqrt(_137);
    float3 _471 = _137.xxx * _319.xyz;
    _319 = float4(_471.x, _471.y, _471.z, _319.w);
    _19.x = _57.y;
    _19.y = _211.x;
    float3 _482 = _19.xyz * 0.5f.xxx;
    _19 = float4(_482.x, _482.y, _482.z, _19.w);
    _57.y = _211.w;
    float3 _490 = _57.xyz * 0.5f.xxx;
    _57 = float4(_490.x, _490.y, _490.z, _57.w);
    _211.x = _57.w;
    float3 _498 = _211.xzy * 0.5f.xxx;
    _211 = float4(_498.x, _498.y, _498.z, _211.w);
    _137 = dot(_19.xyz, _19.xyz);
    _335.x = sqrt(_137);
    _137 = dot(_57.xyz, _57.xyz);
    _335.y = sqrt(_137);
    _137 = dot(_211.xyz, _211.xyz);
    _335.z = sqrt(_137);
    float3 _526 = max(_335, 9.9999997473787516355514526367188e-06f.xxx);
    _19 = float4(_526.x, _19.y, _526.y, _526.z);
    _211.x = _19.y;
    _211.y = _57.y;
    float3 _539 = _211.xyz / _19.xzw;
    _19 = float4(_539.x, _539.y, _539.z, _19.w);
    float3 _545 = (_19.xyz * 0.5f.xxx) + 0.5f.xxx;
    _19 = float4(_545.x, _545.y, _545.z, _19.w);
    float3 _552 = clamp(_19.xyz, 0.0f.xxx, 1.0f.xxx);
    _19 = float4(_552.x, _552.y, _552.z, _19.w);
    float3 _558 = _335 / _51.xyz;
    _57 = float4(_558.x, _558.y, _558.z, _57.w);
    float3 _563 = min(_57.xyz, 1.0f.xxx);
    _57 = float4(_563.x, _563.y, _563.z, _57.w);
    float3 _569 = (_57.xyz * 2.0f.xxx) + 1.0f.xxx;
    _211 = float4(_569.x, _569.y, _569.z, _211.w);
    _335 = (-_57.xyz) + 1.0f.xxx;
    _383 = _57.xyz + 1.0f.xxx;
    _335 /= _383;
    _383 = (-_335) + 1.0f.xxx;
    float3 _588 = (_57.xyz * 2.0f.xxx) + 2.0f.xxx;
    _57 = float4(_588.x, _588.y, _588.z, _57.w);
    float3 _594 = _57.xyz * _383;
    _57 = float4(_594.x, _594.y, _594.z, _57.w);
    float3 _599 = log2(_19.xyz);
    _19 = float4(_599.x, _599.y, _599.z, _19.w);
    float3 _606 = _19.xyz * _211.xyz;
    _19 = float4(_606.x, _606.y, _606.z, _19.w);
    float3 _611 = exp2(_19.xyz);
    _19 = float4(_611.x, _611.y, _611.z, _19.w);
    float3 _620 = (_57.xyz * _19.xyz) + _335;
    _19 = float4(_620.x, _620.y, _620.z, _19.w);
    _623 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _636 = (_51.xyz * _19.xyz) + _623;
    _19 = float4(_636.x, _636.y, _636.z, _19.w);
    float3 _645 = _19.xyz * _Bright.xxx;
    _19 = float4(_645.x, _645.y, _645.z, _19.w);
    float3 _662 = max(_19.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _19 = float4(_662.x, _662.y, _662.z, _19.w);
    float3 _667 = min(_19.xyz, 2.0f.xxx);
    _19 = float4(_667.x, _667.y, _667.z, _19.w);
    vs_TEXCOORD1 = _19.xyz;
    vs_TEXCOORD2 = _126;
    vs_TEXCOORD3 = _319.xyz;
    _680 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _117 = stage_input._117;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = _680;
    return stage_output;
}
#elif PORT_VS == 10
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_MatrixVP;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float2 vs_TEXCOORD0;
static float2 _119;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _119 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _128;
static float _141;
static bool _151;
static float4 _215;
static float4 _324;
static float3 _340;
static bool _370;
static float3 _388;
static float _435;
static float3 _628;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    vs_TEXCOORD0 = (_119 * 2.0f.xx) + (-1.0f).xx;
    _128 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _141 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _151 = 1.0000000116860974230803549289703e-07f < _141;
    if (_151)
    {
        float3 _163 = _128 + (-_GlobalVolumeMin);
        _26 = float4(_163.x, _163.y, _163.z, _26.w);
        float3 _170 = _26.xyz * _GlobalVolumeInvSize;
        _26 = float4(_170.x, _170.y, _170.z, _26.w);
        float3 _182 = _Volume0.SampleLevel(sampler_Volume0, _26.xyz, 0.0f).xyz;
        _68 = float4(_182.x, _182.y, _182.z, _68.w);
        float3 _190 = _Volume1.SampleLevel(sampler_Volume1, _26.xyz, 0.0f).xyz;
        _75 = float4(_190.x, _190.y, _190.z, _75.w);
        float3 _198 = (_75.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _75 = float4(_198.x, _198.y, _198.z, _75.w);
        float3 _205 = _68.xyz * _75.xyz;
        _75 = float4(_205.x, _205.y, _205.z, _75.w);
        float3 _212 = _75.yxz + _75.yxz;
        _75 = float4(_212.x, _212.y, _75.z, _212.z);
        float3 _221 = _Volume2.SampleLevel(sampler_Volume2, _26.xyz, 0.0f).xyz;
        _215 = float4(_221.x, _221.y, _221.z, _215.w);
        float3 _227 = (_215.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _215 = float4(_227.x, _227.y, _227.z, _215.w);
        float3 _234 = _68.xyz * _215.xyz;
        _215 = float4(_234.x, _234.y, _234.z, _215.w);
        float3 _241 = _215.xzy + _215.xzy;
        _215 = float4(_241.x, _241.y, _215.z, _241.z);
        float3 _249 = _Volume3.SampleLevel(sampler_Volume3, _26.xyz, 0.0f).xyz;
        _26 = float4(_249.x, _249.y, _249.z, _26.w);
        float3 _255 = (_26.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _26 = float4(_255.x, _255.y, _255.z, _26.w);
        float3 _262 = _68.xyz * _26.xyz;
        _26 = float4(_262.x, _262.y, _262.z, _26.w);
        float3 _269 = _26.yzx + _26.yzx;
        _26 = float4(_269.x, _269.y, _269.z, _26.w);
        _75.z = _26.x;
        _215.z = _26.y;
    }
    else
    {
        _68.x = unity_SHAr.w;
        _68.y = unity_SHAg.w;
        _68.z = unity_SHAb.w;
        _26.z = unity_SHAr.z;
        _75 = float4(unity_SHAg.xz.x, _75.y, unity_SHAg.xz.y, _75.w);
        _75.y = unity_SHAr.x;
        _75.w = unity_SHAb.x;
        _215 = float4(_215.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _215.w);
        _215.x = unity_SHAr.y;
        _215.w = unity_SHAg.y;
    }
    float3 _321 = max(_68.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _68 = float4(_321.x, _321.y, _321.z, _68.w);
    float3 _329 = _75.yxw / _68.xyz;
    _324 = float4(_329.x, _329.y, _329.z, _324.w);
    _324.x = dot(_324.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _340 = _215.xwy / _68.xyz;
    _324.y = dot(_340, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _26.x = _75.z;
    _26.y = _215.z;
    _340 = _26.zxy / _68.xyz;
    _324.z = dot(_340, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _141 = dot(_324.xyz, _324.xyz);
    _141 = sqrt(_141);
    _370 = 9.9999997473787516355514526367188e-05f < _141;
    _340 = _324.xyz / _141.xxx;
    float3 _381;
    if (_370)
    {
        _381 = _340;
    }
    else
    {
        _381 = float3(0.0f, 1.0f, 0.0f);
    }
    _340 = _381;
    _388 = _215.xwy * _324.yyy;
    float3 _400 = (_324.xxx * _75.yxw) + _388;
    _324 = float4(_400.x, _400.y, _324.z, _400.z);
    float3 _410 = (_324.zzz * _26.zxy) + _324.xyw;
    _324 = float4(_410.x, _410.y, _410.z, _324.w);
    float3 _420 = (_324.xyz * 0.5f.xxx) + _68.xyz;
    _324 = float4(_420.x, _420.y, _420.z, _324.w);
    float3 _426 = max(_324.xyz, 0.0f.xxx);
    _324 = float4(_426.x, _426.y, _426.z, _324.w);
    _141 = dot(_324.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _141 += 0.0500000007450580596923828125f;
    _435 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _446 = _435.xxx * _WorldSpaceLightPos0.xyz;
    _324 = float4(_446.x, _446.y, _446.z, _324.w);
    float3 _455 = (_340 * _141.xxx) + _324.xyz;
    _324 = float4(_455.x, _455.y, _455.z, _324.w);
    float3 _462 = _324.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _324 = float4(_462.x, _462.y, _462.z, _324.w);
    _141 = dot(_324.xyz, _324.xyz);
    _141 = rsqrt(_141);
    float3 _476 = _141.xxx * _324.xyz;
    _324 = float4(_476.x, _476.y, _476.z, _324.w);
    _26.x = _75.y;
    _26.y = _215.x;
    float3 _487 = _26.xyz * 0.5f.xxx;
    _26 = float4(_487.x, _487.y, _487.z, _26.w);
    _75.y = _215.w;
    float3 _495 = _75.xyz * 0.5f.xxx;
    _75 = float4(_495.x, _495.y, _495.z, _75.w);
    _215.x = _75.w;
    float3 _503 = _215.xzy * 0.5f.xxx;
    _215 = float4(_503.x, _503.y, _503.z, _215.w);
    _141 = dot(_26.xyz, _26.xyz);
    _340.x = sqrt(_141);
    _141 = dot(_75.xyz, _75.xyz);
    _340.y = sqrt(_141);
    _141 = dot(_215.xyz, _215.xyz);
    _340.z = sqrt(_141);
    float3 _531 = max(_340, 9.9999997473787516355514526367188e-06f.xxx);
    _26 = float4(_531.x, _26.y, _531.y, _531.z);
    _215.x = _26.y;
    _215.y = _75.y;
    float3 _544 = _215.xyz / _26.xzw;
    _26 = float4(_544.x, _544.y, _544.z, _26.w);
    float3 _550 = (_26.xyz * 0.5f.xxx) + 0.5f.xxx;
    _26 = float4(_550.x, _550.y, _550.z, _26.w);
    float3 _557 = clamp(_26.xyz, 0.0f.xxx, 1.0f.xxx);
    _26 = float4(_557.x, _557.y, _557.z, _26.w);
    float3 _563 = _340 / _68.xyz;
    _75 = float4(_563.x, _563.y, _563.z, _75.w);
    float3 _568 = min(_75.xyz, 1.0f.xxx);
    _75 = float4(_568.x, _568.y, _568.z, _75.w);
    float3 _574 = (_75.xyz * 2.0f.xxx) + 1.0f.xxx;
    _215 = float4(_574.x, _574.y, _574.z, _215.w);
    _340 = (-_75.xyz) + 1.0f.xxx;
    _388 = _75.xyz + 1.0f.xxx;
    _340 /= _388;
    _388 = (-_340) + 1.0f.xxx;
    float3 _593 = (_75.xyz * 2.0f.xxx) + 2.0f.xxx;
    _75 = float4(_593.x, _593.y, _593.z, _75.w);
    float3 _599 = _75.xyz * _388;
    _75 = float4(_599.x, _599.y, _599.z, _75.w);
    float3 _604 = log2(_26.xyz);
    _26 = float4(_604.x, _604.y, _604.z, _26.w);
    float3 _611 = _26.xyz * _215.xyz;
    _26 = float4(_611.x, _611.y, _611.z, _26.w);
    float3 _616 = exp2(_26.xyz);
    _26 = float4(_616.x, _616.y, _616.z, _26.w);
    float3 _625 = (_75.xyz * _26.xyz) + _340;
    _26 = float4(_625.x, _625.y, _625.z, _26.w);
    _628 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _641 = (_68.xyz * _26.xyz) + _628;
    _26 = float4(_641.x, _641.y, _641.z, _26.w);
    float3 _649 = _26.xyz * _Bright.xxx;
    _26 = float4(_649.x, _649.y, _649.z, _26.w);
    float3 _666 = max(_26.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _26 = float4(_666.x, _666.y, _666.z, _26.w);
    float3 _671 = min(_26.xyz, 2.0f.xxx);
    _26 = float4(_671.x, _671.y, _671.z, _26.w);
    vs_TEXCOORD1 = _26.xyz;
    vs_TEXCOORD2 = _128;
    vs_TEXCOORD3 = _324.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _119 = stage_input._119;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 11
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _43 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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

cbuffer PortVertexGlobals
{
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _36;
static float2 vs_TEXCOORD0;
static float2 _142;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static uint _709;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float2 _142 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _151;
static float _164;
static bool _177;
static float4 _241;
static float4 _349;
static float3 _365;
static bool _395;
static float3 _413;
static float _460;
static float3 _653;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _20 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _34 = _36.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _36.xxxx) + _34;
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _36.zzzz) + _34;
    _74 = _34 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _81 = _74.yyyy * transpose(unity_StereoMatrixVP[uint(_20 + 1) / 4u])[uint(_20 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_20) / 4u])[uint(_20) % 4u] * _74.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_20 + 2) / 4u])[uint(_20 + 2) % 4u] * _74.zzzz) + _81;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_20 + 3) / 4u])[uint(_20 + 3) % 4u] * _74.wwww) + _81;
    vs_TEXCOORD0 = (_142 * 2.0f.xx) + (-1.0f).xx;
    _151 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _36.www) + _34.xyz;
    _164 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _177 = 1.0000000116860974230803549289703e-07f < _164;
    if (_177)
    {
        float3 _189 = _151 + (-_GlobalVolumeMin);
        _34 = float4(_189.x, _189.y, _189.z, _34.w);
        float3 _196 = _34.xyz * _GlobalVolumeInvSize;
        _34 = float4(_196.x, _196.y, _196.z, _34.w);
        float3 _208 = _Volume0.SampleLevel(sampler_Volume0, _34.xyz, 0.0f).xyz;
        _74 = float4(_208.x, _208.y, _208.z, _74.w);
        float3 _216 = _Volume1.SampleLevel(sampler_Volume1, _34.xyz, 0.0f).xyz;
        _81 = float4(_216.x, _216.y, _216.z, _81.w);
        float3 _224 = (_81.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _81 = float4(_224.x, _224.y, _224.z, _81.w);
        float3 _231 = _74.xyz * _81.xyz;
        _81 = float4(_231.x, _231.y, _231.z, _81.w);
        float3 _238 = _81.yxz + _81.yxz;
        _81 = float4(_238.x, _238.y, _81.z, _238.z);
        float3 _247 = _Volume2.SampleLevel(sampler_Volume2, _34.xyz, 0.0f).xyz;
        _241 = float4(_247.x, _247.y, _247.z, _241.w);
        float3 _253 = (_241.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _241 = float4(_253.x, _253.y, _253.z, _241.w);
        float3 _260 = _74.xyz * _241.xyz;
        _241 = float4(_260.x, _260.y, _260.z, _241.w);
        float3 _267 = _241.xzy + _241.xzy;
        _241 = float4(_267.x, _267.y, _241.z, _267.z);
        float3 _275 = _Volume3.SampleLevel(sampler_Volume3, _34.xyz, 0.0f).xyz;
        _34 = float4(_275.x, _275.y, _275.z, _34.w);
        float3 _281 = (_34.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _34 = float4(_281.x, _281.y, _281.z, _34.w);
        float3 _288 = _74.xyz * _34.xyz;
        _34 = float4(_288.x, _288.y, _288.z, _34.w);
        float3 _295 = _34.yzx + _34.yzx;
        _34 = float4(_295.x, _295.y, _295.z, _34.w);
        _81.z = _34.x;
        _241.z = _34.y;
    }
    else
    {
        _74.x = unity_SHAr.w;
        _74.y = unity_SHAg.w;
        _74.z = unity_SHAb.w;
        _34.z = unity_SHAr.z;
        _81 = float4(unity_SHAg.xz.x, _81.y, unity_SHAg.xz.y, _81.w);
        _81.y = unity_SHAr.x;
        _81.w = unity_SHAb.x;
        _241 = float4(_241.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _241.w);
        _241.x = unity_SHAr.y;
        _241.w = unity_SHAg.y;
    }
    float3 _346 = max(_74.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _74 = float4(_346.x, _346.y, _346.z, _74.w);
    float3 _354 = _81.yxw / _74.xyz;
    _349 = float4(_354.x, _354.y, _354.z, _349.w);
    _349.x = dot(_349.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _365 = _241.xwy / _74.xyz;
    _349.y = dot(_365, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _34.x = _81.z;
    _34.y = _241.z;
    _365 = _34.zxy / _74.xyz;
    _349.z = dot(_365, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _164 = dot(_349.xyz, _349.xyz);
    _164 = sqrt(_164);
    _395 = 9.9999997473787516355514526367188e-05f < _164;
    _365 = _349.xyz / _164.xxx;
    float3 _406;
    if (_395)
    {
        _406 = _365;
    }
    else
    {
        _406 = float3(0.0f, 1.0f, 0.0f);
    }
    _365 = _406;
    _413 = _241.xwy * _349.yyy;
    float3 _425 = (_349.xxx * _81.yxw) + _413;
    _349 = float4(_425.x, _425.y, _349.z, _425.z);
    float3 _435 = (_349.zzz * _34.zxy) + _349.xyw;
    _349 = float4(_435.x, _435.y, _435.z, _349.w);
    float3 _445 = (_349.xyz * 0.5f.xxx) + _74.xyz;
    _349 = float4(_445.x, _445.y, _445.z, _349.w);
    float3 _451 = max(_349.xyz, 0.0f.xxx);
    _349 = float4(_451.x, _451.y, _451.z, _349.w);
    _164 = dot(_349.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _164 += 0.0500000007450580596923828125f;
    _460 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _471 = _460.xxx * _WorldSpaceLightPos0.xyz;
    _349 = float4(_471.x, _471.y, _471.z, _349.w);
    float3 _480 = (_365 * _164.xxx) + _349.xyz;
    _349 = float4(_480.x, _480.y, _480.z, _349.w);
    float3 _487 = _349.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _349 = float4(_487.x, _487.y, _487.z, _349.w);
    _164 = dot(_349.xyz, _349.xyz);
    _164 = rsqrt(_164);
    float3 _501 = _164.xxx * _349.xyz;
    _349 = float4(_501.x, _501.y, _501.z, _349.w);
    _34.x = _81.y;
    _34.y = _241.x;
    float3 _512 = _34.xyz * 0.5f.xxx;
    _34 = float4(_512.x, _512.y, _512.z, _34.w);
    _81.y = _241.w;
    float3 _520 = _81.xyz * 0.5f.xxx;
    _81 = float4(_520.x, _520.y, _520.z, _81.w);
    _241.x = _81.w;
    float3 _528 = _241.xzy * 0.5f.xxx;
    _241 = float4(_528.x, _528.y, _528.z, _241.w);
    _164 = dot(_34.xyz, _34.xyz);
    _365.x = sqrt(_164);
    _164 = dot(_81.xyz, _81.xyz);
    _365.y = sqrt(_164);
    _164 = dot(_241.xyz, _241.xyz);
    _365.z = sqrt(_164);
    float3 _556 = max(_365, 9.9999997473787516355514526367188e-06f.xxx);
    _34 = float4(_556.x, _34.y, _556.y, _556.z);
    _241.x = _34.y;
    _241.y = _81.y;
    float3 _569 = _241.xyz / _34.xzw;
    _34 = float4(_569.x, _569.y, _569.z, _34.w);
    float3 _575 = (_34.xyz * 0.5f.xxx) + 0.5f.xxx;
    _34 = float4(_575.x, _575.y, _575.z, _34.w);
    float3 _582 = clamp(_34.xyz, 0.0f.xxx, 1.0f.xxx);
    _34 = float4(_582.x, _582.y, _582.z, _34.w);
    float3 _588 = _365 / _74.xyz;
    _81 = float4(_588.x, _588.y, _588.z, _81.w);
    float3 _593 = min(_81.xyz, 1.0f.xxx);
    _81 = float4(_593.x, _593.y, _593.z, _81.w);
    float3 _599 = (_81.xyz * 2.0f.xxx) + 1.0f.xxx;
    _241 = float4(_599.x, _599.y, _599.z, _241.w);
    _365 = (-_81.xyz) + 1.0f.xxx;
    _413 = _81.xyz + 1.0f.xxx;
    _365 /= _413;
    _413 = (-_365) + 1.0f.xxx;
    float3 _618 = (_81.xyz * 2.0f.xxx) + 2.0f.xxx;
    _81 = float4(_618.x, _618.y, _618.z, _81.w);
    float3 _624 = _81.xyz * _413;
    _81 = float4(_624.x, _624.y, _624.z, _81.w);
    float3 _629 = log2(_34.xyz);
    _34 = float4(_629.x, _629.y, _629.z, _34.w);
    float3 _636 = _34.xyz * _241.xyz;
    _34 = float4(_636.x, _636.y, _636.z, _34.w);
    float3 _641 = exp2(_34.xyz);
    _34 = float4(_641.x, _641.y, _641.z, _34.w);
    float3 _650 = (_81.xyz * _34.xyz) + _365;
    _34 = float4(_650.x, _650.y, _650.z, _34.w);
    _653 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _666 = (_74.xyz * _34.xyz) + _653;
    _34 = float4(_666.x, _666.y, _666.z, _34.w);
    float3 _675 = _34.xyz * _Bright.xxx;
    _34 = float4(_675.x, _675.y, _675.z, _34.w);
    float3 _691 = max(_34.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _34 = float4(_691.x, _691.y, _691.z, _34.w);
    float3 _696 = min(_34.xyz, 2.0f.xxx);
    _34 = float4(_696.x, _696.y, _696.z, _34.w);
    vs_TEXCOORD1 = _34.xyz;
    vs_TEXCOORD2 = _151;
    vs_TEXCOORD3 = _349.xyz;
    _709 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _142 = stage_input._142;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD4 = _709;
    return stage_output;
}
#elif PORT_VS == 12
cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static float4 _11;
static float2 vs_TEXCOORD0;
static float2 _83;
static float vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _83 : TEXCOORD0;
};

static float4 _9;
static float4 _45;
static float4 _51;
static float _103;
static bool _113;
static float3 _137;
static float4 _148;
static float4 _178;
static float4 _284;
static float3 _299;
static bool _327;
static float3 _345;
static float _391;
static float3 _583;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _45 = _9 + transpose(unity_ObjectToWorld)[3];
    _51 = _45.yyyy * transpose(unity_MatrixVP)[1];
    _51 = (transpose(unity_MatrixVP)[0] * _45.xxxx) + _51;
    _51 = (transpose(unity_MatrixVP)[2] * _45.zzzz) + _51;
    _45 = (transpose(unity_MatrixVP)[3] * _45.wwww) + _51;
    vs_TEXCOORD0 = (_83 * 2.0f.xx) + (-1.0f).xx;
    float3 _99 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = float4(_99.x, _99.y, _99.z, _9.w);
    _103 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _113 = 1.0000000116860974230803549289703e-07f < _103;
    if (_113)
    {
        float3 _126 = _9.xyz + (-_GlobalVolumeMin);
        _51 = float4(_126.x, _126.y, _126.z, _51.w);
        float3 _133 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_133.x, _133.y, _133.z, _51.w);
        _137 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f).xyz;
        float3 _154 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f).xyz;
        _148 = float4(_154.x, _154.y, _154.z, _148.w);
        float3 _162 = (_148.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _148 = float4(_162.x, _162.y, _162.z, _148.w);
        float3 _168 = _137 * _148.xyz;
        _148 = float4(_168.x, _168.y, _168.z, _148.w);
        float3 _175 = _148.yxz + _148.yxz;
        _148 = float4(_175.x, _175.y, _148.z, _175.z);
        float3 _184 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f).xyz;
        _178 = float4(_184.x, _184.y, _184.z, _178.w);
        float3 _190 = (_178.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _178 = float4(_190.x, _190.y, _190.z, _178.w);
        float3 _196 = _137 * _178.xyz;
        _178 = float4(_196.x, _196.y, _196.z, _178.w);
        float3 _203 = _178.xzy + _178.xzy;
        _178 = float4(_203.x, _203.y, _178.z, _203.z);
        float3 _211 = _Volume3.SampleLevel(sampler_Volume3, _51.xyz, 0.0f).xyz;
        _51 = float4(_211.x, _211.y, _211.z, _51.w);
        float3 _217 = (_51.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _51 = float4(_217.x, _217.y, _217.z, _51.w);
        float3 _223 = _137 * _51.xyz;
        _51 = float4(_223.x, _223.y, _223.z, _51.w);
        float3 _230 = _51.yzx + _51.yzx;
        _51 = float4(_230.x, _230.y, _230.z, _51.w);
        _148.z = _51.x;
        _178.z = _51.y;
    }
    else
    {
        _137.x = unity_SHAr.w;
        _137.y = unity_SHAg.w;
        _137.z = unity_SHAb.w;
        _51.z = unity_SHAr.z;
        _148 = float4(unity_SHAg.xz.x, _148.y, unity_SHAg.xz.y, _148.w);
        _148.y = unity_SHAr.x;
        _148.w = unity_SHAb.x;
        _178 = float4(_178.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _178.w);
        _178.x = unity_SHAr.y;
        _178.w = unity_SHAg.y;
    }
    _137 = max(_137, 9.9999997473787516355514526367188e-06f.xxx);
    float3 _288 = _148.yxw / _137;
    _284 = float4(_288.x, _288.y, _288.z, _284.w);
    _284.x = dot(_284.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _299 = _178.xwy / _137;
    _284.y = dot(_299, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _51.x = _148.z;
    _51.y = _178.z;
    _299 = _51.zxy / _137;
    _284.z = dot(_299, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _103 = dot(_284.xyz, _284.xyz);
    _103 = sqrt(_103);
    _327 = 9.9999997473787516355514526367188e-05f < _103;
    _299 = _284.xyz / _103.xxx;
    float3 _338;
    if (_327)
    {
        _338 = _299;
    }
    else
    {
        _338 = float3(0.0f, 1.0f, 0.0f);
    }
    _299 = _338;
    _345 = _178.xwy * _284.yyy;
    float3 _357 = (_284.xxx * _148.yxw) + _345;
    _284 = float4(_357.x, _357.y, _284.z, _357.z);
    float3 _367 = (_284.zzz * _51.zxy) + _284.xyw;
    _284 = float4(_367.x, _367.y, _367.z, _284.w);
    float3 _376 = (_284.xyz * 0.5f.xxx) + _137;
    _284 = float4(_376.x, _376.y, _376.z, _284.w);
    float3 _382 = max(_284.xyz, 0.0f.xxx);
    _284 = float4(_382.x, _382.y, _382.z, _284.w);
    _103 = dot(_284.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _103 += 0.0500000007450580596923828125f;
    _391 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _402 = _391.xxx * _WorldSpaceLightPos0.xyz;
    _284 = float4(_402.x, _402.y, _402.z, _284.w);
    float3 _411 = (_299 * _103.xxx) + _284.xyz;
    _284 = float4(_411.x, _411.y, _411.z, _284.w);
    float3 _418 = _284.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _284 = float4(_418.x, _418.y, _418.z, _284.w);
    _103 = dot(_284.xyz, _284.xyz);
    _103 = rsqrt(_103);
    float3 _432 = _103.xxx * _284.xyz;
    _284 = float4(_432.x, _432.y, _432.z, _284.w);
    _51.x = _148.y;
    _51.y = _178.x;
    float3 _443 = _51.xyz * 0.5f.xxx;
    _51 = float4(_443.x, _443.y, _443.z, _51.w);
    _148.y = _178.w;
    float3 _451 = _148.xyz * 0.5f.xxx;
    _148 = float4(_451.x, _451.y, _451.z, _148.w);
    _178.x = _148.w;
    float3 _459 = _178.xzy * 0.5f.xxx;
    _178 = float4(_459.x, _459.y, _459.z, _178.w);
    _103 = dot(_51.xyz, _51.xyz);
    _299.x = sqrt(_103);
    _103 = dot(_148.xyz, _148.xyz);
    _299.y = sqrt(_103);
    _103 = dot(_178.xyz, _178.xyz);
    _299.z = sqrt(_103);
    float3 _487 = max(_299, 9.9999997473787516355514526367188e-06f.xxx);
    _51 = float4(_487.x, _51.y, _487.y, _487.z);
    _178.x = _51.y;
    _178.y = _148.y;
    float3 _500 = _178.xyz / _51.xzw;
    _51 = float4(_500.x, _500.y, _500.z, _51.w);
    float3 _506 = (_51.xyz * 0.5f.xxx) + 0.5f.xxx;
    _51 = float4(_506.x, _506.y, _506.z, _51.w);
    float3 _513 = clamp(_51.xyz, 0.0f.xxx, 1.0f.xxx);
    _51 = float4(_513.x, _513.y, _513.z, _51.w);
    float3 _518 = _299 / _137;
    _148 = float4(_518.x, _518.y, _518.z, _148.w);
    float3 _523 = min(_148.xyz, 1.0f.xxx);
    _148 = float4(_523.x, _523.y, _523.z, _148.w);
    float3 _529 = (_148.xyz * 2.0f.xxx) + 1.0f.xxx;
    _178 = float4(_529.x, _529.y, _529.z, _178.w);
    _299 = (-_148.xyz) + 1.0f.xxx;
    _345 = _148.xyz + 1.0f.xxx;
    _299 /= _345;
    _345 = (-_299) + 1.0f.xxx;
    float3 _548 = (_148.xyz * 2.0f.xxx) + 2.0f.xxx;
    _148 = float4(_548.x, _548.y, _548.z, _148.w);
    float3 _554 = _148.xyz * _345;
    _148 = float4(_554.x, _554.y, _554.z, _148.w);
    float3 _559 = log2(_51.xyz);
    _51 = float4(_559.x, _559.y, _559.z, _51.w);
    float3 _566 = _51.xyz * _178.xyz;
    _51 = float4(_566.x, _566.y, _566.z, _51.w);
    float3 _571 = exp2(_51.xyz);
    _51 = float4(_571.x, _571.y, _571.z, _51.w);
    float3 _580 = (_148.xyz * _51.xyz) + _299;
    _51 = float4(_580.x, _580.y, _580.z, _51.w);
    _583 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _595 = (_137 * _51.xyz) + _583;
    _51 = float4(_595.x, _595.y, _595.z, _51.w);
    float3 _604 = _51.xyz * _Bright.xxx;
    _51 = float4(_604.x, _604.y, _604.z, _51.w);
    float3 _621 = max(_51.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _51 = float4(_621.x, _621.y, _621.z, _51.w);
    float3 _626 = min(_51.xyz, 2.0f.xxx);
    _51 = float4(_626.x, _626.y, _626.z, _51.w);
    _103 = _45.z / _ProjectionParams.y;
    _103 = (-_103) + 1.0f;
    _103 *= _ProjectionParams.z;
    _103 = max(_103, 0.0f);
    _103 *= unity_FogParams.x;
    _103 *= (-_103);
    vs_TEXCOORD4 = exp2(_103);
    gl_Position = _45;
    vs_TEXCOORD1 = _51.xyz;
    vs_TEXCOORD2 = _9.xyz;
    vs_TEXCOORD3 = _284.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _83 = stage_input._83;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 13
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_ObjectToWorld;
    float4 unity_FogParams;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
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

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static float4 _21;
static float2 vs_TEXCOORD0;
static float2 _111;
static float vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static uint _714;

struct SPIRV_Cross_Input
{
    float4 _21 : POSITION;
    float2 _111 : TEXCOORD0;
};

static int _8;
static float4 _19;
static float4 _51;
static float4 _57;
static float4 _97;
static float _131;
static bool _141;
static float4 _176;
static float4 _207;
static float4 _317;
static float3 _334;
static bool _364;
static float3 _382;
static float _429;
static float3 _622;

void vert_inner()
{
    _8 = int(gl_ViewID) << 2;
    _19 = _21.yyyy * transpose(unity_ObjectToWorld)[1];
    _19 = (transpose(unity_ObjectToWorld)[0] * _21.xxxx) + _19;
    _19 = (transpose(unity_ObjectToWorld)[2] * _21.zzzz) + _19;
    _51 = _19 + transpose(unity_ObjectToWorld)[3];
    _57 = _51.yyyy * transpose(unity_StereoMatrixVP[uint(_8 + 1) / 4u])[uint(_8 + 1) % 4u];
    _57 = (transpose(unity_StereoMatrixVP[uint(_8) / 4u])[uint(_8) % 4u] * _51.xxxx) + _57;
    _57 = (transpose(unity_StereoMatrixVP[uint(_8 + 2) / 4u])[uint(_8 + 2) % 4u] * _51.zzzz) + _57;
    _97 = (transpose(unity_StereoMatrixVP[uint(_8 + 3) / 4u])[uint(_8 + 3) % 4u] * _51.wwww) + _57;
    vs_TEXCOORD0 = (_111 * 2.0f.xx) + (-1.0f).xx;
    float3 _127 = (transpose(unity_ObjectToWorld)[3].xyz * _21.www) + _19.xyz;
    _19 = float4(_127.x, _127.y, _127.z, _19.w);
    _131 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _141 = 1.0000000116860974230803549289703e-07f < _131;
    if (_141)
    {
        float3 _154 = _19.xyz + (-_GlobalVolumeMin);
        _51 = float4(_154.x, _154.y, _154.z, _51.w);
        float3 _161 = _51.xyz * _GlobalVolumeInvSize;
        _51 = float4(_161.x, _161.y, _161.z, _51.w);
        float3 _173 = _Volume0.SampleLevel(sampler_Volume0, _51.xyz, 0.0f).xyz;
        _57 = float4(_173.x, _173.y, _173.z, _57.w);
        float3 _182 = _Volume1.SampleLevel(sampler_Volume1, _51.xyz, 0.0f).xyz;
        _176 = float4(_182.x, _182.y, _182.z, _176.w);
        float3 _190 = (_176.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _176 = float4(_190.x, _190.y, _190.z, _176.w);
        float3 _197 = _57.xyz * _176.xyz;
        _176 = float4(_197.x, _197.y, _197.z, _176.w);
        float3 _204 = _176.yxz + _176.yxz;
        _176 = float4(_204.x, _204.y, _176.z, _204.z);
        float3 _213 = _Volume2.SampleLevel(sampler_Volume2, _51.xyz, 0.0f).xyz;
        _207 = float4(_213.x, _213.y, _213.z, _207.w);
        float3 _219 = (_207.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _207 = float4(_219.x, _219.y, _219.z, _207.w);
        float3 _226 = _57.xyz * _207.xyz;
        _207 = float4(_226.x, _226.y, _226.z, _207.w);
        float3 _233 = _207.xzy + _207.xzy;
        _207 = float4(_233.x, _233.y, _207.z, _233.z);
        float3 _241 = _Volume3.SampleLevel(sampler_Volume3, _51.xyz, 0.0f).xyz;
        _51 = float4(_241.x, _241.y, _241.z, _51.w);
        float3 _247 = (_51.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _51 = float4(_247.x, _247.y, _247.z, _51.w);
        float3 _254 = _57.xyz * _51.xyz;
        _51 = float4(_254.x, _254.y, _254.z, _51.w);
        float3 _261 = _51.yzx + _51.yzx;
        _51 = float4(_261.x, _261.y, _261.z, _51.w);
        _176.z = _51.x;
        _207.z = _51.y;
    }
    else
    {
        _57.x = unity_SHAr.w;
        _57.y = unity_SHAg.w;
        _57.z = unity_SHAb.w;
        _51.z = unity_SHAr.z;
        _176 = float4(unity_SHAg.xz.x, _176.y, unity_SHAg.xz.y, _176.w);
        _176.y = unity_SHAr.x;
        _176.w = unity_SHAb.x;
        _207 = float4(_207.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _207.w);
        _207.x = unity_SHAr.y;
        _207.w = unity_SHAg.y;
    }
    float3 _314 = max(_57.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _57 = float4(_314.x, _314.y, _314.z, _57.w);
    float3 _322 = _176.yxw / _57.xyz;
    _317 = float4(_322.x, _322.y, _322.z, _317.w);
    _317.x = dot(_317.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _334 = _207.xwy / _57.xyz;
    _317.y = dot(_334, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _51.x = _176.z;
    _51.y = _207.z;
    _334 = _51.zxy / _57.xyz;
    _317.z = dot(_334, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _131 = dot(_317.xyz, _317.xyz);
    _131 = sqrt(_131);
    _364 = 9.9999997473787516355514526367188e-05f < _131;
    _334 = _317.xyz / _131.xxx;
    float3 _375;
    if (_364)
    {
        _375 = _334;
    }
    else
    {
        _375 = float3(0.0f, 1.0f, 0.0f);
    }
    _334 = _375;
    _382 = _207.xwy * _317.yyy;
    float3 _394 = (_317.xxx * _176.yxw) + _382;
    _317 = float4(_394.x, _394.y, _317.z, _394.z);
    float3 _404 = (_317.zzz * _51.zxy) + _317.xyw;
    _317 = float4(_404.x, _404.y, _404.z, _317.w);
    float3 _414 = (_317.xyz * 0.5f.xxx) + _57.xyz;
    _317 = float4(_414.x, _414.y, _414.z, _317.w);
    float3 _420 = max(_317.xyz, 0.0f.xxx);
    _317 = float4(_420.x, _420.y, _420.z, _317.w);
    _131 = dot(_317.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _131 += 0.0500000007450580596923828125f;
    _429 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _440 = _429.xxx * _WorldSpaceLightPos0.xyz;
    _317 = float4(_440.x, _440.y, _440.z, _317.w);
    float3 _449 = (_334 * _131.xxx) + _317.xyz;
    _317 = float4(_449.x, _449.y, _449.z, _317.w);
    float3 _456 = _317.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _317 = float4(_456.x, _456.y, _456.z, _317.w);
    _131 = dot(_317.xyz, _317.xyz);
    _131 = rsqrt(_131);
    float3 _470 = _131.xxx * _317.xyz;
    _317 = float4(_470.x, _470.y, _470.z, _317.w);
    _51.x = _176.y;
    _51.y = _207.x;
    float3 _481 = _51.xyz * 0.5f.xxx;
    _51 = float4(_481.x, _481.y, _481.z, _51.w);
    _176.y = _207.w;
    float3 _489 = _176.xyz * 0.5f.xxx;
    _176 = float4(_489.x, _489.y, _489.z, _176.w);
    _207.x = _176.w;
    float3 _497 = _207.xzy * 0.5f.xxx;
    _207 = float4(_497.x, _497.y, _497.z, _207.w);
    _131 = dot(_51.xyz, _51.xyz);
    _334.x = sqrt(_131);
    _131 = dot(_176.xyz, _176.xyz);
    _334.y = sqrt(_131);
    _131 = dot(_207.xyz, _207.xyz);
    _334.z = sqrt(_131);
    float3 _525 = max(_334, 9.9999997473787516355514526367188e-06f.xxx);
    _51 = float4(_525.x, _51.y, _525.y, _525.z);
    _207.x = _51.y;
    _207.y = _176.y;
    float3 _538 = _207.xyz / _51.xzw;
    _51 = float4(_538.x, _538.y, _538.z, _51.w);
    float3 _544 = (_51.xyz * 0.5f.xxx) + 0.5f.xxx;
    _51 = float4(_544.x, _544.y, _544.z, _51.w);
    float3 _551 = clamp(_51.xyz, 0.0f.xxx, 1.0f.xxx);
    _51 = float4(_551.x, _551.y, _551.z, _51.w);
    float3 _557 = _334 / _57.xyz;
    _176 = float4(_557.x, _557.y, _557.z, _176.w);
    float3 _562 = min(_176.xyz, 1.0f.xxx);
    _176 = float4(_562.x, _562.y, _562.z, _176.w);
    float3 _568 = (_176.xyz * 2.0f.xxx) + 1.0f.xxx;
    _207 = float4(_568.x, _568.y, _568.z, _207.w);
    _334 = (-_176.xyz) + 1.0f.xxx;
    _382 = _176.xyz + 1.0f.xxx;
    _334 /= _382;
    _382 = (-_334) + 1.0f.xxx;
    float3 _587 = (_176.xyz * 2.0f.xxx) + 2.0f.xxx;
    _176 = float4(_587.x, _587.y, _587.z, _176.w);
    float3 _593 = _176.xyz * _382;
    _176 = float4(_593.x, _593.y, _593.z, _176.w);
    float3 _598 = log2(_51.xyz);
    _51 = float4(_598.x, _598.y, _598.z, _51.w);
    float3 _605 = _51.xyz * _207.xyz;
    _51 = float4(_605.x, _605.y, _605.z, _51.w);
    float3 _610 = exp2(_51.xyz);
    _51 = float4(_610.x, _610.y, _610.z, _51.w);
    float3 _619 = (_176.xyz * _51.xyz) + _334;
    _51 = float4(_619.x, _619.y, _619.z, _51.w);
    _622 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _635 = (_57.xyz * _51.xyz) + _622;
    _51 = float4(_635.x, _635.y, _635.z, _51.w);
    float3 _644 = _51.xyz * _Bright.xxx;
    _51 = float4(_644.x, _644.y, _644.z, _51.w);
    float3 _661 = max(_51.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _51 = float4(_661.x, _661.y, _661.z, _51.w);
    float3 _666 = min(_51.xyz, 2.0f.xxx);
    _51 = float4(_666.x, _666.y, _666.z, _51.w);
    _131 = _97.z / _ProjectionParams.y;
    _131 = (-_131) + 1.0f;
    _131 *= _ProjectionParams.z;
    _131 = max(_131, 0.0f);
    _131 *= unity_FogParams.x;
    _131 *= (-_131);
    vs_TEXCOORD4 = exp2(_131);
    gl_Position = _97;
    vs_TEXCOORD1 = _51.xyz;
    vs_TEXCOORD2 = _19.xyz;
    vs_TEXCOORD3 = _317.xyz;
    _714 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _21 = stage_input._21;
    _111 = stage_input._111;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = _714;
    return stage_output;
}
#elif PORT_VS == 14
struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _36 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
};

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4x4 unity_MatrixVP;
    float4 unity_FogParams;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float2 vs_TEXCOORD0;
static float2 _112;
static float vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _112 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float4 _75;
static float3 _121;
static float _134;
static bool _144;
static float4 _177;
static float4 _208;
static float4 _319;
static float3 _335;
static bool _365;
static float3 _383;
static float _430;
static float3 _623;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _75 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _75 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _75;
    _75 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _75;
    _68 = (transpose(unity_MatrixVP)[3] * _68.wwww) + _75;
    vs_TEXCOORD0 = (_112 * 2.0f.xx) + (-1.0f).xx;
    _121 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _134 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _144 = 1.0000000116860974230803549289703e-07f < _134;
    if (_144)
    {
        float3 _155 = _121 + (-_GlobalVolumeMin);
        _26 = float4(_155.x, _155.y, _155.z, _26.w);
        float3 _162 = _26.xyz * _GlobalVolumeInvSize;
        _26 = float4(_162.x, _162.y, _162.z, _26.w);
        float3 _174 = _Volume0.SampleLevel(sampler_Volume0, _26.xyz, 0.0f).xyz;
        _75 = float4(_174.x, _174.y, _174.z, _75.w);
        float3 _183 = _Volume1.SampleLevel(sampler_Volume1, _26.xyz, 0.0f).xyz;
        _177 = float4(_183.x, _183.y, _183.z, _177.w);
        float3 _191 = (_177.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _177 = float4(_191.x, _191.y, _191.z, _177.w);
        float3 _198 = _75.xyz * _177.xyz;
        _177 = float4(_198.x, _198.y, _198.z, _177.w);
        float3 _205 = _177.yxz + _177.yxz;
        _177 = float4(_205.x, _205.y, _177.z, _205.z);
        float3 _214 = _Volume2.SampleLevel(sampler_Volume2, _26.xyz, 0.0f).xyz;
        _208 = float4(_214.x, _214.y, _214.z, _208.w);
        float3 _220 = (_208.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _208 = float4(_220.x, _220.y, _220.z, _208.w);
        float3 _227 = _75.xyz * _208.xyz;
        _208 = float4(_227.x, _227.y, _227.z, _208.w);
        float3 _234 = _208.xzy + _208.xzy;
        _208 = float4(_234.x, _234.y, _208.z, _234.z);
        float3 _242 = _Volume3.SampleLevel(sampler_Volume3, _26.xyz, 0.0f).xyz;
        _26 = float4(_242.x, _242.y, _242.z, _26.w);
        float3 _248 = (_26.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _26 = float4(_248.x, _248.y, _248.z, _26.w);
        float3 _255 = _75.xyz * _26.xyz;
        _26 = float4(_255.x, _255.y, _255.z, _26.w);
        float3 _262 = _26.yzx + _26.yzx;
        _26 = float4(_262.x, _262.y, _262.z, _26.w);
        _177.z = _26.x;
        _208.z = _26.y;
    }
    else
    {
        _75.x = unity_SHAr.w;
        _75.y = unity_SHAg.w;
        _75.z = unity_SHAb.w;
        _26.z = unity_SHAr.z;
        _177 = float4(unity_SHAg.xz.x, _177.y, unity_SHAg.xz.y, _177.w);
        _177.y = unity_SHAr.x;
        _177.w = unity_SHAb.x;
        _208 = float4(_208.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _208.w);
        _208.x = unity_SHAr.y;
        _208.w = unity_SHAg.y;
    }
    float3 _316 = max(_75.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _75 = float4(_316.x, _316.y, _316.z, _75.w);
    float3 _324 = _177.yxw / _75.xyz;
    _319 = float4(_324.x, _324.y, _324.z, _319.w);
    _319.x = dot(_319.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _335 = _208.xwy / _75.xyz;
    _319.y = dot(_335, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _26.x = _177.z;
    _26.y = _208.z;
    _335 = _26.zxy / _75.xyz;
    _319.z = dot(_335, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _134 = dot(_319.xyz, _319.xyz);
    _134 = sqrt(_134);
    _365 = 9.9999997473787516355514526367188e-05f < _134;
    _335 = _319.xyz / _134.xxx;
    float3 _376;
    if (_365)
    {
        _376 = _335;
    }
    else
    {
        _376 = float3(0.0f, 1.0f, 0.0f);
    }
    _335 = _376;
    _383 = _208.xwy * _319.yyy;
    float3 _395 = (_319.xxx * _177.yxw) + _383;
    _319 = float4(_395.x, _395.y, _319.z, _395.z);
    float3 _405 = (_319.zzz * _26.zxy) + _319.xyw;
    _319 = float4(_405.x, _405.y, _405.z, _319.w);
    float3 _415 = (_319.xyz * 0.5f.xxx) + _75.xyz;
    _319 = float4(_415.x, _415.y, _415.z, _319.w);
    float3 _421 = max(_319.xyz, 0.0f.xxx);
    _319 = float4(_421.x, _421.y, _421.z, _319.w);
    _134 = dot(_319.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _134 += 0.0500000007450580596923828125f;
    _430 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _441 = _430.xxx * _WorldSpaceLightPos0.xyz;
    _319 = float4(_441.x, _441.y, _441.z, _319.w);
    float3 _450 = (_335 * _134.xxx) + _319.xyz;
    _319 = float4(_450.x, _450.y, _450.z, _319.w);
    float3 _457 = _319.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _319 = float4(_457.x, _457.y, _457.z, _319.w);
    _134 = dot(_319.xyz, _319.xyz);
    _134 = rsqrt(_134);
    float3 _471 = _134.xxx * _319.xyz;
    _319 = float4(_471.x, _471.y, _471.z, _319.w);
    _26.x = _177.y;
    _26.y = _208.x;
    float3 _482 = _26.xyz * 0.5f.xxx;
    _26 = float4(_482.x, _482.y, _482.z, _26.w);
    _177.y = _208.w;
    float3 _490 = _177.xyz * 0.5f.xxx;
    _177 = float4(_490.x, _490.y, _490.z, _177.w);
    _208.x = _177.w;
    float3 _498 = _208.xzy * 0.5f.xxx;
    _208 = float4(_498.x, _498.y, _498.z, _208.w);
    _134 = dot(_26.xyz, _26.xyz);
    _335.x = sqrt(_134);
    _134 = dot(_177.xyz, _177.xyz);
    _335.y = sqrt(_134);
    _134 = dot(_208.xyz, _208.xyz);
    _335.z = sqrt(_134);
    float3 _526 = max(_335, 9.9999997473787516355514526367188e-06f.xxx);
    _26 = float4(_526.x, _26.y, _526.y, _526.z);
    _208.x = _26.y;
    _208.y = _177.y;
    float3 _539 = _208.xyz / _26.xzw;
    _26 = float4(_539.x, _539.y, _539.z, _26.w);
    float3 _545 = (_26.xyz * 0.5f.xxx) + 0.5f.xxx;
    _26 = float4(_545.x, _545.y, _545.z, _26.w);
    float3 _552 = clamp(_26.xyz, 0.0f.xxx, 1.0f.xxx);
    _26 = float4(_552.x, _552.y, _552.z, _26.w);
    float3 _558 = _335 / _75.xyz;
    _177 = float4(_558.x, _558.y, _558.z, _177.w);
    float3 _563 = min(_177.xyz, 1.0f.xxx);
    _177 = float4(_563.x, _563.y, _563.z, _177.w);
    float3 _569 = (_177.xyz * 2.0f.xxx) + 1.0f.xxx;
    _208 = float4(_569.x, _569.y, _569.z, _208.w);
    _335 = (-_177.xyz) + 1.0f.xxx;
    _383 = _177.xyz + 1.0f.xxx;
    _335 /= _383;
    _383 = (-_335) + 1.0f.xxx;
    float3 _588 = (_177.xyz * 2.0f.xxx) + 2.0f.xxx;
    _177 = float4(_588.x, _588.y, _588.z, _177.w);
    float3 _594 = _177.xyz * _383;
    _177 = float4(_594.x, _594.y, _594.z, _177.w);
    float3 _599 = log2(_26.xyz);
    _26 = float4(_599.x, _599.y, _599.z, _26.w);
    float3 _606 = _26.xyz * _208.xyz;
    _26 = float4(_606.x, _606.y, _606.z, _26.w);
    float3 _611 = exp2(_26.xyz);
    _26 = float4(_611.x, _611.y, _611.z, _26.w);
    float3 _620 = (_177.xyz * _26.xyz) + _335;
    _26 = float4(_620.x, _620.y, _620.z, _26.w);
    _623 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _636 = (_75.xyz * _26.xyz) + _623;
    _26 = float4(_636.x, _636.y, _636.z, _26.w);
    float3 _645 = _26.xyz * _Bright.xxx;
    _26 = float4(_645.x, _645.y, _645.z, _26.w);
    float3 _662 = max(_26.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _26 = float4(_662.x, _662.y, _662.z, _26.w);
    float3 _667 = min(_26.xyz, 2.0f.xxx);
    _26 = float4(_667.x, _667.y, _667.z, _26.w);
    _134 = _68.z / _ProjectionParams.y;
    _134 = (-_134) + 1.0f;
    _134 *= _ProjectionParams.z;
    _134 = max(_134, 0.0f);
    _134 *= unity_FogParams.x;
    _134 *= (-_134);
    vs_TEXCOORD4 = exp2(_134);
    gl_Position = _68;
    vs_TEXCOORD1 = _26.xyz;
    vs_TEXCOORD2 = _121;
    vs_TEXCOORD3 = _319.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _112 = stage_input._112;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    return stage_output;
}
#elif PORT_VS == 15
cbuffer OVR_multiview
{
    uint gl_ViewID;
    uint numViews_2;
};

struct unity_Builtins0Array_Type
{
    float4x4 unity_ObjectToWorldArray;
    float4x4 unity_WorldToObjectArray;
};

#ifndef SPIRV_CROSS_CONSTANT_ID_0
#define SPIRV_CROSS_CONSTANT_ID_0 2
#endif
static const int _43 = SPIRV_CROSS_CONSTANT_ID_0;

cbuffer UnityDrawCallInfo
{
    int unity_BaseInstanceID;
    int _UnityDrawCallInfo_m4;
};

cbuffer UnityInstancing_PerDraw0
{
    unity_Builtins0Array_Type unity_Builtins0Array[2];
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

cbuffer PortVertexGlobals
{
    float4 _ProjectionParams;
    float4 _WorldSpaceLightPos0;
    float4 unity_SHAr;
    float4 unity_SHAg;
    float4 unity_SHAb;
    float4 unity_FogParams;
    float4 _LightColor0;
    float3 _GlobalVolumeMin;
    float3 _GlobalVolumeInvSize;
    float _Bright;
    float _MinLight;
};

Texture3D<float4> _Volume0;
SamplerState sampler_Volume0;
Texture3D<float4> _Volume1;
SamplerState sampler_Volume1;
Texture3D<float4> _Volume2;
SamplerState sampler_Volume2;
Texture3D<float4> _Volume3;
SamplerState sampler_Volume3;

static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _36;
static float2 vs_TEXCOORD0;
static float2 _135;
static float vs_TEXCOORD4;
static float3 vs_TEXCOORD1;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static uint _739;

struct SPIRV_Cross_Input
{
    float4 _36 : POSITION;
    float2 _135 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static int _20;
static float4 _34;
static float4 _74;
static float4 _81;
static float3 _144;
static float _157;
static bool _169;
static float4 _203;
static float4 _234;
static float4 _344;
static float3 _360;
static bool _390;
static float3 _408;
static float _455;
static float3 _648;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _20 = int(gl_ViewID) << 2;
    _8 = _8 << 3;
    _34 = _36.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _36.xxxx) + _34;
    _34 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _36.zzzz) + _34;
    _74 = _34 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    _81 = _74.yyyy * transpose(unity_StereoMatrixVP[uint(_20 + 1) / 4u])[uint(_20 + 1) % 4u];
    _81 = (transpose(unity_StereoMatrixVP[uint(_20) / 4u])[uint(_20) % 4u] * _74.xxxx) + _81;
    _81 = (transpose(unity_StereoMatrixVP[uint(_20 + 2) / 4u])[uint(_20 + 2) % 4u] * _74.zzzz) + _81;
    _74 = (transpose(unity_StereoMatrixVP[uint(_20 + 3) / 4u])[uint(_20 + 3) % 4u] * _74.wwww) + _81;
    vs_TEXCOORD0 = (_135 * 2.0f.xx) + (-1.0f).xx;
    _144 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _36.www) + _34.xyz;
    _157 = dot(_GlobalVolumeInvSize, 1.0f.xxx);
    _169 = 1.0000000116860974230803549289703e-07f < _157;
    if (_169)
    {
        float3 _181 = _144 + (-_GlobalVolumeMin);
        _34 = float4(_181.x, _181.y, _181.z, _34.w);
        float3 _188 = _34.xyz * _GlobalVolumeInvSize;
        _34 = float4(_188.x, _188.y, _188.z, _34.w);
        float3 _200 = _Volume0.SampleLevel(sampler_Volume0, _34.xyz, 0.0f).xyz;
        _81 = float4(_200.x, _200.y, _200.z, _81.w);
        float3 _209 = _Volume1.SampleLevel(sampler_Volume1, _34.xyz, 0.0f).xyz;
        _203 = float4(_209.x, _209.y, _209.z, _203.w);
        float3 _217 = (_203.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _203 = float4(_217.x, _217.y, _217.z, _203.w);
        float3 _224 = _81.xyz * _203.xyz;
        _203 = float4(_224.x, _224.y, _224.z, _203.w);
        float3 _231 = _203.yxz + _203.yxz;
        _203 = float4(_231.x, _231.y, _203.z, _231.z);
        float3 _240 = _Volume2.SampleLevel(sampler_Volume2, _34.xyz, 0.0f).xyz;
        _234 = float4(_240.x, _240.y, _240.z, _234.w);
        float3 _246 = (_234.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _234 = float4(_246.x, _246.y, _246.z, _234.w);
        float3 _253 = _81.xyz * _234.xyz;
        _234 = float4(_253.x, _253.y, _253.z, _234.w);
        float3 _260 = _234.xzy + _234.xzy;
        _234 = float4(_260.x, _260.y, _234.z, _260.z);
        float3 _268 = _Volume3.SampleLevel(sampler_Volume3, _34.xyz, 0.0f).xyz;
        _34 = float4(_268.x, _268.y, _268.z, _34.w);
        float3 _274 = (_34.xyz * 2.0f.xxx) + (-1.0f).xxx;
        _34 = float4(_274.x, _274.y, _274.z, _34.w);
        float3 _281 = _81.xyz * _34.xyz;
        _34 = float4(_281.x, _281.y, _281.z, _34.w);
        float3 _288 = _34.yzx + _34.yzx;
        _34 = float4(_288.x, _288.y, _288.z, _34.w);
        _203.z = _34.x;
        _234.z = _34.y;
    }
    else
    {
        _81.x = unity_SHAr.w;
        _81.y = unity_SHAg.w;
        _81.z = unity_SHAb.w;
        _34.z = unity_SHAr.z;
        _203 = float4(unity_SHAg.xz.x, _203.y, unity_SHAg.xz.y, _203.w);
        _203.y = unity_SHAr.x;
        _203.w = unity_SHAb.x;
        _234 = float4(_234.x, unity_SHAb.yz.x, unity_SHAb.yz.y, _234.w);
        _234.x = unity_SHAr.y;
        _234.w = unity_SHAg.y;
    }
    float3 _341 = max(_81.xyz, 9.9999997473787516355514526367188e-06f.xxx);
    _81 = float4(_341.x, _341.y, _341.z, _81.w);
    float3 _349 = _203.yxw / _81.xyz;
    _344 = float4(_349.x, _349.y, _349.z, _344.w);
    _344.x = dot(_344.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _360 = _234.xwy / _81.xyz;
    _344.y = dot(_360, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _34.x = _203.z;
    _34.y = _234.z;
    _360 = _34.zxy / _81.xyz;
    _344.z = dot(_360, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _157 = dot(_344.xyz, _344.xyz);
    _157 = sqrt(_157);
    _390 = 9.9999997473787516355514526367188e-05f < _157;
    _360 = _344.xyz / _157.xxx;
    float3 _401;
    if (_390)
    {
        _401 = _360;
    }
    else
    {
        _401 = float3(0.0f, 1.0f, 0.0f);
    }
    _360 = _401;
    _408 = _234.xwy * _344.yyy;
    float3 _420 = (_344.xxx * _203.yxw) + _408;
    _344 = float4(_420.x, _420.y, _344.z, _420.z);
    float3 _430 = (_344.zzz * _34.zxy) + _344.xyw;
    _344 = float4(_430.x, _430.y, _430.z, _344.w);
    float3 _440 = (_344.xyz * 0.5f.xxx) + _81.xyz;
    _344 = float4(_440.x, _440.y, _440.z, _344.w);
    float3 _446 = max(_344.xyz, 0.0f.xxx);
    _344 = float4(_446.x, _446.y, _446.z, _344.w);
    _157 = dot(_344.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    _157 += 0.0500000007450580596923828125f;
    _455 = dot(_LightColor0.xyz, float3(0.2125999927520751953125f, 0.715200006961822509765625f, 0.072200000286102294921875f));
    float3 _466 = _455.xxx * _WorldSpaceLightPos0.xyz;
    _344 = float4(_466.x, _466.y, _466.z, _344.w);
    float3 _475 = (_360 * _157.xxx) + _344.xyz;
    _344 = float4(_475.x, _475.y, _475.z, _344.w);
    float3 _482 = _344.xyz + float3(0.0f, 0.0199999995529651641845703125f, 0.0f);
    _344 = float4(_482.x, _482.y, _482.z, _344.w);
    _157 = dot(_344.xyz, _344.xyz);
    _157 = rsqrt(_157);
    float3 _496 = _157.xxx * _344.xyz;
    _344 = float4(_496.x, _496.y, _496.z, _344.w);
    _34.x = _203.y;
    _34.y = _234.x;
    float3 _507 = _34.xyz * 0.5f.xxx;
    _34 = float4(_507.x, _507.y, _507.z, _34.w);
    _203.y = _234.w;
    float3 _515 = _203.xyz * 0.5f.xxx;
    _203 = float4(_515.x, _515.y, _515.z, _203.w);
    _234.x = _203.w;
    float3 _523 = _234.xzy * 0.5f.xxx;
    _234 = float4(_523.x, _523.y, _523.z, _234.w);
    _157 = dot(_34.xyz, _34.xyz);
    _360.x = sqrt(_157);
    _157 = dot(_203.xyz, _203.xyz);
    _360.y = sqrt(_157);
    _157 = dot(_234.xyz, _234.xyz);
    _360.z = sqrt(_157);
    float3 _551 = max(_360, 9.9999997473787516355514526367188e-06f.xxx);
    _34 = float4(_551.x, _34.y, _551.y, _551.z);
    _234.x = _34.y;
    _234.y = _203.y;
    float3 _564 = _234.xyz / _34.xzw;
    _34 = float4(_564.x, _564.y, _564.z, _34.w);
    float3 _570 = (_34.xyz * 0.5f.xxx) + 0.5f.xxx;
    _34 = float4(_570.x, _570.y, _570.z, _34.w);
    float3 _577 = clamp(_34.xyz, 0.0f.xxx, 1.0f.xxx);
    _34 = float4(_577.x, _577.y, _577.z, _34.w);
    float3 _583 = _360 / _81.xyz;
    _203 = float4(_583.x, _583.y, _583.z, _203.w);
    float3 _588 = min(_203.xyz, 1.0f.xxx);
    _203 = float4(_588.x, _588.y, _588.z, _203.w);
    float3 _594 = (_203.xyz * 2.0f.xxx) + 1.0f.xxx;
    _234 = float4(_594.x, _594.y, _594.z, _234.w);
    _360 = (-_203.xyz) + 1.0f.xxx;
    _408 = _203.xyz + 1.0f.xxx;
    _360 /= _408;
    _408 = (-_360) + 1.0f.xxx;
    float3 _613 = (_203.xyz * 2.0f.xxx) + 2.0f.xxx;
    _203 = float4(_613.x, _613.y, _613.z, _203.w);
    float3 _619 = _203.xyz * _408;
    _203 = float4(_619.x, _619.y, _619.z, _203.w);
    float3 _624 = log2(_34.xyz);
    _34 = float4(_624.x, _624.y, _624.z, _34.w);
    float3 _631 = _34.xyz * _234.xyz;
    _34 = float4(_631.x, _631.y, _631.z, _34.w);
    float3 _636 = exp2(_34.xyz);
    _34 = float4(_636.x, _636.y, _636.z, _34.w);
    float3 _645 = (_203.xyz * _34.xyz) + _360;
    _34 = float4(_645.x, _645.y, _645.z, _34.w);
    _648 = _LightColor0.xyz * 0.60000002384185791015625f.xxx;
    float3 _661 = (_81.xyz * _34.xyz) + _648;
    _34 = float4(_661.x, _661.y, _661.z, _34.w);
    float3 _670 = _34.xyz * _Bright.xxx;
    _34 = float4(_670.x, _670.y, _670.z, _34.w);
    float3 _687 = max(_34.xyz, float3(float3(_MinLight, _MinLight, _MinLight)));
    _34 = float4(_687.x, _687.y, _687.z, _34.w);
    float3 _692 = min(_34.xyz, 2.0f.xxx);
    _34 = float4(_692.x, _692.y, _692.z, _34.w);
    _157 = _74.z / _ProjectionParams.y;
    _157 = (-_157) + 1.0f;
    _157 *= _ProjectionParams.z;
    _157 = max(_157, 0.0f);
    _157 *= unity_FogParams.x;
    _157 *= (-_157);
    vs_TEXCOORD4 = exp2(_157);
    gl_Position = _74;
    vs_TEXCOORD1 = _34.xyz;
    vs_TEXCOORD2 = _144;
    vs_TEXCOORD3 = _344.xyz;
    _739 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _36 = stage_input._36;
    _135 = stage_input._135;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD4;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD3 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD4 = vs_TEXCOORD3;
    stage_output.io_TEXCOORD5 = _739;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float _EyeGlint;


static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _405;

struct SPIRV_Cross_Output
{
    float4 _405 : SV_Target0;
};

static float3 _9;
static bool _28;
static float3 _48;
static float4 _55;
static float _61;
static int _77;
static int _83;
static bool _88;
static float _97;
static float3 _100;
static float3 _105;
static float3 _110;
static float _140;
static bool _166;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _9.x = (-_9.x) + 1.0f;
    _28 = _9.x < 0.0f;
    _9.x = sqrt(_9.x);
    if ((int(_28) * (-1)) != 0)
    {
        discard;
    }
    float2 _50 = ddx_coarse(vs_TEXCOORD0);
    _48 = float3(_50.x, _50.y, _48.z);
    float2 _58 = ddy_coarse(vs_TEXCOORD0.yx);
    _55 = float4(_58.x, _58.y, _55.z, _55.w);
    _61 = _48.y * _55.y;
    _61 = (_48.x * _55.x) + (-_61);
    _77 = int((0.0f < _61) ? 4294967295u : 0u);
    _83 = int((_61 < 0.0f) ? 4294967295u : 0u);
    _88 = 9.9999999600419720025001879548654e-13f < abs(_61);
    _77 = (-_77) + _83;
    _97 = float(_77);
    _100 = ddy_coarse(vs_TEXCOORD2);
    _105 = _48.yyy * _100;
    _110 = ddx_coarse(vs_TEXCOORD2);
    _105 = (_110 * _55.xxx) + (-_105);
    float3 _123 = _55.yyy * _110;
    _55 = float4(_123.x, _123.y, _55.z, _123.z);
    float3 _133 = (_100 * _48.xxx) + (-_55.xyw);
    _55 = float4(_133.x, _133.y, _55.z, _133.z);
    _48.x = dot(_105, _105);
    _140 = rsqrt(_48.x);
    _28 = 9.9999996826552253889678874634872e-21f < _48.x;
    _28 = _28 && _88;
    _100 = _140.xxx * _105;
    _100 = _97.xxx * _100;
    _140 = dot(_55.xyw, _55.xyw);
    _61 = rsqrt(_140);
    _166 = 9.9999996826552253889678874634872e-21f < _140;
    _28 = _166 && _28;
    float3 _176 = _61.xxx * _55.xyw;
    _55 = float4(_176.x, _176.y, _55.z, _176.z);
    float3 _183 = _97.xxx * _55.xyw;
    _55 = float4(_183.x, _183.y, _183.z, _55.w);
    _105 = _55.yzx * _100.zxy;
    _105 = (_100.yzx * _55.zxy) + (-_105);
    float3 _203 = _55.xyz * vs_TEXCOORD0.yyy;
    _55 = float4(_203.x, _203.y, _203.z, _55.w);
    float3 _212 = (_100 * vs_TEXCOORD0.xxx) + _55.xyz;
    _55 = float4(_212.x, _212.y, _212.z, _55.w);
    _140 = dot(_105, _105);
    _140 = rsqrt(_140);
    _100 = _140.xxx * _105;
    _105 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _140 = dot(_105, _105);
    _140 = rsqrt(_140);
    _110 = _140.xxx * _105;
    _105 = (_105 * _140.xxx) + vs_TEXCOORD3;
    _140 = dot(_100, _110);
    _166 = _140 < 0.0f;
    float _256;
    if (_166)
    {
        _256 = -_9.x;
    }
    else
    {
        _256 = _9.x;
    }
    _140 = _256;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = ((-_9.x) * 0.550000011920928955078125f) + 1.0f;
    float3 _290 = (_100 * _140.xxx) + _55.xyz;
    _55 = float4(_290.x, _290.y, _290.z, _55.w);
    _140 = dot(_55.xyz, _55.xyz);
    _140 = rsqrt(_140);
    float3 _304 = _140.xxx * _55.xyz;
    _55 = float4(_304.x, _304.y, _304.z, _55.w);
    float3 _309;
    if (_28)
    {
        _309 = _55.xyz;
    }
    else
    {
        _309 = _110;
    }
    _48 = _309;
    _55.x = dot(_105, _105);
    _55.x = rsqrt(_55.x);
    float3 _328 = _55.xxx * _105;
    _55 = float4(_328.x, _328.y, _328.z, _55.w);
    _55.x = dot(_48, _55.xyz);
    _55.x = clamp(_55.x, 0.0f, 1.0f);
    _48.x = dot(_48, vs_TEXCOORD3);
    _48.x = (_48.x * 0.5f) + 0.5f;
    _48.x = clamp(_48.x, 0.0f, 1.0f);
    _48.x = (_48.x * 0.60000002384185791015625f) + 0.4000000059604644775390625f;
    _9.x *= _48.x;
    _48.x = log2(_55.x);
    _48.x *= 48.0f;
    _48.x = exp2(_48.x);
    _48.x *= _EyeGlint;
    _48 = _48.xxx * float3(1.0f, 0.85000002384185791015625f, 0.85000002384185791015625f);
    _9 = (_9.xxx * float3(0.17000000178813934326171875f, 0.007000000216066837310791015625f, 0.007000000216066837310791015625f)) + _48;
    _9 *= vs_TEXCOORD1;
    _405 = float4(_9.x, _9.y, _9.z, _405.w);
    _405.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._405 = _405;
    return stage_output;
}
#elif PORT_FS == 1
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

float _EyeGlint;


static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float4 _421;

struct SPIRV_Cross_Output
{
    float4 _421 : SV_Target0;
};

static float3 _9;
static bool _28;
static float3 _48;
static float4 _55;
static float _61;
static int _77;
static int _83;
static bool _88;
static float _97;
static float3 _100;
static float3 _105;
static float3 _110;
static float _140;
static bool _166;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _9.x = (-_9.x) + 1.0f;
    _28 = _9.x < 0.0f;
    _9.x = sqrt(_9.x);
    if ((int(_28) * (-1)) != 0)
    {
        discard;
    }
    float2 _50 = ddx_coarse(vs_TEXCOORD0);
    _48 = float3(_50.x, _50.y, _48.z);
    float2 _58 = ddy_coarse(vs_TEXCOORD0.yx);
    _55 = float4(_58.x, _58.y, _55.z, _55.w);
    _61 = _48.y * _55.y;
    _61 = (_48.x * _55.x) + (-_61);
    _77 = int((0.0f < _61) ? 4294967295u : 0u);
    _83 = int((_61 < 0.0f) ? 4294967295u : 0u);
    _88 = 9.9999999600419720025001879548654e-13f < abs(_61);
    _77 = (-_77) + _83;
    _97 = float(_77);
    _100 = ddy_coarse(vs_TEXCOORD2);
    _105 = _48.yyy * _100;
    _110 = ddx_coarse(vs_TEXCOORD2);
    _105 = (_110 * _55.xxx) + (-_105);
    float3 _123 = _55.yyy * _110;
    _55 = float4(_123.x, _123.y, _55.z, _123.z);
    float3 _133 = (_100 * _48.xxx) + (-_55.xyw);
    _55 = float4(_133.x, _133.y, _55.z, _133.z);
    _48.x = dot(_105, _105);
    _140 = rsqrt(_48.x);
    _28 = 9.9999996826552253889678874634872e-21f < _48.x;
    _28 = _28 && _88;
    _100 = _140.xxx * _105;
    _100 = _97.xxx * _100;
    _140 = dot(_55.xyw, _55.xyw);
    _61 = rsqrt(_140);
    _166 = 9.9999996826552253889678874634872e-21f < _140;
    _28 = _166 && _28;
    float3 _176 = _61.xxx * _55.xyw;
    _55 = float4(_176.x, _176.y, _55.z, _176.z);
    float3 _183 = _97.xxx * _55.xyw;
    _55 = float4(_183.x, _183.y, _183.z, _55.w);
    _105 = _55.yzx * _100.zxy;
    _105 = (_100.yzx * _55.zxy) + (-_105);
    float3 _203 = _55.xyz * vs_TEXCOORD0.yyy;
    _55 = float4(_203.x, _203.y, _203.z, _55.w);
    float3 _212 = (_100 * vs_TEXCOORD0.xxx) + _55.xyz;
    _55 = float4(_212.x, _212.y, _212.z, _55.w);
    _140 = dot(_105, _105);
    _140 = rsqrt(_140);
    _100 = _140.xxx * _105;
    _105 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _140 = dot(_105, _105);
    _140 = rsqrt(_140);
    _110 = _140.xxx * _105;
    _105 = (_105 * _140.xxx) + vs_TEXCOORD3;
    _140 = dot(_100, _110);
    _166 = _140 < 0.0f;
    float _269;
    if (_166)
    {
        _269 = -_9.x;
    }
    else
    {
        _269 = _9.x;
    }
    _140 = _269;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = ((-_9.x) * 0.550000011920928955078125f) + 1.0f;
    float3 _303 = (_100 * _140.xxx) + _55.xyz;
    _55 = float4(_303.x, _303.y, _303.z, _55.w);
    _140 = dot(_55.xyz, _55.xyz);
    _140 = rsqrt(_140);
    float3 _317 = _140.xxx * _55.xyz;
    _55 = float4(_317.x, _317.y, _317.z, _55.w);
    float3 _322;
    if (_28)
    {
        _322 = _55.xyz;
    }
    else
    {
        _322 = _110;
    }
    _48 = _322;
    _55.x = dot(_105, _105);
    _55.x = rsqrt(_55.x);
    float3 _341 = _55.xxx * _105;
    _55 = float4(_341.x, _341.y, _341.z, _55.w);
    _55.x = dot(_48, _55.xyz);
    _55.x = clamp(_55.x, 0.0f, 1.0f);
    _48.x = dot(_48, vs_TEXCOORD3);
    _48.x = (_48.x * 0.5f) + 0.5f;
    _48.x = clamp(_48.x, 0.0f, 1.0f);
    _48.x = (_48.x * 0.60000002384185791015625f) + 0.4000000059604644775390625f;
    _9.x *= _48.x;
    _48.x = log2(_55.x);
    _48.x *= 48.0f;
    _48.x = exp2(_48.x);
    _48.x *= _EyeGlint;
    _48 = _48.xxx * float3(1.0f, 0.85000002384185791015625f, 0.85000002384185791015625f);
    _9 = (_9.xxx * float3(0.17000000178813934326171875f, 0.007000000216066837310791015625f, 0.007000000216066837310791015625f)) + _48;
    _9 *= vs_TEXCOORD1;
    _421 = float4(_9.x, _9.y, _9.z, _421.w);
    _421.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._421 = _421;
    return stage_output;
}
#elif PORT_FS == 2
float3 _WorldSpaceCameraPos;
float4 unity_FogColor;
float _EyeGlint;


static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float vs_TEXCOORD4;
static float4 _425;

struct SPIRV_Cross_Output
{
    float4 _425 : SV_Target0;
};

static float3 _9;
static bool _28;
static float3 _48;
static float4 _55;
static float _61;
static int _77;
static int _83;
static bool _88;
static float _97;
static float3 _100;
static float3 _105;
static float3 _110;
static float _140;
static bool _166;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _9.x = (-_9.x) + 1.0f;
    _28 = _9.x < 0.0f;
    _9.x = sqrt(_9.x);
    if ((int(_28) * (-1)) != 0)
    {
        discard;
    }
    float2 _50 = ddx_coarse(vs_TEXCOORD0);
    _48 = float3(_50.x, _50.y, _48.z);
    float2 _58 = ddy_coarse(vs_TEXCOORD0.yx);
    _55 = float4(_58.x, _58.y, _55.z, _55.w);
    _61 = _48.y * _55.y;
    _61 = (_48.x * _55.x) + (-_61);
    _77 = int((0.0f < _61) ? 4294967295u : 0u);
    _83 = int((_61 < 0.0f) ? 4294967295u : 0u);
    _88 = 9.9999999600419720025001879548654e-13f < abs(_61);
    _77 = (-_77) + _83;
    _97 = float(_77);
    _100 = ddy_coarse(vs_TEXCOORD2);
    _105 = _48.yyy * _100;
    _110 = ddx_coarse(vs_TEXCOORD2);
    _105 = (_110 * _55.xxx) + (-_105);
    float3 _123 = _55.yyy * _110;
    _55 = float4(_123.x, _123.y, _55.z, _123.z);
    float3 _133 = (_100 * _48.xxx) + (-_55.xyw);
    _55 = float4(_133.x, _133.y, _55.z, _133.z);
    _48.x = dot(_105, _105);
    _140 = rsqrt(_48.x);
    _28 = 9.9999996826552253889678874634872e-21f < _48.x;
    _28 = _28 && _88;
    _100 = _140.xxx * _105;
    _100 = _97.xxx * _100;
    _140 = dot(_55.xyw, _55.xyw);
    _61 = rsqrt(_140);
    _166 = 9.9999996826552253889678874634872e-21f < _140;
    _28 = _166 && _28;
    float3 _176 = _61.xxx * _55.xyw;
    _55 = float4(_176.x, _176.y, _55.z, _176.z);
    float3 _183 = _97.xxx * _55.xyw;
    _55 = float4(_183.x, _183.y, _183.z, _55.w);
    _105 = _55.yzx * _100.zxy;
    _105 = (_100.yzx * _55.zxy) + (-_105);
    float3 _203 = _55.xyz * vs_TEXCOORD0.yyy;
    _55 = float4(_203.x, _203.y, _203.z, _55.w);
    float3 _212 = (_100 * vs_TEXCOORD0.xxx) + _55.xyz;
    _55 = float4(_212.x, _212.y, _212.z, _55.w);
    _140 = dot(_105, _105);
    _140 = rsqrt(_140);
    _100 = _140.xxx * _105;
    _105 = (-vs_TEXCOORD2) + _WorldSpaceCameraPos;
    _140 = dot(_105, _105);
    _140 = rsqrt(_140);
    _110 = _140.xxx * _105;
    _105 = (_105 * _140.xxx) + vs_TEXCOORD3;
    _140 = dot(_100, _110);
    _166 = _140 < 0.0f;
    float _256;
    if (_166)
    {
        _256 = -_9.x;
    }
    else
    {
        _256 = _9.x;
    }
    _140 = _256;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = ((-_9.x) * 0.550000011920928955078125f) + 1.0f;
    float3 _290 = (_100 * _140.xxx) + _55.xyz;
    _55 = float4(_290.x, _290.y, _290.z, _55.w);
    _140 = dot(_55.xyz, _55.xyz);
    _140 = rsqrt(_140);
    float3 _304 = _140.xxx * _55.xyz;
    _55 = float4(_304.x, _304.y, _304.z, _55.w);
    float3 _309;
    if (_28)
    {
        _309 = _55.xyz;
    }
    else
    {
        _309 = _110;
    }
    _48 = _309;
    _55.x = dot(_105, _105);
    _55.x = rsqrt(_55.x);
    float3 _328 = _55.xxx * _105;
    _55 = float4(_328.x, _328.y, _328.z, _55.w);
    _55.x = dot(_48, _55.xyz);
    _55.x = clamp(_55.x, 0.0f, 1.0f);
    _48.x = dot(_48, vs_TEXCOORD3);
    _48.x = (_48.x * 0.5f) + 0.5f;
    _48.x = clamp(_48.x, 0.0f, 1.0f);
    _48.x = (_48.x * 0.60000002384185791015625f) + 0.4000000059604644775390625f;
    _9.x *= _48.x;
    _48.x = log2(_55.x);
    _48.x *= 48.0f;
    _48.x = exp2(_48.x);
    _48.x *= _EyeGlint;
    _48 = _48.xxx * float3(1.0f, 0.85000002384185791015625f, 0.85000002384185791015625f);
    _9 = (_9.xxx * float3(0.17000000178813934326171875f, 0.007000000216066837310791015625f, 0.007000000216066837310791015625f)) + _48;
    _9 = (_9 * vs_TEXCOORD1) + (-unity_FogColor.xyz);
    _61 = vs_TEXCOORD4;
    _61 = clamp(_61, 0.0f, 1.0f);
    _9 = (_61.xxx * _9) + unity_FogColor.xyz;
    _425 = float4(_9.x, _9.y, _9.z, _425.w);
    _425.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._425 = _425;
    return stage_output;
}
#elif PORT_FS == 3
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

float4 unity_FogColor;
float _EyeGlint;


static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD2;
static float3 vs_TEXCOORD3;
static float3 vs_TEXCOORD1;
static float vs_TEXCOORD4;
static float4 _440;

struct SPIRV_Cross_Output
{
    float4 _440 : SV_Target0;
};

static float3 _9;
static bool _28;
static float3 _48;
static float4 _55;
static float _61;
static int _77;
static int _83;
static bool _88;
static float _97;
static float3 _100;
static float3 _105;
static float3 _110;
static float _140;
static bool _166;

void frag_inner()
{
    _9.x = dot(vs_TEXCOORD0, vs_TEXCOORD0);
    _9.x = (-_9.x) + 1.0f;
    _28 = _9.x < 0.0f;
    _9.x = sqrt(_9.x);
    if ((int(_28) * (-1)) != 0)
    {
        discard;
    }
    float2 _50 = ddx_coarse(vs_TEXCOORD0);
    _48 = float3(_50.x, _50.y, _48.z);
    float2 _58 = ddy_coarse(vs_TEXCOORD0.yx);
    _55 = float4(_58.x, _58.y, _55.z, _55.w);
    _61 = _48.y * _55.y;
    _61 = (_48.x * _55.x) + (-_61);
    _77 = int((0.0f < _61) ? 4294967295u : 0u);
    _83 = int((_61 < 0.0f) ? 4294967295u : 0u);
    _88 = 9.9999999600419720025001879548654e-13f < abs(_61);
    _77 = (-_77) + _83;
    _97 = float(_77);
    _100 = ddy_coarse(vs_TEXCOORD2);
    _105 = _48.yyy * _100;
    _110 = ddx_coarse(vs_TEXCOORD2);
    _105 = (_110 * _55.xxx) + (-_105);
    float3 _123 = _55.yyy * _110;
    _55 = float4(_123.x, _123.y, _55.z, _123.z);
    float3 _133 = (_100 * _48.xxx) + (-_55.xyw);
    _55 = float4(_133.x, _133.y, _55.z, _133.z);
    _48.x = dot(_105, _105);
    _140 = rsqrt(_48.x);
    _28 = 9.9999996826552253889678874634872e-21f < _48.x;
    _28 = _28 && _88;
    _100 = _140.xxx * _105;
    _100 = _97.xxx * _100;
    _140 = dot(_55.xyw, _55.xyw);
    _61 = rsqrt(_140);
    _166 = 9.9999996826552253889678874634872e-21f < _140;
    _28 = _166 && _28;
    float3 _176 = _61.xxx * _55.xyw;
    _55 = float4(_176.x, _176.y, _55.z, _176.z);
    float3 _183 = _97.xxx * _55.xyw;
    _55 = float4(_183.x, _183.y, _183.z, _55.w);
    _105 = _55.yzx * _100.zxy;
    _105 = (_100.yzx * _55.zxy) + (-_105);
    float3 _203 = _55.xyz * vs_TEXCOORD0.yyy;
    _55 = float4(_203.x, _203.y, _203.z, _55.w);
    float3 _212 = (_100 * vs_TEXCOORD0.xxx) + _55.xyz;
    _55 = float4(_212.x, _212.y, _212.z, _55.w);
    _140 = dot(_105, _105);
    _140 = rsqrt(_140);
    _100 = _140.xxx * _105;
    _105 = (-vs_TEXCOORD2) + unity_StereoWorldSpaceCameraPos[0];
    _140 = dot(_105, _105);
    _140 = rsqrt(_140);
    _110 = _140.xxx * _105;
    _105 = (_105 * _140.xxx) + vs_TEXCOORD3;
    _140 = dot(_100, _110);
    _166 = _140 < 0.0f;
    float _269;
    if (_166)
    {
        _269 = -_9.x;
    }
    else
    {
        _269 = _9.x;
    }
    _140 = _269;
    _9.x = (-_9.x) + 1.0f;
    _9.x *= _9.x;
    _9.x = ((-_9.x) * 0.550000011920928955078125f) + 1.0f;
    float3 _303 = (_100 * _140.xxx) + _55.xyz;
    _55 = float4(_303.x, _303.y, _303.z, _55.w);
    _140 = dot(_55.xyz, _55.xyz);
    _140 = rsqrt(_140);
    float3 _317 = _140.xxx * _55.xyz;
    _55 = float4(_317.x, _317.y, _317.z, _55.w);
    float3 _322;
    if (_28)
    {
        _322 = _55.xyz;
    }
    else
    {
        _322 = _110;
    }
    _48 = _322;
    _55.x = dot(_105, _105);
    _55.x = rsqrt(_55.x);
    float3 _341 = _55.xxx * _105;
    _55 = float4(_341.x, _341.y, _341.z, _55.w);
    _55.x = dot(_48, _55.xyz);
    _55.x = clamp(_55.x, 0.0f, 1.0f);
    _48.x = dot(_48, vs_TEXCOORD3);
    _48.x = (_48.x * 0.5f) + 0.5f;
    _48.x = clamp(_48.x, 0.0f, 1.0f);
    _48.x = (_48.x * 0.60000002384185791015625f) + 0.4000000059604644775390625f;
    _9.x *= _48.x;
    _48.x = log2(_55.x);
    _48.x *= 48.0f;
    _48.x = exp2(_48.x);
    _48.x *= _EyeGlint;
    _48 = _48.xxx * float3(1.0f, 0.85000002384185791015625f, 0.85000002384185791015625f);
    _9 = (_9.xxx * float3(0.17000000178813934326171875f, 0.007000000216066837310791015625f, 0.007000000216066837310791015625f)) + _48;
    _9 = (_9 * vs_TEXCOORD1) + (-unity_FogColor.xyz);
    _61 = vs_TEXCOORD4;
    _61 = clamp(_61, 0.0f, 1.0f);
    _9 = (_61.xxx * _9) + unity_FogColor.xyz;
    _440 = float4(_9.x, _9.y, _9.z, _440.w);
    _440.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD2 = stage_input.io_TEXCOORD3;
    vs_TEXCOORD3 = stage_input.io_TEXCOORD4;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    vs_TEXCOORD4 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._440 = _440;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
