// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Outline Ghost"
{
    Properties
    {
        _Body ("Body", Color) = (0, 0, 0, 1)
        _Line ("Outline Colour", Color) = (0.9200000166893005, 0.9599999785423279, 1, 1)
        _Width ("Outline Width (m)", Range(0, 0.009999999776482582)) = 0.0024999999441206455
        _Edge ("Edge Glow", Range(0, 2)) = 0.8999999761581421
        _EdgeSharp ("Edge Sharpness", Range(1, 12)) = 5
        _NearFade ("Fade Near Camera (m)", Range(0, 0.4000000059604645)) = 0.15000000596046448
    }
    SubShader
    {
        Tags { "QUEUE" = "Geometry+5" "RenderType" = "Opaque" }
        Pass
        {
            Blend Off
            ColorMask RGBA
            ZTest LEqual
            ZWrite On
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
    float4x4 unity_WorldToObject;
    float4x4 unity_MatrixVP;
    float _Width;
};


static float4 gl_Position;
static float3 _11;
static float4 _61;
static float3 vs_TEXCOORD0;

struct SPIRV_Cross_Input
{
    float4 _61 : POSITION;
    float3 _11 : NORMAL;
};

static float3 _9;
static float _48;
static float4 _59;

void vert_inner()
{
    _9.x = dot(_11, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_11, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_11, transpose(unity_WorldToObject)[2].xyz);
    _48 = dot(_9, _9);
    _48 = rsqrt(_48);
    _9 = _48.xxx * _9;
    float3 _67 = _61.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _59 = float4(_67.x, _67.y, _67.z, _59.w);
    float3 _78 = (transpose(unity_ObjectToWorld)[0].xyz * _61.xxx) + _59.xyz;
    _59 = float4(_78.x, _78.y, _78.z, _59.w);
    float3 _89 = (transpose(unity_ObjectToWorld)[2].xyz * _61.zzz) + _59.xyz;
    _59 = float4(_89.x, _89.y, _89.z, _59.w);
    float3 _101 = (transpose(unity_ObjectToWorld)[3].xyz * _61.www) + _59.xyz;
    _59 = float4(_101.x, _101.y, _101.z, _59.w);
    _9 = (_9 * _Width.xxx) + _59.xyz;
    _59 = _9.yyyy * transpose(unity_MatrixVP)[1];
    _59 = (transpose(unity_MatrixVP)[0] * _9.xxxx) + _59;
    _59 = (transpose(unity_MatrixVP)[2] * _9.zzzz) + _59;
    vs_TEXCOORD0 = _9;
    gl_Position = _59 + transpose(unity_MatrixVP)[3];
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _61 = stage_input._61;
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
    float4x4 unity_WorldToObject;
    float _Width;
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
static float3 _11;
static float4 _60;
static float3 vs_TEXCOORD0;
static uint _173;

struct SPIRV_Cross_Input
{
    float4 _60 : POSITION;
    float3 _11 : NORMAL;
};

static float3 _9;
static float _47;
static float4 _58;
static int _113;

void vert_inner()
{
    _9.x = dot(_11, transpose(unity_WorldToObject)[0].xyz);
    _9.y = dot(_11, transpose(unity_WorldToObject)[1].xyz);
    _9.z = dot(_11, transpose(unity_WorldToObject)[2].xyz);
    _47 = dot(_9, _9);
    _47 = rsqrt(_47);
    _9 = _47.xxx * _9;
    float3 _66 = _60.yyy * transpose(unity_ObjectToWorld)[1].xyz;
    _58 = float4(_66.x, _66.y, _66.z, _58.w);
    float3 _77 = (transpose(unity_ObjectToWorld)[0].xyz * _60.xxx) + _58.xyz;
    _58 = float4(_77.x, _77.y, _77.z, _58.w);
    float3 _88 = (transpose(unity_ObjectToWorld)[2].xyz * _60.zzz) + _58.xyz;
    _58 = float4(_88.x, _88.y, _88.z, _58.w);
    float3 _100 = (transpose(unity_ObjectToWorld)[3].xyz * _60.www) + _58.xyz;
    _58 = float4(_100.x, _100.y, _100.z, _58.w);
    _9 = (_9 * _Width.xxx) + _58.xyz;
    _113 = int(gl_ViewID) << 2;
    _58 = _9.yyyy * transpose(unity_StereoMatrixVP[uint(_113 + 1) / 4u])[uint(_113 + 1) % 4u];
    _58 = (transpose(unity_StereoMatrixVP[uint(_113) / 4u])[uint(_113) % 4u] * _9.xxxx) + _58;
    _58 = (transpose(unity_StereoMatrixVP[uint(_113 + 2) / 4u])[uint(_113 + 2) % 4u] * _9.zzzz) + _58;
    vs_TEXCOORD0 = _9;
    gl_Position = _58 + transpose(unity_StereoMatrixVP[uint(_113 + 3) / 4u])[uint(_113 + 3) % 4u];
    _173 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _60 = stage_input._60;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _173;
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
    float _Width;
};


static float4 gl_Position;
static int gl_InstanceIndex;
static float3 _29;
static float4 _90;
static float3 vs_TEXCOORD0;

struct SPIRV_Cross_Input
{
    float4 _90 : POSITION;
    float3 _29 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float3 _73;
static float3 _140;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26.x = dot(_29, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_29, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_29, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _73.x = dot(_26.xyz, _26.xyz);
    _73.x = rsqrt(_73.x);
    _73 = _73.xxx * _26.xyz;
    float3 _98 = _90.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _26 = float4(_98.x, _98.y, _98.z, _26.w);
    float3 _111 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _90.xxx) + _26.xyz;
    _26 = float4(_111.x, _111.y, _111.z, _26.w);
    float3 _124 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _90.zzz) + _26.xyz;
    _26 = float4(_124.x, _124.y, _124.z, _26.w);
    float3 _137 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _90.www) + _26.xyz;
    _26 = float4(_137.x, _137.y, _137.z, _26.w);
    _140 = (_73 * _Width.xxx) + _26.xyz;
    _26 = _140.yyyy * transpose(unity_MatrixVP)[1];
    _26 = (transpose(unity_MatrixVP)[0] * _140.xxxx) + _26;
    _26 = (transpose(unity_MatrixVP)[2] * _140.zzzz) + _26;
    vs_TEXCOORD0 = _140;
    gl_Position = _26 + transpose(unity_MatrixVP)[3];
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _29 = stage_input._29;
    _90 = stage_input._90;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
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

cbuffer PortVertexGlobals
{
    float _Width;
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
static float3 _29;
static float4 _90;
static float3 vs_TEXCOORD0;
static uint _213;

struct SPIRV_Cross_Input
{
    float4 _90 : POSITION;
    float3 _29 : NORMAL;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float3 _73;
static float3 _140;
static int _153;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26.x = dot(_29, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[0].xyz);
    _26.y = dot(_29, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[1].xyz);
    _26.z = dot(_29, transpose(unity_Builtins0Array[_8 / 8].unity_WorldToObjectArray)[2].xyz);
    _73.x = dot(_26.xyz, _26.xyz);
    _73.x = rsqrt(_73.x);
    _73 = _73.xxx * _26.xyz;
    float3 _98 = _90.yyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz;
    _26 = float4(_98.x, _98.y, _98.z, _26.w);
    float3 _111 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz * _90.xxx) + _26.xyz;
    _26 = float4(_111.x, _111.y, _111.z, _26.w);
    float3 _124 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2].xyz * _90.zzz) + _26.xyz;
    _26 = float4(_124.x, _124.y, _124.z, _26.w);
    float3 _137 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _90.www) + _26.xyz;
    _26 = float4(_137.x, _137.y, _137.z, _26.w);
    _140 = (_73 * _Width.xxx) + _26.xyz;
    _153 = int(gl_ViewID) << 2;
    _26 = _140.yyyy * transpose(unity_StereoMatrixVP[uint(_153 + 1) / 4u])[uint(_153 + 1) % 4u];
    _26 = (transpose(unity_StereoMatrixVP[uint(_153) / 4u])[uint(_153) % 4u] * _140.xxxx) + _26;
    _26 = (transpose(unity_StereoMatrixVP[uint(_153 + 2) / 4u])[uint(_153 + 2) % 4u] * _140.zzzz) + _26;
    vs_TEXCOORD0 = _140;
    gl_Position = _26 + transpose(unity_StereoMatrixVP[uint(_153 + 3) / 4u])[uint(_153 + 3) % 4u];
    _213 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _29 = stage_input._29;
    _90 = stage_input._90;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD1 = _213;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float4 _Line;
