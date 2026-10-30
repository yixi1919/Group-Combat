using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;

public sealed class LevelChoiceRegressionTests
{
    private CombatWorld World()
    {
        var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),8,719);
        w.StartRun();return w;
    }
    private void Experience(CombatWorld w,float amount)
    {typeof(CombatWorld).GetProperty("Experience").GetSetMethod(true).Invoke(w,new object[]{amount});w.Tick();}
    [Test]public void SiegeBeastKillDoesNotSkipManyLevels()
    {
        var w=World();var enemy=w.Spawn(w.Config.Unit("E06"),new Vector2(7,0));enemy.hp=0;w.Tick();
        Assert.That(w.Experience,Is.EqualTo(1.8f).Within(.001));Assert.That(w.Level,Is.EqualTo(1));Assert.False(w.IsChoosing);
    }
    [Test]public void OneLevelAwardsExactlyOneChoice()
    {
        var w=World();Experience(w,CombatMath.ExperienceNeeded(1));
        Assert.True(w.IsShopping);Assert.True(w.LeaveShop());Assert.False(w.IsChoosing);
        Assert.False(w.Cards.Choose(0));w.CompleteChoice();w.Tick();Assert.False(w.IsChoosing);Assert.That(w.Level,Is.EqualTo(2));
    }
    [Test]public void StaleButtonCannotConsumeTheNextQueuedLevelOrReroll()
    {
        var w=World();Experience(w,CombatMath.ExperienceNeeded(1)+CombatMath.ExperienceNeeded(2));
        int old=w.Cards.Offers[0].instanceId;Assert.True(w.LeaveShop());Assert.True(w.IsShopping);
        Assert.False(w.Cards.Choose(0,old));Assert.True(w.IsShopping);
        typeof(CombatWorld).GetProperty("BattleCoins").GetSetMethod(true).Invoke(w,new object[]{100});int beforeRoll=w.Cards.Offers[0].instanceId;Assert.True(w.Cards.Roll());Assert.False(w.Cards.Choose(0,beforeRoll));
        Assert.True(w.LeaveShop());Assert.False(w.IsChoosing);
    }
}

