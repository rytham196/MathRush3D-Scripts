using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;   // Channel 1: Plays click/tile/penalty SFX
    [SerializeField] private AudioSource musicSource; // Channel 2: Plays looping background music

    [Header("Audio Clips - Scene 1 & Shared")]
    public AudioClip clickSound;        // Step walking / General UI click
    public AudioClip rewardSound;       // Reward tile chime
    public AudioClip penaltySound;      // Penalty tile sound

    [Header("Audio Clips - Keypad & UI Buttons")]
    public AudioClip keypadClickSound;  // Sound for Keypad & Scene 1 +, -, Confirm buttons
    public AudioClip victorySound;     // Dedicated victory fanfare sound

    [Header("Background Music")]
    public AudioClip backgroundMusic;   // Global Background Music clip
    [Range(0f, 1f)] public float menuMusicVolume = 0.5f;   // Volume in Main Menu (50%)
    [Range(0f, 1f)] public float gameMusicVolume = 0.15f;  // Lowered volume in Game Scenes (15%)

    private void Awake()
    {
        // Enforce Singleton pattern across scene transitions
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;

            // Start playing background music immediately when game turns on
            PlayBackgroundMusic();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // Automatically lowers background music volume during gameplay
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (musicSource == null) return;

        if (scene.name == "MainMenuScene")
        {
            musicSource.volume = menuMusicVolume;
        }
        else
        {
            musicSource.volume = gameMusicVolume;
        }
    }

    public void PlayBackgroundMusic()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            // Enforce loop setting directly in script
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;

            if (!musicSource.isPlaying)
            {
                musicSource.volume = (SceneManager.GetActiveScene().name == "MainMenuScene") ? menuMusicVolume : gameMusicVolume;
                musicSource.Play(); // Use Play() instead of PlayOneShot() for looping streams
            }
        }
    }

    // --- SOUND EFFECT METHODS ---

    public void PlayClickSound()
    {
        PlaySFX(clickSound);
    }

    public void PlayKeypadClickSound()
    {
        AudioClip clipToPlay = (keypadClickSound != null) ? keypadClickSound : clickSound;
        PlaySFX(clipToPlay);
    }

    public void PlayRewardSound()
    {
        PlaySFX(rewardSound);
    }

    public void PlayPenaltySound()
    {
        PlaySFX(penaltySound);
    }

    public void PlayVictorySound()
    {
        AudioClip clipToPlay = (victorySound != null) ? victorySound : rewardSound;
        PlaySFX(clipToPlay);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}