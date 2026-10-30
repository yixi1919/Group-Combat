using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
public static class Research51Font
{
    public static void Build()
    {
        const string root="Assets/Resources/Art/Ui51/";AssetDatabase.ImportAsset(root+"ResearchBlack.ttf",ImportAssetOptions.ForceUpdate);
        if(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(root+"ResearchBlack SDF.asset")!=null)return;
        var font=AssetDatabase.LoadAssetAtPath<Font>(root+"ResearchBlack.ttf");
        var asset=TMP_FontAsset.CreateFontAsset(font,64,12,GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic,false);
        asset.name="Research Black SDF";string chars=new string(File.ReadAllText("ArtProduction/Ui51/characters.txt").Where(c=>!char.IsControl(c)).Distinct().ToArray());
        asset.TryAddCharacters(chars,out string missing);if(!string.IsNullOrEmpty(missing))Debug.LogWarning("Research font missing: "+missing);
        // These single-line UI labels use Chinese cap height rather than generous paragraph leading.
        var face=asset.faceInfo;face.ascentLine=face.pointSize*.99f;face.descentLine=-face.pointSize*.17f;face.lineHeight=face.pointSize*1.16f;asset.faceInfo=face;
        asset.fallbackFontAssetTable=new System.Collections.Generic.List<TMP_FontAsset>{AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset")};
        asset.atlasPopulationMode=AtlasPopulationMode.Static;asset.material.shader=Shader.Find("TextMeshPro/Distance Field");
        AssetDatabase.CreateAsset(asset,root+"ResearchBlack SDF.asset");AssetDatabase.AddObjectToAsset(asset.material,asset);
        foreach(var atlas in asset.atlasTextures){atlas.name="Research Black Atlas";AssetDatabase.AddObjectToAsset(atlas,asset);}
        EditorUtility.SetDirty(asset);AssetDatabase.SaveAssets();
    }
}
