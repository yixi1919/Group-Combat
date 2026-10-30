using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class Ui55Navigation:MonoBehaviour
    {
        public Button[] tabs,targets;
        public UiPanel panel;
        void OnEnable(){if(tabs==null)return;for(int i=0;i<tabs.Length;i++){int n=i;if(tabs[i]==null)continue;tabs[i].onClick.RemoveAllListeners();tabs[i].onClick.AddListener(()=>{var boot=GameBootstrap.Instance;var host=panel.transform.parent;foreach(var p in host.GetComponentsInChildren<UiPanel>()){if(p.transform.parent!=host||p.GetComponentInChildren<Ui55ResearchRow>(true)==null)continue;if(boot!=null)boot.UI.Unregister(p);p.gameObject.SetActive(false);Destroy(p.gameObject);}if(targets[n]!=null)targets[n].onClick.Invoke();});}}
    }
}
