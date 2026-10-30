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

// One-time authoring operation. All created controls are saved in LegionBase, not built at runtime.
public static class Research55Upgrade
{
    const string Root="Assets/Resources/Art/Research55/";
    static TMP_FontAsset font;static Material white,ink;
    public static void Refine()
    {
        ImportArt();BuildFont();font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Root+"Research55Black SDF.asset");white=Mat("ResearchHeading",.10f,.28f);
        var bank=UnityEngine.Object.FindObjectOfType<UiSceneCanvas>();
        foreach(var view in bank.dialogs.Where(v=>v.id=="LegionUnitResearch"||v.id=="LegionEnhancements"||v.id=="LegionCommandLibrary"))
        {
            foreach(var t in view.root.GetComponentsInChildren<TMP_Text>(true)){var style=t.GetComponent<Ui54TextStyle>();if(style!=null&&style.forceWhite){t.font=font;t.fontSharedMaterial=white;t.fontStyle=FontStyles.Normal;t.fontWeight=FontWeight.Regular;}}
            var heading=Texts(view.root)[0];heading.font=font;heading.fontSharedMaterial=white;heading.fontStyle=FontStyles.Normal;
            foreach(var p in view.root.GetComponentsInChildren<Ui55ResearchRow>(true))
            {
                At(p.itemName.rectTransform,.32f,.65f,.325f,.31f);Type(p.itemName,58);p.itemName.fontSharedMaterial=white;p.itemName.fontStyle=FontStyles.Normal;
                At(p.level.rectTransform,.645f,.76f,.105f,.17f);p.level.fontSizeMax=27;p.level.fontSizeMin=19;
                p.primaryTitle.fontSizeMax=40;p.primaryTitle.fontSizeMin=28;
                if(p.kind==Ui55ResearchRow.RowKind.Unit)
                {
                    At(p.primaryTitle.rectTransform,.04f,.45f,.92f,.53f);At(p.primaryCoins.rectTransform,.29f,.04f,.65f,.45f);p.primaryCoins.fontSizeMax=32;p.primaryCoins.fontSizeMin=23;
                    At(p.secondaryTitle.rectTransform,.04f,.60f,.92f,.39f);p.secondaryTitle.fontSizeMax=32;p.secondaryTitle.fontSizeMin=24;At(p.secondaryPieces.rectTransform,.29f,.29f,.66f,.36f);p.secondaryPieces.fontSizeMax=27;p.secondaryPieces.fontSizeMin=20;At(p.secondaryCoins.rectTransform,.29f,.00f,.66f,.34f);p.secondaryCoins.fontSizeMax=24;p.secondaryCoins.fontSizeMin=19;
                    p.health.fontSizeMax=p.attack.fontSizeMax=31;p.health.fontSizeMin=p.attack.fontSizeMin=23;
                }
                else
                {
                    At(p.primaryTitle.rectTransform,.04f,.34f,.92f,.64f);p.primaryPieces.fontSizeMax=25;p.primaryPieces.fontSizeMin=19;p.primaryCoins.fontSizeMax=29;p.primaryCoins.fontSizeMin=20;p.cap.fontSizeMax=23;p.cap.fontSizeMin=18;
                }
            }
        }
        EditorSceneManager.MarkSceneDirty(bank.gameObject.scene);EditorSceneManager.SaveScene(bank.gameObject.scene);AssetDatabase.SaveAssets();
    }
    static void BuildFont()
    {
        if(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Root+"Research55Black SDF.asset")!=null)return;
        AssetDatabase.ImportAsset(Root+"Research55Black.ttf",ImportAssetOptions.ForceUpdate);var source=AssetDatabase.LoadAssetAtPath<Font>(Root+"Research55Black.ttf");var asset=TMP_FontAsset.CreateFontAsset(source,64,12,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,4096,4096,AtlasPopulationMode.Dynamic,false);asset.name="Research55 Black SDF";
        asset.TryAddCharacters(File.ReadAllText("ArtProduction/Research55/characters.txt"),out string missing);if(!string.IsNullOrEmpty(missing))Debug.LogWarning("Research55 unsupported font glyphs: "+missing);
        var face=asset.faceInfo;face.ascentLine=face.pointSize*.99f;face.descentLine=-face.pointSize*.17f;face.lineHeight=face.pointSize*1.16f;asset.faceInfo=face;asset.fallbackFontAssetTable=new List<TMP_FontAsset>{AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset")};asset.atlasPopulationMode=AtlasPopulationMode.Static;asset.material.shader=Shader.Find("TextMeshPro/Distance Field");AssetDatabase.CreateAsset(asset,Root+"Research55Black SDF.asset");AssetDatabase.AddObjectToAsset(asset.material,asset);foreach(var atlas in asset.atlasTextures){atlas.name="Research55 Black Atlas";AssetDatabase.AddObjectToAsset(atlas,asset);}EditorUtility.SetDirty(asset);AssetDatabase.SaveAssets();
    }
    static T Add<T>(GameObject go)where T:Component=>go.GetComponent<T>()??go.AddComponent<T>();
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.pivot=Vector2.one*.5f;r.offsetMin=r.offsetMax=Vector2.zero;}
    static RectTransform Rect(Transform p,string n,float x,float y,float w,float h){var g=new GameObject(n,typeof(RectTransform));g.transform.SetParent(p,false);var r=(RectTransform)g.transform;At(r,x,y,w,h);return r;}
    static Image Pic(Transform p,string n,string art,float x,float y,float w,float h,bool slice=false){var r=Rect(p,n,x,y,w,h);var i=r.gameObject.AddComponent<Image>();Skin(i,art,slice);i.raycastTarget=false;i.preserveAspect=!slice;return i;}
    static void Skin(Image i,string art,bool slice=true){var s=Add<Ui55Skin>(i.gameObject);s.normal=Ui55Skin.Art(art);s.disabled=Ui55Skin.Art("ButtonDisabled");s.sliced=slice;s.Apply(i,art);i.material=null;}
    static TMP_Text Text(Transform p,string n,string value,float x,float y,float w,float h,int size,bool dark=false){var r=Rect(p,n,x,y,w,h);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.text=value;Type(t,size,dark);return t;}
    static void Type(TMP_Text t,int size,bool dark=false){t.font=font;t.fontSharedMaterial=dark?ink:white;t.color=dark?new Color(.08f,.08f,.13f):Color.white;t.fontStyle=FontStyles.Bold;t.fontSize=size;t.enableAutoSizing=true;t.fontSizeMax=size;t.fontSizeMin=Mathf.Max(19,size*.70f);t.extraPadding=true;t.raycastTarget=false;t.enableWordWrapping=false;t.overflowMode=TextOverflowModes.Ellipsis;t.alignment=TextAlignmentOptions.MidlineLeft;var style=Add<Ui54TextStyle>(t.gameObject);style.darkInk=dark;style.forceWhite=!dark;}
    static void Hide(Transform t){if(t==null)return;var node=t.GetComponent<UiSceneNode>();if(node!=null)node.visibleWhenBound=false;t.gameObject.SetActive(false);}
    static TMP_Text[] Texts(Transform t)=>t.Cast<Transform>().Select(c=>c.GetComponent<TMP_Text>()).Where(c=>c!=null).ToArray();
    static Button[] Buttons(Transform t)=>t.Cast<Transform>().Select(c=>c.GetComponent<Button>()).Where(c=>c!=null).ToArray();
    static Material Mat(string n,float face,float edge){var p=Root+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m==null){m=new Material(font.material);AssetDatabase.CreateAsset(m,p);}m.CopyPropertiesFromMaterial(font.material);m.SetFloat(ShaderUtilities.ID_FaceDilate,face);m.SetFloat(ShaderUtilities.ID_OutlineWidth,edge);m.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);if(edge>0)m.EnableKeyword("OUTLINE_ON");else m.DisableKeyword("OUTLINE_ON");EditorUtility.SetDirty(m);return m;}
    public static void ImportArt()
    {
        Import("research-skins",4,"ResearchCard PortraitFrame ButtonGold ButtonGreen ButtonDisabled StatPill LevelBadge ShardTrack ProgressGreen ProgressGold TitleRibbon BackTab RelicPanel EffectPill FixedTag NavIdle",true);
        Import("unit-portraits",4,"U01 U02 U03 U04 U05 U06 U07 RelicCore",false);
        Import("enhancement-a",4,"C08 C09 C10 C11 C12 C13 C14 C15 C16 C17 C18 C29",false);
        Import("enhancement-b",4,"C31 C33 C34 C37 C39 Puzzle Coin Diamond",false);
        Import("command-icons",4,"C19 C20 C21 C22 C23 C24 C25 C26 C27 C28 C30 C32 C35 C38 C41 CommandPuzzle",false);
        Import("stat-parts",4,"Heart Bullet Star ShardRed ShardBlue ShardPurple ShardOrange ShardGreen ShardYellow ShardGold Coins Diamond",false);
        Import("research-headers",1,"UnitsHeader EnhancementsHeader CommandsHeader",false,true);
        Import("research-background",1,"ResearchBackground",false,true);
        Import("research-card",1,"RoundCard",true);
        Ui55Skin.cache.Clear();font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");white=Mat("ResearchWhite",.06f,.20f);ink=Mat("ResearchInk",.035f,0);
    }
    static void Import(string sheet,int cols,string list,bool sliced,bool opaque=false)
    {
        string path=Root+sheet+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));var px=tex.GetPixels32();int w=tex.width,h=tex.height;var names=list.Split(' ');int rows=(names.Length+cols-1)/cols;
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=100;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.maxTextureSize=2048;imp.wrapMode=TextureWrapMode.Clamp;var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var rects=new List<SpriteRect>();
        var components=new Dictionary<int,Rect>();var areas=new Dictionary<int,int>();
        if(sheet=="research-skins")
        {
            var seen=new bool[px.Length];var queue=new Queue<int>();for(int n=0;n<px.Length;n++)if(!seen[n]&&px[n].a>64){seen[n]=true;queue.Enqueue(n);int l=w,b=h,r=0,t=0,count=0;while(queue.Count>0){int k=queue.Dequeue(),x=k%w,y=k/w;count++;l=Math.Min(l,x);r=Math.Max(r,x);b=Math.Min(b,y);t=Math.Max(t,y);foreach(int a in new[]{k-1,k+1,k-w,k+w})if(a>=0&&a<px.Length&&!seen[a]&&px[a].a>64&&Math.Abs(a%w-x)+Math.Abs(a/w-y)==1){seen[a]=true;queue.Enqueue(a);}}if(count<200)continue;int cell=Mathf.Clamp((h-1-(b+t)/2)*rows/h,0,rows-1)*cols+Mathf.Clamp((l+r)/2*cols/w,0,cols-1);if(!areas.ContainsKey(cell)||areas[cell]<count){areas[cell]=count;components[cell]=new Rect(Math.Max(0,l-2),Math.Max(0,b-2),Math.Min(w-1,r+2)-Math.Max(0,l-2)+1,Math.Min(h-1,t+2)-Math.Max(0,b-2)+1);}}
        }
        for(int i=0;i<names.Length;i++)
        {
            int x0=i%cols*w/cols,x1=(i%cols+1)*w/cols,y0=(rows-1-i/cols)*h/rows,y1=(rows-i/cols)*h/rows;Rect rect;
            if(components.TryGetValue(i,out rect)){}
            else if(opaque)rect=new Rect(x0,y0,x1-x0,y1-y0);
            else{int l=x1,r=x0,b=y1,t=y0,guard=cols>1?Mathf.RoundToInt((x1-x0)*.025f):0;for(int y=y0+guard;y<y1-guard;y++)for(int x=x0+guard;x<x1-guard;x++)if(px[y*w+x].a>40){l=Math.Min(l,x);r=Math.Max(r,x);b=Math.Min(b,y);t=Math.Max(t,y);}if(r<l)throw new Exception("Empty "+names[i]);rect=new Rect(Math.Max(x0,l-2),Math.Max(y0,b-2),Math.Min(x1-1,r+2)-Math.Max(x0,l-2)+1,Math.Min(y1-1,t+2)-Math.Max(y0,b-2)+1);}
            var prior=old.FirstOrDefault(q=>q.name==names[i]);float border=sheet=="research-card"?110:Mathf.Min(rect.width,rect.height)*.20f;rects.Add(new SpriteRect{name=names[i],spriteID=prior!=null?prior.spriteID:GUID.Generate(),rect=rect,pivot=Vector2.one*.5f,alignment=SpriteAlignment.Center,border=sliced?Vector4.one*border:Vector4.zero});
        }
        provider.SetSpriteRects(rects.ToArray());provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();imp.SaveAndReimport();UnityEngine.Object.DestroyImmediate(tex);
    }
    public static void Apply()
    {
        ImportArt();var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/LegionBase.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
        foreach(var v in bank.dialogs.Where(v=>v.id=="LegionUnitResearch"||v.id=="LegionEnhancements"||v.id=="LegionCommandLibrary")){if(v.root.GetComponentInChildren<Ui55ResearchRow>(true)!=null)throw new Exception("Research55 already authored");Style(v.root,v.id);}
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
    static void Style(RectTransform root,string id)
    {
        bool units=id=="LegionUnitResearch",command=id=="LegionCommandLibrary";Skin(root.GetComponent<Image>(),"ResearchBackground",false);
        foreach(var child in root.Cast<Transform>().Where(c=>c.name.Contains("ResearchArt")||c.name=="ModalRule").ToArray())Hide(child);
        var header=Pic(root,"Research55Header",units?"UnitsHeader":command?"CommandsHeader":"EnhancementsHeader",0,units?.80f:.70f,1,units?.20f:.30f);header.preserveAspect=false;header.transform.SetAsFirstSibling();
        var texts=Texts(root);var title=texts[0];At(title.rectTransform,units?.21f:.05f,units?.925f:.845f,units?.35f:.9f,units?.065f:.09f);Type(title,units?66:100);if(!units)title.alignment=TextAlignmentOptions.Center;foreach(var t in texts.Skip(1))Hide(t.transform);
        if(command){var ribbon=Pic(root,"Research55TitleRibbon","TitleRibbon",.08f,.845f,.84f,.09f,true);ribbon.transform.SetSiblingIndex(title.transform.GetSiblingIndex());}else if(!units){var sub=Text(root,"Research55Subtitle","升级提升全军能力",.20f,.81f,.60f,.035f,34);sub.alignment=TextAlignmentOptions.Center;}
        var buttons=Buttons(root);var back=buttons.Last();At((RectTransform)back.transform,.025f,.94f,.17f,.045f);Skin(back.image,"BackTab");foreach(var t in back.GetComponentsInChildren<TMP_Text>(true)){Type(t,34);t.alignment=TextAlignmentOptions.Center;}
        for(int i=0;i<2;i++){var chip=root.Find("UI54Resource"+i) as RectTransform;if(chip==null)continue;At(chip,.57f+i*.215f,.945f,.20f,.036f);Skin(chip.GetComponent<Image>(),"StatPill");var icon=chip.Find("Icon").GetComponent<Image>();Skin(icon,i==0?"Coins":"Diamond",false);Type(chip.Find("Amount").GetComponent<TMP_Text>(),34);}
        if(command){var link=buttons.First();At((RectTransform)link.transform,.70f,.795f,.275f,.043f);Skin(link.image,"BackTab");foreach(var t in link.GetComponentsInChildren<TMP_Text>(true)){Type(t,30);t.alignment=TextAlignmentOptions.Center;}}
        var scroll=root.GetComponentInChildren<ScrollRect>(true);At((RectTransform)scroll.transform,.025f,units?.19f:.12f,.95f,units?.62f:.58f);var list=scroll.content.GetComponent<UiSceneListLayout>();list.spacing=new Vector2(0,20);list.padding=new Vector2(6,6);var adaptive=Add<Ui55ResearchLayout>(scroll.content.gameObject);adaptive.list=list;adaptive.minimum=units?275:265;adaptive.maximum=350;
        var details=Details(root);
        foreach(Transform child in scroll.content)Row((RectTransform)child,units?Ui55ResearchRow.RowKind.Unit:command?Ui55ResearchRow.RowKind.Command:Ui55ResearchRow.RowKind.Enhancement,details);
        if(units)Relic(root,buttons.First());else Navigation(root);
        details.transform.SetAsLastSibling();adaptive.Arrange();
    }
    static TMP_Text Caption(Button b,string n,string value,float y,float h,int size){var t=Text(b.transform,n,value,.07f,y,.86f,h,size);t.alignment=TextAlignmentOptions.Center;return t;}
    static void Row(RectTransform row,Ui55ResearchRow.RowKind kind,Ui55Details details)
    {
        Skin(row.GetComponent<Image>(),"RoundCard");var old=row.GetComponent<Ui54ResearchRow>();if(old!=null)old.enabled=false;foreach(Transform child in row)if(child.name.StartsWith("UI54")||child.name=="Portrait"||child.name=="CardArt")Hide(child);var source=Texts(row).FirstOrDefault();if(source!=null)source.enabled=false;
        var actions=Buttons(row);var p=Add<Ui55ResearchRow>(row.gameObject);p.kind=kind;p.itemId=row.name;p.detailsPanel=details;p.primary=actions[0];p.secondary=actions.Length>1?actions[1]:null;
        foreach(var b in actions){foreach(var t in b.GetComponentsInChildren<TMP_Text>(true))t.enabled=false;Skin(b.image,"ButtonGold");}
        p.portrait=Pic(row,"Research55Portrait",row.name,.024f,.10f,.27f,.80f);p.portrait.preserveAspect=false;p.portrait.raycastTarget=true;p.detailsButton=p.portrait.gameObject.AddComponent<Button>();p.detailsButton.targetGraphic=p.portrait;var colors=p.detailsButton.colors;colors.highlightedColor=Color.white;colors.pressedColor=new Color(.85f,.85f,.85f);p.detailsButton.colors=colors;
        p.itemName=Text(row,"Research55Name","",.32f,.73f,.325f,.20f,54);p.level=Text(row,"Research55Level","",.65f,.75f,.10f,.15f,30);p.level.alignment=TextAlignmentOptions.Center;Pic(row,"Research55LevelPill","LevelBadge",.645f,.75f,.105f,.15f,true).transform.SetSiblingIndex(p.level.transform.GetSiblingIndex());
        p.description=Text(row,"Research55Description","",.32f,.44f,.405f,.25f,28,true);p.description.enableWordWrapping=true;p.effect=Text(row,"Research55Effect","",.32f,.29f,.405f,.14f,25,true);p.health=Text(row,"Research55Health","",.375f,.32f,.125f,.17f,34);p.attack=Text(row,"Research55Attack","",.585f,.32f,.125f,.17f,34);
        p.status=Text(row,"Research55Status","",.75f,.055f,.225f,.12f,27,true);p.status.color=new Color(.85f,.05f,.08f);p.status.alignment=TextAlignmentOptions.Center;p.cap=Text(row,"Research55Cap","",.77f,.78f,.20f,.14f,25);p.cap.alignment=TextAlignmentOptions.Center;
        p.fragmentGroup=Rect(row,"Research55Fragments",.30f,.08f,.425f,.18f);Pic(p.fragmentGroup,"Track","ShardTrack",.14f,.11f,.86f,.76f,true);p.fill=Pic(p.fragmentGroup,"Fill","ShardGreen",.15f,.20f,.83f,.55f);p.fill.preserveAspect=false;p.fragmentIcon=Pic(p.fragmentGroup,"Puzzle","ShardRed",0,0,.17f,1);p.fragments=Text(p.fragmentGroup,"Count","",.18f,.03f,.78f,.90f,30);p.fragments.alignment=TextAlignmentOptions.Center;
        if(kind==Ui55ResearchRow.RowKind.Unit)
        {
            p.description.gameObject.SetActive(false);p.effect.gameObject.SetActive(false);p.cap.gameObject.SetActive(false);p.stars=new Image[5];for(int i=0;i<5;i++)p.stars[i]=Pic(row,"Research55Star"+i,"Star",.32f+i*.075f,.55f,.065f,.16f);
            foreach(var q in new[]{new Vector2(.32f,.375f),new Vector2(.53f,.585f)}){var pill=Pic(row,"Research55StatPill","StatPill",q.x,.32f,.18f,.17f,true);pill.transform.SetSiblingIndex(p.health.transform.GetSiblingIndex());Pic(row,"Research55StatIcon",q.x<.4f?"Heart":"Bullet",q.x,.32f,.055f,.17f);}
            At((RectTransform)p.primary.transform,.755f,.53f,.22f,.40f);At((RectTransform)p.secondary.transform,.755f,.075f,.22f,.40f);
            p.primaryTitle=Caption(p.primary,"Action","升级",.53f,.39f,44);p.primaryCoins=Text(p.primary.transform,"Coins","",.29f,.12f,.66f,.32f,35);p.primaryCoinIcon=Pic(p.primary.transform,"Coin","Coins",.07f,.12f,.23f,.32f);p.primaryPieces=Caption(p.primary,"HiddenPieces","",0,.01f,20);p.primaryPieceIcon=Pic(p.primary.transform,"HiddenPuzzle","Puzzle",0,0,.01f,.01f);p.primaryPieces.gameObject.SetActive(false);
            p.secondaryTitle=Caption(p.secondary,"Action","升星",.61f,.34f,40);p.secondaryPieces=Text(p.secondary.transform,"Pieces","",.29f,.33f,.65f,.26f,29);p.secondaryPieceIcon=Pic(p.secondary.transform,"Puzzle","ShardRed",.07f,.33f,.23f,.27f);p.secondaryCoins=Text(p.secondary.transform,"Coins","",.29f,.07f,.65f,.24f,27);p.secondaryCoinIcon=Pic(p.secondary.transform,"Coin","Coins",.07f,.07f,.23f,.25f);
        }
        else
        {
            p.health.gameObject.SetActive(false);p.attack.gameObject.SetActive(false);At((RectTransform)p.primary.transform,.755f,.205f,.22f,.35f);
            var price=Pic(row,"Research55CostPill","StatPill",.755f,.595f,.22f,.15f,true);p.primaryCoinIcon=Pic(price.transform,"Coin","Coins",.04f,.02f,.25f,.96f);p.primaryCoins=Text(price.transform,"Price","",.30f,.02f,.67f,.96f,33);p.primaryTitle=Caption(p.primary,"Action","升级",.40f,.55f,44);p.primaryPieces=Text(p.primary.transform,"Pieces","",.36f,.04f,.60f,.32f,27);p.primaryPieceIcon=Pic(p.primary.transform,"Puzzle","Puzzle",.12f,.04f,.25f,.33f);
        }
        p.Refresh();
    }
    static Ui55Details Details(RectTransform root)
    {
        var overlay=Rect(root,"Research55Details",0,0,1,1);var dim=overlay.gameObject.AddComponent<Image>();dim.color=new Color(0,0,0,.75f);var card=Pic(overlay,"Panel","RoundCard",.06f,.20f,.88f,.60f,true);card.raycastTarget=true;var d=overlay.gameObject.AddComponent<Ui55Details>();d.portrait=Pic(card.transform,"Portrait","U01",.35f,.59f,.30f,.32f);d.title=Text(card.transform,"Title","详情",.05f,.48f,.90f,.10f,50);d.title.alignment=TextAlignmentOptions.Center;d.body=Text(card.transform,"Body","",.08f,.18f,.84f,.28f,32,true);d.body.enableWordWrapping=true;var close=Pic(card.transform,"Close","ButtonGold",.30f,.035f,.40f,.11f,true);close.raycastTarget=true;d.close=close.gameObject.AddComponent<Button>();d.close.targetGraphic=close;Caption(d.close,"Label","关闭",.05f,.9f,36);overlay.gameObject.SetActive(false);return d;
    }
    static void Relic(RectTransform root,Button button)
    {
        var panel=Pic(root,"Research55Relic","RelicPanel",.025f,.025f,.95f,.14f,true);var source=button.GetComponentInChildren<TMP_Text>(true);source.enabled=false;Hide(button.transform.Find("UI54Core"));button.transform.SetParent(panel.transform,false);At((RectTransform)button.transform,.75f,.24f,.22f,.49f);Skin(button.image,"ButtonGreen");Pic(panel.transform,"Core","RelicCore",.025f,.08f,.23f,.84f);var p=panel.gameObject.AddComponent<Ui55Relic>();p.source=source;p.action=button;p.title=Text(panel.transform,"Title","轻量化核心",.28f,.52f,.46f,.31f,48);p.description=Text(panel.transform,"Effect","",.28f,.15f,.45f,.30f,29);p.caption=Caption(button,"Action","装备",.08f,.84f,38);p.Refresh();
    }
    static void Navigation(RectTransform root)
    {
        var host=Rect(root,"Research55Navigation",0,0,1,.105f);var nav=host.gameObject.AddComponent<Ui55Navigation>();nav.panel=root.GetComponent<UiPanel>();nav.tabs=new Button[4];nav.targets=new Button[4];string[] labels={"任务","出征","研发","补给"};string[] icons={"Tasks","Expedition","Research","SupplyChest"};var safe=root.GetComponentInParent<UiSceneCanvas>().transform.Find("SafeArea");
        for(int i=0;i<4;i++){var im=Pic(host,"Tab"+i,i==2?"ButtonGold":"NavIdle",i*.25f,0,.25f,1,true);im.raycastTarget=true;var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;nav.tabs[i]=b;var target=safe!=null?safe.Find("Navigation-"+labels[i]):null;if(target==null)target=root.root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="Navigation-"+labels[i]);nav.targets[i]=target!=null?target.GetComponent<Button>():null;var icon=Pic(im.transform,"Icon","",.30f,.38f,.40f,.55f);icon.sprite=LegionUiAssets.Load(icons[i]);Text(im.transform,"Label",labels[i],.10f,.03f,.80f,.32f,36).alignment=TextAlignmentOptions.Center;}
    }
}
