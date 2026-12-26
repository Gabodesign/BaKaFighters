using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Source")]
    [SerializeField] public AudioSource musicSource;
    [SerializeField] public AudioSource SFXSource;

    [Header("Audio Clip")]
    public AudioClip musicMainMenu;
    public AudioClip musicLevel;
    public AudioClip select;
    public AudioClip confirm;
    public AudioClip cancel;
    public AudioClip pause;
    public AudioClip unpause;
    public AudioClip gameOver;
    public AudioClip warning;
    public AudioClip waveComplete;
    public AudioClip bullet;
    public AudioClip hit;
    public AudioClip powerupWeapon;
    public AudioClip powerupShield;
    public AudioClip powerupHealing;
    public AudioClip attention;
    private AudioClip music;
    public AudioClip tickClip;
    public AudioClip goClip;
    public AudioClip explosionEnemy;
    public AudioClip explosionBoss;
    public AudioClip stageComplete;
    private void Awake()
    {
        if (instance == null) 
        {
            instance = this;
            if (musicSource != null) musicSource.loop = true;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Sorgente dedicata ai suoni in loop (warning / attention), creata da codice sullo stesso mixer degli effetti
    private AudioSource loopSource;

    /// <summary>Fa suonare la clip in loop finché non si chiama StopLoop.</summary>
    public void PlayLoop(AudioClip clip)
    {
        if (clip == null || SFXSource == null) return;

        if (loopSource == null)
        {
            loopSource = gameObject.AddComponent<AudioSource>();
            loopSource.playOnAwake = false;
            loopSource.loop = true;
        }

        loopSource.outputAudioMixerGroup = SFXSource.outputAudioMixerGroup;
        loopSource.volume = SFXSource.volume;
        loopSource.clip = clip;
        loopSource.Play();
    }

    public void StopLoop()
    {
        if (loopSource == null) return;
        loopSource.Stop();
        loopSource.clip = null;
    }

    private void Update()
    {
        if (loopSource == null || loopSource.clip == null) return;

        // Con il gioco fermo (pausa, game over) anche l'allarme si ferma
        if (Time.timeScale == 0f) loopSource.Pause();
        else loopSource.UnPause();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopLoop(); // cambiando o ricaricando scena non deve restare l'allarme acceso
        AudioClip musicDaRiprodurre = null;

        if (scene.name == "MainMenu")
        {
            musicDaRiprodurre = musicMainMenu;
        }
        else if (scene.name == "TestLevel")
        {
            musicDaRiprodurre = musicLevel;
        }

        // Se nel livello c'è il countdown iniziale la musica resta ferma: la fa partire lui dopo il GO (PlayLevelMusic)
        if (scene.name == "TestLevel" && LevelCountdown.Instance != null && musicSource != null)
        {
            musicSource.Stop();
            musicSource.clip = musicLevel;
            return;
        }

        if (musicDaRiprodurre != null && musicSource.clip != musicDaRiprodurre)
        {
            musicSource.Stop();
            musicSource.clip = musicDaRiprodurre;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || SFXSource == null) return;
        SFXSource.PlayOneShot(clip);
    }

    /// <summary>Fa partire la musica del livello dall'inizio (la chiama il countdown dopo il GO).</summary>
    public void PlayLevelMusic()
    {
        if (musicSource == null || musicLevel == null) return;
        musicSource.clip = musicLevel;
        musicSource.Play();
    }

    public void RestartMusic()
    {
        if (musicSource.clip != null)
        {
            musicSource.Stop();
            musicSource.Play();
        }
    }
}
