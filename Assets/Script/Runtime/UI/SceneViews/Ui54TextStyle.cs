using UnityEngine;
namespace Legion
{
    public sealed class Ui54TextStyle:MonoBehaviour
    {
        public bool darkInk;
        public bool forceWhite;
        public Color Resolve(Color value)
        {
            if(forceWhite)return Color.white;
            if(!darkInk)return value;
            if(value.r>.65f&&value.g<.5f)return new Color(.78f,.06f,.08f,value.a);
            var button=GetComponentInParent<UnityEngine.UI.Button>();if(button!=null&&!button.interactable)return new Color(.84f,.87f,.91f,value.a);
            return new Color(.10f,.12f,.17f,value.a);
        }
    }
}
