// Floatland sky: a soft gradient all around (also below the horizon, so the islands float in the sky),
// a warm glow around the sun and a few soft cartoon clouds.
Shader "Floatland/GradientSky"
{
    Properties
    {
        _TopColor ("Top", Color) = (0.36, 0.62, 0.95, 1)
        _HorizonColor ("Horizon", Color) = (0.98, 0.90, 0.78, 1)
        _BottomColor ("Bottom", Color) = (0.55, 0.75, 0.96, 1)
        _SunColor ("Sun Glow", Color) = (1, 0.93, 0.75, 1)
        _SunSize ("Sun Glow Size", Range(1, 200)) = 40
        _CloudColor ("Clouds", Color) = (1, 1, 1, 1)
        _CloudAmount ("Cloud Amount", Range(0, 1)) = 0.45
        _CloudSpeed ("Cloud Speed", Float) = 0.004
        _SeaShadow ("Cloud Sea Shadow", Color) = (0.78, 0.84, 0.95, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _TopColor, _HorizonColor, _BottomColor, _SunColor, _CloudColor, _SeaShadow;
            float _SunSize, _CloudAmount, _CloudSpeed;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            float hash (float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float noise (float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x),
                            lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), f.x), f.y);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float y = d.y;

                // Gradient: horizon → top above, horizon → bottom below.
                fixed3 col = y > 0
                    ? lerp(_HorizonColor.rgb, _TopColor.rgb, pow(saturate(y), 0.6))
                    : lerp(_HorizonColor.rgb, _BottomColor.rgb, pow(saturate(-y), 0.5));

                // Warm glow around the sun (main light).
                float sun = saturate(dot(d, normalize(_WorldSpaceLightPos0.xyz)));
                col += _SunColor.rgb * pow(sun, _SunSize) * 0.6;

                // Soft clouds in a band just above the horizon.
                float2 uv = d.xz / (abs(y) + 0.25) * 1.5 + _Time.y * _CloudSpeed * float2(1, 0.3);
                float n = noise(uv) * 0.6 + noise(uv * 2.3) * 0.3 + noise(uv * 5.1) * 0.1;
                float band = smoothstep(0.0, 0.12, y) * (1 - smoothstep(0.35, 0.7, y));
                float cloud = smoothstep(1 - _CloudAmount, 1 - _CloudAmount + 0.15, n) * band;
                col = lerp(col, _CloudColor.rgb, cloud * 0.85);

                // Sea of clouds below the horizon: a flat layer seen from above, thick near the horizon.
                if (y < 0)
                {
                    float2 suv = d.xz / (-y + 0.05) * 0.9 + _Time.y * _CloudSpeed * 0.5 * float2(1, 0.4);
                    float s = noise(suv) * 0.55 + noise(suv * 2.1 + 3.7) * 0.3 + noise(suv * 4.7 + 9.1) * 0.15;
                    float puff = smoothstep(0.35, 0.6, s);
                    float shade = smoothstep(0.35, 0.85, s);                      // tops of the puffs are brighter
                    fixed3 sea = lerp(_SeaShadow.rgb, _CloudColor.rgb, shade);
                    float depthFade = 1 - smoothstep(0.25, 0.9, -y);              // thinner straight down
                    col = lerp(col, sea, puff * lerp(0.55, 1, depthFade));
                    col = lerp(col, _HorizonColor.rgb, (1 - smoothstep(0.0, 0.08, -y)) * 0.6);   // soft haze at the horizon
                }

                return fixed4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
