using UnityEngine;
using UnityEngine.SceneManagement;

public class klik : MonoBehaviour
{
    public void LoadScene(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }
}
