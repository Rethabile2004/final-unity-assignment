using UnityEngine;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Flame used to damage player on contact, with knockback and cooldown to prevent rapid hits
public class FireHazardController : MonoBehaviour
{
    private bool onCooldown = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (onCooldown) return;
        if (!other.CompareTag("Player")) return;
        if (other.GetComponent<PlayerController>() == null) return; // confirm it's the player

        GameManager.Instance.LoseLife();

        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc != null) pc.FlashHit();

        // knock player upward away from fire
        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            Vector2 knockDir = (other.transform.position - transform.position).normalized;
            knockDir.y = 1f;  // always launch upward
            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(knockDir * 7f, ForceMode2D.Impulse);
        }

        StartCoroutine(Cooldown());
    }

    IEnumerator Cooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(1f);
        onCooldown = false;
    }
}