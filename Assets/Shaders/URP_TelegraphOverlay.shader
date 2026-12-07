Shader "DeathRelapse/URP_TelegraphOverlay"
{
    Properties
    {
        [MainColor] _BaseColor ("Base Color (RGBA)", Color) = (0.95, 0.14, 0.14, 0.34)
        _Intensity ("Color Intensity", Range(0.5, 3.0)) = 1.2
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest (Always=8, LEqual=4)", Float) = 8
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent+100"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "TelegraphOverlay"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest [_ZTest]
            Cull Off

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };

            // Khối CBUFFER giữ tương thích hoàn toàn với SRP Batcher trong URP 6.3
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Intensity;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                return half4(_BaseColor.rgb * _Intensity, _BaseColor.a);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
