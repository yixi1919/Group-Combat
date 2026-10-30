using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
public sealed class Balance67Tests
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    [Test]public void LarvaScheduledSelectionDoublesBirthsForRegularAndSummonedButKeepsEnemyCap()
    {
        var w=new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,67);var spawn=typeof(CombatWorld).GetMethod("SpawnScheduled",F);
        spawn.Invoke(w,new object[]{w.Config.Unit("E07"),Vector2.zero,false,0});Assert.AreEqual(2,w.EnemyCount);
        spawn.Invoke(w,new object[]{w.Config.Unit("E07"),Vector2.one,true,9});Assert.AreEqual(4,w.EnemyCount);Assert.AreEqual(2,w.Entities.Count(u=>u.Alive&&u.summoned));
        spawn.Invoke(w,new object[]{w.Config.Unit("E08"),Vector2.one,false,0});Assert.AreEqual(5,w.EnemyCount);
        for(int i=0;i<200;i++)spawn.Invoke(w,new object[]{w.Config.Unit("E07"),Vector2.one,false,0});Assert.AreEqual(160,w.EnemyCount);
    }
    [Test]public void CodexNamesUseOneSizeAndAllGlyphsComeFromTheirPrimaryFont()
    {
        var setup=EditorSceneManager.GetSceneManagerSetup();try
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var page=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Ui56Codex>(true)).Single(p=>p.overview);
            var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");foreach(var e in page.entries){Assert.False(e.title.enableAutoSizing);Assert.AreEqual(42,e.title.fontSize);foreach(var d in config.units.Where(u=>u.IsEnemy))foreach(char c in d.displayName)Assert.True(e.title.font.characterLookupTable.ContainsKey(c),d.displayName+"："+c);}
        }finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
    }
}
