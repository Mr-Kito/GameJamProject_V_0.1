using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Создаёт экран начала сюжета между меню и первым уровнем. Запуск:
/// Unity -batchmode -quit -projectPath . -executeMethod StorySceneBuilder.BuildStoryScene
/// </summary>
public static class StorySceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Intro.unity";
    private const string SplashScenePath = "Assets/Scenes/Splash.unity";
    private const string MenuScenePath = "Assets/Scenes/Menu.unity";
    private const string GameScenePath = "Assets/Scenes/StudingLevel.unity";
    private const string Level1ScenePath = "Assets/Scenes/Level1.unity";
    private const string FontPath = "Assets/_Fonts/Inter-SemiBold.ttf";

    [MenuItem("GameJam/Rebuild Story Intro Scene")]
    public static void BuildStoryScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Камера с тем же фоном, что и в меню.
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.07f, 0.08f, 0.12f, 1f);
        camera.orthographic = true;
        cameraObject.AddComponent<AudioListener>();

        // Canvas.
        var canvasObject = new GameObject("IntroCanvas", typeof(RectTransform));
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

        var rootObject = new GameObject("StoryIntro");
        StoryIntro intro = rootObject.AddComponent<StoryIntro>();
        canvasObject.transform.SetParent(rootObject.transform, false);

        Text storyLabel = CreateText(
            canvasObject.transform,
            "StoryText",
            intro.storyText,
            font,
            40,
            new Vector2(0f, 40f),
            new Vector2(1400f, 720f),
            TextAnchor.MiddleCenter,
            new Color(0.93f, 0.93f, 0.95f, 1f));

        storyLabel.lineSpacing = 1.15f;
        storyLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
        storyLabel.verticalOverflow = VerticalWrapMode.Overflow;

        Button continueButton = CreateButton(
            canvasObject.transform,
            "ContinueButton",
            "Продолжить",
            font,
            new Vector2(0f, -390f));

        intro.storyLabel = storyLabel;
        intro.continueButton = continueButton;
        intro.nextSceneName = PathToSceneName(GameScenePath);

        EditorSceneManager.SaveScene(scene, ScenePath);

        // Заставка → меню → экран сюжета → учебный уровень → Level1.
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(SplashScenePath, true),
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(ScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true),
            new EditorBuildSettingsScene(Level1ScenePath, true),
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Экран начала сюжета создан: " + ScenePath);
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
            Color.white);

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
        Color color)
    {
        var textObject = new GameObject(name, typeof(RectTransform));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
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

    private static string PathToSceneName(string path)
    {
        return System.IO.Path.GetFileNameWithoutExtension(path);
    }
}
