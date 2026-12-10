using UnityEngine;

/// <summary>Gently bobs and pulses the floating "E" badge so it reads as something you can press.</summary>
public class PromptBob : MonoBehaviour
{
    [SerializeField] private float height = 0.08f;
    [SerializeField] private float speed = 3f;

    private Vector3 start;

    private void Awake()
    {
        start = transform.localPosition;
    }

    private void Update()
    {
        float t = Time.time * speed;
        transform.localPosition = start + Vector3.up * (Mathf.Sin(t) * height);
    }
}
