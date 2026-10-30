using UnityEngine;
namespace Legion
{
    public sealed class LegionSettingsSession:MonoBehaviour
    {
        private void OnEnable(){if(GameBootstrap.Instance!=null)GameBootstrap.Instance.Pause?.SetPaused(this,true);}
        private void OnDisable(){if(GameBootstrap.Instance!=null)GameBootstrap.Instance.Pause.SetPaused(this,false);}
        public void Close(){GameBootstrap.Instance.LegionMeta.Commit();gameObject.SetActive(false);Destroy(gameObject);}
    }
}
