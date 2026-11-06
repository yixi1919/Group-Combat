using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace Legion
{
 public sealed class TouchCircleGraphic94:MaskableGraphic
 {
  public float inner=.82f;
  protected override void OnPopulateMesh(VertexHelper vh)
  {
   vh.Clear();var rect=rectTransform.rect;const int n=64;for(int i=0;i<=n;i++){float a=i*Mathf.PI*2/n;var direction=new Vector2(Mathf.Cos(a),Mathf.Sin(a));var p=Vector2.Scale(direction,rect.size*.5f);vh.AddVert(new Vector3(p.x,p.y,0),color,Vector2.zero);vh.AddVert(new Vector3(p.x*inner,p.y*inner,0),color,Vector2.zero);if(i>0){int k=i*2;vh.AddTriangle(k-2,k-1,k);vh.AddTriangle(k,k-1,k+1);}}
  }
 }
 [DefaultExecutionOrder(-1000)]public sealed class MobileTouchFeedback94:MonoBehaviour
 {
  static MobileTouchFeedback94 instance;RectTransform canvasRoot,disc,thumb;TouchCircleGraphic94 discImage,thumbImage;
  sealed class Ripple{public RectTransform rect;public TouchCircleGraphic94 image;public float start;public bool active;}
  readonly Ripple[] ripples=new Ripple[16];int cursor;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Initialize(){Ensure();}
  static MobileTouchFeedback94 Ensure(){if(instance!=null)return instance;var root=new GameObject("Mobile touch feedback",typeof(RectTransform),typeof(Canvas),typeof(MobileTouchFeedback94));DontDestroyOnLoad(root);instance=root.GetComponent<MobileTouchFeedback94>();var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32760;instance.canvasRoot=(RectTransform)root.transform;return instance;}
  TouchCircleGraphic94 Circle(string name,float inner,out RectTransform rect)
  {var go=new GameObject(name,typeof(RectTransform),typeof(TouchCircleGraphic94));rect=go.GetComponent<RectTransform>();rect.SetParent(canvasRoot,false);rect.anchorMin=rect.anchorMax=Vector2.one*.5f;var graphic=go.GetComponent<TouchCircleGraphic94>();graphic.inner=inner;graphic.raycastTarget=false;return graphic;}
  void Place(RectTransform rect,Vector2 screen,float size){Vector2 local;RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRoot,screen,null,out local);rect.anchoredPosition=local;rect.sizeDelta=Vector2.one*size;}
  void Press(Vector2 p)
  {var r= ripples[cursor];if(r==null){r=ripples[cursor]=new Ripple();r.image=Circle("Press ripple",.86f,out r.rect);}cursor=(cursor+1)%ripples.Length;r.active=true;r.start=Time.unscaledTime;r.rect.gameObject.SetActive(true);Place(r.rect,p,12*Screen.width/1080f);r.image.color=new Color(.7f,.95f,1,.55f);}
  public static Vector2 Direction(Vector2 origin,Vector2 current,float deadZone){var delta=current-origin;return delta.sqrMagnitude<=deadZone*deadZone?Vector2.zero:delta.normalized;}
  public static void BeginJoystick(Vector2 p){var f=Ensure();if(f.disc==null){f.discImage=f.Circle("Floating joystick",0,out f.disc);f.thumbImage=f.Circle("Joystick thumb",0,out f.thumb);}f.disc.gameObject.SetActive(true);f.thumb.gameObject.SetActive(true);f.discImage.color=new Color(.35f,.65f,.85f,.24f);f.thumbImage.color=new Color(.65f,.9f,1,.5f);f.MoveJoystick(p,p);}
  public static void DragJoystick(Vector2 origin,Vector2 p){if(instance!=null)instance.MoveJoystick(origin,p);}
  void MoveJoystick(Vector2 origin,Vector2 p){if(disc==null)return;float scale=Screen.width/1080f;Place(disc,origin,190*scale);Place(thumb,origin+Vector2.ClampMagnitude(p-origin,80*scale),68*scale);}
  public static void HideJoystick(){if(instance==null)return;if(instance.disc!=null)instance.disc.gameObject.SetActive(false);if(instance.thumb!=null)instance.thumb.gameObject.SetActive(false);}
  void Update()
  {
   bool touchDown=false;if(Touchscreen.current!=null)foreach(var t in Touchscreen.current.touches){touchDown|=t.press.isPressed;if(t.phase.ReadValue()==UnityEngine.InputSystem.TouchPhase.Began)Press(t.position.ReadValue());}
   if(!touchDown&&Mouse.current!=null&&Mouse.current.leftButton.wasPressedThisFrame)Press(Mouse.current.position.ReadValue());
   foreach(var r in ripples)if(r!=null&&r.active){float age=(Time.unscaledTime-r.start)/.32f;if(age>=1){r.active=false;r.rect.gameObject.SetActive(false);continue;}r.rect.sizeDelta=Vector2.one*Mathf.Lerp(12,100,age)*(Screen.width/1080f);r.image.color=new Color(.7f,.95f,1,.55f*(1-age));}
  }
  void OnDestroy(){if(instance==this)instance=null;}
 }
}
