using UnityEngine;
namespace Legion
{
    public sealed partial class CombatWorld
    {
        public const float FormationSpacing=.25f,ProtectionFieldRadius=.8f;
        public Vector2 SquadCenter {get;private set;}
        public float SquadRadius {get;private set;}
        public float ShieldLeashRadius=>SquadRadius+.4f;
        private void UpdateSquadBounds()
        {
            Vector2 sum=Vector2.zero;int count=0;
            foreach(var ally in Entities)if(ally.Alive&&!ally.IsEnemy&&!ally.isDecoy){sum+=ally.position;count++;}
            SquadCenter=count>0?sum/count:Anchor;SquadRadius=FormationSpacing*Mathf.Sqrt(Mathf.Max(1,count));
        }
        private bool ShieldCanEngage(UnitRuntime u,UnitRuntime target)
        {return Vector2.Distance(u.position,target.position)<=u.range;}
        public bool HasProtectionField(UnitRuntime target)
        {
            if(Build.Stack("C33")==0||!target.Alive||target.IsEnemy||target.isDecoy)return false;
            foreach(var ally in Entities)if(ally!=target&&ally.Alive&&!ally.IsEnemy&&!ally.isDecoy&&ally.definition.kind==UnitKind.Shield&&(ally.position-target.position).sqrMagnitude<=ProtectionFieldRadius*ProtectionFieldRadius)return true;
            return false;
        }
        private void ActorTick(UnitRuntime u,float dt)
        {
            if(u.knockedUntil>GameTime){u.position=SafePosition(u.position+u.knockVelocity*dt);u.knockVelocity*=Mathf.Exp(-5*dt);return;}
            if(u.frozenUntil>GameTime)return;
            if(u.IsBoss&&u.recoveringUntil>GameTime)return;
            if(u.IsBoss)BossTick(u);
            if(u.isArmed)return;
            if(u.windingUp)
            {
                if(AnchorVelocity.sqrMagnitude>0.01f)u.windingUp=false;
                else if(GameTime>=u.windupEnds){u.windingUp=false;if(u.windupTargetSlot>=0&&u.windupTargetSlot<Entities.Length){var locked=Entities[u.windupTargetSlot];if(locked.Alive&&locked.generation==u.windupTargetGeneration)Shoot(u,locked,u.attack);}}
            }
            UnitRuntime target=u.targetSlot>=0?Entities[u.targetSlot]:null;
            bool healer=u.definition.kind==UnitKind.Medic||u.definition.kind==UnitKind.Engineer;
            if(target!=null&&(!target.Alive||target.generation!=u.targetGeneration||(!healer&&target.IsEnemy==u.IsEnemy)||Vector2.Distance(u.position,target.position)>u.range+5)&&!(u.definition.kind==UnitKind.Shield&&u.targetLockedUntil>GameTime&&target.Alive&&target.generation==u.targetGeneration))target=null;
            if(target!=null&&(u.definition.kind==UnitKind.Shield&&!ShieldCanEngage(u,target)||u.definition.kind==UnitKind.ArmorBreaker&&Vector2.Distance(u.position,target.position)>u.range))target=null;
            if(u.nextAcquire<=GameTime)
            {
                u.nextAcquire=GameTime+(u.definition.kind==UnitKind.Grenadier?0.25f:0.2f);
                if(healer||target==null||u.definition.kind==UnitKind.Grenadier||u.definition.kind==UnitKind.ArmorBreaker&&u.focusUntil>GameTime||RangedBaitActive(u))
                {
                    var acquired=Acquire(u,healer);if(acquired!=null&&u.definition.kind==UnitKind.Shield)u.targetLockedUntil=GameTime+1.25f;target=acquired;
                }
                if(target==null&&u.definition.kind==UnitKind.Engineer)target=Acquire(u,false);
                u.targetSlot=target==null?-1:target.slot;u.targetGeneration=target==null?0:target.generation;
            }
            Vector2 destination=u.IsEnemy?Anchor:u.position;
            float distance=target==null?999:Vector2.Distance(u.position,target.position);
            if(target!=null)u.direction=(target.position-u.position).normalized;
            if(u.definition.kind==UnitKind.Bomber&&distance<=1.2f)
            {
                var h=NewHazard(u,HazardKind.Bomber,Circle(u.position,1.8f),0.9f,0.1f);
                if(h!=null)u.isArmed=true;return;
            }
            if(target!=null&&distance<=u.range&&u.nextAttack<=GameTime&&!u.IsBoss)
            {
                if(healer&&!target.IsEnemy)Heal(u,target,u.healing*u.interval);
                else if(u.definition.kind==UnitKind.Rifle){if(AnchorVelocity.sqrMagnitude<0.01f){u.windingUp=true;u.windupEnds=GameTime+0.12f;u.windupTargetSlot=target.slot;u.windupTargetGeneration=target.generation;}}
                else if(u.range>2)Shoot(u,target,u.attack);
                else QueueDamage(target,u,u.attack,u.definition.damageType);
                u.nextAttack=GameTime+u.interval;
            }
            // A melee unit that can attack holds its ground, including against crowd separation.
            if(u.IsEnemy&&u.range<=2&&target!=null&&distance<=u.range){u.stuckTime=0;return;}
            if(u.IsEnemy)
            {
                if(target!=null)destination=target.position;
                if(u.definition.kind==UnitKind.Stinger&&target!=null)
                {
                    if(distance<2.5f&&GameTime>=u.nextRetreat){u.retreatUntil=GameTime+1;u.nextRetreat=GameTime+2;}
                    if(distance<5&&u.retreatUntil>GameTime)destination=u.position+(u.position-target.position).normalized*2;
                }
            }
            else
            {
                destination=FormationPosition(u);
                if(u.definition.kind!=UnitKind.Shield&&AnchorVelocity.sqrMagnitude<.01f&&target!=null&&distance<=u.range&&Vector2.Distance(u.position,Anchor)<=SquadRadius+.5f)destination=u.position;
            }
            float moveSpeed=CombatMath.Speed(u.definition.speed,u.speed/u.definition.speed+(!u.IsEnemy&&rallyUntil>GameTime?Build.Value("C25",.3f)*CommandPower("C25"):0));
            if(u.stationedUntil>GameTime)moveSpeed*=.3f;
            Vector2 velocity=Vector2.ClampMagnitude((destination-u.position)*4,moveSpeed);
            int n=grid.Query(u.position,u.FootRadius+.36f,neighbors);
            for(int i=0;i<n;i++){var other=Entities[neighbors[i]];if(other==u||!other.Alive)continue;var delta=u.previousPosition-other.previousPosition;float d=delta.magnitude,gap=u.FootRadius+other.FootRadius;if(d<gap)velocity+=(d<0.001f?(u.slot<other.slot?Vector2.left:Vector2.right):delta/d)*(gap-d)*8;}
            if(velocity.sqrMagnitude<0.0004f)velocity=Vector2.zero;
            if(u.slowUntil>GameTime)velocity*=0.7f;
            var next=SafePosition(u.position+Vector2.ClampMagnitude(velocity,moveSpeed)*dt);
            if((next-u.position).sqrMagnitude<0.000001f&&velocity.sqrMagnitude>0.2f)u.stuckTime+=dt;else u.stuckTime=0;
            if(u.stuckTime>1)next=SafePosition(next+new Vector2(-velocity.y,velocity.x).normalized*dt);
            if(u.stuckTime>3){next=SafePosition(u.IsEnemy?u.position+Heading:FormationPosition(u));u.stuckTime=0;TraceEvent("stuck_recovery",u.entityId.ToString());}
            if(!u.IsEnemy&&u.definition.kind==UnitKind.Shield&&AnchorVelocity.sqrMagnitude<.01f&&(u.position-SquadCenter).sqrMagnitude<=ShieldLeashRadius*ShieldLeashRadius)
                next=SquadCenter+Vector2.ClampMagnitude(next-SquadCenter,ShieldLeashRadius);
            u.position=next;
        }
        private Vector2 FormationPosition(UnitRuntime u)
        {
            // All kinds share the same compact, world-aligned spiral; close gaps after casualties.
            int rank=0;
            foreach(var ally in Entities)if(ally.Alive&&!ally.IsEnemy&&!ally.isDecoy&&ally.formationSeat<u.formationSeat)rank++;
            float angle=rank*2.399963f,radius=FormationSpacing*Mathf.Sqrt(rank+.5f);
            return SafePosition(Anchor+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius);
        }
        private bool RangedBaitActive(UnitRuntime u)=>Build.Stack("C34")>0&&u.IsEnemy&&!u.IsBoss&&u.definition.range>2;
        private static int ThreatPriority(UnitRuntime u)=>u.definition.kind==UnitKind.Bomber?5:u.definition.kind==UnitKind.Drone?4:u.definition.kind==UnitKind.Stinger?3:u.IsBoss?2:0;
        private UnitRuntime Acquire(UnitRuntime u,bool healer)
        {
            UnitRuntime best=null;float score=float.NegativeInfinity;
            int n=grid.Query(u.position,u.IsEnemy?32:healer?u.range:10,query);
            for(int i=0;i<n;i++)
            {
                var v=Entities[query[i]];if(!v.Alive||v==u&&!healer)continue;
                float d=Vector2.Distance(u.position,v.position),s;
                if(healer)
                {
                    if(v.IsEnemy||v.isDecoy||v.hp>=v.maxHp||v.Mechanical!=(u.definition.kind==UnitKind.Engineer)||d>u.range)continue;
                    s=(1-v.hp/v.maxHp)*1000-d;
                }
                else
                {
                    if(v.IsEnemy==u.IsEnemy)continue;
                    if(u.definition.kind==UnitKind.Shield&&!ShieldCanEngage(u,v))continue;
                    s=-d;
                    if(u.IsEnemy&&v.isDecoy&&!u.IsBoss)s+=10000;
                    if(u.IsBoss&&v.isDecoy)continue;
                    if(RangedBaitActive(u)&&v.definition.kind==UnitKind.Shield&&!v.isDecoy)s+=5000;
                    if(u.definition.kind==UnitKind.Rifle)s=-v.hp-d*0.01f;
                    if(u.definition.kind==UnitKind.ArmorBreaker)
                    {
                        if(d>u.range)continue;
                        if(u.focusUntil>GameTime)s=ThreatPriority(v)*10000-d;
                        else if(v.definition.heavy)s+=1000;
                    }
                    if(u.definition.kind==UnitKind.Grenadier){int dense=grid.Query(v.position,u.aoeRadius,auraQuery);int enemies=0;for(int j=0;j<dense;j++)if(Entities[auraQuery[j]].Alive&&Entities[auraQuery[j]].IsEnemy)enemies++;s+=Mathf.Min(enemies,u.aoeLimit)*100;}
                }
                if(s>score){score=s;best=v;}
            }
            return best;
        }
        private void Heal(UnitRuntime source,UnitRuntime target,float amount)
        {
            if(!target.Alive)return;
            if(Build.Stack("L03")>0&&target.hp/target.maxHp<0.35f)amount*=1+Build.Value("L03",.6f);
            float effective=Mathf.Min(amount,target.maxHp-target.hp);target.hp+=effective;
            if(source!=null){source.healingDone+=effective;healingTotals[(int)source.definition.kind]+=effective;}
            if(effective>0&&source!=null)Healed?.Invoke(source,target);
            if(effective>0&&GameTime-target.lastWarningHit<=3)Intervened=true;
        }
        private void Shoot(UnitRuntime source,UnitRuntime target,float attack,bool extra=false)
        {
            ProjectileRuntime p=null;foreach(var candidate in Projectiles)if(!candidate.active){p=candidate;break;}
            float heavy=source.definition.kind==UnitKind.ArmorBreaker?Build.Stack("C11")*Build.Value("C11",.15f):0;
            if(source.definition.kind==UnitKind.Rifle&&Build.Stack("C16")>0&&Count(UnitKind.Shield)>=2)
            {int n=grid.Query(source.position,3,auraQuery);for(int i=0;i<n;i++)if(Entities[auraQuery[i]].definition.kind==UnitKind.Shield&&Entities[auraQuery[i]].Alive){attack*=1+Build.Value("C16",.15f);break;}}
            if(p==null){ProjectilePressure++;Impact(source,target,target.position,attack,source.definition.damageType,source.definition.kind==UnitKind.Grenadier?source.aoeRadius:0,source.aoeLimit,heavy);}
            else
            {
                p.active=true;p.id=++nextProjectileId;p.sourceSlot=source.slot;p.sourceGeneration=source.generation;p.sourceDefinition=source.definition;p.targetSlot=target.slot;p.targetId=target.entityId;p.targetGeneration=target.generation;p.position=source.position;p.destination=target.position;p.speed=source.definition.kind==UnitKind.Grenadier?9:15;p.attack=attack;p.kind=source.definition.damageType;p.radius=source.definition.kind==UnitKind.Grenadier?source.aoeRadius:0;p.aoeLimit=source.aoeLimit;p.heavyBonus=heavy;p.expires=GameTime+3;
            }
            if(!extra&&!source.IsEnemy&&Build.Stack("L02")>0&&(source.definition.kind==UnitKind.Rifle||source.definition.kind==UnitKind.ArmorBreaker)&&dropRandom.Value()<Build.Value("L02",.2f,1))Shoot(source,target,source.attack*Build.Value("L02",.5f),true);
        }
        private void Impact(UnitRuntime source,UnitRuntime target,Vector2 point,float attack,DamageKind kind,float radius,int limit,float heavy)
        {
            if(radius<=0){if(target!=null)QueueDamage(target,source,attack,kind,true,false,heavy);return;}
            int n=grid.Query(point,radius,query),hit=0;
            for(int i=0;i<n&&hit<limit;i++){var u=Entities[query[i]];if(!u.Alive||u.IsEnemy==source.IsEnemy)continue;QueueDamage(u,source,attack,kind,true);hit++;}
        }
        private void ProjectileTick(float dt)
        {
            foreach(var p in Projectiles)if(p.active)
            {
                var target=Entities[p.targetSlot];bool valid=target.Alive&&target.entityId==p.targetId&&target.generation==p.targetGeneration;
                var source=Entities[p.sourceSlot];if(source.generation!=p.sourceGeneration)
                {if(p.sourceDefinition==null){p.active=false;continue;}projectileSourceSnapshot.definition=p.sourceDefinition;projectileSourceSnapshot.generation=p.sourceGeneration;source=projectileSourceSnapshot;}
                if(p.radius<=0){if(!valid){p.active=false;continue;}p.destination=target.position;}
                p.position=Vector2.MoveTowards(p.position,p.destination,p.speed*dt);
                if((p.position-p.destination).sqrMagnitude<0.01f){Impact(source,valid?target:null,p.destination,p.attack,p.kind,p.radius,p.aoeLimit,p.heavyBonus);p.active=false;}
                else if(GameTime>=p.expires)p.active=false;
            }
        }
        private void SpawnTick()
        {
            if(GameTime>=nextHorde){SpawnHorde();nextHorde+=60;}
            if(!midBossSpawned&&GameTime>=240){SpawnBoss("B01");midBossSpawned=true;}
            if(!finalBossSpawned&&GameTime>=540){SpawnBoss("B02");finalBossSpawned=true;}
            if(Stage.index==6&&nextSupply<2&&GameTime>=(nextSupply==0?180:420)){foreach(var u in Entities)if(u.Alive&&!u.IsEnemy)Heal(null,u,u.maxHp*0.2f);bonusCoins+=30;nextSupply++;TraceEvent("supply","heal20%;coins30");}
            if(GameTime<nextSpawn)return;nextSpawn=GameTime+5;
            int wave=Mathf.Clamp((int)(GameTime/30),0,19);var definition=Config.Data.waves[wave];
            if(EnemyCount>=160){if(capSince<0)capSince=GameTime;}else capSince=-1;
            if(capSince<0||GameTime-capSince<10)Budget+=definition.budget*Stage.multiplier*Stage.budgetScale*(IsChallenge?1.2f:1)/6f*((wave==8||wave==9||wave>=18)&&!(midBossDead&&wave<18)?0.35f:1);
            for(int birth=0;birth<(GameTime<300?26:16)&&EnemyCount<160;birth++)
            {
                float sum=0;for(int k=0;k<5;k++){var d=(EnemyDefinitionSO)Config.Data.units[k+6];if(d.threat<=Budget)sum+=SpawnWeight(definition,k,wave);}
                if(sum<=0)break;
                float roll=spawnRandom.Value()*sum;int chosen=-1;
                for(int k=0;k<5;k++){var d=(EnemyDefinitionSO)Config.Data.units[k+6];if(d.threat>Budget)continue;roll-=SpawnWeight(definition,k,wave);if(roll<=0){chosen=k;break;}}
                if(chosen<0)chosen=0;
                Vector2 point;if(!SpawnPoint(out point)){nextSpawn=GameTime+1;break;}
                var enemy=(EnemyDefinitionSO)Config.Data.units[chosen+6];if(Spawn(enemy,point)!=null)Budget-=enemy.threat;
            }
            TraceEvent("spawn_budget","wave="+(wave+1)+";remaining="+Budget+";active="+EnemyCount);
        }
        private void SpawnHorde()
        {
            int total=GameTime<300?12:18,born=0;float angle=spawnRandom.Value()*Mathf.PI*2;Vector2 center=Anchor+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*16;
            for(int i=0;i<total&&EnemyCount<160;i++)
            {
                Vector2 point=SafePosition(center+new Vector2((i%4-1.5f)*.7f,(i/4-1)*.7f));
                if((point-Anchor).sqrMagnitude<100)continue;var def=Config.Unit(i%5==0&&GameTime>120?"E02":"E01");if(Spawn(def,point)!=null)born++;
            }
            TraceEvent("horde","count="+born);
        }
        private float SpawnWeight(WaveDefinitionSO wave,int kind,int window)
        {float w=wave.ratios[kind];if(Stage.index==2&&kind==2)w*=2;if(Stage.index==3&&kind==3)w*=2;if(Stage.index==4&&kind==4&&window>=4)w=Mathf.Max(0.1f,w);return w;}
        private bool SpawnPoint(out Vector2 point)
        {
            for(int attempt=0;attempt<8;attempt++)
            {
                float a=Stage.index==5?(spawnRandom.Range(2)==0?0:Mathf.PI)+(spawnRandom.Value()-0.5f)*0.6f:spawnRandom.Value()*Mathf.PI*2;
                var delta=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(12+spawnRandom.Value()*4);point=Anchor+delta;
                if(Mathf.Abs(delta.x)<ViewHalfExtents.x+0.5f&&Mathf.Abs(delta.y)<ViewHalfExtents.y+0.5f)continue;
                if(delta.y<-ViewHalfExtents.y*0.6f&&Mathf.Abs(delta.x)<ViewHalfExtents.x)continue;
                if((SafePosition(point)-point).sqrMagnitude>0.01f)continue;
                bool blocked=false;foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&(u.position-point).sqrMagnitude<16){blocked=true;break;}
                if(!blocked)return true;
            }
            point=Vector2.zero;return false;
        }
        private void SpawnBoss(string id)
        {var boss=Spawn(Config.Unit(id),SafePosition(Anchor+Heading*10));if(boss!=null)NewHazard(boss,HazardKind.Entrance,Circle(boss.position,2),2,0.1f);TraceEvent("boss_enter",id);}
    }
}
