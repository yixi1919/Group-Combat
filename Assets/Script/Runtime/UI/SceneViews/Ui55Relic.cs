using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui55Relic:MonoBehaviour
    {
        public TMP_Text source,title,description,caption;
        public Button action;
        public void Refresh()
        {if(source==null)return;source.enabled=false;var profile=GameBootstrap.Instance?.LegionMeta?.Profile;title.text="轻量化核心";description.text=profile==null||profile.RelicUnlocked?"移速 +8% · 生命 -5%":"通关第一章第8关解锁";caption.text=profile==null?"装备":!profile.RelicUnlocked?"未解锁":profile.relicEquipped?"卸下":"装备";var skin=action.GetComponent<Ui55Skin>();if(skin!=null){skin.normal=Ui55Skin.Art("ButtonGreen");skin.Apply(action.image,action.interactable?"ButtonGreen":"ButtonDisabled");}}
        void LateUpdate()=>Refresh();
    }
}
