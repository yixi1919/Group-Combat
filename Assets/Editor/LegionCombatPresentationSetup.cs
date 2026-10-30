using System.IO;
using Legion;
using UnityEngine;
using UnityEditor;
public static class LegionCombatPresentationSetup
{
    public static void Apply()
    {
        LegionProjectBuilder.BuildBalanceOnly();
        var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Legion/Effects/HitFlash.shader");
        const string path="Assets/Resources/Legion/Effects/HitFlash.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat==null){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}else mat.shader=shader;
        var config=AssetDatabase.LoadAssetAtPath<LegionGameConfig>("Assets/Resources/Legion/GameConfig.asset");
        foreach(var d in config.units){string p="Assets/Resources/"+d.prefabKey+".prefab";var go=PrefabUtility.LoadPrefabContents(p);try{go.GetComponent<LegionUnitView>().body.sharedMaterial=mat;PrefabUtility.SaveAsPrefabAsset(go,p);}finally{PrefabUtility.UnloadPrefabContents(go);}}
        AssetDatabase.SaveAssets();LegionBlackContourArt.Apply();
        Directory.CreateDirectory("Development/Verification14");
        File.Copy("Development/Verification12/unit-lineup.png","Development/Verification14/unit-lineup.png",true);
    }
}
