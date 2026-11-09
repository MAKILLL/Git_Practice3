Shader "Lesson5/Opaque"
{
    Properties { _Color ("Color", Color) = (0.2, 0.7, 0.8, 1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "LessonOpaque"
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color;
            struct Input { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct Output { float4 position : SV_POSITION; float shade : TEXCOORD0; };
            Output vert(Input input)
            {
                Output output;
                output.position = UnityObjectToClipPos(input.vertex);
                float3 normal = UnityObjectToWorldNormal(input.normal);
                output.shade = 0.35 + 0.65 * saturate(dot(normal, normalize(float3(0.4, 0.8, -0.6))));
                return output;
            }
            fixed4 frag(Output input) : SV_Target { return fixed4(_Color.rgb * input.shade, 1); }
            ENDCG
        }
    }
}
