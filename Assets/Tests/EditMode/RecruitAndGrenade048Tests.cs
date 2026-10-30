using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class RecruitAndGrenade048Tests
{
    private const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
    private CombatWorld World(int stage=0){var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),stage,193);w.StartRun();return w;}
    private int OfferRecruit(CombatWorld w)
    {typeof(CombatWorld).GetProperty("IsChoosing",Flags).SetValue(w,true);w.Cards.Draw(DraftSource.Milestone);w.Cards.Offers[0]=new CardOffer(w.Config.Card("C40"),"C40",9001);return 9001;}
    [Test]public void LegendaryRecruitWaitsForExactSelectedUnitAndCannotBeSubmittedTwice()
    {
        var w=World();int token=OfferRecruit(w);Assert.True(w.Cards.Choose(0,token));Assert.True(w.IsChoosing);Assert.That(w.AllyCount,Is.EqualTo(6));Assert.NotNull(w.Cards.PendingRecruit);Assert.False(w.Cards.Roll());Assert.False(w.Cards.Choose(0,token));
        Assert.False(w.Cards.ChooseRecruitUnit(6,token));Assert.False(w.Cards.ChooseRecruitUnit(2,token+1));Assert.True(w.Cards.ChooseRecruitUnit(2,token));
        Assert.That(w.Count(UnitKind.ArmorBreaker),Is.EqualTo(1));Assert.That(w.AllyCount,Is.EqualTo(7));Assert.That(w.Population,Is.EqualTo(7));Assert.False(w.IsChoosing);Assert.IsNull(w.Cards.PendingRecruit);Assert.That(w.Build.Stack("C40"),Is.EqualTo(1));Assert.False(w.Cards.CanApply(w.Config.Card("C40")));Assert.False(w.Cards.ChooseRecruitUnit(2,token));
    }
    [Test]public void LegendaryRecruitRespectsPopulationAndLaterChapterUnlock()
    {
        var w=World(8);int token=OfferRecruit(w);Assert.True(w.Cards.Choose(0,token));Assert.True(w.Cards.ChooseRecruitUnit(6,token));Assert.That(w.Count(UnitKind.Blade),Is.EqualTo(1));
        var full=World();while(full.Population<full.Build.PopulationCap)full.Spawn(full.Config.Unit("U01"),Vector2.zero);Assert.False(full.Cards.CanApply(full.Config.Card("C40")));
    }
    [Test]public void GrenadeGetsThirtyPercentBaseAndTwentyPercentCommonUpgrade()
    {
        var w=World();Assert.False(w.Cards.CanApply(w.Config.Card("C39")));var g=w.Spawn(w.Config.Unit("U04"),Vector2.zero);Assert.True(w.Cards.CanApply(w.Config.Card("C39")));Assert.That(g.aoeRadius,Is.EqualTo(.728f).Within(.0001));
        w.ApplyCard(new CardOffer(w.Config.Card("C39"),"C39",1,CardRarity.Common));Assert.That(g.aoeRadius,Is.EqualTo(.728f*1.2f).Within(.0001));
        var offer=new CardOffer(w.Config.Card("C39"),"C39",2,CardRarity.Rare);Assert.That(CardPreview.Describe(w,offer),Does.Contain("1.2"));w.ApplyCard(offer);Assert.That(g.aoeRadius,Is.EqualTo(.728f*1.6f).Within(.0001));
    }
    [Test]public void FirstChapterSuppressesSiegeBeastForEveryWaveAndSpawnPath()
    {
        for(int stage=0;stage<8;stage++)
        {
            var w=World(stage);Assert.IsNull(w.Spawn(w.Config.Unit("E06"),Vector2.zero));
            foreach(var wave in w.Config.Data.waves){int index=Array.IndexOf(wave.enemyIds,"E06");if(index>=0)Assert.That((float)typeof(CombatWorld).GetMethod("SpawnWeight",Flags).Invoke(w,new object[]{wave,index,0}),Is.Zero);}
        }
        var later=World(8);Assert.NotNull(later.Spawn(later.Config.Unit("E06"),Vector2.zero));
    }
}

