using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Allied74Preview
{
    public static void RenderUi()
    {
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var capture=typeof(UiSceneMigration).GetMethod("Capture",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name=="ShowUnits")
                {
                    var row=ui.Root.GetComponentsInChildren<Ui55ResearchRow>().First(r=>r.itemId=="U06"||r.name=="U06");row.Refresh();row.detailsButton.onClick.Invoke();capture.Invoke(null,new object[]{ui,"engineer-details"});row.detailsPanel.gameObject.SetActive(false);
                }
                if(name=="shop-states")
                {
                    var game=ui.Root.GetComponentInParent<LegionGameController>();var w=game.World;
                    for(int i=0;i<3;i++){w.Cards.Sold[i]=false;w.Cards.Offers[i]=new CardOffer(w.Config.Card("C06"),"C06",740+i,i==0?CardRarity.Common:i==1?CardRarity.Rare:CardRarity.Legendary);}
                    typeof(LegionGameController).GetMethod("ShowChoices",flags).Invoke(game,null);capture.Invoke(null,new object[]{ui,"engineer-shop"});
                }
            };
            UiSceneMigration.RenderBoundPages();
        }
        finally{UiSceneMigration.ExtraPreview=null;}
        foreach(string size in new[]{"540x960","360x800"})foreach(string name in new[]{"engineer-details","engineer-shop"})
        {
            string output="Development/Combat74/"+size+"/";Directory.CreateDirectory(output);
            foreach(string suffix in new[]{".png","-overflow.txt"})File.Copy("Development/UiSceneMigration/"+size+"/"+name+suffix,output+name+suffix,true);
        }
    }
    public static void Render()
    {
        Directory.CreateDirectory("Development/Combat74");
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(960,960,24);var image=new Texture2D(960,960,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("Muzzle74Camera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=Vector3.back*10;camera.orthographic=true;camera.orthographicSize=6.4f;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.76f,.65f,.44f);
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));
            var go=new GameObject("Muzzles74");SceneManager.MoveGameObjectToScene(go,scene);var fx=go.AddComponent<AlliedAttackVfx73>();
            for(int i=0;i<7;i++)for(int j=0;j<3;j++)
            {
                var world=new CombatWorld(config,new LegionProfile(),8,74);
                var source=world.Spawn(config.Unit("U0"+(i+1)),new Vector2(-3.7f+j*3.6f,5.1f-i*1.7f));
                var viewGo=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(source.definition.prefabKey),scene);var view=viewGo.GetComponent<LegionUnitView>();view.Bind(source);view.Present(1,1);
                source.direction=Vector2.right;fx.Muzzle(source,null,-(.025f+j*.05f));
                if(i==3||i==5)
                {
                    var projectile=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>("Legion/Effects/Effect"),scene);
                    projectile.GetComponent<LegionEffectView>().Projectile(new ProjectileRuntime{sourceDefinition=source.definition,position=source.position+Vector2.right*1.2f,destination=source.position+Vector2.right*3},.1f);
                }
            }
            fx.Present(0);camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,960,960),0,0);image.Apply();File.WriteAllBytes("Development/Combat74/muzzle-three-frames.png",image.EncodeToPNG());
        }
        finally{RenderTexture.active=old;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(rt);Object.DestroyImmediate(image);}
    }
}
