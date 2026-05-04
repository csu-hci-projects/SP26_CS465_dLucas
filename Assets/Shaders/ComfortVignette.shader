Shader "AerialNav/ComfortVignette"
{
    Properties
    {
        _MainTex          ("Camera Texture",      2D)             = "white" {}
        _Intensity        ("Vignette Intensity",  Range(0, 1))    = 0
        _Softness         ("Vignette Softness",   Range(0.01, 1)) = 0.45
        _MinBrightness    ("Edge Min Brightness", Range(0, 1))    = 0.20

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

                // Remap UVs to [-1, 1] centered.
                float2 uv = i.uv * 2.0 - 1.0;

                // Determine temple direction per eye.
                // Left eye (0): temple is on the left  -> shift center left  (negative X).
                // Right eye (1): temple is on the right -> shift center right (positive X).
                // This pushes vignette falloff away from the nasal (inner) field
                // so binocular overlap zone receives minimal darkening.
                float  eyeSign = unity_StereoEyeIndex == 0 ? -1.0 : 1.0;
                float2 center  = float2(eyeSign * _TempleShift, 0.0);

                // Offset UV from the per-eye shifted center.
                float2 offset  = uv - center;

                // Squash horizontal axis to produce an elliptical falloff.
                // Lower _HorizontalSquash = wider horizontal = nasal edge pushed further out.
                float2 ellipse = float2(offset.x * _HorizontalSquash, offset.y);
                float  dist    = length(ellipse);

                // Smoothstep vignette mask: 1 at center, 0 at edges.
                float inner = 1.0 - _Intensity;
                float outer = inner + _Softness * (1.0 - _Intensity);
                float mask  = 1.0 - smoothstep(inner, outer, dist);

                // Floor: no region ever goes fully black.
                mask = max(mask, _MinBrightness);

                col.rgb *= mask;
                return col;
            }
            ENDCG
        }
    }

    Fallback Off
}
