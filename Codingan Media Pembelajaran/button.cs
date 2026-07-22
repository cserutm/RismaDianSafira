using UnityEngine;
using UnityEngine.SceneManagement;

public class button : MonoBehaviour
{
    public void LoadScene(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }
}
