Shader "Key/VFX/SlashHit2D" {
    Properties {
        [HDR] _Color ("Color", Color) = (0.2, 2.4, 3.6, 1)
        _Progress ("Progress", Range(0, 1)) = 0.4
        _Opacity ("Opacity", Range(0, 1)) = 1
        [Enum(Slash,0,Flash,1,Ring,2,Spark,3)] _Mode ("Shape", Float) = 0
    }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass {
            Tags { "LightMode"="Universal2D" }
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Progress;
                float _Opacity;
                float _Mode;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            struct Varyings {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            Varyings Vert(Attributes input) {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target {
                float2 p = input.uv * 2.0 - 1.0;
                float mask;
                float3 color = _Color.rgb * input.color.rgb;
                if (_Mode < 0.5) {
                    float head = saturate(_Progress * 1.8);
                    float tail = saturate((_Progress - 0.2) * 1.35);
                    float sweep = smoothstep(tail - 0.06, tail + 0.04, input.uv.x)
                        * (1.0 - smoothstep(head - 0.035, head + 0.025, input.uv.x));
                    float edge = 1.0 - smoothstep(0.38, 1.0, abs(p.y));
                    float grain = 0.82 + 0.18 * sin(input.uv.x * 190.0 + sin(p.y * 25.0) * 2.0);
                    mask = sweep * edge * grain * (1.0 - smoothstep(0.68, 1.0, _Progress));
                    float core = pow(saturate(1.0 - abs(p.y) * 3.0), 3.0);
                    color = lerp(color, float3(4.0, 5.0, 5.0), core * 0.8);
                } else if (_Mode < 1.5) {
                    float glow = exp2(-dot(p, p) * 17.0);
                    float cross = exp2(-abs(p.x) * 70.0 - abs(p.y) * 3.0)
                        + exp2(-abs(p.y) * 70.0 - abs(p.x) * 3.0);
                    float diagonal = exp2(-abs(p.x + p.y) * 55.0 - abs(p.x - p.y) * 7.0)
                        + exp2(-abs(p.x - p.y) * 55.0 - abs(p.x + p.y) * 7.0);
                    mask = saturate(glow + cross + diagonal * 0.35);
                    color = lerp(color, float3(6.0, 5.0, 3.0), glow);
                } else if (_Mode < 2.5) {
                    float radius = length(p);
                    mask = (1.0 - smoothstep(0.018, 0.075, abs(radius - 0.78)));
                    mask *= 0.65 + 0.35 * sin(atan2(p.y, p.x) * 5.0 + _Progress * 4.0);
                } else {
                    mask = pow(saturate(1.0 - abs(p.x)), 1.5)
                        * pow(saturate(1.0 - abs(p.y)), 0.7);
                    color *= 2.0;
                }
                return half4(color, saturate(mask * _Opacity * _Color.a * input.color.a));
            }
            ENDHLSL
        }
    }
}
