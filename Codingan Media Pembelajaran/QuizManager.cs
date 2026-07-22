using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class Soal
{
    public string pertanyaan;
    public string[] pilihan = new string[4];
    public int jawabanBenar;
}

public class QuizManager : MonoBehaviour
{
    public TextMeshProUGUI txtPertanyaan;

    public TextMeshProUGUI txtA;
    public TextMeshProUGUI txtB;
    public TextMeshProUGUI txtC;
    public TextMeshProUGUI txtD;

    public TextMeshProUGUI txtScore;

    public GameObject iconBenar;
    public GameObject iconSalah;

    public GameObject panelQuiz;   // ✅ TAMBAHAN
    public GameObject panelHasil;

    public TextMeshProUGUI txtNilaiAkhir;

    private TextMeshProUGUI[] txtPilihan;
    private List<Soal> daftarSoal = new List<Soal>();

    private int indexSoal = 0;
    private int score = 0;
    private bool sudahSelesai = false;
    private bool sedangMenjawab = false;

    void Start()
    {
        txtPilihan = new TextMeshProUGUI[] { txtA, txtB, txtC, txtD };

        BuatSoal();
        AcakSoal();

        iconBenar.SetActive(false);
        iconSalah.SetActive(false);

        panelQuiz.SetActive(true);   // ✅ tampil quiz
        panelHasil.SetActive(false); // ❌ sembunyikan hasil

        txtScore.text = "Score : 0";

        TampilSoal();
    }

    void BuatSoal()
{
    daftarSoal.Clear();

    daftarSoal.Add(new Soal(){ pertanyaan="Perangkat jaringan yang berfungsi menghubungkan beberapa jaringan komputer dan menentukan jalur data adalah?", pilihan=new string[]{"Hub","Switch","Router","Modem"}, jawabanBenar=2});
    daftarSoal.Add(new Soal(){ pertanyaan="Perangkat yang menghubungkan beberapa komputer dalam jaringan yang sama dengan mendistribusikan sinyal ke semua port adalah?", pilihan=new string[]{"Router","Access Point","Network Interface Card","Hub"}, jawabanBenar=3});
    daftarSoal.Add(new Soal(){ pertanyaan="Perangkat yang memungkinkan perangkat nirkabel terhubung ke jaringan kabel adalah?", pilihan=new string[]{"Switch","Access Point","Modem","Hub"}, jawabanBenar=1});
    daftarSoal.Add(new Soal(){ pertanyaan="Perangkat yang menghubungkan beberapa komputer agar saling berkomunikasi dengan lebih cepat sesuai tujuan data adalah?", pilihan=new string[]{"Router","Hub","Switch","Modem"}, jawabanBenar=2});
    daftarSoal.Add(new Soal(){ pertanyaan="Perangkat yang mengubah sinyal digital menjadi analog dan sebaliknya agar komputer dapat terhubung ke internet adalah?", pilihan=new string[]{"Router","Switch","Access Point","Modem"}, jawabanBenar=3});
    daftarSoal.Add(new Soal(){ pertanyaan="Perangkat keras jaringan yang memungkinkan komputer terhubung langsung ke jaringan melalui kabel adalah?", pilihan=new string[]{"Hub","Network Interface Card","Modem","Switch"}, jawabanBenar=1});
    daftarSoal.Add(new Soal(){ pertanyaan="Fungsi utama Router dalam jaringan adalah?", pilihan=new string[]{"Mendistribusikan data ke semua port","Menghubungkan perangkat nirkabel ke jaringan","Menentukan jalur pengiriman data antar jaringan","Mengubah sinyal digital ke analog"}, jawabanBenar=2});
    daftarSoal.Add(new Soal(){ pertanyaan="Hub berbeda dengan Switch karena Hub…?", pilihan=new string[]{"Menentukan jalur data","Mendistribusikan sinyal ke semua port tanpa memeriksa tujuan","Menghubungkan jaringan berbeda","Memancarkan sinyal Wi-Fi"}, jawabanBenar=1});
    daftarSoal.Add(new Soal(){ pertanyaan="Fungsi utama Access Point adalah?", pilihan=new string[]{"Menghubungkan beberapa jaringan komputer","Mendistribusikan data ke semua port","Mengubah sinyal digital ke analog","Menghubungkan perangkat nirkabel ke jaringan utama"}, jawabanBenar=3});
    daftarSoal.Add(new Soal(){ pertanyaan="Switch lebih efisien dibanding Hub karena?", pilihan=new string[]{"Mengirim data hanya ke perangkat tujuan","Memancarkan data ke semua port","Menghubungkan jaringan berbeda","Menyimpan data sementara"}, jawabanBenar=0});
    daftarSoal.Add(new Soal(){ pertanyaan="Modem berfungsi untuk?", pilihan=new string[]{"Mendistribusikan data ke semua port","Menghubungkan perangkat nirkabel","Menghubungkan komputer ke internet","Menyimpan data sementara"}, jawabanBenar=2});
    daftarSoal.Add(new Soal(){ pertanyaan="Network Interface Card digunakan untuk?", pilihan=new string[]{"Menghubungkan beberapa jaringan komputer","Menghubungkan komputer ke jaringan","Mengubah sinyal digital ke analog","Menghubungkan perangkat nirkabel"}, jawabanBenar=1});
    daftarSoal.Add(new Soal(){ pertanyaan="Perangkat yang dapat menghubungkan beberapa komputer dalam satu jaringan lokal disebut?", pilihan=new string[]{"Router","Modem","Network Interface Card","Switch"}, jawabanBenar=3});
    daftarSoal.Add(new Soal(){ pertanyaan="Router dan Switch berbeda karena Router…?", pilihan=new string[]{"Menghubungkan jaringan berbeda dan menentukan jalur data","Menghubungkan komputer dalam satu jaringan","Mendistribusikan sinyal ke semua port","Memancarkan sinyal Wi-Fi"}, jawabanBenar=0});
    daftarSoal.Add(new Soal(){ pertanyaan="Hub cocok digunakan untuk?", pilihan=new string[]{"Menghubungkan beberapa jaringan berbeda","Menghubungkan perangkat nirkabel","Jaringan kecil tanpa manajemen jalur data","Mengakses internet"}, jawabanBenar=2});
    daftarSoal.Add(new Soal(){ pertanyaan="Perbedaan Access Point dengan Modem adalah?", pilihan=new string[]{"Modem menghubungkan nirkabel, Access Point ke internet","Access Point menghubungkan nirkabel, Modem menghubungkan internet","Keduanya sama","Access Point menyimpan data"}, jawabanBenar=1});
    daftarSoal.Add(new Soal(){ pertanyaan="Fungsi utama Switch dalam jaringan adalah?", pilihan=new string[]{"Mengubah sinyal digital ke analog","Mendistribusikan data ke semua port tanpa pengecekan","Menghubungkan komputer ke internet","Meneruskan data ke perangkat tujuan"}, jawabanBenar=3});
    daftarSoal.Add(new Soal(){ pertanyaan="Router penting dalam komunikasi antar jaringan karena?", pilihan=new string[]{"Menentukan jalur agar data sampai ke tujuan yang benar","Mendistribusikan sinyal ke semua port","Menghubungkan perangkat nirkabel","Menyimpan data sementara"}, jawabanBenar=0});
    daftarSoal.Add(new Soal(){ pertanyaan="Network Interface Card memungkinkan komputer…?", pilihan=new string[]{"Memancarkan sinyal Wi-Fi","Mengubah sinyal digital ke analog","Terhubung ke jaringan melalui kabel langsung","Mendistribusikan data ke semua port"}, jawabanBenar=2});
    daftarSoal.Add(new Soal(){ pertanyaan="Modem dan Router berbeda karena Modem…?", pilihan=new string[]{"Menentukan jalur antar jaringan","Menghubungkan ke internet","Menghubungkan perangkat nirkabel","Menghubungkan komputer satu sama lain dalam LAN"}, jawabanBenar=1});
}

