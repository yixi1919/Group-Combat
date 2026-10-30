using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class BattleShopTests
{
    private CombatWorld World(){var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,123);w.StartRun();return w;}
    private void Shop(CombatWorld w){typeof(CombatWorld).GetProperty("IsChoosing").SetValue(w,true);w.Cards.Draw(DraftSource.Level);}
    private void Offer(CombatWorld w,int slot,string id,int token){w.Cards.Offers[slot]=new CardOffer(w.Config.Card(id),id,token,CardRarity.Common);}
    [Test]public void BuyingTwoItemsKeepsShopOpenAndRejectsRepeatPurchase()
    {
        var w=World();typeof(CombatWorld).GetProperty("BattleCoins").GetSetMethod(true).Invoke(w,new object[]{200});Shop(w);Offer(w,0,"C02",100);Offer(w,1,"C26",101);int population=w.Population,coins=w.BattleCoins;
        Assert.True(w.Cards.Choose(0,100));Assert.That(w.Population,Is.EqualTo(population+1));Assert.That(w.BattleCoins,Is.EqualTo(coins-52));Assert.True(w.IsShopping);Assert.False(w.Cards.Choose(0,100));
        Assert.True(w.Cards.Choose(1,101));Assert.True(w.IsShopping);Assert.True(w.LeaveShop());Assert.False(w.IsChoosing);Assert.False(w.Cards.Choose(1,101));
    }
    [Test]public void InsufficientFundsAndInvalidRecruitNeverCharge()
    {
        var w=World();Shop(w);Offer(w,0,"C33",100);int coins=w.BattleCoins;Assert.False(w.Cards.Choose(0,100));Assert.That(w.BattleCoins,Is.EqualTo(coins));
        for(int i=0;i<6;i++)w.Spawn(w.Config.Unit("U02"),Vector2.zero);Offer(w,1,"C02",101);Assert.False(w.Cards.Choose(1,101));Assert.That(w.BattleCoins,Is.EqualTo(coins));
    }
    [Test]public void EachDeadEnemyPaysExactlyOnceIncludingSummons()
    {
        var w=World();int coins=w.BattleCoins;var e=w.Spawn(w.Config.Unit("E01"),Vector2.one);e.hp=0;w.Tick();Assert.That(w.BattleCoins,Is.EqualTo(coins+2));w.Tick();Assert.That(w.BattleCoins,Is.EqualTo(coins+2));
        var summoned=w.Spawn(w.Config.Unit("E01"),Vector2.one,true);summoned.hp=0;w.Tick();Assert.That(w.BattleCoins,Is.EqualTo(coins+3));Assert.That(w.EarnedBattleCoins,Is.EqualTo(3));
    }
    [Test]public void AllCardsHavePositiveConfiguredPricesAndInitialRecruitStaysFree()
    {
        var w=World();foreach(var c in w.Config.Data.cards)Assert.Greater(w.ShopSettings.Price(new CardOffer(c,c.id,1)),0,c.id);
        typeof(CombatWorld).GetProperty("IsChoosing").SetValue(w,true);w.Cards.Draw(DraftSource.InitialRecruit);int coins=w.BattleCoins;Assert.True(w.Cards.Choose(0));Assert.That(w.BattleCoins,Is.EqualTo(coins));Assert.False(w.IsChoosing);
    }
}


