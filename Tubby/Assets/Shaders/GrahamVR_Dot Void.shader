// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Dot Void"
{
    Properties
    {
        _Back ("Background", Color) = (0, 0, 0, 1)
        _Dot ("Dot Colour", Color) = (0.41999998688697815, 0.46000000834465027, 0.5, 1)
        _Tint ("Haze / Glow Tint", Color) = (0.16500000655651093, 0.8399999737739563, 0.9200000166893005, 1)
        _Spacing ("Wall Dot Spacing (m)", Float) = 0.8999999761581421
        _FloorSpacing ("Floor Dot Spacing (m)", Float) = 0.550000011920929
        _DotSize ("Dot Size (fraction of spacing)", Range(0.009999999776482582, 0.4000000059604645)) = 0.05999999865889549
        _Fade ("Fade Distance (m)", Float) = 22
        _Ring ("Floor Ring Radius (m)", Float) = 2.5999999046325684
        _RingCol ("Floor Ring Colour", Color) = (0.30000001192092896, 0.41999998688697815, 0.46000000834465027, 1)
        _Pool ("Floor Light Pool Radius (m)", Float) = 4.5
        _PoolStr ("Floor Light Pool Strength", Range(0, 1)) = 0.07000000029802322
        _Haze ("Horizon Haze Strength", Range(0, 1)) = 0.05999999865889549
        _Twinkle ("Twinkle", Range(0, 1)) = 0.3499999940395355
        _StarDensity ("Stars", Range(10, 400)) = 140
        _StarBrightness ("Star Brightness", Range(0, 6)) = 2.200000047683716
        _TwinkleSpeed ("Twinkle Speed", Range(0, 6)) = 2
    }
    SubShader
    {
        Tags { "QUEUE" = "Background+1" "RenderType" = "Opaque" }
        Pass
        {
            Blend Off
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ STEREO_MULTIVIEW_ON
            #pragma multi_compile_instancing
            // shipped 0.0: <no keywords>
            // shipped 0.0: INSTANCING_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON
            // shipped 0.0: STEREO_MULTIVIEW_ON INSTANCING_ON
            #if defined(STEREO_MULTIVIEW_ON) && defined(INSTANCING_ON)
            #define PORT_VS 3
            #define PORT_FS 1
            #define PORT_IO 1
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
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float3 io_TEXCOORD0 : TEXCOORD0;
    float3 io_TEXCOORD1 : TEXCOORD1;
    nointerpolation uint io_TEXCOORD2 : TEXCOORD2;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
};


static float4 gl_Position;
static float4 _11;
static float3 vs_TEXCOORD0;
static float3 _96;
static float3 vs_TEXCOORD1;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _96 : NORMAL;
};

static float4 _9;
static float4 _44;
static float _118;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _44 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD0 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = _44.yyyy * transpose(unity_MatrixVP)[1];
    _9 = (transpose(unity_MatrixVP)[0] * _44.xxxx) + _9;
    _9 = (transpose(unity_MatrixVP)[2] * _44.zzzz) + _9;
    gl_Position = (transpose(unity_MatrixVP)[3] * _44.wwww) + _9;
    _9.x = dot(_96, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_96, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_96, transpose(unity_WorldToObject)[2].xyz);
    _118 = dot(_9.xyz, _9.xyz);
    _118 = rsqrt(_118);
    vs_TEXCOORD1 = _118.xxx * _9.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _96 = stage_input._96;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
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
static float3 vs_TEXCOORD0;
static float3 _125;
static float3 vs_TEXCOORD1;
static uint _161;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float3 _125 : NORMAL;
};

