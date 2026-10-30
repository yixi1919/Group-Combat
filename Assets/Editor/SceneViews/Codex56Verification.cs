using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Codex56Verification
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public;
    static void Set(object o,string n,object v)=>o.GetType().GetProperty(n,Flags).GetSetMethod(true).Invoke(o,new[]{v});
    static void Field(object o,string n,object v)=>o.GetType().GetField(n,Flags).SetValue(o,v);
    static void Call(object o,string n)=>o.GetType().GetMethod(n,Flags).Invoke(o,null);
    public static void Refine()
    {
        var bank=UnityEngine.Object.FindObjectOfType<UiSceneCanvas>();foreach(var view in bank.dialogs.Where(v=>v.id=="LegionCodex"||v.id=="LegionCodexList"))
        {
            foreach(var skin in view.root.GetComponentsInChildren<Ui55Skin>(true))if(skin.sliced&&skin.normal!=null&&AssetDatabase.GetAssetPath(skin.normal).Contains("Codex56/frames")){skin.pixelMultiplier=1;skin.Apply(skin.GetComponent<Image>(),"Panel");}
            foreach(var image in view.root.GetComponentsInChildren<Image>(true))if(image.name=="Codex56Section"){image.GetComponent<Ui55Skin>().sliced=false;image.type=Image.Type.Simple;image.preserveAspect=false;}
            var page=view.root.GetComponent<Ui56Codex>();if(page.overview){var label=page.back.transform.Find("Codex56Caption").GetComponent<TMP_Text>();label.text="返回";}
        }
        EditorSceneManager.MarkSceneDirty(bank.gameObject.scene);EditorSceneManager.SaveScene(bank.gameObject.scene);
    }
    public static void RenderAll()
    {
        foreach(var size in new[]{new Vector2Int(540,960),new Vector2Int(360,800),new Vector2Int(540,1170),new Vector2Int(540,1200),new Vector2Int(768,1024)})Render(size.x,size.y);
    }
    public static void Render(int width,int height)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||GameBootstrap.Instance!=null)throw new InvalidOperationException("Idle editor required");var setup=EditorSceneManager.GetSceneManagerSetup();var preview=EditorSceneManager.NewPreviewScene();var fake=new GameObject("Read-only Codex56 verification");SceneManager.MoveGameObjectToScene(fake,preview);fake.SetActive(false);RenderTexture target=null;Texture2D pixels=null;
        try
        {
            var boot=fake.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{boot});var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var profile=new LegionProfile{coins=580,diamonds=27};ProgressionRules.EnsureFields(profile);profile.discovered.AddRange(new[]{"E01","E02","E03","E04","E05","B02"});var meta=fake.AddComponent<LegionMetaService>();Set(meta,"Profile",profile);Set(meta,"IsReadOnly",true);Field(meta,"config",config.Data);Set(boot,"LegionMeta",meta);Set(boot,"LegionConfig",config);Set(boot,"Assets",fake.AddComponent<AssetService>());Set(boot,"Platform",new OfflinePlatformService());Set(boot,"Pause",fake.AddComponent<PauseService>());Set(boot,"UI",fake.AddComponent<UIService>());var settings=fake.AddComponent<GameSettingsService>();Set(settings,"Current",new GameSettings());Set(boot,"Settings",settings);
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity",OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);var controller=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<LegionBaseController>(true)).Single();var ui=new LegionUi(controller.transform,AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset"));Field(controller,"ui",ui);
            var cameraGo=new GameObject("Codex56 preview camera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.transform.position=Vector3.back*10;target=new RenderTexture(width,height,24);pixels=new Texture2D(width,height,TextureFormat.RGB24,false);camera.targetTexture=target;var canvas=ui.Root.GetComponentInParent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            Call(controller,"BuildShell");Field(controller,"tab",2);Call(controller,"Draw");Call(controller,"ShowCodex");Capture(ui,camera,target,pixels,"overview",width,height);var overview=ui.Root.Find("LegionCodexList").GetComponent<Ui56Codex>();overview.entries[0].button.onClick.Invoke();Capture(ui,camera,target,pixels,"crawler",width,height);var detail=ui.Root.Find("LegionCodex").GetComponent<Ui56Codex>();
            for(int i=0;i<5;i++)detail.transform.Find("CodexNext").GetComponent<Button>().onClick.Invoke();Capture(ui,camera,target,pixels,"undiscovered",width,height);
            foreach(var d in config.Data.units.Where(u=>u.IsEnemy))if(!profile.discovered.Contains(d.id))profile.discovered.Add(d.id);
            for(int i=0;i<6;i++)detail.transform.Find("CodexNext").GetComponent<Button>().onClick.Invoke();Capture(ui,camera,target,pixels,"boss",width,height);detail.gameObject.SetActive(false);Capture(ui,camera,target,pixels,"overview-all",width,height);
            overview.entries[5].button.onClick.Invoke();Capture(ui,camera,target,pixels,"siege-beast",width,height);
            detail.gameObject.SetActive(false);overview.entries[8].button.onClick.Invoke();Capture(ui,camera,target,pixels,"lantern",width,height);
            detail.gameObject.SetActive(false);overview.entries[9].button.onClick.Invoke();Capture(ui,camera,target,pixels,"mushroom",width,height);
            detail.gameObject.SetActive(false);overview.GetComponentInChildren<ScrollRect>().verticalNormalizedPosition=0;Capture(ui,camera,target,pixels,"overview-bottom",width,height);
            camera.targetTexture=null;EditorSceneManager.CloseScene(scene,true);
        }
        finally{typeof(GameBootstrap).GetProperty("Instance",Flags).GetSetMethod(true).Invoke(null,new object[]{null});if(target!=null)UnityEngine.Object.DestroyImmediate(target);if(pixels!=null)UnityEngine.Object.DestroyImmediate(pixels);EditorSceneManager.ClosePreviewScene(preview);EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
    static void Capture(LegionUi ui,Camera camera,RenderTexture target,Texture2D pixels,string name,int width,int height)
    {
        ui.Flush();Canvas.ForceUpdateCanvases();camera.Render();var old=RenderTexture.active;RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,width,height),0,0);pixels.Apply();RenderTexture.active=old;var dir="Development/Codex56/Verified/"+width+"x"+height;Directory.CreateDirectory(dir);File.WriteAllBytes(dir+"/"+name+".png",pixels.EncodeToPNG());File.WriteAllLines(dir+"/"+name+"-overflow.txt",ui.Root.GetComponentsInChildren<TMP_Text>().Where(t=>t.enabled&&t.isTextOverflowing).Select(t=>t.text.Replace("\n"," ")));
    }
}
