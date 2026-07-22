using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    void Awake()
    {
        // Pastikan hanya ada satu MusicManager dalam game
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);  // Membuat objek ini tetap ada saat pindah scene
        }
        else
        {
            Destroy(gameObject);  // Menghancurkan objek duplikat jika ada
        }
    }
}