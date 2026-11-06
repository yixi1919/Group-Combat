using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public sealed class Mobile93Tests
{
 [Test]public void RuntimeInputAssetBindsTouchPositionAndPress()
 {var a=Resources.Load<InputActionAsset>("GameInputActions");Assert.True(a.FindAction("UI/Point",true).bindings.Any(b=>b.path=="<Touchscreen>/touch*/position"));Assert.True(a.FindAction("UI/Click",true).bindings.Any(b=>b.path=="<Touchscreen>/touch*/press"));}
 [Test]public void StageListScrollPreservesBindingParentsAndDoesNotDuplicateContent()
 {var root=new GameObject("StageList",typeof(RectTransform));try{var rect=root.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(1000,700);var row=new GameObject("Stage0",typeof(RectTransform),typeof(UiSceneNode));row.transform.SetParent(root.transform,false);var node=row.GetComponent<UiSceneNode>();node.logicalParent=root.transform;var scroll=root.AddComponent<UiExpeditionScroll93>();scroll.Arrange();scroll.Arrange();var s=root.GetComponent<ScrollRect>();Assert.NotNull(s);Assert.True(s.vertical);Assert.False(s.horizontal);Assert.AreEqual(1450,s.content.rect.height,.001f);Assert.AreSame(s.content,row.transform.parent);Assert.AreSame(root.transform,node.logicalParent);Assert.AreEqual(1,root.transform.childCount);}finally{Object.DestroyImmediate(root);}}
}
