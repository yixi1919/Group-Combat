using System.IO;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public static class Biomes14Preview
{
    public const string Output="Development/Verification29";
    public static void Render()
    {
        Directory.CreateDirectory(Output);var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");
        for(int i=0;i<10;i++)LegionBlackContourArt.RenderPreview(config,true,Output+"/"+LegionBiome.Ids[i],true,i);
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1680,1280,24);var texture=new Texture2D(1680,1280,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("OverviewCamera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=Vector3.back*10;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=LegionUi.Ink;
            var go=new GameObject("Overview",typeof(Canvas),typeof(CanvasScaler));SceneManager.MoveGameObjectToScene(go,scene);var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;var scale=go.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1680,1280);
            var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");Text(go.transform,font,"十章 · 十种地皮场景",.025f,.93f,.95f,.055f,46);Text(go.transform,font,"低细节地面 / 章节障碍物 / 邻块镜像衔接 / 每章8关",.025f,.885f,.95f,.035f,26);
            for(int i=0;i<10;i++)
            {
                var card=Box(go.transform,.025f+i%5*.195f,.46f-i/5*.43f,.18f,.405f,new Color(.10f,.20f,.34f));Text(card,font,(i+1).ToString("00")+" "+ProgressionRules.ChapterNames[i],.04f,.88f,.94f,.095f,25);
                var ground=Box(card,.04f,.23f,.92f,.61f,null);ground.gameObject.AddComponent<RectMask2D>();
                for(int x=0;x<2;x++)for(int y=0;y<2;y++){var tile=Picture(ground,Resources.Load<Sprite>(LegionBiome.GroundKey(i*8)),x*.5f,y*.5f,.5f,.5f,false);tile.localScale=LegionBiome.TileScale(new Vector2Int(x,y),Vector2.one);}
                Picture(ground,Resources.Load<Sprite>(LegionBiome.ObstacleKey(i*8)),.20f,.27f,.60f,.48f,true);
                Picture(ground,Resources.Load<Sprite>("Art/FieldScifi02/U01_ShieldGuard"),.08f,.04f,.20f,.24f,true);Picture(ground,Resources.Load<Sprite>("Art/FieldScifi02/U02_Rifleman"),.37f,.04f,.20f,.24f,true);Picture(ground,Resources.Load<Sprite>("Art/FieldScifi02/E04_ToxicBomber"),.70f,.04f,.20f,.24f,true);
                Text(card,font,"第"+(i*8+1)+"–"+(i*8+8)+"关",.06f,.05f,.9f,.12f,24);
            }
            Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,1680,1280),0,0);texture.Apply();File.WriteAllBytes(Output+"/biomes-overview.png",texture.EncodeToPNG());
        }
        finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(texture);Object.DestroyImmediate(rt);}
    }
    public static void AddEnvironment(Scene scene,int chapter)
    {
        var ground=Resources.Load<Sprite>(LegionBiome.GroundKey(chapter*8));
        for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++){var go=Sprite(scene,ground,new Vector2(x*12,y*12),new Vector2(12,12),-1000);go.transform.localScale=LegionBiome.TileScale(new Vector2Int(x,y),new Vector2(12/ground.bounds.size.x,12/ground.bounds.size.y));}
        Sprite(scene,Resources.Load<Sprite>(LegionBiome.ObstacleKey(chapter*8)),new Vector2(-2,-2.5f),new Vector2(2.8f,1.8f),10250);
        Sprite(scene,Resources.Load<Sprite>(LegionBiome.ObstacleKey(chapter*8)),new Vector2(2,-1.8f),new Vector2(2.2f,1.4f),10180);
    }
    private static GameObject Sprite(Scene scene,Sprite sprite,Vector2 position,Vector2 size,int order)
    {var go=new GameObject("Biome");SceneManager.MoveGameObjectToScene(go,scene);go.layer=31;go.transform.position=position;var r=go.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingOrder=order;go.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);return go;}
    private static RectTransform Box(Transform parent,float x,float y,float w,float h,Color? color)
    {var go=new GameObject("Box",typeof(RectTransform));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;if(color.HasValue)go.AddComponent<Image>().color=color.Value;return r;}
    private static RectTransform Picture(Transform parent,Sprite sprite,float x,float y,float w,float h,bool aspect)
    {var r=Box(parent,x,y,w,h,null);var image=r.gameObject.AddComponent<Image>();image.sprite=sprite;image.preserveAspect=aspect;return r;}
    private static void Text(Transform parent,TMP_FontAsset font,string value,float x,float y,float w,float h,int size)
    {var r=Box(parent,x,y,w,h,null);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.text=value;t.fontSize=size;t.color=Color.white;}
}
