using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace Legion
{
    public sealed class BattleHudZoom80:MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IEndDragHandler,IDeselectHandler
    {
        public Slider slider;
        LegionGameController owner;LegionProfile profile;bool dragging,dirty;
        public static float SizeForPercent(float percent)=>Mathf.Clamp(percent,20,60)*.12f;
        public static float PercentForSize(float size)=>Mathf.Clamp(size/.12f,20,60);
        public void Bind(LegionGameController controller,LegionProfile value)
        {
            owner=controller;profile=value;slider.minValue=20;slider.maxValue=60;slider.wholeNumbers=false;profile.cameraSize=SizeForPercent(PercentForSize(profile.cameraSize));
            slider.onValueChanged.RemoveAllListeners();slider.SetValueWithoutNotify(PercentForSize(profile.cameraSize));slider.onValueChanged.AddListener(Change);
        }
        void Change(float percent)
        {
            if(profile==null)return;profile.cameraSize=SizeForPercent(percent);dirty=true;
            if(owner!=null&&owner.battleCamera!=null)owner.battleCamera.orthographicSize=profile.cameraSize;
        }
        void LateUpdate(){if(profile!=null&&!dragging)slider.SetValueWithoutNotify(PercentForSize(profile.cameraSize));}
        public void OnPointerDown(PointerEventData data){dragging=true;if(owner!=null)owner.SetCameraZoomDragging(true);}
        public void OnPointerUp(PointerEventData data)=>Finish();
        public void OnEndDrag(PointerEventData data)=>Finish();
        public void OnDeselect(BaseEventData data)=>Finish();
        void Finish(){dragging=false;if(owner!=null)owner.SetCameraZoomDragging(false);Commit();}
        void Commit(){if(!dirty)return;dirty=false;var meta=GameBootstrap.Instance?.LegionMeta;if(meta!=null&&ReferenceEquals(meta.Profile,profile))meta.Commit();}
        void OnDisable()=>Finish();
    }
}
