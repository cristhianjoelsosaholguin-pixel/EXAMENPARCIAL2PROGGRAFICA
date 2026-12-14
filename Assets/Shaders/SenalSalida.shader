Shader "FICCT/SenalSalida"
{
    Properties
    {
        _Color ("Color", Color) = (0,1,0,1)
        _Emission ("Emission", Float) = 2
        _Blink ("Blink", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS:POSITION; };
            struct Varyings { float4 positionHCS:SV_POSITION; };

            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float _Emission;
            float _Blink;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input):SV_Target
            {
                float parpadeo = lerp(1.0, 0.55 + sin(_Time.y * 6.0) * 0.45, _Blink);
                float3 salida = _Color.rgb * _Emission * parpadeo;
                return half4(salida, 1);
            }
            ENDHLSL
        }
    }
}
