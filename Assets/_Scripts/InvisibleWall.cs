using UnityEngine;

/// <summary>
/// Невидимая стена: не даёт пройти игроку, но пропускает стрелы.
/// Исчезает навсегда, как только во всех мишенях на сцене окажется стрела.
/// </summary>
public class InvisibleWall : MonoBehaviour
{
    private Target[] targets;
    private bool removed;

    void Start()
    {
        targets = FindObjectsByType<Target>(FindObjectsSortMode.None);
        Target.StateChanged += OnTargetStateChanged;

        TryRemove();
    }

    void OnDestroy()
    {
        Target.StateChanged -= OnTargetStateChanged;
    }

    private void OnTargetStateChanged(Target target)
    {
        TryRemove();
    }

    private void TryRemove()
    {
        if (removed) return;

        // Ждём, пока во всех мишенях будут стрелы
        if (targets != null)
        {
            foreach (Target target in targets)
                if (target != null && !target.HasArrow)
                    return;
        }

        // Стена исчезает один раз и больше не возвращается
        removed = true;
        Target.StateChanged -= OnTargetStateChanged;
        Destroy(gameObject);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Collider2D c = GetComponent<Collider2D>();
        if (c == null) return;

        Gizmos.color = new Color(1f, 0.5f, 0f, 0.5f);
        Gizmos.DrawWireCube(c.bounds.center, c.bounds.size);
    }
#endif
}
