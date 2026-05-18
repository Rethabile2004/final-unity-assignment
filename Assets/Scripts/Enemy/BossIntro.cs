using UnityEngine;
using System.Collections;
using TMPro;

public class BossIntro : MonoBehaviour
{
    public GameObject bossNamePanel;  // panel with "KING RADISH" text
    public BossController boss;

    void Start()
    {
        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        // freeze player briefly
        Time.timeScale = 0.5f;
        bossNamePanel.SetActive(true);

        yield return new WaitForSecondsRealtime(2f);

        bossNamePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}