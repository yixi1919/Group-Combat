using System;
using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public static class LegionEnemyMicroPhonePreview
{
    [Serializable]private class Sizes{public Size[] units;}
    [Serializable]private class Size{public string name;public float visibleHeight;}
    public static void Render()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(540,960,24);var texture=new Texture2D(540,960,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try
        {
            var go=new GameObject("PhoneCamera");SceneManager.MoveGameObjectToScene(go,scene);var camera=go.AddComponent<Camera>();camera.scene=scene;camera.orthographic=true;camera.orthographicSize=480;camera.transform.position=Vector3.back*10;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.13f,.18f,.23f);
            var canvasGo=new GameObject("Labels",typeof(Canvas),typeof(CanvasScaler));SceneManager.MoveGameObjectToScene(canvasGo,scene);var canvas=canvasGo.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;canvas.sortingOrder=20000;
            var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");
            Action<string,float,float,float,int> label=(text,x,y,w,size)=>{var root=new GameObject("Label",typeof(RectTransform));root.transform.SetParent(canvasGo.transform,false);var rect=(RectTransform)root.transform;rect.anchorMin=rect.anchorMax=Vector2.zero;rect.pivot=Vector2.zero;rect.anchoredPosition=new Vector2(x,y);rect.sizeDelta=new Vector2(w,54);var t=root.AddComponent<TextMeshProUGUI>();t.font=font;t.fontSize=size;t.text=text;t.color=Color.white;};
            label("手机尺寸 · 极简小怪站场",24,890,500,27);label("以下小人按实际像素高度渲染",24,850,500,19);
            int[] heights={24,32,40};float[] columns={230,345,465};for(int i=0;i<3;i++)label(heights[i]+"px",columns[i]-25,792,90,20);
            var sizes=JsonUtility.FromJson<Sizes>(File.ReadAllText("ArtProduction/EnemyMicro13/before.json")).units;
            var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");var allies=config.units.Where(u=>u.IsEnemy&&!u.IsBoss).OrderBy(u=>u.id).ToArray();
            for(int row=0;row<allies.Length;row++)
            {
                var d=allies[row];float baseline=735-row*94;label(d.displayName,24,baseline-5,170,21);string name=Path.GetFileName(d.spriteKey);float visible=sizes.First(s=>s.name==name).visibleHeight;
                for(int col=0;col<3;col++){var spriteGo=new GameObject(d.id);SceneManager.MoveGameObjectToScene(spriteGo,scene);spriteGo.transform.position=new Vector3(columns[col]-270,baseline-480,0);spriteGo.transform.localScale=Vector3.one*(heights[col]/visible);spriteGo.AddComponent<SpriteRenderer>().sprite=Resources.Load<Sprite>(d.spriteKey);}
            }
            label("24px / 32px / 40px；Boss与图鉴保持原样",24,30,500,19);Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,540,960),0,0);texture.Apply();Directory.CreateDirectory("Development/Verification28");File.WriteAllBytes("Development/Verification28/phone-pixel-sizes.png",texture.EncodeToPNG());
        }
        finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(rt);}
    }
}
