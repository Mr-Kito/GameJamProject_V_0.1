using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Меню паузы. Замораживает игру через Time.timeScale и AudioListener.pause,
/// поэтому физика, полёт стрел, анимации, частицы и звук останавливаются.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [Header("Ссылки")]
    public GameObject menuRoot;
    public Button continueButton;
    public Button returnToMenuButton;

    [Header("Настройки")]
    public string mainMenuSceneName = "Menu";

    private bool isPaused;
    private float previousTimeScale = 1f;
    private bool previousAudioPause;
    private PlayerController playerController;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (menuRoot == null)
            menuRoot = gameObject;

        if (continueButton != null)
            continueButton.onClick.AddListener(Resume);
        else
            Debug.LogWarning("PauseMenu: не назначена кнопка «Продолжить».");

        if (returnToMenuButton != null)
            returnToMenuButton.onClick.AddListener(ReturnToMainMenu);
        else
            Debug.LogWarning("PauseMenu: не назначена кнопка «Вернуться в меню».");

        if (menuRoot != null)
            menuRoot.SetActive(false);
    }

    private void Update()
    {
        // На экране окончания уровня пауза не нужна.
        if (LevelEndScreen.IsVisible) return;

        if (Keyboard.current == null) return;

        // Time.timeScale = 0 не останавливает Update, поэтому Esc работает и на паузе.
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (isPaused || LevelEndScreen.IsVisible) return;

        previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
        previousAudioPause = AudioListener.pause;

        isPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        // Дополнительно отключаем управление игроком, чтобы ввод не накапливался на паузе.
        playerController = FindAnyObjectByType<PlayerController>();
        if (playerController != null)
            playerController.enabled = false;

        if (menuRoot != null)
            menuRoot.SetActive(true);

        if (EventSystem.current != null && continueButton != null)
            EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }

    public void Resume()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = previousTimeScale;
        AudioListener.pause = previousAudioPause;

        if (playerController != null)
        {
            playerController.enabled = true;
            playerController = null;
        }

        if (menuRoot != null)
            menuRoot.SetActive(false);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public void ReturnToMainMenu()
    {
        // Сначала снимаем паузу, чтобы меню загружалось в нормальном состоянии.
        Resume();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        // Если игру остановили или сцену выгрузили прямо на паузе — возвращаем нормальное состояние.
        if (!isPaused) return;

        Time.timeScale = previousTimeScale;
        AudioListener.pause = previousAudioPause;
    }

    private void OnApplicationQuit()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
