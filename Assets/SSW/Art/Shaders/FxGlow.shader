Shader "SSW/FX/Glow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Unused", 2D) = "white" {}
        _Shape ("Shape", Float) = 0
        _Body ("Body Boost", Float) = 1.6
        _Core ("Core Boost", Float) = 3
        _Glow ("Glow Strength", Float) = 0.7
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha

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
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            float _Shape;
            float _Body;
            float _Core;
            float _Glow;

            v2f vert(appdata input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.texcoord;
                return output;
            }

            float inside(float edge, float soft, float value)
            {
                return 1.0 - smoothstep(edge - soft, edge + soft, value);
            }

            float3 orb(float2 p)
            {
                float d = length(p);
                float aa = fwidth(d) * 1.2;
                float body = inside(0.46, aa, d);
                float core = inside(0.2, aa + 0.05, d);
                float glow = pow(saturate(1.0 - d), 2.4);
                return float3(body, core, glow);
            }

            float3 bolt(float2 uv, float2 p)
            {
                const float headX = 0.7;
                float y = abs(p.y);
                float along = saturate(uv.x / headX);
                float taper = 0.62 * pow(along, 0.55) + 0.0001;
                float headR = length(float2((uv.x - headX) / (1.0 - headX), y / 0.62));
                float r = uv.x > headX ? headR : y / taper;
                float aa = min(fwidth(r) * 1.2, 0.35);
                float fade = lerp(0.2, 1.0, along * along);
                float body = inside(0.82, aa, r) * fade;
                float core = inside(0.4, aa + 0.08, r) * smoothstep(0.35, 0.95, uv.x);
                float glow = pow(saturate(1.0 - r * 0.55), 2.0) * along;
                return float3(body, core, glow);
            }

            float3 beam(float2 uv, float2 p)
            {
                float y = abs(p.y);
                float aa = fwidth(y) * 1.2;
                float ends = smoothstep(0.0, 0.01, uv.x) * smoothstep(1.0, 0.99, uv.x);
                float body = inside(0.42, aa, y) * ends;
                float core = inside(0.16, aa + 0.04, y) * ends;
                float glow = pow(saturate(1.0 - y), 2.0) * ends;
                return float3(body, core, glow);
            }

            float3 ring(float2 p)
            {
                float d = length(p);
                float gap = abs(d - 0.84);
                float aa = fwidth(d) * 1.2;
                float body = inside(0.05, aa, gap);
                float glow = exp(-gap * 12.0) * inside(1.0, aa, d);
                return float3(body, 0.0, glow);
            }

            float3 halo(float2 p)
            {
                return float3(0.0, 0.0, pow(saturate(1.0 - length(p)), 2.2));
            }

            float3 shape(float2 uv)
            {
                float2 p = uv * 2.0 - 1.0;
                if (_Shape < 0.5)
                {
                    return halo(p);
                }

                if (_Shape < 1.5)
                {
                    return beam(uv, p);
                }

                if (_Shape < 2.5)
                {
                    return ring(p);
                }

                if (_Shape < 3.5)
                {
                    return bolt(uv, p);
                }

                return orb(p);
            }

            half4 frag(v2f input) : SV_Target
            {
                float3 mask = shape(input.uv);
                float body = mask.x;
                float core = mask.y;
                float glow = mask.z * _Glow;
                half3 tint = input.color.rgb;
                half3 rgb = lerp(tint * _Body, _Core.xxx, core) * body + tint * glow;
                return half4(rgb, body) * input.color.a;
            }
            ENDCG
        }
    }
}
