using UnityEngine;

public class CarJointFollower
{
    public void Follow(Transform node, Transform carJoint)
    {
        node.position = carJoint.position;
    }
}