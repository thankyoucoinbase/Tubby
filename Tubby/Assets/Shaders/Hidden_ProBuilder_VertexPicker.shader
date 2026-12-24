// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "Hidden/ProBuilder/VertexPicker"
{
    Properties
    {
    }
    SubShader
    {
        Tags { "DisableBatching" = "true" "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "ALWAYS" "ProBuilderPicker" = "VertexPass" "RenderType" = "Transparent" }
        Pass
        {
            Name "Vertices"
            Blend Off
            ColorMask RGBA
            ZTest LEqual
            ZWrite On
            Cull Off
            Offset -1, -1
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
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
    float2 io_TEXCOORD1 : TEXCOORD1;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4 _ScreenParams;
    float4x4 unity_ObjectToWorld;
    float4x4 glstate_matrix_projection;
    float4x4 unity_MatrixV;
};


static float4 gl_Position;
static float4 _11;
static float2 _155;
static float2 vs_TEXCOORD0;
static float2 _224;
static float4 _226;
static float4 _227;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float4 _227 : COLOR;
    float2 _224 : TEXCOORD0;
    float2 _155 : TEXCOORD1;
};

static float4 _9;
static float4 _49;
static float _93;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    float3 _56 = _9.yyy * transpose(unity_MatrixV)[1].xyz;
    _49 = float4(_56.x, _56.y, _56.z, _49.w);
    float3 _67 = (transpose(unity_MatrixV)[0].xyz * _9.xxx) + _49.xyz;
    _49 = float4(_67.x, _67.y, _67.z, _49.w);
    float3 _78 = (transpose(unity_MatrixV)[2].xyz * _9.zzz) + _49.xyz;
    _9 = float4(_78.x, _78.y, _78.z, _9.w);
    float3 _89 = (transpose(unity_MatrixV)[3].xyz * _9.www) + _9.xyz;
    _9 = float4(_89.x, _89.y, _89.z, _9.w);
    _93 = (-transpose(glstate_matrix_projection)[3].w) + 1.0f;
    _49.x = (_93 * (-0.040000021457672119140625f)) + 0.9900000095367431640625f;
    float3 _112 = _9.xyz * _49.xxx;
    _9 = float4(_112.x, _112.y, _112.z, _9.w);
    _49 = _9.yyyy * transpose(glstate_matrix_projection)[1];
    _49 = (transpose(glstate_matrix_projection)[0] * _9.xxxx) + _49;
    _49 = (transpose(glstate_matrix_projection)[2] * _9.zzzz) + _49;
    _49 += transpose(glstate_matrix_projection)[3];
    float2 _143 = _49.xy / _49.ww;
    _9 = float4(_143.x, _143.y, _9.z, _9.w);
    float2 _151 = (_9.xy * 0.5f.xx) + 0.5f.xx;
    _9 = float4(_151.x, _151.y, _9.z, _9.w);
    float2 _159 = _155 * 3.5f.xx;
    _49 = float4(_159.x, _159.y, _49.z, _49.w);
    float2 _170 = (_9.xy * _ScreenParams.xy) + _49.xy;
    _9 = float4(_170.x, _170.y, _9.z, _9.w);
    float2 _178 = _9.xy / _ScreenParams.xy;
    _9 = float4(_178.x, _178.y, _9.z, _9.w);
    float2 _185 = _9.xy + (-0.5f).xx;
    _9 = float4(_185.x, _185.y, _9.z, _9.w);
    float2 _192 = _49.ww * _9.xy;
    _9 = float4(_192.x, _192.y, _9.z, _9.w);
    float2 _204 = _9.xy + _9.xy;
    gl_Position = float4(_204.x, _204.y, gl_Position.z, gl_Position.w);
    gl_Position.z = ((-_93) * 9.9999997473787516355514526367188e-05f) + _49.z;
    gl_Position.w = _49.w;
    vs_TEXCOORD0 = _224;
    _226 = _227;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _155 = stage_input._155;
    _224 = stage_input._224;
    _227 = stage_input._227;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD0 = _226;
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
    float4 _ScreenParams;
    float4x4 unity_ObjectToWorld;
};

cbuffer UnityStereoGlobals
{
    float4x4 unity_StereoMatrixP[2];
    float4x4 unity_StereoMatrixV[2];
    float4 _UnityStereoGlobals_m256[8];
    float4 _UnityStereoGlobals_m384[8];
    float4 _UnityStereoGlobals_m512[8];
    float4 _UnityStereoGlobals_m640[8];
    float4 _UnityStereoGlobals_m768[8];
    float4 _UnityStereoGlobals_m896[8];
    float3 _UnityStereoGlobals_m1024[2];
    float4 _UnityStereoGlobals_m1056[2];
};


static float4 gl_Position;
static float4 _11;
static float2 _188;
static float2 vs_TEXCOORD0;
static float2 _256;
static float4 _258;
static float4 _259;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float4 _259 : COLOR;
    float2 _256 : TEXCOORD0;
    float2 _188 : TEXCOORD1;
};

