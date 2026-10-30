using UnityEngine;
using UnityEngine.EventSystems;
namespace Legion
{
    public sealed class LegionCommandPointer:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler
    {
        public LegionGameController owner;public int slot;private bool activeGesture;
        public void OnPointerDown(PointerEventData data){activeGesture=owner.BeginAim(slot,data.position);}
        public void OnDrag(PointerEventData data){if(activeGesture)owner.UpdateAim(data.position);}
        public void OnPointerUp(PointerEventData data){if(activeGesture)owner.ReleaseAim(data.position);activeGesture=false;}
    }
}
