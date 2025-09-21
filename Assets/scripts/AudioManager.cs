using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource audioSource;
    public AudioClip shootClip;
    public AudioClip slimeDieClip;
    public AudioClip gameOverClip;
    public AudioClip waveChangeClip;
    public AudioClip levelUpClip;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayShoot()
    {
        PlayClip(shootClip);
    }

    public void PlaySlimeDie()
    {
        PlayClip(slimeDieClip);
    }

    public void PlayGameOver()
    {
        PlayClip(gameOverClip);
    }

    public void PlayWaveChange()
    {
        PlayClip(waveChangeClip);
    }

    public void PlayLevelUp()
    {
        PlayClip(levelUpClip);
    }

    private void PlayClip(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
