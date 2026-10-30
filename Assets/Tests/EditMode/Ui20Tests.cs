using System.Linq;
using Legion;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public sealed class Ui20Tests
{
    [Test]public void AllSixtyThreeThemeAssetsResolveFromNewArtAndSkinsHaveNativeBorders()
    {
        Assert.That(LegionUiAssets.Names.Length+LegionUiSkin.Names.Length,Is.EqualTo(63));
        foreach(var name in LegionUiAssets.Names){var sprite=LegionUiAssets.Load(name);Assert.NotNull(sprite,name);Assert.That(AssetDatabase.GetAssetPath(sprite),Does.StartWith("Assets/Resources/Art/Ui39/Icons/"));}
        foreach(var name in LegionUiSkin.Names){var sprite=LegionUiSkin.Load(name);Assert.NotNull(sprite,name);Assert.That(AssetDatabase.GetAssetPath(sprite),Does.StartWith("Assets/Resources/Art/Ui39/Skins/"));if(!name.StartsWith("Background"))Assert.Greater(sprite.border.x,0,name);}
    }
    [Test]public void ButtonsNavigationAndFramesUseImportedSpritesAndKeepTheirInteractions()
    {
        var root=new GameObject("UI20Test");try
        {
            var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");var ui=new LegionUi(root.transform,font);int clicks=0;var blue=ui.Button(ui.Root,"返回",.1f,.1f,.3f,.1f,()=>clicks++);var gold=ui.Button(ui.Root,"确认进入",.1f,.2f,.3f,.1f,()=>clicks++);var green=ui.Button(ui.Root,"广告刷新",.1f,.3f,.3f,.1f,()=>clicks++);var disabled=ui.Button(ui.Root,"锁定",.1f,.4f,.3f,.1f,()=>{},false);
            Assert.AreSame(LegionUiSkin.Load("ButtonBlue"),blue.image.sprite);Assert.AreSame(LegionUiSkin.Load("ButtonGold"),gold.image.sprite);Assert.AreSame(LegionUiSkin.Load("ButtonGreen"),green.image.sprite);Assert.AreSame(LegionUiSkin.Load("ButtonDisabled"),disabled.image.sprite);Assert.False(disabled.interactable);blue.onClick.Invoke();gold.onClick.Invoke();green.onClick.Invoke();Assert.That(clicks,Is.EqualTo(3));
            var nav=ui.Navigation("任务",LegionUiIcon.Kind.Task,0,()=>{});ui.SelectNavigation(nav,true);Assert.AreSame(LegionUiSkin.Load("TabSelected"),nav.image.sprite);ui.SelectNavigation(nav,false);Assert.AreSame(LegionUiSkin.Load("TabIdle"),nav.image.sprite);
            var panel=ui.Box(ui.Root,"OfferTest",.1f,.1f,.5f,.2f,LegionUi.Panel);ui.Frame(panel,new Color(.79f,.43f,1));Assert.AreSame(LegionUiSkin.Load("CardRare"),panel.GetComponent<Image>().sprite);Assert.That(root.GetComponentsInChildren<LegionUiFrame>(true).Length,Is.Zero);
            var texts=root.GetComponentsInChildren<TMP_Text>();Assert.True(texts.All(t=>!t.raycastTarget));Assert.AreSame(texts[0].fontSharedMaterial,texts[1].fontSharedMaterial);Assert.Greater(texts[0].fontSharedMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth),0);
        }finally{Object.DestroyImmediate(root);}
    }
    [Test]public void SlidersKeepTheirValueAndRaycastRolesWithPaintedTrackFillAndHandle()
    {
        var root=new GameObject("UI20SliderTest");try
        {
            var ui=new LegionUi(root.transform,AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset"));float changed=-1;var slider=ui.Slider(ui.Root,"Volume",.1f,.1f,.7f,0,1,.5f,v=>changed=v);slider.value=.2f;Assert.That(changed,Is.EqualTo(.2f).Within(.001));Assert.That(slider.fillRect.anchorMax.x,Is.EqualTo(.2f).Within(.001));Assert.AreSame(LegionUiSkin.Load("ProgressFill"),slider.fillRect.GetComponent<Image>().sprite);Assert.AreSame(LegionUiSkin.Load("SliderHandle"),slider.handleRect.GetComponent<Image>().sprite);
        }finally{Object.DestroyImmediate(root);}
    }
}
