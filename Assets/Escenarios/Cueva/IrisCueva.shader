Shader "Anthophilia/IrisCueva"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Centro ("Centro", Vector) = (.5,.5,0,0)
        _Radio ("Radio", Float) = 2
        _Aspecto ("Aspecto", Float) = 1.777778
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };
            float4 _Centro;
            float _Radio, _Aspecto;
            v2f vert(appdata v) { v2f o; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.uv; return o; }
            fixed4 frag(v2f i) : SV_Target
            {
                float distancia=length((i.uv-_Centro.xy)*float2(_Aspecto,1));
                float alpha = _Radio <= 0 ? 1 : smoothstep(_Radio-.008, _Radio, distancia);
                return fixed4(0,0,0,alpha);
            }
            ENDCG
        }
    }
}
