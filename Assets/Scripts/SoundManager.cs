using UnityEngine;

// plays the background music and all the sound effects
// any script can call SoundManager.Instance.Play(SoundManager.Sound.Jump)
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public enum Sound { Jump, Hurt, Checkpoint }

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip checkpointClip;

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.4f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.8f;

    void Awake()
    {
        // only one sound manager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.Play();

        sfxSource.volume = sfxVolume;
    }

    public void Play(Sound sound)
    {
        AudioClip clip = null;
        switch (sound)
        {
            case Sound.Jump: clip = jumpClip; break;
            case Sound.Hurt: clip = hurtClip; break;
            case Sound.Checkpoint: clip = checkpointClip; break;
        }

        // PlayOneShot so sounds can overlap
        if (clip != null) sfxSource.PlayOneShot(clip);
    }
}
