using UnityEngine;
using UnityEngine.UI;

public class MusicButton : MonoBehaviour
{
    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(() =>
        {
            if (MusicControl.instance != null)
            {
                MusicControl.instance.ToggleMusic();
            }
            else
            {
                Debug.LogWarning("MusicControl instance tidak ditemukan!");
            }
        });
    }
}