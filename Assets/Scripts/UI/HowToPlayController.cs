using UnityEngine;
using UnityEngine.InputSystem;

// RE Siase Student Number: 222052986
// Game Mechanic: HowToPlay
public class HowToPlayController : MonoBehaviour
{
    public GameObject howToPlayPanel;   // assign HowToPlayPanel
    public MonoBehaviour playerController; // assign PlayerController on Player

    void Start()
    {
        // only show on Level 1 (build index 1)
        int currentLevel = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        //if (currentLevel != 1)
        //{
        //    howToPlayPanel.SetActive(false);
        //    playerController.enabled = true;
        //    return;
        //}
        if (currentLevel != 0)
        {
            howToPlayPanel.SetActive(false);
            playerController.enabled = true;
            // destroy this manager entirely in levels 2 and 3
            Destroy(gameObject);
            return;
        }

        Time.timeScale = 0f;
        howToPlayPanel.SetActive(true);
        playerController.enabled = false;
    }

    public void StartGame()
    {
        howToPlayPanel.SetActive(false);
        Time.timeScale = 1f;

        // re-enable player input
        playerController.enabled = true;
    }
}