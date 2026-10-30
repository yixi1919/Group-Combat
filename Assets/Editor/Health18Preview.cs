using System.IO;
using Legion;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Health18Preview
{
    public static void Render()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1200,700,24);var tex=new Texture2D(1200,700,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try
        {
            var c=new GameObject("HealthCamera");SceneManager.MoveGameObjectToScene(c,scene);var camera=c.AddComponent<Camera>();camera.scene=scene;camera.orthographic=true;camera.orthographicSize=.95f;camera.transform.position=new Vector3(0,.35f,-10);camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=LegionUi.Ink;camera.targetTexture=rt;var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));
            for(int i=0;i<3;i++){var d=config.Unit("U02");var go=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));SceneManager.MoveGameObjectToScene(go,scene);var u=new UnitRuntime(i);u.Reset(d,i+1,new Vector2(-1+i,0),0);u.maxHp=100;u.hp=90-i*40;var v=go.GetComponent<LegionUnitView>();v.Bind(u);v.Present(1,1);}
            camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1200,700),0,0);tex.Apply();Directory.CreateDirectory("Development/Verification34");File.WriteAllBytes("Development/Verification34/health-outline.png",tex.EncodeToPNG());
        }
        finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);}
    }
}
