using System;
using System.IO;
using System.Linq;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static class Battle68Upgrade
{
    [Serializable]class Envelope{public string contentHash,payload;}
    [Serializable]class Data{public string sourceHash;}
    static T Add<T>(GameObject go)where T:Component{var c=go.GetComponent<T>();return c!=null?c:go.AddComponent<T>();}
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;}
    static GameObject Rect(Transform parent,string name){var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);return go;}
    static Sprite CloseSprite()
    {
        const string path="Assets/Resources/Art/Battle68/Close.png";var tex=new Texture2D(128,128,TextureFormat.RGBA32,false);
        for(int y=0;y<128;y++)for(int x=0;x<128;x++){bool edge=x<7||y<7||x>120||y>120;bool cross=x>=30&&x<=98&&y>=30&&y<=98&&(Mathf.Abs(x-y)<8||Mathf.Abs(x+y-128)<8);tex.SetPixel(x,y,edge?Color.black:cross?Color.white:new Color(.95f,.1f,.12f));}tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static void UnitFrames()
    {
        foreach(var d in Resources.Load<LegionGameConfig>("Legion/GameConfig").units)
        {
            string path="Assets/Resources/"+d.prefabKey+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var view=root.GetComponent<LegionUnitView>();var so=new SerializedObject(view);
                if(d.IsEnemy)
                {
                    var outline=root.transform.Find("HealthOutline");if(outline==null){outline=new GameObject("HealthOutline").transform;outline.SetParent(root.transform,false);}
                    var arr=so.FindProperty("healthEdges");arr.arraySize=4;const float width=.45f,height=.04f,thick=.009f;
                    for(int i=0;i<4;i++){var child=outline.Find("BlackEdge"+i);if(child==null){child=new GameObject("BlackEdge"+i).transform;child.SetParent(outline,false);}var edge=Add<SpriteRenderer>(child.gameObject);edge.sprite=view.health.sprite;edge.sharedMaterial=view.health.sharedMaterial;edge.color=Color.black;bool horizontal=i<2;var size=edge.sprite.bounds.size;child.localScale=new Vector3((horizontal?width+2*thick:thick)/size.x,(horizontal?thick:height+2*thick)/size.y,1);child.localPosition=horizontal?new Vector3(0,(i==0?1:-1)*(height+thick)*.5f):new Vector3((i==2?-1:1)*(width+thick)*.5f,0);arr.GetArrayElementAtIndex(i).objectReferenceValue=edge;}
                    so.FindProperty("healthOutline").objectReferenceValue=outline;outline.gameObject.SetActive(false);
                }
                if(view.tierMarker!=null)
                {
                    var outline=root.transform.Find("TierBlackOutline");if(outline==null){outline=new GameObject("TierBlackOutline").transform;outline.SetParent(root.transform,false);}var edge=Add<SpriteRenderer>(outline.gameObject);edge.sprite=view.tierMarker.sprite;edge.sharedMaterial=view.tierMarker.sharedMaterial;edge.color=Color.black;edge.enabled=false;so.FindProperty("tierOutline").objectReferenceValue=edge;
                }
                so.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.SaveAsPrefabAsset(root,path);
            }finally{PrefabUtility.UnloadPrefabContents(root);}
        }
    }
    static void DamagePrefab()
    {
        var font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF")??AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset");
        const string matPath="Assets/Resources/Art/Battle68/DamageNumber.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(matPath);if(material==null){material=new Material(font.material);AssetDatabase.CreateAsset(material,matPath);}material.SetFloat(ShaderUtilities.ID_FaceDilate,.15f);material.SetFloat(ShaderUtilities.ID_OutlineWidth,.32f);material.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);material.EnableKeyword("OUTLINE_ON");EditorUtility.SetDirty(material);
        var go=new GameObject("DamageNumber",typeof(TextMeshPro));try{var text=go.GetComponent<TextMeshPro>();text.font=font;text.fontSharedMaterial=material;text.fontSize=3.2f;text.fontStyle=FontStyles.Bold;text.alignment=TextAlignmentOptions.Center;text.enableWordWrapping=false;text.text="12";text.rectTransform.sizeDelta=new Vector2(2,.5f);text.GetComponent<MeshRenderer>().sortingOrder=31000;PrefabUtility.SaveAsPrefabAsset(go,"Assets/Resources/Legion/Effects/DamageNumber.prefab");}finally{UnityEngine.Object.DestroyImmediate(go);}
    }
    public static void Apply()
    {
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");var larva=config.units.First(u=>u.id=="E07");larva.hp=4;EditorUtility.SetDirty(larva);
        config.cards.First(c=>c.id=="C26").description="圆内3名同兵种、同阶单位融合升1阶，最高3阶。优先选择距圆心最近的可融合组合；3阶需要9名初始单位，融合后只占1人口。";foreach(var effect in config.cards.First(c=>c.id=="C26").effects)effect.visibleText=config.cards.First(c=>c.id=="C26").description;EditorUtility.SetDirty(config.cards.First(c=>c.id=="C26"));
        var envelope=JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json"));config.contentHash=envelope.contentHash;config.sourceHash=JsonUtility.FromJson<Data>(envelope.payload).sourceHash;EditorUtility.SetDirty(config);
        var parse=typeof(LegionProjectBuilder).GetMethod("Csv",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);foreach(var table in config.sourceTables){var rows=(System.Collections.Generic.List<System.Collections.Generic.List<string>>)parse.Invoke(null,new object[]{File.ReadAllText("Development/ConfigSource/"+table.name+".csv")});table.headers=rows[0];table.rows=rows.Skip(1).Select(r=>new CsvTableAsset.Row{cells=r}).ToList();EditorUtility.SetDirty(table);}
        UnitFrames();DamagePrefab();var closeSprite=CloseSprite();
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity");var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var details=bank.safeArea.Find("CommandDetails");var close=details.GetComponentInChildren<Button>(true);At((RectTransform)close.transform,.86f,.68f,.115f,.26f);var fitter=Add<AspectRatioFitter>(close.gameObject);fitter.aspectMode=AspectRatioFitter.AspectMode.WidthControlsHeight;fitter.aspectRatio=1;var skin=Add<Ui55Skin>(close.gameObject);skin.normal=skin.disabled=closeSprite;skin.sliced=false;skin.Apply(close.image,"ButtonBlue");foreach(var text in close.GetComponentsInChildren<TMP_Text>(true)){var node=text.GetComponent<UiSceneNode>();if(node!=null)node.visibleWhenBound=false;text.gameObject.SetActive(false);}
        var title=details.Cast<Transform>().Select(t=>t.GetComponent<TMP_Text>()).FirstOrDefault(t=>t!=null);if(title!=null)At(title.rectTransform,.21f,.67f,.62f,.25f);
        var widget=bank.safeArea.Find("Battle68Hud");Battle68Hud hud;if(widget==null){var go=Rect(bank.safeArea,"Battle68Hud");At((RectTransform)go.transform,0,0,1,1);hud=go.AddComponent<Battle68Hud>();}else hud=widget.GetComponent<Battle68Hud>();
        if(hud.fusionPanel==null)
        {
            var panel=Rect(hud.transform,"FusionPreview");At((RectTransform)panel.transform,.54f,.79f,.44f,.115f);var image=panel.AddComponent<Image>();image.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Legion/Effects/White.png");image.color=new Color(.035f,.07f,.14f,.95f);image.raycastTarget=false;var edge=panel.AddComponent<Outline>();edge.effectColor=Color.black;edge.effectDistance=new Vector2(3,-3);
            var portrait=Rect(panel.transform,"UnitPortrait");At((RectTransform)portrait.transform,.02f,.1f,.26f,.8f);hud.fusionPortrait=portrait.AddComponent<Image>();hud.fusionPortrait.preserveAspect=true;hud.fusionPortrait.raycastTarget=false;
            var sample=bank.safeArea.Find("Telemetry").GetComponentInChildren<TMP_Text>(true);hud.fusionName=UnityEngine.Object.Instantiate(sample,panel.transform);hud.fusionName.name="FusionName";At(hud.fusionName.rectTransform,.29f,.48f,.69f,.46f);hud.fusionName.enableAutoSizing=true;hud.fusionName.fontSizeMax=34;hud.fusionName.fontSizeMin=24;hud.fusionName.color=Color.yellow;hud.fusionName.text="预融合：步枪兵";hud.fusionName.raycastTarget=false;UnityEngine.Object.DestroyImmediate(hud.fusionName.GetComponent<UiSceneNode>());
            hud.fusionLevel=UnityEngine.Object.Instantiate(hud.fusionName,panel.transform);hud.fusionLevel.name="FusionLevel";At(hud.fusionLevel.rectTransform,.29f,.04f,.69f,.42f);hud.fusionLevel.fontSizeMax=27;hud.fusionLevel.fontSizeMin=20;hud.fusionLevel.color=Color.white;hud.fusionLevel.text="3名同类 · 1阶 → 2阶";
            hud.fusionPanel=panel;panel.SetActive(false);
        }
        EditorUtility.SetDirty(hud);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllText("Development/Battle68/applied.json","{\"success\":true}");
    }
}
