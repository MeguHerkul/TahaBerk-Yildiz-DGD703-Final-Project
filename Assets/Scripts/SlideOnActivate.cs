using DG.Tweening;
using UnityEngine;

/// <summary>
/// Moves this object (or each child one after another) by an offset when Activate() is called.
/// Used by the puzzle: a button raises a hidden bridge, a lever lowers a gate.
/// </summary>
public class SlideOnActivate : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, 0f);
    [SerializeField] private float duration = 0.45f;
    [SerializeField] private float delay;
    [SerializeField] private bool oneChildAtATime;   // children move one after another
    [SerializeField] private float childStagger = 0.08f;
    [SerializeField] private Ease ease = Ease.OutBack;
    [SerializeField] private int requiredActivations = 1;   // e.g. 2 = both buttons must be pressed

    [SerializeField] private bool hiddenUntilActive;          // invisible at the start, grows while moving in

    private bool done;
    private int activations;
    private Vector3[] childScales;

    private void Awake()
    {
        if (!hiddenUntilActive) return;
        childScales = new Vector3[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            childScales[i] = child.localScale;
            child.localScale = Vector3.zero;
            child.gameObject.SetActive(false);
        }
    }

    public void Activate()
    {
        if (done) return;
        activations++;
        if (activations < requiredActivations) return;
        done = true;
        DOVirtual.DelayedCall(delay, () => AudioManager.Play(AudioManager.Sound.Slide, 0.05f));

        if (!oneChildAtATime)
        {
            transform.DOMove(transform.position + offset, duration).SetDelay(delay).SetEase(ease);
            return;
        }
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            float wait = delay + i * childStagger;
            child.DOMove(child.position + offset, duration).SetDelay(wait).SetEase(ease);
            if (hiddenUntilActive)
            {
                Vector3 scale = childScales[i];
                DOVirtual.DelayedCall(wait, () => child.gameObject.SetActive(true));
                child.DOScale(scale, duration).SetDelay(wait).SetEase(Ease.OutBack);
            }
        }
    }

    private void OnDestroy()
    {
        transform.DOKill();
        foreach (Transform child in transform) child.DOKill();
    }
}
