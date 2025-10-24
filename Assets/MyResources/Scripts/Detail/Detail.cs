using UnityEngine;

public class Detail : MonoBehaviour
{
    [SerializeField, Min(0f)] public float MinLength = 1f;
    [SerializeField, Min(0f)] public float MaxLength = 3f;
    [SerializeField] public Transform JointA;
    [SerializeField] public Transform JointB;

    public float Length => transform.localScale.x;
    public float JointsDistance => (JointA.position - JointB.position).magnitude;
}