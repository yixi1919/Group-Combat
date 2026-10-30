using System;
using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;

public static class Ui80Upgrade
{
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;}
    public static void FixFont()
    {
        AssetDatabase.ImportAsset("Assets/Resources/Art/Research55/Research55Black.ttf",ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Resources/Art/Research55/Research55Black SDF.asset");
        string missing=new string("理闲".Where(c=>!font.characterLookupTable.ContainsKey(c)).ToArray());
        if(missing.Length>0)
        {
            try{UnityEngine.TextCore.LowLevel.FontEngine.UnloadFontFace();font.atlasPopulationMode=AtlasPopulationMode.Dynamic;if(!font.TryAddCharacters(missing,out string unsupported))throw new InvalidOperationException("Missing glyphs: "+unsupported);}
            finally{font.atlasPopulationMode=AtlasPopulationMode.Static;}
            EditorUtility.SetDirty(font);foreach(var atlas in font.atlasTextures)EditorUtility.SetDirty(atlas);AssetDatabase.SaveAssets();
        }
        string path="ArtProduction/Research55/characters.txt";string chars=File.ReadAllText(path).TrimEnd();foreach(char c in "理闲")if(!chars.Contains(c.ToString()))chars+=c;File.WriteAllText(path,chars+"\n");
    }
    public static void ImportBite()
    {
        const string path="Assets/Resources/Art/EnemyMelee80/Clamp.png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=256;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.filterMode=FilterMode.Bilinear;imp.wrapMode=TextureWrapMode.Clamp;imp.maxTextureSize=2048;
        var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);
        var fac=new SpriteDataProviderFactories();fac.Init();var provider=fac.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var rects=new SpriteRect[5];
        for(int i=0;i<5;i++){string name="EnemyClamp80_"+i;var previous=old.FirstOrDefault(r=>r.name==name);rects[i]=new SpriteRect{name=name,spriteID=previous!=null?previous.spriteID:GUID.Generate(),rect=new Rect(i*256+20,16,160,224),alignment=SpriteAlignment.Custom,pivot=new Vector2(24f/160,.5f)};}
        provider.SetSpriteRects(rects);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();imp.SaveAndReimport();
    }
    static Image Pic(Transform parent,string name,Color color,float x,float y,float w,float h)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.layer=parent.gameObject.layer;go.transform.SetParent(parent,false);var image=go.GetComponent<Image>();image.color=color;image.raycastTarget=false;At(image.rectTransform,x,y,w,h);return image;
    }
    public static void AddZoom()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);
        if(scene.isDirty)throw new InvalidOperationException("GamePlay has unsaved edits; save those before adding the HUD slider.");
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var top=bank.GetComponentsInChildren<RectTransform>(true).First(r=>r.name=="Telemetry");
        if(top.Find("CameraZoom80")!=null)return;
        var header=top.GetComponentsInChildren<TMP_Text>(true).Single(t=>t.GetComponent<UiSceneNode>()?.key=="Text/BuildHud"&&t.GetComponent<UiSceneNode>().slot==1);var max=header.rectTransform.anchorMax;max.x=.55f;header.rectTransform.anchorMax=max;
        var caption=new GameObject("CameraZoomCaption",typeof(RectTransform),typeof(TextMeshProUGUI));caption.layer=top.gameObject.layer;caption.transform.SetParent(top,false);var text=caption.GetComponent<TMP_Text>();text.text="视野";text.font=header.font;text.fontSharedMaterial=header.fontSharedMaterial;text.fontSize=text.fontSizeMax=25;text.fontSizeMin=20;text.enableAutoSizing=true;text.enableWordWrapping=false;text.alignment=TextAlignmentOptions.Center;text.color=new Color(.55f,.95f,1);text.raycastTarget=false;At(text.rectTransform,.55f,.17f,.08f,.31f);
        var touch=Pic(top,"CameraZoom80",new Color(0,0,0,.001f),.635f,.13f,.23f,.38f);touch.raycastTarget=true;
        var slider=touch.gameObject.AddComponent<Slider>();slider.minValue=20;slider.maxValue=60;slider.wholeNumbers=false;slider.value=40;slider.direction=Slider.Direction.LeftToRight;
        var track=Pic(touch.transform,"Track",new Color(.015f,.04f,.08f),0,.36f,1,.25f);var edge=track.gameObject.AddComponent<Outline>();edge.effectColor=new Color(.22f,.55f,.68f);edge.effectDistance=Vector2.one;
        var fillArea=new GameObject("FillArea",typeof(RectTransform));fillArea.layer=top.gameObject.layer;fillArea.transform.SetParent(touch.transform,false);At((RectTransform)fillArea.transform,.02f,.40f,.96f,.17f);
        var fill=Pic(fillArea.transform,"Fill",new Color(.12f,.8f,.95f),0,0,1,1);slider.fillRect=fill.rectTransform;
        var handles=new GameObject("HandleArea",typeof(RectTransform));handles.layer=top.gameObject.layer;handles.transform.SetParent(touch.transform,false);At((RectTransform)handles.transform,.025f,.24f,.95f,.52f);
        var handle=Pic(handles.transform,"Handle",new Color(.8f,.97f,1),.5f,.5f,0,0);handle.rectTransform.sizeDelta=new Vector2(18,0);var outline=handle.gameObject.AddComponent<Outline>();outline.effectColor=new Color(.02f,.18f,.25f);outline.effectDistance=Vector2.one*2;
        slider.handleRect=handle.rectTransform;slider.targetGraphic=handle;slider.SetValueWithoutNotify(40);var colors=slider.colors;colors.normalColor=Color.white;colors.highlightedColor=Color.white;colors.pressedColor=new Color(.4f,.9f,1);slider.colors=colors;
        touch.gameObject.AddComponent<BattleHudZoom80>().slider=slider;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
}
