using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;

/// <summary>Small flat combat sprites, separate from Slice01 card illustrations.</summary>
public sealed class FieldScifiArtImporter : AssetPostprocessor
{
    private const string Root = "Assets/Resources/Art/FieldScifi02/";
    private const string GeometryPath = "ArtProduction/FieldScifi02/import-geometry.json";
    [Serializable] private sealed class GeometryFile { public Geometry[] entries; }
    [Serializable] private sealed class Geometry
    {
        public string name;
        public float pixelsPerUnit;
        public float pivotX;
        public float pivotY;
        public float bodyScale;
    }

    // Sprite geometry already determines the drawn height; avoid rescaling padded canvases.
    public static float BodyScale(string spriteKey,Sprite sprite,bool boss)
    {
        if(spriteKey.StartsWith("Art/FieldScifi02/",StringComparison.Ordinal)&&File.Exists(GeometryPath))
        {
            var geometry=JsonUtility.FromJson<GeometryFile>(File.ReadAllText(GeometryPath));
            if(geometry!=null&&geometry.entries!=null)foreach(var entry in geometry.entries)
                if(entry.name==Path.GetFileName(spriteKey)&&entry.bodyScale>0)return entry.bodyScale;
        }
        return (boss?2.2f:1)/sprite.bounds.size.y;
    }

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Root, StringComparison.Ordinal) || !assetPath.EndsWith(".png")) return;
        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        importer.SetTextureSettings(settings);
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.isReadable = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        var name = Path.GetFileNameWithoutExtension(assetPath);
        importer.maxTextureSize = name.StartsWith("B", StringComparison.Ordinal) ? 256 : 128;
        int width, height;
        importer.GetSourceTextureWidthAndHeight(out width, out height);
        importer.spritePixelsPerUnit = height / (name.StartsWith("B", StringComparison.Ordinal) ? 3f : 1.4f);
        importer.spritePivot = new Vector2(0.5f, 0.15f);
        if (!File.Exists(GeometryPath)) return;
        var geometry = JsonUtility.FromJson<GeometryFile>(File.ReadAllText(GeometryPath));
        if (geometry == null || geometry.entries == null) return;
        foreach (var entry in geometry.entries)
        {
            if (entry.name != name) continue;
            importer.spritePixelsPerUnit = entry.pixelsPerUnit;
            importer.spritePivot = new Vector2(entry.pivotX, entry.pivotY);
            break;
        }
    }

    [MenuItem("Tools/Legion Survivors/Build Field Scifi Art")]
    public static void BuildArt()
    {
        Directory.CreateDirectory(Root + "Prefabs");
        Directory.CreateDirectory("Assets/Art/FieldScifi02");
        AssetDatabase.Refresh();
        const string atlasPath = "Assets/Art/FieldScifi02/FieldScifi02.spriteatlas";
        var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
        if (atlas == null) { atlas = new SpriteAtlas(); AssetDatabase.CreateAsset(atlas, atlasPath); }
        var packing = atlas.GetPackingSettings();
        packing.enableRotation = false;
        packing.enableTightPacking = false;
        packing.padding = 4;
        atlas.SetPackingSettings(packing);
        var textures = atlas.GetTextureSettings();
        textures.generateMipMaps = false;
        textures.filterMode = FilterMode.Bilinear;
        atlas.SetTextureSettings(textures);
        var old = atlas.GetPackables();
        if (old.Length > 0) atlas.Remove(old);
        foreach (var path in Directory.GetFiles(Root, "*.png"))
        {
            var normalizedPath = path.Replace('\\', '/');
            // Geometry is generated outside Assets, so explicitly apply fresh bounds/pivots.
            AssetDatabase.ImportAsset(normalizedPath, ImportAssetOptions.ForceUpdate);
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(normalizedPath);
            if (sprite == null) throw new InvalidOperationException("Missing sprite: " + path);
            atlas.Add(new UnityEngine.Object[] { sprite });
            var name = Path.GetFileNameWithoutExtension(path);
            var prefabPath = Root + "Prefabs/" + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null) continue;
            var unit = new GameObject(name);
            var renderer = unit.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            renderer.sortingOrder = 0;
            PrefabUtility.SaveAsPrefabAsset(unit, prefabPath);
            UnityEngine.Object.DestroyImmediate(unit);
        }
        EditorUtility.SetDirty(atlas);
        AssetDatabase.SaveAssets();
        SpriteAtlasUtility.PackAtlases(new[] { atlas }, EditorUserBuildSettings.activeBuildTarget);
        Debug.Log("Field scifi art prepared: " + atlas.spriteCount + " sprites.");
    }

    [MenuItem("Tools/Legion Survivors/Create Field Scifi Crowd Preview")]
    public static void CreateCrowdPreview()
    {
        const string scenePath = "Assets/Scenes/FieldScifiCrowdPreview.unity";
        if (File.Exists(scenePath)) { Debug.Log("Preview already exists: " + scenePath); return; }
        var previous = SceneManager.GetActiveScene();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        try
        {
            var camera = new GameObject("Portrait Preview Camera").AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 12f * 844f / 390f / 2f;
            camera.aspect = 390f / 844f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(105, 119, 128, 255);
            new GameObject("Preview Light").AddComponent<Light>().type = LightType.Directional;
            var allies = new[] { "U01_ShieldGuard", "U02_Rifleman", "U03_ArmorBreaker", "U04_GrenadeMech", "U05_Medic", "U06_Engineer" };
            var enemies = new[] { "E01_Crawler", "E02_IronShell", "E03_Stinger", "E04_ToxicBomber", "E05_ShieldDrone" };
            var crowd = new GameObject("120 Small Units").transform;
            for (var row = 0; row < 12; row++)
            for (var column = 0; column < 10; column++)
            {
                var names = row < 6 ? allies : enemies;
                var name = names[(row * 3 + column) % names.Length];
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + name + ".png");
                if (sprite == null) throw new InvalidOperationException("Missing sprite: " + name);
                var renderer = new GameObject(name + "_" + row + "_" + column).AddComponent<SpriteRenderer>();
                renderer.transform.SetParent(crowd, false);
                renderer.sprite = sprite;
                renderer.spriteSortPoint = SpriteSortPoint.Pivot;
                renderer.transform.position = new Vector3((column - 4.5f) * 1.08f + (row % 2) * 0.12f, 7.2f - row * 1.35f, 0f);
                renderer.sortingOrder = row;
            }
            var bosses = new[] { "B01_CorrosiveHive", "B02_IronWarlord" };
            for (var i = 0; i < bosses.Length; i++)
            {
                var renderer = new GameObject(bosses[i]).AddComponent<SpriteRenderer>();
                renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + bosses[i] + ".png");
                renderer.spriteSortPoint = SpriteSortPoint.Pivot;
                if (renderer.sprite == null) throw new InvalidOperationException("Missing boss: " + bosses[i]);
                renderer.transform.position = new Vector3(i == 0 ? -2f : 2f, 9f, 0f);
            }
            EditorSceneManager.SaveScene(scene, scenePath);
        }
        finally
        {
            EditorSceneManager.CloseScene(scene, true);
            SceneManager.SetActiveScene(previous);
        }
        Debug.Log("Saved art-only crowd preview: 120 small units + 2 bosses at portrait 390:844.");
    }
}

