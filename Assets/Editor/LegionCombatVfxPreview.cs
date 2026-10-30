using System.IO;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class LegionCombatVfxPreview
{
    public static void Render()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(640,960,24);var tex=new Texture2D(640,960,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var root=new GameObject("CombatVfxPreview");SceneManager.MoveGameObjectToScene(root,scene);var go=new GameObject("Camera");SceneManager.MoveGameObjectToScene(go,scene);var camera=go.AddComponent<Camera>();camera.scene=scene;camera.transform.position=new Vector3(0,0,-10);camera.orthographic=true;camera.orthographicSize=3.4f;camera.backgroundColor=new Color(.16f,.20f,.22f);camera.clearFlags=CameraClearFlags.SolidColor;camera.targetTexture=rt;
            var config=AssetDatabase.LoadAssetAtPath<LegionGameConfig>("Assets/Resources/Legion/GameConfig.asset");var repo=new LegionConfigRepository(config);
            Spawn(scene,repo.Unit("E01"),new Vector2(-1.1f,2));Spawn(scene,repo.Unit("U02"),new Vector2(.25f,2),true);
            Spawn(scene,repo.Unit("U03"),new Vector2(-1.2f,.6f));Spawn(scene,repo.Unit("E02"),new Vector2(.8f,.6f),true);
            Spawn(scene,repo.Unit("U04"),new Vector2(-1.2f,-.9f));Spawn(scene,repo.Unit("E01"),new Vector2(.65f,-.9f));
            Spawn(scene,repo.Unit("U07"),new Vector2(-1.1f,-2.4f));
            var v=root.AddComponent<LegionCombatVfx>();v.material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Legion/Effects/Warning.mat");
            v.Emit(LegionCombatVfx.Kind.Clamp,new Vector2(-1.1f,2),new Vector2(.25f,2),0,new Color(.85f,.17f,.06f));
            v.Emit(LegionCombatVfx.Kind.Laser,new Vector2(-1.2f,.6f),new Vector2(.8f,.6f),0,Color.red);
            v.Emit(LegionCombatVfx.Kind.Blast,Vector2.zero,new Vector2(.65f,-.9f),0,new Color(1,.6f,.18f),.9f);
            v.Emit(LegionCombatVfx.Kind.Shards,new Vector2(.8f,-2.2f),Vector2.zero,0,LegionCombatVfx.BodyColor(UnitKind.Crawler),1,37);
            var effect=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Legion/Effects/Effect.prefab"),scene);
            effect.GetComponent<LegionEffectView>().Projectile(new ProjectileRuntime{id=1,sourceDefinition=repo.Unit("U02"),position=new Vector2(0,-2.1f),destination=new Vector2(.9f,-1.8f)});
            Directory.CreateDirectory("Development/Verification14");
            foreach(float t in new[]{.06f,.16f}){v.Present(t);foreach(var r in scene.GetRootGameObjects())foreach(var view in r.GetComponentsInChildren<LegionUnitView>())view.Present(1,t);camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,640,960),0,0);tex.Apply();File.WriteAllBytes("Development/Verification14/vfx-"+(t<.1f?"open":"closed")+".png",tex.EncodeToPNG());}
        }
        finally{RenderTexture.active=old;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);}
    }
    private static void Spawn(Scene scene,UnitDefinitionSO d,Vector2 pos,bool flash=false)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/"+d.prefabKey+".prefab");var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);var u=new UnitRuntime(0);u.Reset(d,1,pos,0);u.hp=u.maxHp=d.hp;u.direction=Vector2.right;u.lastDamageTime=flash?.01f:0;var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,.06f);
    }
}
