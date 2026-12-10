using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Floor button: the first time the player steps on it, it presses down and fires onPressed.</summary>
[RequireComponent(typeof(Collider))]
public class PressureButton : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private UnityEvent onPressed;

    private bool pressed;

    private void OnTriggerEnter(Collider other)
    {
        if (pressed || !other.CompareTag("Player")) return;
        pressed = true;
        AudioManager.Play(AudioManager.Sound.Button);
        visual.DOLocalMoveY(-0.12f, 0.12f).SetRelative().SetEase(Ease.OutQuad);
        visual.DOPunchScale(new Vector3(0.25f, -0.2f, 0.25f), 0.3f, 6, 0.5f);
        onPressed.Invoke();
    }

    private void OnDestroy()
    {
        visual.DOKill();
    }
}
