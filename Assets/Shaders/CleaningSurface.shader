
Shader "PerfectClean/CleaningSurface"
{
    Properties
    {
        _DirtyTex ("Dirty Concrete", 2D) = "gray" {}
        _CleanTex ("Clean Concrete", 2D) = "white" {}
        _CleaningMask ("Cleaning Mask", 2D) = "black" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_DirtyTex);
            SAMPLER(sampler_DirtyTex);

            TEXTURE2D(_CleanTex);
            SAMPLER(sampler_CleanTex);

            TEXTURE2D(_CleaningMask);
            SAMPLER(sampler_CleaningMask);

            CBUFFER_START(UnityPerMaterial)
                float4 _DirtyTex_ST;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.uv = TRANSFORM_TEX(input.uv, _DirtyTex);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 dirty = SAMPLE_TEXTURE2D(
                    _DirtyTex, sampler_DirtyTex, input.uv
                );

                half4 clean = SAMPLE_TEXTURE2D(
                    _CleanTex, sampler_CleanTex, input.uv
                );

                half mask = SAMPLE_TEXTURE2D(
                    _CleaningMask,
                    sampler_CleaningMask,
                    input.uv
                ).r;

                return lerp(dirty, clean, mask);
            }

            ENDHLSL
        }
    }
}
