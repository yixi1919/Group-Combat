using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

// Re-register after Play Mode domain reload so the final report is retained.
[InitializeOnLoad]
public static class Shop61PlayValidation
{
    const string Key="Shop61.PlayValidation";
    static TestRunnerApi api;
    static string Output=>SessionState.GetString("Shop61.PlayOutput","Development/Shop61");
    static Shop61PlayValidation(){api=ScriptableObject.CreateInstance<TestRunnerApi>();api.RegisterCallbacks(new Results());}
    public static void RetestDeath69(){SessionState.SetString("Shop61.PlayOutput","Development/Death69/Retest");Start(new[]{"LegionIntegrationTests.DeathBurstAIsBoundToActualSmallEnemyDeathsAndFreezesWithPause"});}
    public static void RunDeath69(){SessionState.SetString("Shop61.PlayOutput","Development/Death69");Start(new[]{"LegionIntegrationTests.DeathBurstAIsBoundToActualSmallEnemyDeathsAndFreezesWithPause","LegionIntegrationTests.TeachingEnemiesRenderTheirActualSpritesWarningFogAndPausedSlowProjectile"});}
    public static void RetestBattle68(){SessionState.SetString("Shop61.PlayOutput","Development/Battle68/Retest");Start(new[]{"LegionIntegrationTests.ChoiceGuardProtectsFirstPointTwoSecondsAndWaitsForRelease","LegionIntegrationTests.FusionPreviewAndRedCloseButtonAgreeWithActualSelectionAndEnemyDamageCreatesNumbers"});}
    public static void RunBattle68(){SessionState.SetString("Shop61.PlayOutput","Development/Battle68");Start(null);}
    public static void RunBalance67(){SessionState.SetString("Shop61.PlayOutput","Development/Balance67");Start(null);}
    public static void RunEnemies66(){SessionState.SetString("Shop61.PlayOutput","Development/Enemies66");Start(null);}
    public static void Run(){SessionState.SetString("Shop61.PlayOutput","Development/Shop61");Start(null);}
    public static void RunHud64(){SessionState.SetString("Shop61.PlayOutput","Development/Hud64");Start(new[]{"LegionIntegrationTests.CommandDeckShowsOnlyUnlockedPortraitCardsInOneRow","LegionIntegrationTests.SceneEntryAimAndManualPauseReleaseTheirOwners"});}
    public static void RunHud(){SessionState.SetString("Shop61.PlayOutput","Development/Hud63");Start(new[]{"LegionIntegrationTests.CommandDeckShowsOnlyUnlockedPortraitCardsInOneRow","LegionIntegrationTests.SceneEntryAimAndManualPauseReleaseTheirOwners"});}
    static void Start(string[] names){Directory.CreateDirectory(Output);File.WriteAllText(Output+"/playmode-failures.txt","");SessionState.SetBool(Key,true);api.Execute(new ExecutionSettings(new Filter{testMode=TestMode.PlayMode,testNames=names}));}
    sealed class Results:ICallbacks
    {
        public void RunStarted(ITestAdaptor t){}
        public void TestStarted(ITestAdaptor t){}
        public void TestFinished(ITestResultAdaptor r){if(SessionState.GetBool(Key,false)&&r.TestStatus==TestStatus.Failed)File.AppendAllText(Output+"/playmode-failures.txt",r.Test.FullName+"\n"+r.Message+"\n"+r.StackTrace+"\n");}
        public void RunFinished(ITestResultAdaptor r)
        {
            if(!SessionState.GetBool(Key,false))return;
            File.WriteAllText(Output+"/playmode-results.json","{\"passed\":"+r.PassCount+",\"failed\":"+r.FailCount+",\"skipped\":"+r.SkipCount+"}");SessionState.SetBool(Key,false);
        }
    }
}
