using UnityEngine;

// Memutar backsound dan efek suara (mati, checkpoint, clear).
// Pasang di GameObject kosong bernama "GameAudio" di scene Course.
[RequireComponent(typeof(AudioSource))]
public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance;

    [Header("Backsound (diputar berulang selama bermain)")]
    public AudioClip bgmClip;

    [Range(0f, 1f)]
    public float bgmVolume = 0.3f;

    [Header("Efek suara (boleh dikosongkan)")]
    public AudioClip deathClip;
    public AudioClip checkpointClip;
    public AudioClip clearClip;

    [Range(0f, 1f)]
    public float volume = 0.8f;

    AudioSource sfxSource;
    AudioSource bgmSource;

    void Awake()
    {
        Instance = this;

        // Audio Source bawaan dipakai untuk efek suara
        sfxSource = GetComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        // Audio Source kedua khusus backsound
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;
        bgmSource.playOnAwake = false;
    }

    void Start()
    {
        if (bgmClip != null) bgmSource.Play();
    }

    public void PlayDeath() { PlaySfx(deathClip); }
    public void PlayCheckpoint() { PlaySfx(checkpointClip); }

    public void PlayClear()
    {
        // Hentikan backsound supaya suara clear terdengar jelas
        bgmSource.Stop();
        PlaySfx(clearClip);
    }

    void PlaySfx(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, volume);
    }
}