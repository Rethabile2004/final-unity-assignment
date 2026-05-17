using UnityEngine;

// RE Siase Student Number: 222052986
// Game Mechanic: Checkpoint system that updates player's respawn point as they hit checkpoints,
public class CheckpointController : MonoBehaviour
{
    private bool activated = false;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;
        if (!other.CompareTag("Player")) return;

        activated = true;

        // update respawn point to this checkpoint position
        CheckpointManagerController.Instance.respawnPoint = transform.position;

        // play activated animation if available
        if (animator != null)
            animator.SetTrigger("Activated");

        Debug.Log("Checkpoint saved at: " + transform.position);
    }
}