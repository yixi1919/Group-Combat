using TMPro;
using System.Collections.Generic;
using UnityEngine;
namespace Legion
{
    public sealed class Battle68DamageNumbers:MonoBehaviour
    {
        sealed class Item{public TMP_Text text;public int id;public float start,amount;public bool critical;public Vector2 origin;}
        public CombatWorld world;
        readonly Item[] items=new Item[128];int cursor;
        GameObject prefab;readonly Dictionary<UnitDefinitionSO,float> heights=new Dictionary<UnitDefinitionSO,float>();
        float Height(UnitRuntime u){if(!heights.TryGetValue(u.definition,out var h)){var body=Resources.Load<GameObject>(u.definition.prefabKey).GetComponent<LegionUnitView>().body;h=body.transform.localPosition.y+body.sprite.bounds.max.y*body.transform.localScale.y;heights[u.definition]=h;}return h*u.VisualScale;}
        public void Emit(UnitRuntime unit,float damage)
        {Emit(unit,damage,false);}
        public void Emit(UnitRuntime unit,float damage,bool critical)
        {
            if(world==null||damage<=0)return;float now=world.GameTime;Item chosen=null;
            foreach(var item in items)if(item!=null&&item.id==unit.entityId&&item.critical==critical&&now-item.start<.08f){chosen=item;break;}
            if(chosen==null)
            {
                int index=-1;for(int j=0;j<items.Length;j++){int k=(cursor+j)%items.Length;if(items[k]==null||now-items[k].start>.55f){index=k;break;}}
                if(index<0)index=cursor;cursor=(index+1)%items.Length;chosen=items[index];
                if(chosen==null){if(prefab==null)prefab=Resources.Load<GameObject>("Legion/Effects/DamageNumber");var go=Instantiate(prefab,transform);chosen=items[index]=new Item{text=go.GetComponent<TMP_Text>()};}
                chosen.id=unit.entityId;chosen.start=now;chosen.amount=0;chosen.critical=critical;chosen.origin=unit.position+Vector2.up*(Height(unit)+.4f);
            }
            chosen.amount+=damage;chosen.text.text=System.Math.Round(chosen.amount,0,System.MidpointRounding.AwayFromZero).ToString("0");chosen.text.gameObject.SetActive(true);
        }
        void LateUpdate()
        {
            if(world==null)return;foreach(var item in items)if(item!=null){float t=(world.GameTime-item.start)/.55f;if(t>=1){item.text.gameObject.SetActive(false);continue;}item.text.transform.position=item.origin+new Vector2(((item.id%3)-1)*.04f,t*.55f);float alpha=1-Mathf.Clamp01((t-.65f)/.35f);item.text.color=item.critical?new Color(1,.12f,.12f,alpha):new Color(1,1,.85f,alpha);item.text.transform.localScale=Vector3.one*1.3f*(item.critical?1:.6f)*(1+.15f*Mathf.Sin(Mathf.Clamp01(t*4)*Mathf.PI));}
        }
    }
}
