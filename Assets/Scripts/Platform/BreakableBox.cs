using System.Collections;
using UnityEngine;

public class BoxDisappear : MonoBehaviour
{
    private Animator animator;

    private bool activated = false;

    [SerializeField] private float disappearTime = 3f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // stop retriggering
        if (activated)
            return;

        // only react to player
        if (collision.gameObject.CompareTag("Player"))
        {
            // check if player landed ON TOP
            foreach (ContactPoint2D hit in collision.contacts)
            {
                if (hit.normal.y < -0.5f)
                {
                    activated = true;

                    // play shaking animation
                    animator.SetBool("IsShaking", true);

                    StartCoroutine(BreakBox());

                    break;
                }
            }
        }
    }

    private IEnumerator BreakBox()
    {
        // wait before breaking
        yield return new WaitForSeconds(disappearTime);

        // play break animation
        animator.SetTrigger("Break");

        // wait for break animation
        yield return new WaitForSeconds(1f);

        // remove box
        Destroy(gameObject);
    }
}