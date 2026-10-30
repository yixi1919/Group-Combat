using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
public sealed class Combat16Art:AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Art/Combat16/"))return;
        var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Multiple;t.spritePixelsPerUnit=100;t.alphaIsTransparency=true;t.mipmapEnabled=false;t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;t.textureCompression=TextureImporterCompression.Compressed;t.maxTextureSize=4096;
        // Cell boundaries lie in the generated transparent gaps (the tool produced unequal cells).
        bool tail=assetPath.EndsWith("Tail.png"),shield=assetPath.EndsWith("Shield.png");
        if(tail)t.spritePixelsPerUnit=220;
        int[] edges=tail?new[]{0,724,1448,2172}:assetPath.EndsWith("Poison.png")?new[]{0,316,756,1390,1870,2172}:new[]{0,310,751,1334,1813,2172};
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(t);provider.InitSpriteEditorDataProvider();
        int count=shield?8:tail?3:5;
        var old=provider.GetSpriteRects();var frames=new SpriteRect[count];var pairs=new SpriteNameFileIdPair[count];string stem=System.IO.Path.GetFileNameWithoutExtension(assetPath);
        for(int i=0;i<count;i++)
        {
            string name=stem+"_"+i;var id=GUID.Generate();foreach(var r in old)if(r.name==name){id=r.spriteID;break;}
            var rect=shield?new Rect(i%4*384,i<4?444:0,384,i<4?480:404):new Rect(edges[i],0,edges[i+1]-edges[i],724);
            var pivot=new Vector2(.5f,shield?(i<4?215f/480:244f/404):.5f);
            frames[i]=new SpriteRect{name=name,spriteID=id,rect=rect,pivot=pivot,alignment=SpriteAlignment.Custom};pairs[i]=new SpriteNameFileIdPair(name,id);
        }
        provider.SetSpriteRects(frames);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(pairs);provider.Apply();
    }
    public static void Import()
    {foreach(var file in System.IO.Directory.GetFiles("Assets/Resources/Art/Combat16","*.png"))AssetDatabase.ImportAsset(file.Replace('\\','/'),ImportAssetOptions.ForceUpdate);AssetDatabase.SaveAssets();}
}
