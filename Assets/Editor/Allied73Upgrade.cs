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

public static class Allied73Upgrade
{
    public static void ImportArt()
    {
        foreach(var path in Directory.GetFiles("Assets/Resources/Art/Allied73","*.png"))
        {
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
            var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));var px=tex.GetPixels32();int w=tex.width,h=tex.height,cell=w/8;
            int frameCount=Path.GetFileNameWithoutExtension(path).EndsWith("_Muzzle")?3:8;cell=w/frameCount;
            int left=cell,bottom=h,right=0,top=0;
            for(int n=0;n<frameCount;n++)for(int y=0;y<h;y++)for(int x=0;x<cell;x++)if(px[y*w+n*cell+x].a>12){left=Math.Min(left,x);right=Math.Max(right,x);bottom=Math.Min(bottom,y);top=Math.Max(top,y);}
            left=Math.Max(0,left-2);right=Math.Min(cell-1,right+2);bottom=Math.Max(0,bottom-2);top=Math.Min(h-1,top+2);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=100;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=2048;importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);
            var factories=new SpriteDataProviderFactories();factories.Init();var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();var rects=new SpriteRect[frameCount];
            for(int n=0;n<frameCount;n++){var name=Path.GetFileNameWithoutExtension(path)+"_"+n;var previous=old.FirstOrDefault(r=>r.name==name);rects[n]=new SpriteRect{name=name,spriteID=previous!=null?previous.spriteID:GUID.Generate(),rect=new Rect(n*cell+left,bottom,right-left+1,top-bottom+1),pivot=Vector2.one*.5f,alignment=SpriteAlignment.Center};}
            provider.SetSpriteRects(rects);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();importer.SaveAndReimport();UnityEngine.Object.DestroyImmediate(tex);
        }
    }
    public static void StyleLoot()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var view=bank.dialogs.Single(v=>v.id=="RewardChoice");
        if(view.root.GetComponent<Ui61Shop>()==null)
        {
            var old=view.root;var shop=bank.dialogs.Single(v=>v.id=="BattleShop").root;var clone=UnityEngine.Object.Instantiate(shop,old.parent,false);clone.name=old.name;clone.SetSiblingIndex(old.GetSiblingIndex());view.root=clone;UnityEngine.Object.DestroyImmediate(old.gameObject);
        }
        var texts=view.root.Cast<Transform>().Select(t=>t.GetComponent<TMP_Text>()).Where(t=>t!=null).ToArray();
        if(texts.Length>1){var r=texts[1].rectTransform;r.anchorMin=new Vector2(.05f,.837f);r.anchorMax=new Vector2(.95f,.887f);r.offsetMin=r.offsetMax=Vector2.zero;texts[1].fontSizeMax=39;texts[1].fontSizeMin=27;texts[1].alignment=TextAlignmentOptions.MidlineLeft;}
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
    public static void FixDescriptions()
    {
        var c=Resources.Load<LegionGameConfig>("Legion/GameConfig");var grenadier=c.units.First(u=>u.id=="U04");grenadier.aoeLimit=CombatWorld.EntityCapacity;grenadier.description="优先密集点；基础爆炸半径0.728米，范围内全部敌人受到伤害，无伤害衰减，友军无伤。";EditorUtility.SetDirty(grenadier);
        var carpet=c.cards.First(x=>x.id=="L04");carpet.description="榴弹爆炸半径+0.2米，命中范围内全部敌人；友军无伤。";foreach(var effect in carpet.effects)effect.visibleText=carpet.description;EditorUtility.SetDirty(carpet);AssetDatabase.SaveAssets();
    }
}
