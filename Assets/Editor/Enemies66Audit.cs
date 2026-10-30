using System;
using System.IO;
using System.Linq;
using Legion;
using UnityEngine;
public static class Enemies66Audit
{
    [Serializable]class Run{public int stage,kills,allies,peak,lanternPeak,mushroomPeak;public float seconds;public string outcome;public int[] spawned=new int[4];}
    [Serializable]class Report{public Run[] runs;}
    public static void RunAll()
    {
        var repo=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var report=new Report{runs=new Run[8]};
        for(int stage=0;stage<8;stage++)
        {
            var row=new Run{stage=stage+1};report.runs[stage]=row;var w=new CombatWorld(repo,new LegionProfile(),stage,(uint)(6600+stage));
            w.Spawned+=u=>{int i=(int)u.definition.kind-(int)UnitKind.SoftLarva;if(i>=0&&i<4)row.spawned[i]++;};w.StartRun();
            for(int step=0;step<20000&&w.GameTime<300&&w.Outcome==BattleOutcome.Running;step++)
            {
                if(w.IsChoosing)
                {
                    if(w.Cards.PendingRecruit!=null){for(int i=0;i<6;i++)if(w.Cards.ChooseRecruitUnit(i,w.Cards.PendingRecruit.instanceId))break;if(w.Cards.PendingRecruit!=null)throw new InvalidOperationException("Unresolved recruit");}
                    else if(w.IsShopping){bool bought=false;for(int i=0;i<3;i++)if(w.Cards.CanPurchase(i)){w.Cards.Choose(i);bought=true;break;}if(!bought)w.LeaveShop();}
                    else{bool chosen=false;for(int i=0;i<3;i++)if(w.Cards.Choose(i)){chosen=true;break;}if(!chosen)w.CompleteChoice();}
                    continue;
                }
                // First two stages measure forgiving stationary play; later stages use a simple circular walk.
                if(stage>=2)w.SetMoveInput(new Vector2(Mathf.Cos(w.GameTime*.17f),Mathf.Sin(w.GameTime*.17f))*.7f);
                w.Tick();row.lanternPeak=Math.Max(row.lanternPeak,w.Count(UnitKind.Lantern));row.mushroomPeak=Math.Max(row.mushroomPeak,w.Count(UnitKind.SporeMushroom));
            }
            row.seconds=w.GameTime;row.kills=w.Kills;row.allies=w.AllyCount;row.peak=w.PeakEntities;row.outcome=w.Outcome.ToString();
        }
        Directory.CreateDirectory("Development/Enemies66");File.WriteAllText("Development/Enemies66/simulation.json",JsonUtility.ToJson(report,true));
    }
}
