using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static class UiPhoneSetup
{
    public static void ConfigureScenes()
    {
        var setup=EditorSceneManager.GetSceneManagerSetup();
        try
        {
            foreach(var path in new[]{"Assets/Scenes/LegionBase.unity","Assets/Scenes/GamePlay.unity"})
            {
                var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
                var scaler=bank.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1080,1920);scaler.matchWidthOrHeight=0;scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
                if(bank.GetComponent<UiPhoneLayout>()!=null){EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);continue;}
                foreach(Transform child in bank.safeArea)
                {
                    var r=child as RectTransform;if(r==null)continue;
                    bool top=r.name.StartsWith("Wallet")||r.name=="Telemetry",bottom=r.name.StartsWith("Navigation-")||r.name=="CommandDeck",body=r.name=="Content"||bank.pages.Any(p=>p.root==r);
                    if(!top&&!bottom&&!body)continue;
                    float low=r.anchorMin.y*1920+r.offsetMin.y,high=r.anchorMax.y*1920+r.offsetMax.y;
                    float a=top?1:0,b=bottom?0:1;r.anchorMin=new Vector2(r.anchorMin.x,a);r.anchorMax=new Vector2(r.anchorMax.x,b);r.offsetMin=new Vector2(r.offsetMin.x,low-a*1920);r.offsetMax=new Vector2(r.offsetMax.x,high-b*1920);
                }
                bank.gameObject.AddComponent<UiPhoneLayout>();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
        }
        finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
}
