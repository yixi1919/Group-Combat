using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

public static class Ui76Upgrade
{
    public static void FixFont()
    {
        const string path="Assets/Resources/Art/Research55/Research55Black SDF.asset";
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if(font.characterLookupTable.ContainsKey('说'))return;
        try
        {
            UnityEngine.TextCore.LowLevel.FontEngine.UnloadFontFace();
            font.atlasPopulationMode=AtlasPopulationMode.Dynamic;
            if(font.sourceFontFile==null)throw new InvalidOperationException("Research55 source font missing.");
            if(!font.TryAddCharacters("说",out string missing))throw new InvalidOperationException("Unable to add badge glyph: "+missing);
        }
        finally{font.atlasPopulationMode=AtlasPopulationMode.Static;}
        EditorUtility.SetDirty(font);foreach(var atlas in font.atlasTextures)EditorUtility.SetDirty(atlas);AssetDatabase.SaveAssets();
        string characters="ArtProduction/Research55/characters.txt";var text=File.ReadAllText(characters);if(!text.Contains("说"))File.WriteAllText(characters,text.TrimEnd()+"说\n");
    }
}
