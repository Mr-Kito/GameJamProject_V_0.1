using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Создаёт стартовый экран (заставку) перед главным меню. Запуск:
/// Unity -batchmode -quit -projectPath . -executeMethod SplashSceneBuilder.BuildSplashScene
/// </summary>
public static class SplashSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Splash.unity";
    private const string MenuScenePath = "Assets/Scenes/Menu.unity";
    private const string GameScenePath = "Assets/Scenes/StudingLevel.unity";
    private const string Level1ScenePath = "Assets/Scenes/Level1.unity";
    private const string FontPath = "Assets/_Fonts/Inter-SemiBold.ttf";
    private const string LogoPath = "Assets/_Sprites/Splash/Sapsan.jpg";
    private const string WhitePath = "Assets/_Sprites/Splash/White.png";

    [MenuItem("GameJam/Rebuild Splash Scene")]
    public static void BuildSplashScene()
    {
        EnsureSprite(LogoPath);
        EnsureSprite(WhitePath);

        Sprite logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
        Sprite white = AssetDatabase.LoadAssetAtPath<Sprite>(WhitePath);
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);

        if (logo == null) Debug.LogWarning("SplashSceneBuilder: не найден спрайт " + LogoPath);
        if (white == null) Debug.LogWarning("SplashSceneBuilder: не найден спрайт " + WhitePath);
        if (font == null) Debug.LogWarning("SplashSceneBuilder: не найден шрифт " + FontPath);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Камера с тёмным фоном.
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.04f, 0.04f, 0.06f, 1f);
        camera.orthographic = true;
        cameraObject.AddComponent<AudioListener>();

        // Canvas.
        var canvasObject = new GameObject("SplashCanvas", typeof(RectTransform));
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        var rootObject = new GameObject("SplashScreen");
        SplashScreen splash = rootObject.AddComponent<SplashScreen>();
        canvasObject.transform.SetParent(rootObject.transform, false);

        // Слайд 1 — школа программирования.
        CanvasGroup schoolSlide = CreateSlide(canvasObject.transform, "Slide1_School", white, new Color(0.055f, 0.06f, 0.09f, 1f));

        CreateText(
            schoolSlide.transform,
            "SupportCaption",
            "При поддержке",
            font,
            42,
            new Vector2(0f, 170f),
            new Vector2(1400f, 70f),
            TextAnchor.MiddleCenter,
            new Color(1f, 1f, 1f, 0.65f));

        CreateText(
            schoolSlide.transform,
            "SchoolName",
            "Школы программирования",
            font,
            64,
            new Vector2(0f, 55f),
            new Vector2(1500f, 100f),
            TextAnchor.MiddleCenter,
            Color.white);

        CreateText(
            schoolSlide.transform,
            "SchoolBrand",
            "Магистр Кода",
            font,
            120,
            new Vector2(0f, -80f),
            new Vector2(1500f, 160f),
            TextAnchor.MiddleCenter,
            Color.white);

        CreateLine(
            schoolSlide.transform,
            "AccentLine",
            white,
            new Vector2(0f, -185f),
            new Vector2(240f, 8f),
            new Color(1f, 1f, 1f, 0.35f));

        // Слайд 2 — логотип клуба.
        CanvasGroup clubSlide = CreateSlide(canvasObject.transform, "Slide2_Club", white, Color.white);

        var logoObject = new GameObject("ClubLogo", typeof(RectTransform));
        logoObject.transform.SetParent(clubSlide.transform, false);

        RectTransform logoRect = logoObject.GetComponent<RectTransform>();
        logoRect.anchorMin = new Vector2(0.5f, 0.5f);
        logoRect.anchorMax = new Vector2(0.5f, 0.5f);
        logoRect.pivot = new Vector2(0.5f, 0.5f);
        logoRect.anchoredPosition = new Vector2(0f, 10f);
        // Пропорции исходного изображения 1280×1058.
        logoRect.sizeDelta = new Vector2(1186f, 980f);

        Image logoImage = logoObject.AddComponent<Image>();
        logoImage.sprite = logo;
        logoImage.preserveAspect = true;
        logoImage.raycastTarget = false;

        // Подсказка про пропуск (видна на обоих слайдах).
        CreateText(
            canvasObject.transform,
            "SkipHint",
            "Нажмите любую кнопку, чтобы пропустить",
            font,
            28,
            new Vector2(0f, 34f),
            new Vector2(1200f, 50f),
            TextAnchor.MiddleCenter,
            new Color(0.5f, 0.5f, 0.55f, 0.6f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f));

        // Затемнение поверх слайдов.
        var dimmerObject = new GameObject("Dimmer", typeof(RectTransform));
        dimmerObject.transform.SetParent(canvasObject.transform, false);

        RectTransform dimmerRect = dimmerObject.GetComponent<RectTransform>();
        dimmerRect.anchorMin = Vector2.zero;
        dimmerRect.anchorMax = Vector2.one;
        dimmerRect.pivot = new Vector2(0.5f, 0.5f);
        dimmerRect.offsetMin = Vector2.zero;
        dimmerRect.offsetMax = Vector2.zero;

        Image dimmerImage = dimmerObject.AddComponent<Image>();
        dimmerImage.sprite = white;
        dimmerImage.color = Color.black;
        dimmerImage.raycastTarget = false;

        CanvasGroup dimmerGroup = dimmerObject.AddComponent<CanvasGroup>();
        dimmerGroup.alpha = 1f;
        dimmerGroup.blocksRaycasts = false;
        dimmerGroup.interactable = false;

        splash.slides = new[] { schoolSlide, clubSlide };
        splash.dimmer = dimmerGroup;
        splash.nextSceneName = PathToSceneName(MenuScenePath);

        EditorSceneManager.SaveScene(scene, ScenePath);

        // Заставка должна запускаться первой, затем меню, учебный уровень и Level1.
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true),
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true),
            new EditorBuildSettingsScene(Level1ScenePath, true),
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Стартовый экран создан: " + ScenePath);
    }

    private static CanvasGroup CreateSlide(Transform parent, string name, Sprite white, Color backgroundColor)
    {
        var slideObject = new GameObject(name, typeof(RectTransform));
        slideObject.transform.SetParent(parent, false);

        RectTransform rect = slideObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var backgroundObject = new GameObject("Background", typeof(RectTransform));
        backgroundObject.transform.SetParent(slideObject.transform, false);

        RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.pivot = new Vector2(0.5f, 0.5f);
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;

        Image background = backgroundObject.AddComponent<Image>();
        background.sprite = white;
        background.color = backgroundColor;
        background.raycastTarget = false;

        CanvasGroup group = slideObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        return group;
    }

    private static void CreateLine(
        Transform parent,
        string name,
        Sprite white,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        var lineObject = new GameObject(name, typeof(RectTransform));
        lineObject.transform.SetParent(parent, false);

        RectTransform rect = lineObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = lineObject.AddComponent<Image>();
        image.sprite = white;
        image.color = color;
        image.raycastTarget = false;
    }

    private static Text CreateText(
        Transform parent,
        string name,
        string content,
        Font font,
        int fontSize,
        Vector2 position,
        Vector2 size,
        TextAnchor alignment,
        Color color,
        Vector2? anchorMin = null,
        Vector2? anchorMax = null)
    {
        var textObject = new GameObject(name, typeof(RectTransform));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin ?? new Vector2(0.5f, 0.5f);
        rect.anchorMax = anchorMax ?? new Vector2(0.5f, 0.5f);
        rect.pivot = anchorMin ?? new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObject.AddComponent<Text>();
        text.text = content;
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }

    private static void EnsureSprite(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 2048;
        importer.SaveAndReimport();
    }

    private static string PathToSceneName(string path)
    {
        return System.IO.Path.GetFileNameWithoutExtension(path);
    }
}
