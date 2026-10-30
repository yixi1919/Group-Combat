using System;
using Legion;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
public sealed class Ui15Tests
{
    [Test]public void AllInventoryAndNavigationIconsResolveToRealSprites()
    {foreach(var name in LegionUiAssets.Names)Assert.NotNull(LegionUiAssets.Load(name),name);foreach(LegionUiIcon.Kind kind in Enum.GetValues(typeof(LegionUiIcon.Kind)))Assert.NotNull(LegionUiAssets.Icon(kind),kind.ToString());}
    [Test]public void AllEnhancementsAndCommandsHaveIllustratedSymbols()
    {var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");foreach(var c in config.cards)if(c.category!=CardCategory.Recruit)Assert.NotNull(LegionUiAssets.Icon(LegionCardArt.Symbol(c.id)),c.id);}
    [Test]public void RewardKindsAndChestStatesUseTheCorrectDistinctImages()
    {foreach(RewardKind kind in Enum.GetValues(typeof(RewardKind)))Assert.NotNull(LegionUiAssets.Load(LegionUiAssets.RewardName(kind)));Assert.AreNotSame(LegionUiAssets.Load("ChestClosed"),LegionUiAssets.Load("ChestReady"));Assert.AreNotSame(LegionUiAssets.Load("ChestReady"),LegionUiAssets.Load("ChestOpen"));Assert.AreEqual("AdTicket",LegionUiAssets.RewardName(RewardKind.AdTicket));}
    [Test]public void CommandIconCanChangeSpriteWithoutInterceptingTouches()
    {
        var go=new GameObject("Icon",typeof(RectTransform));try{var image=go.AddComponent<LegionUiIcon>();image.kind=LegionUiIcon.Kind.Heal;Assert.That(image,Is.InstanceOf<Image>());Assert.AreSame(LegionUiAssets.Load("Heal"),image.sprite);image.kind=LegionUiIcon.Kind.Fusion;Assert.AreSame(LegionUiAssets.Load("Fusion"),image.sprite);Assert.False(image.raycastTarget);Assert.True(image.preserveAspect);}finally{UnityEngine.Object.DestroyImmediate(go);}
    }
}
