using UnityEngine;

public class CarJointDraggingRestrictor
{
    public Vector3 GetRestrictedPosition(CarJoint carJoint, Vector3 targetPosition)
    {
        float cachedZPosition = targetPosition.z;

        foreach (var detail in carJoint.ConnectedDetails)
        {
            if (detail is TwoNodesDetail detailTwoNodes)
            {
                if (TryGetOppositeCarJoint(carJoint, detailTwoNodes, out Transform oppositeCarJoint))
                {
                    Vector3 direction = targetPosition - oppositeCarJoint.position;
                    float distance = direction.magnitude;

                    if (distance < detailTwoNodes.MinLength)
                        targetPosition = oppositeCarJoint.position + direction.normalized * detailTwoNodes.MinLength;
                    else if (distance > detailTwoNodes.MaxLength)
                        targetPosition = oppositeCarJoint.position + direction.normalized * detailTwoNodes.MaxLength;
                }
            }
        }

        targetPosition.z = cachedZPosition;

        return targetPosition;
    }

    public bool CanSetPosition(CarJoint carJoint, Vector3 targetPosition)
    {
        float cachedZPosition = targetPosition.z;

        foreach (var detail in carJoint.ConnectedDetails)
        {
            if (detail is TwoNodesDetail detailTwoNodes)
            {
                if (TryGetOppositeCarJoint(carJoint, detailTwoNodes, out Transform oppositeCarJoint))
                {
                    Vector3 direction = targetPosition - oppositeCarJoint.position;
                    float distance = direction.magnitude;

                    if (distance < detailTwoNodes.MinLength || distance > detailTwoNodes.MaxLength)
                        return false;
                }
            }
        }

        targetPosition.z = cachedZPosition;

        return true;
    }

    private bool TryGetOppositeCarJoint(CarJoint currentCarJoint, TwoNodesDetail detail, out Transform oppsiteCarJoint)
    {
        if (currentCarJoint == detail.NodeA.CarJoint)
        {
            oppsiteCarJoint = detail.NodeB.transform;
            return true;
        }
        else if (currentCarJoint == detail.NodeB.CarJoint)
        {
            oppsiteCarJoint = detail.NodeA.transform;
            return true;
        }
        else
        {
            oppsiteCarJoint = null;
            return false;
        }
    }
}