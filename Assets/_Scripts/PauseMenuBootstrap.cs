using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Автоматически создаёт меню паузы в игровых сценах.
/// В сцене главного меню пауза не создаётся.
/// </summary>
public static class PauseMenuBootstrap
{
    private const string PauseMenuResourcePath = "PauseMenu";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        // При отключённом Domain Reload статическое событие может остаться с прошлого запуска.
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        TryCreateForScene(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryCreateForScene(scene);
    }

    private static void TryCreateForScene(Scene scene)
    {
        if (!scene.IsValid()) return;

        // В главном меню и на стартовых экранах пауза не нужна.
        if (scene.name == "Menu" || scene.name == "Splash" || scene.name == "Intro"
            || Object.FindAnyObjectByType<MenuController>() != null)
            return;

        if (Object.FindAnyObjectByType<PauseMenu>() != null)
            return;

        GameObject prefab = Resources.Load<GameObject>(PauseMenuResourcePath);
        if (prefab == null)
        {
            Debug.LogError("PauseMenuBootstrap: не найден Resources/PauseMenu.prefab.");
            return;
        }

        Object.Instantiate(prefab);
        EnsureEventSystem();
    }

    private static void EnsureEventSystem()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
        {
            var eventSystemObject = new GameObject("EventSystem");
            eventSystem = eventSystemObject.AddComponent<EventSystem>();
        }

        InputSystemUIInputModule inputModule = eventSystem.GetComponent<InputSystemUIInputModule>();

        if (inputModule == null)
        {
            // Если в сцене остался старый StandaloneInputModule — отключаем его.
            StandaloneInputModule legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
                legacyModule.enabled = false;

            inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        if (inputModule.actionsAsset == null)
            inputModule.AssignDefaultActions();
    }
}
