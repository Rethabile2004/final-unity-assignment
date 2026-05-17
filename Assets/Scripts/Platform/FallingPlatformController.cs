using UnityEngine;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Falling platform that shakes when player lands, then falls after a delay,
// and optionally resets after some time
public class FallingPlatformController : MonoBehaviour
{
    public float fallDelay = 1f;      // how long before it falls after player lands
    public float resetTime = 3f;      // how long before it resets (optional)

    private Vector3 startPosition;
    private Rigidbody2D rb;
    private bool isFalling = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // only trigger when player lands on top
        if (!collision.gameObject.CompareTag("Player")) return;
        if (isFalling) return;

        StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        isFalling = true;

        // shake to warn the player it's about to fall
        StartCoroutine(Shake());

        yield return new WaitForSeconds(fallDelay);

        // switch to dynamic so gravity pulls it down
        rb.bodyType = RigidbodyType2D.Dynamic;
        
        yield return new WaitForSeconds(resetTime);

        // reset back to original position
        rb.bodyType = RigidbodyType2D.Static;
        rb.linearVelocity = Vector2.zero;
        transform.position = startPosition;
        isFalling = false;
    }

    IEnumerator Shake()
    {
        // visually shake the platform to warn the player
        float elapsed = 0f;
        float shakeDuration = fallDelay;
        float shakeAmount = 0.05f;

        while (elapsed < shakeDuration)
        {
            transform.position = startPosition + new Vector3(
                Random.Range(-shakeAmount, shakeAmount), 0, 0
            );
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = startPosition;
    }
}