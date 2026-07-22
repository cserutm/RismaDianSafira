using UnityEngine;

public class MusicControl : MonoBehaviour
{
    public static MusicControl instance;

    private AudioSource backgroundMusic;
    private bool isMuted = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        backgroundMusic = GetComponent<AudioSource>();

        if (backgroundMusic == null)
        {
            Debug.LogError("AudioSource tidak ditemukan di SoundManager!");
        }
    }

    void Start()
    {
        if (backgroundMusic != null && !backgroundMusic.isPlaying)
        {
            backgroundMusic.Play();
        }
    }

    public void ToggleMusic()
    {
        if (backgroundMusic == null)
        {
            Debug.LogWarning("Background music belum ada!");
            return;
        }

        isMuted = !isMuted;
        backgroundMusic.mute = isMuted;

        Debug.Log("Tombol musik ditekan. Musik mute: " + isMuted);
    }
}