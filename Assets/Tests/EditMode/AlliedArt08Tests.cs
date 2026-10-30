using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class AlliedArt08Tests
{
    [Test]public void EveryAlliedUnitHasIndependentPortraitAndFieldSprite()
    {
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");var allies=config.units.Where(u=>!u.IsEnemy).ToArray();Assert.That(allies.Length,Is.EqualTo(7));
        foreach(var d in allies)
        {
            var field=Resources.Load<Sprite>(d.spriteKey);var portrait=Resources.Load<Sprite>(d.PortraitKey);Assert.NotNull(field,d.id);Assert.NotNull(portrait,d.id);Assert.AreNotSame(field,portrait,d.id);
            var prefab=Resources.Load<GameObject>(d.prefabKey);var view=prefab.GetComponent<LegionUnitView>();Assert.That(view.body.sprite,Is.SameAs(field),d.id);Assert.NotNull(view.body.sharedMaterial,d.id);
        }
    }
}
