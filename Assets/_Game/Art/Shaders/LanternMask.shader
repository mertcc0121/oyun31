// Fener: ekrani karartir, isik dairesinin icini acik birakip hafifce isitir. Tek cizim.
Shader "LastLantern/LanternMask"
{
    Properties
    {
        _DarkColor ("Karanlik", Color) = (0.02,0.04,0.07,0.95)
        _WarmColor ("Isik", Color) = (1,0.6,0.25,0.1)
        _Center ("Merkez (ekran orani)", Vector) = (0.5,0.45,0,0)
        _Radius ("Yaricap (ekran yuksekligi)", Float) = 0.8
        _Softness ("Yumusaklik", Float) = 0.5
        _Steps ("Basamak", Float) = 8
        _Aspect ("En / boy", Float) = 0.5625
        _HurtColor ("Hasar vinyeti", Color) = (0.8,0,0,0)
        _HurtWidth ("Vinyet kalinligi (ekran yuksekligi)", Float) = 0.14
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always
        Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _DarkColor;
            half4 _WarmColor;
            float4 _Center;
            float _Radius;
            float _Softness;
            float _Steps;
            float _Aspect;
            half4 _HurtColor;
            float _HurtWidth;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float2 fromCenter : TEXCOORD0; float2 uv : TEXCOORD1; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.position = TransformObjectToHClip(v.position.xyz);
                o.fromCenter = (v.uv - _Center.xy) * float2(_Aspect, 1);
                o.uv = v.uv;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float dist = length(i.fromCenter);
                float inner = _Radius * (1 - _Softness);
                float dark = saturate((dist - inner) / max(_Radius - inner, 1e-4));
                dark = floor(dark * _Steps + 0.5) / _Steps;
                half alpha = dark * _DarkColor.a;
                half3 warm = _WarmColor.rgb * _WarmColor.a * (1 - dark) * saturate(1 - dist / max(_Radius, 1e-4));
                float2 edge = min(i.uv, 1 - i.uv) * float2(_Aspect, 1);
                float near = saturate(1 - min(edge.x, edge.y) / _HurtWidth);
                half hurt = floor(near * near * _Steps + 0.5) / _Steps * _HurtColor.a;
                half4 color = half4(_DarkColor.rgb * alpha + warm, alpha) * (1 - hurt);
                return color + half4(_HurtColor.rgb * hurt, hurt);
            }
            ENDHLSL
        }
    }
}
