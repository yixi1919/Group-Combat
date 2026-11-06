using UnityEngine;
namespace Legion
{
    // Shared transparent sprite art. Bounded pool and battle time keep pause/reuse deterministic.
    public sealed class AlliedAttackVfx73:MonoBehaviour
    {
        public System.Func<UnitRuntime,Vector2> FireOrigin;
        Vector2 Origin(UnitRuntime source)=>FireOrigin!=null?FireOrigin(source):source.position+Vector2.up*.32f;
        public const int Capacity=192;
        sealed class Item
        {
            public SpriteRenderer renderer;public Sprite[] frames;public float start,duration,width,height;public Vector2 origin,end;
            public bool beam,follow,rise,muzzle;public UnitRuntime source,target;public int sourceGeneration,targetGeneration;
        }
        readonly Item[] pool=new Item[Capacity];int cursor;
        Item Emit(string key,Vector2 origin,Vector2 end,float time,float duration,float width,float height=0,bool beam=false,bool rise=false)
        {
            var frames=AlliedVfxArt73.Frames(key);if(frames.Length==0)return null;
            int index=cursor;for(int j=0;j<pool.Length;j++){int k=(cursor+j)%pool.Length;if(pool[k]==null||time>=pool[k].start+pool[k].duration){index=k;break;}}
            cursor=(index+1)%pool.Length;var item=pool[index];
            if(item==null){var go=new GameObject("AlliedVfx73",typeof(SpriteRenderer));go.transform.SetParent(transform,false);item=pool[index]=new Item{renderer=go.GetComponent<SpriteRenderer>()};item.renderer.sortingOrder=27000;}
            item.frames=frames;item.start=time;item.duration=duration;item.width=width;item.height=height;item.origin=origin;item.end=end;item.beam=beam;item.rise=rise;item.follow=item.muzzle=false;item.source=item.target=null;item.renderer.enabled=true;
            PresentItem(item,time);return item;
        }
        public void Melee(UnitRuntime source,UnitRuntime target,float time)
        {
            Muzzle(source,target,time);
            string key=source.definition.kind==UnitKind.Shield?"U01_Slash":source.definition.kind==UnitKind.Blade?"U07_Slash":"U06_Impact";
            Emit(key,source.position,target.position+Vector2.up*.3f,time,.28f,source.definition.kind==UnitKind.Blade?.7f:.55f);
            Emit(AlliedVfxArt73.Prefix(source.definition.kind)+"_Impact",target.position,target.position+Vector2.up*.3f,time,.22f,.26f);
        }
        public void Sniper(UnitRuntime source,UnitRuntime target,float time)
        {Emit("U03_Piercer",Origin(source),target.position+Vector2.up*.32f,time,.18f,0,.14f,true);}
        public void Impact(UnitRuntime source,Vector2 point,float time)
        {if(source!=null&&!source.IsEnemy)Emit(AlliedVfxArt73.Prefix(source.definition.kind)+"_Impact",point,point+Vector2.up*.28f,time,.24f,.25f);}
        public void Heal(UnitRuntime source,UnitRuntime target,float time)
        {
            if(target==null)return;bool repair=source!=null&&source.definition.kind==UnitKind.Engineer;string prefix=repair?"U06":"U05";
            if(source!=null&&(repair||source.definition.kind==UnitKind.Medic))Muzzle(source,target,time);
            if(source!=null&&source!=target)
            {
                var item=Emit(prefix+"_Beam",source.position,target.position,time,.3f,0,.4f,true);
                if(item!=null){item.follow=true;item.source=source;item.target=target;item.sourceGeneration=source.generation;item.targetGeneration=target.generation;}
            }
            Emit(prefix+"_Impact",target.position,target.position+Vector2.up*.35f,time,.32f,.27f);
            Emit(repair?"U06_Spark":"U05_Cross",target.position,target.position+Vector2.up*.5f,time,.65f,repair?.09f:.18f,0,false,true);
        }
        public void Muzzle(UnitRuntime source,UnitRuntime target,float time)
        {
            if(source==null||source.IsEnemy||source.isDecoy||!source.Alive)return;
            var direction=target==null?source.direction:target.position-source.position;
            if(direction.sqrMagnitude<.0001f)direction=source.direction;
            if(direction.sqrMagnitude<.0001f)direction=Vector2.right;
            direction.Normalize();
            var item=Emit(AlliedVfxArt73.Prefix(source.definition.kind)+"_Muzzle",source.position,source.position+direction,time,.15f,.34f);
            if(item==null)return;
            item.muzzle=true;item.source=source;item.sourceGeneration=source.generation;item.origin=direction;
            PresentItem(item,time);
        }
        void PresentItem(Item item,float time)
        {
            float age=Mathf.Max(0,time-item.start);bool active=age<item.duration;
            if(item.follow)active&=item.source.Alive&&item.target.Alive&&item.source.generation==item.sourceGeneration&&item.target.generation==item.targetGeneration;
            if(item.muzzle)active&=item.source.Alive&&item.source.generation==item.sourceGeneration;
            item.renderer.enabled=active;if(!active)return;
            if(item.follow){item.origin=Origin(item.source);item.end=item.target.position+Vector2.up*.32f;}
            var sprite=item.frames[Mathf.Min(item.frames.Length-1,Mathf.FloorToInt(age/item.duration*item.frames.Length))];item.renderer.sprite=sprite;
            var node=item.renderer.transform;var direction=item.end-item.origin;
            node.position=item.muzzle?Origin(item.source):item.beam?(item.origin+item.end)*.5f:item.end+Vector2.up*(item.rise?age*.65f:0);
            if(item.muzzle)direction=item.origin;
            node.rotation=Quaternion.Euler(0,0,item.beam||!item.rise?Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg:0);
            var size=sprite.bounds.size;
            node.localScale=item.beam?new Vector3(Mathf.Max(.08f,direction.magnitude)/size.x,item.height/size.y,1):Vector3.one*(item.width/Mathf.Max(size.x,size.y));
            item.renderer.color=new Color(1,1,1,Mathf.Clamp01((item.duration-age)/(item.duration*.3f)));
        }
        public void Present(float time){foreach(var item in pool)if(item!=null)PresentItem(item,time);}
        public void Clear(){foreach(var item in pool)if(item!=null){item.duration=0;item.renderer.enabled=false;}}
    }
}
