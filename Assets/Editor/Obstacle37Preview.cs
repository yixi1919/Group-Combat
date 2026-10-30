using System.IO;
using Legion;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Obstacle37Preview
{
    public static void Render()
    {
        const string folder="Development/Verification37";Directory.CreateDirectory(folder);
        for(int chapter=0;chapter<10;chapter++)
        {
            var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(960,640,24);var texture=new Texture2D(960,640,TextureFormat.RGB24,false);var previous=RenderTexture.active;Material lineMaterial=null;
            try
            {
                var cameraGo=new GameObject("ObstacleCamera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.orthographic=true;camera.orthographicSize=5;camera.transform.position=new Vector3(0,1,-10);camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;
                var ground=Resources.Load<Sprite>(LegionBiome.GroundKey(chapter*8));var go=new GameObject("Ground");SceneManager.MoveGameObjectToScene(go,scene);var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=ground;renderer.sortingOrder=-1000;go.transform.localScale=new Vector3(16/ground.bounds.size.x,12/ground.bounds.size.y,1);
                var obstacle=new LegionObstacle(chapter,Vector2.zero,8);go=new GameObject("Obstacle");SceneManager.MoveGameObjectToScene(go,scene);go.transform.position=obstacle.VisualCenter;renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=Resources.Load<Sprite>(LegionBiome.ObstacleKey(chapter*8));go.transform.localScale=new Vector3(obstacle.VisualSize.x/renderer.sprite.bounds.size.x,obstacle.VisualSize.y/renderer.sprite.bounds.size.y,1);
                camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,960,640),0,0);texture.Apply();File.WriteAllBytes(folder+"/obstacle-"+(chapter+1)+".png",texture.EncodeToPNG());
                lineMaterial=new Material(Shader.Find("Sprites/Default"));
                foreach(var path in obstacle.Paths)
                {
                    var lineGo=new GameObject("ActualGroundCollision");SceneManager.MoveGameObjectToScene(lineGo,scene);var line=lineGo.AddComponent<LineRenderer>();line.sharedMaterial=lineMaterial;line.startColor=line.endColor=Color.green;line.startWidth=line.endWidth=.04f;line.loop=true;line.useWorldSpace=true;line.positionCount=path.Length;line.sortingOrder=100;
                    for(int i=0;i<path.Length;i++)line.SetPosition(i,path[i]);
                }
                camera.Render();texture.ReadPixels(new Rect(0,0,960,640),0,0);texture.Apply();File.WriteAllBytes(folder+"/obstacle-"+(chapter+1)+"-collision.png",texture.EncodeToPNG());
            }
            finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(texture);Object.DestroyImmediate(rt);if(lineMaterial!=null)Object.DestroyImmediate(lineMaterial);}
        }
    }
}
