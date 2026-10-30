using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Ui57Polish
{
    public static void ApplyAndVerify()
    {
        const string chest="Assets/Resources/Art/Ui45/SupplyChest.png";
        AssetDatabase.ImportAsset(chest,ImportAssetOptions.ForceUpdate);
        var importer=(TextureImporter)AssetImporter.GetAtPath(chest);importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();
        var book=bank.dialogs.Single(v=>v.id=="LegionCodexList").root.GetComponent<Ui56Codex>();
        foreach(var card in book.entries)
        {
            var r=card.title.rectTransform;r.anchorMin=new Vector2(.04f,.045f);r.anchorMax=new Vector2(.96f,.285f);r.offsetMin=r.offsetMax=Vector2.zero;card.title.fontSize=42;card.title.fontSizeMax=42;card.title.fontSizeMin=28;card.title.alignment=TextAlignmentOptions.Center;
            var art=card.art.rectTransform;art.anchorMin=new Vector2(.08f,.285f);art.anchorMax=new Vector2(.92f,.95f);art.offsetMin=art.offsetMax=Vector2.zero;
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Codex56Verification.Render(540,960);Codex56Verification.Render(360,800);Codex56Verification.Render(540,1170);
        UiSceneMigration.RenderBoundPages();
        Directory.CreateDirectory("Development/Ui57/Verified");foreach(var size in new[]{"540x960","360x800","540x1170"})File.Copy("Development/Codex56/Verified/"+size+"/overview.png","Development/Ui57/Verified/codex-"+size+".png",true);
        File.Copy("Development/UiSceneMigration/540x960/supply.png","Development/Ui57/Verified/supply-540x960.png",true);
        File.WriteAllText("Development/Ui57/applied.txt","8 codex titles lifted and resized; chest repainted with thick black outlines, original resource path and GUID retained.");
        LegionBlackContourArt.BuildWindows();File.Copy("Development/Verification12/build-result.json","Development/Ui57/build-result.json",true);
    }
}
