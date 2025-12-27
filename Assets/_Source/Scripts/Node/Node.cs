using UnityEngine;

public class Node : MonoBehaviour
{
    private CarJointFollower _carJointFollower = new CarJointFollower();

    [field: SerializeField] public Detail Detail { get; private set; }
    [field: SerializeField] public CarJoint CarJoint { get; private set; }

    private void Awake()
    {
        CarJoint.ConnectWith(Detail);
        CarJoint.ConnectWith(this);
    }

    private void Update()
    {
        OnDrag();
    }

    public void ConnectWith(CarJoint carJoint)
    {
        CarJoint = carJoint;
    }

    private void OnDrag()
    {
        if (CarJoint != null)
            _carJointFollower.Follow(gameObject.transform, CarJoint.transform);
    }
}