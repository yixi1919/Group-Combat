using System;
using UnityEngine;
namespace Legion
{
    public sealed partial class CombatWorld
    {
        private static SkillGeometry Circle(Vector2 point,float radius)=>new SkillGeometry{shape=SkillShape.Circle,origin=point,radius=radius};
        private HazardRuntime NewHazard(UnitRuntime source,HazardKind kind,SkillGeometry geometry,float warning,float duration,int group=0)
        {
            foreach(var h in Hazards)if(!h.active)
            {
                h.active=true;h.executed=false;h.fading=false;h.fadeStarted=h.fraction=0;h.id=++nextHazardId;h.sourceSlot=source.slot;h.sourceGeneration=source.generation;h.kind=kind;h.geometry=geometry;h.start=GameTime;h.trigger=GameTime+warning*(source.IsBoss&&Stage.index<2?2:1);h.end=h.trigger+duration;h.groupId=group==0?h.id:group;Array.Clear(h.hits,0,h.hits.Length);
                TraceEvent("warning",source.definition.id+";"+kind+";x="+geometry.origin.x+";y="+geometry.origin.y);return h;
            }
            TraceEvent("capacity","hazard capacity; skill deferred");return null;
        }
        private void BossTick(UnitRuntime u)
        {
            var d=(BossDefinitionSO)u.definition;
            int contacts=grid.Query(u.position,1.2f,auraQuery);
            for(int i=0;i<contacts;i++)
            {
                var target=Entities[auraQuery[i]];if(!target.Alive||target.IsEnemy||target.isDecoy)continue;
                if(u.definition.kind==UnitKind.Hive){if(target.hiveContactUntil>GameTime)continue;target.hiveContactUntil=GameTime+1;}
                else{if(target.warlordContactUntil>GameTime)continue;target.warlordContactUntil=GameTime+1;}
                QueueDamage(target,u,u.attack,DamageKind.Kinetic);
            }
            if(u.definition.kind==UnitKind.Hive)
            {
                if(GameTime>=u.nextSkill)
                {
                    var shape=new SkillGeometry{shape=SkillShape.Sector,origin=u.position,direction=(Anchor-u.position).normalized,radius=d.acidRange,angle=d.acidAngle};
                    if(NewHazard(u,HazardKind.Acid,shape,1.2f,0.1f)!=null)u.nextSkill=GameTime+8;
                }
                if(u.hp<u.maxHp*0.5f&&GameTime>=u.nextSecondary)
                {for(int i=0;i<2;i++)NewHazard(u,HazardKind.Poison,Circle(SafePosition(Anchor+new Vector2(i==0?-1.2f:1.2f,0)),1.5f),1.5f,5);u.nextSecondary=GameTime+12;}
            }
            else if(GameTime>=u.recoveringUntil)
            {
                if(GameTime>=u.nextSkill)
                {
                    var shape=new SkillGeometry{shape=SkillShape.Rectangle,origin=u.position,direction=(Anchor-u.position).normalized,length=d.chargeLength,width=d.chargeWidth};
                    var h=NewHazard(u,HazardKind.Charge,shape,1.5f,0.6f);
                    if(h!=null){u.nextSkill=GameTime+10;u.recoveringUntil=h.end+1.5f;}
                }
                else if(GameTime>=u.nextSecondary)
                {
                    int group=nextHazardId+1;
                    for(int i=0;i<3;i++)NewHazard(u,HazardKind.Artillery,Circle(SafePosition(Anchor+new Vector2((i-1)*1.8f,i==1?1.6f:-0.6f)),1.6f),1.4f,0.1f,group);
                    u.nextSecondary=GameTime+12;u.recoveringUntil=GameTime+(Stage.index<2?4.4f:3);
                }
            }
            bool hive=u.definition.kind==UnitKind.Hive;
            if(GameTime>=u.nextSummon&&(hive||u.hp<u.maxHp*0.5f))
            {
                int existing=0;foreach(var child in Entities)if(child.Alive&&child.summonerId==u.entityId)existing++;
                for(int i=0;i<(hive?4:2)&&existing<(hive?12:160);i++,existing++)
                {var summoned=PickScheduledEnemy();if(summoned!=null)SpawnScheduled(summoned,u.position+new Vector2(i-1.5f,-1.5f),true,u.entityId);}
                u.nextSummon=GameTime+(hive?20:18);
            }
        }
        private void HazardTick(float dt)
        {
            foreach(var h in Hazards)if(h.active)
            {
                if(h.kind==HazardKind.Spore){SporeTick(h);continue;}
                var source=Entities[h.sourceSlot];
                if(!source.Alive||source.generation!=h.sourceGeneration){h.active=false;continue;}
                if(source.frozenUntil>GameTime&&h.kind==HazardKind.Bomber){h.trigger+=dt;h.end+=dt;continue;}
                if(GameTime<h.trigger)continue;
                if(h.kind==HazardKind.Entrance){h.active=false;continue;}
                if(h.kind==HazardKind.Bomber){source.deathExplosionTriggered=true;Detonate(source,source.attack*10,BomberExplosionRadius,true);source.summoned=true;source.hp=0;h.active=false;h.executed=true;continue;}
                if(h.kind==HazardKind.Artillery&&!h.executed){Exploded?.Invoke(h.geometry.origin,h.geometry.radius);ExplosionArtRequested?.Invoke(h.geometry.origin,h.geometry.radius,ExplosionKind.Grenade);}
                if(h.kind==HazardKind.Charge)source.position=SafePosition(h.geometry.origin+h.geometry.direction.normalized*h.geometry.length*Mathf.Clamp01((GameTime-h.trigger)/0.6f));
                foreach(var target in Entities)if(target.Alive&&!target.IsEnemy&&!target.isDecoy&&h.geometry.Contains(target.position))
                {
                    if(h.kind==HazardKind.Poison)
                    {if(GameTime-target.poisonLastHit<1)continue;target.poisonLastHit=GameTime;QueueDamage(target,source,4*Mathf.Sqrt(Stage.multiplier)*EnemyDamageScale*EnemyStrength,DamageKind.Explosive,false,true);}
                    else
                    {
                        if(h.hits[target.slot])continue;
                        h.hits[target.slot]=true;
                        if(h.kind==HazardKind.Artillery&&target.lastAreaGroup==h.groupId)continue;
                        if(h.kind==HazardKind.Artillery)target.lastAreaGroup=h.groupId;
                        float amount=h.kind==HazardKind.Bomber?source.attack:h.kind==HazardKind.Charge?22:18;
                        if(h.kind!=HazardKind.Bomber)amount*=Mathf.Sqrt(Stage.multiplier)*EnemyDamageScale*EnemyStrength;
                        QueueDamage(target,source,amount,h.kind==HazardKind.Charge?DamageKind.Piercing:DamageKind.Explosive,h.kind==HazardKind.Artillery,true);
                        if(h.kind==HazardKind.Charge||h.kind==HazardKind.Artillery||h.kind==HazardKind.Acid)KnockBack(target,h.kind==HazardKind.Charge?source.position:h.geometry.origin);
                    }
                }
                if(h.kind==HazardKind.Bomber){source.summoned=true;source.hp=0;h.active=false;}
                if(GameTime>=h.end)h.active=false;
                h.executed=true;
            }
        }
    }
}
