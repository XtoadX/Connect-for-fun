
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip dropSound;
    [SerializeField] private AudioClip landSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip restartSound;

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 1f;

    public float MusicVolume => musicVolume;
    public float SoundVolume => soundVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);


    }

    private void Start()
    {
        SetupMusic();
    }

    private void SetupMusic()
    {
        if (musicSource == null)
        {
            UnityEngine.Debug.LogError(
                "Music AudioSource is missing!"
            );
            return;
        }

        if (backgroundMusic == null)
        {
            UnityEngine.Debug.LogWarning(
                "Background music has not been assigned!"
            );
            return;
        }

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.Play();

        UnityEngine.Debug.Log(
            "Background music started!"
        );
    }

    private void PlaySound(AudioClip clip)
    {
        if (sfxSource == null || clip == null)
            return;

        sfxSource.PlayOneShot(clip, soundVolume);
    }

    public void PlayDropSound()
    {
        PlaySound(dropSound);
    }

    public void PlayLandSound()
    {
        PlaySound(landSound);
    }

    public void PlayWinSound()
    {
        PlaySound(winSound);
    }

    public void PlayRestartSound()
    {
        PlaySound(restartSound);
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        if (musicSource != null)
            musicSource.volume = musicVolume;
    }

    public void SetSoundVolume(float volume)
    {
        soundVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SoundVolume", soundVolume);
    }

    public void ToggleMusic()
    {
        if (musicSource != null)
            musicSource.mute = !musicSource.mute;
    }

    public void ToggleSound()
    {
        if (sfxSource != null)
            sfxSource.mute = !sfxSource.mute;
    }
}
