using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Enemies66Preview
{
    static void Layer(GameObject go){foreach(var t in go.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;}
    public static void Render()
    {
        var scene=EditorSceneManager.NewPreviewScene();var target=new RenderTexture(540,960,24);var image=new Texture2D(540,960,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("Enemies66 Review Camera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=new Vector3(0,0,-10);camera.orthographic=true;camera.orthographicSize=7.2f;camera.cullingMask=1<<31;camera.targetTexture=target;
            Biomes14Preview.AddEnvironment(scene,0);
            foreach(var renderer in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<SpriteRenderer>()))if(renderer.sprite==Resources.Load<Sprite>(LegionBiome.ObstacleKey(0)))UnityEngine.Object.DestroyImmediate(renderer.gameObject);
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var world=new CombatWorld(config,new LegionProfile(),3,66);
            Action<string,Vector2> spawn=(id,p)=>{var d=config.Unit(id);var u=world.Spawn(d,p);var go=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(d.prefabKey),scene);Layer(go);var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);};
            for(int i=0;i<30;i++)spawn("E07",new Vector2(-3.25f+(i%6)*.65f,5.5f-(i/6)*.55f));
            for(int i=0;i<7;i++)spawn("E08",new Vector2(-3.2f+i*.85f,2.2f));
            spawn("E09",new Vector2(2.4f,-.2f));spawn("E10",new Vector2(-2.5f,-.5f));
            spawn("U01",new Vector2(-.7f,-3));spawn("U02",new Vector2(.2f,-3));spawn("U02",new Vector2(.9f,-3.3f));spawn("U05",new Vector2(-.1f,-3.7f));
            Action<HazardRuntime,float> hazard=(h,time)=>{var go=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>("Legion/Effects/Effect"),scene);Layer(go);go.GetComponent<LegionEffectView>().Hazard(h,time,Color.red);};
            hazard(new HazardRuntime(224){kind=HazardKind.Spore,geometry=new SkillGeometry{shape=SkillShape.Ellipse,origin=new Vector2(-2,-2.2f),radius=1.4f,width=.9f},start=0,trigger=1.6f,end=6.1f},.7f);
            hazard(new HazardRuntime(224){kind=HazardKind.Spore,geometry=new SkillGeometry{shape=SkillShape.Ellipse,origin=new Vector2(1.6f,-5.4f),radius=1.4f,width=.9f},start=0,trigger=1.6f,end=6.1f},2.1f);
            var bullet=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>("Legion/Effects/Effect"),scene);Layer(bullet);bullet.GetComponent<LegionEffectView>().Projectile(new ProjectileRuntime{linear=true,position=new Vector2(1.7f,-1.6f),spawned=0},.6f);
            camera.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,540,960),0,0);image.Apply();Directory.CreateDirectory("Development/Enemies66");File.WriteAllBytes("Development/Enemies66/battle-preview.png",image.EncodeToPNG());
        }
        finally{RenderTexture.active=old;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(target);}
        Codex56Verification.Render(540,960);
    }
}