static float4 _9;
static int _48;
static float3 _56;
static float _115;
static float4 _139;
static float4 _164;

void vert_inner()
{
    _9 = _11.yyyy * transpose(unity_ObjectToWorld)[1];
    _9 = (transpose(unity_ObjectToWorld)[0] * _11.xxxx) + _9;
    _9 = (transpose(unity_ObjectToWorld)[2] * _11.zzzz) + _9;
    _9 += transpose(unity_ObjectToWorld)[3];
    _48 = int(gl_ViewID) << 2;
    _56 = _9.yyy * transpose(unity_StereoMatrixV[uint(_48 + 1) / 4u])[uint(_48 + 1) % 4u].xyz;
    _56 = (transpose(unity_StereoMatrixV[uint(_48) / 4u])[uint(_48) % 4u].xyz * _9.xxx) + _56;
    float3 _98 = (transpose(unity_StereoMatrixV[uint(_48 + 2) / 4u])[uint(_48 + 2) % 4u].xyz * _9.zzz) + _56;
    _9 = float4(_98.x, _98.y, _98.z, _9.w);
    float3 _111 = (transpose(unity_StereoMatrixV[uint(_48 + 3) / 4u])[uint(_48 + 3) % 4u].xyz * _9.www) + _9.xyz;
    _9 = float4(_111.x, _111.y, _111.z, _9.w);
    _115 = 1.0f + (-transpose(unity_StereoMatrixP[uint(_48 + 3) / 4u])[uint(_48 + 3) % 4u].w);
    _56.x = (_115 * (-0.040000021457672119140625f)) + 0.9900000095367431640625f;
    float3 _136 = _9.xyz * _56.xxx;
    _9 = float4(_136.x, _136.y, _136.z, _9.w);
    _139 = _9.yyyy * transpose(unity_StereoMatrixP[uint(_48 + 1) / 4u])[uint(_48 + 1) % 4u];
    _139 = (transpose(unity_StereoMatrixP[uint(_48) / 4u])[uint(_48) % 4u] * _9.xxxx) + _139;
    _139 = (transpose(unity_StereoMatrixP[uint(_48 + 2) / 4u])[uint(_48 + 2) % 4u] * _9.zzzz) + _139;
    _164 = _139 + transpose(unity_StereoMatrixP[uint(_48 + 3) / 4u])[uint(_48 + 3) % 4u];
    float2 _176 = _164.xy / _164.ww;
    _9 = float4(_176.x, _176.y, _9.z, _9.w);
    float2 _184 = (_9.xy * 0.5f.xx) + 0.5f.xx;
    _9 = float4(_184.x, _184.y, _9.z, _9.w);
    float2 _192 = _188 * 3.5f.xx;
    _164 = float4(_192.x, _192.y, _164.z, _164.w);
    float2 _203 = (_9.xy * _ScreenParams.xy) + _164.xy;
    _9 = float4(_203.x, _203.y, _9.z, _9.w);
    float2 _211 = _9.xy / _ScreenParams.xy;
    _9 = float4(_211.x, _211.y, _9.z, _9.w);
    float2 _218 = _9.xy + (-0.5f).xx;
    _9 = float4(_218.x, _218.y, _9.z, _9.w);
    float2 _225 = _164.ww * _9.xy;
    _9 = float4(_225.x, _225.y, _9.z, _9.w);
    float2 _237 = _9.xy + _9.xy;
    gl_Position = float4(_237.x, _237.y, gl_Position.z, gl_Position.w);
    gl_Position.z = ((-_115) * 9.9999997473787516355514526367188e-05f) + _164.z;
    gl_Position.w = _164.w;
    vs_TEXCOORD0 = _256;
    _258 = _259;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _188 = stage_input._188;
    _256 = stage_input._256;
    _259 = stage_input._259;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD1 = vs_TEXCOORD0;
    stage_output.io_TEXCOORD0 = _258;
    return stage_output;
}
#endif
#elif defined(SHADER_STAGE_FRAGMENT)
#if PORT_FS == 0
static float4 _9;
static float4 _11;

struct SPIRV_Cross_Output
{
    float4 _9 : SV_Target0;
};

void frag_inner()
{
    _9 = _11;
}

SPIRV_Cross_Output frag(PortVaryingsFS stage_input)
{
    _11 = stage_input.io_TEXCOORD0;
    frag_inner();
    SPIRV_Cross_Output stage_output;
    stage_output._9 = _9;
    return stage_output;
}
#endif
#endif
            ENDHLSL
        }
    }
}
