// Sis: tek düzlemde iki hızda kayan gürültü, dikeyde bir kuşakta yoğun.
Shader "LastLantern/Fog"
{
    Properties
    {
        _FogTex ("Gurultu", 2D) = "black" {}
        _Color ("Renk", Color) = (0.5,0.6,0.7,1)
        _Density ("Yogunluk", Range(0,1)) = 0.3
        _Offset ("Kayma (yakin, uzak)", Vector) = (0,0,0,0)
        _Tiling ("Doseme", Vector) = (1,2,0,0)
        _Band ("Kusak (orta, yari kalinlik)", Vector) = (0.5,0.3,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_FogTex); SAMPLER(sampler_FogTex);
            CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            float4 _Offset;
            float4 _Tiling;
            float4 _Band;
            half _Density;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float4 fog : TEXCOORD0; float height : TEXCOORD1; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.position = TransformObjectToHClip(v.position.xyz);
                o.fog.xy = v.uv * _Tiling.xy + _Offset.xy;
                o.fog.zw = v.uv * _Tiling.xy * 0.6 + _Offset.zw + 0.37;
                o.height = v.uv.y;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half near = SAMPLE_TEXTURE2D(_FogTex, sampler_FogTex, i.fog.xy).r;
                half far = SAMPLE_TEXTURE2D(_FogTex, sampler_FogTex, i.fog.zw).r;
                half band = saturate(1 - abs(i.height - _Band.x) / _Band.y);
                // Yogunluk yukseldikce kusak ve bosluklar dolar: oda degisimini orter.
                half amount = lerp(near * far * band, 1, _Density * _Density * _Density);
                return half4(_Color.rgb, _Color.a * saturate(amount * _Density * 2));
            }
            ENDHLSL
        }
    }
}
