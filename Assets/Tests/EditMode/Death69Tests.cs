using System;
using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class Death69Tests
{
    UnitRuntime Enemy(string id){var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var u=new UnitRuntime(0);u.Reset(c.Unit(id),1,Vector2.zero,0);u.hp=0;return u;}
    [Test]public void SixDistinctFramesRetainIdenticalBoundsAndFinishTransparent()
    {
        var frames=LegionDeathBurst69.LoadFrames();Assert.AreEqual(6,frames.Length);Assert.AreEqual(6,frames.Distinct().Count());foreach(var f in frames){Assert.AreEqual(frames[0].rect.size,f.rect.size);Assert.AreEqual(frames[0].pivot,f.pivot);}
        var texture=new Texture2D(2,2);try{texture.LoadImage(System.IO.File.ReadAllBytes("Assets/Resources/Art/Death69/Burst.png"));var last=frames[5].rect;int maxAlpha=0;for(int y=(int)last.y;y<last.yMax;y++)for(int x=(int)last.x;x<last.xMax;x++)maxAlpha=Math.Max(maxAlpha,Mathf.RoundToInt(texture.GetPixel(x,y).a*255));Assert.LessOrEqual(maxAlpha,1,"Only sub-visible alpha noise may remain in the blank source cell; shader clips below .01.");}finally{UnityEngine.Object.DestroyImmediate(texture);}
        Assert.NotNull(Resources.Load<Material>("Art/Death69/BurstTint"));
    }
    [Test]public void UsesActualSixStageTimingAndBattleTimePause()
    {
        var go=new GameObject("Death69Test");try
        {
            var fx=go.AddComponent<LegionDeathBurst69>();Assert.True(fx.Emit(Enemy("E07"),5));var r=go.GetComponentInChildren<SpriteRenderer>();var scale=r.transform.localScale;
            float[] ages={0,.045f,.085f,.135f,.205f};for(int i=0;i<5;i++){fx.Present(5+ages[i]);Assert.AreSame(LegionDeathBurst69.LoadFrames()[i],r.sprite);Assert.True(r.enabled);Assert.AreEqual(scale,r.transform.localScale);}
            var sprite=r.sprite;var color=r.color;fx.Present(5.205f);Assert.AreSame(sprite,r.sprite);Assert.AreEqual(color,r.color);fx.Present(5.24f);Assert.False(r.enabled);
        }finally{UnityEngine.Object.DestroyImmediate(go);}
    }
    [Test]public void AllTenSmallEnemyKindsShareFramesWithDifferentTintsAndBossesAreExcluded()
    {
        var go=new GameObject("Death69Kinds");try
        {
            var fx=go.AddComponent<LegionDeathBurst69>();foreach(string id in new[]{"E01","E02","E03","E04","E05","E06","E07","E08","E09","E10"})Assert.True(fx.Emit(Enemy(id),0),id);
            Assert.False(fx.Emit(Enemy("B01"),0));var live=Enemy("E07");live.hp=1;Assert.False(fx.Emit(live,0));fx.Present(.085f);foreach(var r in go.GetComponentsInChildren<SpriteRenderer>())Assert.AreSame(LegionDeathBurst69.LoadFrames()[2],r.sprite);Assert.AreNotEqual(LegionDeathBurst69.Tint(UnitKind.SoftLarva),LegionDeathBurst69.Tint(UnitKind.ShellWorker));
        }finally{UnityEngine.Object.DestroyImmediate(go);}
    }
    [Test]public void MassKillsHaveBoundedPoolAndAllEffectsRecoverAfterDuration()
    {
        var go=new GameObject("Death69Pool");try{var fx=go.AddComponent<LegionDeathBurst69>();for(int i=0;i<300;i++)Assert.True(fx.Emit(Enemy("E07"),0));Assert.AreEqual(LegionDeathBurst69.Capacity,go.GetComponentsInChildren<SpriteRenderer>().Length);fx.Present(.3f);Assert.True(go.GetComponentsInChildren<SpriteRenderer>().All(r=>!r.enabled));Assert.True(fx.Emit(Enemy("E08"),1));Assert.AreEqual(LegionDeathBurst69.Capacity,go.GetComponentsInChildren<SpriteRenderer>().Length);}finally{UnityEngine.Object.DestroyImmediate(go);}
    }
}
