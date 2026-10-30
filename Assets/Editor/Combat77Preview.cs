using System.IO;
using System;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Combat77Preview
{
    public static void Render()
    {
        Directory.CreateDirectory("Development/Combat77");File.WriteAllText("Development/Combat77/ui-actions.txt","");
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name!="pause")return;var boot=GameBootstrap.Instance;var game=ui.Root.GetComponentInParent<LegionGameController>();
                var pause=ui.Root.Find("LegionPause");if(pause==null||!boot.Pause.IsPaused)throw new InvalidOperationException("Pause did not open.");
                pause.GetComponentsInChildren<Button>().Single(b=>b.name=="设置").onClick.Invoke();ui.Flush();
                var settings=ui.Root.Find("LegionSettings");if(settings==null||settings.GetComponentsInChildren<Slider>().Length!=3||!boot.Pause.IsPaused)throw new InvalidOperationException("Settings button binding failed.");
                boot.UI.Unregister(settings.GetComponent<UiPanel>());UnityEngine.Object.DestroyImmediate(settings.gameObject);
                pause.GetComponentsInChildren<Button>().Single(b=>b.name=="继续作战").onClick.Invoke();if(boot.Pause.IsPaused)throw new InvalidOperationException("Continue failed to resume.");
                game.ShowPause();ui.Flush();pause=ui.Root.Find("LegionPause");pause.GetComponentsInChildren<Button>().Single(b=>b.name=="撤离并结算").onClick.Invoke();ui.Flush();
                var quit=ui.Root.Find("LegionQuit");if(quit==null||!quit.gameObject.activeSelf||!boot.Pause.IsPaused)throw new InvalidOperationException("Withdrawal confirmation binding failed.");
                quit.GetComponentsInChildren<Button>().Single(b=>b.name=="继续战斗").onClick.Invoke();if(boot.Pause.IsPaused)throw new InvalidOperationException("Withdrawal cancel did not resume.");
                game.ShowPause();ui.Flush();File.AppendAllText("Development/Combat77/ui-actions.txt","PASS: settings, continue, withdrawal confirmation and cancellation\n");
            };
            UiSceneMigration.RenderBoundPages();
        }
        finally{UiSceneMigration.ExtraPreview=null;}
        foreach(string size in new[]{"540x960","360x800"})
        {
            string output="Development/Combat77/"+size+"/";Directory.CreateDirectory(output);
            foreach(string suffix in new[]{".png","-overflow.txt"})File.Copy("Development/UiSceneMigration/"+size+"/pause"+suffix,output+"pause"+suffix,true);
        }
        Bites();
    }
    static void Bites()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1200,500,24);var image=new Texture2D(1200,500,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("Bite77Camera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=Vector3.back*10;camera.orthographic=true;camera.orthographicSize=2.5f;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.76f,.65f,.44f);
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var world=new CombatWorld(config,new LegionProfile(),8,77);
            var go=new GameObject("Bites77");SceneManager.MoveGameObjectToScene(go,scene);var fx=go.AddComponent<EnemyMeleeVfx77>();
            for(int row=0;row<2;row++)for(int col=0;col<6;col++)
            {
                var source=world.Spawn(config.Unit(row==0?"E07":"E02"),new Vector2(-5.3f+col*2,1.05f-row*2.2f));var target=world.Spawn(config.Unit("U01"),source.position+Vector2.right*(row==0?.42f:.7f));
                View(source,scene);View(target,scene);fx.Emit(source,target,col<5?-(.02f+col*.04f):-.29f);
            }
            fx.Present(0);camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1200,500),0,0);image.Apply();File.WriteAllBytes("Development/Combat77/bite-five-frames-and-fade.png",image.EncodeToPNG());
        }
        finally{RenderTexture.active=old;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);}
    }
    static void View(UnitRuntime u,Scene scene)
    {var go=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(u.definition.prefabKey),scene);var v=go.GetComponent<LegionUnitView>();v.Bind(u);v.Present(1,1);}
}
