using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;

public sealed class Allied73Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    CombatWorld World()=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,73);
    static void Rebuild(CombatWorld w)=>((SpatialHashGrid)typeof(CombatWorld).GetField("grid",F).GetValue(w)).Rebuild();
    static void Resolve(CombatWorld w)=>typeof(CombatWorld).GetMethod("ResolveDamage",F).Invoke(w,null);
    [Test]public void GrenadeKillsEveryLarvaInsideItsRadiusEvenWithLegacyFiveTargetLimit()
    {
        var w=World();var point=new Vector2(30,30);var g=w.Spawn(w.Config.Unit("U04"),point+Vector2.left*3);var larvae=new UnitRuntime[18];
        for(int i=0;i<larvae.Length;i++){float angle=i*Mathf.PI*2/larvae.Length;larvae[i]=w.Spawn(w.Config.Unit("E07"),point+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*.5f);}
        var outside=w.Spawn(w.Config.Unit("E07"),point+Vector2.right*(g.aoeRadius+.05f));var friendly=w.Spawn(w.Config.Unit("U02"),point);float hp=friendly.hp;Rebuild(w);
        typeof(CombatWorld).GetMethod("Impact",F).Invoke(w,new object[]{g,larvae[0],point,g.attack,DamageKind.Explosive,g.aoeRadius,5,0f});Resolve(w);
        Assert.True(larvae.All(u=>u.hp<=0));Assert.Greater(outside.hp,0);Assert.AreEqual(hp,friendly.hp);Assert.AreEqual(.728f,g.aoeRadius,.001f);
    }
    [Test]public void InFlightGrenadeStillExplodesWhenOriginalTargetDies()
    {
        var w=World();var point=new Vector2(30,30);var g=w.Spawn(w.Config.Unit("U04"),point+Vector2.left*3);var original=w.Spawn(w.Config.Unit("E07"),point);var other=w.Spawn(w.Config.Unit("E07"),point+Vector2.up*.25f);
        typeof(CombatWorld).GetMethod("Shoot",F).Invoke(w,new object[]{g,original,g.attack,false});var p=w.Projectiles.Single(x=>x.active);original.hp=0;p.position=p.destination;Rebuild(w);
        typeof(CombatWorld).GetMethod("ProjectileTick",F).Invoke(w,new object[]{.05f});Resolve(w);Assert.False(p.active);Assert.LessOrEqual(other.hp,0);
    }
    [Test]public void SimultaneousAreaImpactsDoNotExhaustTheOldDamageQueue()
    {
        var w=World();var point=new Vector2(30,30);var g=w.Spawn(w.Config.Unit("U04"),point+Vector2.left*3);
        for(int i=0;i<160;i++){var e=w.Spawn(w.Config.Unit("E07"),point+Vector2.right*(i%10)*.02f);e.hp=10000;}
        Rebuild(w);var impact=typeof(CombatWorld).GetMethod("Impact",F);
        Assert.DoesNotThrow(()=>{for(int i=0;i<100;i++)impact.Invoke(w,new object[]{g,null,point,g.attack,DamageKind.Explosive,g.aoeRadius,5,0f});Resolve(w);});
        Assert.True(w.Entities.Where(u=>u.active&&u.IsEnemy).All(u=>u.hp<10000));
    }
    [Test]public void EveryRoleHasEightFrameArtWithStableBoundsAndDistinctPalettes()
    {
        foreach(string key in new[]{"U01_Slash","U02_Bullet","U03_Piercer","U04_Grenade","U05_Beam","U06_Beam","U07_Slash","U01_Impact","U02_Impact","U03_Impact","U04_Impact","U05_Impact","U06_Impact","U07_Impact","U05_Cross","U06_Spark","U04_Blast"})
        {var frames=AlliedVfxArt73.Frames(key);Assert.AreEqual(8,frames.Length,key);foreach(var f in frames)Assert.AreEqual(frames[0].rect.size,f.rect.size,key);}
        Assert.AreNotSame(AlliedVfxArt73.Frame("U02_Bullet",0),AlliedVfxArt73.Frame("U03_Piercer",0));
    }
    [Test]public void ProjectileViewUsesNewBlueArtWithoutTintingAwayTheWhiteCore()
    {
        var w=World();var go=Object.Instantiate(Resources.Load<GameObject>("Legion/Effects/Effect"));try
        {
            var v=go.GetComponent<LegionEffectView>();v.Projectile(new ProjectileRuntime{sourceDefinition=w.Config.Unit("U02"),position=Vector2.zero,destination=Vector2.right,spawned=0},.1f);
            Assert.True(v.sprite.enabled);Assert.AreEqual(Color.white,v.sprite.color);Assert.That(v.sprite.sprite.name,Does.StartWith("U02_Bullet_"));Assert.False(v.line.enabled);
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]public void SupportEffectsPauseWithBattleTimeRejectReusedUnitsAndKeepPoolBounded()
    {
        var w=World();var medic=w.Spawn(w.Config.Unit("U05"),Vector2.zero);var target=w.Spawn(w.Config.Unit("U02"),Vector2.right);var root=new GameObject("Allied73Test");try
        {
            var fx=root.AddComponent<AlliedAttackVfx73>();fx.Heal(medic,target,5);fx.Present(5.1f);var beam=root.GetComponentsInChildren<SpriteRenderer>().First(r=>r.sprite.name.StartsWith("U05_Beam"));var frame=beam.sprite;var point=beam.transform.position;fx.Present(5.1f);Assert.AreSame(frame,beam.sprite);Assert.AreEqual(point,beam.transform.position);
            target.generation++;fx.Present(5.1f);Assert.False(beam.enabled);for(int i=0;i<300;i++)fx.Impact(medic,Vector2.zero,6);Assert.LessOrEqual(root.GetComponentsInChildren<SpriteRenderer>().Length,AlliedAttackVfx73.Capacity);fx.Present(7);Assert.True(root.GetComponentsInChildren<SpriteRenderer>().All(r=>!r.enabled));
        }finally{Object.DestroyImmediate(root);}
    }
    [Test]public void ExperienceCurveHasNewArithmeticProgressionAndOpeningPricesDoNotDependOnLevel()
    {
        for(int level=1;level<100;level++)Assert.AreEqual(13,CombatMath.ExperienceNeeded(level+1)-CombatMath.ExperienceNeeded(level));Assert.AreEqual(15,CombatMath.ExperienceNeeded(1));
        var w=World();var offer=new CardOffer(w.Config.Card("C08"),"C08",1);int price=w.ShopSettings.Price(offer);typeof(CombatWorld).GetField("clock",F).SetValue(w,599d);typeof(CombatWorld).GetProperty("Level").GetSetMethod(true).Invoke(w,new object[]{50});Assert.AreEqual(price,w.ShopSettings.Price(offer));
        Assert.AreEqual(CardRarity.Common,CardService.RarityForRoll(74));Assert.AreEqual(CardRarity.Rare,CardService.RarityForRoll(75));Assert.AreEqual(CardRarity.Legendary,CardService.RarityForRoll(95));
    }
}
