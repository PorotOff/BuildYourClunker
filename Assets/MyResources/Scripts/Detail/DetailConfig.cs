using UnityEngine;

[CreateAssetMenu(fileName = "DetailConfig", menuName = "CONFIGURATIONS/DetailConfig", order = 0)]
public class DetailConfig : ScriptableObject
{
    [field: SerializeField, Min(0f)] public float MinLength { get; } = 1f;
    [field: SerializeField, Min(0f)] public float MaxLength { get; } = 3f;
}