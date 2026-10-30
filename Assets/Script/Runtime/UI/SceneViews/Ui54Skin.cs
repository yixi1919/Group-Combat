using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    // Opt-in: only redesigned subpages/HUD carry this component. Home pages are untouched.
    public sealed class Ui54Skin:MonoBehaviour
    {
        public string normal="LavenderPanel";
        public bool button,rarityCard;
        public static readonly Dictionary<string,Sprite> sprites=new Dictionary<string,Sprite>();
        public static Sprite Art(string name)
        {
            if(sprites.TryGetValue(name,out var sprite)&&sprite!=null)return sprite;
            foreach(var sheet in new[]{"frames","icons","banners"})foreach(var item in Resources.LoadAll<Sprite>("Art/Ui54/"+sheet))sprites[item.name]=item;
            return sprites.TryGetValue(name,out sprite)?sprite:null;
        }
        public void Apply(Image image,string requested)
        {
            string key=normal;
            if(button&&requested=="ButtonDisabled")key="GrayButton";
            if(rarityCard)key=requested=="CardLegendary"?"GoldCard":requested=="CardRare"?"PurpleCard":"BlueCard";
            image.sprite=Art(key);image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=2;image.color=Color.white;
            var edge=image.GetComponent<Outline>();if(edge!=null)edge.enabled=false;
        }
    }
}
