using System.IO;
using Legion;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Combat16Preview
{
    public static void Render()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1500,700,24);var tex=new Texture2D(1500,700,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try
        {
            var go=new GameObject("VfxCamera");SceneManager.MoveGameObjectToScene(go,scene);var camera=go.AddComponent<Camera>();camera.scene=scene;camera.orthographic=true;camera.orthographicSize=3.5f;camera.transform.position=Vector3.back*10;camera.backgroundColor=LegionUi.Ink;camera.clearFlags=CameraClearFlags.SolidColor;camera.targetTexture=rt;
            for(int row=0;row<2;row++)for(int i=0;i<5;i++){var effect=new GameObject("FiveFrames_"+row+"_"+i);SceneManager.MoveGameObjectToScene(effect,scene);var v=effect.AddComponent<LegionExplosionSprites>();v.Emit(new Vector2(-6+3*i,1.7f-row*3.4f),1.4f,-.05f-i*.1f,row==1);v.Present(0);}
            camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1500,700),0,0);tex.Apply();Directory.CreateDirectory("Development/Verification32");File.WriteAllBytes("Development/Verification32/explosion-five-frames.png",tex.EncodeToPNG());
        }
        finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);}
    }
}
