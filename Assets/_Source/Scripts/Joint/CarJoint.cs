using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CarJointDetector))]
public class CarJoint : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [field: SerializeField] public List<Detail> ConnectedDetails { get; private set; } = new List<Detail>();
    [field: SerializeField] public List<Node> ConnectedNodes { get; private set; } = new List<Node>();

    private CarJointDetector _carJointDetector;

    private CarJointDraggingRestrictor _carJointDraggingRestrictor;
    private CarJointConnector _carJointConnector;

    private CarJoint _currentCarJoint;
    private CarJoint _connectableCarJoint;
    private Vector3 _offset;

    public event Action Released;

    private void Awake()
    {
        _carJointDetector = GetComponent<CarJointDetector>();

        _carJointDraggingRestrictor = new CarJointDraggingRestrictor();
        _carJointConnector = new CarJointConnector();

        _currentCarJoint = this;
        _connectableCarJoint = null;
    }

    private void OnEnable()
    {
        _carJointDetector.Detected += OnCarJointDetected;
        _carJointDetector.Lost += OnCarJointLost;

        _carJointConnector.Connected += OnCarJointConnected;
    }

    private void OnDisable()
    {
        _carJointDetector.Detected -= OnCarJointDetected;
        _carJointDetector.Lost -= OnCarJointLost;

        _carJointConnector.Connected -= OnCarJointConnected;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(eventData.position);
        _offset = transform.position - mousePosition;

        _carJointDetector.Enable(false);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _carJointDetector.Enable();
        Released?.Invoke();
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(eventData.position);
        Vector3 targetPosition = mousePosition + _offset;
        transform.position = _carJointDraggingRestrictor.GetRestrictedPosition(this, targetPosition);
    }

    public void ConnectWith(Detail detail)
    {
        ConnectedDetails.Add(detail);
    }

    public void ConnectWith(List<Detail> details)
    {
        ConnectedDetails.AddRange(details);
    }

    public void ConnectWith(Node node)
    {
        ConnectedNodes.Add(node);
        ReconnectNodes();
    }

    public void ConnectWith(List<Node> nodes)
    {
        ConnectedNodes.AddRange(nodes);
        ReconnectNodes();
    }

    private void ReconnectNodes()
    {
        ConnectedNodes.ForEach(node => node.ConnectWith(this));
    }

    private void OnConnectableJointReleased()
    {
        _carJointConnector.ConnectCarJoints(_currentCarJoint, _connectableCarJoint);
    }

    private void OnCarJointDetected(CarJoint carJoint)
    {
        _connectableCarJoint = carJoint;

        _connectableCarJoint.Released += OnConnectableJointReleased;
    }

    private void OnCarJointLost()
    {
        if (_connectableCarJoint != null) // TO-DO: Выяснить, почему без проверки код не работает.
        {
            _connectableCarJoint.Released -= OnConnectableJointReleased;

            _connectableCarJoint = null;
        }
    }

    private void OnCarJointConnected()
    {
        Destroy(_connectableCarJoint.gameObject); // TO-DO: Зарефакторить код так, чтобы перетаскиваемый Joint сам удалялся, и этим не занимался Joint на который перетащили
    }
}