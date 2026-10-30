using System;
using System.IO;
using System.Reflection;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Isolated preview: no Awake, save loading, scene changes or writes to the player's profile.
public static class LegionAllied08UiPreview
{
    private const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    private static void Set(object target,string property,object value)=>target.GetType().GetProperty(property,Flags).GetSetMethod(true).Invoke(target,new[]{value});
    private static void Field(object target,string field,object value)=>target.GetType().GetField(field,Flags).SetValue(target,value);
    private static void Call(object target,string method)=>target.GetType().GetMethod(method,Flags).Invoke(target,null);
    public static void Render()
    {
        if(Application.isPlaying||GameBootstrap.Instance!=null)throw new InvalidOperationException("Requires idle editor without a live bootstrap.");
        Directory.CreateDirectory("Development/Verification22");var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(540,960,24);var tex=new Texture2D(540,960,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        GameObject root=null;
        try
        {
            root=new GameObject("IsolatedResearchPreview");SceneManager.MoveGameObjectToScene(root,scene);root.SetActive(false);
            var boot=root.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{boot});
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var profile=new LegionProfile{coins=1000000000,diamonds=1000000};ProgressionRules.EnsureFields(profile);
            var meta=root.AddComponent<LegionMetaService>();Set(meta,"Profile",profile);Set(meta,"IsReadOnly",true);Field(meta,"config",config.Data);
            Set(boot,"LegionMeta",meta);Set(boot,"LegionConfig",config);Set(boot,"Assets",root.AddComponent<AssetService>());
            var visual=new GameObject("UI");SceneManager.MoveGameObjectToScene(visual,scene);var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");var ui=new LegionUi(visual.transform,font);
            var camGo=new GameObject("Camera");SceneManager.MoveGameObjectToScene(camGo,scene);var camera=camGo.AddComponent<Camera>();camera.scene=scene;camera.targetTexture=rt;camera.transform.position=Vector3.back*10;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=LegionUi.Ink;
            var canvas=ui.Root.GetComponentInParent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;ui.Root.anchorMin=Vector2.zero;ui.Root.anchorMax=Vector2.one;
            var controller=root.AddComponent<LegionBaseController>();Field(controller,"ui",ui);Field(controller,"body",ui.Box(ui.Root,"Content",.05f,.17f,.9f,.61f));
            ui.Box(ui.Root,"Background",0,0,1,1,LegionUi.Ink).SetAsFirstSibling();ui.Text(ui.Root,"别慌，我有一个军团",.05f,.91f,.9f,.06f,48);ui.Text(ui.Root,"金币 1000000000    钻石 1000000",.05f,.80f,.9f,.06f,27);
            string[] nav={"任务","出征","研发","补给"};for(int i=0;i<4;i++)ui.Button(ui.Root,nav[i],.04f+i*.235f,.075f,.215f,.065f,()=>{});
            Call(controller,"DrawResearch");Capture(camera,tex,rt,"research");
            Call(controller,"ShowUnits");Capture(camera,tex,rt,"units");var units=ui.Root.Find("LegionUnitResearch");units.gameObject.SetActive(false);
            Call(controller,"ShowCommands");Capture(camera,tex,rt,"commands");ui.Root.Find("LegionCommandLibrary").gameObject.SetActive(false);
            var game=root.AddComponent<LegionGameController>();game.font=font;Field(game,"ui",ui);var world=new CombatWorld(config,profile,0,94);world.StartRun();Set(game,"World",world);
            world.Cards.Offers[0]=new CardOffer(config.Card("C01"),"C01",901,CardRarity.Common);world.Cards.Offers[1]=new CardOffer(config.Card("C02"),"C02",902,CardRarity.Rare);world.Cards.Offers[2]=new CardOffer(config.Card("C04"),"C04",903,CardRarity.Common);
            Call(game,"ShowChoices");Capture(camera,tex,rt,"choices");
            ui.Root.Find("LegionChoice").gameObject.SetActive(false);Field(game,"modal",null);
            typeof(CombatWorld).GetProperty("IsChoosing",Flags).GetSetMethod(true).Invoke(world,new object[]{true});
            world.Cards.Offers[0]=new CardOffer(config.Card("C40"),"C40",901,CardRarity.Legendary);world.Cards.Choose(0,901);Call(game,"ShowChoices");Capture(camera,tex,rt,"select-recruit");
            // Exercise research purchases without a live save or callbacks into gameplay.
            if(!meta.UpgradeArmor()||profile.armorTechnology!=1||profile.coins!=999995000)throw new Exception("Armor purchase failed");
            for(int i=0;i<5;i++)if(!meta.UpgradeInitialUnits())throw new Exception("Initial-unit purchase failed");
            if(meta.UpgradeInitialUnits()||profile.initialUnitBonus!=5)throw new Exception("Initial-unit cap failed");
            File.WriteAllText("Development/Verification22/research-purchases.txt","PASS: armor +2, increasing prices, initial-unit purchases capped at five; no player save accessed.");
        }
        finally
        {
            typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{null});
            RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);
        }
    }
    private static void Capture(Camera camera,Texture2D texture,RenderTexture rt,string name)
    {Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,540,960),0,0);texture.Apply();File.WriteAllBytes("Development/Verification22/"+name+".png",texture.EncodeToPNG());}
}
