using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Legion
{
    // Owns screen boundaries only. Interior controls remain authored scene entities.
    [ExecuteAlways,DefaultExecutionOrder(1000),DisallowMultipleComponent]
    public sealed class UiPhoneLayout:MonoBehaviour
    {
        public Vector2 referenceSize=new Vector2(1080,1920);
        [Tooltip("Keep tablet/short-screen UI at least this tall relative to its width.")]
        public float minimumHeightToWidth=16f/9f;
        [Tooltip("Editor preview only: left, bottom, right, top inset in preview pixels.")]
        public Vector4 previewInsets;
        public bool previewSafeArea;
        readonly Dictionary<RectTransform,Vector4> authored=new Dictionary<RectTransform,Vector4>();
        UiSceneCanvas bank;
        void OnEnable(){bank=GetComponent<UiSceneCanvas>();}
        void LateUpdate()=>Apply();
        public static Rect CalculateSafeRect(Vector2 screen,Rect safe,float minimumAspect)
        {
            if(screen.x<=0||screen.y<=0)return new Rect(0,0,1,1);
            if(safe.width<=0||safe.height<=0)safe=new Rect(Vector2.zero,screen);
            float left=Mathf.Clamp(safe.xMin,0,screen.x),right=Mathf.Clamp(safe.xMax,left,screen.x);
            float bottom=Mathf.Clamp(safe.yMin,0,screen.y),top=Mathf.Clamp(safe.yMax,bottom,screen.y);
            float width=Mathf.Min(right-left,(top-bottom)/Mathf.Max(1,minimumAspect));
            float center=(left+right)*.5f;
            return Rect.MinMaxRect((center-width*.5f)/screen.x,bottom/screen.y,(center+width*.5f)/screen.x,top/screen.y);
        }
        public void Apply()
        {
            if(UiSceneCanvas.Authoring)return;
            if(bank==null)bank=GetComponent<UiSceneCanvas>();if(bank==null||bank.safeArea==null)return;
            var canvas=GetComponent<Canvas>();var root=(RectTransform)transform;
            bool editorPreview=!Application.isPlaying&&canvas.renderMode==RenderMode.WorldSpace;
            bool cameraPreview=!Application.isPlaying&&canvas.renderMode==RenderMode.ScreenSpaceCamera&&canvas.worldCamera!=null&&canvas.worldCamera.targetTexture!=null;
            if(!Application.isPlaying&&!editorPreview&&!cameraPreview)return;
            Vector2 pixels=editorPreview?root.rect.size:cameraPreview?new Vector2(canvas.worldCamera.targetTexture.width,canvas.worldCamera.targetTexture.height):new Vector2(Screen.width,Screen.height);
            Rect safe=new Rect(Vector2.zero,pixels);
            if(Application.isPlaying)safe=Screen.safeArea;
            else if((editorPreview||cameraPreview)&&previewSafeArea)safe=Rect.MinMaxRect(previewInsets.x,previewInsets.y,pixels.x-previewInsets.z,pixels.y-previewInsets.w);
            var normalized=CalculateSafeRect(pixels,safe,minimumHeightToWidth);
            var area=bank.safeArea;area.anchorMin=normalized.min;area.anchorMax=normalized.max;area.offsetMin=area.offsetMax=Vector2.zero;
            // Full-bleed background, including notch and tablet margins.
            var background=area.Find("Background") as RectTransform;
            if(background!=null){background.anchorMin=-normalized.min/normalized.size;background.anchorMax=(Vector2.one-normalized.min)/normalized.size;background.offsetMin=background.offsetMax=Vector2.zero;}
            foreach(Transform child in area)
            {
                var r=child as RectTransform;if(r==null)continue;
                bool top=r.name.StartsWith("Wallet"),bottom=r.name.StartsWith("Navigation-");
                bool body=r.name=="Content"||bank.pages.Exists(p=>p.root==r);
                if((Application.isPlaying||cameraPreview)&&(top||bottom||body||r.name=="Telemetry"))Pin(r,top||r.name=="Telemetry",bottom,body);
            }
            if(Application.isPlaying){var scaler=GetComponent<CanvasScaler>();if(scaler!=null){scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=referenceSize;scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;scaler.matchWidthOrHeight=0;}}
        }
        void Pin(RectTransform r,bool top,bool bottom,bool stretch)
        {
            if(!authored.TryGetValue(r,out var bounds))
            {
                bounds=new Vector4(r.anchorMin.y*referenceSize.y+r.offsetMin.y,r.anchorMax.y*referenceSize.y+r.offsetMax.y,r.anchorMin.x,r.anchorMax.x);authored.Add(r,bounds);
            }
            float widthScale=bank.safeArea.rect.width/referenceSize.x;
            if(stretch){r.anchorMin=new Vector2(bounds.z,0);r.anchorMax=new Vector2(bounds.w,1);r.offsetMin=new Vector2(r.offsetMin.x,bounds.x*widthScale);r.offsetMax=new Vector2(r.offsetMax.x,(bounds.y-referenceSize.y)*widthScale);}
            else{float anchor=top?1:0;float origin=top?referenceSize.y:0;r.anchorMin=new Vector2(bounds.z,anchor);r.anchorMax=new Vector2(bounds.w,anchor);r.offsetMin=new Vector2(r.offsetMin.x,(bounds.x-origin)*widthScale);r.offsetMax=new Vector2(r.offsetMax.x,(bounds.y-origin)*widthScale);}
        }
    }
}
