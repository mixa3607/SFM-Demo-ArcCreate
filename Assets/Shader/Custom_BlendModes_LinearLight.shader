Shader "Custom/BlendModes/LinearLight"
{
    Properties
    {
        _Color ("Color", Color) = (0,0,0,0)
        _MainTex ("Texture", 2D) = "white" {}
        _Modify ("Modify", Vector) = (0,0,1,1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" }

        GrabPass
        {
            "_LinearLightGrabTex"
        }

        Pass
        {
            Cull Off
            ZWrite Off
            ZTest Always

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 grabPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _LinearLightGrabTex;
            float4 _Color;
            float4 _Modify;

            float BlendLinearLightf(float base, float blend)
            {
                return (blend < 0.5)
                    ? max(base + 2.0 * blend - 1.0, 0.0)
                    : min(base + 2.0 * (blend - 0.5), 1.0);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.grabPos = ComputeGrabScreenPos(o.vertex);
                return o;
            }

            float3 frag(v2f i) : SV_Target
            {
                float3 base = tex2Dproj(_LinearLightGrabTex, UNITY_PROJ_COORD(i.grabPos)).rgb;
                float2 uv = (i.uv + _Modify.xy) * _Modify.zw;
                float4 blend = tex2D(_MainTex, uv) * _Color;

                float3 res = float3(
                    BlendLinearLightf(base.r, blend.r),
                    BlendLinearLightf(base.g, blend.g),
                    BlendLinearLightf(base.b, blend.b)
                );

                return res * blend.a + base * (1.0 - blend.a);
            }
            ENDCG
        }
    }
}
