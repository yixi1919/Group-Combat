using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class HealthAndDeathVisualTests
{
    [Test]public void FriendlyHealthColorTransitionsFromGreenThroughYellowToRed()
    {
        var d=Resources.Load<LegionGameConfig>("Legion/GameConfig").units[1];var go=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));
        try{var u=new UnitRuntime(0);u.Reset(d,1,Vector2.zero,0);u.maxHp=100;var view=go.GetComponent<LegionUnitView>();view.Bind(u);
            u.hp=100;view.Present(1,1);Assert.That(view.health.color,Is.EqualTo(new Color(.1f,.9f,.25f)));
            u.hp=50;view.Present(1,1);Assert.That(view.health.color,Is.EqualTo(new Color(1,.9f,.05f)));
            u.hp=0;view.Present(1,1);Assert.That(view.health.color,Is.EqualTo(new Color(1,.08f,.06f)));
            u.hp=25;view.Present(1,1);Assert.That(view.health.color.g,Is.InRange(.08f,.9f));
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]public void GrenadeRadiusAndIntervalUseReducedBalanceIncludingUpgrades()
    {
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var w=new CombatWorld(config,new LegionProfile(),0,1);w.StartRun();var u=w.Spawn(config.Unit("U04"),Vector2.zero);
        Assert.That(u.aoeRadius,Is.EqualTo(.728f).Within(.001));Assert.That(u.interval,Is.EqualTo(2.2f/1.3f).Within(.001));
        w.Build.Add("C12");w.Build.Add("L04");StatResolver.Resolve(u,w.Build,w.Profile,1,0);
        Assert.That(u.aoeRadius,Is.EqualTo((.56f+.0625f+.2f)*1.3f).Within(.001));
    }
    [Test]public void HealthBarKeepsItsLeftEdgeAndThicknessWhenDamaged()
    {
        var d=Resources.Load<LegionGameConfig>("Legion/GameConfig").units[1];var go=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));
        try{var u=new UnitRuntime(0);u.Reset(d,1,Vector2.zero,0);u.maxHp=100;u.hp=75;var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);float left=view.health.bounds.min.x;float length=view.health.bounds.size.x;
            Assert.That(view.health.transform.localScale.y,Is.EqualTo(.0275f));Assert.That(view.health.transform.localScale.x,Is.EqualTo(.35f*.75f));u.hp=25;view.Present(1,1.1f);Assert.That(view.health.bounds.min.x,Is.EqualTo(left).Within(.00001));Assert.That(view.health.bounds.size.x,Is.EqualTo(length/3).Within(.00001));
            Color.RGBToHSV(view.health.color,out float h,out float s,out float v);Assert.Greater(s,.8f);
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]public void CorpseFadesAndDoesNotFollowAReusedUnitView()
    {
        var d=Resources.Load<LegionGameConfig>("Legion/GameConfig").units[1];var source=Object.Instantiate(Resources.Load<GameObject>(d.prefabKey));var root=new GameObject("DeathFadeTest");
        try{var u=new UnitRuntime(0);u.Reset(d,1,Vector2.one,0);u.hp=u.maxHp=100;var view=source.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);var fade=root.AddComponent<LegionDeathFade>();fade.Capture(view,u.position.y);var snapshot=root.GetComponentInChildren<SpriteRenderer>();var point=snapshot.transform.position;
            u.Reset(d,2,new Vector2(20,20),1);u.hp=u.maxHp=100;view.Bind(u);view.Present(1,1.1f);fade.Present(LegionDeathFade.Duration/2,0);Assert.That(snapshot.transform.position,Is.EqualTo(point));Assert.That(snapshot.color.a,Is.EqualTo(.5f).Within(.001));
            fade.Present(.1f,0,true);Assert.That(snapshot.color.a,Is.EqualTo(.5f).Within(.001));fade.Present(LegionDeathFade.Duration/2,0);Assert.False(snapshot.enabled);
        }finally{Object.DestroyImmediate(source);Object.DestroyImmediate(root);}
    }
}