float _NearFade;


static float4 gl_FragCoord;
static float3 vs_TEXCOORD0;
static float4 _224;

struct SPIRV_Cross_Output
{
    float4 _224 : SV_Target0;
};

static bool _28;
static float3 _43;
static float2 _75;
static bool2 _83;
static int2 _133;
static float4 _139[16];
static int _184;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _28 = 0.0f < _NearFade;
    if (_28)
    {
        _43 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
        _43.x = dot(_43, _43);
        _43.x = sqrt(_43.x);
        _43.x /= _NearFade;
        _43.x = clamp(_43.x, 0.0f, 1.0f);
        _75 = _9.xy * 0.25f.xx;
        float4 _88 = -_75.xyxx;
        _83 = bool4(_75.xyxx.x >= _88.x, _75.xyxx.y >= _88.y, _75.xyxx.z >= _88.z, _75.xyxx.w >= _88.w).xy;
        _75 = frac(abs(_75));
        float2 _96 = _75;
        float _101;
        if (_83.x)
        {
            _101 = _75.x;
        }
        else
        {
            _101 = -_75.x;
        }
        _96.x = _101;
        float _115;
        if (_83.y)
        {
            _115 = _75.y;
        }
        else
        {
            _115 = -_75.y;
        }
        _96.y = _115;
        _75 = _96;
        _75 *= 4.0f.xx;
        _133 = int2(_75);
        _139[0].x = 0.0f;
        _139[1].x = 8.0f;
        _139[2].x = 2.0f;
        _139[3].x = 10.0f;
        _139[4].x = 12.0f;
        _139[5].x = 4.0f;
        _139[6].x = 14.0f;
        _139[7].x = 6.0f;
        _139[8].x = 3.0f;
        _139[9].x = 11.0f;
        _139[10].x = 1.0f;
        _139[11].x = 9.0f;
        _139[12].x = 15.0f;
        _139[13].x = 7.0f;
        _139[14].x = 13.0f;
        _139[15].x = 5.0f;
        _184 = _133.y << 2;
        _133.x += _184;
        _75.x = _139[_133.x].x;
        _43.x = ((-_75.x) * 0.0625f) + _43.x;
        _43.x += (-0.02999999932944774627685546875f);
        _28 = _43.x < 0.0f;
        if ((int(_28) * (-1)) != 0)
        {
            discard;
        }
    }
    _224 = _Line;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._224 = _224;
    return stage_output;
}
#elif PORT_FS == 1
float4 _Line;
float _NearFade;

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


