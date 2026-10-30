using UnityEngine;
using UnityEngine.InputSystem;
namespace Legion
{
    public sealed class LegionDeveloperControls:MonoBehaviour
    {
        private bool resetQueued,clearQueued,completeQueued;
        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(Application.isMobilePlatform||Keyboard.current==null||GameBootstrap.Instance==null)return;
            if(Keyboard.current.f3Key.wasPressedThisFrame)resetQueued=true;
            if(Keyboard.current.f2Key.wasPressedThisFrame)clearQueued=true;
            if(Keyboard.current.nKey.wasPressedThisFrame)completeQueued=true;
            if(resetQueued)
            {
                if(GameBootstrap.Instance.Scenes.IsLoading)return;
                resetQueued=clearQueued=completeQueued=false;
                GameBootstrap.Instance.LegionMeta.ResetDeveloperProgress();
                var battle=FindObjectOfType<LegionGameController>();if(battle!=null)battle.enabled=false;
                GameBootstrap.Instance.Scenes.Load("LegionBase");
            }
            else if(clearQueued)
            {
                if(GameBootstrap.Instance.Scenes.IsLoading)return;
                clearQueued=false;GameBootstrap.Instance.LegionMeta.ClearDeveloperResources();
            }
            else if(completeQueued)
            {
                if(GameBootstrap.Instance.Scenes.IsLoading)return;completeQueued=false;
                var battle=FindObjectOfType<LegionGameController>();
                if(battle!=null&&battle.World!=null&&!battle.World.IsChallenge&&battle.World.Stage.index==GameBootstrap.Instance.LegionMeta.LatestUnclearedStage())battle.World.CompleteDeveloperVictory();
                else{GameBootstrap.Instance.LegionMeta.CompleteLatestDeveloperStage();if(battle!=null)battle.enabled=false;GameBootstrap.Instance.Scenes.Load("LegionBase");}
            }
            else if(Keyboard.current.f1Key.wasPressedThisFrame)GameBootstrap.Instance.LegionMeta.GrantDeveloperResources();
#endif
        }
    }
}
