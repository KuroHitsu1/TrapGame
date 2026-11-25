using UnityEngine;

// Memutar suara game (mati, checkpoint, clear).
// Pasang di GameObject kosong bernama "GameAudio" di scene Course.
[RequireComponent(typeof(AudioSource))]
public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance;

    [Header("Seret file audio ke sini (boleh dikosongkan)")]
    public AudioClip deathClip;
    public AudioClip checkpointClip;
    public AudioClip clearClip;

    [Range(0f, 1f)]
    public float volume = 0.8f;

    AudioSource source;

    void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
    }

    public void PlayDeath() { Play(deathClip); }
    public void PlayCheckpoint() { Play(checkpointClip); }
    public void PlayClear() { Play(clearClip); }

    void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip, volume);
    }
}
