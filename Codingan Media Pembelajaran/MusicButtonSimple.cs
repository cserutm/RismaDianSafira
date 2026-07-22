using UnityEngine;

public class MusicButtonSimple : MonoBehaviour
{
    public GameObject garisMiring;
    public AudioSource musik;

    private bool musikHidup = true;

    public void KlikTombolMusik()
    {
        musikHidup = !musikHidup;

        if (musik != null)
        {
            musik.mute = !musikHidup;
        }

        if (garisMiring != null)
        {
            garisMiring.SetActive(!musikHidup);
        }
    }
}