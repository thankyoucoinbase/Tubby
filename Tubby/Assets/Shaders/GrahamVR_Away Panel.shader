// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "GrahamVR/Away Panel"
{
    Properties
    {
        _Color ("Colour", Color) = (0.9300000071525574, 0.949999988079071, 0.9700000286102295, 0.41999998688697815)
        _Radius ("Corner radius (m)", Float) = 0.05000000074505806
        _RimWidth ("Rim width (m)", Float) = 0.004000000189989805
        _RimAlpha ("Rim brightness", Range(0, 1)) = 0.5
        _FadeStart ("Fully visible beyond (m)", Float) = 1.100000023841858
        _FadeEnd ("Gone inside (m)", Float) = 0.44999998807907104
    }
    SubShader
    {
        Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGBA
            ZTest LEqual
            ZWrite Off
            Cull Off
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
    float2 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
};
#elif PORT_IO == 1
struct PortVaryings
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float2 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
    float3 io_TEXCOORD2 : TEXCOORD2;
    nointerpolation uint io_TEXCOORD3 : TEXCOORD3;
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
static float3 vs_TEXCOORD1;
static float2 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _126;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _126 : TEXCOORD0;
};

static float4 _9;
static float4 _43;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _43 = _9 + transpose(unity_ObjectToWorld)[3];
    vs_TEXCOORD1 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _9 = _43.yyyy * transpose(unity_MatrixVP)[1];
    _9 = (transpose(unity_MatrixVP)[0] * _43.xxxx) + _9;
    _9 = (transpose(unity_MatrixVP)[2] * _43.zzzz) + _9;
    gl_Position = (transpose(unity_MatrixVP)[3] * _43.wwww) + _9;
    _9.x = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    vs_TEXCOORD2.x = sqrt(_9.x);
    _9.x = dot(transpose(unity_ObjectToWorld)[1].xyz, transpose(unity_ObjectToWorld)[1].xyz);
    vs_TEXCOORD2.y = sqrt(_9.x);
    vs_TEXCOORD0 = _126;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _126 = stage_input._126;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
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
    float3 unity_StereoWorldSpaceCameraPos[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _11;
static float3 vs_TEXCOORD1;
static float2 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _155;
static uint _158;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float2 _155 : TEXCOORD0;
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
    vs_TEXCOORD1 = (transpose(unity_ObjectToWorld)[3].xyz * _11.www) + _9.xyz;
    _61 = int(gl_ViewID) << 2;
    _67 = _42.yyyy * transpose(unity_StereoMatrixVP[uint(_61 + 1) / 4u])[uint(_61 + 1) % 4u];
    _67 = (transpose(unity_StereoMatrixVP[uint(_61) / 4u])[uint(_61) % 4u] * _42.xxxx) + _67;
    _67 = (transpose(unity_StereoMatrixVP[uint(_61 + 2) / 4u])[uint(_61 + 2) % 4u] * _42.zzzz) + _67;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_61 + 3) / 4u])[uint(_61 + 3) % 4u] * _42.wwww) + _67;
    _9.x = dot(transpose(unity_ObjectToWorld)[0].xyz, transpose(unity_ObjectToWorld)[0].xyz);
    vs_TEXCOORD2.x = sqrt(_9.x);
    _9.x = dot(transpose(unity_ObjectToWorld)[1].xyz, transpose(unity_ObjectToWorld)[1].xyz);
    vs_TEXCOORD2.y = sqrt(_9.x);
    vs_TEXCOORD0 = _155;
    _158 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _155 = stage_input._155;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = _158;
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
static float3 vs_TEXCOORD1;
static float2 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _162;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _162 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static float2 _128;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    vs_TEXCOORD1 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _26 = _68.yyyy * transpose(unity_MatrixVP)[1];
    _26 = (transpose(unity_MatrixVP)[0] * _68.xxxx) + _26;
    _26 = (transpose(unity_MatrixVP)[2] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_MatrixVP)[3] * _68.wwww) + _26;
    _128.y = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _128.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz);
    vs_TEXCOORD2 = sqrt(_128.yx);
    vs_TEXCOORD0 = _162;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _162 = stage_input._162;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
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
static float3 vs_TEXCOORD1;
static float2 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float2 _186;
static uint _189;

