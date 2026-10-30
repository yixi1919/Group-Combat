using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;

public static class Combat77Upgrade
{
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;r.localScale=Vector3.one;}
    public static void ImportArt()
    {
        const string path="Assets/Resources/Art/EnemyMelee77/Clamp.png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));int w=tex.width,h=tex.height;var px=tex.GetPixels32();
        var ranges=new List<Vector2Int>();int begin=-1;
        for(int x=0;x<=w;x++)
        {
            int count=0;if(x<w)for(int y=0;y<h;y++){var c=px[y*w+x];if(c.a>48&&c.r>80)count++;}
            bool active=count>5;if(active&&begin<0)begin=x;if(!active&&begin>=0){ranges.Add(new Vector2Int(begin,x-1));begin=-1;}
        }
        for(int i=ranges.Count-1;i>0;i--)if(ranges[i].x-ranges[i-1].y<12){ranges[i-1]=new Vector2Int(ranges[i-1].x,ranges[i].y);ranges.RemoveAt(i);}
        if(ranges.Count!=5)throw new InvalidOperationException("Expected five separated bite frames, found "+ranges.Count);
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=256;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.filterMode=FilterMode.Bilinear;imp.wrapMode=TextureWrapMode.Clamp;imp.maxTextureSize=4096;
        var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);
        var fac=new SpriteDataProviderFactories();fac.Init();var provider=fac.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var rects=new List<SpriteRect>();
        for(int i=0;i<5;i++)
        {
            var range=ranges[i];int bottom=h,top=0;
            for(int x=range.x;x<=range.y;x++)for(int y=0;y<h;y++)if(px[y*w+x].a>48){bottom=Math.Min(bottom,y);top=Math.Max(top,y);}
            int left=Math.Max(0,range.x-8),right=Math.Min(w-1,range.y+8);bottom=Math.Max(0,bottom-8);top=Math.Min(h-1,top+8);
            string name="EnemyClamp77_"+i;var previous=old.FirstOrDefault(r=>r.name==name);
            rects.Add(new SpriteRect{name=name,spriteID=previous!=null?previous.spriteID:GUID.Generate(),rect=new Rect(left,bottom,right-left+1,top-bottom+1),alignment=SpriteAlignment.Custom,pivot=new Vector2(24f/(right-left+1),.5f)});
        }
        provider.SetSpriteRects(rects.ToArray());provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();imp.SaveAndReimport();UnityEngine.Object.DestroyImmediate(tex);
        const string background="Assets/Resources/Art/Pause77/Background.png";AssetDatabase.ImportAsset(background,ImportAssetOptions.ForceUpdate);var b=(TextureImporter)AssetImporter.GetAtPath(background);b.textureType=TextureImporterType.Sprite;b.spriteImportMode=SpriteImportMode.Single;b.mipmapEnabled=false;b.textureCompression=TextureImporterCompression.CompressedHQ;b.maxTextureSize=2048;b.SaveAndReimport();
    }
    static void Type(TMP_Text t,float size)
    {
        t.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Resources/Art/Research55/Research55Black SDF.asset");t.fontSharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Art/Shop61/ShopText.mat");t.fontSize=t.fontSizeMax=size;t.fontSizeMin=size*.72f;t.enableAutoSizing=true;t.alignment=TextAlignmentOptions.Center;t.enableWordWrapping=false;t.overflowMode=TextOverflowModes.Ellipsis;t.color=Color.white;t.fontStyle=FontStyles.Normal;
        var style=t.GetComponent<Ui54TextStyle>();if(style!=null){style.darkInk=false;style.forceWhite=true;}
    }
    public static void StylePause()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);
        if(scene.isDirty)throw new InvalidOperationException("GamePlay has unsaved edits; save those before styling pause.");
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var root=bank.dialogs.Single(v=>v.id=="LegionPause").root;
        var card=root.Find("UI54ModalCard");if(card!=null){foreach(Transform child in card.Cast<Transform>().ToArray())child.SetParent(root,false);UnityEngine.Object.DestroyImmediate(card.gameObject);}
        var briefing=root.Find("UI54Briefing");if(briefing!=null)UnityEngine.Object.DestroyImmediate(briefing.gameObject);
        foreach(var skin in root.GetComponentsInChildren<Ui54Skin>(true))UnityEngine.Object.DestroyImmediate(skin);
        foreach(var edge in root.GetComponentsInChildren<Outline>(true))edge.enabled=false;
        At(root,0,0,1,1);var image=root.GetComponent<Image>();image.sprite=Resources.Load<Sprite>("Art/Pause77/Background");image.type=Image.Type.Simple;image.preserveAspect=false;image.color=Color.white;image.material=null;
        var buttons=root.GetComponentsInChildren<Button>(true).OrderBy(b=>b.GetComponent<UiSceneNode>().slot).ToArray();
        var toggle=buttons.FirstOrDefault(b=>b.name=="切换大字选卡");if(toggle!=null)UnityEngine.Object.DestroyImmediate(toggle.gameObject);
        string[] names={"继续作战","撤离并结算","设置"};float[] ys={.394f,.287f,.189f};float[] hs={.094f,.093f,.081f};
        for(int i=0;i<3;i++)
        {
            var b=root.GetComponentsInChildren<Button>(true).Single(x=>x.name==names[i]);b.GetComponent<UiSceneNode>().slot=i;At((RectTransform)b.transform,.082f,ys[i],.836f,hs[i]);
            var skin=b.GetComponent<Ui61ShopSkin>()??b.gameObject.AddComponent<Ui61ShopSkin>();skin.normal=i==0?"ButtonGold":"ButtonSlate";skin.button=true;skin.Apply(b.image,skin.normal);
            var label=b.GetComponentInChildren<TMP_Text>(true);Type(label,i==0?72:64);At(label.rectTransform,.06f,.08f,.88f,.84f);
            if(i==2){var icon=b.transform.Find("Art-Settings") as RectTransform;if(icon!=null){At(icon,.30f,.18f,.13f,.64f);icon.GetComponent<Image>().preserveAspect=true;}At(label.rectTransform,.43f,.08f,.30f,.84f);}
        }
        var labels=root.GetComponentsInChildren<TMP_Text>(true).Where(t=>t.GetComponent<UiSceneNode>()?.key=="Text/ShowPause").OrderBy(t=>t.GetComponent<UiSceneNode>().slot).ToArray();
        Type(labels[0],86);At(labels[0].rectTransform,.19f,.785f,.62f,.055f);
        Type(labels[1],36);labels[1].enableWordWrapping=true;labels[1].alignment=TextAlignmentOptions.MidlineLeft;At(labels[1].rectTransform,.22f,.081f,.65f,.083f);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
}
