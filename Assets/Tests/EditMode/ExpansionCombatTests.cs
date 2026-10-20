using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class ExpansionCombatTests
{
    private const BindingFlags Flags=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
    private LegionConfigRepository Config()=>new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));
    private CombatWorld World(int stage=3){var w=new CombatWorld(Config(),new LegionProfile(),stage,83);w.StartRun();return w;}
    private void Freeze(CombatWorld w){foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=100;}
    [Test]public void ShieldRetainsAValidLockedTargetInsteadOfTurningTowardCloserEnemy()
    {
        var w=World();var shield=w.Entities[0];var seat=(Vector2)typeof(CombatWorld).GetMethod("FormationPosition",Flags).Invoke(w,new object[]{shield});shield.position=shield.previousPosition=seat;var a=w.Spawn(w.Config.Unit("E01"),seat+Vector2.right*1.4f);var b=w.Spawn(w.Config.Unit("E01"),seat+Vector2.left*.8f);a.frozenUntil=b.frozenUntil=100;
        shield.targetSlot=a.slot;shield.targetGeneration=a.generation;shield.targetLockedUntil=1.25f;shield.nextAcquire=0;w.Tick();Assert.That(shield.targetSlot,Is.EqualTo(a.slot));Assert.Greater(shield.position.x,seat.x);
        a.hp=0;shield.nextAcquire=0;w.Tick();Assert.That(shield.targetSlot,Is.Not.EqualTo(a.slot));
    }
    [Test]public void ShieldIgnoresDistantEnemiesEvenDuringTargetLockAndReturnsToFormation()
    {
        var w=World();Freeze(w);var shield=w.Entities[0];shield.frozenUntil=0;
        var seat=(Vector2)typeof(CombatWorld).GetMethod("FormationPosition",Flags).Invoke(w,new object[]{shield});
        shield.position=shield.previousPosition=seat+Vector2.right*2;
        var enemy=w.Spawn(w.Config.Unit("E01"),seat+Vector2.right*5);enemy.frozenUntil=100;
        shield.targetSlot=enemy.slot;shield.targetGeneration=enemy.generation;shield.targetLockedUntil=100;shield.nextAcquire=0;
        float before=Vector2.Distance(shield.position,seat);w.Tick();Assert.That(shield.targetSlot,Is.Not.EqualTo(enemy.slot));Assert.Less(Vector2.Distance(shield.position,seat),before);
        Assert.That(w.Config.Unit("U01").speed,Is.EqualTo(2.4f).Within(.001f));
    }
    [Test]public void ShieldAdvancesSlowlyToEnemyButRecoversFormationAndFollowsSquadAtFullSpeed()
    {
        var w=World();Freeze(w);var shield=w.Entities[0];
        var seat=(Vector2)typeof(CombatWorld).GetMethod("FormationPosition",Flags).Invoke(w,new object[]{shield});
        foreach(var u in w.Entities)if(u.Alive&&u!=shield)u.position=u.previousPosition=new Vector2(50+u.slot,50);
        shield.position=shield.previousPosition=seat;shield.frozenUntil=0;
        var enemy=w.Spawn(w.Config.Unit("E01"),seat+Vector2.right*1.4f);enemy.frozenUntil=100;shield.nextAttack=100;
        w.Tick();Assert.That(Vector2.Distance(shield.position,seat),Is.EqualTo(1.2f*.05f).Within(.002f));
        shield.position=shield.previousPosition=seat-Vector2.right*2;
        float before=Vector2.Distance(shield.position,seat);w.Tick();Assert.That(before-Vector2.Distance(shield.position,seat),Is.EqualTo(2.4f*.05f).Within(.002f));
        shield.position=shield.previousPosition=seat-Vector2.right*.7f;var movingStart=shield.position;w.SetMoveInput(Vector2.up);w.Tick();
        Assert.That(Vector2.Distance(shield.position,movingStart),Is.EqualTo(2.4f*.05f).Within(.002f));
    }
    [Test]public void InfiniteCoordinatesAndHashQueriesRemainAccurateFarFromOrigin()
    {
        var w=World();Assert.That(w.SafePosition(new Vector2(12345,-6789)),Is.EqualTo(new Vector2(12345,-6789)));
        var entities=new UnitRuntime[4];for(int i=0;i<4;i++){entities[i]=new UnitRuntime(i);entities[i].Reset(w.Config.Unit("U01"),i+1,new Vector2(12345+i*10,-6789),0);entities[i].hp=1;}
        var grid=new SpatialHashGrid(entities);grid.Rebuild();var buffer=new int[4];Assert.That(grid.Query(new Vector2(12345,-6789),1,buffer),Is.EqualTo(1));Assert.That(buffer[0],Is.Zero);Assert.That(grid.Query(new Vector2(12360,-6789),40,buffer),Is.EqualTo(4));
    }
    [Test]public void MinuteHordesUseAnIndependentScheduleAndNeverAddFriends()
    {
        var w=World(0);int hordes=0,friends=0;w.Trace+=(kind,value)=>{if(kind=="horde")hordes++;};w.Spawned+=u=>{if(!u.IsEnemy&&!u.isDecoy)friends++;};
        typeof(CombatWorld).GetField("clock",Flags).SetValue(w,59.95);w.Tick();Assert.That(hordes,Is.EqualTo(1));Assert.GreaterOrEqual(w.EnemyCount,12);w.Tick();Assert.That(hordes,Is.EqualTo(1));typeof(CombatWorld).GetField("clock",Flags).SetValue(w,119.95);w.Tick();Assert.That(hordes,Is.EqualTo(2));Assert.That(friends,Is.Zero);
    }
    [Test]public void FasterSmallEnemiesAndDifferentEarlyLateMultipliersAreExported()
    {
        var c=Config();Assert.That(c.Unit("E01").speed,Is.EqualTo(3.3f).Within(.001));Assert.That(c.Unit("B02").speed,Is.EqualTo(1.3f));Assert.That(c.Data.stages[0].enemyDamageTakenMultiplier,Is.EqualTo(1.5f));Assert.That(c.Data.stages[1].enemyDamageTakenMultiplier,Is.EqualTo(1.2f));Assert.That(c.Data.waves[0].budget,Is.EqualTo(57.6f).Within(.001));Assert.That(c.Data.waves[19].budget,Is.EqualTo(180.48f).Within(.001));
    }
    [Test]public void KilledBomberDamagesBothSidesAndFallsOffWithDistance()
    {
        var w=World();var near=w.Entities[0];var far=w.Entities[1];near.position=near.previousPosition=new Vector2(.3f,0);far.position=far.previousPosition=new Vector2(1.5f,0);
        var bomber=w.Spawn(w.Config.Unit("E04"),Vector2.zero);var enemy=w.Spawn(w.Config.Unit("E02"),new Vector2(0,.5f));Freeze(w);float nh=near.hp,fh=far.hp,eh=enemy.hp;int detonations=0;w.Exploded+=(point,radius)=>detonations++;
        w.QueueDamage(bomber,near,10000,DamageKind.Piercing);w.Tick();Assert.Greater(nh-near.hp,fh-far.hp);Assert.Less(far.hp,fh);Assert.Less(enemy.hp,eh);Assert.That(detonations,Is.EqualTo(1));w.Tick();Assert.That(detonations,Is.EqualTo(1));
    }
    [Test]public void BomberChainReactionsDetonateEachCorpseOnlyOnce()
    {
        var w=World();var a=w.Spawn(w.Config.Unit("E04"),new Vector2(2,0));var b=w.Spawn(w.Config.Unit("E04"),new Vector2(2.2f,0));Freeze(w);b.hp=1;int count=0;w.Exploded+=(point,radius)=>count++;a.hp=0;w.Tick();Assert.That(count,Is.EqualTo(2));Assert.False(a.Alive);Assert.False(b.Alive);w.Tick();Assert.That(count,Is.EqualTo(2));
    }
    [Test]public void BlastResistanceReducesExplosionDamageWithoutReducingKineticDamage()
    {
        var control=World();var protectedWorld=World();protectedWorld.Build.Add("C29");Freeze(control);Freeze(protectedWorld);float before=control.Entities[0].hp;
        control.QueueDamage(control.Entities[0],null,100,DamageKind.Explosive);protectedWorld.QueueDamage(protectedWorld.Entities[0],null,100,DamageKind.Explosive);control.Tick();protectedWorld.Tick();Assert.That(before-protectedWorld.Entities[0].hp,Is.EqualTo((before-control.Entities[0].hp)*.9f).Within(.001));
        float c=control.Entities[0].hp,p=protectedWorld.Entities[0].hp;control.QueueDamage(control.Entities[0],null,10,DamageKind.Kinetic);protectedWorld.QueueDamage(protectedWorld.Entities[0],null,10,DamageKind.Kinetic);control.Tick();protectedWorld.Tick();Assert.That(p-protectedWorld.Entities[0].hp,Is.EqualTo(c-control.Entities[0].hp).Within(.001));
    }
    [Test]public void StationingProvidesTenSecondsOfDefenseAndThirtyPercentMovement()
    {
        var w=World();w.Cards.Commands[0]=w.Config.Card("C30");Assert.True(w.CastCommand(0,Vector2.zero));Assert.IsNull(w.Cards.Commands[0]);Assert.That(w.Entities[0].stationedUntil,Is.EqualTo(10));float hp=w.Entities[0].hp;w.QueueDamage(w.Entities[0],null,100,DamageKind.Kinetic);w.SetMoveInput(Vector2.right);w.Tick();Assert.That(hp-w.Entities[0].hp,Is.EqualTo(CombatMath.Damage(100,DamageKind.Kinetic,true,35)*.3f).Within(.001));for(int i=0;i<10;i++)w.Tick();Assert.That(w.AnchorVelocity.magnitude,Is.EqualTo(.66f).Within(.001));
    }
    [Test]public void QuickRecruitAddsTheLeastNumerousOwnedRoleAndRespectsCapacity()
    {
        var w=World();w.Profile.commandLevels[11]=1;w.Cards.Commands[0]=w.Config.Card("C32");Assert.True(w.CastCommand(0,Vector2.zero));Assert.That(w.AllyCount,Is.EqualTo(7));Assert.That(w.Population,Is.EqualTo(7));Assert.That(w.Count(UnitKind.Medic),Is.EqualTo(2));Assert.That(w.Count(UnitKind.ArmorBreaker)+w.Count(UnitKind.Grenadier)+w.Count(UnitKind.Engineer),Is.Zero);
        while(w.Population<12)w.Spawn(w.Config.Unit("U01"),Vector2.zero);w.Cards.Commands[0]=w.Config.Card("C32");Assert.False(w.CastCommand(0,Vector2.zero));Assert.NotNull(w.Cards.Commands[0]);
    }
    [Test]public void ShieldDeathExplosionHurtsEnemiesButNotSurvivingFriends()
    {
        var w=World();w.Build.Add("C31");var shield=w.Entities[0];shield.position=shield.previousPosition=Vector2.zero;var enemy=w.Spawn(w.Config.Unit("E02"),new Vector2(.5f,0));Freeze(w);float enemyHp=enemy.hp,friendHp=w.Entities[1].hp;shield.hp=0;w.Tick();Assert.Less(enemy.hp,enemyHp);Assert.That(w.Entities[1].hp,Is.EqualTo(friendHp));
    }
    [Test]public void EnhancementAndCommandGrowthHaveSeparateCapsAndRemovedCardIsAbsent()
    {
        var w=World();Assert.IsNull(w.Config.Card("C07"));Assert.That(w.Build.Value("C08",0),Is.EqualTo(.075f).Within(.001));w.Profile.enhancementLevels[7]=61;Assert.That(w.Build.Value("C08",0),Is.EqualTo(.225f).Within(.001));w.Profile.commandLevels[1]=5;w.Cards.Commands[0]=w.Config.Card("C20");var unit=w.Entities[0];unit.hp=50;Assert.True(w.CastCommand(0,Vector2.zero));Assert.That(unit.hp,Is.EqualTo(99.5f).Within(.001));
    }
    [TestCase(0,2.4f)][TestCase(2,1.2f)]public void FirstTwoBossWarningsLastTwiceAsLong(int stage,float expected)
    {
        var w=World(stage);var boss=w.Spawn(w.Config.Unit("B01"),new Vector2(8,0));boss.recoveringUntil=0;boss.nextSkill=0;w.Tick();var warning=w.Hazards.Single(h=>h.active&&h.kind==HazardKind.Acid);Assert.That(warning.trigger-warning.start,Is.EqualTo(expected).Within(.001));
    }
    [Test]public void BossArtilleryKnocksUnitsIntoAnAirborneState()
    {
        var w=World();var boss=w.Spawn(w.Config.Unit("B02"),new Vector2(8,8));var unit=w.Entities[0];unit.position=unit.previousPosition=Vector2.zero;var hazard=w.Hazards[0];hazard.active=true;hazard.id=1;hazard.groupId=1;hazard.sourceSlot=boss.slot;hazard.sourceGeneration=boss.generation;hazard.kind=HazardKind.Artillery;hazard.geometry=new SkillGeometry{shape=SkillShape.Circle,origin=new Vector2(0,-.1f),radius=2};hazard.trigger=0;hazard.end=1;w.Tick();Assert.Greater(unit.knockedUntil,w.GameTime);var point=unit.position;w.Tick();Assert.Greater(unit.position.y,point.y);
    }
    [Test]public void LegacyFirstClearRepairsUnlockAndExpandsCommandArraysWithoutLosingGrowth()
    {
        var p=new LegionProfile{firstClearDiamondMask=1,commandLevels=new[]{0,1,0,0,0,0,1,1,0,3},commandFragments=new int[10],enhancementLevels=null};p.levels[0]=9;ProgressionRules.Migrate(p,DateTime.UtcNow);Assert.That(p.commandLevels.Length,Is.EqualTo(12));Assert.That(p.commandLevels[9],Is.EqualTo(3));Assert.That(p.stageStars[0]&1,Is.EqualTo(1));Assert.True(p.IsStageUnlocked(1));Assert.That(p.levels[0],Is.EqualTo(9));Assert.That(p.enhancementLevels.Length,Is.EqualTo(40));Assert.True(LegionMetaService.IsValid(p));
    }

    [Test]public void UpgradedDecoyKeepsItsHealthAndTwentyPercentLongerLifetime()
    {
        var w=World();w.Profile.commandLevels[8]=5;w.Cards.Commands[0]=w.Config.Card("C27");Assert.True(w.CastCommand(0,Vector2.one*2));var decoy=w.Entities.Single(x=>x.Alive&&x.isDecoy);Assert.That(decoy.expiry,Is.EqualTo(4.8f).Within(.001));for(int i=0;i<5;i++)w.Tick();Assert.That(decoy.maxHp,Is.EqualTo(12000).Within(.001));Assert.That(decoy.hp,Is.EqualTo(12000).Within(.001));Assert.That(w.AllyCount,Is.EqualTo(6));
    }
    [Test]public void UpgradedRallySpeedOnlyIncreasesByTwentyPercent()
    {
        var w=World();w.Profile.commandLevels[6]=5;w.Cards.Commands[0]=w.Config.Card("C25");Assert.True(w.CastCommand(0,Vector2.zero));w.SetMoveInput(Vector2.right);for(int i=0;i<10;i++)w.Tick();Assert.That(w.AnchorVelocity.magnitude,Is.EqualTo(2.2f*1.36f).Within(.001));
    }
    [Test]public void QuickRecruitTiesOnlyChooseAmongOwnedLeastNumerousRoles()
    {
        var w=World();w.Spawn(w.Config.Unit("U06"),Vector2.zero);w.Profile.commandLevels[11]=1;w.Cards.Commands[0]=w.Config.Card("C32");Assert.True(w.CastCommand(0,Vector2.zero));Assert.That(w.Count(UnitKind.Medic)+w.Count(UnitKind.Engineer),Is.EqualTo(3));Assert.That(w.Count(UnitKind.ArmorBreaker)+w.Count(UnitKind.Grenadier),Is.Zero);
    }
    [Test]public void VictoryUnlockAndNewProgressSurviveAtomicSaveRoundTrip()
    {
        string folder=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"legion-expansion-"+Guid.NewGuid().ToString("N"));string file=System.IO.Path.Combine(folder,"profile.json");
        try{var p=new LegionProfile();p.stageStars[0]=1;p.enhancementLevels[7]=18;p.adTickets=8;p.blindBoxes=2;AtomicJsonStore.Write(file,p);Assert.True(AtomicJsonStore.TryRead(file,out LegionProfile loaded,out bool recovered));ProgressionRules.Migrate(loaded,DateTime.UtcNow);Assert.False(recovered);Assert.True(loaded.IsStageUnlocked(1));Assert.That(loaded.enhancementLevels[7],Is.EqualTo(18));Assert.That(loaded.adTickets,Is.EqualTo(8));Assert.That(loaded.blindBoxes,Is.EqualTo(2));Assert.True(LegionMetaService.IsValid(loaded));}
        finally{if(System.IO.Directory.Exists(folder))System.IO.Directory.Delete(folder,true);}
    }
}
