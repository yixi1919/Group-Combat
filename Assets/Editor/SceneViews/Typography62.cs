using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Typography62
{
    public static void Apply()
    {
        const string output="Development/Typography62/";
        if(File.Exists(output+"applied.txt"))throw new InvalidOperationException("Typography62 already applied.");
        UiSceneMigration.RenderBoundPages();CopyPreviews("Before");
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/LegionBase.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity",OpenSceneMode.Additive);
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var changes=new List<string>();
        var supply=bank.pages.Single(p=>p.id=="Supply").root;
        foreach(var card in supply.GetComponentsInChildren<RectTransform>(true).Where(r=>r.name.StartsWith("ShopItem")))
        {
            var title=card.Cast<Transform>().Select(t=>t.GetComponent<TMP_Text>()).FirstOrDefault(t=>t!=null);if(title==null)throw new Exception("Shop item title missing: "+card.name);
            changes.Add(card.name+" title: "+title.fontSizeMax+" -> 47, Regular");title.fontSizeMax=47;title.fontSizeMin=34;title.fontSize=47;title.fontStyle=FontStyles.Normal;title.fontWeight=FontWeight.Regular;
            title.rectTransform.anchorMin=new Vector2(.015f,.84f);title.rectTransform.anchorMax=new Vector2(.985f,.98f);title.rectTransform.offsetMin=title.rectTransform.offsetMax=Vector2.zero;
        }
        foreach(var view in bank.dialogs.Where(v=>v.id=="LegionEnhancements"||v.id=="LegionCommandLibrary"))
        {
            foreach(var row in view.root.GetComponentsInChildren<Ui55ResearchRow>(true))
            {
                changes.Add(view.id+"/"+row.itemId+": description "+row.description.fontSizeMax+" -> 34; effect "+row.effect.fontSizeMax+" -> 31");
                SetSize(row.description,34,28);SetSize(row.effect,31,26);
                At(row.description.rectTransform,.32f,.425f,.425f,.285f);At(row.effect.rectTransform,.32f,.27f,.425f,.145f);
            }
            var layout=view.root.GetComponentInChildren<Ui55ResearchLayout>(true);layout.minimum=286;layout.maximum=396;
            var details=view.root.GetComponentInChildren<Ui55Details>(true);if(details!=null)SetSize(details.body,36,28);
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllLines(output+"changes.txt",changes);File.WriteAllText(output+"applied.txt","Supply shop titles and black body text in enhancement/command research only.");
        UiSceneMigration.RenderBoundPages();CopyPreviews("After");
    }
    static void SetSize(TMP_Text t,float max,float min){t.enableAutoSizing=true;t.fontSize=t.fontSizeMax=max;t.fontSizeMin=min;}
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;}
    static void CopyPreviews(string phase)
    {
        foreach(string size in new[]{"540x960","360x800"})foreach(string name in new[]{"supply","ShowEnhancements","ShowCommands"})
        {
            string dest="Development/Typography62/"+phase+"/"+size;Directory.CreateDirectory(dest);
            foreach(string ext in new[]{".png","-overflow.txt"})File.Copy("Development/UiSceneMigration/"+size+"/"+name+ext,dest+"/"+name+ext,true);
        }
    }
    public static void Finish()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/LegionBase.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity",OpenSceneMode.Additive);
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
        foreach(var card in bank.pages.Single(p=>p.id=="Supply").root.GetComponentsInChildren<RectTransform>(true).Where(r=>r.name.StartsWith("ShopItem")))
        {
            var title=card.Cast<Transform>().Select(t=>t.GetComponent<TMP_Text>()).First(t=>t!=null);title.fontSize=title.fontSizeMax=52;title.fontSizeMin=36;title.characterWidthAdjustment=0;title.fontStyle=FontStyles.Normal;title.fontWeight=FontWeight.Regular;
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name!="supply")return;var scroll=ui.Root.GetComponentsInChildren<UnityEngine.UI.ScrollRect>().First();float old=scroll.verticalNormalizedPosition;scroll.verticalNormalizedPosition=0;Canvas.ForceUpdateCanvases();
                typeof(UiSceneMigration).GetMethod("Capture",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,new object[]{ui,"supply-shop"});scroll.verticalNormalizedPosition=old;
            };
            UiSceneMigration.RenderBoundPages();CopyPreviews("After");
            foreach(string size in new[]{"540x960","360x800"})foreach(string ext in new[]{".png","-overflow.txt"})File.Copy("Development/UiSceneMigration/"+size+"/supply-shop"+ext,"Development/Typography62/After/"+size+"/supply-shop"+ext,true);
        }
        finally{UiSceneMigration.ExtraPreview=null;}
    }
}
