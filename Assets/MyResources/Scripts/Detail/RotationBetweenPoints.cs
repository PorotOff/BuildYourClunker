using UnityEngine;

[RequireComponent(typeof(Detail))]
public class RotationBetweenPoints : MonoBehaviour
{
    private Detail _detail;

    private void Awake()
        => _detail = GetComponent<Detail>();

    private void Update()
    {
        Rotate();
    }

    private void Rotate()
    {
        Vector3 center = (_detail.JointA.position + _detail.JointB.position) / 2;
        Vector3 direction = _detail.JointB.position - _detail.JointA.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.position = center;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}