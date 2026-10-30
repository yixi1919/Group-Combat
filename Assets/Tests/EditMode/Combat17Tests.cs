using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class Combat17Tests
{
    private CombatWorld World(){var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,17);w.StartRun();foreach(var u in w.Entities)if(u.Alive)u.frozenUntil=999;return w;}
    [TestCase(1)][TestCase(5)]public void FusionPreviewAndActualSelectionShareHalfRadiusAtEveryResearchLevel(int level)
    {
        var w=World();w.Profile.commandLevels[7]=level;float radius=1.5f*(1+.05f*(level-1));Assert.That(w.CommandGeometry("C26",Vector2.zero).radius,Is.EqualTo(radius));Assert.That(w.CommandGeometry("C20",Vector2.zero).radius,Is.EqualTo(3));
        foreach(var u in w.Entities)if(u.Alive)u.position=u.previousPosition=new Vector2(50+u.slot,50);
        var a=w.Entities[0];var b=w.Entities[1];w.Spawn(w.Config.Unit("U01"),Vector2.right*.2f);a.position=Vector2.zero;b.position=Vector2.right*(radius+.1f);w.Cards.Commands[0]=w.Config.Card("C26");Assert.False(w.CastCommand(0,Vector2.zero));Assert.NotNull(w.Cards.Commands[0]);b.position=Vector2.right*(radius-.1f);Assert.True(w.CastCommand(0,Vector2.zero));Assert.That(a.fusion,Is.EqualTo(2));
    }
    [Test]public void ShieldDeathUsesRedSequenceAndSmallerRealDamageRadius()
    {
        var w=World();w.Build.Add("C31");var shield=w.Entities[0];shield.position=shield.previousPosition=Vector2.zero;var near=w.Spawn(w.Config.Unit("E02"),new Vector2(.4f,0));var far=w.Spawn(w.Config.Unit("E02"),new Vector2(1.1f,0));near.frozenUntil=far.frozenUntil=999;float nh=near.hp,fh=far.hp;int count=0;
        w.ExplosionArtRequested+=(p,r,kind)=>{Assert.That(kind,Is.EqualTo(ExplosionKind.Shield));Assert.That(r,Is.EqualTo(.8f));count++;};shield.hp=0;w.Tick();Assert.Less(near.hp,nh);Assert.That(far.hp,Is.EqualTo(fh));Assert.That(count,Is.EqualTo(1));
    }
    [TestCase(ExplosionKind.Grenade)][TestCase(ExplosionKind.Poison)][TestCase(ExplosionKind.Shield)]public void EightDistinctFramesIncludeVisibleTailThatFadesSmoothly(ExplosionKind kind)
    {
        var frames=LegionExplosionSprites.LoadFrames(kind);Assert.That(frames.Length,Is.EqualTo(8));Assert.That(frames.Distinct().Count(),Is.EqualTo(8));var go=new GameObject("TailTest");try{var v=go.AddComponent<LegionExplosionSprites>();v.Emit(Vector2.zero,1,0,kind);v.Present(.55f);var renderer=go.GetComponentInChildren<SpriteRenderer>();var f=renderer.sprite;float alpha=renderer.color.a;Assert.True(renderer.enabled);Assert.AreSame(frames[5],f);v.Present(.65f);Assert.AreSame(frames[6],renderer.sprite);Assert.Less(renderer.color.a,alpha);alpha=renderer.color.a;v.Present(.75f);Assert.AreSame(frames[7],renderer.sprite);Assert.Less(renderer.color.a,alpha);v.Present(.81f);Assert.False(renderer.enabled);}finally{Object.DestroyImmediate(go);}
    }
}
