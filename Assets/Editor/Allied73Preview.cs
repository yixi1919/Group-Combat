using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Allied73Preview
{
    const string Output="Development/Combat73/";
    public static void Render()
    {
        Directory.CreateDirectory(Output);
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name!="choice-1")return;
                var game=ui.Root.GetComponentInParent<LegionGameController>();var w=game.World;string[] ids={"C26","C31","C20"};
                for(int i=0;i<3;i++)w.Cards.Offers[i]=new CardOffer(w.Config.Card(ids[i]),ids[i],730+i,CardRarity.Rare);
                typeof(LegionGameController).GetMethod("ShowChoices",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(game,null);
                typeof(UiSceneMigration).GetMethod("Capture",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,new object[]{ui,"elite-loot-rare"});
            };
            UiSceneMigration.RenderBoundPages();
        }
        finally{UiSceneMigration.ExtraPreview=null;}
        foreach(string size in new[]{"540x960","360x800"})
        {
            Directory.CreateDirectory(Output+size);
            foreach(string name in new[]{"choice-0","choice-1","choice-2","shop-states","elite-loot-rare"})File.Copy("Development/UiSceneMigration/"+size+"/"+name+".png",Output+size+"/"+name+".png",true);
        }
        World(false);World(true);
    }
    static void World(bool purple)
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(540,960,24);var image=new Texture2D(540,960,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("Allied73PreviewCamera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=Vector3.back*10;camera.orthographic=true;camera.orthographicSize=7.2f;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=purple?new Color(.43f,.34f,.59f):new Color(.76f,.65f,.44f);
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var world=new CombatWorld(config,new LegionProfile(),8,73);
            var go=new GameObject("Allied73PreviewEffects");SceneManager.MoveGameObjectToScene(go,scene);var fx=go.AddComponent<AlliedAttackVfx73>();var explosion=go.AddComponent<LegionExplosionSprites>();
            for(int i=0;i<7;i++)
            {
                float y=5.6f-i*1.8f;var source=world.Spawn(config.Unit("U0"+(i+1)),new Vector2(-2.6f,y));View(source,scene);
                bool support=i==4||i==5;var target=world.Spawn(config.Unit(i==4?"U02":i==5?"U04":"E07"),new Vector2(i==0||i==6?-1.75f:2.1f,y));View(target,scene);
                if(i==0||i==6)fx.Melee(source,target,0);
                else if(i==2)fx.Sniper(source,target,0);
                else if(support)fx.Heal(source,target,0);
                else
                {
                    var projectile=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>("Legion/Effects/Effect"),scene);
                    projectile.GetComponent<LegionEffectView>().Projectile(new ProjectileRuntime{sourceDefinition=source.definition,position=new Vector2(-.15f,y),destination=target.position,spawned=0},.1f);
                    if(i==3){explosion.Emit(target.position,source.aoeRadius,0,ExplosionKind.Grenade);for(int j=0;j<3;j++)View(world.Spawn(config.Unit("E07"),target.position+new Vector2((j-1)*.26f,.32f)),scene);}
                    else fx.Impact(source,target.position,0);
                }
            }
            fx.Present(.1f);explosion.Present(.25f);camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,540,960),0,0);image.Apply();File.WriteAllBytes(Output+(purple?"allied-vfx-purple.png":"allied-vfx-sand.png"),image.EncodeToPNG());
        }
        finally{RenderTexture.active=old;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(rt);Object.DestroyImmediate(image);}
    }
    static void View(UnitRuntime unit,Scene scene)
    {
        var go=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(unit.definition.prefabKey),scene);var view=go.GetComponent<LegionUnitView>();view.Bind(unit);view.Present(1,1);
    }
}
