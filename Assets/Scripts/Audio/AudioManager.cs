using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Music")]
    public AudioClip level1Music;
    public AudioClip level2Music;
    public AudioClip level3Music;

    [Header("SFX")]
    public AudioClip jumpSFX;
    public AudioClip collectSFX;
    public AudioClip damageSFX;
    public AudioClip deathSFX;
    public AudioClip winSFX;
    public AudioClip bosshitSFX;

    private AudioSource musicSource;   // plays looping music
    private AudioSource sfxSource;     // plays one-shot effects

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        // create two audio sources on this object
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = 0.5f;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.volume = 1f;
    }

    void Start()
    {
        PlayMusicForCurrentLevel();
    }

    public void PlayMusicForCurrentLevel()
    {
        int level = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

        AudioClip clip = level switch
        {
            1 => level1Music,
            2 => level2Music,
            3 => level3Music,
            _ => level1Music
        };

        if (clip == null) return;
        if (musicSource.clip == clip) return; // don't restart same track

        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);  // plays without interrupting other sounds
    }

    public void StopMusic() => musicSource.Stop();
    public void SetMusicVolume(float v) => musicSource.volume = v;
    public void SetSFXVolume(float v) => sfxSource.volume = v;
}