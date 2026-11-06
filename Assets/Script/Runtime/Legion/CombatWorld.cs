using System;
using UnityEngine;

namespace Legion
{
    public sealed partial class CombatWorld
    {
        public const int EntityCapacity=224,ProjectileCapacity=300,HazardCapacity=96;
        public const float TickInterval=0.05f;
        public const float KillExperienceMultiplier=0.5f;
        public readonly UnitRuntime[] Entities=new UnitRuntime[EntityCapacity];
        public readonly ProjectileRuntime[] Projectiles=new ProjectileRuntime[ProjectileCapacity];
        public readonly HazardRuntime[] Hazards=new HazardRuntime[HazardCapacity];
        public readonly RunBuild Build=new RunBuild();
        public readonly CardService Cards;
        public readonly StageDefinitionSO Stage;
        public readonly LegionConfigRepository Config;
        public readonly LegionProfile Profile;
        public readonly uint Seed;
        public readonly string RunId;
        public readonly bool IsChallenge;
        public readonly string ChallengeEntryDay;
        public float EnemyDamageScale=>Stage.enemyDamageScale*(IsChallenge?1.2f:1);
        public float EnemyStrength=>Mathf.Max(.01f,Stage.enemyStrength);
        public static float StageDuration(int index)=>index==0?180:index==1?300:360+Mathf.Min(6,Mathf.Max(0,index-2))*10;
        public float SpawnEndTime=>StageDuration(Stage.index);
        public bool SpawningFinished=>GameTime>=SpawnEndTime;
        readonly float[] unseenSince=new float[EntityCapacity];
        public Vector2 Anchor {get;private set;}
        public Vector2 Heading {get;private set;}=Vector2.up;
        public Vector2 AnchorVelocity {get;private set;}
        // Spawn bounds use the maximum zoom-out in the portrait design viewport.
        public Vector2 ViewHalfExtents=new Vector2(7.2f*9f/16f,7.2f);
        public BattleOutcome Outcome {get;private set;}
        public float GameTime=>(float)clock;
        public int Level {get;private set;}=1;
        public float Experience {get;private set;}
        public int AllyCount {get;private set;}
        public int EnemyCount {get;private set;}
        public int Population {get;private set;}
        public bool IsChoosing {get;private set;}
        public bool Intervened {get;private set;}
        public bool HasBiologicalAlly=>AllyCount-Count(UnitKind.Grenadier)-Count(UnitKind.Engineer)>0;
        public bool HasMechanicalAlly=>Count(UnitKind.Grenadier)+Count(UnitKind.Engineer)>0;
        public RunResult Result {get;private set;}
        public int Kills {get;private set;}
        public float Budget {get;private set;}
        public int PeakEntities {get;private set;}
        public int ProjectilePressure {get;private set;}
        public readonly Rect[] Obstacles;
        public readonly LegionObstacle[] ObstacleShapes;
        public readonly StageSpawnData SpawnSchedule;
        public Func<UnitRuntime,Vector2> ProjectileOrigin;
        public Vector2 FireOrigin(UnitRuntime unit)=>ProjectileOrigin!=null&&!unit.IsEnemy?ProjectileOrigin(unit):unit.position;
        public event Action<UnitRuntime> Spawned,Died;
        public event Action<UnitRuntime,float> EnemyDamaged;
        public event Action<UnitRuntime,UnitRuntime> Healed;
        public event Action<Vector2,float> Exploded;
        public event Action<Vector2,float,ExplosionKind> ExplosionArtRequested;
        public event Action<UnitRuntime,UnitRuntime> MeleeAttacked,SniperFired,WeaponFired;
        public event Action<UnitRuntime,Vector2> ProjectileImpacted;
        public event Action<string> Discovered;
        public event Action<RunResult> Finished;
        public event Action<string,string> Trace;
        private readonly SpatialHashGrid grid;
        private readonly DeterministicRandom spawnRandom,dropRandom;
        private readonly int[] query=new int[EntityCapacity],neighbors=new int[EntityCapacity],auraQuery=new int[EntityCapacity];
        private readonly int[] counts=new int[Enum.GetValues(typeof(UnitKind)).Length];
        private readonly float[] damageTotals=new float[7],healingTotals=new float[7];
        // A full projectile pool may hit every entity in one tick after removing the grenade target cap.
        private readonly DamageEvent[] damageQueue=new DamageEvent[ProjectileCapacity*EntityCapacity+EntityCapacity];
        private readonly UnitRuntime projectileSourceSnapshot=new UnitRuntime(-1);
        private int damageCount,nextEntityId,nextProjectileId,nextHazardId,pendingLevels,pendingElites,pendingInitialUnits,bonusCoins,nextSupply,nextElite;
        private float nextSpawn=0,capSince=-1,healingRayUntil,healingRayNextVisual,nextHorde=60;
        private double clock;
        private bool legendaryMilestoneGranted,finalBossSpawned,midBossDead,finalBossDead,pendingLegendary;
        private Vector2 input,rallyDestination;
        public bool IsRallying {get;private set;}
        public Vector2 RallyDestination=>rallyDestination;
        private string lastDeath="全军阵亡";
        private struct DamageEvent {public int target,generation,source,sourceGeneration,sourceKind;public float amount;public DamageKind kind;public bool ranged,warning,credit,percentMax;public float heavyBonus;public string sourceName;}

