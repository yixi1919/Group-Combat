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
            if(u.furyStacks>0&&GameTime-u.lastMeleeAttack>2)u.furyStacks=0;
            if(u.knockedUntil>GameTime){u.position=SafePosition(u.position+u.knockVelocity*dt);u.knockVelocity*=Mathf.Exp(-5*dt);return;}
            if(u.frozenUntil>GameTime){if(u.teachingCasting)u.teachingEnds+=dt;return;}
            if(TeachingActor(u,dt))return;
            if(TryContactDetonation(u))return;
            if(u.IsBoss)BossBarrageTick(u);
            if(u.IsBoss&&u.recoveringUntil>GameTime)return;
            if(u.IsBoss)BossTick(u);
            if(u.isArmed)return;
            if(u.windingUp)
            {
                if(GameTime>=u.windupEnds){u.windingUp=false;if(u.windupTargetSlot>=0&&u.windupTargetSlot<Entities.Length){var locked=Entities[u.windupTargetSlot];if(locked.Alive&&locked.generation==u.windupTargetGeneration&&Vector2.Distance(u.position,locked.position)<=u.range){u.direction=(locked.position-u.position).normalized;Shoot(u,locked,u.attack);}}}
            }
            UnitRuntime target=u.targetSlot>=0?Entities[u.targetSlot]:null;
            bool healer=u.definition.kind==UnitKind.Medic||u.definition.kind==UnitKind.Engineer;
            if(target!=null&&(!target.Alive||target.generation!=u.targetGeneration||(!healer&&target.IsEnemy==u.IsEnemy)||Vector2.Distance(u.position,target.position)>u.range+5))target=null;
            if(target!=null&&(u.definition.kind==UnitKind.Shield&&!ShieldCanEngage(u,target)||u.definition.kind==UnitKind.ArmorBreaker&&Vector2.Distance(u.position,target.position)>u.range))target=null;
            if(u.nextAcquire<=GameTime||u.definition.kind==UnitKind.Medic&&u.nextAttack<=GameTime)
            {
                u.nextAcquire=GameTime+(u.definition.kind==UnitKind.Grenadier?0.25f:0.2f);
                if(healer||!u.IsEnemy||target==null||RangedBaitActive(u))
                {
                    target=Acquire(u,healer);
                }
                if(target==null&&u.definition.kind==UnitKind.Engineer)target=Acquire(u,false);
                u.targetSlot=target==null?-1:target.slot;u.targetGeneration=target==null?0:target.generation;
            }
            Vector2 destination=u.IsEnemy?Anchor:u.position;
            float distance=target==null?999:Vector2.Distance(u.position,target.position);
            float attackRange=u.definition.kind==UnitKind.Bomber?BomberContactDistance:u.range;
            if(target!=null&&(!u.IsBoss||u.barrageShotsRemaining==0))u.direction=(target.position-u.position).normalized;
            if(target!=null&&distance<=attackRange&&u.nextAttack<=GameTime&&!u.IsBoss)
            {
                if(healer&&!target.IsEnemy)Heal(u,target,u.healing*u.interval);
                else if(u.definition.kind==UnitKind.Rifle){u.windingUp=true;u.windupEnds=GameTime+0.12f;u.windupTargetSlot=target.slot;u.windupTargetGeneration=target.generation;}
                else if(u.definition.IsRanged)Shoot(u,target,u.attack);
                else
                {
                    float damage=u.attack;
                    if(u.definition.kind==UnitKind.Blade&&Build.Stack("C37")>0){if(GameTime-u.lastMeleeAttack>2)u.furyStacks=0;u.furyStacks=Mathf.Min(20,u.furyStacks+1);damage*=1+u.furyStacks*Build.Value("C37",.04f);u.lastMeleeAttack=GameTime;}
                    if(u.definition.kind!=UnitKind.SoftLarva||LarvaCanBite(u,target)){MeleeAttacked?.Invoke(u,target);QueueDamage(target,u,damage,u.definition.damageType);}
                }
                u.nextAttack=GameTime+u.interval;
            }
            // Contact latches an enemy in attack stance; only resume pursuit after 0.5s.
            if(u.IsEnemy&&!u.IsBoss&&!u.definition.IsRanged&&target!=null&&distance<=attackRange)u.meleeHoldUntil=GameTime+.5f;
            bool holdPosition=u.IsEnemy&&!u.IsBoss&&!u.definition.IsRanged&&GameTime<u.meleeHoldUntil;
            // Other enemy types keep their original planted attack stance.
            if(u.IsEnemy&&(u.range<=2||u.definition.kind==UnitKind.SiegeBeast)&&target!=null&&distance<=attackRange)holdPosition=true;
            if(holdPosition&&u.definition.kind!=UnitKind.SoftLarva){u.stuckTime=0;return;}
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
                if(u.definition.kind==UnitKind.Blade&&target!=null&&Vector2.Distance(target.position,SquadCenter)<=SquadRadius+1.2f){if(distance>u.range)destination=target.position;else if(AnchorVelocity.sqrMagnitude<.01f)destination=u.position;}
                if(u.definition.kind!=UnitKind.Shield&&AnchorVelocity.sqrMagnitude<.01f&&target!=null&&distance<=u.range&&Vector2.Distance(u.position,Anchor)<=SquadRadius+.5f)destination=u.position;
            }
            // Larvae stop pursuit in attack stance, but still separate overlapping bodies.
            if(holdPosition){destination=u.position;u.stuckTime=0;}
            float moveSpeed=u.speed*(!u.IsEnemy&&IsRallying?2:1);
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
            TryContactDetonation(u);
        }
        private bool TryContactDetonation(UnitRuntime u)
        {
            if(!u.Alive||u.definition.kind!=UnitKind.Bomber||u.isArmed||u.deathExplosionTriggered)return false;
            foreach(var ally in Entities)if(ally.Alive&&!ally.IsEnemy&&(ally.position-u.position).sqrMagnitude<=BomberContactDistance*BomberContactDistance)
            {u.deathExplosionTriggered=true;Detonate(u,u.attack*10,BomberExplosionRadius,true);u.summoned=true;u.hp=0;return true;}
            return false;
        }
        private Vector2 FormationPosition(UnitRuntime u)
        {
            // All kinds share the same compact, world-aligned spiral; close gaps after casualties.
            int rank=0;
            foreach(var ally in Entities)if(ally.Alive&&!ally.IsEnemy&&!ally.isDecoy&&ally.formationSeat<u.formationSeat)rank++;
            float angle=rank*2.399963f,radius=FormationSpacing*Mathf.Sqrt(rank+.5f);
            return SafePosition(Anchor+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius);
        }
        private bool RangedBaitActive(UnitRuntime u)=>Build.Stack("C34")>0&&u.IsEnemy&&!u.IsBoss&&u.definition.IsRanged;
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
                    if(u.definition.kind==UnitKind.Medic)
                    {
                        float fraction=v.hp/v.maxHp,bestFraction=best==null?float.PositiveInfinity:best.hp/best.maxHp;
                        if(fraction<bestFraction||fraction==bestFraction&&d<Vector2.Distance(u.position,best.position))best=v;
                        continue;
                    }
                    s=(1-v.hp/v.maxHp)*1000-d;
                }
                else
                {
                    if(v.IsEnemy==u.IsEnemy)continue;
                    if(u.definition.kind==UnitKind.Shield&&!ShieldCanEngage(u,v))continue;
                    if(u.definition.kind==UnitKind.Blade&&Vector2.Distance(v.position,SquadCenter)>SquadRadius+1.2f)continue;
                    s=-d;
                    if(u.IsEnemy&&v.isDecoy&&!u.IsBoss)s+=10000;
                    if(u.IsBoss&&v.isDecoy)continue;
                    if(RangedBaitActive(u)&&v.definition.kind==UnitKind.Shield&&!v.isDecoy)s+=5000;
                    if(u.definition.kind==UnitKind.ArmorBreaker)
                    {
                        if(d>u.range)continue;
                        s=ThreatPriority(v)*10000+(v.definition.heavy?1000:0)-d;
                    }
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
            if(source!=null){source.healingDone+=effective;healingTotals[source.definition.RosterIndex]+=effective;}
            if(effective>0&&source!=null)Healed?.Invoke(source,target);
            if(effective>0&&GameTime-target.lastWarningHit<=3)Intervened=true;
        }
        private void Shoot(UnitRuntime source,UnitRuntime target,float attack,bool extra=false)
        {
            WeaponFired?.Invoke(source,target);
            if(source.definition.kind==UnitKind.ArmorBreaker)SniperFired?.Invoke(source,target);
            ProjectileRuntime p=null;foreach(var candidate in Projectiles)if(!candidate.active){p=candidate;break;}
            float heavy=source.definition.kind==UnitKind.ArmorBreaker?Build.Stack("C11")*Build.Value("C11",.15f):0;
            if(source.definition.kind==UnitKind.Rifle&&Build.Stack("C16")>0&&Count(UnitKind.Shield)>=4)
            {int n=grid.Query(source.position,3,auraQuery);for(int i=0;i<n;i++)if(Entities[auraQuery[i]].definition.kind==UnitKind.Shield&&Entities[auraQuery[i]].Alive){attack*=1+Build.Value("C16",.15f);break;}}
            if(p==null){ProjectilePressure++;Impact(source,target,target.position,attack,source.definition.damageType,source.definition.kind==UnitKind.Grenadier?source.aoeRadius:0,source.aoeLimit,heavy);}
            else
            {
                p.active=true;p.linear=false;p.spawned=GameTime;p.id=++nextProjectileId;p.sourceSlot=source.slot;p.sourceGeneration=source.generation;p.sourceDefinition=source.definition;p.targetSlot=target.slot;p.targetId=target.entityId;p.targetGeneration=target.generation;p.position=FireOrigin(source);p.destination=target.position;p.speed=source.definition.kind==UnitKind.Grenadier?9:source.definition.kind==UnitKind.ArmorBreaker?1000:15;p.attack=attack;p.kind=source.definition.damageType;p.radius=source.definition.kind==UnitKind.Grenadier?source.aoeRadius:0;p.aoeLimit=source.aoeLimit;p.heavyBonus=heavy;p.expires=GameTime+3;
            }
            if(!extra&&!source.IsEnemy&&Build.Stack("L02")>0&&(source.definition.kind==UnitKind.Rifle||source.definition.kind==UnitKind.ArmorBreaker)&&dropRandom.Value()<Build.Value("L02",.2f,1))Shoot(source,target,source.attack*Build.Value("L02",.5f),true);
        }
        private void Impact(UnitRuntime source,UnitRuntime target,Vector2 point,float attack,DamageKind kind,float radius,int limit,float heavy)
        {
            if(radius<=0){if(target!=null){QueueDamage(target,source,attack,kind,true,false,heavy);ProjectileImpacted?.Invoke(source,point);}return;}
            Exploded?.Invoke(point,radius);ExplosionArtRequested?.Invoke(point,radius,ExplosionKind.Grenade);
            int n=grid.Query(point,radius,query),hit=0;
            // Grenades are true area damage. Legacy five-target caps made dense larva packs survive inside the blast.
            bool fullArea=source!=null&&source.definition.kind==UnitKind.Grenadier;
            for(int i=0;i<n&&(fullArea||hit<limit);i++){var u=Entities[query[i]];if(!u.Alive||u.IsEnemy==source.IsEnemy)continue;QueueDamage(u,source,attack,kind,true);hit++;}
        }
        private void ProjectileTick(float dt)
        {
            foreach(var p in Projectiles)if(p.active)
            {
                if(p.linear){LinearProjectile(p,dt);continue;}
                var target=Entities[p.targetSlot];bool valid=target.Alive&&target.entityId==p.targetId&&target.generation==p.targetGeneration;
                var source=Entities[p.sourceSlot];if(source.generation!=p.sourceGeneration)
                {if(p.sourceDefinition==null){p.active=false;continue;}projectileSourceSnapshot.definition=p.sourceDefinition;projectileSourceSnapshot.generation=p.sourceGeneration;source=projectileSourceSnapshot;}
                if(p.radius<=0){if(!valid){p.active=false;continue;}p.destination=target.position;}
                p.position=Vector2.MoveTowards(p.position,p.destination,p.speed*dt);
                float hitRadius=p.sourceDefinition!=null&&p.sourceDefinition.kind==UnitKind.Rifle?.05f:.1f;
                if((p.position-p.destination).sqrMagnitude<hitRadius*hitRadius){Impact(source,valid?target:null,p.destination,p.attack,p.kind,p.radius,p.aoeLimit,p.heavyBonus);p.active=false;}
                else if(GameTime>=p.expires)p.active=false;
            }
        }
        private void SpawnTick()
        {
            if(SpawningFinished){if(Stage.index>=2&&!finalBossSpawned){SpawnBoss("B02");foreach(var enemy in Entities)if(enemy.Alive&&enemy.IsBoss)finalBossSpawned=true; }return;}
            if(GameTime>=nextHorde){SpawnHorde();nextHorde+=GameTime>=420?30:60;}
            int eliteCount=Stage.index<2?2:3;float eliteTime=Stage.index<2?(nextElite+1)*180:(nextElite+1)*150;
            if(nextElite<eliteCount&&GameTime>=eliteTime&&SpawnElite())nextElite++;
            if(!legendaryMilestoneGranted&&GameTime>=300){legendaryMilestoneGranted=true;pendingLegendary=true;TraceEvent("milestone","legendary");}
            
            if(Stage.index==6&&nextSupply<2&&GameTime>=(nextSupply==0?180:420)){foreach(var u in Entities)if(u.Alive&&!u.IsEnemy)Heal(null,u,u.maxHp*0.2f);bonusCoins+=30;nextSupply++;TraceEvent("supply","heal20%;coins30");}
            if(GameTime<nextSpawn)return;nextSpawn=GameTime+(GameTime>=420?2.5f:5f);
            int wave=Mathf.Clamp((int)(GameTime/30),0,19);var definition=SpawnSchedule.At(GameTime);
            if(EnemyCount>=160){if(capSince<0)capSince=GameTime;}else capSince=-1;
            float countMultiplier=EnemyDensityMultiplier;
            if(capSince<0||GameTime-capSince<10)Budget+=definition.budget*Stage.multiplier*Stage.budgetScale*(IsChallenge?1.2f:1)/6f*(wave>=18?0.35f:1)*countMultiplier;
            int birthLimit=Mathf.Max(1,Mathf.RoundToInt((GameTime<300?26:16)*countMultiplier));
            for(int birth=0;birth<birthLimit&&EnemyCount<160;birth++)
            {
                float sum=0;for(int k=0;k<definition.ratios.Length;k++){var d=WaveEnemy(definition,k);if(d.threat<=Budget)sum+=SpawnWeight(definition,k,wave);}
                if(sum<=0)break;
                float roll=spawnRandom.Value()*sum;int chosen=-1;
                for(int k=0;k<definition.ratios.Length;k++){var d=WaveEnemy(definition,k);if(d.threat>Budget||SpawnWeight(definition,k,wave)<=0)continue;roll-=SpawnWeight(definition,k,wave);if(roll<=0){chosen=k;break;}}
                if(chosen<0)break;
                Vector2 point;if(!SpawnPoint(out point)){nextSpawn=GameTime+1;break;}
                var enemy=WaveEnemy(definition,chosen);if(SpawnScheduled(enemy,point)!=null)Budget-=enemy.threat;
            }
            TraceEvent("spawn_budget","wave="+(wave+1)+";remaining="+Budget+";active="+EnemyCount);
        }
        private UnitRuntime SpawnScheduled(UnitDefinitionSO definition,Vector2 position,bool summoned=false,int summonerId=0)
        {
            var first=Spawn(definition,position,summoned,summonerId);if(first==null)return null;
            int count=definition is EnemyDefinitionSO enemy?Mathf.Clamp(enemy.spawnCount,1,8):1;
            for(int i=1;i<count;i++){var offset=new Vector2((i%2==0?-1:1)*.24f,(i/2)*.2f);if(Spawn(definition,SafePosition(position+offset),summoned,summonerId)==null)break;}
            return first;
        }
        private void SpawnHorde()
        {
            var horde=SpawnSchedule.At(GameTime);int total=horde.hordeCount>0?horde.hordeCount:(GameTime<300?12:18),born=0;float angle=spawnRandom.Value()*Mathf.PI*2;Vector2 center=Anchor+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*16;
            total=Mathf.Max(1,Mathf.RoundToInt(total*EnemyDensityMultiplier));
            for(int i=0;i<total&&EnemyCount<160;i++)
            {
                Vector2 point=SafePosition(center+new Vector2((i%4-1.5f)*.7f,(i/4-1)*.7f));
                if((point-Anchor).sqrMagnitude<100)continue;var def=PickScheduledEnemy(1);int before=EnemyCount;if(def!=null)SpawnScheduled(def,point);born+=EnemyCount-before;
            }
            TraceEvent("horde","count="+born);
        }
        private EnemyDefinitionSO WaveEnemy(WaveDefinitionSO wave,int index)=>(EnemyDefinitionSO)Config.Unit(wave.enemyIds!=null&&wave.enemyIds.Length>0?wave.enemyIds[index]:"E0"+(index+1));
        int AliveKind(UnitKind kind){int n=0;foreach(var u in Entities)if(u.Alive&&u.definition.kind==kind)n++;return n;}
        bool TeachingCapped(string id,WaveDefinitionSO wave)=>id=="E09"&&AliveKind(UnitKind.Lantern)>=wave.lanternLimit||id=="E10"&&AliveKind(UnitKind.SporeMushroom)>=wave.mushroomLimit;
        private float SpawnWeight(WaveDefinitionSO wave,int kind,int window)
        {
            string id=WaveEnemy(wave,kind).id;if(Stage.index<8&&id=="E06"||TeachingCapped(id,wave))return 0;
            float weight=wave.ratios[kind];if(id=="E07")for(int i=0;i<wave.ratios.Length;i++)if(TeachingCapped(WaveEnemy(wave,i).id,wave))weight+=wave.ratios[i];return weight;
        }
        private EnemyDefinitionSO PickScheduledEnemy(int pool=0)
        {
            var wave=SpawnSchedule.At(GameTime);string[] ids=pool==1?wave.hordeIds:pool==2?wave.eliteIds:wave.summonIds;float[] ratios=pool==1?wave.hordeRatios:pool==2?wave.eliteRatios:wave.summonRatios;
            if(ids!=null&&ids.Length>0)
            {
                float total=0;for(int i=0;i<ids.Length;i++)total+=ratios[i];if(total<=0)return null;
                float pick=spawnRandom.Value()*total;for(int i=0;i<ids.Length;i++){pick-=ratios[i];if(ratios[i]>0&&pick<0)return (EnemyDefinitionSO)Config.Unit(ids[i]);}return null;
            }
            float sum=0;int last=-1;
            for(int i=0;i<wave.ratios.Length;i++){float weight=SpawnWeight(wave,i,0);if(weight>0){sum+=weight;last=i;}}
            if(last<0)return null;float roll=spawnRandom.Value()*sum;
            for(int i=0;i<wave.ratios.Length;i++){float weight=SpawnWeight(wave,i,0);if(weight<=0)continue;roll-=weight;if(roll<0)return WaveEnemy(wave,i);}
            return WaveEnemy(wave,last);
        }
        private bool SpawnPoint(out Vector2 point)
        {
            for(int attempt=0;attempt<8;attempt++)
            {
                float a=Stage.index==5?(spawnRandom.Range(2)==0?0:Mathf.PI)+(spawnRandom.Value()-0.5f)*0.6f:spawnRandom.Value()*Mathf.PI*2;
                // Intersect a ray with the portrait viewport instead of a large circular spawn ring.
                // Padding keeps spawns outside the height-60 view at every zoom setting.
                var direction=new Vector2(Mathf.Cos(a),Mathf.Sin(a));float padding=.8f+spawnRandom.Value()*.8f;
                var bounds=ViewHalfExtents+Vector2.one*padding;
                float distance=Mathf.Min(bounds.x/Mathf.Max(.0001f,Mathf.Abs(direction.x)),bounds.y/Mathf.Max(.0001f,Mathf.Abs(direction.y)));
                var delta=direction*distance+Vector2.down*.4f;point=Anchor+delta;
                if(delta.y<-ViewHalfExtents.y*0.6f&&Mathf.Abs(delta.x)<ViewHalfExtents.x)continue;
                if((SafePosition(point)-point).sqrMagnitude>0.01f)continue;
                bool blocked=false;foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&(u.position-point).sqrMagnitude<16){blocked=true;break;}
                if(!blocked)return true;
            }
            point=Vector2.zero;return false;
        }
        private bool SpawnElite()
        {
            var definition=PickScheduledEnemy(2);if(definition==null)return true;
            Vector2 point;if(!SpawnPoint(out point))return false;var u=Spawn(definition,point,elite:true);if(u==null)return false;
            TraceEvent("elite_enter",u.definition.id+";time="+GameTime);return true;
        }
        private void SpawnBoss(string id)
        {var boss=Spawn(Config.Unit(id),SafePosition(Anchor+Heading*10));if(boss!=null)NewHazard(boss,HazardKind.Entrance,Circle(boss.position,2),2,0.1f);TraceEvent("boss_enter",id);}
    }
}
