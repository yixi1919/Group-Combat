using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public sealed class Ui39PageTests
{
    const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    GameObject root;GameBootstrap boot;LegionBaseController controller;LegionUi ui;LegionProfile profile;
    static void Set(object o,string n,object v)=>o.GetType().GetProperty(n,Flags).GetSetMethod(true).Invoke(o,new[]{v});
    static void Field(object o,string n,object v)=>o.GetType().GetField(n,Flags).SetValue(o,v);
    static void Call(object o,string n)=>o.GetType().GetMethod(n,Flags).Invoke(o,null);
    [SetUp]public void Setup()
    {
        root=new GameObject("UI39 Isolated Test");root.SetActive(false);boot=root.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{boot});
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));profile=new LegionProfile{coins=48250,diamonds=3260,adTickets=8};ProgressionRules.EnsureFields(profile);
        var meta=root.AddComponent<LegionMetaService>();Set(meta,"Profile",profile);Set(meta,"IsReadOnly",true);Field(meta,"config",config.Data);Set(boot,"LegionMeta",meta);Set(boot,"LegionConfig",config);Set(boot,"Assets",root.AddComponent<AssetService>());Set(boot,"Platform",new OfflinePlatformService());meta.RefreshDay(DateTime.UtcNow);
        ui=new LegionUi(root.transform,AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset"));ui.Root.GetComponentInParent<Canvas>(true).transform.SetParent(null);controller=root.AddComponent<LegionBaseController>();Field(controller,"ui",ui);Call(controller,"BuildShell");meta.Changed+=()=>Call(controller,"Draw");
    }
    [TearDown]public void Cleanup(){typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{null});UnityEngine.Object.DestroyImmediate(ui.Root.GetComponentInParent<Canvas>(true).gameObject);UnityEngine.Object.DestroyImmediate(root);}
    void Draw(int tab){Field(controller,"tab",tab);Call(controller,"Draw");}
    Button Button(string n)=>ui.Root.GetComponentsInChildren<Button>(true).Single(b=>b.name==n);
    [Test]public void NavigationSelectsFourDistinctBackgroundsAndKeepsWalletSeparate()
    {
        var sprites=new System.Collections.Generic.HashSet<Sprite>();string[] names={"任务","出征","研发","补给"};
        for(int i=0;i<4;i++){Button("Navigation-"+names[i]).onClick.Invoke();Assert.AreEqual(i,ui.Theme);sprites.Add(ui.Root.Find("Background").GetComponent<Image>().sprite);}
        Assert.AreEqual(4,sprites.Count);Assert.AreEqual("48250",ui.Root.Find("WalletCoins").GetComponentInChildren<TMP_Text>(true).text);Assert.AreEqual("3260",ui.Root.Find("WalletDiamonds").GetComponentInChildren<TMP_Text>(true).text);
    }
    [Test]public void TasksHaveFiveActionsAndEightMilestonesWithRaycastTargets()
    {
        Draw(0);Assert.AreEqual(5,ui.Root.GetComponentsInChildren<RectTransform>(true).Count(r=>r.name.StartsWith("DailyTask")));var milestones=ui.Root.GetComponentsInChildren<Button>(true).Where(b=>b.name.StartsWith("Milestone")).ToArray();Assert.AreEqual(8,milestones.Length);Assert.True(milestones.All(b=>b.targetGraphic!=null&&b.targetGraphic.raycastTarget));
    }
    [Test]public void ExpeditionPreservesStageLocksChestClaimStateAndSeparateSweepButtons()
    {
        profile.stageStars[0]=3;profile.stageStars[1]=1;profile.stageChestClaimed[0]=true;Draw(1);
        Assert.AreEqual(8,ui.Root.GetComponentsInChildren<Button>(true).Count(b=>b.name.StartsWith("StageEnter")));Assert.True(Button("StageEnter0").interactable);Assert.False(Button("StageEnter3").interactable);Assert.False(Button("StageChest0").interactable);Assert.True(Button("StageChest1").interactable);Assert.True(Button("StageSweep0").interactable);Assert.False(Button("StageSweep2").interactable);
    }
    [Test]public void ResearchAndSupplyKeepAllEntryPointsAndPurchaseGuards()
    {
        Draw(2);foreach(var n in new[]{"UnitResearchEntry","强化研究","指令研究","CodexEntry"})Assert.True(Button(n).interactable,n);
        profile.coins=profile.diamonds=0;Draw(3);Assert.AreEqual(9,ui.Root.GetComponentsInChildren<Button>(true).Count(b=>b.name.StartsWith("DailyClaim")));Assert.AreEqual(9,ui.Root.GetComponentsInChildren<Button>(true).Count(b=>b.name.StartsWith("ShopBuy")));Assert.False(Button("DrawFragments50").interactable);Assert.False(Button("DrawFragments400").interactable);Assert.True(Button("SettingsButton").interactable);
        var scroll=ui.Root.GetComponentInChildren<ScrollRect>(true);scroll.verticalNormalizedPosition=.27f;Draw(3);Assert.That(ui.Root.GetComponentInChildren<ScrollRect>(true).verticalNormalizedPosition,Is.EqualTo(.27f).Within(.01f));
    }
    [Test]public void FreeSupplyClaimUpdatesWalletAndCannotBeClaimedTwice()
    {
        Draw(3);int before=profile.coins;Button("DailyClaim0").onClick.Invoke();Assert.AreEqual(before+80,profile.coins);Assert.False(Button("DailyClaim0").interactable);Assert.AreEqual((before+80).ToString(),ui.Root.Find("WalletCoins").GetComponentInChildren<TMP_Text>(true).text);
    }
    [Test]public void WeaponUpgradeAndChapterArrowKeepOriginalActions()
    {
        Draw(2);int price=boot.LegionMeta.TechnologyCost;int before=profile.coins;ui.Root.GetComponentsInChildren<RectTransform>(true).Single(r=>r.name=="武器升级").GetComponentInChildren<Button>(true).onClick.Invoke();Assert.AreEqual(1,profile.technology);Assert.AreEqual(before-price,profile.coins);
        Draw(1);ui.Root.GetComponentsInChildren<RectTransform>(true).Single(r=>r.name=="ChapterSelector").GetComponentsInChildren<Button>(true).Last().onClick.Invoke();Assert.NotNull(Button("StageEnter8"));Assert.False(Button("StageEnter8").interactable);
    }

    [Test]public void ExpeditionUsesInlineClearStatusDarkLocksAndActualFrontier()
    {
        profile.stageStars[0]=profile.stageStars[1]=1;Draw(1);
        var name=Button("StageEnter0").GetComponentsInChildren<TMP_Text>(true).Single(t=>t.text.Contains("已通关"));Assert.False(name.enableWordWrapping);Assert.That(name.text,Does.Contain("<color=#FFD633>已通关</color>"));
        Assert.False(Button("StageEnter2").GetComponentsInChildren<TMP_Text>(true).Any(t=>t.text.Contains("待挑战")));
        Assert.Less(Button("StageEnter3").image.color.grayscale,.45f);Assert.Less(Button("StageSweep2").image.color.grayscale,.45f);
        Assert.Greater(Button("StageSweep0").image.color.b,Button("StageSweep0").image.color.r);
        Assert.False(ui.Root.GetComponentsInChildren<TMP_Text>(true).Any(t=>t.name=="ExpeditionProgress"));
        Assert.IsNull(ui.Root.Find("Content").GetComponentInChildren<ScrollRect>());

    }

    [Test]public void ExpeditionReferenceLayoutBindsBadgesStarsLandscapeAndOnlyHighlightsFrontier()
    {
        profile.stageStars[0]=7;profile.stageStars[1]=1;Draw(1);
        Assert.AreEqual(24,ui.Root.GetComponentsInChildren<Image>(true).Count(i=>i.name.StartsWith("StageStar")));
        Assert.NotNull(Button("StageEnter0").transform.Find("StageBadge").GetComponent<Image>().sprite);
        Assert.AreEqual("ExpeditionBanner",ui.Root.Find("Content/ChapterPreview/Terrain").GetComponent<Image>().sprite.name);
        var current=ui.Root.GetComponentsInChildren<RectTransform>(true).Single(r=>r.name=="StageRow2").GetComponent<Outline>();Assert.AreEqual(LegionUi.Amber,current.effectColor);
        Assert.AreEqual(Color.black,ui.Root.GetComponentsInChildren<RectTransform>(true).Single(r=>r.name=="StageRow3").GetComponent<Outline>().effectColor);
        Assert.True(Button("StageChest1").GetComponentInChildren<Button>().interactable);
    }

    [Test]public void OnlyClaimableActivityChestGlowsAndClaimStopsItsAnimation()
    {
        profile.dailyActivity=40;profile.dailyChestMask=1;profile.weeklyActivity=160;profile.weeklyChestMask=1;Draw(0);
        var daily=ui.Root.Find("Content/Scroll/Content/DailyActivity");var ready=daily.Find("Milestone1");Assert.True(ready.GetComponent<Button>().interactable);Assert.IsNull(daily.Find("Milestone0").GetComponentInChildren<LegionChestGlow>());Assert.IsNull(daily.Find("Milestone2").GetComponentInChildren<LegionChestGlow>());
        var glow=ready.GetComponentInChildren<LegionChestGlow>();Assert.NotNull(glow);var image=glow.GetComponent<Image>();Assert.NotNull(image.sprite);Assert.False(image.raycastTarget);Canvas.ForceUpdateCanvases();glow.Sample(.49f);Assert.Greater(image.rectTransform.rect.width,0);float bright=image.color.a;glow.Sample(1.47f);Assert.Less(image.color.a,bright);
        ready.GetComponent<Button>().onClick.Invoke();Assert.IsNull(ui.Root.Find("Content/Scroll/Content/DailyActivity/Milestone1").GetComponentInChildren<LegionChestGlow>());Assert.False(ui.Root.Find("Content/Scroll/Content/DailyActivity/Milestone1").GetComponent<Button>().interactable);
    }

    [Test]public void SupplyShopPurchaseUsesItsLiveCurrencyAndDisablesSoldItem()
    {
        profile.coins=100000;profile.diamonds=100000;Draw(3);
        int index=Array.FindIndex(profile.shopSold,sold=>!sold);Assert.GreaterOrEqual(index,0);
        int coins=profile.coins,diamonds=profile.diamonds,price=profile.shopPrices[index];bool diamond=profile.shopDiamond[index];
        Button("ShopBuy"+index).onClick.Invoke();
        Assert.AreEqual(coins-(diamond?0:price),profile.coins);Assert.AreEqual(diamonds-(diamond?price:0),profile.diamonds);
        Assert.True(profile.shopSold[index]);Assert.False(Button("ShopBuy"+index).interactable);
    }

    [Test]public void TaskScrollSurvivesRewardRefreshAndStaysIndependentFromSupply()
    {
        Draw(0);var scroll=ui.Root.Find("Content").GetComponentInChildren<ScrollRect>();Assert.NotNull(scroll);Canvas.ForceUpdateCanvases();Assert.Greater(scroll.content.rect.height,scroll.viewport.rect.height);
        scroll.verticalNormalizedPosition=.25f;Button("TaskAction0").onClick.Invoke();
        Assert.That(ui.Root.Find("Content").GetComponentInChildren<ScrollRect>().verticalNormalizedPosition,Is.EqualTo(.25f).Within(.01f));
        Draw(3);var supply=ui.Root.Find("Content").GetComponentInChildren<ScrollRect>();Assert.That(supply.verticalNormalizedPosition,Is.EqualTo(1).Within(.01f));supply.verticalNormalizedPosition=.65f;
        Draw(0);Assert.That(ui.Root.Find("Content").GetComponentInChildren<ScrollRect>().verticalNormalizedPosition,Is.EqualTo(.25f).Within(.01f));
        Draw(3);Assert.That(ui.Root.Find("Content").GetComponentInChildren<ScrollRect>().verticalNormalizedPosition,Is.EqualTo(.65f).Within(.01f));
    }

    [Test]public void SupplyProductArtQuantityCurrencyAndSoldStateFollowLiveInventory()
    {
        profile.shopKinds[0]=(int)RewardKind.UnitFragment;profile.shopIndices[0]=4;
        profile.shopKinds[1]=(int)RewardKind.CommandFragment;profile.shopIndices[1]=1;
        profile.shopKinds[2]=(int)RewardKind.EnhancementFragment;profile.shopIndices[2]=9;
        profile.shopSold[2]=true;profile.shopAmounts[0]=7;profile.shopPrices[0]=105;profile.shopDiamond[0]=true;Draw(3);
        var content=ui.Root.Find("Content/Scroll/Content");
        var unit=content.Find("ShopItem0/ProductPortraitWell");
        Assert.AreEqual(boot.Assets.Load<Sprite>(boot.LegionConfig.Unit("U05").PortraitKey),unit.Find("ProductArt").GetComponentInChildren<Image>().sprite);
        Assert.AreEqual("×7",unit.Find("ProductQuantity").GetComponent<TMP_Text>().text);
        Assert.AreEqual(LegionUiAssets.Load("Diamonds"),Button("ShopBuy0").transform.Find("Art-Diamonds").GetComponent<Image>().sprite);
        Assert.AreEqual(LegionUiAssets.Icon(LegionCardArt.Symbol("C20")),content.Find("ShopItem1/ProductPortraitWell/ProductArt").GetComponentInChildren<Image>().sprite);
        Assert.AreEqual(LegionUiAssets.Icon(LegionCardArt.Symbol("C10")),content.Find("ShopItem2/ProductPortraitWell/ProductArt").GetComponentInChildren<Image>().sprite);
        Assert.NotNull(content.Find("ShopItem2/ProductPortraitWell/SoldOverlay"));Assert.False(Button("ShopBuy2").interactable);
        profile.shopAmounts[0]=2;profile.shopPrices[0]=30;Draw(3);
        Assert.AreEqual("×2",ui.Root.Find("Content/Scroll/Content/ShopItem0/ProductPortraitWell/ProductQuantity").GetComponent<TMP_Text>().text);
        Assert.True(Button("ShopBuy0").GetComponentsInChildren<TMP_Text>().Any(t=>t.text=="30"));
    }

}
