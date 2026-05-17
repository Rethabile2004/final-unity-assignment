using UnityEngine;

// RE Siase Student Number: 222052986
// Game Mechanic: Checkpoint system that updates player's respawn point as they hit checkpoints,
// allowing them to restart from the last checkpoint instead of the beginning of the level
public class CheckpointManagerController : MonoBehaviour
{
    public static CheckpointManagerController Instance;
    public Vector3 respawnPoint;      // updates as player hits checkpoints

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // default respawn is player start position
        respawnPoint = FindObjectOfType<PlayerController>().transform.position;
    }
}