using UnityEngine;

public class BetweenPointsRotator
{
    public void Rotate(Transform transform, Vector3 pointA, Vector3 pointB)
    {        
        Vector3 direction = (pointA - pointB).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}