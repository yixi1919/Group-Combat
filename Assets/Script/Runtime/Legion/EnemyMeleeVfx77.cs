using System;
using UnityEngine;
namespace Legion
{
    // A five-frame bite, anchored once at the enemy-side hinge. No live unit references.
    public sealed class EnemyMeleeVfx77:MonoBehaviour
    {
        public const int Capacity=192,FrameCount=5;
        public const float InitialOpeningAngle=120,ArtForwardFraction=.75f;
        public const float FrameDuration=.04f,FadeStart=FrameCount*FrameDuration,FadeDuration=.18f,Duration=FadeStart+FadeDuration;
        sealed class Item{public SpriteRenderer renderer;public float start;}
        readonly Item[] pool=new Item[Capacity];int cursor;
        static Sprite[] frames;
        public static Sprite[] LoadFrames()
        {
            if(frames==null||frames.Length!=FrameCount||frames[0]==null){frames=Resources.LoadAll<Sprite>("Art/EnemyMelee80/Clamp");Array.Sort(frames,(a,b)=>string.CompareOrdinal(a.name,b.name));}
            return frames;
        }
        public static int FrameAt(float age)=>Mathf.Clamp(Mathf.FloorToInt(Mathf.Max(0,age)/FrameDuration),0,FrameCount-1);
        public static float AlphaAt(float age)=>age<FadeStart?1:1-Mathf.Clamp01((age-FadeStart)/FadeDuration);
        public bool Emit(UnitRuntime source,UnitRuntime target,float time)
        {
            if(source==null||target==null||!source.IsEnemy)return false;var sprites=LoadFrames();if(sprites.Length!=FrameCount)return false;
            var direction=target.position-source.position;if(direction.sqrMagnitude<.0001f)direction=source.direction;if(direction.sqrMagnitude<.0001f)direction=Vector2.right;direction.Normalize();
            int index=cursor;for(int j=0;j<pool.Length;j++){int k=(cursor+j)%pool.Length;if(pool[k]==null||time-pool[k].start>=Duration){index=k;break;}}
            cursor=(index+1)%pool.Length;var item=pool[index];
            if(item==null){var go=new GameObject("EnemyBite77",typeof(SpriteRenderer));go.transform.SetParent(transform,false);item=pool[index]=new Item{renderer=go.GetComponent<SpriteRenderer>()};item.renderer.sortingOrder=27000;}
            item.start=time;var node=item.renderer.transform;
            // The hinge sits on the outside/front edge of the enemy, and +X faces the victim.
            node.position=source.position+Vector2.up*.25f+direction*source.FootRadius;
            node.rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);
            float width=Mathf.Max(Mathf.Clamp(source.VisualScale*.9f,.48f,1.6f),Vector2.Distance(source.position,target.position)-source.FootRadius);
            node.localScale=Vector3.one*(width*.6f/Mathf.Max(.01f,sprites[0].bounds.size.x*ArtForwardFraction));
            item.renderer.sprite=sprites[0];item.renderer.color=Color.white;item.renderer.enabled=true;return true;
        }
        public void Present(float time)
        {
            var sprites=LoadFrames();if(sprites.Length!=FrameCount)return;
            foreach(var item in pool)if(item!=null)
            {
                float age=Mathf.Max(0,time-item.start);item.renderer.enabled=age<Duration;
                if(!item.renderer.enabled)continue;item.renderer.sprite=sprites[FrameAt(age)];item.renderer.color=new Color(1,1,1,AlphaAt(age));
            }
        }
        public void Clear(){foreach(var item in pool)if(item!=null){item.start=float.NegativeInfinity;item.renderer.enabled=false;}}
    }
}
