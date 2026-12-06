using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float PlayerSpeed = 5.0f;
    public float aimDeceleration = 15f;

    [Header("Jump")]
    public float pushForce = 5f;    
    public float holdForce = 30f;       
    public float maxHoldTime = 0.2f;       
    [Range(0f, 1f)]
    public float jumpCutMultiplier = 0.5f;
    private float jumpHoldTimer;
    private bool isJumping;

    [Header("Bow")]
    public InputAction AimAction;
    public Transform bowPivot;
    public GameObject arrowPrefab;
    public float chargeTime = 0.5f;
    public float minShootSpeed = 8f;
    public float maxShootSpeed = 18f;
    public float shootCooldown = 0.15f;
    public float bowRestAngle = -45f;
    public float bowOffset = 0.7f;

    [Header("Arrows")]
    public int maxArrows = 3;
    public int arrowCount = 3;


    [SerializeField] private int restartCount;

    public int RestartCount => restartCount;

    public static int LastRunRestartCount { get; private set; }

    private bool isAiming;
    private float aimCharge;
    private Vector2 aimDirection = Vector2.right;
    private float nextShootTime;
    private Camera cam;
    private int facing = 1;

    public bool IsAiming => isAiming;

    private float cooldown = 0.15f;
    private float nextPushTime;

    public Rigidbody2D rb;
    public Collider2D col;

    public InputAction MoveAction;
    public InputAction JumpAction;

    public InputAction RestartAction;
    public AudioClip jumpclip;

    private AudioSource audio;
    Vector2 MoveInp;

    void Start()
    {
        MoveAction.Enable();
        JumpAction.Enable();
        RestartAction.Enable();

        restartCount = 0;
        LastRunRestartCount = 0;

        audio = GetComponent<AudioSource>();

        cam = Camera.main;

        if (AimAction == null)
            AimAction = new InputAction("Aim", InputActionType.Button);

        if (AimAction.bindings.Count == 0)
        {
            if (AimAction.enabled) AimAction.Disable();
            AimAction.AddBinding("<Keyboard>/leftShift");
            AimAction.AddBinding("<Keyboard>/rightShift");
        }

        AimAction.Enable();

        SetBowPose(EffectiveRestAngle);
    }

    void Update()
    {
        MoveInp = MoveAction.ReadValue<Vector2>();

        Aim();
        UpdateFacing();
        Jump();
        Restart();
    }

    private void UpdateFacing()
    {

        Vector2 lookDir = isAiming ? aimDirection : MoveInp;

        if (Mathf.Abs(lookDir.x) < 0.01f) return;

        facing = lookDir.x > 0f ? 1 : -1;

    }

    void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if (isAiming)
        {

            float vx = Mathf.MoveTowards(
                rb.linearVelocity.x,
                0f,
                aimDeceleration * Time.fixedDeltaTime);

            rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
            return;
        }

        float moveVx = MoveInp.x * PlayerSpeed;
        rb.linearVelocity = new Vector2(moveVx, rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        Bounds b = col.bounds;

        Vector2 center = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 size = new Vector2(b.size.x * 0.9f, 0.1f);

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);
        foreach (Collider2D hit in hits)
        {
            if (hit == col) continue;
            if (hit.isTrigger) continue;
            if (hit.attachedRigidbody == rb) continue;

            return true;
        }

        return false;
    }
    public void Jump()
    {
        if (!isAiming && JumpAction.WasPressedThisFrame() && IsGrounded() && Time.time > nextPushTime)
        {
            nextPushTime = Time.time + cooldown;

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * pushForce, ForceMode2D.Impulse);
            audio.PlayOneShot(jumpclip);

            isJumping = true;
            jumpHoldTimer = 0f;
        }

        if (isJumping)
        {
            bool canHold = !isAiming
                           && JumpAction.IsPressed()
                           && jumpHoldTimer < maxHoldTime
                           && rb.linearVelocity.y > 0f;

            if (canHold)
            {
                rb.linearVelocity += Vector2.up * holdForce * Time.deltaTime;
                jumpHoldTimer += Time.deltaTime;
            }
            else
            {
                if (JumpAction.WasReleasedThisFrame()
                    && jumpHoldTimer < maxHoldTime
                    && rb.linearVelocity.y > 0f)
                {
                    rb.linearVelocity = new Vector2(
                        rb.linearVelocity.x,
                        rb.linearVelocity.y * jumpCutMultiplier);
                }

                isJumping = false;
            }
        }
    }

    private void Aim()
    {
        if (AimAction.WasPressedThisFrame())
        {
            isAiming = true;
            aimCharge = 0f;
            UpdateAimDirection();
        }

        if (!isAiming)
        {
            SetBowPose(EffectiveRestAngle);
            return;
        }

        UpdateAimDirection();

        float aimAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        SetBowPose(aimAngle);

        if (chargeTime > 0f)
        {
            aimCharge = Mathf.Clamp01(aimCharge + Time.deltaTime / chargeTime);
        }
        else
            aimCharge = 1f;

        if (AimAction.WasReleasedThisFrame())
        {
            Shoot(aimCharge);
            isAiming = false;
            aimCharge = 0f;
        }
    }

    private void UpdateAimDirection()
    {
        Vector2 origin = transform.position;

        if (Mouse.current != null && cam != null)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
            Vector2 dir = new Vector2(world.x, world.y) - origin;

            if (dir.sqrMagnitude > 0.0001f)
            {
                aimDirection = dir.normalized;
                return;
            }
        }

        if (Mathf.Abs(MoveInp.x) > 0.01f)
            aimDirection = new Vector2(Mathf.Sign(MoveInp.x), 0f);
    }
    private float EffectiveRestAngle =>
        facing < 0 ? 180f - bowRestAngle : bowRestAngle;

    private void SetBowPose(float angleDeg)
    {
        if (bowPivot == null) return;

        float rad = angleDeg * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

        bowPivot.position = (Vector2)transform.position + dir * bowOffset;
        bowPivot.rotation = Quaternion.Euler(0f, 0f, angleDeg + 90f);
    }

    private void Shoot(float charge)
    {
        if (arrowPrefab == null || Time.time < nextShootTime) return;
        if (arrowCount <= 0) return;

        nextShootTime = Time.time + shootCooldown;

        Vector2 origin = bowPivot != null ? (Vector2)bowPivot.position : (Vector2)transform.position;
        float speed = Mathf.Lerp(minShootSpeed, maxShootSpeed, Mathf.Clamp01(charge));

        GameObject arrowObj = Instantiate(arrowPrefab, origin, Quaternion.identity);
        Arrow arrow = arrowObj.GetComponent<Arrow>();

        if (arrow != null)
        {
            arrow.Launch(aimDirection, speed, gameObject);
            arrowCount--;
        }
        else
        {
            Destroy(arrowObj);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryPickUpArrow(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryPickUpArrow(other);
    }

    private void TryPickUpArrow(Collider2D other)
    {
        Arrow arrow = other.GetComponent<Arrow>();
        if (arrow == null || !arrow.CanPickUp) return;
        if (arrowCount >= maxArrows) return;

        arrow.PickUp();
        arrowCount = Mathf.Min(maxArrows, arrowCount + 1);
    }

    public void Restart()
    {
        if (RestartAction.WasPressedThisFrame())
            RestartArrows();
    }

    public void RestartArrows()
    {
        restartCount++;
        LastRunRestartCount = restartCount;
        ResetArrows();
    }

    private void ResetArrows()
    {
        Arrow[] arrows = FindObjectsByType<Arrow>();
        foreach (Arrow arrow in arrows)
        {
            if (arrow != null)
                Destroy(arrow.gameObject);
        }

        arrowCount = Mathf.Max(0, maxArrows);
    }
}
