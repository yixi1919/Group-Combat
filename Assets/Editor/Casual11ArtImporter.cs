using UnityEditor;
using UnityEngine;
public sealed class Casual11ArtImporter:AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Art/Casual11/"))return;
        var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.spritePixelsPerUnit=100;t.alphaIsTransparency=true;t.mipmapEnabled=false;t.isReadable=false;t.filterMode=FilterMode.Bilinear;t.textureCompression=TextureImporterCompression.Compressed;t.maxTextureSize=assetPath.EndsWith("Ground.png")?1024:512;t.wrapMode=assetPath.EndsWith("Ground.png")?TextureWrapMode.Repeat:TextureWrapMode.Clamp;
    }
}
