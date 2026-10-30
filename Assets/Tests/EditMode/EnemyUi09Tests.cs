using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class EnemyUi09Tests
{
    [Test]public void EnemyFieldAndCodexIllustrationsAreIndependentAndBound()
    {
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");var enemies=config.units.Where(u=>u.IsEnemy).ToArray();Assert.That(enemies.Length,Is.EqualTo(12));
        foreach(var d in enemies.Where(d=>d.kind<UnitKind.SoftLarva)){var field=Resources.Load<Sprite>(d.spriteKey);var portrait=Resources.Load<Sprite>(d.PortraitKey);Assert.NotNull(field,d.id);Assert.NotNull(portrait,d.id);Assert.AreNotSame(field,portrait,d.id);Assert.AreSame(field,Resources.Load<GameObject>(d.prefabKey).GetComponent<LegionUnitView>().body.sprite,d.id);}
    }
    [Test]public void ThemeKeepsNormalSemanticTextReadableOnBothSurfaces()
    {
        foreach(bool light in new[]{false,true})foreach(var color in new[]{Color.white,LegionUi.Muted,LegionUi.Accent,LegionUi.Amber,new Color(.42f,.69f,.91f),new Color(.95f,.38f,.34f)})
            Assert.That(LegionUi.Contrast(LegionUi.ReadableTextColor(color,light),light?new Color(.90f,.92f,.93f):LegionUi.Panel),Is.GreaterThanOrEqualTo(4.5f));
    }
}
