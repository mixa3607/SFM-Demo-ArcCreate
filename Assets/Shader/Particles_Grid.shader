Shader "Particles/Grid"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _GridTex ("Grid Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex    : SV_POSITION;
                float4 color     : COLOR;
                float4 screenPos : TEXCOORD0;
                float2 texcoord  : TEXCOORD1;
            };

            sampler2D _GridTex;
            float4 _GridTex_TexelSize;
            float4 _Color;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _Color;
                o.screenPos = ComputeScreenPos(o.vertex);
                o.texcoord = v.texcoord;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 gridUV = i.screenPos.xy / i.screenPos.w;
                gridUV.x = gridUV.x * _ScreenParams.x * 720.0 / _ScreenParams.y / _GridTex_TexelSize.z * 0.5;
                gridUV.y = gridUV.y * 720.0 / _GridTex_TexelSize.w * 0.5;
                gridUV = fmod(gridUV, 1.0);

                float4 grid = tex2D(_GridTex, gridUV);

                float2 p = i.texcoord * 2.0 - 1.0;
                float fade = max(0.0, 1.0 - dot(p, p) * 1.25);

                float4 col;
                col.rgb = lerp(float3(1.0, 1.0, 1.0), i.color.rgb, grid.r * fade) * 0.5;
                col.a = grid.a * fade;
                return col;
            }
            ENDCG
        }
    }
}
