using UnityEngine;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Apple/Banana collectible that adds to score and plays collection animation
public class Collectible : MonoBehaviour
{
    private Animator animator;
    private bool collected = false; // prevents double-collection

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        // More reliable than strict tag-only check
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        collected = true;

        // Update score
        GameManager.Instance.AddApple();

        // Play animation if available
        if (animator != null)
        {
            animator.SetTrigger("Collected");
        }

        // Play particle effect if available
        ParticleSystem ps = GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.transform.parent = null;
            ps.Play();
        }

        // Disable collider immediately to prevent re-triggering
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        // Hide sprite instantly (optional but cleaner)
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = false;
        }

        StartCoroutine(DestroyAfterAnimation());
    }

    IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }
}