struct SPIRV_Cross_Input
{
    float4 _28 : POSITION;
    float2 _186 : TEXCOORD0;
    uint gl_InstanceIndex : SV_InstanceID;
};

static int _8;
static float4 _26;
static float4 _68;
static int _89;
static float2 _152;

void vert_inner()
{
    _8 = gl_InstanceIndex + unity_BaseInstanceID;
    _8 = _8 << 3;
    _26 = _28.yyyy * transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1];
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0] * _28.xxxx) + _26;
    _26 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[2] * _28.zzzz) + _26;
    _68 = _26 + transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3];
    vs_TEXCOORD1 = (transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[3].xyz * _28.www) + _26.xyz;
    _89 = int(gl_ViewID) << 2;
    _26 = _68.yyyy * transpose(unity_StereoMatrixVP[uint(_89 + 1) / 4u])[uint(_89 + 1) % 4u];
    _26 = (transpose(unity_StereoMatrixVP[uint(_89) / 4u])[uint(_89) % 4u] * _68.xxxx) + _26;
    _26 = (transpose(unity_StereoMatrixVP[uint(_89 + 2) / 4u])[uint(_89 + 2) % 4u] * _68.zzzz) + _26;
    gl_Position = (transpose(unity_StereoMatrixVP[uint(_89 + 3) / 4u])[uint(_89 + 3) % 4u] * _68.wwww) + _26;
    _152.y = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[0].xyz);
    _152.x = dot(transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz, transpose(unity_Builtins0Array[_8 / 8].unity_ObjectToWorldArray)[1].xyz);
    vs_TEXCOORD2 = sqrt(_152.yx);
    vs_TEXCOORD0 = _186;
    _189 = gl_ViewID;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    gl_InstanceIndex = int(stage_input.gl_InstanceIndex);
    _28 = stage_input._28;
    _186 = stage_input._186;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD2 = vs_TEXCOORD1;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD2;
    stage_output.io_TEXCOORD0 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD3 = _189;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
float3 _WorldSpaceCameraPos;
float4 _Color;
float _Radius;
float _RimWidth;
float _RimAlpha;
float _FadeStart;
float _FadeEnd;


static float2 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _257;

struct SPIRV_Cross_Output
{
    float4 _257 : SV_Target0;
};

static float2 _9;
static float2 _40;
static float4 _50;
static float _88;
static bool _122;
static float _184;

void frag_inner()
{
    _9 = vs_TEXCOORD2 * 0.5f.xx;
    _9.x = min(_9.y, _9.x);
    _9.x = min(_9.x, _Radius);
    _40 = vs_TEXCOORD0 + (-0.5f).xx;
    _40 *= vs_TEXCOORD2;
    float2 _56 = (vs_TEXCOORD2 * 0.5f.xx) + (-_9.xx);
    _50 = float4(_56.x, _56.y, _50.z, _50.w);
    _40 = abs(_40) + (-_50.xy);
    _40 = max(_40, 0.0f.xx);
    _40.x = dot(_40, _40);
    _40.x = sqrt(_40.x);
    _9.x = (-_9.x) + _40.x;
    _40.x = ddx_coarse(_9.x);
    _88 = ddy_coarse(_9.x);
    _40.x = abs(_88) + abs(_40.x);
    _40.x += 9.9999997473787516355514526367188e-06f;
    _40.x = (-_9.x) / _40.x;
    _40.x += 0.5f;
    _40.x = clamp(_40.x, 0.0f, 1.0f);
    _122 = 0.0f >= _40.x;
    if ((int(_122) * (-1)) != 0)
    {
        discard;
    }
    _9.x += _RimWidth;
    _88 = max(_RimWidth, 9.9999997473787516355514526367188e-06f);
    _9.x /= _88;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x = _40.x * _9.x;
    float3 _168 = vs_TEXCOORD1 + (-_WorldSpaceCameraPos);
    _50 = float4(_168.x, _168.y, _168.z, _50.w);
    _88 = dot(_50.xyz, _50.xyz);
    _88 = sqrt(_88);
    _88 += (-_FadeEnd);
    _184 = _FadeStart + (-_FadeEnd);
    _184 = max(_184, 9.9999997473787516355514526367188e-05f);
    _88 /= _184;
    _88 = clamp(_88, 0.0f, 1.0f);
    _184 = _9.x * _RimAlpha;
    float3 _212 = (-_Color.xyz) + 1.0f.xxx;
    _50 = float4(_212.x, _212.y, _212.z, _50.w);
    float3 _223 = (_184.xxx * _50.xyz) + _Color.xyz;
    _50 = float4(_223.x, _223.y, _223.z, _50.w);
    _184 = max(_Color.w, _RimAlpha);
    _184 += (-_Color.w);
    _9.x = (_9.x * _184) + _Color.w;
    _9.x = _40.x * _9.x;
    _50.w = _88 * _9.x;
    _257 = _50;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._257 = _257;
    return stage_output;
}
#elif PORT_FS == 1
float4 _Color;
float _Radius;
float _RimWidth;
float _RimAlpha;
float _FadeStart;
float _FadeEnd;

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


