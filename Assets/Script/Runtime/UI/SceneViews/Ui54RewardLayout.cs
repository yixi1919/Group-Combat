using UnityEngine;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui54RewardLayout:MonoBehaviour
    {
        public UiSceneListLayout list;
        public void Arrange()
        {
            if(list==null)return;int count=0;foreach(Transform t in list.transform)if(t.gameObject.activeSelf&&t.GetComponent<UiSceneNode>()!=null)count++;
            var r=(RectTransform)transform;float height=Mathf.Clamp(380+Mathf.CeilToInt(count/3f)*280,680,1300);height=Mathf.Min(height,((RectTransform)r.parent).rect.height*.78f);
            r.anchorMin=new Vector2(.06f,.5f);r.anchorMax=new Vector2(.94f,.5f);r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;r.sizeDelta=new Vector2(0,height);list.Arrange();
        }
    }
}
