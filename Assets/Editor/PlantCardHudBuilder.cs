using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class PlantCardHudBuilder
{
    private const string RootName = "PlantCardHUD";
    private const string UiFolder = "Assets/Materials/UI/";

    static PlantCardHudBuilder()
    {
        EditorApplication.delayCall += BuildIfNeeded;
    }

    public static void BuildIfNeeded()
    {
        // Nunca substitui uma HUD existente: ajustes feitos no Inspector são preservados.
        if (EditorApplication.isPlayingOrWillChangePlaymode || FindObject(RootName) != null)
            return;

        RebuildHud();
    }

    [MenuItem("Tools/RTS/Rebuild Plant Card HUD")]
    public static void RebuildHud()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        RemoveOldHud();

        EnsureSpriteImport("cardsDisplay.png");
        EnsureSpriteImport("sun.png");
        EnsureSpriteImport("sunflower_card.png");
        EnsureSpriteImport("peashooter_card.png");
        EnsureSpriteImport("cactus_card.png");
        EnsureSpriteImport("chomper_card.png");

        Canvas canvas = CreateCanvas();
        GameObject root = CreateUi(RootName, canvas.transform);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = rootRect.anchorMax = new Vector2(0f, 1f);
        rootRect.pivot = new Vector2(0f, 1f);
        rootRect.anchoredPosition = new Vector2(22f, -22f);
        rootRect.sizeDelta = new Vector2(650f, 216f);

        Image background = root.AddComponent<Image>();
        background.sprite = LoadSprite("cardsDisplay.png");
        background.preserveAspect = true;
        background.raycastTarget = false;

        RectTransform content = CreateUi("Content", root.transform).GetComponent<RectTransform>();
        Stretch(content, 24f, 24f, 22f, 22f);

        TMP_Text sunText = CreateSunArea(content);
        CreateCard(content, "Sunflower", "sunflower_card.png", "UnitSunflower.prefab", 50, 164f);
        CreateCard(content, "Peashooter", "peashooter_card.png", "UnitPeashooter.prefab", 100, 272f);
        CreateCard(content, "Cactus", "cactus_card.png", "UnitCactus.prefab", 125, 380f);
        CreateCard(content, "Chomper", "chomper_card.png", "UnitChomper.prefab", 150, 488f);

        EnsureManagers(sunText);
        EnsureEventSystem();
        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("PlantCardHUD criado. Salve a cena para manter a HUD.");
    }

    private static void RemoveOldHud()
    {
        GameObject generated = FindObject(RootName);
        if (generated != null)
        {
            Transform canvas = generated.transform.parent;
            Object.DestroyImmediate(generated);
            if (canvas != null && canvas.name == "GameHUD")
                Object.DestroyImmediate(canvas.gameObject);
        }

        string[] legacyNames =
        {
            "PeashooterButton", "SunflowerButton", "CactusButton", "ChomperButton", "SunText"
        };

        foreach (string legacyName in legacyNames)
        {
            GameObject legacy = FindObject(legacyName);
            if (legacy != null)
                Object.DestroyImmediate(legacy);
        }

        // A cena recuperada usa um Canvas exclusivo para a UI antiga.
        GameObject legacyCanvas = FindObject("Canvas");
        if (legacyCanvas != null && legacyCanvas.GetComponent<Canvas>() != null && legacyCanvas.transform.childCount == 0)
            Object.DestroyImmediate(legacyCanvas);
    }

    private static TMP_Text CreateSunArea(RectTransform parent)
    {
        GameObject area = CreateUi("SunResource", parent);
        RectTransform rect = area.GetComponent<RectTransform>();
        SetTopLeft(rect, 0f, 0f, 112f, 170f);

        Image sun = CreateUi("SunIcon", area.transform).AddComponent<Image>();
        sun.sprite = LoadSprite("sun.png");
        sun.preserveAspect = true;
        sun.raycastTarget = false;
        SetTopLeft(sun.rectTransform, 22f, 4f, 92f, 112f);

        TMP_Text amount = CreateUi("SunAmount", area.transform).AddComponent<TextMeshProUGUI>();
        amount.text = "150";
        amount.fontSize = 36f;
        amount.fontStyle = FontStyles.Bold;
        amount.alignment = TextAlignmentOptions.Center;
        amount.color = new Color32(47, 30, 12, 255);
        amount.outlineWidth = 0.16f;
        amount.outlineColor = new Color32(255, 239, 169, 255);
        SetTopLeft(amount.rectTransform, 14f, 119f, 120f, 46f);
        return amount;
    }

    private static void CreateCard(RectTransform parent, string plant, string spriteName, string prefabName, int cost, float x)
    {
        GameObject card = CreateUi(plant + "Card", parent);
        RectTransform rect = card.GetComponent<RectTransform>();
        SetTopLeft(rect, x, 4f, 108f, 166f);

        Image image = card.AddComponent<Image>();
        image.sprite = LoadSprite(spriteName);
        image.preserveAspect = true;

        Button button = card.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
        colors.pressedColor = new Color(.78f, .78f, .78f, 1f);
        colors.disabledColor = new Color(.35f, .35f, .35f, .75f);
        button.colors = colors;

        BuildButton build = card.AddComponent<BuildButton>();
        SerializedObject serialized = new SerializedObject(build);
        serialized.FindProperty("prefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/" + prefabName);
        serialized.FindProperty("cost").intValue = cost;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        UnityEventTools.AddPersistentListener(button.onClick, build.SelectBuild);
    }

    private static void EnsureManagers(TMP_Text sunText)
    {
        BuildManager build = Object.FindFirstObjectByType<BuildManager>();
        if (build == null)
            build = new GameObject("BuildManager").AddComponent<BuildManager>();

        ResourceManager resources = Object.FindFirstObjectByType<ResourceManager>();
        if (resources == null)
            resources = new GameObject("ResourceManager").AddComponent<ResourceManager>();

        SerializedObject serialized = new SerializedObject(resources);
        serialized.FindProperty("sunText").objectReferenceValue = sunText;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Canvas CreateCanvas()
    {
        GameObject go = new GameObject("GameHUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = .5f;
        return canvas;
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static void EnsureSpriteImport(string file)
    {
        string path = UiFolder + file;
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
            return;

        bool needsReimport = importer.textureType != TextureImporterType.Sprite ||
                             importer.spriteImportMode != SpriteImportMode.Single ||
                             importer.mipmapEnabled || !importer.alphaIsTransparency;
        if (!needsReimport)
            return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
    }

    private static Sprite LoadSprite(string file)
    {
        string path = UiFolder + file;
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
            return sprite;

        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            if (asset is Sprite loadedSprite)
                return loadedSprite;

        Debug.LogError("Não foi possível carregar o sprite da HUD: " + path);
        return null;
    }

    private static GameObject CreateUi(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void SetTopLeft(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
    }

    private static void Stretch(RectTransform rect, float left, float right, float top, float bottom)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static GameObject FindObject(string name)
    {
        foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
            if (go.scene.IsValid() && go.name == name)
                return go;
        return null;
    }
}
