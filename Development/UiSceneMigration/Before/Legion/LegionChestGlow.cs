using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class LegionChestGlow:MonoBehaviour
    {
        private Image halo;private RectTransform slot;
        public void Configure(Image image){halo=image;slot=(RectTransform)image.transform.parent;halo.raycastTarget=false;halo.rectTransform.anchorMin=halo.rectTransform.anchorMax=new Vector2(.5f,.665f);halo.rectTransform.anchoredPosition=Vector2.zero;Sample(0);}
        public void Sample(float time)
        {
            if(halo==null)return;var size=Vector2.one*slot.rect.width;if(halo.rectTransform.sizeDelta!=size)halo.rectTransform.sizeDelta=size;float pulse=(Mathf.Sin(time*3.2f)+1)*.5f;halo.color=new Color(1,1,1,.55f+pulse*.40f);halo.rectTransform.localScale=Vector3.one*(.94f+pulse*.12f);halo.rectTransform.localRotation=Quaternion.Euler(0,0,time*12);
        }
        private void Update()=>Sample(Time.unscaledTime);
    }
}