        public CombatWorld(LegionConfigRepository config,LegionProfile profile,int stage,uint seed,string runId=null,bool challenge=false,string challengeDay="")
        {
            ProgressionRules.EnsureFields(profile);Config=config;Profile=profile;Stage=config.Data.stages[Mathf.Clamp(stage,0,ProgressionRules.StageCount-1)];Seed=seed;RunId=runId??Guid.NewGuid().ToString("N");
            IsChallenge=challenge;ChallengeEntryDay=challengeDay;
            Build.Bind(config.Data.cards,profile);
            spawnRandom=new DeterministicRandom(seed^0x912B6D4Fu);dropRandom=new DeterministicRandom(seed^0x74501B21u);
            for(int i=0;i<Entities.Length;i++)Entities[i]=new UnitRuntime(i);
            for(int i=0;i<Projectiles.Length;i++)Projectiles[i]=new ProjectileRuntime();
            for(int i=0;i<Hazards.Length;i++)Hazards[i]=new HazardRuntime(EntityCapacity);
            grid=new SpatialHashGrid(Entities);Cards=new CardService(this,config,new DeterministicRandom(seed^0xE147FC35u));
            SpawnSchedule=ChapterSpawnData.Load(Stage.index).stages[Stage.index%8];
            ObstacleShapes=LegionObstacle.Create(Stage.index);Obstacles=new Rect[ObstacleShapes.Length];
            for(int i=0;i<Obstacles.Length;i++)Obstacles[i]=ObstacleShapes[i].Bounds;
        }
        public int Count(UnitKind kind)=>counts[(int)kind];
        public int FreeEntitySlots{get{int n=0;foreach(var u in Entities)if(!u.active)n++;return n;}}
        public void StartRun()
        {
            Spawn(Config.Unit("U01"),new Vector2(-0.6f,1));Spawn(Config.Unit("U01"),new Vector2(0.6f,1));
            Spawn(Config.Unit("U02"),new Vector2(-0.8f,-0.2f));Spawn(Config.Unit("U02"),new Vector2(0,-0.5f));Spawn(Config.Unit("U02"),new Vector2(0.8f,-0.2f));Spawn(Config.Unit("U05"),new Vector2(0,-1.4f));
            Cards.Commands[0]=Config.Card("C26");
            // Only the opening placement prefers shields on the circular perimeter; no front/back rows.
            int outerSeat=AllyCount-1;
            foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&u.definition.kind==UnitKind.Shield)
            {
                foreach(var other in Entities)if(other.Alive&&!other.IsEnemy&&other.formationSeat==outerSeat)
                {int oldSeat=u.formationSeat;u.formationSeat=outerSeat;other.formationSeat=oldSeat;break;}
                outerSeat--;
            }
            foreach(var u in Entities)if(u.Alive&&!u.IsEnemy)u.position=u.previousPosition=FormationPosition(u);
            BattleCoins=Mathf.Max(0,ShopSettings.startingCoins);pendingInitialUnits=Mathf.Clamp(Profile.initialUnitBonus,0,5);QueueExperienceChoices();
            UpdateSquadBounds();grid.Rebuild();TraceEvent("run_start",Stage.id+";seed="+Seed+";balance="+Config.Data.balanceVersion+";hash="+Config.Data.contentHash);
        }
        public void StopMoveInput(){input=Vector2.zero;IsRallying=false;AnchorVelocity=Vector2.zero;}
        public void SetMoveInput(Vector2 value){input=Vector2.ClampMagnitude(value,1);if(input.sqrMagnitude>.01f)IsRallying=false;}
        public UnitRuntime Spawn(UnitDefinitionSO definition,Vector2 position,bool summoned=false,int summonerId=0,bool elite=false)
        {
            if(definition.IsEnemy&&SpawningFinished&&(!definition.IsBoss||Stage.index<2||finalBossSpawned))return null;
            if(definition.kind==UnitKind.Blade&&Stage.index<8)return null;
            if(definition.id=="E06"&&Stage.index<8)return null;
            if(definition.IsEnemy&&!definition.IsBoss&&EnemyCount>=160)return null;
            if(!definition.IsEnemy&&(AllyCount>=60||Population+definition.population>Build.PopulationCap))return null;
            for(int i=0;i<Entities.Length;i++)if(!Entities[i].active)
            {
                var u=Entities[i];u.Reset(definition,++nextEntityId,SafePosition(position),GameTime);u.summoned=summoned;u.summonerId=summonerId;u.isElite=elite;
                if(!definition.IsEnemy)
                {
                    int seat=0;bool occupied;
                    do{occupied=false;foreach(var other in Entities)if(other!=u&&other.Alive&&!other.IsEnemy&&!other.isDecoy&&other.formationSeat==seat){occupied=true;seat++;break;}}while(occupied);
                    u.formationSeat=seat;
                }
                StatResolver.Resolve(u,Build,Profile,Stage.multiplier,GameTime,true);
                ApplyStageScaling(u,true);
                if(!definition.IsEnemy){AllyCount++;Population+=u.population;if(Build.Stack("C18")>0){u.shield=u.maxHp*Build.Value("C18",.2f);u.shieldUntil=GameTime+Build.Duration("C18",8);}}
                else if(!definition.IsBoss)EnemyCount++;
                counts[(int)definition.kind]++;PeakEntities=Mathf.Max(PeakEntities,AllyCount+EnemyCount+Count(UnitKind.Hive)+Count(UnitKind.Warlord));
                Spawned?.Invoke(u);return u;
            }
            TraceEvent("capacity","entity slots exhausted");return null;
        }
        public void Tick(float dt=TickInterval)
        {
            if(Outcome!=BattleOutcome.Running||IsChoosing)return;
            clock+=dt;MoveAnchor(dt);
            foreach(var far in Entities)if(far.Alive&&far.IsEnemy&&!far.IsBoss&&!far.isElite&&(far.position-Anchor).sqrMagnitude>80*80){far.summoned=true;far.deathExplosionTriggered=true;far.active=false;EnemyCount--;counts[(int)far.definition.kind]--;Died?.Invoke(far);}
            SpawnTick();UpdateSquadBounds();
            foreach(var u in Entities)if(u.Alive)
            {
                u.previousPosition=u.position;
                if(u.shieldUntil<=GameTime)u.shield=0;
                if(u.expiry>0&&u.expiry<=GameTime){u.hp=0;continue;}
                if(u.isDecoy)continue;
                StatResolver.Resolve(u,Build,Profile,Stage.multiplier,GameTime);
                ApplyStageScaling(u,false);
                if((u.definition.kind==UnitKind.Medic||u.definition.kind==UnitKind.Engineer)&&Build.Stack("C17")>0&&Count(UnitKind.Medic)>0&&Count(UnitKind.Engineer)>0)u.range+=Build.Value("C17",1);
            }
            grid.Rebuild();
            foreach(var u in Entities)if(u.Alive&&!u.isDecoy)ActorTick(u,dt);
            grid.Rebuild();HealingRayTick(dt);ProjectileTick(dt);ResolveDamage();TriggerDeathExplosions();HazardTick(dt);ResolveDamage();TriggerDeathExplosions();RemoveDead();PickupExperienceTick();
            if(SpawningFinished)foreach(var enemy in Entities)
            {
                if(!enemy.Alive||!enemy.IsEnemy){unseenSince[enemy.slot]=0;continue;}
                var delta=enemy.position-Anchor;bool visible=Mathf.Abs(delta.x)<=ViewHalfExtents.x+1&&Mathf.Abs(delta.y+.4f)<=ViewHalfExtents.y+1;
                if(visible||enemy.IsBoss||GameTime-enemy.lastDamageTime<5){unseenSince[enemy.slot]=0;continue;}
                if(unseenSince[enemy.slot]<=0)unseenSince[enemy.slot]=GameTime;
                if(GameTime-unseenSince[enemy.slot]>=45){enemy.summoned=true;enemy.deathExplosionTriggered=true;enemy.active=false;EnemyCount--;counts[(int)enemy.definition.kind]--;Died?.Invoke(enemy);}
            }
            Outcome=AllyCount<=0?BattleOutcome.Defeat:SpawningFinished&&EnemyCount==0&&(Stage.index<2||finalBossDead)?BattleOutcome.Victory:BattleOutcome.Running;
            if(Outcome!=BattleOutcome.Running){Finish(Outcome==BattleOutcome.Victory?"敌军已全部肃清":AllyCount==0?lastDeath:"超时：终局 Boss 仍存活");return;}
            QueueExperienceChoices();
        }
        private void MoveAnchor(float dt)
        {
            float multiplier=1+(Profile.relicEquipped?.08f:0)+(Build.Stack("L01")>0?Build.Value("L01",-.08f,1):0);
            var target=IsRallying?rallyRoute[rallyRouteIndex]:Anchor;
            var direction=IsRallying?(target-Anchor).normalized:input;
            float speed=CombatMath.Speed(2.2f,multiplier)*(IsRallying?2:1)*(AnyStationed()?.3f:1);
            var desired=direction*speed;
            AnchorVelocity=Vector2.MoveTowards(AnchorVelocity,desired,2.2f/0.15f*dt*(IsRallying?2:1));
            if(IsRallying&&Vector2.Distance(Anchor,target)<=AnchorVelocity.magnitude*dt+.02f)
            {Anchor=target;AnchorVelocity=Vector2.zero;rallyRouteIndex++;if(rallyRouteIndex>=rallyRouteCount)IsRallying=false;}
            else Anchor=SafePosition(Anchor+AnchorVelocity*dt);
            if(direction.sqrMagnitude>0.01f)Heading=Vector2.Lerp(Heading,direction.normalized,Mathf.Clamp01(dt/0.3f)).normalized;
        }
        private bool AnyStationed(){foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy&&u.stationedUntil>GameTime)return true;return false;}
        private void ApplyStageScaling(UnitRuntime u,bool fresh)
        {
            if(!u.IsEnemy)return;float scale=(u.IsBoss?Stage.bossHealthScale:Stage.enemyHealthScale)*(IsChallenge?1.2f:1);
            u.maxHp*=scale*EnemyStrength*(u.isElite?12:1);u.attack*=EnemyDamageScale*EnemyStrength*(u.isElite?1.75f:1);if(fresh)u.hp=u.maxHp;else u.hp=Mathf.Min(u.hp,u.maxHp);
        }
        public Vector2 SafePosition(Vector2 position)
        {
            foreach(var obstacle in ObstacleShapes)position=obstacle.Resolve(position);
            return position;
        }
        public void QueueDamage(UnitRuntime target,UnitRuntime source,float amount,DamageKind kind,bool ranged=false,bool warning=false,float heavyBonus=0)
        {
            if(!target.Alive||amount<=0)return;
            if(source!=null&&!source.IsEnemy&&!source.isDecoy&&target.IsEnemy&&target.definition.heavy&&source.ironFistUntil>GameTime)amount*=1+Build.Value("C41",.2f)*CommandPower("C41");
            if(damageCount>=damageQueue.Length)throw new InvalidOperationException("Damage queue exhausted; refusing silent damage loss.");
            damageQueue[damageCount++]=new DamageEvent{target=target.slot,generation=target.generation,source=source?.slot??-1,sourceGeneration=source?.generation??0,sourceKind=source!=null?source.definition.RosterIndex:0,credit=source!=null&&!source.IsEnemy&&!source.isDecoy,sourceName=source!=null?source.definition.displayName:"战场伤害",amount=amount,kind=kind,ranged=ranged,warning=warning,heavyBonus=heavyBonus};
        }
        private void ResolveDamage()
        {
            for(int i=0;i<damageCount;i++)
            {
                var e=damageQueue[i];var u=Entities[e.target];if(!u.Alive||u.generation!=e.generation)continue;
                var source=e.source>=0?Entities[e.source]:null;
                if(source!=null&&source.generation!=e.sourceGeneration)source=null;
                float reduction=!u.IsEnemy&&u.definition.kind==UnitKind.Shield&&Build.Stack("L01")>0?Build.Value("L01",.25f):0;
                if(u.IsEnemy&&!u.IsBoss&&u.definition.kind!=UnitKind.Drone&&HasShieldAura(u))reduction=0.2f;
                float armor=Mathf.Max(0,u.armor-(u.armorBreakUntil>GameTime?Build.Value("C23",20)*CommandPower("C23"):0));
                bool grenade=e.credit&&e.sourceKind==(int)UnitKind.Grenadier&&e.kind==DamageKind.Explosive;
                float damage=e.percentMax?e.amount*(1-reduction):grenade?CombatMath.GrenadeDamage(e.amount,u.definition.heavy,armor,reduction):CombatMath.Damage(e.amount,e.kind,u.definition.heavy,armor,0,reduction,0,e.heavyBonus);
                if(e.ranged&&u.smokeUntil>GameTime)damage=Mathf.Max(1,damage*(1-Build.Value("C24",.4f)*CommandPower("C24")));
                if(u.IsEnemy)damage*=Stage.enemyDamageTakenMultiplier;
                else
                {
                    if(HasProtectionField(u))damage*=.9f;
                    if(e.kind==DamageKind.Explosive)damage*=1-Mathf.Clamp(Build.Stack("C29")*Build.Value("C29",.2f),0,.8f);
                    if(u.stationedUntil>GameTime)damage*=1-Mathf.Clamp(Build.Value("C30",.7f)*CommandPower("C30"),0,.85f);
                }
                float displayedDamage=damage;
                float shieldDamage=Mathf.Min(u.shield,damage);u.shield-=shieldDamage;damage-=shieldDamage;
                float hpDamage=Mathf.Min(u.hp,damage);u.hp-=damage;u.lastDamageTime=GameTime;u.lastDamageSource=e.sourceName;
                if(u.IsEnemy&&displayedDamage>0)EnemyDamaged?.Invoke(u,displayedDamage);
                if(e.warning)u.lastWarningHit=GameTime;
                if(e.credit){damageTotals[e.sourceKind]+=hpDamage+shieldDamage;if(source!=null)source.damageDone+=hpDamage+shieldDamage;}
            }
            damageCount=0;
        }
        private bool HasShieldAura(UnitRuntime target)
        {
            int count=grid.Query(target.position,3,auraQuery);
            for(int i=0;i<count;i++){var u=Entities[auraQuery[i]];if(u.Alive&&u.definition.kind==UnitKind.Drone)return true;}
            return false;
        }
        private void RemoveDead()
        {
            foreach(var u in Entities)if(u.active&&u.hp<=0)
            {
                bool decoy=u.isDecoy;
                if(!decoy)counts[(int)u.definition.kind]--;
                if(!u.IsEnemy&&!decoy){AllyCount--;Population-=u.population;lastDeath=u.definition.displayName+" 阵亡 · "+u.lastDamageSource;TraceEvent("unit_death",u.definition.id+";source="+u.lastDamageSource);}
                if(u.IsEnemy)
                {
                    if(!u.IsBoss)EnemyCount--;AwardKillCoins(u);
                    if(u.isElite&&!u.summoned){pendingElites++;TraceEvent("elite_defeated",u.entityId.ToString());}
                    if(!u.summoned){DropExperience(u);Kills++;Discovered?.Invoke(u.definition.id);}
                    if(u.definition.kind==UnitKind.Hive&&!midBossDead){midBossDead=true;pendingLegendary=true;}
                    if(u.definition.kind==UnitKind.Warlord)finalBossDead=true;
                }
                Died?.Invoke(u);u.active=false;
            }
        }
        private void QueueExperienceChoices()
        {
            while(Level<30&&Experience>=CombatMath.ExperienceNeeded(Level)){Experience-=CombatMath.ExperienceNeeded(Level);Level++;pendingLevels++;}
            if(Level>=30&&Experience>=10){int converted=(int)(Experience/10);bonusCoins+=converted;Experience-=converted*10;}
            if(pendingInitialUnits>0&&!Cards.HasInitialRecruitChoice)pendingInitialUnits=0;
            if(pendingInitialUnits>0){IsChoosing=true;Cards.Draw(DraftSource.InitialRecruit);}
            else if(pendingLegendary){pendingLegendary=false;IsChoosing=true;Cards.Draw(true);}
            else if(pendingElites>0){IsChoosing=true;Cards.Draw(DraftSource.Elite);}
            else if(pendingLevels>0){IsChoosing=true;Cards.Draw(false);}
        }
        public void CompleteChoice()
        {
            if(!IsChoosing)return;
            if(Cards.Source==DraftSource.InitialRecruit)pendingInitialUnits=Mathf.Max(0,pendingInitialUnits-1);
            else if(Cards.Source==DraftSource.Level)pendingLevels=Mathf.Max(0,pendingLevels-1);
            else if(Cards.Source==DraftSource.Elite)pendingElites=Mathf.Max(0,pendingElites-1);
            IsChoosing=false;QueueExperienceChoices();
        }
        public bool CompleteDeveloperVictory()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(Application.isMobilePlatform||Outcome!=BattleOutcome.Running)return false;finalBossDead=true;Outcome=BattleOutcome.Victory;Finish("开发者完成副本");return true;
