Shader "Sprites/LegionHitFlash"
{
 Properties { [PerRendererData] _MainTex("Sprite",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) _Flash("Hit Flash",Range(0,1))=0 _FlashColor("Flash Color",Color)=(1,1,1,1) }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
 Cull Off Lighting Off ZWrite Off Blend One OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex SpriteVert
 #pragma fragment frag
 #include "UnitySprites.cginc"
 float _Flash;fixed4 _FlashColor;
 fixed4 frag(v2f i):SV_Target{fixed4 c=SampleSpriteTexture(i.texcoord)*i.color;c.rgb=lerp(c.rgb,_FlashColor.rgb,_Flash);c.rgb*=c.a;return c;}
 ENDCG
 }
 }
}
