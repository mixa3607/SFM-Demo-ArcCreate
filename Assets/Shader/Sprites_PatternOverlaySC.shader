Shader "Sprites/PatternOverlaySC"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
        _Modify ("Modify", Vector) = (0,0,1,1)
        _OverlayTex ("Overlay Texture", 2D) = "white" {}
        _PatternOffset ("Pattern Offset", Vector) = (0,0,0,0)
        _HSVOffset ("HSV Offset", Vector) = (0,0,0,0)
        _Scale ("Scale", Float) = 1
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
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ PIXELSNAP_ON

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
                float2 texcoord  : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            sampler2D _OverlayTex;
            float4 _OverlayTex_TexelSize;
            float4 _Color;
            float4 _Modify;
            float4 _PatternOffset;
            float4 _HSVOffset;
            float _Scale;
            float4 _TextureSampleAdd;

            float3 rgb2hsv(float3 c)
            {
                float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
                float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
                float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));

                float d = q.x - min(q.w, q.y);
                float e = 1.0e-10;
                return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
            }

            float3 hsv2rgb(float3 c)
            {
                float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
                float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
                return c.z * lerp(K.xxx, saturate(p - K.xxx), c.y);
            }

            float samplePattern(float4 screenPos, float multiplier)
            {
                float2 uv = float2(screenPos.x, -screenPos.y - 0.2 * multiplier) / screenPos.w;
                uv += _PatternOffset.xy * multiplier * _Time.x * 0.01;
                uv /= _Scale;
                uv.x = uv.x * _ScreenParams.x * (720.0 * multiplier) / _ScreenParams.y / _OverlayTex_TexelSize.z * 0.5;
                uv.y = uv.y * (720.0 * multiplier) / _OverlayTex_TexelSize.w * 0.5;
                return tex2D(_OverlayTex, frac(uv)).r;
            }

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.vertex);
                #ifdef PIXELSNAP_ON
                o.vertex = UnityPixelSnap(o.vertex);
                #endif
                o.color = v.color * _Color;
                o.texcoord = v.texcoord;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float pattern = saturate(samplePattern(i.screenPos, 1.0) + samplePattern(i.screenPos, 1.7));

                float2 uv = (i.texcoord + _Modify.xy) * _Modify.zw;
                float4 col = (tex2D(_MainTex, uv) + _TextureSampleAdd) * i.color;

                float3 hsv = rgb2hsv(col.rgb);
                hsv.x += _HSVOffset.x;
                hsv.y = saturate(hsv.y + _HSVOffset.y);
                hsv.z = saturate(hsv.z + _HSVOffset.z);

                col.rgb = lerp(col.rgb, hsv2rgb(hsv), pattern);
                return col;
            }
            ENDCG
        }
    }
}
