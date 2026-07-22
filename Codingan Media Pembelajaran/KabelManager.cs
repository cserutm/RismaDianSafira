using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class KabelManager : MonoBehaviour
{
    public static KabelManager Instance;

    [System.Serializable]
    public class JawabanBenar
    {
        public Transform perangkat1;
        public Transform perangkat2;
        public kabel.CableType cableType;
    }

    [Header("Jawaban Koneksi Benar")]
    public List<JawabanBenar> koneksiBenar =
        new List<JawabanBenar>();

    [Header("Popup")]
    public GameObject popupBenar;
    public GameObject popupSalah;

    private kabel kabelAktif;

    // Status apakah kabel sudah mulai
    private bool sudahMulai = false;

    private List<JawabanBenar> koneksiTersambung =
        new List<JawabanBenar>();

    void Awake()
    {
        Instance = this;
    }

    public void SetKabelAktif(kabel k)
    {
        kabelAktif = k;

        sudahMulai = false;

        Debug.Log("Kabel dipilih");
    }

    public void KlikDevice(Transform device)
    {
        if (kabelAktif == null)
            return;

        // Klik pertama
        if (!sudahMulai)
        {
            kabelAktif.connectedDevices.Clear();

            kabelAktif.TambahDevice(device);

            kabelAktif.MulaiDrag();

            sudahMulai = true;

            return;
        }

        // Klik kedua
        kabelAktif.TambahDevice(device);

        if (kabelAktif.connectedDevices.Count == 2)
        {
            kabelAktif.Sambungkan();

            Transform a =
                kabelAktif.connectedDevices[0];

            Transform b =
                kabelAktif.connectedDevices[1];

            var tipe =
                kabelAktif.cableType;

            var koneksi =
                koneksiBenar.FirstOrDefault(k =>

                    k.cableType == tipe &&

                    (
                        (k.perangkat1 == a &&
                         k.perangkat2 == b)

                        ||

                        (k.perangkat1 == b &&
                         k.perangkat2 == a)
                    )
                );

            // Koneksi benar
            if (koneksi != null &&
                !koneksiTersambung.Contains(koneksi))
            {
                koneksiTersambung.Add(koneksi);

                if (koneksiTersambung.Count ==
                    koneksiBenar.Count)
                {
                    if (popupBenar != null)
                    {
                        popupBenar.SetActive(true);
                    }
                }
            }
            else
            {
                if (popupSalah != null)
                {
                    popupSalah.SetActive(true);
                }
            }

            // Reset
            kabelAktif = null;

            sudahMulai = false;
        }
    }
}