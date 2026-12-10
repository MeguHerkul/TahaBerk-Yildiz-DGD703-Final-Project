using UnityEngine;

/// <summary>
/// Moves an object back and forth between its start position and start + offset, waiting at each end.
/// Used for moving platforms (the player is carried along) and for moving saws.
/// Runs before the player so the player can use this frame's movement (Delta).
/// </summary>
[DefaultExecutionOrder(-50)]
public class Mover : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(4f, 0f, 0f);
    [SerializeField] private float travelTime = 2f;   // seconds for one way
    [SerializeField] private float waitTime = 0.5f;   // pause at each end
    [Range(0f, 1f)]
    [SerializeField] private float phase;            // start part-way through the cycle (to offset two movers)

    /// <summary>How far the object moved this frame.</summary>
    public Vector3 Delta { get; private set; }

    private Vector3 start;
    private float time;

    private void Awake()
    {
        start = transform.position;
        time = phase * Cycle;
        transform.position = PositionAt(time);
    }

    private float Cycle => 2f * (travelTime + waitTime);

    private void Update()
    {
        time += Time.deltaTime;
        Vector3 next = PositionAt(time);
        Delta = next - transform.position;
        transform.position = next;
    }

    private Vector3 PositionAt(float t)
    {
        float k = t % Cycle;
        float a;
        if (k < waitTime) a = 0f;
        else if (k < waitTime + travelTime) a = (k - waitTime) / travelTime;
        else if (k < 2f * waitTime + travelTime) a = 1f;
        else a = 1f - (k - 2f * waitTime - travelTime) / travelTime;
        a = a * a * (3f - 2f * a);   // smooth start and stop
        return start + offset * a;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? start : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(from, from + offset);
        Gizmos.DrawWireSphere(from + offset, 0.2f);
    }
}
