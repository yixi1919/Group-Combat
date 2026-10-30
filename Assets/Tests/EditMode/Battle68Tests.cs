using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class Battle68Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    CombatWorld World()=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,68);
    [Test]public void DamageNumbersRoundHalfUpAndKeepCriticalSeparateAtOriginalSize()
    {
        var go=new GameObject("Damage display test");try
        {
            var numbers=go.AddComponent<Battle68DamageNumbers>();numbers.world=World();var enemy=numbers.world.Spawn(numbers.world.Config.Unit("E07"),Vector2.zero);
            numbers.Emit(enemy,2.5f);numbers.Emit(enemy,9.5f,true);typeof(Battle68DamageNumbers).GetMethod("LateUpdate",F).Invoke(numbers,null);
            var texts=go.GetComponentsInChildren<TMPro.TMP_Text>();Assert.AreEqual(2,texts.Length);Assert.AreEqual("3",texts[0].text);Assert.AreEqual("10",texts[1].text);
            Assert.AreEqual(.78f,texts[0].transform.localScale.x,.001f);Assert.AreEqual(1.3f,texts[1].transform.localScale.x,.001f);Assert.Greater(texts[1].color.r,texts[1].color.g);
            Assert.GreaterOrEqual(texts[0].fontSharedMaterial.GetFloat(TMPro.ShaderUtilities.ID_OutlineWidth),.32f);
        }
        finally{Object.DestroyImmediate(go);}
    }
    [Test]public void FusionPrefersNearestEligibleGroupAndNearestThreeMembersAcrossKindsAndTiers()
    {
        var w=World();var orphan=w.Spawn(w.Config.Unit("U05"),Vector2.zero);
        var near=w.Spawn(w.Config.Unit("U02"),new Vector2(.2f,0));var second=w.Spawn(w.Config.Unit("U02"),new Vector2(.4f,0));var third=w.Spawn(w.Config.Unit("U02"),new Vector2(.6f,0));var extra=w.Spawn(w.Config.Unit("U02"),new Vector2(1.1f,0));
        for(int i=0;i<3;i++){var shield=w.Spawn(w.Config.Unit("U01"),new Vector2(.7f,i*.1f));shield.fusion=2;}
        var preview=w.FusionPreview(Vector2.zero,out int count);Assert.AreSame(near,preview);Assert.AreEqual(3,count);w.Cards.Commands[0]=w.Config.Card("C26");Assert.True(w.CastCommand(0,Vector2.zero));Assert.AreEqual(2,near.fusion);Assert.False(second.active);Assert.False(third.active);Assert.True(extra.Alive);Assert.True(orphan.Alive);
    }
    [Test]public void TwoMatchingUnitsDoNotFuseAndOutsideThirdIsExcluded()
    {
        var w=World();w.Spawn(w.Config.Unit("U02"),Vector2.zero);w.Spawn(w.Config.Unit("U02"),Vector2.right);var outside=w.Spawn(w.Config.Unit("U02"),Vector2.right*2);Assert.IsNull(w.FusionPreview(Vector2.zero,out int count));Assert.Zero(count);outside.position=Vector2.right*1.4f;Assert.NotNull(w.FusionPreview(Vector2.zero,out count));Assert.AreEqual(3,count);
    }
    [Test]public void PressureFromSevenMinutesHalvesBothOrdinaryAndHordeIntervals()
    {
        foreach(float time in new[]{419.9f,420f,500f,570f})
        {
            var w=World();typeof(CombatWorld).GetField("clock",F).SetValue(w,(double)time);typeof(CombatWorld).GetField("nextHorde",F).SetValue(w,time);typeof(CombatWorld).GetMethod("SpawnTick",F).Invoke(w,null);
            Assert.That((float)typeof(CombatWorld).GetField("nextSpawn",F).GetValue(w)-time,Is.EqualTo(time>=420?2.5f:5));Assert.That((float)typeof(CombatWorld).GetField("nextHorde",F).GetValue(w)-time,Is.EqualTo(time>=420?30:60));
        }
    }
    [Test]public void EveryMonsterHasReadableWorldSizedHealthOnlyWhenInjuredAndFusionMarkerHasOutline()
    {
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");foreach(var d in config.units.Where(x=>x.IsEnemy))
        {
            var go=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));try{var u=new UnitRuntime(0);u.Reset(d,1,Vector2.zero,0);u.hp=u.maxHp=d.hp;var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);Assert.False(view.health.enabled,d.id);u.hp=u.maxHp*.5f;view.Present(1,1);Assert.True(view.health.enabled,d.id);Assert.AreEqual(.225f,view.health.transform.lossyScale.x,.001,d.id);Assert.True(go.transform.Find("HealthOutline").gameObject.activeSelf);}finally{Object.DestroyImmediate(go);}
        }
        var ally=Object.Instantiate(Resources.Load<GameObject>(config.units.First(x=>x.id=="U02").prefabKey));try{var u=new UnitRuntime(0);u.Reset(config.units.First(x=>x.id=="U02"),1,Vector2.zero,0);u.hp=u.maxHp=100;u.fusion=2;var view=ally.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);Assert.AreEqual(.084f,view.tierMarker.transform.localScale.x,.0001);Assert.True(ally.transform.Find("TierBlackOutline").GetComponent<SpriteRenderer>().enabled);}finally{Object.DestroyImmediate(ally);}
    }
    [Test]public void NewSpatialGridCanBeQueriedBeforeItsFirstRebuild(){var g=new SpatialHashGrid(new[]{new UnitRuntime(0)});Assert.Zero(g.Query(Vector2.zero,3,new int[1]));}
    [Test]public void DamageEventsUseActualDamageAndNeverReportFriendlyHits()
    {
        var w=World();var enemy=w.Spawn(w.Config.Unit("E02"),Vector2.zero);var ally=w.Spawn(w.Config.Unit("U02"),Vector2.zero);float damage=0;int n=0;w.EnemyDamaged+=(u,d)=>{damage+=d;n++;};float hp=enemy.hp;w.QueueDamage(enemy,ally,10,DamageKind.Kinetic);w.QueueDamage(ally,enemy,3,DamageKind.Kinetic);typeof(CombatWorld).GetMethod("ResolveDamage",F).Invoke(w,null);Assert.AreEqual(1,n);Assert.AreEqual(hp-enemy.hp,damage,.001);
        var blue=LegionEffectView.ProjectileColor(UnitKind.Rifle);Assert.Greater(blue.b,blue.r);Assert.AreEqual(4,w.Config.Unit("E07").hp);Assert.AreEqual(2,w.ShopSettings.killCoins);Assert.AreEqual(28,w.ShopSettings.eliteKillCoins);Assert.AreEqual(80,w.ShopSettings.bossKillCoins);
    }
}
