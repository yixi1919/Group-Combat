using System;
using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEngine;

public static class Combat78Upgrade
{
    [Serializable]class Record{public string id,description;}
    [Serializable]class Descriptions{public Record[] units,cards;}
    [Serializable]class Envelope{public string contentHash;}
    public static void Apply()
    {
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");var data=JsonUtility.FromJson<Descriptions>(File.ReadAllText("Development/Combat78/descriptions.json"));
        foreach(var row in data.units){var unit=config.units.Single(d=>d.id==row.id);unit.description=row.description;EditorUtility.SetDirty(unit);}
        foreach(var row in data.cards){var card=config.cards.Single(d=>d.id==row.id);card.description=row.description;foreach(var effect in card.effects)effect.visibleText=row.description;EditorUtility.SetDirty(card);}
        config.contentHash=JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json")).contentHash;EditorUtility.SetDirty(config);
        var parse=typeof(LegionProjectBuilder).GetMethod("Csv",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        foreach(var table in config.sourceTables)
        {
            if(table.name!="units"&&table.name!="cards")continue;
            var rows=(System.Collections.Generic.List<System.Collections.Generic.List<string>>)parse.Invoke(null,new object[]{File.ReadAllText("Development/ConfigSource/"+table.name+".csv")});table.headers=rows[0];table.rows=rows.Skip(1).Select(r=>new CsvTableAsset.Row{cells=r}).ToList();EditorUtility.SetDirty(table);
        }
        AssetDatabase.SaveAssets();
    }
}
