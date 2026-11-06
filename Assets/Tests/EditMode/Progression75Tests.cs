using System;
using System.Reflection;
using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;

public sealed class Progression75Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    CombatWorld World()=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,75);
    static void Time(CombatWorld w,float seconds)=>typeof(CombatWorld).GetField("clock",F).SetValue(w,(double)seconds);
    static void Set(CombatWorld w,string property,object value)=>typeof(CombatWorld).GetProperty(property).GetSetMethod(true).Invoke(w,new[]{value});
    static object Call(CombatWorld w,string method,params object[] args)=>typeof(CombatWorld).GetMethod(method,F).Invoke(w,args);
    [Test]public void LevelCostsStartAtFifteenAndIncreaseByThirteen()
    {
        Assert.AreEqual(15,CombatMath.ExperienceNeeded(0));
        for(int n=1;n<=100;n++)Assert.AreEqual(15+13*(n-1),CombatMath.ExperienceNeeded(n));
        Assert.AreEqual(43,CombatMath.ExperienceNeeded(1)+CombatMath.ExperienceNeeded(2));
    }
    [TestCase(-60,1)][TestCase(0,1)][TestCase(150,1.625f)][TestCase(300,2.25f)][TestCase(450,2.875f)][TestCase(600,3.5f)][TestCase(900,3.5f)]
    public void ProgressPriceCoefficientIsLinearAndClamped(float seconds,float expected)
    {Assert.AreEqual(expected,BattleShopSettings.ProgressPriceMultiplier(seconds),.0001f);}
    [Test]public void AllItemVariantsUseTheSameProgressCoefficientOnTheirOpeningPrice()
    {
        var w=World();var settings=new BattleShopSettings{priceMultiplier=1,itemPriceScale=4,prices=w.Config.Data.cards.Select(c=>new BattleShopPrice{id=c.id,coins=100}).ToArray()};foreach(var card in w.Config.Data.cards)foreach(CardRarity rarity in Enum.GetValues(typeof(CardRarity)))if(card.SupportsRarity(rarity))
        {
            var offer=new CardOffer(card,card.id,1,rarity);int opening=settings.Price(offer);
            foreach(float seconds in new[]{0,150,300,450,600})Assert.AreEqual(card.id=="C42"||card.id=="C44"?opening:Mathf.RoundToInt(opening*(1+2.5f*seconds/600)),settings.Price(offer,seconds),offer.VariantId+" @ "+seconds);
        }
    }
    [Test]public void DisplayedShopPriceIsAlsoThePurchasePriceWhileLootRemainsFree()
    {
        var w=World();w.StartRun();Set(w,"IsChoosing",true);w.Cards.Draw(DraftSource.Level);Time(w,300);
        var offer=new CardOffer(w.Config.Card("C08"),"C08",75);w.Cards.Offers[0]=offer;int price=w.ShopSettings.Price(offer,300);
        Assert.AreEqual(price,w.Cards.Price(offer));Set(w,"BattleCoins",price-1);Assert.False(w.Cards.Choose(0));Assert.AreEqual(price-1,w.BattleCoins);
        Set(w,"BattleCoins",price);Assert.True(w.Cards.Choose(0));Assert.AreEqual(0,w.BattleCoins);Assert.AreEqual(1,w.Build.Stack("C08"));
        w.LeaveShop();Set(w,"IsChoosing",true);w.Cards.Draw(DraftSource.Elite);w.Cards.Offers[0]=offer;Assert.AreEqual(0,w.Cards.Price(offer));Assert.True(w.Cards.Choose(0));Assert.AreEqual(0,w.BattleCoins);
    }
    [Test]public void RefreshSequenceIsIndependentOfElapsedTimeAndItemInflation()
    {
        var w=World();w.StartRun();Set(w,"IsChoosing",true);w.Cards.Draw(DraftSource.Level);Set(w,"BattleCoins",10000);
        for(int i=0;i<3;i++){Time(w,i*300);int price=100+200*i,before=w.BattleCoins;Assert.AreEqual(price,w.Cards.RollPrice);Assert.True(w.Cards.Roll());Assert.AreEqual(before-price,w.BattleCoins);}
        w.LeaveShop();Set(w,"IsChoosing",true);w.Cards.Draw(DraftSource.Level);Assert.AreEqual(700,w.Cards.RollPrice);
    }
    [TestCase(0,.5f)][TestCase(179.99f,.5f)][TestCase(180,1)][TestCase(419.99f,1)][TestCase(420,2)][TestCase(600,2)]
    public void EnemyCountPhasesUseThreeSevenMinuteBoundaries(float seconds,float expected)
    {Assert.AreEqual(expected,CombatMath.EnemyCountMultiplier(seconds));}
    void WithWave(float seconds,float budget,Action<CombatWorld> verify)
    {
        var w=World();Time(w,seconds);var previous=w.SpawnSchedule.windows;var wave=ScriptableObject.CreateInstance<WaveDefinitionSO>();
        try
        {
            wave.start=0;wave.end=601;wave.budget=budget;wave.hordeCount=10;wave.enemyIds=new[]{"E07"};wave.ratios=new[]{1f};wave.hordeIds=new[]{"E07"};wave.hordeRatios=new[]{1f};
            w.SpawnSchedule.windows=new[]{wave};verify(w);
        }
        finally{w.SpawnSchedule.windows=previous;UnityEngine.Object.DestroyImmediate(wave);}
    }
    [TestCase(60,12)][TestCase(240,0)][TestCase(480,0)]
    public void ChapterOneHordeUsesBoostAndStopsAfterStageDuration(float seconds,int expectedEnemies)
    {WithWave(seconds,0,w=>{Call(w,"SpawnHorde");Assert.AreEqual(expectedEnemies,w.EnemyCount);});}
    static void IsolateRegularSpawning(CombatWorld w)
    {
        typeof(CombatWorld).GetField("nextHorde",F).SetValue(w,999f);typeof(CombatWorld).GetField("nextElite",F).SetValue(w,3);
        typeof(CombatWorld).GetField("finalBossSpawned",F).SetValue(w,true);typeof(CombatWorld).GetField("legendaryMilestoneGranted",F).SetValue(w,true);
    }
    [TestCase(60,.575f)][TestCase(240,0)][TestCase(480,0)]
    public void RegularSpawnBudgetUsesTheSamePhaseMultiplier(float seconds,float scale)
    {
        WithWave(seconds,12,w=>{IsolateRegularSpawning(w);w.SpawnSchedule.windows[0].ratios[0]=0;Call(w,"SpawnTick");Assert.AreEqual(12*w.Stage.multiplier*w.Stage.budgetScale/6*scale,w.Budget,.0001f);Assert.AreEqual(0,w.EnemyCount);});
    }
    [TestCase(60,30)][TestCase(240,0)][TestCase(480,0)]
    public void RegularBirthCeilingAlsoScalesSoItDoesNotCancelTheQuantityChange(float seconds,int expectedEnemies)
    {WithWave(seconds,10000,w=>{IsolateRegularSpawning(w);Call(w,"SpawnTick");Assert.AreEqual(expectedEnemies,w.EnemyCount);Assert.LessOrEqual(w.EnemyCount,160);});}
    [Test]public void BoostedHordeStillRespectsTheConcurrentEnemyLimit()
    {WithWave(120,0,w=>{for(int i=0;i<155;i++)w.Spawn(w.Config.Unit("E07"),Vector2.one*20);Call(w,"SpawnHorde");Assert.AreEqual(160,w.EnemyCount);});}
}
