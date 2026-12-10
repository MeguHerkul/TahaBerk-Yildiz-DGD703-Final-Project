using UnityEngine;

/// <summary>Spins an object around one of its own axes (used for saws).</summary>
public class Spinner : MonoBehaviour
{
    [SerializeField] private Vector3 axis = Vector3.forward;
    [SerializeField] private float speed = 360f;   // degrees per second

    private void Update()
    {
        transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
    }
}
