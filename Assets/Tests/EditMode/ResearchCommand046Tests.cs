using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class ResearchCommand046Tests
{
    private const BindingFlags Flags=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
    private CombatWorld World(LegionProfile profile=null)
    {var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),profile??new LegionProfile(),0,99);w.StartRun();foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=100;return w;}
    [Test] public void RallyMovesWithoutInputAtDoubleSpeedAndStopsAtDestination()
    {
        var w=World();w.Profile.commandLevels[6]=5;w.Cards.Commands[0]=w.Config.Card("C25");
        Assert.True(w.CastCommand(0,new Vector2(4,0)));for(int i=0;i<10;i++)w.Tick();
        Assert.That(w.AnchorVelocity.magnitude,Is.EqualTo(4.4f).Within(.001));Assert.Greater(w.Anchor.x,1);Assert.True(w.IsRallying);
        for(int i=0;i<30;i++)w.Tick();Assert.False(w.IsRallying);Assert.That(w.Anchor,Is.EqualTo(new Vector2(4,0)));Assert.That(w.AnchorVelocity,Is.EqualTo(Vector2.zero));
    }
    [Test] public void RallyCanBeInterruptedByManualMovementAndDoesNotTeleportArmy()
    {
        var w=World();var unit=w.Entities[0];var before=unit.position;w.Cards.Commands[0]=w.Config.Card("C25");Assert.True(w.CastCommand(0,Vector2.right*6));
        Assert.That(unit.position,Is.EqualTo(before));w.Tick();w.SetMoveInput(Vector2.up);Assert.False(w.IsRallying);for(int i=0;i<10;i++)w.Tick();Assert.That(w.AnchorVelocity,Is.EqualTo(Vector2.up*2.2f));
    }
    [Test] public void RallyMovesDirectlyAcrossFormerObstacleLocations()
    {
        var w=World();var destination=new Vector2(16,-12);w.Cards.Commands[0]=w.Config.Card("C25");Assert.True(w.CastCommand(0,destination));
        var move=typeof(CombatWorld).GetMethod("MoveAnchor",Flags);for(int i=0;i<200&&w.IsRallying;i++){move.Invoke(w,new object[]{.05f});Assert.That(w.SafePosition(w.Anchor),Is.EqualTo(w.Anchor));}
        Assert.False(w.IsRallying);Assert.That(w.Anchor,Is.EqualTo(destination));
    }
    [Test] public void EmergencyHealingUsesFifteenPercentAndCorrectUnitType()
    {
        var w=World();var bio=w.Entities[0];var machine=w.Spawn(w.Config.Unit("U06"),bio.position);bio.hp=bio.maxHp*.2f;machine.hp=machine.maxHp*.2f;
        w.Cards.Commands[0]=w.Config.Card("C20");Assert.True(w.CastCommand(0,bio.position));Assert.That(bio.hp/bio.maxHp,Is.EqualTo(.35f).Within(.001));Assert.That(machine.hp/machine.maxHp,Is.EqualTo(.2f).Within(.001));
        w.Cards.Commands[0]=w.Config.Card("C21");Assert.True(w.CastCommand(0,bio.position));Assert.That(machine.hp/machine.maxHp,Is.EqualTo(.35f).Within(.001));Assert.That(bio.hp/bio.maxHp,Is.EqualTo(.35f).Within(.001));
    }
    [Test] public void HealingRayHealsBiologicalAndMechanicalUnitsForThirtySecondsAndDoesNotStack()
    {
        var w=World();w.Profile.commandLevels[13]=1;var machine=w.Spawn(w.Config.Unit("U06"),Vector2.zero);
        foreach(var u in w.Entities)if(u.Alive&&!u.IsEnemy){u.maxHp=1000;u.hp=1;}
        w.Cards.Commands[0]=w.Config.Card("C38");Assert.True(w.CastCommand(0,Vector2.zero));w.Cards.Commands[0]=w.Config.Card("C38");Assert.True(w.CastCommand(0,Vector2.zero));
        float total=0;w.Healed+=(a,b)=>total++;var tick=typeof(CombatWorld).GetMethod("HealingRayTick",Flags);var clock=typeof(CombatWorld).GetField("clock",Flags);
        for(int i=1;i<=600;i++){clock.SetValue(w,i*.05);tick.Invoke(w,new object[]{.05f});}
        float expected=1+w.Config.Unit("U02").hp*1.5f;Assert.That(w.Entities[0].hp,Is.EqualTo(expected).Within(.01));Assert.That(machine.hp,Is.EqualTo(expected).Within(.01));Assert.Greater(total,0);
        clock.SetValue(w,30.05);tick.Invoke(w,new object[]{.05f});Assert.That(machine.hp,Is.EqualTo(expected).Within(.01));
    }
    [Test] public void InitialRecruitChoicesAreCommonSingleUnitOnlyAndDoNotConsumeExperience()
    {
        var w=World(new LegionProfile{initialUnitBonus=2});Assert.True(w.IsChoosing);Assert.True(w.Cards.IsInitialRecruit);Assert.False(w.Cards.Roll());
        for(int i=0;i<2;i++){foreach(var offer in w.Cards.Offers){Assert.That(offer.definition.category,Is.EqualTo(CardCategory.Recruit));Assert.That(offer.rarity,Is.EqualTo(CardRarity.Common));Assert.That(offer.Quantity,Is.EqualTo(1));Assert.That(offer.definition.requiredUnit,Is.Not.EqualTo("U07"));}int token=w.Cards.Offers[0].instanceId;Assert.True(w.Cards.Choose(0,token));Assert.False(w.Cards.Choose(0,token));}
        Assert.That(w.AllyCount,Is.EqualTo(8));Assert.False(w.IsChoosing);Assert.That(w.Level,Is.EqualTo(1));Assert.That(w.Experience,Is.Zero);Assert.That(w.GameTime,Is.Zero);
    }
    [Test] public void InitialRecruitQueueSkipsWhenPopulationFull()
    {
        var w=World(new LegionProfile{initialUnitBonus=5});while(w.Population<w.Build.PopulationCap)w.Spawn(w.Config.Unit("U01"),Vector2.zero);
        w.CompleteChoice();Assert.False(w.IsChoosing);Assert.That(w.Population,Is.EqualTo(w.Build.PopulationCap));
    }
    [Test] public void NewGrowthSurvivesJsonAndOldCommandGrowthKeepsIndices()
    {
        var p=new LegionProfile{technology=4,armorTechnology=3,initialUnitBonus=2,commandLevels=new[]{0,1,0,0,0,0,2,1,0,0,0,0,5}};
        var loaded=JsonUtility.FromJson<LegionProfile>(JsonUtility.ToJson(p));ProgressionRules.EnsureFields(loaded);Assert.That(loaded.CommandLevel("C35"),Is.EqualTo(5));Assert.That(loaded.CommandLevel("C38"),Is.Zero);Assert.True(LegionMetaService.IsValid(loaded));
        loaded.initialUnitBonus=0;var w=World(loaded);Assert.That(w.Entities[0].armor,Is.EqualTo(w.Entities[0].definition.armor+6));
    }
}
