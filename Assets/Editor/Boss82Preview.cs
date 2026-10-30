using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Boss82Preview
{
 public static void Render()
 {
  try{UiSceneMigration.ExtraPreview=(ui,name)=>{
   if(name=="enemy-codex"){
    GameBootstrap.Instance.LegionMeta.Profile.discovered.Add("B02");var home=ui.Root.GetComponentInParent<LegionBaseController>();var show=typeof(LegionBaseController).GetMethod("ShowEnemy",BindingFlags.NonPublic|BindingFlags.Instance);show.Invoke(home,new object[]{GameBootstrap.Instance.LegionConfig.Unit("B02")});ui.Flush();typeof(UiSceneMigration).GetMethod("Capture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{ui,"boss-codex"});
   }
  };UiSceneMigration.RenderBoundPages();}finally{UiSceneMigration.ExtraPreview=null;}
  foreach(var size in new[]{"540x960","360x800"}){var output="Development/Boss82/"+size;Directory.CreateDirectory(output);foreach(var name in new[]{"research","enemy-codex","boss-codex","results","results-failure"})foreach(var suffix in new[]{".png","-overflow.txt"})File.Copy("Development/UiSceneMigration/"+size+"/"+name+suffix,output+"/"+name+suffix,true);}
  Battle();
 }
 static void Battle()
 {
  var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1200,700,24);var image=new Texture2D(1200,700,TextureFormat.RGB24,false);var previous=RenderTexture.active;
  try{
   var cameraGo=new GameObject("Boss82Camera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=new Vector3(0,1.3f,-10);camera.orthographic=true;camera.orthographicSize=4;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.76f,.65f,.44f);
   var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(config,new LegionProfile(),0,82);
   foreach(var id in new[]{"B01","B02","E01","E07","U01"}){var pos=id=="B01"?new Vector2(-3,0):id=="B02"?new Vector2(2.5f,0):id=="E01"?new Vector2(-1,-1):id=="E07"?new Vector2(0,-1):new Vector2(1,-1);var u=w.Spawn(config.Unit(id),pos);var go=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(u.definition.prefabKey),scene);var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,0);}
   camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1200,700),0,0);image.Apply();File.WriteAllBytes("Development/Boss82/boss-scale-and-bars.png",image.EncodeToPNG());
  }finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);}
 }
}
