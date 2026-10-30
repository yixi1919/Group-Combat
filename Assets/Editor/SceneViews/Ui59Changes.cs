using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static class Ui59Changes
{
    static UnityEditor.TestTools.TestRunner.Api.TestRunnerApi runner;
    public static void RunTests()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");
        runner=ScriptableObject.CreateInstance<UnityEditor.TestTools.TestRunner.Api.TestRunnerApi>();runner.RegisterCallbacks(new Results());runner.Execute(new UnityEditor.TestTools.TestRunner.Api.ExecutionSettings(new UnityEditor.TestTools.TestRunner.Api.Filter{testMode=UnityEditor.TestTools.TestRunner.Api.TestMode.EditMode}));
    }
    sealed class Results:UnityEditor.TestTools.TestRunner.Api.ICallbacks
    {
        public void RunStarted(UnityEditor.TestTools.TestRunner.Api.ITestAdaptor test){File.WriteAllText("Development/Ui59/test-failures.txt","");}
        public void TestStarted(UnityEditor.TestTools.TestRunner.Api.ITestAdaptor test){}
        public void TestFinished(UnityEditor.TestTools.TestRunner.Api.ITestResultAdaptor result){if(result.TestStatus==UnityEditor.TestTools.TestRunner.Api.TestStatus.Failed)File.AppendAllText("Development/Ui59/test-failures.txt",result.Test.FullName+"\n"+result.Message+"\n"+result.StackTrace+"\n");}
        public void RunFinished(UnityEditor.TestTools.TestRunner.Api.ITestResultAdaptor result)
        {
            File.WriteAllText("Development/Ui59/test-results.json","{\"passed\":"+result.PassCount+",\"failed\":"+result.FailCount+",\"skipped\":"+result.SkipCount+"}");
            var save=typeof(UnityEditor.TestTools.TestRunner.Api.TestRunnerApi).GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static).FirstOrDefault(m=>m.Name=="SaveResultToFile"&&m.GetParameters().Length==2);if(save!=null)save.Invoke(null,new object[]{result,"Development/Ui59/editmode-final.xml"});
            EditorApplication.delayCall+=()=>EditorApplication.Exit(result.FailCount==0?0:1);
        }
    }
    public static void ApplyAndVerify()
    {
        Directory.CreateDirectory("Development/Ui59");var shader=Shader.Find("Legion/UI/MutedShop");if(shader==null)throw new System.Exception("Muted shop shader not found");
        const string path="Assets/Resources/Art/Ui59/MutedShop.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(material==null){material=new Material(shader);AssetDatabase.CreateAsset(material,path);}material.SetFloat("_Saturation",.08f);material.SetColor("_Color",new Color(.96f,.97f,.98f,1));EditorUtility.SetDirty(material);
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity");var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var root=bank.dialogs.Single(v=>v.id=="BattleShop").root;var theme=root.GetComponent<Ui59ShopTheme>()??root.gameObject.AddComponent<Ui59ShopTheme>();theme.imageMaterial=material;foreach(var image in root.GetComponentsInChildren<Image>(true))image.material=material;
        bool active=root.gameObject.activeSelf;root.gameObject.SetActive(true);theme.Refresh();root.gameObject.SetActive(active);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        UiSceneMigration.RenderBoundPages();foreach(var size in new[]{"540x960","360x800"}){File.Copy("Development/UiSceneMigration/"+size+"/choice-0.png","Development/Ui59/shop-"+size+".png",true);File.Copy("Development/UiSceneMigration/"+size+"/shop-states.png","Development/Ui59/shop-states-"+size+".png",true);}
        LegionBlackContourArt.BuildWindows();File.Copy("Development/Verification12/build-result.json","Development/Ui59/build-result.json",true);
    }
}
