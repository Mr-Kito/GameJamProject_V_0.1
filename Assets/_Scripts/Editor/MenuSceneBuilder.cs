using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Создаёт сцену главного меню. Запуск:
/// Unity -batchmode -quit -projectPath . -executeMethod MenuSceneBuilder.BuildMenuScene
/// </summary>
public static class MenuSceneBuilder
{
    private const string MenuScenePath = "Assets/Scenes/Menu.unity";
    private const string SplashScenePath = "Assets/Scenes/Splash.unity";
    private const string IntroScenePath = "Assets/Scenes/Intro.unity";
    private const string GameScenePath = "Assets/Scenes/StudingLevel.unity";
    private const string Level1ScenePath = "Assets/Scenes/Level1.unity";
    private const string FontPath = "Assets/_Fonts/Inter-SemiBold.ttf";
    private const string LevelEndPrefabPath = "Assets/Resources/LevelEndScreen.prefab";

    [MenuItem("GameJam/Rebuild Main Menu Scene")]
    public static void BuildMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Камера с однотонным тёмным фоном.
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.07f, 0.08f, 0.12f, 1f);
        camera.orthographic = true;
        cameraObject.AddComponent<AudioListener>();

        // Canvas.
        var canvasObject = new GameObject("MenuCanvas", typeof(RectTransform));
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        // EventSystem с поддержкой нового Input System.
        var eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        InputSystemUIInputModule inputModule = eventSystemObject.AddComponent<InputSystemUIInputModule>();
        inputModule.AssignDefaultActions();

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);

        // Название игры.
        CreateText(
            canvasObject.transform,
            "Title",
            "Игра",
            font,
            100,
            new Vector2(0f, 250f),
            new Vector2(1000f, 180f),
            TextAnchor.MiddleCenter,
            Color.white);

        // Кнопки по центру экрана.
        Button startButton = CreateButton(canvasObject.transform, "StartButton", "Начать игру", font, new Vector2(0f, 50f));
        Button settingsButton = CreateButton(canvasObject.transform, "SettingsButton", "Настройки", font, new Vector2(0f, -80f));
        Button exitButton = CreateButton(canvasObject.transform, "ExitButton", "Выход", font, new Vector2(0f, -210f));

        // Подпись в нижнем правом углу.
        CreateText(
            canvasObject.transform,
            "Credits",
            "Сделано AndersonGameStudio",
            font,
            30,
            new Vector2(-40f, 30f),
            new Vector2(720f, 50f),
            TextAnchor.LowerRight,
            new Color(1f, 1f, 1f, 0.65f),
            new Vector2(1f, 0f),
            new Vector2(1f, 0f));

        // Пометка Demo в нижнем левом углу.
        CreateText(
            canvasObject.transform,
            "DemoLabel",
            "Demo",
            font,
            36,
            new Vector2(40f, 30f),
            new Vector2(300f, 60f),
            TextAnchor.LowerLeft,
            new Color(1f, 1f, 1f, 0.65f),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f));

        // Контроллер меню.
        var controllerObject = new GameObject("MenuController");
        MenuController controller = controllerObject.AddComponent<MenuController>();
        controller.startButton = startButton;
        controller.settingsButton = settingsButton;
        controller.exitButton = exitButton;
        controller.gameSceneName = PathToSceneName(IntroScenePath);

        EditorSceneManager.SaveScene(scene, MenuScenePath);

        // Заставка → меню → экран сюжета → учебный уровень → Level1.
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(SplashScenePath, true),
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(IntroScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true),
            new EditorBuildSettingsScene(Level1ScenePath, true),
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Главное меню создано: " + MenuScenePath);
    }

    [MenuItem("GameJam/Rebuild Pause Menu Prefab")]
    public static void BuildPauseMenuPrefab()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);

        var root = new GameObject("PauseMenu");
        PauseMenu pauseMenu = root.AddComponent<PauseMenu>();

        var canvasObject = new GameObject("PauseCanvas", typeof(RectTransform));
        canvasObject.transform.SetParent(root.transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        // Полупрозрачный фон, который также перекрывает клики по игре.
        CreateBackground(canvasObject.transform);

        CreateText(
            canvasObject.transform,
            "PauseTitle",
            "Пауза",
            font,
            100,
            new Vector2(0f, 250f),
            new Vector2(1000f, 180f),
            TextAnchor.MiddleCenter,
            Color.white);

        Button continueButton = CreateButton(canvasObject.transform, "ContinueButton", "Продолжить", font, new Vector2(0f, 50f));
        Button returnButton = CreateButton(canvasObject.transform, "ReturnToMenuButton", "Вернуться в меню", font, new Vector2(0f, -80f));

        CreateText(
            canvasObject.transform,
            "Credits",
            "Сделано AndersonGameStudio",
            font,
            30,
            new Vector2(-40f, 30f),
            new Vector2(720f, 50f),
            TextAnchor.LowerRight,
            new Color(1f, 1f, 1f, 0.65f),
            new Vector2(1f, 0f),
            new Vector2(1f, 0f));

        pauseMenu.menuRoot = canvasObject;
        pauseMenu.continueButton = continueButton;
        pauseMenu.returnToMenuButton = returnButton;
        pauseMenu.mainMenuSceneName = PathToSceneName("Assets/Scenes/Menu.unity");

        // В префабе меню выключено, включится только при нажатии Esc.
        canvasObject.SetActive(false);

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        const string prefabPath = "Assets/Resources/PauseMenu.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);

        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Меню паузы создано: " + prefabPath);
    }

    [MenuItem("GameJam/Rebuild Level End Screen Prefab")]
    public static void BuildLevelEndScreenPrefab()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);

        var root = new GameObject("LevelEndScreen");
        LevelEndScreen screen = root.AddComponent<LevelEndScreen>();

        var canvasObject = new GameObject("EndLevelCanvas", typeof(RectTransform));
        canvasObject.transform.SetParent(root.transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 2000;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        CreateBackground(canvasObject.transform);

        Text title = CreateText(
            canvasObject.transform,
            "EndTitle",
            "Уровень пройден",
            font,
            90,
            new Vector2(0f, 260f),
            new Vector2(1200f, 160f),
            TextAnchor.MiddleCenter,
            Color.white);

        Text restarts = CreateText(
            canvasObject.transform,
            "RestartsText",
            "Рестартов: 0",
            font,
            48,
            new Vector2(0f, 70f),
            new Vector2(800f, 80f),
            TextAnchor.MiddleCenter,
            new Color(1f, 1f, 1f, 0.9f));

        Button continueButton = CreateButton(canvasObject.transform, "ContinueButton", "Продолжить", font, new Vector2(0f, -50f));
        Button menuButton = CreateButton(canvasObject.transform, "MenuButton", "Выйти в меню", font, new Vector2(0f, -180f));

        CreateText(
            canvasObject.transform,
            "Credits",
            "Сделано AndersonGameStudio",
            font,
            30,
            new Vector2(-40f, 30f),
            new Vector2(720f, 50f),
            TextAnchor.LowerRight,
            new Color(1f, 1f, 1f, 0.65f),
            new Vector2(1f, 0f),
            new Vector2(1f, 0f));

        screen.menuRoot = canvasObject;
        screen.titleText = title;
        screen.restartsText = restarts;
        screen.continueButton = continueButton;
        screen.menuButton = menuButton;
        screen.mainMenuSceneName = PathToSceneName(MenuScenePath);

        // В префабе экран выключен, включится только после прохождения уровня.
        canvasObject.SetActive(false);

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        PrefabUtility.SaveAsPrefabAsset(root, LevelEndPrefabPath);

        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Экран окончания уровня создан: " + LevelEndPrefabPath);
    }

    private static Image CreateBackground(Transform parent)
    {
        var backgroundObject = new GameObject("Background", typeof(RectTransform));
        backgroundObject.transform.SetParent(parent, false);

        RectTransform rect = backgroundObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = backgroundObject.AddComponent<Image>();
        image.color = new Color(0.02f, 0.02f, 0.04f, 0.65f);
        image.raycastTarget = true;

        return image;
    }

    private static Button CreateButton(Transform parent, string name, string label, Font font, Vector2 position)
    {
        var buttonObject = new GameObject(name, typeof(RectTransform));
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(480f, 100f);

        Image background = buttonObject.AddComponent<Image>();
        background.color = new Color(0.16f, 0.18f, 0.24f, 1f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.ColorTint;

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.16f, 0.18f, 0.24f, 1f);
        colors.highlightedColor = new Color(0.25f, 0.3f, 0.42f, 1f);
        colors.pressedColor = new Color(0.1f, 0.12f, 0.18f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(0.12f, 0.13f, 0.16f, 1f);
        colors.fadeDuration = 0.1f;
        button.colors = colors;

        CreateText(
            buttonObject.transform,
            "Label",
            label,
            font,
            44,
            Vector2.zero,
            new Vector2(480f, 100f),
            TextAnchor.MiddleCenter,
            Color.white,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            false);

        return button;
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
        Vector2? anchorMax = null,
        bool raycastTarget = false)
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
        text.raycastTarget = raycastTarget;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }

    private static string PathToSceneName(string path)
    {
        return System.IO.Path.GetFileNameWithoutExtension(path);
    }
}
