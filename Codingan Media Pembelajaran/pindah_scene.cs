using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class pindah_scene : MonoBehaviour
{
    // Start is called before the first frame update
    public void pindah_ke(string scene_name)
    {
        SceneManager.LoadScene(scene_name);

    }
    public void ulang_ke(string scene_nam)
    {
        SceneManager.LoadScene(scene_nam);
        PlayerPrefs.SetInt("latihan", 0);


    }
}
