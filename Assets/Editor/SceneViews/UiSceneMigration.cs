using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One-time authoring migration. Runtime never runs these constructors or writes scenes.
public static class UiSceneMigration
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    const string Materials="Assets/Resources/UI/SceneMaterials/";
    static readonly Dictionary<Material,Material> persisted=new Dictionary<Material,Material>();
    static int renderWidth,renderHeight;
    static Camera verificationCamera;
    static RenderTexture verificationTarget;
    static Texture2D verificationPixels;
    static GameBootstrap boot;static LegionMetaService meta;static LegionProfile profile;static LegionConfigRepository config;
    public static Action<LegionUi,string> ExtraPreview;
    static void Set(object o,string name,object value)=>o.GetType().GetProperty(name,Flags).GetSetMethod(true).Invoke(o,new[]{value});
    static void Field(object o,string name,object value)=>o.GetType().GetField(name,Flags).SetValue(o,value);
    static T Get<T>(object o,string name)=>(T)o.GetType().GetField(name,Flags).GetValue(o);
    static void Call(object o,string name,params object[] args)=>o.GetType().GetMethod(name,Flags).Invoke(o,args.Length==0?null:args);

    [MenuItem("Legion/UI/迁移并保存场景UI（首次使用）")]
    static void FirstMigration()
    {
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/LegionBase.unity")!=null&&File.ReadAllText("Assets/Scenes/LegionBase.unity").Contains("editorPage:"))
        {Debug.LogWarning("场景UI已经迁移。请直接编辑 LegionBase / GamePlay 场景；为保护手动布局，已阻止再次覆盖。");return;}
        Bake();
    }
    public static void Bake()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||GameBootstrap.Instance!=null)throw new InvalidOperationException("Stop Play Mode before migrating UI.");
        Directory.CreateDirectory(Materials);Directory.CreateDirectory("Development/UiSceneMigration");
        var setup=EditorSceneManager.GetSceneManagerSetup();var context=EditorSceneManager.NewPreviewScene();var fake=new GameObject("UI authoring data (never saved)");SceneManager.MoveGameObjectToScene(fake,context);fake.SetActive(false);
        UiSceneCanvas.Authoring=true;persisted.Clear();
        try
        {
            boot=fake.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{boot});
            config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));meta=fake.AddComponent<LegionMetaService>();Set(meta,"IsReadOnly",true);Field(meta,"config",config.Data);
            Set(boot,"LegionConfig",config);Set(boot,"LegionMeta",meta);Set(boot,"Assets",fake.AddComponent<AssetService>());Set(boot,"Platform",new OfflinePlatformService());Set(boot,"Pause",fake.AddComponent<PauseService>());Set(boot,"UI",fake.AddComponent<UIService>());
            var settings=fake.AddComponent<GameSettingsService>();Set(settings,"Current",new GameSettings());Set(boot,"Settings",settings);
            BakeScene("Assets/Scenes/LegionBase.unity",true);BakeScene("Assets/Scenes/GamePlay.unity",false);BakeHealthBorders();
            AssetDatabase.SaveAssets();File.WriteAllText("Development/UiSceneMigration/bake-result.json","{\"success\":true,\"baseScene\":\"Assets/Scenes/LegionBase.unity\",\"battleScene\":\"Assets/Scenes/GamePlay.unity\"}");
        }
        finally
        {
            UiSceneCanvas.Authoring=false;typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{null});EditorSceneManager.ClosePreviewScene(context);EditorSceneManager.RestoreSceneManagerSetup(setup);
        }
    }
    static void Scenario(int variant)
    {
        profile=new LegionProfile{coins=48250,diamonds=3260,adTickets=8,blindBoxes=1,commandSlots=variant==3?8:3};ProgressionRules.EnsureFields(profile);Set(meta,"Profile",profile);meta.RefreshDay(DateTime.UtcNow);
        for(int i=0;i<profile.stageStars.Length;i++)profile.stageStars[i]=variant==1?0:7;
        profile.dailyActivity=variant==1?0:variant==2?40:80;profile.weeklyActivity=variant==1?0:variant==2?160:560;
        if(variant==2){profile.dailyChestMask=profile.weeklyChestMask=1;profile.stageChestClaimed[0]=true;profile.dailySupplyMask=511;profile.coins=profile.diamonds=0;}
        if(variant==3){profile.technology=10;profile.armorTechnology=100;profile.initialUnitBonus=5;}
        for(int i=0;i<9;i++){profile.shopSold[i]=variant==2;profile.shopDiamond[i]=variant!=1;profile.dailyAdProgress[i]=variant==3&&i>=3?1:0;}
        for(int i=0;i<profile.dailyProgress.Length;i++)profile.dailyProgress[i]=variant==1?0:ProgressionRules.TaskTargets[i];
    }
    static void BakeScene(string path,bool home)
    {
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);
        var controller=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MonoBehaviour>(true)).First(c=>home?c is LegionBaseController:c is LegionGameController);
        foreach(var old in controller.GetComponentsInChildren<UiSceneCanvas>(true))UnityEngine.Object.DestroyImmediate(old.gameObject);
        Scenario(0);var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");var ui=new LegionUi(controller.transform,font);Field(controller,"ui",ui);
        var canvas=ui.Root.GetComponentInParent<Canvas>();var render=new RenderTexture(1080,1920,16);var cameraObject=new GameObject("UI Bake Camera");var camera=cameraObject.AddComponent<Camera>();camera.targetTexture=render;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
        var library=new GameObject("弹窗与动态列表模板",typeof(RectTransform));library.transform.SetParent(ui.Root,false);var libRect=(RectTransform)library.transform;libRect.anchorMin=Vector2.zero;libRect.anchorMax=Vector2.one;libRect.offsetMin=libRect.offsetMax=Vector2.zero;
        var pages=new List<UiSceneCanvas.View>();var dialogs=new List<UiSceneCanvas.View>();
        if(home)
        {
            Call(controller,"BuildShell");var body=Get<RectTransform>(controller,"body");
            string[] names={"Tasks","Expedition","Research","Supply"};
            for(int tab=0;tab<4;tab++)
            {
                RectTransform master=null;
                for(int variant=0;variant<4;variant++)
                {
                    Scenario(variant);Field(controller,"tab",tab);Call(controller,"Draw");Canvas.ForceUpdateCanvases();
                    bool union=master!=null;if(master==null){master=Rect(ui.Root,names[tab]);CopyRect(body,master);pages.Add(new UiSceneCanvas.View{id=names[tab],root=master});}
                    MergeChildren(body,master,union);
                }
            }
            foreach(Transform child in body.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
            string[] methods={"ShowUnits","ShowEnhancements","ShowCommands","ShowCodex","ShowChallenge","ShowLeaderboard","ShowRefill"};
            string[] ids={"LegionUnitResearch","LegionEnhancements","LegionCommandLibrary","LegionCodexList","LegionChallenge","LegionLeaderboard","LegionRefill"};
            for(int i=0;i<methods.Length;i++)for(int variant=0;variant<2;variant++){Scenario(variant);Call(controller,methods[i]);CaptureDialog(ui,ids[i],ids[i],library.transform,dialogs);}
            Scenario(0);Call(controller,"ConfirmStage",0);CaptureDialog(ui,"LegionStageConfirm","LegionStageConfirm",library.transform,dialogs);
            Call(controller,"ShowEnemy",config.Unit("E01"));CaptureDialog(ui,"LegionCodex","LegionCodex",library.transform,dialogs);
            Call(controller,"ConfigureExpeditionShell");
        }
        else
        {
            Scenario(0);profile.commandSlots=8;var game=(LegionGameController)controller;var world=new CombatWorld(config,profile,8,94);world.StartRun();Set(game,"World",world);
            for(int i=0;i<8;i++)world.Cards.Commands[i]=config.Card("C"+(19+i));Call(game,"BuildHud");Call(game,"RefreshHud");
            // All command slots are authored; the existing pointer handlers receive their live owner at bind time.
            for(int mode=0;mode<3;mode++)for(int variant=0;variant<3;variant++)
            {
                Set(world,"IsChoosing",true);world.Cards.Draw(mode==0?DraftSource.Level:mode==1?DraftSource.Elite:DraftSource.InitialRecruit);
                string[] cards={"C01","C08","C19"};for(int i=0;i<3;i++){string id=cards[(i+variant)%3];world.Cards.Offers[i]=new CardOffer(config.Card(id),id,901+i,(CardRarity)i);world.Cards.Sold[i]=variant==2;}
                Call(game,"ShowChoices");CaptureDialog(ui,"LegionChoice",mode==0?"BattleShop":"RewardChoice",library.transform,dialogs);Field(game,"modal",null);
            }
            Set(world.Cards,"PendingRecruit",new CardOffer(config.Card("C40"),"C40",950));Call(game,"ShowChoices");CaptureDialog(ui,"LegionChoice","RecruitPicker",library.transform,dialogs);Field(game,"modal",null);Set(world.Cards,"PendingRecruit",null);
            Set(world,"IsChoosing",false);Call(game,"ShowPause");CaptureDialog(ui,"LegionPause","LegionPause",library.transform,dialogs);Field(game,"modal",null);
            Call(game,"ShowQuitConfirmation");CaptureDialog(ui,"LegionQuit","LegionQuit",library.transform,dialogs);Field(game,"modal",null);
            var result=new RunResult{victory=true,reason="关卡完成",time=600,aliveAllies=6,coinsAwarded=300,fragmentTenthsAwarded=20,diamondsAwarded=10,blindBoxesAwarded=1,starMask=7};Set(world,"Result",result);Call(game,"ShowResult");CaptureDialog(ui,"LegionResult","LegionResult",library.transform,dialogs);Field(game,"modal",null);
            var deck=ui.Root.Find("CommandDeck");var strip=Rect(deck,"指令卡排列");strip.anchorMin=new Vector2(.03f,.03f);strip.anchorMax=new Vector2(.97f,.76f);strip.offsetMin=strip.offsetMax=Vector2.zero;
            var group=strip.gameObject.AddComponent<HorizontalLayoutGroup>();group.childAlignment=TextAnchor.LowerCenter;group.childControlWidth=group.childControlHeight=group.childForceExpandWidth=group.childForceExpandHeight=false;group.spacing=12;
            foreach(Transform child in deck.Cast<Transform>().Where(t=>t.name.StartsWith("Command")&&t.GetComponent<LegionCommandPointer>()!=null).ToArray()){var r=(RectTransform)child;r.SetParent(strip,false);r.anchorMin=r.anchorMax=new Vector2(.5f,0);r.sizeDelta=new Vector2(118,147.5f);}
        }
        Scenario(0);LegionSettingsWindow.Show(ui);CaptureDialog(ui,"LegionSettings","LegionSettings",library.transform,dialogs);
        var rewards=new RewardBundle{title="获得奖励"};for(int i=0;i<18;i++)rewards.Add(i%3==0?RewardKind.UnitFragment:i%3==1?RewardKind.CommandFragment:RewardKind.EnhancementFragment,i%3,3,"补给碎片");LegionRewardPanel.Show(ui,rewards);CaptureDialog(ui,"LegionRewards","LegionRewards",library.transform,dialogs);
        Canvas.ForceUpdateCanvases();
        foreach(var view in pages.Concat(dialogs)){PrepareNodes(view.root);view.root.gameObject.SetActive(false);}
        foreach(var node in ui.Root.GetComponentsInChildren<UiSceneNode>(true))Classify(node);
        PersistMaterials(ui.Root);
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;UnityEngine.Object.DestroyImmediate(cameraObject);UnityEngine.Object.DestroyImmediate(render);
        var bank=canvas.gameObject.AddComponent<UiSceneCanvas>();bank.safeArea=ui.Root;bank.pages=pages;bank.dialogs=dialogs;
        library.SetActive(false);if(home)pages.First(v=>v.id=="Research").root.gameObject.SetActive(true);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);EditorSceneManager.CloseScene(scene,true);
    }
    static RectTransform Rect(Transform parent,string name){var r=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;r.SetParent(parent,false);return r;}
    static void CopyRect(RectTransform a,RectTransform b){b.anchorMin=a.anchorMin;b.anchorMax=a.anchorMax;b.pivot=a.pivot;b.offsetMin=a.offsetMin;b.offsetMax=a.offsetMax;b.localScale=a.localScale;}
    static void CaptureDialog(LegionUi ui,string objectName,string id,Transform library,List<UiSceneCanvas.View> views)
    {
        var source=(RectTransform)ui.Root.Find(objectName);if(source==null)throw new InvalidOperationException("Dialog not created: "+objectName);
        var view=views.FirstOrDefault(v=>v.id==id);
        if(view==null){var root=UnityEngine.Object.Instantiate(source,library,false);root.name=objectName;view=new UiSceneCanvas.View{id=id,root=root};views.Add(view);}
        else MergeChildren(source,view.root,true);
        if(source.GetComponent<LegionChoiceGuard>()!=null&&view.root.GetComponent<CanvasGroup>()==null)view.root.gameObject.AddComponent<CanvasGroup>();
        UnityEngine.Object.DestroyImmediate(source.gameObject);
    }
    static void MergeChildren(Transform source,Transform target,bool union=false)
    {
        foreach(Transform child in source)
        {
            var marker=child.GetComponent<UiSceneNode>();if(marker==null)continue;
            var existing=target.Cast<Transform>().FirstOrDefault(t=>{var n=t.GetComponent<UiSceneNode>();return n!=null&&n.key==marker.key&&n.slot==marker.slot;});
            if(existing==null){var copy=UnityEngine.Object.Instantiate(child,target,false);copy.name=child.name;copy.SetSiblingIndex(child.GetSiblingIndex());copy.GetComponent<UiSceneNode>().logicalParent=target;if(union)copy.gameObject.SetActive(false);}
            else MergeChildren(child,existing,union);
        }
    }
    static void PrepareNodes(RectTransform root)
    {
        foreach(var scroll in root.GetComponentsInChildren<ScrollRect>(true))
        {
            var parent=scroll.content;if(parent.childCount==0)continue;
            bool list=root.name=="LegionUnitResearch"||root.name=="LegionEnhancements"||root.name=="LegionCommandLibrary"||root.name=="LegionRewards";
            if(!list)continue;var layout=parent.gameObject.GetComponent<UiSceneListLayout>();if(layout==null)layout=parent.gameObject.AddComponent<UiSceneListLayout>();layout.columns=root.name=="LegionRewards"?3:1;layout.rowHeight=root.name=="LegionRewards"?160:root.name=="LegionCommandLibrary"?282:263;layout.spacing=new Vector2(16,17);
        }
    }
    static void Classify(UiSceneNode node)
    {
        string name=node.name;node.bindGraphic=node.GetComponent<Button>()!=null||node.GetComponent<LegionUiIcon>()!=null||node.key.StartsWith("Portrait/")||name=="Background"||name=="Terrain"||name.Contains("StageRow")||name.Contains("StageBadge")||name.Contains("StageStar")||name=="SoldOverlay"||name=="Fill"||name=="Experience"||name=="BossHealth"||name.StartsWith("Offer");
        if(node.GetComponent<LegionChestGlow>()!=null)node.preserveDesign=false;
        if(name=="RewardArt"||name=="CardArt"||name=="EnemyPortrait"||name=="RarityStripe")node.bindGraphic=true;
        if(name=="Content"&&(node.logicalParent.name=="SafeArea"||node.GetComponent<UiSceneListLayout>()!=null))node.preserveDesign=false;
        if(node.transform.parent!=null&&node.transform.parent.GetComponent<Slider>()!=null)node.preserveDesign=false;
        foreach(var b in node.GetComponents<Button>())b.onClick.RemoveAllListeners();
    }
    static void PersistMaterials(Transform root)
    {
        foreach(var graphic in root.GetComponentsInChildren<Graphic>(true))
        {
            var text=graphic as TMP_Text;var material=text!=null?text.fontSharedMaterial:graphic.material;
            if(material==null||!string.IsNullOrEmpty(AssetDatabase.GetAssetPath(material)))continue;
            if(!persisted.TryGetValue(material,out var saved)){string path=Materials+RegexName(material.name)+".mat";saved=AssetDatabase.LoadAssetAtPath<Material>(path);if(saved==null){saved=new Material(material){hideFlags=HideFlags.None};AssetDatabase.CreateAsset(saved,path);}persisted.Add(material,saved);}
            if(text!=null)text.fontSharedMaterial=saved;else graphic.material=saved;
        }
    }
    static string RegexName(string name)=>System.Text.RegularExpressions.Regex.Replace(name,@"[^\w\-]","_");
    static void BakeHealthBorders()
    {
        foreach(string guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Resources/Legion/Units"}))
        {
            string path=AssetDatabase.GUIDToAssetPath(guid);var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var view=root.GetComponent<LegionUnitView>();if(view==null||view.health==null)continue;
                var outline=root.transform.Find("HealthOutline");if(outline==null){outline=new GameObject("HealthOutline").transform;outline.SetParent(root.transform,false);}
                var edges=new SpriteRenderer[4];const float thickness=.008f,width=.35f,height=.0275f;
                for(int i=0;i<4;i++)
                {
                    var child=outline.Find("BlackEdge"+i);if(child==null){child=new GameObject("BlackEdge"+i).transform;child.SetParent(outline,false);}var renderer=child.GetComponent<SpriteRenderer>();if(renderer==null)renderer=child.gameObject.AddComponent<SpriteRenderer>();edges[i]=renderer;
                    renderer.sprite=view.health.sprite;renderer.sharedMaterial=view.health.sharedMaterial;renderer.color=Color.black;bool horizontal=i<2;var size=renderer.sprite.bounds.size;child.localScale=new Vector3((horizontal?width+2*thickness:thickness)/size.x,(horizontal?thickness:height+2*thickness)/size.y,1);child.localPosition=horizontal?new Vector3(0,(i==0?1:-1)*(height+thickness)*.5f,0):new Vector3((i==2?-1:1)*(width+thickness)*.5f,0,0);
                }
                Field(view,"healthOutline",outline);Field(view,"healthEdges",edges);outline.gameObject.SetActive(false);PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
    }

    public static void ValidateBindings()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||GameBootstrap.Instance!=null)throw new InvalidOperationException("Idle editor required.");
        var setup=EditorSceneManager.GetSceneManagerSetup();var context=EditorSceneManager.NewPreviewScene();var fake=new GameObject("Read-only UI binding verification");SceneManager.MoveGameObjectToScene(fake,context);fake.SetActive(false);
        Directory.CreateDirectory(PreviewDirectory);string log=PreviewDirectory+"/binding-check.txt";File.WriteAllText(log,"");
        try
        {
            boot=fake.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{boot});config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));meta=fake.AddComponent<LegionMetaService>();Set(meta,"IsReadOnly",true);Field(meta,"config",config.Data);
            Set(boot,"LegionConfig",config);Set(boot,"LegionMeta",meta);Set(boot,"Assets",fake.AddComponent<AssetService>());Set(boot,"Platform",new OfflinePlatformService());Set(boot,"Pause",fake.AddComponent<PauseService>());Set(boot,"UI",fake.AddComponent<UIService>());var settings=fake.AddComponent<GameSettingsService>();Set(settings,"Current",new GameSettings());Set(boot,"Settings",settings);
            foreach(bool home in new[]{true,false})
            {
                Scenario(0);var scene=EditorSceneManager.OpenScene(home?"Assets/Scenes/LegionBase.unity":"Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);
                var controller=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MonoBehaviour>(true)).First(c=>home?c is LegionBaseController:c is LegionGameController);
                var ui=new LegionUi(controller.transform,AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset"));Field(controller,"ui",ui);
                if(renderWidth>0)
                {
                    var cam=new GameObject("Serialized UI verification camera");SceneManager.MoveGameObjectToScene(cam,scene);verificationCamera=cam.AddComponent<Camera>();verificationCamera.transform.position=Vector3.back*10;verificationTarget=new RenderTexture(renderWidth,renderHeight,24);verificationPixels=new Texture2D(renderWidth,renderHeight,TextureFormat.RGB24,false);verificationCamera.targetTexture=verificationTarget;
                    var canvas=ui.Root.GetComponentInParent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=verificationCamera;canvas.planeDistance=1;
                }
                if(home)
                {
                    Call(controller,"BuildShell");
                    for(int variant=0;variant<4;variant++)for(int tab=0;tab<4;tab++){Scenario(variant);Field(controller,"tab",tab);Call(controller,"Draw");ui.Flush();if(variant==0)Capture(ui,new[]{"tasks","expedition","research","supply"}[tab]);File.AppendAllText(log,"Page "+tab+" / state "+variant+" OK\n");}
                    foreach(string method in new[]{"ShowUnits","ShowEnhancements","ShowCommands","ShowCodex","ShowChallenge","ShowLeaderboard","ShowRefill"}){Call(controller,method);ui.Flush();Capture(ui,method);File.AppendAllText(log,method+" OK\n");var opened=ui.Root.GetComponentsInChildren<UiPanel>().Where(p=>p.transform.parent==ui.Root).ToArray();foreach(var panel in opened)panel.gameObject.SetActive(false);}
                    Call(controller,"RebuildCommands",(RectTransform)ui.Root.Find("LegionCommandLibrary"));ui.Flush();File.AppendAllText(log,"Command refresh OK\n");
                    ClosePreviewDialogs(ui);Call(controller,"ConfirmStage",0);ui.Flush();Capture(ui,"stage-confirm");ClosePreviewDialogs(ui);Call(controller,"ShowEnemy",config.Unit("E01"));ui.Flush();Capture(ui,"enemy-codex");
                }
                else
                {
                    Scenario(0);var game=(LegionGameController)controller;var world=new CombatWorld(config,profile,0,94);world.StartRun();Set(game,"World",world);Call(game,"BuildHud");ui.Flush();Call(game,"RefreshHud");Capture(ui,"battle-hud");File.AppendAllText(log,"HUD OK\n");
                    for(int mode=0;mode<3;mode++){Set(world,"IsChoosing",true);world.Cards.Draw(mode==0?DraftSource.Level:mode==1?DraftSource.Elite:DraftSource.InitialRecruit);world.Cards.Offers[0]=new CardOffer(config.Card("C01"),"C01",1);world.Cards.Offers[1]=new CardOffer(config.Card("C08"),"C08",2);world.Cards.Offers[2]=new CardOffer(config.Card("C19"),"C19",3);Call(game,"ShowChoices");ui.Flush();Capture(ui,"choice-"+mode);if(mode==0){world.Cards.Sold[1]=true;Set(world,"BattleCoins",0);Call(game,"ShowChoices");ui.Flush();Capture(ui,"shop-states");}File.AppendAllText(log,"Choice "+mode+" OK\n");}
                    Set(world.Cards,"PendingRecruit",new CardOffer(config.Card("C40"),"C40",10));Call(game,"ShowChoices");ui.Flush();Capture(ui,"recruit-picker");Set(world.Cards,"PendingRecruit",null);Set(world,"IsChoosing",false);Call(game,"ShowPause");ui.Flush();Capture(ui,"pause");Call(game,"ShowQuitConfirmation");ui.Flush();Capture(ui,"quit-confirm");
                    Set(world,"Result",new RunResult{reason="边境废墟 1",time=600,victory=true,aliveAllies=9,coinsAwarded=300,diamondsAwarded=10,blindBoxesAwarded=1,fragmentTenthsAwarded=30,starMask=7,survivorCounts=new[]{3,4,0,0,2,0,0},damageByKind=new float[]{6800,12500,0,0,1200,0,0},healingByKind=new float[]{0,0,0,0,8600,0,0}});Call(game,"ShowResult");ui.Flush();Capture(ui,"results");
                    Set(world,"Result",new RunResult{reason="队伍全灭",time=165,victory=false,coinsAwarded=10,damageByKind=new float[]{800,1250,0,0,240,0,0},healingByKind=new float[]{0,0,0,0,360,0,0}});Call(game,"ShowResult");ui.Flush();Capture(ui,"results-failure");
                }
                ClosePreviewDialogs(ui);LegionSettingsWindow.Show(ui);ui.Flush();Capture(ui,home?"base-settings":"battle-settings");ClosePreviewDialogs(ui);var rewards=new RewardBundle{title="获得奖励"};rewards.Add(RewardKind.Coins,0,300,"金币");rewards.Add(RewardKind.Diamonds,0,20,"钻石");rewards.Add(RewardKind.UnitFragment,0,5,"盾卫碎片");rewards.Add(RewardKind.UnitFragment,1,3,"步枪手碎片");rewards.Add(RewardKind.UnitFragment,4,2,"医疗兵碎片");rewards.Add(RewardKind.AdTicket,0,1,"广告券");LegionRewardPanel.Show(ui,rewards);ui.Flush();Capture(ui,home?"base-rewards":"battle-rewards");File.AppendAllText(log,(home?"Base":"Battle")+" settings/rewards OK\n");
                if(verificationTarget!=null){if(verificationCamera!=null)verificationCamera.targetTexture=null;UnityEngine.Object.DestroyImmediate(verificationTarget);UnityEngine.Object.DestroyImmediate(verificationPixels);verificationTarget=null;verificationPixels=null;verificationCamera=null;}
                EditorSceneManager.CloseScene(scene,true);
            }
            File.AppendAllText(log,"ALL BINDINGS PASSED\n");
        }
        finally{typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{null});EditorSceneManager.ClosePreviewScene(context);EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
    public static void RenderBoundPages()
    {
        try{renderWidth=540;renderHeight=960;ValidateBindings();renderWidth=360;renderHeight=800;ValidateBindings();}
        finally{renderWidth=renderHeight=0;}
    }
    static void ClosePreviewDialogs(LegionUi ui){foreach(var p in ui.Root.GetComponentsInChildren<UiPanel>())if(p.transform.parent==ui.Root)p.gameObject.SetActive(false);}
    public static void RenderAdaptivePages()
    {
        try{foreach(var size in new[]{new Vector2Int(540,960),new Vector2Int(540,1170),new Vector2Int(540,1200),new Vector2Int(768,1024)}){renderWidth=size.x;renderHeight=size.y;ValidateBindings();}}
        finally{renderWidth=renderHeight=0;}
    }
    public static string PreviewDirectory="Development/UiSceneMigration";
    static void Capture(LegionUi ui,string name)
    {
        if(verificationCamera==null)return;ui.Flush();Canvas.ForceUpdateCanvases();verificationCamera.Render();var previous=RenderTexture.active;RenderTexture.active=verificationTarget;verificationPixels.ReadPixels(new Rect(0,0,renderWidth,renderHeight),0,0);verificationPixels.Apply();RenderTexture.active=previous;
        string dir=PreviewDirectory+"/"+renderWidth+"x"+renderHeight;Directory.CreateDirectory(dir);File.WriteAllBytes(dir+"/"+name+".png",verificationPixels.EncodeToPNG());
        var overflow=ui.Root.GetComponentsInChildren<TMP_Text>().Where(t=>t.enabled&&t.isTextOverflowing).Select(t=>t.text.Replace("\n"," ")).ToArray();File.WriteAllLines(dir+"/"+name+"-overflow.txt",overflow);
        ExtraPreview?.Invoke(ui,name);
    }
}
