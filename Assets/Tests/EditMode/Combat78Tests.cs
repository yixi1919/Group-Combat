using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using TMPro;
using UnityEngine;

public sealed class Combat78Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    CombatWorld World()=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),8,78);
    static void Rebuild(CombatWorld w)=>((SpatialHashGrid)typeof(CombatWorld).GetField("grid",F).GetValue(w)).Rebuild();
    static void Call(CombatWorld w,string method,params object[] args)=>typeof(CombatWorld).GetMethod(method,F).Invoke(w,args);
    [Test]public void RifleKeepsFiringAndDealingDamageWhileTheSquadMoves()
    {
        var w=World();w.StartRun();foreach(var a in w.Entities)if(a.Alive){a.frozenUntil=999;a.position=a.previousPosition=new Vector2(50+a.slot,50);}
        var rifle=w.Entities.First(a=>a.Alive&&a.definition.kind==UnitKind.Rifle);rifle.frozenUntil=0;rifle.position=rifle.previousPosition=Vector2.zero;rifle.nextAttack=rifle.nextAcquire=0;
        var enemy=w.Spawn(w.Config.Unit("E02"),new Vector2(3,0));enemy.hp=enemy.maxHp=10000;enemy.frozenUntil=999;int shots=0;w.WeaponFired+=(s,t)=>{if(s==rifle)shots++;};
        w.SetMoveInput(Vector2.up);w.Tick();Assert.True(rifle.windingUp);Assert.Greater(w.AnchorVelocity.sqrMagnitude,0);
        for(int i=0;i<24;i++)w.Tick();Assert.GreaterOrEqual(shots,2);Assert.Greater(rifle.position.magnitude,.1f);Assert.Less(enemy.hp,10000);Assert.Greater(rifle.damageDone,0);
    }
    [TestCase("U01")][TestCase("U02")][TestCase("U04")][TestCase("U06")][TestCase("U07")]
    public void OrdinaryAttackersSwitchFromValidOldTargetToNearestInsteadOfLowHpOrDensePacks(string id)
    {
        var w=World();var source=w.Spawn(w.Config.Unit(id),Vector2.zero);var near=w.Spawn(w.Config.Unit("E07"),Vector2.right*.3f);near.hp=100;
        var far=w.Spawn(w.Config.Unit("E02"),Vector2.right*.7f);far.hp=1;for(int i=0;i<6;i++)w.Spawn(w.Config.Unit("E07"),new Vector2(.8f,.01f*i));
        source.targetSlot=far.slot;source.targetGeneration=far.generation;source.targetLockedUntil=999;source.nextAttack=999;source.nextAcquire=0;
        Call(w,"UpdateSquadBounds");Rebuild(w);Call(w,"ActorTick",source,.05f);Assert.AreEqual(near.slot,source.targetSlot,id);
    }
    [Test]public void SniperUsesThreatPriorityEvenWithoutFocusFireAndUsesDistanceWithinATier()
    {
        var w=World();var sniper=w.Spawn(w.Config.Unit("U03"),Vector2.zero);w.Spawn(w.Config.Unit("E07"),Vector2.right*.3f);w.Spawn(w.Config.Unit("E02"),Vector2.right*.6f);
        var farther=w.Spawn(w.Config.Unit("E04"),Vector2.right*3);var nearer=w.Spawn(w.Config.Unit("E04"),Vector2.right*2);sniper.nextAttack=999;sniper.nextAcquire=0;Assert.AreEqual(0,sniper.focusUntil);
        Rebuild(w);Call(w,"ActorTick",sniper,.05f);Assert.AreEqual(nearer.slot,sniper.targetSlot);Assert.AreNotEqual(farther.slot,sniper.targetSlot);
    }
    [TestCase("U01")][TestCase("U02")][TestCase("U03")][TestCase("U04")][TestCase("U05")][TestCase("U06")][TestCase("U07")]
    public void EveryFriendlySpriteFacesAimWhileWalkingAndKeepsItsFacingWithoutATarget(string id)
    {
        var w=World();var source=w.Spawn(w.Config.Unit(id),Vector2.zero);var go=Object.Instantiate(Resources.Load<GameObject>(source.definition.prefabKey));try
        {
            var view=go.GetComponent<LegionUnitView>();view.Bind(source);source.previousPosition=Vector2.zero;source.position=Vector2.right;source.direction=Vector2.left;source.targetSlot=1;view.Present(1,1,0,Vector2.right);Assert.True(view.body.flipX);
            source.targetSlot=-1;view.Present(1,1,0,Vector2.right);Assert.True(view.body.flipX);
            source.previousPosition=Vector2.right;source.position=Vector2.zero;source.direction=Vector2.right;view.Present(1,1,0,Vector2.left);Assert.False(view.body.flipX);
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]public void DoubledLarvaCollisionDisksStillSeparateWhileInMeleeHold()
    {
        var w=World();var point=new Vector2(30,30);var target=w.Spawn(w.Config.Unit("U01"),point+Vector2.right*.4f);var a=w.Spawn(w.Config.Unit("E07"),point);var b=w.Spawn(w.Config.Unit("E07"),point);
        Assert.AreEqual(.26f*a.VisualScale,a.FootRadius,.0001f);var worker=w.Spawn(w.Config.Unit("E08"),point+Vector2.up*5);Assert.AreEqual(.13f*worker.VisualScale,worker.FootRadius,.0001f);
        a.nextAttack=b.nextAttack=999;a.nextAcquire=b.nextAcquire=0;a.targetSlot=b.targetSlot=target.slot;a.targetGeneration=b.targetGeneration=target.generation;
        for(int i=0;i<15;i++){a.previousPosition=a.position;b.previousPosition=b.position;Rebuild(w);Call(w,"ActorTick",a,.05f);Call(w,"ActorTick",b,.05f);}
        Assert.Greater(a.meleeHoldUntil,0);Assert.Greater(b.meleeHoldUntil,0);Assert.Greater(Vector2.Distance(a.position,b.position),(a.FootRadius+b.FootRadius)*.9f);
    }
    [TestCase(false,0,100)][TestCase(false,100,50)][TestCase(true,0,33)][TestCase(true,100,16.5f)]
    public void GrenadeDamageUsesFullUnarmoredDamageAndThirtyThreePercentHeavyTagBeforeArmor(bool heavy,float armor,float expected)
    {
        var w=World();var source=w.Spawn(w.Config.Unit("U04"),Vector2.zero);var enemy=w.Spawn(w.Config.Unit(heavy?"E02":"E01"),new Vector2(30,30));enemy.hp=enemy.maxHp=1000;enemy.armor=armor;float reported=0;w.EnemyDamaged+=(u,d)=>reported=d;
        w.QueueDamage(enemy,source,100,DamageKind.Explosive);Call(w,"ResolveDamage");Assert.AreEqual(expected,1000-enemy.hp,.001f);Assert.AreEqual(expected,reported,.001f);
    }
    [Test]public void GrenadeIdentitySurvivesSourceReuseAndOtherExplosionsKeepTheirExistingDamageRule()
    {
        var w=World();var source=w.Spawn(w.Config.Unit("U04"),Vector2.zero);var enemy=w.Spawn(w.Config.Unit("E02"),new Vector2(30,30));enemy.hp=1000;enemy.armor=0;
        w.QueueDamage(enemy,source,100,DamageKind.Explosive);source.generation++;Call(w,"ResolveDamage");Assert.AreEqual(967,enemy.hp,.001f);
        var shield=w.Spawn(w.Config.Unit("U01"),Vector2.zero);w.QueueDamage(enemy,shield,100,DamageKind.Explosive);Call(w,"ResolveDamage");Assert.AreEqual(887,enemy.hp,.001f);
    }
    [Test]public void OverkillFloatingTextShowsTenAgainstThreeHpWhileStatsStillCountThree()
    {
        var w=World();var source=w.Spawn(w.Config.Unit("U02"),Vector2.zero);var enemy=w.Spawn(w.Config.Unit("E07"),new Vector2(30,30));enemy.hp=enemy.maxHp=3;enemy.armor=0;
        var go=new GameObject("Overkill78");try
        {
            var numbers=go.AddComponent<Battle68DamageNumbers>();numbers.world=w;float reported=0;w.EnemyDamaged+=(u,d)=>{reported=d;numbers.Emit(u,d);};
            w.QueueDamage(enemy,source,10,DamageKind.Kinetic);Call(w,"ResolveDamage");Assert.AreEqual(10,reported);Assert.LessOrEqual(enemy.hp,0);Assert.AreEqual(3,source.damageDone);Assert.AreEqual("10",go.GetComponentInChildren<TMP_Text>().text);
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]public void GrenadierDetailsAndRecruitPreviewClearlyWarnAboutHeavyArmor()
    {
        var w=World();Assert.That(w.Config.Unit("U04").description,Does.Contain("33%").And.Contain("不适合打重甲"));Assert.That(w.Config.Unit("U02").description,Does.Contain("移动不会中断"));
        Assert.That(CardPreview.Describe(w,new CardOffer(w.Config.Card("C04"),"C04",78)),Does.Contain("33%").And.Contain("不擅长打重甲"));
    }
}
