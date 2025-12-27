using UnityEngine;

public class CenterPositioner
{
    public void SetToCenter(Transform transform, Vector3 positionA, Vector3 positionB)
    {
        Vector3 center = (positionA + positionB) / 2;
        transform.position = center;
    }
}