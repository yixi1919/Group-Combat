using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;
public sealed class Ui15Art:AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Art/Ui15/"))return;var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.spritePixelsPerUnit=100;var settings=new TextureImporterSettings();t.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;t.SetTextureSettings(settings);t.alphaIsTransparency=true;t.mipmapEnabled=false;t.isReadable=false;t.filterMode=FilterMode.Bilinear;t.textureCompression=TextureImporterCompression.Uncompressed;t.maxTextureSize=256;t.wrapMode=TextureWrapMode.Clamp;
    }
    public static void BuildAndPreview()
    {
        Directory.CreateDirectory("Assets/Art/Ui15");const string path="Assets/Art/Ui15/Ui15.spriteatlas";var atlas=AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);if(atlas==null){atlas=new SpriteAtlas();AssetDatabase.CreateAsset(atlas,path);}
        var packing=atlas.GetPackingSettings();packing.enableRotation=false;packing.enableTightPacking=false;packing.padding=4;atlas.SetPackingSettings(packing);var textures=atlas.GetTextureSettings();textures.generateMipMaps=false;textures.filterMode=FilterMode.Bilinear;atlas.SetTextureSettings(textures);var platform=atlas.GetPlatformSettings("DefaultTexturePlatform");platform.maxTextureSize=2048;platform.textureCompression=TextureImporterCompression.Compressed;atlas.SetPlatformSettings(platform);
        var old=atlas.GetPackables();if(old.Length>0)atlas.Remove(old);foreach(var file in Directory.GetFiles("Assets/Resources/Art/Ui15","*.png")){string normalized=file.Replace('\\','/');AssetDatabase.ImportAsset(normalized,ImportAssetOptions.ForceUpdate);atlas.Add(new Object[]{AssetDatabase.LoadAssetAtPath<Sprite>(normalized)});}atlas.SetIncludeInBuild(true);EditorUtility.SetDirty(atlas);AssetDatabase.SaveAssets();Render();
    }
    public static void SaveBuildWarnings()
    {
        var method=typeof(UnityEditor.Build.Reporting.BuildReport).GetMethod("GetLatestReport",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
        var report=method?.Invoke(null,null) as UnityEditor.Build.Reporting.BuildReport;
        File.WriteAllLines("Development/Verification30/build-warnings.txt",report!=null?report.steps.SelectMany(step=>step.messages).Where(m=>m.type==LogType.Warning).Select(m=>m.content).Distinct():new[]{"No latest report method"});
    }
    public static void Render()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1440,1560,24);var texture=new Texture2D(1440,1560,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try
        {
            var camGo=new GameObject("IconCamera");SceneManager.MoveGameObjectToScene(camGo,scene);var camera=camGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=Vector3.back*10;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=LegionUi.Ink;
            var root=new GameObject("IconBoard",typeof(Canvas),typeof(CanvasScaler));SceneManager.MoveGameObjectToScene(root,scene);var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1440,1560);
            var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");Text(root.transform,font,"商业手游 UI · 图标与装饰",.03f,.94f,.94f,.045f,42);Text(root.transform,font,"28张新图标 / 8张沿用装饰 / 透明背景 / 实际接入导航、研究与指令",.03f,.90f,.94f,.03f,24);
            string[] labels={"补给宝箱","金币","钻石","研发","任务","出征","强化研究","指令研究","兵种","武器升级","防御","人口","卡槽","图鉴","体力","治疗","目标诱饵","爆破","冰冻","融合","集结","维修","殉爆","连携","狂暴","狙击","治疗光线","防护核心","设置","排行榜","免广券","随机碎片","未开宝箱","可开宝箱","已开宝箱","扫荡","兴奋剂"};
            for(int i=0;i<LegionUiAssets.Names.Length;i++)
            {
                var card=Box(root.transform,.025f+i%6*.16f,.745f-i/6*.12f,.15f,.112f);card.gameObject.AddComponent<Image>().color=LegionUi.Panel;var icon=Box(card,.12f,.23f,.76f,.72f).gameObject.AddComponent<Image>();icon.sprite=LegionUiAssets.Load(LegionUiAssets.Names[i]);icon.preserveAspect=true;Text(card,font,labels[i],.04f,.02f,.92f,.19f,25);
            }
            Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,1440,1560),0,0);texture.Apply();Directory.CreateDirectory("Development/Verification30");File.WriteAllBytes("Development/Verification30/ui-assets-overview.png",texture.EncodeToPNG());
        }
        finally{RenderTexture.active=previous;EditorSceneManager.ClosePreviewScene(scene);Object.DestroyImmediate(texture);Object.DestroyImmediate(rt);}
    }
    private static RectTransform Box(Transform parent,float x,float y,float w,float h)
    {var go=new GameObject("Box",typeof(RectTransform));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;return r;}
    private static void Text(Transform parent,TMP_FontAsset font,string value,float x,float y,float w,float h,int size)
    {var r=Box(parent,x,y,w,h);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.text=value;t.fontSize=size;t.color=Color.white;t.alignment=TextAlignmentOptions.Center;}
}

