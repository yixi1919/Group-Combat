using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class MedicAndOpening049Tests
{
    private const BindingFlags Flags=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
    private CombatWorld World(int bonus=0,uint seed=1){var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile{initialUnitBonus=bonus},0,seed);w.StartRun();return w;}
    [Test]public void MedicPrefersLowestPercentageEvenIfFurtherAwayAndRetargetsAtHealTime()
    {
        var w=World();var medic=w.Entities.First(u=>u.Alive&&u.definition.kind==UnitKind.Medic);foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=100;
        medic.frozenUntil=0;medic.position=medic.previousPosition=Vector2.zero;medic.nextAcquire=100;medic.nextAttack=0;
        var near=w.Entities[0];var far=w.Entities[1];near.hp=near.maxHp*.5f;far.hp=far.maxHp*.4999f;float nearBefore=near.hp,farBefore=far.hp;near.position=near.previousPosition=new Vector2(.1f,0);far.position=far.previousPosition=new Vector2(2,0);
        medic.targetSlot=near.slot;medic.targetGeneration=near.generation;w.Tick();Assert.That(near.hp,Is.EqualTo(nearBefore));Assert.Greater(far.hp,farBefore);Assert.That(medic.targetSlot,Is.EqualTo(far.slot));
        near.hp=10;medic.nextAttack=w.GameTime;medic.nextAcquire=100;float before=near.hp;w.Tick();Assert.Greater(near.hp,before);Assert.That(medic.targetSlot,Is.EqualTo(near.slot));
    }
    [Test]public void MedicFiltersMechanicalAndOutOfRangePatientsAndBreaksTiesByDistance()
    {
        var w=World();var medic=w.Entities.First(u=>u.Alive&&u.definition.kind==UnitKind.Medic);medic.position=medic.previousPosition=Vector2.zero;
        var near=w.Entities[0];var far=w.Entities[1];near.hp=near.maxHp*.3f;far.hp=far.maxHp*.3f;near.position=new Vector2(.2f,0);far.position=new Vector2(1,0);
        var machine=w.Spawn(w.Config.Unit("U04"),new Vector2(.1f,0));machine.hp=1;var distant=w.Spawn(w.Config.Unit("U02"),new Vector2(30,0));distant.hp=1;
        var grid=typeof(CombatWorld).GetField("grid",Flags).GetValue(w);grid.GetType().GetMethod("Rebuild").Invoke(grid,null);
        var target=(UnitRuntime)typeof(CombatWorld).GetMethod("Acquire",Flags).Invoke(w,new object[]{medic,true});Assert.That(target,Is.SameAs(near));
    }
    [Test]public void OpeningGrenadierChanceIsSeventyThenFiftyPercentAndThirdReturnsToNormal()
    {
        int first=0,second=0,both=0,third=0;
        for(uint seed=1;seed<=400;seed++)
        {
            var w=World(3,seed);bool a=w.Cards.Offers.Any(o=>o.id=="C04");if(a)first++;
            w.Cards.Draw(DraftSource.InitialRecruit);Assert.That(w.Cards.Offers.Any(o=>o.id=="C04"),Is.EqualTo(a));Assert.That(w.Cards.Offers.Select(o=>o.id).Distinct().Count(),Is.EqualTo(3));
            Assert.True(w.Cards.Choose(0));bool b=w.Cards.Offers.Any(o=>o.id=="C04");if(b)second++;if(a&&b)both++;Assert.True(w.Cards.Choose(0));if(w.Cards.Offers.Any(o=>o.id=="C04"))third++;Assert.True(w.Cards.Choose(0));Assert.False(w.IsChoosing);
        }
        Assert.That(first/400f,Is.EqualTo(.7f).Within(.08));Assert.That(second/400f,Is.EqualTo(.5f).Within(.08));Assert.That(both/400f,Is.EqualTo(.35f).Within(.07));Assert.That(third,Is.InRange(1,399));Assert.False(World().IsChoosing);
    }
}

