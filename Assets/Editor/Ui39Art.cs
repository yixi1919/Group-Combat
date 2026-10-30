using System;
using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.U2D;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.U2D;
public sealed class Ui39Art:AssetPostprocessor
{
    [Serializable]private class Regions{public Region[] items;}
    [Serializable]private class Region{public string name;public int x,y,w,h;public float border,borderX,borderY;}
    private void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Art/Ui39/"))return;
        var t=(TextureImporter)assetImporter;bool icon=assetPath.Contains("/Icons/");t.textureType=TextureImporterType.Sprite;t.spritePixelsPerUnit=100;t.spriteImportMode=icon?SpriteImportMode.Single:SpriteImportMode.Multiple;
        var settings=new TextureImporterSettings();t.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;t.SetTextureSettings(settings);t.alphaIsTransparency=true;t.mipmapEnabled=false;t.isReadable=false;t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;t.textureCompression=TextureImporterCompression.Uncompressed;t.maxTextureSize=icon?256:Path.GetFileName(assetPath).StartsWith("Background")?1024:512;
        if(icon||!File.Exists("ArtProduction/Ui39/import-regions.json"))return;
        var list=JsonUtility.FromJson<Regions>(File.ReadAllText("ArtProduction/Ui39/import-regions.json"));string name=Path.GetFileNameWithoutExtension(assetPath);var region=list.items.First(r=>r.name==name);
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(t);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var id=old.Length>0?old[0].spriteID:GUID.Generate();
        var border=region.borderX>0?new Vector4(region.borderX,region.borderY,region.borderX,region.borderY):Vector4.one*region.border;
        provider.SetSpriteRects(new[]{new SpriteRect{name=name,spriteID=id,rect=new Rect(region.x,region.y,region.w,region.h),pivot=new Vector2(.5f,.5f),alignment=SpriteAlignment.Center,border=border}});
        provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair(name,id)});provider.Apply();
    }
    public static void Build()
    {
        LegionUiSkin.ClearSpriteCache();LegionUiAssets.ClearCache();
        foreach(var file in Directory.GetFiles("Assets/Resources/Art/Ui39","*.png",SearchOption.AllDirectories))AssetDatabase.ImportAsset(file.Replace('\\','/'),ImportAssetOptions.ForceUpdate);
        Directory.CreateDirectory("Assets/Art/Ui39");const string path="Assets/Art/Ui39/Ui39.spriteatlas";var atlas=AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);if(atlas==null){atlas=new SpriteAtlas();AssetDatabase.CreateAsset(atlas,path);}
        var old=atlas.GetPackables();if(old.Length>0)atlas.Remove(old);var packing=atlas.GetPackingSettings();packing.enableRotation=false;packing.enableTightPacking=false;packing.padding=4;atlas.SetPackingSettings(packing);var tex=atlas.GetTextureSettings();tex.generateMipMaps=false;tex.filterMode=FilterMode.Bilinear;atlas.SetTextureSettings(tex);var platform=atlas.GetPlatformSettings("DefaultTexturePlatform");platform.maxTextureSize=4096;platform.textureCompression=TextureImporterCompression.Compressed;atlas.SetPlatformSettings(platform);
        foreach(var file in Directory.GetFiles("Assets/Resources/Art/Ui39","*.png",SearchOption.AllDirectories)){if(Path.GetFileName(file).StartsWith("Background"))continue;atlas.Add(new UnityEngine.Object[]{AssetDatabase.LoadAssetAtPath<Texture2D>(file.Replace('\\','/'))});}
        atlas.SetIncludeInBuild(true);EditorUtility.SetDirty(atlas);var previous=AssetDatabase.LoadAssetAtPath<SpriteAtlas>("Assets/Art/Ui20/Ui20.spriteatlas");if(previous!=null){previous.SetIncludeInBuild(false);EditorUtility.SetDirty(previous);}AssetDatabase.SaveAssets();
    }
}
