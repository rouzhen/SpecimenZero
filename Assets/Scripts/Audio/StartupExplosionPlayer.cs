using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class StartupExplosionPlayer : MonoBehaviour
{
    public SoundSources soundSources;

    [Range(0f, 1f)]
    public float volume = 1f;

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D
    }

    void Start()
    {
        if (soundSources == null)
        {
            Debug.LogWarning("[StartupExplosionPlayer] soundSources not assigned.");
            return;
        }
        if (soundSources.Explosion == null)
        {
            Debug.LogWarning("[StartupExplosionPlayer] soundSources.Explosion is null.");
            return;
        }

        audioSource.PlayOneShot(soundSources.Explosion, volume);
    }
}
