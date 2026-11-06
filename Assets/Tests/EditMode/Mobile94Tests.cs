using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class Mobile94Tests
{
 [Test] public void JoystickUsesRelativeDirectionAndDeadZone()
 {
  Assert.AreEqual(Vector2.zero,MobileTouchFeedback94.Direction(new Vector2(100,200),new Vector2(105,205),12));
  foreach(var direction in new[]{Vector2.up,Vector2.down,Vector2.left,Vector2.right,new Vector2(1,1).normalized})
   Assert.Less(Vector2.Distance(direction,MobileTouchFeedback94.Direction(new Vector2(500,300),new Vector2(500,300)+direction*80,12)),.0001f);
 }
 [Test] public void PanelInsetsAreStableAcrossRepeatedLayout()
 {
  var root=new GameObject("Panel",typeof(RectTransform));
  try{
   var child=new GameObject("Label",typeof(RectTransform));child.transform.SetParent(root.transform,false);
   var r=(RectTransform)child.transform;r.anchorMin=new Vector2(0,.1f);r.anchorMax=new Vector2(1,.9f);
   var inset=root.AddComponent<UiPanelInset94>();inset.Apply(true);var min=r.anchorMin;var max=r.anchorMax;inset.Apply(true);
   Assert.AreEqual(min,r.anchorMin);Assert.AreEqual(max,r.anchorMax);Assert.Greater(min.x,0);Assert.Less(max.x,1);
  }finally{Object.DestroyImmediate(root);}
 }
}
