using System.Linq;
using System.Reflection;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class Combat86Tests
{
 const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 CombatWorld World()=>new CombatWorld(new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig")),new LegionProfile(),0,86);
 [Test]public void EveryAllyPrefabHasAnEditableFirePoint()
 {foreach(var d in Resources.Load<LegionGameConfig>("Legion/GameConfig").units.Where(u=>!u.IsEnemy)){var v=Resources.Load<GameObject>(d.prefabKey).GetComponent<LegionUnitView>();Assert.NotNull(v.firePoint,d.id);Assert.True(v.firePoint.IsChildOf(v.body.transform),d.id);}}
 [Test]public void ProjectileStartsAtMirroredFirePoint()
 {
  var w=World();var u=w.Spawn(w.Config.Unit("U02"),new Vector2(20,20));var target=w.Spawn(w.Config.Unit("E01"),new Vector2(25,20));var go=Object.Instantiate(Resources.Load<GameObject>(u.definition.prefabKey));try{
   var view=go.GetComponent<LegionUnitView>();view.Bind(u);u.direction=Vector2.right;view.Present(1,0);var right=view.FireOrigin(u);u.direction=Vector2.left;view.Present(1,0);var left=view.FireOrigin(u);Assert.AreEqual(right.x-u.position.x,u.position.x-left.x,.001f);Assert.AreEqual(right.y,left.y,.001f);Assert.Greater(right.x,u.position.x);
   w.ProjectileOrigin=view.FireOrigin;typeof(CombatWorld).GetMethod("Shoot",F).Invoke(w,new object[]{u,target,u.attack,false});var p=w.Projectiles.Single(p=>p.active);Assert.AreEqual(left,p.position);
  }finally{Object.DestroyImmediate(go);}
 }
 [Test]public void ArtilleryExplodesOnceEvenWhenNoTargetIsInside()
 {
  var w=World();var boss=w.Spawn(w.Config.Unit("B02"),new Vector2(20,20));var h=w.Hazards[0];h.active=true;h.sourceSlot=boss.slot;h.sourceGeneration=boss.generation;h.kind=HazardKind.Artillery;h.geometry=new SkillGeometry{shape=SkillShape.Circle,origin=Vector2.zero,radius=2};h.trigger=0;h.end=1;int count=0;w.ExplosionArtRequested+=(p,r,k)=>{count++;Assert.AreEqual(ExplosionKind.Grenade,k);};var tick=typeof(CombatWorld).GetMethod("HazardTick",F);tick.Invoke(w,new object[]{.05f});tick.Invoke(w,new object[]{.05f});Assert.AreEqual(1,count);Assert.AreEqual(6864,boss.definition.hp);
 }
}
