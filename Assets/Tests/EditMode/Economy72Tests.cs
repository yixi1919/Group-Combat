using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;

public sealed class Economy72Tests
{
    static void Balance(CombatWorld w,int value)=>typeof(CombatWorld).GetProperty("BattleCoins").GetSetMethod(true).Invoke(w,new object[]{value});
    static void Shop(CombatWorld w){typeof(CombatWorld).GetProperty("IsChoosing").GetSetMethod(true).Invoke(w,new object[]{true});w.Cards.Draw(DraftSource.Level);}
    static CombatWorld World(bool card=true)
    {
        var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,72);w.StartRun();
        if(card)w.ApplyCard(new CardOffer(w.Config.Card("C42"),"C42",72,CardRarity.Legendary));return w;
    }
    [TestCase(0,0)][TestCase(1,1)][TestCase(9,11)][TestCase(100,130)][TestCase(2147483646,2147483647)]
    public void EmptyShopPaysThirtyPercentRoundedDownAndOnlyOnce(int before,int expected)
    {
        var w=World();Balance(w,before);Shop(w);Assert.True(w.LeaveShop());Assert.AreEqual(expected,w.BattleCoins);Assert.False(w.LeaveShop());Assert.AreEqual(expected,w.BattleCoins);
    }
    [Test]public void NoCardOrFailedPurchasesDoNotCreateOrBlockInterest()
    {
        var noCard=World(false);Balance(noCard,100);Shop(noCard);Assert.True(noCard.LeaveShop());Assert.AreEqual(100,noCard.BattleCoins);
        var w=World();Balance(w,1);Shop(w);w.Cards.Offers[0]=new CardOffer(w.Config.Card("C08"),"C08",1);Assert.False(w.Cards.Choose(0));Assert.False(w.Cards.ShopGoodsTaken);
        Balance(w,100);Assert.True(w.LeaveShop());Assert.AreEqual(130,w.BattleCoins);
    }
    [Test]public void PurchasesRemainRecordedAcrossPaidAndAdRefreshAndResetNextVisit()
    {
        var w=World();Balance(w,10000);Shop(w);w.Cards.Offers[0]=new CardOffer(w.Config.Card("C08"),"C08",1);Assert.True(w.Cards.Choose(0));Assert.True(w.Cards.ShopGoodsTaken);
        Assert.True(w.Cards.Roll());Assert.True(w.Cards.AdRoll("interest-test",w.Cards.Revision));Assert.True(w.Cards.ShopGoodsTaken);int coins=w.BattleCoins;Assert.True(w.LeaveShop());Assert.AreEqual(coins,w.BattleCoins);
        Shop(w);Assert.False(w.Cards.ShopGoodsTaken);Assert.True(w.LeaveShop());Assert.AreEqual(coins+(int)((long)coins*30/100),w.BattleCoins);
    }
    [Test]public void TakeAllAndBuyingInterestCardItselfDoNotPayInterestOnThatVisit()
    {
        var w=World();Balance(w,1000);Shop(w);for(int i=0;i<3;i++)w.Cards.Offers[i]=new CardOffer(w.Config.Card("C08"),"C08",i+1);
        Assert.True(w.Cards.TakeAll("interest-take-all",w.Cards.Revision));Assert.True(w.Cards.ShopGoodsTaken);Assert.True(w.LeaveShop());Assert.AreEqual(1000,w.BattleCoins);
        var buying=World(false);Balance(buying,1000);Shop(buying);buying.Cards.Offers[0]=new CardOffer(buying.Config.Card("C42"),"C42",1,CardRarity.Legendary);Assert.True(buying.Cards.Choose(0));int coins=buying.BattleCoins;Assert.True(buying.LeaveShop());Assert.AreEqual(coins,buying.BattleCoins);Assert.AreEqual(1,buying.Build.Stack("C42"));Assert.False(buying.Cards.CanApply(buying.Config.Card("C42")));
    }
    [Test]public void EmptyRefreshStillUsesRemainingBalanceAndCardHasArtAndUniqueIndex()
    {
        var w=World();Balance(w,1000);Shop(w);Assert.True(w.Cards.Roll());Assert.False(w.Cards.ShopGoodsTaken);Assert.AreEqual(900,w.BattleCoins);Assert.AreEqual(270,w.ShopInterestBonus);Assert.True(w.LeaveShop());Assert.AreEqual(1170,w.BattleCoins);
        Assert.AreEqual(45,RunBuild.Index("C42"));Assert.AreEqual(44,RunBuild.Index("C41"));Assert.AreEqual(43,RunBuild.Index("L04"));Assert.NotNull(Ui61Shop.Art("C42"));Assert.NotNull(Ui55Skin.Art("C42"));Assert.True(w.Config.Card("C42").FixedEnhancement);
    }
    [Test]public void FirstStageHasTenBaseHordeDrawsAndLarvaDeathEffectHasAdditionalFiftyPercentScale()
    {
        var w=World();Assert.True(w.SpawnSchedule.windows.All(x=>x.hordeCount==10));Assert.True(ChapterSpawnData.Load(0).stages[1].windows.All(x=>x.hordeCount==24));
        var root=new GameObject("LarvaDeathScaleTest");try
        {
            var fx=root.AddComponent<LegionDeathBurst69>();foreach(string id in new[]{"E07","E08"}){var u=w.Spawn(w.Config.Unit(id),Vector2.zero);u.hp=0;Assert.True(fx.Emit(u,0));}
            var sprites=root.GetComponentsInChildren<SpriteRenderer>();float width=LegionDeathBurst69.LoadFrames()[2].bounds.size.x;
            Assert.AreEqual(.34f*1.3f*1.5f,sprites[0].transform.localScale.x*width,.0001f);Assert.AreEqual(.6f*.75f,sprites[1].transform.localScale.x*width,.0001f);
        }
        finally{Object.DestroyImmediate(root);}
    }
}
