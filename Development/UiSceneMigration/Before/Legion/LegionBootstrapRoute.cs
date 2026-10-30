using UnityEngine;
namespace Legion
{
    public sealed class LegionBootstrapRoute:MonoBehaviour
    {
        private void Start()
        {
            if(GameBootstrap.Instance==null||GameBootstrap.Instance.LegionConfig==null){Debug.LogError("Legion configuration missing. Run Legion/Build Project Content.");return;}
            if(!Application.isEditor&&!Application.isMobilePlatform)
            {GameBootstrap.Instance.Settings.SetFullscreen(false);if(GameBootstrap.Instance.Settings.Current.width<=0)GameBootstrap.Instance.Settings.SetResolution(540,960);}
            GameBootstrap.Instance.Scenes.Load("LegionBase");
        }
    }
}
