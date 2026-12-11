Shader "Gameplay/Track"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Offset ("Offset", Float) = 1
        _Color ("Color", Color) = (1,1,1,1)
        _Modify ("Modify", Vector) = (0,0,1,1)
        _EdgeLAlpha ("Left edge", Float) = 1
        _Lane1Alpha ("Lane 1", Float) = 1
        _Lane2Alpha ("Lane 2", Float) = 1
        _Lane3Alpha ("Lane 3", Float) = 1
        _Lane4Alpha ("Lane 4", Float) = 1
        _EdgeRAlpha ("Right edge", Float) = 1
        _BoundaryL1 ("BoundaryL1", Float) = 0
        _Boundary12 ("Boundary12", Float) = 0
        _Boundary23 ("Boundary23", Float) = 0
        _Boundary34 ("Boundary34", Float) = 0
        _Boundary4R ("Boundary4R", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="true"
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

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float _Offset;
            float4 _Color;
            float4 _Modify;
            float _EdgeLAlpha;
            float _EdgeRAlpha;
            float _Lane1Alpha;
            float _Lane2Alpha;
            float _Lane3Alpha;
            float _Lane4Alpha;
            float _BoundaryL1;
            float _Boundary12;
            float _Boundary23;
            float _Boundary34;
            float _Boundary4R;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _Color;
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = fmod((i.uv + _Modify.xy) * _Modify.zw, 1.0);
                float4 col = tex2D(_MainTex, float2(uv.x, uv.y + _Offset)) * i.color;

                float laneAlpha;
                if (uv.x <= _BoundaryL1)
                {
                    laneAlpha = _EdgeLAlpha;
                }
                else if (uv.x <= _Boundary12)
                {
                    laneAlpha = _Lane1Alpha;
                }
                else if (uv.x <= _Boundary23)
                {
                    laneAlpha = _Lane2Alpha;
                }
                else if (uv.x <= _Boundary34)
                {
                    laneAlpha = _Lane3Alpha;
                }
                else if (uv.x <= _Boundary4R)
                {
                    laneAlpha = _Lane4Alpha;
                }
                else
                {
                    laneAlpha = _EdgeRAlpha;
                }

                col.a *= laneAlpha;
                return col;
            }
            ENDCG
        }
    }
}
