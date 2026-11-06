using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
[InitializeOnLoad]public static class UnityRemotePortrait93
{
 static double next;static float lastAspect;
 static UnityRemotePortrait93(){EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.ExitingEditMode&&Enabled()){UiPhonePreview.SetGameSizeOnly(1080,2400);lastAspect=.45f;}};EditorApplication.update+=Poll;}
 static bool Enabled()=>!string.IsNullOrEmpty(EditorSettings.unityRemoteDevice)&&!string.Equals(EditorSettings.unityRemoteDevice,"None",StringComparison.OrdinalIgnoreCase);
 static void Poll()
 {
  if(!EditorApplication.isPlaying||!Enabled()||EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+1;
  var type=typeof(InputSystem).Assembly.GetType("UnityEngine.InputSystem.UnityRemoteSupport");if(type==null)return;const BindingFlags flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
  var connected=type.GetProperty("isConnected",flags);if(connected==null||!(bool)connected.GetValue(null))return;var field=type.GetField("s_State",flags);if(field==null)return;var state=field.GetValue(null);var sizeField=state.GetType().GetField("screenSize",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);if(sizeField==null)return;var size=(Vector2)sizeField.GetValue(state);if(size.x<=0||size.y<=size.x)return;float aspect=size.x/size.y;if(Mathf.Abs(aspect-lastAspect)<.002f)return;lastAspect=aspect;UiPhonePreview.SetGameSizeOnly(1080,Mathf.RoundToInt(1080/aspect));
 }
}
