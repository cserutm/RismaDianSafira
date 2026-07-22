using UnityEngine;

public class SwipeGantiHalaman : MonoBehaviour
{
    public GameObject halaman1;
    public GameObject halaman2;

    Vector2 posisiAwal;
    Vector2 posisiAkhir;

    void Start()
    {
        halaman1.SetActive(true);
        halaman2.SetActive(false);
    }

    void Update()
    {
        // Tes pakai keyboard
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            BukaHalaman2();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            BukaHalaman1();
        }

        // Tes pakai mouse di Unity
        if (Input.GetMouseButtonDown(0))
        {
            posisiAwal = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            posisiAkhir = Input.mousePosition;
            CekGeser();
        }

        // Untuk HP
        if (Input.touchCount > 0)
        {
            Touch sentuh = Input.GetTouch(0);

            if (sentuh.phase == TouchPhase.Began)
            {
                posisiAwal = sentuh.position;
            }

            if (sentuh.phase == TouchPhase.Ended)
            {
                posisiAkhir = sentuh.position;
                CekGeser();
            }
        }
    }

    void CekGeser()
    {
        float geserY = posisiAkhir.y - posisiAwal.y;

        if (geserY > 50)
        {
            BukaHalaman2();
        }

        if (geserY < -50)
        {
            BukaHalaman1();
        }
    }

    void BukaHalaman1()
    {
        halaman1.SetActive(true);
        halaman2.SetActive(false);
    }

    void BukaHalaman2()
    {
        halaman1.SetActive(false);
        halaman2.SetActive(true);
    }
}