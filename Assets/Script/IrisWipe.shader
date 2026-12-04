Shader "UI/IrisWipe"
{
    Properties
    {
        [HideInInspector] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0,0,0,1)
        _Radius ("Radius (satuan tinggi layar)", Float) = 2
        _Softness ("Softness tepi", Float) = 0.02
        _Center ("Center (0-1)", Vector) = (0.5, 0.5, 0, 0)
        [Toggle] _Invert ("Invert (hitam di dalam lingkaran)", Float) = 0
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
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color  : COLOR;
            };

            struct v2f
            {
                float4 pos   : SV_POSITION;
                float4 color : COLOR;
                float4 sp    : TEXCOORD0;
            };

            fixed4 _Color;
            float _Radius;
            float _Softness;
            float4 _Center;
            float _Invert;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _Color;
                o.sp = ComputeScreenPos(o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.sp.xy / i.sp.w;
                float aspect = _ScreenParams.x / _ScreenParams.y;

                // jarak dari pusat, dikoreksi aspect ratio supaya lingkarannya bulat
                float2 p = (uv - _Center.xy) * float2(aspect, 1.0);
                float d = length(p);

                // di dalam radius = transparan (lubang), di luar = warna solid
                float a = smoothstep(_Radius - _Softness, _Radius, d);
                if (_Invert > 0.5) a = 1.0 - a;   // terbalik: lingkaran yang berwarna

                fixed4 c = i.color;
                c.a *= a;
                return c;
            }
            ENDCG
        }
    }
}
