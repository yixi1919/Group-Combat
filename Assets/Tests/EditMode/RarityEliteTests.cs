using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class RarityEliteTests
{
    private const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
    private CombatWorld World(int stage=0){var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),stage,719);w.StartRun();return w;}
    private void Set(object obj,string property,object value)=>obj.GetType().GetProperty(property,Flags).GetSetMethod(true).Invoke(obj,new[]{value});
    private void Choice(CombatWorld w,DraftSource source=DraftSource.Level){Set(w,"IsChoosing",true);w.Cards.Draw(source);}
    [Test]public void AllFamiliesIncludingInterestProduceNinetyFiveCompatibleVariants()
    {
        var w=World();int count=0;foreach(var c in w.Config.Data.cards)foreach(CardRarity r in Enum.GetValues(typeof(CardRarity)))if(c.SupportsRarity(r))count++;
        Assert.That(count,Is.EqualTo(95));Assert.False(w.Config.Card("C01").SupportsRarity(CardRarity.Legendary));Assert.False(w.Config.Card("C25").SupportsRarity(CardRarity.Legendary));Assert.False(w.Config.Card("L01").SupportsRarity(CardRarity.Common));
        Assert.False(w.Config.Card("C33").SupportsRarity(CardRarity.Rare));
    }
    [Test]public void OrdinaryRarityDistributionRemainsSeventyFiveTwentyFiveAcrossEligibleCards()
    {
        var w=World();var counts=new int[3];for(int i=0;i<20000;i++){w.Cards.Draw(false);foreach(var o in w.Cards.Offers){counts[(int)o.rarity]++;Assert.True(w.Cards.CanApply(o));}}
        Assert.That(counts[0]/60000f,Is.EqualTo(.75f).Within(.01));Assert.That(counts[1]/60000f,Is.EqualTo(.20f).Within(.01));Assert.That(counts[2]/60000f,Is.EqualTo(.05f).Within(.005));
        TestContext.WriteLine("common="+counts[0]+" rare="+counts[1]+" legendary="+counts[2]);
    }
    [TestCase(CardRarity.Common,1)][TestCase(CardRarity.Rare,2)][TestCase(CardRarity.Legendary,3)]
    public void ExpansionAddsExactlyItsRarityPopulation(CardRarity rarity,int amount)
    {
        var w=World();int before=w.Build.PopulationCap;w.ApplyCard(new CardOffer(w.Config.Card("C15"),"C15",1,rarity));Assert.That(w.Build.PopulationCap,Is.EqualTo(before+amount));
    }
    [Test]public void MixedUpgradeGradesAccumulateTheirRealPotency()
    {
        var w=World();float before=w.Entities[0].maxHp;foreach(CardRarity r in Enum.GetValues(typeof(CardRarity)))w.ApplyCard(new CardOffer(w.Config.Card("C08"),"C08",1,r));
        Assert.That(w.Build.Stack("C08"),Is.EqualTo(3));Assert.That(w.Entities[0].maxHp,Is.EqualTo(before*1.45f).Within(.001));
    }
    [Test]public void RareRecruitmentAddsTwoAndIsFilteredWhenOnlyOnePopulationRemains()
    {
        var w=World();var offer=new CardOffer(w.Config.Card("C02"),"C02",1,CardRarity.Rare);int before=w.AllyCount;w.ApplyCard(offer);Assert.That(w.AllyCount,Is.EqualTo(before+2));
        while(w.Population<11)w.Spawn(w.Config.Unit("U02"),Vector2.zero);Assert.False(w.Cards.CanApply(offer));Assert.True(w.Cards.CanApply(new CardOffer(offer.definition,"C02",2,CardRarity.Common)));
        before=w.AllyCount;w.ApplyCard(offer);Assert.That(w.AllyCount,Is.EqualTo(before));
        for(int i=0;i<50;i++){w.Cards.Draw(DraftSource.Elite);Assert.False(w.Cards.Offers.Any(o=>o.definition!=null&&o.definition.category==CardCategory.Recruit));}
    }
    [TestCase(0)][TestCase(1)][TestCase(2)]public void RareCommandsOnlyFillFreeSlotsAndNeverReplace(int free)
    {
        var w=World();for(int i=0;i<8;i++)w.Cards.Commands[i]=null;for(int i=0;i<3-free;i++)w.Cards.Commands[i]=w.Config.Card("C20");
        Set(w,"BattleCoins",1000);Choice(w);var offer=new CardOffer(w.Config.Card("C25"),"C25",1,CardRarity.Rare);Assert.True(w.Cards.CanApply(offer));w.Cards.Offers[0]=offer;Assert.True(w.Cards.Choose(0));
        Assert.That(w.Cards.Commands.Take(3).Count(c=>c!=null&&c.id=="C25"),Is.EqualTo(Math.Min(2,free)));Assert.That(w.Cards.Commands.Take(3).Count(c=>c!=null&&c.id=="C20"),Is.EqualTo(3-free));Assert.IsNull(w.Cards.PendingCommand);
    }
    [Test]public void EliteIsOnlyAStatAndSizeVariantAndAwardsOneRareChoice()
    {
        var w=World();var normal=w.Spawn(w.Config.Unit("E01"),new Vector2(6,0));var elite=w.Spawn(w.Config.Unit("E01"),new Vector2(7,0),elite:true);
        Assert.False(elite.IsBoss);Assert.That(elite.maxHp,Is.EqualTo(normal.maxHp*6).Within(.001));Assert.That(elite.attack,Is.EqualTo(normal.attack*1.75f).Within(.001));Assert.That(elite.speed,Is.EqualTo(normal.speed));Assert.That(elite.VisualScale,Is.EqualTo(1.6f));
        elite.hp=0;w.Tick();Assert.True(w.Cards.IsElite);Assert.True(w.Cards.Offers.All(o=>o.rarity==CardRarity.Rare));w.Cards.Choose(0);Assert.False(w.IsChoosing);w.Tick();Assert.False(w.IsChoosing);
    }
    [Test]public void EliteAndExperienceRewardsDoNotConsumeEachOther()
    {
        var w=World();Set(w,"Experience",CombatMath.ExperienceNeeded(1)-.5f);var elite=w.Spawn(w.Config.Unit("E01"),new Vector2(7,0),elite:true);elite.hp=0;w.Tick();Assert.True(w.Cards.IsElite);
        w.Cards.Choose(0);Assert.True(w.IsChoosing);Assert.That(w.Cards.Source,Is.EqualTo(DraftSource.Level));
    }
    [TestCase(0,2)][TestCase(3,3)]public void TenMinuteScheduleHasTwoOrThreeElitesAndOnlyOneBoss(int stage,int expected)
    {
        var w=World(stage);foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=10000;
        // Isolate event timing from the doubled larva batches filling the enemy cap.
        var waves=w.SpawnSchedule.windows;var budgets=waves.Select(x=>x.budget).ToArray();var hordes=waves.Select(x=>x.hordeRatios).ToArray();
        try
        {
            foreach(var wave in waves){wave.budget=0;if(wave.hordeRatios!=null)wave.hordeRatios=new float[wave.hordeRatios.Length];}
        float[] times=stage<2?new[]{180f,300f,360f,540f}:new[]{150f,300f,450f,540f};
        foreach(float time in times){typeof(CombatWorld).GetField("clock",Flags).SetValue(w,(double)time-.05);w.Tick();int guard=0;while(w.IsChoosing&&guard++<10)w.CompleteChoice();}
        Assert.That(w.Entities.Count(u=>u.Alive&&u.isElite),Is.EqualTo(expected));Assert.That(w.Entities.Count(u=>u.Alive&&u.IsBoss),Is.EqualTo(1));Assert.True(w.Entities.Any(u=>u.Alive&&u.definition.kind==UnitKind.Warlord));
        }
        finally{for(int i=0;i<waves.Length;i++){waves[i].budget=budgets[i];waves[i].hordeRatios=hordes[i];}}
    }
    [Test]public void GuaranteedRewardsKeepTheirRarityAndLegacyResearchKeepsItsPower()
    {
        var w=World();for(int i=0;i<100;i++){w.Cards.Draw(DraftSource.Elite);Assert.True(w.Cards.Offers.All(o=>o.rarity==CardRarity.Rare));w.Cards.Draw(true);Assert.True(w.Cards.Offers.All(o=>o.rarity==CardRarity.Legendary));}
        var p=new LegionProfile{progressionRevision=4};p.enhancementLevels[7]=61;ProgressionRules.Migrate(p,DateTime.UtcNow);Assert.That(p.EnhancementLevel("C08"),Is.EqualTo(100));Assert.That(p.EnhancementPower("C08"),Is.EqualTo(1.5f));
        p.enhancementLevels[14]=100;var grown=new CombatWorld(w.Config,p,0,1);Assert.That(grown.Build.InitialPopulationCap,Is.EqualTo(21));
        Assert.That(p.EnhancementLevel("C08"),Is.EqualTo(100));Assert.True(LegionMetaService.IsValid(p));p.enhancementLevels[7]=101;Assert.False(LegionMetaService.IsValid(p));
    }
}


