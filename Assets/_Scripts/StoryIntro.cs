using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Экран начала сюжета: показывает заданный текст и ждёт нажатия кнопки.
/// Сам никуда не переходит — следующий уровень загружается только по кнопке.
/// </summary>
public class StoryIntro : MonoBehaviour
{
    [Header("Текст")]
    [TextArea(6, 20)]
    [Tooltip("Текст начала сюжета. Можно менять прямо здесь — он сразу обновится на экране.")]
    public string storyText =
        "Омск. Клуб стрельбы из лука «Сапсан».\n\n" +
        "Ты — молодой лучник, и сегодня твой первый турнир. " +
        "Порази все мишени стрелами и доберись до выхода.\n\n" +
        "Удачи!";

    [Tooltip("Текстовое поле на экране")]
    public Text storyLabel;

    [Header("Кнопка")]
    public Button continueButton;

    [Header("Сцены")]
    public string nextSceneName = "StudingLevel";

    private void Awake()
    {
        ApplyText();

        if (continueButton != null)
            continueButton.onClick.AddListener(Continue);
        else
            Debug.LogWarning("StoryIntro: не назначена кнопка «Продолжить».");
    }

    private void OnValidate()
    {
        ApplyText();
    }

    public void Continue()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("StoryIntro: не задана следующая сцена.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("StoryIntro: сцена '" + nextSceneName + "' не добавлена в Build Settings.");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private void ApplyText()
    {
        if (storyLabel != null)
            storyLabel.text = storyText;
    }
}
