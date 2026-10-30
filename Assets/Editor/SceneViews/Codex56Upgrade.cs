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

public static class Codex56Upgrade
{
    const string Root="Assets/Resources/Art/Codex56/";
    static TMP_FontAsset font;static Material white,ink;
    static T Add<T>(GameObject go)where T:Component=>go.GetComponent<T>()??go.AddComponent<T>();
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.pivot=Vector2.one*.5f;r.offsetMin=r.offsetMax=Vector2.zero;}
    static RectTransform Rect(Transform p,string n,float x,float y,float w,float h){var go=new GameObject(n,typeof(RectTransform));go.transform.SetParent(p,false);var r=(RectTransform)go.transform;At(r,x,y,w,h);return r;}
    static void Skin(Image i,Sprite sprite,bool sliced=true){var skin=Add<Ui55Skin>(i.gameObject);skin.normal=skin.disabled=sprite;skin.sliced=sliced;skin.Apply(i,"Panel");i.material=null;}
    static Image Pic(Transform p,string n,Sprite sprite,float x,float y,float w,float h,bool sliced=false){var r=Rect(p,n,x,y,w,h);var i=r.gameObject.AddComponent<Image>();Skin(i,sprite,sliced);i.raycastTarget=false;i.preserveAspect=!sliced;return i;}
    static TMP_Text Text(Transform p,string n,string value,float x,float y,float w,float h,int size,bool dark=false){var r=Rect(p,n,x,y,w,h);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.text=value;Type(t,size,dark);return t;}
    static void Type(TMP_Text t,int size,bool dark=false){t.font=font;t.fontSharedMaterial=dark?ink:white;t.fontStyle=FontStyles.Normal;t.fontWeight=FontWeight.Regular;t.color=dark?new Color(.07f,.065f,.12f):Color.white;t.enableAutoSizing=true;t.fontSize=t.fontSizeMax=size;t.fontSizeMin=Mathf.Max(23,size*.65f);t.enableWordWrapping=false;t.overflowMode=TextOverflowModes.Ellipsis;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.extraPadding=true;var s=Add<Ui54TextStyle>(t.gameObject);s.darkInk=dark;s.forceWhite=!dark;}
    static void Hide(Transform t){if(t==null)return;var node=t.GetComponent<UiSceneNode>();if(node!=null)node.visibleWhenBound=false;t.gameObject.SetActive(false);}
    static TMP_Text[] Texts(Transform t)=>t.Cast<Transform>().Select(c=>c.GetComponent<TMP_Text>()).Where(c=>c!=null).ToArray();
    static Button[] Buttons(Transform t)=>t.Cast<Transform>().Select(c=>c.GetComponent<Button>()).Where(c=>c!=null).ToArray();
    static Material Mat(string n,float dilate,float edge){var path=Root+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null){m=new Material(font.material);AssetDatabase.CreateAsset(m,path);}m.CopyPropertiesFromMaterial(font.material);m.SetFloat(ShaderUtilities.ID_FaceDilate,dilate);m.SetFloat(ShaderUtilities.ID_OutlineWidth,edge);m.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);if(edge>0)m.EnableKeyword("OUTLINE_ON");else m.DisableKeyword("OUTLINE_ON");EditorUtility.SetDirty(m);return m;}
    static void Import(string sheet,int cols,string names,bool opaque=false)
    {
        string path=Root+sheet+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);var texture=new Texture2D(2,2);texture.LoadImage(File.ReadAllBytes(path));var px=texture.GetPixels32();int w=texture.width,h=texture.height;var list=names.Split(' ');int rows=(list.Length+cols-1)/cols;
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=100;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.maxTextureSize=2048;imp.wrapMode=TextureWrapMode.Clamp;var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var rects=new List<SpriteRect>();var bounds=new Dictionary<int,Rect>();var areas=new Dictionary<int,int>();
        if(sheet=="frames"||sheet=="bosses")
        {
            var seen=new bool[px.Length];var q=new Queue<int>();for(int n=0;n<px.Length;n++)if(!seen[n]&&px[n].a>170){seen[n]=true;q.Enqueue(n);int l=w,r=0,b=h,t=0,count=0;while(q.Count>0){int k=q.Dequeue(),x=k%w,y=k/w;count++;l=Math.Min(l,x);r=Math.Max(r,x);b=Math.Min(b,y);t=Math.Max(t,y);foreach(int next in new[]{k-1,k+1,k-w,k+w})if(next>=0&&next<px.Length&&!seen[next]&&px[next].a>170&&Math.Abs(next%w-x)+Math.Abs(next/w-y)==1){seen[next]=true;q.Enqueue(next);}}if(count<300)continue;int cell=Mathf.Clamp((h-1-(b+t)/2)*rows/h,0,rows-1)*cols+Mathf.Clamp((l+r)/2*cols/w,0,cols-1);if(!areas.ContainsKey(cell)||count>areas[cell]){areas[cell]=count;bounds[cell]=new Rect(Math.Max(0,l-2),Math.Max(0,b-2),Math.Min(w-1,r+2)-Math.Max(0,l-2)+1,Math.Min(h-1,t+2)-Math.Max(0,b-2)+1);}}
        }
        for(int i=0;i<list.Length;i++)
        {
            int x0=i%cols*w/cols,x1=(i%cols+1)*w/cols,y0=(rows-1-i/cols)*h/rows,y1=(rows-i/cols)*h/rows;Rect rect;
            if(bounds.TryGetValue(i,out rect)){}else if(opaque)rect=new Rect(0,0,w,h);else{int l=x1,r=x0,b=y1,t=y0;for(int y=y0;y<y1;y++)for(int x=x0;x<x1;x++)if(px[y*w+x].a>65){l=Math.Min(l,x);r=Math.Max(r,x);b=Math.Min(b,y);t=Math.Max(t,y);}if(r<l)throw new Exception("Empty Codex sprite "+list[i]);rect=new Rect(l,b,r-l+1,t-b+1);}
            var prior=old.FirstOrDefault(s=>s.name==list[i]);bool sliced=sheet=="frames"&&i!=6&&i!=7;float border=Mathf.Min(rect.width,rect.height)*.18f;rects.Add(new SpriteRect{name=list[i],spriteID=prior!=null?prior.spriteID:GUID.Generate(),rect=rect,alignment=SpriteAlignment.Center,pivot=Vector2.one*.5f,border=sliced?Vector4.one*border:Vector4.zero});
        }
        provider.SetSpriteRects(rects.ToArray());provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();imp.SaveAndReimport();UnityEngine.Object.DestroyImmediate(texture);
    }
    static void Font()
    {
        string path=Root+"Codex56Black SDF.asset";font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if(font==null){AssetDatabase.ImportAsset(Root+"Codex56Black.ttf",ImportAssetOptions.ForceUpdate);var source=AssetDatabase.LoadAssetAtPath<UnityEngine.Font>(Root+"Codex56Black.ttf");font=TMP_FontAsset.CreateFontAsset(source,64,12,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,4096,4096,AtlasPopulationMode.Dynamic,false);font.name="Codex56 Black SDF";font.TryAddCharacters(File.ReadAllText("ArtProduction/Codex56/characters.txt"),out string missing);var face=font.faceInfo;face.ascentLine=face.pointSize*.99f;face.descentLine=-face.pointSize*.17f;face.lineHeight=face.pointSize*1.16f;font.faceInfo=face;font.atlasPopulationMode=AtlasPopulationMode.Static;font.material.shader=Shader.Find("TextMeshPro/Distance Field");font.fallbackFontAssetTable=new List<TMP_FontAsset>{AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset")};AssetDatabase.CreateAsset(font,path);AssetDatabase.AddObjectToAsset(font.material,font);foreach(var atlas in font.atlasTextures){atlas.name="Codex56 Black Atlas";AssetDatabase.AddObjectToAsset(atlas,font);}EditorUtility.SetDirty(font);}
        white=Mat("TextWhite",.07f,.25f);ink=Mat("TextInk",.02f,0);
    }
    public static void ImportEnemyPortraits()
    {
        foreach(var path in Directory.GetFiles(Root+"Enemies","*.png"))Import("Enemies/"+Path.GetFileNameWithoutExtension(path),1,Path.GetFileNameWithoutExtension(path));
    }
    public static void Polish()
    {
        Import("bosses",2,"B01 B02");Import("accessories",2,"Footprints BehaviorDiagram");var bank=UnityEngine.Object.FindObjectOfType<UiSceneCanvas>();var root=bank.dialogs.First(v=>v.id=="LegionCodex").root;var page=root.GetComponent<Ui56Codex>();var speed=root.Find("Codex56Stats/Codex56Stat3/Icon").GetComponent<Image>();Skin(speed,Resources.LoadAll<Sprite>("Art/Codex56/accessories").First(s=>s.name=="Footprints"),false);
        if(root.Find("Codex56Behavior/Codex56Diagram")==null){var diagram=Pic(root.Find("Codex56Behavior"),"Codex56Diagram",Resources.LoadAll<Sprite>("Art/Codex56/accessories").First(s=>s.name=="BehaviorDiagram"),.60f,.08f,.34f,.57f);page.behaviorDiagram=diagram.gameObject;}
        At((RectTransform)page.bossTag.transform,.72f,.81f,.17f,.03f);EditorSceneManager.MarkSceneDirty(root.gameObject.scene);EditorSceneManager.SaveScene(root.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void Finish()
    {
        Import("warlord",1,"B02");var bank=UnityEngine.Object.FindObjectOfType<UiSceneCanvas>();var page=bank.dialogs.First(v=>v.id=="LegionCodex").root.GetComponent<Ui56Codex>();At((RectTransform)page.bossTag.transform,.76f,.85f,.17f,.025f);EditorSceneManager.MarkSceneDirty(page.gameObject.scene);EditorSceneManager.SaveScene(page.gameObject.scene);AssetDatabase.SaveAssets();
    }
    public static void Apply()
    {
        Import("background",1,"Background",true);Import("frames",3,"EnemyCard UnknownCard BossCard InfoPanel AttributeCell SectionTab ArrowLeft ArrowRight BossBadge");Import("bosses",2,"B01 B02");Font();
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/LegionBase.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
        foreach(var view in bank.dialogs.Where(v=>v.id=="LegionCodex"||v.id=="LegionCodexList")){if(view.root.GetComponent<Ui56Codex>()!=null)throw new Exception("Already authored");Style(view.root,view.id=="LegionCodexList",bank);}
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
    static void Wallet(RectTransform root)
    {
        var data=Add<Ui54DialogData>(root.gameObject);for(int i=0;i<2;i++){var chip=root.Find("UI54Resource"+i) as RectTransform;if(chip==null){chip=Rect(root,"UI54Resource"+i,0,0,1,1);chip.gameObject.AddComponent<Image>();Pic(chip,"Icon",Ui55Skin.Art(i==0?"Coins":"Diamond"),.02f,.02f,.24f,.96f);Text(chip,"Amount","",.27f,0,.70f,1,39);}
            At(chip,.57f+i*.215f,.945f,.20f,.038f);Skin(chip.GetComponent<Image>(),Ui55Skin.Art("StatPill"));var icon=chip.Find("Icon").GetComponent<Image>();Skin(icon,Ui55Skin.Art(i==0?"Coins":"Diamond"),false);var amount=chip.Find("Amount").GetComponent<TMP_Text>();Type(amount,39);if(i==0)data.coins=amount;else data.diamonds=amount;}
    }
    static void ButtonSkin(Button button,Sprite sprite){Skin(button.image,sprite);foreach(var text in button.GetComponentsInChildren<TMP_Text>(true))text.enabled=false;var colors=button.colors;colors.normalColor=colors.disabledColor=colors.highlightedColor=Color.white;button.colors=colors;}
    static TMP_Text ButtonCaption(Button b,string text,int size){var t=Text(b.transform,"Codex56Caption",text,.03f,.05f,.94f,.90f,size);return t;}
    static void Style(RectTransform root,bool overview,UiSceneCanvas bank)
    {
        Skin(root.GetComponent<Image>(),Ui56Codex.Art("Background"),false);Hide(root.Find("ModalRule"));var p=Add<Ui56Codex>(root.gameObject);p.overview=overview;var sources=Texts(root);var buttons=Buttons(root);p.back=buttons.Last();At((RectTransform)p.back.transform,overview?.025f:.24f,overview?.94f:.119f,overview?.18f:.52f,overview?.045f:.065f);ButtonSkin(p.back,Ui55Skin.Art(overview?"BackTab":"ButtonGold"));ButtonCaption(p.back,overview?"◀ 返回":"返回图鉴",overview?36:54);Wallet(root);
        if(overview)
        {
            At(sources[0].rectTransform,.10f,.855f,.80f,.075f);Type(sources[0],100);Hide(sources[1].transform);p.found=Text(root,"Codex56Found","已发现 0 / 8",.20f,.809f,.60f,.04f,49);Text(root,"Codex56Hint","首次击破解锁图鉴",.15f,.775f,.70f,.028f,32);
            var panel=Pic(root,"Codex56Grid",Ui56Codex.Art("InfoPanel"),.025f,.115f,.95f,.65f,true);p.entries=new Ui56Codex.Entry[buttons.Length-1];
            for(int i=0;i<p.entries.Length;i++)
            {
                var b=buttons[i];b.transform.SetParent(panel.transform,false);At((RectTransform)b.transform,.035f+i%2*.485f,.757f-i/2*.23f,.45f,.218f);ButtonSkin(b,Ui56Codex.Art("EnemyCard"));
                var e=new Ui56Codex.Entry{button=b};e.art=Pic(b.transform,"Codex56Enemy",null,.08f,.23f,.84f,.72f);e.title=Text(b.transform,"Codex56Name","未发现",.04f,.01f,.92f,.22f,46);e.question=Text(b.transform,"Codex56Question","?",.20f,.31f,.60f,.51f,126);var boss=Pic(b.transform,"Codex56Boss",Ui56Codex.Art("BossBadge"),.67f,.80f,.35f,.20f,true);Text(boss.transform,"Label","首领",.05f,.03f,.9f,.94f,32);e.boss=boss.gameObject;p.entries[i]=e;
            }
            Text(panel.transform,"Codex56Tip","点击怪物查看详情",.15f,.006f,.70f,.055f,30,true);
        }
        else
        {
            p.enemyName=sources[0];At(p.enemyName.rectTransform,.15f,.80f,.70f,.067f);Type(p.enemyName,77);Hide(sources[1].transform);p.number=sources[2];At(p.number.rectTransform,.69f,.795f,.25f,.036f);Type(p.number,30);
            Text(root,"Codex56Title","怪物详情",.10f,.875f,.80f,.073f,96);p.portrait=root.Find("EnemyPortrait").GetComponent<Image>();At((RectTransform)p.portrait.transform,.20f,.585f,.60f,.18f);p.portrait.preserveAspect=true;
            var tag1=Pic(root,"Codex56ArmorTag",Ui55Skin.Art("LevelBadge"),.32f,.764f,.17f,.031f,true);p.armorTag=Text(tag1.transform,"Label","轻甲",.04f,.03f,.92f,.94f,34);var tag2=Pic(root,"Codex56BiologyTag",Ui55Skin.Art("ButtonGreen"),.51f,.764f,.17f,.031f,true);p.biologyTag=Text(tag2.transform,"Label","生物",.04f,.03f,.92f,.94f,34);
            p.unknown=Text(root,"Codex56Unknown","?",.31f,.595f,.38f,.16f,180).gameObject;p.bossTag=Text(root,"Codex56BossTitle","首领",.38f,.73f,.24f,.032f,32).gameObject;
            for(int i=0;i<2;i++){At((RectTransform)buttons[i].transform,i==0?.03f:.89f,.64f,.08f,.068f);ButtonSkin(buttons[i],Ui56Codex.Art(i==0?"ArrowLeft":"ArrowRight"));buttons[i].GetComponent<Ui55Skin>().sliced=false;buttons[i].image.type=Image.Type.Simple;buttons[i].image.preserveAspect=true;}
            var stats=Pic(root,"Codex56Stats",Ui56Codex.Art("InfoPanel"),.035f,.345f,.93f,.225f,true);p.stats=stats.gameObject;Section(stats.transform,"基础属性");var values=new TMP_Text[4];string[] labels={"生命","甲值","攻击","移速"};Sprite[] icons={Ui55Skin.Art("Heart"),LegionUiAssets.Load("Defense"),Ui55Skin.Art("Bullet"),LegionUiAssets.Load("Stamina")};
            for(int i=0;i<4;i++){var cell=Pic(stats.transform,"Codex56Stat"+i,Ui56Codex.Art("AttributeCell"),.04f+i%2*.48f,.40f-i/2*.34f,.44f,.31f,true);Pic(cell.transform,"Icon",icons[i],.06f,.12f,.27f,.76f);Text(cell.transform,"Label",labels[i],.40f,.51f,.53f,.40f,34,true);values[i]=Text(cell.transform,"Value","—",.40f,.08f,.53f,.47f,46,true);values[i].alignment=TextAlignmentOptions.Left;}
            p.health=values[0];p.armor=values[1];p.attack=values[2];p.speed=values[3];
            var behavior=Pic(root,"Codex56Behavior",Ui56Codex.Art("InfoPanel"),.035f,.195f,.93f,.14f,true);Section(behavior.transform,"行为特点");p.behavior=Text(behavior.transform,"Codex56Description","",.07f,.10f,.86f,.57f,42,true);p.behavior.enableWordWrapping=true;p.behavior.alignment=TextAlignmentOptions.MidlineLeft;
            var top=Pic(root,"Codex56TopBack",Ui55Skin.Art("BackTab"),.025f,.945f,.18f,.043f,true);top.raycastTarget=true;p.topBack=top.gameObject.AddComponent<Button>();p.topBack.targetGraphic=top;ButtonCaption(p.topBack,"返回",36);
        }
        Navigation(root,p,bank);p.Refresh();
    }
    static void Section(Transform parent,string name){var tag=Pic(parent,"Codex56Section",Ui56Codex.Art("SectionTab"),.04f,.74f,.40f,.23f,true);Text(tag.transform,"Label",name,.04f,.02f,.90f,.95f,43);}
    static void Navigation(RectTransform root,Ui56Codex page,UiSceneCanvas bank)
    {
        var nav=Rect(root,"Codex56Navigation",0,0,1,.105f);string[] names={"任务","出征","研发","补给"};string[] icons={"Tasks","Expedition","Research","SupplyChest"};page.tabs=new Button[4];page.targets=new Button[4];
        for(int i=0;i<4;i++){var image=Pic(nav,"Tab"+i,Ui55Skin.Art(i==2?"ButtonGold":"NavIdle"),i*.25f,0,.25f,1,true);image.raycastTarget=true;var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;page.tabs[i]=button;page.targets[i]=bank.GetComponentsInChildren<Button>(true).First(b=>b.name=="Navigation-"+names[i]);Pic(image.transform,"Icon",LegionUiAssets.Load(icons[i]),.27f,.36f,.46f,.59f);Text(image.transform,"Label",names[i],.05f,.02f,.90f,.32f,40);}
    }
}
