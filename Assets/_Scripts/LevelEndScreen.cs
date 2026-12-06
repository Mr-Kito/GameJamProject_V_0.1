using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Экран окончания уровня. Показывается перед загрузкой следующей сцены,
/// выводит количество рестартов и даёт продолжить или выйти в главное меню.
/// </summary>
public class LevelEndScreen : MonoBehaviour
{
    private const string ResourcePath = "LevelEndScreen";

    [Header("Ссылки")]
    public GameObject menuRoot;
    public Text titleText;
    public Text restartsText;
    public Button continueButton;
    public Button menuButton;

    [Header("Настройки")]
    public string mainMenuSceneName = "Menu";
    public string levelCompleteTitle = "Уровень пройден";
    public string gameCompleteTitle = "Игра пройдена";

    private static LevelEndScreen instance;

    private string nextSceneName;
    private float previousTimeScale = 1f;
    private bool previousAudioPause;
    private bool isVisible;

    public static bool IsVisible => instance != null && instance.isVisible;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        if (menuRoot == null)
            menuRoot = gameObject;

        if (continueButton != null)
            continueButton.onClick.AddListener(ContinueToNextLevel);
        else
            Debug.LogWarning("LevelEndScreen: не назначена кнопка «Продолжить».");

        if (menuButton != null)
            menuButton.onClick.AddListener(ReturnToMainMenu);
        else
            Debug.LogWarning("LevelEndScreen: не назначена кнопка «Выйти в меню».");

        if (menuRoot != null && menuRoot != gameObject)
            menuRoot.SetActive(false);
    }

    /// <summary>
    /// Показывает экран окончания уровня. nextSceneName — сцена, которая
    /// загрузится по кнопке «Продолжить». Если сцены нет, экран сообщит,
    /// что игра пройдена, а кнопка продолжения станет неактивной.
    /// </summary>
    public static LevelEndScreen Show(string nextSceneName)
    {
        EnsureEventSystem();

        if (instance == null)
        {
            GameObject prefab = Resources.Load<GameObject>(ResourcePath);
            if (prefab == null)
            {
                Debug.LogError("LevelEndScreen: не найден Resources/" + ResourcePath + ".prefab.");
                return null;
            }

            GameObject screenObject = Instantiate(prefab);
            instance = screenObject.GetComponent<LevelEndScreen>();

            if (instance == null)
            {
                Debug.LogError("LevelEndScreen: у префаба нет компонента LevelEndScreen.");
                Destroy(screenObject);
                return null;
            }
        }

        instance.ShowInternal(nextSceneName);
        return instance;
    }

    private void ShowInternal(string sceneName)
    {
        if (isVisible) return;

        nextSceneName = sceneName;
        bool hasNextScene = !string.IsNullOrEmpty(nextSceneName)
                            && Application.CanStreamedLevelBeLoaded(nextSceneName);

        if (titleText != null)
            titleText.text = hasNextScene ? levelCompleteTitle : gameCompleteTitle;

        if (restartsText != null)
            restartsText.text = "Рестартов: " + PlayerController.LastRunRestartCount;

        if (continueButton != null)
            continueButton.interactable = hasNextScene;

        previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
        previousAudioPause = AudioListener.pause;

        isVisible = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
            player.enabled = false;

        if (menuRoot != null)
            menuRoot.SetActive(true);

        if (EventSystem.current != null)
        {
            GameObject selected = hasNextScene && continueButton != null
                ? continueButton.gameObject
                : (menuButton != null ? menuButton.gameObject : null);
            EventSystem.current.SetSelectedGameObject(selected);
        }
    }

    public void ContinueToNextLevel()
    {
        if (!isVisible) return;
        if (string.IsNullOrEmpty(nextSceneName)) return;
        if (!Application.CanStreamedLevelBeLoaded(nextSceneName)) return;

        RestoreState();
        SceneManager.LoadScene(nextSceneName);
    }

    public void ReturnToMainMenu()
    {
        if (!isVisible) return;
        if (string.IsNullOrEmpty(mainMenuSceneName)) return;

        RestoreState();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void RestoreState()
    {
        if (!isVisible) return;

        isVisible = false;
        Time.timeScale = previousTimeScale;
        AudioListener.pause = previousAudioPause;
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
            StandaloneInputModule legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
                legacyModule.enabled = false;

            inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        if (inputModule.actionsAsset == null)
            inputModule.AssignDefaultActions();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;

        RestoreState();
    }

    private void OnApplicationQuit()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
