using UnityEngine;
namespace Legion
{
    public enum SkillShape { Circle, Sector, Rectangle, Ellipse }
    public struct SkillGeometry
    {
        public SkillShape shape;
        public Vector2 origin, direction;
        public float radius, angle, length, width;
        public bool Contains(Vector2 point)
        {
            var delta=point-origin;
            if(shape==SkillShape.Ellipse)return radius>0&&width>0&&delta.x*delta.x/(radius*radius)+delta.y*delta.y/(width*width)<=1.00001f;
            if(shape==SkillShape.Circle) return delta.sqrMagnitude<=radius*radius+0.00001f;
            var forward=direction.sqrMagnitude>0?direction.normalized:Vector2.down;

            if(shape==SkillShape.Sector) return delta.sqrMagnitude<=radius*radius+0.00001f && (delta.sqrMagnitude<0.00001f || Vector2.Dot(delta.normalized,forward)>=Mathf.Cos(angle*0.5f*Mathf.Deg2Rad)-0.00001f);
            float along=Vector2.Dot(delta,forward),across=Vector2.Dot(delta,new Vector2(-forward.y,forward.x));
            return along>=0 && along<=length && Mathf.Abs(across)<=width*0.5f;
        }
        public int Outline(Vector3[] points, float progress=1f)
        {
            if(shape==SkillShape.Ellipse){for(int i=0;i<=48;i++){float a=i*Mathf.PI/24;points[i]=origin+new Vector2(Mathf.Cos(a)*radius,Mathf.Sin(a)*width);}return 49;}
            var forward=direction.sqrMagnitude>0?direction.normalized:Vector2.down;
            if(shape==SkillShape.Rectangle)
            {
                var side=new Vector2(-forward.y,forward.x)*width*0.5f;
                points[0]=origin-side;points[1]=origin+side;points[2]=origin+side+forward*length;points[3]=origin-side+forward*length;points[4]=points[0]; return 5;
            }
            int segments=shape==SkillShape.Circle?48:24,index=0;
            float arc=shape==SkillShape.Circle?360:angle;
            float rotation=Mathf.Atan2(forward.y,forward.x)*Mathf.Rad2Deg;
            if(shape==SkillShape.Sector)points[index++]=origin;
            for(int i=0;i<=segments;i++)
            { float a=(rotation-arc*0.5f+arc*i/segments)*Mathf.Deg2Rad;points[index++]=origin+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius*progress; }
            if(shape==SkillShape.Sector)points[index++]=origin;
            return index;
        }
    }
    public enum HazardKind { Entrance, Acid, Poison, Charge, Artillery, Bomber, Spore }
    public sealed class HazardRuntime
    {
        public bool active, executed;
        public int id, sourceSlot, sourceGeneration, groupId;
        public HazardKind kind;
        public SkillGeometry geometry;
        public float start, trigger, end;
        public float fraction,fadeStarted;
        public bool fading;
        public readonly bool[] hits;
        public HazardRuntime(int entityCapacity) { hits=new bool[entityCapacity]; }
    }
    public sealed class ProjectileRuntime
    {
        public bool active;
        public int id, sourceSlot, sourceGeneration, targetSlot, targetId, targetGeneration, aoeLimit;
        public Vector2 position, destination;
        public float speed, attack, heavyBonus, radius, expires;
        public DamageKind kind;
        public UnitDefinitionSO sourceDefinition;
        public bool linear;
        public float spawned;
    }
}
