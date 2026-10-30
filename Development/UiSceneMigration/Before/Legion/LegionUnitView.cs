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
        private MaterialPropertyBlock flash;
        private Transform healthOutline;private readonly SpriteRenderer[] healthEdges=new SpriteRenderer[4];
        private void PresentHealthOutline(float top)
        {
            if(unit.IsEnemy){if(healthOutline!=null)healthOutline.gameObject.SetActive(false);return;}
            if(healthOutline==null)
            {
                var root=new GameObject("HealthOutline");root.transform.SetParent(transform,false);healthOutline=root.transform;
                const float thickness=.008f,width=.35f,height=.0275f;
                for(int i=0;i<4;i++)
                {
                    var edge=new GameObject("BlackEdge"+i);edge.transform.SetParent(healthOutline,false);var r=edge.AddComponent<SpriteRenderer>();healthEdges[i]=r;r.sprite=health.sprite;r.sharedMaterial=health.sharedMaterial;r.color=Color.black;
                    bool horizontal=i<2;var size=r.sprite.bounds.size;edge.transform.localScale=new Vector3((horizontal?width+2*thickness:thickness)/size.x,(horizontal?thickness:height+2*thickness)/size.y,1);
                    edge.transform.localPosition=horizontal?new Vector3(0,(i==0?1:-1)*(height+thickness)*.5f,0):new Vector3((i==2?-1:1)*(width+thickness)*.5f,0,0);
                }
            }
            healthOutline.gameObject.SetActive(health.enabled);healthOutline.localPosition=new Vector3(0,top+.10f,0);foreach(var edge in healthEdges)edge.sortingOrder=body.sortingOrder+2;
        }
        private void RestoreBodyPose()
        {
            if(body==null)return;
            if(!poseCached){bodyRestScale=body.transform.localScale;bodyRestPosition=body.transform.localPosition;shadowRestScale=shadow!=null?shadow.transform.localScale:Vector3.one;poseCached=true;}
            body.transform.localScale=bodyRestScale;body.transform.localPosition=bodyRestPosition;
        }
        public void Bind(UnitRuntime value){RestoreBodyPose();unit=value;generation=value.generation;gaitPhase=value.entityId*2.399963f%(Mathf.PI*2);hasRenderTime=false;transform.localScale=Vector3.one*value.VisualScale;}
        public void Present(float alpha,float time,float sortOriginY=0,Vector2 squadVelocity=default(Vector2))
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
            if(!unit.IsEnemy&&squadVelocity.sqrMagnitude>.01f)
            {
                float x=unit.position.x-unit.previousPosition.x;if(Mathf.Abs(x)<.001f)x=squadVelocity.x;
                if(Mathf.Abs(x)>.001f)body.flipX=x<0;
            }
            else body.flipX=unit.targetSlot>=0&&unit.direction.x<0;
            if(flash==null)flash=new MaterialPropertyBlock();body.GetPropertyBlock(flash);flash.SetTexture("_MainTex",body.sprite.texture);flash.SetColor("_FlashColor",unit.IsEnemy?Color.white:new Color(1,.08f,.06f,1));flash.SetFloat("_Flash",unit.Alive&&unit.lastDamageTime>0&&time-unit.lastDamageTime<(unit.IsEnemy?.1f:.05f)?1:0);body.SetPropertyBlock(flash);
            body.color=unit.frozenUntil>time?new Color(0.48f,0.71f,0.78f):unit.isDecoy?new Color(0.45f,0.8f,0.8f,0.65f):unit.isElite?new Color(1,.86f,.65f):Color.white;
            float healthFraction=Mathf.Clamp01(unit.hp/unit.maxHp);
            health.transform.localScale=new Vector3(healthFraction*0.35f,unit.IsEnemy?0.055f:0.0275f,1);health.color=unit.IsEnemy?new Color(0.64f,0.37f,0.3f):healthFraction>=.5f?Color.Lerp(new Color(1,.9f,.05f),new Color(.1f,.9f,.25f),(healthFraction-.5f)*2):Color.Lerp(new Color(1,.08f,.06f),new Color(1,.9f,.05f),healthFraction*2);health.sortingOrder=body.sortingOrder+1;health.enabled=unit.hp<unit.maxHp||unit.IsBoss;
            shield.transform.localScale=new Vector3(Mathf.Clamp01(unit.shield/unit.maxHp)*0.35f,0.035f,1);shield.enabled=unit.shield>0;shield.sortingOrder=body.sortingOrder+2;
            float top=body.transform.localPosition.y+body.sprite.bounds.max.y*body.transform.localScale.y;
            health.transform.localPosition=new Vector3(-.175f+health.transform.localScale.x*.5f,top+.10f,0);shield.transform.localPosition=new Vector3(-.175f+shield.transform.localScale.x*.5f,top+.17f,0);
            PresentHealthOutline(top);
            transform.localScale=Vector3.one*unit.VisualScale;
            if(shadow!=null)
            {
                shadow.transform.localPosition=Vector3.zero;shadow.transform.localScale=shadowRestScale*(unit.isElite?1.6f:1)*Mathf.Max(.1f,unit.definition.visualScale)/transform.localScale.x;
                shadow.sortingOrder=0;shadow.enabled=unit.Alive;
            }
            if(tierMarker!=null){tierMarker.transform.localPosition=new Vector3(0,top+(health.enabled||shield.enabled?.27f:.08f),0);tierMarker.enabled=unit.fusion>1||unit.isElite;tierMarker.sortingOrder=body.sortingOrder+3;tierMarker.color=unit.fusion==3||unit.isElite?new Color(.8f,.67f,.4f):new Color(.5f,.75f,.8f);tierMarker.transform.localScale=Vector3.one*(unit.fusion==3?.18f:.12f);}
        }
        public void OnSpawned(){unit=null;RestoreBodyPose();if(healthOutline!=null)healthOutline.gameObject.SetActive(false);}
        public void OnReleased(){unit=null;RestoreBodyPose();body.SetPropertyBlock(null);if(shadow!=null)shadow.enabled=false;if(healthOutline!=null)healthOutline.gameObject.SetActive(false);}
    }
}
