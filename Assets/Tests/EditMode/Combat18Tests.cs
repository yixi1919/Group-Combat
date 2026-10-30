using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class Combat18Tests
{
    [Test]public void FriendlyHealthOutlineIsFourBlackLinesAndDoesNotShrinkWithTheFill()
    {
        var d=Resources.Load<LegionGameConfig>("Legion/GameConfig").units[1];var go=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));
        try
        {
            var u=new UnitRuntime(0);u.Reset(d,1,Vector2.zero,0);u.maxHp=100;u.hp=75;var v=go.GetComponent<LegionUnitView>();v.Bind(u);v.Present(1,1);var outline=go.transform.Find("HealthOutline");Assert.NotNull(outline);var lines=outline.GetComponentsInChildren<SpriteRenderer>();Assert.That(lines.Length,Is.EqualTo(4));foreach(var line in lines){Assert.That(line.color,Is.EqualTo(Color.black));Assert.AreNotSame(v.health.transform,line.transform.parent);}
            var left=lines[2].bounds;var top=lines[0].bounds;u.hp=15;v.Present(1,1);Assert.That(lines[2].bounds,Is.EqualTo(left));Assert.That(lines[0].bounds,Is.EqualTo(top));u.hp=100;v.Present(1,1);Assert.False(outline.gameObject.activeSelf);u.hp=20;v.Present(1,1);v.OnReleased();Assert.False(outline.gameObject.activeSelf);
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]public void BomberWalksPastOldAttackDistanceAndDetonatesWithoutAcquisitionDelay()
    {
        var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,18);w.StartRun();foreach(var a in w.Entities)if(a.Alive){a.frozenUntil=999;a.position=a.previousPosition=new Vector2(50+a.slot,50);}var ally=w.Entities[0];ally.position=ally.previousPosition=Vector2.zero;var b=w.Spawn(w.Config.Unit("E04"),new Vector2(.85f,0));b.nextAcquire=100;b.targetSlot=ally.slot;b.targetGeneration=ally.generation;b.nextAttack=0;
        int count=0;w.Exploded+=(p,r)=>count++;float initial=b.position.x;for(int i=0;i<20&&b.Alive;i++)w.Tick();Assert.That(b.position.x,Is.LessThan(initial));Assert.False(b.Alive);Assert.That(count,Is.EqualTo(1));Assert.False(w.Hazards.Any(h=>h.active&&h.kind==HazardKind.Bomber));
        var fresh=w.Spawn(w.Config.Unit("E04"),new Vector2(.5f,0));fresh.nextAcquire=100;fresh.targetSlot=-1;w.Tick();Assert.False(fresh.Alive);Assert.That(count,Is.EqualTo(2));
    }
}
