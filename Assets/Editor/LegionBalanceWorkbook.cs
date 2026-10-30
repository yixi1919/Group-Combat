using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using Legion;
using UnityEditor;
using UnityEngine;

/// <summary>Exports the actual SO values, rather than replaying legacy spreadsheet adjustments.</summary>
public static class LegionBalanceWorkbook
{
    public const string WorkbookPath="Development/Balance/军团数值平衡表.xlsx";
    [Serializable] public sealed class Snapshot
    {
        public int schemaVersion=1;public string balanceVersion,sourceHash;
        public UnitRow[] units;public CardRow[] cards;public WaveRow[] waves;public StageRow[] stages;
        public int[] levelCosts,starFragments,starCoins;public float[] starMultipliers;
    }
    [Serializable] public sealed class UnitRow
    {
        public string id,name,prefabKey,spriteKey,description;public int kind,damageType,population,aoeLimit,threat;
        public bool heavy,mechanical;public float hp,attack,interval,range,speed,armor,healing,xp,spawnTime,visualScale=1;
    }
    [Serializable] public sealed class CardRow
    {public string id,name,requiredUnit,description;public int category,weight,maxStacks,requiredCount;public bool rare;public CardEffectDefinition[] effects;}
    [Serializable] public sealed class WaveRow{public string id;public float start,end,budget;public float[] ratios;public string[] enemyIds;}
    [Serializable] public sealed class StageRow
    {public string id,name,mechanic;public int index,coins,fragments;public float multiplier,enemyHealthScale,enemyDamageScale,bossHealthScale,budgetScale,enemyDamageTakenMultiplier;}
    [MenuItem("Legion/Balance/Export Current SO Snapshot")]
    public static void ExportSnapshot()
    {
        var c=AssetDatabase.LoadAssetAtPath<LegionGameConfig>("Assets/Resources/Legion/GameConfig.asset");LegionConfigRepository.Validate(c);
        var data=new Snapshot{balanceVersion=c.balanceVersion,sourceHash=c.contentHash,levelCosts=c.levelCosts,starFragments=c.starFragments,starCoins=c.starCoins,starMultipliers=c.starMultipliers,
            units=c.units.Select(u=>new UnitRow{id=u.id,name=u.displayName,kind=(int)u.kind,visualScale=u.visualScale,damageType=(int)u.damageType,heavy=u.heavy,mechanical=u.mechanical,hp=u.hp,attack=u.attack,interval=u.interval,range=u.range,speed=u.speed,armor=u.armor,healing=u.healing,population=u.population,aoeLimit=u.aoeLimit,threat=u is EnemyDefinitionSO e?e.threat:0,xp=u is EnemyDefinitionSO x?x.experience:0,spawnTime=u is BossDefinitionSO b?b.spawnTime:0,prefabKey=u.prefabKey,spriteKey=u.spriteKey,description=u.description}).ToArray(),
            cards=c.cards.Select(x=>new CardRow{id=x.id,name=x.displayName,category=(int)x.category,rare=x.rare,weight=x.weight,maxStacks=x.maxStacks,requiredUnit=x.requiredUnit,requiredCount=x.requiredCount,description=x.description,effects=x.effects}).ToArray(),
            waves=c.waves.Select(x=>new WaveRow{id=x.id,start=x.start,end=x.end,budget=x.budget,ratios=x.ratios,enemyIds=x.enemyIds}).ToArray(),
            stages=c.stages.Select(x=>new StageRow{id=x.id,name=x.displayName,index=x.index,mechanic=x.mechanic,multiplier=x.multiplier,coins=x.coins,fragments=x.fragments,enemyHealthScale=x.enemyHealthScale,enemyDamageScale=x.enemyDamageScale,bossHealthScale=x.bossHealthScale,budgetScale=x.budgetScale,enemyDamageTakenMultiplier=x.enemyDamageTakenMultiplier}).ToArray()};
        Directory.CreateDirectory("Development/Balance");File.WriteAllText("Development/Balance/current-so-snapshot.json",JsonUtility.ToJson(data,true));UnityEngine.Debug.Log("Current SO snapshot exported.");
    }
    [MenuItem("Legion/Balance/Open Balance Workbook")]
    public static void OpenWorkbook()=>EditorUtility.RevealInFinder(Path.GetFullPath(WorkbookPath));
    [MenuItem("Legion/Balance/Validate Workbook")]
    public static void ValidateMenu()=>ChooseAndRun(false);
    [MenuItem("Legion/Balance/Import Workbook To SO")]
    public static void ImportMenu()=>ChooseAndRun(true);
    private static void ChooseAndRun(bool import)
    {
        if(EditorApplication.isPlaying){EditorUtility.DisplayDialog("数值导表","请先停止运行游戏。","确定");return;}
        string source=EditorUtility.OpenFilePanel(import?"选择要导入SO的数值表":"选择要校验的数值表",Path.GetFullPath("Development/Balance"),"xlsx");if(string.IsNullOrEmpty(source))return;
        try{ConvertWorkbook(source,import);EditorUtility.DisplayDialog("数值导表",import?"已导入生效行；草稿已跳过。没有重建场景或修改存档。":"校验通过。详细结果见 Development/Balance/validation.json。","确定");}
        catch(Exception e){UnityEngine.Debug.LogError(e);EditorUtility.DisplayDialog("导表未完成",e.Message,"确定");}
    }
    public static void ValidateDefault()=>ConvertWorkbook(Path.GetFullPath(WorkbookPath),false);
    public static void ImportDefault()=>ConvertWorkbook(Path.GetFullPath(WorkbookPath),true);
    private static void ConvertWorkbook(string source,bool import)
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
        string bundled=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe");
        string python=EditorPrefs.GetString("Legion.BalancePython",File.Exists(bundled)?bundled:"python");
        var start=new ProcessStartInfo(python,"-X utf8 \""+Path.GetFullPath("Development/import_balance_workbook.py")+"\" \""+source+"\""+(import?" --export":"")){WorkingDirectory=Directory.GetCurrentDirectory(),UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=System.Text.Encoding.UTF8,StandardErrorEncoding=System.Text.Encoding.UTF8};
        using(var p=Process.Start(start))
        {
            var output=p.StandardOutput.ReadToEndAsync();var error=p.StandardError.ReadToEndAsync();
            if(!p.WaitForExit(90000)){p.Kill();throw new TimeoutException("数值表读取超时，请关闭Excel后重试。");}
            if(p.ExitCode!=0)throw new InvalidDataException(error.Result+output.Result);
            UnityEngine.Debug.Log(output.Result);
        }
        if(import){LegionProjectBuilder.BuildBalanceOnly();AssetDatabase.SaveAssets();}
    }
    // Art and view only. Deliberately never creates E06.asset or inserts it into GameConfig.
    public static void PrepareSiegeBeastArt()
    {
        const string spritePath="Assets/Resources/Art/FieldScifi02/E06_SiegeBeast.png";
        AssetDatabase.ImportAsset(spritePath,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);if(sprite==null)throw new FileNotFoundException(spritePath);
        var template=PrefabUtility.LoadPrefabContents("Assets/Resources/Legion/Units/E02_IronShell.prefab");
        try
        {
            template.name="E06_蚀甲兽_待填数值";var view=template.GetComponent<LegionUnitView>();view.body.sprite=sprite;view.body.transform.localScale=Vector3.one/sprite.bounds.size.y;
            // Runtime binds the definition only after the workbook's row is activated.
            view.health.enabled=view.shield.enabled=view.tierMarker.enabled=false;
            PrefabUtility.SaveAsPrefabAsset(template,"Assets/Resources/Legion/Units/E06_SiegeBeast.prefab");
        }
        finally{PrefabUtility.UnloadPrefabContents(template);}
        AssetDatabase.SaveAssets();UnityEngine.Debug.Log("E06 art/view ready; no unit SO was created.");
    }
    public static void PrepareAndVerify()
    {
        PrepareSiegeBeastArt();ImportDefault();
        var c=AssetDatabase.LoadAssetAtPath<LegionGameConfig>("Assets/Resources/Legion/GameConfig.asset");
        if(c.units.Any(x=>x.id=="E06")||File.Exists("Assets/Resources/Legion/Definitions/E06.asset"))throw new InvalidOperationException("Draft enemy unexpectedly imported.");
        RenderSiegeBeastPreview();
        UnityEngine.Debug.Log("Verified XLSX -> decoder -> 13 existing SOs, E06 remains draft; art prefab and screenshot ready.");
    }
    public static void RenderSiegeBeastPreview()
    {
        var scene=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
        var rt=new RenderTexture(256,256,24);var texture=new Texture2D(256,256,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Legion/Units/E06_SiegeBeast.prefab");var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
            foreach(var t in go.GetComponentsInChildren<Transform>())t.gameObject.layer=31;
            var cameraGo=new GameObject("PreviewCamera");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=new Vector3(0,.34f,-10);camera.orthographic=true;camera.orthographicSize=.76f;camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.14f,.19f,.2f);camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,256,256),0,0);texture.Apply();
            File.WriteAllBytes("Development/Verification11/siege-beast-preview.png",texture.EncodeToPNG());
        }
        finally{RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(texture);UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);}
    }
}