static float4 gl_FragCoord;
static float3 vs_TEXCOORD0;
static float4 _239;

struct SPIRV_Cross_Output
{
    float4 _239 : SV_Target0;
};

static bool _28;
static float3 _43;
static float2 _91;
static bool2 _99;
static int2 _149;
static float4 _155[16];
static int _199;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _28 = 0.0f < _NearFade;
    if (_28)
    {
        _43 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[0];
        _43.x = dot(_43, _43);
        _43.x = sqrt(_43.x);
        _43.x /= _NearFade;
        _43.x = clamp(_43.x, 0.0f, 1.0f);
        _91 = _9.xy * 0.25f.xx;
        float4 _104 = -_91.xyxx;
        _99 = bool4(_91.xyxx.x >= _104.x, _91.xyxx.y >= _104.y, _91.xyxx.z >= _104.z, _91.xyxx.w >= _104.w).xy;
        _91 = frac(abs(_91));
        float2 _112 = _91;
        float _117;
        if (_99.x)
        {
            _117 = _91.x;
        }
        else
        {
            _117 = -_91.x;
        }
        _112.x = _117;
        float _131;
        if (_99.y)
        {
            _131 = _91.y;
        }
        else
        {
            _131 = -_91.y;
        }
        _112.y = _131;
        _91 = _112;
        _91 *= 4.0f.xx;
        _149 = int2(_91);
        _155[0].x = 0.0f;
        _155[1].x = 8.0f;
        _155[2].x = 2.0f;
        _155[3].x = 10.0f;
        _155[4].x = 12.0f;
        _155[5].x = 4.0f;
        _155[6].x = 14.0f;
        _155[7].x = 6.0f;
        _155[8].x = 3.0f;
        _155[9].x = 11.0f;
        _155[10].x = 1.0f;
        _155[11].x = 9.0f;
        _155[12].x = 15.0f;
        _155[13].x = 7.0f;
        _155[14].x = 13.0f;
        _155[15].x = 5.0f;
        _199 = _149.y << 2;
        _149.x += _199;
        _91.x = _155[_149.x].x;
        _43.x = ((-_91.x) * 0.0625f) + _43.x;
        _43.x += (-0.02999999932944774627685546875f);
        _28 = _43.x < 0.0f;
        if ((int(_28) * (-1)) != 0)
        {
            discard;
        }
    }
    _239 = _Line;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._239 = _239;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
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
            #pragma multi_compile_instancing
            // shipped 0.1: <no keywords>
            // shipped 0.1: INSTANCING_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON
            // shipped 0.1: STEREO_MULTIVIEW_ON INSTANCING_ON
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
float3 _WorldSpaceCameraPos;
float4 _Body;
float4 _Line;
float _Edge;
float _EdgeSharp;
float _NearFade;


