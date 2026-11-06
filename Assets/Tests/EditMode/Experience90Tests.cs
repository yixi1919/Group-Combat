using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class Experience90Tests
{
 const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 CombatWorld World(int stage=8)=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),stage,90);
 static void Call(CombatWorld w,string name)=>typeof(CombatWorld).GetMethod(name,F).Invoke(w,null);
 static void Time(CombatWorld w,float t)=>typeof(CombatWorld).GetField("clock",F).SetValue(w,(double)t);
 [Test]public void EveryEnemyDropsOneToTwentyPelletsWithUnchangedTotalExperience()
 {
  var w=World();foreach(var definition in w.Config.Data.units.Where(u=>u.IsEnemy))for(int sample=0;sample<5;sample++){
   float before=w.ExperiencePickups.Where(p=>p.active).Sum(p=>p.amount);int count=w.ExperiencePickups.Count(p=>p.active);var enemy=w.Spawn(definition,new Vector2(20,20));Assert.NotNull(enemy,definition.id);enemy.hp=0;Call(w,"RemoveDead");float expected=((EnemyDefinitionSO)definition).experience*CombatWorld.KillExperienceMultiplier;
   Assert.AreEqual(expected,w.ExperiencePickups.Where(p=>p.active).Sum(p=>p.amount)-before,.001f,definition.id);if(expected>0)Assert.That(w.ExperiencePickups.Count(p=>p.active)-count,Is.InRange(1,20));Assert.Zero(w.Experience);
  }
 }
 [TestCase("U01")][TestCase("U02")][TestCase("U03")][TestCase("U04")][TestCase("U05")][TestCase("U06")][TestCase("U07")]
 public void EveryAlliedUnitCanCollectAndCannotCollectTwice(string id)
 {
  var w=World();var ally=w.Spawn(w.Config.Unit(id),new Vector2(10,10));Assert.NotNull(ally);var p=new ExperiencePickupRuntime{active=true,amount=3,position=ally.position};w.ExperiencePickups.Add(p);Call(w,"PickupExperienceTick");Assert.False(p.active);Assert.AreEqual(3,w.Experience);Call(w,"PickupExperienceTick");Assert.AreEqual(3,w.Experience);
 }
 [Test]public void LiveCombatTickCollectsWithoutAwardingExperienceAtDropTime()
 {var w=World();var ally=w.Spawn(w.Config.Unit("U02"),Vector2.zero);w.ExperiencePickups.Add(new ExperiencePickupRuntime{active=true,amount=2,position=ally.position});Assert.Zero(w.Experience);w.Tick();Assert.AreEqual(2,w.Experience);Assert.False(w.ExperiencePickups[0].active);}
 [Test]public void EnemiesAndDistantAlliesDoNotCollect()
 {var w=World();var ally=w.Spawn(w.Config.Unit("U02"),Vector2.zero);w.Spawn(w.Config.Unit("E01"),new Vector2(20,20));var p=new ExperiencePickupRuntime{active=true,amount=1,position=new Vector2(20,20)};w.ExperiencePickups.Add(p);Call(w,"PickupExperienceTick");Assert.True(p.active);Assert.Zero(w.Experience);}
 [Test]public void MagnetIsTwentyPercentPerStackCappedAtDoubleAndAlwaysCostsTwentyThree()
 {
  var w=World();for(int i=0;i<=7;i++){Assert.AreEqual(.65f*(1+Math.Min(5,i)*.2f),w.PickupRadius,.0001f);if(i<7)w.Build.Add("C44");}
  foreach(CardRarity rarity in Enum.GetValues(typeof(CardRarity)))foreach(float time in new[]{0,300,600,1200}){Assert.AreEqual(23,w.ShopSettings.Price(new CardOffer(w.Config.Card("C44"),"C44",1,rarity),time));Assert.AreEqual(1,w.ShopSettings.Price(new CardOffer(w.Config.Card("C42"),"C42",1,rarity),time));}
  Assert.AreEqual(5,w.Config.Card("C44").maxStacks);
 }
 [TestCase(0,1)][TestCase(300,2.25f)][TestCase(600,3.5f)][TestCase(1200,3.5f)]public void PriceProgressIsOneToThreePointFive(float time,float expected)=>Assert.AreEqual(expected,BattleShopSettings.ProgressPriceMultiplier(time),.0001f);
 [Test]public void OrdinaryGoodsReceiveTwentyFivePercentDiscountAndChapterOneEarlyDensityGetsFifteenPercent()
 {
  var w=World(0);var offer=new CardOffer(w.Config.Card("C01"),"C01",1);var settings=new BattleShopSettings{priceMultiplier=1,itemPriceScale=1,prices=new[]{new BattleShopPrice{id="C01",coins=100}}};Assert.AreEqual(75,settings.Price(offer,0));Assert.AreEqual(169,settings.Price(offer,300));Assert.AreEqual(262,settings.Price(offer,600));
  Time(w,179);Assert.AreEqual(.575f,w.EnemyDensityMultiplier,.0001f);Time(w,180);Assert.AreEqual(1,w.EnemyDensityMultiplier);var later=World(8);Time(later,179);Assert.AreEqual(.5f,later.EnemyDensityMultiplier);
 }
}
