using UnityEngine;
using UnityEngine.InputSystem;

// RE Siase Student Number: 222052986
// Game Mechanic: Ice surface that causes player to slide in the last direction they were moving, even if they stop providing input,

public class IceSurfaceController : MonoBehaviour
{
    [Header("Ice Settings")]
    public float slideForce = 20f;
    public float maxSlideSpeed = 12f;

    private float lastDirection = 1f; // remembers last move direction

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (rb == null) return;

        // --- Get input ---
        float input = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            input = -1f;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            input = 1f;

        // --- Track last direction ---
        if (Mathf.Abs(input) > 0.1f)
            lastDirection = input;

        // --- Sliding Logic ---
        if (Mathf.Abs(input) < 0.1f)
        {
            // use last direction instead of defaulting to right
            rb.AddForce(new Vector2(lastDirection * slideForce, 0f), ForceMode2D.Force);
        }

        // Clamp speed
        float clampedX = Mathf.Clamp(rb.linearVelocity.x, -maxSlideSpeed, maxSlideSpeed);
        rb.linearVelocity = new Vector2(clampedX, rb.linearVelocity.y);
    }
}