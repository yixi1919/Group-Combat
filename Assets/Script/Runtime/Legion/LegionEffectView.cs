using UnityEngine;
namespace Legion
{
    public sealed class LegionEffectView:MonoBehaviour,IPoolable
    {
        public SpriteRenderer sprite;public LineRenderer line;
        private readonly Vector3[] points=new Vector3[64];
        private Vector2 lastPoint;
        Sprite original;PurpleProjectileTrail85 purpleTrail;HazardFill85 warningFill;
        void RestoreSprite(){if(original==null)original=sprite.sprite;sprite.sprite=original;sprite.sortingOrder=24000;}
        public void Projectile(ProjectileRuntime p,float time=0)
        {
            RestoreSprite();
            if(p.linear)
            {
                if(purpleTrail==null)purpleTrail=gameObject.AddComponent<PurpleProjectileTrail85>();purpleTrail.Present(p.position,time);
                line.enabled=false;sprite.enabled=true;sprite.sprite=Enemy66Art.Effect("Orb"+(Mathf.FloorToInt((time-p.spawned)*6)%3));sprite.color=Color.white;transform.position=p.position;
                float pulse=.42f+.07f*(.5f+.5f*Mathf.Sin((time-p.spawned)*Mathf.PI*4));transform.localScale=Vector3.one*(pulse/Mathf.Max(.01f,sprite.sprite.bounds.size.x));return;
            }
            if(p.sourceDefinition!=null&&!p.sourceDefinition.IsEnemy)
            {
                line.enabled=false;sprite.enabled=true;
                sprite.sprite=AlliedVfxArt73.Frame(AlliedVfxArt73.ProjectileKey(p.sourceDefinition.kind),Mathf.Max(0,time-p.spawned));sprite.color=Color.white;
                var forward=p.destination-p.position;if(forward.sqrMagnitude<.00001f)forward=p.position-lastPoint;
                if(forward.sqrMagnitude>.00001f)transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(forward.y,forward.x)*Mathf.Rad2Deg);
                transform.position=p.position;float width=AlliedProjectileWidth(p.sourceDefinition.kind);
                transform.localScale=Vector3.one*(width/Mathf.Max(.01f,sprite.sprite!=null?sprite.sprite.bounds.size.x:1));lastPoint=p.position;return;
            }
            line.enabled=false;sprite.enabled=true;
            sprite.color=p.sourceDefinition!=null&&p.sourceDefinition.kind==UnitKind.SiegeBeast?new Color(.55f,.65f,.36f):p.kind==DamageKind.Piercing?new Color(.95f,.12f,.1f):new Color(.85f,.76f,.5f);transform.position=p.position;transform.localScale=new Vector3(.10f,.10f,1);
        }
        public static float AlliedProjectileWidth(UnitKind kind)
        {switch(kind){case UnitKind.Rifle:return .44f;case UnitKind.ArmorBreaker:return .85f;case UnitKind.Grenadier:return .84f;case UnitKind.Engineer:return .21f;default:return .42f;}}
        public static Color ProjectileColor(UnitKind kind)
        {
            switch(kind){case UnitKind.Rifle:return new Color(.1f,.55f,1);case UnitKind.ArmorBreaker:return new Color(.68f,.25f,1);case UnitKind.Grenadier:return new Color(1,.46f,.05f);case UnitKind.Medic:return new Color(.2f,1,.35f);case UnitKind.Engineer:return new Color(1,.85f,.1f);case UnitKind.Shield:return new Color(1,.15f,.1f);default:return new Color(.9f,.85f,.7f);}
        }
        public void Geometry(SkillGeometry geometry,Color color)
        {sprite.enabled=false;line.enabled=true;transform.position=Vector3.zero;transform.rotation=Quaternion.identity;transform.localScale=Vector3.one;line.startColor=line.endColor=color;int count=geometry.Outline(points);line.positionCount=count;for(int i=0;i<count;i++)line.SetPosition(i,points[i]);}
        public void Hazard(HazardRuntime h,float time,Color color)
        {
            if(h.kind!=HazardKind.Spore){Geometry(h.geometry,color);if(time<h.trigger&&h.kind!=HazardKind.Entrance){if(warningFill==null)warningFill=gameObject.AddComponent<HazardFill85>();warningFill.Present(h.geometry,Mathf.InverseLerp(h.start,h.trigger,time));}else if(warningFill!=null)warningFill.Clear();return;}
            RestoreSprite();line.enabled=false;sprite.enabled=true;
            bool warning=time<h.trigger;int frame=warning?Mathf.FloorToInt(time*4)%2:h.fading?4:Mathf.FloorToInt((time-h.trigger)*5)%4;
            sprite.sprite=Enemy66Art.Effect((warning?"Warning":"Fog")+frame);sprite.sortingOrder=100;
            float fade=h.fading?1-Mathf.Clamp01((time-h.fadeStarted)/.5f):Mathf.Clamp01((h.end-time)/.5f);
            sprite.color=new Color(1,1,1,warning?1:.55f*fade);transform.position=h.geometry.origin;
            var size=sprite.sprite.bounds.size;transform.localScale=new Vector3(2*h.geometry.radius/size.x,2*h.geometry.width/size.y,1);
        }
        public void OnSpawned(){if(purpleTrail!=null)purpleTrail.Clear();if(warningFill!=null)warningFill.Clear();lastPoint=Vector2.zero;transform.rotation=Quaternion.identity;line.enabled=sprite.enabled=false;}
        public void OnReleased(){if(purpleTrail!=null)purpleTrail.Clear();if(warningFill!=null)warningFill.Clear();line.enabled=sprite.enabled=false;}
    }
}
