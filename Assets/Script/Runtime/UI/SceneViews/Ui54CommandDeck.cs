using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui54CommandDeck:MonoBehaviour
    {
        public RectTransform strip,details;
        public void Arrange()
        {
            if(strip==null)return;var deck=(RectTransform)transform;
            var cards=strip.GetComponentsInChildren<LegionCommandPointer>(true).Select(p=>(RectTransform)p.transform).ToArray();if(cards.Length==0)return;
            float scale=deck.rect.width/1080f,gap=10*scale;
            float width=(deck.rect.width*.94f-7*gap)/8,height=width/.8f*1.5f;
            deck.anchorMin=Vector2.zero;deck.anchorMax=Vector2.right;deck.pivot=new Vector2(.5f,0);deck.anchoredPosition=Vector2.zero;deck.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height+24*scale);strip.anchorMin=new Vector2(.03f,0);strip.anchorMax=new Vector2(.97f,0);strip.pivot=new Vector2(.5f,0);strip.anchoredPosition=new Vector2(0,12*scale);strip.sizeDelta=new Vector2(0,height);
            var group=strip.GetComponent<HorizontalLayoutGroup>();if(group!=null){group.childAlignment=TextAnchor.MiddleLeft;group.spacing=gap;group.childControlWidth=group.childControlHeight=false;group.childForceExpandWidth=group.childForceExpandHeight=false;}
            foreach(var card in cards){var aspect=card.GetComponent<AspectRatioFitter>();if(aspect!=null)aspect.enabled=false;card.sizeDelta=new Vector2(width,height);foreach(var icon in card.GetComponentsInChildren<LegionUiIcon>(true)){var r=(RectTransform)icon.transform;r.anchorMin=new Vector2(.04f,.16f);r.anchorMax=new Vector2(.96f,.84f);}}
            var type=GetComponent<UiHudTypography94>();if(type==null)type=gameObject.AddComponent<UiHudTypography94>();type.Apply();
            if(details!=null){details.anchorMin=new Vector2(.04f,0);details.anchorMax=new Vector2(.96f,0);details.pivot=new Vector2(.5f,0);details.anchoredPosition=new Vector2(0,deck.rect.height+18);details.sizeDelta=new Vector2(0,195);}
            LayoutRebuilder.ForceRebuildLayoutImmediate(strip);
        }
    }
}
