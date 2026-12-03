Shader "The Last Section/Papel de Pôster"
{
    Properties
    {
        _BaseMap ("Imagem", 2D) = "white" {}
        _MatteColor ("Passe-partout", Color) = (0.19, 0.17, 0.15, 1)
        [HideInInspector] _Fit ("Encaixe", Vector) = (1, 1, 0, 0)
        [HideInInspector] _HasImage ("Tem imagem", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "Papel"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex PosterVertex
            #pragma fragment PosterFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _MatteColor;
                float4 _Fit;
                half _HasImage;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings PosterVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 PosterFragment(Varyings input) : SV_Target
            {
                float2 uv = (input.uv - 0.5) / _Fit.xy + 0.5;
                if (_HasImage < 0.5 || any(uv < 0.0) || any(uv > 1.0))
                    return _MatteColor;

                half4 poster = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv);
                return half4(lerp(_MatteColor.rgb, poster.rgb, poster.a), 1.0h);
            }
            ENDHLSL
        }
    }
}
