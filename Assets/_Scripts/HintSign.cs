using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Полупрозрачная табличка с текстом-подсказкой для обучающего уровня.
/// Текст редактируется в инспекторе в поле Text.
/// </summary>
[ExecuteAlways]
public class HintSign : MonoBehaviour
{
    [Header("Текст")]
    [TextArea(2, 6)]
    [Tooltip("Текст подсказки на табличке")]
    public string text = "Текст подсказки";
    public Text textComponent;
    public Color textColor = Color.white;

    [Header("Фон")]
    public Image background;
    public Color backgroundColor = new Color(0.05f, 0.05f, 0.08f, 1f);
    [Range(0f, 1f)]
    [Tooltip("Непрозрачность фона таблички")]
    public float backgroundOpacity = 0.65f;

    void Awake()
    {
        Apply();
    }

    void OnValidate()
    {
        Apply();
    }

    /// <summary>Применить текст и оформление к дочерним UI-компонентам.</summary>
    public void Apply()
    {
        if (textComponent == null)
            textComponent = GetComponentInChildren<Text>(true);

        if (background == null)
            background = GetComponentInChildren<Image>(true);

        if (textComponent != null)
        {
            textComponent.text = text;
            textComponent.color = textColor;
        }

        if (background != null)
        {
            Color c = backgroundColor;
            c.a *= backgroundOpacity;
            background.color = c;
        }
    }

    /// <summary>Установить текст подсказки из кода.</summary>
    public void SetText(string value)
    {
        text = value;
        Apply();
    }
}
