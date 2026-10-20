using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class UnitMotionViewTests
{
    [TestCase("U01")][TestCase("U02")][TestCase("U03")][TestCase("U04")][TestCase("U05")][TestCase("U06")]
    [TestCase("E01")][TestCase("E02")][TestCase("E03")][TestCase("E04")][TestCase("E05")][TestCase("B01")][TestCase("B02")]
    public void EveryMovingUnitHopsAndScalesWithoutMovingItsLogicalPositionAndReturnsToRest(string id)
    {
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var definition=config.Unit(id);
        var go=Object.Instantiate(Resources.Load<GameObject>(definition.prefabKey));
        try
        {
            var view=go.GetComponent<LegionUnitView>();Assert.NotNull(view.shadow);var shadowScale=view.shadow.transform.lossyScale;Vector3 restPosition=view.body.transform.localPosition,restScale=view.body.transform.localScale;
            var unit=new UnitRuntime(0);unit.Reset(definition,13,new Vector2(1,1),0);unit.maxHp=unit.hp=100;unit.previousPosition=unit.position-Vector2.right*.13f;view.Bind(unit);
            bool scaleChanged=false,lifted=false;var position=unit.position;float foot=restPosition.y+view.body.sprite.bounds.min.y*restScale.y;
            for(int i=0;i<8;i++)
            {
                view.Present(.5f,.1f+i*.04f);scaleChanged|=(view.body.transform.localScale-restScale).sqrMagnitude>.000001f;
                lifted|=view.body.transform.localPosition.y+view.body.sprite.bounds.min.y*view.body.transform.localScale.y>foot+.001f;
                Assert.That(unit.position,Is.EqualTo(position));
                Assert.That(view.shadow.transform.localPosition,Is.EqualTo(Vector3.zero));Assert.That(view.shadow.transform.position,Is.EqualTo(view.transform.position));
                Assert.That(Vector3.Distance(view.shadow.transform.lossyScale,shadowScale),Is.LessThan(.00001f));Assert.Less(view.shadow.sortingOrder,view.body.sortingOrder);
            }
            Assert.True(scaleChanged);Assert.True(lifted);
            view.Present(1,.5f);var pose=view.body.transform.localPosition;var scale=view.body.transform.localScale;
            view.Present(1,.5f);Assert.That(view.body.transform.localPosition,Is.EqualTo(pose));Assert.That(view.body.transform.localScale,Is.EqualTo(scale));
            unit.previousPosition=unit.position;view.Present(1,.6f);Assert.That(view.body.transform.localPosition,Is.EqualTo(restPosition));Assert.That(view.body.transform.localScale,Is.EqualTo(restScale));
        }
        finally{Object.DestroyImmediate(go);}
    }
    [Test]public void GroundDepthControlsBodyOcclusionRegardlessOfHopAndWorldOrigin()
    {
        var d=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")).Unit("U01");var a=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));var b=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));
        try
        {
            var front=new UnitRuntime(0);front.Reset(d,1,new Vector2(0,5000),0);front.maxHp=front.hp=100;front.previousPosition=front.position-Vector2.right*.1f;
            var back=new UnitRuntime(1);back.Reset(d,2,new Vector2(0,5000.02f),0);back.maxHp=back.hp=100;back.previousPosition=back.position-Vector2.right*.1f;
            var av=a.GetComponent<LegionUnitView>();var bv=b.GetComponent<LegionUnitView>();av.Bind(front);bv.Bind(back);
            for(int i=0;i<10;i++){av.Present(1,i*.03f,5000);bv.Present(1,i*.03f,5000);Assert.Greater(av.body.sortingOrder,bv.body.sortingOrder);Assert.That(av.shadow.transform.position.y,Is.EqualTo(5000));}
        }
        finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}
    }
    [Test]public void GaitRemainsContinuousWhenVelocityChangesLateInTheBattle()
    {
        var d=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")).Unit("U01");var go=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));
        try
        {
            var view=go.GetComponent<LegionUnitView>();var u=new UnitRuntime(0);u.Reset(d,7,Vector2.zero,0);u.hp=u.maxHp=100;u.previousPosition=Vector2.left*.13f;view.Bind(u);view.Present(1,500);
            var position=view.body.transform.localPosition;var scale=view.body.transform.localScale;
            u.previousPosition=Vector2.left*.135f;view.Present(1,500);Assert.That(view.body.transform.localPosition,Is.EqualTo(position));Assert.That(view.body.transform.localScale,Is.EqualTo(scale));
            view.Present(1,500.01f);Assert.Less(Vector3.Distance(view.body.transform.localPosition,position),.03f);
        }
        finally{Object.DestroyImmediate(go);}
    }
    [Test]public void KnockbackOverridesGaitAndPoolReuseRestoresBodyAndFusionScale()
    {
        var d=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")).Unit("U01");var go=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));
        try
        {
            var view=go.GetComponent<LegionUnitView>();var restScale=view.body.transform.localScale;var restPosition=view.body.transform.localPosition;
            var u=new UnitRuntime(0);u.Reset(d,1,Vector2.zero,0);u.maxHp=100;u.hp=50;u.fusion=3;u.previousPosition=Vector2.left*.15f;view.Bind(u);view.Present(1,.3f);
            Assert.That(go.transform.localScale,Is.EqualTo(Vector3.one*1.35f));
            float top=view.body.transform.localPosition.y+view.body.sprite.bounds.max.y*view.body.transform.localScale.y;Assert.Greater(view.tierMarker.transform.localPosition.y,top);
            u.knockedUntil=1;view.Present(1,.8f);Assert.That(view.body.transform.localScale,Is.EqualTo(restScale));Assert.Greater(view.body.transform.localPosition.y,restPosition.y+.2f);
            view.OnReleased();Assert.That(view.body.transform.localPosition,Is.EqualTo(restPosition));Assert.That(view.body.transform.localScale,Is.EqualTo(restScale));
            u.Reset(d,2,Vector2.zero,0);u.maxHp=u.hp=100;view.OnSpawned();view.Bind(u);view.Present(1,.8f);Assert.That(go.transform.localScale,Is.EqualTo(Vector3.one));Assert.That(view.body.transform.localPosition,Is.EqualTo(restPosition));Assert.That(view.body.transform.localScale,Is.EqualTo(restScale));
        }
        finally{Object.DestroyImmediate(go);}
    }
}
