using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class UiPhonePreview
{
    const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    static int previewWidth=1080,previewHeight=1920;
    [MenuItem("Legion/UI/手机竖屏预览 1080×1920")]
    public static void Show()=>ShowSize(1080,1920);
    [MenuItem("Legion/UI/手机长屏预览 9比19.5")]
    public static void Tall()=>ShowSize(1080,2340);
    [MenuItem("Legion/UI/手机长屏预览 9比20")]
    public static void Taller()=>ShowSize(1080,2400);
    [MenuItem("Legion/UI/平板竖屏预览 3比4")]
    public static void Tablet()=>ShowSize(1536,2048);
    public static void ShowSize(int width,int height)
    {
        SetGameSizeOnly(width,height);
        FrameCanvas();EditorApplication.delayCall+=FrameCanvas;
    }
    public static void SetGameSizeOnly(int width,int height)
    {
        previewWidth=width;previewHeight=height;
        var assembly=typeof(Editor).Assembly;
        var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
        var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
        var sizes=singleton.GetProperty("instance",Flags).GetValue(null);
        var group=sizesType.GetProperty("currentGroup",Flags).GetValue(sizes);
        var groupType=group.GetType();
        int count=(int)groupType.GetMethod("GetTotalCount",Flags).Invoke(group,null),index=-1;
        var sizeType=assembly.GetType("UnityEditor.GameViewSize");
        for(int i=0;i<count;i++)
        {
            var entry=groupType.GetMethod("GetGameViewSize",Flags).Invoke(group,new object[]{i});
            if((int)sizeType.GetProperty("width",Flags).GetValue(entry)==width&&(int)sizeType.GetProperty("height",Flags).GetValue(entry)==height){index=i;break;}
        }
        if(index<0)
        {
            var kind=Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeType"),"FixedResolution");
            var size=Activator.CreateInstance(sizeType,new object[]{kind,width,height,"竖屏 "+width+"×"+height});
            groupType.GetMethod("AddCustomSize",Flags).Invoke(group,new[]{size});index=count;
        }
        var game=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
        game.GetType().GetProperty("selectedSizeIndex",Flags).SetValue(game,index);game.Repaint();
        }
    static void FrameCanvas()
    {
        Canvas.ForceUpdateCanvases();
        var bank=UnityEngine.Object.FindObjectOfType<Legion.UiSceneCanvas>();
        if(bank==null)return;
        var canvas=bank.GetComponent<Canvas>();if(canvas==null)canvas=bank.GetComponentInParent<Canvas>();
        // A world-space authoring canvas avoids the overlay canvas using Scene view's landscape viewport.
        Undo.RecordObject(canvas,"Phone UI authoring preview");canvas.renderMode=RenderMode.WorldSpace;
        var authored=(RectTransform)canvas.transform;Undo.RecordObject(authored,"Phone UI authoring preview");authored.sizeDelta=new Vector2(previewWidth,previewHeight);
        bank.GetComponent<Legion.UiPhoneLayout>()?.Apply();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Canvas.ForceUpdateCanvases();
        var r=(RectTransform)canvas.transform;var points=new Vector3[4];r.GetWorldCorners(points);var bounds=new Bounds(points[0],Vector3.zero);foreach(var point in points)bounds.Encapsulate(point);
        var scene=SceneView.lastActiveSceneView??EditorWindow.GetWindow<SceneView>();scene.in2DMode=true;scene.Frame(bounds,true);scene.Focus();scene.Repaint();
    }
}