static float4 _9;
static float4 _43;
static int _62;
static float4 _68;
static float _146;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _43 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD0 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _62 = int(gl_ViewID) << 2;
    _68 = _43.yyyy * transpose(unity_StereoMatrixVP[uint(_62 + 1) / 4u])[uint(_62 + 1) % 4u];
    _68 = (transpose(unity_StereoMatrixVP[uint(_62) / 4u])[uint(_62) % 4u] * _43.xxxx) + _68;
    _68 = (transpose(unity_StereoMatrixVP[uint(_62 + 2) / 4u])[uint(_62 + 2) % 4u] * _43.zzzz) + _68;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_62 + 3) / 4u])[uint(_62 + 3) % 4u] * _43.wwww) + _68;
    _9.x = dot(_125, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_125, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_125, transpose(unity_WorldToObject)[2].xyz);
    _146 = dot(_9.xyz, _9.xyz);
    _146 = rsqrt(_146);
    vs_TEXCOORD1 = _146.xxx * _9.xyz;
    _161 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _125 = stage_input._125;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = _161;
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
    float4x4 unity_MatrixVP;
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float4 _28;
static float3 vs_TEXCOORD0;
static float3 _127;
static float3 vs_TEXCOORD1;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _127 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float _155;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    vs_TEXCOORD0 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _26 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _26;
    _26 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _26;
    _26.x = dot(_127, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_127, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_127, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _155 = dot(_26.xyz, _26.xyz);
    _155 = rsqrt(_155);
    vs_TEXCOORD1 = _155.xxx * _26.xyz;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _127 = stage_input._127;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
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
static int gl_InstanceIndex;
static float4 _28;
static float3 vs_TEXCOORD0;
static float3 _151;
static float3 vs_TEXCOORD1;
static uint _193;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float3 _151 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static int _89;
static float _178;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    vs_TEXCOORD0 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _89 = int(gl_ViewID) << 2;
    _26 = _68.yyyy * transpose(unity_StereoMatrixVP[uint(_89 + 1) / 4u])[uint(_89 + 1) % 4u];
    _26 = (transpose(unity_StereoMatrixVP[uint(_89) / 4u])[uint(_89) % 4u] * _68.xxxx) + _26;
    _26 = (transpose(unity_StereoMatrixVP[uint(_89 + 2) / 4u])[uint(_89 + 2) % 4u] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_89 + 3) / 4u])[uint(_89 + 3) % 4u] * _68.wwww) + _26;
    _26.x = dot(_151, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_151, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_151, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _178 = dot(_26.xyz, _26.xyz);
    _178 = rsqrt(_178);
    vs_TEXCOORD1 = _178.xxx * _26.xyz;
    _193 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _151 = stage_input._151;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD2 = _193;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float4 _Time;
float3 _WorldSpaceCameraPos;
float4 _Back;
float4 _Tint;
float4 _RingCol;
float _StarDensity;
float _StarBrightness;
float _TwinkleSpeed;
float _Ring;
float _Pool;
float _PoolStr;
float _Haze;


static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _964;

struct SPIRV_Cross_Output
{
    float4 _964 : SV_Target0;
};

static float3 _9;
static float _25;
static float3 _41;
static float4 _52;
static float4 _63;
static float _106;
static float4 _124;
static float3 _284;
static float _307;
static bool _342;
static float3 _391;
static float _480;
static float3 _566;
static float _613;
static bool _647;
static bool _754;
static int _760;
static int _768;
static int _771;

void frag_inner()
{
    _9 = vs_TEXCOORD0 + (-_WorldSpaceCameraPos);
    _25 = dot(_9, _9);
    _25 = rsqrt(_25);
    _9 = _25.xxx * _9;
    _25 = _StarDensity * 0.430000007152557373046875f;
    _41 = _25.xxx * _9;
    _9 *= _StarDensity.xxx;
    float3 _54 = floor(_41);
    _52 = float4(_54.x, _54.y, _54.z, _52.w);
    _41 = frac(_41);
    _41 += (-0.5f).xxx;
    float3 _68 = _52.xyz + 7.69999980926513671875f.xxx;
    _63 = float4(_68.x, _68.y, _68.z, _63.w);
    float3 _78 = (_63.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _63 = float4(_78.x, _78.y, _78.z, _63.w);
    float3 _83 = frac(_63.xyz);
    _63 = float4(_83.x, _83.y, _83.z, _63.w);
    float3 _90 = _63.xyz * 17.0f.xxx;
    _63 = float4(_90.x, _90.y, _63.z, _90.z);
    _25 = _63.y * _63.x;
    _25 = _63.w * _25;
    _106 = _63.y + _63.x;
    _106 = (_63.z * 17.0f) + _106;
    _25 *= _106;
    _63.x = frac(_25);
    float3 _129 = _52.xyz + 26.8899993896484375f.xxx;
    _124 = float4(_129.x, _129.y, _129.z, _124.w);
    float3 _135 = (_124.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _124 = float4(_135.x, _135.y, _135.z, _124.w);
    float3 _140 = frac(_124.xyz);
    _124 = float4(_140.x, _140.y, _140.z, _124.w);
    float3 _145 = _124.xyz * 17.0f.xxx;
    _124 = float4(_145.x, _145.y, _124.z, _145.z);
    _25 = _124.y * _124.x;
    _25 = _124.w * _25;
    _106 = _124.y + _124.x;
    _106 = (_124.z * 17.0f) + _106;
    _25 *= _106;
    _63.y = frac(_25);
    float3 _177 = _52.xyz + 55.170001983642578125f.xxx;
    _124 = float4(_177.x, _177.y, _177.z, _124.w);
    float3 _183 = (_52.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _52 = float4(_183.x, _183.y, _183.z, _52.w);
    float3 _188 = frac(_52.xyz);
    _52 = float4(_188.x, _188.y, _188.z, _52.w);
    float3 _194 = (_124.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _124 = float4(_194.x, _194.y, _194.z, _124.w);
    float3 _199 = frac(_124.xyz);
    _124 = float4(_199.x, _199.y, _199.z, _124.w);
    float3 _204 = _124.xyz * 17.0f.xxx;
    _124 = float4(_204.x, _204.y, _124.z, _204.z);
    _25 = _124.y * _124.x;
    _25 = _124.w * _25;
    _106 = _124.y + _124.x;
    _106 = (_124.z * 17.0f) + _106;
    _25 *= _106;
    _63.z = frac(_25);
    float3 _234 = _63.xyz + (-0.5f).xxx;
    _63 = float4(_234.x, _234.y, _234.z, _63.w);
    _41 = ((-_63.xyz) * 0.4000000059604644775390625f.xxx) + _41;
    _25 = dot(_41, _41);
    _25 = sqrt(_25);
    _41 = _52.xyz * 17.0f.xxx;
    _106 = _41.y + _41.x;
    _106 = (_52.z * 17.0f) + _106;
    _41.x = _41.y * _41.x;
    _41.x = _41.z * _41.x;
    _41.x = _106 * _41.x;
    _41.x = frac(_41.x);
    _284 = _41.xxx * float3(40.0f, 13.0f, 7.0f);
    _52 = frac(_284.yzzz);
    _52 = (_52 * float4(0.14000000059604644775390625f, 0.300000011920928955078125f, 0.050000011920928955078125f, -0.300000011920928955078125f)) + float4(0.100000001490116119384765625f, 0.699999988079071044921875f, 0.800000011920928955078125f, 1.0f);
    _307 = _52.x * 1.2000000476837158203125f;
    _307 = 1.0f / _307;
    _25 *= _307;
    _25 = min(_25, 1.0f);
    _307 = (_25 * (-2.0f)) + 3.0f;
    _25 *= _25;
    _25 = ((-_307) * _25) + 1.0f;
    _25 *= _25;
    _307 = (_41.x * 2.0f) + 1.0f;
    _342 = _41.x >= 0.87999999523162841796875f;
    _41.x = float(_342);
    _106 = _Time.y * _TwinkleSpeed;
    _284.x = (_106 * _307) + _284.x;
    _284.x = sin(_284.x);
    _284.x = (_284.x * 0.449999988079071044921875f) + 0.550000011920928955078125f;
    _41.x = _284.x * _41.x;
    _25 *= _41.x;
    _41 = _25.xxx * _52.yzw;
    _391 = _41 * 1.5f.xxx;
    _41 = floor(_9);
    _9 = frac(_9);
    _9 += (-0.5f).xxx;
    float3 _403 = _41 + 7.69999980926513671875f.xxx;
    _52 = float4(_403.x, _403.y, _403.z, _52.w);
    float3 _409 = (_52.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _52 = float4(_409.x, _409.y, _409.z, _52.w);
    float3 _414 = frac(_52.xyz);
    _52 = float4(_414.x, _414.y, _414.z, _52.w);
    float3 _419 = _52.xyz * 17.0f.xxx;
    _52 = float4(_419.x, _419.y, _52.z, _419.z);
    _25 = _52.y * _52.x;
    _25 = _52.w * _25;
    _52.x = _52.y + _52.x;
    _52.x = (_52.z * 17.0f) + _52.x;
    _25 *= _52.x;
    _52.x = frac(_25);
    float3 _452 = _41 + 26.8899993896484375f.xxx;
    _63 = float4(_452.x, _452.y, _452.z, _63.w);
    float3 _458 = (_63.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _63 = float4(_458.x, _458.y, _458.z, _63.w);
    float3 _463 = frac(_63.xyz);
    _63 = float4(_463.x, _463.y, _463.z, _63.w);
    float3 _468 = _63.xyz * 17.0f.xxx;
    _63 = float4(_468.x, _468.y, _63.z, _468.z);
    _25 = _63.y * _63.x;
    _25 = _63.w * _25;
    _480 = _63.y + _63.x;
    _480 = (_63.z * 17.0f) + _480;
    _25 *= _480;
    _52.y = frac(_25);
    float3 _498 = _41 + 55.170001983642578125f.xxx;
    _63 = float4(_498.x, _498.y, _498.z, _63.w);
    _41 = (_41 * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _41 = frac(_41);
    float3 _509 = (_63.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _63 = float4(_509.x, _509.y, _509.z, _63.w);
    float3 _514 = frac(_63.xyz);
    _63 = float4(_514.x, _514.y, _514.z, _63.w);
    float3 _519 = _63.xyz * 17.0f.xxx;
    _63 = float4(_519.x, _519.y, _63.z, _519.z);
    _25 = _63.y * _63.x;
    _25 = _63.w * _25;
    _480 = _63.y + _63.x;
    _480 = (_63.z * 17.0f) + _480;
    _25 *= _480;
    _52.z = frac(_25);
    float3 _549 = _52.xyz + (-0.5f).xxx;
    _52 = float4(_549.x, _549.y, _549.z, _52.w);
    _9 = ((-_52.xyz) * 0.4000000059604644775390625f.xxx) + _9;
    _9.x = dot(_9, _9);
    _9.x = sqrt(_9.x);
    _566 = _41 * 17.0f.xxx;
    _41.x = _566.y + _566.x;
    _41.x = (_41.z * 17.0f) + _41.x;
    _566.x = _566.y * _566.x;
    _566.x = _566.z * _566.x;
    _566.x = _41.x * _566.x;
    _566.x = frac(_566.x);
    _41 = _566.xxx * float3(40.0f, 13.0f, 7.0f);
    _52 = frac(_41.yzzz);
    _52 = (_52 * float4(0.14000000059604644775390625f, 0.300000011920928955078125f, 0.050000011920928955078125f, -0.300000011920928955078125f)) + float4(0.100000001490116119384765625f, 0.699999988079071044921875f, 0.800000011920928955078125f, 1.0f);
    _613 = 1.0f / _52.x;
    _9.x = _613 * _9.x;
    _9.x = min(_9.x, 1.0f);
    _613 = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x = ((-_613) * _9.x) + 1.0f;
    _613 = (_566.x * 2.0f) + 1.0f;
    _647 = _566.x >= 0.7799999713897705078125f;
    _9.y = float(_647);
    _613 = (_106 * _613) + _41.x;
    _613 = sin(_613);
    _9.z = (_613 * 0.449999988079071044921875f) + 0.550000011920928955078125f;
    float2 _672 = _9.xz * _9.xy;
    _9 = float3(_672.x, _672.y, _9.z);
    _9.x = _9.y * _9.x;
    _391 = (_52.yzw * _9.xxx) + _391;
    _9 = _391 * float3(float3(_StarBrightness, _StarBrightness, _StarBrightness));
    _25 = vs_TEXCOORD0.y + (-0.5f);
    _25 = max(_25, 0.0f);
    _25 *= (-0.3173929154872894287109375f);
    _25 = exp2(_25);
    _41.x = (vs_TEXCOORD0.y * 2.0f) + 0.20000000298023223876953125f;
    _41.x = clamp(_41.x, 0.0f, 1.0f);
    _25 *= _41.x;
    _41 = _Tint.xyz * float3(float3(_Haze, _Haze, _Haze));
    _41 = (_41 * _25.xxx) + _Back.xyz;
    _754 = vs_TEXCOORD1.y >= (-0.5f);
    _760 = int((0.5f < vs_TEXCOORD1.y) ? 4294967295u : 0u);
    _768 = ~_760;
    _771 = _754 ? _768 : 0;
    float3 _778;
    if (_771 != 0)
    {
        _778 = _41;
    }
    else
    {
        _778 = _Back.xyz;
    }
    _391 = _778;
    _25 = (_760 != 0) ? 0.3499999940395355224609375f : 1.0f;
    _9 = (_9 * _25.xxx) + _391;
    _25 = _Pool * _Pool;
    _41.x = dot(vs_TEXCOORD0.xz, vs_TEXCOORD0.xz);
    _25 = (-_41.x) / _25;
    _41.x = sqrt(_41.x);
    _25 *= 1.44269502162933349609375f;
    _25 = exp2(_25);
    float3 _838 = _Tint.xyz * float3(float3(_PoolStr, _PoolStr, _PoolStr));
    _52 = float4(_838.x, _838.y, _838.z, _52.w);
    float3 _847 = (_52.xyz * _25.xxx) + _9;
    _52 = float4(_847.x, _847.y, _847.z, _52.w);
    _25 = ddx_coarse(_41.x);
    _284.x = ddy_coarse(_41.x);
    _25 = abs(_25) + abs(_284.x);
    _25 = max(_25, 9.9999997473787516355514526367188e-05f);
    float2 _873 = (_25.xx * 1.5f.xx) + float2(0.0040000001899898052215576171875f, 0.0030000000260770320892333984375f);
    _284 = float3(_873.x, _873.y, _284.z);
    float2 _879 = 1.0f.xx / _284.xy;
    _284 = float3(_879.x, _879.y, _284.z);
    _25 = _41.x + (-_Ring);
    _41.x = ((-_Ring) * 1.4500000476837158203125f) + _41.x;
    _41.x = _284.y * abs(_41.x);
    _25 = _284.x * abs(_25);
    _25 = min(_25, 1.0f);
    _41.x = min(_41.x, 1.0f);
    _284.x = (_25 * (-2.0f)) + 3.0f;
    _25 *= _25;
    _25 = ((-_284.x) * _25) + 1.0f;
    _284.x = (_41.x * (-2.0f)) + 3.0f;
    _41.x *= _41.x;
    _41.x = ((-_284.x) * _41.x) + 1.0f;
    _25 = (_41.x * 0.449999988079071044921875f) + _25;
    _41 = (_RingCol.xyz * _25.xxx) + _52.xyz;
    float3 _967;
    if (_760 != 0)
    {
        _967 = _41;
    }
    else
    {
        _967 = _9;
    }
    _964 = float4(_967.x, _967.y, _967.z, _964.w);
    _964.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._964 = _964;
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

float4 _Time;
float4 _Back;
float4 _Tint;
float4 _RingCol;
float _StarDensity;
float _StarBrightness;
float _TwinkleSpeed;
float _Ring;
float _Pool;
float _PoolStr;
float _Haze;


static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _977;

struct SPIRV_Cross_Output
{
    float4 _977 : SV_Target0;
};

static float3 _9;
static float _39;
static float3 _58;
static float4 _69;
static float4 _80;
static float _122;
static float4 _139;
static float3 _299;
static float _322;
static bool _357;
static float3 _405;
static float _494;
static float3 _580;
static float _627;
static bool _661;
static bool _768;
static int _774;
static int _782;
static int _785;

void frag_inner()
{
    _9 = vs_TEXCOORD0 + (-unity_StereoWorldSpaceCameraPos[0]);
    _39 = dot(_9, _9);
    _39 = rsqrt(_39);
    _9 = _39.xxx * _9;
    _39 = _StarDensity * 0.430000007152557373046875f;
    _58 = _39.xxx * _9;
    _9 *= _StarDensity.xxx;
    float3 _71 = floor(_58);
    _69 = float4(_71.x, _71.y, _71.z, _69.w);
    _58 = frac(_58);
    _58 += (-0.5f).xxx;
    float3 _85 = _69.xyz + 7.69999980926513671875f.xxx;
    _80 = float4(_85.x, _85.y, _85.z, _80.w);
    float3 _95 = (_80.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _80 = float4(_95.x, _95.y, _95.z, _80.w);
    float3 _100 = frac(_80.xyz);
    _80 = float4(_100.x, _100.y, _100.z, _80.w);
    float3 _107 = _80.xyz * 17.0f.xxx;
    _80 = float4(_107.x, _107.y, _80.z, _107.z);
    _39 = _80.y * _80.x;
    _39 = _80.w * _39;
    _122 = _80.y + _80.x;
    _122 = (_80.z * 17.0f) + _122;
    _39 *= _122;
    _80.x = frac(_39);
    float3 _144 = _69.xyz + 26.8899993896484375f.xxx;
    _139 = float4(_144.x, _144.y, _144.z, _139.w);
    float3 _150 = (_139.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _139 = float4(_150.x, _150.y, _150.z, _139.w);
    float3 _155 = frac(_139.xyz);
    _139 = float4(_155.x, _155.y, _155.z, _139.w);
    float3 _160 = _139.xyz * 17.0f.xxx;
    _139 = float4(_160.x, _160.y, _139.z, _160.z);
    _39 = _139.y * _139.x;
    _39 = _139.w * _39;
    _122 = _139.y + _139.x;
    _122 = (_139.z * 17.0f) + _122;
    _39 *= _122;
    _80.y = frac(_39);
    float3 _192 = _69.xyz + 55.170001983642578125f.xxx;
    _139 = float4(_192.x, _192.y, _192.z, _139.w);
    float3 _198 = (_69.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _69 = float4(_198.x, _198.y, _198.z, _69.w);
    float3 _203 = frac(_69.xyz);
    _69 = float4(_203.x, _203.y, _203.z, _69.w);
    float3 _209 = (_139.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _139 = float4(_209.x, _209.y, _209.z, _139.w);
    float3 _214 = frac(_139.xyz);
    _139 = float4(_214.x, _214.y, _214.z, _139.w);
    float3 _219 = _139.xyz * 17.0f.xxx;
    _139 = float4(_219.x, _219.y, _139.z, _219.z);
    _39 = _139.y * _139.x;
    _39 = _139.w * _39;
    _122 = _139.y + _139.x;
    _122 = (_139.z * 17.0f) + _122;
    _39 *= _122;
    _80.z = frac(_39);
    float3 _249 = _80.xyz + (-0.5f).xxx;
    _80 = float4(_249.x, _249.y, _249.z, _80.w);
    _58 = ((-_80.xyz) * 0.4000000059604644775390625f.xxx) + _58;
    _39 = dot(_58, _58);
    _39 = sqrt(_39);
    _58 = _69.xyz * 17.0f.xxx;
    _122 = _58.y + _58.x;
    _122 = (_69.z * 17.0f) + _122;
    _58.x = _58.y * _58.x;
    _58.x = _58.z * _58.x;
    _58.x = _122 * _58.x;
    _58.x = frac(_58.x);
    _299 = _58.xxx * float3(40.0f, 13.0f, 7.0f);
    _69 = frac(_299.yzzz);
    _69 = (_69 * float4(0.14000000059604644775390625f, 0.300000011920928955078125f, 0.050000011920928955078125f, -0.300000011920928955078125f)) + float4(0.100000001490116119384765625f, 0.699999988079071044921875f, 0.800000011920928955078125f, 1.0f);
    _322 = _69.x * 1.2000000476837158203125f;
    _322 = 1.0f / _322;
    _39 *= _322;
    _39 = min(_39, 1.0f);
    _322 = (_39 * (-2.0f)) + 3.0f;
    _39 *= _39;
    _39 = ((-_322) * _39) + 1.0f;
    _39 *= _39;
    _322 = (_58.x * 2.0f) + 1.0f;
    _357 = _58.x >= 0.87999999523162841796875f;
    _58.x = float(_357);
    _122 = _Time.y * _TwinkleSpeed;
    _299.x = (_122 * _322) + _299.x;
    _299.x = sin(_299.x);
    _299.x = (_299.x * 0.449999988079071044921875f) + 0.550000011920928955078125f;
    _58.x = _299.x * _58.x;
    _39 *= _58.x;
    _58 = _39.xxx * _69.yzw;
    _405 = _58 * 1.5f.xxx;
    _58 = floor(_9);
    _9 = frac(_9);
    _9 += (-0.5f).xxx;
    float3 _417 = _58 + 7.69999980926513671875f.xxx;
    _69 = float4(_417.x, _417.y, _417.z, _69.w);
    float3 _423 = (_69.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _69 = float4(_423.x, _423.y, _423.z, _69.w);
    float3 _428 = frac(_69.xyz);
    _69 = float4(_428.x, _428.y, _428.z, _69.w);
    float3 _433 = _69.xyz * 17.0f.xxx;
    _69 = float4(_433.x, _433.y, _69.z, _433.z);
    _39 = _69.y * _69.x;
    _39 = _69.w * _39;
    _69.x = _69.y + _69.x;
    _69.x = (_69.z * 17.0f) + _69.x;
    _39 *= _69.x;
    _69.x = frac(_39);
    float3 _466 = _58 + 26.8899993896484375f.xxx;
    _80 = float4(_466.x, _466.y, _466.z, _80.w);
    float3 _472 = (_80.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _80 = float4(_472.x, _472.y, _472.z, _80.w);
    float3 _477 = frac(_80.xyz);
    _80 = float4(_477.x, _477.y, _477.z, _80.w);
    float3 _482 = _80.xyz * 17.0f.xxx;
    _80 = float4(_482.x, _482.y, _80.z, _482.z);
    _39 = _80.y * _80.x;
    _39 = _80.w * _39;
    _494 = _80.y + _80.x;
    _494 = (_80.z * 17.0f) + _494;
    _39 *= _494;
    _69.y = frac(_39);
    float3 _512 = _58 + 55.170001983642578125f.xxx;
    _80 = float4(_512.x, _512.y, _512.z, _80.w);
    _58 = (_58 * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _58 = frac(_58);
    float3 _523 = (_80.xyz * 0.31830990314483642578125f.xxx) + 0.100000001490116119384765625f.xxx;
    _80 = float4(_523.x, _523.y, _523.z, _80.w);
    float3 _528 = frac(_80.xyz);
    _80 = float4(_528.x, _528.y, _528.z, _80.w);
    float3 _533 = _80.xyz * 17.0f.xxx;
    _80 = float4(_533.x, _533.y, _80.z, _533.z);
    _39 = _80.y * _80.x;
    _39 = _80.w * _39;
    _494 = _80.y + _80.x;
    _494 = (_80.z * 17.0f) + _494;
    _39 *= _494;
    _69.z = frac(_39);
    float3 _563 = _69.xyz + (-0.5f).xxx;
    _69 = float4(_563.x, _563.y, _563.z, _69.w);
    _9 = ((-_69.xyz) * 0.4000000059604644775390625f.xxx) + _9;
    _9.x = dot(_9, _9);
    _9.x = sqrt(_9.x);
    _580 = _58 * 17.0f.xxx;
    _58.x = _580.y + _580.x;
    _58.x = (_58.z * 17.0f) + _58.x;
    _580.x = _580.y * _580.x;
    _580.x = _580.z * _580.x;
    _580.x = _58.x * _580.x;
    _580.x = frac(_580.x);
    _58 = _580.xxx * float3(40.0f, 13.0f, 7.0f);
    _69 = frac(_58.yzzz);
    _69 = (_69 * float4(0.14000000059604644775390625f, 0.300000011920928955078125f, 0.050000011920928955078125f, -0.300000011920928955078125f)) + float4(0.100000001490116119384765625f, 0.699999988079071044921875f, 0.800000011920928955078125f, 1.0f);
    _627 = 1.0f / _69.x;
    _9.x = _627 * _9.x;
    _9.x = min(_9.x, 1.0f);
    _627 = (_9.x * (-2.0f)) + 3.0f;
    _9.x *= _9.x;
    _9.x = ((-_627) * _9.x) + 1.0f;
    _627 = (_580.x * 2.0f) + 1.0f;
    _661 = _580.x >= 0.7799999713897705078125f;
    _9.y = float(_661);
    _627 = (_122 * _627) + _58.x;
    _627 = sin(_627);
    _9.z = (_627 * 0.449999988079071044921875f) + 0.550000011920928955078125f;
    float2 _686 = _9.xz * _9.xy;
    _9 = float3(_686.x, _686.y, _9.z);
    _9.x = _9.y * _9.x;
    _405 = (_69.yzw * _9.xxx) + _405;
    _9 = _405 * float3(float3(_StarBrightness, _StarBrightness, _StarBrightness));
    _39 = vs_TEXCOORD0.y + (-0.5f);
    _39 = max(_39, 0.0f);
    _39 *= (-0.3173929154872894287109375f);
    _39 = exp2(_39);
    _58.x = (vs_TEXCOORD0.y * 2.0f) + 0.20000000298023223876953125f;
    _58.x = clamp(_58.x, 0.0f, 1.0f);
    _39 *= _58.x;
    _58 = _Tint.xyz * float3(float3(_Haze, _Haze, _Haze));
    _58 = (_58 * _39.xxx) + _Back.xyz;
    _768 = vs_TEXCOORD1.y >= (-0.5f);
    _774 = int((0.5f < vs_TEXCOORD1.y) ? 4294967295u : 0u);
    _782 = ~_774;
    _785 = _768 ? _782 : 0;
    float3 _792;
    if (_785 != 0)
    {
        _792 = _58;
    }
    else
    {
        _792 = _Back.xyz;
    }
    _405 = _792;
    _39 = (_774 != 0) ? 0.3499999940395355224609375f : 1.0f;
    _9 = (_9 * _39.xxx) + _405;
    _39 = _Pool * _Pool;
    _58.x = dot(vs_TEXCOORD0.xz, vs_TEXCOORD0.xz);
    _39 = (-_58.x) / _39;
    _58.x = sqrt(_58.x);
    _39 *= 1.44269502162933349609375f;
    _39 = exp2(_39);
    float3 _851 = _Tint.xyz * float3(float3(_PoolStr, _PoolStr, _PoolStr));
    _69 = float4(_851.x, _851.y, _851.z, _69.w);
    float3 _860 = (_69.xyz * _39.xxx) + _9;
    _69 = float4(_860.x, _860.y, _860.z, _69.w);
    _39 = ddx_coarse(_58.x);
    _299.x = ddy_coarse(_58.x);
    _39 = abs(_39) + abs(_299.x);
    _39 = max(_39, 9.9999997473787516355514526367188e-05f);
    float2 _886 = (_39.xx * 1.5f.xx) + float2(0.0040000001899898052215576171875f, 0.0030000000260770320892333984375f);
    _299 = float3(_886.x, _886.y, _299.z);
    float2 _892 = 1.0f.xx / _299.xy;
    _299 = float3(_892.x, _892.y, _299.z);
    _39 = _58.x + (-_Ring);
    _58.x = ((-_Ring) * 1.4500000476837158203125f) + _58.x;
    _58.x = _299.y * abs(_58.x);
    _39 = _299.x * abs(_39);
    _39 = min(_39, 1.0f);
    _58.x = min(_58.x, 1.0f);
    _299.x = (_39 * (-2.0f)) + 3.0f;
    _39 *= _39;
    _39 = ((-_299.x) * _39) + 1.0f;
    _299.x = (_58.x * (-2.0f)) + 3.0f;
    _58.x *= _58.x;
    _58.x = ((-_299.x) * _58.x) + 1.0f;
    _39 = (_58.x * 0.449999988079071044921875f) + _39;
    _58 = (_RingCol.xyz * _39.xxx) + _69.xyz;
    float3 _980;
    if (_774 != 0)
    {
        _980 = _58;
    }
    else
    {
        _980 = _9;
    }
    _977 = float4(_980.x, _980.y, _980.z, _977.w);
    _977.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._977 = _977;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
