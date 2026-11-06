using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class Release95Validation
{
    [Serializable]public class Row{public int stage,level,seed,ticks,steps;public bool victory,finished;public float seconds,stepSeconds;public int allies,kills;public string reason;}
    [Serializable]class Report{public string note="Stationary bot, seed 9501, no commands/ads, original gameplay tick 0.05s. Trend check, not measured human win-rate.";public List<Row> rows=new List<Row>();}
    static Report report;static CombatWorld world;static int cursor;static bool full;static double nextHeartbeat;
    static int[] sample={0,0,0,2,2,2,7,8,15,23,31,39,47,55,63,71,79,79};
    static int[] modes={0,1,2,0,1,2,1,1,1,1,1,1,1,1,1,1,1,0};
    static Release95Validation(){EditorApplication.update+=Step;}
    public static void ImportAudio(){foreach(var path in Directory.GetFiles("Assets/Resources/Legion/Audio/Sfx","*.wav"))AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);}
    public static void Snapshot()
    {
        var c=Resources.Load<LegionGameConfig>("Legion/GameConfig");
        File.WriteAllText("Development/Release95/current-assets.json","{\"units\":["+string.Join(",",c.units.Select(u=>JsonUtility.ToJson(u)))+"],\"cards\":["+string.Join(",",c.cards.Select(u=>JsonUtility.ToJson(u)))+"],\"stages\":["+string.Join(",",c.stages.Select(u=>JsonUtility.ToJson(u)))+"]}");
    }
    public static void Start(bool all)
    {report=new Report();world=null;cursor=0;full=all;Directory.CreateDirectory("Development/Release95");if(!all&&File.Exists("Development/Release95/simulation-partial.json")){report=JsonUtility.FromJson<Report>(File.ReadAllText("Development/Release95/simulation-partial.json"));cursor=report.rows.Count;}File.WriteAllText("Development/Release95/simulation-status.txt","Running");EditorApplication.delayCall+=Burst;}
    static void Burst(){var timer=Stopwatch.StartNew();while(report!=null&&timer.ElapsedMilliseconds<2000&&!EditorApplication.isCompiling)Step();if(report!=null)EditorApplication.delayCall+=Burst;}
    static void Step()
    {
        if(report==null||EditorApplication.isCompiling||EditorApplication.isPlaying)return;
        var timer=Stopwatch.StartNew();
        try{while(timer.ElapsedMilliseconds<100)
        {
            int count=full?80:sample.Length;
            if(cursor>=count){File.WriteAllText("Development/Release95/"+(full?"all-stages":"sample")+"-simulation.json",JsonUtility.ToJson(report,true));File.WriteAllText("Development/Release95/simulation-status.txt","Completed "+report.rows.Count);report=null;return;}
            if(world==null)
            {
                int stage=full?cursor:sample[cursor];int level=full?CampaignProgression.RecommendedLevel(stage):modes[cursor]==0?1:modes[cursor]==1?CampaignProgression.RecommendedLevel(stage):30;
                var p=new LegionProfile();for(int i=0;i<7;i++){p.levels[i]=level;p.stars[i]=1;}
                if(full||modes[cursor]==1)CampaignProgression.ApplyRecommended(p,stage);
                world=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),p,stage,9501);
                report.rows.Add(new Row{stage=stage+1,level=level,seed=9501,stepSeconds=CombatWorld.TickInterval});world.StartRun();
            }
            var row=report.rows[report.rows.Count-1];
            for(int j=0;j<120&&world.Result==null&&world.GameTime<1000&&row.steps<40000;j++)
            {
                row.steps++;
                if(world.IsChoosing)Choose(world);else{world.Tick(row.stepSeconds);row.ticks++;}
                // A bot never invokes advertisements or grants free battle money.
                if(world.IsChoosing&&row.ticks>=29999)break;
            }
            if(EditorApplication.timeSinceStartup>=nextHeartbeat){nextHeartbeat=EditorApplication.timeSinceStartup+1;File.WriteAllText("Development/Release95/simulation-live.txt","stage="+row.stage+" level="+row.level+" time="+world.GameTime+" ticks="+row.ticks+" steps="+row.steps+" choosing="+world.IsChoosing+" source="+world.Cards.Source+" pendingRecruit="+(world.Cards.PendingRecruit!=null));}
            if(world.Result!=null||world.GameTime>=1000||row.steps>=40000)
            {row.finished=world.Result!=null;row.victory=world.Result!=null&&world.Result.victory;row.seconds=world.GameTime;row.allies=world.AllyCount;row.kills=world.Result==null?0:world.Result.kills;row.reason=world.Result==null?"simulation timeout":world.Result.reason;world=null;cursor++;File.WriteAllText("Development/Release95/simulation-status.txt",cursor+"/"+count);File.WriteAllText("Development/Release95/simulation-partial.json",JsonUtility.ToJson(report,true));}
        }}catch(Exception e){File.WriteAllText("Development/Release95/simulation-error.txt",e.ToString());report=null;UnityEngine.Debug.LogException(e);}
    }
    internal static void Choose(CombatWorld w)
    {
        if(w.Cards.PendingRecruit!=null){for(int i=0;i<7;i++)if(w.Cards.CanRecruitUnit(i)){w.Cards.ChooseRecruitUnit(i,w.Cards.PendingRecruit.instanceId);return;}}
        int best=-1;float score=-999;
        for(int i=0;i<3;i++)
        {
            var o=w.Cards.Offers[i];if(o==null||!w.Cards.CanApply(o)||(w.IsShopping&&!w.Cards.CanPurchase(i)))continue;
            var category=o.definition!=null?o.definition.category:CardCategory.Upgrade;
            string required=o.definition!=null?o.definition.requiredUnit:"";
            float s=category==CardCategory.Recruit?40:category==CardCategory.Upgrade?15:5;
            if(required=="U02"||required=="U04")s+=6;if(required=="U05"&&w.Count(UnitKind.Medic)<2)s+=10;
            if(s>score){score=s;best=i;}
        }
        if(best>=0&&w.Cards.Choose(best))return;
        if(w.IsShopping){w.LeaveShop();return;}
        // Free draft fallback uses a valid slot or declines replacement.
        for(int i=0;i<3;i++)if(w.Cards.Choose(i))return;
        throw new InvalidOperationException("Bot cannot resolve draft at "+w.GameTime);
    }
    internal static void MoveBot(CombatWorld w)
    {
        float best=36;Vector2 target=w.Anchor;
        foreach(var pickup in w.ExperiencePickups)if(pickup.active){float distance=(pickup.position-w.Anchor).sqrMagnitude;if(distance>.16f&&distance<best){bool safe=true;foreach(var enemy in w.Entities)if(enemy.Alive&&enemy.IsEnemy&&(enemy.position-pickup.position).sqrMagnitude<3.24f){safe=false;break;}if(safe){best=distance;target=pickup.position;}}}
        Vector2 move=target-w.Anchor;
        foreach(var enemy in w.Entities)if(enemy.Alive&&enemy.IsEnemy&&!enemy.IsBoss&&(enemy.position-w.Anchor).sqrMagnitude<(enemy.definition.kind==UnitKind.Bomber?6.25f:2.25f)){move=w.Anchor-enemy.position;break;}
        foreach(var hazard in w.Hazards)if(hazard.active&&!hazard.executed&&hazard.geometry.Contains(w.Anchor)){move=w.Anchor-hazard.geometry.origin;if(move.sqrMagnitude<.01f)move=Vector2.right;break;}
        w.SetMoveInput(move.sqrMagnitude>.01f?move.normalized:Vector2.zero);
    }
    public static void PreviewVariants()
    {
        var scene=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1500,900,24);var texture=new Texture2D(1500,900,TextureFormat.RGB24,false);var previous=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("Variant preview camera");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.orthographic=true;camera.orthographicSize=5;camera.transform.position=Vector3.back*20;camera.backgroundColor=new Color(.04f,.06f,.1f);camera.clearFlags=CameraClearFlags.SolidColor;camera.targetTexture=rt;
            var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),8,95);
            for(int i=0;i<18;i++)
            {
                string id="E"+(11+i);var def=w.Config.Unit(id);Vector2 position=new Vector2((i%6-2.5f)*2.5f,(1-i/6)*3);
                var u=w.Spawn(def,position);var go=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(def.prefabKey),scene);var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);
                var label=new GameObject(id);UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(label,scene);label.transform.position=position+Vector2.down*.65f;var text=label.AddComponent<TextMesh>();text.text=id+"  CH"+CampaignProgression.VariantChapter(id);text.anchor=TextAnchor.MiddleCenter;text.characterSize=.12f;text.fontSize=36;text.color=Color.white;
            }
            camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,1500,900),0,0);texture.Apply();File.WriteAllBytes("Development/Release95/variants-preview.png",texture.EncodeToPNG());
        }
        finally{RenderTexture.active=previous;UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(texture);}
    }
}
