using UnityEngine;

// RE Siase Student Number: 222052986
// Game Mechanic: Moving chainsaw that acts as an enemy
public class ChainsawMovement : MonoBehaviour
{
    public Transform pointA;          // left boundary
    public Transform pointB;          // right boundary
    public float moveSpeed = 3f;

    private Transform currentTarget;

    void Start()
    {
        currentTarget = pointB;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            currentTarget.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, currentTarget.position) < 0.05f)
            currentTarget = currentTarget == pointB ? pointA : pointB;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // damage player same way enemy does
        GameManager.Instance.LoseLife();

        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc != null) pc.FlashHit();

        // knock player away from saw
        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            Vector2 knockDir = (other.transform.position - transform.position).normalized;
            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(knockDir * 6f, ForceMode2D.Impulse);
        }
    }
}