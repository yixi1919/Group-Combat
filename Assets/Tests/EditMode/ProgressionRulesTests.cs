using System;
using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class ProgressionRulesTests
{
    private readonly DateTime now=new DateTime(2026,10,20,4,0,0,DateTimeKind.Utc);
    [Test]public void StaminaRecoversOfflineWithRemainderAndCap()
    {
        var p=new LegionProfile();ProgressionRules.Refresh(p,now);Assert.True(ProgressionRules.ConsumeStamina(p,10,now));ProgressionRules.Refresh(p,now.AddMinutes(15));Assert.That(p.stamina,Is.EqualTo(92));Assert.That(ProgressionRules.RegenRemaining(p),Is.EqualTo(180));
        ProgressionRules.Refresh(p,now.AddDays(1));Assert.That(p.stamina,Is.EqualTo(100));Assert.True(ProgressionRules.ConsumeStamina(p,10,now.AddDays(1)));ProgressionRules.Refresh(p,now.AddDays(1).AddMinutes(5));Assert.That(p.stamina,Is.EqualTo(90));
    }
    [Test]public void RollbackCannotRegenerateStaminaOrResetTaskClaims()
    {var p=new LegionProfile();ProgressionRules.Refresh(p,now);ProgressionRules.ConsumeStamina(p,100,now);p.dailyProgress[0]=1;p.dailyClaimed[0]=true;p.dailyChestMask=1;p.weeklyChestMask=1;ProgressionRules.Refresh(p,now.AddDays(-3));Assert.That(p.stamina,Is.Zero);Assert.True(p.dailyClaimed[0]);Assert.That(p.dailyChestMask,Is.EqualTo(1));Assert.That(p.weeklyChestMask,Is.EqualTo(1));}
    [Test]public void NewDayResetsDailyButKeepsWeekAndMondayResetsWeek()
    {var p=new LegionProfile();ProgressionRules.Refresh(p,now);p.dailyActivity=80;p.weeklyActivity=200;p.dailyClaimed[0]=true;p.weeklyChestMask=1;ProgressionRules.Refresh(p,now.AddDays(1));Assert.That(p.dailyActivity,Is.Zero);Assert.False(p.dailyClaimed[0]);Assert.That(p.weeklyActivity,Is.EqualTo(200));ProgressionRules.Refresh(p,now.AddDays(7));Assert.That(p.weeklyActivity,Is.Zero);Assert.That(p.weeklyChestMask,Is.Zero);}
    [Test]public void LegacyProfileMigratesOnceWithoutLosingProgress()
    {var p=new LegionProfile{schemaVersion=1,coins=321,commandLevels=null,dailyProgress=null};p.stageStars[0]=7;p.levels[1]=8;ProgressionRules.Migrate(p,now);Assert.True(LegionMetaService.IsValid(p));Assert.That(p.coins,Is.EqualTo(321));Assert.That(p.levels[1],Is.EqualTo(8));Assert.That(p.diamonds,Is.EqualTo(30));Assert.That(p.commandSlots,Is.EqualTo(3));Assert.That(p.cameraSize,Is.EqualTo(4.8f));ProgressionRules.Migrate(p,now);Assert.That(p.diamonds,Is.EqualTo(30));Assert.That(p.commandLevels.Count(x=>x>0),Is.EqualTo(3));}
    [Test]public void LowPopulationKeepsRecruitmentOnOrdinarySlotsAndFiltersLockedCommands()
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),0,234);w.StartRun();
        for(int i=0;i<200;i++){w.Cards.Draw(false);if(w.Cards.Offers[0].rarity!=CardRarity.Legendary)Assert.That(w.Cards.Offers[0].definition.category,Is.EqualTo(CardCategory.Recruit));foreach(var offer in w.Cards.Offers)if(offer.definition!=null&&offer.definition.category==CardCategory.Command)Assert.Greater(w.Profile.CommandLevel(offer.id),0);}
        Assert.That(w.Cards.Commands.Length,Is.EqualTo(8));Assert.That(w.Cards.CommandCapacity,Is.EqualTo(3));
    }
    [Test]public void RifleWindupUsesCapturedTargetEvenWhenAcquisitionClearsTarget()
    {var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),0,2);w.StartRun();var enemy=w.Spawn(c.Unit("E02"),new Vector2(4,0));var rifle=w.Entities[2];rifle.windingUp=true;rifle.windupEnds=0;rifle.windupTargetSlot=enemy.slot;rifle.windupTargetGeneration=enemy.generation;rifle.targetSlot=-1;Assert.DoesNotThrow(()=>w.Tick());Assert.False(rifle.windingUp);}
    [Test]public void NineInitialUnitsFuseIntoThirdTierOnlyInsideCircle()
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),0,14);w.StartRun();w.Build.extraPopulation=48;
        foreach(var u in w.Entities)if(u.Alive&&u.definition.kind==UnitKind.Shield){u.position=Vector2.zero;}
        for(int i=0;i<7;i++)w.Spawn(c.Unit("U01"),Vector2.zero);
        for(int i=0;i<3;i++){w.Cards.Commands[0]=c.Card("C26");Assert.True(w.CastCommand(0,Vector2.zero));}
        Assert.That(w.Entities.Count(x=>x.Alive&&x.definition.kind==UnitKind.Shield&&x.fusion==2),Is.EqualTo(3));
        w.Cards.Commands[0]=c.Card("C26");Assert.False(w.CastCommand(0,new Vector2(25,25)));Assert.NotNull(w.Cards.Commands[0]);Assert.True(w.CastCommand(0,Vector2.zero));
        var third=w.Entities.Single(x=>x.Alive&&x.definition.kind==UnitKind.Shield);Assert.That(third.fusion,Is.EqualTo(3));Assert.That(third.attack,Is.EqualTo(c.Unit("U01").attack*2));Assert.That(third.population,Is.EqualTo(1));Assert.That(w.Population,Is.EqualTo(5));
    }
    [Test]public void EighthCommandSlotCanCastUnlockedBombardment()
    {var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var p=new LegionProfile{commandSlots=8};p.commandLevels[9]=1;var w=new CombatWorld(c,p,0,7);w.StartRun();var enemy=w.Spawn(c.Unit("E02"),new Vector2(2,0));w.Cards.Commands[7]=c.Card("C28");Assert.True(w.CastCommand(7,enemy.position));Assert.IsNull(w.Cards.Commands[7]);w.Tick();Assert.False(enemy.Alive);Assert.False(w.CastCommand(8,Vector2.zero));}
    [TestCase(0,123,0,BattleOutcome.Defeat)][TestCase(0,234,2,BattleOutcome.Victory)][TestCase(1,345,0,BattleOutcome.Victory)][TestCase(1,456,2,BattleOutcome.Defeat)]
    public void FirstTwoStagesHaveRecordedOutcomesWithNoGrowthNoMovementNoCommands(int stage,int seed,int choice,BattleOutcome expected)
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),stage,(uint)seed);w.StartRun();
        for(int tick=0;tick<14000&&w.Outcome==BattleOutcome.Running;tick++)
        {if(w.IsChoosing){if(w.Cards.PendingRecruit!=null)w.Cards.ChooseRecruitUnit(0,w.Cards.PendingRecruit.instanceId);else if(w.Cards.PendingCommand!=null)w.Cards.ResolveReplacement(-1);else if(w.IsShopping){for(int j=0;j<3;j++){int slot=(j+choice)%3;if(w.Cards.PendingRecruit!=null)w.Cards.ChooseRecruitUnit(0,w.Cards.PendingRecruit.instanceId);else w.Cards.Choose(slot);}if(w.Cards.PendingRecruit==null)w.LeaveShop();}else w.Cards.Choose(choice);}else w.Tick();}
        TestContext.WriteLine("stage="+(stage+1)+" seed="+seed+" choice="+choice+" outcome="+w.Outcome+" time="+w.GameTime+" allies="+w.AllyCount+" kills="+w.Kills);
        Assert.That(w.Outcome,Is.EqualTo(expected));
    }

    [TestCase(0)][TestCase(1)]public void OnlyRecruitmentChoiceAddsSoldiersAfterInitialFormation(int stage)
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),stage,17);w.StartRun();int spawned=0;
        w.Spawned+=u=>{if(!u.IsEnemy&&!u.isDecoy)spawned++;};
        while(w.GameTime<180&&w.Outcome==BattleOutcome.Running){if(w.IsChoosing){w.CompleteChoice();continue;}foreach(var u in w.Entities)if(u.Alive&&!u.IsEnemy)u.hp=u.maxHp;w.Tick();}
        Assert.That(spawned,Is.Zero);Assert.That(w.Stage.budgetScale,Is.EqualTo(1));
        w.ApplyCard(new CardOffer(c.Card("C02"),"C02",99,CardRarity.Common));Assert.That(spawned,Is.EqualTo(1));
    }
    [Test]public void TutorialDamageTakenMultiplierOnlyAmplifiesEnemyDamage()
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),0,19);w.StartRun();var enemy=w.Spawn(c.Unit("E02"),new Vector2(5,0));var ally=w.Entities[0];float eh=enemy.hp,ah=ally.hp;
        w.QueueDamage(enemy,ally,4,DamageKind.Kinetic);w.QueueDamage(ally,enemy,4,DamageKind.Kinetic);w.Tick();
        Assert.That(eh-enemy.hp,Is.EqualTo(CombatMath.Damage(4,DamageKind.Kinetic,true,enemy.armor)).Within(.001));Assert.That(ah-ally.hp,Is.EqualTo(CombatMath.Damage(4,DamageKind.Kinetic,true,ally.armor)).Within(.001));
    }
    [Test]public void FormationSeatsAreUniqueAndIdleArmySettlesWithoutJitter()
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),0,29);w.StartRun();
        typeof(CombatWorld).GetField("nextSpawn",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(w,float.MaxValue);
        foreach(var u in w.Entities)if(u.Alive)u.position=u.previousPosition=Vector2.zero;
        Assert.That(w.Entities.Where(x=>x.Alive).Select(x=>x.formationSeat).Distinct().Count(),Is.EqualTo(6));
        for(int i=0;i<400;i++)w.Tick();float travel=0;
        for(int i=0;i<200;i++){w.Tick();foreach(var u in w.Entities)if(u.Alive)travel+=Vector2.Distance(u.position,u.previousPosition);}
        Assert.That(travel,Is.LessThan(.1f),"Idle army should settle instead of repeatedly overshooting its formation.");
    }

    [Test]public void NewPacingKeepsFractionalHalfExperienceAndIncreasesAllWaveBudgets()
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));
        float[] xp={1,2.5f,1.5f,2,3,30,50};for(int i=0;i<7;i++)Assert.That(((EnemyDefinitionSO)c.Data.units[6+i]).experience,Is.EqualTo(xp[i]));
        Assert.That(c.Data.waves[0].budget,Is.EqualTo(57.6f).Within(.001));Assert.That(c.Data.stages[1].enemyDamageTakenMultiplier,Is.EqualTo(1f));
        var w=new CombatWorld(c,new LegionProfile(),0,19);w.StartRun();var enemy=w.Spawn(c.Unit("E02"),new Vector2(20,20));enemy.hp=0;w.Tick();Assert.That(w.Experience,Is.EqualTo(1.25f));
    }
    [Test]public void AllEnemyKindsGiveHalfExperienceAndSmallRewardsAccumulate()
    {
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));string[] ids={"E01","E02","E03","E04","E05","E06","B01","B02"};float[] rewards={.5f,1.25f,.75f,1f,1.5f,1.8f,15f,25f};
        for(int i=0;i<ids.Length;i++){var world=new CombatWorld(config,new LegionProfile(),8,19);world.StartRun();world.Spawn(config.Unit(ids[i]),new Vector2(20,20)).hp=0;world.Tick();float total=world.Experience;for(int level=1;level<world.Level;level++)total+=CombatMath.ExperienceNeeded(level);Assert.That(total,Is.EqualTo(rewards[i]).Within(.0001f),ids[i]);}
        var w=new CombatWorld(config,new LegionProfile(),0,19);w.StartRun();w.Spawn(config.Unit("E01"),new Vector2(20,20)).hp=0;w.Tick();Assert.That(w.Experience,Is.EqualTo(.5f));w.Spawn(config.Unit("E01"),new Vector2(20,20)).hp=0;w.Tick();Assert.That(w.Experience,Is.EqualTo(1f));
        var summon=new CombatWorld(config,new LegionProfile(),0,19);summon.StartRun();summon.Spawn(config.Unit("E01"),new Vector2(20,20),summoned:true).hp=0;summon.Tick();Assert.That(summon.Experience,Is.Zero);
    }
    [Test]public void TwentySixEarlySelectionsNowProduceFiftyTwoLarvae()
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),0,19);w.StartRun();
        typeof(CombatWorld).GetProperty("Budget").GetSetMethod(true).Invoke(w,new object[]{100f});w.Tick();
        Assert.That(w.EnemyCount,Is.EqualTo(52));
    }
}
