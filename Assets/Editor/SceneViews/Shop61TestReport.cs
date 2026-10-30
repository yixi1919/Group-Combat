using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
public static class Shop61TestReport
{
    public static void ReadLast()
    {
        var asm=typeof(TestRunnerApi).Assembly;var type=asm.GetType("TestRunner.Callbacks.WindowResultUpdaterDataHolder");
        var instance=type.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);
        var list=new List<object>();foreach(var item in (IEnumerable)type.GetField("CachedResults").GetValue(instance))list.Add(item);
        var windowType=asm.GetType("UnityEditor.TestTools.TestRunner.TestRunnerWindow");
        foreach(var window in Resources.FindObjectsOfTypeAll(windowType))
        {
            var gui=windowType.GetField("m_PlayModeTestListGUI",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(window);if(gui==null)continue;
            foreach(var item in (IEnumerable)gui.GetType().GetProperty("newResultList").GetValue(gui))list.Add(item);
        }
        var results=list.Where(r=>!(bool)r.GetType().GetField("isSuite").GetValue(r)).GroupBy(r=>(string)r.GetType().GetField("fullName").GetValue(r)).Select(g=>g.Last()).ToArray();
        File.WriteAllText("Development/Shop61/last-test-results.json","["+string.Join(",",results.Select(r=>JsonUtility.ToJson(r,true)))+"]");
    }
}
