using System.IO;
using Legion;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Combat17Preview
{
    public static void Render()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(2000,850,24);var tex=new Texture2D(2000,850,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try
        {
            var go=new GameObject("VfxCamera");SceneManager.MoveGameObjectToScene(go,scene);var camera=go.AddComponent<Camera>();camera.scene=scene;camera.orthographic=true;camera.orthographicSize=4.25f;camera.transform.position=Vector3.back*10;camera.backgroundColor=LegionUi.Ink;camera.clearFlags=CameraClearFlags.SolidColor;camera.targetTexture=rt;
            for(int row=0;row<3;row++)for(int i=0;i<8;i++){var effect=new GameObject("EightFrames_"+row+"_"+i);SceneManager.MoveGameObjectToScene(effect,scene);var v=effect.AddComponent<LegionExplosionSprites>();v.Emit(new Vector2(-8.75f+2.5f*i,2.8f-row*2.8f),row==2?.8f:1.05f,-.025f-i*.1f,(ExplosionKind)row);v.Present(0);}
            camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,2000,850),0,0);tex.Apply();Directory.CreateDirectory("Development/Verification33");File.WriteAllBytes("Development/Verification33/explosions-eight-frames.png",tex.EncodeToPNG());
        }
        finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);}
    }
}
