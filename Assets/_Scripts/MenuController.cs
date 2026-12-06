using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Управляет главным меню: запускает игру, открывает настройки и завершает приложение.
/// </summary>
public class MenuController : MonoBehaviour
{
    [Header("Кнопки")]
    public Button startButton;
    public Button settingsButton;
    public Button exitButton;

    [Header("Сцена игры")]
    public string gameSceneName = "Intro";

    private void Awake()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        else
            Debug.LogWarning("MenuController: не назначена кнопка «Начать игру».");

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
        else
            Debug.LogWarning("MenuController: не назначена кнопка «Настройки».");

        if (exitButton != null)
            exitButton.onClick.AddListener(QuitGame);
        else
            Debug.LogWarning("MenuController: не назначена кнопка «Выход».");
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        // Заглушка: экран настроек будет добавлен позже.
        Debug.Log("Настройки пока недоступны.");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
