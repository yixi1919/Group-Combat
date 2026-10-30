using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class Ui61ShopSkin:MonoBehaviour
    {
        public string normal;
        public bool rarityCard,button;
        public void Apply(Image image,string requested)
        {
            string key=rarityCard?(requested=="CardLegendary"?"CardLegendary":requested=="CardRare"?"CardRare":"CardCommon"):button&&requested=="ButtonDisabled"?"ButtonDisabled":normal;
            image.sprite=Ui61Shop.Art(key);image.type=normal=="Background"?Image.Type.Simple:Image.Type.Sliced;image.pixelsPerUnitMultiplier=2.5f;image.color=Color.white;image.material=null;
            var edge=image.GetComponent<Outline>();if(edge!=null)edge.enabled=false;
        }
    }
}
