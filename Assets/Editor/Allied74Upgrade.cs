using System;
using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEngine;

public static class Allied74Upgrade
{
    [Serializable]class Envelope{public string contentHash,payload;}
    public static void Apply()
    {
        Allied73Upgrade.ImportArt();
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");
        var unit=config.units.First(u=>u.id=="U06");
        unit.description="可修理机械单位，也有一定的作战能力。优先维修范围内受伤的机械单位；没有维修目标时攻击敌人，维修与攻击不同时进行。";
        EditorUtility.SetDirty(unit);
        var card=config.cards.First(c=>c.id=="C06");
        card.description="新增1个工程兵；人口+1。可修理机械单位，也有一定作战能力；优先维修，空闲时攻击。";
        foreach(var effect in card.effects)effect.visibleText=card.description;
        EditorUtility.SetDirty(card);
        config.contentHash=JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json")).contentHash;
        EditorUtility.SetDirty(config);
        var parse=typeof(LegionProjectBuilder).GetMethod("Csv",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        foreach(var table in config.sourceTables)
        {
            if(table.name!="units"&&table.name!="cards")continue;
            var rows=(System.Collections.Generic.List<System.Collections.Generic.List<string>>)parse.Invoke(null,new object[]{File.ReadAllText("Development/ConfigSource/"+table.name+".csv")});
            table.headers=rows[0];table.rows=rows.Skip(1).Select(r=>new CsvTableAsset.Row{cells=r}).ToList();EditorUtility.SetDirty(table);
        }
        AssetDatabase.SaveAssets();
    }
}
