using System;
using UnityEngine;
namespace Legion
{
    public enum ExplosionKind { Grenade,Poison,Shield }
    // Fixed pool, game-time driven: freezes with aiming/shop pauses and allocates nothing per frame.
    public sealed class LegionExplosionSprites:MonoBehaviour
    {
        public const int FrameCount=8;public const float Duration=.8f;
        private sealed class Visual{public SpriteRenderer renderer;public Sprite[] frames;public float start,end;}
        private readonly Visual[] pool=new Visual[32];private Sprite[] grenade,poison,shield;
        public static Sprite[] LoadFrames(bool toxic)
        =>LoadFrames(toxic?ExplosionKind.Poison:ExplosionKind.Grenade);
        public static Sprite[] LoadFrames(ExplosionKind kind)
        {
            if(kind==ExplosionKind.Grenade)return AlliedVfxArt73.Frames("U04_Blast");
            string name=kind.ToString();var first=Resources.LoadAll<Sprite>("Art/Combat16/"+name);Array.Sort(first,(a,b)=>string.CompareOrdinal(a.name,b.name));if(kind==ExplosionKind.Shield)return first;
            var tail=Resources.LoadAll<Sprite>("Art/Combat16/"+name+"Tail");Array.Sort(tail,(a,b)=>string.CompareOrdinal(a.name,b.name));var frames=new Sprite[first.Length+tail.Length];Array.Copy(first,frames,first.Length);Array.Copy(tail,0,frames,first.Length,tail.Length);return frames;
        }
        public void Emit(Vector2 center,float radius,float time,bool toxic)
        =>Emit(center,radius,time,toxic?ExplosionKind.Poison:ExplosionKind.Grenade);
        public void Emit(Vector2 center,float radius,float time,ExplosionKind kind)
        {
            if(grenade==null){grenade=LoadFrames(false);poison=LoadFrames(true);shield=LoadFrames(ExplosionKind.Shield);}
            var frames=kind==ExplosionKind.Shield?shield:kind==ExplosionKind.Poison?poison:grenade;if(frames.Length!=FrameCount)return;
            int slot=0;for(int i=0;i<pool.Length;i++){if(pool[i]==null||pool[i].end<=time){slot=i;break;}if(pool[i].start<pool[slot].start)slot=i;}
            var v=pool[slot];if(v==null){var go=new GameObject("ExplosionFrames");go.transform.SetParent(transform,false);v=new Visual{renderer=go.AddComponent<SpriteRenderer>()};v.renderer.sortingOrder=25000;pool[slot]=v;}
            v.frames=frames;v.start=time;v.end=time+Duration;v.renderer.sprite=frames[0];v.renderer.enabled=true;v.renderer.color=Color.white;v.renderer.transform.position=center;
            // All frames retain their source pixel scale, so ignition grows into the peak rather than being stretched to the same diameter.
            float size=Mathf.Max(frames[2].bounds.size.x,frames[2].bounds.size.y);v.renderer.transform.localScale=Vector3.one*(2*radius/size);
        }
        public void Present(float time)
        {foreach(var v in pool)if(v!=null){bool active=time<v.end;v.renderer.enabled=active;if(!active)continue;float t=Mathf.Clamp01((time-v.start)/Duration),frame=t*FrameCount;v.renderer.sprite=v.frames[Mathf.Min(FrameCount-1,(int)frame)];float alpha=frame<4?1:.85f*Mathf.Pow(Mathf.Clamp01((8-frame)/4),2);v.renderer.color=new Color(1,1,1,alpha);}}
        public void Clear(){foreach(var v in pool)if(v!=null){v.end=float.NegativeInfinity;v.renderer.enabled=false;}}
    }
}
