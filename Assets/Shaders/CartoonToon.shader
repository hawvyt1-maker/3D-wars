Shader "LastWar/CartoonToon"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _ShadowColor ("Shadow Color", Color) = (0.55, 0.6, 0.75, 1)
        _RampThreshold ("Ramp Threshold", Range(0.1, 0.9)) = 0.42
        _RampSmooth ("Ramp Smooth", Range(0.01, 0.35)) = 0.06
        _RimColor ("Rim Color", Color) = (1,1,1,0.45)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3.2
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            fixed4 _Color;
            fixed4 _ShadowColor;
            float _RampThreshold;
            float _RampSmooth;
            fixed4 _RimColor;
            float _RimPower;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 N = normalize(i.worldNormal);
                float3 L = normalize(_WorldSpaceLightPos0.xyz);
                float NdotL = saturate(dot(N, L));
                float ramp = smoothstep(_RampThreshold - _RampSmooth, _RampThreshold + _RampSmooth, NdotL);

                // 2-tone cel + soft fill (mobile hypercasual)
                fixed3 lit = _Color.rgb * _LightColor0.rgb;
                fixed3 shadow = _ShadowColor.rgb * _Color.rgb;
                fixed3 baseCol = lerp(shadow, lit, ramp);
                baseCol += _Color.rgb * UNITY_LIGHTMODEL_AMBIENT.rgb * 0.65;

                float3 V = normalize(_WorldSpaceCameraPos - i.worldPos);
                float rim = pow(1.0 - saturate(dot(V, N)), _RimPower);
                baseCol += _RimColor.rgb * rim * _RimColor.a;

                // Speck of gloss for toy-like finish
                float3 H = normalize(L + V);
                float spec = pow(saturate(dot(N, H)), 48) * ramp * 0.25;
                baseCol += spec;

                return fixed4(baseCol, 1);
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
