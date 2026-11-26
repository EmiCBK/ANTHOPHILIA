Shader "Anthophilia/UI/Definitiva"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite original", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _SpriteRect ("UV del nivel", Vector) = (0,0,1,1)
        _Llena ("Definitiva llena", Range(0,1)) = 0
        _TiempoHUD ("Tiempo de animacion", Float) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; float4 local : TEXCOORD1; };
            sampler2D _MainTex;
            fixed4 _Color, _TextureSampleAdd;
            float4 _ClipRect;
            float4 _SpriteRect;
            float _Llena, _TiempoHUD;
            v2f vert(appdata v)
            {
                v2f o;
                o.local = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) + _TextureSampleAdd;
                float2 uv = (i.uv - _SpriteRect.xy) / max(_SpriteRect.zw, .0001);
                // Reflejo que recorre la miel; no deforma ni tapa el icono.
                float recorrido = frac(_TiempoHUD * .32) * 1.5 - .25;
                float banda = pow(saturate(1 - abs(uv.x + uv.y * .08 - recorrido) / .12), 3);
                bool miel = uv.x > .235 && uv.x < .96 && uv.y > .25 && uv.y < .72
                    && c.r > .2 && c.g > c.r * .25 && c.b < c.r * .45;
                if (miel) c.rgb = lerp(c.rgb, fixed3(1,.9,.48), _Llena * (.06 + .04 * sin(_TiempoHUD * 3) + banda * .3));
                c *= i.color;
                #ifdef UNITY_UI_CLIP_RECT
                c.a *= UnityGet2DClipping(i.local.xy, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(c.a - .001);
                #endif
                return c;
            }
            ENDCG
        }
    }
}
