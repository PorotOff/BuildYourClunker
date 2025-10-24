using UnityEngine;
using UnityEngine.EventSystems;

public class Dragger : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    private Vector3 _offset;

    public void OnPointerDown(PointerEventData eventData)
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(eventData.position);
        _offset = transform.position - mousePosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(eventData.position);
        Vector3 newPosition = mousePosition + _offset;
        newPosition.z = transform.position.z;

        transform.position = newPosition;
    }
}