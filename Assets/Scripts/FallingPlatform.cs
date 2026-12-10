using DG.Tweening;
using UnityEngine;

/// <summary>
/// Thin ice: when the player lands on it, it shakes for a moment, then drops away.
/// A few seconds later it pops back in place.
/// </summary>
public class FallingPlatform : MonoBehaviour
{
    [SerializeField] private float shakeTime = 0.6f;
    [SerializeField] private float vanishTime = 0.3f;
    [SerializeField] private float respawnTime = 3f;

    private Vector3 start;
    private Vector3 scale;
    private bool busy;

    private void Awake()
    {
        start = transform.position;
        scale = transform.localScale;
    }

    /// <summary>The player calls this when standing on the platform.</summary>
    public void Step()
    {
        if (busy) return;
        busy = true;
        DOTween.Sequence()
            .Append(transform.DOShakePosition(shakeTime, new Vector3(0.08f, 0.02f, 0.08f), 30, 90, false, false))
            .AppendCallback(() => AudioManager.Play(AudioManager.Sound.Vanish, 0.05f))
            // short drop while it shrinks away to nothing, so it vanishes instead of hanging below
            .Append(transform.DOMoveY(start.y - 0.8f, vanishTime).SetEase(Ease.InQuad))
            .Join(transform.DOScale(Vector3.zero, vanishTime).SetEase(Ease.InBack))
            .AppendInterval(respawnTime)
            .AppendCallback(() =>
            {
                transform.position = start;
                transform.localScale = Vector3.zero;
            })
            .Append(transform.DOScale(scale, 0.35f).SetEase(Ease.OutBack))
            .OnComplete(() => busy = false)
            .SetTarget(transform);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
