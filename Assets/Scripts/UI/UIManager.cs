using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

// RE Siase Student Number: 222052986
// Game Mechanic: Manages all UI (apples, lives, win & game over screens)
public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text applesText;
    public TMP_Text livesText;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    [Header("Surface Label")]
    public TMP_Text surfaceLabel;

    public GameObject winPanel;        // assign in Inspector

    private void Start()
    {
        // subscribe to GameManager events
        GameManager.Instance.OnAppleChanged += UpdateApples;
        GameManager.Instance.OnLivesChanged += UpdateLives;
        GameManager.Instance.OnWin += ShowWin;
    }

    private void OnDisable()
    {
        // unsubscribe to prevent memory leaks
        GameManager.Instance.OnAppleChanged -= UpdateApples;
        GameManager.Instance.OnLivesChanged -= UpdateLives;
        GameManager.Instance.OnWin -= ShowWin;
    }

    private void OnDestroy()
    {
        // extra safety unsubscribe
        GameManager.Instance.OnAppleChanged -= UpdateApples;
        GameManager.Instance.OnLivesChanged -= UpdateLives;
        GameManager.Instance.OnWin -= ShowWin;
    }

    private void UpdateApples(int amount)
    {
        applesText.text = "Apples: " + amount;           // update apple display
        StartCoroutine(PunchScale(applesText.transform)); // punch animation
    }

    void UpdateLives(int amount)
    {
        livesText.text = "Lives: " + amount;

        if (amount <= 0)
        {
            // only show game over if win hasn't triggered
            if (!winPanel.activeSelf)
            {
                gameOverPanel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }

    void ShowWin()
    {
        gameOverPanel.SetActive(false);
        winPanel.SetActive(true);
        //Time.timeScale = 0f;

        // update win panel text based on current level
        TMP_Text winText = winPanel.GetComponentInChildren<TMP_Text>();
        int currentLevel = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

        if (currentLevel == 3)  // last level
            winText.text = "You Win!";
        else
            winText.text = "Level Complete!";
    }

    private IEnumerator PunchScale(Transform target)
    {
        target.localScale = Vector3.one * 1.3f;        // scale up
        yield return new WaitForSeconds(0.1f);
        target.localScale = Vector3.one;               // scale back
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;                           // unpause
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // reload scene
    }
    public void NextLevel()
    {
        Time.timeScale = 1f;  // unpause before loading
        winPanel.SetActive(false);
        LevelManager.Instance.LoadNextLevel();
    }
    public void ShowSurfaceLabel(string text)
    {
        surfaceLabel.gameObject.SetActive(true);
        surfaceLabel.text = text;
        StartCoroutine(HideLabelAfterDelay());
    }

    IEnumerator HideLabelAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        surfaceLabel.gameObject.SetActive(false);
    }
}