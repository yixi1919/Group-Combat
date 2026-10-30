using System;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class CombatPresentationTests
{
    private CombatWorld World(LegionProfile p=null){var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),p??new LegionProfile(),8,919);w.StartRun();foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=10000;return w;}
    [Test]public void ContactEnemyWaitsHalfSecondBeforeResumingPursuit()
    {
        var w=World();var ally=w.Entities[0];var e=w.Spawn(w.Config.Unit("E01"),ally.position+Vector2.right*.5f);e.nextAcquire=e.nextAttack=0;w.Tick();var start=e.position;ally.position+=Vector2.left*2;
        for(int i=0;i<9;i++){w.Tick();Assert.That(e.position,Is.EqualTo(start));}for(int i=0;i<3;i++)w.Tick();Assert.Greater((e.position-start).sqrMagnitude,.0001f);
    }
    [Test]public void LegacySixRoleSaveKeepsProgressAndAddsBladeAtLevelOne()
    {
        var p=new LegionProfile{levels=new[]{3,4,5,6,7,8},stars=new[]{1,2,3,4,5,1},fragmentTenths=new[]{10,20,30,40,50,60}};ProgressionRules.EnsureFields(p);
        Assert.That(p.levels,Is.EqualTo(new[]{3,4,5,6,7,8,1}));Assert.That(p.stars[6],Is.EqualTo(1));Assert.That(p.fragmentTenths[6],Is.Zero);Assert.True(LegionMetaService.IsValid(p));
    }
    [Test]public void BladeIsAlliedMeleeAndFuryUnlocksAtThirtyThree()
    {
        var w=World();var d=w.Config.Unit("U07");Assert.False(d.IsEnemy);Assert.False(d.IsRanged);Assert.Less(d.hp,w.Config.Unit("U01").hp);Assert.Less(d.armor,w.Config.Unit("U01").armor);Assert.Greater(d.attack,w.Config.Unit("U01").attack);
        w.Spawn(d,Vector2.zero);Assert.False(w.Cards.CanApply(w.Config.Card("C37")));w.Profile.levels[6]=33;Assert.True(w.Cards.CanApply(w.Config.Card("C37")));Assert.That(StatResolver.BladeGrowth(UnitKind.Blade,32),Is.EqualTo(1));Assert.Greater(StatResolver.BladeGrowth(UnitKind.Blade,60),3);
        w.Build.Add("C37");Assert.False(w.Cards.CanApply(w.Config.Card("C37")));
    }
    [Test]public void FuryStacksOnConsecutiveMeleeAndClearsAfterTwoSecondsIdle()
    {
        var p=new LegionProfile();p.levels[6]=33;var w=World(p);var b=w.Spawn(w.Config.Unit("U07"),Vector2.zero);w.Build.Add("C37");var e=w.Spawn(w.Config.Unit("E02"),new Vector2(.5f,0));e.hp=e.maxHp=100000;e.frozenUntil=10000;b.nextAcquire=b.nextAttack=0;
        for(int i=0;i<55;i++)w.Tick();Assert.GreaterOrEqual(b.furyStacks,2);e.position=new Vector2(50,50);b.frozenUntil=10000;for(int i=0;i<45;i++)w.Tick();Assert.That(b.furyStacks,Is.Zero);
    }
}
