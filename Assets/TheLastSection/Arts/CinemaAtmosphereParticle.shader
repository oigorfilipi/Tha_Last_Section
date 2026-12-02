Shader "The Last Section/Poeira e fumaça"
{
    Properties
    {
        _Softness ("Suavidade das bordas", Range(0.1, 0.95)) = 0.72
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" }

        Pass
        {
            Name "Atmosfera"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Softness;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                half2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half2 centeredUV = input.uv * 2.0h - 1.0h;
                half ripple = sin(centeredUV.x * 8.0h + centeredUV.y * 5.0h)
                            * sin(centeredUV.y * 9.0h - centeredUV.x * 4.0h);
                half radius = dot(centeredUV, centeredUV) + ripple * 0.13h;
                half edge = smoothstep(1.0h - _Softness, 1.0h, radius);
                return half4(input.color.rgb, input.color.a * (1.0h - edge) * saturate(1.0h - radius));
            }
            ENDHLSL
        }
    }
}