    void AcakSoal()
    {
        for (int i = 0; i < daftarSoal.Count; i++)
        {
            Soal temp = daftarSoal[i];
            int randomIndex = Random.Range(i, daftarSoal.Count);
            daftarSoal[i] = daftarSoal[randomIndex];
            daftarSoal[randomIndex] = temp;
        }
    }

    void TampilSoal()
    {
        if (indexSoal >= daftarSoal.Count) return;

        txtPertanyaan.text = daftarSoal[indexSoal].pertanyaan;

        for (int i = 0; i < 4; i++)
        {
            txtPilihan[i].text = daftarSoal[indexSoal].pilihan[i];
        }

        txtScore.text = "Score : " + score;
    }

    public void Jawab(int pilihanUser)
    {
        if (sudahSelesai || sedangMenjawab) return;

        sedangMenjawab = true;

        bool benar = pilihanUser == daftarSoal[indexSoal].jawabanBenar;

        if (benar)
        {
            score += 5;
        }

        txtScore.text = "Score : " + score;
        StartCoroutine(TampilFeedback(benar));
    }

    IEnumerator TampilFeedback(bool benar)
    {
        iconBenar.SetActive(benar);
        iconSalah.SetActive(!benar);

        yield return new WaitForSeconds(1f);

        iconBenar.SetActive(false);
        iconSalah.SetActive(false);

        indexSoal++;

        if (indexSoal >= daftarSoal.Count)
        {
            sudahSelesai = true;

            panelQuiz.SetActive(false); // ✅ aman
            panelHasil.SetActive(true);

            txtNilaiAkhir.text = "Nilai Anda : " + score;
        }
        else
        {
            TampilSoal();
        }

        sedangMenjawab = false;
    }
}
