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
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Ui54Upgrade
{
    const string Root="Assets/Resources/Art/Ui54/";
    static Material white,ink;
    static TMP_FontAsset font;
    static readonly string[] frameNames={"CreamPanel","LavenderPanel","DarkHud","GoldButton","GreenButton","GrayButton","BlueCard","PurpleCard","GoldCard"};
    static readonly string[] iconNames={"Chest","Coins","Diamond","GuardFragment","RifleFragment","MedicFragment","Syringe","Fist","Blast","Flag","Heart","Shield","Population","Core","Clock","Video"};
    static readonly string[] bannerNames={"ResearchBanner","VictoryBanner","ChallengeBanner","PauseBanner"};
    public static void ImportArt()
    {
        Import("frames",3,frameNames,true);Import("icons",4,iconNames,false);Import("banners",2,bannerNames,false);Ui54Skin.sprites.Clear();
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");
        white=Material("TextWhite",.14f,.24f);ink=Material("TextInk",.08f,0);
    }
    static Material Material(string name,float face,float outline)
    {
        string path=Root+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null){m=new Material(font.material);AssetDatabase.CreateAsset(m,path);}m.SetFloat(ShaderUtilities.ID_FaceDilate,face);m.SetFloat(ShaderUtilities.ID_OutlineWidth,outline);m.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);if(outline>0)m.EnableKeyword("OUTLINE_ON");else m.DisableKeyword("OUTLINE_ON");EditorUtility.SetDirty(m);return m;
    }
    static void Import(string sheet,int columns,string[] names,bool sliced)
    {
        string path=Root+sheet+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);texture.LoadImage(File.ReadAllBytes(path));var pixels=texture.GetPixels32();int w=texture.width,h=texture.height,rows=names.Length/columns;
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=100;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=2048;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Bilinear;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var rects=new List<SpriteRect>();
        for(int i=0;i<names.Length;i++)
        {
            int x0=i%columns*w/columns,x1=(i%columns+1)*w/columns,y0=(rows-1-i/columns)*h/rows,y1=(rows-i/columns)*h/rows;
            int left=x1,right=x0,bottom=y1,top=y0;
            int guard=sheet=="icons"?Mathf.RoundToInt(w/(float)columns*.035f):0;
            for(int y=y0+guard;y<y1-guard;y++)for(int x=x0+guard;x<x1-guard;x++)if(pixels[y*w+x].a>40){left=Math.Min(left,x);right=Math.Max(right,x);bottom=Math.Min(bottom,y);top=Math.Max(top,y);}
            if(right<left)throw new InvalidOperationException("Empty sprite "+names[i]);
            left=Math.Max(x0,left-2);right=Math.Min(x1-1,right+2);bottom=Math.Max(y0,bottom-2);top=Math.Min(y1-1,top+2);
            var prior=old.FirstOrDefault(r=>r.name==names[i]);rects.Add(new SpriteRect{name=names[i],spriteID=prior!=null?prior.spriteID:GUID.Generate(),rect=new Rect(left,bottom,right-left+1,top-bottom+1),pivot=new Vector2(.5f,.5f),alignment=SpriteAlignment.Center,border=sliced?Vector4.one*38:Vector4.zero});
        }
        provider.SetSpriteRects(rects.ToArray());provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();importer.SaveAndReimport();UnityEngine.Object.DestroyImmediate(texture);
    }
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first.");
        ImportArt();var setup=EditorSceneManager.GetSceneManagerSetup();
        try
        {
            foreach(var path in new[]{"Assets/Scenes/LegionBase.unity","Assets/Scenes/GamePlay.unity"})
            {
                var scene=SceneManager.GetSceneByPath(path);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
                if(bank.dialogs.Any(v=>v.root.GetComponent<Ui54DialogData>()!=null))throw new InvalidOperationException("UI54 already applied; edit scene entities instead of repeating migration.");
                foreach(var view in bank.dialogs)StyleDialog(view);
                if(path.EndsWith("GamePlay.unity"))StyleHud(bank);
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Directory.CreateDirectory("Development/Ui54");File.WriteAllText("Development/Ui54/applied.txt","Applied to modal templates and battle HUD only. Four home pages preserved.");
        }
        finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
    static T Add<T>(GameObject go)where T:Component=>go.GetComponent<T>()??go.AddComponent<T>();
    static RectTransform Rect(Transform p,string name,float x,float y,float w,float h)
    {var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(p,false);var r=(RectTransform)go.transform;At(r,x,y,w,h);return r;}
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.pivot=new Vector2(.5f,.5f);r.offsetMin=r.offsetMax=Vector2.zero;}
    static Image Picture(Transform p,string name,string art,float x,float y,float w,float h)
    {var r=Rect(p,name,x,y,w,h);var image=r.gameObject.AddComponent<Image>();image.sprite=Ui54Skin.Art(art);image.preserveAspect=true;image.raycastTarget=false;return image;}
    static TMP_Text Label(Transform p,string name,string text,float x,float y,float w,float h,int size,bool dark=true)
    {var r=Rect(p,name,x,y,w,h);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.text=text;Type(t,size,dark);return t;}
    static void Type(TMP_Text t,int size,bool dark=false)
    {t.font=font;t.fontSharedMaterial=dark?ink:white;t.fontStyle=FontStyles.Bold;t.fontWeight=FontWeight.Regular;t.enableAutoSizing=true;t.fontSizeMax=size;t.fontSizeMin=Mathf.Max(20,size*.55f);t.fontSize=size;t.color=dark?new Color(.10f,.12f,.17f):Color.white;t.raycastTarget=false;t.extraPadding=true;t.overflowMode=TextOverflowModes.Ellipsis;Add<Ui54TextStyle>(t.gameObject).darkInk=dark;}
    static void Skin(Image image,string art,bool button=false,bool rarity=false)
    {if(image==null)return;var skin=Add<Ui54Skin>(image.gameObject);skin.normal=art;skin.button=button;skin.rarityCard=rarity;skin.Apply(image,button&&image.GetComponent<Button>()?.interactable==false?"ButtonDisabled":art);image.material=null;}
    static void Hide(Transform t){if(t==null)return;var n=t.GetComponent<UiSceneNode>();if(n!=null)n.visibleWhenBound=false;t.gameObject.SetActive(false);}
    static TMP_Text[] DirectTexts(Transform parent)=>parent.Cast<Transform>().Select(t=>t.GetComponent<TMP_Text>()).Where(t=>t!=null).ToArray();
    static Button[] DirectButtons(Transform parent)=>parent.Cast<Transform>().Select(t=>t.GetComponent<Button>()).Where(t=>t!=null).ToArray();
    static void StyleDialog(UiSceneCanvas.View view)
    {
        var root=view.root;bool research=view.id=="LegionUnitResearch"||view.id=="LegionEnhancements"||view.id=="LegionCommandLibrary";
        bool popup=view.id=="LegionRewards"||view.id=="LegionStageConfirm"||view.id=="LegionRefill"||view.id=="LegionResult";
        bool shop=view.id=="BattleShop"||view.id=="RewardChoice";
        Hide(root.Find("ModalRule"));
        foreach(var t in root.GetComponentsInChildren<TMP_Text>(true))Type(t,t.fontSizeMax>=45?54:Mathf.Max(30,Mathf.RoundToInt(t.fontSizeMax)),research||popup);
        foreach(var b in root.GetComponentsInChildren<Button>(true))
        {string text=b.GetComponentInChildren<TMP_Text>(true)?.text??"";Skin(b.image,text.Contains("领取")||text.Contains("收下")||text.Contains("解锁")||text.Contains("广告")?"GreenButton":text=="返回"||text=="取消"?"DarkHud":"GoldButton",true);foreach(var t in b.GetComponentsInChildren<TMP_Text>(true))Type(t,34,text!="返回"&&text!="取消");}
        foreach(var image in root.GetComponentsInChildren<Image>(true))if(image.name=="CardArt"||image.name=="RewardArt"||image is LegionUiIcon)Add<Ui54Art>(image.gameObject);
        if(popup){root.GetComponent<Image>().color=new Color(0,0,0,.70f);var card=root.Find("PopupContent") as RectTransform;Skin(card.GetComponent<Image>(),"CreamPanel");Hide(card.Find("TopAccent"));
            if(view.id=="LegionRewards")Rewards(card);else if(view.id=="LegionResult")Results(card);else Confirmation(card,view.id=="LegionRefill");return;}
        Skin(root.GetComponent<Image>(),shop||view.id=="RecruitPicker"?"DarkHud":"LavenderPanel");
        if(research){Research(root,view.id);return;}
        if(shop){Shop(root,view.id=="BattleShop");return;}
        if(view.id=="RecruitPicker"){Recruit(root);return;}
        if(view.id=="LegionCodexList"){CodexList(root);return;}
        if(view.id=="LegionCodex"){Codex(root);return;}
        if(view.id=="LegionChallenge"){Challenge(root);return;}
        if(view.id=="LegionLeaderboard"){Records(root);return;}
        if(view.id=="LegionSettings"){Settings(root);return;}
        SimpleModal(root,view.id=="LegionPause");
    }
    static void Wallet(RectTransform root)
    {
        var data=Add<Ui54DialogData>(root.gameObject);
        for(int i=0;i<2;i++){var chip=Rect(root,"UI54Resource"+i,.06f+i*.46f,.855f,.42f,.047f);var im=chip.gameObject.AddComponent<Image>();Skin(im,"DarkHud");im.raycastTarget=false;Picture(chip,"Icon",i==0?"Coins":"Diamond",.015f,-.05f,.20f,1.1f);var text=Label(chip,"Amount",i==0?"48250":"3260",.25f,.03f,.70f,.94f,38,false);if(i==0)data.coins=text;else data.diamonds=text;}
    }
    static void Research(RectTransform root,string id)
    {
        var title=DirectTexts(root);if(title.Length>0){At(title[0].rectTransform,.28f,.925f,.67f,.063f);Type(title[0],62,false);}if(title.Length>1)Hide(title[1].transform);
        var buttons=DirectButtons(root);var back=buttons.Last();At((RectTransform)back.transform,.04f,.93f,.20f,.05f);foreach(var t in back.GetComponentsInChildren<TMP_Text>(true))Type(t,34,false);
        Wallet(root);var scroll=root.GetComponentInChildren<ScrollRect>(true);float y=id=="LegionUnitResearch"?.205f:.075f;At((RectTransform)scroll.transform,.055f,y,.89f,.81f-y);
        var list=scroll.content.GetComponent<UiSceneListLayout>();list.rowHeight=id=="LegionUnitResearch"?285:id=="LegionEnhancements"?282:300;list.spacing=new Vector2(0,20);list.padding=new Vector2(0,4);
        foreach(Transform child in scroll.content)
        {
            var row=(RectTransform)child;Skin(row.GetComponent<Image>(),"LavenderPanel");
            var source=DirectTexts(row).FirstOrDefault();if(source==null)continue;
            var portrait=row.Cast<Transform>().FirstOrDefault(t=>t.name=="Portrait"||t.name=="CardArt");if(portrait!=null)At((RectTransform)portrait,.025f,.13f,.24f,.74f);
            var presenter=Add<Ui54ResearchRow>(row.gameObject);presenter.source=source;
            presenter.title=Label(row,"UI54Title","",.29f,.68f,.42f,.24f,38);presenter.details=Label(row,"UI54Details","",.29f,.22f,.42f,.43f,28);presenter.fragments=Label(row,"UI54Fragments","",.29f,.055f,.42f,.18f,27);presenter.Refresh();
            var actions=DirectButtons(row);for(int i=0;i<actions.Length;i++){At((RectTransform)actions[i].transform,.735f,actions.Length==1?.12f:i==0?.53f:.08f,.24f,actions.Length==1?.76f:.39f);foreach(var t in actions[i].GetComponentsInChildren<TMP_Text>(true))Type(t,31,true);}
        }
        if(id=="LegionUnitResearch"){var relic=buttons.First();At((RectTransform)relic.transform,.055f,.07f,.89f,.10f);Picture(relic.transform,"UI54Core","Core",.02f,.08f,.10f,.84f);foreach(var t in relic.GetComponentsInChildren<TMP_Text>(true)){At(t.rectTransform,.15f,.08f,.80f,.84f);Type(t,30,true);}}
        if(id=="LegionCommandLibrary"){At((RectTransform)buttons.First().transform,.56f,.805f,.38f,.04f);foreach(var t in buttons.First().GetComponentsInChildren<TMP_Text>(true))Type(t,28,true);At((RectTransform)scroll.transform,.055f,.075f,.89f,.715f);}
    }
    static void Rewards(RectTransform card)
    {
        var title=DirectTexts(card).First();At(title.rectTransform,.08f,.81f,.84f,.11f);Type(title,58,true);title.alignment=TextAlignmentOptions.Center;
        var scroll=card.GetComponentInChildren<ScrollRect>(true);At((RectTransform)scroll.transform,.065f,.205f,.87f,.56f);var list=scroll.content.GetComponent<UiSceneListLayout>();list.columns=3;list.rowHeight=225;list.spacing=new Vector2(18,18);list.padding=new Vector2(0,4);
        list.rowHeight=260;
        foreach(Transform row in scroll.content){Skin(row.GetComponent<Image>(),"CreamPanel");var art=row.Find("RewardArt") as RectTransform;if(art!=null)At(art,.20f,.44f,.60f,.53f);foreach(var t in DirectTexts(row)){At(t.rectTransform,.04f,.025f,.92f,.40f);Type(t,34,true);t.alignment=TextAlignmentOptions.Center;}}
        var button=DirectButtons(card).Last();At((RectTransform)button.transform,.18f,.055f,.64f,.12f);Skin(button.image,"GreenButton",true);foreach(var t in button.GetComponentsInChildren<TMP_Text>())Type(t,48,true);
        Picture(card,"UI54Chest","Chest",.36f,.91f,.28f,.23f);
        var glow=Picture(card,"UI54Glow","Chest",.30f,.88f,.40f,.30f);glow.sprite=LegionUiAssets.Load("ChestGlow");if(glow.sprite==null)glow.sprite=Resources.Load<Sprite>("Art/Ui44/ChestGlow");glow.transform.SetAsFirstSibling();Add<Ui54Pulse>(glow.gameObject).image=glow;
        Add<Ui54RewardLayout>(card.gameObject).list=list;
    }
    static void Confirmation(RectTransform card,bool refill)
    {
        At(card,.06f,refill?.25f:.18f,.88f,refill?.48f:.64f);var texts=DirectTexts(card);At(texts[0].rectTransform,.08f,.80f,.84f,.12f);Type(texts[0],54,true);
        Picture(card,"UI54Banner",refill?"Population":"ChallengeBanner",.07f,.46f,.86f,.30f);At(texts[1].rectTransform,.09f,.22f,.82f,.22f);Type(texts[1],34,true);
        var actions=DirectButtons(card);for(int i=0;i<actions.Length;i++){At((RectTransform)actions[i].transform,.07f+i*.45f,.065f,.41f,.12f);foreach(var t in actions[i].GetComponentsInChildren<TMP_Text>())Type(t,39,i!=0);}
    }
    static void Results(RectTransform card)
    {
        At(card,.035f,.045f,.93f,.91f);var texts=DirectTexts(card);var slots=new[]{new Rect(.08f,.91f,.84f,.065f),new Rect(.08f,.755f,.84f,.035f),new Rect(.07f,.68f,.86f,.06f),new Rect(.08f,.54f,.84f,.13f),new Rect(.08f,.465f,.84f,.065f),new Rect(.08f,.235f,.84f,.22f),new Rect(.07f,.005f,.86f,.025f)};
        for(int i=0;i<Math.Min(texts.Length,slots.Length);i++){var r=slots[i];At(texts[i].rectTransform,r.x,r.y,r.width,r.height);Type(texts[i],i==0?60:i==5?27:30,true);}
        Picture(card,"UI54Victory","VictoryBanner",.16f,.795f,.68f,.12f);var actions=DirectButtons(card);for(int i=0;i<actions.Length;i++){At((RectTransform)actions[i].transform,i==2?.07f:.07f+i*.45f,i==2?.035f:.135f,i==2?.86f:.41f,i==2?.075f:.085f);Skin(actions[i].image,i==2?"GreenButton":"GoldButton",true);foreach(var t in actions[i].GetComponentsInChildren<TMP_Text>())Type(t,i==2?43:29,true);}
    }
    static void Shop(RectTransform root,bool buying)
    {
        if(root.Find("UI54ShopBanner")==null)Picture(root,"UI54ShopBanner","PauseBanner",.59f,.905f,.35f,.085f).color=new Color(1,1,1,.55f);
        var texts=DirectTexts(root);for(int i=0;i<texts.Length;i++)Type(texts[i],i==0?62:i==1&&buying?44:30,false);
        if(texts.Length>0)At(texts[0].rectTransform,.06f,.90f,.88f,.065f);
        if(buying){At(texts[1].rectTransform,.06f,.84f,.48f,.05f);At(texts[2].rectTransform,.54f,.84f,.40f,.05f);}
        foreach(Transform child in root)
        {
            if(!child.name.StartsWith("Offer"))continue;var row=(RectTransform)child;int n;if(!int.TryParse(child.name.Substring(5),out n))continue;
            At(row,.055f,buying?.625f-n*.215f:.585f-n*.235f,.89f,buying?.197f:.215f);Skin(row.GetComponent<Image>(),"BlueCard",false,true);
            var art=row.Find("CardArt") as RectTransform;if(art!=null)At(art,.025f,.14f,.25f,.74f);Hide(row.Find("RarityStripe"));
            var labels=DirectTexts(row);for(int i=0;i<labels.Length;i++){bool bottom=i>=3;Type(labels[i],i==0?36:i==1?27:bottom?27:28,false);if(i==0)At(labels[i].rectTransform,.30f,.70f,.51f,.23f);else if(i==1)At(labels[i].rectTransform,.80f,.72f,.17f,.20f);else if(i==2)At(labels[i].rectTransform,.30f,.22f,.66f,.45f);else At(labels[i].rectTransform,.30f,.025f,.66f,.19f);}
        }
        var buttons=DirectButtons(root).Where(b=>!b.name.StartsWith("Offer")).ToArray();if(buying&&buttons.Length>=4){At((RectTransform)buttons[0].transform,.055f,.115f,.89f,.065f);for(int i=1;i<4;i++)At((RectTransform)buttons[i].transform,.055f+(i-1)*.303f,.025f,.284f,.077f);for(int i=0;i<buttons.Length;i++)foreach(var t in buttons[i].GetComponentsInChildren<TMP_Text>())Type(t,i==0?45:29,true);}
    }
    public static void Refine()
    {
        ImportArt();var setup=EditorSceneManager.GetSceneManagerSetup();try{foreach(var path in new[]{"Assets/Scenes/LegionBase.unity","Assets/Scenes/GamePlay.unity"}){var scene=SceneManager.GetSceneByPath(path);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();foreach(var view in bank.dialogs){if(view.id=="BattleShop"||view.id=="RewardChoice")Shop(view.root,view.id=="BattleShop");if(view.id=="LegionRewards"){var card=view.root.Find("PopupContent") as RectTransform;var title=DirectTexts(card).First();title.alignment=TextAlignmentOptions.Center;var scroll=card.GetComponentInChildren<ScrollRect>(true);scroll.content.GetComponent<UiSceneListLayout>().rowHeight=260;foreach(Transform row in scroll.content){At((RectTransform)row.Find("RewardArt"),.20f,.44f,.60f,.53f);foreach(var text in DirectTexts(row)){At(text.rectTransform,.04f,.025f,.92f,.40f);Type(text,34,true);}}}}EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
    public static void Polish()
    {
        ImportArt();var setup=EditorSceneManager.GetSceneManagerSetup();try
        {
            foreach(var path in new[]{"Assets/Scenes/LegionBase.unity","Assets/Scenes/GamePlay.unity"})
            {
                var scene=SceneManager.GetSceneByPath(path);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
                foreach(var view in bank.dialogs)
                {
                    var root=view.root;
                    if(view.id=="BattleShop"||view.id=="RewardChoice")
                    {
                        var banner=root.Find("UI54ShopBanner") as RectTransform;if(banner!=null)At(banner,.65f,.915f,.29f,.065f);
                        foreach(Transform row in root)if(row.name.StartsWith("Offer"))
                        {var ts=DirectTexts(row);if(ts.Length>0){Type(ts[0],42,false);Add<Ui54TextStyle>(ts[0].gameObject).forceWhite=true;}if(ts.Length>2)Type(ts[2],31,false);for(int i=3;i<ts.Length;i++)Type(ts[i],30,false);}
                    }
                    if(view.id=="LegionStageConfirm")AdmissionPolish((RectTransform)root.Find("PopupContent"));
                    if(view.id=="LegionResult")ResultPolish((RectTransform)root.Find("PopupContent"));
                    if(view.id=="LegionUnitResearch"||view.id=="LegionEnhancements"||view.id=="LegionCommandLibrary")
                    {
                        var art=Picture(root,"UI54ResearchArt","ResearchBanner",.65f,.915f,.29f,.075f);art.transform.SetAsFirstSibling();art.color=new Color(1,1,1,.25f);
                        foreach(var row in root.GetComponentsInChildren<Ui54ResearchRow>(true)){Type(row.title,42,true);Type(row.details,30,true);Type(row.fragments,29,true);row.details.enableWordWrapping=true;row.title.enableWordWrapping=true;}
                    }
                }
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
        }
        finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
    static void AdmissionPolish(RectTransform card)
    {
        if(card.GetComponent<Ui54AdmissionSummary>()!=null)return;
        At(card,.06f,.16f,.88f,.68f);var source=DirectTexts(card);At(source[0].rectTransform,.08f,.77f,.84f,.08f);source[0].alignment=TextAlignmentOptions.Center;Type(source[0],50,true);
        var header=Label(card,"UI54AdmissionTitle","确认出征",.08f,.88f,.84f,.08f,58);header.alignment=TextAlignmentOptions.Center;
        At((RectTransform)card.Find("UI54Banner"),.07f,.49f,.86f,.25f);
        var strip=Rect(card,"UI54Cost",.08f,.335f,.84f,.10f);Skin(strip.gameObject.AddComponent<Image>(),"DarkHud");var icon=Picture(strip,"UI54Energy","Heart",.015f,.06f,.12f,.88f);icon.sprite=LegionUiAssets.Load("Stamina");
        var data=Add<Ui54AdmissionSummary>(card.gameObject);data.source=source[1];source[1].enabled=false;data.cost=Label(strip,"Cost","消耗体力 10",.16f,.10f,.40f,.80f,36,false);data.current=Label(strip,"Current","当前体力 100/100",.57f,.10f,.41f,.80f,29,false);
        Label(card,"UI54RewardLabel","胜利奖励",.08f,.275f,.84f,.05f,34,true);
        string[] arts={"Coins","GuardFragment","Chest"};for(int i=0;i<arts.Length;i++)Picture(card,"UI54PreviewReward"+i,arts[i],.18f+i*.24f,.145f,.16f,.125f);
        var buttons=DirectButtons(card);for(int i=0;i<buttons.Length;i++)At((RectTransform)buttons[i].transform,.07f+i*.45f,.035f,.41f,.10f);data.Refresh();
    }
    public static void Finish()
    {
        ImportArt();var setup=EditorSceneManager.GetSceneManagerSetup();try
        {
            foreach(var path in new[]{"Assets/Scenes/LegionBase.unity","Assets/Scenes/GamePlay.unity"})
            {
                var scene=SceneManager.GetSceneByPath(path);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
                foreach(var view in bank.dialogs)
                {
                    if(view.id=="LegionUnitResearch"||view.id=="LegionEnhancements"||view.id=="LegionCommandLibrary")
                    {
                        var layout=view.root.GetComponentInChildren<UiSceneListLayout>(true);if(view.id=="LegionCommandLibrary")layout.rowHeight=340;
                        foreach(var row in view.root.GetComponentsInChildren<Ui54ResearchRow>(true))
                        {
                            At(row.details.rectTransform,.29f,.20f,.42f,.47f);At(row.fragments.rectTransform,.29f,.035f,.42f,.14f);row.details.enableWordWrapping=true;row.title.enableWordWrapping=true;
                            if(view.id=="LegionUnitResearch")
                            {
                                At(row.details.rectTransform,.29f,.255f,.42f,.25f);
                                if(row.unitStars==null||row.unitStars.Length==0){row.unitStars=new Image[5];for(int i=0;i<5;i++){var star=Picture(row.transform,"UI54UnitStar"+i,"Chest",.29f+i*.078f,.54f,.07f,.12f);star.sprite=LegionUiAssets.Load("Star");row.unitStars[i]=star;}}
                            }
                            row.Refresh();
                        }
                    }
                    if(view.id=="LegionPause"){var banner=view.root.Find("UI54ModalCard/UI54Briefing") as RectTransform;if(banner!=null)At(banner,.08f,.695f,.84f,.14f);}
                    if(view.id=="LegionResult")
                    {
                        var result=view.root.GetComponentInChildren<Ui54ResultPresentation>(true);result.outcomeTitle=DirectTexts(result.transform).First();result.outcomeBanner=result.transform.Find("UI54Victory").GetComponent<Image>();
                        At(result.transform.Find("UI54StatHeader") as RectTransform,.08f,.34f,.84f,.024f);var sources=DirectTexts(result.transform);At(sources[4].rectTransform,.08f,.365f,.84f,.032f);
                        var table=result.transform.Find("UI54Stats") as RectTransform;At(table,.08f,.225f,.84f,.11f);
                        if(result.statsContent==null){var children=table.Cast<Transform>().ToArray();var content=Rect(table,"Content",0,1,1,0);content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,300);foreach(var child in children)child.SetParent(content,false);result.statsContent=content;var scroll=Add<ScrollRect>(table.gameObject);scroll.viewport=table;scroll.content=content;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=35;Add<RectMask2D>(table.gameObject);Add<Image>(table.gameObject).color=Color.clear;}
                    }
                }
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
        }
        finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
    static void ResultPolish(RectTransform card)
    {
        if(card.GetComponent<Ui54ResultPresentation>()!=null)return;
        var texts=DirectTexts(card);var data=Add<Ui54ResultPresentation>(card.gameObject);data.summarySource=texts[3];data.starsSource=texts[2];data.statsSource=texts[5];data.stars=new Image[3];data.rewardValues=new TMP_Text[4];data.rows=new Ui54ResultPresentation.StatRow[7];
        texts[0].alignment=TextAlignmentOptions.Center;At(texts[0].rectTransform,.08f,.915f,.84f,.06f);At(texts[1].rectTransform,.08f,.755f,.84f,.03f);texts[1].alignment=TextAlignmentOptions.Center;
        At((RectTransform)card.Find("UI54Victory"),.10f,.79f,.80f,.125f);
        string[] goals={"通关","生还","指令"};for(int i=0;i<3;i++){var star=Picture(card,"UI54Star"+i,"Chest",.14f+i*.25f,.665f,.22f,.085f);star.sprite=LegionUiAssets.Load("Star");data.stars[i]=star;var label=Label(card,"UI54Goal"+i,goals[i],.14f+i*.25f,.635f,.22f,.033f,28,true);label.alignment=TextAlignmentOptions.Center;}
        for(int i=0;i<2;i++){var chip=Rect(card,"UI54Metric"+i,.08f+i*.44f,.555f,.40f,.065f);Skin(chip.gameObject.AddComponent<Image>(),"DarkHud");Picture(chip,"Icon",i==0?"Clock":"Population",.025f,.10f,.16f,.80f);var label=Label(chip,"Value","",.22f,.08f,.75f,.84f,35,false);if(i==0)data.timeValue=label;else data.aliveValue=label;}
        Label(card,"UI54RewardsTitle","获得奖励",.08f,.515f,.84f,.032f,30,true);
        string[] arts={"Coins","Diamond","GuardFragment","Chest"};for(int i=0;i<4;i++){var well=Rect(card,"UI54ResultReward"+i,.08f+i*.215f,.40f,.195f,.11f);Skin(well.gameObject.AddComponent<Image>(),"DarkHud");Picture(well,"Art",arts[i],.15f,.37f,.70f,.59f);data.rewardValues[i]=Label(well,"Amount","",.05f,.025f,.90f,.32f,34,false);data.rewardValues[i].alignment=TextAlignmentOptions.Center;}
        At(texts[4].rectTransform,.08f,.36f,.84f,.037f);Type(texts[4],25,true);
        var table=Rect(card,"UI54Stats",.08f,.225f,.84f,.125f);var head=Rect(card,"UI54StatHeader",.08f,.35f,.84f,.03f);string[] names={"兵种","生还","伤害","治疗"};float[] x={.10f,.43f,.59f,.80f},widths={.32f,.14f,.20f,.19f};for(int j=0;j<4;j++)Label(head,"Column"+j,names[j],x[j],0,widths[j],1,26,true);
        for(int i=0;i<7;i++){var row=Rect(table,"UI54UnitStat"+i,0,0,1,.14f);var stat=new Ui54ResultPresentation.StatRow{root=row};stat.portrait=Picture(row,"Portrait","Population",0,.02f,.10f,.96f);stat.name=Label(row,"Name","",x[0],.02f,widths[0],.96f,27,true);stat.alive=Label(row,"Alive","",x[1],.02f,widths[1],.96f,27,true);stat.damage=Label(row,"Damage","",x[2],.02f,widths[2],.96f,27,true);stat.healing=Label(row,"Healing","",x[3],.02f,widths[3],.96f,27,true);data.rows[i]=stat;}
        data.Refresh();
    }
    static void Recruit(RectTransform root)
    {
        var texts=DirectTexts(root);for(int i=0;i<texts.Length;i++){Type(texts[i],i==0?57:29,false);}var buttons=DirectButtons(root);for(int i=0;i<buttons.Length;i++){At((RectTransform)buttons[i].transform,.055f+i%2*.46f,.63f-i/2*.17f,.43f,.15f);Skin(buttons[i].image,"LavenderPanel",true);foreach(var t in buttons[i].GetComponentsInChildren<TMP_Text>())Type(t,30,true);}
    }
    static RectTransform ModalCard(RectTransform root)
    {
        var children=root.Cast<Transform>().ToArray();var frame=Rect(root,"UI54ModalCard",.06f,.14f,.88f,.73f);Skin(frame.gameObject.AddComponent<Image>(),"CreamPanel");foreach(var child in children)child.SetParent(frame,false);root.GetComponent<Image>().sprite=null;root.GetComponent<Image>().color=new Color(0,0,0,.70f);return frame;
    }
    static void SimpleModal(RectTransform root,bool pause)
    {
        var card=ModalCard(root);var texts=DirectTexts(card);foreach(var t in texts)Type(t,t==texts[0]?56:30,true);
        if(pause){Picture(card,"UI54Briefing","PauseBanner",.08f,.65f,.84f,.20f);At(texts[0].rectTransform,.08f,.855f,.84f,.10f);At(texts.Last().rectTransform,.08f,.055f,.84f,.14f);}
        else{At(texts[0].rectTransform,.08f,.78f,.84f,.12f);At(texts[1].rectTransform,.08f,.40f,.84f,.30f);}
    }
    static void Settings(RectTransform root)
    {
        var card=ModalCard(root);foreach(var t in DirectTexts(card))Type(t,t==DirectTexts(card)[0]?58:32,true);
        foreach(var slider in card.GetComponentsInChildren<Slider>(true)){Skin(slider.GetComponent<Image>(),"DarkHud");if(slider.fillRect!=null)Skin(slider.fillRect.GetComponent<Image>(),"GreenButton");if(slider.handleRect!=null)Skin(slider.handleRect.GetComponent<Image>(),"GoldButton");}
    }
    static void CodexList(RectTransform root)
    {
        Wallet(root);var texts=DirectTexts(root);At(texts[0].rectTransform,.28f,.925f,.67f,.063f);Type(texts[0],62,false);if(texts.Length>1)Hide(texts[1].transform);var buttons=DirectButtons(root);int count=buttons.Length-1;
        for(int i=0;i<count;i++){At((RectTransform)buttons[i].transform,.06f+i%2*.46f,.65f-i/2*.14f,.42f,.12f);Skin(buttons[i].image,"LavenderPanel",true);foreach(var t in buttons[i].GetComponentsInChildren<TMP_Text>())Type(t,35,true);}
        At((RectTransform)buttons.Last().transform,.04f,.93f,.20f,.05f);
    }
    static void Codex(RectTransform root)
    {
        foreach(var t in DirectTexts(root))Type(t,t==DirectTexts(root)[0]?60:32,false);var portrait=root.Find("EnemyPortrait") as RectTransform;if(portrait!=null)At(portrait,.25f,.52f,.50f,.29f);
    }
    static void Challenge(RectTransform root)
    {
        Picture(root,"UI54Challenge","ChallengeBanner",.055f,.60f,.89f,.23f);var texts=DirectTexts(root);At(texts[0].rectTransform,.06f,.86f,.88f,.08f);Type(texts[0],62,false);At(texts[1].rectTransform,.08f,.35f,.84f,.23f);Type(texts[1],31,false);
        var buttons=DirectButtons(root);for(int i=0;i<buttons.Length;i++){At((RectTransform)buttons[i].transform,.08f,.24f-i*.085f,.84f,.07f);foreach(var t in buttons[i].GetComponentsInChildren<TMP_Text>())Type(t,37,true);}
    }
    static void Records(RectTransform root)
    {
        var card=ModalCard(root);Picture(card,"UI54Records","Clock",.36f,.68f,.28f,.19f);var texts=DirectTexts(card);At(texts[0].rectTransform,.08f,.86f,.84f,.09f);Type(texts[0],56,true);At(texts[1].rectTransform,.10f,.31f,.80f,.35f);Type(texts[1],32,true);
    }
    static void StyleHud(UiSceneCanvas bank)
    {
        var root=bank.safeArea;var telemetry=root.Find("Telemetry") as RectTransform;Skin(telemetry.GetComponent<Image>(),"DarkHud");telemetry.anchorMin=new Vector2(0,1);telemetry.anchorMax=Vector2.one;telemetry.offsetMin=new Vector2(0,-190);telemetry.offsetMax=Vector2.zero;
        foreach(var t in telemetry.GetComponentsInChildren<TMP_Text>(true))Type(t,t==DirectTexts(telemetry).First()?44:27,false);
        foreach(var button in telemetry.GetComponentsInChildren<Button>(true)){Skin(button.image,"DarkHud",true);foreach(var t in button.GetComponentsInChildren<TMP_Text>())Type(t,31,false);}
        var deck=root.Find("CommandDeck") as RectTransform;Skin(deck.GetComponent<Image>(),"DarkHud");deck.anchorMin=deck.anchorMax=Vector2.zero;deck.anchorMax=Vector2.right;deck.offsetMin=Vector2.zero;deck.offsetMax=new Vector2(0,365);
        var strip=deck.Find("指令卡排列") as RectTransform;foreach(var pointer in deck.GetComponentsInChildren<LegionCommandPointer>(true)){Skin(pointer.GetComponent<Image>(),"DarkHud");foreach(var t in pointer.GetComponentsInChildren<TMP_Text>(true))Type(t,31,false);foreach(var icon in pointer.GetComponentsInChildren<LegionUiIcon>(true))Add<Ui54Art>(icon.gameObject);}
        foreach(var t in DirectTexts(deck))Type(t,31,false);
        var details=root.Find("CommandDetails") as RectTransform;Skin(details.GetComponent<Image>(),"DarkHud");foreach(var t in details.GetComponentsInChildren<TMP_Text>(true))Type(t,32,false);foreach(var icon in details.GetComponentsInChildren<LegionUiIcon>(true))Add<Ui54Art>(icon.gameObject);
        var layout=Add<Ui54CommandDeck>(deck.gameObject);layout.strip=strip;layout.details=details;
        foreach(var text in DirectTexts(root))Hide(text.transform);
    }
}
