Shader "Custom/BlendModes/SoftLight"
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
            "_GrabTexture"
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
            sampler2D _GrabTexture;
            float4 _Color;
            float4 _Modify;

            float BlendSoftLightf(float base, float blend)
            {
                return (blend < 0.5)
                    ? (2.0 * base * blend + base * base * (1.0 - 2.0 * blend))
                    : (sqrt(base) * (2.0 * blend - 1.0) + 2.0 * base * (1.0 - blend));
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
                float3 base = tex2Dproj(_GrabTexture, UNITY_PROJ_COORD(i.grabPos)).rgb;
                float2 uv = (i.uv + _Modify.xy) * _Modify.zw;
                float4 blend = tex2D(_MainTex, uv) * _Color;

                float3 res = float3(
                    BlendSoftLightf(base.r, blend.r),
                    BlendSoftLightf(base.g, blend.g),
                    BlendSoftLightf(base.b, blend.b)
                );

                return res * blend.a + base * (1.0 - blend.a);
            }
            ENDCG
        }
    }
}