static float4 gl_FragCoord;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _301;

struct SPIRV_Cross_Output
{
    float4 _301 : SV_Target0;
};

static bool _28;
static float3 _43;
static float2 _75;
static bool2 _83;
static int2 _133;
static float4 _139[16];
static int _184;
static float _228;
static float3 _244;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _28 = 0.0f < _NearFade;
    if (_28)
    {
        _43 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
        _43.x = dot(_43, _43);
        _43.x = sqrt(_43.x);
        _43.x /= _NearFade;
        _43.x = clamp(_43.x, 0.0f, 1.0f);
        _75 = _9.xy * 0.25f.xx;
        float4 _88 = -_75.xyxx;
        _83 = bool4(_75.xyxx.x >= _88.x, _75.xyxx.y >= _88.y, _75.xyxx.z >= _88.z, _75.xyxx.w >= _88.w).xy;
        _75 = frac(abs(_75));
        float2 _96 = _75;
        float _101;
        if (_83.x)
        {
            _101 = _75.x;
        }
        else
        {
            _101 = -_75.x;
        }
        _96.x = _101;
        float _115;
        if (_83.y)
        {
            _115 = _75.y;
        }
        else
        {
            _115 = -_75.y;
        }
        _96.y = _115;
        _75 = _96;
        _75 *= 4.0f.xx;
        _133 = int2(_75);
        _139[0].x = 0.0f;
        _139[1].x = 8.0f;
        _139[2].x = 2.0f;
        _139[3].x = 10.0f;
        _139[4].x = 12.0f;
        _139[5].x = 4.0f;
        _139[6].x = 14.0f;
        _139[7].x = 6.0f;
        _139[8].x = 3.0f;
        _139[9].x = 11.0f;
        _139[10].x = 1.0f;
        _139[11].x = 9.0f;
        _139[12].x = 15.0f;
        _139[13].x = 7.0f;
        _139[14].x = 13.0f;
        _139[15].x = 5.0f;
        _184 = _133.y << 2;
        _133.x += _184;
        _75.x = _139[_133.x].x;
        _43.x = ((-_75.x) * 0.0625f) + _43.x;
        _43.x += (-0.02999999932944774627685546875f);
        _28 = _43.x < 0.0f;
        if ((int(_28) * (-1)) != 0)
        {
            discard;
        }
    }
    _43 = (-vs_TEXCOORD0) + _WorldSpaceCameraPos;
    _228 = dot(_43, _43);
    _228 = rsqrt(_228);
    _43 = _228.xxx * _43;
    _228 = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _228 = rsqrt(_228);
    _244 = _228.xxx * vs_TEXCOORD1;
    _43.x = dot(_244, _43);
    _43.x = clamp(_43.x, 0.0f, 1.0f);
    _43.x = (-_43.x) + 1.0f;
    _43.x = log2(_43.x);
    _43.x *= _EdgeSharp;
    _43.x = exp2(_43.x);
    _43 = _43.xxx * _Line.xyz;
    _43 = (_43 * float3(float3(_Edge, _Edge, _Edge))) + _Body.xyz;
    _301 = float4(_43.x, _43.y, _43.z, _301.w);
    _301.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._301 = _301;
    return stage_output;
}
#elif PORT_FS == 1
float4 _Body;
float4 _Line;
float _Edge;
float _EdgeSharp;
float _NearFade;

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


