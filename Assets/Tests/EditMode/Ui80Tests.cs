using System.IO;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public sealed class Ui80Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    [Test]public void CameraDefaultsMigrateOnceAndCustomZoomIsClampedToTheNewRange()
    {
        var oldDefault=new LegionProfile{cameraSize=7.2f,cameraRevision=1};ProgressionRules.EnsureFields(oldDefault);Assert.AreEqual(4.8f,oldDefault.cameraSize,.001f);Assert.AreEqual(2,oldDefault.cameraRevision);
        oldDefault.cameraSize=7.2f;ProgressionRules.EnsureFields(oldDefault);Assert.AreEqual(7.2f,oldDefault.cameraSize,.001f);
        var custom=new LegionProfile{cameraSize=6,cameraRevision=1};ProgressionRules.EnsureFields(custom);Assert.AreEqual(6,custom.cameraSize,.001f);
        var tooFar=new LegionProfile{cameraSize=12,cameraRevision=1};ProgressionRules.EnsureFields(tooFar);Assert.AreEqual(7.2f,tooFar.cameraSize,.001f);Assert.True(LegionMetaService.IsValid(tooFar));
    }
    [Test]public void EntireEngineerSentenceRendersInOneFontIncludingLiAndXian()
    {
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Resources/Art/Research55/Research55Black SDF.asset");string phrase="可修理机械单位，也有一定作战能力；优先维修，空闲时攻击。";
        foreach(char c in phrase)Assert.True(font.characterLookupTable.ContainsKey(c),c.ToString());
        var root=new GameObject("EngineerFont80",typeof(Canvas));try
        {
            var label=new GameObject("Text",typeof(RectTransform));label.transform.SetParent(root.transform,false);var text=label.AddComponent<TextMeshProUGUI>();text.font=font;text.fontSharedMaterial=font.material;text.text=phrase;text.fontSize=30;text.enableAutoSizing=false;text.rectTransform.sizeDelta=new Vector2(700,200);Canvas.ForceUpdateCanvases();text.ForceMeshUpdate(true,true);
            Assert.AreEqual(phrase.Length,text.textInfo.characterCount);for(int i=0;i<text.textInfo.characterCount;i++){var c=text.textInfo.characterInfo[i];Assert.AreSame(font,c.fontAsset,c.character.ToString());Assert.AreEqual(30,c.pointSize);}
        }finally{Object.DestroyImmediate(root);}
    }
    [Test]public void BiteArtIsFlatRedAndStartsAtAnExact120DegreeOpening()
    {
        Assert.AreEqual(120,EnemyMeleeVfx77.InitialOpeningAngle);string svg=File.ReadAllText("ArtProduction/EnemyMelee80/frame-0.svg");Assert.That(svg,Does.Contain("rotate(-60)").And.Contain("rotate(60)"));
        var upper=Quaternion.Euler(0,0,-60)*Vector3.right;var lower=Quaternion.Euler(0,0,60)*Vector3.right;Assert.AreEqual(120,Vector3.Angle(upper,lower),.001f);
        var tex=new Texture2D(2,2);try
        {
            tex.LoadImage(File.ReadAllBytes("Assets/Resources/Art/EnemyMelee80/Clamp.png"));int colored=0;foreach(var pixel in tex.GetPixels32())if(pixel.a>220){colored++;Assert.That(pixel.r,Is.InRange(220,225));Assert.LessOrEqual(pixel.g,1);Assert.LessOrEqual(pixel.b,1);}Assert.Greater(colored,1000);
        }finally{Object.DestroyImmediate(tex);}
        var frames=EnemyMeleeVfx77.LoadFrames();Assert.AreEqual(5,frames.Length);Assert.True(frames.All(s=>s.name.StartsWith("EnemyClamp80_")));
    }
    [Test]public void HudSliderChangesCameraImmediatelySynchronizesSettingsAndBlocksMovementWhileDragging()
    {
        var root=new GameObject("Zoom80Test",typeof(RectTransform),typeof(Slider));try
        {
            var game=root.AddComponent<LegionGameController>();var profile=new LegionProfile();var world=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),profile,0,80);typeof(LegionGameController).GetField("<World>k__BackingField",F).SetValue(game,world);
            var cameraGo=new GameObject("ZoomCamera",typeof(Camera));cameraGo.transform.SetParent(root.transform,false);game.battleCamera=cameraGo.GetComponent<Camera>();game.battleCamera.orthographic=true;
            var control=root.AddComponent<BattleHudZoom80>();control.slider=root.GetComponent<Slider>();control.Bind(game,profile);
            Assert.AreEqual(40,control.slider.value,.001f);Assert.AreEqual(60,control.slider.maxValue);
            control.slider.value=100;Assert.AreEqual(7.2f,profile.cameraSize,.001f);Assert.AreEqual(7.2f,game.battleCamera.orthographicSize,.001f);
            control.slider.value=20;Assert.AreEqual(2.4f,profile.cameraSize,.001f);Assert.AreEqual(2.4f,game.battleCamera.orthographicSize,.001f);
            profile.cameraSize=4.8f;typeof(BattleHudZoom80).GetMethod("LateUpdate",F).Invoke(control,null);Assert.AreEqual(40,control.slider.value,.001f);
            world.SetMoveInput(Vector2.right);control.OnPointerDown(null);Assert.True((bool)typeof(LegionGameController).GetField("cameraZoomDragging",F).GetValue(game));
            typeof(LegionGameController).GetMethod("ReadInput",F).Invoke(game,null);Assert.AreEqual(Vector2.zero,typeof(CombatWorld).GetField("input",F).GetValue(world));
            control.OnPointerUp(null);Assert.False((bool)typeof(LegionGameController).GetField("cameraZoomDragging",F).GetValue(game));
            Assert.AreEqual(2.4f,BattleHudZoom80.SizeForPercent(-20),.001f);Assert.AreEqual(7.2f,BattleHudZoom80.SizeForPercent(200),.001f);
        }finally{Object.DestroyImmediate(root);}
    }
    [Test]public void SavedSliderStaysInTheHeaderBlankAreaBesideTheStageTime()
    {
        var setup=EditorSceneManager.GetSceneManagerSetup();try
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity");var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var slider=bank.GetComponentInChildren<BattleHudZoom80>(true);Assert.NotNull(slider);Assert.NotNull(slider.slider.handleRect);Assert.NotNull(slider.slider.fillRect);
            Assert.AreEqual("Telemetry",slider.transform.parent.name);var r=(RectTransform)slider.transform;Assert.Greater(r.anchorMin.x,.6f);Assert.Less(r.anchorMax.x,.9f);Assert.Less(r.anchorMax.y,.55f);
        }finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
}
