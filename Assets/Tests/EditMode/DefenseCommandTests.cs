using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class DefenseCommandTests
{
    private const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
    private CombatWorld World(){var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),3,93);w.StartRun();return w;}
    private void Freeze(CombatWorld w){foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=100;}
    [TestCase(1f,0f)][TestCase(-1f,0f)][TestCase(0f,1f)][TestCase(0f,-1f)]
    public void ShieldAttacksEnemiesFromAnyDirectionWithoutAdvancing(float x,float y)
    {
        var w=World();Freeze(w);var shield=w.Entities[0];shield.frozenUntil=0;shield.nextAttack=0;
        var point=shield.position;var enemy=w.Spawn(w.Config.Unit("E02"),point+new Vector2(x,y)*.7f);enemy.frozenUntil=100;float hp=enemy.hp;
        w.Tick();Assert.That(shield.position,Is.EqualTo(point));Assert.Less(enemy.hp,hp);
    }
    [Test]public void BaitRedirectsRangedEnemiesToShieldsAndStillRespectsProjectionDecoys()
    {
        var w=World();Freeze(w);var shield=w.Entities[0];shield.position=shield.previousPosition=Vector2.zero;
        foreach(var u in w.Entities)if(u.Alive&&u!=shield)u.position=u.previousPosition=new Vector2(50+u.slot,50);
        var rifle=w.Entities[2];rifle.position=rifle.previousPosition=new Vector2(3,0);
        var enemy=w.Spawn(w.Config.Unit("E03"),new Vector2(4,0));enemy.nextAttack=100;enemy.nextAcquire=0;w.Tick();Assert.That(enemy.targetSlot,Is.EqualTo(rifle.slot));
        w.ApplyCard(new CardOffer(w.Config.Card("C34"),"C34",1));enemy.nextAcquire=0;w.Tick();Assert.That(enemy.targetSlot,Is.EqualTo(shield.slot));Assert.False(w.Cards.CanApply(w.Config.Card("C34")));
        w.Cards.Commands[0]=w.Config.Card("C27");Assert.True(w.CastCommand(0,new Vector2(2,0)));enemy.nextAcquire=0;w.Tick();Assert.True(w.Entities[enemy.targetSlot].isDecoy);
    }
    [Test]public void FocusFireExtendsSniperRangePrioritizesDangerAndExpires()
    {
        var w=World();w.Build.extraPopulation=48;Freeze(w);foreach(var u in w.Entities)if(u.Alive)u.position=u.previousPosition=new Vector2(50+u.slot,50);
        var sniper=w.Spawn(w.Config.Unit("U03"),Vector2.zero);sniper.nextAttack=100;sniper.nextAcquire=0;
        var heavy=w.Spawn(w.Config.Unit("E02"),new Vector2(2,0));var bomber=w.Spawn(w.Config.Unit("E04"),new Vector2(7,0));var drone=w.Spawn(w.Config.Unit("E05"),new Vector2(8,0));heavy.frozenUntil=bomber.frozenUntil=drone.frozenUntil=100;
        w.Tick();Assert.That(sniper.targetSlot,Is.EqualTo(heavy.slot));Assert.That(sniper.range,Is.EqualTo(6));
        w.Profile.commandLevels[12]=1;Assert.True(w.Cards.CanApply(w.Config.Card("C35")));w.Cards.Commands[0]=w.Config.Card("C35");Assert.True(w.CastCommand(0,Vector2.zero));Assert.That(sniper.range,Is.EqualTo(9));w.Tick();Assert.That(sniper.targetSlot,Is.EqualTo(bomber.slot));
        bomber.position=bomber.previousPosition=new Vector2(50,50);sniper.nextAcquire=0;w.Tick();Assert.That(sniper.targetSlot,Is.EqualTo(drone.slot));
        typeof(CombatWorld).GetField("clock",Flags).SetValue(w,(double)sniper.focusUntil+.1);sniper.nextAcquire=0;w.Tick();Assert.That(sniper.range,Is.EqualTo(6));Assert.That(sniper.targetSlot,Is.EqualTo(heavy.slot));
    }
    [Test]public void FocusFireWithoutSnipersDoesNotConsumeCardAndCapsGrowthAtTwentyPercent()
    {
        var w=World();w.Profile.commandLevels[12]=5;w.Cards.Commands[0]=w.Config.Card("C35");Assert.False(w.CastCommand(0,Vector2.zero));Assert.NotNull(w.Cards.Commands[0]);
        var sniper=w.Spawn(w.Config.Unit("U03"),Vector2.zero);Assert.True(w.CastCommand(0,Vector2.zero));Assert.That(sniper.range,Is.EqualTo(9.6f).Within(.001));Assert.That(sniper.focusUntil,Is.EqualTo(9.6f).Within(.001));
    }
    [Test]public void ExistingTwelveCommandSaveMigratesWithoutLosingGrowth()
    {
        var p=new LegionProfile{commandLevels=new int[12],commandFragments=new int[12]};p.commandLevels[9]=5;p.commandFragments[11]=75;p.levels[0]=17;
        ProgressionRules.Migrate(p,DateTime.UtcNow);Assert.That(p.commandLevels.Length,Is.EqualTo(ProgressionRules.CommandCount));Assert.That(p.commandLevels[9],Is.EqualTo(5));Assert.That(p.commandFragments[11],Is.EqualTo(75));Assert.That(p.commandLevels[12],Is.Zero);Assert.That(p.levels[0],Is.EqualTo(17));Assert.True(LegionMetaService.IsValid(p));
        Assert.That(ProgressionRules.CommandId(12),Is.EqualTo("C35"));Assert.That(ProgressionRules.CommandIndex("C35"),Is.EqualTo(12));
    }
    [Test]public void SmallFootDisksAllowCloserPackingAndCompactFormation()
    {
        var w=World();Freeze(w);var a=w.Entities[0];var b=w.Entities[1];a.frozenUntil=0;
        a.position=a.previousPosition=(Vector2)typeof(CombatWorld).GetMethod("FormationPosition",Flags).Invoke(w,new object[]{a});b.position=b.previousPosition=a.position+Vector2.right*.32f;
        Vector2 point=a.position;w.Tick();Assert.That(a.position,Is.EqualTo(point));Assert.That(a.FootRadius,Is.EqualTo(.13f));Assert.Less(w.SquadRadius,1);
    }
    [TestCase(false)][TestCase(true)]public void KilledAndNaturalBombersBothUseTenfoldBlastDamage(bool natural)
    {
        var w=World();Freeze(w);foreach(var u in w.Entities)if(u.Alive)u.position=u.previousPosition=new Vector2(50+u.slot,50);
        var target=w.Entities[0];target.position=target.previousPosition=new Vector2(.6f,0);var bomber=w.Spawn(w.Config.Unit("E04"),Vector2.zero);bomber.isArmed=true;
        float before=target.hp,attack=bomber.attack;
        if(natural){var h=w.Hazards[0];h.active=true;h.kind=HazardKind.Bomber;h.sourceSlot=bomber.slot;h.sourceGeneration=bomber.generation;h.trigger=0;h.end=1;}
        else w.QueueDamage(bomber,target,10000,DamageKind.Piercing);
        w.Tick();float expected=CombatMath.Damage(attack*10*CombatWorld.ExplosionFalloff(.6f,CombatWorld.BomberExplosionRadius),DamageKind.Explosive,true,target.armor);
        Assert.That(before-target.hp,Is.EqualTo(expected).Within(.001));Assert.False(bomber.Alive);
    }
}

