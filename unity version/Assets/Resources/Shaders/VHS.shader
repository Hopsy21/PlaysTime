Shader "PlaysTime/VHS"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} _Strength ("Strength", Range(0,2)) = 0.45 _Glitch ("Glitch", Range(0,1)) = 0 }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_TexelSize;
            float _Strength; float _Glitch;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; };
            v2f vert(appdata v) { v2f o; o.vertex = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }
            float rand(float2 co) { return frac(sin(dot(co, float2(12.9898,78.233))) * 43758.5453); }
            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float t = _Time.y;
                float wob = sin(uv.y * 180.0 + t * 7.0) * 0.0006 * _Strength;
                float band_y = frac(t * 0.07);
                float band = smoothstep(0.035, 0.0, abs(uv.y - band_y));
                wob += band * 0.006 * _Strength + (rand(float2(floor(uv.y * 90.0), floor(t * 20.0))) - 0.5) * 0.03 * _Glitch;
                uv.x += wob;
                float ca = 0.0016 * _Strength + 0.006 * _Glitch;
                float3 col;
                col.r = tex2D(_MainTex, uv + float2(ca, 0)).r;
                col.g = tex2D(_MainTex, uv).g;
                col.b = tex2D(_MainTex, uv - float2(ca, 0)).b;
                float scan = 0.5 + 0.5 * sin(uv.y * _ScreenParams.y * 1.57);
                col *= 1.0 - 0.10 * _Strength * scan;
                float n = rand(uv * float2(1.3, 0.7) + frac(t * 3.1));
                col += (n - 0.5) * 0.07 * _Strength + band * 0.08 * _Strength * n + _Glitch * (n - 0.5) * 0.25;
                col = lerp(col, dot(col, float3(0.3, 0.59, 0.11)).xxx, 0.12 * _Strength);
                col *= float3(1.02, 1.0, 0.96);
                float2 v = i.uv - 0.5;
                col *= 1.0 - dot(v, v) * 0.55 * _Strength;
                // jemný bloom-ish zdvih jasných míst + filmic křivka
                col += smoothstep(0.75, 1.0, col) * 0.12;
                col = col / (col + 0.55) * 1.55;
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
}
