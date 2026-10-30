using System;
using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;
public static class Hud64
{
    public static void Apply()
    {
        string path="Assets/Resources/Art/Hud64/PauseButton.png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));var px=tex.GetPixels32();int l=tex.width,r=0,b=tex.height,t=0;
        for(int y=0;y<tex.height;y++)for(int x=0;x<tex.width;x++)if(px[y*tex.width+x].a>48){l=Math.Min(l,x);r=Math.Max(r,x);b=Math.Min(b,y);t=Math.Max(t,y);}
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=100;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.maxTextureSize=1024;
        var fac=new SpriteDataProviderFactories();fac.Init();var provider=fac.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var id=old.Length>0?old[0].spriteID:GUID.Generate();provider.SetSpriteRects(new[]{new SpriteRect{name="PauseButton",spriteID=id,rect=new Rect(l,b,r-l+1,t-b+1),pivot=Vector2.one*.5f,alignment=SpriteAlignment.Center}});provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair("PauseButton",id)});provider.Apply();imp.SaveAndReimport();UnityEngine.Object.DestroyImmediate(tex);
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var top=bank.safeArea.Find("Telemetry");var labels=top.Cast<Transform>().Select(c=>c.GetComponent<TMP_Text>()).Where(c=>c!=null).ToArray();
        var population=labels.Single(c=>c.text.StartsWith("人口"));At(population.rectTransform,.365f,.5f,.40f,.40f);population.color=new Color(.32f,.94f,1);At(labels[0].rectTransform,.035f,.5f,.31f,.40f);
        var pause=top.GetComponentInChildren<Button>(true);At((RectTransform)pause.transform,.875f,.10f,.105f,.81f);var aspect=pause.GetComponent<AspectRatioFitter>()??pause.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.WidthControlsHeight;aspect.aspectRatio=1;
        var skin=pause.GetComponent<Ui55Skin>()??pause.gameObject.AddComponent<Ui55Skin>();skin.normal=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Single();skin.disabled=skin.normal;skin.sliced=false;skin.Apply(pause.image,"ButtonBlue");pause.image.preserveAspect=true;
        foreach(var label in pause.GetComponentsInChildren<TMP_Text>(true)){var node=label.GetComponent<UiSceneNode>();if(node!=null)node.visibleWhenBound=false;label.enabled=false;label.gameObject.SetActive(false);}
        var deck=bank.safeArea.Find("CommandDeck").GetComponent<Ui54CommandDeck>();deck.Arrange();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Hud63.Render();
        foreach(string size in new[]{"540x960","360x800"})foreach(string name in new[]{"hud63-3","hud63-8"})foreach(string ext in new[]{".png","-overflow.txt"}){string dir="Development/Hud64/Verified/"+size;Directory.CreateDirectory(dir);File.Copy("Development/Hud63/Verified/"+size+"/"+name+ext,dir+"/"+name+ext,true);}
    }
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;}
}
