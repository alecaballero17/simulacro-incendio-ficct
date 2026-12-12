Shader "FICCT/Cielo de atardecer"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Varyings { float4 pos : SV_POSITION; float3 direction : TEXCOORD0; };
            Varyings vert(float4 pos : POSITION)
            {
                Varyings result;
                result.pos = UnityObjectToClipPos(pos);
                result.direction = pos.xyz;
                return result;
            }
            float4 frag(Varyings input) : SV_Target
            {
                float3 dir = normalize(input.direction);
                float height = max(0.0, dir.y);
                float evening = smoothstep(-.55, .7, dir.z * .75 - dir.x * .5);
                float3 horizon = lerp(float3(.82,.46,.61), float3(1.0,.70,.50), evening);
                float3 high = lerp(float3(.43,.44,.69), float3(.56,.43,.67), evening);
                float3 sky = lerp(horizon, high, smoothstep(0.01,.60,height));
                float3 ground = float3(.61,.39,.52);
                return float4(lerp(sky, ground, smoothstep(0,.25,-dir.y)),1);
            }
            ENDHLSL
        }
    }
}
