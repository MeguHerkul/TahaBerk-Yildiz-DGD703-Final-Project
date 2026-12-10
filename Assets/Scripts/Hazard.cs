using UnityEngine;

/// <summary>Spikes, spike blocks and saws: touching the trigger hurts the player.</summary>
[RequireComponent(typeof(Collider))]
public class Hazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player)) player.Hurt(name + " (" + transform.parent?.name + ")");
    }
}
