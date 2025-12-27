using System;
using UnityEngine;

public class CarJointConnector
{
    private CarJointDraggingRestrictor _carJointDraggingRestrictor;

    public event Action Connected;

    public CarJointConnector()
    {
        _carJointDraggingRestrictor = new CarJointDraggingRestrictor();
    }

    public void ConnectCarJoints(CarJoint currentCarJoint, CarJoint connectableCarJoint)
    {
        if (_carJointDraggingRestrictor.CanSetPosition(connectableCarJoint, currentCarJoint.transform.position))
        {
            currentCarJoint.ConnectWith(connectableCarJoint.ConnectedDetails);
            currentCarJoint.ConnectWith(connectableCarJoint.ConnectedNodes);

            Connected?.Invoke();
        }
        else
        {
            Debug.Log("Joint'ы не соединились - расстояние слишком велико");
        }
    }
}