using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
namespace Legion
{
    public sealed class LegionUi
    {
        public readonly RectTransform Root;
        public readonly TMP_FontAsset Font;
        public readonly UiSceneCanvas SceneCanvas;
        public bool SceneBound=>SceneCanvas!=null&&!UiSceneCanvas.Authoring;
        private readonly Dictionary<string,int> captureSlots=new Dictionary<string,int>();
        public int Theme {get;set;}=2;
        public static readonly Color Ink=new Color(.055f,.115f,.23f),Panel=new Color(.105f,.225f,.39f),Paper=new Color(.075f,.16f,.29f),Accent=new Color(.25f,.90f,1f),Muted=new Color(.70f,.82f,.94f),Amber=new Color(1f,.80f,.16f),TextInk=new Color(.96f,.98f,1f);
        public LegionUi(Transform parent,TMP_FontAsset font)
        {
            Font=font;SceneCanvas=parent.GetComponentInChildren<UiSceneCanvas>(true);
            if(SceneCanvas!=null&&!UiSceneCanvas.Authoring){Root=SceneCanvas.safeArea;SceneCanvas.InitializeBinding();SceneCanvas.BeginShell();return;}
            if(Application.isPlaying&&!UiSceneCanvas.Authoring)throw new InvalidOperationException("This scene is missing its serialized UI canvas.");
            var go=new GameObject("LegionCanvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));go.transform.SetParent(parent,false);
            go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;go.GetComponent<Canvas>().sortingOrder=100;
            var scale=go.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1080,1920);scale.matchWidthOrHeight=0.5f;
            Root=Box(go.transform,"SafeArea",0,0,1,1);var safe=Screen.safeArea;Root.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);Root.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);
        }
        public RectTransform Box(Transform parent,string name,float x,float y,float w,float h,Color? color=null,[CallerMemberName]string member="",string kind="Box")
        {
            string key=UiSceneCanvas.Key(kind,member,name);
            if(SceneBound){var bound=SceneCanvas.Bind(parent,key,name);if(color.HasValue&&bound.GetComponent<UiSceneNode>().bindGraphic){var graphic=bound.GetComponent<Image>();if(graphic!=null)LegionUiSkin.Box(graphic,name,w,h,color.Value,Theme);}return bound;}
            var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;
            var node=go.AddComponent<UiSceneNode>();node.key=key;node.logicalParent=parent;string address=parent.GetInstanceID()+"/"+key;node.slot=captureSlots.TryGetValue(address,out int next)?next:0;captureSlots[address]=node.slot+1;
            if(color.HasValue){var image=UiSceneComponent.Get<Image>(go);LegionUiSkin.Box(image,name,w,h,color.Value,Theme);}return r;
        }
        public TMP_Text Text(Transform parent,string value,float x,float y,float w,float h,int size=30,Color? color=null,TextAlignmentOptions alignment=TextAlignmentOptions.MidlineLeft,[CallerMemberName]string member="")
        {
            var r=Box(parent,"Text",x,y,w,h,null,member,"Text");if(SceneBound){var bound=r.GetComponent<TMP_Text>();bound.text=value;var style=r.GetComponent<Ui54TextStyle>();bound.color=style!=null?style.Resolve(color??Color.white):color??Color.white;return bound;}var t=UiSceneComponent.Get<TextMeshProUGUI>(r.gameObject);t.font=Font;t.text=value;t.fontSizeMin=Mathf.Max(20,size*.80f);t.fontSizeMax=size;t.fontSize=t.fontSizeMax;t.enableAutoSizing=true;t.color=ReadableTextColor(color??Color.white,LightSurface(parent));t.alignment=alignment;t.raycastTarget=false;t.enableWordWrapping=true;t.overflowMode=TextOverflowModes.Ellipsis;LegionUiSkin.Outline(t);t.fontStyle=FontStyles.Bold;t.extraPadding=true;return t;
        }
        public Button Button(Transform parent,string label,float x,float y,float w,float h,UnityAction action,bool enabled=true,int size=30,[CallerMemberName]string member="")
        {
            var r=Box(parent,label,x,y,w,h,SceneBound?(Color?)null:Panel,member,"Button");
            if(SceneBound){var button=r.GetComponent<Button>();bool main=label.StartsWith("确认")||label.StartsWith("进入")||label.StartsWith("提交")||label.StartsWith("抽")||label.Contains("挑战")||label=="领取"||label=="继续战斗"||label=="全都要";bool ad=label.Contains("广告")||label.Contains("免费")||label.Contains("直接领取");LegionUiSkin.Apply(button.image,!enabled?"ButtonDisabled":ad?"ButtonGreen":main?"ButtonGold":"ButtonBlue",enabled&&!ad&&!main?LegionUiSkin.PanelColor(Theme):Color.white);button.onClick.RemoveAllListeners();button.onClick.AddListener(()=>{LegionSfx.Play(Sfx.Click,.3f);action?.Invoke();});button.interactable=enabled;string boundIcon=label=="设置"?"Settings":label.Contains("排行榜")?"Trophy":label.StartsWith("扫荡")?"Sweep":"";if(boundIcon.Length>0)this.Decoration(r,boundIcon,.04f,.17f,.20f,.66f);Text(r,label,.045f,.055f,.91f,.89f,size,enabled?TextInk:Muted,TextAlignmentOptions.Center,"ButtonLabel");return button;}
            bool primary=label.StartsWith("确认")||label.StartsWith("进入")||label.StartsWith("提交")||label.StartsWith("抽")||label.Contains("挑战")||label=="领取"||label=="继续战斗"||label=="全都要";bool rewarded=label.Contains("广告")||label.Contains("免费")||label.Contains("直接领取");LegionUiSkin.Apply(r.GetComponent<Image>(),!enabled?"ButtonDisabled":rewarded?"ButtonGreen":primary?"ButtonGold":"ButtonBlue",enabled&&!rewarded&&!primary?LegionUiSkin.PanelColor(Theme):Color.white);
            var b=UiSceneComponent.Get<Button>(r.gameObject);b.targetGraphic=r.GetComponent<Image>();b.interactable=enabled;b.onClick.AddListener(()=>{LegionSfx.Play(Sfx.Click,.3f);action?.Invoke();});var colors=b.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.92f,.97f,.98f);colors.pressedColor=new Color(.75f,.85f,.88f);colors.selectedColor=new Color(.91f,.96f,.97f);colors.disabledColor=Color.white;b.colors=colors;
            string icon=label=="设置"?"Settings":label.Contains("排行榜")?"Trophy":label.StartsWith("扫荡")?"Sweep":"";
            if(icon.Length>0)this.Decoration(r,icon,.04f,.17f,.20f,.66f);
            var buttonText=Text(r,label,icon.Length>0?.26f:.045f,.055f,icon.Length>0?.70f:.91f,.89f,size,enabled?TextInk:Muted,TextAlignmentOptions.Center,"ButtonLabel");buttonText.fontStyle=FontStyles.Bold;return b;
        }
        public void Frame(RectTransform target,Color color)
        {var image=target.GetComponent<Image>();if(image==null)image=UiSceneComponent.Get<Image>(target.gameObject);LegionUiSkin.Apply(image,LegionUiSkin.RarityFrame(color));}
        public RectTransform Modal(string id,string variant=null)
        {if(!SceneBound)captureSlots.Clear();var r=SceneBound?SceneCanvas.OpenDialog(variant??id):Box(Root,id,0,0,1,1,new Color(Paper.r,Paper.g,Paper.b,.995f));Box(r,"ModalRule",.06f,.975f,.12f,.004f,Amber);var panel=UiSceneComponent.Get<UiPanel>(r.gameObject);panel.Configure(id);panel.Register();return r;}
        public RectTransform Popup(string id,out RectTransform content,float width=.9f,float height=.44f)
        {
            if(!SceneBound)captureSlots.Clear();
            var overlay=SceneBound?SceneCanvas.OpenDialog(id):Box(Root,id,0,0,1,1,new Color(0,0,0,.65f));
            var panel=UiSceneComponent.Get<UiPanel>(overlay.gameObject);panel.Configure(id);panel.Register();
            content=Box(overlay,"PopupContent",(1-width)*.5f,(1-height)*.5f,width,height,Panel);
            Box(content,"TopAccent",.035f,.987f,.22f,.006f,Amber);return overlay;
        }
        public void Portrait(Transform parent,string key,float x,float y,float w,float h)
        {var sprite=GameBootstrap.Instance.Assets.Load<Sprite>(key);if(sprite==null)return;var r=Box(parent,"Portrait",x,y,w,h,null,"Portrait","Portrait");var image=UiSceneComponent.Get<Image>(r.gameObject);image.sprite=sprite;image.preserveAspect=true;image.raycastTarget=false;}
        public RectTransform Scroll(Transform parent,float x,float y,float w,float h,float contentHeight)
        {
            var r=Box(parent,"Scroll",x,y,w,h);UiSceneComponent.Get<RectMask2D>(r.gameObject);var scroll=UiSceneComponent.Get<ScrollRect>(r.gameObject);scroll.viewport=r;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;
            var content=Box(r,"Content",0,1,1,0);if(!SceneBound){content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,contentHeight);}scroll.content=content;return content;
        }
        public Slider Slider(Transform parent,string name,float x,float y,float w,float min,float max,float value,UnityAction<float> changed)
        {
            if(SceneBound){var rect=Box(parent,name,x,y,w,.045f,Panel);SceneCanvas.KeepChildren(rect);var bound=rect.GetComponent<Slider>();bound.onValueChanged.RemoveAllListeners();bound.minValue=min;bound.maxValue=max;bound.SetValueWithoutNotify(value);bound.onValueChanged.AddListener(changed);return bound;}
            var r=Box(parent,name,x,y,w,.045f,Panel);var s=UiSceneComponent.Get<Slider>(r.gameObject);s.onValueChanged.RemoveAllListeners();s.minValue=min;s.maxValue=max;s.SetValueWithoutNotify(value);
            var fill=Box(r,"Fill",0,0,1,1,Accent);s.fillRect=fill;var handle=Box(r,"Handle",0,0,.035f,1,Color.white);handle.sizeDelta=new Vector2(36,0);s.handleRect=handle;s.targetGraphic=handle.GetComponent<Image>();s.direction=UnityEngine.UI.Slider.Direction.LeftToRight;s.onValueChanged.AddListener(changed);return s;
        }
        public void BeginPage(string id,RectTransform host){if(SceneBound)SceneCanvas.BeginPage(id,host);}
        public void ResetCapture(){if(!SceneBound)captureSlots.Clear();}
        public void ResetRegion(Transform root,string name){if(SceneBound)SceneCanvas.ResetRegion(root,name);}
        public void Flush(){if(SceneBound)SceneCanvas.Flush();}
        public Image Fill(Transform parent,string name,float x,float y,float w,float h,float amount,Color color)
        {var image=UiSceneComponent.Get<Image>(Box(parent,name,x,y,w,h,color).gameObject);image.type=Image.Type.Filled;image.fillMethod=Image.FillMethod.Horizontal;image.fillOrigin=0;image.fillAmount=Mathf.Clamp01(amount);return image;}
        private static bool LightSurface(Transform parent)
        {
            for(var p=parent;p!=null;p=p.parent){var image=p.GetComponent<Image>();if(image!=null&&image.color.a>.75f)return image.sprite==null&&image.color.grayscale>.5f;}
            return false;
        }
        public static Color ReadableTextColor(Color source,bool light)
        {
            float alpha=source.a;var background=light?new Color(.90f,.92f,.93f):Panel;Color result=source;
            for(int i=0;i<12&&Contrast(result,background)<4.5f;i++)result=Color.Lerp(result,light?Color.black:Color.white,.16f);
            result.a=alpha;return result;
        }
        public static float Contrast(Color a,Color b)
        {
            float x=Luminance(a),y=Luminance(b);return (Mathf.Max(x,y)+.05f)/(Mathf.Min(x,y)+.05f);
        }
        private static float Luminance(Color c){c=c.linear;return .2126f*c.r+.7152f*c.g+.0722f*c.b;}
        public LegionUiIcon Icon(Transform parent,LegionUiIcon.Kind kind,float x,float y,float w,float h,Color? color=null)
        {var r=Box(parent,"Icon-"+kind,x,y,w,h,null,"Icon","Icon");var icon=UiSceneComponent.Get<LegionUiIcon>(r.gameObject);icon.kind=kind;icon.color=Color.white;icon.raycastTarget=false;return icon;}
        public Button Navigation(string label,LegionUiIcon.Kind icon,int index,UnityAction action)
        {
            var r=Box(Root,"Navigation-"+label,index*.25f,.02f,.25f,.095f,Panel);LegionUiSkin.Apply(r.GetComponent<Image>(),"TabIdle");var b=UiSceneComponent.Get<Button>(r.gameObject);b.targetGraphic=r.GetComponent<Image>();b.onClick.RemoveAllListeners();b.onClick.AddListener(()=>{LegionSfx.Play(Sfx.Click,.3f);action?.Invoke();});
            Icon(r,icon,.18f,.35f,.64f,.62f,Muted);Text(r,label,.04f,.045f,.92f,.32f,38,Muted,TextAlignmentOptions.Center);SelectNavigation(b,false);return b;
        }
        public void SelectNavigation(Button button,bool selected)
        {
            if(button==null)return;LegionUiSkin.Apply(button.GetComponent<Image>(),selected?"TabSelected":"TabIdle");
            var color=selected?Color.white:TextInk;foreach(var text in button.GetComponentsInChildren<TMP_Text>())text.color=color;foreach(var icon in button.GetComponentsInChildren<LegionUiIcon>())icon.color=Color.white;
            var rule=button.transform.Find("SelectedRule");if(rule!=null)rule.gameObject.SetActive(selected);
        }
        public Button ResearchTile(Transform parent,string title,string description,LegionUiIcon.Kind icon,float x,float y,float w,float h,UnityAction action)
        {
            var button=Button(parent,"",x,y,w,h,action);this.Decoration(button.transform,icon==LegionUiIcon.Kind.Command?"Command":"Enhancement",.72f,.13f,.25f,.74f);
            Text(button.transform,title,.045f,.48f,.68f,.38f,31,TextInk);Text(button.transform,description,.045f,.12f,.68f,.28f,22,Muted);return button;
        }
    }
}


