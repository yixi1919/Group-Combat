using System;
using System.IO;
using System.Linq;
using Legion;
using UnityEngine;
using UnityEditor;
[InitializeOnLoad]public static class Range83Upgrade
{
 [Serializable]class Envelope{public string contentHash;}
 [Serializable]class Source{public float range;}
 static Range83Upgrade(){EditorApplication.update+=Poll;}
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists("Temp/range83.request"))return;File.Delete("Temp/range83.request");try{Apply();}catch(Exception e){File.WriteAllText("Development/Range83/result.txt",e.ToString());Debug.LogException(e);}}
 public static void Apply()
 {
  var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");var data=JsonUtility.FromJson<Source>(File.ReadAllText("Development/Range83/config.json"));var rifle=config.units.Single(u=>u.id=="U02");rifle.range=data.range;EditorUtility.SetDirty(rifle);
  string path="Assets/Resources/Legion/Definitions/C43.asset";var card=AssetDatabase.LoadAssetAtPath<CardDefinitionSO>(path);if(card==null){card=ScriptableObject.CreateInstance<CardDefinitionSO>();AssetDatabase.CreateAsset(card,path);}card.id="C43";card.displayName="射程延伸";card.description="步枪兵射程每层提高基础射程的10%，可重复叠加；各品质均为10%，不受局外研究影响。";card.requiredUnit="U02";card.requiredCount=1;card.category=CardCategory.Upgrade;card.weight=8;card.maxStacks=99;card.effects=new[]{new CardEffectDefinition{effectId="C43_RifleRange",targetTag="U02",multiplierGroup="rifle_range_add",undoRule="run_end",visibleText="步枪兵射程+10%，可叠加。",value=.1f,maxStacks=99}};EditorUtility.SetDirty(card);
  config.cards=config.cards.Where(c=>c.id!="C43").Concat(new[]{card}).ToArray();config.contentHash=JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json")).contentHash;EditorUtility.SetDirty(config);
  string png="Assets/Resources/Art/Cards83/C43.png";AssetDatabase.ImportAsset(png);var importer=(TextureImporter)AssetImporter.GetAtPath(png);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.SaveAndReimport();
  var parse=typeof(LegionProjectBuilder).GetMethod("Csv",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);foreach(var table in config.sourceTables.Where(t=>t.name=="cards"||t.name=="units")){var rows=(System.Collections.Generic.List<System.Collections.Generic.List<string>>)parse.Invoke(null,new object[]{File.ReadAllText("Development/ConfigSource/"+table.name+".csv")});table.headers=rows[0];table.rows=rows.Skip(1).Select(r=>new CsvTableAsset.Row{cells=r}).ToList();EditorUtility.SetDirty(table);}AssetDatabase.SaveAssets();
  var w=new CombatWorld(new LegionConfigRepository(config),new LegionProfile(),0,83);var u=w.Spawn(rifle,Vector2.zero);if(Mathf.Abs(u.range-2.75f)>.001f)throw new Exception("Base range");w.Build.Add("C43");w.Build.Add("C43");StatResolver.Resolve(u,w.Build,w.Profile,1,0);if(Mathf.Abs(u.range-3.3f)>.001f)throw new Exception("Stack range");File.WriteAllText("Development/Range83/result.txt","PASS: base=2.75, 2 stacks=3.3; SO/config/icon saved.");
 }
}
