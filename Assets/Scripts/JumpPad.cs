using DG.Tweening;
using UnityEngine;

/// <summary>
/// Spring: stepping on it throws the player high up. The spring squashes and bounces back.
/// </summary>
[RequireComponent(typeof(Collider))]
public class JumpPad : MonoBehaviour
{
    [SerializeField] private float launchHeight = 4.5f;
    [SerializeField] private Transform model;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerController player)) return;
        player.Launch(launchHeight);
        AudioManager.Play(AudioManager.Sound.Spring, 0.05f);
        model.DOKill(true);
        model.DOPunchScale(new Vector3(0.3f, -0.5f, 0.3f), 0.4f, 6, 0.5f);
    }

    private void OnDestroy()
    {
        model.DOKill();
    }
}
