using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public sealed class Combat77Tests
{
    CombatWorld World()=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),8,77);
    [Test]public void BiteHasFiveSpritesWithTheSameEnemySideHinge()
    {
        var frames=EnemyMeleeVfx77.LoadFrames();Assert.AreEqual(5,frames.Length);
        for(int i=0;i<5;i++){Assert.That(frames[i].name,Does.EndWith("_"+i));Assert.AreEqual(24,frames[i].pivot.x,.001f);Assert.AreEqual(0,frames[i].bounds.center.y,.001f);Assert.AreEqual(frames[0].bounds.min.x,frames[i].bounds.min.x,.001f);}
        Assert.AreEqual(0,EnemyMeleeVfx77.FrameAt(0));Assert.AreEqual(4,EnemyMeleeVfx77.FrameAt(.18f));Assert.AreEqual(4,EnemyMeleeVfx77.FrameAt(.3f));
        Assert.AreEqual(1,EnemyMeleeVfx77.AlphaAt(.18f));Assert.AreEqual(1,EnemyMeleeVfx77.AlphaAt(.2f),.001f);Assert.AreEqual(.5f,EnemyMeleeVfx77.AlphaAt(.29f),.001f);Assert.AreEqual(0,EnemyMeleeVfx77.AlphaAt(.38f),.001f);
    }
    [Test]public void DirectionAndPositionAreCapturedOnceAndTheLastFrameFadesWithoutTracking()
    {
        var w=World();var enemy=w.Spawn(w.Config.Unit("E07"),new Vector2(30,30));var target=w.Spawn(w.Config.Unit("U01"),new Vector2(30.4f,30.4f));var root=new GameObject("Bite77Test");try
        {
            var fx=root.AddComponent<EnemyMeleeVfx77>();Assert.True(fx.Emit(enemy,target,5));var r=root.GetComponentInChildren<SpriteRenderer>();var position=r.transform.position;var rotation=r.transform.rotation;var scale=r.transform.localScale;
            Assert.AreEqual(45,r.transform.eulerAngles.z,.001f);Assert.Greater(Vector2.Dot((Vector2)position-enemy.position-Vector2.up*.25f,(target.position-enemy.position).normalized),0);
            enemy.position+=Vector2.left*10;target.position+=Vector2.down*10;enemy.generation++;target.generation++;
            fx.Present(5.18f);Assert.AreSame(EnemyMeleeVfx77.LoadFrames()[4],r.sprite);Assert.AreEqual(1,r.color.a);fx.Present(5.29f);Assert.AreSame(EnemyMeleeVfx77.LoadFrames()[4],r.sprite);Assert.AreEqual(.5f,r.color.a,.001f);
            Assert.AreEqual(position,r.transform.position);Assert.AreEqual(rotation,r.transform.rotation);Assert.AreEqual(scale,r.transform.localScale);
            var frame=r.sprite;float alpha=r.color.a;fx.Present(5.29f);Assert.AreSame(frame,r.sprite);Assert.AreEqual(alpha,r.color.a);fx.Present(5.4f);Assert.False(r.enabled);
        }finally{Object.DestroyImmediate(root);}
    }
    [Test]public void BiteSizeGrowsWithEnemyBodyAndPoolRemainsBounded()
    {
        var w=World();var small=w.Spawn(w.Config.Unit("E07"),new Vector2(30,30));var large=w.Spawn(w.Config.Unit("E02"),small.position);large.isElite=true;var target=w.Spawn(w.Config.Unit("U01"),small.position+Vector2.right*.2f);var root=new GameObject("Bite77Scale");try
        {
            var fx=root.AddComponent<EnemyMeleeVfx77>();fx.Emit(small,target,0);fx.Emit(large,target,0);var renderers=root.GetComponentsInChildren<SpriteRenderer>();Assert.Greater(renderers[1].transform.localScale.x,renderers[0].transform.localScale.x);
            Assert.False(fx.Emit(target,small,0));for(int i=0;i<500;i++)Assert.True(fx.Emit(small,target,0));Assert.AreEqual(EnemyMeleeVfx77.Capacity,root.GetComponentsInChildren<SpriteRenderer>().Length);
            fx.Clear();Assert.True(root.GetComponentsInChildren<SpriteRenderer>().All(r=>!r.enabled));fx.Present(0);Assert.True(root.GetComponentsInChildren<SpriteRenderer>().All(r=>!r.enabled));
        }finally{Object.DestroyImmediate(root);}
    }
    [Test]public void PauseTemplateHasOnlyThreeFullWidthControlsAndTerminalArt()
    {
        var setup=EditorSceneManager.GetSceneManagerSetup();var scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity");try
        {
            var root=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single().dialogs.Single(v=>v.id=="LegionPause").root;
            Assert.That(root.GetComponent<Image>().sprite.name,Is.EqualTo("Background"));Assert.IsNull(root.GetComponent<Ui54Skin>());Assert.IsNull(root.Find("UI54Briefing"));
            var buttons=root.GetComponentsInChildren<Button>(true).OrderBy(b=>b.GetComponent<UiSceneNode>().slot).ToArray();Assert.AreEqual(3,buttons.Length);
            string[] names={"继续作战","撤离并结算","设置"};for(int i=0;i<3;i++){Assert.AreEqual(names[i],buttons[i].name);Assert.AreEqual(i,buttons[i].GetComponent<UiSceneNode>().slot);var r=(RectTransform)buttons[i].transform;Assert.Greater(r.anchorMax.x-r.anchorMin.x,.8f);Assert.NotNull(buttons[i].GetComponent<Ui61ShopSkin>());}
        }finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
}
