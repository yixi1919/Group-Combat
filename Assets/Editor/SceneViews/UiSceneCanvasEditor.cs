using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
[CustomEditor(typeof(UiSceneCanvas))]
public sealed class UiSceneCanvasEditor:Editor
{
    public override void OnInspectorGUI()
    {
        var bank=(UiSceneCanvas)target;
        EditorGUILayout.HelpBox("直接在 Scene 中调整实体的 RectTransform、图片和 TMP 字体。运行时只绑定数据；不要重新执行首次迁移，否则会覆盖手工布局。",MessageType.Info);
        using(new EditorGUI.DisabledScope(Application.isPlaying))
        {
            if(GUILayout.Button("手机竖屏预览 1080 × 1920"))UiPhonePreview.Show();
            using(new EditorGUILayout.HorizontalScope())
            {if(GUILayout.Button("9:19.5 长屏"))UiPhonePreview.Tall();if(GUILayout.Button("9:20 长屏"))UiPhonePreview.Taller();if(GUILayout.Button("3:4 平板"))UiPhonePreview.Tablet();}
            if(bank.pages.Count>0)
            {
                EditorGUILayout.LabelField("编辑主页",EditorStyles.boldLabel);
                foreach(var page in bank.pages)if(GUILayout.Button(PageName(page.id)))Show(bank,page,false);
            }
            EditorGUILayout.LabelField("编辑弹窗与模板",EditorStyles.boldLabel);
            foreach(var view in bank.dialogs)if(GUILayout.Button(view.id))Show(bank,view,true);
        }
        EditorGUILayout.Space();DrawDefaultInspector();
    }
    static string PageName(string id)=>id=="Tasks"?"任务":id=="Expedition"?"出征":id=="Research"?"研发":id=="Supply"?"补给":id;
    static void Show(UiSceneCanvas bank,UiSceneCanvas.View selected,bool dialog)
    {
        Undo.RecordObjects(bank.pages.Concat(bank.dialogs).Select(v=>(Object)v.root.gameObject).Concat(new Object[]{bank}).ToArray(),"Preview scene UI");
        foreach(var view in bank.pages.Concat(bank.dialogs))view.root.gameObject.SetActive(view==selected);
        foreach(var view in bank.dialogs)if(view.root.parent!=bank.safeArea)view.root.parent.gameObject.SetActive(dialog);
        bank.editorPage=selected.id;
        if(!dialog)
        {
            int theme=selected.id=="Tasks"?0:selected.id=="Expedition"?1:selected.id=="Supply"?3:2;
            var background=bank.safeArea.Find("Background")?.GetComponent<Image>();if(background!=null)LegionUiSkin.Apply(background,LegionUiSkin.BackgroundName(theme));
        }
        Selection.activeGameObject=selected.root.gameObject;SceneView.lastActiveSceneView?.FrameSelected();EditorSceneManager.MarkSceneDirty(bank.gameObject.scene);Canvas.ForceUpdateCanvases();
    }
}
