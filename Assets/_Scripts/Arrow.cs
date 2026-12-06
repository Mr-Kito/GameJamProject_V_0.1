using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Arrow : MonoBehaviour
{
    [Header("fly")]
    public float speed = 14f;
    public float lifetime = 3f;
    public LayerMask hitMask = ~0;

    [Header("Отскок")]
    public LayerMask bounceMask = 1 << 6;
    [Range(0f, 1f)]
    public float bounceDamping = 0.6f;
    public float bouncePushOut = 0.06f;

    [Header("effects")]
    private AudioSource audioSource;
    public AudioClip clip;

    private Rigidbody2D rb;
    private Collider2D col;
    private Vector2 direction = Vector2.right;
    private float lifeTimer;
    private bool launched;
    private bool hasHit;
    private bool pickedUp;
    private GameObject owner;
    private Target stuckTarget;
    private Collider2D lastBounceCollider;
    private float bounceIgnoreTimer;

    public bool CanPickUp => hasHit && !pickedUp;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();
    }

    public void Launch(Vector2 dir, float launchSpeed, GameObject shooter = null)
    {
        direction = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
        speed = launchSpeed;
        owner = shooter;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        rb.linearVelocity = direction * speed;

        launched = true;
        lifeTimer = 0f;
        hasHit = false;
        pickedUp = false;
    }

    void FixedUpdate()
    {
        if (bounceIgnoreTimer > 0f)
            bounceIgnoreTimer -= Time.fixedDeltaTime;

        if (!launched || hasHit) return;

        lifeTimer += Time.fixedDeltaTime;

        if (lifeTimer >= lifetime)
        {
            Stick(transform.position);
            return;
        }
        if (rb.linearVelocity.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        Vector2 delta = rb.linearVelocity * Time.fixedDeltaTime;
        if (delta.sqrMagnitude < 0.000001f) return;

        int mask = hitMask.value | bounceMask.value;
        RaycastHit2D[] hits = Physics2D.RaycastAll(rb.position, delta.normalized, delta.magnitude, mask);
        RaycastHit2D nearest = default;
        float best = float.MaxValue;

        foreach (RaycastHit2D h in hits)
        {
            if (h.collider == null || h.collider == col) continue;
            if (h.collider.GetComponent<Arrow>() != null) continue;
            if (h.collider.GetComponentInParent<InvisibleWall>() != null) continue;
            if (h.collider.GetComponentInParent<Exit>() != null) continue;
            if (owner != null && (h.collider.transform == owner.transform || h.collider.transform.IsChildOf(owner.transform))) continue;
            if (IsIgnoredBounceCollider(h.collider)) continue;

            if (h.distance < best)
            {
                best = h.distance;
                nearest = h;
            }
        }

        if (nearest.collider != null)
        {
            if (IsBounceCollider(nearest.collider))
            {
                Bounce(nearest.point, nearest.normal, nearest.collider);
                return;
            }

            Target target = nearest.collider.GetComponentInParent<Target>();
            Stick(nearest.point);
            RegisterInTarget(target);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!launched || hasHit) return;
        if (other == col) return;
        if (other.GetComponent<Arrow>() != null) return;
        if (other.GetComponentInParent<InvisibleWall>() != null) return;
        if (other.GetComponentInParent<Exit>() != null) return;
        if (owner != null && (other.transform == owner.transform || other.transform.IsChildOf(owner.transform))) return;
        if (IsIgnoredBounceCollider(other)) return;

        bool isBounce = IsBounceCollider(other);
        if (!isBounce && ((1 << other.gameObject.layer) & hitMask.value) == 0) return;

        if (isBounce)
        {
            Vector2 point = other.ClosestPoint(rb.position);
            Vector2 normal = (Vector2)rb.position - point;

            if (normal.sqrMagnitude < 0.000001f)
                normal = -rb.linearVelocity.normalized;

            Bounce(point, normal, other);
            return;
        }

        Target target = other.GetComponentInParent<Target>();
        Stick(transform.position);
        RegisterInTarget(target);
    }

    private bool IsBounceCollider(Collider2D other)
    {
        return other != null && (((1 << other.gameObject.layer) & bounceMask.value) != 0);
    }

    private bool IsIgnoredBounceCollider(Collider2D other)
    {
        return other != null && other == lastBounceCollider && bounceIgnoreTimer > 0f;
    }

    private void Bounce(Vector2 point, Vector2 normal, Collider2D other)
    {
        if (hasHit) return;

        if (normal.sqrMagnitude < 0.000001f)
        {
            Vector2 velocityDirection = rb.linearVelocity.normalized;
            normal = velocityDirection.sqrMagnitude > 0.0001f ? -velocityDirection : Vector2.up;
        }

        normal.Normalize();

        Vector2 incoming = rb.linearVelocity;
        Vector2 reflected = Vector2.Reflect(incoming, normal);

        if (Vector2.Dot(reflected, normal) <= 0f)
            reflected = normal * incoming.magnitude;

        reflected *= bounceDamping;

        rb.position = point + normal * Mathf.Max(0.01f, bouncePushOut);
        rb.linearVelocity = reflected;

        if (reflected.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(reflected.y, reflected.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        lastBounceCollider = other;
        bounceIgnoreTimer = 0.08f;
    }

    private void RegisterInTarget(Target target)
    {
        if (target == null || stuckTarget != null) return;

        stuckTarget = target;
        target.NotifyArrowEntered(this);
    }

    void OnDestroy()
    {
        if (stuckTarget != null)
            stuckTarget.NotifyArrowLeft(this);
    }

    private void Stick(Vector2 point)
    {
        if (hasHit) return;
        hasHit = true;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        transform.position = point;
        audioSource.PlayOneShot(clip);
    }
    public void PickUp()
    {
        if (!CanPickUp) return;

        pickedUp = true;
        Destroy(gameObject);
    }
}
