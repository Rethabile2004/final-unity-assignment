using System.Collections;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    public Rigidbody2D spikeRb;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // prevent multiple triggers
        if (triggered) return;

        // only trigger player
        if (collision.CompareTag("Player"))
        {
            triggered = true;

            StartCoroutine(DropSpike());
        }
    }

    IEnumerator DropSpike()
    {
        // wait before dropping
        yield return new WaitForSeconds(2f);

        // make spike fall
        spikeRb.bodyType = RigidbodyType2D.Dynamic;
    }
}