using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class SquadCombatTests
{
    private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    private CombatWorld World(){var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(c,new LegionProfile(),3,829);w.StartRun();return w;}
    private void Freeze(CombatWorld w){foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=100;}
    private Vector2 Seat(CombatWorld w,UnitRuntime u)=>(Vector2)typeof(CombatWorld).GetMethod("FormationPosition",Flags).Invoke(w,new object[]{u});
    [TestCase("E01")][TestCase("E02")][TestCase("E05")][TestCase("B01")][TestCase("B02")]
    public void MeleeEnemiesHoldInAttackRangeDespiteCrowdingAndResumeWhenTargetLeaves(string id)
    {
        var w=World();Freeze(w);var target=w.Entities[0];target.position=target.previousPosition=Vector2.zero;
        foreach(var u in w.Entities)if(u.Alive&&u!=target)u.position=u.previousPosition=new Vector2(40+u.slot,40);
        var enemy=w.Spawn(w.Config.Unit(id),new Vector2(.7f,0));enemy.nextAttack=0;enemy.nextSkill=enemy.nextSecondary=100;enemy.recoveringUntil=0;
        var neighbor=w.Spawn(w.Config.Unit("E02"),new Vector2(.69f,0));neighbor.frozenUntil=100;
        enemy.targetSlot=target.slot;enemy.targetGeneration=target.generation;enemy.nextAcquire=100;
        Vector2 point=enemy.position;float hp=target.hp;w.Tick();Assert.Less(target.hp,hp);
        enemy.nextAttack=100;for(int i=0;i<8;i++)w.Tick();Assert.That(enemy.position,Is.EqualTo(point));
        target.position=target.previousPosition=new Vector2(-2,0);neighbor.position=neighbor.previousPosition=new Vector2(20,20);
        if(!enemy.IsBoss){w.Tick();Assert.That(enemy.position,Is.EqualTo(point));for(int i=0;i<10;i++)w.Tick();}else w.Tick();Assert.Less(enemy.position.x,point.x);
    }
    [Test]public void FormationHasNoKindOrHeadingBiasAndCompactsAfterCasualties()
    {
        var w=World();var units=w.Entities.Where(u=>u.Alive&&!u.IsEnemy).ToArray();var positions=units.Select(u=>Seat(w,u)).ToArray();
        typeof(CombatWorld).GetProperty("Heading",Flags).GetSetMethod(true).Invoke(w,new object[]{Vector2.left});
        for(int i=0;i<units.Length;i++)Assert.That(Seat(w,units[i]),Is.EqualTo(positions[i]));
        var definition=units[0].definition;units[0].definition=w.Config.Unit("U05");Assert.That(Seat(w,units[0]),Is.EqualTo(positions[0]));units[0].definition=definition;
        var ordered=units.OrderBy(u=>u.formationSeat).ToArray();float outerRadius=(Seat(w,ordered[5])-w.Anchor).magnitude;ordered[0].hp=ordered[1].hp=0;Assert.Less((Seat(w,ordered[5])-w.Anchor).magnitude,outerRadius);
        Assert.That(w.Config.Unit("U01").speed,Is.EqualTo(3.3f));Assert.That(w.Config.Unit("U02").speed,Is.EqualTo(2.6f));Assert.That(w.Config.Unit("U03").speed,Is.EqualTo(2.5f));Assert.That(w.Config.Unit("U04").speed,Is.EqualTo(2.25f));Assert.That(w.Config.Unit("U06").speed,Is.EqualTo(2.35f));
    }
    [Test]public void OpeningShieldsOccupyOutermostSeatsWithoutDirectionalRows()
    {
        var w=World();var friends=w.Entities.Where(u=>u.Alive&&!u.IsEnemy).ToArray();
        float innerMax=friends.Where(u=>u.definition.kind!=UnitKind.Shield).Max(u=>(u.position-w.Anchor).magnitude);
        foreach(var shield in friends.Where(u=>u.definition.kind==UnitKind.Shield))Assert.Greater((shield.position-w.Anchor).magnitude,innerMax);
        Assert.That(friends.Select(u=>u.formationSeat).Distinct().Count(),Is.EqualTo(6));
        Assert.Greater(w.Config.Unit("U01").speed-w.Config.Unit("U02").speed,.6f);
        Assert.Greater(w.Config.Unit("U05").speed,w.Config.Unit("U04").speed);
    }
    [Test]public void ShieldLeashExpandsWithPopulationAndUsesActualSquadCenter()
    {
        var w=World();float small=w.ShieldLeashRadius;w.Build.extraPopulation=48;
        for(int i=0;i<54;i++)w.Spawn(w.Config.Unit("U02"),new Vector2(10,0));Freeze(w);w.Tick();
        Assert.That(w.AllyCount,Is.EqualTo(60));Assert.Greater(w.ShieldLeashRadius,small+1);Assert.Greater(w.SquadCenter.x,8);
        Assert.That(w.SquadRadius,Is.EqualTo(CombatWorld.FormationSpacing*Mathf.Sqrt(60)).Within(.001));
        var shield=w.Entities[0];shield.frozenUntil=0;shield.position=shield.previousPosition=w.SquadCenter;
        var enemy=w.Spawn(w.Config.Unit("E01"),w.SquadCenter+Vector2.up*(w.ShieldLeashRadius+5));enemy.frozenUntil=100;
        shield.targetSlot=enemy.slot;shield.targetGeneration=enemy.generation;shield.targetLockedUntil=100;shield.nextAcquire=0;w.Tick();Assert.That(shield.targetSlot,Is.Not.EqualTo(enemy.slot));
    }
    [Test]public void ProtectionFieldIsFixedTenPercentAndDoesNotStack()
    {
        var w=World();Freeze(w);var target=w.Entities[2];target.position=target.previousPosition=Vector2.zero;
        w.Entities[0].position=w.Entities[0].previousPosition=Vector2.right*.5f;w.Entities[1].position=w.Entities[1].previousPosition=Vector2.left*.5f;
        Assert.False(w.HasProtectionField(target));w.Build.Add("C33");w.Profile.enhancementLevels[32]=61;Assert.That(w.Build.Value("C33",0),Is.EqualTo(.1f));
        float hp=target.hp;w.QueueDamage(target,null,20,DamageKind.Kinetic);w.Tick();Assert.That(hp-target.hp,Is.EqualTo(CombatMath.Damage(20,DamageKind.Kinetic,false,target.armor)*.9f).Within(.001));
        w.Entities[0].hp=0;w.Entities[1].position=w.Entities[1].previousPosition=Vector2.right*.9f;
        Assert.False(w.HasProtectionField(target));hp=target.hp;w.QueueDamage(target,null,20,DamageKind.Kinetic);w.Tick();Assert.That(hp-target.hp,Is.EqualTo(CombatMath.Damage(20,DamageKind.Kinetic,false,target.armor)).Within(.001));
        Assert.False(w.HasProtectionField(w.Entities[1]));
    }
    [Test]public void ProtectionFieldCanOnlyBeSelectedOnceAndDisappearsFromDrafts()
    {
        var w=World();var card=w.Config.Card("C33");Assert.That(card.maxStacks,Is.EqualTo(1));Assert.True(w.Cards.CanApply(card));
        var offer=new CardOffer(card,card.id,1);w.ApplyCard(offer);Assert.False(w.Cards.CanApply(card));w.ApplyCard(offer);Assert.That(w.Build.Stack(card.id),Is.EqualTo(1));
        for(int i=0;i<100;i++){w.Cards.Draw(false);Assert.False(w.Cards.Offers.Any(o=>o.id=="C33"));}
        foreach(var u in w.Entities)if(u.Alive&&u.definition.kind==UnitKind.Shield)u.hp=0;
        w.Tick();Assert.False(w.HasProtectionField(w.Entities[2]));
    }
}
