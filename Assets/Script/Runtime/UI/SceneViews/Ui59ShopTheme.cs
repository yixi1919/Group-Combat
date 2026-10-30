using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class Ui59ShopTheme:MonoBehaviour
    {
        public Material imageMaterial;
        public void Refresh()
        {
            foreach(var image in GetComponentsInChildren<Image>())if(image.material!=imageMaterial)image.material=imageMaterial;
            foreach(var text in GetComponentsInChildren<TMP_Text>())
            {
                string value=text.text;var button=text.GetComponentInParent<Button>();bool dark=text.GetComponent<Ui54TextStyle>()?.darkInk==true&&(button==null||button.interactable);
                Color color=dark?new Color(.12f,.13f,.15f):new Color(.90f,.91f,.92f);
                if(value.Contains("战币不足")||value.Contains("已售罄")||value.Contains("条件不符")||value.Contains("人口已满")||value.Contains("指令槽已满"))color=new Color(.93f,.43f,.44f);
                else if(value=="普通")color=new Color(.64f,.72f,.79f);
                else if(value=="稀有")color=new Color(.75f,.70f,.81f);
                else if(value=="传奇")color=new Color(.84f,.79f,.65f);
                if(text.color!=color)text.color=color;
            }
        }
        void LateUpdate()=>Refresh();
    }
}
