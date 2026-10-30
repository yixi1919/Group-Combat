using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class Ui54Pulse:MonoBehaviour
    {
        public Image image;
        void Update(){float pulse=(Mathf.Sin(Time.unscaledTime*2.5f)+1)*.5f;transform.localScale=Vector3.one*(.94f+pulse*.10f);if(image!=null)image.color=new Color(1,1,1,.55f+pulse*.35f);}
    }
}
