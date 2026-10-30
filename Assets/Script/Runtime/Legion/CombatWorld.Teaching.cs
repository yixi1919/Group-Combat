using UnityEngine;
namespace Legion
{
    public sealed partial class CombatWorld
    {
        float lastTeachingShot=-100,lastTeachingWarning=-100;
        public int TeachingShotCount {get{int n=0;foreach(var p in Projectiles)if(p.active&&p.linear&&p.sourceDefinition!=null&&p.sourceDefinition.kind==UnitKind.Lantern)n++;return n;}}
        public int SporeZoneCount {get{int n=0;foreach(var h in Hazards)if(h.active&&h.kind==HazardKind.Spore&&!h.fading)n++;return n;}}
        bool TeachingActor(UnitRuntime u,float dt)
        {
            bool lantern=u.definition.kind==UnitKind.Lantern;if(!lantern&&u.definition.kind!=UnitKind.SporeMushroom)return false;
            var d=(EnemyDefinitionSO)u.definition;var target=Acquire(u,false);if(target==null)return true;
            u.targetSlot=target.slot;u.targetGeneration=target.generation;float distance=Vector2.Distance(u.position,target.position);u.direction=(target.position-u.position).normalized;
            if(distance>u.range){u.position=SafePosition(Vector2.MoveTowards(u.position,target.position,u.speed*dt));return true;}
            if(lantern)
            {
                if(distance<4){u.teachingCasting=false;return true;}
                if(u.teachingCasting)
                {
                    if(GameTime<u.teachingEnds)return true;
                    u.teachingCasting=false;if(GameTime-lastTeachingShot<2||TeachingShotCount>=2)return true;
                    foreach(var p in Projectiles)if(!p.active)
                    {
                        p.active=true;p.linear=true;p.id=++nextProjectileId;p.sourceSlot=u.slot;p.sourceGeneration=u.generation;p.sourceDefinition=d;p.position=u.position;p.destination=u.position+(u.teachingAim-u.position).normalized*d.teachingProjectileSpeed*d.teachingProjectileLife;p.speed=d.teachingProjectileSpeed;p.attack=d.attack*EnemyStrength;p.spawned=GameTime;p.expires=GameTime+d.teachingProjectileLife;p.radius=0;p.aoeLimit=1;p.kind=DamageKind.None;
                        lastTeachingShot=GameTime;TraceEvent("teaching_shot",u.entityId.ToString());return true;
                    }
                    ProjectilePressure++;return true; // Never turn pool pressure into an unavoidable direct hit.
                }
                bool own=false;foreach(var p in Projectiles)if(p.active&&p.linear&&p.sourceSlot==u.slot&&p.sourceGeneration==u.generation){own=true;break;}
                if(GameTime>=u.nextSkill&&!own&&TeachingShotCount<2&&GameTime-lastTeachingShot>=2&&GameTime-lastTeachingWarning>=2)
                {u.teachingCasting=true;u.teachingAim=target.position;u.teachingEnds=GameTime+d.teachingWarning;u.nextSkill=GameTime+u.interval;lastTeachingWarning=GameTime;TraceEvent("warning",d.id+";straight shot");}
            }
            else if(GameTime>=u.nextSkill&&GameTime-lastTeachingWarning>=2)
            {
                int cap=SpawnSchedule.At(GameTime).mushroomLimit;if(cap<=0)cap=Stage.index<4?1:2;
                bool own=false;foreach(var h in Hazards)if(h.active&&h.kind==HazardKind.Spore&&h.sourceSlot==u.slot&&h.sourceGeneration==u.generation){own=true;break;}
                if(!own&&SporeZoneCount<cap)
                {
                    var shape=new SkillGeometry{shape=SkillShape.Ellipse,origin=target.position,radius=d.teachingRadiusX,width=d.teachingRadiusY};
                    var h=NewHazard(u,HazardKind.Spore,shape,d.teachingWarning,d.teachingDuration);
                    if(h!=null){h.fraction=d.attack*EnemyStrength;u.nextSkill=GameTime+u.interval;lastTeachingWarning=GameTime;}
                }
            }
            return true;
        }
        void PercentDamage(UnitRuntime target,UnitRuntime source,float fraction,bool ranged)
        {
            if(!target.Alive)return;QueueDamage(target,source,target.maxHp*fraction,DamageKind.None,ranged,true);damageQueue[damageCount-1].percentMax=true;
        }
        void LinearProjectile(ProjectileRuntime p,float dt)
        {
            var source=Entities[p.sourceSlot];if(!source.Alive||source.generation!=p.sourceGeneration){p.active=false;return;}
            var a=p.position;var b=Vector2.MoveTowards(a,p.destination,p.speed*dt);var delta=b-a;float length=delta.sqrMagnitude,best=2;UnitRuntime hit=null;
            foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)
            {
                float t=length>0?Mathf.Clamp01(Vector2.Dot(u.position-a,delta)/length):0;
                if(t<best&&(u.position-(a+delta*t)).sqrMagnitude<=Mathf.Pow(.18f+u.FootRadius,2)){best=t;hit=u;}
            }
            p.position=b;if(hit!=null){if(source.IsBoss)QueueDamage(hit,source,p.attack,p.kind,true);else PercentDamage(hit,source,p.attack,true);p.active=false;}else if(GameTime>=p.expires||Vector2.Distance(b,p.destination)<.01f)p.active=false;
        }
        void SporeTick(HazardRuntime h)
        {
            var source=Entities[h.sourceSlot];bool alive=source.Alive&&source.generation==h.sourceGeneration;
            if(!alive&&!h.fading){if(GameTime<h.trigger){h.active=false;return;}h.fading=true;h.fadeStarted=GameTime;h.end=Mathf.Min(h.end,GameTime+.5f);}
            if(GameTime>=h.end){h.active=false;return;}if(GameTime<h.trigger||h.fading)return;h.executed=true;
            foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy&&h.geometry.Contains(u.position)&&GameTime-u.sporeLastHit>=.5f)
            {u.sporeLastHit=GameTime;PercentDamage(u,source,h.fraction*.5f,false);}
        }
        bool LarvaCanBite(UnitRuntime u,UnitRuntime target)
        {
            int before=0;foreach(var v in Entities)if(v!=u&&v.Alive&&v.definition.kind==UnitKind.SoftLarva&&v.entityId<u.entityId&&v.targetSlot==target.slot&&(v.position-target.position).sqrMagnitude<=v.range*v.range)before++;
            return before<4;
        }
    }
}
