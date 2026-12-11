Shader "Compose/Waveform"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Background ("Background", Color) = (1,1,1,1)
        _FromSample ("FromSample", Float) = 0
        _ToSample ("ToSample", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        ZWrite Off
        ZTest LEqual
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask RGBA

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
            float4 _Background;
            int _FromSample;
            int _ToSample;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float pixelWidth = ddx(i.uv.x);
                float startSample = (float)_FromSample;
                float sampleSpan = (float)(_ToSample - _FromSample);
                float halfTexelY = 0.5 * _MainTex_TexelSize.y;

                float sum = 0.0;
                for (int n = 0; n < 6; n++)
                {
                    float u = ((float)n * pixelWidth) / 6.0 + i.uv.x;
                    float sampleIdx = u * sampleSpan + startSample;
                    sampleIdx -= fmod(sampleIdx, 6.0);
                    sampleIdx -= fmod(sampleIdx, 32.0);

                    float pixelIdx = sampleIdx / 128.0;
                    float pixel = floor(pixelIdx);
                    float rowPos = pixel * _MainTex_TexelSize.x;
                    float2 texUV = float2(
                        frac(rowPos) + _MainTex_TexelSize.x * 0.5,
                        floor(rowPos) * _MainTex_TexelSize.y + halfTexelY
                    );
                    float4 data = tex2Dlod(_MainTex, float4(texUV, 0.0, 0.0));

                    float channel = frac(pixelIdx);
                    float val = channel < 0.25 ? data.r : (channel < 0.5 ? data.g : (channel < 0.75 ? data.b : data.a));
                    val = val * 2.0 - 1.0;
                    sum += abs(val);
                }

                float avgAmp = sum / 6.0;
                float t = 2.0 * abs(i.uv.y - 0.5) / avgAmp;
                t = t * t;
                t = t * t;
                t = min(1.0, t);
                return lerp(_Background, _Color, t);
            }
            ENDCG
        }
    }
}
