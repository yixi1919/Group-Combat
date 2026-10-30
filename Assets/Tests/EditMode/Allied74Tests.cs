using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;

public sealed class Allied74Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    CombatWorld World()=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),8,74);
    [Test]public void EngineerDescriptionAndRecruitPreviewExplainBothAbilities()
    {
        var w=World();Assert.That(w.Config.Unit("U06").description,Does.Contain("修理机械").And.Contain("作战能力"));
        Assert.That(w.Config.Card("C06").description,Does.Contain("优先维修"));
        Assert.That(CardPreview.Describe(w,new CardOffer(w.Config.Card("C06"),"C06",1)),Does.Contain("修理机械").And.Contain("作战能力"));
    }
    [TestCase("U04",.84f)][TestCase("U06",.21f)]
    public void ProjectileChangesAffectActualRenderedWidth(string id,float expected)
    {
        var w=World();var go=Object.Instantiate(Resources.Load<GameObject>("Legion/Effects/Effect"));try
        {
            var v=go.GetComponent<LegionEffectView>();v.Projectile(new ProjectileRuntime{sourceDefinition=w.Config.Unit(id),position=Vector2.zero,destination=Vector2.right},.1f);
            Assert.AreEqual(expected,v.sprite.sprite.bounds.size.x*go.transform.localScale.x,.0001f);
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]public void EveryAllyHasThreeFrameSourceAnimationThatFollowsAndExpires()
    {
        var w=World();var root=new GameObject("MuzzleTest");try
        {
            var fx=root.AddComponent<AlliedAttackVfx73>();var target=w.Spawn(w.Config.Unit("E07"),Vector2.right*2);
            for(int i=1;i<=7;i++)
            {
                var source=w.Spawn(w.Config.Unit("U0"+i),Vector2.zero);string key="U0"+i+"_Muzzle";Assert.AreEqual(3,AlliedVfxArt73.Frames(key).Length);
                fx.Muzzle(source,target,1);fx.Present(1.025f);var renderer=root.GetComponentsInChildren<SpriteRenderer>().First(r=>r.enabled&&r.sprite.name==key+"_0");
                var before=renderer.transform.position;source.position+=Vector2.up;fx.Present(1.075f);Assert.That(renderer.sprite.name,Is.EqualTo(key+"_1"));Assert.AreEqual(before+Vector3.up,renderer.transform.position);
                fx.Present(1.125f);Assert.That(renderer.sprite.name,Is.EqualTo(key+"_2"));var frame=renderer.sprite;fx.Present(1.125f);Assert.AreSame(frame,renderer.sprite);
                source.generation++;fx.Present(1.125f);Assert.False(renderer.enabled);
            }
            fx.Muzzle(target,null,1);Assert.True(root.GetComponentsInChildren<SpriteRenderer>().All(r=>!r.enabled));
        }finally{Object.DestroyImmediate(root);}
    }
    [TestCase("U02")][TestCase("U03")][TestCase("U04")][TestCase("U06")]
    public void RealShootingEventTriggersMuzzleIncludingProjectilePoolFallback(string id)
    {
        var w=World();var source=w.Spawn(w.Config.Unit(id),Vector2.zero);var target=w.Spawn(w.Config.Unit("E07"),Vector2.right);int shots=0;
        w.WeaponFired+=(a,b)=>{Assert.AreSame(source,a);Assert.AreSame(target,b);shots++;};
        var shoot=typeof(CombatWorld).GetMethod("Shoot",F);shoot.Invoke(w,new object[]{source,target,source.attack,false});
        foreach(var p in w.Projectiles)p.active=true;
        shoot.Invoke(w,new object[]{source,target,source.attack,false});Assert.AreEqual(2,shots);
    }
    [Test]public void RepairSquaresAreHalfSizeAndMeleeAndSupportAlsoEmitSourceAnimation()
    {
        var w=World();var root=new GameObject("Support74Test");try
        {
            var fx=root.AddComponent<AlliedAttackVfx73>();var engineer=w.Spawn(w.Config.Unit("U06"),Vector2.zero);var target=w.Spawn(w.Config.Unit("U04"),Vector2.right);
            fx.Heal(engineer,target,0);var renderers=root.GetComponentsInChildren<SpriteRenderer>();var spark=renderers.First(r=>r.sprite.name.StartsWith("U06_Spark"));
            Assert.AreEqual(.09f,spark.sprite.bounds.size.x*spark.transform.localScale.x,.0001f);Assert.True(renderers.Any(r=>r.sprite.name.StartsWith("U06_Muzzle")));
            var medic=w.Spawn(w.Config.Unit("U05"),Vector2.zero);fx.Heal(medic,target,0);
            foreach(string id in new[]{"U01","U07"})fx.Melee(w.Spawn(w.Config.Unit(id),Vector2.zero),target,0);
            foreach(string id in new[]{"U01","U05","U07"})Assert.True(root.GetComponentsInChildren<SpriteRenderer>().Any(r=>r.sprite.name.StartsWith(id+"_Muzzle")));
            fx.Present(1);Assert.True(root.GetComponentsInChildren<SpriteRenderer>().All(r=>!r.enabled));
        }finally{Object.DestroyImmediate(root);}
    }
    [TestCase("E01")][TestCase("E07")][TestCase("E08")]
    public void EnemyMeleeActuallyTriggersAnimatedClampAndAllyDamage(string id)
    {
        var w=World();var target=w.Spawn(w.Config.Unit("U02"),new Vector2(30,30));var enemy=w.Spawn(w.Config.Unit(id),target.position+Vector2.right*.2f);
        typeof(CombatWorld).GetField("clock",F).SetValue(w,1d);enemy.nextAttack=enemy.nextAcquire=0;
        ((SpatialHashGrid)typeof(CombatWorld).GetField("grid",F).GetValue(w)).Rebuild();
        var root=new GameObject("EnemyAttack74Test");try
        {
            var game=root.AddComponent<LegionGameController>();var fx=root.AddComponent<EnemyMeleeVfx77>();
            typeof(LegionGameController).GetField("enemyMelee77",F).SetValue(game,fx);typeof(LegionGameController).GetField("<World>k__BackingField",F).SetValue(game,w);
            int events=0;w.MeleeAttacked+=(a,b)=>{events++;typeof(LegionGameController).GetMethod("OnMelee",F).Invoke(game,new object[]{a,b});};
            float hp=target.hp;typeof(CombatWorld).GetMethod("ActorTick",F).Invoke(w,new object[]{enemy,.05f});typeof(CombatWorld).GetMethod("ResolveDamage",F).Invoke(w,null);
            Assert.AreEqual(1,events);Assert.Less(target.hp,hp);Assert.AreEqual(1,target.lastDamageTime);
            fx.Present(1.05f);var sprite=root.GetComponentInChildren<SpriteRenderer>();Assert.True(sprite.enabled);var before=sprite.sprite;
            fx.Present(1.15f);Assert.AreNotSame(before,sprite.sprite);fx.Present(1.4f);Assert.False(sprite.enabled);
        }finally{Object.DestroyImmediate(root);}
    }
}
