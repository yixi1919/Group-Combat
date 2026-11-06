using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Legion;
using UnityEditor;
using UnityEngine;

/// <summary>Read-only combat worlds. Resources and ScriptableObjects are loaded on the editor thread.</summary>
[InitializeOnLoad]
public static class Release95ParallelSweep
{
    [Serializable]class Report{public string note="Every chapter finale and key transitions; seed 9501, gameplay step 0.05s, bot collects safe nearby XP and avoids close enemies/warnings, no ads/commands; CampaignProgression reference levels/armor/technology/initial recruits, one-star units. Not a human win-rate.";public List<Release95Validation.Row> rows=new List<Release95Validation.Row>();}
    static readonly int[] stages={0,1,2,3,7,8,15,23,31,39,47,55,63,71,79};
    static Report report;static int next;static LegionConfigRepository config;
    static volatile bool cancelled;
    static readonly Task<Release95Validation.Row>[] tasks=new Task<Release95Validation.Row>[4];
    static Release95ParallelSweep(){EditorApplication.update+=Poll;}
    public static void Start()
    {
        if(report!=null)throw new InvalidOperationException("Sweep already running");
        config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));report=File.Exists("Development/Release95/battle-sweep-simulation.json")?JsonUtility.FromJson<Report>(File.ReadAllText("Development/Release95/battle-sweep-simulation.json")):new Report();next=0;
        cancelled=false;
        File.WriteAllText("Development/Release95/battle-sweep-status.txt","Running");
    }
    public static void Stop(){cancelled=true;report=null;}
    static void Poll()
    {
        if(report==null||EditorApplication.isCompiling)return;
        for(int i=0;i<tasks.Length;i++)
        {
            if(tasks[i]!=null)
            {
                if(!tasks[i].IsCompleted)continue;
                if(tasks[i].IsFaulted){File.WriteAllText("Development/Release95/battle-sweep-error.txt",tasks[i].Exception.ToString());report=null;return;}
                report.rows.Add(tasks[i].Result);tasks[i]=null;
                report.rows.Sort((a,b)=>a.stage.CompareTo(b.stage));File.WriteAllText("Development/Release95/battle-sweep-simulation.json",JsonUtility.ToJson(report,true));File.WriteAllText("Development/Release95/battle-sweep-status.txt",report.rows.Count+"/"+stages.Length);
            }
            while(next<stages.Length&&report.rows.Any(r=>r.stage==stages[next]+1))next++;
            if(next<stages.Length)
            {
                int stage=stages[next++];var p=new LegionProfile();CampaignProgression.ApplyRecommended(p,stage);
                var w=new CombatWorld(config,p,stage,9501);w.StartRun();
                tasks[i]=Task.Run(()=>Run(w,stage));
            }
        }
        if(next==stages.Length&&tasks.All(t=>t==null)){File.WriteAllText("Development/Release95/battle-sweep-status.txt","Completed "+stages.Length);report=null;}
    }
    static Release95Validation.Row Run(CombatWorld w,int stage)
    {
        var row=new Release95Validation.Row{stage=stage+1,level=CampaignProgression.RecommendedLevel(stage),seed=9501,stepSeconds=CombatWorld.TickInterval};
        while(!cancelled&&w.Result==null&&w.GameTime<1000&&row.steps<40000)
        {row.steps++;if(w.IsChoosing)Release95Validation.Choose(w);else{if(row.ticks%6==0)Release95Validation.MoveBot(w);w.Tick();row.ticks++;}}
        row.finished=w.Result!=null;row.victory=w.Result!=null&&w.Result.victory;row.seconds=w.GameTime;row.allies=w.AllyCount;row.kills=w.Result==null?0:w.Result.kills;row.reason=w.Result==null?"simulation timeout":w.Result.reason;return row;
    }
}
