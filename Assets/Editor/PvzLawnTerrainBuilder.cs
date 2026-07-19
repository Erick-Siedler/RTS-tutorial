using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class PvzLawnTerrainBuilder
{
    private const string AppliedKey = "PvzLawnTerrainBuilder.Applied.v1";
    private const string TexturePath = "Assets/Materials/PvzLawnChecker.png";
    private const string LayerPath = "Assets/Terrain/PvzLawnChecker.terrainlayer";

    static PvzLawnTerrainBuilder()
    {
        EditorApplication.delayCall += ApplyOnce;
    }

    [MenuItem("Tools/RTS/Apply PVZ Lawn Terrain")]
    public static void ApplyLawnTerrain()
    {
        Texture2D texture = CreateOrUpdateTexture();
        TerrainLayer layer = CreateOrUpdateLayer(texture);
        ApplyLayerToTerrains(layer);

        AssetDatabase.SaveAssets();
        EditorPrefs.SetBool(AppliedKey, true);
        Debug.Log("PVZ lawn terrain applied.");
    }

    private static void ApplyOnce()
    {
        if (EditorPrefs.GetBool(AppliedKey, false))
        {
            return;
        }

        ApplyLawnTerrain();
    }

    private static Texture2D CreateOrUpdateTexture()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(TexturePath));

        const int size = 256;
        const int cell = 64;
        Color light = Hex("#7DBF3F");
        Color dark = Hex("#5FA62F");
        Color line = Hex("#4F8F29");

        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int tileX = x / cell;
                int tileY = y / cell;
                bool darkTile = (tileX + tileY) % 2 == 1;
                Color color = darkTile ? dark : light;

                if (x % cell == 0 || y % cell == 0)
                {
                    color = Color.Lerp(color, line, 0.35f);
                }

                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        File.WriteAllBytes(TexturePath, texture.EncodeToPNG());
        AssetDatabase.ImportAsset(TexturePath);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
        importer.textureType = TextureImporterType.Default;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
    }

    private static TerrainLayer CreateOrUpdateLayer(Texture2D texture)
    {
        TerrainLayer layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(LayerPath);

        if (layer == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LayerPath));
            layer = new TerrainLayer();
            AssetDatabase.CreateAsset(layer, LayerPath);
        }

        layer.diffuseTexture = texture;
        layer.tileSize = new Vector2(8f, 8f);
        layer.tileOffset = Vector2.zero;
        layer.diffuseRemapMin = Vector4.zero;
        layer.diffuseRemapMax = Vector4.one;
        EditorUtility.SetDirty(layer);

        return layer;
    }

    private static void ApplyLayerToTerrains(TerrainLayer layer)
    {
        foreach (Terrain terrain in Object.FindObjectsByType<Terrain>(FindObjectsSortMode.None))
        {
            terrain.terrainData.terrainLayers = new[] { layer };
            EditorUtility.SetDirty(terrain.terrainData);
            EditorUtility.SetDirty(terrain);
        }
    }

    private static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString(value, out Color color);
        return color;
    }
}
