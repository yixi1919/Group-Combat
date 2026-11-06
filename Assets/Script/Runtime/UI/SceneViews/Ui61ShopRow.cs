using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class Ui61ShopRow:MonoBehaviour
    {
        public Image art,badge;
        public TMP_Text title,rarity;
        public TMP_Text source,summary;
        public Button detailsButton;
        public Ui55Details details;
        string summaryValue;
        public void Bind(CardOffer offer,CombatWorld world)
        {
            art.sprite=Ui61Shop.Art(Ui61Shop.ArtKey(offer));art.enabled=art.sprite!=null;
            var d=offer.definition;
            summaryValue=d==null?offer.Description:d.category==CardCategory.Recruit?CardPreview.Describe(world,offer):d.description;
            if(d!=null&&d.id=="C44")summaryValue="经验颗粒拾取范围提高20%。\n最多5层，累计提高100%。";
            if(d!=null&&d.id=="C43")summaryValue="步枪兵射程提高10%。\n可重复叠加，每层效果相加。";
            if(d!=null&&d.category==CardCategory.Upgrade&&!d.FixedEnhancement&&offer.EffectMultiplier>1)summaryValue+="\n本次强化效果 ×"+offer.EffectMultiplier.ToString("0");
            if(d!=null&&d.category==CardCategory.Command)summaryValue+="\n获得"+offer.Quantity+"张指令";
            detailsButton.onClick.RemoveAllListeners();
            detailsButton.onClick.AddListener(()=>details.Show(offer.Name,CardPreview.Describe(world,offer),art.sprite));
        }
        public void Refresh()
        {
            art.gameObject.SetActive(true);
            if(source!=null)source.enabled=false;
            if(summary!=null)summary.text=summaryValue??"";
            bool capacityWarning=false;
            foreach(var t in GetComponentsInChildren<TMP_Text>())if(t.text.StartsWith("还剩"))capacityWarning=true;
            if(summary!=null){var min=summary.rectTransform.anchorMin;min.y=capacityWarning?.34f:.25f;summary.rectTransform.anchorMin=min;}
            string key=rarity.text.Contains("稀有")?"BadgeRare":rarity.text.Contains("传奇")||rarity.text.Contains("传说")?"BadgeLegendary":"BadgeCommon";
            badge.sprite=Ui61Shop.Art(key);rarity.text=key=="BadgeLegendary"?"传说":key=="BadgeRare"?"稀有":"普通";
            string s=title.text.Replace(" - "," · ");
            if(s.StartsWith("招募 · 招募"))s="招募 · "+s.Substring(7);
            if(s.StartsWith("传奇 · "))s=s.Substring(5);
            title.text=s;
            var cover=transform.Find("SoldOverlay");
            if(cover!=null&&cover.gameObject.activeSelf)
            {
                cover.SetAsLastSibling();
                foreach(var t in GetComponentsInChildren<TMP_Text>())if(t.text=="已售罄")t.transform.SetAsLastSibling();
            }
        }
    }
}
