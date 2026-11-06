using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEditor.TestTools.TestRunner.Api;

// Local file jobs for this art pass. No network listener and no arbitrary-code execution.
[InitializeOnLoad]
public static class LegionArt09Job
{
    private const string Request="Temp/legion-art09-request.json",Output="Development/Verification39";
    [Serializable]private class Job{public string action;}
    [Serializable]private class Result{public bool success;public string action,message;}
    private static double nextPoll;private static bool busy;
    static LegionArt09Job(){EditorApplication.update+=Poll;}
    private static void Poll()
    {
        if(EditorApplication.timeSinceStartup<nextPoll||busy||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;
        nextPoll=EditorApplication.timeSinceStartup+.5;if(!File.Exists(Request))return;
        string action="unknown";busy=true;
        try
        {
            action=JsonUtility.FromJson<Job>(File.ReadAllText(Request)).action;File.Delete(Request);Directory.CreateDirectory(Output);
            switch(action)
            {
                case "ping":break;
                case "release95sample":Release95Validation.Start(false);break;
                case "release95snapshot":Release95Validation.Snapshot();break;
                case "release95audio":Release95Validation.ImportAudio();break;
                case "release95preview":Release95Validation.PreviewVariants();break;
                case "release95codex":Release95CodexPages.Apply();break;
                case "release95codexpreview":Codex56Verification.Render(360,800);break;
                case "release95all":Release95Validation.Start(true);break;
                case "release95sweep":Release95ParallelSweep.Start();break;
                case "release95stop":Release95ParallelSweep.Stop();break;
                case "release95import":LegionBalanceWorkbook.ImportDefault();ChapterSpawnWorkbook.Reimport();break;
                case "release95tests":var r95=ScriptableObject.CreateInstance<TestRunnerApi>();r95.RegisterCallbacks(new TestResults());r95.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,groupNames=new[]{"Release95Tests"}}));break;
                case "release95regression":var rr95=ScriptableObject.CreateInstance<TestRunnerApi>();rr95.RegisterCallbacks(new TestResults());rr95.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,groupNames=new[]{"Release95Tests","CampaignChapterTests","Economy72Tests","Progression75Tests","Boss82Tests","SceneUiPersistenceTests","Experience90Tests"}}));break;
                case "mobile93tests":var check93=ScriptableObject.CreateInstance<TestRunnerApi>();check93.RegisterCallbacks(new TestResults());check93.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,groupNames=new[]{"Mobile93Tests","Mobile94Tests","PhoneLayoutTests"}}));break;
                case "death69animation":Death69Upgrade.AnimationPreview();break;
                case "death69":Death69Upgrade.Import();break;
                case "death69tests":var d69=ScriptableObject.CreateInstance<TestRunnerApi>();d69.RegisterCallbacks(new TestResults());d69.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,groupNames=new[]{"Death69Tests","Combat17Tests","UnitMotionViewTests"}}));break;
                case "death69retest":Shop61PlayValidation.RetestDeath69();break;
                case "death69play":Shop61PlayValidation.RunDeath69();break;
                case "battle68preview":Battle68Preview.Render();break;
                case "battle68retest":Shop61PlayValidation.RetestBattle68();break;
                case "battle68tests":Shop61PlayValidation.RunBattle68();break;
                case "battle68edit":var b68=ScriptableObject.CreateInstance<TestRunnerApi>();b68.RegisterCallbacks(new TestResults());b68.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,groupNames=new[]{"Battle68Tests"}}));break;
                case "battle68":Battle68Upgrade.Apply();break;
                case "balance67tests":Shop61PlayValidation.RunBalance67();break;
                case "balance67":Balance67.Apply();break;
                case "enemies66audit":Enemies66Audit.RunAll();break;
                case "enemies66preview":Enemies66Preview.Render();break;
                case "enemies66":Enemies66Upgrade.Apply();break;
                case "enemies66tests":Shop61PlayValidation.RunEnemies66();break;
                case "hud64":Hud64.Apply();break;
                case "hud64tests":Shop61PlayValidation.RunHud64();break;
                case "hud63finish":Hud63.Finish();break;
                case "hud63tests":Shop61PlayValidation.RunHud();break;
                case "hud63":Hud63.Apply();break;
                case "hud63preview":Hud63.Render();break;
                case "typography62finish":Typography62.Finish();break;
                case "typography62":Typography62.Apply();break;
                case "shop61testreport":Shop61TestReport.ReadLast();break;
                case "shop61playtests":Shop61PlayValidation.Run();break;
                case "shop61finish":Shop61Upgrade.Finish();break;
                case "shop61refine":Shop61Upgrade.Refine();break;
                case "shop61preview":Shop61Preview.Render();break;
                case "sceneui":UiSceneMigration.Bake();break;
                case "sceneuicheck":UiSceneMigration.ValidateBindings();break;
                case "sceneuipreview":UiSceneMigration.RenderBoundPages();break;
                case "font51":Research51Font.Build();break;
                case "tests39":var check39=ScriptableObject.CreateInstance<TestRunnerApi>();check39.RegisterCallbacks(new TestResults());check39.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,groupNames=new[]{"Ui39PageTests"}}));break;
                case "exit":AssetDatabase.SaveAssets();EditorApplication.delayCall+=()=>EditorApplication.Exit(0);break;
                case "tests37":var check37=ScriptableObject.CreateInstance<TestRunnerApi>();check37.RegisterCallbacks(new TestResults());check37.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,groupNames=new[]{"SpawnAndObstacle37Tests","WorkbookEnemyPipelineTests","ResearchCommand046Tests"}}));break;
                case "spawn37":ChapterSpawnWorkbook.Reimport();Obstacle37Preview.Render();break;
                case "ui39phone":LegionUi09Preview.RenderPhone();break;
                case "ui39":Ui39Art.Build();LegionUi09Preview.Render();break;
                case "ui20":Ui20Art.Build();LegionUi09Preview.Render();break;
                case "tests19":var check=ScriptableObject.CreateInstance<TestRunnerApi>();check.RegisterCallbacks(new TestResults());check.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,groupNames=new[]{"Shop16Tests","BattleShopTests","MedicAndOpening049Tests","LevelChoiceRegressionTests"}}));break;
                case "health18":Health18Preview.Render();break;
                case "vfx16":Combat17Preview.Render();break;
                case "art17":Combat16Art.Import();break;
                case "balance16":Combat16Art.Import();LegionProjectBuilder.BuildBalanceOnly();break;
                case "warnings":Ui15Art.SaveBuildWarnings();break;
                case "phone":LegionEnemyMicroPhonePreview.Render();break;
                case "refresh":AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);break;
                case "preview":Ui15Art.BuildAndPreview();break;
                case "ui":LegionUi09Preview.Render();break;
                case "world":LegionBlackContourArt.RenderPreview(Resources.Load<Legion.LegionGameConfig>("Legion/GameConfig"),true,Output,true);break;
                case "build":LegionBlackContourArt.BuildWindows();File.Copy("Development/Verification12/build-result.json",Output+"/build-result.json",true);break;
                case "tests":var api=ScriptableObject.CreateInstance<TestRunnerApi>();api.RegisterCallbacks(new TestResults());api.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode}));break;
                default:throw new InvalidOperationException("Unknown local art job");
            }
            File.WriteAllText(Output+"/job-"+action+".json",JsonUtility.ToJson(new Result{success=true,action=action,message="Completed"},true));
        }
        catch(Exception e){File.WriteAllText(Output+"/job-"+action+".json",JsonUtility.ToJson(new Result{success=false,action=action,message=e.ToString()},true));Debug.LogException(e);}
        finally{busy=false;}
    }
    private sealed class TestResults:ICallbacks
    {
        public void RunStarted(ITestAdaptor test){File.WriteAllText(Output+"/test-failures.txt","");}
        public void TestStarted(ITestAdaptor test){File.WriteAllText(Output+"/current-test.txt",test.FullName);}
        public void TestFinished(ITestResultAdaptor result){if(result.TestStatus==TestStatus.Failed)File.AppendAllText(Output+"/test-failures.txt",result.Test.FullName+"\n"+result.Message+"\n"+result.StackTrace+"\n");}
        public void RunFinished(ITestResultAdaptor result){File.WriteAllText(Output+"/tests.json","{\"passed\":"+result.PassCount+",\"failed\":"+result.FailCount+",\"skipped\":"+result.SkipCount+",\"result\":\""+result.TestStatus+"\"}");}
    }
}








