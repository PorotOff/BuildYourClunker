using System;
using UnityEngine;

public class CarJointDetector : MonoBehaviour
{
    private bool _isEnabled = true;

    public event Action<CarJoint> Detected;
    public event Action Lost;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isEnabled)
        {
            if (collision.TryGetComponent(out CarJoint carJoint))
            {
                Debug.Log($"{transform.name}: CarJoint detected");
                Detected?.Invoke(carJoint);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (_isEnabled)
        {
            if (collision.TryGetComponent(out CarJoint carJoint))
            {
                Debug.Log($"{transform.name}: CarJoint Lost");
                Lost?.Invoke();
            }
        }
    }

    public void Enable(bool isEnabled = true)
    {
        _isEnabled = isEnabled;
    }
}