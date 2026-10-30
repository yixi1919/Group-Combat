using System;
using UnityEngine;
namespace Legion
{
    // One grayscale animation, colored by the shared sprite shader. Bounded and battle-clock driven.
    public sealed class LegionDeathBurst69:MonoBehaviour
    {
        public const int Capacity=128,FrameCount=6;public const float Duration=.24f;
        sealed class Item{public SpriteRenderer renderer;public float start,size;public Color tint;}
        readonly Item[] pool=new Item[Capacity];int cursor;
        static Sprite[] frames;static Material material;
        public CombatWorld world;
        public static Sprite[] LoadFrames()
        {if(frames==null||frames.Length!=FrameCount||frames[0]==null){frames=Resources.LoadAll<Sprite>("Art/Death69/Burst");Array.Sort(frames,(a,b)=>string.CompareOrdinal(a.name,b.name));}return frames;}
        public static int FrameAt(float age)=>age<.04f?0:age<.08f?1:age<.12f?2:age<.18f?3:age<Duration?4:5;
        public static Color Tint(UnitKind kind)
        {
            switch(kind){case UnitKind.Crawler:return new Color(1,.30f,.13f);case UnitKind.IronShell:return new Color(.35f,.64f,.9f);case UnitKind.Stinger:return new Color(.7f,.25f,1);case UnitKind.Bomber:return new Color(.6f,1,.13f);case UnitKind.Drone:return new Color(.13f,.85f,1);case UnitKind.SiegeBeast:return new Color(1,.47f,.1f);case UnitKind.SoftLarva:return new Color(1,.56f,.2f);case UnitKind.ShellWorker:return new Color(.35f,.46f,1);case UnitKind.Lantern:return new Color(.85f,.3f,1);case UnitKind.SporeMushroom:return new Color(.6f,.95f,.25f);default:return new Color(.8f,.8f,.8f);}
        }
        public bool Emit(UnitRuntime unit,float time)
        {
            if(!unit.IsEnemy||unit.IsBoss||unit.hp>0)return false;
            var sprites=LoadFrames();if(sprites.Length!=FrameCount)return false;
            if(material==null)material=Resources.Load<Material>("Art/Death69/BurstTint");
            int index=-1;for(int j=0;j<pool.Length;j++){int i=(cursor+j)%pool.Length;if(pool[i]==null||time-pool[i].start>=Duration){index=i;break;}}
            if(index<0)index=cursor;cursor=(index+1)%pool.Length;var item=pool[index];
            if(item==null){var go=new GameObject("DeathBurstA",typeof(SpriteRenderer));go.transform.SetParent(transform,false);item=pool[index]=new Item{renderer=go.GetComponent<SpriteRenderer>()};item.renderer.sharedMaterial=material;item.renderer.sortingOrder=24000;}
            item.start=time;item.tint=Tint(unit.definition.kind);item.size=Mathf.Clamp(unit.VisualScale*.75f,.34f,unit.isElite?.95f:.75f);
            if(unit.definition.kind==UnitKind.SoftLarva)item.size*=1.3f*1.5f;
            item.renderer.transform.position=unit.position+Vector2.up*Mathf.Clamp(unit.VisualScale*.35f,.15f,.4f);item.renderer.transform.rotation=Quaternion.identity;
            item.renderer.transform.localScale=Vector3.one*(item.size/Mathf.Max(.01f,sprites[2].bounds.size.x));
            item.renderer.sprite=sprites[0];item.renderer.color=item.tint;item.renderer.enabled=true;return true;
        }
        public void Present(float time)
        {
            var sprites=LoadFrames();if(sprites.Length!=FrameCount)return;
            foreach(var item in pool)if(item!=null){float age=Mathf.Max(0,time-item.start);bool active=age+.00001f<Duration;item.renderer.enabled=active;if(!active)continue;item.renderer.sprite=sprites[FrameAt(age)];var c=item.tint;c.a=age<.18f?1:1-Mathf.Clamp01((age-.18f)/.06f);item.renderer.color=c;}
        }
        void LateUpdate(){if(world!=null)Present(world.GameTime);}
    }
}
