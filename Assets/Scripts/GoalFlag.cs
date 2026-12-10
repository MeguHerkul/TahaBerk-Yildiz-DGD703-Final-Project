using DG.Tweening;
using UnityEngine;

/// <summary>
/// The goal: a big flag on a grass podium. It hangs low until the player has enough stars.
/// Then it grows and waves. Touching it then wins the game; touching it before that shows a hint.
/// </summary>
public class GoalFlag : MonoBehaviour
{
    [SerializeField] private Transform flag;   // the model
    [SerializeField] private float closedHeight = 0.6f;

    private Vector3 fullScale;
    private bool open;
    private bool quiet;   // opened at load: no sound

    private void Awake()
    {
        fullScale = flag.localScale;
        flag.localScale = new Vector3(fullScale.x, fullScale.y * closedHeight, fullScale.z);
    }

    private void Start()
    {
        if (GameState.Instance == null) return;
        GameState.Instance.StarsEnoughNow += Open;
        if (GameState.Instance.HasEnoughStars) { quiet = true; Open(); quiet = false; }
    }

    private void OnDestroy()
    {
        if (GameState.Instance != null) GameState.Instance.StarsEnoughNow -= Open;
        flag.DOKill();
    }

    private void Open()
    {
        if (open) return;
        open = true;
        if (!quiet) AudioManager.Play(AudioManager.Sound.FlagRaise);
        flag.DOKill();
        DOTween.Sequence()
            .Append(flag.DOScale(fullScale, 0.6f).SetEase(Ease.OutBack))
            .Join(flag.DOLocalRotate(new Vector3(0f, 360f, 0f), 0.6f, RotateMode.LocalAxisAdd))
            .SetTarget(flag)
            .OnComplete(() => flag.DOLocalRotate(new Vector3(0f, 10f, 0f), 0.6f, RotateMode.LocalAxisAdd)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GameState state = GameState.Instance;
        if (state == null || state.IsOver) return;

        if (state.HasEnoughStars)
        {
            if (other.TryGetComponent(out PlayerController player)) player.Frozen = true;
            flag.DOKill();
            flag.DOPunchScale(Vector3.one * 0.4f, 0.6f, 6, 0.6f);
            state.Win();
            return;
        }

        int missing = state.StarsToWin - state.Stars;
        DialogueUI ui = DialogueUI.Instance;
        if (ui != null && !ui.IsOpen)
            ui.Show("Goal Flag", null, new[]
            {
                "The flag is still asleep...",
                "Find " + missing + " more star" + (missing == 1 ? "" : "s") + " and come back!"
            }, null);
    }
}
