using System.Collections.Generic;
using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;

public sealed class WorkbookEnemyPipelineTests
{
    private readonly List<Object> temporary=new List<Object>();
    private T Keep<T>(T value)where T:Object{temporary.Add(value);return value;}
    [TearDown]public void Cleanup(){foreach(var item in temporary)Object.DestroyImmediate(item);temporary.Clear();}
    private LegionGameConfig Extended()
    {
        var c=Keep(Object.Instantiate(Resources.Load<LegionGameConfig>("Legion/GameConfig")));
        var e=Keep(ScriptableObject.CreateInstance<EnemyDefinitionSO>());e.id="E06";e.displayName="Test fixture only";e.kind=UnitKind.SiegeBeast;e.hp=1000;e.attack=1;e.range=1.8f;e.interval=2;e.speed=1;e.armor=30;e.threat=1;e.aoeLimit=1;e.visualScale=1.3f;e.prefabKey="Legion/Units/E06_SiegeBeast";
        c.units=c.units.Where(u=>u.id!="E06").Concat(new UnitDefinitionSO[]{e}).ToArray();c.waves=c.waves.Select(w=>Keep(Object.Instantiate(w))).ToArray();
        foreach(var w in c.waves){w.enemyIds=new[]{"E01","E02","E03","E04","E05","E06"};w.ratios=new[]{0f,0,0,0,0,1};}return c;
    }
    [Test]public void AppendedEnemyKeepsExistingEnumIdsAndIsNotMistakenForBoss()
    {
        var c=Extended();LegionConfigRepository.Validate(c);var e=c.units.Last();Assert.That((int)UnitKind.Hive,Is.EqualTo(11));Assert.That((int)UnitKind.Warlord,Is.EqualTo(12));Assert.True(e.IsEnemy);Assert.False(e.IsBoss);Assert.True(e.IsRanged);
    }
    [Test]public void SixEnemyWaveUsesExplicitIdsAndDoesNotSpawnZeroWeightEnemies()
    {
        var c=Extended();var w=new CombatWorld(new LegionConfigRepository(c),new LegionProfile(),8,741);var wave=w.SpawnSchedule.At(0);var old=wave.ratios;
        try{wave.ratios=new[]{0f,0,0,0,0,1};w.StartRun();w.Tick();Assert.Greater(w.Count(UnitKind.SiegeBeast),0);Assert.That(w.Count(UnitKind.Crawler),Is.Zero);Assert.That(w.Count(UnitKind.IronShell),Is.Zero);}
        finally{wave.ratios=old;}
    }
    [Test]public void ShortRangeSiegeBeastStopsAndFiresProjectileWithoutStingerRetreat()
    {
        var c=Extended();var w=new CombatWorld(new LegionConfigRepository(c),new LegionProfile(),8,745);w.StartRun();foreach(var ally in w.Entities)if(ally.Alive)ally.frozenUntil=100;
        var point=w.Entities[0].position+Vector2.right;var e=w.Spawn(c.units.Last(),point);e.nextAttack=e.nextAcquire=0;w.Tick();Assert.That(e.position,Is.EqualTo(point));Assert.True(w.Projectiles.Any(p=>p.active&&p.sourceDefinition==e.definition));Assert.That(e.retreatUntil,Is.Zero);Assert.Greater(e.nextAttack,w.GameTime+1);
    }
    [Test]public void BodyScaleAlsoChangesFootCollisionAndSurvivesEliteMultiplication()
    {
        var c=Extended();var u=new UnitRuntime(0);u.Reset(c.units.Last(),1,Vector2.zero,0);Assert.That(u.VisualScale,Is.EqualTo(1.3f));Assert.That(u.FootRadius,Is.EqualTo(.169f).Within(.001));u.isElite=true;Assert.That(u.VisualScale,Is.EqualTo(2.08f).Within(.001));
    }
    [Test]public void InvalidWaveEnemyReferenceIsRejected()
    {
        var c=Extended();c.waves[0].enemyIds[5]="missing";Assert.Throws<System.InvalidOperationException>(()=>LegionConfigRepository.Validate(c));
    }
    [Test]public void ProductionConfigContainsImportedSiegeBeast()
    {
        var c=Resources.Load<LegionGameConfig>("Legion/GameConfig");Assert.True(c.units.Any(u=>u.id=="E06"));Assert.True(System.IO.File.Exists("Assets/Resources/Legion/Definitions/E06.asset"));
    }
}
