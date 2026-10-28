Shader "Desktop/WallpaperCRT"
{
    Properties
    {
        _MainTex ("Wallpaper", 2D) = "white" {}
        _ScanlineStrength ("Scanlines", Range(0, 0.2)) = 0.055
        _VignetteStrength ("Vignette", Range(0, 0.2)) = 0.07
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _ScanlineStrength;
            float _VignetteStrength;

            float4 frag(v2f_img input) : SV_Target
            {
                float2 uv = input.uv;
                float4 color = tex2D(_MainTex, uv);
                float scanline = 0.5 + 0.5 * cos(uv.y * _MainTex_TexelSize.w * 2.094395);
                float2 edge = uv * 2.0 - 1.0;
                float vignette = dot(edge, edge) * 0.5;
                color.rgb *= 1.0 - scanline * _ScanlineStrength;
                color.rgb *= 1.0 - vignette * _VignetteStrength;
                return color;
            }
            ENDHLSL
        }
    }
}
