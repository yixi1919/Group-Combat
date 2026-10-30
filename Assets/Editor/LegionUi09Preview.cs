using System;
using System.IO;
using System.Reflection;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Isolated preview: no Awake, save loading, scene changes or writes to the player's profile.
public static class LegionUi09Preview
{
    private const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    private static void Set(object target,string property,object value)=>target.GetType().GetProperty(property,Flags).GetSetMethod(true).Invoke(target,new[]{value});
    private static void Field(object target,string field,object value)=>target.GetType().GetField(field,Flags).SetValue(target,value);
    private static void Call(object target,string method)=>target.GetType().GetMethod(method,Flags).Invoke(target,null);
    private static int width=540,height=960;private static string output="Development/Verification39";
    public static void RenderPhone(){width=360;height=800;output="Development/Verification39/Phone360";try{Render();}finally{width=540;height=960;output="Development/Verification39";}}
    public static void Render()
    {
        if(Application.isPlaying||GameBootstrap.Instance!=null)throw new InvalidOperationException("Requires idle editor without a live bootstrap.");
        Directory.CreateDirectory(output);var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(width,height,24);var tex=new Texture2D(width,height,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        GameObject root=null;
        try
        {
            root=new GameObject("IsolatedResearchPreview");SceneManager.MoveGameObjectToScene(root,scene);root.SetActive(false);
            var boot=root.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{boot});
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var profile=new LegionProfile{coins=48250,diamonds=3260,blindBoxes=1,adTickets=8};ProgressionRules.EnsureFields(profile);
            var meta=root.AddComponent<LegionMetaService>();Set(meta,"Profile",profile);Set(meta,"IsReadOnly",true);Field(meta,"config",config.Data);
            Set(boot,"LegionMeta",meta);Set(boot,"LegionConfig",config);Set(boot,"Assets",root.AddComponent<AssetService>());Set(boot,"Platform",new OfflinePlatformService());meta.RefreshDay(DateTime.UtcNow);
            var visual=new GameObject("UI");SceneManager.MoveGameObjectToScene(visual,scene);var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");var ui=new LegionUi(visual.transform,font);
            var camGo=new GameObject("Camera");SceneManager.MoveGameObjectToScene(camGo,scene);var camera=camGo.AddComponent<Camera>();camera.scene=scene;camera.targetTexture=rt;camera.transform.position=Vector3.back*10;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=LegionUi.Ink;
            var canvas=ui.Root.GetComponentInParent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;ui.Root.anchorMin=Vector2.zero;ui.Root.anchorMax=Vector2.one;
            var controller=root.AddComponent<LegionBaseController>();Field(controller,"ui",ui);Call(controller,"BuildShell");Field(controller,"tab",2);Call(controller,"Draw");Capture(camera,tex,rt,"research");
            Call(controller,"ShowUnits");Capture(camera,tex,rt,"units");var units=ui.Root.Find("LegionUnitResearch");units.gameObject.SetActive(false);
            Call(controller,"ShowCommands");Capture(camera,tex,rt,"commands");ui.Root.Find("LegionCommandLibrary").gameObject.SetActive(false);
            Call(controller,"ShowEnhancements");Capture(camera,tex,rt,"enhancements");ui.Root.Find("LegionEnhancements").gameObject.SetActive(false);
            var game=root.AddComponent<LegionGameController>();game.font=font;Field(game,"ui",ui);var world=new CombatWorld(config,profile,0,94);world.StartRun();Set(game,"World",world);
            typeof(CombatWorld).GetProperty("IsChoosing",Flags).GetSetMethod(true).Invoke(world,new object[]{true});world.Cards.Draw(DraftSource.Level);
            world.Cards.Offers[0]=new CardOffer(config.Card("C01"),"C01",901,CardRarity.Common);world.Cards.Offers[1]=new CardOffer(config.Card("C02"),"C02",902,CardRarity.Rare);world.Cards.Offers[2]=new CardOffer(config.Card("C33"),"C33",903,CardRarity.Legendary);
            world.Cards.Sold[0]=true;
            Call(game,"ShowChoices");Capture(camera,tex,rt,"choices");
            ((RectTransform)typeof(LegionGameController).GetField("modal",Flags).GetValue(game)).gameObject.SetActive(false);Field(game,"modal",null);
            typeof(CombatWorld).GetProperty("IsChoosing",Flags).GetSetMethod(true).Invoke(world,new object[]{true});
            world.Cards.Draw(DraftSource.Milestone);world.Cards.Offers[0]=new CardOffer(config.Card("C40"),"C40",901,CardRarity.Legendary);world.Cards.Choose(0,901);Call(game,"ShowChoices");Capture(camera,tex,rt,"select-recruit");
            ((RectTransform)typeof(LegionGameController).GetField("modal",Flags).GetValue(game)).gameObject.SetActive(false);Field(game,"modal",null);
            var body=(RectTransform)typeof(LegionBaseController).GetField("body",Flags).GetValue(controller);
            profile.dailyActivity=40;profile.weeklyActivity=160;profile.dailyChestMask=profile.weeklyChestMask=1;profile.dailyProgress=new[]{0,1,1,0,0};Field(controller,"tab",0);Call(controller,"Draw");Capture(camera,tex,rt,"tasks");foreach(var glow in ui.Root.GetComponentsInChildren<LegionChestGlow>())glow.Sample(.49f);Capture(camera,tex,rt,"tasks-glow-bright");foreach(var glow in ui.Root.GetComponentsInChildren<LegionChestGlow>())glow.Sample(1.47f);Capture(camera,tex,rt,"tasks-glow-dim");var taskScroll=body.GetComponentInChildren<UnityEngine.UI.ScrollRect>();taskScroll.verticalNormalizedPosition=0;Capture(camera,tex,rt,"tasks-activity");taskScroll.verticalNormalizedPosition=1;
            profile.stageStars[0]=3;profile.stageStars[1]=1;profile.stageChestClaimed[0]=true;Field(controller,"tab",1);Call(controller,"Draw");Capture(camera,tex,rt,"expedition");
            // Isolated visual fixture only: show all six representative unit colors plus three abilities.
            profile.shopKinds=new[]{(int)RewardKind.UnitFragment,(int)RewardKind.UnitFragment,(int)RewardKind.UnitFragment,(int)RewardKind.UnitFragment,(int)RewardKind.UnitFragment,(int)RewardKind.UnitFragment,(int)RewardKind.CommandFragment,(int)RewardKind.EnhancementFragment,(int)RewardKind.CommandFragment};
            profile.shopIndices=new[]{0,1,4,3,5,2,1,9,6};profile.shopAmounts=new[]{3,4,5,1,3,4,2,1,4};
            for(int i=0;i<9;i++){profile.shopDiamond[i]=i%2==0;profile.shopPrices[i]=profile.shopAmounts[i]*(profile.shopDiamond[i]?15:600);profile.shopSold[i]=false;}
            Field(controller,"tab",3);Call(controller,"Draw");Capture(camera,tex,rt,"supply");var supplyScroll=body.GetComponentInChildren<UnityEngine.UI.ScrollRect>();supplyScroll.verticalNormalizedPosition=0;Capture(camera,tex,rt,"supply-shop-settings");supplyScroll.verticalNormalizedPosition=1;
            var rewards=new RewardBundle{title="获得补给"};rewards.Add(RewardKind.Diamonds,0,50,"钻石");rewards.Add(RewardKind.UnitFragment,0,3,"盾卫碎片");var rewardPanel=LegionRewardPanel.Show(ui,rewards);Capture(camera,tex,rt,"rewards");rewardPanel.gameObject.SetActive(false);
            foreach(var d in config.Data.units)if(d.IsEnemy)profile.discovered.Add(d.id);
            typeof(LegionBaseController).GetMethod("ShowEnemy",Flags).Invoke(controller,new object[]{config.Unit("E06")});Capture(camera,tex,rt,"codex");
            // Battle HUD and aiming at phone proportions; synthetic profile only.
            foreach(Transform child in ui.Root)child.gameObject.SetActive(false);
            profile.commandSlots=8;typeof(CombatWorld).GetProperty("IsChoosing",Flags).GetSetMethod(true).Invoke(world,new object[]{false});
            Set(boot,"Pause",root.AddComponent<PauseService>());Set(boot,"Pools",root.AddComponent<PoolService>());Field(game,"effectPrefab",Resources.Load<GameObject>("Legion/Effects/Effect"));game.battleCamera=camera;
            string[] commands={"C19","C20","C21","C25","C26","C28","C38","C41"};for(int i=0;i<8;i++)world.Cards.Commands[i]=config.Card(commands[i]);
            Call(game,"BuildHud");Call(game,"RefreshHud");Capture(camera,tex,rt,"battle-hud");game.BeginAim(7,Vector2.zero);Capture(camera,tex,rt,"command-detail");game.CancelAim();boot.Pause.ClearAll();
            // No save or gameplay state is loaded during preview.

        }
        finally
        {
            typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{null});
            RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);
        }
    }
    private static void Capture(Camera camera,Texture2D texture,RenderTexture rt,string name)
    {Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,width,height),0,0);texture.Apply();File.WriteAllBytes(output+"/"+name+".png",texture.EncodeToPNG());var canvas=camera.scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Canvas>(true)).FirstOrDefault(c=>c.worldCamera==camera);if(canvas!=null){var items=canvas.GetComponentsInChildren<TMP_Text>().Where(t=>t.isTextOverflowing).Select(t=>new Overflow{text=t.text,font=t.fontSize,width=t.rectTransform.rect.width,height=t.rectTransform.rect.height}).ToArray();File.WriteAllText(output+"/"+name+"-overflow.json",JsonUtility.ToJson(new Overflows{items=items},true));}}
    [Serializable]private class Overflows{public Overflow[] items;}
    [Serializable]private class Overflow{public string text;public float font,width,height;}
}




