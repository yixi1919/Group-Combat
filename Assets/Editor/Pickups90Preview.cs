using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Pickups90Preview
{
 public static void Render()
 {
  UiSceneMigration.PreviewDirectory="Development/Pickups90/UI-final";
  try{UiSceneMigration.ExtraPreview=(ui,name)=>{if(name!="choice-0")return;var game=ui.Root.GetComponentInParent<LegionGameController>();game.World.Cards.Offers[1]=new CardOffer(game.World.Config.Card("C44"),"C44",90);typeof(LegionGameController).GetMethod("ShowChoices",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(game,null);ui.Flush();typeof(UiSceneMigration).GetMethod("Capture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{ui,"magnet-card"});};UiSceneMigration.RenderBoundPages();}finally{UiSceneMigration.PreviewDirectory="Development/UiSceneMigration";UiSceneMigration.ExtraPreview=null;}
  var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1200,500,24);var tex=new Texture2D(1200,500,TextureFormat.RGB24,false);var previous=RenderTexture.active;
  try{var cameraObject=new GameObject("Pickup preview camera");SceneManager.MoveGameObjectToScene(cameraObject,scene);var camera=cameraObject.AddComponent<Camera>();camera.scene=scene;camera.transform.position=new Vector3(0,.2f,-10);camera.orthographic=true;camera.orthographicSize=2;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.72f,.6f,.4f);var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),8,90);var go=new GameObject("Experience pickup visuals");SceneManager.MoveGameObjectToScene(go,scene);var view=go.AddComponent<ExperiencePickupView90>();string[] ids={"E07","E08","E03","E04"};for(int i=0;i<ids.Length;i++){var u=w.Spawn(w.Config.Unit(ids[i]),new Vector2(-3.6f+i*2.4f,.4f));var unit=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(u.definition.prefabKey),scene);var body=unit.GetComponent<LegionUnitView>();body.Bind(u);body.Present(1,0);for(int k=0;k<6;k++){float a=k*Mathf.PI/3;w.ExperiencePickups.Add(new ExperiencePickupRuntime{active=true,amount=.1f,position=u.position+Vector2.down*.9f+new Vector2(Mathf.Cos(a)*.5f,Mathf.Sin(a)*.35f),angle=k*51,color=ids[i]=="E07"?new Color(1,.68f,.32f):ids[i]=="E08"?Color.yellow:ids[i]=="E03"?new Color(.65f,.3f,.95f):Color.green});}}view.Present(w);camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1200,500),0,0);tex.Apply();File.WriteAllBytes("Development/Pickups90/experience-pellets-final.png",tex.EncodeToPNG());}
  finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);}
 }
}
