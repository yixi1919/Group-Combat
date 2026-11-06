using UnityEngine;
namespace Legion
{
    public sealed class LegionUnitView:MonoBehaviour,IPoolable
    {
        public SpriteRenderer body,health,shield,tierMarker;
        [Tooltip("Move this child in the prefab to position projectiles. Author for right-facing; X mirrors automatically.")]public Transform firePoint;
        public Vector2 FireOrigin(UnitRuntime source)
        {
            if(firePoint==null||body==null)return source.position;
            var local=body.transform.InverseTransformPoint(firePoint.position);
            if(source.direction.x<-.001f||(Mathf.Abs(source.direction.x)<=.001f&&body.flipX))local.x=-local.x;
            return source.position+(Vector2)(body.transform.TransformPoint(local)-transform.position);
        }
        public MeshRenderer shadow;
        private UnitRuntime unit;private int generation;
        private Vector3 bodyRestScale,bodyRestPosition,shadowRestScale;private bool poseCached;
        private float gaitPhase,lastRenderTime;private bool hasRenderTime;
        private MaterialPropertyBlock flash;
        [SerializeField]private SpriteRenderer tierOutline;
        [SerializeField]private Transform healthOutline;
        [SerializeField]private SpriteRenderer[] healthEdges=new SpriteRenderer[4];
        private void PresentHealthOutline(float top)
        {
            if(healthOutline==null)return;
            healthOutline.gameObject.SetActive(health.enabled);healthOutline.localPosition=new Vector3(0,top+(unit.IsEnemy?(unit.IsBoss?.16f:.10f)/unit.VisualScale:.10f),0);healthOutline.localScale=unit.IsEnemy?Vector3.one/unit.VisualScale:Vector3.one;foreach(var edge in healthEdges)edge.sortingOrder=health.sortingOrder+1;
            if(unit.IsBoss&&healthEdges.Length==4){float width=1.6f,height=.10f,t=.018f;for(int i=0;i<4;i++){bool horizontal=i<2;healthEdges[i].transform.localPosition=horizontal?new Vector3(0,(i==0?1:-1)*(height+t)*.5f,0):new Vector3((i==2?-1:1)*(width+t)*.5f,0,0);healthEdges[i].transform.localScale=horizontal?new Vector3(width+2*t,t,1):new Vector3(t,height+2*t,1);}}
        }
        private void RestoreBodyPose()
        {
            if(body==null)return;
            if(!poseCached){bodyRestScale=body.transform.localScale;bodyRestPosition=body.transform.localPosition;shadowRestScale=shadow!=null?shadow.transform.localScale:Vector3.one;poseCached=true;}
            body.transform.localScale=bodyRestScale;body.transform.localPosition=bodyRestPosition;
        }
        void OnDrawGizmosSelected(){if(firePoint==null)return;Gizmos.color=Color.yellow;Gizmos.DrawWireSphere(unit!=null?(Vector3)FireOrigin(unit):firePoint.position,.06f);}
        public float healthTopOverride;
        public void Bind(UnitRuntime value){RestoreBodyPose();body.flipX=false;unit=value;generation=value.generation;gaitPhase=value.entityId*2.399963f%(Mathf.PI*2);hasRenderTime=false;transform.localScale=Vector3.one*value.VisualScale;}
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
            if(!unit.IsEnemy)
            {
                // Aim owns facing, including when retreating or temporarily losing the target.
                if(Mathf.Abs(unit.direction.x)>.001f)body.flipX=unit.direction.x<0;
            }
            else body.flipX=unit.targetSlot>=0&&(unit.definition.kind>=UnitKind.SoftLarva?unit.direction.x>0:unit.direction.x<0);
            if(flash==null)flash=new MaterialPropertyBlock();body.GetPropertyBlock(flash);flash.SetTexture("_MainTex",body.sprite.texture);flash.SetColor("_FlashColor",unit.IsEnemy?Color.white:new Color(1,.08f,.06f,1));flash.SetFloat("_Flash",unit.Alive&&unit.lastDamageTime>0&&time-unit.lastDamageTime<(unit.IsBoss?.05f:unit.IsEnemy?.1f:.05f)?1:0);body.SetPropertyBlock(flash);
            body.color=unit.frozenUntil>time?new Color(0.48f,0.71f,0.78f):unit.isDecoy?new Color(0.45f,0.8f,0.8f,0.65f):unit.isElite?new Color(1,.86f,.65f):Color.white;
            if(unit.frozenUntil<=time&&CampaignProgression.VariantChapter(unit.definition.id)>0)body.color*=CampaignProgression.VariantColor(unit.definition.id);
            float healthFraction=Mathf.Clamp01(unit.hp/unit.maxHp);
            health.transform.localScale=new Vector3(healthFraction*(unit.IsEnemy?(unit.IsBoss?1.6f:.45f)/unit.VisualScale:.35f),unit.IsEnemy?(unit.IsBoss?.10f:.04f)/unit.VisualScale:.0275f,1);health.color=unit.IsEnemy?new Color(1,.22f,.18f):healthFraction>=.5f?Color.Lerp(new Color(1,.9f,.05f),new Color(.1f,.9f,.25f),(healthFraction-.5f)*2):Color.Lerp(new Color(1,.08f,.06f),new Color(1,.9f,.05f),healthFraction*2);health.sortingOrder=unit.IsEnemy?30000:body.sortingOrder+1;health.enabled=unit.hp>0&&(unit.IsBoss||unit.hp<unit.maxHp);
            // Hide temporary-shield indicators on every unit; shield absorption stays in combat logic.
            shield.transform.localScale=new Vector3(Mathf.Clamp01(unit.shield/unit.maxHp)*0.35f,0.035f,1);shield.enabled=false;shield.sortingOrder=body.sortingOrder+2;
            float top=body.transform.localPosition.y+(healthTopOverride>0?healthTopOverride:body.sprite.bounds.max.y)*body.transform.localScale.y;
            health.transform.localPosition=new Vector3(-(unit.IsEnemy?(unit.IsBoss?.8f:.225f)/unit.VisualScale:.175f)+health.transform.localScale.x*.5f,top+(unit.IsEnemy?(unit.IsBoss?.16f:.10f)/unit.VisualScale:.10f),0);shield.transform.localPosition=new Vector3(-.175f+shield.transform.localScale.x*.5f,top+.17f,0);
            PresentHealthOutline(top);
            transform.localScale=Vector3.one*unit.VisualScale;
            if(shadow!=null)
            {
                shadow.transform.localPosition=Vector3.zero;shadow.transform.localScale=shadowRestScale*(unit.isElite?1.6f:1)*Mathf.Max(.1f,unit.definition.visualScale)/transform.localScale.x;
                shadow.sortingOrder=0;shadow.enabled=unit.Alive;
            }
            if(tierMarker!=null){tierMarker.transform.localPosition=new Vector3(0,top+(health.enabled||shield.enabled?.27f:.08f),0);tierMarker.enabled=unit.fusion>1||unit.isElite;tierMarker.sortingOrder=body.sortingOrder+3;tierMarker.color=unit.fusion==3||unit.isElite?new Color(.8f,.67f,.4f):new Color(.5f,.75f,.8f);tierMarker.transform.localScale=Vector3.one*(unit.fusion==3?.18f:.12f)*(unit.fusion>1?.7f:1);if(tierOutline!=null){tierOutline.enabled=tierMarker.enabled&&unit.fusion>1;tierOutline.sortingOrder=tierMarker.sortingOrder-1;tierOutline.transform.localPosition=tierMarker.transform.localPosition;tierOutline.transform.localRotation=tierMarker.transform.localRotation;tierOutline.transform.localScale=tierMarker.transform.localScale*1.25f;}}
        }
        public void OnSpawned(){unit=null;RestoreBodyPose();health.enabled=shield.enabled=false;if(healthOutline!=null)healthOutline.gameObject.SetActive(false);}
        public void OnReleased(){unit=null;RestoreBodyPose();body.SetPropertyBlock(null);health.enabled=shield.enabled=false;if(shadow!=null)shadow.enabled=false;if(healthOutline!=null)healthOutline.gameObject.SetActive(false);}
    }
}
