using TMPro;
using UnityEngine;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui54DialogData:MonoBehaviour
    {
        public TMP_Text coins,diamonds;
        void LateUpdate()=>Refresh();
        public void Refresh(){var profile=GameBootstrap.Instance?.LegionMeta?.Profile;if(profile==null)return;if(coins!=null)coins.text=profile.coins.ToString();if(diamonds!=null)diamonds.text=profile.diamonds.ToString();}
    }
}
