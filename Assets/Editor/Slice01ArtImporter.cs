using System.IO;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

/// <summary>Import policy restricted to the first vertical slice's generated art.</summary>
public sealed class Slice01ArtImporter : AssetPostprocessor
{
    private const string ArtRoot = "Assets/Resources/Art/Slice01/";

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(ArtRoot) || !assetPath.EndsWith(".png")) return;
        var importer = (TextureImporter)assetImporter;
        var isGround = Path.GetFileName(assetPath).StartsWith("ENV_");
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        var textureSettings = new TextureImporterSettings();
        importer.ReadTextureSettings(textureSettings);
        textureSettings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(textureSettings);
        importer.spritePivot = new Vector2(0.5f, 0.5f);
        importer.alphaIsTransparency = !isGround;
        importer.mipmapEnabled = false;
        importer.isReadable = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = isGround ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = isGround ? 1024 : ((Path.GetFileName(assetPath).StartsWith("U")||Path.GetFileName(assetPath).StartsWith("E")||Path.GetFileName(assetPath).StartsWith("B")) ? 512 : 256);
        int width, height;
        importer.GetSourceTextureWidthAndHeight(out width, out height);
        // Canvas height: 1.2 world units for troops, 3.2 for bosses, 12 for ground.
        importer.spritePixelsPerUnit = height / (isGround ? 12f : (Path.GetFileName(assetPath).StartsWith("B") ? 3.2f : 1.2f));
    }

    [MenuItem("Tools/Legion Survivors/Build Slice01 Art Prefabs")]
    public static void BuildPrefabs()
    {
        const string prefabRoot = ArtRoot + "Prefabs";
        Directory.CreateDirectory(prefabRoot);
        AssetDatabase.Refresh();
        var atlasPath = "Assets/Art/Slice01/Slice01.spriteatlas";
        Directory.CreateDirectory("Assets/Art/Slice01");
        var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
        if (atlas == null)
        {
            atlas = new SpriteAtlas();
            AssetDatabase.CreateAsset(atlas, atlasPath);
        }
        var settings = atlas.GetPackingSettings();
        settings.enableRotation = false;
        settings.enableTightPacking = false;
        settings.padding = 4;
        atlas.SetPackingSettings(settings);
        var old = atlas.GetPackables();
        if (old.Length > 0) atlas.Remove(old);
        var count = 0;
        foreach (var file in Directory.GetFiles(ArtRoot, "*.png"))
        {
            var path = file.Replace('\\', '/');
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new System.InvalidOperationException("Sprite import failed: " + path);
            var name = Path.GetFileNameWithoutExtension(path);
            var prefabPath = prefabRoot + "/" + name + ".prefab";
            // Do not overwrite a prefab that may already have gameplay components.
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
            {
                var root = new GameObject(name);
                var renderer = root.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = name.StartsWith("ENV_") ? -100 : 0;
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                Object.DestroyImmediate(root);
            }
            if (!name.StartsWith("ENV_")) atlas.Add(new Object[] { sprite });
            count++;
        }
        EditorUtility.SetDirty(atlas);
        AssetDatabase.SaveAssets();
        Debug.Log("Slice01 art: " + count + " sprites imported, visual prefabs prepared. Gameplay components are not included.");
    }

    [MenuItem("Tools/Legion Survivors/Create Slice01 Art Preview Scene")]
    public static void CreatePreviewScene()
    {
        const string path = "Assets/Scenes/Slice01ArtPreview.unity";
        if (File.Exists(path)) { Debug.Log("Preview scene already exists: " + path); return; }
        var previous = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
            UnityEditor.SceneManagement.NewSceneMode.Additive);
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
        try
        {
            var camera = new GameObject("Art Preview Camera").AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.2f;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.backgroundColor = new Color(0.12f, 0.16f, 0.20f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            new GameObject("Preview Light").AddComponent<Light>().type = LightType.Directional;
            var index = 0;
            var files = Directory.GetFiles(ArtRoot, "*.png");
            System.Array.Sort(files, System.StringComparer.Ordinal);
            foreach (var file in files)
            {
                var name = Path.GetFileNameWithoutExtension(file);
                if (name.StartsWith("ENV_")) continue;
                var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
                renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(file.Replace('\\', '/'));
                renderer.transform.position = new Vector3((index % 5 - 2) * 2.2f, 3f - (index / 5) * 2.5f, 0);
                if (name.StartsWith("B")) renderer.transform.localScale = Vector3.one * 0.48f;
                var label = new GameObject(name + " Label").AddComponent<TextMesh>();
                label.text = name;
                label.anchor = TextAnchor.MiddleCenter;
                label.characterSize = 0.09f;
                label.fontSize = 36;
                label.color = Color.white;
                label.transform.position = renderer.transform.position + Vector3.down;
                index++;
            }
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, path);
        }
        finally
        {
            UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true);
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(previous);
        }
        Debug.Log("Art-only preview saved: " + path);
    }
}
