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
        public static readonly Color Ink=new Color(0.055f,0.08f,0.105f),Panel=new Color(0.10f,0.15f,0.19f),Accent=new Color(0.45f,0.72f,0.73f),Muted=new Color(0.61f,0.67f,0.68f);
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
            if(color.HasValue)go.AddComponent<Image>().color=color.Value;return r;
        }
        public TMP_Text Text(Transform parent,string value,float x,float y,float w,float h,int size=30,Color? color=null,TextAlignmentOptions alignment=TextAlignmentOptions.MidlineLeft)
        {
            var r=Box(parent,"Text",x,y,w,h);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=Font;t.text=value;t.fontSizeMin=Mathf.Max(22,size);t.fontSizeMax=t.fontSizeMin*1.15f;t.fontSize=t.fontSizeMax;t.enableAutoSizing=true;t.color=color??Color.white;t.alignment=alignment;t.raycastTarget=false;t.enableWordWrapping=true;t.overflowMode=TextOverflowModes.Ellipsis;return t;
        }
        public Button Button(Transform parent,string label,float x,float y,float w,float h,UnityAction action,bool enabled=true,int size=30)
        {
            var r=Box(parent,label,x,y,w,h,Panel);var b=r.gameObject.AddComponent<Button>();b.targetGraphic=r.GetComponent<Image>();b.interactable=enabled;b.onClick.AddListener(action);var colors=b.colors;colors.highlightedColor=new Color(0.7f,0.9f,0.9f);colors.disabledColor=new Color(0.35f,0.38f,0.4f);b.colors=colors;
            Text(r,label,0.04f,0.04f,0.92f,0.92f,size,enabled?Color.white:Muted,TextAlignmentOptions.Center);return b;
        }
        public RectTransform Modal(string id)
        {var r=Box(Root,id,0,0,1,1,new Color(Ink.r,Ink.g,Ink.b,0.97f));var panel=r.gameObject.AddComponent<UiPanel>();panel.Configure(id);panel.Register();return r;}
        public RectTransform Popup(string id,out RectTransform content,float width=.9f,float height=.44f)
        {
            var overlay=Box(Root,id,0,0,1,1,new Color(0,0,0,.65f));
            var panel=overlay.gameObject.AddComponent<UiPanel>();panel.Configure(id);panel.Register();
            content=Box(overlay,"PopupContent",(1-width)*.5f,(1-height)*.5f,width,height,Ink);
            Box(content,"TopAccent",0,.995f,1,.005f,Accent);return overlay;
        }
        public void Portrait(Transform parent,string key,float x,float y,float w,float h)
        {var sprite=GameBootstrap.Instance.Assets.Load<Sprite>(key);if(sprite==null)return;var r=Box(parent,"Portrait",x,y,w,h);var image=r.gameObject.AddComponent<Image>();image.sprite=sprite;image.preserveAspect=true;image.raycastTarget=false;}
        public RectTransform Scroll(Transform parent,float x,float y,float w,float h,float contentHeight)
        {
            var r=Box(parent,"Scroll",x,y,w,h,Ink);r.gameObject.AddComponent<RectMask2D>();var scroll=r.gameObject.AddComponent<ScrollRect>();scroll.viewport=r;scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;
            var content=Box(r,"Content",0,1,1,0);content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,contentHeight);scroll.content=content;return content;
        }
        public Slider Slider(Transform parent,string name,float x,float y,float w,float min,float max,float value,UnityAction<float> changed)
        {
            var r=Box(parent,name,x,y,w,.045f,Panel);var s=r.gameObject.AddComponent<Slider>();s.minValue=min;s.maxValue=max;s.value=value;
            var fill=Box(r,"Fill",0,0,1,1,Accent);s.fillRect=fill;var handle=Box(r,"Handle",0,0,.035f,1,Color.white);handle.sizeDelta=new Vector2(36,0);s.handleRect=handle;s.targetGraphic=handle.GetComponent<Image>();s.direction=UnityEngine.UI.Slider.Direction.LeftToRight;s.onValueChanged.AddListener(changed);return s;
        }
    }
}
