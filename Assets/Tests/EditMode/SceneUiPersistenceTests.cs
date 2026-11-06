using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public sealed class SceneUiPersistenceTests
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public;
    GameObject context;Scene preview,scene;SceneSetup[] setup;GameBootstrap boot;LegionMetaService meta;LegionProfile profile;LegionBaseController controller;LegionUi ui;UiSceneCanvas bank;Material customMaterial;
    static void Set(object target,string name,object value)=>target.GetType().GetProperty(name,Flags).GetSetMethod(true).Invoke(target,new[]{value});
    static void Field(object target,string name,object value)=>target.GetType().GetField(name,Flags).SetValue(target,value);
    static void Call(object target,string name)=>target.GetType().GetMethod(name,Flags).Invoke(target,null);
    [SetUp]public void Setup()
    {
        setup=EditorSceneManager.GetSceneManagerSetup();preview=EditorSceneManager.NewPreviewScene();context=new GameObject("Serialized UI test data");SceneManager.MoveGameObjectToScene(context,preview);context.SetActive(false);boot=context.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{boot});
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));profile=new LegionProfile{coins=48250,diamonds=3260,adTickets=8};ProgressionRules.EnsureFields(profile);meta=context.AddComponent<LegionMetaService>();Set(meta,"Profile",profile);Set(meta,"IsReadOnly",true);Field(meta,"config",config.Data);Set(boot,"LegionMeta",meta);Set(boot,"LegionConfig",config);Set(boot,"Assets",context.AddComponent<AssetService>());Set(boot,"Platform",new OfflinePlatformService());Set(boot,"Pause",context.AddComponent<PauseService>());Set(boot,"UI",context.AddComponent<UIService>());var settings=context.AddComponent<GameSettingsService>();Set(settings,"Current",new GameSettings{bgmVolume=.25f});Set(boot,"Settings",settings);meta.RefreshDay(DateTime.UtcNow);
        scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity",OpenSceneMode.Additive);controller=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<LegionBaseController>(true)).Single();bank=controller.GetComponentInChildren<UiSceneCanvas>(true);
    }
    void Bind(){ui=new LegionUi(controller.transform,AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset"));Field(controller,"ui",ui);Call(controller,"BuildShell");meta.Changed+=()=>Call(controller,"Draw");}
    void Draw(int tab){Field(controller,"tab",tab);Call(controller,"Draw");ui.Flush();}
    [Test]public void ProgressStarsPersistOnFailureWithoutGrantingClearRewards()
    {
        var failed=new RunResult{runId=Guid.NewGuid().ToString("N"),stageIndex=0,time=400};Assert.True(meta.ClaimRun(failed));Assert.AreEqual(3,profile.stageStars[0]);Assert.AreEqual(3,failed.starMask);Assert.False(profile.IsStageCleared(0));Assert.False(profile.IsStageUnlocked(1));Assert.False(meta.Sweep(0));
        var won=new RunResult{runId=Guid.NewGuid().ToString("N"),stageIndex=0,time=540,victory=true,aliveAllies=1};Assert.True(meta.ClaimRun(won));Assert.AreEqual(7,profile.stageStars[0]);Assert.AreEqual(7,won.starMask);Assert.True(profile.IsStageCleared(0));Assert.True(profile.IsStageUnlocked(1));
    }
    [TestCase(0,1)][TestCase(30,5)][TestCase(102,17)][TestCase(600,50)]
    public void FailedRunsAlwaysAwardCoinsAndCannotBeClaimedTwice(int seconds,int expected)
    {
        int before=profile.coins;var result=new RunResult{runId=Guid.NewGuid().ToString("N"),stageIndex=0,time=seconds,victory=false,kills=0};
        Assert.True(meta.ClaimRun(result));Assert.AreEqual(expected,result.coinsAwarded);Assert.AreEqual(before+expected,profile.coins);
        Assert.Zero(result.fragmentTenthsAwarded);Assert.Zero(result.diamondsAwarded);Assert.Zero(result.blindBoxesAwarded);
        Assert.False(meta.ClaimRun(result));Assert.AreEqual(before+expected,profile.coins);
    }
    [Test]public void ResultHidesWholeEmptyRewardWellsAndRestoresThemOnRefresh()
    {
        var gameplay=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);
        try
        {
            var display=gameplay.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Ui54ResultPresentation>(true)).Single();
            display.summarySource.text="存活 01:42 · 生还 0\n金币 +17 · 随机碎片 +0\n钻石 +0 · 胜利盲盒 +0";display.Refresh();
            Assert.AreEqual("17",display.rewardValues[0].text);Assert.True(display.rewardValues[0].transform.parent.gameObject.activeSelf);
            for(int i=1;i<4;i++)Assert.False(display.rewardValues[i].transform.parent.gameObject.activeSelf);
            display.summarySource.text="金币 +100 · 随机碎片 +3 · 钻石 +0 · 胜利盲盒 +1";display.Refresh();
            Assert.False(display.rewardValues[1].transform.parent.gameObject.activeSelf);Assert.True(display.rewardValues[2].transform.parent.gameObject.activeSelf);Assert.True(display.rewardValues[3].transform.parent.gameObject.activeSelf);
            Assert.That(((RectTransform)display.rewardValues[2].transform.parent).anchorMin.x,Is.EqualTo(.295f).Within(.001f));
        }
        finally{EditorSceneManager.CloseScene(gameplay,true);}
    }
    [TearDown]public void Cleanup()
    {
        typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{null});if(scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);EditorSceneManager.ClosePreviewScene(preview);EditorSceneManager.RestoreSceneManagerSetup(setup);if(customMaterial!=null)UnityEngine.Object.DestroyImmediate(customMaterial);
    }
    [Test]public void AuthoredResearchLayoutAndFontSurviveRefreshAndPageSwitchWithoutRecreation()
    {
        var page=bank.pages.Single(v=>v.id=="Research").root;var hero=(RectTransform)page.Find("UnitResearchEntry");int identity=hero.GetInstanceID();hero.anchorMin=new Vector2(.02f,.65f);hero.anchorMax=new Vector2(.98f,.90f);
        var text=hero.GetComponentsInChildren<TMP_Text>().Single(t=>t.text=="单位研究");text.fontSizeMax=73;text.fontSizeMin=48;customMaterial=new Material(text.fontSharedMaterial);customMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth,.13f);text.fontSharedMaterial=customMaterial;
        Bind();Draw(2);profile.coins+=100;Draw(2);Draw(1);Draw(2);
        var live=(RectTransform)ui.Root.Find("Content/UnitResearchEntry");Assert.AreEqual(identity,live.GetInstanceID());Assert.AreEqual(new Vector2(.02f,.65f),live.anchorMin);Assert.AreEqual(new Vector2(.98f,.90f),live.anchorMax);Assert.AreEqual(73,text.fontSizeMax);Assert.AreEqual(customMaterial,text.fontSharedMaterial);Assert.That(text.fontSharedMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth),Is.EqualTo(.13f).Within(.001f));
    }
    [Test]public void RebindingAnUpgradeNeverAccumulatesPurchaseCallbacks()
    {
        Bind();for(int i=0;i<6;i++)Draw(2);int price=meta.TechnologyCost;int coins=profile.coins;ui.Root.Find("Content/武器升级").GetComponentInChildren<Button>().onClick.Invoke();Assert.AreEqual(1,profile.technology);Assert.AreEqual(coins-price,profile.coins);
    }
    [Test]public void RewardListExpandsFromSceneTemplateAndBindsEveryKind()
    {
        Bind();Draw(3);var reward=new RewardBundle{title="模板扩展验证"};for(int i=0;i<25;i++)reward.entries.Add(new RewardEntry{kind=i%3==0?RewardKind.UnitFragment:i%3==1?RewardKind.CommandFragment:RewardKind.EnhancementFragment,index=i%3,amount=2,name="碎片"});var panel=LegionRewardPanel.Show(ui,reward);ui.Flush();
        var list=panel.GetComponentInChildren<UiSceneListLayout>();Assert.NotNull(list);Assert.AreEqual(25,list.transform.Cast<Transform>().Count(t=>t.gameObject.activeSelf));Assert.True(list.GetComponentsInChildren<Image>().Where(i=>i.name=="RewardArt").All(i=>i.sprite!=null));
    }
    [Test]public void SettingsSliderKeepsAuthoredHandleSizeAndUsesCurrentValue()
    {
        var template=bank.dialogs.Single(v=>v.id=="LegionSettings").root;var handle=template.GetComponentsInChildren<Slider>(true).Single(s=>s.name=="BGM").handleRect;handle.sizeDelta=new Vector2(80,0);Bind();Draw(3);LegionSettingsWindow.Show(ui);ui.Flush();var slider=ui.Root.Find("LegionSettings").GetComponentsInChildren<Slider>(true).Single(s=>s.name=="BGM");Assert.AreEqual(.25f,slider.value);Assert.AreEqual(80,slider.handleRect.sizeDelta.x);slider.SetValueWithoutNotify(.75f);ui.Flush();Assert.AreEqual(.75f,slider.value);Assert.AreEqual(80,slider.handleRect.sizeDelta.x);
    }
    [Test]public void GameplayAndBaseScenesContainAllReachableUiTemplates()
    {
        Assert.That(bank.pages.Select(v=>v.id),Is.EquivalentTo(new[]{"Tasks","Expedition","Research","Supply"}));foreach(string id in new[]{"LegionUnitResearch","LegionCommandLibrary","LegionEnhancements","LegionSettings","LegionRewards","LegionCodex"})Assert.True(bank.dialogs.Any(v=>v.id==id),id);
        var gameplay=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);try{var battle=gameplay.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();foreach(string id in new[]{"BattleShop","RewardChoice","RecruitPicker","LegionPause","LegionQuit","LegionResult","LegionSettings","LegionRewards"})Assert.True(battle.dialogs.Any(v=>v.id==id),id);}finally{EditorSceneManager.CloseScene(gameplay,true);}
    }
    [Test]public void RedesignedUnitRowTracksActualUpgradeAndNeverAddsSkinsToHomePages()
    {
        foreach(var page in bank.pages)Assert.IsEmpty(page.root.GetComponentsInChildren<Ui54Skin>(true),page.id);
        foreach(var page in bank.pages)Assert.IsEmpty(page.root.GetComponentsInChildren<Ui55Skin>(true),page.id);
        Bind();Draw(2);Call(controller,"ShowUnits");ui.Flush();var panel=ui.Root.Find("LegionUnitResearch");var row=panel.GetComponentsInChildren<Ui55ResearchRow>().First();int before=profile.levels[0];
        row.primary.onClick.Invoke();ui.Flush();Assert.AreEqual(before+1,profile.levels[0]);Assert.AreEqual("Lv."+profile.levels[0],row.level.text);Assert.That(row.stars.Length,Is.EqualTo(5));Assert.NotNull(row.portrait.sprite);
    }
    [Test]public void ResearchCardsReflectCostsAndUnlockWithoutAccumulatingCallbacks()
    {
        profile.commandFragments[0]=30;Bind();Draw(2);Call(controller,"ShowCommands");ui.Flush();var panel=ui.Root.Find("LegionCommandLibrary");var row=panel.GetComponentsInChildren<Ui55ResearchRow>().First();Assert.AreEqual("未解锁",row.level.text);Assert.AreEqual("30/10",row.fragments.text);Assert.True(row.primary.interactable);
        row.primary.onClick.Invoke();ui.Flush();Assert.AreEqual(1,profile.commandLevels[0]);Assert.AreEqual(20,profile.commandFragments[0]);Assert.AreEqual("150",row.primaryCoins.text);Assert.AreEqual("20/15",row.fragments.text);
        profile.coins=0;row.primary.onClick.Invoke();ui.Flush();Assert.AreEqual(1,profile.commandLevels[0]);Assert.False(row.primary.interactable);Assert.AreEqual("金币不足",row.status.text);
        row.detailsButton.onClick.Invoke();Assert.True(row.detailsPanel.gameObject.activeSelf);Assert.That(row.detailsPanel.body.text,Does.Contain("6秒"));row.detailsPanel.close.onClick.Invoke();Assert.False(row.detailsPanel.gameObject.activeSelf);
        var nav=panel.GetComponentInChildren<Ui55Navigation>();Assert.That(nav.tabs.Length,Is.EqualTo(4));Assert.True(nav.targets.All(t=>t!=null));
    }
    [Test]public void CodexUsesNewEnemyArtAndDiscoveryStateWithoutRevealingUnknownData()
    {
        profile.discovered.AddRange(new[]{"E01","E02","E03","E04","E05","B02"});Bind();Draw(2);Call(controller,"ShowCodex");ui.Flush();var book=ui.Root.Find("LegionCodexList").GetComponent<Ui56Codex>();Assert.AreEqual(12,book.entries.Length);Assert.IsTrue(book.entries.All(e=>e.button.gameObject.activeSelf));Assert.That(book.found.text,Does.Contain("6"));
        var crawler=book.entries.First(e=>e.definition.id=="E01");Assert.That(AssetDatabase.GetAssetPath(crawler.art.sprite),Does.Contain("Art/Codex56/Enemies/E01_Crawler.png"));Assert.GreaterOrEqual(crawler.art.sprite.texture.width,512);Assert.True(crawler.button.interactable);var unknown=book.entries.First(e=>e.definition.id=="E06");Assert.False(unknown.button.interactable);Assert.AreEqual("未发现",unknown.title.text);Assert.True(unknown.question.gameObject.activeSelf);Assert.False(unknown.boss.activeSelf);
        Assert.NotNull(book.nextPage);book.nextPage.onClick.Invoke();book.nextPage.onClick.Invoke();var boss=book.entries.First(e=>e.definition!=null&&e.definition.id=="B02");Assert.True(boss.boss.activeSelf);Assert.That(AssetDatabase.GetAssetPath(boss.art.sprite),Does.Contain("Art/Boss82/B02.png"));book.previousPage.onClick.Invoke();book.previousPage.onClick.Invoke();crawler.button.onClick.Invoke();ui.Flush();var detail=ui.Root.Find("LegionCodex").GetComponent<Ui56Codex>();Assert.AreEqual("E01",detail.selectedId);Assert.AreEqual("低",detail.health.text);Assert.AreEqual("无甲",detail.armor.text);Assert.AreEqual("中等",detail.attack.text);Assert.AreEqual("快",detail.speed.text);Assert.AreEqual(crawler.art.sprite,detail.portrait.sprite);
        for(int i=0;i<5;i++)detail.transform.Find("CodexNext").GetComponent<Button>().onClick.Invoke();ui.Flush();Assert.AreEqual("E06",detail.selectedId);Assert.False(detail.portrait.enabled);Assert.True(detail.unknown.activeSelf);Assert.AreEqual("—",detail.health.text);Assert.AreEqual("未发现",detail.enemyName.text);
        for(int i=6;i<Resources.Load<LegionGameConfig>("Legion/GameConfig").units.Count(u=>u.IsEnemy);i++)detail.transform.Find("CodexNext").GetComponent<Button>().onClick.Invoke();ui.Flush();Assert.AreEqual("B02",detail.selectedId);Assert.True(detail.portrait.enabled);Assert.True(detail.bossTag.activeSelf);detail.transform.Find("CodexNext").GetComponent<Button>().onClick.Invoke();ui.Flush();Assert.AreEqual("E01",detail.selectedId);
    }
    [Test]public void CodexNavigationClosesBothLayersAndReturnsToRequestedHomePage()
    {
        profile.discovered.Add("E01");Bind();Draw(2);Call(controller,"ShowCodex");ui.Flush();var book=ui.Root.Find("LegionCodexList").GetComponent<Ui56Codex>();book.entries[0].button.onClick.Invoke();ui.Flush();var detail=ui.Root.Find("LegionCodex").GetComponent<Ui56Codex>();Assert.True(detail.targets.All(b=>b!=null));detail.tabs[1].onClick.Invoke();ui.Flush();Assert.AreEqual(1,controller.GetType().GetField("tab",Flags).GetValue(controller));Assert.False(ui.Root.GetComponentsInChildren<Ui56Codex>().Any());
    }
    [Test]public void ResultWithAllSevenUnitKindsKeepsReadableRowsAndScrollableStats()
    {
        var gameplay=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);GameObject copy=null;
        try
        {
            var battle=gameplay.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();copy=UnityEngine.Object.Instantiate(battle.dialogs.Single(v=>v.id=="LegionResult").root.gameObject,battle.safeArea,false);copy.SetActive(true);
            var result=copy.GetComponentInChildren<Ui54ResultPresentation>();result.statsSource.text=string.Join("\n",Enumerable.Range(0,7).Select(i=>"兵种"+i+" x1   伤害 100   治疗 0"));result.Refresh();
            Assert.That(result.rows.Count(r=>r.root.gameObject.activeSelf),Is.EqualTo(7));Assert.Greater(result.statsContent.rect.height,((RectTransform)result.statsContent.parent).rect.height);Assert.True(result.rows.All(r=>r.root.rect.height>=52));Assert.AreEqual(result.statsContent,result.statsContent.parent.GetComponent<ScrollRect>().content);
        }
        finally{if(copy!=null)UnityEngine.Object.DestroyImmediate(copy);EditorSceneManager.CloseScene(gameplay,true);}
    }
}
