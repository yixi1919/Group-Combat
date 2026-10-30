using System;
using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
public static class Death69Upgrade
{
    public static void AnimationPreview()
    {
        const string output="Development/Death69/Frames";Directory.CreateDirectory(output);var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(960,540,24);var pixels=new Texture2D(960,540,TextureFormat.RGB24,false);var old=RenderTexture.active;
        try
        {
            var cg=new GameObject("Death69 Animation Camera");SceneManager.MoveGameObjectToScene(cg,scene);var camera=cg.AddComponent<Camera>();camera.scene=scene;camera.transform.position=Vector3.back*10;camera.orthographic=true;camera.orthographicSize=1.6f;camera.targetTexture=rt;
            Biomes14Preview.AddEnvironment(scene,0);foreach(var r in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<SpriteRenderer>()))if(r.sprite==Resources.Load<Sprite>(LegionBiome.ObstacleKey(0)))UnityEngine.Object.DestroyImmediate(r.gameObject);
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));string[] ids={"E07","E08","E10"};var units=new UnitRuntime[3];var views=new GameObject[3];var fxGo=new GameObject("AnimationBurst");SceneManager.MoveGameObjectToScene(fxGo,scene);var fx=fxGo.AddComponent<LegionDeathBurst69>();
            for(int i=0;i<3;i++){var d=config.Unit(ids[i]);var u=units[i]=new UnitRuntime(i);u.Reset(d,i+1,new Vector2(-1.8f+i*1.8f,-.3f),0);u.hp=u.maxHp=d.hp;views[i]=(GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>(d.prefabKey),scene);var view=views[i].GetComponent<LegionUnitView>();view.Bind(u);view.Present(1,0);}
            for(int frame=0;frame<36;frame++)
            {
                float time=frame/30f;if(frame==9)for(int i=0;i<3;i++){units[i].hp=0;views[i].SetActive(false);fx.Emit(units[i],time);}fx.Present(time);camera.Render();RenderTexture.active=rt;pixels.ReadPixels(new Rect(0,0,960,540),0,0);pixels.Apply();File.WriteAllBytes(output+"/frame"+frame.ToString("000")+".png",pixels.EncodeToPNG());
            }
        }
        finally{RenderTexture.active=old;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(pixels);}
    }
    public static void Import()
    {
        const string path="Assets/Resources/Art/Death69/Burst.png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));int cell=tex.width/3,cellHeight=tex.height/2,size=Mathf.RoundToInt(Math.Min(cell,cellHeight)*.82f);
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=100;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.maxTextureSize=4096;imp.filterMode=FilterMode.Bilinear;imp.npotScale=TextureImporterNPOTScale.None;imp.SaveAndReimport();
        var fac=new SpriteDataProviderFactories();fac.Init();var provider=fac.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();var previous=provider.GetSpriteRects();var rects=new SpriteRect[6];
        for(int i=0;i<6;i++){string name="Burst"+i.ToString("00");var prior=previous.FirstOrDefault(s=>s.name==name);rects[i]=new SpriteRect{name=name,spriteID=prior!=null?prior.spriteID:GUID.Generate(),rect=new Rect((i%3)*cell+(cell-size)/2,tex.height-(i/3+1)*cellHeight+(cellHeight-size)/2,size,size),pivot=Vector2.one*.5f,alignment=SpriteAlignment.Center};}
        provider.SetSpriteRects(rects);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(s=>new SpriteNameFileIdPair(s.name,s.spriteID)));provider.Apply();imp.SaveAndReimport();UnityEngine.Object.DestroyImmediate(tex);
        var shader=Shader.Find("Legion/DeathBurstTint69");if(shader==null||!shader.isSupported)throw new InvalidOperationException("Death burst shader unavailable");
        const string materialPath="Assets/Resources/Art/Death69/BurstTint.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(material==null){material=new Material(shader);AssetDatabase.CreateAsset(material,materialPath);}material.shader=shader;material.color=Color.white;EditorUtility.SetDirty(material);AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Development/Death69");File.WriteAllText("Development/Death69/import.json","{\"frames\":6,\"duration\":0.24,\"transparent\":true}");Preview();
    }
    public static void Preview()
    {
        var scene=EditorSceneManager.NewPreviewScene();var rt=new RenderTexture(1200,650,24);var tex=new Texture2D(1200,650,TextureFormat.RGB24,false);var before=RenderTexture.active;
        try
        {
            var cameraGo=new GameObject("Death69 Review Camera");SceneManager.MoveGameObjectToScene(cameraGo,scene);var camera=cameraGo.AddComponent<Camera>();camera.scene=scene;camera.transform.position=Vector3.back*10;camera.orthographic=true;camera.orthographicSize=1.75f;camera.targetTexture=rt;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.70f,.53f,.31f);
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));string[] ids={"E07","E08","E10"};float[] times={0,.045f,.085f,.135f,.20f,.25f};
            for(int row=0;row<3;row++)for(int col=0;col<6;col++)
            {
                var go=new GameObject("BurstPreview");SceneManager.MoveGameObjectToScene(go,scene);var fx=go.AddComponent<LegionDeathBurst69>();var u=new UnitRuntime(col);u.Reset(config.Unit(ids[row]),row*6+col,new Vector2(-2.6f+col*1.04f,1.05f-row*1.05f),0);u.hp=0;fx.Emit(u,0);fx.Present(times[col]);
            }
            camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1200,650),0,0);tex.Apply();File.WriteAllBytes("Development/Death69/tinted-sequence.png",tex.EncodeToPNG());
        }
        finally{RenderTexture.active=before;EditorSceneManager.ClosePreviewScene(scene);UnityEngine.Object.DestroyImmediate(tex);UnityEngine.Object.DestroyImmediate(rt);}
    }
}
