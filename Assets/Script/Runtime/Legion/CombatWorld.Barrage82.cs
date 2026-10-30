using UnityEngine;
namespace Legion
{
    public sealed partial class CombatWorld
    {
        public const int BossBarrageShots=10;
        void BossBarrageTick(UnitRuntime u)
        {
            if(u.barrageShotsRemaining==0&&GameTime>=u.nextBarrage)
            {
                var aim=Anchor-u.position;if(aim.sqrMagnitude<.001f)aim=Vector2.right;
                u.barrageAngle=Mathf.Atan2(aim.y,aim.x);u.barrageShotsRemaining=BossBarrageShots;u.barrageNextShot=GameTime;u.nextBarrage=GameTime+8;
            }
            while(u.barrageShotsRemaining>0&&GameTime+.0001f>=u.barrageNextShot)
            {
                ProjectileRuntime p=null;foreach(var candidate in Projectiles)if(!candidate.active){p=candidate;break;}
                if(p==null){ProjectilePressure++;return;}
                var direction=new Vector2(Mathf.Cos(u.barrageAngle),Mathf.Sin(u.barrageAngle));u.direction=direction;
                p.active=p.linear=true;p.id=++nextProjectileId;p.sourceSlot=u.slot;p.sourceGeneration=u.generation;p.sourceDefinition=u.definition;
                p.position=u.position+direction*u.FootRadius;p.destination=p.position+direction*30;p.speed=4.5f;p.attack=u.attack*.6f;p.kind=DamageKind.Kinetic;p.spawned=GameTime;p.expires=GameTime+6;p.radius=0;p.aoeLimit=1;
                u.barrageShotsRemaining--;u.barrageAngle+=Mathf.PI*2/BossBarrageShots;u.barrageNextShot+=.12f;
            }
        }
    }
}
