using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public static event Action<PointerEventData> PointerDown;
    public static event Action<PointerEventData> PointerUp;
    public static event Action<PointerEventData> PointerDragging;

    public void OnPointerDown(PointerEventData eventData)
    {
        PointerDown?.Invoke(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        PointerUp?.Invoke(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        PointerDragging?.Invoke(eventData);
    }
}