#else
            return false;
#endif
        }
        public void Quit(){if(Outcome!=BattleOutcome.Running)return;Outcome=BattleOutcome.Defeat;Finish("主动退出");}
        private void Finish(string reason)
        {
            if(Result!=null)return;
            IsChoosing=false;input=AnchorVelocity=Vector2.zero;
            Result=new RunResult{runId=RunId,stageIndex=Stage.index,victory=Outcome==BattleOutcome.Victory,reason=reason,time=GameTime,aliveAllies=AllyCount,intervened=Intervened,bonusCoins=bonusCoins,seed=unchecked((int)Seed),kills=Kills};
            Result.isChallenge=IsChallenge;Result.challengeEntryDay=ChallengeEntryDay;
            Array.Copy(damageTotals,Result.damageByKind,7);Array.Copy(healingTotals,Result.healingByKind,7);
            foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)Result.survivorCounts[u.definition.RosterIndex]++;
            if(Outcome==BattleOutcome.Victory)
            {
                foreach(var u in Entities)if(u.Alive&&u.IsEnemy&&!u.IsBoss){EnemyCount--;counts[(int)u.definition.kind]--;Died?.Invoke(u);u.active=false;}
                foreach(var h in Hazards)h.active=false;foreach(var p in Projectiles)p.active=false;
            }
            TraceEvent("run_end",reason);Finished?.Invoke(Result);
        }
        public void TraceEvent(string name,string detail)=>Trace?.Invoke(name,detail);
    }
}
