using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Выход. Открывается только когда во всех мишенях на сцене есть стрела,
/// а завершает игру только когда игрок целиком оказался внутри коллайдера выхода.
/// </summary>
public class Exit : MonoBehaviour
{
    [Header("Вид")]
    public SpriteRenderer spriteRenderer;
    public Color closedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
    public Color openColor = new Color(0.3f, 1f, 0.4f, 1f);
    public Sprite closedSprite;
    public Sprite openSprite;

    [Header("Завершение уровня")]
    public string playerTag = "Player";
    public bool quitGame = true;

    private Target[] targets;
    private Collider2D exitCollider;
    private Collider2D playerCollider;
    private bool isOpen;
    private bool finished;

    public string scene;

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        exitCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        targets = FindObjectsByType<Target>(FindObjectsSortMode.None);
        Target.StateChanged += OnTargetStateChanged;

        RefreshState();
    }

    void OnDestroy()
    {
        Target.StateChanged -= OnTargetStateChanged;
    }

    private void OnTargetStateChanged(Target target)
    {
        RefreshState();
    }

    private void RefreshState()
    {
        bool allTargetsHaveArrows = true;

        if (targets != null)
        {
            foreach (Target target in targets)
            {
                if (target != null && !target.HasArrow)
                {
                    allTargetsHaveArrows = false;
                    break;
                }
            }
        }

        SetOpen(allTargetsHaveArrows);
    }

    private void SetOpen(bool open)
    {
        isOpen = open;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = open ? openColor : closedColor;

            if (open && openSprite != null)
                spriteRenderer.sprite = openSprite;
            else if (!open && closedSprite != null)
                spriteRenderer.sprite = closedSprite;
        }

        if (isOpen && !finished && playerCollider != null && IsInside(playerCollider))
        {
            finished = true;
            CompleteLevel();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerCollider = other;
        TryFinish(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerCollider = other;
        TryFinish(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == playerCollider)
            playerCollider = null;
    }

    private void TryFinish(Collider2D other)
    {
        if (!isOpen || finished) return;
        if (!other.CompareTag(playerTag)) return;
        if (!IsInside(other)) return;

        finished = true;
        CompleteLevel();
    }

    private bool IsInside(Collider2D playerCollider)
    {
        if (exitCollider == null) return true;

        return exitCollider.bounds.Contains(playerCollider.bounds.center);
    }

    private void CompleteLevel()
    {
        if (!quitGame) return;

        if (LevelEndScreen.Show(scene) != null)
            return;
        if (!string.IsNullOrEmpty(scene))
            SceneManager.LoadScene(scene);
        else
            Debug.LogWarning("Exit: не задана следующая сцена, а экран окончания уровня недоступен.");
    }
}
