Shader "Custom/LineShader"
{
    Properties
    {
        _DotColor ("Dot Color", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _DotSpacing ("Dot Spacing", Range(0.05, 0.5)) = 0.15
        _DotRadius ("Dot Radius", Range(0.2, 1.0)) = 0.4
        _OutlineThickness ("Outline Thickness", Range(0.05, 0.3)) = 0.15
        _LineWidth ("Line Width", Range(0.5, 3.0)) = 1.0
    }
    
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            
            half4 _DotColor;
            half4 _OutlineColor;
            half _DotSpacing;
            half _DotRadius;
            half _OutlineThickness;
            half _LineWidth;
            
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }
            
            half4 frag(Varyings IN) : SV_Target
            {
                half alongLine = IN.uv.y / _DotSpacing;
                half nearestDot = round(alongLine);
                half dotCenterY = nearestDot * _DotSpacing;
                
                half2 dotUV = half2(IN.uv.x - 0.5, IN.uv.y - dotCenterY);
                dotUV.x *= _LineWidth;
                dotUV.y *= _DotSpacing * 10.0;
                
                half dist = length(dotUV);
                
                half dotMask = 1.0 - smoothstep(_DotRadius - 0.05, _DotRadius, dist);
                half outlineRadius = _DotRadius + _OutlineThickness;
                half outlineMask = 1.0 - smoothstep(outlineRadius - 0.05, outlineRadius, dist);
                half isOutline = outlineMask - dotMask;
                
                half3 color = _DotColor.rgb;
                half alpha = dotMask;
                
                if (isOutline > 0.01)
                {
                    color = _OutlineColor.rgb;
                    alpha = isOutline;
                }
                
                return half4(color, alpha + isOutline);
            }
            ENDHLSL
        }
    }
}