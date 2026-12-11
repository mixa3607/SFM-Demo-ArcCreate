Shader "Gameplay/Shadow"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ShadowColor ("ShadowColor", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask RGBA

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 _MainTex_ST;
            float4 _ShadowColor;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Properties)
            UNITY_INSTANCING_BUFFER_END(Props)

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                float2 uv = TRANSFORM_TEX(v.uv, _MainTex);
                float4 props = UNITY_ACCESS_INSTANCED_PROP(Props, _Properties);
                float4 pos = v.vertex;
                pos.x += (uv.x < 0.5 && uv.y < 0.5) ? props.x : 0.0;
                pos.x += (uv.x < 0.5 && uv.y > 0.5) ? props.y : 0.0;
                pos.x += (uv.x > 0.5 && uv.y < 0.5) ? props.z : 0.0;
                pos.x += (uv.x > 0.5 && uv.y > 0.5) ? props.w : 0.0;

                o.vertex = UnityObjectToClipPos(pos);
                o.uv = uv;
                o.worldPos = mul(unity_ObjectToWorld, pos).xyz;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                if (i.worldPos.z < -90.0 || i.worldPos.z > 50.0)
                {
                    return float4(0.0, 0.0, 0.0, 0.0);
                }

                float4 col = _ShadowColor;
                col.a *= UNITY_ACCESS_INSTANCED_PROP(Props, _Color).a * 0.7;
                return col;
            }
            ENDCG
        }
    }
}
