Shader "Anthophilia/AguaNocturna"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [PerRendererData] _FotogramaA ("Fotograma actual", 2D) = "white" {}
        [PerRendererData] _FotogramaB ("Fotograma siguiente", 2D) = "white" {}
        [PerRendererData] _Mezcla ("Mezcla", Range(0, 1)) = 0
        [PerRendererData] _Desplazamiento ("Desplazamiento", Float) = 0
        [PerRendererData] _Repeticiones ("Repeticiones", Float) = 2
        [PerRendererData] _FaseAgua ("Fase de oleaje", Float) = 0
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

            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            TEXTURE2D(_FotogramaA);
            TEXTURE2D(_FotogramaB);
            SAMPLER(sampler_FotogramaA);

            float _Mezcla;
            float _Desplazamiento;
            float _Repeticiones;
            float _FaseAgua;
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

            float Trazo(float distancia, float grosor, float pixel)
            {
                return 1.0 - smoothstep(grosor, grosor + pixel, abs(distancia));
            }

            // Cada armónico completa un número entero de vueltas en el ciclo.
            half4 Frag(Varyings input) : SV_Target
            {
                const float vuelta = 6.2831853;
                float panel = (input.uv.x - 0.5) * _Repeticiones + 0.5 + _Desplazamiento;
                float espejo = 1.0 - abs(frac(panel * 0.5) * 2.0 - 1.0);
                float y = input.uv.y;
                float2 uv = float2(espejo, y);
                half4 a = SAMPLE_TEXTURE2D(_FotogramaA, sampler_FotogramaA, uv);
                half4 b = SAMPLE_TEXTURE2D(_FotogramaB, sampler_FotogramaA, uv);
                half alpha = lerp(a.a, b.a, _Mezcla);
                float t = _FaseAgua;
                float x = panel * 0.5;
                float pixel = max(fwidth(y), 0.0005);
                float gradiente = saturate(y / 0.42);
                half3 azul = lerp(half3(.043,.15,.23), half3(.087,.275,.35), gradiente);
                half3 tinta = half3(.027,.105,.17);

                [unroll]
                for (int fila = 0; fila < 5; fila++)
                {
                    float profundidad = fila * 0.25;
                    float onda = vuelta * ((4.0 + fila) * x - t + fila * .193);
                    float contraola = vuelta * ((2.0 + fila) * x + t + fila * .32);
                    float amplitud = lerp(.021, .010, profundidad);
                    float cresta = .045 + fila * .069 + amplitud *
                        (sin(onda) + .34 * sin(2.0 * onda + 1.3) + .3 * sin(contraola));
                    float d = y - cresta;
                    float cara = smoothstep(-.052, -.010, d) * (1.0 - smoothstep(-.008, .001, d));
                    azul += cara * half3(.038,.082,.092);
                    float sombra = Trazo(d + .005, lerp(.0046,.0026,profundidad), pixel);
                    azul = lerp(azul, tinta, sombra * .86);

                    float tramo = frac((10.0 + fila * 2.0) * x - 2.0 * t + fila * .37);
                    float punta = pow(saturate(sin(tramo * 3.14159265)), 2.0);
                    float quiebre = sin(onda + .8);
                    float espuma = Trazo(d - .004 - .004 * tramo, .0012 + .0023 * punta, pixel);
                    float fulgor = smoothstep(-.2, .8, quiebre) * punta;
                    azul = lerp(azul, half3(.36,.64,.67), espuma * fulgor * .82);

                    // Una segunda línea arqueada remata las crestas más altas.
                    float remate = smoothstep(.45, .95, quiebre);
                    float arco = d - (.008 + .013 * punta - .006 * tramo);
                    float bordeEspuma = Trazo(arco, .0009 + .0016 * punta, pixel);
                    azul = lerp(azul, half3(.44,.71,.72), bordeEspuma * remate * punta * .72);

                    float rizo = Trazo(d + .025 + .005 * sin(onda + tramo * 4.0), .0015, pixel);
                    azul = lerp(azul, half3(.25,.49,.56), rizo * punta * (1.0 - fulgor) * .48);
                }

                // Pequeños reflejos cálidos, al ritmo de las luciérnagas del bosque.
                float chispa = 0.0;
                [unroll]
                for (int i = 0; i < 3; i++)
                {
                    float cinta = y - (.084 + i * .099 + .007 * sin(vuelta * (5.0 * x - t + i * .32)));
                    float centro = abs(frac(7.0 * x - t + i * .27) - .5);
                    float pulso = pow(.5 + .5 * sin(vuelta * (3.0 * x + t + i * .21)), 5.0);
                    chispa += Trazo(cinta, .0012, pixel) * (1.0 - smoothstep(.025,.085,centro)) * pulso;
                }
                azul = lerp(azul, half3(.54,.54,.34), saturate(chispa) * .48);

                if (y > .29)
                {
                    float2 bordeUV = uv + float2(0, .012);
                    half bordeA = SAMPLE_TEXTURE2D(_FotogramaA, sampler_FotogramaA, bordeUV).a;
                    half bordeB = SAMPLE_TEXTURE2D(_FotogramaB, sampler_FotogramaA, bordeUV).a;
                    half borde = 1.0 - lerp(bordeA, bordeB, _Mezcla);
                    float espumaOrilla = .4 + .6 * pow(.5 + .5 * sin(vuelta * (9.0 * x - 2.0 * t)), 2.0);
                    azul = lerp(azul, half3(.33,.57,.58), borde * espumaOrilla * .65);
                }

                #if !defined(UNITY_COLORSPACE_GAMMA)
                azul = SRGBToLinear(azul);
                #endif
                return half4(azul * _Tinte.rgb * alpha * _Tinte.a, alpha * _Tinte.a);
            }

            ENDHLSL
        }
    }
}

