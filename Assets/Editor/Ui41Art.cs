using UnityEditor;
using UnityEngine;
public sealed class Ui41Art:AssetPostprocessor
{
    void OnPreprocessTexture(){if(!assetPath.StartsWith("Assets/Resources/Art/Ui41/"))return;var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.alphaIsTransparency=true;t.mipmapEnabled=false;t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;t.textureCompression=TextureImporterCompression.Uncompressed;t.maxTextureSize=assetPath.EndsWith("ExpeditionBanner.png")?2048:512;}
}
