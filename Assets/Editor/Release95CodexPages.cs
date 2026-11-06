using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class Release95CodexPages
{
    public static void Apply()
    {
        const string path="Assets/Scenes/LegionBase.unity";var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);bool opened=!scene.IsValid()||!scene.isLoaded;if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
        foreach(var view in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Ui56Codex>(true)).Where(c=>c.overview))
        {
            Transform grid=view.entries[0].button.transform.parent;
            var layout=grid.GetComponent<UiSceneListLayout>();if(layout!=null){layout.columns=3;layout.rowHeight=240;layout.spacing=new Vector2(12,16);layout.padding=new Vector2(12,12);EditorUtility.SetDirty(layout);}
            for(int i=0;i<view.entries.Length;i++)
            {var r=(RectTransform)view.entries[i].button.transform;r.anchorMin=new Vector2(.045f+i%3*.31f,.78f-i/3*.22f);r.anchorMax=r.anchorMin+new Vector2(.29f,.2f);r.offsetMin=r.offsetMax=Vector2.zero;var title=view.entries[i].title;title.enableAutoSizing=true;title.fontSizeMin=22;title.fontSizeMax=38;title.enableWordWrapping=false;}
            var tip=grid.Find("Codex56Tip");if(tip!=null)tip.gameObject.SetActive(false);
            if(view.previousPage==null)view.previousPage=PageButton(view.back,grid,"CodexPreviousPage","<",.1f);
            if(view.nextPage==null)view.nextPage=PageButton(view.back,grid,"CodexNextPage",">",.65f);
            PositionPage(view.previousPage,view.transform,.04f);PositionPage(view.nextPage,view.transform,.82f);
            Style(view.previousPage,false);Style(view.nextPage,true);
            EditorUtility.SetDirty(view);
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);if(opened)EditorSceneManager.CloseScene(scene,true);
    }
    static void PositionPage(Button button,Transform root,float x){button.transform.SetParent(root,false);var r=(RectTransform)button.transform;r.anchorMin=new Vector2(x,.798f);r.anchorMax=new Vector2(x+.14f,.85f);r.offsetMin=r.offsetMax=Vector2.zero;}
    static void Style(Button button,bool next)
    {var sprite=Ui56Codex.Art(next?"ArrowRight":"ArrowLeft");var skin=button.GetComponent<Ui55Skin>();if(skin!=null){skin.normal=skin.disabled=sprite;skin.sliced=false;skin.Apply(button.image,"Panel");}button.image.sprite=sprite;button.image.type=Image.Type.Simple;button.image.preserveAspect=true;foreach(var text in button.GetComponentsInChildren<TMP_Text>(true))text.text="";}
    static Button PageButton(Button template,Transform parent,string name,string caption,float x)
    {
        var b=Object.Instantiate(template,parent);b.name=name;
        foreach(var node in b.GetComponentsInChildren<UiSceneNode>(true))Object.DestroyImmediate(node);
        while(b.onClick.GetPersistentEventCount()>0)UnityEditor.Events.UnityEventTools.RemovePersistentListener(b.onClick,0);
        var r=(RectTransform)b.transform;r.anchorMin=new Vector2(x,.025f);r.anchorMax=new Vector2(x+.25f,.09f);r.offsetMin=r.offsetMax=Vector2.zero;
        foreach(var text in b.GetComponentsInChildren<TMP_Text>(true)){text.text=caption;text.fontSize=38;text.enableAutoSizing=true;text.fontSizeMin=24;text.fontSizeMax=38;}b.gameObject.SetActive(true);return b;
    }
}
