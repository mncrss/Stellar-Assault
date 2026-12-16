using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip shootClip;
    public AudioClip explosionClip;
    public AudioClip powerUpClip;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        if (Instance != this) return;
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    void PlayMusicForScene(string sceneName)
    {
        AudioClip target = (sceneName == "MainMenu") ? menuMusic : gameMusic;
        if (target == null) return;
        
        if (musicSource.clip != target)
        {
            musicSource.clip = target;
            musicSource.loop = true;
        }
        musicSource.time = 0f;
        musicSource.Play();
    }

    public void PlayShoot() 
    { 
        PlaySfx(shootClip); 
    }

    public void PlayExplosion() 
    { 
        PlaySfx(explosionClip); 
    }
    
    public void PlayPowerUp() 
    { 
        PlaySfx(powerUpClip); 
    }

    void PlaySfx(AudioClip clip)
    {
        PlaySfx(clip, 1f);
    }

    void PlaySfx(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}