using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace Legion
{
 public sealed class UiHudTypography94:MonoBehaviour
 {
  readonly Dictionary<TMP_Text,Vector2> sizes=new Dictionary<TMP_Text,Vector2>();
  public void Apply(){foreach(var text in GetComponentsInChildren<TMP_Text>(true)){if(!sizes.TryGetValue(text,out var size)){size=new Vector2(text.fontSizeMin,Mathf.Max(text.fontSize,text.fontSizeMax));sizes.Add(text,size);}float max=size.y*1.2f;if(!Mathf.Approximately(text.fontSizeMax,max)){text.fontSizeMin=size.x*1.2f;text.fontSizeMax=max;text.fontSize=max;}text.enableAutoSizing=true;}}
 }
 public sealed class UiTopHudSize94:MonoBehaviour
 {
  float baseHeight;
  public void Apply(RectTransform safeArea)
  {var rect=(RectTransform)transform;float scale=safeArea.rect.width/1080f;if(scale<=0||rect.rect.height<=0)return;if(baseHeight<=0)baseHeight=rect.rect.height/scale;rect.anchorMin=new Vector2(0,1);rect.anchorMax=Vector2.one;rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=Vector2.zero;rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,baseHeight*scale*1.5f);var type=GetComponent<UiHudTypography94>();if(type==null)type=gameObject.AddComponent<UiHudTypography94>();type.Apply();}
 }
 public sealed class UiPanelInset94:MonoBehaviour
 {
  struct Bounds{public Vector2 min,max;}
  readonly Dictionary<RectTransform,Bounds> bounds=new Dictionary<RectTransform,Bounds>();
  public void Apply(bool pause)
  {
   var result=GetComponentInChildren<Ui54ResultPresentation>(true);var dynamicRewards=new HashSet<Transform>();if(result!=null&&result.rewardValues!=null)foreach(var value in result.rewardValues)if(value!=null)dynamicRewards.Add(value.transform.parent);
   foreach(Transform child in transform){var rect=child as RectTransform;if(rect==null||rect.name=="TopAccent")continue;Bounds b;if(dynamicRewards.Contains(rect)){b=new Bounds{min=rect.anchorMin,max=rect.anchorMax};}else if(!bounds.TryGetValue(rect,out b)){b=new Bounds{min=rect.anchorMin,max=rect.anchorMax};bounds.Add(rect,b);}float x=pause?.045f:.055f,bottom=pause?.015f:.06f,top=pause?.025f:.035f;rect.anchorMin=new Vector2(x+(1-2*x)*b.min.x,bottom+(1-bottom-top)*b.min.y);rect.anchorMax=new Vector2(x+(1-2*x)*b.max.x,bottom+(1-bottom-top)*b.max.y);}
  }
 }
 public static class UiMobileLayout94
 {
  public static void Apply(UiSceneCanvas bank)
  {
   var top=bank.safeArea.Find("Telemetry") as RectTransform;if(top!=null&&top.gameObject.activeInHierarchy){var layout=top.GetComponent<UiTopHudSize94>();if(layout==null)layout=top.gameObject.AddComponent<UiTopHudSize94>();layout.Apply(bank.safeArea);}
   foreach(var rect in bank.GetComponentsInChildren<RectTransform>(true))
   {
    if(!rect.gameObject.activeInHierarchy||rect.name!="LegionPause"&&rect.name!="LegionResult")continue;
    var content=rect.name=="LegionResult"?rect.Find("PopupContent"):rect;if(content==null)continue;var inset=content.GetComponent<UiPanelInset94>();if(inset==null)inset=content.gameObject.AddComponent<UiPanelInset94>();inset.Apply(rect.name=="LegionPause");
   }
  }
 }
}
