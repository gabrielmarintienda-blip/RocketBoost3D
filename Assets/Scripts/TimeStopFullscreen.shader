Shader "Custom/TimeStopFullscreen"
{
    Properties
    {
        _Radius ("Radius", Float) = -1
        _EdgeWidth ("Edge Width", Float) = 0.15
        _Center ("Center (viewport)", Vector) = (0.5, 0.5, 0, 0)
        _Reverse ("Reverse", Float) = 0
        _Desaturate ("Desaturate (wave look)", Range(0, 1)) = 0.35
        _Hold ("Hold (0 = negative, 1 = black and white)", Range(0, 1)) = 0
        _Contrast ("Black and White Contrast", Range(0.5, 2)) = 1.2
        _HoldInvert ("Invert Black and White", Range(0, 1)) = 0
        _RingColor ("Ring Color", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "TimeStopPass"

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            float _Radius;
            float _EdgeWidth;
            float4 _Center;
            float _Reverse;
            float _Desaturate;
            float _Hold;
            float _Contrast;
            float _HoldInvert;
            float4 _RingColor;

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                float4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                // Distance to the wave center, corrected by aspect ratio so the wave is a circle
                float2 d = uv - _Center.xy;
                d.x *= _ScreenParams.x / _ScreenParams.y;
                float dist = length(d);

                // 1 inside the wave (soft edge), 0 outside
                float inside = 1.0 - smoothstep(_Radius, _Radius + _EdgeWidth, dist);
                // Bright ring at the wave front
                float ring = smoothstep(_Radius - _EdgeWidth, _Radius, dist) * inside;

                // Reverse wave: the inside shows normal colors, the outside keeps the stopped look
                float mask = lerp(inside, 1.0 - inside, _Reverse);

                // Look 1 (wave): negative colors, partly desaturated
                float3 negative = 1.0 - col.rgb;
                float negativeGray = dot(negative, float3(0.299, 0.587, 0.114));
                float3 waveLook = lerp(negative, negativeGray.xxx, _Desaturate);

                // Look 2 (hold): black and white with a bit of extra contrast
                float gray = dot(col.rgb, float3(0.299, 0.587, 0.114));
                gray = saturate((gray - 0.5) * _Contrast + 0.5);
                gray = lerp(gray, 1.0 - gray, _HoldInvert);
                float3 holdLook = gray.xxx;

                // _Hold blends from the wave look to the black and white look
                float3 stopped = lerp(waveLook, holdLook, _Hold);

                float3 result = lerp(col.rgb, stopped, mask);
                result += ring * _RingColor.rgb * 0.6;

                return float4(result, col.a);
            }
            ENDHLSL
        }
    }
}