// Two-sided glass: back faces first (Cull Front, flipped normal, half alpha), then front faces.
// Ambient comes from light probes, or from a Bakery volume (BAKERY_VOLUME) through Bakery.cginc's volume textures.
Shader "GrahamVR/Glass"
{
    Properties
    {
        _Color ("Tint (alpha = how see-through)", Color) = (0.75, 0.8999999761581421, 1, 0.18000000715255737)
        _MainTex ("Pattern / Dirt (optional)", 2D) = "white" {}
        [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Strength", Range(0, 2)) = 0.6000000238418579
        _RimColor ("Rim Colour", Color) = (0.8500000238418579, 0.949999988079071, 1, 1)
        _RimPower ("Rim Sharpness", Range(0.5, 8)) = 3
        _RimStrength ("Rim Strength", Range(0, 2)) = 0.8999999761581421
        _Reflection ("Reflection", Range(0, 1)) = 0.44999998807907104
        _Gloss ("Highlight Sharpness", Range(8, 512)) = 160
        _Specular ("Highlight Strength", Range(0, 3)) = 1.2000000476837158
        [Toggle(BAKERY_VOLUME)] _BAKERY_VOLUME ("Use Bakery Volume", Float) = 1
        _VolumeLighting ("Volume Lighting Strength", Range(0, 2)) = 1
        [HideInInspector] _VolumeMin ("Volume min", Vector) = (0, 0, 0, 0)
        [HideInInspector] _VolumeInvSize ("Volume Inv Size", Vector) = (1000001, 1000001, 1000001, 0)
    }
    SubShader
    {
        Tags { "IgnoreProjector" = "True" "Queue" = "Transparent" "RenderType" = "Transparent" }
        LOD 200

        CGINCLUDE
        #include "UnityStandardCoreForward.cginc"
        #include "Assets/Bakery/shader/Bakery.cginc"

        half4 _RimColor;
        half _RimPower;
        half _RimStrength;
        half _Reflection;
        half _Gloss;
        half _Specular;
        half _VolumeLighting;

        struct GlassInput
        {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float4 tangent : TANGENT;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct GlassV2F
        {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 normal : TEXCOORD1;
            float3 worldPos : TEXCOORD2;
            UNITY_FOG_COORDS(3)
            float3 tangent : TEXCOORD4;
            float3 binormal : TEXCOORD5;
            UNITY_VERTEX_OUTPUT_STEREO
        };

        GlassV2F vertGlass(GlassInput v)
        {
            GlassV2F o;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            o.pos = UnityObjectToClipPos(v.vertex);
            o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
            UNITY_TRANSFER_FOG(o, o.pos);
            o.uv = TRANSFORM_TEX(v.uv, _MainTex);
            o.normal = UnityObjectToWorldNormal(v.normal);
            o.tangent = UnityObjectToWorldDir(v.tangent.xyz);
            o.binormal = cross(o.normal, o.tangent) * v.tangent.w * unity_WorldTransformParams.w;
            return o;
        }

        // side: -1 for the back-face pass (normal flipped), 1 for the front-face pass.
        half4 shadeGlass(GlassV2F i, float side)
        {
            half3 tn = UnpackNormal(tex2D(_BumpMap, i.uv));
            tn.xy *= _BumpScale;
            float3 n = normalize(tn.x * i.tangent + tn.y * i.binormal + tn.z * i.normal) * side;

        #ifdef BAKERY_VOLUME
            bool isGlobal = _VolumeInvSize.x > 1000000; // ~inf: no local volume, use the global one
            float3 lpUV = (i.worldPos - (isGlobal ? _GlobalVolumeMin : _VolumeMin)) * (isGlobal ? _GlobalVolumeInvSize : _VolumeInvSize);
            half4 tex0 = _Volume0.Sample(sampler_Volume0, lpUV);
            half4 tex1 = _Volume1.Sample(sampler_Volume0, lpUV);
            half4 tex2 = _Volume2.Sample(sampler_Volume0, lpUV);
            half3 ambient = max(tex0.xyz + tex1.xyz * n.x + tex2.xyz * n.y + half3(tex0.w, tex1.w, tex2.w) * n.z, 0) * _VolumeLighting;
        #else
            half3 ambient = max(ShadeSH9(half4(n, 1)), 0);
        #endif

            half4 albedo = tex2D(_MainTex, i.uv) * _Color;
            half3 diffuse = ambient * albedo.rgb;
            half3 rimTint = saturate(ambient) * 0.65 + 0.35;

            float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
            half3 env = DecodeHDR(UNITY_SAMPLE_TEXCUBE_LOD(unity_SpecCube0, reflect(-viewDir, n), 2), unity_SpecCube0_HDR);
            half rim = pow(1 - saturate(dot(n, viewDir)), _RimPower) * _RimStrength;
            half3 col = lerp(diffuse, env, (rim + 0.35) * _Reflection);

            float3 halfDir = normalize(normalize(_WorldSpaceLightPos0.xyz) + viewDir);
            half spec = pow(saturate(dot(n, halfDir)), _Gloss) * _Specular;

            half4 c;
            c.rgb = rim * _RimColor.rgb * rimTint + spec * _LightColor0.rgb + col;
            c.a = saturate(rim * 0.6 + albedo.a + spec);
            return c;
        }
        ENDCG

        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Front
            CGPROGRAM
            #pragma vertex vertGlass
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma shader_feature_local BAKERY_VOLUME

            half4 frag(GlassV2F i) : SV_Target
            {
                half4 c = shadeGlass(i, -1);
                c.a *= 0.5;
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }

        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            CGPROGRAM
            #pragma vertex vertGlass
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma shader_feature_local BAKERY_VOLUME

            half4 frag(GlassV2F i) : SV_Target
            {
                half4 c = shadeGlass(i, 1);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback "Transparent/Diffuse"
}
