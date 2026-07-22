using UnityEngine;
using UnityEngine.EventSystems;

public class CableDragStarter :
    MonoBehaviour,
    IPointerClickHandler
{
    public GameObject kabelPrefab;

    public void OnPointerClick(
        PointerEventData eventData)
    {
        Canvas canvas =
            GetComponentInParent<Canvas>();

        // Membuat kabel
        GameObject kabelObj =
            Instantiate(
                kabelPrefab,
                canvas.transform
            );

        // Ambil script kabel
        kabel kabelScript =
            kabelObj.GetComponent<kabel>();

        // HANYA set kabel aktif
        // TIDAK memanggil MulaiDrag()
        if (KabelManager.Instance != null)
        {
            KabelManager.Instance
                .SetKabelAktif(kabelScript);
        }

        Debug.Log("Kabel dipilih");
    }
}