using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private Image SupplyArt(Transform parent,string name,float x,float y,float w,float h,Color? color=null,bool stretch=false)
        {
            var image=UiSceneComponent.Get<Image>(ui.Box(parent,name,x,y,w,h).gameObject);var sprites=Resources.LoadAll<Sprite>("Art/Ui48/"+name);
            image.sprite=sprites.Length>0?sprites[0]:null;image.color=color??Color.white;image.preserveAspect=!stretch;image.raycastTarget=false;return image;
        }
        private TMP_Text SupplyText(Transform parent,string value,float x,float y,float w,float h,int size,TextAlignmentOptions alignment=TextAlignmentOptions.MidlineLeft)
        {var text=ui.Text(parent,value,x,y,w,h,size,Color.white,alignment);text.color=Color.white;text.enableWordWrapping=false;return text;}
        private RectTransform SupplyWell(Transform parent,float x,float y,float w,float h,Color tint)
        {return SupplyArt(parent,"DisplayWell",x,y,w,h,tint,true).rectTransform;}
        private void SupplyVideo(Button button)
        {
            Picture(button.transform,"Video",.045f,.18f,.18f,.64f);
            foreach(var text in button.GetComponentsInChildren<TMP_Text>()){text.rectTransform.anchorMin=new Vector2(.24f,.04f);text.rectTransform.anchorMax=new Vector2(.98f,.96f);}
        }
        private Color SupplyRewardColor(RewardKind kind,int index)
        {
            if(kind==RewardKind.UnitFragment){Color[] colors={new Color(1,.42f,.43f),new Color(.36f,.73f,1),new Color(.70f,.48f,.92f),new Color(1,.66f,.32f),new Color(.48f,.84f,.50f),new Color(1,.84f,.32f),new Color(.36f,.85f,.79f)};return colors[Mathf.Clamp(index,0,colors.Length-1)];}
            string id=kind==RewardKind.CommandFragment?ProgressionRules.CommandId(index):"C"+(index+1).ToString("00");
            switch(LegionCardArt.Symbol(id)){case LegionUiIcon.Kind.Heal:return new Color(.45f,.83f,.48f);case LegionUiIcon.Kind.Repair:return new Color(1,.82f,.38f);case LegionUiIcon.Kind.Blast:return new Color(1,.59f,.36f);default:return Color.Lerp(LegionCardArt.ColorFor(id),Color.white,.38f);}
        }
    }
}
