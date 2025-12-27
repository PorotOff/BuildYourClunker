using UnityEngine;
using UnityEngine.EventSystems;

public class Detail : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [field: SerializeField] public Node NodeA { get; private set; }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        NodeA.CarJoint.OnPointerDown(eventData);
    }

    public virtual void OnPointerUp(PointerEventData eventData)
    {
        NodeA.CarJoint.OnPointerUp(eventData);
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        NodeA.CarJoint.OnDrag(eventData);
    }
}