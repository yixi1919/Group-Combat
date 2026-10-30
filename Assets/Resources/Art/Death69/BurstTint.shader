Shader "Legion/DeathBurstTint69"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite Texture",2D)="white"{}
        _Color("Tint",Color)=(1,1,1,1)
        [MaterialToggle] PixelSnap("Pixel snap",Float)=0
        [HideInInspector] _RendererColor("RendererColor",Color)=(1,1,1,1)
        [HideInInspector] _Flip("Flip",Vector)=(1,1,1,1)
        [PerRendererData] _AlphaTex("External Alpha",2D)="white"{}
        [PerRendererData] _EnableExternalAlpha("Enable External Alpha",Float)=0
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True"}
        Cull Off Lighting Off ZWrite Off Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment BurstFrag
            #pragma multi_compile_instancing
            #pragma multi_compile _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"
            fixed4 BurstFrag(v2f input):SV_Target
            {
                fixed4 sample=SampleSpriteTexture(input.texcoord);
                clip(sample.a-.01);
                float gray=dot(sample.rgb,float3(.299,.587,.114));
                float3 rgb=input.color.rgb*smoothstep(.06,.62,gray);
                rgb=lerp(rgb,float3(1,1,1),smoothstep(.85,1,gray)*.72);
                float alpha=sample.a*input.color.a;
                return fixed4(rgb*alpha,alpha);
            }
            ENDCG
        }
    }
}
