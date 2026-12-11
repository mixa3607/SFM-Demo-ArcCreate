Shader "UI/TriangleTile"
{
    Properties
    {
        _FromColor1 ("From Color 1", Color) = (1,1,1,1)
        _FromColor2 ("From Color 2", Color) = (1,1,1,1)
        _ToColor1 ("To Color 1", Color) = (1,1,1,1)
        _ToColor2 ("To Color 2", Color) = (1,1,1,1)
        _Progress ("Progress", Float) = 1
        _Scale ("Scale", Float) = 1
        _Falloff ("Falloff", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest LEqual
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex    : SV_POSITION;
                float2 screenPos : TEXCOORD0;
            };

            float4 _FromColor1;
            float4 _FromColor2;
            float4 _ToColor1;
            float4 _ToColor2;
            float _Progress;
            float _Scale;
            float _Falloff;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.vertex).xy;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.screenPos - 0.5;
                float2 p = float2(uv.x * _ScreenParams.x / _ScreenParams.y, uv.y) * 720.0;

                const float invSqrt3 = 0.5773502691896258;
                float3 tri;
                tri.x = (-p.x - p.y * invSqrt3) / _Scale;
                tri.y = (2.0 * p.y * invSqrt3) / _Scale;
                tri.z = (p.x - p.y * invSqrt3) / _Scale;

                float ix = ceil(tri.x);
                float iy = floor(tri.y) + 1.0;
                float iz = ceil(tri.z);

                float dist = abs(ix) + abs(iy) + abs(iz);
                bool isEven = frac((ix + iy + iz) * 0.5) == 0.0;

                float d = saturate(dist / _Falloff);
                float4 toColor = isEven ? _ToColor1 : lerp(_ToColor2, _ToColor1, d);
                float4 fromColor = isEven ? _FromColor1 : lerp(_FromColor2, _FromColor1, d);
                float t = saturate(_Progress - d / _Falloff);

                return lerp(fromColor, toColor, t);
            }
            ENDCG
        }
    }
}
