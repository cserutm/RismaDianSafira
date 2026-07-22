using UnityEngine;
using UnityEngine.EventSystems;

public class DevicePort : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (KabelManager.Instance != null)
        {
            KabelManager.Instance.KlikDevice(this.transform);
        }
    }

    public void TambahKabel(kabel k)
    {

    }
}