using System;
using System.IO;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;

public sealed class Release95Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    GameObject go;GameBootstrap previous,boot;LegionMetaService meta;LegionProfile profile;
    static void Set(object target,string name,object value)=>target.GetType().GetProperty(name,F).GetSetMethod(true).Invoke(target,new[]{value});
    [SetUp]public void Setup()
    {
        previous=GameBootstrap.Instance;go=new GameObject("Release95 test context");go.SetActive(false);boot=go.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",F).GetSetMethod(true).Invoke(null,new object[]{boot});
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));Set(boot,"LegionConfig",config);meta=go.AddComponent<LegionMetaService>();profile=new LegionProfile();ProgressionRules.EnsureFields(profile);Set(meta,"Profile",profile);Set(meta,"IsReadOnly",true);typeof(LegionMetaService).GetField("config",F).SetValue(meta,config.Data);Set(boot,"LegionMeta",meta);meta.RefreshDay(DateTime.UtcNow);
    }
    [TearDown]public void Teardown(){UnityEngine.Object.DestroyImmediate(go);typeof(GameBootstrap).GetProperty("Instance",F).GetSetMethod(true).Invoke(null,new object[]{previous});}
    [Test]public void DuplicateSettlementPreservesReceiptAndDoesNotGiveRewardsTwice()
    {var run=new RunResult{runId="duplicate",stageIndex=0,time=180,victory=true};Assert.True(meta.ClaimRun(run));int coins=profile.coins,boxes=profile.blindBoxes;var receipt=meta.LastReward;Assert.False(meta.ClaimRun(run));Assert.AreSame(receipt,meta.LastReward);Assert.AreEqual(coins,profile.coins);Assert.AreEqual(boxes,profile.blindBoxes);Assert.True(profile.IsStageUnlocked(1));}
    [Test]public void StageChestAndDailySupplyAreIdempotent()
    {meta.ClaimRun(new RunResult{runId="chest",stageIndex=0,time=180,victory=true});Assert.True(meta.ClaimStageChest(0));int diamonds=profile.diamonds;Assert.False(meta.ClaimStageChest(0));Assert.AreEqual(diamonds,profile.diamonds);Assert.True(meta.DailySupplyStep(0));int coins=profile.coins;Assert.False(meta.DailySupplyStep(0));Assert.AreEqual(coins,profile.coins);}
    [Test]public void InvalidResultsNeverChangeWalletOrReceipt()
    {int before=profile.coins;Assert.False(meta.ClaimRun(null));foreach(int index in new[]{-1,80})Assert.False(meta.ClaimRun(new RunResult{runId="bad",stageIndex=index}));Assert.False(meta.ClaimRun(new RunResult{runId="nan",time=float.NaN}));Assert.False(meta.ClaimRun(new RunResult{runId="negative",bonusCoins=-1}));Assert.AreEqual(before,profile.coins);Assert.False(meta.UpgradeStar(-1));Assert.False(meta.UpgradeStar(7));}
    [Test]public void ValidChecksumButInvalidPayloadRecoversBackupAndPreservesItDuringRepair()
    {
        string dir=Path.Combine(Path.GetTempPath(),"legion95-"+Guid.NewGuid().ToString("N")),path=Path.Combine(dir,"profile.json");
        try{var p=new LegionProfile{coins=75};AtomicJsonStore.Write(path,p);p.coins=-1;AtomicJsonStore.Write(path,p);Assert.True(AtomicJsonStore.TryRead(path,out LegionProfile recovered,out bool backup,LegionMetaService.PrepareLoadedProfile));Assert.True(backup);Assert.AreEqual(75,recovered.coins);AtomicJsonStore.Write(path,recovered,LegionMetaService.IsValid);File.WriteAllText(path,"broken");Assert.True(AtomicJsonStore.TryRead(path,out recovered,out backup,LegionMetaService.PrepareLoadedProfile));Assert.AreEqual(75,recovered.coins);}finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}
    }
    [Test]public void FutureSchemaAndNaNCameraAreRejected()
    {Assert.False(LegionMetaService.PrepareLoadedProfile(new LegionProfile{schemaVersion=99}));Assert.False(LegionMetaService.IsValid(new LegionProfile{cameraSize=float.NaN}));}
    [Test]public void InterruptedAdmissionRefundsOnceAndRestoresChallengeEntry()
    {var p=new LegionProfile{stamina=85,pendingAdmissionCost=15,pendingAdmissionChallenge=true,pendingAdmissionDay="20261105",challengeDay="20261105"};Assert.True(LegionMetaService.RecoverInterruptedAdmission(p));Assert.AreEqual(100,p.stamina);Assert.AreEqual("",p.challengeDay);Assert.False(LegionMetaService.RecoverInterruptedAdmission(p));Assert.AreEqual(100,p.stamina);}
    [Test]public void UnitUpgradeChargesDisplayedPriceAndHealingGrowsWithLevel()
    {
        var c=Resources.Load<LegionGameConfig>("Legion/GameConfig");int price=c.levelCosts[0];profile.coins=price;Assert.True(meta.UpgradeUnit(0));Assert.AreEqual(0,profile.coins);Assert.AreEqual(2,profile.levels[0]);
        var p=new LegionProfile();var w=new CombatWorld(new LegionConfigRepository(c),p,0,95);var medic=w.Spawn(w.Config.Unit("U05"),Vector2.zero);float healing=medic.healing,hp=medic.maxHp;p.levels[4]=4;StatResolver.Resolve(medic,w.Build,p,1,0);Assert.Greater(medic.healing,healing);Assert.Greater(medic.maxHp,hp);
    }
    [Test]public void ReplayVictoryGivesPredictableDiamondsWithoutReopeningChest()
    {meta.ClaimRun(new RunResult{runId="first",stageIndex=0,time=180,victory=true});meta.ClaimStageChest(0);int before=profile.diamonds;var r=new RunResult{runId="repeat",stageIndex=0,time=180,victory=true};Assert.True(meta.ClaimRun(r));Assert.AreEqual(CampaignProgression.ReplayDiamonds(0),r.diamondsAwarded);Assert.AreEqual(before+r.diamondsAwarded,profile.diamonds);Assert.False(meta.ClaimStageChest(0));}
    [Test]public void EveryChapterHasValidContinuousSchedulesAndTwoNewVariantsAfterChapterOne()
    {
        var c=Resources.Load<LegionGameConfig>("Legion/GameConfig");int lastTarget=-1;
        for(int i=0;i<80;i++)
        {
            var schedule=ChapterSpawnData.Load(i).stages[i%8];float end=0;var seen=new System.Collections.Generic.HashSet<string>();
            foreach(var wave in schedule.windows){Assert.AreEqual(end,wave.start,.001f);Assert.Greater(wave.end,wave.start);end=wave.end;float total=0;for(int j=0;j<wave.enemyIds.Length;j++){Assert.NotNull(Array.Find(c.units,u=>u.id==wave.enemyIds[j]));Assert.GreaterOrEqual(wave.ratios[j],0);total+=wave.ratios[j];if(wave.ratios[j]>0)seen.Add(wave.enemyIds[j]);}Assert.Greater(total,0);}
            Assert.AreEqual(600,end);if(i>=8){int first=11+(i/8-1)*2;Assert.True(seen.Contains("E"+first));Assert.True(seen.Contains("E"+(first+1)));}
            int target=CampaignProgression.TargetUpgrades(i);Assert.GreaterOrEqual(target,lastTarget);lastTarget=target;
            var p=new LegionProfile();CampaignProgression.ApplyRecommended(p,i);Assert.True(LegionMetaService.IsValid(p));
        }
        Assert.AreEqual(174,lastTarget);
    }
    [Test]public void AllSfxHaveAudioAndSafeBoundaries()
    {foreach(Sfx id in Enum.GetValues(typeof(Sfx))){var clip=Resources.Load<AudioClip>("Legion/Audio/Sfx/"+id);Assert.NotNull(clip,id.ToString());Assert.AreEqual(1,clip.channels);Assert.Greater(clip.length,.03f);var samples=new float[clip.samples];Assert.True(clip.GetData(samples,0));Assert.Less(Mathf.Abs(samples[0]),.001f);Assert.Less(Mathf.Abs(samples[samples.Length-1]),.01f);foreach(float v in samples)Assert.Less(Mathf.Abs(v),.99f);}}
    [Test]public void EmptyRegularEnemyPoolCannotWinWhileFinalBossIsAlive()
    {
        var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),2,95);w.StartRun();
        typeof(CombatWorld).GetField("clock",F).SetValue(w,(double)CombatWorld.StageDuration(2)+1);w.Tick();
        UnitRuntime boss=null;foreach(var u in w.Entities)if(u.Alive&&u.IsBoss)boss=u;Assert.NotNull(boss);Assert.AreEqual(0,w.EnemyCount);Assert.AreEqual(BattleOutcome.Running,w.Outcome);Assert.IsNull(w.Result);
        boss.hp=0;w.Tick();Assert.NotNull(w.Result);Assert.True(w.Result.victory);
    }
}
