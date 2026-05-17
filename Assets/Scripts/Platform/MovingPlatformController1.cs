using UnityEngine;

// RE Siase Student Number: 222052986
// Game Mechanic: Moving platform that travels between two points,
// carrying the player with it when they stand on it. It can move horizontally or vertically based on settings.
public class MovingPlatformController : MonoBehaviour
{
    public Transform pointA;          // assign left/bottom point
    public Transform pointB;          // assign right/top point
    public float moveSpeed = 2f;
    public bool moveHorizontally = true;  // false = moves vertically

    private Transform currentTarget;

    void Start()
    {
        currentTarget = pointB;
    }

    void Update()
    {
        // move toward current target
        transform.position = Vector2.MoveTowards(
            transform.position,
            currentTarget.position,
            moveSpeed * Time.deltaTime
        );

        // switch target when reached
        if (Vector2.Distance(transform.position, currentTarget.position) < 0.05f)
            currentTarget = currentTarget == pointB ? pointA : pointB;
    }

    // carry the player with the platform smoothly
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(transform);  // player becomes child — moves with platform
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(null);  // detach when player jumps off
    }
}