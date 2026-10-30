using System;
using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Refreshes visual assets only. Never decodes balance data or writes player saves.</summary>
public static class LegionBlackContourArt
{
    private const string Output="Development/Verification12";
    [Serializable]private sealed class Entry{public string id,spriteGuid,prefabGuid;public int textureWidth,textureHeight;public float bodyScale,pivotX,pivotY;}
    [Serializable]private sealed class Audit{public int count;public Entry[] units;}
    [Serializable]private sealed class BuildResult{public string result;public int errors,warnings;public long bytes;}
    [MenuItem("Legion/Art/Refresh Black Contour Units")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play mode before refreshing art.");
        Directory.CreateDirectory(Output);
        FieldScifiArtImporter.BuildArt();LegionProjectBuilder.RefreshUnitArt();
        var config=AssetDatabase.LoadAssetAtPath<LegionGameConfig>("Assets/Resources/Legion/GameConfig.asset");LegionConfigRepository.Validate(config);
        var entries=config.units.Select(d=>{
            string spritePath="Assets/Resources/"+d.spriteKey+".png",prefabPath="Assets/Resources/"+d.prefabKey+".prefab";
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);var view=prefab.GetComponent<LegionUnitView>();
            if(sprite==null||view==null||view.body.sprite!=sprite||view.shadow==null)throw new InvalidDataException("Invalid visual binding: "+d.id);
            var importer=(TextureImporter)AssetImporter.GetAtPath(spritePath);
            return new Entry{id=d.id,spriteGuid=AssetDatabase.AssetPathToGUID(spritePath),prefabGuid=AssetDatabase.AssetPathToGUID(prefabPath),textureWidth=sprite.texture.width,textureHeight=sprite.texture.height,bodyScale=view.body.transform.localScale.x,pivotX=importer.spritePivot.x,pivotY=importer.spritePivot.y};
        }).ToArray();
        File.WriteAllText(Output+"/art-audit.json",JsonUtility.ToJson(new Audit{count=entries.Length,units=entries},true));
        RenderPreview(config,false);RenderPreview(config,true);EditorSettings.enterPlayModeOptionsEnabled=false;AssetDatabase.SaveAssets();
        Debug.Log("Black contour art refreshed and rendered: "+entries.Length+" units. Balance SOs were not rebuilt.");
    }
    public static void RenderPreview(LegionGameConfig config,bool crowd,string outputDir=Output,bool environment=false,int biome=-1)
    {
        Directory.CreateDirectory(outputDir);
        int width=crowd?540:1080,height=crowd?960:1280;
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(width,height,24);var texture=new Texture2D(width,height,TextureFormat.RGB24,false);var active=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("ArtReviewCamera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=new Vector3(0,0,-10);camera.orthographic=true;camera.orthographicSize=crowd?7.3f:3.65f;camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.17f,.21f,.23f);camera.targetTexture=rt;
            var ordered=config.units.OrderBy(d=>d.IsBoss?2:d.IsEnemy?1:0).ToArray();
            if(!crowd)
            {
                for(int i=0;i<ordered.Length;i++)
                {
                    int col=i%4,row=i/4;var point=new Vector2(-2.25f+col*1.5f,2.1f-row*1.72f);
                    Spawn(scene,ordered[i],point,i+1,ordered[i].IsBoss?.65f:1);
                }
            }
            else
            {
                var enemies=ordered.Where(d=>d.IsEnemy&&!d.IsBoss).ToArray();var allies=ordered.Where(d=>!d.IsEnemy).ToArray();
                for(int i=0;i<108;i++){int col=i%9,row=i/9;Spawn(scene,enemies[i%enemies.Length],new Vector2(-3.5f+col*.88f,5.2f-row*.7f),i+1,1);}
                for(int i=0;i<30;i++){int col=i%6,row=i/6;Spawn(scene,allies[i%allies.Length],new Vector2(-1.25f+col*.5f,-4.3f-row*.32f),i+200,1);}
                Spawn(scene,ordered.First(d=>d.kind==UnitKind.Warlord),new Vector2(2.6f,-3.6f),400,1);
            }
            if(environment){if(biome>=0)Biomes14Preview.AddEnvironment(scene,biome);else Shop10WorldPreview.AddEnvironment(scene);}
            Labels(scene,camera,ordered,crowd,width,height);Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,width,height),0,0);texture.Apply();
            File.WriteAllBytes(outputDir+(crowd?"/crowd-139-units.png":"/unit-lineup.png"),texture.EncodeToPNG());
        }
        finally{RenderTexture.active=active;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(rt);}
    }
    private static void Spawn(Scene scene,UnitDefinitionSO d,Vector2 point,int id,float previewScale)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/"+d.prefabKey+".prefab");var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);foreach(var t in go.GetComponentsInChildren<Transform>())t.gameObject.layer=31;
        var unit=new UnitRuntime(id);unit.Reset(d,id,point,0);unit.hp=unit.maxHp=d.hp;unit.targetSlot=0;unit.direction=Vector2.right;
        var view=go.GetComponent<LegionUnitView>();view.Bind(unit);view.Present(1,1);go.transform.localScale*=previewScale;
    }
    private static void Labels(Scene scene,Camera camera,UnitDefinitionSO[] units,bool crowd,int width,int height)
    {
        var go=new GameObject("ReviewLabels",typeof(Canvas),typeof(CanvasScaler));SceneManager.MoveGameObjectToScene(go,scene);go.layer=31;var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;canvas.sortingOrder=30000;
        var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(width,height);
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");
        if(crowd){Label(go.transform,font,"139单位站场预览 · 黑色描边 / 局部鲜艳色",new Vector2(.04f,.94f),new Vector2(.96f,.985f),23);return;}
        for(int i=0;i<units.Length;i++){int col=i%4,row=i/4;float footY=.5f+(2.1f-row*1.72f)/7.3f;Label(go.transform,font,units[i].id+"  "+units[i].displayName,new Vector2(col*.25f,footY-.060f),new Vector2((col+1)*.25f,footY-.015f),25);}
    }
    private static void Label(Transform parent,TMP_FontAsset font,string value,Vector2 min,Vector2 max,int size)
    {
        var go=new GameObject(value,typeof(RectTransform));go.transform.SetParent(parent,false);go.layer=31;var text=go.AddComponent<TextMeshProUGUI>();text.font=font;text.fontSize=size;text.color=new Color(.9f,.93f,.95f);text.alignment=TextAlignmentOptions.Center;text.text=value;text.raycastTarget=false;var rect=(RectTransform)go.transform;rect.anchorMin=min;rect.anchorMax=max;rect.offsetMin=rect.offsetMax=Vector2.zero;
    }
    public static void BuildWindows()
    {
        PlayerSettings.bundleVersion="0.9.11";EditorSettings.enterPlayModeOptionsEnabled=false;PlayerSettings.SetPreloadedAssets(new[]{AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/InputSystem_Actions.inputactions")});AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Bootstrap.unity","Assets/Scenes/LegionBase.unity","Assets/Scenes/GamePlay.unity"},locationPathName="Builds/Windows/LegionSurvivors.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development|BuildOptions.CompressWithLz4|BuildOptions.DetailedBuildReport});
        File.WriteAllText(Output+"/build-result.json",JsonUtility.ToJson(new BuildResult{result=report.summary.result.ToString(),errors=(int)report.summary.totalErrors,warnings=(int)report.summary.totalWarnings,bytes=(long)report.summary.totalSize},true));
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Windows build failed.");
    }
}







