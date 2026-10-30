using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class CombatFeedbackRefinementTests
{
    [Test]public void MovingAlliesFaceTheirAimAndRedFlashExpires()
    {
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));
        var go=Object.Instantiate(Resources.Load<GameObject>(config.Unit("U02").prefabKey));
        try
        {
            var u=new UnitRuntime(0);u.Reset(config.Unit("U02"),1,Vector2.zero,0);u.hp=u.maxHp=100;u.targetSlot=1;u.direction=Vector2.left;u.previousPosition=Vector2.zero;u.position=Vector2.right*.1f;u.lastDamageTime=.97f;
            var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1,0,Vector2.right);Assert.True(view.body.flipX);
            var block=new MaterialPropertyBlock();view.body.GetPropertyBlock(block);Assert.That(block.GetFloat("_Flash"),Is.EqualTo(1));Assert.That(block.GetColor("_FlashColor").g,Is.LessThan(.15f));
            u.previousPosition=Vector2.right*.1f;u.position=Vector2.zero;u.direction=Vector2.right;view.Present(1,1.01f,0,Vector2.left);Assert.False(view.body.flipX);
            view.Present(1,1.1f);Assert.False(view.body.flipX);view.body.GetPropertyBlock(block);Assert.That(block.GetFloat("_Flash"),Is.Zero);
        }
        finally{Object.DestroyImmediate(go);}
    }
    [Test]public void RifleProjectileUsesHalfThePreviousHitDistance()
    {
        var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,351);w.StartRun();var source=w.Entities[2];var target=w.Spawn(w.Config.Unit("E01"),new Vector2(4,0));
        var p=w.Projectiles[0];p.active=true;p.id=1;p.sourceSlot=source.slot;p.sourceGeneration=source.generation;p.sourceDefinition=source.definition;p.targetSlot=target.slot;p.targetId=target.entityId;p.targetGeneration=target.generation;p.position=target.position+Vector2.right*.075f;p.expires=100;
        var tick=typeof(CombatWorld).GetMethod("ProjectileTick",BindingFlags.NonPublic|BindingFlags.Instance);tick.Invoke(w,new object[]{0f});Assert.True(p.active);
        p.position=target.position+Vector2.right*.025f;tick.Invoke(w,new object[]{0f});Assert.False(p.active);
    }
}
