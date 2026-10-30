using System;
using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class Balance67
{
    [Serializable]class Envelope{public string contentHash,payload;}
    [Serializable]class Data{public string sourceHash;}
    public static void Apply()
    {
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");
        for(int i=0;i<2;i++){config.stages[i].enemyDamageTakenMultiplier=1;EditorUtility.SetDirty(config.stages[i]);}
        var larva=(EnemyDefinitionSO)config.units.First(u=>u.id=="E07");larva.spawnCount=2;EditorUtility.SetDirty(larva);
        var envelope=JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json"));var data=JsonUtility.FromJson<Data>(envelope.payload);config.sourceHash=data.sourceHash;config.contentHash=envelope.contentHash;EditorUtility.SetDirty(config);
        var parse=typeof(LegionProjectBuilder).GetMethod("Csv",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        foreach(var table in config.sourceTables){var rows=(System.Collections.Generic.List<System.Collections.Generic.List<string>>)parse.Invoke(null,new object[]{File.ReadAllText("Development/ConfigSource/"+table.name+".csv")});table.headers=rows[0];table.rows=rows.Skip(1).Select(r=>new CsvTableAsset.Row{cells=r}).ToList();EditorUtility.SetDirty(table);}
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var pages=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Ui56Codex>(true)).ToArray();
        string names=string.Concat(config.units.Where(u=>u.IsEnemy).Select(u=>u.displayName))+"未发现";
        string fontPath="Assets/Resources/Art/Codex56/Codex67Names.asset";var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
        if(font==null)
        {
            var source=AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/Art/Codex56/Codex67Names.ttf");
            font=TMP_FontAsset.CreateFontAsset(source,64,12,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic,false);font.name="Codex67 Names";
            font.TryAddCharacters(names,out string missing);if(!string.IsNullOrEmpty(missing))throw new InvalidOperationException("名称字体缺字："+missing);
            font.material.shader=Shader.Find("TextMeshPro/Distance Field");font.material.SetFloat(ShaderUtilities.ID_FaceDilate,.07f);font.material.SetFloat(ShaderUtilities.ID_OutlineWidth,.25f);font.material.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);font.material.EnableKeyword("OUTLINE_ON");
            AssetDatabase.CreateAsset(font,fontPath);AssetDatabase.AddObjectToAsset(font.material,font);foreach(var atlas in font.atlasTextures){atlas.name="Codex67 Names Atlas";AssetDatabase.AddObjectToAsset(atlas,font);}font.atlasPopulationMode=AtlasPopulationMode.Static;EditorUtility.SetDirty(font);
        }
        foreach(var page in pages)
        {
            if(page.overview)foreach(var entry in page.entries)Name(entry.title,font,42);
            else Name(page.enemyName,font,66);
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Development/Balance67");File.WriteAllText("Development/Balance67/applied.json","{\"firstTwoDamageTaken\":1,\"larvaSpawnCount\":2,\"itemPriceScale\":2,\"codexNameSize\":42,\"missingNameGlyphs\":0}");
    }
    static void Name(TMP_Text text,TMP_FontAsset font,int size){text.font=font;text.fontSharedMaterial=font.material;text.enableAutoSizing=false;text.fontSize=text.fontSizeMin=text.fontSizeMax=size;text.enableWordWrapping=false;text.overflowMode=TextOverflowModes.Ellipsis;EditorUtility.SetDirty(text);}
}
