using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    // Layout only: it never creates controls. Repeated controls come from the scene's row template.
    [ExecuteAlways,DisallowMultipleComponent]
    public sealed class UiSceneListLayout:MonoBehaviour
    {
        [Min(1)] public int columns=1;
        public Vector2 spacing=new Vector2(16,16);
        public Vector2 padding=new Vector2(0,0);
        [Min(1)] public float rowHeight=260;
        public bool resizeContent=true;
        private void LateUpdate()=>Arrange();
        public void Arrange()
        {
            var root=(RectTransform)transform;int count=0;float width=(root.rect.width-padding.x*2-spacing.x*(columns-1))/columns;
            foreach(Transform child in transform)
            {
                if(!child.gameObject.activeSelf||child.GetComponent<UiSceneNode>()==null)continue;
                var r=(RectTransform)child;int i=count++;r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.sizeDelta=new Vector2(width,rowHeight);r.anchoredPosition=new Vector2(padding.x+i%columns*(width+spacing.x),-padding.y-i/columns*(rowHeight+spacing.y));
            }
            if(resizeContent){float height=padding.y*2+Mathf.CeilToInt(count/(float)columns)*(rowHeight+spacing.y)-spacing.y;root.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,Mathf.Max(1,height));}
        }
    }
}
