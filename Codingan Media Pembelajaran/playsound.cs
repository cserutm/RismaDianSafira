using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public AudioSource suara; // drag dari SoundManager

    public void KlikSuara()
    {
        suara.Play();
    }
}