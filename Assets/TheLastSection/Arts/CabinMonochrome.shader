Shader "Hidden/The Last Section/Cabin Monochrome"
{
    Properties
    {
        _Contrast("Contraste", Range(1, 1.5)) = 1.10
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Passado em preto e branco"
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment MonochromeFragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Contrast;
            CBUFFER_END

            half4 MonochromeFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord);
                half luminance = dot(color.rgb, half3(0.2126h, 0.7152h, 0.0722h));
                half value = max(luminance * 0.88h, (luminance - 0.18h) * _Contrast + 0.18h);
                return half4(value, value, value, color.a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
