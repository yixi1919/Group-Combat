using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static class Shop61Validation
{
    static UnityEditor.TestTools.TestRunner.Api.TestRunnerApi runner;
    public static void RunTests()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");
        runner=ScriptableObject.CreateInstance<UnityEditor.TestTools.TestRunner.Api.TestRunnerApi>();runner.RegisterCallbacks(new Results());runner.Execute(new UnityEditor.TestTools.TestRunner.Api.ExecutionSettings(new UnityEditor.TestTools.TestRunner.Api.Filter{testMode=UnityEditor.TestTools.TestRunner.Api.TestMode.EditMode}));
    }
    sealed class Results:UnityEditor.TestTools.TestRunner.Api.ICallbacks
    {
        public void RunStarted(UnityEditor.TestTools.TestRunner.Api.ITestAdaptor test){File.WriteAllText("Development/Shop61/test-failures.txt","");}
        public void TestStarted(UnityEditor.TestTools.TestRunner.Api.ITestAdaptor test){}
        public void TestFinished(UnityEditor.TestTools.TestRunner.Api.ITestResultAdaptor result){if(result.TestStatus==UnityEditor.TestTools.TestRunner.Api.TestStatus.Failed)File.AppendAllText("Development/Shop61/test-failures.txt",result.Test.FullName+"\n"+result.Message+"\n"+result.StackTrace+"\n");}
        public void RunFinished(UnityEditor.TestTools.TestRunner.Api.ITestResultAdaptor result)
        {
            File.WriteAllText("Development/Shop61/test-results.json","{\"passed\":"+result.PassCount+",\"failed\":"+result.FailCount+",\"skipped\":"+result.SkipCount+"}");
            var save=typeof(UnityEditor.TestTools.TestRunner.Api.TestRunnerApi).GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static).FirstOrDefault(m=>m.Name=="SaveResultToFile"&&m.GetParameters().Length==2);if(save!=null)save.Invoke(null,new object[]{result,"Development/Shop61/editmode-final.xml"});
            EditorApplication.delayCall+=()=>EditorApplication.Exit(result.FailCount==0?0:1);
        }
    }
}