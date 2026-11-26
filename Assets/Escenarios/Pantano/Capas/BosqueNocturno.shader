Shader "Anthophilia/BosqueNocturno"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [PerRendererData] _FotogramaA ("Fotograma actual", 2D) = "white" {}
        [PerRendererData] _FotogramaB ("Fotograma siguiente", 2D) = "white" {}
        [PerRendererData] _Mezcla ("Mezcla", Range(0, 1)) = 0
        [PerRendererData] _Desplazamiento ("Desplazamiento", Float) = 0
        [PerRendererData] _Repeticiones ("Repeticiones", Float) = 2
        [PerRendererData] _BordeEntrada ("Suavidad entrada cueva", Float) = 0
        [PerRendererData] _Tinte ("Tinte", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            Tags { "LightMode"="Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_FotogramaA);
            TEXTURE2D(_FotogramaB);
            SAMPLER(sampler_FotogramaA);
            SAMPLER(sampler_FotogramaB);
            float _Mezcla;
            float _Desplazamiento;
            float _Repeticiones;
            float _BordeEntrada;
            half4 _Tinte;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float panel = (input.uv.x - 0.5) * _Repeticiones + 0.5 + _Desplazamiento;
                float2 uv = float2(1.0 - abs(frac(panel * 0.5) * 2.0 - 1.0), input.uv.y);
                half4 a = SAMPLE_TEXTURE2D(_FotogramaA, sampler_FotogramaA, uv);
                half4 b = SAMPLE_TEXTURE2D(_FotogramaB, sampler_FotogramaB, uv);
                a.rgb *= a.a;
                b.rgb *= b.a;
                half4 color = lerp(a, b, _Mezcla);
                if (_BordeEntrada > 0.0001) color *= smoothstep(0, _BordeEntrada, input.uv.x);
                return color * half4(_Tinte.rgb * _Tinte.a, _Tinte.a);
            }
            ENDHLSL
        }
    }
}
