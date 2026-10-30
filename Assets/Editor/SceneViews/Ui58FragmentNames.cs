using System;
using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class Ui58FragmentNames
{
    public static void ApplyAndVerify()
    {
        Directory.CreateDirectory("Development/Ui58");var scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var supply=bank.pages.Single(p=>p.id=="Supply").root;int changed=0;
        foreach(var text in supply.GetComponentsInChildren<TMP_Text>(true))
        {
            bool shop=false;for(var parent=text.transform.parent;parent!=null&&parent!=supply;parent=parent.parent)if(parent.name.StartsWith("ShopItem",StringComparison.Ordinal)){shop=true;break;}
            if(shop&&text.text.EndsWith("碎片",StringComparison.Ordinal)){text.text=text.text.Substring(0,text.text.Length-2)+"（碎片）";changed++;}
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);UiSceneMigration.RenderBoundPages();
        File.WriteAllText("Development/Ui58/applied.txt","Shop fragment names use full-width parentheses for unit, command and enhancement fragments. Updated scene labels: "+changed);
        foreach(var size in new[]{"540x960","360x800"})File.Copy("Development/UiSceneMigration/"+size+"/supply.png","Development/Ui58/supply-"+size+".png",true);
        LegionBlackContourArt.BuildWindows();File.Copy("Development/Verification12/build-result.json","Development/Ui58/build-result.json",true);
    }
}
