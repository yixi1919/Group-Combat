using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LegionProjectBuilder
{
    [Serializable] private class Envelope{public int schemaVersion;public string balanceVersion,contentHash,payload;}
    [Serializable] private class Data{public string balanceVersion,sourceHash;public Unit[] units;public Card[] cards;public Wave[] waves;public Stage[] stages;public int[] levelCosts,starFragments,starCoins;public float[] starMultipliers;}
    [Serializable] private class Unit{public string id,name,prefabKey,spriteKey,description;public int spawnCount=1;public int kind,damageType,population,aoeLimit,threat;public bool heavy,mechanical;public float xp,hp,attack,interval,range,speed,armor,healing,spawnTime;public float visualScale=1;}
    [Serializable] private class Card{public string id,name,requiredUnit,description;public int category,weight,maxStacks,requiredCount;public bool rare;public CardEffectDefinition[] effects;}
    [Serializable] private class Wave{public string id;public float start,end,budget;public float[] ratios;public string[] enemyIds;}
    [Serializable] private class Stage{public string id,name,mechanic;public int index,coins,fragments;public float multiplier,enemyHealthScale,enemyDamageScale,bossHealthScale,budgetScale,enemyDamageTakenMultiplier;public float enemyStrength=1;}
    private const string Root="Assets/Resources/Legion";
    [MenuItem("Legion/Build Project Content")]
    public static void Build()=>BuildInternal(true);
    public static void BuildBalanceOnly()=>BuildInternal(false);
    public static void RefreshUnitArt()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
        var config=AssetDatabase.LoadAssetAtPath<LegionGameConfig>(Root+"/GameConfig.asset");
        foreach(var d in config.units)
        {
            string path="Assets/Resources/"+d.prefabKey+".prefab";var contents=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var view=contents.GetComponent<LegionUnitView>();var sprite=(d.kind>=UnitKind.SoftLarva?Enemy66Art.Creature(d.id):AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/"+d.spriteKey+".png"));
                if(view==null||sprite==null)throw new InvalidDataException("Missing unit art: "+d.id);
                view.body.sprite=sprite;view.body.transform.localScale=Vector3.one*(d.kind>=UnitKind.SoftLarva?1/sprite.bounds.size.y:FieldScifiArtImporter.BodyScale(d.spriteKey,sprite,d.IsBoss));
            PrefabUtility.SaveAsPrefabAsset(contents,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(contents);}
        }
        AssetDatabase.SaveAssets();
    }
    private static void BuildInternal(bool rebuildScenes)
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before building project content.");
        var envelope=JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json"));
        if(AtomicJsonStore.Hash(envelope.payload)!=envelope.contentHash)throw new InvalidDataException("Balance export checksum mismatch.");
        var data=JsonUtility.FromJson<Data>(envelope.payload);Directory.CreateDirectory(Root+"/Definitions");Directory.CreateDirectory(Root+"/Units");Directory.CreateDirectory(Root+"/Effects");Directory.CreateDirectory(Root+"/Tables");
        var config=Asset<LegionGameConfig>(Root+"/GameConfig.asset");config.balanceVersion=data.balanceVersion;config.sourceHash=data.sourceHash;config.contentHash=envelope.contentHash;config.schemaVersion=1;
        config.units=new UnitDefinitionSO[data.units.Length];
        for(int i=0;i<data.units.Length;i++)
        {
            var d=data.units[i];string path=Root+"/Definitions/"+d.id+".asset";
            var kind=(UnitKind)d.kind;UnitDefinitionSO u=kind==UnitKind.Hive||kind==UnitKind.Warlord?Asset<BossDefinitionSO>(path):kind>=UnitKind.Crawler&&kind!=UnitKind.Blade?Asset<EnemyDefinitionSO>(path):Asset<UnitDefinitionSO>(path);
            u.id=d.id;u.displayName=d.name;u.kind=(UnitKind)d.kind;u.damageType=(DamageKind)d.damageType;u.heavy=d.heavy;u.mechanical=d.mechanical;u.hp=d.hp;u.attack=d.attack;u.interval=d.interval;u.range=d.range;u.speed=d.speed;u.armor=d.armor;u.healing=d.healing;u.population=d.population;u.aoeLimit=d.aoeLimit;u.description=d.description;u.prefabKey=d.prefabKey;u.spriteKey=d.spriteKey;u.visualScale=d.visualScale>0?d.visualScale:1;
            if(u is EnemyDefinitionSO e){e.spawnCount=Mathf.Max(1,d.spawnCount);e.threat=d.threat;e.experience=d.xp;}if(u is BossDefinitionSO b)b.spawnTime=d.spawnTime;config.units[i]=u;EditorUtility.SetDirty(u);
        }
        config.cards=new CardDefinitionSO[data.cards.Length];
        for(int i=0;i<data.cards.Length;i++)
        {
            var d=data.cards[i];var c=Asset<CardDefinitionSO>(Root+"/Definitions/"+d.id+".asset");c.id=d.id;c.displayName=d.name;c.category=(CardCategory)d.category;c.weight=d.weight;c.maxStacks=d.maxStacks;c.requiredUnit=d.requiredUnit;c.requiredCount=d.requiredCount;c.rare=d.rare;c.description=d.description;
            c.effects=d.effects;
            config.cards[i]=c;EditorUtility.SetDirty(c);
        }
        config.waves=new WaveDefinitionSO[data.waves.Length];for(int i=0;i<data.waves.Length;i++){var d=data.waves[i];var w=Asset<WaveDefinitionSO>(Root+"/Definitions/"+d.id+".asset");w.id=d.id;w.start=d.start;w.end=d.end;w.budget=d.budget;w.ratios=d.ratios;w.enemyIds=d.enemyIds;config.waves[i]=w;EditorUtility.SetDirty(w);}
        config.stages=new StageDefinitionSO[data.stages.Length];for(int i=0;i<data.stages.Length;i++){var d=data.stages[i];var s=Asset<StageDefinitionSO>(Root+"/Definitions/"+d.id+".asset");s.id=d.id;s.displayName=d.name;s.mechanic=d.mechanic;s.index=d.index;s.multiplier=d.multiplier;s.coins=d.coins;s.fragments=d.fragments;s.enemyHealthScale=d.enemyHealthScale;s.enemyDamageScale=d.enemyDamageScale;s.bossHealthScale=d.bossHealthScale;s.budgetScale=d.budgetScale;s.enemyDamageTakenMultiplier=d.enemyDamageTakenMultiplier;s.enemyStrength=d.enemyStrength;config.stages[i]=s;EditorUtility.SetDirty(s);}
        config.levelCosts=data.levelCosts;config.starCoins=data.starCoins;config.starFragments=data.starFragments;config.starMultipliers=data.starMultipliers;
        string[] tables={"units","cards","waves","stages"};config.sourceTables=new CsvTableAsset[4];for(int i=0;i<4;i++){var t=Asset<CsvTableAsset>(Root+"/Tables/"+tables[i]+".asset");var rows=Csv(File.ReadAllText("Development/ConfigSource/"+tables[i]+".csv"));t.headers=rows[0];t.rows=new List<CsvTableAsset.Row>();for(int r=1;r<rows.Count;r++)t.rows.Add(new CsvTableAsset.Row{cells=rows[r]});config.sourceTables[i]=t;EditorUtility.SetDirty(t);}
        LegionConfigRepository.Validate(config);EditorUtility.SetDirty(config);
        var catalog=Asset<LevelCatalog>("Assets/Resources/LevelCatalog.asset");catalog.chapters=new List<LevelCatalog.ChapterDefinition>();for(int i=0;i<ProgressionRules.ChapterCount;i++){var chapter=new LevelCatalog.ChapterDefinition{chapterId="chapter-"+(i+1),displayNameKey=ProgressionRules.ChapterNames[i],sceneName="GamePlay"};foreach(var stage in config.stages)if(stage.index/8==i)chapter.levels.Add(new LevelCatalog.LevelDefinition{levelId=stage.id,displayNameKey=stage.displayName,unlockedByDefault=stage.index==0});catalog.chapters.Add(chapter);}EditorUtility.SetDirty(catalog);
        AssetDatabase.DeleteAsset(Root+"/Definitions/C07.asset");
        var white=CreateWhite();CreatePrefabs(config,white,!rebuildScenes);if(rebuildScenes)CreateAudio();AssetDatabase.SaveAssets();if(rebuildScenes)BuildScenes();AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        Debug.Log("Legion content ready: "+config.units.Length+" unit prefabs, "+config.cards.Length+" cards, 20 waves, 8 stages; balance "+config.balanceVersion+" / "+config.contentHash);
    }
    private static T Asset<T>(string path)where T:ScriptableObject
    {var asset=AssetDatabase.LoadAssetAtPath<T>(path);if(asset!=null)return asset;Directory.CreateDirectory(Path.GetDirectoryName(path));asset=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(asset,path);return asset;}
    private static Sprite CreateWhite()
    {
        string path=Root+"/Effects/White.png";
        if(!File.Exists(path)){var texture=new Texture2D(4,4);var colors=new Color[16];for(int i=0;i<16;i++)colors[i]=Color.white;texture.SetPixels(colors);texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);}
        AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spritePixelsPerUnit=4;importer.mipmapEnabled=false;importer.filterMode=FilterMode.Point;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static Mesh CreateFootShadow()
    {
        const int segments=24;string path=Root+"/Effects/FootShadow.asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(mesh==null){mesh=new Mesh{name="FootShadow"};AssetDatabase.CreateAsset(mesh,path);}mesh.Clear();
        var vertices=new Vector3[1+segments*2];var colors=new Color[vertices.Length];var triangles=new int[segments*9];
        colors[0]=new Color(0,0,0,.25f);
        for(int i=0;i<segments;i++)
        {
            float angle=i*Mathf.PI*2/segments;var edge=new Vector3(Mathf.Cos(angle)*.26f,Mathf.Sin(angle)*.10f,0);
            vertices[1+i]=edge*.65f;vertices[1+segments+i]=edge;colors[1+i]=new Color(0,0,0,.22f);colors[1+segments+i]=new Color(0,0,0,0);
            int next=(i+1)%segments,j=i*9,a=1+i,b=1+next,c=1+segments+i,d=1+segments+next;
            triangles[j]=0;triangles[j+1]=a;triangles[j+2]=b;triangles[j+3]=a;triangles[j+4]=c;triangles[j+5]=d;triangles[j+6]=a;triangles[j+7]=d;triangles[j+8]=b;
        }
        mesh.vertices=vertices;mesh.colors=colors;mesh.triangles=triangles;mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);return mesh;
    }
    private static void CreatePrefabs(LegionGameConfig config,Sprite white,bool preserveExisting=false)
    {
        var shadowMesh=CreateFootShadow();string shadowPath=Root+"/Effects/FootShadow.mat";var shadowMaterial=AssetDatabase.LoadAssetAtPath<Material>(shadowPath);
        if(shadowMaterial==null){shadowMaterial=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(shadowMaterial,shadowPath);}shadowMaterial.mainTexture=white.texture;shadowMaterial.color=Color.white;EditorUtility.SetDirty(shadowMaterial);
        foreach(var d in config.units)
        {
            if(preserveExisting&&File.Exists("Assets/Resources/"+d.prefabKey+".prefab"))continue;
            var root=new GameObject(d.id+"_"+d.displayName);var view=root.AddComponent<LegionUnitView>();var body=new GameObject("Body");body.transform.SetParent(root.transform,false);view.body=body.AddComponent<SpriteRenderer>();view.body.sprite=(d.kind>=UnitKind.SoftLarva?Enemy66Art.Creature(d.id):AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/"+d.spriteKey+".png"));
            if(view.body.sprite==null)throw new InvalidDataException("Missing art "+d.spriteKey);var flash=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Effects/HitFlash.mat");if(flash!=null)view.body.sharedMaterial=flash;float height=d.IsBoss?2.2f:1;body.transform.localScale=Vector3.one*(d.kind>=UnitKind.SoftLarva?1/view.body.sprite.bounds.size.y:FieldScifiArtImporter.BodyScale(d.spriteKey,view.body.sprite,d.IsBoss));
            var shade=new GameObject("FootShadow");shade.transform.SetParent(root.transform,false);shade.transform.localScale=Vector3.one*(d.IsBoss?2.2f:1);
            shade.AddComponent<MeshFilter>().sharedMesh=shadowMesh;view.shadow=shade.AddComponent<MeshRenderer>();view.shadow.sharedMaterial=shadowMaterial;view.shadow.sortingOrder=0;
            view.health=Bar(root,"Health",white,new Vector3(0,height+0.15f,0),new Color(0.4f,0.7f,0.6f));view.shield=Bar(root,"Shield",white,new Vector3(0,height+0.24f,0),Color.cyan);view.tierMarker=Bar(root,"FusionTier",white,new Vector3(0,height+.4f,0),Color.white);view.tierMarker.transform.localRotation=Quaternion.Euler(0,0,45);
            PrefabUtility.SaveAsPrefabAsset(root,"Assets/Resources/"+d.prefabKey+".prefab");UnityEngine.Object.DestroyImmediate(root);
        }
        if(preserveExisting&&File.Exists(Root+"/Effects/Effect.prefab"))return;
        var effect=new GameObject("Effect");var ev=effect.AddComponent<LegionEffectView>();ev.sprite=effect.AddComponent<SpriteRenderer>();ev.sprite.sprite=white;ev.sprite.sortingOrder=26000;
        ev.line=effect.AddComponent<LineRenderer>();ev.line.useWorldSpace=true;ev.line.widthMultiplier=0.055f;ev.line.numCapVertices=2;ev.line.sortingOrder=25000;
        string materialPath=Root+"/Effects/Warning.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(material==null){material=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(material,materialPath);}ev.line.sharedMaterial=material;PrefabUtility.SaveAsPrefabAsset(effect,Root+"/Effects/Effect.prefab");UnityEngine.Object.DestroyImmediate(effect);
    }
    private static SpriteRenderer Bar(GameObject root,string name,Sprite sprite,Vector3 position,Color color)
    {var go=new GameObject(name);go.transform.SetParent(root.transform,false);go.transform.localPosition=position;go.transform.localScale=new Vector3(0.7f,0.055f,1);var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.color=color;return sr;}
    private static void BuildScenes()
    {
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");if(font==null)throw new InvalidDataException("Chinese font missing.");
        string original=SceneManager.GetActiveScene().path;Directory.CreateDirectory("Development/SceneBackups");string[] paths={"Assets/Scenes/Bootstrap.unity","Assets/Scenes/GamePlay.unity"};foreach(var path in paths)if(File.Exists(path)&&!File.Exists("Development/SceneBackups/"+Path.GetFileName(path)))File.Copy(path,"Development/SceneBackups/"+Path.GetFileName(path));
        var baseScene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(baseScene);var camera=CreateCamera();camera.backgroundColor=LegionUi.Ink;var bc=new GameObject("LegionBase").AddComponent<LegionBaseController>();bc.font=font;EditorSceneManager.SaveScene(baseScene,"Assets/Scenes/LegionBase.unity");EditorSceneManager.CloseScene(baseScene,true);
        var battle=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(battle);camera=CreateCamera();camera.orthographic=true;camera.orthographicSize=12;camera.backgroundColor=new Color(0.18f,0.23f,0.24f);var gc=new GameObject("LegionBattle").AddComponent<LegionGameController>();gc.font=font;gc.battleCamera=camera;EditorSceneManager.SaveScene(battle,"Assets/Scenes/GamePlay.unity");EditorSceneManager.CloseScene(battle,true);
        var boot=EditorSceneManager.OpenScene("Assets/Scenes/Bootstrap.unity",OpenSceneMode.Additive);SceneManager.SetActiveScene(boot);if(UnityEngine.Object.FindObjectOfType<LegionBootstrapRoute>()==null){var go=new GameObject("LegionEntry");SceneManager.MoveGameObjectToScene(go,boot);go.AddComponent<LegionBootstrapRoute>();}EditorSceneManager.SaveScene(boot);EditorSceneManager.CloseScene(boot,true);
        if(!string.IsNullOrEmpty(original))SceneManager.SetActiveScene(SceneManager.GetSceneByPath(original));
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Bootstrap.unity",true),new EditorBuildSettingsScene("Assets/Scenes/LegionBase.unity",true),new EditorBuildSettingsScene("Assets/Scenes/GamePlay.unity",true),new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity",true)};
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;PlayerSettings.allowedAutorotateToLandscapeLeft=PlayerSettings.allowedAutorotateToLandscapeRight=false;PlayerSettings.defaultScreenWidth=540;PlayerSettings.defaultScreenHeight=960;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.productName="军团幸存者";
    }
    private static Camera CreateCamera(){var go=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));go.tag="MainCamera";go.transform.position=new Vector3(0,0,-10);var light=new GameObject("Main Light").AddComponent<Light>();light.type=LightType.Directional;light.intensity=.6f;light.transform.rotation=Quaternion.Euler(50,-30,0);var c=go.GetComponent<Camera>();c.orthographic=true;c.clearFlags=CameraClearFlags.SolidColor;return c;}
    private static void CreateAudio()
    {
        Directory.CreateDirectory(Root+"/Audio");WriteTone(Root+"/Audio/Warning.wav",0.25f,440,220);WriteTone(Root+"/Audio/Confirm.wav",0.12f,660,880);WriteTone(Root+"/Audio/Ambience.wav",12,55,55);
    }
    private static void WriteTone(string path,float duration,float from,float to)
    {
        int rate=22050,n=(int)(rate*duration);using(var file=new BinaryWriter(File.Create(path)))
        {
            file.Write(Encoding.ASCII.GetBytes("RIFF"));file.Write(36+n*2);file.Write(Encoding.ASCII.GetBytes("WAVEfmt "));file.Write(16);file.Write((short)1);file.Write((short)1);file.Write(rate);file.Write(rate*2);file.Write((short)2);file.Write((short)16);file.Write(Encoding.ASCII.GetBytes("data"));file.Write(n*2);
            float phase=0;for(int i=0;i<n;i++){float t=i/(float)n;phase+=Mathf.Lerp(from,to,t)/rate;float fade=Mathf.Min(1,t*30)*(1-t)*(1-t);file.Write((short)(Mathf.Sin(phase*Mathf.PI*2)*fade*11000));}
        }
        AssetDatabase.ImportAsset(path);
    }
    private static List<List<string>> Csv(string text)
    {
        var result=new List<List<string>>();var row=new List<string>();var cell=new StringBuilder();bool quoted=false;
        for(int i=0;i<text.Length;i++){char c=text[i];if(c=='"'){if(quoted&&i+1<text.Length&&text[i+1]=='"'){cell.Append('"');i++;}else quoted=!quoted;}else if(c==','&&!quoted){row.Add(cell.ToString());cell.Length=0;}else if(c=='\n'&&!quoted){row.Add(cell.ToString().TrimEnd('\r'));result.Add(row);row=new List<string>();cell.Length=0;}else cell.Append(c);}if(cell.Length>0||row.Count>0){row.Add(cell.ToString());result.Add(row);}return result;
    }
}
