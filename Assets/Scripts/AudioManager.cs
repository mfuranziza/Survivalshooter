using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Player Sounds")]
    public AudioClip playerShootClip;
    public AudioClip playerDeathClip;

    [Header("Enemy Sounds")]
    public AudioClip enemySpawnClip;
    public AudioClip enemyShootClip;
    public AudioClip enemyDamageClip;
    public AudioClip enemyDeathClip;

    private AudioSource sfxSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        if (sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }
}