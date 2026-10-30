using System.Reflection;
using Legion;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

public sealed class Ui76Tests
{
    [TestCase(.01f)][TestCase(1f)][TestCase(20f)][TestCase(100f)]
    public void ShieldGuardNeverShowsTheCyanStripButItsShieldStillAbsorbsDamage(float shield)
    {
        var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,76);
        var u=w.Spawn(w.Config.Unit("U01"),Vector2.zero);u.hp=u.maxHp=100;u.shield=shield;
        var go=Object.Instantiate(Resources.Load<GameObject>(u.definition.prefabKey));try
        {
            var view=go.GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,1);Assert.False(view.shield.enabled);Assert.AreEqual(shield,u.shield);
            var enemy=w.Spawn(w.Config.Unit("E07"),Vector2.right);float damage=CombatMath.Damage(10,DamageKind.Kinetic,u.definition.heavy,u.armor);w.QueueDamage(u,enemy,10,DamageKind.Kinetic);
            typeof(CombatWorld).GetMethod("ResolveDamage",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(w,null);
            Assert.AreEqual(Mathf.Max(0,shield-damage),u.shield,.0001f);Assert.AreEqual(100-Mathf.Max(0,damage-shield),u.hp,.0001f);
            view.OnReleased();Assert.False(view.health.enabled);Assert.False(view.shield.enabled);
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]public void LegendaryBadgeUsesOneFontAndOnePointSizeForBothCharacters()
    {
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Resources/Art/Research55/Research55Black SDF.asset");
        Assert.True(font.characterLookupTable.ContainsKey('传'));Assert.True(font.characterLookupTable.ContainsKey('说'));
        var go=new GameObject("Badge76Canvas",typeof(Canvas));try
        {
            var label=new GameObject("Badge76Text",typeof(RectTransform));label.transform.SetParent(go.transform,false);var text=label.AddComponent<TextMeshProUGUI>();text.font=font;text.fontSharedMaterial=font.material;text.text="传说";text.fontSize=40;text.enableAutoSizing=false;text.rectTransform.sizeDelta=new Vector2(200,100);Canvas.ForceUpdateCanvases();text.ForceMeshUpdate(true,true);
            Assert.AreEqual(2,text.textInfo.characterCount);
            var a=text.textInfo.characterInfo[0];var b=text.textInfo.characterInfo[1];Assert.AreSame(font,a.fontAsset);Assert.AreSame(font,b.fontAsset);Assert.AreEqual(a.pointSize,b.pointSize);Assert.AreEqual(a.scale,b.scale);
            Assert.AreEqual(font.characterLookupTable['传'].glyph.metrics.height,font.characterLookupTable['说'].glyph.metrics.height,2);
        }finally{Object.DestroyImmediate(go);}
    }
}
