using UnityEngine;
namespace Legion
{
    public sealed class LegionEffectView:MonoBehaviour,IPoolable
    {
        public SpriteRenderer sprite;public LineRenderer line;
        private readonly Vector3[] points=new Vector3[64];
        public void Projectile(ProjectileRuntime p)
        {line.enabled=false;sprite.enabled=true;sprite.color=p.kind==DamageKind.Piercing?new Color(0.75f,0.66f,0.43f):new Color(0.65f,0.77f,0.72f);transform.position=p.position;transform.localScale=new Vector3(0.10f,0.10f,1);}
        public void Geometry(SkillGeometry geometry,Color color)
        {sprite.enabled=false;line.enabled=true;transform.position=Vector3.zero;transform.localScale=Vector3.one;line.startColor=line.endColor=color;int count=geometry.Outline(points);line.positionCount=count;for(int i=0;i<count;i++)line.SetPosition(i,points[i]);}
        public void OnSpawned(){line.enabled=sprite.enabled=false;}
        public void OnReleased(){line.enabled=sprite.enabled=false;}
    }
}
