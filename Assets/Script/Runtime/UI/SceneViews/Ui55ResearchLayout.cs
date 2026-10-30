using UnityEngine;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui55ResearchLayout:MonoBehaviour
    {
        public UiSceneListLayout list;
        public float minimum=260,maximum=360;
        public void Arrange()
        {if(list==null)return;float height=((RectTransform)list.transform.parent).rect.height;list.rowHeight=Mathf.Clamp((height-list.padding.y*2-list.spacing.y*3)/4,minimum,maximum);list.Arrange();}
        void LateUpdate()=>Arrange();
    }
}
