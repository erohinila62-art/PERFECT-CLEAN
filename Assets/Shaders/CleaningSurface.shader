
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
            "Queue" = "Geometry"
        }

        LOD 200

        CGPROGRAM

        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        sampler2D _DirtyTex;
        sampler2D _CleanTex;
        sampler2D _CleaningMask;

        struct Input
        {
            float2 uv_DirtyTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float2 uv = IN.uv_DirtyTex;

            fixed4 dirty = tex2D(_DirtyTex, uv);
            fixed4 clean = tex2D(_CleanTex, uv);

            float mask = tex2D(_CleaningMask, uv).r;

            fixed4 finalColor = lerp(dirty, clean, mask);

            o.Albedo = finalColor.rgb;
            o.Metallic = 0;
            o.Smoothness = 0.15;
            o.Alpha = 1;
        }

        ENDCG
    }

    FallBack "Diffuse"
}
