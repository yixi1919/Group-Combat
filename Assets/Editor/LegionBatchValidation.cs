using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
public static class LegionBatchValidation
{
    public static void BuildContent()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        LegionProjectBuilder.Build();
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Bootstrap.unity");PlayerSettings.bundleVersion="0.4.0";
        EditorSettings.enterPlayModeOptionsEnabled=false;AssetDatabase.SaveAssets();
    }
    public static void BuildWindows()
    {
        EditorSettings.enterPlayModeOptionsEnabled=false;PlayerSettings.SetPreloadedAssets(new[]{AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/InputSystem_Actions.inputactions")});AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Bootstrap.unity","Assets/Scenes/LegionBase.unity","Assets/Scenes/GamePlay.unity"},locationPathName="Builds/Windows/LegionSurvivors.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development|BuildOptions.CompressWithLz4|BuildOptions.DetailedBuildReport});
        File.WriteAllText("Development/Verification10/build-result.json",UnityEngine.JsonUtility.ToJson(new BuildSummaryData{result=report.summary.result.ToString(),errors=(int)report.summary.totalErrors,warnings=(int)report.summary.totalWarnings,bytes=(long)report.summary.totalSize},true));
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed");
    }
    public static void InspectLastBuild()
    {
        var saved=UnityEditorInternal.InternalEditorUtility.LoadSerializedFileAndForget("Library/LastBuild.buildreport");BuildReport report=null;foreach(var item in saved)if(item is BuildReport found)report=found;var messages=new System.Collections.Generic.List<string>();
        if(report!=null)foreach(var step in report.steps)foreach(var message in step.messages)if(message.type==UnityEngine.LogType.Warning||message.type==UnityEngine.LogType.Error)messages.Add(step.name+": "+message.content);
        File.WriteAllText("Development/Verification10/build-messages.txt",string.Join("\n",messages));
    }
    [Serializable]private sealed class BuildSummaryData{public string result;public int errors,warnings;public long bytes;}
}
