using System;
using System.IO;
using System.Linq;
using Legion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class Enemies66Upgrade
{
    const string Root="Assets/Resources/Art/Enemies66/";
    [Serializable]class Envelope{public string contentHash,payload;}
    [Serializable]class Data{public string sourceHash;public Unit[] units;public Wave[] waves;}
    [Serializable]class Wave{public string id;public string[] enemyIds;public float[] ratios;}
    [Serializable]class Unit{public string id,name,prefabKey,spriteKey,description;public int spawnCount=1;public int kind,damageType,population,aoeLimit,threat;public bool heavy,mechanical;public float xp,hp,attack,interval,range,speed,armor,healing,visualScale;}
    static void Import(string sheet,int cols,int rows,string[] names,bool feet)
    {
        string path=Root+sheet+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));var pixels=tex.GetPixels32();int w=tex.width,h=tex.height;
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;imp.spritePixelsPerUnit=100;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.maxTextureSize=2048;imp.filterMode=FilterMode.Bilinear;imp.SaveAndReimport();
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();
        var prior=provider.GetSpriteRects();var rects=new SpriteRect[names.Length];
        for(int i=0;i<names.Length;i++)
        {
            int x0=i%cols*w/cols,x1=(i%cols+1)*w/cols,y0=h-(i/cols+1)*h/rows,y1=h-i/cols*h/rows;
            if(sheet=="effects"&&(i==4||i==5)){int cellHeight=h/rows;y0+=Mathf.RoundToInt(cellHeight*.25f);y1-=Mathf.RoundToInt(cellHeight*.35f);}
            int left=x1,right=x0,bottom=y1,top=y0;
            // Crop only metadata; the generated RGBA source remains untouched.
            for(int y=y0;y<y1;y++)for(int x=x0;x<x1;x++)if(pixels[y*w+x].a>24){left=Math.Min(left,x);right=Math.Max(right,x);bottom=Math.Min(bottom,y);top=Math.Max(top,y);}
            if(right<left)throw new InvalidDataException("Empty generated cell: "+names[i]);
            var old=prior.FirstOrDefault(r=>r.name==names[i]);rects[i]=new SpriteRect{name=names[i],rect=new Rect(left,bottom,right-left+1,top-bottom+1),alignment=SpriteAlignment.Custom,pivot=feet?new Vector2(.5f,0):Vector2.one*.5f,spriteID=old!=null?old.spriteID:GUID.Generate()};
        }
        provider.SetSpriteRects(rects);var ids=provider.GetDataProvider<ISpriteNameFileIdDataProvider>();ids.SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();imp.SaveAndReimport();UnityEngine.Object.DestroyImmediate(tex);
    }
    public static void Apply()
    {
        Import("creatures",2,2,new[]{"E07","E08","E09","E10"},true);
        Import("effects",4,3,new[]{"Orb0","Orb1","Orb2","Arrow","Warning0","Warning1","Fog0","Fog1","Fog2","Fog3","Fog4","Pop"},false);
        var envelope=JsonUtility.FromJson<Envelope>(File.ReadAllText("Development/ConfigSource/balance.json"));var data=JsonUtility.FromJson<Data>(envelope.payload);
        var config=Resources.Load<LegionGameConfig>("Legion/GameConfig");var units=config.units.ToList();
        foreach(var d in data.units.Where(d=>d.kind>=(int)UnitKind.SoftLarva))
        {
            string path="Assets/Resources/Legion/Definitions/"+d.id+".asset";var u=AssetDatabase.LoadAssetAtPath<EnemyDefinitionSO>(path);
            if(u==null){u=ScriptableObject.CreateInstance<EnemyDefinitionSO>();AssetDatabase.CreateAsset(u,path);}
            u.id=d.id;u.displayName=d.name;u.prefabKey=d.prefabKey;u.spriteKey=d.spriteKey;u.description=d.description;u.kind=(UnitKind)d.kind;u.damageType=(DamageKind)d.damageType;u.heavy=d.heavy;u.mechanical=d.mechanical;u.hp=d.hp;u.attack=d.attack;u.interval=d.interval;u.range=d.range;u.speed=d.speed;u.armor=d.armor;u.healing=d.healing;u.population=d.population;u.aoeLimit=d.aoeLimit;u.visualScale=d.visualScale;u.spawnCount=Mathf.Max(1,d.spawnCount);u.threat=d.threat;u.experience=d.xp;u.teachingWarning=d.id=="E10"?1.6f:1;EditorUtility.SetDirty(u);
            if(!units.Contains(u))units.Add(u);
            var go=PrefabUtility.LoadPrefabContents("Assets/Resources/Legion/Units/E01_Crawler.prefab");
            try{go.name=d.id+"_"+d.name;var view=go.GetComponent<LegionUnitView>();view.body.sprite=Enemy66Art.Creature(d.id);view.body.transform.localScale=Vector3.one/view.body.sprite.bounds.size.y;view.body.transform.localPosition=Vector3.zero;PrefabUtility.SaveAsPrefabAsset(go,"Assets/Resources/"+d.prefabKey+".prefab");}
            finally{PrefabUtility.UnloadPrefabContents(go);}
        }
        foreach(var wave in config.waves){var d=data.waves.First(x=>x.id==wave.id);wave.enemyIds=d.enemyIds;wave.ratios=d.ratios;EditorUtility.SetDirty(wave);}
        config.units=units.ToArray();config.contentHash=envelope.contentHash;config.sourceHash=data.sourceHash;
        var parse=typeof(LegionProjectBuilder).GetMethod("Csv",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        foreach(var table in config.sourceTables){var rows=(System.Collections.Generic.List<System.Collections.Generic.List<string>>)parse.Invoke(null,new object[]{File.ReadAllText("Development/ConfigSource/"+table.name+".csv")});table.headers=rows[0];table.rows=rows.Skip(1).Select(r=>new CsvTableAsset.Row{cells=r}).ToList();EditorUtility.SetDirty(table);}
        EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();
        ChapterSpawnWorkbook.Reimport();ExpandCodex();AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Development/Enemies66");File.WriteAllText("Development/Enemies66/import.json","{\"units\":"+config.units.Length+",\"enemies\":"+config.units.Count(u=>u.IsEnemy)+",\"chapter1Imported\":true}");
    }
    static void ExpandCodex()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity",OpenSceneMode.Single);var bank=UnityEngine.Object.FindObjectOfType<UiSceneCanvas>();
        var page=bank.dialogs.First(d=>d.id=="LegionCodexList").root.GetComponent<Ui56Codex>();
        var entries=page.entries.ToList();var parent=entries[0].button.transform.parent;
        while(entries.Count<12)
        {
            var source=entries[0];var clone=UnityEngine.Object.Instantiate(source.button.gameObject,parent);clone.name="Codex66Entry"+entries.Count;var node=clone.GetComponent<UiSceneNode>();node.slot=entries.Count;
            var art=clone.transform.Find("Codex56Enemy").GetComponent<Image>();var title=clone.transform.Find("Codex56Name").GetComponent<TMP_Text>();var question=clone.transform.Find("Codex56Question").GetComponent<TMP_Text>();var boss=clone.transform.Find("Codex56Boss").gameObject;
            entries.Add(new Ui56Codex.Entry{button=clone.GetComponent<Button>(),art=art,title=title,question=question,boss=boss});
        }
        page.entries=entries.ToArray();page.back.GetComponent<UiSceneNode>().slot=12;
        for(int i=0;i<entries.Count;i++)entries[i].button.transform.SetSiblingIndex(i);
        if(parent.name!="Codex66Content")
        {
            var viewport=new GameObject("Codex66Viewport",typeof(RectTransform),typeof(RectMask2D),typeof(ScrollRect));viewport.transform.SetParent(parent,false);var vr=(RectTransform)viewport.transform;vr.anchorMin=new Vector2(.01f,.055f);vr.anchorMax=new Vector2(.99f,.99f);vr.offsetMin=vr.offsetMax=Vector2.zero;
            var content=new GameObject("Codex66Content",typeof(RectTransform),typeof(UiSceneListLayout));content.transform.SetParent(viewport.transform,false);var cr=(RectTransform)content.transform;cr.anchorMin=new Vector2(0,1);cr.anchorMax=Vector2.one;cr.pivot=new Vector2(.5f,1);cr.anchoredPosition=Vector2.zero;cr.sizeDelta=Vector2.zero;
            foreach(var e in entries)e.button.transform.SetParent(content.transform,false);
            var layout=content.GetComponent<UiSceneListLayout>();layout.columns=2;layout.rowHeight=250;layout.spacing=new Vector2(24,22);layout.padding=new Vector2(12,12);layout.Arrange();
            var scroll=viewport.GetComponent<ScrollRect>();scroll.viewport=vr;scroll.content=cr;scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=50;
        }
        EditorUtility.SetDirty(page);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    }
}

