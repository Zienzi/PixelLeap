using UnityEngine;

/// <summary>
/// Core 2D platformer movement: run + jump, tuned to feel responsive.
/// Includes two classic "game feel" tricks:
///   - Coyote time: lets the player jump for a short window after walking off a ledge.
///   - Jump buffering: lets a jump pressed slightly before landing still register.
/// Attach to the player GameObject alongside a Rigidbody2D and a Collider2D.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 14f;

    [Header("Ground Check")]
    [Tooltip("Empty child GameObject positioned at the player's feet.")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Feel")]
    [Tooltip("Seconds after leaving a platform the player can still jump.")]
    [SerializeField] private float coyoteTime = 0.1f;
    [Tooltip("Seconds a jump press is remembered before landing.")]
    [SerializeField] private float jumpBufferTime = 0.1f;
    [Tooltip("Multiplies gravity while falling, for a snappier arc.")]
    [SerializeField] private float fallGravityMultiplier = 2.2f;
    [Tooltip("Multiplies gravity when the jump button is released early (variable jump height).")]
    [SerializeField] private float lowJumpGravityMultiplier = 2f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private float defaultGravityScale;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultGravityScale = rb.gravityScale;
    }

    private void Update()
    {
        // --- Read input ---
        moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // --- Ground check ---
        isGrounded = groundCheck != null &&
            Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // --- Fire a buffered/coyote jump ---
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }

        // --- Variable jump height: cut the jump short if button released while rising ---
        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }

        // --- Face the direction of movement ---
        if (Mathf.Abs(moveInput) > 0.01f)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveInput), 1f, 1f);
        }
    }

    private void FixedUpdate()
    {
        // Horizontal movement
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // Better jump arc: fall faster than you rise, for snappier platforming
        if (rb.velocity.y < 0f)
        {
            rb.gravityScale = defaultGravityScale * fallGravityMultiplier;
        }
        else if (rb.velocity.y > 0f && !Input.GetButton("Jump"))
        {
            rb.gravityScale = defaultGravityScale * lowJumpGravityMultiplier;
        }
        else
        {
            rb.gravityScale = defaultGravityScale;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
