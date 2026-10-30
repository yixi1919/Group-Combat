using UnityEngine;
namespace Legion
{
    /// <summary>Independent sprite snapshots survive entity-slot and living-view pool reuse.</summary>
    public sealed class LegionDeathFade:MonoBehaviour
    {
        public const float Duration=.65f;
        private sealed class Corpse{public SpriteRenderer renderer;public float elapsed,groundY;public Color color;}
        private readonly Corpse[] corpses=new Corpse[64];private int cursor;
        public void Capture(LegionUnitView view,float groundY)
        {
            if(view==null||view.body==null)return;
            int slot=cursor;for(int j=0;j<corpses.Length;j++){int i=(cursor+j)%corpses.Length;if(corpses[i]==null||!corpses[i].renderer.enabled){slot=i;break;}}cursor=(slot+1)%corpses.Length;
            var c=corpses[slot];if(c==null){c=new Corpse();corpses[slot]=c;var go=new GameObject("AllyDeathFade"+slot);go.transform.SetParent(transform,false);c.renderer=go.AddComponent<SpriteRenderer>();}
            var source=view.body;var target=c.renderer;target.sprite=source.sprite;target.sharedMaterial=source.sharedMaterial;target.flipX=source.flipX;target.flipY=source.flipY;target.sortingOrder=source.sortingOrder;
            target.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation);target.transform.localScale=source.transform.lossyScale;
            var block=new MaterialPropertyBlock();block.SetTexture("_MainTex",source.sprite.texture);block.SetFloat("_Flash",0);target.SetPropertyBlock(block);
            c.elapsed=0;c.groundY=groundY;c.color=source.color;c.color.a=1;target.color=c.color;target.enabled=true;
        }
        public void Present(float deltaTime,float sortOriginY,bool paused=false)
        {
            foreach(var c in corpses)if(c!=null&&c.renderer.enabled)
            {
                if(!paused)c.elapsed+=Mathf.Max(0,deltaTime);float alpha=Mathf.Clamp01(1-c.elapsed/Duration);var color=c.color;color.a=alpha;c.renderer.color=color;c.renderer.enabled=alpha>0;
                c.renderer.sortingOrder=9999-Mathf.Clamp(Mathf.RoundToInt((c.groundY-sortOriginY)*100),-8000,8000);
            }
        }
    }
}
