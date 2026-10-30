using UnityEngine;
namespace Legion
{
    public sealed partial class CombatWorld
    {
        public const float BomberExplosionRadius=.9f;
        public const float BomberContactDistance=.6f;
        public const float ShieldExplosionRadius=.8f;
        public static float ExplosionFalloff(float distance,float radius)=>Mathf.Clamp01(1-distance/radius);
        private void Detonate(UnitRuntime source,float damage,float radius,bool friendlyFire)
        {
            Exploded?.Invoke(source.position,radius);ExplosionArtRequested?.Invoke(source.position,radius,source.definition.kind==UnitKind.Bomber?ExplosionKind.Poison:ExplosionKind.Shield);
            foreach(var target in Entities)if(target.Alive&&target!=source&&!target.isDecoy&&(friendlyFire||target.IsEnemy!=source.IsEnemy))
            {
                float distance=Vector2.Distance(target.position,source.position);if(distance>=radius)continue;
                QueueDamage(target,source,damage*ExplosionFalloff(distance,radius),DamageKind.Explosive,false,true);
            }
        }
        private void TriggerDeathExplosions()
        {
            // Every entity detonates at most once, including enemies killed by another explosion.
            for(int pass=0;pass<EntityCapacity;pass++)
            {
                bool queued=false;
                foreach(var u in Entities)if(u.active&&u.hp<=0&&!u.deathExplosionTriggered)
                {
                    u.deathExplosionTriggered=true;
                    if(u.definition.kind==UnitKind.Bomber){Detonate(u,u.attack*10,BomberExplosionRadius,true);queued=true;}
                    else if(!u.IsEnemy&&!u.isDecoy&&u.definition.kind==UnitKind.Shield&&Build.Stack("C31")>0){Detonate(u,Build.Value("C31",80)*Build.Stack("C31"),ShieldExplosionRadius,false);queued=true;}
                }
                if(!queued)break;ResolveDamage();
            }
        }
        private void KnockBack(UnitRuntime target,Vector2 origin,float force=5)
        {
            Vector2 direction=target.position-origin;if(direction.sqrMagnitude<.001f)direction=Vector2.up;
            target.knockVelocity=direction.normalized*force;target.knockedUntil=GameTime+.45f;target.windingUp=false;
        }
    }
}
