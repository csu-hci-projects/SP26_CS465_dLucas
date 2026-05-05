Shader "AerialNav/ComfortVignette"
{
    Properties
    {
        _MainTex          ("Camera Texture",      2D)             = "white" {}
        _Intensity        ("Vignette Intensity",  Range(0, 1))    = 0
        _Softness         ("Vignette Softness",   Range(0.01, 1)) = 0.45
        _MinBrightness    ("Edge Min Brightness", Range(0, 1))    = 0.0
        _TunnelMargin     ("Tunnel Margin",       Range(0, 0.25)) = 0

        [Space]
        [Header(Per Eye Temporal Bias)]
        _TempleShift      ("Temple Shift",        Range(0, 0.5))  = 0.18
        _HorizontalSquash ("Horizontal Squash",   Range(0.1, 1))  = 0.55
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float     _Intensity;
            float     _Softness;
            float     _MinBrightness;
            float     _TunnelMargin;
            float     _TempleShift;
            float     _HorizontalSquash;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                float2 uv = i.uv * 2.0 - 1.0;

                // Left eye (0): center shifts right (toward nose). Temporal is left (-x).
                // Right eye (1): center shifts left (toward nose). Temporal is right (+x).
                float eyeSign = unity_StereoEyeIndex == 0 ? 1.0 : -1.0;
                
                // Shift the clear center towards the nose.
                float2 center = float2(eyeSign * _TempleShift, 0.0);
                float2 d = uv - center;

                // Elliptical distance calculation.
                // We use length() on the squashed vector to get a radial-like gradient.
                float dist = length(float2(d.x * _HorizontalSquash, d.y));

                // Wide gradient mapping.
                // As _Intensity (speed) increases, we shrink the clear radius.
                // At _Intensity = 1, fade starts at 0.4 and reaches full black at 1.0.
                float inner = lerp(1.5, 0.4, _Intensity);
                float outer = lerp(2.0, 1.0, _Intensity);

                float vignette = smoothstep(inner, outer, dist);
                float mask = 1.0 - vignette;

                // Apply MinBrightness floor (0 for 100% black at edges).
                float floor = _MinBrightness * _Intensity;
                mask = max(mask, floor);

                col.rgb *= mask;
                return col;
            }
            ENDCG
        }
    }

    Fallback Off
}
