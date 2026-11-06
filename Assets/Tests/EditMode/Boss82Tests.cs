using System;
using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public sealed class Boss82Tests
{
 const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
 CombatWorld World()=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,82);
 static void Time(CombatWorld w,float t)=>typeof(CombatWorld).GetField("clock",F).SetValue(w,(double)t);
 static object Call(CombatWorld w,string m,params object[] a)=>typeof(CombatWorld).GetMethod(m,F).Invoke(w,a);
 [TestCase(0,false,0)][TestCase(199.99f,false,0)][TestCase(200,false,1)][TestCase(399.99f,false,1)][TestCase(400,false,3)][TestCase(600,false,3)][TestCase(540,true,7)]
 public void StarsDependOnlyOnProgressAndVictory(float t,bool victory,int mask)=>Assert.AreEqual(mask,CombatMath.ProgressStarMask(t,victory));
 [Test]public void TimeStarsNeverUnlockAStageAndLegacyClearsRemainCleared()
 {
  var p=new LegionProfile();ProgressionRules.EnsureFields(p);p.stageStars[0]=3;Assert.False(p.IsStageCleared(0));Assert.False(p.IsStageUnlocked(1));p.stageStars[0]=7;Assert.True(p.IsStageCleared(0));Assert.True(p.IsStageUnlocked(1));
  p=new LegionProfile();p.stageStars[0]=1;p.stageStars[1]=3;p.stageStars[2]=5;ProgressionRules.EnsureFields(p);for(int i=0;i<3;i++){Assert.AreEqual(7,p.stageStars[i]);Assert.True(p.IsStageCleared(i));}
 }
 [TestCase("E01")][TestCase("E07")][TestCase("B01")][TestCase("B02")]
 public void StageStrengthScalesOnlyHpAndAttack(string id)
 {
  var w=World();float previous=w.Stage.enemyStrength;try{w.Stage.enemyStrength=1;var a=w.Spawn(w.Config.Unit(id),new Vector2(20,20));w.Stage.enemyStrength=1.5f;var b=w.Spawn(w.Config.Unit(id),new Vector2(30,30));Assert.AreEqual(a.maxHp*1.5f,b.maxHp,.02f);Assert.AreEqual(a.attack*1.5f,b.attack,.002f);Assert.AreEqual(a.armor,b.armor);Assert.AreEqual(a.speed,b.speed);Assert.AreEqual(a.range,b.range);Assert.AreEqual(a.interval,b.interval);}finally{w.Stage.enemyStrength=previous;}
 }
 [Test]public void BossBarrageFiresExactlyTenRotatingShotsAndDefersOnPoolPressure()
 {
  var w=World();var b=w.Spawn(w.Config.Unit("B02"),new Vector2(20,20));Time(w,5);Call(w,"BossBarrageTick",b);Assert.AreEqual(1,w.Projectiles.Count(p=>p.active));Assert.AreEqual(9,b.barrageShotsRemaining);Call(w,"BossBarrageTick",b);Assert.AreEqual(1,w.Projectiles.Count(p=>p.active));
  for(int i=1;i<10;i++){Time(w,5+i*.12f);Call(w,"BossBarrageTick",b);}var shots=w.Projectiles.Where(p=>p.active).ToArray();Assert.AreEqual(10,shots.Length);Assert.Zero(b.barrageShotsRemaining);Assert.Zero(w.TeachingShotCount);
  for(int i=1;i<10;i++)Assert.AreEqual(36,Vector2.SignedAngle(shots[i-1].destination-shots[i-1].position,shots[i].destination-shots[i].position),.002f);
  foreach(var p in w.Projectiles)p.active=true;Time(w,13);Call(w,"BossBarrageTick",b);Assert.AreEqual(10,b.barrageShotsRemaining);Assert.AreEqual(1,w.ProjectilePressure);
  w.Projectiles[0].active=false;Call(w,"BossBarrageTick",b);Assert.AreEqual(9,b.barrageShotsRemaining);b.hp=0;Call(w,"LinearProjectile",w.Projectiles[0],.05f);Assert.False(w.Projectiles[0].active);
 }
 [Test]public void BossAssetsAndCodexRatingsAreComplete()
 {
  var w=World();foreach(var id in new[]{"B01","B02"}){var d=w.Config.Unit(id);Assert.AreEqual(id=="B01"?9600:6864,d.hp);Assert.AreEqual(1.4f,d.visualScale);Assert.AreSame(Resources.Load<Sprite>("Art/Boss82/"+id),Resources.Load<GameObject>(d.prefabKey).GetComponent<LegionUnitView>().body.sprite);}
  var font=Resources.Load<TMP_FontAsset>("Art/Codex56/Codex56Black SDF");Assert.True(font.HasCharacter('极'));
  foreach(var d in w.Config.Data.units.Where(d=>d.IsEnemy)){foreach(var text in new[]{EnemyRatings82.Health(d),EnemyRatings82.Armor(d),EnemyRatings82.Attack(d),EnemyRatings82.Speed(d)})Assert.False(text.Any(char.IsDigit));}
 }
 [Test]public void ResearchFourSubtitlesHaveThickBlackOutlineAndResultLabelsMatchProgress()
 {
  var setup=EditorSceneManager.GetSceneManagerSetup();try{
   var home=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var bank=home.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var root=bank.pages.Single(v=>v.id=="Research").root;var lines=root.GetComponentsInChildren<TMP_Text>(true).Where(t=>t.fontSharedMaterial.name=="ResearchSubline82").ToArray();Assert.AreEqual(4,lines.Length);foreach(var t in lines){Assert.AreEqual(.28f,t.fontSharedMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth),.001f);Assert.AreEqual(Color.black,t.fontSharedMaterial.GetColor(ShaderUtilities.ID_OutlineColor));}
   var game=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity");var texts=game.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Ui54ResultPresentation>(true)).Single().GetComponentsInChildren<TMP_Text>(true);Assert.AreEqual("33%进度",texts.Single(t=>t.name=="UI54Goal0").text);Assert.AreEqual("67%进度",texts.Single(t=>t.name=="UI54Goal1").text);Assert.AreEqual("击败Boss",texts.Single(t=>t.name=="UI54Goal2").text);Assert.AreEqual("生还",texts.Single(t=>t.name=="Column1").text);
  }finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}
 }
}
