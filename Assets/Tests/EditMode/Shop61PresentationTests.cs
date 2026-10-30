using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.SceneManagement;

public sealed class Shop61PresentationTests
{
    [Test]
    public void EveryShopDefinitionHasDedicatedArtAndAllRaritiesHaveFrames()
    {
        var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));
        foreach(var card in config.Data.cards)Assert.NotNull(Ui61Shop.Art(Ui61Shop.ArtKey(new CardOffer(card,card.id,1))),card.id);
        foreach(string key in new[]{"CardCommon","CardRare","CardLegendary","BadgeCommon","BadgeRare","BadgeLegendary","Refresh","Video","TakeAll","Supply","Background"})Assert.NotNull(Ui61Shop.Art(key),key);
    }
    [Test]
    public void ShopTemplateUsesNewArtAndRetainsSerializedControls()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity");var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
        var root=bank.dialogs.Single(v=>v.id=="BattleShop").root;
        Assert.IsNull(root.GetComponent<Ui59ShopTheme>());Assert.NotNull(root.GetComponent<Ui61Shop>());
        Assert.AreEqual(3,root.GetComponentsInChildren<Ui61ShopRow>(true).Length);
        foreach(var row in root.GetComponentsInChildren<Ui61ShopRow>(true))
        {Assert.NotNull(row.GetComponent<Button>());Assert.NotNull(row.detailsButton);Assert.NotNull(row.details);Assert.NotNull(row.summary);Assert.NotNull(row.source);Assert.NotNull(row.art);Assert.NotNull(row.badge);}
        Assert.AreEqual(4,root.Cast<Transform>().Count(t=>t.GetComponent<Button>()!=null&&!t.name.StartsWith("Offer")));
        Assert.NotNull(bank.dialogs.Single(v=>v.id=="RewardChoice").root.GetComponent<Ui61Shop>());
    }
}
