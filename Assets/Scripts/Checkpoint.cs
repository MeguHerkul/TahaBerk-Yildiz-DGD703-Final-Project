using DG.Tweening;
using UnityEngine;

/// <summary>
/// Checkpoint flag. It stands faded (greyed out) until the player reaches it. Then it hops, spins once,
/// gets its colours back and keeps waving gently. After that the player respawns here.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Transform flag;
    [SerializeField] private float fadedBrightness = 0.45f;

    private Renderer[] renderers;
    private MaterialPropertyBlock block;
    private bool active;

    private void Awake()
    {
        renderers = flag.GetComponentsInChildren<Renderer>();
        block = new MaterialPropertyBlock();
        SetBrightness(fadedBrightness);
    }

    private void Start()
    {
        // Continued from this checkpoint: it is already active.
        var state = GameState.Instance;
        if (state != null && state.Continued && (state.LoadedCheckpoint - (transform.position + Vector3.up * 0.1f)).sqrMagnitude < 0.25f)
        {
            active = true;
            SetBrightness(1f);
            StartWaving();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerController player)) return;
        Vector3 spawn = transform.position + Vector3.up * 0.1f;
        player.SetSpawnPoint(spawn);
        if (GameState.Instance != null) GameState.Instance.SaveProgress(spawn);
        if (active) return;
        active = true;
        AudioManager.Play(AudioManager.Sound.Checkpoint);
        if (Juice.Instance != null)
        {
            Juice.Instance.Sparkle(flag.position + Vector3.up * 1f, new Color(1f, 0.95f, 0.6f), 30, 1.2f);
            Juice.Instance.Shake(0.3f);
        }

        // Hop + one full spin, colours come back.
        flag.DOLocalJump(flag.localPosition, 0.5f, 1, 0.5f);
        flag.DOLocalRotate(new Vector3(0f, 360f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad)
            .OnComplete(StartWaving);
        flag.DOPunchScale(new Vector3(0.2f, 0.3f, 0.2f), 0.5f, 6, 0.5f);
        DOTween.To(() => fadedBrightness, SetBrightness, 1f, 0.4f).SetTarget(flag);
    }

    private void StartWaving()
    {
        // Gentle left-right swing, like the wind is blowing it.
        flag.localRotation = Quaternion.Euler(0f, -10f, 0f);
        flag.DOLocalRotate(new Vector3(0f, 10f, 0f), 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    private void SetBrightness(float value)
    {
        foreach (var r in renderers)
        {
            r.GetPropertyBlock(block);
            block.SetColor(BaseColor, new Color(value, value, value, 1f));
            r.SetPropertyBlock(block);
        }
    }

    private void OnDestroy()
    {
        flag.DOKill();
    }
}