static float4 gl_FragCoord;
static float3 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _316;

struct SPIRV_Cross_Output
{
    float4 _316 : SV_Target0;
};

static bool _28;
static float3 _43;
static float2 _91;
static bool2 _99;
static int2 _149;
static float4 _155[16];
static int _199;
static float _243;
static float3 _259;

void frag_inner()
{
    float4 _9 = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
    _28 = 0.0f < _NearFade;
    if (_28)
    {
        _43 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[0];
        _43.x = dot(_43, _43);
        _43.x = sqrt(_43.x);
        _43.x /= _NearFade;
        _43.x = clamp(_43.x, 0.0f, 1.0f);
        _91 = _9.xy * 0.25f.xx;
        float4 _104 = -_91.xyxx;
        _99 = bool4(_91.xyxx.x >= _104.x, _91.xyxx.y >= _104.y, _91.xyxx.z >= _104.z, _91.xyxx.w >= _104.w).xy;
        _91 = frac(abs(_91));
        float2 _112 = _91;
        float _117;
        if (_99.x)
        {
            _117 = _91.x;
        }
        else
        {
            _117 = -_91.x;
        }
        _112.x = _117;
        float _131;
        if (_99.y)
        {
            _131 = _91.y;
        }
        else
        {
            _131 = -_91.y;
        }
        _112.y = _131;
        _91 = _112;
        _91 *= 4.0f.xx;
        _149 = int2(_91);
        _155[0].x = 0.0f;
        _155[1].x = 8.0f;
        _155[2].x = 2.0f;
        _155[3].x = 10.0f;
        _155[4].x = 12.0f;
        _155[5].x = 4.0f;
        _155[6].x = 14.0f;
        _155[7].x = 6.0f;
        _155[8].x = 3.0f;
        _155[9].x = 11.0f;
        _155[10].x = 1.0f;
        _155[11].x = 9.0f;
        _155[12].x = 15.0f;
        _155[13].x = 7.0f;
        _155[14].x = 13.0f;
        _155[15].x = 5.0f;
        _199 = _149.y << 2;
        _149.x += _199;
        _91.x = _155[_149.x].x;
        _43.x = ((-_91.x) * 0.0625f) + _43.x;
        _43.x += (-0.02999999932944774627685546875f);
        _28 = _43.x < 0.0f;
        if ((int(_28) * (-1)) != 0)
        {
            discard;
        }
    }
    _43 = (-vs_TEXCOORD0) + unity_StereoWorldSpaceCameraPos[0];
    _243 = dot(_43, _43);
    _243 = rsqrt(_243);
    _43 = _243.xxx * _43;
    _243 = dot(vs_TEXCOORD1, vs_TEXCOORD1);
    _243 = rsqrt(_243);
    _259 = _243.xxx * vs_TEXCOORD1;
    _43.x = dot(_259, _43);
    _43.x = clamp(_43.x, 0.0f, 1.0f);
    _43.x = (-_43.x) + 1.0f;
    _43.x = log2(_43.x);
    _43.x *= _EdgeSharp;
    _43.x = exp2(_43.x);
    _43 = _43.xxx * _Line.xyz;
    _43 = (_43 * float3(float3(_Edge, _Edge, _Edge))) + _Body.xyz;
    _316 = float4(_43.x, _43.y, _43.z, _316.w);
    _316.w = 1.0f;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    gl_FragCoord = stage_input.io_SV_Position;
    gl_FragCoord.w = 1.0 / gl_FragCoord.w;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD1;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._316 = _316;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
