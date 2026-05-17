using UnityEngine;

public class WinZoneController : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (other.GetComponent<PlayerController>() == null) return;

        // just trigger win — player clicks Next Level button themselves
        GameManager.Instance.TriggerWin();
    }
}