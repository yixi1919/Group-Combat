using System;
using System.Collections;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public sealed class LegionIntegrationTests
{
    private LegionProfile original;private bool readOnly;private int oldTargetFrameRate;
    private InputSettings.EditorInputBehaviorInPlayMode oldInputFocus;private InputSettings.BackgroundBehavior oldBackground;
    private const BindingFlags Flags=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
    private GameBootstrap Boot=>GameBootstrap.Instance;
    private static void Set(object obj,string property,object value){obj.GetType().GetProperty(property,Flags).GetSetMethod(true).Invoke(obj,new[]{value});}
    [UnitySetUp]public IEnumerator Setup()
    {
        oldTargetFrameRate=Application.targetFrameRate;Application.targetFrameRate=60;
        oldInputFocus=InputSystem.settings.editorInputBehaviorInPlayMode;oldBackground=InputSystem.settings.backgroundBehavior;
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        if(Boot==null)new GameObject("[GameBootstrap]").AddComponent<GameBootstrap>();
        yield return null;original=Boot.LegionMeta.Profile;readOnly=Boot.LegionMeta.IsReadOnly;
        Set(Boot.LegionMeta,"IsReadOnly",true);Set(Boot.LegionMeta,"Profile",new LegionProfile());Boot.LegionMeta.RefreshDay(DateTime.UtcNow);
        float deadline=Time.realtimeSinceStartup+20;while(Boot.Scenes.IsLoading&&Time.realtimeSinceStartup<deadline)yield return null;
        Boot.Scenes.Load("LegionBase");deadline=Time.realtimeSinceStartup+20;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionBaseController>()==null)&&Time.realtimeSinceStartup<deadline)yield return null;yield return null;
        Assert.NotNull(UnityEngine.Object.FindObjectOfType<LegionBaseController>());
    }
    [UnityTearDown]public IEnumerator Teardown()
    {
        if(Boot!=null){float deadline=Time.realtimeSinceStartup+20;while(Boot.Scenes.IsLoading&&Time.realtimeSinceStartup<deadline)yield return null;Boot.Scenes.Load("LegionBase");deadline=Time.realtimeSinceStartup+20;while(Boot.Scenes.IsLoading&&Time.realtimeSinceStartup<deadline)yield return null;yield return null;Set(Boot.LegionMeta,"Profile",original);Set(Boot.LegionMeta,"IsReadOnly",readOnly);}
        InputSystem.settings.editorInputBehaviorInPlayMode=oldInputFocus;InputSystem.settings.backgroundBehavior=oldBackground;Application.targetFrameRate=oldTargetFrameRate;
    }
    private static void CaptureUi(string name)
    {
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
        var canvas=UnityEngine.Object.FindObjectOfType<LegionGameController>()!=null?UnityEngine.Object.FindObjectOfType<LegionGameController>().GetComponentInChildren<Canvas>():UnityEngine.Object.FindObjectOfType<LegionBaseController>().GetComponentInChildren<Canvas>();
        var camera=Camera.main;var oldMode=canvas.renderMode;var oldCamera=canvas.worldCamera;int order=canvas.sortingOrder;float distance=canvas.planeDistance;var target=camera.targetTexture;var active=RenderTexture.active;
        var rt=new RenderTexture(540,960,24);var texture=new Texture2D(540,960,TextureFormat.RGB24,false);
        try
        {
            camera.targetTexture=rt;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;canvas.sortingOrder=30000;Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,540,960),0,0);texture.Apply();
            System.IO.Directory.CreateDirectory("Development/Verification10");System.IO.File.WriteAllBytes("Development/Verification10/"+name+".png",texture.EncodeToPNG());
        }
        finally{camera.targetTexture=target;RenderTexture.active=active;canvas.renderMode=oldMode;canvas.worldCamera=oldCamera;canvas.sortingOrder=order;canvas.planeDistance=distance;UnityEngine.Object.Destroy(texture);UnityEngine.Object.Destroy(rt);Canvas.ForceUpdateCanvases();}
    }
    [UnityTest]public IEnumerator RarityWarningsAndContinuousResearchShowActualCountsWithoutVisibleCap()
    {
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,1204);int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;
        var c=UnityEngine.Object.FindObjectOfType<LegionGameController>();var w=c.World;Set(w,"IsChoosing",true);w.Cards.Draw(false);
        w.Cards.Offers[0]=new CardOffer(Boot.LegionConfig.Card("C15"),"C15",9001,CardRarity.Common);w.Cards.Offers[1]=new CardOffer(Boot.LegionConfig.Card("C02"),"C02",9002,CardRarity.Rare);w.Cards.Offers[2]=new CardOffer(Boot.LegionConfig.Card("C08"),"C08",9003,CardRarity.Legendary);
        typeof(LegionGameController).GetMethod("ShowChoices",Flags).Invoke(c,null);yield return null;CaptureUi("rarity-choices");
        for(int i=0;i<3;i++)w.Cards.Commands[i]=Boot.LegionConfig.Card("C25");w.Cards.Offers[0]=new CardOffer(Boot.LegionConfig.Card("C20"),"C20",9010,CardRarity.Rare);
        typeof(LegionGameController).GetMethod("ShowChoices",Flags).Invoke(c,null);yield return null;
        var texts=GameObject.Find("LegionChoice").GetComponentsInChildren<TMPro.TMP_Text>();var warning=System.Array.Find(texts,t=>t.text=="还剩0个空余的卡槽");Assert.NotNull(warning);Assert.Greater(warning.color.r,.8f);Assert.Less(warning.color.g,.5f);CaptureUi("full-command-warning");Set(w,"BattleCoins",10000);Assert.True(w.Cards.Choose(0));for(int i=0;i<3;i++)Assert.That(w.Cards.Commands[i].id,Is.EqualTo("C25"));
        Boot.Scenes.Load("LegionBase");guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionBaseController>()==null)&&guard++<600)yield return null;yield return null;
        var m=Boot.LegionMeta;m.Profile.coins=1000000;m.Profile.enhancementFragments[7]=1000;int price=m.EnhancementCost("C08");Assert.True(m.UpgradeEnhancement("C08"));Assert.True(m.UpgradeEnhancement("C08"));Assert.That(m.EnhancementCost("C08"),Is.EqualTo(price+30));m.Profile.enhancementLevels[14]=11;
        var view=UnityEngine.Object.FindObjectOfType<LegionBaseController>();typeof(LegionBaseController).GetMethod("ShowEnhancements",Flags).Invoke(view,null);yield return null;
        var panel=GameObject.Find("LegionEnhancements");foreach(var t in panel.GetComponentsInChildren<TMPro.TMP_Text>()){Assert.False(t.text.Contains("/100"));Assert.False(t.text.Contains("每日升"));Assert.False(t.text.Contains("/61"));}CaptureUi("research-current-level");
        m.Profile.enhancementLevels[7]=99;Assert.True(m.UpgradeEnhancement("C08"));Assert.That(m.Profile.EnhancementLevel("C08"),Is.EqualTo(100));Assert.False(m.UpgradeEnhancement("C08"));
    }
    [UnityTest]public IEnumerator NewFocusCommandCanBeUnlockedAndAppearsInResearchWithFixedBait()
    {
        var p=Boot.LegionMeta.Profile;p.commandFragments[12]=10;Assert.True(Boot.LegionMeta.UpgradeCommand(12));Assert.That(p.CommandLevel("C35"),Is.EqualTo(1));Assert.False(Boot.LegionMeta.UpgradeEnhancement("C34"));
        var view=UnityEngine.Object.FindObjectOfType<LegionBaseController>();typeof(LegionBaseController).GetMethod("ShowCommands",Flags).Invoke(view,null);yield return null;
        var library=GameObject.Find("LegionCommandLibrary");Assert.NotNull(library.transform.Find("Scroll/Content/C35"));
        typeof(LegionBaseController).GetMethod("ClosePanel",Flags).Invoke(view,new object[]{library.GetComponent<RectTransform>()});
        typeof(LegionBaseController).GetMethod("ShowEnhancements",Flags).Invoke(view,null);yield return null;
        Assert.NotNull(GameObject.Find("LegionEnhancements").transform.Find("Scroll/Content/C34"));
    }
    [UnityTest]public IEnumerator ProtectionFieldsRenderOnlyForLivingShieldUnitsAndStayFixedOutsideGrowth()
    {
        Assert.False(Boot.LegionMeta.UpgradeEnhancement("C33"));
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,101);
        int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;
        var c=UnityEngine.Object.FindObjectOfType<LegionGameController>();c.World.ApplyCard(new CardOffer(Boot.LegionConfig.Card("C33"),"C33",1));c.ShowPause();yield return null;
        var field=GameObject.Find("ProtectionField0").GetComponent<LineRenderer>();Assert.True(field.enabled);Assert.That(field.positionCount,Is.GreaterThan(20));Assert.That(Vector2.Distance(field.GetPosition(0),c.World.Entities[0].position),Is.EqualTo(.8f).Within(.01f));
        Assert.True(GameObject.Find("ProtectionField1").GetComponent<LineRenderer>().enabled);Assert.IsNull(GameObject.Find("ProtectionField2"));
        c.World.Entities[0].hp=0;yield return null;Assert.False(field.enabled);
    }
    [UnityTest]public IEnumerator CodexWrapsAndCompactPopupsBlockTheBackgroundWhileStaminaCountsDown()
    {
        var view=UnityEngine.Object.FindObjectOfType<LegionBaseController>();
        var p=Boot.LegionMeta.Profile;p.discovered.Add(Boot.LegionConfig.Data.units[6].id);
        typeof(LegionBaseController).GetMethod("ShowEnemy",Flags).Invoke(view,new object[]{Boot.LegionConfig.Data.units[6]});
        var codex=GameObject.Find("LegionCodex");
        GameObject.Find("CodexPrevious").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        var redesigned=codex.GetComponent<Ui56Codex>();int total=System.Array.FindAll(Boot.LegionConfig.Data.units,u=>u.IsEnemy).Length;Assert.AreEqual(total.ToString("00")+" / "+total.ToString("00"),redesigned.number.text);Assert.AreEqual("B02",redesigned.selectedId);
        GameObject.Find("CodexNext").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        Assert.AreEqual("01 / "+total.ToString("00"),redesigned.number.text);Assert.AreEqual("E01",redesigned.selectedId);
        typeof(LegionBaseController).GetMethod("ClosePanel",Flags).Invoke(view,new object[]{codex.GetComponent<RectTransform>()});
        p.stamina=90;p.staminaTick=DateTime.UtcNow.Ticks;
        typeof(LegionBaseController).GetMethod("Draw",Flags).Invoke(view,null);
        var countdown=(TMPro.TMP_Text)typeof(LegionBaseController).GetField("staminaCountdown",Flags).GetValue(view);Assert.NotNull(countdown);string before=countdown.text;
        yield return new WaitForSecondsRealtime(2.2f);Assert.That(countdown.text,Is.Not.EqualTo(before));
        typeof(LegionBaseController).GetMethod("ConfirmStage",Flags).Invoke(view,new object[]{0});
        var popup=GameObject.Find("LegionStageConfirm");var image=popup.GetComponent<UnityEngine.UI.Image>();Assert.True(image.raycastTarget);Assert.That(image.color.a,Is.InRange(.4f,.8f));
        var card=popup.transform.Find("PopupContent").GetComponent<RectTransform>();Assert.Greater(card.anchorMin.x,0);Assert.Less(card.anchorMax.x,1);Assert.Greater(card.anchorMin.y,.1f);Assert.Less(card.anchorMax.y,.9f);
        typeof(LegionBaseController).GetMethod("ClosePanel",Flags).Invoke(view,new object[]{popup.GetComponent<RectTransform>()});
        Boot.LegionMeta.ClearReward();Boot.LegionMeta.DailySupplyStep(0);
        var ui=(LegionUi)typeof(LegionBaseController).GetField("ui",Flags).GetValue(view);
        var reward=LegionRewardPanel.Show(ui,Boot.LegionMeta.LastReward);Assert.NotNull(reward.Find("PopupContent"));
        reward.GetComponentInChildren<UnityEngine.UI.Button>().onClick.Invoke();yield return null;Assert.IsNull(GameObject.Find("LegionRewards"));
    }
    [UnityTest]public IEnumerator SettlementsAndDailySweepAreIdempotentWithFractionCarry()
    {
        var meta=Boot.LegionMeta;var p=meta.Profile;var result=new RunResult{runId="integration-only",stageIndex=0,victory=true,time=600,aliveAllies=6,intervened=true};
        Assert.True(meta.ClaimRun(result));int coins=p.coins;Assert.False(meta.ClaimRun(result));Assert.That(p.coins,Is.EqualTo(coins));Assert.That(p.stageStars[0],Is.EqualTo(7));Assert.True(p.IsStageUnlocked(1));
        Assert.That(result.stageCoinsAwarded,Is.EqualTo(100));Assert.That(result.firstWinCoinsAwarded,Is.EqualTo(100));Assert.That(result.coinsAwarded,Is.EqualTo(200));
        string firstWin=p.firstWinDay;int blindBoxes=p.blindBoxes;for(int i=0;i<3;i++)Assert.True(meta.Sweep(0));Assert.False(meta.Sweep(0));meta.RefreshDay(DateTime.UtcNow.AddDays(1));for(int i=0;i<2;i++)Assert.True(meta.Sweep(0));Assert.That(p.blindBoxes,Is.EqualTo(blindBoxes));Assert.That(p.firstWinDay,Is.EqualTo(firstWin));Assert.That(p.completedRuns,Is.EqualTo(1));
        Assert.True(meta.ClaimAd("unique-txn",80,2));Assert.False(meta.ClaimAd("unique-txn",80,2));Assert.That(p.adsToday,Is.EqualTo(1));meta.RefreshDay(DateTime.UtcNow.AddDays(-5));Assert.That(p.adsToday,Is.EqualTo(1));
        yield return null;
    }
    [UnityTest]public IEnumerator TeachingEnemiesRenderTheirActualSpritesWarningFogAndPausedSlowProjectile()
    {
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,660066);
        int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;
        var c=UnityEngine.Object.FindObjectOfType<LegionGameController>();var w=c.World;foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=100;
        var larva=w.Spawn(w.Config.Unit("E07"),new Vector2(-2,3));larva.frozenUntil=100;var worker=w.Spawn(w.Config.Unit("E08"),new Vector2(0,3));worker.frozenUntil=100;
        var lantern=w.Spawn(w.Config.Unit("E09"),new Vector2(3,4));lantern.teachingCasting=true;lantern.teachingEnds=100;
        var mushroom=w.Spawn(w.Config.Unit("E10"),new Vector2(-3,4));mushroom.frozenUntil=100;
        var g=new SkillGeometry{shape=SkillShape.Ellipse,origin=new Vector2(-1,-2.4f),radius=1.4f,width=.9f};
        var h=(HazardRuntime)typeof(CombatWorld).GetMethod("NewHazard",Flags).Invoke(w,new object[]{mushroom,HazardKind.Spore,g,1.6f,4.5f,0});h.fraction=.03f;
        var p=w.Projectiles[0];p.active=p.linear=true;p.id=6601;p.sourceSlot=lantern.slot;p.sourceGeneration=lantern.generation;p.sourceDefinition=lantern.definition;p.position=new Vector2(1,-2.5f);p.destination=new Vector2(12,-2.5f);p.speed=2.4f;p.attack=.6f;p.expires=100;p.spawned=w.GameTime;
        yield return new WaitForSecondsRealtime(.2f);
        foreach(var id in new[]{"E07","E08","E09","E10"})Assert.True(System.Array.Exists(c.GetComponentsInChildren<LegionUnitView>(),v=>v.body.sprite==Enemy66Art.Creature(id)),id);
        Assert.True(System.Array.Exists(c.GetComponentsInChildren<LegionEffectView>(),v=>v.sprite.enabled&&v.sprite.sprite!=null&&v.sprite.sprite.name.StartsWith("Warning")));
        CaptureUi("enemies66-warning");GameObject.Find("Telemetry").GetComponentInChildren<UnityEngine.UI.Button>().onClick.Invoke();var position=p.position;float time=w.GameTime;yield return new WaitForSecondsRealtime(.2f);Assert.AreEqual(position,p.position);Assert.AreEqual(time,w.GameTime);typeof(LegionGameController).GetMethod("Resume",Flags).Invoke(c,null);
        yield return new WaitForSecondsRealtime(1.8f);Assert.True(h.active);Assert.True(h.executed);Assert.True(System.Array.Exists(c.GetComponentsInChildren<LegionEffectView>(),v=>v.sprite.enabled&&v.sprite.sprite!=null&&v.sprite.sprite.name.StartsWith("Fog")));CaptureUi("enemies66-fog");
        lantern.hp=mushroom.hp=0;yield return new WaitForSecondsRealtime(.65f);Assert.False(p.active);Assert.False(h.active);
    }
    [UnityTest]public IEnumerator FusionPreviewAndRedCloseButtonAgreeWithActualSelectionAndEnemyDamageCreatesNumbers()
    {
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,680068);
        int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;
        var c=UnityEngine.Object.FindObjectOfType<LegionGameController>();var w=c.World;var point=(Vector2)c.battleCamera.WorldToScreenPoint(Vector3.zero);Assert.True(c.BeginAim(0,point));yield return null;
        var hud=c.GetComponentInChildren<Battle68Hud>(true);Assert.NotNull(hud);Assert.True(hud.fusionPanel.activeSelf);Assert.That(hud.fusionName.text,Does.Contain(w.Config.Unit("U02").displayName));Assert.AreEqual("U02",w.FusionPreview(Vector2.zero,out int count).definition.id);Assert.AreEqual(3,count);
        Assert.That(((RectTransform)hud.fusionPanel.transform).anchorMin.x,Is.GreaterThan(.5f));var details=GameObject.Find("CommandDetails");var close=details.GetComponentInChildren<UnityEngine.UI.Button>();Assert.AreEqual("Close",close.image.sprite.name);Assert.False(System.Array.Exists(close.GetComponentsInChildren<TMPro.TMP_Text>(),t=>t.text.Contains("取消瞄准")));close.onClick.Invoke();Assert.False(Boot.Pause.IsPaused);Assert.False(hud.fusionPanel.activeSelf);
        foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=100;var enemy=w.Spawn(w.Config.Unit("E02"),Vector2.up*3);enemy.frozenUntil=100;w.QueueDamage(enemy,w.Entities[2],5,DamageKind.Kinetic);yield return new WaitForSecondsRealtime(.15f);
        var numbers=c.GetComponent<Battle68DamageNumbers>();Assert.Greater(numbers.GetComponentsInChildren<TMPro.TMP_Text>().Length,0);Assert.True(System.Array.Exists(c.GetComponentsInChildren<LegionUnitView>(),v=>v.body.sprite==Resources.Load<Sprite>(enemy.definition.spriteKey)&&v.health.enabled));
    }
    [UnityTest]public IEnumerator DeathBurstAIsBoundToActualSmallEnemyDeathsAndFreezesWithPause()
    {
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,690069);int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;
        var c=UnityEngine.Object.FindObjectOfType<LegionGameController>();var w=c.World;foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=100;
        var fx=c.GetComponent<LegionDeathBurst69>();Assert.NotNull(fx);var enemy=w.Spawn(w.Config.Unit("E07"),Vector2.up*3);enemy.hp=0;
        float deadline=Time.realtimeSinceStartup+3;SpriteRenderer burst=null;while(Time.realtimeSinceStartup<deadline&&burst==null){yield return null;burst=System.Array.Find(fx.GetComponentsInChildren<SpriteRenderer>(),r=>r.enabled&&r.gameObject.name=="DeathBurstA");}
        Assert.NotNull(burst);Assert.That(burst.sprite.name,Does.StartWith("Burst"));var owner=new object();Boot.Pause.SetPaused(owner,true);try{var sprite=burst.sprite;var color=burst.color;float time=w.GameTime;yield return new WaitForSecondsRealtime(.3f);Assert.AreEqual(time,w.GameTime);Assert.AreSame(sprite,burst.sprite);Assert.AreEqual(color,burst.color);}finally{Boot.Pause.SetPaused(owner,false);}yield return new WaitForSecondsRealtime(.35f);Assert.False(burst.enabled);
        Assert.False(System.Array.Exists(c.GetComponentsInChildren<SpriteRenderer>(),r=>r.gameObject.name=="LarvaPop"));
    }
    [UnityTest]public IEnumerator SceneEntryAimAndManualPauseReleaseTheirOwners()
    {
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,20261019);
        int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;
        var controller=UnityEngine.Object.FindObjectOfType<LegionGameController>();Assert.NotNull(controller);var world=controller.World;Assert.That(world.Population,Is.EqualTo(6));
        world.Cards.Commands[0]=Boot.LegionConfig.Card("C20");controller.BeginAim(0,new Vector2(Screen.width*0.25f,Screen.height*0.08f));Assert.True(Boot.Pause.IsPaused);float time=world.GameTime;yield return new WaitForSecondsRealtime(0.15f);Assert.That(world.GameTime,Is.EqualTo(time));
        controller.ReleaseAim(new Vector2(Screen.width*0.5f,Screen.height*0.5f));Assert.IsNull(world.Cards.Commands[0]);Assert.False(Boot.Pause.IsPaused);
        world.Cards.Commands[0]=Boot.LegionConfig.Card("C20");var footer=new Vector2(Screen.width*0.25f,Screen.height*0.08f);controller.BeginAim(0,footer);controller.UpdateAim(new Vector2(Screen.width*0.5f,Screen.height*0.5f));controller.UpdateAim(footer);controller.ReleaseAim(footer);Assert.False(Boot.Pause.IsPaused);Assert.NotNull(world.Cards.Commands[0]);
        var pauseButton=GameObject.Find("Telemetry").GetComponentInChildren<UnityEngine.UI.Button>();Assert.AreEqual("PauseButton",pauseButton.image.sprite.name);Assert.False(System.Array.Exists(pauseButton.GetComponentsInChildren<TMPro.TMP_Text>(),t=>t.text=="暂停"));pauseButton.onClick.Invoke();Assert.True(Boot.Pause.IsPaused);time=world.GameTime;yield return new WaitForSecondsRealtime(0.15f);Assert.That(world.GameTime,Is.EqualTo(time));typeof(LegionGameController).GetMethod("Resume",Flags).Invoke(controller,null);Assert.False(Boot.Pause.IsPaused);
        world.SetMoveInput(Vector2.right);typeof(LegionGameController).GetMethod("OnApplicationPause",Flags).Invoke(controller,new object[]{true});Assert.True(Boot.Pause.IsPaused);Assert.That((Vector2)typeof(CombatWorld).GetField("input",Flags).GetValue(world),Is.EqualTo(Vector2.zero));typeof(LegionGameController).GetMethod("OnApplicationPause",Flags).Invoke(controller,new object[]{false});Assert.False(Boot.Pause.IsPaused);
    }
    [UnityTest]public IEnumerator VictoryOpensResultOnceAndSceneExitUnpauses()
    {
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,44);int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;
        var controller=UnityEngine.Object.FindObjectOfType<LegionGameController>();var world=controller.World;var boss=world.Spawn(Boot.LegionConfig.Unit("B02"),new Vector2(8,8));boss.hp=0;typeof(CombatWorld).GetField("clock",Flags).SetValue(world,599.95);world.Tick();
        Assert.That(world.Outcome,Is.EqualTo(BattleOutcome.Victory));Assert.True(Boot.Pause.IsPaused);Assert.NotNull(GameObject.Find("LegionResult"));int coins=Boot.LegionMeta.Profile.coins;world.Tick();Assert.That(Boot.LegionMeta.Profile.coins,Is.EqualTo(coins));Boot.Scenes.Load("LegionBase");guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionBaseController>()==null)&&guard++<300)yield return null;yield return null;Assert.False(Boot.Pause.IsPaused);
    }
    [UnityTest]public IEnumerator TasksChestsAndDiamondFirstClearsCannotBeClaimedTwice()
    {
        var m=Boot.LegionMeta;var p=m.Profile;m.RecordTask(0);Assert.True(m.SubmitTask(0));Assert.False(m.SubmitTask(0));Assert.That(p.dailyActivity,Is.EqualTo(20));Assert.That(p.weeklyActivity,Is.EqualTo(20));
        int diamonds=p.diamonds;Assert.True(m.ClaimActivityChest(false,0));Assert.False(m.ClaimActivityChest(false,0));Assert.That(p.diamonds-diamonds,Is.EqualTo(10));
        var r=new RunResult{runId="first-0",victory=true,stageIndex=0,time=600,aliveAllies=6};m.ClaimRun(r);Assert.That(r.diamondsAwarded,Is.Zero);Assert.True(p.IsStageUnlocked(1));Assert.True(m.ClaimStageChest(0));Assert.False(m.ClaimStageChest(0));var replay=new RunResult{runId="first-1",victory=true,stageIndex=0,time=600,aliveAllies=6};m.ClaimRun(replay);Assert.That(replay.diamondsAwarded,Is.Zero);yield return null;
    }
    [UnityTest]public IEnumerator AdmissionsChargeOnceAndChallengeHasOneDailyAttempt()
    {
        var m=Boot.LegionMeta;var p=m.Profile;Assert.True(m.TryBeginRun(0));Assert.That(p.stamina,Is.EqualTo(90));Assert.False(m.TryBeginRun(0));Assert.That(p.stamina,Is.EqualTo(90));Assert.True(m.ConsumeAdmission(0,out _,out _));
        p.stageStars[0]=p.stageStars[1]=1;Assert.True(m.TryBeginRun(2,true));Assert.That(p.stamina,Is.EqualTo(75));Assert.True(m.ConsumeAdmission(2,out bool challenge,out string day));Assert.True(challenge);Assert.False(m.TryBeginRun(2,true));
        m.ClaimRun(new RunResult{runId="challenge-1",victory=true,isChallenge=true,challengeEntryDay=day,stageIndex=2,time=600,aliveAllies=6});Assert.That(p.diamonds,Is.EqualTo(50));Assert.That(p.stageStars[2],Is.Zero);
        m.ClaimRun(new RunResult{runId="challenge-2",victory=true,isChallenge=true,challengeEntryDay=day,stageIndex=2,time=600,aliveAllies=6});Assert.That(p.diamonds,Is.EqualTo(50));yield return null;
    }
    [UnityTest]public IEnumerator CommandResearchGachaAndSlotExpansionUseResourcesAndGates()
    {
        var m=Boot.LegionMeta;var p=m.Profile;p.coins=100000;p.diamonds=10000;Assert.False(m.UpgradeCommandSlots());p.stageStars[0]=1;Assert.True(m.UpgradeCommandSlots());Assert.That(p.commandSlots,Is.EqualTo(4));
        p.commandFragments[9]=10;Assert.True(m.UpgradeCommand(9));Assert.That(p.CommandLevel("C28"),Is.EqualTo(1));p.commandFragments[9]=100;Assert.True(m.UpgradeCommand(9));Assert.That(p.CommandLevel("C28"),Is.EqualTo(2));
        int gems=p.diamonds;Assert.True(m.DrawCommandFragments());int gained=0;foreach(var e in m.LastReward.entries)gained+=e.amount;Assert.That(gained,Is.EqualTo(5));Assert.That(gems-p.diamonds,Is.EqualTo(50));m.SetCamera(999);Assert.That(p.cameraSize,Is.EqualTo(12));m.SetCamera(0);Assert.That(p.cameraSize,Is.EqualTo(2.4f));yield return null;
    }
    [UnityTest]public IEnumerator SettingsOwnTheirPauseAndCameraSliderClosesCleanly()
    {
        var view=UnityEngine.Object.FindObjectOfType<LegionBaseController>();var ui=(LegionUi)typeof(LegionBaseController).GetField("ui",Flags).GetValue(view);LegionSettingsWindow.Show(ui);Assert.True(Boot.Pause.IsPaused);
        var camera=GameObject.Find("Camera").GetComponent<UnityEngine.UI.Slider>();camera.value=20;Assert.That(Boot.LegionMeta.Profile.cameraSize,Is.EqualTo(2.4f).Within(.0001f));Assert.Greater(camera.handleRect.rect.width,0);
        UnityEngine.Object.FindObjectOfType<LegionSettingsSession>().Close();yield return null;Assert.False(Boot.Pause.IsPaused);
    }
    [UnityTest]public IEnumerator DesktopF1ActuallyGrantsResourcesThroughInput()
    {
        if(Application.isMobilePlatform)Assert.Ignore("Desktop-only debug input");var keyboard=Keyboard.current;if(keyboard==null)keyboard=InputSystem.AddDevice<Keyboard>();
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F1));yield return null;yield return null;
        Assert.That(Boot.LegionMeta.Profile.coins,Is.EqualTo(1000000000));Assert.That(Boot.LegionMeta.Profile.diamonds,Is.EqualTo(10000000));Assert.That(Boot.LegionMeta.Profile.stamina,Is.EqualTo(100000));
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
    }

    [UnityTest]public IEnumerator CommandDeckShowsOnlyUnlockedPortraitCardsInOneRow()
    {
        for(int capacity=3;capacity<=8;capacity+=5)
        {
            Boot.LegionMeta.Profile.commandSlots=capacity;
            UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,20261020);
            int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;Canvas.ForceUpdateCanvases();
            var deck=GameObject.Find("CommandDeck").transform;Assert.That(((RectTransform)deck).anchorMin.y,Is.Zero);Assert.That(((RectTransform)deck).anchorMax.y,Is.Zero);float scale=((RectTransform)deck).rect.width/1080f;float expected=(((RectTransform)deck).rect.width*.94f-70*scale)/8/.8f+16*scale;Assert.That(((RectTransform)deck).rect.height,Is.EqualTo(expected).Within(.5f));yield return new WaitForSecondsRealtime(.2f);Assert.That(((RectTransform)deck).rect.height,Is.EqualTo(expected).Within(.5f),"Phone layout must not restore the old tall panel");Assert.That(((RectTransform)deck).rect.height,Is.LessThan(((RectTransform)deck.parent).rect.height*.35f));float y=0;var corners=new Vector3[4];
            var game=UnityEngine.Object.FindObjectOfType<LegionGameController>();game.World.Cards.Commands[0]=Boot.LegionConfig.Card("C26");typeof(LegionGameController).GetMethod("RefreshHud",Flags).Invoke(game,null);
            var population=GameObject.Find("Telemetry").GetComponentsInChildren<TMPro.TMP_Text>();Assert.True(System.Array.Exists(population,t=>t.text.StartsWith("人口 ")&&t.color.b>t.color.r));
            for(int j=0;j<8;j++)
            {
                var card=System.Array.Find(deck.GetComponentsInChildren<LegionCommandPointer>(true),p=>p.slot==j)?.transform;if(j>=capacity){Assert.True(card==null||!card.gameObject.activeInHierarchy);continue;}
                Assert.NotNull(card);Assert.True(card.gameObject.activeInHierarchy);var rect=(RectTransform)card;Assert.That(rect.rect.width/rect.rect.height,Is.EqualTo(.8f).Within(.01));rect.GetWorldCorners(corners);
                if(j==0)y=corners[0].y;else Assert.That(corners[0].y,Is.EqualTo(y).Within(.1));
                Assert.NotNull(card.GetComponent<LegionCommandPointer>());Assert.AreEqual(j==0?"":"空",card.GetComponentInChildren<TMPro.TMP_Text>().text);
            }
            Boot.Scenes.Load("LegionBase");guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionBaseController>()==null)&&guard++<600)yield return null;yield return null;
        }
    }

    [UnityTest]public IEnumerator DesktopF2ClearsResourcesWithoutResettingGrowthAndRestartsStaminaRecovery()
    {
        var m=Boot.LegionMeta;var p=m.Profile;m.GrantDeveloperResources();p.blindBoxes=9;p.dailyActivity=80;p.weeklyActivity=400;p.levels[0]=12;p.technology=5;p.stageStars[0]=7;p.commandSlots=6;p.commandLevels[9]=3;
        var keyboard=Keyboard.current??InputSystem.AddDevice<Keyboard>();
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F2));yield return null;yield return null;
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
        Assert.AreSame(p,m.Profile);Assert.That(p.coins+p.diamonds+p.stamina+p.adTickets+p.blindBoxes+p.dailyActivity+p.weeklyActivity,Is.Zero);
        Assert.That(p.fragmentTenths,Is.All.Zero);Assert.That(p.commandFragments,Is.All.Zero);Assert.That(p.enhancementFragments,Is.All.Zero);
        Assert.That(p.levels[0],Is.EqualTo(12));Assert.That(p.technology,Is.EqualTo(5));Assert.That(p.stageStars[0],Is.EqualTo(7));Assert.That(p.commandSlots,Is.EqualTo(6));Assert.That(p.commandLevels[9],Is.EqualTo(3));
        Assert.That(ProgressionRules.RegenRemaining(p),Is.InRange(358,360));
        ProgressionRules.Refresh(p,new DateTime(p.staminaTick,DateTimeKind.Utc).AddSeconds(360));Assert.That(p.stamina,Is.EqualTo(1));
    }
    [UnityTest]public IEnumerator DesktopF3WaitsUntilSceneTransitionFinishes()
    {
        if(Application.isMobilePlatform)Assert.Ignore("Desktop-only debug input");
        var originalProfile=Boot.LegionMeta.Profile;originalProfile.technology=5;
        Set(Boot.Scenes,"IsLoading",true);var keyboard=Keyboard.current??InputSystem.AddDevice<Keyboard>();
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F3));yield return null;yield return null;
        Assert.AreSame(originalProfile,Boot.LegionMeta.Profile);Assert.That(originalProfile.technology,Is.EqualTo(5));
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());Set(Boot.Scenes,"IsLoading",false);
        yield return null;yield return null;int guard=0;while(Boot.Scenes.IsLoading&&guard++<200)yield return null;yield return null;
        Assert.That(Boot.LegionMeta.Profile.technology,Is.Zero);Assert.AreNotSame(originalProfile,Boot.LegionMeta.Profile);
        Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("LegionBase"));
    }
    [UnityTest]public IEnumerator DesktopF3ResetsProgressAndSafelyLeavesPausedBattle()
    {
        if(Application.isMobilePlatform)Assert.Ignore("Desktop-only debug input");var m=Boot.LegionMeta;var p=m.Profile;string id=p.playerLocalId;p.cameraSize=8;
        p.coins=12345;p.diamonds=678;p.levels[0]=30;p.stars[0]=5;p.technology=10;p.stageStars[0]=7;p.stageStars[7]=7;p.commandSlots=8;p.commandLevels[9]=5;p.commandFragments[9]=90;p.fragmentTenths[0]=999;p.relicEquipped=true;p.claims.Add("old-claim");p.dailyActivity=80;p.weeklyActivity=400;p.completedRuns=20;
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,77);int guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionGameController>()==null)&&guard++<600)yield return null;yield return null;
        UnityEngine.Object.FindObjectOfType<LegionGameController>().ShowPause();Assert.True(Boot.Pause.IsPaused);
        var keyboard=Keyboard.current??InputSystem.AddDevice<Keyboard>();InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F3));yield return null;yield return null;
        guard=0;while((Boot.Scenes.IsLoading||UnityEngine.Object.FindObjectOfType<LegionBaseController>()==null)&&guard++<600)yield return null;yield return null;InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
        var reset=m.Profile;Assert.AreNotSame(p,reset);Assert.That(reset.playerLocalId,Is.EqualTo(id));Assert.That(reset.cameraSize,Is.EqualTo(8));Assert.That(reset.coins+reset.diamonds+reset.technology+reset.completedRuns+reset.dailyActivity+reset.weeklyActivity,Is.Zero);
        Assert.That(reset.levels,Is.All.EqualTo(1));Assert.That(reset.stars,Is.All.EqualTo(1));Assert.That(reset.stageStars,Is.All.Zero);Assert.That(reset.fragmentTenths,Is.All.Zero);Assert.That(reset.commandFragments,Is.All.Zero);Assert.That(reset.commandLevels[9],Is.Zero);Assert.That(reset.commandSlots,Is.EqualTo(3));Assert.That(reset.stamina,Is.EqualTo(100));Assert.IsEmpty(reset.claims);Assert.False(reset.relicEquipped);Assert.False(m.PendingAdmission);Assert.False(Boot.Pause.IsPaused);Assert.IsNull(UnityEngine.Object.FindObjectOfType<LegionGameController>());
    }

    [UnityTest]public IEnumerator CommerceRewardsAreRandomIdempotentAndTenDrawsAreDiscounted()
    {
        var m=Boot.LegionMeta;var p=m.Profile;p.diamonds=1000;p.coins=10000;
        Assert.True(m.DrawFragments(10));Assert.That(p.diamonds,Is.EqualTo(600));int pieces=0;foreach(var e in m.LastReward.entries)pieces+=e.amount;Assert.That(pieces,Is.EqualTo(50));
        int before=p.diamonds;Assert.True(m.DailySupplyStep(1));Assert.That(p.diamonds-before,Is.EqualTo(10));Assert.False(m.DailySupplyStep(1));Assert.True(m.DailySupplyStep(0));Assert.True(m.DailySupplyStep(2));
        var result=new RunResult{runId="new-first-clear",victory=true,stageIndex=0,time=590,aliveAllies=6};Assert.True(m.ClaimRun(result));Assert.True(p.IsStageUnlocked(1));Assert.That(p.blindBoxes,Is.EqualTo(1));Assert.True(m.ClaimStageChest(0));Assert.False(m.ClaimStageChest(0));
        Assert.True(m.OpenBlindBox());Assert.That(p.blindBoxes,Is.Zero);Assert.False(m.OpenBlindBox());
        var failed=new RunResult{runId="new-failure",victory=false,stageIndex=0,time=300,aliveAllies=0};Assert.True(m.ClaimRun(failed));Assert.That(failed.coinsAwarded,Is.GreaterThan(0).And.LessThan(result.coinsAwarded));Assert.That(failed.fragmentTenthsAwarded,Is.Zero);Assert.That(failed.blindBoxesAwarded,Is.Zero);yield return null;
    }
    [UnityTest]public IEnumerator SweepsAllowThreeFreeAndSevenVoucherAttemptsWithoutBlindBoxes()
    {
        var m=Boot.LegionMeta;var p=m.Profile;p.stageStars[0]=1;p.stamina=1000;p.adTickets=7;p.blindBoxes=2;
        for(int i=0;i<3;i++)Assert.True(m.SweepReward(0));Assert.False(m.SweepReward(0));Assert.That(p.sweepsToday,Is.EqualTo(3));
        for(int i=0;i<7;i++)Assert.True(m.SweepReward(0,"sweep-test-"+i,true));int coins=p.coins;Assert.False(m.SweepReward(0,"sweep-extra",true));Assert.That(p.sweepsToday,Is.EqualTo(10));Assert.That(p.coins,Is.EqualTo(coins));Assert.That(p.adTickets,Is.Zero);Assert.That(p.blindBoxes,Is.EqualTo(2));yield return null;
    }
    [UnityTest]public IEnumerator HourlyShopAndAdRefreshCannotBeDuplicatedOrRolledBack()
    {
        var m=Boot.LegionMeta;var p=m.Profile;p.coins=p.diamonds=100000;p.adTickets=3;long hour=p.shopHour;
        Assert.True(m.BuyShop(0));int gems=p.diamonds;Assert.False(m.BuyShop(0));Assert.That(p.diamonds,Is.EqualTo(gems));Assert.True(p.shopSold[0]);
        Assert.True(m.RefreshShopAd("shop-1",true));Assert.False(m.RefreshShopAd("shop-1",true));Assert.That(p.adTickets,Is.EqualTo(2));Assert.True(m.RefreshShopAd("shop-2",true));Assert.True(m.RefreshShopAd("shop-3",true));Assert.False(m.RefreshShopAd("shop-4",true));Assert.That(p.shopAdRefreshes,Is.EqualTo(3));
        var future=DateTime.UtcNow.AddHours(2);m.RefreshDay(future);Assert.Greater(p.shopHour,hour);Assert.That(p.shopSold,Is.All.False);long refreshed=p.shopHour;m.RefreshDay(DateTime.UtcNow);Assert.That(p.shopHour,Is.EqualTo(refreshed));yield return null;
    }
    [UnityTest]public IEnumerator EnhancementGrowthAllowsRepeatedUpgradesAndCommandGrowthCannotExceedTwentyPercent()
    {
        var m=Boot.LegionMeta;var p=m.Profile;p.coins=10000000;p.enhancementFragments[7]=10000;Assert.That(p.EnhancementPower("C08"),Is.EqualTo(.5f));int price=m.EnhancementCost("C08");Assert.True(m.UpgradeEnhancement("C08"));Assert.That(m.EnhancementCost("C08"),Is.EqualTo(price+15));Assert.True(m.UpgradeEnhancement("C08"));
        m.RefreshDay(DateTime.UtcNow.AddDays(1));Assert.True(m.UpgradeEnhancement("C08"));p.enhancementLevels[7]=100;Assert.That(p.EnhancementPower("C08"),Is.EqualTo(1.5f));Assert.False(m.UpgradeEnhancement("C08"));Assert.That(m.TechnologyCost,Is.EqualTo(5000));
        yield return null;
    }
    private sealed class TestAdProvider:IPlatformService
    {
        public bool RewardedAdsAvailable=>true;public int calls,failAt=3;
        public void ShowRewarded(string placement,Action<bool,string> completed){calls++;bool ok=calls!=failAt;string id="test-ad-"+Guid.NewGuid().ToString("N");completed(ok,id);completed(ok,id);}
    }
    [UnityTest]public IEnumerator ConsecutiveAdsRetainProgressAndIgnoreDuplicateCallbacks()
    {
        var previous=Boot.Platform;var provider=new TestAdProvider();Set(Boot,"Platform",provider);
        try
        {
            var view=UnityEngine.Object.FindObjectOfType<LegionBaseController>();var chain=typeof(LegionBaseController).GetMethod("DailyAdChain",Flags);chain.Invoke(view,new object[]{5});var p=Boot.LegionMeta.Profile;
            Assert.That(provider.calls,Is.EqualTo(3));Assert.That(p.dailyAdProgress[5],Is.EqualTo(2));Assert.That(p.adTickets,Is.Zero);Assert.That(p.dailySupplyMask&(1<<5),Is.Zero);
            provider.failAt=-1;chain.Invoke(view,new object[]{5});Assert.That(provider.calls,Is.EqualTo(4));Assert.That(p.adTickets,Is.EqualTo(8));Assert.That(p.adsToday,Is.EqualTo(3));Assert.That(p.dailySupplyMask&(1<<5),Is.Not.Zero);Assert.False(Boot.LegionMeta.DailySupplyStep(3,"voucher-mint",true));Assert.That(p.adTickets,Is.EqualTo(8));
            yield return null;
        }
        finally{Set(Boot,"Platform",previous);}
    }
    [UnityTest]public IEnumerator ChoiceGuardProtectsFirstPointTwoSecondsAndWaitsForRelease()
    {
        var isolatedDevices=new System.Collections.Generic.List<InputDevice>();foreach(var device in InputSystem.devices)if((device is Mouse||device is Touchscreen)&&device.enabled){isolatedDevices.Add(device);InputSystem.DisableDevice(device);}
        var go=new GameObject("GuardVerification");var guard=go.AddComponent<LegionChoiceGuard>();var mouse=InputSystem.AddDevice<Mouse>();
        try
        {
            Assert.False(guard.Ready);InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return null;
            yield return new WaitForSecondsRealtime(.25f);Assert.False(guard.Ready);InputSystem.QueueStateEvent(mouse,new MouseState());yield return null;yield return null;Assert.True(guard.Ready);
        }
        finally{InputSystem.RemoveDevice(mouse);foreach(var device in isolatedDevices)if(device.added)InputSystem.EnableDevice(device);UnityEngine.Object.Destroy(go);}
    }
    [UnityTest]public IEnumerator InfiniteTerrainRecyclesAndHealingCreatesGreenFeedback()
    {
        UnityEngine.Object.FindObjectOfType<LegionBaseController>().EnterStage(0,91);int safety=0;while(UnityEngine.Object.FindObjectOfType<LegionGameController>()==null&&safety++<200)yield return null;yield return null;
        var c=UnityEngine.Object.FindObjectOfType<LegionGameController>();Assert.That(c.ActiveTerrainTiles,Is.EqualTo(49));Assert.IsEmpty(c.World.ObstacleShapes);Assert.IsNull(GameObject.Find("EnvironmentObstacle"));var healer=c.World.Entities[5];var target=c.World.Entities[0];target.hp=50;
        typeof(CombatWorld).GetMethod("Heal",Flags).Invoke(c.World,new object[]{healer,target,10f});yield return null;Assert.NotNull(GameObject.Find("HealingBeam"));Assert.True(GameObject.Find("HealingBeam").GetComponent<LineRenderer>().enabled);Assert.NotNull(GameObject.Find("HealingCross"));
        var far=new Vector2(5000,-5000);var delta=far-c.World.Anchor;Set(c.World,"Anchor",far);foreach(var u in c.World.Entities)if(u.Alive){u.position+=delta;u.previousPosition+=delta;}c.battleCamera.transform.position=new Vector3(5000,-5000.4f,-10);yield return null;foreach(var view in c.GetComponentsInChildren<LegionUnitView>())Assert.That(view.body.sortingOrder,Is.GreaterThan(0).And.LessThan(20000));Assert.That(c.ActiveTerrainTiles,Is.EqualTo(49));Assert.NotNull(GameObject.Find("Terrain_416_-417"));
    }
    [UnityTest]public IEnumerator DeveloperNCompletesNewestStageAndUnlocksTheNext()
    {
        var keyboard=Keyboard.current??InputSystem.AddDevice<Keyboard>();InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.N));yield return null;yield return null;int safety=0;while(Boot.Scenes.IsLoading&&safety++<200)yield return null;yield return null;InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
        Assert.That(Boot.LegionMeta.Profile.stageStars[0]&1,Is.EqualTo(1));Assert.True(Boot.LegionMeta.Profile.IsStageUnlocked(1));Assert.That(Boot.LegionMeta.Profile.blindBoxes,Is.EqualTo(1));
    }
    [UnityTest]public IEnumerator ExpeditionRequiresConfirmationAndSupplyOwnsSettings()
    {
        var view=UnityEngine.Object.FindObjectOfType<LegionBaseController>();var method=typeof(LegionBaseController).GetMethod("ConfirmStage",Flags);int stamina=Boot.LegionMeta.Profile.stamina;method.Invoke(view,new object[]{0});Assert.NotNull(GameObject.Find("LegionStageConfirm"));Assert.That(Boot.LegionMeta.Profile.stamina,Is.EqualTo(stamina));Assert.IsNull(UnityEngine.Object.FindObjectOfType<LegionGameController>());
        GameObject.Find("LegionStageConfirm").SetActive(false);GameObject.Find("Navigation-任务").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();yield return null;Assert.IsNull(GameObject.Find("SettingsButton"));GameObject.Find("Navigation-补给").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();yield return null;Assert.NotNull(GameObject.Find("SettingsButton"));for(int i=0;i<9;i++){Assert.NotNull(GameObject.Find("DailySupply"+i));Assert.NotNull(GameObject.Find("ShopItem"+i));}Assert.IsNull(GameObject.Find("碎片定向目标"));
    }
}