static float2 vs_TEXCOORD2;
static float2 vs_TEXCOORD0;
static float3 vs_TEXCOORD1;
static float4 _272;

struct SPIRV_Cross_Output
{
    float4 _272 : SV_Target0;
};

static float2 _9;
static float2 _39;
static float4 _49;
static float _87;
static bool _121;
static float _199;

void frag_inner()
{
    _9 = vs_TEXCOORD2 * 0.5f.xx;
    _9.x = min(_9.y, _9.x);
    _9.x = min(_9.x, _Radius);
    _39 = vs_TEXCOORD0 + (-0.5f).xx;
    _39 *= vs_TEXCOORD2;
    float2 _55 = (vs_TEXCOORD2 * 0.5f.xx) + (-_9.xx);
    _49 = float4(_55.x, _55.y, _49.z, _49.w);
    _39 = abs(_39) + (-_49.xy);
    _39 = max(_39, 0.0f.xx);
    _39.x = dot(_39, _39);
    _39.x = sqrt(_39.x);
    _9.x = (-_9.x) + _39.x;
    _39.x = ddx_coarse(_9.x);
    _87 = ddy_coarse(_9.x);
    _39.x = abs(_87) + abs(_39.x);
    _39.x += 9.9999997473787516355514526367188e-06f;
    _39.x = (-_9.x) / _39.x;
    _39.x += 0.5f;
    _39.x = clamp(_39.x, 0.0f, 1.0f);
    _121 = 0.0f >= _39.x;
    if ((int(_121) * (-1)) != 0)
    {
        discard;
    }
    _9.x += _RimWidth;
    _87 = max(_RimWidth, 9.9999997473787516355514526367188e-06f);
    _9.x /= _87;
    _9.x = clamp(_9.x, 0.0f, 1.0f);
    _9.x = _39.x * _9.x;
    float3 _183 = vs_TEXCOORD1 + (-unity_StereoWorldSpaceCameraPos[0]);
    _49 = float4(_183.x, _183.y, _183.z, _49.w);
    _87 = dot(_49.xyz, _49.xyz);
    _87 = sqrt(_87);
    _87 += (-_FadeEnd);
    _199 = _FadeStart + (-_FadeEnd);
    _199 = max(_199, 9.9999997473787516355514526367188e-05f);
    _87 /= _199;
    _87 = clamp(_87, 0.0f, 1.0f);
    _199 = _9.x * _RimAlpha;
    float3 _227 = (-_Color.xyz) + 1.0f.xxx;
    _49 = float4(_227.x, _227.y, _227.z, _49.w);
    float3 _238 = (_199.xxx * _49.xyz) + _Color.xyz;
    _49 = float4(_238.x, _238.y, _238.z, _49.w);
    _199 = max(_Color.w, _RimAlpha);
    _199 += (-_Color.w);
    _9.x = (_9.x * _199) + _Color.w;
    _9.x = _39.x * _9.x;
    _49.w = _87 * _9.x;
    _272 = _49;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    vs_TEXCOORD2 = stage_input.io_TEXCOORD1;
    vs_TEXCOORD0 = stage_input.io_TEXCOORD0;
    vs_TEXCOORD1 = stage_input.io_TEXCOORD2;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._272 = _272;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
