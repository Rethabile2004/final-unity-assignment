using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    private const int FirstLevelIndex = 0;
    private const int LastLevelIndex = 2;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;  // unpause before loading
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex > LastLevelIndex || nextIndex >= SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(FirstLevelIndex);
        else
            SceneManager.LoadScene(nextIndex);
    }
    void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // update music for new level
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusicForCurrentLevel();

        // adjust global light per level
        var globalLight = FindObjectOfType<UnityEngine.Rendering.Universal.Light2D>();
        if (globalLight == null) return;
        if (scene.buildIndex == 0) globalLight.intensity = 0.6f;
        if (scene.buildIndex == 1) globalLight.intensity = 0.2f;
        if (scene.buildIndex == 2) globalLight.intensity = 0.1f;
    }
    public void LoadLevel(int index)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(index);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(FirstLevelIndex);
    }
}
