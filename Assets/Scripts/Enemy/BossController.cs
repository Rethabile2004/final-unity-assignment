using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class BossController : MonoBehaviour
{
    [Header("Boss Stats")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public Transform pointA;
    public Transform pointB;

    [Header("References")]
    public GameObject bossHealthUI;   // assign BossHealthPanel
    public UnityEngine.UI.Image[] healthSegments; // 3 heart images

    private Transform currentTarget;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;
    private bool isDead = false;
    private bool isStunned = false;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        currentTarget = pointB;

        if (bossHealthUI != null)
            bossHealthUI.SetActive(true);

        UpdateHealthUI();
    }

    void Update()
    {
        if (isDead || isStunned) return;

        // patrol between points
        transform.position = Vector2.MoveTowards(
            transform.position,
            currentTarget.position,
            moveSpeed * Time.deltaTime
        );

        // flip sprite
        if (currentTarget == pointB)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);

        // switch target
        if (Vector2.Distance(transform.position, currentTarget.position) < 0.1f)
            currentTarget = currentTarget == pointB ? pointA : pointB;
    }

    // called when player jumps on boss head
    public void TakeHit()
    {
        if (isDead || isStunned) return;

        currentHealth--;
        UpdateHealthUI();
        StartCoroutine(HitStun());

        // phase changes — gets faster each hit
        if (currentHealth == 2) moveSpeed = 3.5f;
        if (currentHealth == 1) moveSpeed = 5f;

        if (currentHealth <= 0)
            StartCoroutine(Die());
    }

    IEnumerator HitStun()
    {
        isStunned = true;

        // flash white to show damage
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        sr.color = Color.white;

        isStunned = false;
    }

    IEnumerator Die()
    {
        isDead = true;
        sr.color = Color.red;

        // spin and shrink death effect
        float elapsed = 0f;
        while (elapsed < 1f)
        {
            transform.Rotate(0, 0, 360 * Time.deltaTime);
            transform.localScale -= new Vector3(0.05f, 0.05f, 0) * Time.deltaTime * 10f;
            elapsed += Time.deltaTime;
            yield return null;
        }

        // hide boss health UI
        if (bossHealthUI != null)
            bossHealthUI.SetActive(false);

        Destroy(gameObject);

        // trigger win
        GameManager.Instance.TriggerWin();
    }

    void UpdateHealthUI()
    {
        // grey out health segments as boss takes damage
        for (int i = 0; i < healthSegments.Length; i++)
        {
            if (healthSegments[i] != null)
                healthSegments[i].color = i < currentHealth ? Color.red : Color.grey;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (isDead) return;

        // check if player is landing on top of boss
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                // player jumped on boss head
                TakeHit();

                // bounce player up
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 10f);
                return;
            }
        }

        // player touched side — lose a life
        GameManager.Instance.LoseLife();
        PlayerController pc = collision.gameObject.GetComponent<PlayerController>();
        if (pc != null) pc.FlashHit();

        // knock player away
        Rigidbody2D rb2 = collision.gameObject.GetComponent<Rigidbody2D>();
        if (rb2 != null)
        {
            Vector2 knockDir = (collision.transform.position - transform.position).normalized;
            rb2.linearVelocity = Vector2.zero;
            rb2.AddForce(knockDir * 8f, ForceMode2D.Impulse);
        }
    }
}