using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
namespace Legion
{
    public sealed class LegionUi
    {
        public readonly RectTransform Root;
        public readonly TMP_FontAsset Font;
        public static readonly Color Ink=new Color(.055f,.115f,.23f),Panel=new Color(.105f,.225f,.39f),Paper=new Color(.075f,.16f,.29f),Accent=new Color(.25f,.90f,1f),Muted=new Color(.70f,.82f,.94f),Amber=new Color(1f,.80f,.16f),TextInk=new Color(.96f,.98f,1f);
        private static Sprite panelShape;
        private static Sprite PanelShape
        {
            get
            {
                if(panelShape!=null)return panelShape;
                var texture=new Texture2D(64,64,TextureFormat.RGBA32,false){name="CasualRoundedPanel",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
                var pixels=new Color32[4096];for(int y=0;y<64;y++)for(int x=0;x<64;x++)
                {float dx=Mathf.Max(14-x,x-49),dy=Mathf.Max(14-y,y-49);float distance=new Vector2(Mathf.Max(0,dx),Mathf.Max(0,dy)).magnitude;byte alpha=(byte)(Mathf.Clamp01(14.5f-distance)*255);pixels[y*64+x]=new Color32(255,255,255,alpha);}
                texture.SetPixels32(pixels);texture.Apply();panelShape=Sprite.Create(texture,new Rect(0,0,64,64),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(18,18,18,18));panelShape.name="CasualRoundedPanel";panelShape.hideFlags=HideFlags.HideAndDontSave;return panelShape;
            }
        }
        public LegionUi(Transform parent,TMP_FontAsset font)
        {
            Font=font;var go=new GameObject("LegionCanvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));go.transform.SetParent(parent,false);
            go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;go.GetComponent<Canvas>().sortingOrder=100;
            var scale=go.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1080,1920);scale.matchWidthOrHeight=0.5f;
            Root=Box(go.transform,"SafeArea",0,0,1,1);var safe=Screen.safeArea;Root.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);Root.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);
        }
        public RectTransform Box(Transform parent,string name,float x,float y,float w,float h,Color? color=null)
        {
            var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;
            if(color.HasValue){var image=go.AddComponent<Image>();image.color=color.Value;if(color.Value==Panel){image.sprite=PanelShape;image.type=Image.Type.Sliced;Frame(r,new Color(.30f,.57f,.86f,.85f));var shadow=go.AddComponent<Shadow>();shadow.effectColor=new Color(.01f,.03f,.09f,.40f);shadow.effectDistance=new Vector2(0,-5);}}return r;
        }
        public TMP_Text Text(Transform parent,string value,float x,float y,float w,float h,int size=30,Color? color=null,TextAlignmentOptions alignment=TextAlignmentOptions.MidlineLeft)
        {
            var r=Box(parent,"Text",x,y,w,h);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=Font;t.text=value;t.fontSizeMin=Mathf.Max(22,size);t.fontSizeMax=t.fontSizeMin*1.15f;t.fontSize=t.fontSizeMax;t.enableAutoSizing=true;t.color=ReadableTextColor(color??Color.white,LightSurface(parent));t.alignment=alignment;t.raycastTarget=false;t.enableWordWrapping=true;t.overflowMode=TextOverflowModes.Ellipsis;return t;
        }
        public Button Button(Transform parent,string label,float x,float y,float w,float h,UnityAction action,bool enabled=true,int size=30)
        {
            var r=Box(parent,label,x,y,w,h,Panel);bool primary=enabled&&(label.StartsWith("确认")||label.StartsWith("提交")||label.StartsWith("抽十次")||label=="领取");r.GetComponent<Image>().color=primary?Amber:new Color(.08f,.32f,.66f);Frame(r,primary?new Color(1f,.94f,.48f):new Color(.28f,.67f,1f));
            var b=r.gameObject.AddComponent<Button>();b.targetGraphic=r.GetComponent<Image>();b.interactable=enabled;b.onClick.AddListener(action);var colors=b.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.92f,.97f,.98f);colors.pressedColor=new Color(.75f,.85f,.88f);colors.selectedColor=new Color(.91f,.96f,.97f);colors.disabledColor=new Color(.50f,.58f,.64f);b.colors=colors;
            string icon=label=="设置"?"Settings":label.Contains("排行榜")?"Trophy":label.StartsWith("扫荡")?"Sweep":"";
            if(icon.Length>0)this.Decoration(r,icon,.04f,.17f,.20f,.66f);
            Text(r,label,icon.Length>0?.26f:.045f,.055f,icon.Length>0?.70f:.91f,.89f,size,enabled?(primary?new Color(.15f,.18f,.28f):TextInk):Muted,TextAlignmentOptions.Center);return b;
        }
        public void Frame(RectTransform target,Color color)
        {var old=target.Find("RoundedFrame");if(old!=null){old.GetComponent<LegionUiFrame>().color=color;return;}var frame=Box(target,"RoundedFrame",0,0,1,1).gameObject.AddComponent<LegionUiFrame>();frame.color=color;frame.raycastTarget=false;}
        public RectTransform Modal(string id)
        {var r=Box(Root,id,0,0,1,1,new Color(Paper.r,Paper.g,Paper.b,.995f));Box(r,"ModalRule",.06f,.975f,.12f,.004f,Amber);var panel=r.gameObject.AddComponent<UiPanel>();panel.Configure(id);panel.Register();return r;}
        public RectTransform Popup(string id,out RectTransform content,float width=.9f,float height=.44f)
        {
            var overlay=Box(Root,id,0,0,1,1,new Color(0,0,0,.65f));
            var panel=overlay.gameObject.AddComponent<UiPanel>();panel.Configure(id);panel.Register();
            content=Box(overlay,"PopupContent",(1-width)*.5f,(1-height)*.5f,width,height,Panel);
            Box(content,"TopAccent",.035f,.987f,.22f,.006f,Amber);return overlay;
        }
        public void Portrait(Transform parent,string key,float x,float y,float w,float h)
        {var sprite=GameBootstrap.Instance.Assets.Load<Sprite>(key);if(sprite==null)return;var r=Box(parent,"Portrait",x,y,w,h);var image=r.gameObject.AddComponent<Image>();image.sprite=sprite;image.preserveAspect=true;image.raycastTarget=false;}
        public RectTransform Scroll(Transform parent,float x,float y,float w,float h,float contentHeight)
        {
            var r=Box(parent,"Scroll",x,y,w,h,Paper);r.gameObject.AddComponent<RectMask2D>();var scroll=r.gameObject.AddComponent<ScrollRect>();scroll.viewport=r;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;
            var content=Box(r,"Content",0,1,1,0);content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,contentHeight);scroll.content=content;return content;
        }
        public Slider Slider(Transform parent,string name,float x,float y,float w,float min,float max,float value,UnityAction<float> changed)
        {
            var r=Box(parent,name,x,y,w,.045f,Panel);var s=r.gameObject.AddComponent<Slider>();s.minValue=min;s.maxValue=max;s.value=value;
            var fill=Box(r,"Fill",0,0,1,1,Accent);s.fillRect=fill;var handle=Box(r,"Handle",0,0,.035f,1,Color.white);handle.sizeDelta=new Vector2(36,0);s.handleRect=handle;s.targetGraphic=handle.GetComponent<Image>();s.direction=UnityEngine.UI.Slider.Direction.LeftToRight;s.onValueChanged.AddListener(changed);return s;
        }
        private static bool LightSurface(Transform parent)
        {
            for(var p=parent;p!=null;p=p.parent){var image=p.GetComponent<Image>();if(image!=null&&image.color.a>.75f)return image.color.grayscale>.5f;}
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
        {var r=Box(parent,"Icon-"+kind,x,y,w,h);var icon=r.gameObject.AddComponent<LegionUiIcon>();icon.kind=kind;icon.color=Color.white;icon.raycastTarget=false;return icon;}
        public Button Navigation(string label,LegionUiIcon.Kind icon,int index,UnityAction action)
        {
            var r=Box(Root,"Navigation-"+label,.035f+index*.235f,.035f,.225f,.095f,new Color(.10f,.21f,.37f));r.GetComponent<Image>().sprite=PanelShape;r.GetComponent<Image>().type=Image.Type.Sliced;Frame(r,new Color(.24f,.45f,.69f));var b=r.gameObject.AddComponent<Button>();b.targetGraphic=r.GetComponent<Image>();b.onClick.AddListener(action);
            Icon(r,icon,.34f,.43f,.32f,.46f,Muted);Text(r,label,.04f,.045f,.92f,.32f,26,Muted,TextAlignmentOptions.Center);Box(r,"SelectedRule",.16f,.965f,.68f,.022f,Accent);SelectNavigation(b,false);return b;
        }
        public void SelectNavigation(Button button,bool selected)
        {
            if(button==null)return;button.GetComponent<Image>().color=selected?new Color(.08f,.40f,.73f):new Color(.10f,.21f,.37f);
            var color=selected?Accent:Muted;foreach(var text in button.GetComponentsInChildren<TMP_Text>())text.color=color;foreach(var icon in button.GetComponentsInChildren<LegionUiIcon>())icon.color=Color.white;
            var rule=button.transform.Find("SelectedRule");if(rule!=null)rule.gameObject.SetActive(selected);
        }
        public Button ResearchTile(Transform parent,string title,string description,LegionUiIcon.Kind icon,float x,float y,float w,float h,UnityAction action)
        {
            var button=Button(parent,"",x,y,w,h,action);this.Decoration(button.transform,icon==LegionUiIcon.Kind.Command?"Command":"Enhancement",.72f,.13f,.25f,.74f);
            Text(button.transform,title,.045f,.48f,.68f,.38f,31,TextInk);Text(button.transform,description,.045f,.12f,.68f,.28f,22,Muted);return button;
        }
    }
}
