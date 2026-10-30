using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed class Shop16Tests
{
    private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public;
    private static void Set(object o,string p,object v)=>o.GetType().GetProperty(p,Flags).GetSetMethod(true).Invoke(o,new[]{v});
    private static void Field(object o,string n,object v)=>o.GetType().GetField(n,Flags).SetValue(o,v);
    private static object Call(object o,string n,params object[] args)=>o.GetType().GetMethod(n,Flags).Invoke(o,args);
    private CombatWorld World(){var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,771);w.StartRun();foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=999;return w;}
    private void Shop(CombatWorld w){Set(w,"IsChoosing",true);w.Cards.Draw(DraftSource.Level);}
    private void Offer(CombatWorld w,int i,string id,CardRarity rarity=CardRarity.Common)=>w.Cards.Offers[i]=new CardOffer(w.Config.Card(id),id,900+i,rarity);
    [Test]public void EveryConfiguredPriceDoublesThePreviouslyRoundedPrice()
    {
        var w=World();foreach(var c in w.Config.Data.cards)foreach(CardRarity rarity in Enum.GetValues(typeof(CardRarity)))if(c.SupportsRarity(rarity))
        {var o=new CardOffer(c,c.id,1,rarity);var price=w.ShopSettings.prices.Single(p=>p.id==c.id);float multiplier=c.category==CardCategory.Recruit||c.category==CardCategory.Command?o.Quantity:rarity==CardRarity.Legendary?3:rarity==CardRarity.Rare?2:1;Assert.That(w.ShopSettings.Price(o),Is.EqualTo(Mathf.RoundToInt(price.coins*multiplier*1.44f)*2),o.VariantId);}
    }
    [Test]public void PaidRefreshChargesIncreasingPricesAcrossShopVisitsAndRejectsInsufficientFunds()
    {
        var w=World();Shop(w);int revision=w.Cards.Revision;Assert.False(w.Cards.Roll());Assert.That(w.Cards.Revision,Is.EqualTo(revision));
        Set(w,"BattleCoins",10000);for(int i=1;i<=5;i++){int before=w.BattleCoins,price=100+200*(i-1);Assert.That(w.Cards.RollPrice,Is.EqualTo(price));Assert.True(w.Cards.Roll());Assert.That(w.BattleCoins,Is.EqualTo(before-price));Assert.True(w.LeaveShop());Shop(w);}
        Assert.That(w.Cards.PaidRolls,Is.EqualTo(5));Assert.That(w.Cards.RollPrice,Is.EqualTo(1100));
    }
    [Test]public void AdRefreshAllowsThreePerRunAndRejectsFailedDuplicateAndStaleRewards()
    {
        var w=World();Shop(w);int rev=w.Cards.Revision,coins=w.BattleCoins;Assert.False(w.Cards.AdRoll("",rev));Assert.False(w.Cards.AdRoll("stale",rev-1));
        Assert.True(w.Cards.AdRoll("a",rev));Assert.False(w.Cards.AdRoll("a",w.Cards.Revision));Assert.True(w.Cards.AdRoll("b",w.Cards.Revision));Assert.True(w.LeaveShop());Shop(w);Assert.True(w.Cards.AdRoll("c",w.Cards.Revision));Assert.False(w.Cards.AdRoll("d",w.Cards.Revision));Assert.That(w.Cards.AdRolls,Is.EqualTo(3));Assert.That(w.BattleCoins,Is.EqualTo(coins));
    }
    [Test]public void TakeAllExpandsCapacityFirstCostsNothingAndDoesNotGrantSoldGoodsTwice()
    {
        var w=World();while(w.Population<w.Build.PopulationCap)w.Spawn(w.Config.Unit("U02"),Vector2.zero);int before=w.Population;Shop(w);Offer(w,0,"C02");Offer(w,1,"C15");Offer(w,2,"C08");int coins=w.BattleCoins;
        Assert.True(w.Cards.TakeAll("all",w.Cards.Revision));Assert.That(w.Population,Is.EqualTo(before+1));Assert.That(w.Build.PopulationCap,Is.EqualTo(before+1));Assert.True(w.Cards.Sold.All(x=>x));Assert.That(w.BattleCoins,Is.EqualTo(coins));Assert.True(w.IsShopping);Assert.False(w.Cards.TakeAll("all2",w.Cards.Revision));Assert.False(w.Cards.Choose(0));Assert.That(w.Build.Stack("C08"),Is.EqualTo(1));Assert.True(w.LeaveShop());Shop(w);Assert.False(w.Cards.CanTakeAll);
    }
    [Test]public void TakeAllSkipsPopulationAndCommandOverflowsWithoutOverwritingCards()
    {
        var w=World();while(w.Population<w.Build.PopulationCap)w.Spawn(w.Config.Unit("U02"),Vector2.zero);Shop(w);Offer(w,0,"C02",CardRarity.Rare);Offer(w,1,"C20",CardRarity.Rare);Offer(w,2,"C08");for(int i=0;i<w.Cards.CommandCapacity-1;i++)w.Cards.Commands[i]=w.Config.Card("C25");int population=w.Population;
        Assert.True(w.Cards.TakeAll("all",w.Cards.Revision));Assert.That(w.Population,Is.EqualTo(population));Assert.False(w.Cards.Sold[0]);Assert.False(w.Cards.Sold[1]);Assert.True(w.Cards.Sold[2]);Assert.That(w.Cards.EmptyCommandSlots,Is.EqualTo(1));Assert.AreEqual("C25",w.Cards.Commands[0].id);
    }
    [Test]public void TakeAllHandlesLegendaryUnitPickerAfterOtherGoods()
    {
        var w=World();Shop(w);Offer(w,0,"C40",CardRarity.Legendary);Offer(w,1,"C08");Offer(w,2,"C15");Assert.True(w.Cards.TakeAll("pick",w.Cards.Revision));Assert.NotNull(w.Cards.PendingRecruit);Assert.That(w.Build.Stack("C08"),Is.EqualTo(1));Assert.True(w.Cards.ChooseRecruitUnit(3,900));Assert.True(w.IsShopping);Assert.Null(w.Cards.PendingRecruit);
    }
    [TestCase(DamageKind.Kinetic)][TestCase(DamageKind.Piercing)][TestCase(DamageKind.Explosive)]public void IronFistOnlyBoostsHeavyTargetsForTwelveSeconds(DamageKind kind)
    {
        var w=World();w.Profile.commandLevels[14]=1;w.Cards.Commands[0]=w.Config.Card("C41");Assert.True(w.CastCommand(0,Vector2.zero));var source=w.Entities[0];Assert.That(source.ironFistUntil,Is.EqualTo(12).Within(.001));
        var heavy=w.Spawn(w.Config.Unit("E02"),new Vector2(20,20));var light=w.Spawn(w.Config.Unit("E01"),new Vector2(25,20));heavy.frozenUntil=light.frozenUntil=999;float before=heavy.hp,lightBefore=light.hp;
        w.QueueDamage(heavy,source,10,kind);w.QueueDamage(light,source,10,kind);w.Tick();Assert.That(before-heavy.hp,Is.EqualTo(CombatMath.Damage(12,kind,true,heavy.armor)*w.Stage.enemyDamageTakenMultiplier).Within(.001));Assert.That(lightBefore-light.hp,Is.EqualTo(CombatMath.Damage(10,kind,false,light.armor)*w.Stage.enemyDamageTakenMultiplier).Within(.001));
        source.ironFistUntil=w.GameTime;before=heavy.hp;w.QueueDamage(heavy,source,10,kind);w.Tick();Assert.That(before-heavy.hp,Is.EqualTo(CombatMath.Damage(10,kind,true,heavy.armor)*w.Stage.enemyDamageTakenMultiplier).Within(.001));
    }
    [TestCase(false)][TestCase(true)]public void BothBomberDetonationsStopAtHalfTheOldRadius(bool natural)
    {
        var w=World();foreach(var u in w.Entities)if(u.Alive)u.position=u.previousPosition=new Vector2(50+u.slot,50);var inside=w.Entities[0];var outside=w.Entities[1];inside.position=inside.previousPosition=new Vector2(.5f,0);outside.position=outside.previousPosition=Vector2.right;
        var bomber=w.Spawn(w.Config.Unit("E04"),Vector2.zero);bomber.isArmed=true;int visuals=0;w.ExplosionArtRequested+=(p,r,poison)=>{Assert.That(poison,Is.EqualTo(ExplosionKind.Poison));Assert.That(r,Is.EqualTo(.9f));visuals++;};float hp=inside.hp,outHp=outside.hp;
        if(natural){var h=w.Hazards[0];h.active=true;h.kind=HazardKind.Bomber;h.sourceSlot=bomber.slot;h.sourceGeneration=bomber.generation;h.trigger=0;h.end=1;}else bomber.hp=0;
        w.Tick();Assert.Less(inside.hp,hp);Assert.That(outside.hp,Is.EqualTo(outHp));Assert.That(visuals,Is.EqualTo(1));
    }
    [Test]public void ExplosionSequencesHaveEightFramesPauseAtTheSameGameTimeAndExpire()
    {
        var go=new GameObject("ExplosionTest");try{var v=go.AddComponent<LegionExplosionSprites>();foreach(bool toxic in new[]{false,true}){Assert.That(LegionExplosionSprites.LoadFrames(toxic).Length,Is.EqualTo(8));v.Emit(Vector2.one,.9f,10,toxic);v.Present(10.25f);var r=go.GetComponentsInChildren<SpriteRenderer>().First(x=>x.enabled);var frame=r.sprite;v.Present(10.25f);Assert.AreSame(frame,r.sprite);Assert.That(frame.name,Does.EndWith("_2"));v.Present(10.9f);Assert.False(r.enabled);}}finally{UnityEngine.Object.DestroyImmediate(go);}
    }
    private sealed class Ads:IPlatformService{public bool RewardedAdsAvailable=>true;public Action<bool,string> Complete;public void ShowRewarded(string p,Action<bool,string> done){Complete=done;}}
    [Test]public void AimToggleSwitchEmptySlotAndRepeatedAdCallbacksWorkThroughController()
    {
        Assert.Null(GameBootstrap.Instance);var root=new GameObject("IsolatedShop16");root.SetActive(false);PauseService pause=null;
        try
        {
            var boot=root.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{boot});pause=root.AddComponent<PauseService>();Set(boot,"Pause",pause);Set(boot,"Pools",root.AddComponent<PoolService>());Set(boot,"Assets",root.AddComponent<AssetService>());
            var w=World();var meta=root.AddComponent<LegionMetaService>();Set(meta,"Profile",w.Profile);Set(boot,"LegionMeta",meta);Set(boot,"LegionConfig",w.Config);var ads=new Ads();Set(boot,"Platform",ads);
            var game=root.AddComponent<LegionGameController>();Set(game,"World",w);var ui=new LegionUi(root.transform,UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset"));Field(game,"ui",ui);Field(game,"effectPrefab",Resources.Load<GameObject>("Legion/Effects/Effect"));Call(game,"BuildHud");Call(game,"RefreshHud");w.Cards.Commands[0]=w.Config.Card("C25");w.Cards.Commands[1]=w.Config.Card("C20");
            Assert.True(game.BeginAim(0,Vector2.zero));Assert.True(pause.IsPaused);Assert.True(ui.Root.Find("CommandDetails").gameObject.activeSelf);Assert.False(game.BeginAim(2,Vector2.zero));Assert.True(pause.IsPaused);Assert.True(game.BeginAim(1,Vector2.zero));Assert.That((int)game.GetType().GetField("aimSlot",Flags).GetValue(game),Is.EqualTo(1));Assert.False(game.BeginAim(1,Vector2.zero));Assert.False(pause.IsPaused);Assert.False(ui.Root.Find("CommandDetails").gameObject.activeSelf);Assert.True(game.BeginAim(0,Vector2.zero));game.CancelAim();Assert.False(pause.IsPaused);
            Shop(w);int before=w.Cards.Revision;Call(game,"RequestShopAd",false);Assert.NotNull(ads.Complete);ads.Complete(true,"duplicate");ads.Complete(true,"duplicate");Assert.That(w.Cards.AdRolls,Is.EqualTo(1));Assert.That(w.Cards.Revision,Is.EqualTo(before+1));
            Call(game,"RequestShopAd",false);w.Cards.Draw(DraftSource.Level);before=w.Cards.Revision;ads.Complete(true,"late");Assert.That(w.Cards.AdRolls,Is.EqualTo(1));Assert.That(w.Cards.Revision,Is.EqualTo(before));
        }
        finally{if(pause!=null)pause.ClearAll();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{null});UnityEngine.Object.DestroyImmediate(root);}
    }
}


