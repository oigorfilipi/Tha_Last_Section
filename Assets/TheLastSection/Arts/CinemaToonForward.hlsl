#ifndef THE_LAST_SECTION_CINEMA_TOON_FORWARD
#define THE_LAST_SECTION_CINEMA_TOON_FORWARD

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

struct ToonAttributes
{
    float3 positionOS : POSITION;
    float3 normalOS : NORMAL;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct ToonVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    half3 normalWS : TEXCOORD1;
    half fogFactor : TEXCOORD2;
#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
    float4 shadowCoord : TEXCOORD3;
#endif
    UNITY_VERTEX_OUTPUT_STEREO
};

ToonVaryings ToonVertex(ToonAttributes input)
{
    UNITY_SETUP_INSTANCE_ID(input);
    ToonVaryings output = (ToonVaryings)0;
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    VertexPositionInputs positions = GetVertexPositionInputs(input.positionOS);
    output.positionCS = positions.positionCS;
    output.positionWS = positions.positionWS;
    output.normalWS = TransformObjectToWorldNormal(input.normalOS);
    output.fogFactor = ComputeFogFactor(positions.positionCS.z);
#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
    output.shadowCoord = GetShadowCoord(positions);
#endif
    return output;
}

half3 ToonDirectLight(Light light, half3 normalWS)
{
    half facing = dot(normalWS, light.direction);
    half ramp = lerp(0.23h, 0.58h, step(_MidThreshold, facing));
    ramp = lerp(ramp, 1.0h, step(max(_MidThreshold, _LightThreshold), facing));

    return light.color * (step(0.001h, facing) * ramp
        * saturate(light.distanceAttenuation) * light.shadowAttenuation);
}

half4 ToonFragment(ToonVaryings input) : SV_Target
{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    InputData inputData = (InputData)0;
    inputData.positionWS = input.positionWS;
    inputData.normalWS = NormalizeNormalPerPixel(input.normalWS);
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
    inputData.shadowCoord = input.shadowCoord;
#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
    inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
#endif

    const half4 shadowMask = half4(1, 1, 1, 1);
    Light mainLight = GetMainLight(inputData.shadowCoord, inputData.positionWS, shadowMask);
    half3 lighting = ToonDirectLight(mainLight, inputData.normalWS);

#if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
    #if USE_CLUSTER_LIGHT_LOOP
    UNITY_LOOP for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); ++lightIndex)
    {
        CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
        Light light = GetAdditionalLight(lightIndex, inputData.positionWS, shadowMask);
        lighting += ToonDirectLight(light, inputData.normalWS);
    }
    #endif

    uint lightCount = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(lightCount)
        Light light = GetAdditionalLight(lightIndex, inputData.positionWS, shadowMask);
        lighting += ToonDirectLight(light, inputData.normalWS);
    LIGHT_LOOP_END
#endif

    // The fill keeps silhouettes and embossed puzzle symbols legible in shadow.
    half3 color = _BaseColor.rgb * (_Ambient + min(lighting, 1.55h)) + _EmissionColor.rgb;
    return half4(MixFog(color, input.fogFactor), 1.0h);
}

#endif
