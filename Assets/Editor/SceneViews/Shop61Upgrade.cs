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

public static class Shop61Upgrade
{
    const string Root="Assets/Resources/Art/Shop61/";
    static TMP_FontAsset font;
    static Material textMaterial;
    public static void Apply()
    {
        Import("units",4,"U01 U02 U03 U04 U05 U06 U07 Elite");
        Import("enhancements-a",4,"C08 C09 C10 C11 C12 C13 C14 C15 C16 C17 C18 C29");
        Import("enhancements-b",4,"C31 C33 C34 C37 C39 Supply MobileFortress AmmoChain");
        Import("commands",4,"C19 C20 C21 C22 C23 C24 C25 C26 C27 C28 C30 C32 C35 C38 C41 C40");
        Import("legendary",2,"L01 L02 L03 L04");
        Import("skins",3,"CardCommon CardRare CardLegendary ButtonGold ButtonSlate ButtonDisabled UnusedBadge0 UnusedBadge1 UnusedBadge2",true);
        Import("controls",3,"BadgeCommon BadgeRare BadgeLegendary Refresh Video TakeAll");
        Import("background",1,"Background");Ui61Shop.sprites.Clear();
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Resources/Art/Research55/Research55Black SDF.asset");
        textMaterial=AssetDatabase.LoadAssetAtPath<Material>(Root+"ShopText.mat");
        if(textMaterial==null){textMaterial=new Material(font.material);AssetDatabase.CreateAsset(textMaterial,Root+"ShopText.mat");}
        textMaterial.SetFloat(ShaderUtilities.ID_FaceDilate,.03f);textMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth,.25f);textMaterial.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);textMaterial.EnableKeyword("OUTLINE_ON");EditorUtility.SetDirty(textMaterial);
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var root=bank.dialogs.Single(d=>d.id=="BattleShop").root;
        if(root.GetComponent<Ui61Shop>()!=null)throw new InvalidOperationException("Shop61 already authored; edit saved scene instead of repeating migration.");
        UnityEngine.Object.DestroyImmediate(root.GetComponent<Ui59ShopTheme>());root.gameObject.AddComponent<Ui61Shop>();
        foreach(var im in root.GetComponentsInChildren<Image>(true)){im.material=null;var edge=im.GetComponent<Outline>();if(edge!=null)edge.enabled=false;}
        Skin(root.GetComponent<Image>(),"Background");Hide(root.Find("UI54ShopBanner"));
        var texts=Texts(root);At(texts[0].rectTransform,.045f,.905f,.91f,.07f);Type(texts[0],66);
        At(texts[1].rectTransform,.05f,.837f,.48f,.05f);Type(texts[1],46);At(texts[2].rectTransform,.54f,.837f,.41f,.05f);Type(texts[2],41);texts[2].alignment=TextAlignmentOptions.MidlineRight;
        for(int n=0;n<3;n++)
        {
            var row=(RectTransform)root.Find("Offer"+n);At(row,.025f,.620f-n*.208f,.95f,.195f);Skin(row.GetComponent<Image>(),"CardCommon",false,true);
            var presenter=row.gameObject.AddComponent<Ui61ShopRow>();presenter.art=row.Find("CardArt").GetComponent<Image>();At(presenter.art.rectTransform,.025f,.10f,.32f,.80f);presenter.art.preserveAspect=true;
            var labels=Texts(row);presenter.title=labels[0];presenter.rarity=labels[1];
            At(labels[0].rectTransform,.36f,.70f,.445f,.23f);Type(labels[0],48);labels[0].enableWordWrapping=false;
            At(labels[1].rectTransform,.825f,.735f,.13f,.16f);Type(labels[1],34);labels[1].alignment=TextAlignmentOptions.Center;
            presenter.badge=Pic(row,"ShopRarityBadge","BadgeCommon",.815f,.71f,.15f,.21f);presenter.badge.transform.SetSiblingIndex(labels[1].transform.GetSiblingIndex());
            At(labels[2].rectTransform,.37f,.235f,.59f,.43f);Type(labels[2],32);labels[2].fontSizeMin=23;labels[2].enableWordWrapping=true;labels[2].alignment=TextAlignmentOptions.MidlineLeft;
            for(int i=3;i<labels.Length;i++){At(labels[i].rectTransform,.365f,i==3?.035f:.19f,.595f,.16f);Type(labels[i],31);labels[i].fontSizeMin=23;labels[i].enableWordWrapping=false;labels[i].alignment=TextAlignmentOptions.MidlineRight;}
            Hide(row.Find("RarityStripe"));
        }
        var buttons=root.Cast<Transform>().Select(t=>t.GetComponent<Button>()).Where(b=>b!=null&&!b.name.StartsWith("Offer")).ToArray();
        for(int i=0;i<4;i++)
        {
            var b=buttons[i];At((RectTransform)b.transform,i==0?.03f:.03f+(i-1)*.32f,i==0?.112f:.023f,i==0?.94f:.30f,i==0?.074f:.079f);Skin(b.image,i==0?"ButtonGold":"ButtonSlate",true);
            var t=b.GetComponentInChildren<TMP_Text>(true);At(t.rectTransform,i==0?.04f:.34f,.08f,i==0?.92f:.63f,.84f);Type(t,i==0?58:34);t.fontSizeMin=i==0?42:24;t.enableWordWrapping=true;t.alignment=TextAlignmentOptions.Center;
            if(i>0)Pic(b.transform,"ShopActionIcon",i==1?"Refresh":i==2?"Video":"TakeAll",.07f,.20f,.25f,.60f);
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));
        var missing=config.Data.cards.Where(c=>Ui61Shop.Art(Ui61Shop.ArtKey(new CardOffer(c,c.id,1)))==null).Select(c=>c.id).ToArray();
        if(missing.Length>0)throw new Exception("Missing shop illustrations: "+string.Join(",",missing));
        File.WriteAllText("Development/Shop61/art-coverage.json","{\"cards\":"+config.Data.cards.Length+",\"missing\":[]}");
        UiSceneMigration.RenderBoundPages();
    }
    public static void Render()=>UiSceneMigration.RenderAdaptivePages();
    public static void Refine()
    {
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Resources/Art/Research55/Research55Black SDF.asset");textMaterial=AssetDatabase.LoadAssetAtPath<Material>(Root+"ShopText.mat");
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var root=bank.dialogs.Single(d=>d.id=="BattleShop").root;
        foreach(var skin in root.GetComponentsInChildren<Ui61ShopSkin>(true))skin.Apply(skin.GetComponent<Image>(),skin.normal);
        var texts=Texts(root);Type(texts[0],84);Type(texts[1],51);Type(texts[2],47);
        var overlay=new GameObject("ShopItemDetails",typeof(RectTransform),typeof(Image));overlay.transform.SetParent(root,false);At((RectTransform)overlay.transform,0,0,1,1);overlay.GetComponent<Image>().color=new Color(0,0,0,.86f);
        var panel=Pic(overlay.transform,"DetailsPanel","CardCommon",.055f,.20f,.89f,.60f);panel.preserveAspect=false;panel.type=Image.Type.Sliced;panel.pixelsPerUnitMultiplier=2.5f;panel.raycastTarget=true;
        var details=overlay.AddComponent<Ui55Details>();details.title=NewText(panel.transform,"ItemName","商品详情",.07f,.84f,.86f,.10f,52);details.portrait=Pic(panel.transform,"ItemPortrait","U01",.07f,.59f,.25f,.23f);
        details.body=NewText(panel.transform,"Description","",.07f,.16f,.86f,.40f,34);details.body.fontSizeMin=26;details.body.alignment=TextAlignmentOptions.TopLeft;
        var back=Pic(panel.transform,"CloseDetails","ButtonSlate",.57f,.64f,.34f,.13f);back.preserveAspect=false;back.type=Image.Type.Sliced;back.pixelsPerUnitMultiplier=2.5f;back.raycastTarget=true;details.close=back.gameObject.AddComponent<Button>();NewText(back.transform,"CloseLabel","返回",.04f,.04f,.92f,.92f,40).alignment=TextAlignmentOptions.Center;
        overlay.SetActive(false);
        for(int n=0;n<3;n++)
        {
            var row=root.Find("Offer"+n);var p=row.GetComponent<Ui61ShopRow>();var labels=Texts(row);At(p.title.rectTransform,.36f,.67f,.445f,.24f);Type(p.title,59);p.title.enableWordWrapping=false;
            At(labels[2].rectTransform,.37f,.225f,.59f,.41f);p.source=labels[2];p.source.enabled=false;p.summary=NewText(row,"ShopSummary","",.37f,.225f,.59f,.41f,39);p.summary.fontSizeMin=27;
            for(int i=3;i<labels.Length;i++){At(labels[i].rectTransform,.365f,i==3?.055f:.19f,.595f,.14f);Type(labels[i],36);labels[i].fontSizeMin=26;labels[i].enableWordWrapping=false;labels[i].alignment=TextAlignmentOptions.MidlineRight;}
            At(p.art.rectTransform,.025f,.18f,.32f,.72f);
            var buttonArt=Pic(row,"ItemDetailsButton","ButtonSlate",.075f,.035f,.22f,.11f);buttonArt.preserveAspect=false;buttonArt.type=Image.Type.Sliced;buttonArt.pixelsPerUnitMultiplier=5;buttonArt.raycastTarget=true;p.detailsButton=buttonArt.gameObject.AddComponent<Button>();NewText(buttonArt.transform,"DetailsLabel","详情",.03f,.02f,.94f,.96f,27).alignment=TextAlignmentOptions.Center;p.details=details;
        }
        var buttons=root.Cast<Transform>().Select(t=>t.GetComponent<Button>()).Where(b=>b!=null&&!b.name.StartsWith("Offer")).ToArray();
        for(int i=0;i<4;i++)
        {
            var t=buttons[i].GetComponentInChildren<TMP_Text>(true);Type(t,i==0?66:32);t.fontSizeMin=i==0?50:24;t.enableWordWrapping=false;
            if(i>0){At(t.rectTransform,.28f,.11f,.68f,.78f);At((RectTransform)buttons[i].transform.Find("ShopActionIcon"),.055f,.20f,.20f,.60f);}
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Shop61Preview.Render();
    }
    static TMP_Text NewText(Transform p,string name,string value,float x,float y,float w,float h,int size)
    {var g=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(p,false);var t=g.GetComponent<TMP_Text>();At(t.rectTransform,x,y,w,h);t.text=value;Type(t,size);t.alignment=TextAlignmentOptions.MidlineLeft;return t;}
    public static void Finish()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var root=bank.dialogs.Single(d=>d.id=="BattleShop").root;
        var material=AssetDatabase.LoadAssetAtPath<Material>(Root+"ShopText.mat");material.SetFloat(ShaderUtilities.ID_FaceDilate,.10f);material.SetFloat(ShaderUtilities.ID_OutlineWidth,.26f);EditorUtility.SetDirty(material);
        foreach(var t in root.GetComponentsInChildren<TMP_Text>(true))t.fontStyle=FontStyles.Bold;
        var detailsPanel=root.Find("ShopItemDetails/DetailsPanel").GetComponent<Image>();detailsPanel.sprite=Ui55Skin.Art("RoundCard");detailsPanel.type=Image.Type.Sliced;detailsPanel.pixelsPerUnitMultiplier=2.5f;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Shop61Preview.Render();
    }
    static TMP_Text[] Texts(Transform p)=>p.Cast<Transform>().Select(t=>t.GetComponent<TMP_Text>()).Where(t=>t!=null).ToArray();
    static void Hide(Transform t){if(t==null)return;var n=t.GetComponent<UiSceneNode>();if(n!=null)n.visibleWhenBound=false;t.gameObject.SetActive(false);}
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.pivot=Vector2.one*.5f;r.offsetMin=r.offsetMax=Vector2.zero;}
    static void Type(TMP_Text t,int size){t.font=font;t.fontSharedMaterial=textMaterial;t.fontStyle=FontStyles.Normal;t.fontSize=size;t.fontSizeMax=size;t.fontSizeMin=size*.72f;t.enableAutoSizing=true;t.enableWordWrapping=true;t.extraPadding=true;t.raycastTarget=false;t.color=Color.white;t.overflowMode=TextOverflowModes.Ellipsis;var style=t.GetComponent<Ui54TextStyle>()??t.gameObject.AddComponent<Ui54TextStyle>();style.darkInk=false;style.forceWhite=false;}
    static void Skin(Image i,string key,bool button=false,bool rarity=false){var s=i.gameObject.AddComponent<Ui61ShopSkin>();s.normal=key;s.button=button;s.rarityCard=rarity;s.Apply(i,key);}
    static Image Pic(Transform p,string name,string key,float x,float y,float w,float h){var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(p,false);var i=go.GetComponent<Image>();At(i.rectTransform,x,y,w,h);i.sprite=Ui61Shop.Art(key);i.preserveAspect=true;i.raycastTarget=false;return i;}
    static void Import(string sheet,int cols,string list,bool sliced=false)
    {
        string path=Root+sheet+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));var px=tex.GetPixels32();int w=tex.width,h=tex.height;var names=list.Split(' ');int rows=(names.Length+cols-1)/cols;
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=100;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.maxTextureSize=2048;imp.wrapMode=TextureWrapMode.Clamp;var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);
        var fac=new SpriteDataProviderFactories();fac.Init();var provider=fac.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var rects=new List<SpriteRect>();
        for(int i=0;i<names.Length;i++)
        {
            int col=i%cols,row=i/cols;int x0=col*w/cols,x1=(col+1)*w/cols,y0=(rows-row-1)*h/rows,y1=(rows-row)*h/rows;
            if(sheet=="skins"){float[] cuts={0,.38f,.63f,1};y0=Mathf.RoundToInt((1-cuts[row+1])*h);y1=Mathf.RoundToInt((1-cuts[row])*h);}
            int l=x1,r=x0,b=y1,t=y0;
            for(int y=y0;y<y1;y++)for(int x=x0;x<x1;x++)if(px[y*w+x].a>48){l=Math.Min(l,x);r=Math.Max(r,x);b=Math.Min(b,y);t=Math.Max(t,y);}
            if(r<l)throw new Exception("Empty art "+names[i]);l=Math.Max(x0,l-2);r=Math.Min(x1-1,r+2);b=Math.Max(y0,b-2);t=Math.Min(y1-1,t+2);
            if(sheet=="background"){l=b=0;r=w-1;t=h-1;}
            var prev=old.FirstOrDefault(o=>o.name==names[i]);rects.Add(new SpriteRect{name=names[i],spriteID=prev!=null?prev.spriteID:GUID.Generate(),rect=new Rect(l,b,r-l+1,t-b+1),pivot=Vector2.one*.5f,alignment=SpriteAlignment.Center,border=sliced?Vector4.one*45:Vector4.zero});
        }
        provider.SetSpriteRects(rects.ToArray());provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();imp.SaveAndReimport();UnityEngine.Object.DestroyImmediate(tex);
    }
}
