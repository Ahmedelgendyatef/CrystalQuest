using UnityEngine;

/// <summary>
/// Centralized audio: one looping music source + one-shot SFX playback.
/// Persists across scenes (DontDestroyOnLoad) so music/SFX never restart
/// mid-transition. All clips are assigned in the Inspector by the builder.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sources (auto-created if empty)")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("SFX Clips")]
    public AudioClip coinSfx;
    public AudioClip gemSfx;
    public AudioClip jumpSfx;
    public AudioClip springSfx;
    public AudioClip stompSfx;
    public AudioClip hurtSfx;
    public AudioClip healSfx;
    public AudioClip uiClickSfx;
    public AudioClip shootSfx;
    public AudioClip winSfx;
    public AudioClip loseSfx;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    public void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }

    public void PlayUiClick()
    {
        PlaySfx(uiClickSfx);
    }
}
