using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
public sealed class Ui44Art:AssetPostprocessor
{
    [Serializable]private class Regions{public Region[] items;}
    [Serializable]private class Region{public string name;public int x,y,w,h;}
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Art/Ui44/"))return;
        var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Multiple;t.alphaIsTransparency=true;t.mipmapEnabled=false;t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;t.textureCompression=TextureImporterCompression.Uncompressed;t.maxTextureSize=assetPath.EndsWith("TaskChallenge.png")?2048:assetPath.EndsWith("TaskRibbon.png")?1024:512;
        if(!File.Exists("ArtProduction/Ui44/import-regions.json"))return;
        string name=Path.GetFileNameWithoutExtension(assetPath);var region=JsonUtility.FromJson<Regions>(File.ReadAllText("ArtProduction/Ui44/import-regions.json")).items.First(r=>r.name==name);
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(t);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var id=old.Length>0?old[0].spriteID:GUID.Generate();
        provider.SetSpriteRects(new[]{new SpriteRect{name=name,spriteID=id,rect=new Rect(region.x,region.y,region.w,region.h),pivot=new Vector2(.5f,.5f),alignment=SpriteAlignment.Center}});provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair(name,id)});provider.Apply();
    }
}
