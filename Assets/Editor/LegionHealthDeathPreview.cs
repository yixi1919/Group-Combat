using System.IO;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class LegionHealthDeathPreview
{
    public static void Render()
    {
        Directory.CreateDirectory("Development/Verification17");var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(640,480,24);var tex=new Texture2D(640,480,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var cameraObject=new GameObject("Camera");SceneManager.MoveGameObjectToScene(cameraObject,scene);var camera=cameraObject.AddComponent<Camera>();camera.scene=scene;camera.transform.position=new Vector3(0,.3f,-10);camera.orthographic=true;camera.orthographicSize=1.1f;camera.targetTexture=rt;camera.backgroundColor=new Color(.16f,.20f,.22f);camera.clearFlags=CameraClearFlags.SolidColor;
            var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");
            for(int i=0;i<3;i++)
            {
                var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/"+config.units[1].prefabKey+".prefab"),scene);var u=new UnitRuntime(i);u.Reset(config.units[1],i+1,new Vector2((i-1)*.85f,0),0);u.maxHp=100;u.hp=i==0?75:25;var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);
                if(i==2){var root=new GameObject("DeathFade");SceneManager.MoveGameObjectToScene(root,scene);var fade=root.AddComponent<LegionDeathFade>();fade.Capture(view,u.position.y);go.SetActive(false);fade.Present(LegionDeathFade.Duration*.5f,0);}
            }
            camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,640,480),0,0);tex.Apply();File.WriteAllBytes("Development/Verification17/health-and-fade.png",tex.EncodeToPNG());
        }
        finally{RenderTexture.active=old;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);}
    }
}
