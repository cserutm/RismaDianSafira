using UnityEngine;

public class SoundToggle : MonoBehaviour
{
    public AudioSource audioSource;

    public void ToggleSound()
    {
        Debug.Log("KLIK MASUK");

        if (audioSource.isPlaying)
        {
            audioSource.Pause();
        }
        else
        {
            audioSource.UnPause();
        }
    }
}