using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [Header("Audio Source")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    [Header("Audio Clips")]
    public AudioClip background;
    public AudioClip wallTouch;
    public AudioClip win;
    public AudioClip lose;
    public AudioClip coin;
    public AudioClip portalIn;
    public AudioClip portalOut;

    private bool isMuted = false;

    
    public void Start()
    {
        PlayMusic(background);
    }
    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
        musicSource.volume = 0.3f;
    }
    
    public void ToggleMute()
    {
        isMuted = !isMuted;
        musicSource.mute = isMuted;
        sfxSource.mute = isMuted;
    }
    public bool IsMuted()
    {
        return isMuted;
    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.Stop();
        sfxSource.clip = clip;
        sfxSource.loop = false;
        sfxSource.Play();
    }

    public void StopAllSounds()
    {
        sfxSource.Stop();
        musicSource.Stop();

        sfxSource.clip = null;
        musicSource.clip = null;

        sfxSource.loop = false;
    }
}