using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class Biome14Tests
{
    private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    [Test]public void AllEightyStagesSelectTheCorrectChapterGroundAndObstacle()
    {
        Assert.That(LegionBiome.Ids.Distinct().Count(),Is.EqualTo(10));
        for(int i=0;i<80;i++){Assert.That(LegionBiome.ChapterForStage(i),Is.EqualTo(i/8));Assert.NotNull(Resources.Load<Sprite>(LegionBiome.GroundKey(i)),i.ToString());Assert.NotNull(Resources.Load<Sprite>(LegionBiome.ObstacleKey(i)),i.ToString());}
    }
    [Test]public void AdjacentTileEdgesMatchAcrossPositiveAndNegativeCoordinates()
    {
        for(int x=-8;x<=8;x++)for(int y=-8;y<=8;y++)
        {
            var a=LegionBiome.TileScale(new Vector2Int(x,y),Vector2.one);var right=LegionBiome.TileScale(new Vector2Int(x+1,y),Vector2.one);var up=LegionBiome.TileScale(new Vector2Int(x,y+1),Vector2.one);
            Assert.That(a.x,Is.EqualTo(-right.x));Assert.That(a.y,Is.EqualTo(-up.y));
            float rightUV=a.x>0?1:0,leftUV=right.x>0?0:1;Assert.That(rightUV,Is.EqualTo(leftUV));
            float topUV=a.y>0?1:0,bottomUV=up.y>0?0:1;Assert.That(topUV,Is.EqualTo(bottomUV));
        }
    }
    [Test]public void StreamingReusesFortyNineChunksAndDoesNotTintTileEdges()
    {
        var root=new GameObject("TerrainStreamTest");root.SetActive(false);
        try
        {
            var c=root.AddComponent<LegionGameController>();var world=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,77);world.StartRun();
            typeof(LegionGameController).GetProperty("World",Flags).SetValue(c,world);typeof(LegionGameController).GetField("terrainSprite",Flags).SetValue(c,Resources.Load<Sprite>(LegionBiome.GroundKey(0)));
            var stream=typeof(LegionGameController).GetMethod("StreamTerrain",Flags);
            foreach(var point in new[]{Vector2.zero,new Vector2(200,-200),new Vector2(-500,500),new Vector2(1000,1000),Vector2.zero})
            {typeof(CombatWorld).GetProperty("Anchor",Flags).SetValue(world,point);stream.Invoke(c,null);Assert.That(c.ActiveTerrainTiles,Is.EqualTo(49));Assert.That(root.transform.childCount,Is.EqualTo(49));foreach(var r in root.GetComponentsInChildren<SpriteRenderer>(true))Assert.That(r.color,Is.EqualTo(Color.white));}
        }
        finally{Object.DestroyImmediate(root);}
    }
}
