using UnityEngine;
using UnityEngine.EventSystems;
namespace Legion
{
    public sealed class LegionCommandPointer:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler
    {
        public LegionGameController owner;public int slot;
        public void OnPointerDown(PointerEventData data){owner.BeginAim(slot,data.position);}
        public void OnDrag(PointerEventData data){owner.UpdateAim(data.position);}
        public void OnPointerUp(PointerEventData data){owner.ReleaseAim(data.position);}
    }
}
