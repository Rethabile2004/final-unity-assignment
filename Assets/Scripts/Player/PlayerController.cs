using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Handles player movement, jumping (double jump), ground check, and animations
// How to play: right and left arrows to move, press space bar for jumping, and for double jump press and hold the space bar

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheckPosition;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;
    public int maxJumps = 2;

    [Header("Dash")]
    public float dashForce = 15f;
    public float dashCooldown = 1f;
    private bool canDash = true;
    private bool isDashing = false;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;
    private bool isGrounded;
    private float horizontalInput;
    private AudioManager am;
    private int jumpsRemaining;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        am = AudioManager.Instance;

        // Safety check: make sure gravity is on
        if (rb.gravityScale == 0f)
        {
            rb.gravityScale = 3f;
            Debug.LogWarning("PlayerController: gravityScale was 0, set to 3. Fix this in the Inspector.");
        }

        // Kill any upward velocity the player might spawn with
        rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheckPosition.position,
            groundCheckRadius,
            groundLayer
        );

        horizontalInput = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontalInput = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            horizontalInput = 1f;

        if (isGrounded)
            jumpsRemaining = maxJumps;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            if (am != null) am.PlaySFX(am.jumpSFX);
            if (jumpsRemaining == 0)
                StartCoroutine(DoubleJumpAnim());
        }

        // Dash on Left Shift
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && canDash && !isDashing)
            StartCoroutine(Dash());

        if (horizontalInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (horizontalInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("isGrounded", isGrounded);
    }

    private void FixedUpdate()
    {
        if (isDashing) return;

        // Only override X velocity — let gravity handle Y naturally
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private IEnumerator Dash()
    {
        isDashing = true;
        canDash = false;

        float direction = transform.localScale.x > 0 ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * dashForce, rb.linearVelocity.y);

        sr.color = new Color(0.5f, 0.5f, 1f, 0.7f);

        yield return new WaitForSeconds(0.2f);

        isDashing = false;
        sr.color = Color.white;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private IEnumerator DoubleJumpAnim()
    {
        animator.SetBool("DoubleJump", true);
        yield return new WaitForSeconds(0.4f);
        animator.SetBool("DoubleJump", false);
    }

    public void FlashHit()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.damageSFX);
        StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        for (int i = 0; i < 3; i++)
        {
            sr.color = new Color(1f, 0.2f, 0.2f, 0.5f);
            yield return new WaitForSeconds(0.15f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.15f);
        }
    }
}