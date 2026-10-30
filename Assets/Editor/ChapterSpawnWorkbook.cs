using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Xml.Linq;
using Legion;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[ScriptedImporter(1,"xlsx")]
public sealed class ChapterSpawnWorkbook:ScriptedImporter
{
    public const string Folder="Assets/Resources/SpawnChapters/";
    private static readonly XNamespace Ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    public override void OnImportAsset(AssetImportContext context)
    {
        if(!assetPath.StartsWith(Folder,StringComparison.Ordinal)||Path.GetFileName(assetPath).StartsWith("~$"))
        {var source=new TextAsset("Excel源文件，请放入 "+Folder+" 以导入章节刷怪数据。");context.AddObjectToAsset("source",source);context.SetMainObject(source);return;}
        try
        {
            int chapter=int.Parse(Path.GetFileNameWithoutExtension(assetPath).Replace("Chapter",""),CultureInfo.InvariantCulture);
            var data=Read(assetPath,chapter);context.AddObjectToAsset("chapter",data);context.SetMainObject(data);
            foreach(var stage in data.stages)foreach(var wave in stage.windows)context.AddObjectToAsset(wave.id,wave);
            foreach(string id in data.stages.SelectMany(s=>s.windows).SelectMany(w=>w.enemyIds.Concat(w.hordeIds??new string[0]).Concat(w.eliteIds??new string[0]).Concat(w.summonIds??new string[0])).Distinct())context.DependsOnSourceAsset("Assets/Resources/Legion/Definitions/"+id+".asset");
        }
        catch(Exception e){context.LogImportError("刷怪Excel导入失败："+e.Message);}
    }
    public static string Hash(string path)
    {using(var sha=SHA256.Create())using(var input=File.OpenRead(path))return BitConverter.ToString(sha.ComputeHash(input)).Replace("-","").ToLowerInvariant();}
    private static XDocument Xml(ZipArchive archive,string path)
    {var entry=archive.GetEntry(path)??throw new InvalidDataException("缺少Excel数据："+path);using(var stream=entry.Open())return XDocument.Load(stream);}
    public static ChapterSpawnData Read(string path,int chapter)
    {
        if(chapter<1||chapter>10)throw new InvalidDataException("章节必须为1至10");
        var created=new List<UnityEngine.Object>();
        try
        {
            using(var input=File.OpenRead(path))using(var zip=new ZipArchive(input,ZipArchiveMode.Read))
            {
                var workbook=Xml(zip,"xl/workbook.xml");var rels=Xml(zip,"xl/_rels/workbook.xml.rels").Root.Elements().ToDictionary(e=>(string)e.Attribute("Id"),e=>(string)e.Attribute("Target"));
                var strings=zip.GetEntry("xl/sharedStrings.xml")==null?new string[0]:Xml(zip,"xl/sharedStrings.xml").Root.Elements(Ns+"si").Select(e=>string.Concat(e.Descendants(Ns+"t").Select(t=>t.Value))).ToArray();
                var sheets=workbook.Root.Element(Ns+"sheets").Elements(Ns+"sheet").ToArray();if(sheets.Length!=8)throw new InvalidDataException("每章必须包含8页关卡数据，不要添加说明页");
                var data=ScriptableObject.CreateInstance<ChapterSpawnData>();created.Add(data);data.chapter=chapter;data.sourceHash=Hash(path);data.stages=new StageSpawnData[8];data.name="第"+chapter+"章怪物生成";
                for(int stage=0;stage<8;stage++)
                {
                    string expected="关卡"+(stage+1).ToString("00");var sheet=sheets.SingleOrDefault(s=>(string)s.Attribute("name")==expected)??throw new InvalidDataException("缺少工作表 "+expected);
                    string target=rels[(string)sheet.Attribute(XName.Get("id","http://schemas.openxmlformats.org/officeDocument/2006/relationships"))];
                    string entry=target.StartsWith("/")?target.TrimStart('/'):"xl/"+target;var cells=new Dictionary<string,string>();
                    foreach(var cell in Xml(zip,entry).Descendants(Ns+"c"))
                    {
                        string address=(string)cell.Attribute("r"),type=(string)cell.Attribute("t");
                        if(cell.Element(Ns+"f")!=null)throw new InvalidDataException(expected+"!"+address+"：导入字段请填写直接数值，不支持公式");
                        string value=type=="inlineStr"?string.Concat(cell.Descendants(Ns+"t").Select(t=>t.Value)):(string)cell.Element(Ns+"v")??"";
                        if(type=="s")value=strings[int.Parse(value,CultureInfo.InvariantCulture)];cells[address]=value;
                    }
                    string[] fixedHeaders={"start","end","budget"};for(int i=0;i<3;i++)if(Value(cells,Column(i)+"3")!=fixedHeaders[i])throw new InvalidDataException(expected+"：第3行字段应为start、end、budget、敌军ID");
                    var ids=new List<string>();var extras=new Dictionary<string,int>();int headerCount=3;bool extraStarted=false;
                    for(int column=3;column<128;column++)
                    {
                        string id=Value(cells,Column(column)+"3");if(id.Length==0)break;headerCount=column+1;
                        if(id.StartsWith("horde_")||id.StartsWith("elite_")||id.StartsWith("summon_")||id=="lantern_limit"||id=="mushroom_limit")
                        {
                            extraStarted=true;if(extras.ContainsKey(id))throw new InvalidDataException(expected+"：重复字段 "+id);extras[id]=column;
                            if(id.Contains("_E")){string enemy=id.Substring(id.IndexOf('_')+1);var def=AssetDatabase.LoadAssetAtPath<EnemyDefinitionSO>("Assets/Resources/Legion/Definitions/"+enemy+".asset");if(def==null||def.IsBoss)throw new InvalidDataException(expected+"：无效怪物池字段 "+id);}
                            else if(id!="horde_count"&&id!="lantern_limit"&&id!="mushroom_limit")throw new InvalidDataException(expected+"：未知字段 "+id);
                            continue;
                        }
                        if(extraStarted||ids.Contains(id))throw new InvalidDataException(expected+"：重复或乱序敌军ID "+id);
                        var unit=AssetDatabase.LoadAssetAtPath<EnemyDefinitionSO>("Assets/Resources/Legion/Definitions/"+id+".asset");if(unit==null||!unit.IsEnemy||unit.IsBoss)throw new InvalidDataException(expected+"：无效小怪ID "+id);ids.Add(id);
                    }
                    if(ids.Count==0)throw new InvalidDataException(expected+"：没有敌军权重列");
                    for(int col=headerCount;col<128;col++)if(Value(cells,Column(col)+"3").Length>0)throw new InvalidDataException(expected+"：字段列必须连续");
                    var windows=new List<WaveDefinitionSO>();float previous=0;
                    for(int row=5;row<1000;row++)
                    {
                        if(Value(cells,"A"+row).Length==0&&Value(cells,"B"+row).Length==0){if(cells.Any(c=>Row(c.Key)>row&&!string.IsNullOrWhiteSpace(c.Value)))throw new InvalidDataException(expected+"：数据中间不能留空行");break;}
                        var w=ScriptableObject.CreateInstance<WaveDefinitionSO>();created.Add(w);w.id="CH"+chapter.ToString("00")+"_S"+(stage+1).ToString("00")+"_W"+(windows.Count+1).ToString("00");w.name=w.id;
                        w.start=Number(cells,"A"+row,expected);w.end=Number(cells,"B"+row,expected);w.budget=Number(cells,"C"+row,expected);
                        if(Mathf.Abs(w.start-previous)>.001f||w.end<=w.start||w.end>600)throw new InvalidDataException(expected+" 第"+row+"行：时间段必须连续覆盖0至600秒");
                        w.enemyIds=ids.ToArray();w.ratios=new float[ids.Count];
                        for(int col=0;col<ids.Count;col++)
                        {
                            float weight=Number(cells,Column(col+3)+row,expected);w.ratios[col]=weight;
                            if(chapter==1&&ids[col]=="E06"&&weight>0)throw new InvalidDataException(expected+"：第一章E06权重必须为0");
                            if(weight>0){var unit=AssetDatabase.LoadAssetAtPath<EnemyDefinitionSO>("Assets/Resources/Legion/Definitions/"+ids[col]+".asset");if(unit.threat<=0)throw new InvalidDataException(expected+"："+ids[col]+"生成预算消耗必须大于0");}
                        }
                        Pool(cells,extras,row,expected,"horde_",out w.hordeIds,out w.hordeRatios);
                        Pool(cells,extras,row,expected,"elite_",out w.eliteIds,out w.eliteRatios);
                        Pool(cells,extras,row,expected,"summon_",out w.summonIds,out w.summonRatios);
                        w.hordeCount=Control(cells,extras,row,expected,"horde_count",160);
                        w.lanternLimit=Control(cells,extras,row,expected,"lantern_limit",2);
                        w.mushroomLimit=Control(cells,extras,row,expected,"mushroom_limit",2);
                        windows.Add(w);previous=w.end;
                    }
                    if(windows.Count==0||Mathf.Abs(previous-600)>.001f)throw new InvalidDataException(expected+"：时间段必须完整覆盖0至600秒");
                    data.stages[stage]=new StageSpawnData{sheetName=expected,windows=windows.ToArray()};
                }
                return data;
            }
        }
        catch{foreach(var item in created)UnityEngine.Object.DestroyImmediate(item);throw;}
    }
    static int Control(Dictionary<string,string> cells,Dictionary<string,int> extras,int row,string sheet,string key,int maximum)
    {
        if(!extras.TryGetValue(key,out int col))return 0;float n=Number(cells,Column(col)+row,sheet);
        if(n!=Mathf.Floor(n)||n>maximum)throw new InvalidDataException(sheet+"："+key+"必须为0至"+maximum+"的整数");return (int)n;
    }
    static void Pool(Dictionary<string,string> cells,Dictionary<string,int> extras,int row,string sheet,string prefix,out string[] ids,out float[] weights)
    {
        var fields=extras.Where(p=>p.Key.StartsWith(prefix)&&p.Key!=prefix+"count").ToArray();ids=fields.Select(p=>p.Key.Substring(prefix.Length)).ToArray();weights=fields.Select(p=>Number(cells,Column(p.Value)+row,sheet)).ToArray();
    }
    private static string Value(Dictionary<string,string> cells,string address)=>cells.TryGetValue(address,out var value)?value.Trim():"";
    private static float Number(Dictionary<string,string> cells,string address,string sheet)
    {if(!float.TryParse(Value(cells,address),NumberStyles.Float,CultureInfo.InvariantCulture,out float value)||float.IsNaN(value)||float.IsInfinity(value)||value<0||value>1000000)throw new InvalidDataException(sheet+"!"+address+"：请填写0至1000000之间的数值");return value;}
    private static int Row(string address)=>int.Parse(new string(address.Where(char.IsDigit).ToArray()),CultureInfo.InvariantCulture);
    private static string Column(int index){string result="";for(int n=index+1;n>0;n=(n-1)/26)result=(char)('A'+(n-1)%26)+result;return result;}
    [MenuItem("军团/数值平衡/重新导入十章刷怪Excel")]
    public static void Reimport(){foreach(var path in Directory.GetFiles(Folder,"Chapter*.xlsx"))AssetDatabase.ImportAsset(path.Replace('\\','/'),ImportAssetOptions.ForceUpdate);}
    [UnityEditor.Callbacks.OnOpenAsset]
    public static bool OpenExcel(int instanceId,int line)
    {string path=AssetDatabase.GetAssetPath(instanceId);if(!path.StartsWith(Folder)||!path.EndsWith(".xlsx"))return false;EditorUtility.OpenWithDefaultApp(Path.GetFullPath(path));return true;}
}
public sealed class ChapterSpawnBuildCheck:IPreprocessBuildWithReport
{
    public int callbackOrder=>0;
    public void OnPreprocessBuild(BuildReport report)
    {
        for(int i=1;i<=10;i++)
        {
            string path=ChapterSpawnWorkbook.Folder+"Chapter"+i.ToString("00")+".xlsx";var data=AssetDatabase.LoadAssetAtPath<ChapterSpawnData>(path);
            if(data==null||data.sourceHash!=ChapterSpawnWorkbook.Hash(path))throw new BuildFailedException("刷怪Excel未导入或有错误："+path);
        }
    }
}

