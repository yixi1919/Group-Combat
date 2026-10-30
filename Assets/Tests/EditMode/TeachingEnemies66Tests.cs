using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
public sealed class TeachingEnemies66Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    CombatWorld World(int stage=3)=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),stage,661);
    static object Call(CombatWorld w,string name,params object[] args)=>typeof(CombatWorld).GetMethod(name,F).Invoke(w,args);
    static float Weight(WaveDefinitionSO w,string id)=>w.ratios[Array.IndexOf(w.enemyIds,id)];
    [Test]public void AllNewEnemiesHaveUsablePrefabsUniqueArtAndCodexDefinitions()
    {
        var w=World();var art=new System.Collections.Generic.HashSet<Sprite>();
        foreach(var id in new[]{"E07","E08","E09","E10"}){var d=w.Config.Unit(id);Assert.IsTrue(d.IsEnemy);Assert.IsFalse(d.IsBoss);Assert.IsTrue(art.Add(Enemy66Art.Creature(id)));Assert.AreSame(Enemy66Art.Creature(id),Ui56Codex.EnemyArt(d));var p=Resources.Load<GameObject>(d.prefabKey);Assert.AreSame(Enemy66Art.Creature(id),p.GetComponent<LegionUnitView>().body.sprite);}
        Assert.AreEqual(12,w.Config.Data.units.Count(d=>d.IsEnemy));Assert.AreEqual(.6f,w.Config.Unit("E09").attack);Assert.AreEqual(.03f,w.Config.Unit("E10").attack);
    }
    [Test]public void ChapterOneUsesTimedTeachingUnlocksAndSeparatePools()
    {
        for(int stage=0;stage<8;stage++)
        {
            var data=ChapterSpawnData.Load(stage).stages[stage];foreach(var wave in data.windows){Assert.AreEqual(100,wave.ratios.Sum(),.001);CollectionAssert.AreEquivalent(new[]{"E07","E08"},wave.hordeIds);Assert.Zero(Weight(wave,"E06"));Assert.That(wave.eliteIds,Does.Not.Contain("E07"));Assert.That(wave.eliteIds,Does.Not.Contain("E09"));Assert.That(wave.eliteIds,Does.Not.Contain("E10"));}
            if(stage<2)foreach(var wave in data.windows){Assert.Zero(Weight(wave,"E08"));Assert.Zero(Weight(wave,"E09"));Assert.Zero(Weight(wave,"E10"));}
            if(stage==0){Assert.AreEqual(100,Weight(data.At(0),"E07"));Assert.Zero(Weight(data.At(30),"E01"));Assert.AreEqual(92,Weight(data.At(60),"E07"));}
            if(stage==2){Assert.Zero(Weight(data.At(179),"E09"));Assert.Greater(Weight(data.At(180),"E09"),0);}
            if(stage==3){Assert.Zero(Weight(data.At(239),"E10"));Assert.Greater(Weight(data.At(240),"E10"),0);}
            foreach(var wave in data.windows.Where(x=>x.start>=540)){Assert.Zero(Weight(wave,"E09"));Assert.Zero(Weight(wave,"E10"));Assert.Zero(Weight(wave,"E04"));}
        }
        for(int stage=8;stage<80;stage+=8)Assert.That(ChapterSpawnData.Load(stage).stages[0].windows[0].enemyIds,Does.Not.Contain("E07"));
    }
    [Test]public void TeachingCapsRedistributeWeightToLarvaeAndHordesStayWeak()
    {
        var w=World(7);typeof(CombatWorld).GetField("clock",F).SetValue(w,240d);var wave=w.SpawnSchedule.At(240);
        w.Spawn(w.Config.Unit("E09"),Vector2.one);w.Spawn(w.Config.Unit("E09"),Vector2.one*2);
        Assert.Zero((float)Call(w,"SpawnWeight",wave,Array.IndexOf(wave.enemyIds,"E09"),8));
        Assert.AreEqual(Weight(wave,"E07")+Weight(wave,"E09"),(float)Call(w,"SpawnWeight",wave,Array.IndexOf(wave.enemyIds,"E07"),8));
        for(int i=0;i<200;i++){var h=(EnemyDefinitionSO)Call(w,"PickScheduledEnemy",1);Assert.That(h.id,Is.EqualTo("E07").Or.EqualTo("E08"));var e=(EnemyDefinitionSO)Call(w,"PickScheduledEnemy",2);Assert.That(e.id,Is.EqualTo("E08").Or.EqualTo("E01").Or.EqualTo("E02"));}
    }
    [Test]public void EllipseWarningAndDamageUseTrueSameBoundary()
    {
        var g=new SkillGeometry{shape=SkillShape.Ellipse,origin=Vector2.zero,radius=1.4f,width=.9f};Assert.IsTrue(g.Contains(new Vector2(1.3f,0)));Assert.IsFalse(g.Contains(new Vector2(0,1)));Assert.IsFalse(g.Contains(new Vector2(1.3f,.7f)));var points=new Vector3[64];Assert.AreEqual(49,g.Outline(points));for(int i=0;i<49;i++)Assert.IsTrue(g.Contains(points[i]));
    }
    [Test]public void SlowShotSweepsFirstTargetForSixtyPercentAndNeverHomes()
    {
        var w=World();var source=w.Spawn(w.Config.Unit("E09"),new Vector2(-8,0));var first=w.Spawn(w.Config.Unit("U02"),Vector2.zero);var second=w.Spawn(w.Config.Unit("U02"),Vector2.right);var p=w.Projectiles[0];p.active=p.linear=true;p.sourceSlot=source.slot;p.sourceGeneration=source.generation;p.position=Vector2.left;p.destination=Vector2.right*5;p.speed=2.4f;p.attack=.6f;p.expires=100;
        float hp=first.hp,hp2=second.hp;Call(w,"LinearProjectile",p,1f);Call(w,"ResolveDamage");Assert.IsFalse(p.active);Assert.AreEqual(hp-first.maxHp*.6f,first.hp,.001);Assert.AreEqual(hp2,second.hp);
        p.active=true;p.position=new Vector2(-1,4);var destination=p.destination;first.position=Vector2.up*3;Call(w,"LinearProjectile",p,.1f);Assert.AreEqual(destination,p.destination);Assert.IsTrue(p.active);
        source.hp=0;Call(w,"LinearProjectile",p,.1f);Assert.IsFalse(p.active);
    }
    [Test]public void SporesTickWithoutStackingStopOnExitAndCancelOnSourceDeath()
    {
        var w=World();var source=w.Spawn(w.Config.Unit("E10"),Vector2.up*5);var ally=w.Spawn(w.Config.Unit("U02"),Vector2.zero);float hp=ally.hp;
        var g=new SkillGeometry{shape=SkillShape.Ellipse,origin=Vector2.zero,radius=1.4f,width=.9f};
        var h=(HazardRuntime)Call(w,"NewHazard",source,HazardKind.Spore,g,0f,4.5f,0);h.fraction=.03f;var other=(HazardRuntime)Call(w,"NewHazard",source,HazardKind.Spore,g,0f,4.5f,0);other.fraction=.03f;
        Call(w,"SporeTick",h);Call(w,"SporeTick",other);Call(w,"ResolveDamage");Assert.AreEqual(hp-ally.maxHp*.015f,ally.hp,.001);
        typeof(CombatWorld).GetField("clock",F).SetValue(w,1d);ally.position=Vector2.right*2;hp=ally.hp;Call(w,"SporeTick",h);Call(w,"ResolveDamage");Assert.AreEqual(hp,ally.hp);
        ally.position=Vector2.zero;source.hp=0;Call(w,"SporeTick",h);Call(w,"ResolveDamage");Assert.IsTrue(h.fading);Assert.AreEqual(hp,ally.hp);typeof(CombatWorld).GetField("clock",F).SetValue(w,2d);Call(w,"SporeTick",h);Assert.IsFalse(h.active);
        var warning=(HazardRuntime)Call(w,"NewHazard",source,HazardKind.Spore,g,1.6f,4.5f,0);Call(w,"SporeTick",warning);Assert.IsFalse(warning.active);
    }
    [Test]public void CodexHasTwelveSceneOwnedCardsAndVerticalScroll()
    {
        var setup=EditorSceneManager.GetSceneManagerSetup();try{var scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var page=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Ui56Codex>(true)).Single(p=>p.overview);Assert.AreEqual(12,page.entries.Length);Assert.AreEqual(12,page.entries.Select(e=>e.button.GetComponent<UiSceneNode>().slot).Distinct().Count());Assert.IsTrue(page.GetComponentInChildren<ScrollRect>(true).vertical);}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
}
