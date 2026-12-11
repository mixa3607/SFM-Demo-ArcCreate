Shader "Gameplay/Waveform"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _HighlightColor ("Highlight color", Color) = (1,1,1,1)
        _Background ("Background", Color) = (1,1,1,1)
        _RepeatColor ("Repeat color", Color) = (1,1,1,1)
        _CurrentTimingSample ("Current sample", Float) = 0
        _AudioLength ("Audio length", Float) = 0
        _RepeatSampleFrom ("Repeat from", Float) = 0
        _RepeatSampleTo ("Repeat to", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="true"
            "IgnoreProjector"="true"
        }

        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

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
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _Color;
            float4 _HighlightColor;
            float4 _Background;
            float4 _RepeatColor;
            int _CurrentSample;
            int _AudioLength;
            int _RepeatSampleFrom;
            int _RepeatSampleTo;

            float sampleAudio(float uvx)
            {
                float pixelPos = (uvx * (float)_AudioLength) / 128.0;
                float pixelIndex = floor(pixelPos);
                float channelFrac = frac(pixelPos);

                float rowPos = pixelIndex * _MainTex_TexelSize.x;
                float u = frac(rowPos) + _MainTex_TexelSize.x * 0.5;
                float v = (floor(rowPos) + 0.5) * _MainTex_TexelSize.y;

                float4 tex = tex2Dlod(_MainTex, float4(u, v, 0.0, 0.0));

                float val;
                if (channelFrac < 0.25)
                {
                    val = tex.r;
                }
                else if (channelFrac < 0.5)
                {
                    val = tex.g;
                }
                else if (channelFrac < 0.75)
                {
                    val = tex.b;
                }
                else
                {
                    val = tex.a;
                }

                return val * 2.0 - 1.0;
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float yDist = abs(i.uv.y - 0.5) * 2.0;
                float dx = ddx(i.uv.x);
                float sampleIndex = i.uv.x * (float)_AudioLength;

                float sum = sampleAudio(i.uv.x)
                          + sampleAudio(i.uv.x + dx * 0.25)
                          + sampleAudio(i.uv.x + dx * 0.5)
                          + sampleAudio(i.uv.x + dx * 0.75);
                float height = sum * 0.25 + 0.05;

                if (height >= yDist)
                {
                    float4 col = (sampleIndex > (float)_CurrentSample) ? _Color : _HighlightColor;
                    if (sampleIndex > (float)_RepeatSampleFrom && sampleIndex < (float)_RepeatSampleTo)
                    {
                        col = lerp(col, _RepeatColor, 0.4);
                    }
                    return col;
                }

                return _Background;
            }
            ENDCG
        }
    }
}
