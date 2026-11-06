using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
 public sealed class UiExpeditionScroll93:MonoBehaviour
 {
  RectTransform content;ScrollRect scroll;
  void LateUpdate(){if(content!=null)Arrange();}
  public void Arrange()
  {
   var viewport=(RectTransform)transform;
   if(content==null){var node=new GameObject("StageScrollContent93",typeof(RectTransform));content=node.GetComponent<RectTransform>();content.SetParent(transform,false);content.anchorMin=new Vector2(0,1);content.anchorMax=Vector2.one;content.pivot=new Vector2(.5f,1);content.sizeDelta=Vector2.zero;content.anchoredPosition=Vector2.zero;var children=new System.Collections.Generic.List<Transform>();foreach(Transform child in transform)if(child!=content)children.Add(child);foreach(var child in children)child.SetParent(content,false);gameObject.AddComponent<RectMask2D>();var hit=GetComponent<Image>();if(hit==null){hit=gameObject.AddComponent<Image>();hit.color=Color.clear;}hit.raycastTarget=true;scroll=GetComponent<ScrollRect>();if(scroll==null)scroll=gameObject.AddComponent<ScrollRect>();scroll.viewport=viewport;scroll.content=content;scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=35;scroll.verticalNormalizedPosition=1;}
   float height=Mathf.Max(viewport.rect.height,viewport.rect.width*1.45f);content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height);
  }
 }
}
