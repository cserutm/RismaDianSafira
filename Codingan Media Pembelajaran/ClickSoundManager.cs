using UnityEngine;

public class ClickSoundManager : MonoBehaviour
{
    public static ClickSoundManager instance;

    public AudioSource sfxSource;
    public AudioClip clickClip;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }
    }

    public void PlayClick()
    {
        if (sfxSource != null && clickClip != null)
        {
            sfxSource.PlayOneShot(clickClip);
        }
        else
        {
            Debug.LogWarning("SFX Source atau Click Clip belum diisi!");
        }
    }
}