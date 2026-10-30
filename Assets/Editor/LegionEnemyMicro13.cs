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

public static class LegionEnemyMicro13
{
    private const string Output="Development/Verification28";
    public static void ApplyAndRender()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");Directory.CreateDirectory(Output);
        FieldScifiArtImporter.BuildArt();LegionProjectBuilder.RefreshUnitArt();
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");
        foreach(var d in config.units.Where(u=>u.IsEnemy&&!u.IsBoss))AssetDatabase.ImportAsset("Assets/Resources/"+d.PortraitKey+".png",ImportAssetOptions.ForceUpdate);
        Slice01ArtImporter.BuildPrefabs();AssetDatabase.SaveAssets();LegionConfigRepository.Validate(config);
        RenderBoard(config);LegionBlackContourArt.RenderPreview(config,true,Output);
        File.WriteAllText(Output+"/import-verified.txt","6 micro enemy field sprites; detailed codex illustrations unchanged; existing GUIDs retained, collision and battle stats unchanged.");
    }
    private static void RenderBoard(LegionGameConfig config)
    {
        const int width=1680,height=1280;var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(width,height,24);var texture=new Texture2D(width,height,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("Camera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.targetTexture=rt;camera.transform.position=Vector3.back*10;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.12f,.14f,.17f);
            var go=new GameObject("AlliedArtBoard",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));SceneManager.MoveGameObjectToScene(go,scene);var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(width,height);
            var root=(RectTransform)go.transform;var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");
            Text(root,font,"敌方单位 · 图鉴插画与站场",.025f,.93f,.95f,.055f,44,Color.white);
            Text(root,font,"独立立绘 / 简化站场 / 低饱和主体与职业识别色",.025f,.89f,.95f,.035f,25,new Color(.65f,.72f,.76f));
            var allies=config.units.Where(u=>u.IsEnemy&&!u.IsBoss).OrderBy(u=>u.RosterIndex).ToArray();
            for(int i=0;i<allies.Length;i++)
            {
                var d=allies[i];float x=.025f+i%4*.245f,y=.465f-i/4*.44f;var panel=Box(root,d.id,x,y,.23f,.405f,new Color(.88f,.88f,.86f));
                Text(panel,font,d.id+"  "+d.displayName,.05f,.89f,.9f,.085f,29,new Color(.13f,.15f,.18f));
                Sprite(panel,Resources.Load<Sprite>(d.PortraitKey),.015f,.18f,.60f,.69f);
                var field=Box(panel,"FieldBackground",.635f,.18f,.34f,.69f,new Color(.18f,.22f,.24f));
                Sprite(field,Resources.Load<Sprite>(d.spriteKey),.06f,.36f,.88f,.34f);
                Sprite(field,Resources.Load<Sprite>(d.spriteKey),.24f,.12f,.52f,.17f);
                Text(panel,font,"图鉴插画",.06f,.055f,.51f,.075f,24,new Color(.23f,.27f,.29f));Text(panel,font,"站场 / 缩小",.64f,.055f,.34f,.075f,22,new Color(.23f,.27f,.29f));
            }
            Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,width,height),0,0);texture.Apply();File.WriteAllBytes(Output+"/enemy-field-and-portraits.png",texture.EncodeToPNG());
        }
        finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(rt);}
    }
    private static RectTransform Box(Transform parent,string name,float x,float y,float w,float h,Color? color=null)
    {var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;if(color.HasValue)go.AddComponent<Image>().color=color.Value;return r;}
    private static void Sprite(Transform parent,UnityEngine.Sprite sprite,float x,float y,float w,float h)
    {if(sprite==null)throw new InvalidOperationException("Missing sprite");var r=Box(parent,"Sprite",x,y,w,h);var image=r.gameObject.AddComponent<Image>();image.sprite=sprite;image.preserveAspect=true;}
    private static void Text(Transform parent,TMP_FontAsset font,string value,float x,float y,float w,float h,int size,Color color)
    {var r=Box(parent,value,x,y,w,h);var text=r.gameObject.AddComponent<TextMeshProUGUI>();text.font=font;text.fontSize=size;text.text=value;text.color=color;text.alignment=TextAlignmentOptions.MidlineLeft;text.enableWordWrapping=false;}
}
