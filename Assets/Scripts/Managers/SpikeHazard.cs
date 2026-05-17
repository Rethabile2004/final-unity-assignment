using UnityEngine;

public class SpikeHazard : MonoBehaviour
{
    // attach this script to the spike itself (not the trigger)
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        GameManager.Instance.LoseLife();

        PlayerController pc = collision.gameObject.GetComponent<PlayerController>();
        if (pc != null) pc.FlashHit();

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            Vector2 knockDir = (collision.transform.position - transform.position).normalized;
            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(knockDir * 6f, ForceMode2D.Impulse);
        }
    }
}