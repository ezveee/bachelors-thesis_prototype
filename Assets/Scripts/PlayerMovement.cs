using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Move")] public float moveSpeed = 6f;

    [Header("Jump")] public float jumpForce = 12f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.1f;

    [Header("Variable Jump")] public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 4f;

    [Header("Ground Check")] public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Pogo")] public float pogoUpVelocity = 14f;
    public bool requireDownForPogo = true;

    [Header("Pogo Feel")] public float pogoAscentGravityMultiplier = 2.0f;
    public float pogoApexVyThreshold = 0.01f;
    public float pogoFallBoostDuration = 0.18f;
    public float pogoExtraFallMultiplier = 3.2f;

    [Header("Dash")] public float dashSpeed = 16f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.4f;
    public float dashGravityScale = 0f;
    public bool allowAirDash = true;
    public int maxAirDashes = 1;
    public KeyCode dashKey = KeyCode.LeftShift;

    Rigidbody2D rb;
    PlayerInventory inv;

    float coyoteCounter;
    float jumpBufferCounter;
    float baseScaleX = 1f;

    bool isPogoing;
    float pogoFallBoostTimer;

    bool isDashing;
    float dashTimer;
    float dashCooldownTimer;
    int airDashesLeft;
    float originalGravity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inv = GetComponent<PlayerInventory>();
        baseScaleX = Mathf.Abs(transform.localScale.x) > 1e-4f ? Mathf.Abs(transform.localScale.x) : 1f;
        originalGravity = rb.gravityScale;
        airDashesLeft = maxAirDashes;
    }

    void Update()
    {
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded) airDashesLeft = maxAirDashes;

        dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - Time.deltaTime);

        if (!isDashing)
        {
            float moveInput = Input.GetAxisRaw("Horizontal");
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

            if (Mathf.Abs(moveInput) > 0.01f)
                Face(Mathf.Sign(moveInput));
        }

        coyoteCounter = isGrounded ? coyoteTime : Mathf.Max(0f, coyoteCounter - Time.deltaTime);
        jumpBufferCounter = Input.GetButtonDown("Jump")
            ? jumpBufferTime
            : Mathf.Max(0f, jumpBufferCounter - Time.deltaTime);

        if (!isDashing && inv is not null && inv.hasDash && dashCooldownTimer <= 0f)
        {
            bool dashPressed = Input.GetKeyDown(dashKey) || Input.GetButtonDown("Fire3");
            if (dashPressed && (isGrounded || (allowAirDash && airDashesLeft > 0)))
            {
                StartDash();
                if (!isGrounded && allowAirDash) airDashesLeft--;
            }
        }

        if (!isDashing && jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f) EndDash();
        }
    }


    void FixedUpdate()
    {
        if (isDashing) return;

        bool jumpHeld = Input.GetButton("Jump");

        if (isPogoing)
        {
            if (rb.linearVelocity.y > 0f && pogoAscentGravityMultiplier > 1f)
            {
                rb.linearVelocity += Vector2.up * (
                    Physics2D.gravity.y * (pogoAscentGravityMultiplier - 1f) * rb.gravityScale * Time.fixedDeltaTime
                );
            }

            if (rb.linearVelocity.y <= pogoApexVyThreshold)
            {
                isPogoing = false;
                pogoFallBoostTimer = pogoFallBoostDuration;
            }

            return;
        }

        if (pogoFallBoostTimer > 0f && rb.linearVelocity.y < 0f)
        {
            pogoFallBoostTimer -= Time.fixedDeltaTime;
            rb.linearVelocity += Vector2.up * (
                Physics2D.gravity.y * (pogoExtraFallMultiplier - 1f) * rb.gravityScale * Time.fixedDeltaTime
            );
            return;
        }

        if (rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity += Vector2.up *
                                 (Physics2D.gravity.y * (fallMultiplier - 1f) * rb.gravityScale * Time.fixedDeltaTime);
        }
        else if (rb.linearVelocity.y > 0f && !jumpHeld)
        {
            rb.linearVelocity += Vector2.up *
                                 (Physics2D.gravity.y * (lowJumpMultiplier - 1f) * rb.gravityScale *
                                  Time.fixedDeltaTime);
        }
    }

    void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        float input = Input.GetAxisRaw("Horizontal");
        float dir = Mathf.Abs(input) > 0.01f ? Mathf.Sign(input) : Mathf.Sign(transform.localScale.x);
        Face(dir);

        originalGravity = rb.gravityScale;
        rb.gravityScale = dashGravityScale;

        rb.linearVelocity = new Vector2(dir * dashSpeed, 0f);
    }

    void EndDash()
    {
        isDashing = false;
        rb.gravityScale = originalGravity;
    }

    public void OnPogoBounce()
    {
        if (requireDownForPogo && Input.GetAxisRaw("Vertical") >= 0f)
            return;

        if (isDashing) EndDash();

        float vy0 = pogoUpVelocity * Mathf.Sqrt(Mathf.Max(1f, pogoAscentGravityMultiplier));
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, pogoUpVelocity);

        isPogoing = true;

        pogoFallBoostTimer = 0f;
        jumpBufferCounter = 0f;
        coyoteCounter = 0f;
        
        airDashesLeft = maxAirDashes;
    }

    void Face(float sign)
    {
        var s = transform.localScale;
        s.x = baseScaleX * sign;
        transform.localScale = s;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck is null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}