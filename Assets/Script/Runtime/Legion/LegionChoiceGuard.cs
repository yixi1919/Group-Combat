using UnityEngine;
using UnityEngine.InputSystem;
namespace Legion
{
    public sealed class LegionChoiceGuard:MonoBehaviour
    {
        public const float ProtectionSeconds=.2f;
        private float readyAt;private bool awaitingRelease=true,started;private CanvasGroup group;
        public bool Ready=>started&&!awaitingRelease&&Time.unscaledTime>=readyAt;
        private void Awake(){group=UiSceneComponent.Get<CanvasGroup>(gameObject);group.interactable=false;group.blocksRaycasts=true;}
        private void Update()
        {
            if(!started){started=true;readyAt=Time.unscaledTime+ProtectionSeconds;}
            if(Time.unscaledTime<readyAt)return;bool down=false;
            foreach(var device in InputSystem.devices)
            {
                var mouse=device as Mouse;if(mouse!=null&&mouse.leftButton.isPressed)down=true;
                var screen=device as Touchscreen;if(screen!=null)foreach(var t in screen.touches)if(t.press.isPressed)down=true;
            }
            if(!down)awaitingRelease=false;group.interactable=Ready;
        }
    }
}
