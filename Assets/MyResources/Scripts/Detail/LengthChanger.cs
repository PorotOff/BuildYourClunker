using UnityEngine;

[RequireComponent(typeof(Detail))]
public class LengthChanger : MonoBehaviour
{
    private Detail _detail;

    private void Awake()
        => _detail = GetComponent<Detail>();

    private void Update()
        => Change();

    public void Change()
    {
        if (_detail.Length != _detail.JointsDistance)
        {
            SetLength(_detail.JointsDistance);
        }

        Restrict();
    }

    public void Restrict()
    {
        if (_detail.Length > _detail.MaxLength)
            SetLength(_detail.MaxLength);
        else if (_detail.Length < _detail.MinLength)
            SetLength(_detail.MinLength);
    }

    private void SetLength(float length)
    {
        var newLength = new Vector3(length, transform.localScale.y, transform.localScale.z);
        transform.localScale = newLength;
    }
}