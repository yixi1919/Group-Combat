using UnityEngine;
namespace Legion
{
    public sealed class LegionUnitView:MonoBehaviour,IPoolable
    {
        public SpriteRenderer body,health,shield,tierMarker;
        public MeshRenderer shadow;
        private UnitRuntime unit;private int generation;
        private Vector3 bodyRestScale,bodyRestPosition,shadowRestScale;private bool poseCached;
        private float gaitPhase,lastRenderTime;private bool hasRenderTime;
        private void RestoreBodyPose()
        {
            if(body==null)return;
            if(!poseCached){bodyRestScale=body.transform.localScale;bodyRestPosition=body.transform.localPosition;shadowRestScale=shadow!=null?shadow.transform.localScale:Vector3.one;poseCached=true;}
            body.transform.localScale=bodyRestScale;body.transform.localPosition=bodyRestPosition;
        }
        public void Bind(UnitRuntime value){RestoreBodyPose();unit=value;generation=value.generation;gaitPhase=value.entityId*2.399963f%(Mathf.PI*2);hasRenderTime=false;transform.localScale=Vector3.one*(value.fusion==3?1.35f:value.fusion==2?1.18f:1);}
        public void Present(float alpha,float time,float sortOriginY=0)
        {
            if(unit==null||unit.generation!=generation)return;
            var point=Vector2.Lerp(unit.previousPosition,unit.position,alpha);transform.position=new Vector3(point.x,point.y,0);body.sortingOrder=10000-Mathf.Clamp(Mathf.RoundToInt((point.y-sortOriginY)*100),-8000,8000);
            float renderTime=time+(Mathf.Clamp01(alpha)-1)*CombatWorld.TickInterval;
            float renderDelta=hasRenderTime?Mathf.Clamp(renderTime-lastRenderTime,0,.1f):0;lastRenderTime=renderTime;hasRenderTime=true;
            float lift=0,stretch=0;bool airborne=unit.knockedUntil>time;
            float speed=(unit.position-unit.previousPosition).magnitude/CombatWorld.TickInterval;
            if(airborne)lift=Mathf.Sin(Mathf.Clamp01(1-(unit.knockedUntil-time)/.45f)*Mathf.PI)*.35f;
            else if(unit.Alive&&!unit.isDecoy&&unit.frozenUntil<=time&&speed>.04f)
            {
                // The battle clock freezes with pause; entity phase keeps the whole crowd from bouncing in sync.
                gaitPhase=(gaitPhase+renderDelta*(10+Mathf.Min(speed,4)*2.5f))%(Mathf.PI*2);
                float wave=Mathf.Sin(gaitPhase);
                lift=Mathf.Max(0,wave)*(unit.IsBoss?.045f:.085f);stretch=wave*(unit.IsBoss?.035f:.065f);
            }
            var bodyScale=new Vector3(bodyRestScale.x*(1-stretch*.65f),bodyRestScale.y*(1+stretch),bodyRestScale.z);
            body.transform.localScale=bodyScale;
            body.transform.localPosition=bodyRestPosition+Vector3.up*(lift-body.sprite.bounds.min.y*(bodyScale.y-bodyRestScale.y));
            body.flipX=unit.targetSlot>=0&&unit.direction.x<0;
            body.color=unit.frozenUntil>time?new Color(0.48f,0.71f,0.78f):unit.isDecoy?new Color(0.45f,0.8f,0.8f,0.65f):unit.lastDamageTime>0&&time-unit.lastDamageTime<0.1f?new Color(1,0.66f,0.62f):Color.white;
            health.transform.localScale=new Vector3(Mathf.Clamp01(unit.hp/unit.maxHp)*0.7f,0.055f,1);health.color=unit.IsEnemy?new Color(0.64f,0.37f,0.3f):new Color(0.4f,0.72f,0.66f);health.sortingOrder=body.sortingOrder+1;health.enabled=unit.hp<unit.maxHp||unit.IsBoss;
            shield.transform.localScale=new Vector3(Mathf.Clamp01(unit.shield/unit.maxHp)*0.7f,0.035f,1);shield.enabled=unit.shield>0;shield.sortingOrder=body.sortingOrder+2;
            float top=body.transform.localPosition.y+body.sprite.bounds.max.y*body.transform.localScale.y;
            health.transform.localPosition=new Vector3(0,top+.10f,0);shield.transform.localPosition=new Vector3(0,top+.17f,0);
            transform.localScale=Vector3.one*(unit.fusion==3?1.35f:unit.fusion==2?1.18f:1);
            if(shadow!=null)
            {
                shadow.transform.localPosition=Vector3.zero;shadow.transform.localScale=shadowRestScale/transform.localScale.x;
                shadow.sortingOrder=0;shadow.enabled=unit.Alive;
            }
            if(tierMarker!=null){tierMarker.transform.localPosition=new Vector3(0,top+(health.enabled||shield.enabled?.27f:.08f),0);tierMarker.enabled=unit.fusion>1;tierMarker.sortingOrder=body.sortingOrder+3;tierMarker.color=unit.fusion==3?new Color(.8f,.67f,.4f):new Color(.5f,.75f,.8f);tierMarker.transform.localScale=Vector3.one*(unit.fusion==3?.18f:.12f);}
        }
        public void OnSpawned(){unit=null;RestoreBodyPose();}
        public void OnReleased(){unit=null;RestoreBodyPose();if(shadow!=null)shadow.enabled=false;}
    }
}
