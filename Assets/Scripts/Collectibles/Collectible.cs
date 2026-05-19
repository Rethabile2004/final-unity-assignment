using UnityEngine;
using System.Collections;

public class Collectible : MonoBehaviour
{
    private Animator animator;
    private bool collected = false;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        collected = true;

        // play collect sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.collectSFX);

        GameManager.Instance.AddApple();

        if (animator != null)
            animator.SetTrigger("Collected");

        ParticleSystem ps = GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.transform.parent = null;
            ps.Play();
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        StartCoroutine(DestroyAfterAnimation());
    }

    IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }
}