using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Цель")]
    [Tooltip("За кем следит камера")]
    public Transform target;
    [Tooltip("Смещение камеры относительно цели (по X/Y)")]
    public Vector3 offset = Vector3.zero;

    [Header("Плавность")]
    public bool useSmoothing = true;
    [Tooltip("Примерное время выхода на цель, в секундах")]
    public float smoothTime = 0.15f;
    private Vector3 velocity;

    [Header("Мёртвая зона (необязательно)")]
    [Tooltip("Пока цель внутри этой зоны — камера не двигается")]
    public bool useDeadZone = false;
    public Vector2 deadZoneSize = new Vector2(1f, 1f);

    [Header("Границы уровня")]
    public bool clampToBounds = true;
    [Tooltip("Левый-нижний угол уровня в мировых координатах")]
    public Vector2 minBounds = new Vector2(-10f, -10f);
    [Tooltip("Правый-верхний угол уровня в мировых координатах")]
    public Vector2 maxBounds = new Vector2(10f, 10f);
    [Tooltip("Если задан — границы берутся из этого коллайдера и перекрывают min/max")]
    public Collider2D boundsSource;

    [Header("Смещение к курсору при прицеливании (Shift)")]
    [Tooltip("Смещать камеру к курсору, пока игрок целится")]
    public bool aimLookEnabled = true;
    [Tooltip("Максимальное смещение камеры к курсору в мировых единицах")]
    public float aimLookMaxOffset = 3f;
    [Range(0f, 0.95f)]
    [Tooltip("Доля половины экрана от центра, которую курсор должен пройти, прежде чем камера начнёт смещаться")]
    public float aimLookDeadZone = 0.7f;
    [Range(0f, 0.45f)]
    [Tooltip("Отступ от края экрана, который всегда остаётся игроку")]
    public float aimLookPlayerMargin = 0.15f;

    [Header("Положение по Z")]
    public bool lockZ = true;
    public float zPosition = -10f;

    private Camera cam;
    private PlayerController player;

    void Awake()
    {
        cam = GetComponent<Camera>();

        if (target != null)
            player = target.GetComponentInParent<PlayerController>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Куда камера хочет попасть
        Vector3 desired = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            lockZ ? zPosition : target.position.z + offset.z);

        // Мёртвая зона: не двигаем камеру, пока цель рядом с центром
        if (useDeadZone)
        {
            Vector3 current = transform.position;
            if (Mathf.Abs(desired.x - current.x) < deadZoneSize.x * 0.5f) desired.x = current.x;
            if (Mathf.Abs(desired.y - current.y) < deadZoneSize.y * 0.5f) desired.y = current.y;
        }

        // Пока игрок целится (зажат Shift), камера немного тянется к курсору.
        if (aimLookEnabled && player != null && player.IsAiming)
            desired += GetAimLookOffset();

        // Не выпускаем камеру за пределы уровня
        if (clampToBounds)
            desired = ClampToBounds(desired);

        // Сглаживание
        Vector3 next = useSmoothing
            ? Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime)
            : desired;

        // Страховка: даже во время сглаживания не выходим за границы
        if (clampToBounds)
            next = ClampToBounds(next);

        transform.position = next;
    }

    // Считает небольшое смещение камеры в сторону курсора.
    // Работает в экранных координатах, поэтому не зависит от того,
    // куда камера уже сместилась, и не уводит игрока из кадра.
    private Vector3 GetAimLookOffset()
    {
        if (Mouse.current == null || cam == null) return Vector3.zero;

        Vector2 screen = Mouse.current.position.ReadValue();

        // Положение курсора относительно центра экрана: -1 — левый/нижний край,
        // 0 — центр, 1 — правый/верхний край. За пределами окна может быть больше 1.
        float nx = (screen.x / Mathf.Max(1f, Screen.width) - 0.5f) * 2f;
        float ny = (screen.y / Mathf.Max(1f, Screen.height) - 0.5f) * 2f;

        // До мёртвой зоны камера стоит на месте, дальше плавно тянется к курсору.
        float deadZone = Mathf.Clamp(aimLookDeadZone, 0f, 0.95f);
        float range = Mathf.Max(0.001f, 1f - deadZone);
        nx = Mathf.Sign(nx) * Mathf.Clamp01((Mathf.Abs(nx) - deadZone) / range);
        ny = Mathf.Sign(ny) * Mathf.Clamp01((Mathf.Abs(ny) - deadZone) / range);

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        // Игрок должен остаться в поле зрения даже при максимальном смещении.
        float maxOffset = Mathf.Max(0f, aimLookMaxOffset);
        float margin = Mathf.Clamp(aimLookPlayerMargin, 0f, 0.45f);
        float maxX = Mathf.Min(maxOffset, halfW * (1f - margin));
        float maxY = Mathf.Min(maxOffset, halfH * (1f - margin));

        Vector2 aimOffset = new Vector2(nx * maxX, ny * maxY);
        if (aimOffset.magnitude > maxOffset)
            aimOffset = aimOffset.normalized * maxOffset;

        return new Vector3(aimOffset.x, aimOffset.y, 0f);
    }

    // Прижимает позицию камеры так, чтобы её края не выходили за min/max.
    // Учитывает половину высоты и ширины вида камеры.
    private Vector3 ClampToBounds(Vector3 pos)
    {
        Vector2 min = minBounds;
        Vector2 max = maxBounds;

        if (boundsSource != null)
        {
            Bounds b = boundsSource.bounds;
            min = b.min;
            max = b.max;
        }

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float minX = min.x + halfW;
        float maxX = max.x - halfW;
        float minY = min.y + halfH;
        float maxY = max.y - halfH;

        // Если уровень уже, чем вид камеры — центрируем по этой оси
        pos.x = (minX > maxX) ? (min.x + max.x) * 0.5f : Mathf.Clamp(pos.x, minX, maxX);
        pos.y = (minY > maxY) ? (min.y + max.y) * 0.5f : Mathf.Clamp(pos.y, minY, maxY);

        return pos;
    }

    // Рисует границы уровня в редакторе, когда объект выбран
    void OnDrawGizmosSelected()
    {
        if (!clampToBounds) return;

        Vector2 min = minBounds;
        Vector2 max = maxBounds;

        if (boundsSource != null)
        {
            Bounds b = boundsSource.bounds;
            min = b.min;
            max = b.max;
        }

        Gizmos.color = Color.green;
        Vector3 center = new Vector3((min.x + max.x) * 0.5f, (min.y + max.y) * 0.5f, 0f);
        Vector3 size = new Vector3(max.x - min.x, max.y - min.y, 0.1f);
        Gizmos.DrawWireCube(center, size);
    }
}
