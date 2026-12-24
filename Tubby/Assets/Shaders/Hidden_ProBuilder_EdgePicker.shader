// Ported from the shipped Vulkan programs: spirv-cross HLSL with
// Unity's binding names restored. Each keyword set of the build selects its own translated stages.
Shader "Hidden/ProBuilder/EdgePicker"
{
    Properties
    {
    }
    SubShader
    {
        Tags { "DisableBatching" = "true" "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "ALWAYS" "ProBuilderPicker" = "EdgePass" }
        Pass
        {
            Name "Edges"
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
};
struct PortVaryingsFS
{
    float4 io_SV_Position : SV_Position;
    float4 io_TEXCOORD0 : TEXCOORD0;
};
#endif
#if defined(SHADER_STAGE_VERTEX)
#if PORT_VS == 0
cbuffer PortVertexGlobals
{
    float4 unity_OrthoParams;
    float4x4 unity_ObjectToWorld;
    float4x4 glstate_matrix_projection;
    float4x4 unity_MatrixV;
};


static float4 gl_Position;
static float4 _11;
static float4 _151;
static float4 _152;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float4 _152 : COLOR;
};

static float4 _9;
static float4 _49;
static float _114;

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
    float2 _103 = (unity_OrthoParams.ww * float2(0.0099999904632568359375f, -0.050000011920928955078125f)) + float2(0.9900000095367431640625f, 1.0f);
    _49 = float4(_103.x, _103.y, _49.z, _49.w);
    float3 _110 = _9.xyz * _49.xxx;
    _9 = float4(_110.x, _110.y, _110.z, _9.w);
    _114 = _49.y * _9.z;
    _49 = _9.yyyy * transpose(glstate_matrix_projection)[1];
    _49 = (transpose(glstate_matrix_projection)[0] * _9.xxxx) + _49;
    _9 = (transpose(glstate_matrix_projection)[2] * _114.xxxx) + _49;
    gl_Position = _9 + transpose(glstate_matrix_projection)[3];
    _151 = _152;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _152 = stage_input._152;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _151;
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
    float4 unity_OrthoParams;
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
static float4 _180;
static float4 _181;

struct SPIRV_Cross_Input
{
    float4 _11 : POSITION;
    float4 _181 : COLOR;
};

static float4 _9;
static int _48;
static float3 _56;
static float _136;
static float4 _143;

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
    float2 _125 = (unity_OrthoParams.ww * float2(0.0099999904632568359375f, -0.050000011920928955078125f)) + float2(0.9900000095367431640625f, 1.0f);
    _56 = float3(_125.x, _125.y, _56.z);
    float3 _132 = _9.xyz * _56.xxx;
    _9 = float4(_132.x, _132.y, _132.z, _9.w);
    _136 = _56.y * _9.z;
    _143 = _9.yyyy * transpose(unity_StereoMatrixP[uint(_48 + 1) / 4u])[uint(_48 + 1) % 4u];
    _143 = (transpose(unity_StereoMatrixP[uint(_48) / 4u])[uint(_48) % 4u] * _9.xxxx) + _143;
    _9 = (transpose(unity_StereoMatrixP[uint(_48 + 2) / 4u])[uint(_48 + 2) % 4u] * _136.xxxx) + _143;
    gl_Position = _9 + transpose(unity_StereoMatrixP[uint(_48 + 3) / 4u])[uint(_48 + 3) % 4u];
    _180 = _181;
}

PortVaryings vert(SPIRV_Cross_Input stage_input)
{
    _11 = stage_input._11;
    _181 = stage_input._181;
    vert_inner();
    PortVaryings stage_output = (PortVaryings)0;
    stage_output.io_SV_Position = gl_Position;
    stage_output.io_TEXCOORD0 = _180;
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
