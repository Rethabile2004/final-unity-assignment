using UnityEngine;
using System.Collections;

public class BoxPlatformController : MonoBehaviour
{
    public float breakDelay = 3f;
    private Collider2D col;
    private bool breaking = false;
    private Vector3 startPos;

    void Start()
    {
        col = GetComponent<Collider2D>();
        startPos = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (breaking) return;
        if (!collision.gameObject.CompareTag("Player")) return;
        if (collision.contacts[0].normal.y < 0.5f) return;

        breaking = true;
        StartCoroutine(BreakSequence());
    }

    IEnumerator BreakSequence()
    {
        // shake the box to warn player
        float elapsed = 0f;
        while (elapsed < breakDelay)
        {
            transform.position = startPos + new Vector3(
                Random.Range(-0.05f, 0.05f), 0, 0
            );
            elapsed += Time.deltaTime;
            yield return null;
        }

        // disable collider so player falls through
        col.enabled = false;

        // fade out then destroy
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.color = new Color(1, 1, 1, 0);

        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }
}