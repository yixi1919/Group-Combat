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
public static class Battle68Preview
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Static;
    public static void Render()
    {
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name!="battle-hud")return;var game=ui.Root.GetComponentInParent<LegionGameController>();var w=game.World;var hud=ui.Root.GetComponentInChildren<Battle68Hud>(true);if(hud==null)throw new Exception("Missing scene-owned fusion preview");
                var details=ui.Root.Find("CommandDetails");details.gameObject.SetActive(true);((TMP_Text)typeof(LegionGameController).GetField("commandDetailTitle",F).GetValue(game)).text="指令 - 战地融合";((TMP_Text)typeof(LegionGameController).GetField("commandDetailText",F).GetValue(game)).text=w.Config.Card("C26").description;hud.Preview(w,"C26",Vector2.zero);ui.Flush();Canvas.ForceUpdateCanvases();typeof(UiSceneMigration).GetMethod("Capture",F).Invoke(null,new object[]{ui,"battle68-fusion"});hud.Hide();details.gameObject.SetActive(false);
            };
            UiSceneMigration.RenderBoundPages();
        }
        finally{UiSceneMigration.ExtraPreview=null;}
        foreach(string size in new[]{"540x960","360x800"}){var dir="Development/Battle68/"+size;Directory.CreateDirectory(dir);File.Copy("Development/UiSceneMigration/"+size+"/battle68-fusion.png",dir+"/fusion.png",true);}
        World();
    }
    static void World()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(540,960,24);var image=new Texture2D(540,960,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("Battle68 Review Camera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=Vector3.back*10;camera.orthographic=true;camera.orthographicSize=7.2f;camera.targetTexture=rt;
            Biomes14Preview.AddEnvironment(scene,0);foreach(var r in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<SpriteRenderer>()))if(r.sprite==Resources.Load<Sprite>(LegionBiome.ObstacleKey(0)))UnityEngine.Object.DestroyImmediate(r.gameObject);
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var world=new CombatWorld(config,new LegionProfile(),0,68);var numbersGo=new GameObject("DamageNumbersPreview");SceneManager.MoveGameObjectToScene(numbersGo,scene);var numbers=numbersGo.AddComponent<Battle68DamageNumbers>();numbers.world=world;
            var enemies=config.Data.units.Where(d=>d.IsEnemy).OrderBy(d=>d.IsBoss).ThenBy(d=>d.id).ToArray();for(int i=0;i<enemies.Length;i++)
            {
                var d=enemies[i];var pos=new Vector2(-2.5f+(i%3)*2.3f,5.1f-(i/3)*2.85f);var u=new UnitRuntime(i);u.Reset(d,i+1,pos,0);u.maxHp=d.hp;u.hp=u.maxHp*.6f;var go=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(d.prefabKey),scene);var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);numbers.Emit(u,i+3.5f);
            }
            for(int i=0;i<3;i++){var d=config.Unit("U02");var u=new UnitRuntime(i);u.Reset(d,100+i,new Vector2(-1.3f+i*1.3f,-5.8f),0);u.hp=u.maxHp=d.hp;u.fusion=i==0?1:i+1;var go=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(d.prefabKey),scene);var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);}
            typeof(CombatWorld).GetField("clock",F).SetValue(world,.15d);typeof(Battle68DamageNumbers).GetMethod("LateUpdate",F).Invoke(numbers,null);foreach(var t in numbersGo.GetComponentsInChildren<TMP_Text>())t.ForceMeshUpdate();camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,540,960),0,0);image.Apply();File.WriteAllBytes("Development/Battle68/bloodbars-and-damage.png",image.EncodeToPNG());
        }
        finally{RenderTexture.active=old;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);}
    }
}
