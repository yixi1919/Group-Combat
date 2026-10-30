using System;
using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Boss82Upgrade
{
    [Serializable]class Record{public string id,description,spriteKey;public float hp,visualScale;}
    [Serializable]class Records{public Record[] units;}
    [Serializable]class Envelope{public string contentHash,payload;}
    [Serializable]class StageRecord{public int index;public float enemyStrength=1;}
    [Serializable]class StageRecords{public StageRecord[] stages;}
    public static void Apply()
    {
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");var records=JsonUtility.FromJson<Records>(File.ReadAllText("Development/Boss82/boss-records.json"));
        foreach(var row in records.units)
        {
            var unit=config.units.Single(u=>u.id==row.id);string prefabPath="Assets/Resources/"+unit.prefabKey+".prefab";var old=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath).GetComponent<LegionUnitView>();
            string path="Assets/Resources/Art/Boss82/"+row.id+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));int bottom=tex.height,top=0;var pixels=tex.GetPixels32();
            for(int y=0;y<tex.height;y++)for(int x=0;x<tex.width;x++)if(pixels[y*tex.width+x].a>32){bottom=Math.Min(bottom,y);top=Math.Max(top,y);}
            // Normalize visible height to the previous sprite before applying the explicit 2x unit size.
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);bool first=unit.spriteKey!=row.spriteKey;float oldHeight=old.body.sprite.bounds.size.y;
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.Uncompressed;if(first)importer.spritePixelsPerUnit=(top-bottom+1)/oldHeight;importer.SaveAndReimport();
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);var content=PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                var view=content.GetComponent<LegionUnitView>();if(first){float foot=view.body.transform.localPosition.y+view.body.sprite.bounds.min.y*view.body.transform.localScale.y;float visibleBottom=(bottom-tex.height*.5f)/importer.spritePixelsPerUnit;var pos=view.body.transform.localPosition;pos.y=foot-visibleBottom*view.body.transform.localScale.y;view.body.transform.localPosition=pos;}
                view.body.sprite=sprite;view.healthTopOverride=(top+1-tex.height*.5f)/importer.spritePixelsPerUnit;PrefabUtility.SaveAsPrefabAsset(content,prefabPath);
            }
            finally{PrefabUtility.UnloadPrefabContents(content);UnityEngine.Object.DestroyImmediate(tex);}
            unit.hp=row.hp;unit.visualScale=row.visualScale;unit.spriteKey=row.spriteKey;unit.description=row.description;EditorUtility.SetDirty(unit);
        }
        var sourceStages=JsonUtility.FromJson<StageRecords>(JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json")).payload).stages;
        foreach(var stage in config.stages){stage.enemyStrength=sourceStages.Single(s=>s.index==stage.index).enemyStrength;EditorUtility.SetDirty(stage);}
        config.contentHash=JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json")).contentHash;EditorUtility.SetDirty(config);
        var parse=typeof(LegionProjectBuilder).GetMethod("Csv",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        foreach(var table in config.sourceTables){if(table.name!="units"&&table.name!="stages")continue;var rows=(System.Collections.Generic.List<System.Collections.Generic.List<string>>)parse.Invoke(null,new object[]{File.ReadAllText("Development/ConfigSource/"+table.name+".csv")});table.headers=rows[0];table.rows=rows.Skip(1).Select(r=>new CsvTableAsset.Row{cells=r}).ToList();EditorUtility.SetDirty(table);}
        AssetDatabase.SaveAssets();StyleScenes();
    }
    public static void StyleScenes()
    {
        var home=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/LegionBase.unity");if(!home.isLoaded)home=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity",OpenSceneMode.Additive);
        if(home.isDirty)throw new InvalidOperationException("Save LegionBase edits first.");
        var bank=home.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var research=bank.pages.Single(v=>v.id=="Research").root;
        string materialPath="Assets/Resources/UI/SceneMaterials/ResearchSubline82.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        var lines=research.GetComponentsInChildren<TMP_Text>(true).Where(t=>t.text.Contains("Lv.")||t.text.Contains("开局增援")||t.text.Trim().EndsWith("/8")).ToArray();
        if(material==null){material=new Material(lines[0].fontSharedMaterial);AssetDatabase.CreateAsset(material,materialPath);}material.SetFloat(ShaderUtilities.ID_OutlineWidth,.28f);material.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);material.EnableKeyword("OUTLINE_ON");EditorUtility.SetDirty(material);
        foreach(var line in lines){line.fontSharedMaterial=material;line.extraPadding=true;var color=line.color;color.a=1;line.color=color;}
        EditorSceneManager.MarkSceneDirty(home);EditorSceneManager.SaveScene(home);
        var game=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!game.isLoaded)game=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);if(game.isDirty)throw new InvalidOperationException("Save GamePlay edits first.");
        var result=game.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Ui54ResultPresentation>(true)).Single();foreach(var text in result.GetComponentsInChildren<TMP_Text>(true)){if(text.name=="UI54Goal0")text.text="33%进度";else if(text.name=="UI54Goal1")text.text="67%进度";else if(text.name=="UI54Goal2")text.text="击败Boss";else if(text.name=="Column1")text.text="生还";}
        EditorSceneManager.MarkSceneDirty(game);EditorSceneManager.SaveScene(game);AssetDatabase.SaveAssets();
    }
}
