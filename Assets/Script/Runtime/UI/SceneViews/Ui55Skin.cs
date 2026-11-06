using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class Ui55Skin:MonoBehaviour
    {
        public Sprite normal,disabled;
        public bool sliced=true;
        public float pixelMultiplier=2;
        public static readonly Dictionary<string,Sprite> cache=new Dictionary<string,Sprite>();
        public static Sprite Art(string name)
        {
            if(name=="C44")return Resources.Load<Sprite>("Art/Cards90/C44");
            if(name=="C43")return Resources.Load<Sprite>("Art/Cards83/C43");
            if(name=="C42")return Art("Coins");
            if(cache.TryGetValue(name,out var found)&&found!=null)return found;
            foreach(var sheet in new[]{"research-skins","unit-portraits","enhancement-a","enhancement-b","command-icons","stat-parts","research-headers","research-background","research-card"})foreach(var sprite in Resources.LoadAll<Sprite>("Art/Research55/"+sheet))cache[sprite.name]=sprite;
            return cache.TryGetValue(name,out found)?found:null;
        }
        public void Apply(Image image,string requested)
        {image.sprite=requested=="ButtonDisabled"&&disabled!=null?disabled:normal;image.type=sliced?Image.Type.Sliced:Image.Type.Simple;image.pixelsPerUnitMultiplier=pixelMultiplier;image.color=Color.white;var outline=image.GetComponent<Outline>();if(outline!=null)outline.enabled=false;}
    }
}
