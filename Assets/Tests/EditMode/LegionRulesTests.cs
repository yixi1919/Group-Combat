using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;

public sealed class LegionRulesTests
{
    private LegionConfigRepository config;
    [SetUp]public void Setup(){config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));}
    private CombatWorld World(uint seed=123){var w=new CombatWorld(config,new LegionProfile(),0,seed);w.StartRun();return w;}
    private static void TimeAt(CombatWorld w,double value){typeof(CombatWorld).GetField("clock",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(w,value);}
    [Test]public void ExportedConfigIsCompleteAndReferencedAssetsExist()
    {Assert.That(config.Data.contentHash.Length,Is.EqualTo(64));foreach(var u in config.Data.units){Assert.NotNull(Resources.Load<GameObject>(u.prefabKey));Assert.NotNull(Resources.Load<Sprite>(u.spriteKey));}Assert.That(config.Data.levelCosts.Length,Is.EqualTo(60));Assert.GreaterOrEqual(config.Data.stages[7].multiplier,config.Data.stages[6].multiplier);}
    [Test]public void InitialFormationUsesSixOfTwelvePopulation()
    {var w=World();Assert.That(w.AllyCount,Is.EqualTo(6));Assert.That(w.Population,Is.EqualTo(6));Assert.That(w.Count(UnitKind.Shield),Is.EqualTo(2));Assert.That(w.Count(UnitKind.Rifle),Is.EqualTo(3));Assert.That(w.Count(UnitKind.Medic),Is.EqualTo(1));}
    [Test]public void DamageUsesTagsArmorAndPositiveFloor()
    {Assert.That(CombatMath.Damage(32,DamageKind.Piercing,true,30),Is.EqualTo(36.92308f).Within(0.001f));Assert.That(CombatMath.Damage(12,DamageKind.Kinetic,true,30),Is.EqualTo(6.92308f).Within(0.001f));Assert.That(CombatMath.Damage(0.01f,DamageKind.Kinetic,true,1000),Is.EqualTo(1));Assert.That(CombatMath.Damage(10,DamageKind.Kinetic,false,5,100),Is.EqualTo(10));}
    [Test]public void AttackSpeedAndMovementRespectCaps()
    {Assert.That(CombatMath.Interval(1,20),Is.EqualTo(0.5f));Assert.That(CombatMath.Speed(2,10),Is.EqualTo(3.2f));Assert.That(CombatMath.Speed(2,-10),Is.EqualTo(1));}
    [Test]public void MaxHealthUpgradeOnlyFillsNewDeltaOnce()
    {var w=World();var u=w.Entities[0];u.hp=100;w.ApplyCard(new CardOffer(config.Card("C08"),"C08",1));Assert.That(u.hp,Is.EqualTo(112.375f).Within(0.001));StatResolver.Resolve(u,w.Build,w.Profile,1,0);Assert.That(u.hp,Is.EqualTo(112.375f).Within(0.001));}
    [Test]public void NormalOffersHaveUniqueFamiliesAndRespectRarityCompatibility()
    {var w=World();for(int i=0;i<100;i++){w.Cards.Draw(false);Assert.That(w.Cards.Offers.Select(x=>x.id).Distinct().Count(),Is.EqualTo(3));foreach(var o in w.Cards.Offers)if(o.definition!=null)Assert.True(o.definition.SupportsRarity(o.rarity));}}
    [Test]public void FullPopulationFiltersRecruitAndPopulationCapStopsAtSixty()
    {var w=World();for(int n=0;n<6;n++)w.Spawn(config.Unit("U04"),Vector2.zero);Assert.That(w.Population,Is.EqualTo(12));for(int i=1;i<=6;i++)Assert.False(w.Cards.CanApply(config.Card("C0"+i)));for(int i=0;i<48;i++)w.Build.Add("C15");Assert.That(w.Build.PopulationCap,Is.EqualTo(60));Assert.False(w.Cards.CanApply(config.Card("C15")));}
    [Test]public void MissingRequiredRoleAndCappedStacksAreFiltered()
    {var w=World();Assert.False(w.Cards.CanApply(config.Card("C14")));Assert.False(w.Cards.CanApply(config.Card("C17")));for(int i=0;i<5;i++)w.Build.Add("C07");Assert.False(w.Cards.CanApply(config.Card("C07")));}
    [Test]public void IndependentCardRngDoesNotChangeSpawnStream()
    {var a=World(77);var b=World(77);for(int i=0;i<30;i++)a.Cards.Draw(false);for(int i=0;i<90;i++){a.Tick();b.Tick();}for(int i=6;i<a.Entities.Length;i++){Assert.That(a.Entities[i].active,Is.EqualTo(b.Entities[i].active));if(a.Entities[i].active){Assert.That(a.Entities[i].definition.id,Is.EqualTo(b.Entities[i].definition.id));Assert.That(a.Entities[i].position,Is.EqualTo(b.Entities[i].position));}}}
    [Test]public void IdenticalSeedsProduceIdenticalOffers()
    {var a=World(551);var b=World(551);for(int i=0;i<20;i++){a.Cards.Draw(false);b.Cards.Draw(false);CollectionAssert.AreEqual(a.Cards.Offers.Select(x=>x.id),b.Cards.Offers.Select(x=>x.id));}}
    [Test]public void MechanicalAndBiologicalCommandsHaveSeparateTargets()
    {var w=World();var mech=w.Spawn(config.Unit("U04"),Vector2.zero);Assert.That(w.CommandTargetCount("C21",Vector2.zero),Is.EqualTo(1));Assert.That(w.CommandTargetCount("C20",Vector2.zero),Is.EqualTo(6));w.Cards.Commands[0]=config.Card("C21");mech.hp=50;var bio=w.Entities[0];bio.hp=50;Assert.True(w.CastCommand(0,Vector2.zero));Assert.That(mech.hp,Is.EqualTo(66.875f).Within(0.001f));Assert.That(bio.hp,Is.EqualTo(50));Assert.IsNull(w.Cards.Commands[0]);}
    [Test]public void FusionFreesPopulationAndKeepsLowerParentHealthFraction()
    {var w=World();foreach(var u in w.Entities)if(u.Alive)u.position=Vector2.one*10;w.Entities[0].position=Vector2.zero;w.Entities[1].position=Vector2.right*.1f;w.Spawn(config.Unit("U01"),Vector2.right*.2f);w.Entities[0].hp=110;w.Entities[1].hp=55;w.Cards.Commands[0]=config.Card("C26");Assert.True(w.CastCommand(0,Vector2.zero));Assert.That(w.Population,Is.EqualTo(5));Assert.That(w.AllyCount,Is.EqualTo(5));Assert.That(w.Entities[0].fusion,Is.EqualTo(2));Assert.That(w.Entities[0].maxHp,Is.EqualTo(297).Within(0.001));Assert.That(w.Entities[0].hp,Is.EqualTo(99).Within(0.001));}
    [Test]public void BomberExplodesOnContactWithoutWarningOrDoubleDetonation()
    {var w=World();foreach(var ally in w.Entities)if(ally.Alive&&!ally.IsEnemy)ally.frozenUntil=100;w.Entities[0].position=w.Entities[0].previousPosition=Vector2.zero;var bomber=w.Spawn(config.Unit("E04"),new Vector2(0,-.5f));float hp=w.Entities[0].hp;int count=0;w.Exploded+=(p,r)=>count++;w.Tick();Assert.False(bomber.Alive);Assert.That(w.Entities[0].hp,Is.LessThan(hp));Assert.False(w.Hazards.Any(h=>h.active&&h.kind==HazardKind.Bomber));w.Tick();Assert.That(count,Is.EqualTo(1));Assert.That(w.Kills,Is.Zero);}
    [Test]public void OldProjectileCannotDamageReusedSlot()
    {var w=World();var enemy=w.Spawn(config.Unit("E01"),new Vector2(6,0));int oldId=enemy.entityId,oldGeneration=enemy.generation,slot=enemy.slot;enemy.hp=0;w.Tick();var replacement=w.Spawn(config.Unit("E02"),new Vector2(6,0));Assert.That(replacement.slot,Is.EqualTo(slot));var p=w.Projectiles[0];p.active=true;p.id=1;p.sourceSlot=2;p.sourceGeneration=w.Entities[2].generation;p.targetSlot=slot;p.targetGeneration=oldGeneration;p.targetId=oldId;p.position=replacement.position;p.speed=20;p.attack=999;p.kind=DamageKind.Kinetic;p.expires=10;float hp=replacement.hp;w.Tick();Assert.That(replacement.hp,Is.EqualTo(hp));Assert.False(p.active);}
    [Test]public void EngineerAttacksOnlyWhenNoMechanicalRepairIsNeeded()
    {var w=World();var engineer=w.Spawn(config.Unit("U06"),Vector2.zero);var enemy=w.Spawn(config.Unit("E02"),new Vector2(3,0));for(int i=0;i<30;i++)w.Tick();Assert.Greater(engineer.damageDone,0);engineer.hp=30;float damage=engineer.damageDone;engineer.nextAttack=w.GameTime;engineer.nextAcquire=w.GameTime;for(int i=0;i<3;i++)w.Tick();Assert.Greater(engineer.healingDone,0);Assert.That(engineer.damageDone,Is.EqualTo(damage));}
    [Test]public void InFlightShotStillHitsAfterItsSourceSlotIsReused()
    {
        var w=World();var enemy=w.Spawn(config.Unit("E02"),new Vector2(10,0));enemy.frozenUntil=100;var source=w.Entities[2];
        typeof(CombatWorld).GetMethod("Shoot",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(w,new object[]{source,enemy,12f,false});source.hp=0;w.Tick();var replacement=w.Spawn(config.Unit("U03"),Vector2.zero);Assert.That(replacement.slot,Is.EqualTo(2));
        foreach(var u in w.Entities)if(u.Alive&&!u.IsEnemy)u.nextAttack=100;
        var projectile=w.Projectiles.First(x=>x.active);projectile.position=enemy.position;float hp=enemy.hp;w.Tick();Assert.That(hp-enemy.hp,Is.EqualTo(CombatMath.Damage(12,DamageKind.Kinetic,true,30)*w.Stage.enemyDamageTakenMultiplier).Within(0.001));Assert.False(projectile.active);
    }
    [Test]public void LegendaryFallbackHasDistinctInstancesAndNoDuplicateRewardIds()
    {var w=World();foreach(var c in config.Data.cards)if(c.category==CardCategory.Legendary||c.category==CardCategory.Upgrade)for(int i=0;i<c.maxStacks;i++)w.Build.Add(c.id);w.Cards.Draw(true);CollectionAssert.AreEqual(new[]{"X01","X02","X03"},w.Cards.Offers.Select(x=>x.id));Assert.That(w.Cards.Offers.Select(x=>x.instanceId).Distinct().Count(),Is.EqualTo(3));w.Build.extraPopulation=100;w.Cards.Draw(true);w.ApplyCard(w.Cards.Offers[2]);Assert.That(w.Build.PopulationCap,Is.EqualTo(60));}
    [Test]public void MidBossLegendaryChoicePrecedesQueuedRegularLevels()
    {var w=World();typeof(CombatWorld).GetProperty("Experience").GetSetMethod(true).Invoke(w,new object[]{CombatMath.ExperienceNeeded(1)-15f});var boss=w.Spawn(config.Unit("B01"),new Vector2(8,0));boss.hp=0;w.Tick();Assert.True(w.IsChoosing);Assert.True(w.Cards.IsLegendary);w.Cards.Choose(0);if(w.Cards.PendingRecruit!=null)w.Cards.ChooseRecruitUnit(0,w.Cards.PendingRecruit.instanceId);Assert.True(w.IsChoosing);Assert.False(w.Cards.IsLegendary);int guard=0;while(w.IsChoosing&&guard++<20){if(w.Cards.PendingRecruit!=null)w.Cards.ChooseRecruitUnit(0,w.Cards.PendingRecruit.instanceId);else if(w.Cards.PendingCommand!=null)w.Cards.ResolveReplacement(-1);else if(w.IsShopping)w.LeaveShop();else w.Cards.Choose(0);}Assert.Less(guard,20);Assert.That(w.Level,Is.EqualTo(2));Assert.That(w.Experience,Is.EqualTo(0));}
    [Test]public void FullCommandSlotsCanDeclineWithoutLosingOldCommands()
    {var w=World();w.Cards.Commands[0]=config.Card("C20");w.Cards.Commands[1]=config.Card("C25");w.Cards.Commands[2]=config.Card("C26");w.Profile.commandLevels[3]=1;typeof(CombatWorld).GetProperty("Experience").GetSetMethod(true).Invoke(w,new object[]{CombatMath.ExperienceNeeded(1)-15f});var boss=w.Spawn(config.Unit("B01"),Vector2.one*8);boss.hp=0;w.Tick();w.Cards.Choose(0);if(w.Cards.PendingRecruit!=null)w.Cards.ChooseRecruitUnit(0,w.Cards.PendingRecruit.instanceId);w.Cards.Offers[0]=new CardOffer(config.Card("C22"),"C22",999);Assert.True(w.Cards.Choose(0));Assert.IsNull(w.Cards.PendingCommand);Assert.That(w.Cards.Commands[0].id,Is.EqualTo("C20"));Assert.That(w.Cards.Commands[1].id,Is.EqualTo("C25"));}
    [Test]public void OutcomeHonorsMutualKillAndSixHundredSecondBoundary()
    {Assert.That(CombatMath.Outcome(0,true,600),Is.EqualTo(BattleOutcome.Defeat));Assert.That(CombatMath.Outcome(1,true,600),Is.EqualTo(BattleOutcome.Victory));Assert.That(CombatMath.Outcome(1,false,600),Is.EqualTo(BattleOutcome.Defeat));Assert.That(CombatMath.Outcome(1,false,599.95f),Is.EqualTo(BattleOutcome.Running));}
    [Test]public void RealWorldTerminalFrameResolvesDeathsBeforeOutcome()
    {var w=World();var boss=w.Spawn(config.Unit("B02"),Vector2.zero);TimeAt(w,599.95);w.QueueDamage(boss,w.Entities[0],100000,DamageKind.Piercing);w.Tick();Assert.That(w.Outcome,Is.EqualTo(BattleOutcome.Victory));var another=new CombatWorld(config,new LegionProfile(),3,123);another.StartRun();boss=another.Spawn(config.Unit("B02"),Vector2.zero);TimeAt(another,599.95);foreach(var u in another.Entities)if(u.Alive)another.QueueDamage(u,null,1000000,DamageKind.Piercing);another.Tick();Assert.That(another.Outcome,Is.EqualTo(BattleOutcome.Defeat));}
    [Test]public void GeometryMatchesCircleSectorAndRectangleEdges()
    {var g=new SkillGeometry{shape=SkillShape.Rectangle,origin=Vector2.zero,direction=Vector2.up,length=8,width=1.8f};Assert.True(g.Contains(new Vector2(0.89f,7.99f)));Assert.False(g.Contains(new Vector2(0.91f,7)));Assert.False(g.Contains(new Vector2(0,-0.1f)));g.shape=SkillShape.Sector;g.radius=6;g.angle=60;Assert.True(g.Contains(new Vector2(0,5.99f)));Assert.False(g.Contains(new Vector2(4,4)));g.shape=SkillShape.Circle;g.radius=1.6f;Assert.True(g.Contains(new Vector2(1.6f,0)));}
    [Test]public void ArtilleryOverlapHitsOncePerCast()
    {var w=World();var boss=w.Spawn(config.Unit("B02"),new Vector2(8,8));var target=w.Entities[0];target.position=target.previousPosition=Vector2.zero;for(int i=0;i<2;i++){var h=w.Hazards[i];h.active=true;h.id=i+1;h.groupId=909;h.sourceSlot=boss.slot;h.sourceGeneration=boss.generation;h.kind=HazardKind.Artillery;h.geometry=new SkillGeometry{shape=SkillShape.Circle,origin=Vector2.zero,radius=1.6f};h.trigger=0;h.end=1;}float hp=target.hp;w.Tick();float expected=CombatMath.Damage(18*w.EnemyDamageScale,DamageKind.Explosive,true,35);Assert.That(hp-target.hp,Is.EqualTo(expected).Within(0.001));}
    [Test]public void PoolAndSpatialQueryDoNotSilentlyOverflow()
    {var w=World();for(int i=0;i<170;i++)w.Spawn(config.Unit("E01"),new Vector2(20,20));Assert.That(w.EnemyCount,Is.EqualTo(160));var grid=new SpatialHashGrid(w.Entities);grid.Rebuild();int[] hits=new int[CombatWorld.EntityCapacity];Assert.That(grid.Query(new Vector2(20,20),1,hits),Is.EqualTo(160));Assert.Throws<ArgumentException>(()=>grid.Query(Vector2.zero,99,new int[2]));}
    [Test]public void FailedAdDoesNotConsumeAnyRoll()
    {var w=World();int free=w.Cards.FreeRolls;var adapter=new OfflinePlatformService();bool delivered=true;adapter.ShowRewarded("roll",(ok,id)=>delivered=ok);Assert.False(delivered);Assert.That(w.Cards.FreeRolls,Is.EqualTo(free));Assert.That(w.Cards.AdRolls,Is.EqualTo(0));Assert.False(w.Cards.AdRoll(""));}
    [Test]public void FailureRewardsScaleImmediatelyAndCapAtHalf()
    {Assert.That(CombatMath.FailureRewardFactor(0),Is.EqualTo(0));Assert.That(CombatMath.FailureRewardFactor(30),Is.EqualTo(.05f));Assert.That(CombatMath.FailureRewardFactor(60),Is.EqualTo(0.1f));Assert.That(CombatMath.FailureRewardFactor(599),Is.EqualTo(0.5f));}
    [Test]public void AtomicSaveRecoversBackupAndRejectsCorruptedChecksum()
    {
        string dir=Path.Combine(Path.GetTempPath(),"legion-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string path=Path.Combine(dir,"save.json");
        try{var profile=new LegionProfile{coins=80};AtomicJsonStore.Write(path,profile);profile.coins=160;AtomicJsonStore.Write(path,profile);File.WriteAllText(path,"broken");Assert.True(AtomicJsonStore.TryRead<LegionProfile>(path,out var loaded,out bool recovered));Assert.True(recovered);Assert.That(loaded.coins,Is.EqualTo(80));AtomicJsonStore.Write(path,loaded);Assert.True(AtomicJsonStore.TryRead<LegionProfile>(path,out loaded,out recovered));Assert.False(recovered);File.WriteAllText(path,"invalid");File.WriteAllText(path+".bak","invalid");Assert.False(AtomicJsonStore.TryRead<LegionProfile>(path,out loaded,out recovered));}finally{Directory.Delete(dir,true);}
    }
    [Test]public void ProfileRejectsInvalidProgressAndUnlocksSequentially()
    {var p=new LegionProfile();Assert.True(LegionMetaService.IsValid(p));Assert.False(p.IsStageUnlocked(1));p.stageStars[0]=1;Assert.True(p.IsStageUnlocked(1));Assert.False(p.IsStageUnlocked(2));p.levels[0]=31;Assert.False(LegionMetaService.IsValid(p));}
    [Test]public void HeadlessRunReachesEliteAndFinalBossWindowsAndTerminates()
    {
        var w=World(20261019);bool mid=false,final=false;w.Spawned+=u=>{final|=u.definition.kind==UnitKind.Warlord;};
        w.Trace+=(kind,detail)=>{if(kind=="elite_enter")mid=true;};
        for(int step=0;step<13000&&w.Outcome==BattleOutcome.Running;step++)
        {
            if(w.IsChoosing){if(w.Cards.PendingRecruit!=null)w.Cards.ChooseRecruitUnit(0,w.Cards.PendingRecruit.instanceId);else if(w.Cards.PendingCommand!=null)w.Cards.ResolveReplacement(-1);else if(w.IsShopping)w.LeaveShop();else w.Cards.Choose(0);continue;}
            foreach(var u in w.Entities)if(u.Alive&&!u.IsEnemy)u.hp=u.maxHp;
            w.Tick();Assert.LessOrEqual(w.EnemyCount,160);Assert.LessOrEqual(w.Population,w.Build.PopulationCap);
        }
        Assert.True(mid);Assert.True(final);Assert.That(w.GameTime,Is.LessThanOrEqualTo(600));Assert.NotNull(w.Result);Assert.That(w.Outcome,Is.Not.EqualTo(BattleOutcome.Running));
        TestContext.WriteLine("seed="+w.Seed+" outcome="+w.Outcome+" time="+w.GameTime+" kills="+w.Kills+" peak="+w.PeakEntities+" projectilePressure="+w.ProjectilePressure);
    }
}


