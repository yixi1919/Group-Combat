using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Legion;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
public sealed class SpawnAndObstacle37Tests
{
    private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    private CombatWorld World(int stage=0)=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),stage,731);
    [Test]public void AllEightyStagesLoadTheirOwnCompleteChapterWorkbookData()
    {
        var signatures=new System.Collections.Generic.HashSet<string>();
        for(int chapter=0;chapter<10;chapter++)
        {
            var data=ChapterSpawnData.Load(chapter*8);Assert.That(data.chapter,Is.EqualTo(chapter+1));Assert.That(data.stages.Length,Is.EqualTo(8));
            foreach(var stage in data.stages)
            {
                Assert.That(stage.windows.Length,Is.EqualTo(20));float time=0;
                foreach(var wave in stage.windows){Assert.That(wave.start,Is.EqualTo(time));time=wave.end;Assert.That(wave.ratios.All(w=>w>=0),Is.True);Assert.That(wave.enemyIds.Length,Is.EqualTo(wave.ratios.Length));if(chapter==0)Assert.That(wave.ratios[Array.IndexOf(wave.enemyIds,"E06")],Is.Zero);}
                Assert.That(time,Is.EqualTo(600));signatures.Add(string.Join(";",stage.windows.Select(w=>string.Join(",",w.ratios.Select(n=>n.ToString("R",System.Globalization.CultureInfo.InvariantCulture))))));
                Assert.AreSame(stage.windows[1],stage.At(30));Assert.AreSame(stage.windows[19],stage.At(600));
            }
        }
        Assert.That(signatures.Count,Is.EqualTo(80),"Each stage must have its own tailored weights");
    }
    [Test]public void ZeroWeightsExcludeEnemiesFromRegularHordeAndEliteSpawns()
    {
        var world=World(8);var wave=world.SpawnSchedule.At(180);var old=wave.ratios;try
        {
            wave.ratios=new float[old.Length];wave.ratios[Array.IndexOf(wave.enemyIds,"E03")]=1;
            typeof(CombatWorld).GetField("clock",Flags).SetValue(world,180d);typeof(CombatWorld).GetField("nextHorde",Flags).SetValue(world,180f);
            typeof(CombatWorld).GetMethod("SpawnTick",Flags).Invoke(world,null);
            var enemies=world.Entities.Where(u=>u.Alive&&u.IsEnemy).ToArray();Assert.That(enemies.Length,Is.GreaterThan(12));Assert.That(enemies.All(u=>u.definition.id=="E03"),Is.True);Assert.That(enemies.Any(u=>u.isElite),Is.True);
        }finally{wave.ratios=old;}
    }
    [Test]public void AllZeroWeightsProduceNoSmallEnemiesAndDoNotInventFallbackSpecies()
    {
        var world=World(8);var wave=world.SpawnSchedule.At(180);var old=wave.ratios;try
        {wave.ratios=new float[old.Length];typeof(CombatWorld).GetField("clock",Flags).SetValue(world,180d);typeof(CombatWorld).GetMethod("SpawnTick",Flags).Invoke(world,null);Assert.That(world.EnemyCount,Is.Zero);}
        finally{wave.ratios=old;}
    }
    [Test]public void GroundFootprintAndSpriteUseTheSameTransformForAllTenChapters()
    {
        for(int chapter=0;chapter<10;chapter++)
        {
            var obstacle=new LegionObstacle(chapter,Vector2.zero,8);var sprite=Resources.Load<Sprite>(LegionBiome.ObstacleKey(chapter*8));var texture=new Texture2D(2,2);try
            {
                texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite)));int tested=0;
                for(float y=obstacle.Bounds.yMin+.05f;y<obstacle.Bounds.yMax;y+=.2f)for(float x=obstacle.Bounds.xMin+.05f;x<obstacle.Bounds.xMax;x+=.2f)
                {
                    var p=new Vector2(x,y);if(!obstacle.Contains(p))continue;tested++;
                    var uv=(p-obstacle.VisualCenter);uv=new Vector2(uv.x/obstacle.VisualSize.x+.5f,uv.y/obstacle.VisualSize.y+.5f);
                    Assert.That(texture.GetPixelBilinear(uv.x,uv.y).a,Is.GreaterThan(.5f),"Collision extends into transparent art in chapter "+(chapter+1)+" at "+uv);
                    var resolved=obstacle.Resolve(p);Assert.False(obstacle.Contains(resolved));Assert.That(obstacle.Resolve(resolved),Is.EqualTo(resolved));
                }
                Assert.Greater(tested,30);Assert.That(obstacle.Resolve(obstacle.Bounds.max+Vector2.one),Is.EqualTo(obstacle.Bounds.max+Vector2.one));
                Assert.That(obstacle.VisualSize.x/obstacle.VisualSize.y,Is.EqualTo(sprite.bounds.size.x/sprite.bounds.size.y).Within(.005));
            }finally{UnityEngine.Object.DestroyImmediate(texture);}
        }
    }
    [Test]public void AllChapterArenasHaveNoObstaclesOrInvisibleWalls()
    {
        for(int stage=0;stage<80;stage++)
        {
            var world=World(stage);Assert.IsEmpty(world.Obstacles,stage.ToString());Assert.IsEmpty(world.ObstacleShapes,stage.ToString());
            foreach(var point in new[]{new Vector2(-10,0),new Vector2(10,0),new Vector2(-10.5f,9.5f),new Vector2(11,-8.5f),new Vector2(-13,-15)})Assert.That(world.SafePosition(point),Is.EqualTo(point),stage+" / "+point);
            world.StartRun();var location=new Vector2(-10,0);var ally=world.Spawn(world.Config.Unit("U02"),location);var enemy=world.Spawn(world.Config.Unit("E01"),location);Assert.That(ally.position,Is.EqualTo(location));Assert.That(enemy.position,Is.EqualTo(location));
        }
    }
    [Test]public void WorkbookDecoderReadsActualExcelAndPreservesZeroWeights()
    {
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("ChapterSpawnWorkbook")).First(t=>t!=null);var read=type.GetMethod("Read",BindingFlags.Public|BindingFlags.Static);
        var parsed=(ChapterSpawnData)read.Invoke(null,new object[]{"Assets/Resources/SpawnChapters/Chapter01.xlsx",1});try{Assert.That(parsed.stages[0].windows[0].ratios[1],Is.Zero);}finally{foreach(var stage in parsed.stages)foreach(var wave in stage.windows)UnityEngine.Object.DestroyImmediate(wave);UnityEngine.Object.DestroyImmediate(parsed);}
    }
    [TestCase("D5","-1")][TestCase("D5","")][TestCase("I5","1")][TestCase("B5","0")]
    public void InvalidWorkbookInputCannotSilentlyImport(string address,string value)
    {
        string path=Path.Combine(Path.GetTempPath(),"legion-spawn-test-"+Guid.NewGuid().ToString("N")+".xlsx");File.Copy("Assets/Resources/SpawnChapters/Chapter01.xlsx",path);
        try
        {
            using(var zip=ZipFile.Open(path,ZipArchiveMode.Update))
            {
                var entry=zip.GetEntry("xl/worksheets/sheet1.xml");XDocument xml;using(var input=entry.Open())xml=XDocument.Load(input);XNamespace ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                var cell=xml.Descendants(ns+"c").Single(c=>(string)c.Attribute("r")==address);cell.RemoveNodes();cell.SetAttributeValue("t","n");cell.Add(new XElement(ns+"v",value));entry.Delete();var replacement=zip.CreateEntry("xl/worksheets/sheet1.xml");using(var output=replacement.Open())xml.Save(output);
            }
            var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("ChapterSpawnWorkbook")).First(t=>t!=null);
            var failure=Assert.Throws<TargetInvocationException>(()=>type.GetMethod("Read").Invoke(null,new object[]{path,1}));Assert.That(failure.InnerException,Is.TypeOf<InvalidDataException>());
        }
        finally{File.Delete(path);}
    }
    [Test]public void EditedExcelReimportsIntoTheActualRuntimeStageData()
    {
        const string path="Assets/Resources/SpawnChapters/Chapter10.xlsx";var original=File.ReadAllBytes(path);
        try
        {
            using(var zip=ZipFile.Open(path,ZipArchiveMode.Update))
            {
                var entry=zip.GetEntry("xl/worksheets/sheet1.xml");XDocument xml;using(var stream=entry.Open())xml=XDocument.Load(stream);XNamespace ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                xml.Descendants(ns+"c").Single(c=>(string)c.Attribute("r")=="D5").Element(ns+"v").Value="1234";entry.Delete();using(var stream=zip.CreateEntry("xl/worksheets/sheet1.xml").Open())xml.Save(stream);
            }
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);var world=World(72);Assert.That(world.SpawnSchedule.windows[0].ratios[0],Is.EqualTo(1234));
        }
        finally{File.WriteAllBytes(path,original);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);}
        Assert.That(World(72).SpawnSchedule.windows[0].ratios[0],Is.Not.EqualTo(1234));
    }
}
