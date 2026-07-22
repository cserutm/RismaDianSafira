using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashLoader : MonoBehaviour
{
    public Image fillBar;
    public float loadingTime = 10f; // lebih lama (cinematic)

    void Start()
    {
        StartCoroutine(LoadGame());
    }

    IEnumerator LoadGame()
    {
        float timer = 0f;

        while (timer < loadingTime)
        {
            timer += Time.deltaTime;

            float progress = timer / loadingTime;

            // Smooth (ease in-out)
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            fillBar.fillAmount = smoothProgress;

            yield return null;
        }

        SceneManager.LoadScene("awal 1");
    }
}