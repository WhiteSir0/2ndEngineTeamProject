Shader "SSW/UI/AnalogGlitch"
{
    Properties
    {
        [PerRendererData] _MainTex ("Frame", 2D) = "black" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _VirtualSize ("Virtual Size", Vector) = (640, 360, 0, 0)
        _Seed ("Seed", Float) = 0
        _Jitter ("Scanline Jitter", Range(0, 1)) = 0
        _Jump ("Vertical Jump", Range(0, 1)) = 0
        _Shake ("Horizontal Shake", Float) = 0
        _Drift ("Color Drift", Float) = 0
        _Blocks ("Block Damage", Range(0, 1)) = 0
        _Tracking ("Tracking Band", Vector) = (0, 0, 0, 0)
        _Fade ("Signal Loss", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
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
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float4 _VirtualSize;
            float _Seed;
            float _Jitter;
            float _Jump;
            float _Shake;
            float _Drift;
            float _Blocks;
            float4 _Tracking;
            float _Fade;

            v2f vert(appdata input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.color = input.color * _Color;
                output.uv = input.texcoord;
                return output;
            }

            float hash(float2 value)
            {
                value = frac(value * float2(443.897, 441.423));
                value += dot(value, value.yx + 19.19);
                return frac((value.x + value.y) * value.x);
            }

            float wrap(float value, float size)
            {
                return value - floor(value / size) * size;
            }

            #define ChromaTaps 4

            float3 toYiq(float3 color)
            {
                return float3(
                    dot(color, float3(0.299, 0.587, 0.114)),
                    dot(color, float3(0.596, -0.274, -0.322)),
                    dot(color, float3(0.211, -0.523, 0.312)));
            }

            float3 fromYiq(float3 yiq)
            {
                return float3(
                    dot(yiq, float3(1.0, 0.956, 0.621)),
                    dot(yiq, float3(1.0, -0.272, -0.647)),
                    dot(yiq, float3(1.0, -1.106, 1.703)));
            }

            float3 fetch(float2 pixel)
            {
                pixel.x = wrap(pixel.x, _VirtualSize.x);
                pixel.y = clamp(pixel.y, 0.0, _VirtualSize.y - 1.0);
                return tex2D(_MainTex, (pixel + 0.5) / _VirtualSize.xy).rgb;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float2 pixel = floor(input.uv * _VirtualSize.xy);
                float row = wrap(pixel.y + floor(_Jump * _VirtualSize.y), _VirtualSize.y);

                float bandHeight = 1.0 + floor(hash(float2(_Seed, 3.1)) * 4.0);
                float jitter = hash(float2(floor(row / bandHeight), _Seed)) * 2.0 - 1.0;
                jitter *= step(1.0 - _Jitter * 0.55, abs(jitter));

                float trackDistance = abs(row / _VirtualSize.y - _Tracking.x);
                float inTrack = (1.0 - step(_Tracking.y, trackDistance)) * _Tracking.z;
                float shift = round(jitter * 30.0 * _Jitter + _Shake + inTrack * (hash(float2(row, _Seed + 5.0)) * 10.0 - 3.0));

                float2 block = floor(float2(pixel.x, row) / float2(24.0, 6.0));
                float damaged = step(1.0 - _Blocks * 0.3, hash(block + _Seed * 0.731));
                float2 displace = damaged * round((float2(hash(block + 1.7), hash(block + 9.2)) - 0.5) * float2(96.0, 20.0));

                float2 source = float2(pixel.x + shift, row) + displace;
                float drift = round(_Drift * (1.0 + damaged));
                float luma = toYiq(fetch(source)).x;
                float2 chroma = 0.0;
                for (int tap = 0; tap < ChromaTaps; tap++)
                {
                    chroma += toYiq(fetch(source - float2(drift + tap, 0.0))).yz;
                }

                chroma *= (1.0 - 0.3 * _Jitter) / ChromaTaps;
                float3 color = saturate(fromYiq(float3(luma, chroma)));
                color = lerp(color, floor(color * 4.0) / 4.0, damaged);

                float snow = hash(float2(pixel.x * 0.37 + row * 3.1, _Seed));
                float streak = step(0.6, snow) * inTrack;
                color = lerp(color, snow.xxx * 0.85 + 0.1, streak);

                color *= 1.0 - 0.12 * wrap(pixel.y, 2.0);

                float staticNoise = hash(float2(pixel.x + row * 7.0, _Seed + 11.0));
                color = lerp(color, staticNoise.xxx * 0.3, _Fade);

                return fixed4(color, 1.0) * input.color;
            }
            ENDCG
        }
    }
}
