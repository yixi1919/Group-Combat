using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class Ui55Details:MonoBehaviour
    {
        public TMP_Text title,body;
        public Image portrait;
        public Button close;
        void OnEnable(){if(close==null)return;close.onClick.RemoveAllListeners();close.onClick.AddListener(()=>gameObject.SetActive(false));}
        public void Show(string heading,string description,Sprite art){title.text=heading;body.text=description;portrait.sprite=art;gameObject.SetActive(true);OnEnable();transform.SetAsLastSibling();}
    }
}
