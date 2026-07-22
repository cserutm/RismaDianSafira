using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonClickSound : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        if (ClickSoundManager.instance != null)
        {
            ClickSoundManager.instance.PlayClick();
        }
        else
        {
            Debug.LogWarning("ClickSoundManager tidak ditemukan!");
        }
    }
}