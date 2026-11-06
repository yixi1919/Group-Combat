using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
 public static class UiBlueTheme85
 {
  public static void Apply(Transform root)
  {
   foreach(var rect in root.GetComponentsInChildren<RectTransform>(true))
   {
    if(rect.name=="武器升级"||rect.name=="防具升级"||rect.name=="扩增初始单位"||rect.name=="扩增指令卡槽"){
      var surface=rect.Find("DisplayWell");if(surface!=null){var well=surface.GetComponent<Image>();if(well!=null){well.color=new Color(.54f,.47f,.62f);well.material=Resources.Load<Material>("UI/SceneMaterials/ResearchUpgradeLight88");}}
    }
    if(rect.name=="武器升级"||rect.name=="防具升级"||rect.name=="扩增初始单位"||rect.name=="扩增指令卡槽"){
      var split=rect.Find("UpgradeIconPanel90") as RectTransform;if(split==null){split=new GameObject("UpgradeIconPanel90",typeof(RectTransform),typeof(Image)).GetComponent<RectTransform>();split.SetParent(rect,false);split.SetSiblingIndex(1);split.anchorMin=new Vector2(.012f,.055f);split.anchorMax=new Vector2(.25f,.945f);split.offsetMin=split.offsetMax=Vector2.zero;split.GetComponent<Image>().raycastTarget=false;}
      split.GetComponent<Image>().color=new Color(.71f,.62f,.81f,.95f);
      foreach(var text in rect.GetComponentsInChildren<TMP_Text>(true))if(text.GetComponentInParent<Button>(true)==null&&(text.text.Contains("Lv.")||text.text.Contains("开局增援")||text.text.Trim().EndsWith("/8"))){text.color=Color.white;var material=Resources.Load<Material>("UI/SceneMaterials/ResearchSubline91");if(material!=null)text.fontSharedMaterial=material;}
    }
    // The original shop font has no multiplication-sign glyph. Use its own x glyph
    // for quantity separators so whole labels do not switch to a heavier fallback font.
    if(rect.name.StartsWith("DailySupply")||rect.name.StartsWith("ShopItem"))foreach(var text in rect.GetComponentsInChildren<TMP_Text>(true))if(text.text.Contains("×"))text.text=text.text.Replace("×","x");
    if(rect.name=="CodexEntry"){
      var background=rect.GetComponent<Image>();if(background!=null){background.sprite=Ui54Skin.Art("BlueCard");background.color=Color.white;}
      foreach(var child in rect.GetComponentsInChildren<Image>(true))if(child.name=="DisplayWell")child.color=new Color(.32f,.56f,.76f);
    }
    if(rect.name=="LegionRewards"){
      var regular=Resources.Load<TMP_FontAsset>("Art/Blue85/RewardRegular");
      foreach(var text in rect.GetComponentsInChildren<TMP_Text>(true))if(text.transform.parent!=rect.Find("PopupContent")&&text.GetComponentInParent<Button>(true)==null){if(regular!=null){text.font=regular;text.fontSharedMaterial=regular.material;}text.fontStyle=FontStyles.Normal;text.fontWeight=FontWeight.Regular;}
    }
    if(rect.name!="LegionResult"&&rect.name!="LegionStageConfirm"&&rect.name!="LegionQuit")continue;
    var card=rect.Find("PopupContent")??rect.Find("UI54ModalCard")??rect;var image=card.GetComponent<Image>();if(image==null)continue;
    image.sprite=Resources.Load<Sprite>("Art/Blue85/Panel");image.type=Image.Type.Simple;image.color=Color.white;
    foreach(var text in card.GetComponentsInChildren<TMP_Text>(true))
    {
     if(text.GetComponentInParent<Button>(true)!=null)continue;
     if(rect.name=="LegionStageConfirm")
     {
      if(text.text=="确认出征"||text.text=="确定出征"){text.enabled=false;continue;}
      if(text.text=="胜利奖励"){var min=text.rectTransform.anchorMin;min.x=.14f;text.rectTransform.anchorMin=min;}
     }
     text.color=text==rect.GetComponentInChildren<Ui54ResultPresentation>()?.outcomeTitle?(text.text=="胜利"?new Color(1,.85f,.25f):new Color(1,.35f,.28f)):new Color(.88f,.96f,1);
    }
    var result=rect.GetComponentInChildren<Ui54ResultPresentation>(true);
    if(result!=null){if(result.outcomeTitle!=null){result.outcomeTitle.rectTransform.anchorMin=new Vector2(.1f,.88f);result.outcomeTitle.rectTransform.anchorMax=new Vector2(.9f,.93f);}if(result.outcomeBanner!=null){result.outcomeBanner.rectTransform.anchorMin=new Vector2(.30f,.79f);result.outcomeBanner.rectTransform.anchorMax=new Vector2(.70f,.87f);}}
    foreach(var button in card.GetComponentsInChildren<Button>(true))
    {
     bool primary=button.name.Contains("返回基地")||button.name.Contains("开始")||button.name.Contains("确认出征")||button.name.Contains("继续战斗");button.image.sprite=Ui54Skin.Art(primary?"GoldButton":"DarkHud");button.image.type=Image.Type.Sliced;button.image.color=Color.white;
     foreach(var text in button.GetComponentsInChildren<TMP_Text>(true)){text.enabled=true;text.color=primary?new Color(.08f,.12f,.18f):Color.white;}
    }
   }
  }
 }
}
