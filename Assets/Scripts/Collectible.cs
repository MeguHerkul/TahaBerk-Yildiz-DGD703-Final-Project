using System;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// Coin or star: spins and floats up and down. When the player touches it, it pops up, shrinks and disappears.
/// Other scripts (lives, HUD) listen to the Collected event.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Collectible : MonoBehaviour
{
    public enum Kind { Coin, Star }

    public static event Action<Kind> Collected;

    [SerializeField] private Kind kind = Kind.Coin;
    [SerializeField] private Transform visual;          // the model; the root keeps the trigger still
    [SerializeField] private float spinSpeed = 120f;    // degrees per second
    [SerializeField] private float bobHeight = 0.15f;
    [SerializeField] private float bobTime = 1f;

    private bool taken;

    private void Start()
    {
        // Already picked up before the last save: don't show it again.
        if (SaveGame.IsTaken(transform.position)) { Destroy(gameObject); return; }

        // Start at a random point of the float so coins in a row don't move together.
        visual.DOLocalMoveY(bobHeight, bobTime)
            .SetRelative()
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .Goto(UnityEngine.Random.value * bobTime, true);
    }

    private void Update()
    {
        visual.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (taken || !other.CompareTag("Player")) return;
        taken = true;
        GetComponent<Collider>().enabled = false;
        SaveGame.MarkTaken(transform.position);
        AudioManager.Play(kind == Kind.Star ? AudioManager.Sound.Star : AudioManager.Sound.Coin, kind == Kind.Coin ? 0.06f : 0f);
        Collected?.Invoke(kind);
        if (Juice.Instance != null)
        {
            Vector3 at = visual.position;
            if (kind == Kind.Star) { Juice.Instance.Sparkle(at, new Color(1f, 0.82f, 0.1f), 40, 1.3f, 0f); Juice.Instance.Shake(0.4f); }
            else Juice.Instance.Sparkle(at, new Color(1f, 0.78f, 0.08f), 16, 0.8f, 0f);
        }

        // Pop up, spin fast and shrink away.
        visual.DOKill();
        float time = kind == Kind.Star ? 0.6f : 0.3f;
        DOTween.Sequence()
            .Join(visual.DOLocalMoveY(kind == Kind.Star ? 1.2f : 0.7f, time).SetRelative().SetEase(Ease.OutQuad))
            .Join(visual.DOScale(0f, time).SetEase(Ease.InBack))
            .Join(DOTween.To(() => spinSpeed, v => spinSpeed = v, spinSpeed * 6f, time))
            .OnComplete(() => Destroy(gameObject));
    }

    private void OnDestroy()
    {
        visual.DOKill();
    }
}
