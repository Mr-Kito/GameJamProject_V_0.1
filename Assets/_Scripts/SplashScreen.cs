using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;

/// <summary>
/// Стартовый экран: показывает слайды (школа, логотип клуба) с плавным
/// затемнением между ними, пропускается любой кнопкой и открывает меню.
/// </summary>
public class SplashScreen : MonoBehaviour
{
    [Header("Слайды")]
    public CanvasGroup[] slides;
    public CanvasGroup dimmer;

    [Header("Настройки")]
    [Tooltip("Сколько секунд слайд держится на экране")]
    public float holdDuration = 2.4f;
    [Tooltip("Длительность затемнения между слайдами")]
    public float fadeDuration = 0.35f;
    [Tooltip("Сцена, которая откроется после показа")]
    public string nextSceneName = "Menu";

    private bool finished;
    private IDisposable pressListener;

    private void OnEnable()
    {
        // Любая кнопка (клавиатура, мышь, геймпад, тач) пропускает заставку.
        pressListener = InputSystem.onAnyButtonPress.Call(OnAnyButtonPress);
    }

    private void OnDisable()
    {
        if (pressListener != null)
        {
            pressListener.Dispose();
            pressListener = null;
        }
    }

    private void Start()
    {
        // Если кнопку нажали ещё до старта — уже открываем меню.
        if (finished) return;

        if (dimmer != null)
            dimmer.alpha = 1f;

        if (slides != null)
        {
            foreach (CanvasGroup slide in slides)
            {
                if (slide != null)
                    slide.alpha = 0f;
            }
        }

        if (slides == null || slides.Length == 0)
        {
            LoadNext();
            return;
        }

        StartCoroutine(Play());
    }

    private void OnAnyButtonPress(InputControl control)
    {
        Skip();
    }

    /// <summary>
    /// Пропускает оставшиеся слайды и сразу открывает меню.
    /// </summary>
    public void Skip()
    {
        if (finished) return;

        finished = true;
        StopAllCoroutines();
        LoadNext();
    }

    private IEnumerator Play()
    {
        for (int i = 0; i < slides.Length; i++)
        {
            if (finished) yield break;

            CanvasGroup slide = slides[i];
            if (slide == null) continue;

            slide.alpha = 1f;

            // Плавно убираем затемнение — слайд проявляется.
            if (dimmer != null)
                yield return FadeDimmer(1f, 0f);

            yield return new WaitForSecondsRealtime(holdDuration);

            // Плавно затемняем — слайд уходит в темноту.
            if (dimmer != null)
                yield return FadeDimmer(0f, 1f);

            slide.alpha = 0f;
        }

        finished = true;
        LoadNext();
    }

    private IEnumerator FadeDimmer(float from, float to)
    {
        dimmer.alpha = from;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            dimmer.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }

        dimmer.alpha = to;
    }

    private void LoadNext()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("SplashScreen: не задана следующая сцена.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("SplashScreen: сцена '" + nextSceneName + "' не добавлена в Build Settings.");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
