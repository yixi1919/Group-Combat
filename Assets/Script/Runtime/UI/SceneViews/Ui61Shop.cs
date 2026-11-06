using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    // Shared shop and loot presentation; never changes battlefield sprites or research portraits.
    public sealed class Ui61Shop:MonoBehaviour
    {
        public static string PriceLabel(int price,bool affordable,string suffix)=>"<size=140%><color="+(affordable?"#63ED80":"#FF474D")+">"+price+"</color></size> 战币"+suffix;
        public static readonly Dictionary<string,Sprite> sprites=new Dictionary<string,Sprite>();
        public static Sprite Art(string key)
        {
            if(key=="C44")return Resources.Load<Sprite>("Art/Cards90/C44");
            if(key=="C43")return Resources.Load<Sprite>("Art/Cards83/C43");
            if(key=="C42")return Ui54Skin.Art("Coins");
            if(sprites.Count==0)foreach(var sheet in new[]{"units","enhancements-a","enhancements-b","commands","legendary","skins","controls","background"})
                foreach(var s in Resources.LoadAll<Sprite>("Art/Shop61/"+sheet))sprites[s.name]=s;
            return sprites.TryGetValue(key,out var result)?result:null;
        }
        public static string ArtKey(CardOffer offer)
        {
            var d=offer.definition;
            if(d!=null)return d.category==CardCategory.Recruit?d.requiredUnit:d.id;
            switch(offer.id){case "F01":return "C20";case "F03":return "C21";case "X01":return "C08";case "X02":return "C10";case "X03":return "C15";default:return "Supply";}
        }
        public void Refresh()
        {
            foreach(var row in GetComponentsInChildren<Ui61ShopRow>())row.Refresh();
            foreach(var t in GetComponentsInChildren<TMP_Text>())
            {
                bool error=t.text.Contains("不足")||t.text.Contains("已售罄")||t.text.Contains("条件不符")||t.text.Contains("已使用");
                t.color=error?new Color(1,.28f,.32f):Color.white;
            }
        }
        void LateUpdate()=>Refresh();
    }
}
